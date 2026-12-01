using System.Globalization;
using System.Net;
using BaseAuth.Foundation.Api.Http;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 8 (KTB-HOST-02 KC 3, 4, 5, 7, BM-RL-01): rate limiting built-in theo chu the, theo IP, chinh sach co ten cho dang nhap; vuot gioi han tra
/// <c>429</c> ProblemDetails kem <c>Retry-After</c>; <c>/health/*</c> khong bi gioi han.
/// </summary>
public sealed class RateLimitHttpTests
{
    private static async Task<MayChuHttpThu> TaoMayAsync(Action<IDictionary<string, string?>> cauHinh)
    {
        var tuyChon = new TuyChonMayChuThu { DiaChiKetNoi = IPAddress.Parse("198.51.100.20") };
        cauHinh(tuyChon.CauHinh);
        return await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
    }

    private static Dictionary<string, string> DiaChi(string ip) =>
        new Dictionary<string, string>(StringComparer.Ordinal) { [MayChuHttpThu.HeaderDiaChiKetNoi] = ip };

    private static string ThanDangNhap(string ten) => $$"""{"tenDangNhap":"{{ten}}","matKhau":"x"}""";

    private static async Task<HttpStatusCode> GoiAsync(MayChuHttpThu may, string duongDan, Guid? chuThe = null, string? ip = null, HttpMethod? phuongThuc = null, string? than = null)
    {
        using var phanHoi = await GuiAsync(may.Client, phuongThuc ?? HttpMethod.Get, duongDan, than, chuThe, ip is null ? null : DiaChi(ip), TestContext.Current.CancellationToken).ConfigureAwait(true);
        return phanHoi.StatusCode;
    }

    private static Task<HttpStatusCode> DangNhapAsync(MayChuHttpThu may, string ip, string ten) =>
        GoiAsync(may, TienToApi + "dang-nhap", ip: ip, phuongThuc: HttpMethod.Post, than: ThanDangNhap(ten));

    [Fact]
    public async Task TheoChuThe_KhiMotChuTheVuotGioiHan_Tra429KemRetryAfterVaChuTheKhacVan200()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await TaoMayAsync(c => c["RateLimiting:TheoChuThe:SoYeuCauToiDa"] = "2").ConfigureAwait(true);

