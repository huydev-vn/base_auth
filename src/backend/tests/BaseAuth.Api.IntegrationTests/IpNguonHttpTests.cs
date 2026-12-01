using System.Globalization;
using System.Net;
using BaseAuth.Foundation.Api.Http;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 11 (KTB-HOST-02 buoc 1, BM-TQ-07), cac ca (a)-(d): IP nguon chi lay tu <c>X-Forwarded-For</c> khi ket noi den tu proxy khai bao; mac dinh rong thi bo qua header.
/// </summary>
public sealed class IpNguonHttpTests
{
    private const string IpProxyTinCay = "10.0.0.5";

    private const string IpKetNoiNgoai = "198.51.100.9";

    private const string IpGia = "203.0.113.7";

    private static async Task<MayChuHttpThu> TaoMayAsync(string ipKetNoi, bool khaiBaoProxy, int soYeuCauToiDaTheoIp = 300)
    {
        var tuyChon = new TuyChonMayChuThu { DiaChiKetNoi = IPAddress.Parse(ipKetNoi) };
        if (khaiBaoProxy)
        {
            tuyChon.CauHinh["Foundation:ProxyTinCay:DanhSachDiaChi:0"] = IpProxyTinCay;
        }

        tuyChon.CauHinh["RateLimiting:TheoDiaChiIp:SoYeuCauToiDa"] = soYeuCauToiDaTheoIp.ToString(CultureInfo.InvariantCulture);
        return await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
    }

    private static Dictionary<string, string> ForwardedFor(string ip) =>
        new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.XForwardedFor] = ip };

    private static async Task<string?> LayIpGhiNhanAsync(MayChuHttpThu may, string ip)
    {
        var ct = TestContext.Current.CancellationToken;
        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip-an-danh", header: ForwardedFor(ip), cancellationToken: ct).ConfigureAwait(true);
        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK, string.Join(" | ", may.NhatKy.DanhSachDong.Where(d => d.MucDo >= Microsoft.Extensions.Logging.LogLevel.Error).Select(d => d.LoiKemTheo?.ToString())));
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        return json.RootElement.GetProperty("ip").GetString();
    }

    [Fact]
    public async Task NguonNgoaiDanhSachProxy_KhiGuiXForwardedFor_IpGhiNhanLaIpKetNoiThat()
    {
        await using var may = await TaoMayAsync(IpKetNoiNgoai, khaiBaoProxy: true).ConfigureAwait(true);

        (await LayIpGhiNhanAsync(may, IpGia).ConfigureAwait(true)).ShouldBe(IpKetNoiNgoai);
    }

    [Fact]
    public async Task NguonLaProxyTinCay_KhiGuiXForwardedFor_IpGhiNhanLaGiaTriProxyGhi()
    {
        await using var may = await TaoMayAsync(IpProxyTinCay, khaiBaoProxy: true).ConfigureAwait(true);

        (await LayIpGhiNhanAsync(may, IpGia).ConfigureAwait(true)).ShouldBe(IpGia);
    }

    [Fact]
    public async Task QuaProxyTinCay_KhiHaiIpNguonKhacNhau_MoiIpCoBoDemRateLimitRieng()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await TaoMayAsync(IpProxyTinCay, khaiBaoProxy: true, soYeuCauToiDaTheoIp: 1).ConfigureAwait(true);

        using var a1 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip-an-danh", header: ForwardedFor("203.0.113.7"), cancellationToken: ct).ConfigureAwait(true);
        using var a2 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip-an-danh", header: ForwardedFor("203.0.113.7"), cancellationToken: ct).ConfigureAwait(true);
        using var b1 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip-an-danh", header: ForwardedFor("203.0.113.8"), cancellationToken: ct).ConfigureAwait(true);

        a1.StatusCode.ShouldBe(HttpStatusCode.OK);
        a2.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        b1.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CauHinhMacDinhRong_KhiGuiXForwardedFor_HeaderBiBoQuaKeCaTuIpNoiBo()
    {
        await using var may = await TaoMayAsync(IpProxyTinCay, khaiBaoProxy: false).ConfigureAwait(true);

        (await LayIpGhiNhanAsync(may, IpGia).ConfigureAwait(true)).ShouldBe(IpProxyTinCay);
    }

    [Fact]
    public async Task CauHinhMacDinhRong_KhiNguonLaLoopback_HeaderBiBoQua()
    {
        await using var may = await TaoMayAsync("127.0.0.1", khaiBaoProxy: false).ConfigureAwait(true);

        (await LayIpGhiNhanAsync(may, IpGia).ConfigureAwait(true)).ShouldBe("127.0.0.1", "Danh sach loopback mac dinh cua ASP.NET Core da bi xoa (BM-TQ-07).");
    }

    [Fact]
    public async Task ProxyTinCaySai_KhiKhaiBaoDiaChiKhongHopLe_HostKhongKhoiDong()
    {
        var tuyChon = new TuyChonMayChuThu();
        tuyChon.CauHinh["Foundation:ProxyTinCay:DanhSachDiaChi:0"] = "khong-phai-ip";

        var loi = await Should.ThrowAsync<Exception>(() => MayChuHttpThu.TaoAsync(tuyChon)).ConfigureAwait(true);

        loi.ToString().ShouldContain("ProxyTinCay");
    }
}
