using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Text.Json;
using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Interceptor <c>SaveChanges</c> cua moi <c>&lt;TenModule&gt;DbContext</c> (KTB-BB-01, KTB-DE-02, KTB-IDEM-01). Thu tu: (0) mo giao dich muon khi scope dang trong
/// idempotency; (1) cot kiem toan chuan tu <see cref="IChuTheHienTai"/> va <see cref="TimeProvider"/>; (2) chuyen <c>Remove</c> entity xoa mem thanh cap nhat;
/// (3) phat domain event dong bo toi het (toi da 5 vong, vuot thi nem loi) roi ap lai (1), (2) cho entity moi do handler tao;
/// (4) tao ban ghi kiem toan va dua mot integration event kiem toan vao outbox; (5) ghi outbox moi integration event dang cho. Tat ca trong mot lan luu nen cung
/// commit/rollback voi thay doi nghiep vu. Singleton theo module; dich vu scoped lay tu <c>ApplicationServiceProvider</c> cua <c>DbContext</c>.
/// </summary>
public sealed class ModuleSaveChangesInterceptor(string tenModule) : SaveChangesInterceptor
{
    /// <summary>So vong phat domain event toi da (KTB-DE-02).</summary>
    public const int SoVongDomainEventToiDa = 5;

    private const string KhongGianModulePhat = "BaseAuth.Modules.";

    private static readonly ConcurrentDictionary<Type, MethodInfo> PhuongThucHandlerDomainEvent = new();

    // Trang thai mot lan luu theo DbContext: dong outbox do interceptor them va event buffer da chuyen thanh dong. Chi go buffer khi luu thanh cong; luu loi thi go dong outbox
    // da them khoi change tracker (lan luu lai tao lai tu buffer, khong nhan doi, khong mat).
    private readonly ConditionalWeakTable<DbContext, TrangThaiLanLuu> _trangThai = [];

    private static readonly JsonSerializerOptions TuyChonJson = new(JsonSerializerDefaults.Web);

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        throw new NotSupportedException("Chi dung SaveChangesAsync: domain event, outbox va idempotency xu ly bat dong bo (KTB-SLICE-04).");

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        var context = eventData.Context;
        if (context is null)
        {
            return result;
        }

        var dichVu = LayDichVu(context);
        var trangThai = new TrangThaiLanLuu();
        _trangThai.AddOrUpdate(context, trangThai);
        context.ChangeTracker.DetectChanges();

        await MoGiaoDichMuonAsync(context, dichVu, cancellationToken).ConfigureAwait(false);
        var boiCanh = new BoiCanh(dichVu);

        CapNhatCotKiemToanVaXoaMem(context, boiCanh);
        await PhatDomainEventAsync(context, dichVu, cancellationToken).ConfigureAwait(false);
        context.ChangeTracker.DetectChanges();
        CapNhatCotKiemToanVaXoaMem(context, boiCanh);

        ThemOutboxKiemToan(context, boiCanh, trangThai);
        ThemOutboxDangCho(context, dichVu, boiCanh, trangThai);

        return result;
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        if (eventData.Context is DbContext context && _trangThai.TryGetValue(context, out var trangThai))
        {
            _ = _trangThai.Remove(context);
            LayDichVu(context).GetService<OutboxBuffer>()?.Go(trangThai.SuKienDaGhi);
        }

        return ValueTask.FromResult(result);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        if (eventData.Context is DbContext context && _trangThai.TryGetValue(context, out var trangThai))
        {
            // Giao dich se rollback: bo dong outbox da them de lan luu lai khong nhan doi; event van con trong buffer nen khong mat.
            _ = _trangThai.Remove(context);
            foreach (var dong in trangThai.DongOutbox)
            {
                var entry = context.Entry(dong);
                if (entry.State == EntityState.Added)
                {
                    entry.State = EntityState.Detached;
                }
            }
        }

