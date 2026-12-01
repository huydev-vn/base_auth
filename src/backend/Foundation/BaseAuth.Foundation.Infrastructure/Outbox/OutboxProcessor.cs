using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Inbox;
using BaseAuth.Foundation.Infrastructure.Messaging;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>
/// Mot vong quet outbox cua mot module (KTB-OB-03): (1) thue lo trong giao dich ngan bang <c>FOR UPDATE SKIP LOCKED</c> roi <c>UPDATE</c> het han thue + ma lan thue, commit ngay; (2) xu ly ngoai giao dich,
/// moi handler trong scope DI he thong rieng va giao dich rieng cua module nhan (lop boc inbox, KTB-OB-04); (3) ghi ket qua bang <c>UPDATE</c> co dieu kien
/// "ma lan thue bang ma cua ban sao nay". Giao it nhat mot lan; "dung mot lan ve hieu ung" do inbox bao dam. "Hien tai" lay tu <see cref="TimeProvider"/>.
/// </summary>
public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IntegrationEventRegistry registry,
    IEnumerable<ModuleDbContextRegistration> danhSachModule,
    IOptions<OutboxOptions> tuyChon,
    TimeProvider thoiGian,
    OutboxTelemetry telemetry,
    ILogger<OutboxProcessor> logger)
{
    private static readonly JsonSerializerOptions TuyChonJson = new(JsonSerializerDefaults.Web);

    /// <summary>Quet mot lan outbox cua <paramref name="module"/>; tra so ban ghi da duoc thue va xu ly (thanh cong hoac that bai).</summary>
    public async Task<int> QuetMotLanAsync(ModuleDbContextRegistration module, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(module);

        var (danhSach, maLanThue) = await ThueLoAsync(module, cancellationToken).ConfigureAwait(false);
        OutboxLog.DaThueLo(logger, module.Module.Ten, danhSach.Count);
        foreach (var banGhi in danhSach)
        {
            await GiaHanThueAsync(module, maLanThue, cancellationToken).ConfigureAwait(false);
            await XuLyBanGhiAsync(module, banGhi, maLanThue, cancellationToken).ConfigureAwait(false);
        }

        return danhSach.Count;
    }

    private static ModuleDbContext LayDbContext(IServiceScope scope, ModuleDbContextRegistration module)
    {
        scope.ServiceProvider.GetRequiredService<ChuTheHienTaiScope>().DatXuLyHeThong();
        return (ModuleDbContext)scope.ServiceProvider.GetRequiredService(module.KieuDbContext);
    }

    private static bool LaViPhamUnique(DbUpdateException loi) =>
        loi.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    private async Task<(List<OutboxEntry> DanhSach, Guid MaLanThue)> ThueLoAsync(ModuleDbContextRegistration module, CancellationToken cancellationToken)
    {
        var cauHinh = tuyChon.Value;
        using var scope = scopeFactory.CreateScope();
        var db = LayDbContext(scope, module);
        var bayGio = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow());
        var maLanThue = new Guid(RandomNumberGenerator.GetBytes(16));
        var hetHan = bayGio.AddSeconds(cauHinh.ThoiGianThueGiay);
        var tenSchema = db.Model.FindEntityType(typeof(OutboxEntry))?.GetSchema() ?? module.Module.TenSchema;

        // Giao dich ngan (KTB-OB-03 buoc 1): chon lo bang FOR UPDATE SKIP LOCKED (ban sao khac dang giu khoa thi bo qua dong do, khong cho, khong chon trung), dat het han thue
        // va ma lan thue, commit ngay. Ten bang khong tham so hoa duoc nen search_path cuc bo giao dich tro vao schema module (gia tri la THAM SO cua set_config; SQL la hang,
        // khong ghep chuoi, khong FromSqlRaw/ExecuteSqlRaw, CSDL-27 muc SQL viet tay); CTE MATERIALIZED de chi dung cac dong da khoa duoc cap nhat.
        using (var giaoDich = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false))
        {
            _ = await db.Database.ExecuteSqlAsync($"SELECT set_config('search_path', {tenSchema}, true)", cancellationToken).ConfigureAwait(false);
            _ = await db.Database.ExecuteSqlAsync(
                $"""
                WITH da_chon AS MATERIALIZED (
                    SELECT id FROM outbox
                    WHERE thoi_diem_xu_ly_xong IS NULL
                      AND so_lan_thu_lai < {cauHinh.NguongThuLai}
                      AND thoi_diem_thu_lai_tiep_theo <= {bayGio}
                      AND (thoi_diem_het_han_thue IS NULL OR thoi_diem_het_han_thue < {bayGio})
                    ORDER BY thoi_diem_tao, id
                    LIMIT {cauHinh.SoBanGhiMoiLo}
                    FOR UPDATE SKIP LOCKED)
                UPDATE outbox AS o
                SET thoi_diem_het_han_thue = {hetHan}, ma_lan_thue = {maLanThue}
                FROM da_chon
                WHERE o.id = da_chon.id
                """,
                cancellationToken).ConfigureAwait(false);
            await giaoDich.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        var danhSach = await db.Set<OutboxEntry>()
            .AsNoTracking()
            .Where(e => e.MaLanThue == maLanThue)
            .OrderBy(e => e.ThoiDiemTao)
            .ThenBy(e => e.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return (danhSach, maLanThue);
    }

    private async Task GiaHanThueAsync(ModuleDbContextRegistration module, Guid maLanThue, CancellationToken cancellationToken)
    {
        // Lo xu ly tuan tu: gia han thue cac ban ghi con lai truoc moi ban ghi de T chi can lon hon thoi gian xu ly toi da MOT ban ghi, khong phai ca lo (KTB-OB-03 buoc 4).
        using var scope = scopeFactory.CreateScope();
        var db = LayDbContext(scope, module);
        var hetHan = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow()).AddSeconds(tuyChon.Value.ThoiGianThueGiay);
        _ = await db.Set<OutboxEntry>()
            .Where(e => e.MaLanThue == maLanThue && e.ThoiDiemXuLyXong == null)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ThoiDiemHetHanThue, hetHan), cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task XuLyBanGhiAsync(ModuleDbContextRegistration module, OutboxEntry banGhi, Guid maLanThue, CancellationToken cancellationToken)
    {
        using var hoatDong = OutboxTelemetry.BatDauXuLy(module.Module.Ten, banGhi.TenKieu, banGhi.Id);
        var kieuEvent = registry.TimKieu(banGhi.TenKieu);
        string? loi;
        if (kieuEvent is null)
        {
            // Ten kieu khong co trong danh muc (doi ten/xoa kieu, ban sao chay ma cu hon): that bai de thu lai, khong danh dau xong (khong mat event).
            loi = "KieuEventKhongNhanDien";
            OutboxLog.KieuKhongNhanDien(logger, module.Module.Ten, banGhi.Id, banGhi.TenKieu, banGhi.CorrelationId);
        }
        else
        {
            loi = await GoiMoiHandlerAsync(module, banGhi, kieuEvent, cancellationToken).ConfigureAwait(false);
        }

        var daGhi = await GhiKetQuaAsync(module, banGhi, maLanThue, loi, cancellationToken).ConfigureAwait(false);
        if (loi is not null)
        {
            _ = hoatDong?.SetStatus(ActivityStatusCode.Error, loi);
            telemetry.GhiThatBai(module.Module.Ten, banGhi.TenKieu);
        }
        else if (daGhi)
        {
            telemetry.GhiDaPhat(module.Module.Ten, banGhi.TenKieu);
        }
    }

    private async Task<string?> GoiMoiHandlerAsync(ModuleDbContextRegistration module, OutboxEntry banGhi, Type kieuEvent, CancellationToken cancellationToken)
    {
        IntegrationEvent? suKien;
        try
        {
            suKien = (IntegrationEvent?)JsonSerializer.Deserialize(banGhi.NoiDung, kieuEvent, TuyChonJson);
        }
        catch (Exception loiJson) when (loiJson is JsonException or NotSupportedException or ArgumentException)
        {
            return $"{kieuEvent.FullName}: {loiJson.GetType().FullName}";
        }

        if (suKien is null)
        {
            return $"{kieuEvent.FullName}: NoiDungRong";
        }

        string? loiDauTien = null;
        foreach (var dangKy in registry.LayDanhSachHandler(kieuEvent))
        {
            // Lenh goi handler chay thanh Task rieng va doi bang WhenAny (khong nem): loi cua handler duoc doc tu Task, ghi vao dong outbox va log, khong bi nuot (CAM-07).
            var tacVu = XuLyHandlerAsync(dangKy, suKien, cancellationToken);
            _ = await Task.WhenAny(tacVu).ConfigureAwait(false);
            if (tacVu.IsCompletedSuccessfully)
            {
                continue;
            }

            cancellationToken.ThrowIfCancellationRequested();
            var loiHandler = tacVu.Exception?.InnerExceptions[0];
            var tenKieuLoi = loiHandler?.GetType().FullName ?? typeof(OperationCanceledException).FullName!;
            loiDauTien ??= $"{dangKy.KieuHandler.FullName}: {tenKieuLoi}";
            var soLanSau = banGhi.SoLanThuLai + 1;
            OutboxLog.HandlerThatBai(
                logger,
                module.Module.Ten,
                banGhi.Id,
                soLanSau,
                dangKy.KieuHandler.FullName ?? dangKy.KieuHandler.Name,
                tenKieuLoi,
                thoiGian.GetUtcNow().Add(tuyChon.Value.TinhBackoff(soLanSau)),
                banGhi.CorrelationId);
        }

        return loiDauTien;
    }

    private async Task XuLyHandlerAsync(ConsumerRegistration dangKy, IntegrationEvent suKien, CancellationToken cancellationToken)
    {
        var moduleNhan = danhSachModule.Single(m => string.Equals(m.Module.Ten, dangKy.TenModuleNhan, StringComparison.Ordinal));
        using var scope = scopeFactory.CreateScope();
        var db = LayDbContext(scope, moduleNhan);
        var tenHandler = dangKy.KieuHandler.FullName ?? dangKy.KieuHandler.Name;

        using var giaoDich = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var daXuLy = await db.Set<InboxEntry>()
            .AnyAsync(i => i.SuKienId == suKien.Id && i.TenHandler == tenHandler, cancellationToken)
            .ConfigureAwait(false);
        if (daXuLy)
        {
            return;
        }

        var handler = scope.ServiceProvider.GetRequiredService(dangKy.KieuHandler);
        var phuongThuc = typeof(IIntegrationEventConsumer<>).MakeGenericType(dangKy.KieuEvent).GetMethod(nameof(IIntegrationEventConsumer<IntegrationEvent>.Handle))!;
        await ((ValueTask)phuongThuc.Invoke(handler, [suKien, cancellationToken])!).ConfigureAwait(false);

        var bayGio = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow());
        db.Set<InboxEntry>().Add(new InboxEntry { Id = Guid.CreateVersion7(bayGio), SuKienId = suKien.Id, TenHandler = tenHandler, ThoiDiemTao = bayGio });
        try
        {
            _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await giaoDich.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateException loi) when (LaViPhamUnique(loi))
        {
            // Ban sao khac da xu ly cung (event, handler) truoc: inbox chan, hieu ung chi xay ra mot lan (KTB-OB-04).
            await giaoDich.RollbackAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<bool> GhiKetQuaAsync(ModuleDbContextRegistration module, OutboxEntry banGhi, Guid maLanThue, string? loi, CancellationToken cancellationToken)
    {
        var cauHinh = tuyChon.Value;
        using var scope = scopeFactory.CreateScope();
        var db = LayDbContext(scope, module);
        var bayGio = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow());
        var cuaToi = db.Set<OutboxEntry>().Where(e => e.Id == banGhi.Id && e.MaLanThue == maLanThue);

        int soDong;
        if (loi is null)
        {
            soDong = await cuaToi
                .ExecuteUpdateAsync(
                    s => s.SetProperty(e => e.ThoiDiemXuLyXong, bayGio)
                        .SetProperty(e => e.ThoiDiemHetHanThue, (DateTimeOffset?)null)
                        .SetProperty(e => e.MaLanThue, (Guid?)null)
                        .SetProperty(e => e.Loi, (string?)null),
                    cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var soLanThuLai = banGhi.SoLanThuLai + 1;
            var thuLaiLuc = bayGio.Add(cauHinh.TinhBackoff(soLanThuLai));
            soDong = await cuaToi
                .ExecuteUpdateAsync(
                    s => s.SetProperty(e => e.SoLanThuLai, soLanThuLai)
                        .SetProperty(e => e.Loi, loi)
                        .SetProperty(e => e.ThoiDiemThuLaiTiepTheo, thuLaiLuc)
                        .SetProperty(e => e.ThoiDiemHetHanThue, (DateTimeOffset?)null)
                        .SetProperty(e => e.MaLanThue, (Guid?)null),
                    cancellationToken)
                .ConfigureAwait(false);
            if (soDong > 0 && soLanThuLai >= cauHinh.NguongThuLai)
            {
                OutboxLog.DatNguongThuLai(logger, module.Module.Ten, banGhi.Id, banGhi.TenKieu, soLanThuLai, banGhi.CorrelationId);
            }
        }

        if (soDong == 0)
        {
            OutboxLog.MatLanThue(logger, module.Module.Ten, banGhi.Id);
        }

        return soDong > 0;
    }
}
