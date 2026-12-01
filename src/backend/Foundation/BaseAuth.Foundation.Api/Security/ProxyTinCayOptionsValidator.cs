using System.Net;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Security;

/// <summary>Kiem <see cref="ProxyTinCayOptions"/> luc khoi dong: dia chi/CIDR sai thi host khong chay (that bai thi dong, BM-CHUNG-03).</summary>
public sealed class ProxyTinCayOptionsValidator : IValidateOptions<ProxyTinCayOptions>
{
    public ValidateOptionsResult Validate(string? name, ProxyTinCayOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var loi = new List<string>();
        if (options.SoProxyToiDa is < 1 or > 10)
        {
            loi.Add($"{ProxyTinCayOptions.TenSection}:SoProxyToiDa phai trong khoang 1..10.");
        }

        if (options.DanhSachDiaChi.Any(d => !IPAddress.TryParse(d, out _)))
        {
            loi.Add($"{ProxyTinCayOptions.TenSection}:DanhSachDiaChi chua dia chi IP khong hop le.");
        }

        if (options.DanhSachDaiMang.Any(d => !IPNetwork.TryParse(d, out _)))
        {
            loi.Add($"{ProxyTinCayOptions.TenSection}:DanhSachDaiMang chua dai CIDR khong hop le.");
        }

        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
