using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Kiem tra chung thu bao ve key ring luc khoi dong (ADR-0023 QD 1, 2, 8; BM-CHUNG-03): ngoai Development bat buoc <see cref="KeyRingOptions.CertificateHienHanh"/> nap duoc,
/// RSA &gt;= 3 072 bit, co khoa rieng, con han, va cam <see cref="KeyRingOptions.ChoPhepKhongBaoVeKey"/>; Development khong co chung thu thi phai bat tuong minh co do.
/// Chung thu cu phai nap duoc va dat do dai khoa (khong kiem han). Moi truong khong xac dinh duoc coi la khong phai Development. Sai thi host dung.
/// </summary>
public sealed class KeyRingOptionsValidator(IServiceProvider dichVu, TimeProvider thoiGian) : IValidateOptions<KeyRingOptions>
{
    public ValidateOptionsResult Validate(string? name, KeyRingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var laDevelopment = dichVu.GetService(typeof(IHostEnvironment)) is IHostEnvironment moiTruong && moiTruong.IsDevelopment();
        var thoiDiem = thoiGian.GetUtcNow();
        var loi = new List<string>();

        if (options.ChoPhepKhongBaoVeKey && !laDevelopment)
        {
            loi.Add($"{KeyRingOptions.TenSection}:{nameof(KeyRingOptions.ChoPhepKhongBaoVeKey)} chi duoc bat o Development (ADR-0023 QD 2).");
        }

        if (options.CertificateHienHanh is null || string.IsNullOrWhiteSpace(options.CertificateHienHanh.TepCertificate))
        {
            if (!laDevelopment || !options.ChoPhepKhongBaoVeKey)
            {
                loi.Add($"{KeyRingOptions.TenSection}:{nameof(KeyRingOptions.CertificateHienHanh)} bat buoc (chung thu bao ve key ring, ADR-0023 QD 2).");
            }
        }
        else
        {
            var loiHienHanh = options.CertificateHienHanh.NapVaKiemTra(thoiDiem, kiemThoiHan: true);
            if (loiHienHanh is not null)
            {
                loi.Add($"{KeyRingOptions.TenSection}:{nameof(KeyRingOptions.CertificateHienHanh)}: {loiHienHanh} (ADR-0023 QD 1).");
            }
        }

        foreach (var cu in options.DanhSachCertificateCu)
        {
            var loiCu = cu.NapVaKiemTra(thoiDiem, kiemThoiHan: false);
            if (loiCu is not null)
            {
                loi.Add($"{KeyRingOptions.TenSection}:{nameof(KeyRingOptions.DanhSachCertificateCu)}: {loiCu} (ADR-0023 QD 1, 6).");
            }
        }

        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
