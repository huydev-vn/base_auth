using System.Text;
using System.Text.RegularExpressions;

namespace BaseAuth.Api.IntegrationTests.Security;

/// <summary>
/// Luat cookie (DT-KHAC-11, BM-PH-02) tren mot dong <c>Set-Cookie</c>: ten khop <c>^__Host-[a-z0-9]+-[a-z0-9.-]+$</c>, <c>&lt;maduan&gt;</c> dung, <c>&lt;ten&gt;</c> thuoc tap dong, thuoc tinh <c>Secure</c>,
/// <c>SameSite=Strict</c>, <c>Path=/</c>, khong <c>Domain</c>, <c>HttpOnly</c> (tru cookie CSRF), cookie <c>bff</c>/<c>csrf</c> khong <c>Expires</c>/<c>Max-Age</c>, moi cookie toi da 4 096 byte.
/// Tep nay duoc <c>BaseAuth.Bff.IntegrationTests</c> lien ket nguyen van de dung cung luat cho cookie cua Bff (GD4-BFF-01).
/// </summary>
internal static partial class LuatCookie
{
    /// <summary>
    /// <c>&lt;maduan&gt;</c> (DT-NET-10): <c>&lt;TenDuAn&gt;</c> viet thuong, lay tu doan dau cua ten assembly test (<c>BaseAuth.Api.IntegrationTests</c> -> <c>baseauth</c>); du an sinh tu template
    /// (<c>DuAnThu.Api.IntegrationTests</c>) tu duoc <c>duanthu</c>, khong phai sua tay. Tep nay cung duoc <c>BaseAuth.Bff.IntegrationTests</c> lien ket nen khong dua vao kieu cua host.
    /// </summary>
    public static string MaDuAn { get; } = LayMaDuAn();

    private const int KichThuocToiDaByte = 4096;

    /// <summary>Tap ten dong cua <c>&lt;ten&gt;</c> (DT-KHAC-11): handler OIDC duoc them hau to sau dau <c>.</c>.</summary>
    public static readonly IReadOnlySet<string> TenChoPhep = new HashSet<string>(StringComparer.Ordinal)
    {
        "bff", "csrf", "identity", "identity-mfa", "oidc-tuong-quan", "oidc-nonce",
    };

    private static readonly string[] TenCoHauTo = ["oidc-tuong-quan", "oidc-nonce"];

    private static string LayMaDuAn()
    {
        var tenAssembly = typeof(LuatCookie).Assembly.GetName().Name ?? throw new InvalidOperationException("Assembly test khong co ten.");
        var dauChamDau = tenAssembly.IndexOf('.', StringComparison.Ordinal);
        return (dauChamDau > 0 ? tenAssembly[..dauChamDau] : tenAssembly).ToLowerInvariant();
    }

    [GeneratedRegex(@"^__Host-[a-z0-9]+-[a-z0-9.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauTenCookie();

    /// <summary>Kiem mot dong <c>Set-Cookie</c>; tra danh sach vi pham (rong = hop le).</summary>
    public static IReadOnlyList<string> KiemTraSetCookie(string setCookie)
    {
        ArgumentNullException.ThrowIfNull(setCookie);

        var phan = setCookie.Split(';').Select(p => p.Trim()).Where(p => p.Length > 0).ToList();
        var capDau = phan.Count > 0 ? phan[0] : string.Empty;
        var dauBang = capDau.IndexOf('=', StringComparison.Ordinal);
        if (dauBang <= 0)
        {
            return [$"DT-KHAC-11: '{setCookie}': khong co cap ten=gia tri."];
        }

        var ten = capDau[..dauBang];
        var thuocTinh = phan.Skip(1).Select(p => p.Split('=', 2)).ToDictionary(p => p[0].Trim().ToUpperInvariant(), p => p.Length > 1 ? p[1].Trim() : string.Empty, StringComparer.Ordinal);
        if (!MauTenCookie().IsMatch(ten))
        {
            return [$"DT-KHAC-11: cookie {ten}: ten khong khop ^__Host-[a-z0-9]+-[a-z0-9.-]+$."];
        }

        var tienTo = $"__Host-{MaDuAn}-";
        if (!ten.StartsWith(tienTo, StringComparison.Ordinal))
        {
            return [$"DT-KHAC-11: cookie {ten}: phai bat dau bang {tienTo} (<maduan> = {MaDuAn})."];
        }

        var loi = new List<string>();
        var phanTen = ten[tienTo.Length..];
        var gocTen = phanTen.Contains('.', StringComparison.Ordinal) ? phanTen[..phanTen.IndexOf('.', StringComparison.Ordinal)] : phanTen;
        if (!TenChoPhep.Contains(gocTen))
        {
            loi.Add($"DT-KHAC-11: cookie {ten}: <ten> = {gocTen} ngoai tap dong {{{string.Join(", ", TenChoPhep)}}}.");
        }
        else if (!string.Equals(gocTen, phanTen, StringComparison.Ordinal) && !TenCoHauTo.Contains(gocTen, StringComparer.Ordinal))
        {
            loi.Add($"DT-KHAC-11: cookie {ten}: chi cookie cua handler OIDC moi co hau to sau dau '.'.");
        }

        loi.AddRange(KiemTraThuocTinh(ten, gocTen, thuocTinh));

        if (Encoding.UTF8.GetByteCount(capDau) > KichThuocToiDaByte)
        {
            loi.Add($"BM-PH-02: cookie {ten}: vuot {KichThuocToiDaByte} byte.");
        }

        return loi;
    }

    private static List<string> KiemTraThuocTinh(string ten, string gocTen, Dictionary<string, string> thuocTinh)
    {
        var loi = new List<string>();
        if (!thuocTinh.ContainsKey("SECURE"))
        {
            loi.Add($"BM-PH-02: cookie {ten}: thieu Secure.");
        }

        if (!thuocTinh.TryGetValue("SAMESITE", out var sameSite) || !string.Equals(sameSite, "Strict", StringComparison.OrdinalIgnoreCase))
        {
            loi.Add($"BM-PH-02: cookie {ten}: SameSite phai la Strict.");
        }

        if (!thuocTinh.TryGetValue("PATH", out var duongDan) || !string.Equals(duongDan, "/", StringComparison.Ordinal))
        {
            loi.Add($"BM-PH-02: cookie {ten}: Path phai la /.");
        }

        if (thuocTinh.ContainsKey("DOMAIN"))
        {
            loi.Add($"BM-PH-02: cookie {ten}: khong duoc co Domain.");
        }

        var laCsrf = string.Equals(gocTen, "csrf", StringComparison.Ordinal);
        if (laCsrf == thuocTinh.ContainsKey("HTTPONLY"))
        {
            loi.Add(laCsrf ? $"BM-PH-02: cookie {ten}: cookie CSRF khong duoc HttpOnly (Angular doc)." : $"BM-PH-02: cookie {ten}: thieu HttpOnly.");
        }

        if (gocTen is "bff" or "csrf" && (thuocTinh.ContainsKey("EXPIRES") || thuocTinh.ContainsKey("MAX-AGE")))
        {
            loi.Add($"BM-PH-02: cookie {ten}: khong Expires/Max-Age (khong co ghi nho dang nhap).");
        }

        return loi;
    }
}