        (await GoiAsync(may, TienToApi + "ip", NguoiA).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await GoiAsync(may, TienToApi + "ip", NguoiA).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        using var vuot = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        vuot.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        vuot.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        using var json = await DocJsonAsync(vuot, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.RateLimit.ViPham");
        json.RootElement.GetProperty("correlationId").GetString().ShouldBe(LayHeader(vuot, HttpHeaderNames.CorrelationId));
        int.Parse(LayHeader(vuot, HttpHeaderNames.RetryAfter).ShouldNotBeNull(), CultureInfo.InvariantCulture).ShouldBeInRange(1, 60);
        (await GoiAsync(may, TienToApi + "ip", NguoiB).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK, "Chu the B cung IP co phan vung rieng.");
    }

    [Fact]
    public async Task TheoChuThe_KhiTaiKhoanDichVuDungClientId_PhanVungTheoClientIdKhongTheoChuTheId()
    {
        var chuTheA = new Dictionary<string, string>(StringComparer.Ordinal) { [XacThucThuHandler.HeaderLoai] = "TaiKhoanDichVu", [XacThucThuHandler.HeaderClientId] = "may-a" };
        var chuTheB = new Dictionary<string, string>(StringComparer.Ordinal) { [XacThucThuHandler.HeaderLoai] = "TaiKhoanDichVu", [XacThucThuHandler.HeaderClientId] = "may-b" };
        var ct = TestContext.Current.CancellationToken;
        await using var may = await TaoMayAsync(c => c["RateLimiting:TheoChuThe:SoYeuCauToiDa"] = "1").ConfigureAwait(true);

        using var a1 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: chuTheA, cancellationToken: ct).ConfigureAwait(true);
        using var a2 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: chuTheA, cancellationToken: ct).ConfigureAwait(true);
        using var b1 = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: chuTheB, cancellationToken: ct).ConfigureAwait(true);

        a1.StatusCode.ShouldBe(HttpStatusCode.OK);
        a2.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        b1.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task TheoChuThe_KhiChuTheKhongCoQuyenGuiDonDap_SauNguongTra429ThayVi403()
    {
        await using var may = await TaoMayAsync(c => c["RateLimiting:TheoChuThe:SoYeuCauToiDa"] = "2").ConfigureAwait(true);

        (await GoiAsync(may, TienToApi + "co-quyen", NguoiA).ConfigureAwait(true)).ShouldBe(HttpStatusCode.Forbidden);
        (await GoiAsync(may, TienToApi + "co-quyen", NguoiA).ConfigureAwait(true)).ShouldBe(HttpStatusCode.Forbidden);
        (await GoiAsync(may, TienToApi + "co-quyen", NguoiA).ConfigureAwait(true)).ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task TheoDiaChiIp_KhiChuaXacThuc_DemTheoIpVaTra429KhiVuotDuocPhanVungRieng()
    {
        await using var may = await TaoMayAsync(c => c["RateLimiting:TheoDiaChiIp:SoYeuCauToiDa"] = "2").ConfigureAwait(true);

        (await GoiAsync(may, TienToApi + "ip", ip: "198.51.100.1").ConfigureAwait(true)).ShouldBe(HttpStatusCode.Unauthorized);
        (await GoiAsync(may, TienToApi + "ip", ip: "198.51.100.1").ConfigureAwait(true)).ShouldBe(HttpStatusCode.Unauthorized);
        (await GoiAsync(may, TienToApi + "ip", ip: "198.51.100.1").ConfigureAwait(true)).ShouldBe(HttpStatusCode.TooManyRequests);
        (await GoiAsync(may, TienToApi + "ip", ip: "198.51.100.2").ConfigureAwait(true)).ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task DangNhap_KhiCungIpDoiTenDangNhap_VanBiChanTheoIp()
    {
        await using var may = await TaoMayAsync(c =>
        {
            c["RateLimiting:DangNhap:TheoDiaChiIp:SoYeuCauToiDa"] = "3";
            c["RateLimiting:DangNhap:TheoDinhDanh:SoYeuCauToiDa"] = "50";
        }).ConfigureAwait(true);

        (await DangNhapAsync(may, "198.51.100.1", "a").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await DangNhapAsync(may, "198.51.100.1", "b").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await DangNhapAsync(may, "198.51.100.1", "c").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await DangNhapAsync(may, "198.51.100.1", "d").ConfigureAwait(true)).ShouldBe(HttpStatusCode.TooManyRequests);
        (await DangNhapAsync(may, "198.51.100.2", "d").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK, "IP khac co phan vung IP rieng.");
    }

    [Theory]
    [InlineData("tenDangNhap", "tenDangNhap", true)]
    [InlineData("tenDangNhap", "TenDangNhap", false)]
    public async Task DangNhap_KhiThanCoKhoaJsonTrungTen_KhongLachDuocGioiHanTheoDinhDanh(string khoaDau, string khoaSau, bool kyVongLoiBind)
    {
        await using var may = await TaoMayAsync(c =>
        {
            c["RateLimiting:DangNhap:TheoDiaChiIp:SoYeuCauToiDa"] = "50";
            c["RateLimiting:DangNhap:TheoDinhDanh:SoYeuCauToiDa"] = "2";
        }).ConfigureAwait(true);

        // Ke tan cong dat khoa dau la gia tri ngau nhien (de doi khoa phan vung), khoa sau la nan nhan (gia tri handler se xu ly neu bind lay khoa cuoi).
        async Task<HttpStatusCode> GuiTrungAsync(int lan) =>
            await GoiAsync(may, TienToApi + "dang-nhap", ip: "198.51.100." + (10 + lan), phuongThuc: HttpMethod.Post,
                than: $$"""{"{{khoaDau}}":"ngau-nhien-{{lan}}","{{khoaSau}}":"nan-nhan","matKhau":"x"}""").ConfigureAwait(true);

        var lanMot = await GuiTrungAsync(1).ConfigureAwait(true);
        var lanHai = await GuiTrungAsync(2).ConfigureAwait(true);
        var lanBa = await GuiTrungAsync(3).ConfigureAwait(true);

        if (kyVongLoiBind)
        {
            lanMot.ShouldBe(HttpStatusCode.BadRequest, "AllowDuplicateProperties = false: khoa trung ten bi tu choi.");
            lanHai.ShouldBe(HttpStatusCode.BadRequest);
        }

        lanBa.ShouldBe(HttpStatusCode.TooManyRequests, "Khoa trung ten dung chung khoa khong ro nen vuot gioi han du doi IP va doi gia tri dau.");
        (await DangNhapAsync(may, "198.51.100.99", "nguoi.binh.thuong").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK, "Nguoi dung hop le khong bi anh huong.");
    }

    [Fact]
    public async Task DangNhap_KhiCungTenDangNhapDoiIp_VanBiChanTheoDinhDanhKhongPhanBietHoaThuongVaKhoangTrang()
    {
        await using var may = await TaoMayAsync(c =>
        {
            c["RateLimiting:DangNhap:TheoDiaChiIp:SoYeuCauToiDa"] = "50";
            c["RateLimiting:DangNhap:TheoDinhDanh:SoYeuCauToiDa"] = "2";
        }).ConfigureAwait(true);

        (await DangNhapAsync(may, "198.51.100.1", "Nguoi.Dung").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await DangNhapAsync(may, "198.51.100.2", "  nguoi.dung ").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await DangNhapAsync(may, "198.51.100.3", "NGUOI.DUNG").ConfigureAwait(true)).ShouldBe(HttpStatusCode.TooManyRequests);
        (await DangNhapAsync(may, "198.51.100.3", "nguoi.khac").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Health_KhiVuotNguongMacDinh_KhongBaoGioTra429()
    {
        await using var may = await TaoMayAsync(c => c["RateLimiting:TheoDiaChiIp:SoYeuCauToiDa"] = "1").ConfigureAwait(true);

        for (var i = 0; i < 5; i++)
        {
            (await GoiAsync(may, "/health/live").ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
            (await GoiAsync(may, "/health/ready").ConfigureAwait(true)).ShouldNotBe(HttpStatusCode.TooManyRequests);
        }
    }
}
