using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests.Security;

/// <summary>
/// Nghiem thu <c>GD2-KT-02</c> cho DT-KHAC-11 (BM-PH-02) phia Api: luat cookie co mau hop le va mau vi pham phai bi bat; host Api khong dat cookie ngoai tap dong.
/// Test cookie cua luong dang nhap that (BFF dat <c>__Host-baseauth-bff</c>, <c>__Host-baseauth-csrf</c>) bat o <c>GD4-BFF-01</c> trong <c>BaseAuth.Bff.IntegrationTests</c> dung cung <see cref="LuatCookie"/>.
/// </summary>
public sealed class CookieTests
{
    [Theory]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly; samesite=strict")]
    [InlineData("__Host-baseauth-csrf=token; path=/; secure; samesite=strict")]
    [InlineData("__Host-baseauth-identity=abc; path=/; secure; httponly; samesite=strict; expires=Tue, 01 Dec 2026 10:00:00 GMT")]
    [InlineData("__Host-baseauth-identity-mfa=abc; path=/; secure; httponly; samesite=strict")]
    [InlineData("__Host-baseauth-oidc-tuong-quan.abc123=N; path=/; secure; httponly; samesite=strict; expires=Tue, 01 Dec 2026 10:15:00 GMT")]
    [InlineData("__Host-baseauth-oidc-nonce.abc123=N; Path=/; Secure; HttpOnly; SameSite=Strict")]
    public void SetCookie_KhiDungTenVaThuocTinh_KhongViPham(string setCookie)
    {
        LuatCookie.KiemTraSetCookie(setCookie).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("bff=abc; path=/; secure; httponly; samesite=strict", "khong khop")]
    [InlineData("__Host-baseauth-Bff=abc; path=/; secure; httponly; samesite=strict", "khong khop")]
    [InlineData("__Host-khac-bff=abc; path=/; secure; httponly; samesite=strict", "phai bat dau bang __Host-baseauth-")]
    [InlineData("__Host-baseauth-phien=abc; path=/; secure; httponly; samesite=strict", "ngoai tap dong")]
    [InlineData("__Host-baseauth-bff.1=abc; path=/; secure; httponly; samesite=strict", "chi cookie cua handler OIDC")]
    [InlineData("__Host-baseauth-bff=abc; path=/; httponly; samesite=strict", "thieu Secure")]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly; samesite=lax", "SameSite phai la Strict")]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly", "SameSite phai la Strict")]
    [InlineData("__Host-baseauth-bff=abc; path=/api; secure; httponly; samesite=strict", "Path phai la /")]
    [InlineData("__Host-baseauth-bff=abc; secure; httponly; samesite=strict", "Path phai la /")]
    [InlineData("__Host-baseauth-bff=abc; path=/; domain=example.com; secure; httponly; samesite=strict", "khong duoc co Domain")]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; samesite=strict", "thieu HttpOnly")]
    [InlineData("__Host-baseauth-csrf=t; path=/; secure; httponly; samesite=strict", "cookie CSRF khong duoc HttpOnly")]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly; samesite=strict; max-age=3600", "khong Expires/Max-Age")]
    [InlineData("__Host-baseauth-csrf=t; path=/; secure; samesite=strict; expires=Tue, 01 Dec 2026 10:00:00 GMT", "khong Expires/Max-Age")]
    public void SetCookie_KhiSaiTenHoacThuocTinh_BatDungQuyTac(string setCookie, string dauHieuTrongLoi)
    {
        var loi = LuatCookie.KiemTraSetCookie(setCookie);

        loi.ShouldNotBeEmpty();
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Fact]
    public void SetCookie_KhiVuot4096Byte_BatViPham()
    {
        var setCookie = "__Host-baseauth-bff=" + new string('a', 4100) + "; path=/; secure; httponly; samesite=strict";

        LuatCookie.KiemTraSetCookie(setCookie).ShouldHaveSingleItem().ShouldContain("vuot 4096 byte");
    }

    [Fact]
    public void SetCookie_KhiKhongCoCapTenGiaTri_BatViPham()
    {
        LuatCookie.KiemTraSetCookie("secure; httponly").ShouldHaveSingleItem().ShouldContain("DT-KHAC-11");
    }

    [Fact]
    public async Task HostApi_KhiGoiRouteCongKhai_MoiSetCookieThuocTapDongDtKhac11()
    {
        var ct = TestContext.Current.CancellationToken;
        using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();
        using var client = nhaMay.CreateClient();
        var cookie = new List<string>();

        foreach (var duongDan in new[] { "/health/live", "/health/ready", "/openapi/v1.json", "/scalar/v1", "/khong-ton-tai" })
        {
            using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), ct).ConfigureAwait(true);
            if (phanHoi.Headers.TryGetValues("Set-Cookie", out var giaTri))
            {
                cookie.AddRange(giaTri);
            }
        }

        cookie.SelectMany(LuatCookie.KiemTraSetCookie).ShouldBeEmpty("Api chi duoc dat cookie tuong tac Identity thuoc tap dong (BM-PH-02), khong dat o cac route nay.");
        cookie.ShouldBeEmpty("Cac route cong khai cua Api khong dat cookie.");
    }

    [Fact]
    public async Task MayChuThu_KhiGoiEndpointThu_KhongDatCookie()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.Headers.Contains("Set-Cookie").ShouldBeFalse("API khong dat cookie (BM-PH-02, API-12: cookie thuoc BFF va tap tuong tac Identity).");
    }
}
