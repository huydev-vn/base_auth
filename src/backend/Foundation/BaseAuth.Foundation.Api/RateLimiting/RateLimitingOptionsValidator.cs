using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>Kiem <see cref="RateLimitingOptions"/> luc khoi dong: moi gioi han duong, cua so khong qua mot ngay.</summary>
public sealed class RateLimitingOptionsValidator : IValidateOptions<RateLimitingOptions>
{
    private const int CuaSoToiDaGiay = 86_400;

    public ValidateOptionsResult Validate(string? name, RateLimitingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var loi = new List<string>();
        KiemGioiHan(loi, nameof(options.TheoDiaChiIp), options.TheoDiaChiIp);
        KiemGioiHan(loi, nameof(options.TheoChuThe), options.TheoChuThe);
        KiemChinhSach(loi, nameof(options.DangNhap), options.DangNhap);
        KiemChinhSach(loi, nameof(options.QuenMatKhau), options.QuenMatKhau);
        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }

    private static void KiemChinhSach(List<string> loi, string ten, ChinhSachDinhDanhNhapOptions chinhSach)
    {
        KiemGioiHan(loi, ten + ":TheoDiaChiIp", chinhSach.TheoDiaChiIp);
        KiemGioiHan(loi, ten + ":TheoDinhDanh", chinhSach.TheoDinhDanh);
        if (string.IsNullOrWhiteSpace(chinhSach.TenTruongJson))
        {
            loi.Add($"{RateLimitingOptions.TenSection}:{ten}:TenTruongJson khong duoc rong.");
        }
    }

    private static void KiemGioiHan(List<string> loi, string ten, GioiHanRateLimit gioiHan)
    {
        if (gioiHan.SoYeuCauToiDa < 1)
        {
            loi.Add($"{RateLimitingOptions.TenSection}:{ten}:SoYeuCauToiDa phai lon hon 0.");
        }

        if (gioiHan.CuaSoGiay is < 1 or > CuaSoToiDaGiay)
        {
            loi.Add($"{RateLimitingOptions.TenSection}:{ten}:CuaSoGiay phai trong khoang 1..{CuaSoToiDaGiay}.");
        }
    }
}
