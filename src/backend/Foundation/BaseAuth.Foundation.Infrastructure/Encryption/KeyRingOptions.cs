namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Chung thu bao ve key ring Data Protection cua Api (ADR-0023 QD 1, 2, 6, 8): section <c>Foundation:KeyRing</c>. Tep PEM (chung thu va khoa rieng) mount tu Docker secret
/// <c>/run/secrets/&lt;ten&gt;</c>; cau hinh chi chua duong dan, khong chua khoa hay mat khau. <see cref="CertificateHienHanh"/> ma hoa khoa moi; <see cref="DanhSachCertificateCu"/>
/// chi de giai ma khoa tao duoi chung thu cu (xoay chung thu). Ngoai Development bat buoc co chung thu RSA &gt;= 3 072 bit con han.
/// </summary>
public sealed class KeyRingOptions
{
    /// <summary>Duong dan section trong cau hinh.</summary>
    public const string TenSection = "Foundation:KeyRing";

    /// <summary>Do dai khoa RSA toi thieu cua chung thu bao ve key ring (ADR-0023 QD 1).</summary>
    public const int DoDaiRsaToiThieu = 3072;

    public KeyRingCertificateOptions? CertificateHienHanh { get; set; }

    public IList<KeyRingCertificateOptions> DanhSachCertificateCu { get; } = [];

    /// <summary>
    /// Chi Development: cho phep luu key ring khong ma hoa khi chua co chung thu (ADR-0023 QD 2 cam ngoai Development). Mac dinh <c>false</c>; ngoai Development dat <c>true</c> la loi.
    /// </summary>
    public bool ChoPhepKhongBaoVeKey { get; set; }
}
