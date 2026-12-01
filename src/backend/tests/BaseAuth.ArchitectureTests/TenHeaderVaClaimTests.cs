using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// DT-API-06, API-16 (<c>Idempotency-Replayed</c> theo CH-27 (A)), DT-KHAC-10: ten header do ung dung doc/ghi chi khai bao trong <c>HttpHeaderNames</c> (tieng Anh, khong header tieng Viet);
/// claim tuy bien trong <c>ClaimNames</c> theo snake_case. Doc nguon, khong tham chieu assembly.
/// </summary>
public sealed partial class TenHeaderVaClaimTests
{
    private const string TepHeader = "src/backend/Foundation/BaseAuth.Foundation.Api/Http/HttpHeaderNames.cs";

    private const string TepClaim = "src/backend/Foundation/BaseAuth.Foundation.Application/Authorization/ClaimNames.cs";

    /// <summary>Header bat buoc theo API-16 va DT-API-06 (phai co hang so tuong ung).</summary>
    private static readonly string[] HeaderBatBuoc =
    [
        "X-Correlation-Id", "Idempotency-Key", "Idempotency-Replayed", "If-Match", "ETag", "Location", "Cache-Control", "Retry-After", "Deprecation", "Sunset", "X-CSRF-TOKEN",
    ];

    /// <summary>
    /// Danh sach ten header tieng Anh duoc phep (API-16, BM-HDR-01, BM-TQ-07, KTB-HOST-02). Them header moi la mot quyet dinh co chu dich: sua danh sach nay cung luc voi
    /// <c>HttpHeaderNames</c>; ten khong co trong danh sach (vi du header tieng Viet) lam test do.
    /// </summary>
    private static readonly HashSet<string> HeaderChoPhep = new(StringComparer.OrdinalIgnoreCase)
    {
        "X-Correlation-Id", "Idempotency-Key", "Idempotency-Replayed", "If-Match", "ETag", "Location", "Cache-Control", "Retry-After", "Deprecation", "Sunset", "WWW-Authenticate",
        "X-CSRF-TOKEN", "X-Forwarded-For", "Strict-Transport-Security", "X-Content-Type-Options", "Referrer-Policy", "Permissions-Policy", "Cross-Origin-Opener-Policy",
        "Cross-Origin-Resource-Policy", "Content-Security-Policy", "Server", "X-Powered-By",
    };

    private static string DocTep(string duongDanTuGoc) => File.ReadAllText(Path.Combine(ThuMucRepo.Goc, duongDanTuGoc.Replace('/', Path.DirectorySeparatorChar)));

    [Fact]
    public void HttpHeaderNames_KhiDocHangSo_ChuaDuHeaderBatBuocVaChiTenTiengAnhChoPhep()
    {
        var giaTri = LayGiaTriHangSo(DocTep(TepHeader));

        foreach (var batBuoc in HeaderBatBuoc)
        {
            Co(giaTri, batBuoc).ShouldBeTrue($"HttpHeaderNames thieu header {batBuoc} (API-16, DT-API-06, CH-27 (A)).");
        }

        giaTri.Where(ten => !HeaderChoPhep.Contains(ten)).ShouldBeEmpty("Header ngoai danh sach tieng Anh duoc phep (DT-API-06 cam header tieng Viet).");
        giaTri.Where(ten => !MauTenHeader().IsMatch(ten)).ShouldBeEmpty("Ten header phai la token ASCII phan cach bang dau gach noi.");
    }

    [Fact]
    public void MaNguon_KhiQuetLiteralHeader_ChiKhaiBaoTrongHttpHeaderNames()
    {
        var tenHeader = LayGiaTriHangSo(DocTep(TepHeader));
        var tepHeader = Path.GetFullPath(Path.Combine(ThuMucRepo.Goc, TepHeader.Replace('/', Path.DirectorySeparatorChar)));
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs").Where(tep => !ThuMucRepo.NamTrongTests(tep) && !string.Equals(Path.GetFullPath(tep), tepHeader, StringComparison.OrdinalIgnoreCase)))
        {
            viPham.AddRange(TimLiteralHeader(File.ReadAllLines(tep), tep, tenHeader));
        }

        viPham.ShouldBeEmpty("Literal ten header chi duoc khai bao trong HttpHeaderNames (API-16, DT-API-06); dung HttpHeaderNames.<Ten>.");
    }

