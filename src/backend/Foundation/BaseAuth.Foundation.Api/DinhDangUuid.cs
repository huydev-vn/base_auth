using System.Text.RegularExpressions;

namespace BaseAuth.Foundation.Api;

/// <summary>UUID chu thuong 36 ky tu <c>^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$</c> (API-13 muc 1): dung cho <c>Idempotency-Key</c> va <c>X-Correlation-Id</c> (API-17).</summary>
public static partial class DinhDangUuid
{
    public static bool LaHopLe(string? giaTri) => giaTri is not null && Mau().IsMatch(giaTri);

    [GeneratedRegex("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Mau();
}
