using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Infrastructure.Caching;

/// <summary>
/// Thieu <c>ConnectionStrings:valkey</c> thi chi con L1, nhieu ban sao khong lan truyen <c>RemoveByTagAsync</c> nen cache quyen han co the cu giua cac ban sao. Ngoai Development
/// thi dung host luc khoi dong (BM-CHUNG-03, BM-CHUNG-04: that bai thi dong, khong duong tat theo moi truong); Development duoc chay L1-only. Moi truong khong xac dinh duoc
/// coi la khong phai Development.
/// </summary>
public sealed class BoNhoDemOptionsValidator(IServiceProvider dichVu) : IValidateOptions<BoNhoDemOptions>
{
    public ValidateOptionsResult Validate(string? name, BoNhoDemOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!string.IsNullOrWhiteSpace(options.ChuoiKetNoiValkey))
        {
            return ValidateOptionsResult.Success;
        }

        var laDevelopment = dichVu.GetService(typeof(IHostEnvironment)) is IHostEnvironment moiTruong && moiTruong.IsDevelopment();
        return laDevelopment
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail("ConnectionStrings:valkey bat buoc ngoai Development (HybridCache L2; chi L1 thi RemoveByTagAsync khong lan truyen giua cac ban sao, BM-CHUNG-03).");
    }
}
