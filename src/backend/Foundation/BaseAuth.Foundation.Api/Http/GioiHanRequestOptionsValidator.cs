using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>Kiem <see cref="GioiHanRequestOptions"/> luc khoi dong.</summary>
public sealed class GioiHanRequestOptionsValidator : IValidateOptions<GioiHanRequestOptions>
{
    public ValidateOptionsResult Validate(string? name, GioiHanRequestOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var loi = new List<string>();
        if (options.ThoiGianXuLyMacDinhGiay < 1)
        {
            loi.Add($"{GioiHanRequestOptions.TenSection}:ThoiGianXuLyMacDinhGiay phai lon hon 0.");
        }

        if (options.ThoiGianXuLyDaiHanGiay < options.ThoiGianXuLyMacDinhGiay)
        {
            loi.Add($"{GioiHanRequestOptions.TenSection}:ThoiGianXuLyDaiHanGiay khong duoc nho hon thoi gian mac dinh.");
        }

        if (options.ThoiGianBuGiuChoBoDoGiay < 0)
        {
            loi.Add($"{GioiHanRequestOptions.TenSection}:ThoiGianBuGiuChoBoDoGiay khong duoc am.");
        }

        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
