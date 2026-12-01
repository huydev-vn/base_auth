namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Dong bang <c>field_encryption_key</c> (ADR-0023 QD 4): <see cref="PhienBan"/> la <c>kid</c> ghi trong ban ma; <see cref="KeyDaBaoVe"/> la khoa AES-256 da boc bang Data Protection,
/// khong bao gio luu ban ro. Bang nam trong schema cua <c>DbContext</c> goi <see cref="FieldEncryptionModelBuilderExtensions.ApplyFieldEncryptionKeyConfiguration"/> (<c>dinh_danh</c>).
/// </summary>
public sealed class FieldEncryptionKey
{
    public FieldEncryptionKey(Guid id, int phienBan, TrangThaiFieldEncryptionKey trangThai, byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, DateTimeOffset? thoiDiemThuHoi)
    {
        ArgumentNullException.ThrowIfNull(keyDaBaoVe);
        Id = id;
        PhienBan = phienBan;
        TrangThai = trangThai;
        KeyDaBaoVe = keyDaBaoVe;
        ThoiDiemTao = thoiDiemTao;
        ThoiDiemThuHoi = thoiDiemThuHoi;
    }

    public Guid Id { get; private set; }

    public int PhienBan { get; private set; }

    public TrangThaiFieldEncryptionKey TrangThai { get; private set; }

    public byte[] KeyDaBaoVe { get; private set; }

    public DateTimeOffset ThoiDiemTao { get; private set; }

    public DateTimeOffset? ThoiDiemThuHoi { get; private set; }
}
