using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Security;

/// <summary>
/// Kiem <see cref="SecurityHeadersOptions"/> luc khoi dong (BM-HDR-01, KTB-HOST-02 buoc 3, BM-CHUNG-03): ngoai <c>Development</c> thi HSTS bat buoc bat va <c>Content-Security-Policy</c>
/// phai giu <c>default-src 'none'</c> va <c>frame-ancestors 'none'</c>; cau hinh ha chuan thi host khong chay (that bai thi dong).
/// </summary>
public sealed class SecurityHeadersOptionsValidator(IHostEnvironment moiTruong) : IValidateOptions<SecurityHeadersOptions>
{
    private static readonly string[] ChiThiCspBatBuoc = ["default-src 'none'", "frame-ancestors 'none'"];

    public ValidateOptionsResult Validate(string? name, SecurityHeadersOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (moiTruong.IsDevelopment())
        {
            return ValidateOptionsResult.Success;
        }

        var loi = new List<string>();
        if (!options.BatHsts)
        {
            loi.Add($"{SecurityHeadersOptions.TenSection}:BatHsts phai la true ngoai moi truong Development (BM-HDR-01).");
        }

        var chiThi = options.ContentSecurityPolicy.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var batBuoc in ChiThiCspBatBuoc)
        {
            if (!chiThi.Contains(batBuoc, StringComparer.OrdinalIgnoreCase))
            {
                loi.Add($"{SecurityHeadersOptions.TenSection}:ContentSecurityPolicy phai chua chi thi {batBuoc} ngoai moi truong Development (BM-HDR-01).");
            }
        }

        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
