namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Trang thai khoa ma hoa truong (ADR-0023 QD 4; tu dien <c>TrangThaiFieldEncryptionKey</c>).</summary>
public enum TrangThaiFieldEncryptionKey
{
    /// <summary>Khoa dung de ma hoa moi; tai moi thoi diem dung mot khoa.</summary>
    DangDung = 1,

    /// <summary>Chi de giai ma du lieu cu sau khi xoay khoa.</summary>
    NgungDung = 2,

    /// <summary>Da xoa vat lieu khoa; ban ma mang khoa nay giai ma bao loi.</summary>
    DaThuHoi = 3,
}
