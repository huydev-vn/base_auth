using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Mot chung thu PEM cua <see cref="KeyRingOptions"/>: tep chung thu va tep khoa rieng (bo trong khi khoa rieng nam cung tep chung thu).</summary>
public sealed class KeyRingCertificateOptions
{
    public string? TepCertificate { get; set; }

    public string? TepPrivateKey { get; set; }

    /// <summary>Nap chung thu kem khoa rieng tu tep PEM (<see cref="X509Certificate2.CreateFromPemFile"/>); thieu tep hoac sai dinh dang thi nem loi.</summary>
    public X509Certificate2 Tai()
    {
        if (string.IsNullOrWhiteSpace(TepCertificate))
        {
            throw new InvalidOperationException($"{KeyRingOptions.TenSection}: thieu duong dan {nameof(TepCertificate)}.");
        }

        return X509Certificate2.CreateFromPemFile(TepCertificate, string.IsNullOrWhiteSpace(TepPrivateKey) ? null : TepPrivateKey);
    }

    /// <summary>
    /// Loi cua chung thu theo ADR-0023 QD 1 (RSA &gt;= 3 072 bit, co khoa rieng; con han tai <paramref name="thoiDiem"/> khi <paramref name="kiemThoiHan"/> — chung thu cu chi de
    /// giai ma nen khong kiem han); <see langword="null"/> khi dat.
    /// </summary>
    public static string? KiemTra(X509Certificate2 certificate, DateTimeOffset thoiDiem, bool kiemThoiHan)
    {
        ArgumentNullException.ThrowIfNull(certificate);

        using var rsa = certificate.GetRSAPublicKey();
        if (rsa is null || rsa.KeySize < KeyRingOptions.DoDaiRsaToiThieu)
        {
            return $"chung thu {certificate.Thumbprint} khong phai RSA >= {KeyRingOptions.DoDaiRsaToiThieu} bit";
        }

        if (!certificate.HasPrivateKey)
        {
            return $"chung thu {certificate.Thumbprint} thieu khoa rieng";
        }

        if (kiemThoiHan && (certificate.NotAfter.ToUniversalTime() <= thoiDiem.UtcDateTime || certificate.NotBefore.ToUniversalTime() > thoiDiem.UtcDateTime))
        {
            return $"chung thu {certificate.Thumbprint} ngoai thoi han hieu luc";
        }

        return null;
    }

    /// <summary>Nap va kiem tra; loi nap tra thong diep thay vi nem (dung cho validator Options).</summary>
    internal string? NapVaKiemTra(DateTimeOffset thoiDiem, bool kiemThoiHan)
    {
        try
        {
            using var certificate = Tai();
            return KiemTra(certificate, thoiDiem, kiemThoiHan);
        }
        catch (CryptographicException ex)
        {
            return $"khong nap duoc chung thu {TepCertificate}: {ex.Message}";
        }
        catch (IOException ex)
        {
            return $"khong doc duoc tep chung thu {TepCertificate}: {ex.Message}";
        }
    }
}
