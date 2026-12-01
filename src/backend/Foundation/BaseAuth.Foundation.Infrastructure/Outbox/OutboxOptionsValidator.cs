using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>Kiem tra <see cref="OutboxOptions"/> luc khoi dong (KTB-OB-03 muc 5): T &gt;= 60 giay va moi gia tri duong; sai thi host khong khoi dong.</summary>
public sealed class OutboxOptionsValidator : IValidateOptions<OutboxOptions>
{
    public ValidateOptionsResult Validate(string? name, OutboxOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var loi = new List<string>();
        if (options.ThoiGianThueGiay < OutboxOptions.ThoiGianThueToiThieuGiay)
        {
            loi.Add($"{OutboxOptions.TenSection}:ThoiGianThueGiay phai >= {OutboxOptions.ThoiGianThueToiThieuGiay}.");
        }

        if (options.SoBanGhiMoiLo < 1)
        {
            loi.Add($"{OutboxOptions.TenSection}:SoBanGhiMoiLo phai >= 1.");
        }

        if (options.ChuKyQuetGiay < 1)
        {
            loi.Add($"{OutboxOptions.TenSection}:ChuKyQuetGiay phai >= 1.");
        }

        if (options.NguongThuLai < 1)
        {
            loi.Add($"{OutboxOptions.TenSection}:NguongThuLai phai >= 1.");
        }

        if (options.CoSoBackoffGiay < 1 || options.TranBackoffGiay < options.CoSoBackoffGiay)
        {
            loi.Add($"{OutboxOptions.TenSection}:CoSoBackoffGiay phai >= 1 va TranBackoffGiay phai >= CoSoBackoffGiay.");
        }

        return loi.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
