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
/// Mot vong quet outbox cua mot module (KTB-OB-03): (1) thue lo bang <c>UPDATE</c> co dieu kien (LINQ, khong SQL tho): moi dong chi mot ban sao thue duoc, commit ngay; (2) xu ly ngoai giao dich,
/// moi handler trong scope DI he thong rieng va giao dich rieng cua module nhan (lop boc inbox, KTB-OB-04); (3) ghi ket qua bang <c>UPDATE</c> co dieu kien
/// "ma lan thue bang ma cua ban sao nay". Giao it nhat mot lan; "dung mot lan ve hieu ung" do inbox bao dam. "Hien tai" lay tu <see cref="TimeProvider"/>.
/// </summary>
public sealed class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IntegrationEventRegistry registry,
    IEnumerable<ModuleDbContextRegistration> danhSachModule,
    IOptions<OutboxOptions> tuyChon,
    TimeProvider thoiGian,
    ILogger<OutboxProcessor> logger)
{
    private const int SoLanChonLaiKhiTranh = 5;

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

        // Moi ban sao chon id ung vien bang LINQ roi chiem bang mot UPDATE co lai dieu kien: PostgreSQL (READ COMMITTED) lam UPDATE cua ban sao sau cho den khi UPDATE
        // truoc commit roi danh gia lai WHERE, nen mot dong chi co mot ma lan thue. Ban sao thua cuoc chon lai (toi da SoLanChonLaiKhiTranh lan) thay vi bo vong.
        for (var lan = 0; lan < SoLanChonLaiKhiTranh; lan++)
        {
            var danhSachId = await db.Set<OutboxEntry>()
                .Where(e => e.ThoiDiemXuLyXong == null
                    && e.SoLanThuLai < cauHinh.NguongThuLai
                    && e.ThoiDiemThuLaiTiepTheo <= bayGio
                    && (e.ThoiDiemHetHanThue == null || e.ThoiDiemHetHanThue < bayGio))
                .OrderBy(e => e.ThoiDiemTao)
                .ThenBy(e => e.Id)
                .Take(cauHinh.SoBanGhiMoiLo)
                .Select(e => e.Id)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            if (danhSachId.Count == 0)
            {
                break;
            }

            var soDongThue = await db.Set<OutboxEntry>()
                .Where(e => danhSachId.Contains(e.Id)
                    && e.ThoiDiemXuLyXong == null
                    && e.SoLanThuLai < cauHinh.NguongThuLai
                    && e.ThoiDiemThuLaiTiepTheo <= bayGio
                    && (e.ThoiDiemHetHanThue == null || e.ThoiDiemHetHanThue < bayGio))
                .ExecuteUpdateAsync(
                    s => s.SetProperty(e => e.ThoiDiemHetHanThue, hetHan).SetProperty(e => e.MaLanThue, maLanThue),
                    cancellationToken)
                .ConfigureAwait(false);
            if (soDongThue > 0)
            {
                break;
            }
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

        await GhiKetQuaAsync(module, banGhi, maLanThue, loi, cancellationToken).ConfigureAwait(false);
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

    private async Task GhiKetQuaAsync(ModuleDbContextRegistration module, OutboxEntry banGhi, Guid maLanThue, string? loi, CancellationToken cancellationToken)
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
    }
}