        return Task.CompletedTask;
    }

    private static IServiceProvider LayDichVu(DbContext context) =>
        context.GetService<IDbContextOptions>().FindExtension<CoreOptionsExtension>()?.ApplicationServiceProvider
        ?? throw new InvalidOperationException("DbContext khong co ApplicationServiceProvider; dang ky bang AddModuleDbContext (KTB-DL-01).");

    private static async Task MoGiaoDichMuonAsync(DbContext context, IServiceProvider dichVu, CancellationToken cancellationToken)
    {
        var trangThai = dichVu.GetService<IdempotencyScopeState>();
        if (trangThai is { DangTrongIdempotency: true } && context.Database.CurrentTransaction is null)
        {
            _ = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private static void CapNhatCotKiemToanVaXoaMem(DbContext context, BoiCanh boiCanh)
    {
        var danhSach = context.ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList();
        foreach (var entry in danhSach.Where(e => e.State == EntityState.Deleted && e.Entity is IXoaMem))
        {
            ChuyenXoaMemThanhCapNhat(entry, boiCanh);
        }

        foreach (var entry in context.ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified).ToList())
        {
            DienCotKiemToan(entry, boiCanh);
        }

        foreach (var entry in danhSach.Where(e => e.Entity is not IAggregateRoot && e.State != EntityState.Detached))
        {
            DanhDauGocDaDoi(entry, boiCanh);
        }
    }

    private static void ChuyenXoaMemThanhCapNhat(EntityEntry entry, BoiCanh boiCanh)
    {
        // Entity con bi EF xoa theo cascade khi Remove(root) khong bi xoa vat ly: root chi xoa mem (CSDL-05, CSDL-07).
        foreach (var ketNoi in entry.Collections)
        {
            foreach (var con in ketNoi.CurrentValue?.Cast<object>().ToList() ?? [])
            {
                var entryCon = entry.Context.Entry(con);
                if (entryCon.State == EntityState.Deleted && entryCon.Entity is not IXoaMem && ketNoi.Metadata is INavigation { ForeignKey.DeleteBehavior: DeleteBehavior.Cascade })
                {
                    entryCon.State = EntityState.Unchanged;
                }
            }
        }

        entry.State = EntityState.Unchanged;
        entry.Property(nameof(IXoaMem.DaXoa)).CurrentValue = true;
        entry.Property(nameof(IXoaMem.ThoiDiemXoa)).CurrentValue = boiCanh.ThoiDiem;
        entry.Property(nameof(IXoaMem.XoaBoiId)).CurrentValue = boiCanh.ChuTheId;
    }

    private static void DienCotKiemToan(EntityEntry entry, BoiCanh boiCanh)
    {
        if (entry.State == EntityState.Added && entry.Entity is IKiemToanTao)
        {
            entry.Property(nameof(IKiemToanTao.ThoiDiemTao)).CurrentValue = boiCanh.ThoiDiem;
            entry.Property(nameof(IKiemToanTao.TaoBoiId)).CurrentValue = boiCanh.ChuTheId;
        }

        if (entry.Entity is not IKiemToanCapNhat)
        {
            return;
        }

        if (entry.State == EntityState.Modified)
        {
            KhoaCotTao(entry);
        }

        entry.Property(nameof(IKiemToanCapNhat.ThoiDiemCapNhat)).CurrentValue = boiCanh.ThoiDiem;
        entry.Property(nameof(IKiemToanCapNhat.CapNhatBoiId)).CurrentValue = boiCanh.ChuTheId;
    }

    private static void KhoaCotTao(EntityEntry entry)
    {
        // Moi gia tri ma tu dat o cot tao deu bi bo qua (CSDL-06): khong bao gio ghi lai khi cap nhat.
        if (entry.Entity is not IKiemToanTao)
        {
            return;
        }

        var thoiDiemTao = entry.Property(nameof(IKiemToanTao.ThoiDiemTao));
        var taoBoiId = entry.Property(nameof(IKiemToanTao.TaoBoiId));
        thoiDiemTao.CurrentValue = thoiDiemTao.OriginalValue;
        taoBoiId.CurrentValue = taoBoiId.OriginalValue;
        thoiDiemTao.IsModified = false;
        taoBoiId.IsModified = false;
    }

    private static void DanhDauGocDaDoi(EntityEntry entry, BoiCanh boiCanh)
    {
        // Entity con hoac dong bang noi doi thi root cung doi cot cap nhat trong cung lan luu (CSDL-08, API-14); tim root qua khoa ngoai, khong doi hoi navigation nguoc.
        foreach (var khoaNgoai in entry.Metadata.GetForeignKeys())
        {
            if (!typeof(IAggregateRoot).IsAssignableFrom(khoaNgoai.PrincipalEntityType.ClrType) || !typeof(IKiemToanCapNhat).IsAssignableFrom(khoaNgoai.PrincipalEntityType.ClrType))
            {
                continue;
            }

            var giaTriKhoa = khoaNgoai.Properties.Select(p => entry.Property(p.Name).CurrentValue).ToList();
            if (giaTriKhoa.Any(g => g is null))
            {
                continue;
            }

            var goc = entry.Context.ChangeTracker.Entries().FirstOrDefault(e =>
                e.Metadata == khoaNgoai.PrincipalEntityType
                && khoaNgoai.PrincipalKey.Properties.Select(p => e.Property(p.Name).CurrentValue).SequenceEqual(giaTriKhoa));
            if (goc is null || goc.State != EntityState.Unchanged)
            {
                continue;
            }

            goc.Property(nameof(IKiemToanCapNhat.ThoiDiemCapNhat)).CurrentValue = boiCanh.ThoiDiem;
            goc.Property(nameof(IKiemToanCapNhat.CapNhatBoiId)).CurrentValue = boiCanh.ChuTheId;
        }
    }

    private static async Task PhatDomainEventAsync(DbContext context, IServiceProvider dichVu, CancellationToken cancellationToken)
    {
        for (var vong = 1; vong <= SoVongDomainEventToiDa + 1; vong++)
        {
            var danhSachSuKien = new List<DomainEvent>();
            var danhSachGoc = new List<(IAggregateRoot Goc, List<DomainEvent> DaPhat)>();
            foreach (var entry in context.ChangeTracker.Entries().Where(e => e.Entity is IAggregateRoot).ToList())
            {
                var goc = (IAggregateRoot)entry.Entity;
                if (goc.DanhSachDomainEvent.Count == 0)
                {
                    continue;
                }

                var daPhat = goc.DanhSachDomainEvent.ToList();
                danhSachSuKien.AddRange(daPhat);
                danhSachGoc.Add((goc, daPhat));
            }

            if (danhSachSuKien.Count == 0)
            {
                return;
            }

            if (vong > SoVongDomainEventToiDa)
            {
                throw new InvalidOperationException($"Domain event vuot {SoVongDomainEventToiDa} vong phat (KTB-DE-02); co the co vong lap giua cac handler.");
            }

            // Chi xoa event khoi aggregate SAU khi moi handler cua vong da chay xong: handler nem loi thi event con nguyen de lan luu lai khong mat (KTB-DE-03).
            foreach (var suKien in danhSachSuKien)
            {
                await GoiHandlerAsync(dichVu, suKien, cancellationToken).ConfigureAwait(false);
            }

            foreach (var (goc, daPhat) in danhSachGoc)
            {
                goc.XoaDomainEventDaPhat(daPhat);
            }

            context.ChangeTracker.DetectChanges();
        }
    }

    private static async Task GoiHandlerAsync(IServiceProvider dichVu, DomainEvent suKien, CancellationToken cancellationToken)
    {
        var kieuHandler = typeof(IDomainEventConsumer<>).MakeGenericType(suKien.GetType());
        var phuongThuc = PhuongThucHandlerDomainEvent.GetOrAdd(
            kieuHandler,
            kieu => kieu.GetMethod(nameof(IDomainEventConsumer<DomainEvent>.Handle))!);

        foreach (var handler in dichVu.GetServices(kieuHandler))
        {
            await ((ValueTask)phuongThuc.Invoke(handler, [suKien, cancellationToken])!).ConfigureAwait(false);
        }
    }

    private static void ThemOutboxKiemToan(DbContext context, BoiCanh boiCanh, TrangThaiLanLuu trangThai)
    {
        var danhSachBanGhi = BanGhiKiemToanFactory.Tao(context.ChangeTracker.Entries().ToList(), boiCanh.TaoBoiCanhKiemToan);
        if (danhSachBanGhi.Count == 0)
        {
            return;
        }

        var suKien = new BanGhiKiemToanDaTaoIntegrationEvent(Guid.CreateVersion7(boiCanh.ThoiDiem), boiCanh.ThoiDiem, boiCanh.CorrelationId, danhSachBanGhi);
        trangThai.DongOutbox.Add(ThemDongOutbox(context, suKien, boiCanh));
    }

    private void ThemOutboxDangCho(DbContext context, IServiceProvider dichVu, BoiCanh boiCanh, TrangThaiLanLuu trangThai)
    {
        var boDem = dichVu.GetService<OutboxBuffer>();
        if (boDem is null || boDem.SoLuong == 0)
        {
            return;
        }

        foreach (var suKien in boDem.LayDanhSach(LaCuaModuleNay))
        {
            trangThai.DongOutbox.Add(ThemDongOutbox(context, suKien, boiCanh));
            trangThai.SuKienDaGhi.Add(suKien);
        }
    }

    private bool LaCuaModuleNay(IntegrationEvent suKien)
    {
        // Event cua module X (namespace BaseAuth.Modules.X.Contracts) chi vao outbox cua X; event dung chung va event ngoai namespace module vao outbox cua module dang luu.
        var khongGian = suKien.GetType().Namespace ?? string.Empty;
        if (!khongGian.StartsWith(KhongGianModulePhat, StringComparison.Ordinal))
        {
            return true;
        }

        var phan = khongGian[KhongGianModulePhat.Length..].Split('.', 2);
        return string.Equals(phan[0], tenModule, StringComparison.Ordinal);
    }

    private static OutboxEntry ThemDongOutbox(DbContext context, IntegrationEvent suKien, BoiCanh boiCanh)
    {
        var kieuEvent = suKien.GetType();
        var dong = new OutboxEntry
        {
            Id = suKien.Id,
            TenKieu = kieuEvent.FullName ?? kieuEvent.Name,
            NoiDung = JsonSerializer.Serialize(suKien, kieuEvent, TuyChonJson),
            ThoiDiemTao = boiCanh.ThoiDiem,
            SoLanThuLai = 0,
            ThoiDiemThuLaiTiepTheo = boiCanh.ThoiDiem,
            CorrelationId = suKien.CorrelationId,
        };
        _ = context.Set<OutboxEntry>().Add(dong);
        return dong;
    }

    private sealed class TrangThaiLanLuu
    {
        public List<OutboxEntry> DongOutbox { get; } = [];

        public List<IntegrationEvent> SuKienDaGhi { get; } = [];
    }

    /// <summary>Gia tri cua mot lan luu; chu the va ngu canh chi lay khi that su can (entity khong kiem toan, khong event thi khong doc).</summary>
    private sealed class BoiCanh(IServiceProvider dichVu)
    {
        private readonly TimeProvider _thoiGian = dichVu.GetRequiredService<TimeProvider>();

        private IChuTheHienTai? _chuThe;

        private INguCanhYeuCau? _nguCanh;

        public DateTimeOffset ThoiDiem { get; } = DateTimeOffsetMicroConverter.LamTron(dichVu.GetRequiredService<TimeProvider>().GetUtcNow());

        public Guid ChuTheId => ChuThe.ChuTheId;

        public string CorrelationId => NguCanh.CorrelationId;

        private IChuTheHienTai ChuThe => _chuThe ??= dichVu.GetRequiredService<IChuTheHienTai>();

        private INguCanhYeuCau NguCanh => _nguCanh ??= dichVu.GetRequiredService<INguCanhYeuCau>();

        public BoiCanhKiemToan TaoBoiCanhKiemToan() => new(
            ThoiDiem,
            ChuThe.ChuTheId,
            ChuThe.LoaiChuThe,
            NguCanh.CorrelationId,
            NguCanh.DiaChiIp,
            LamSachUserAgent(NguCanh.UserAgent),
            dichVu.GetService<LenhDangChay>()?.HanhDong);

        private static string? LamSachUserAgent(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent))
            {
                return null;
            }

            var sach = new string([.. userAgent.Where(k => k > '\u001f' && k != '\u007f').Take(512)]);
            return sach.Length == 0 ? null : sach;
        }
    }
}
