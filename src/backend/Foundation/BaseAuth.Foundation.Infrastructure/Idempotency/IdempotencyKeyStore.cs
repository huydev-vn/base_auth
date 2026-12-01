using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace BaseAuth.Foundation.Infrastructure.Idempotency;

/// <summary>
/// Cai dat <see cref="IIdempotencyKeyStore"/> generic theo <typeparamref name="TContext"/> (KTB-IDEM-01). Dang ky keyed theo <c>IModule.Ten</c>, scoped.
/// Giu cho, chiem giu cho bo do va xoa giu cho dung <typeparamref name="TContext"/> rieng tu mot scope DI moi (khong chung change tracker/giao dich voi handler);
/// hoan tat dung the hien <typeparamref name="TContext"/> cua scope request.
/// </summary>
/// <typeparam name="TContext">DbContext cua module so huu endpoint.</typeparam>
public sealed class IdempotencyKeyStore<TContext>(TContext dbCuaScope, IServiceScopeFactory scopeFactory, TimeProvider thoiGian) : IIdempotencyKeyStore
    where TContext : ModuleDbContext
{
    private const int SoLanThuToiDa = 3;

    public async ValueTask<KetQuaGiuChoIdempotency> GiuChoAsync(KhoaIdempotency khoa, string dauVanTay, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(khoa);
        ArgumentException.ThrowIfNullOrWhiteSpace(dauVanTay);

        for (var lanThu = 1; lanThu <= SoLanThuToiDa; lanThu++)
        {
            var bayGio = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow());
            var dong = new IdempotencyEntry
            {
                Id = Guid.CreateVersion7(bayGio),
                ChuTheId = khoa.ChuTheId,
                LoaiChuThe = khoa.LoaiChuThe,
                Khoa = khoa.Key,
                DauVanTay = dauVanTay,
                TrangThai = TrangThaiIdempotency.DangXuLy,
                ThoiDiemTao = bayGio,
            };

            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TContext>();
            db.Set<IdempotencyEntry>().Add(dong);
            try
            {
                _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return new KetQuaGiuChoIdempotency(true, Chuyen(dong));
            }
            catch (DbUpdateException loi) when (loi.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                db.ChangeTracker.Clear();
                var daCo = await db.Set<IdempotencyEntry>()
                    .AsNoTracking()
                    .SingleOrDefaultAsync(e => e.ChuTheId == khoa.ChuTheId && e.LoaiChuThe == khoa.LoaiChuThe && e.Khoa == khoa.Key, cancellationToken)
                    .ConfigureAwait(false);
                if (daCo is not null)
                {
                    return new KetQuaGiuChoIdempotency(false, Chuyen(daCo));
                }
            }
        }

        throw new InvalidOperationException("Khong giu cho duoc Idempotency-Key: ban ghi lien tuc bi tao va xoa dong thoi.");
    }

    public async ValueTask<bool> ThayGiuChoBoDoAsync(BanGhiIdempotency giuChoCu, string dauVanTay, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(giuChoCu);
        ArgumentException.ThrowIfNullOrWhiteSpace(dauVanTay);

        var bayGio = DateTimeOffsetMicroConverter.LamTron(thoiGian.GetUtcNow());
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        var soDong = await db.Set<IdempotencyEntry>()
            .Where(e => e.Id == giuChoCu.Id && e.TrangThai == TrangThaiIdempotency.DangXuLy && e.ThoiDiemTao == giuChoCu.ThoiDiemTao)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.DauVanTay, dauVanTay).SetProperty(e => e.ThoiDiemTao, bayGio), cancellationToken)
            .ConfigureAwait(false);
        return soDong == 1;
    }

    public async ValueTask HoanTatAsync(BanGhiIdempotency giuCho, PhanHoiIdempotency phanHoi, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(giuCho);
        ArgumentNullException.ThrowIfNull(phanHoi);

        var giaoDichSan = dbCuaScope.Database.CurrentTransaction;
        var giaoDich = giaoDichSan ?? await dbCuaScope.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var thanPhanHoi = phanHoi.CoBiMatTrongPhanHoi ? null : phanHoi.ThanPhanHoi;
            var soDong = await dbCuaScope.Set<IdempotencyEntry>()
                .Where(e => e.Id == giuCho.Id && e.TrangThai == TrangThaiIdempotency.DangXuLy)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(e => e.TrangThai, TrangThaiIdempotency.HoanTat)
                        .SetProperty(e => e.MaTrangThai, (int?)phanHoi.MaTrangThai)
                        .SetProperty(e => e.Location, phanHoi.Location)
                        .SetProperty(e => e.ETag, phanHoi.ETag)
                        .SetProperty(e => e.ThanPhanHoi, thanPhanHoi)
                        .SetProperty(e => e.CoBiMatTrongPhanHoi, phanHoi.CoBiMatTrongPhanHoi),
                    cancellationToken)
                .ConfigureAwait(false);
            if (soDong != 1)
            {
                throw new InvalidOperationException("Giu cho Idempotency-Key khong con o trang thai dang xu ly; khong hoan tat duoc.");
            }

            await giaoDich.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if (giaoDichSan is null)
            {
                await giaoDich.DisposeAsync().ConfigureAwait(false);
            }
        }
    }

    public async ValueTask XoaGiuChoAsync(BanGhiIdempotency giuCho, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(giuCho);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        _ = await db.Set<IdempotencyEntry>()
            .Where(e => e.Id == giuCho.Id && e.TrangThai == TrangThaiIdempotency.DangXuLy)
            .ExecuteDeleteAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private static BanGhiIdempotency Chuyen(IdempotencyEntry dong) => new(
        dong.Id,
        new KhoaIdempotency(dong.ChuTheId, dong.LoaiChuThe, dong.Khoa),
        dong.DauVanTay,
        dong.TrangThai,
        dong.MaTrangThai,
        dong.Location,
        dong.ETag,
        dong.ThanPhanHoi,
        dong.CoBiMatTrongPhanHoi,
        dong.ThoiDiemTao);
}
