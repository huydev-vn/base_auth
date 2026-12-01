using BaseAuth.Api.IntegrationTests.Security;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace BaseAuth.Bff.IntegrationTests.Security;

/// <summary>
/// Khung <c>BaseAuth.Bff.IntegrationTests</c> (GD2-KT-02): dung host Bff that bang <c>WebApplicationFactory</c> va chay luat cookie DT-KHAC-11, BM-PH-02 (<see cref="LuatCookie"/>, dung chung nguyen van voi
/// <c>BaseAuth.Api.IntegrationTests</c>) tren moi phan hoi. Test cookie cua luong dang nhap that (BFF dat <c>__Host-baseauth-bff</c>, <c>__Host-baseauth-csrf</c>, Api gia WireMock.Net, Valkey Testcontainers) bat o <c>GD4-BFF-01</c>:
/// luc do Bff co route <c>/bff/login</c>, <c>/bff/session</c> de sinh cookie.
/// </summary>
public sealed class CookieBffTests
{
    [Theory]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly; samesite=strict", true)]
    [InlineData("__Host-baseauth-csrf=token; path=/; secure; samesite=strict", true)]
    [InlineData("__Host-baseauth-csrf=token; path=/; secure; httponly; samesite=strict", false)]
    [InlineData("__Host-baseauth-bff=abc; path=/; secure; httponly; samesite=lax", false)]
    [InlineData("__Host-baseauth-bff=abc; path=/; domain=example.com; secure; httponly; samesite=strict", false)]
    [InlineData("__Host-baseauth-phien=abc; path=/; secure; httponly; samesite=strict", false)]
    [InlineData("session=abc", false)]
    public void LuatCookie_KhiDuocLienKetVaoProjectBff_PhanBietCookieHopLeVaViPham(string setCookie, bool hopLe)
    {
        var loi = LuatCookie.KiemTraSetCookie(setCookie);

        if (hopLe)
        {
            loi.ShouldBeEmpty();
        }
        else
        {
            loi.ShouldNotBeEmpty();
        }
    }

    [Fact]
    public async Task HostBff_KhiGoiRouteSucKhoe_KhoiDongDuocVaMoiSetCookieThuocTapDongDtKhac11()
    {
        var ct = TestContext.Current.CancellationToken;
        using var nhaMay = new WebApplicationFactory<BffEntryPoint>();
        using var client = nhaMay.CreateClient();
        var cookie = new List<string>();

        foreach (var duongDan in new[] { "/health/live", "/health/ready", "/khong-ton-tai" })
        {
            using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), ct).ConfigureAwait(true);
            if (phanHoi.Headers.TryGetValues("Set-Cookie", out var giaTri))
            {
                cookie.AddRange(giaTri);
            }
        }

        cookie.SelectMany(LuatCookie.KiemTraSetCookie).ShouldBeEmpty();
    }

    [Fact]
    public async Task HostBff_KhiGoiHealthLive_Tra200()
    {
        var ct = TestContext.Current.CancellationToken;
        using var nhaMay = new WebApplicationFactory<BffEntryPoint>();
        using var client = nhaMay.CreateClient();

        using var phanHoi = await client.GetAsync(new Uri("/health/live", UriKind.Relative), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
    }
}
