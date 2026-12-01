using System.Globalization;
using System.Net;
using System.Text.Json;
using BaseAuth.Foundation.Api.Http;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 6 (OpenAPI, phien ban URL, API-03, API-20) va muc 10 (API-18: gioi han than 413, het gio xu ly) tren pipeline that.
/// </summary>
public sealed class TaiLieuVaGioiHanHttpTests
{
    private static async Task<JsonElement> LayTaiLieuOpenApiAsync(MayChuHttpThu may)
    {
        var ct = TestContext.Current.CancellationToken;
        using var phanHoi = await may.Client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative), ct).ConfigureAwait(true);
        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var noiDung = await phanHoi.Content.ReadAsStringAsync(ct).ConfigureAwait(true);
        return JsonDocument.Parse(noiDung).RootElement;
    }

    [Fact]
    public async Task OpenApi_KhiMapTaiLieu_OperationIdLaTenSliceTagLaTenModuleVaCoThamSoHeaderVaLoi()
    {
        var tuyChon = new TuyChonMayChuThu { MoiTruong = "Development", MapTaiLieuOpenApi = true };
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);

        var taiLieu = await LayTaiLieuOpenApiAsync(may).ConfigureAwait(true);

        var thaoTac = taiLieu.GetProperty("paths").GetProperty("/api/v{version}/kiem-thu/bi-mat").GetProperty("post");
        thaoTac.GetProperty("operationId").GetString().ShouldBe("BiMatThu");
        thaoTac.GetProperty("tags")[0].GetString().ShouldBe("KiemThu");
        var thamSoKhoa = thaoTac.GetProperty("parameters").EnumerateArray().Single(p => string.Equals(p.GetProperty("name").GetString(), HttpHeaderNames.IdempotencyKey, StringComparison.Ordinal));
        thamSoKhoa.GetProperty("in").GetString().ShouldBe("header");
        thamSoKhoa.GetProperty("required").GetBoolean().ShouldBeTrue();
        var maLoi = thaoTac.GetProperty("responses").EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        maLoi.Contains("400").ShouldBeTrue();
        maLoi.Contains("401").ShouldBeTrue();
        maLoi.Contains("403").ShouldBeTrue("API-20: moi operation co 403 tru cua-toi.");
        maLoi.Contains("409").ShouldBeTrue();
        maLoi.Contains("429").ShouldBeTrue();
        maLoi.Contains("500").ShouldBeTrue();
        thaoTac.GetProperty("responses").GetProperty("401").GetProperty("content").TryGetProperty("application/problem+json", out _).ShouldBeTrue();
        thaoTac.TryGetProperty("security", out _).ShouldBeTrue("Endpoint khong AllowAnonymous khai bao security bearer.");
        taiLieu.GetProperty("paths").GetProperty("/api/v{version}/kiem-thu/dang-nhap").GetProperty("post").TryGetProperty("security", out _).ShouldBeFalse("Route an danh khong khai bao security.");
        var maLoiIp = taiLieu.GetProperty("paths").GetProperty("/api/v{version}/kiem-thu/ip").GetProperty("get").GetProperty("responses").EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal);
        maLoiIp.Contains("403").ShouldBeTrue("Route chi RequireAuthorization (khong policy) van khai 403 (API-20).");
        taiLieu.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer").GetProperty("scheme").GetString().ShouldBe("bearer");
    }

    [Fact]
    public async Task OpenApi_KhiKhongMapTaiLieu_Tra404ProblemDetails()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var openApi = await may.Client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative), ct).ConfigureAwait(true);
        using var scalar = await may.Client.GetAsync(new Uri("/scalar", UriKind.Relative), ct).ConfigureAwait(true);

        openApi.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        scalar.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task PhienBan_KhiMajorKhongHoTro_KhongTraDuLieuCuaPhienBanKhac()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, "/api/v2/kiem-thu/ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        phanHoi.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldNotBeNullOrWhiteSpace();
        using var tai = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        tai.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.TaiNguyen.KhongTimThay");
    }

    [Fact]
    public async Task PhienBan_KhiMajorCoTrongLichNgung_ResponseCoDeprecationVaSunset()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu();
        tuyChon.CauHinh["Foundation:LichNgungPhienBan:DanhSach:0:Major"] = "1";
        tuyChon.CauHinh["Foundation:LichNgungPhienBan:DanhSach:0:ThoiDiemNgung"] = "2027-01-01T00:00:00Z";
        tuyChon.CauHinh["Foundation:LichNgungPhienBan:DanhSach:0:ThoiDiemGo"] = "2027-07-01T00:00:00Z";
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var ngung = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeSeconds();
        LayHeader(phanHoi, HttpHeaderNames.Deprecation).ShouldBe("@" + ngung.ToString(CultureInfo.InvariantCulture));
        LayHeader(phanHoi, HttpHeaderNames.Sunset).ShouldBe("Thu, 01 Jul 2027 00:00:00 GMT");
    }

    [Fact]
    public async Task PhienBan_KhiKhongCoLichNgung_KhongCoHeaderDeprecation()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        LayHeader(phanHoi, HttpHeaderNames.Deprecation).ShouldBeNull();
        LayHeader(phanHoi, HttpHeaderNames.Sunset).ShouldBeNull();
    }

    [Fact]
    public async Task GioiHanThan_KhiVuotKichThuocMacDinh_Tra413ProblemDetailsCoMaVaCorrelationId()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu { DungKestrel = true };
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
        var than = "{\"ten\":\"" + new string('x', (int)GioiHanRequestOptions.KichThuocThanMacDinhByte + 16) + "\",\"thoiDiem\":\"2026-11-30T00:00:00Z\",\"loai\":\"Mot\"}";

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", than, NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.RequestEntityTooLarge);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.Request.ViPhamKichThuocToiDa");
        LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GioiHanThan_KhiCauHinhNangGioiHan_ThanLonHonMacDinhDuocChapNhan()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu { DungKestrel = true };
        tuyChon.CauHinh["Kestrel:Limits:MaxRequestBodySize"] = "4194304";
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
        var than = "{\"ten\":\"" + new string('x', (int)GioiHanRequestOptions.KichThuocThanMacDinhByte + 16) + "\",\"thoiDiem\":\"2026-11-30T00:00:00Z\",\"loai\":\"Mot\"}";

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", than, NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task HetGioXuLy_KhiEndpointChayQuaGioiHan_Tra500ProblemDetailsKhongPhai504()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu();
        tuyChon.CauHinh["Foundation:GioiHanRequest:ThoiGianXuLyMacDinhGiay"] = "1";
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "cham", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.Loi.KhongXacDinh");
    }
}
