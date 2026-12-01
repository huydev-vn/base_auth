using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Cai dat EF Core cua <see cref="IFieldEncryptionKeyStore"/> tren <typeparamref name="TContext"/> (<c>DinhDanhDbContext</c>); moi thao tac mot scope DI rieng.</summary>
/// <typeparam name="TContext"><c>DbContext</c> co bang <c>field_encryption_key</c>.</typeparam>
public sealed class FieldEncryptionKeyStore<TContext>(IServiceScopeFactory scopeFactory) : IFieldEncryptionKeyStore
    where TContext : ModuleDbContext
{
    public IReadOnlyList<FieldEncryptionKey> LayDanhSach()
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        return db.Set<FieldEncryptionKey>().AsNoTracking().OrderBy(k => k.PhienBan).ToList();
    }

    public async Task<int> TaoAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keyDaBaoVe);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        var giaoDich = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using var giaoDichDung = giaoDich.ConfigureAwait(false);

        var phienBanLonNhat = await db.Set<FieldEncryptionKey>().MaxAsync(k => (int?)k.PhienBan, cancellationToken).ConfigureAwait(false) ?? 0;
        _ = await db.Set<FieldEncryptionKey>()
            .Where(k => k.TrangThai == TrangThaiFieldEncryptionKey.DangDung)
            .ExecuteUpdateAsync(cot => cot.SetProperty(k => k.TrangThai, TrangThaiFieldEncryptionKey.NgungDung), cancellationToken)
            .ConfigureAwait(false);

        var phienBanMoi = phienBanLonNhat + 1;
        _ = db.Add(new FieldEncryptionKey(Guid.CreateVersion7(thoiDiemTao), phienBanMoi, TrangThaiFieldEncryptionKey.DangDung, keyDaBaoVe, thoiDiemTao, null));
        _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await giaoDich.CommitAsync(cancellationToken).ConfigureAwait(false);
        return phienBanMoi;
    }

    public async Task CapNhatKeyDaBaoVeAsync(int phienBan, byte[] keyDaBaoVe, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keyDaBaoVe);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        _ = await db.Set<FieldEncryptionKey>()
            .Where(k => k.PhienBan == phienBan && k.TrangThai != TrangThaiFieldEncryptionKey.DaThuHoi)
            .ExecuteUpdateAsync(cot => cot.SetProperty(k => k.KeyDaBaoVe, keyDaBaoVe), cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<bool> ThuHoiAsync(int phienBan, DateTimeOffset thoiDiemThuHoi, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        var soDong = await db.Set<FieldEncryptionKey>()
            .Where(k => k.PhienBan == phienBan && k.TrangThai == TrangThaiFieldEncryptionKey.NgungDung)
            .ExecuteUpdateAsync(
                cot => cot
                    .SetProperty(k => k.TrangThai, TrangThaiFieldEncryptionKey.DaThuHoi)
                    .SetProperty(k => k.KeyDaBaoVe, Array.Empty<byte>())
                    .SetProperty(k => k.ThoiDiemThuHoi, thoiDiemThuHoi),
                cancellationToken)
            .ConfigureAwait(false);
        return soDong == 1;
    }
}
