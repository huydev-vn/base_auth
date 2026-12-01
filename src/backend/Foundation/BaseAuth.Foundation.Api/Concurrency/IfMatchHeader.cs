using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Concurrency;

/// <summary>
/// Doc header <c>If-Match</c> theo API-14, API-15: chi nhan ETag manh dang <c>"&lt;so thap phan&gt;"</c> (token <c>xmin</c>). Thieu khi bat buoc, <c>*</c>, ETag yeu <c>W/"..."</c>, nhieu gia tri hoac sai
/// dinh dang deu la <c>428</c> <c>HeThong.ConcurrencyToken.KhongHopLe</c>. So khop gia tri xay ra trong cau <c>UPDATE</c> cua EF (<c>xmin</c> trong <c>WHERE</c>): <c>DbUpdateConcurrencyException</c> -> <c>412</c>.
/// </summary>
public static partial class IfMatchHeader
{
    /// <summary>Doc <c>If-Match</c>; <c>Loi</c> khac <see langword="null"/> thi phai tra loi do (khong goi handler).</summary>
    public static (uint? Token, LoiHeThong? Loi) Doc(HttpRequest request, bool batBuoc)
    {
        ArgumentNullException.ThrowIfNull(request);

        var giaTri = request.Headers[HttpHeaderNames.IfMatch];
        if (giaTri.Count == 0)
        {
            return batBuoc ? (null, HeThongErrors.ConcurrencyTokenKhongHopLe) : (null, null);
        }

        if (giaTri.Count == 1 && giaTri[0] is string chuoi
            && MauETagManh().Match(chuoi) is { Success: true } khop
            && uint.TryParse(khop.Groups["so"].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var token))
        {
            return (token, null);
        }

        return (null, HeThongErrors.ConcurrencyTokenKhongHopLe);
    }

    [GeneratedRegex("^\"(?<so>[0-9]{1,10})\"$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauETagManh();
}
