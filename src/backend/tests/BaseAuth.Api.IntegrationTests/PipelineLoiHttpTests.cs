using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Contracts;
using Microsoft.Extensions.Options;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 2, 3, 7, 9: ProblemDetails theo API-06/07/08 (KTB-LOI-03), exception handler khong lo thong tin, ma tuong quan API-17, header bao mat
/// BM-HDR-01 tren <c>200</c> va <c>4xx</c>/<c>5xx</c> (KTB-HOST-02 KC 1), JSON API-11/19 - tren pipeline that (<c>AddFoundation</c>/<c>UseFoundation</c>).
/// </summary>
public sealed partial class PipelineLoiHttpTests
{
    private static readonly string[] ChuoiCamTrongThan = ["Exception", "at ", "Npgsql", "ix_", "SELECT", "BaseAuth.", "stack", "System."];

    private static async Task<JsonElement> KiemProblemAsync(HttpResponseMessage phanHoi, HttpStatusCode maTrangThai, string maLoi)
    {
        var ct = TestContext.Current.CancellationToken;
        phanHoi.StatusCode.ShouldBe(maTrangThai);
        phanHoi.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        var thanTho = await phanHoi.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        foreach (var cam in ChuoiCamTrongThan)
        {
            thanTho.Contains(cam, StringComparison.Ordinal).ShouldBeFalse($"Than loi khong duoc chua '{cam}': {thanTho}");
        }

        var goc = JsonDocument.Parse(thanTho).RootElement;
        goc.GetProperty("status").GetInt32().ShouldBe((int)maTrangThai);
        goc.GetProperty("code").GetString().ShouldBe(maLoi);
        goc.GetProperty("type").GetString().ShouldBe("urn:baseauth:loi:" + maLoi);
        goc.GetProperty("title").GetString().ShouldNotBeNullOrWhiteSpace();
        goc.GetProperty("title").GetString()!.ShouldNotContain("{");
        goc.GetProperty("traceId").GetString().ShouldNotBeNullOrWhiteSpace();
        goc.GetProperty("correlationId").GetString().ShouldBe(LayHeader(phanHoi, HttpHeaderNames.CorrelationId));
        goc.GetProperty("instance").GetString()!.ShouldNotContain("?");
        return goc;
    }