    [Theory]
    [InlineData("var x = \"X-Correlation-Id\";", true)]
    [InlineData("headers[\"idempotency-replayed\"] = \"true\";", true)]
    [InlineData("headers[HttpHeaderNames.IfMatch] = v;", false)]
    [InlineData("/// <c>Location</c> da luu", false)]
    [InlineData("// \"ETag\" trong chu thich", false)]
    [InlineData("var y = \"Locations\";", false)]
    [InlineData("b.Property<string>(\"location\");", false)]
    [InlineData("Response.Headers[\"Location\"] = u;", true)]
    public void TimLiteralHeader_KhiGapDongMau_PhatHienDung(string dong, bool coViPham)
    {
        TimLiteralHeader([dong], "mau.cs", ["X-Correlation-Id", "Idempotency-Replayed", "If-Match", "ETag", "Location"]).Any().ShouldBe(coViPham);
    }

    [Fact]
    public void ClaimNames_KhiDocHangSo_MoiTenClaimTuyBienLaSnakeCase()
    {
        var giaTri = LayGiaTriHangSo(DocTep(TepClaim));

        giaTri.ShouldNotBeEmpty();
        giaTri.Where(ten => !MauClaimSnakeCase().IsMatch(ten)).ShouldBeEmpty("DT-KHAC-10: claim snake_case ^[a-z][a-z0-9_]*$ (claim chuan giu ten chuan nhung cung khop mau).");
        Co(giaTri, "loai_chu_the").ShouldBeTrue();
        Co(giaTri, "don_vi_id").ShouldBeTrue();
        Co(giaTri, "tien_to_api_key").ShouldBeTrue();
    }

    [Theory]
    [InlineData("don_vi_id", true)]
    [InlineData("sub", true)]
    [InlineData("donViId", false)]
    [InlineData("Don_Vi", false)]
    [InlineData("_don_vi", false)]
    [InlineData("đơn_vị", false)]
    public void MauClaimSnakeCase_KhiGapTen_KhopDungDtKhac10(string ten, bool hopLe)
    {
        MauClaimSnakeCase().IsMatch(ten).ShouldBe(hopLe);
    }

    /// <summary>
    /// Header nhieu tu (co dau gach noi) so khop khong phan biet hoa thuong (HTTP khong phan biet hoa thuong); header mot tu (<c>ETag</c>, <c>Location</c>, <c>Server</c>) chi so khop dung chu
    /// vi dang chu thuong trung ten cot CSDL hoac tai nguyen khong lien quan header.
    /// </summary>
    private static bool LaCungTen(string tenHeader, string literal) =>
        string.Equals(tenHeader, literal, tenHeader.Contains('-', StringComparison.Ordinal) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

    private static bool Co(IEnumerable<string> danhSach, string ten) => danhSach.Any(giaTri => string.Equals(giaTri, ten, StringComparison.Ordinal));

    private static List<string> LayGiaTriHangSo(string noiDung) =>
        MauHangSoChuoi().Matches(noiDung).Select(khop => khop.Groups["giaTri"].Value).ToList();

    private static IEnumerable<string> TimLiteralHeader(IEnumerable<string> cacDong, string tep, IReadOnlyCollection<string> tenHeader)
    {
        var soDong = 0;
        foreach (var dong in cacDong)
        {
            soDong++;
            if (dong.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var khop in MauLiteralChuoi().Matches(dong).Select(m => m.Groups["noiDung"].Value))
            {
                if (tenHeader.Any(ten => LaCungTen(ten, khop)))
                {
                    yield return $"{tep}:{soDong}: literal header \"{khop}\"";
                }
            }
        }
    }

    [GeneratedRegex(@"const\s+string\s+\w+\s*=\s*""(?<giaTri>[^""]+)""", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauHangSoChuoi();

    [GeneratedRegex(@"""(?<noiDung>[^""]*)""", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauLiteralChuoi();

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9]*(-[A-Za-z0-9]+)*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauTenHeader();

    [GeneratedRegex(@"^[a-z][a-z0-9_]*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauClaimSnakeCase();
}
