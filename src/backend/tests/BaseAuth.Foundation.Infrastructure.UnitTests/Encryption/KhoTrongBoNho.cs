using BaseAuth.Foundation.Infrastructure.Encryption;

namespace BaseAuth.Foundation.Infrastructure.UnitTests.Encryption;

/// <summary>Kho khoa ma hoa truong trong bo nho chi cho unit test (ban that tren PostgreSQL o <c>BaseAuth.Api.IntegrationTests</c>).</summary>
internal sealed class KhoTrongBoNho : IFieldEncryptionKeyStore
{
    public List<FieldEncryptionKey> DanhSach { get; } = [];

    public IReadOnlyList<FieldEncryptionKey> LayDanhSach() => [.. DanhSach];

    public async Task<int?> TaoKeyDauTienAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken) =>
        DanhSach.Any(k => k.TrangThai == TrangThaiFieldEncryptionKey.DangDung)
            ? null
            : await TaoAsync(keyDaBaoVe, thoiDiemTao, cancellationToken).ConfigureAwait(false);

    public Task<int> TaoAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken)
    {
        var phienBan = DanhSach.Count == 0 ? 1 : DanhSach.Max(k => k.PhienBan) + 1;
        for (var i = 0; i < DanhSach.Count; i++)
        {
            if (DanhSach[i].TrangThai == TrangThaiFieldEncryptionKey.DangDung)
            {
                DanhSach[i] = Doi(DanhSach[i], TrangThaiFieldEncryptionKey.NgungDung, DanhSach[i].KeyDaBaoVe, null);
            }
        }

        DanhSach.Add(new FieldEncryptionKey(Guid.CreateVersion7(thoiDiemTao), phienBan, TrangThaiFieldEncryptionKey.DangDung, keyDaBaoVe, thoiDiemTao, null));
        return Task.FromResult(phienBan);
    }

    public Task CapNhatKeyDaBaoVeAsync(int phienBan, byte[] keyDaBaoVe, CancellationToken cancellationToken)
    {
        var i = DanhSach.FindIndex(k => k.PhienBan == phienBan);
        DanhSach[i] = Doi(DanhSach[i], DanhSach[i].TrangThai, keyDaBaoVe, null);
        return Task.CompletedTask;
    }

    public Task<bool> ThuHoiAsync(int phienBan, DateTimeOffset thoiDiemThuHoi, CancellationToken cancellationToken)
    {
        var i = DanhSach.FindIndex(k => k.PhienBan == phienBan && k.TrangThai == TrangThaiFieldEncryptionKey.NgungDung);
        if (i < 0)
        {
            return Task.FromResult(false);
        }

        DanhSach[i] = Doi(DanhSach[i], TrangThaiFieldEncryptionKey.DaThuHoi, [], thoiDiemThuHoi);
        return Task.FromResult(true);
    }

    private static FieldEncryptionKey Doi(FieldEncryptionKey cu, TrangThaiFieldEncryptionKey trangThai, byte[] key, DateTimeOffset? thuHoi) =>
        new(cu.Id, cu.PhienBan, trangThai, key, cu.ThoiDiemTao, thuHoi);
}