    [Theory]
    [InlineData("GET", "khong-co-route", true, 404, "HeThong.TaiNguyen.KhongTimThay")]
    [InlineData("POST", "ip-an-danh", true, 405, "HeThong.Request.KhongHopLe")]
    [InlineData("GET", "ip", false, 401, "HeThong.Token.KhongHopLe")]
    [InlineData("GET", "co-quyen", true, 403, "HeThong.QuyenHan.TuChoiTruyCap")]
    [InlineData("GET", "nem-loi", true, 500, "HeThong.Loi.KhongXacDinh")]
    [InlineData("GET", "ket-qua-loi/KhongTimThay", true, 404, "KiemThu.VaiTro.LoiKhongTimThay")]
    [InlineData("GET", "ket-qua-loi/XungDot", true, 409, "KiemThu.VaiTro.LoiXungDot")]
    [InlineData("GET", "ket-qua-loi/ViPhamQuyTac", true, 422, "KiemThu.VaiTro.LoiViPhamQuyTac")]
    [InlineData("GET", "ket-qua-loi/NgoaiPhamViDuLieu", true, 403, "HeThong.PhamViDuLieu.TuChoiTruyCap")]
    [InlineData("GET", "ket-qua-loi/KhongHopLe", true, 400, "HeThong.Request.KhongHopLe")]
    public async Task TinhHuongLoi_KhiGoi_TraDungMaHttpVaCodeKemTraceIdVaCorrelationId(string phuongThuc, string duongDan, bool xacThuc, int maHttp, string maLoi)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, new HttpMethod(phuongThuc), TienToApi + duongDan, chuThe: xacThuc ? NguoiA : null, cancellationToken: ct).ConfigureAwait(true);

        _ = await KiemProblemAsync(phanHoi, (HttpStatusCode)maHttp, maLoi).ConfigureAwait(true);
    }

    [Fact]
    public async Task Unauthorized_KhiThieuToken_CoWwwAuthenticateBearer()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", cancellationToken: ct).ConfigureAwait(true);

        LayHeader(phanHoi, HttpHeaderNames.WwwAuthenticate).ShouldBe("Bearer");
    }

    [Fact]
    public async Task LoiKhongHopLe_KhiResultCoLoiTheoTruong_ErrorsLaMangPointerVaParameterKemGioiHan()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ket-qua-loi/KhongHopLe", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        var goc = await KiemProblemAsync(phanHoi, HttpStatusCode.BadRequest, "HeThong.Request.KhongHopLe").ConfigureAwait(true);
        var errors = goc.GetProperty("errors");
        errors.ValueKind.ShouldBe(JsonValueKind.Array);
        errors.GetArrayLength().ShouldBe(2);
        errors[0].GetProperty("pointer").GetString().ShouldBe("#/ten");
        errors[0].GetProperty("code").GetString().ShouldBe("HeThong.Request.KhongCoGiaTri");
        errors[1].GetProperty("parameter").GetString().ShouldBe("pageSize");
        errors[1].GetProperty("code").GetString().ShouldBe("HeThong.Request.ViPhamGiaTriToiDa");
        errors[1].GetProperty("giaTriToiDa").GetInt64().ShouldBe(100);
    }

    [Fact]
    public async Task ThatBai500_KhiEndpointNemLoi_CoCorrelationIdVaMoiHeaderBaoMatVaKhongLoThongTin()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "nem-loi", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        var goc = await KiemProblemAsync(phanHoi, HttpStatusCode.InternalServerError, "HeThong.Loi.KhongXacDinh").ConfigureAwait(true);
        goc.TryGetProperty("detail", out _).ShouldBeFalse("API-07: cam detail o 500.");
        DinhDangUuid.LaHopLe(LayHeader(phanHoi, HttpHeaderNames.CorrelationId)).ShouldBeTrue();
        KiemHeaderBaoMat(phanHoi, coHsts: true);
        may.NhatKy.DanhSachDong.Any(d => d.MucDo == Microsoft.Extensions.Logging.LogLevel.Error && d.LoiKemTheo is InvalidOperationException).ShouldBeTrue("Exception chi duoc ghi log, khong tra ra client.");
    }

    [Theory]
    [InlineData("ip", true, 200)]
    [InlineData("ip", false, 401)]
    [InlineData("khong-co-route", true, 404)]
    public async Task HeaderBaoMat_KhiPhanHoi200Va4xx_CoDayDuTheoBmHdr01(string duongDan, bool xacThuc, int maHttp)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + duongDan, chuThe: xacThuc ? NguoiA : null, cancellationToken: ct).ConfigureAwait(true);

        ((int)phanHoi.StatusCode).ShouldBe(maHttp);
        KiemHeaderBaoMat(phanHoi, coHsts: true);
    }

    [Fact]
    public async Task Hsts_KhiCauHinhTat_KhongCoStrictTransportSecurityNhungConLaiVanCo()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu { MoiTruong = "Development" };
        tuyChon.CauHinh["Foundation:SecurityHeaders:BatHsts"] = "false";
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        KiemHeaderBaoMat(phanHoi, coHsts: false);
    }

    [Theory]
    [InlineData("Foundation:SecurityHeaders:BatHsts", "false")]
    [InlineData("Foundation:SecurityHeaders:ContentSecurityPolicy", "default-src *")]
    [InlineData("Foundation:SecurityHeaders:ContentSecurityPolicy", "default-src 'none'")]
    public async Task HeaderBaoMat_KhiNgoaiDevelopmentCauHinhHaChuan_HostKhongKhoiDong(string khoa, string giaTri)
    {
        var tuyChon = new TuyChonMayChuThu { MoiTruong = "Production" };
        tuyChon.CauHinh[khoa] = giaTri;

        var loi = await Should.ThrowAsync<OptionsValidationException>(async () => await (await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true)).DisposeAsync().ConfigureAwait(true)).ConfigureAwait(true);

        loi.Message.ShouldContain("SecurityHeaders");
    }

    [Fact]
    public async Task HeaderBaoMat_KhiDevelopmentCspLong_VanKhoiDong()
    {
        var tuyChon = new TuyChonMayChuThu { MoiTruong = "Development" };
        tuyChon.CauHinh["Foundation:SecurityHeaders:ContentSecurityPolicy"] = "default-src 'self'";

        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);

        may.UngDung.ShouldNotBeNull();
    }

    [Fact]
    public async Task CacheControl_KhiNgoaiDuongDanApi_KhongBiEpNoStore()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, "/khong-co-route-ngoai-api", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        // Duong dan ngoai /api/ khong co endpoint: middleware dung chung khong duoc ep no-store; health check cua framework tu dat Cache-Control rieng nen khong dung lam mau.
        phanHoi.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        LayHeader(phanHoi, HttpHeaderNames.CacheControl).ShouldBeNull();
        LayHeader(phanHoi, HttpHeaderNames.XContentTypeOptions).ShouldBe("nosniff");
    }

    [Fact]
    public async Task Cors_KhiRequestCoOriginKhac_KhongCoAccessControlAllowOrigin()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: new Dictionary<string, string>(StringComparer.Ordinal) { ["Origin"] = "https://ke-tan-cong.example" }, cancellationToken: ct).ConfigureAwait(true);

        LayHeader(phanHoi, "Access-Control-Allow-Origin").ShouldBeNull("API khong cau hinh CORS (API-12).");
    }

    [Fact]
    public async Task CorrelationId_KhiGiaTriHopLe_TraDungGiaTriVaDuaVaoBodyVaLogScope()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        const string ma = "0193abcd-0000-7000-8000-00000000c0de";

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = ma }, cancellationToken: ct).ConfigureAwait(true);

        LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldBe(ma);
        using var tai = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        tai.RootElement.GetProperty("correlationId").GetString().ShouldBe(ma, "INguCanhYeuCau HTTP dung chung ma voi header (nhat ky, outbox).");
        may.NhatKy.DanhSachDong.Any(d => d.TenLogger.EndsWith("RequestLoggingMiddleware", StringComparison.Ordinal)
            && d.DanhSachScope.OfType<IReadOnlyDictionary<string, object>>().Any(s => s.TryGetValue("CorrelationId", out var gt) && Equals(gt, ma))).ShouldBeTrue("Log request co scope CorrelationId trung header.");
    }

    [Theory]
    [InlineData("<script>alert(1)</script>")]
    [InlineData("0193ABCD-0000-7000-8000-00000000C0DE")]
    [InlineData("khong-phai-uuid")]
    public async Task CorrelationId_KhiGiaTriKhongHopLe_SinhUuidMoiVaKhongGhiGiaTriDoVaoLog(string giaTriXau)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = giaTriXau }, cancellationToken: ct).ConfigureAwait(true);

        var traVe = LayHeader(phanHoi, HttpHeaderNames.CorrelationId);
        DinhDangUuid.LaHopLe(traVe).ShouldBeTrue();
        string.Equals(traVe, giaTriXau, StringComparison.Ordinal).ShouldBeFalse();
        may.NhatKy.DanhSachDong.Any(d => d.ThongDiep.Contains(giaTriXau, StringComparison.Ordinal)
            || d.DanhSachScope.Any(s => s?.ToString()?.Contains(giaTriXau, StringComparison.Ordinal) == true)).ShouldBeFalse("Khong ghi gia tri khong hop le vao log.");
    }

    [Theory]
    [InlineData("ip", true)]
    [InlineData("khong-co-route", true)]
    [InlineData("ip", false)]
    public async Task CorrelationId_KhiKhongGui_SinhUuidTrenMoiPhanHoiKeCa4xx(string duongDan, bool xacThuc)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + duongDan, chuThe: xacThuc ? NguoiA : null, cancellationToken: ct).ConfigureAwait(true);

        DinhDangUuid.LaHopLe(LayHeader(phanHoi, HttpHeaderNames.CorrelationId)).ShouldBeTrue();
    }

    [Fact]
    public async Task Json_KhiThoiDiemCoOffsetVaEnumChuoi_TraUtcMicroGiayCoZVaEnumGiuNguyenChu()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", """{"ten":"A","thoiDiem":"2026-11-28T10:00:00+07:00","loai":"Hai"}""", NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var tai = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        MauThoiDiemUtc().IsMatch(tai.RootElement.GetProperty("thoiDiem").GetString()!).ShouldBeTrue();
        tai.RootElement.GetProperty("thoiDiem").GetString().ShouldBe("2026-11-28T03:00:00.000000Z");
        tai.RootElement.GetProperty("loai").GetString().ShouldBe("Hai");
        tai.RootElement.GetProperty("ten").GetString().ShouldBe("A");
    }

    [Fact]
    public async Task Json_KhiThoiDiemThieuOffset_Tra400VoiMaSaiDinhDangTaiPointer()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", """{"ten":"A","thoiDiem":"2026-11-28T10:00:00","loai":"Hai"}""", NguoiA, cancellationToken: ct).ConfigureAwait(true);

        var goc = await KiemProblemAsync(phanHoi, HttpStatusCode.BadRequest, "HeThong.Request.KhongHopLe").ConfigureAwait(true);
        goc.GetProperty("errors")[0].GetProperty("pointer").GetString().ShouldBe("#/thoiDiem");
        goc.GetProperty("errors")[0].GetProperty("code").GetString().ShouldBe("HeThong.Request.SaiDinhDang");
    }

    [Fact]
    public async Task Json_KhiKhoaTrungTen_Tra400()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", """{"ten":"A","ten":"B","thoiDiem":"2026-11-28T10:00:00Z","loai":"Hai"}""", NguoiA, cancellationToken: ct).ConfigureAwait(true);

        _ = await KiemProblemAsync(phanHoi, HttpStatusCode.BadRequest, "HeThong.Request.KhongHopLe").ConfigureAwait(true);
    }

    [Fact]
    public async Task Query_KhiThoiDiemThieuOffset_Tra400SaiDinhDangTaiThamSo()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "thoi-diem?tuThoiDiem=2026-11-28T10:00:00", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        var goc = await KiemProblemAsync(phanHoi, HttpStatusCode.BadRequest, "HeThong.Request.KhongHopLe").ConfigureAwait(true);
        goc.GetProperty("errors")[0].GetProperty("parameter").GetString().ShouldBe("tuThoiDiem");
        goc.GetProperty("errors")[0].GetProperty("code").GetString().ShouldBe("HeThong.Request.SaiDinhDang");
    }

    [Fact]
    public async Task Query_KhiThoiDiemCoOffset_DoiVeUtc()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "thoi-diem?tuThoiDiem=2026-11-28T10:00:00%2B07:00&denThoiDiem=2026-11-28T10:00:00Z", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var tai = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        tai.RootElement.GetProperty("tuThoiDiem").GetString().ShouldBe("2026-11-28T03:00:00.000000Z");
        tai.RootElement.GetProperty("denThoiDiem").GetString().ShouldBe("2026-11-28T10:00:00.000000Z");
    }

    [Fact]
    public async Task Query_KhiKhongCoThoiDiem_ThamSoLaNull()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "thoi-diem", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var tai = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        tai.RootElement.GetProperty("tuThoiDiem").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Theory]
    [InlineData("""{"ten":"A","thoiDiem":"2026-11-28T10:00:00Z","loai":"Hai","laLa":1}""")]
    [InlineData("""{"thoiDiem":"2026-11-28T10:00:00Z","loai":"Hai"}""")]
    [InlineData("""{"ten":"A","thoiDiem":"2026-11-28T10:00:00Z","loai":1}""")]
    [InlineData("""{"ten":"A","thoiDiem":"2026-11-28T10:00:00Z","loai":"KhongCo"}""")]
    [InlineData("""{"ten":"A","thoiDiem":"2026-11-28T10:00:00Z","loai":"Hai""")]
    [InlineData("""{"ten":"A","thoiDiem":"2026-11-28T10:00:00Z","loai":"Hai","ten":"B","x":[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[1]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]}""")]
    public async Task Json_KhiThanKhongHopLe_Tra400KhongLoThongDiepThuVien(string than)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", than, NguoiA, cancellationToken: ct).ConfigureAwait(true);

        var goc = await KiemProblemAsync(phanHoi, HttpStatusCode.BadRequest, "HeThong.Request.KhongHopLe").ConfigureAwait(true);
        goc.GetProperty("errors").ValueKind.ShouldBe(JsonValueKind.Array);
        goc.GetProperty("errors").GetArrayLength().ShouldBeGreaterThan(0);
        goc.GetProperty("errors")[0].GetProperty("pointer").GetString().ShouldStartWith("#");
    }

    [Fact]
    public async Task Json_KhiContentTypeKhongPhaiJson_Tra415()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        using var request = TaoRequest(HttpMethod.Post, TienToApi + "echo", chuThe: NguoiA);
        request.Content = new StringContent("ten=A", System.Text.Encoding.UTF8, "text/plain");

        using var phanHoi = await may.Client.SendAsync(request, ct).ConfigureAwait(true);

        _ = await KiemProblemAsync(phanHoi, HttpStatusCode.UnsupportedMediaType, "HeThong.ContentType.KhongHopLe").ConfigureAwait(true);
    }

    private static void KiemHeaderBaoMat(HttpResponseMessage phanHoi, bool coHsts)
    {
        (LayHeader(phanHoi, HttpHeaderNames.StrictTransportSecurity) is not null).ShouldBe(coHsts);
        if (coHsts)
        {
            LayHeader(phanHoi, HttpHeaderNames.StrictTransportSecurity).ShouldBe("max-age=31536000; includeSubDomains");
        }

        LayHeader(phanHoi, HttpHeaderNames.XContentTypeOptions).ShouldBe("nosniff");
        LayHeader(phanHoi, HttpHeaderNames.ReferrerPolicy).ShouldBe("no-referrer");
        LayHeader(phanHoi, HttpHeaderNames.PermissionsPolicy).ShouldBe("camera=(), microphone=(), geolocation=(), payment=()");
        LayHeader(phanHoi, HttpHeaderNames.CrossOriginOpenerPolicy).ShouldBe("same-origin");
        LayHeader(phanHoi, HttpHeaderNames.CrossOriginResourcePolicy).ShouldBe("same-origin");
        LayHeader(phanHoi, HttpHeaderNames.ContentSecurityPolicy).ShouldBe("default-src 'none'; frame-ancestors 'none'");
        LayHeader(phanHoi, "X-Frame-Options").ShouldBeNull("Thay bang frame-ancestors (BM-HDR-01).");
        LayHeader(phanHoi, HttpHeaderNames.CacheControl).ShouldBe("no-store");
        LayHeader(phanHoi, HttpHeaderNames.Server).ShouldBeNull();
        LayHeader(phanHoi, HttpHeaderNames.XPoweredBy).ShouldBeNull();
    }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{6}Z$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauThoiDiemUtc();
}
