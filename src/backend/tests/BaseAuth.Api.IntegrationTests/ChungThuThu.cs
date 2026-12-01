using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Sinh chung thu RSA tu ky va ghi tep PEM (chung thu, khoa rieng) vao thu muc tam cua test; mo phong Docker secret mount (ADR-0023 QD 8). Khong co chung thu mau nao trong repo.
/// </summary>
public sealed class ChungThuThu : IDisposable
{
    private ChungThuThu(string thuMuc) => ThuMuc = thuMuc;

    public string ThuMuc { get; }

    public static ChungThuThu TaoThuMuc()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "baseauth-key-ring-" + Path.GetRandomFileName());
        _ = Directory.CreateDirectory(thuMuc);
        return new ChungThuThu(thuMuc);
    }

    /// <summary>Ghi chung thu moi; tra (duong dan tep chung thu, duong dan tep khoa rieng).</summary>
    public (string TepCertificate, string TepPrivateKey) Tao(string ten, int doDaiRsa = 3072, DateTimeOffset? tu = null, DateTimeOffset? den = null)
    {
        using var rsa = RSA.Create(doDaiRsa);
        var yeuCau = new CertificateRequest($"CN=baseauth-key-ring-{ten}", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var batDau = tu ?? TimeProvider.System.GetUtcNow().AddDays(-1);
        var ketThuc = den ?? TimeProvider.System.GetUtcNow().AddDays(365);
        using var chungThu = yeuCau.CreateSelfSigned(batDau, ketThuc);

        var tepCertificate = Path.Combine(ThuMuc, ten + ".crt.pem");
        var tepPrivateKey = Path.Combine(ThuMuc, ten + ".key.pem");
        File.WriteAllText(tepCertificate, chungThu.ExportCertificatePem());
        File.WriteAllText(tepPrivateKey, rsa.ExportPkcs8PrivateKeyPem());
        return (tepCertificate, tepPrivateKey);
    }

    /// <summary>Cau hinh <c>Foundation:KeyRing</c> tro toi chung thu hien hanh va cac chung thu cu.</summary>
    public static IDictionary<string, string?> CauHinh((string TepCertificate, string TepPrivateKey) hienHanh, params (string TepCertificate, string TepPrivateKey)[] cu)
    {
        var cauHinh = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["Foundation:KeyRing:CertificateHienHanh:TepCertificate"] = hienHanh.TepCertificate,
            ["Foundation:KeyRing:CertificateHienHanh:TepPrivateKey"] = hienHanh.TepPrivateKey,
        };
        for (var i = 0; i < cu.Length; i++)
        {
            cauHinh[$"Foundation:KeyRing:DanhSachCertificateCu:{i}:TepCertificate"] = cu[i].TepCertificate;
            cauHinh[$"Foundation:KeyRing:DanhSachCertificateCu:{i}:TepPrivateKey"] = cu[i].TepPrivateKey;
        }

        return cauHinh;
    }

    public void Dispose() => Directory.Delete(ThuMuc, recursive: true);
}
