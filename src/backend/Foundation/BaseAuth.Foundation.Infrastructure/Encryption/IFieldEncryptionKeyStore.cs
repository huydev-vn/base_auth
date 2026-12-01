namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Kho bang <c>field_encryption_key</c> cua <see cref="FieldEncryptionKeyRing"/>; cai dat EF Core la <see cref="FieldEncryptionKeyStore{TContext}"/>.</summary>
public interface IFieldEncryptionKeyStore
{
    /// <summary>Moi dong khoa (dong bo: duong giai ma trong converter EF Core la dong bo).</summary>
    IReadOnlyList<FieldEncryptionKey> LayDanhSach();

    /// <summary>
    /// Trong mot giao dich giu khoa tuan tu hoa (moi ban sao dung chung): khoa <c>DangDung</c> hien tai (neu co) chuyen <c>NgungDung</c>, them khoa moi <c>DangDung</c> voi phien ban
    /// lon nhat + 1. Tra phien ban moi. Hai lan goi dong thoi chay lan luot, khong bao gio co hai khoa dang dung.
    /// </summary>
    Task<int> TaoAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken);

    /// <summary>
    /// Nhu <see cref="TaoAsync"/> nhung chi tao khi chua co khoa <c>DangDung</c> nao (kiem trong cung giao dich, sau khi giu khoa tuan tu hoa); da co thi tra <see langword="null"/>
    /// va khong doi gi. Dung cho khoi tao luc khoi dong khi nhieu ban sao Api khoi dong cung luc.
    /// </summary>
    Task<int?> TaoKeyDauTienAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken);

    /// <summary>Ghi lai vat lieu khoa da boc (sau khi boc lai bang khoa Data Protection moi). Khoa da thu hoi thi khong doi.</summary>
    Task CapNhatKeyDaBaoVeAsync(int phienBan, byte[] keyDaBaoVe, CancellationToken cancellationToken);

    /// <summary>Thu hoi khoa <c>NgungDung</c> <paramref name="phienBan"/>: trang thai <c>DaThuHoi</c>, xoa vat lieu khoa. Tra <see langword="false"/> neu khong co khoa <c>NgungDung</c> nao nhu vay.</summary>
    Task<bool> ThuHoiAsync(int phienBan, DateTimeOffset thoiDiemThuHoi, CancellationToken cancellationToken);
}
