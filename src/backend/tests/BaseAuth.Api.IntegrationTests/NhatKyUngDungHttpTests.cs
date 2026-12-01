using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Logging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-06</c> va NK-11, NK-13: Serilog la provider log duy nhat, JSON mot dong moi ban ghi ra stdout (chup bang <see cref="Console.SetOut"/>);
/// log request co <c>CorrelationId</c> trung header response va dung nhom truong CD3-TC-25; <c>Authorization</c>, cookie, query khong xuat hien trong log.
/// Cac test dung chung stdout nen chay tuan tu (cung nhom).
/// </summary>
[Collection(NhomStdout.Ten)]
public sealed partial class NhatKyUngDungHttpTests
{
    private const string GiaTriCanhGac = "bimat-canh-gac";

    private const string CookieCanhGac = "cookie-canh-gac";

    private const string TokenCanhGac = "token-canh-gac";

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauThoiDiemUtc();

    private static partial class GhiLogThu
    {
        [LoggerMessage(EventId = 9001, Level = LogLevel.Information, Message = "Thử che thuộc tính {MatKhau} và {Authorization} của {NguoiDungId}")]
        public static partial void ThuCheThuocTinh(ILogger logger, string matKhau, string authorization, Guid nguoiDungId);
    }

    private static async Task<(string Stdout, HttpResponseMessage PhanHoi)> ChayAsync(Func<HttpClient, Task<HttpResponseMessage>> goi, TuyChonMayChuThu? tuyChon = null)
    {
        var cu = Console.Out;
        using var dauRa = new StringWriter(CultureInfo.InvariantCulture);
        var dongBo = TextWriter.Synchronized(dauRa);
        Console.SetOut(dongBo);
        try
        {
            tuyChon ??= new TuyChonMayChuThu();
            var tuyChinhCu = tuyChon.TuyChinhDichVu;
            tuyChon.TuyChinhDichVu = builder =>
            {
                tuyChinhCu?.Invoke(builder);
                _ = builder.AddFoundationSerilog();
            };
            HttpResponseMessage phanHoi;
            var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(false);
            try
            {
                phanHoi = await goi(may.Client).ConfigureAwait(false);
                _ = await phanHoi.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            finally
            {
                await may.DisposeAsync().ConfigureAwait(false);
            }

            return (dauRa.ToString(), phanHoi);
        }
        finally
        {
            Console.SetOut(cu);
        }
    }

    private static List<JsonDocument> DocCacDongJson(string stdout) =>
        [.. stdout.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(d => d.StartsWith('{') && d.Contains("\"@t\"", StringComparison.Ordinal))
            .Select(d => JsonDocument.Parse(d))];

    private static string? Chuoi(JsonElement dong, string ten) =>
        dong.TryGetProperty(ten, out var giaTri) && giaTri.ValueKind == JsonValueKind.String ? giaTri.GetString() : null;

    [Fact]
    public async Task LogRequest_KhiRequestDaXacThuc_MotDongJsonDuNamTruongVaCorrelationIdTrungHeader()
    {
        var ct = TestContext.Current.CancellationToken;
        var ma = KhoaMoi();
        var header = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [HttpHeaderNames.CorrelationId] = ma,
            ["Authorization"] = "Bearer " + TokenCanhGac,
            ["Cookie"] = "phien=" + CookieCanhGac,
            ["User-Agent"] = "may-thu/1.0",
        };

        var (stdout, phanHoi) = await ChayAsync(client => GuiAsync(client, HttpMethod.Get, TienToApi + "ip?q=" + GiaTriCanhGac, chuThe: NguoiA, header: header, cancellationToken: ct)).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldBe(ma);
        var cacDong = DocCacDongJson(stdout);
        cacDong.ShouldNotBeEmpty("Moi dong stdout cua Serilog la mot dong JSON CLEF hop le (NK-11).");
        var dongRequest = cacDong.Select(d => d.RootElement).Single(d => Chuoi(d, "Path")?.EndsWith("/ip", StringComparison.Ordinal) == true);
        Chuoi(dongRequest, "CorrelationId").ShouldBe(ma, "Log request mang CorrelationId trung header response (API-17).");
        MauThoiDiemUtc().IsMatch(Chuoi(dongRequest, "@t").ShouldNotBeNull()).ShouldBeTrue("@t la UTC ISO 8601 hau to Z.");
        Chuoi(dongRequest, "@tr").ShouldNotBeNullOrWhiteSpace("TraceId (truong @tr cua CLEF) khi co Activity.");
        Chuoi(dongRequest, "ChuTheId").ShouldBe(NguoiA.ToString("D"));
        Chuoi(dongRequest, "LoaiChuThe").ShouldBe("NguoiDung");
        Chuoi(dongRequest, "Method").ShouldBe("GET");
        Chuoi(dongRequest, "Path").ShouldBe(TienToApi + "ip", "Duong dan khong kem query string (NK-11).");
        Chuoi(dongRequest, "RouteTemplate").ShouldNotBeNullOrWhiteSpace();
        dongRequest.GetProperty("StatusCode").GetInt32().ShouldBe(200);
        dongRequest.GetProperty("ThoiGianMs").GetDouble().ShouldBeGreaterThanOrEqualTo(0);
        Chuoi(dongRequest, "UserAgent").ShouldBe("may-thu/1.0");
        Chuoi(dongRequest, "Application").ShouldBe(typeof(NhatKyUngDungHttpTests).Assembly.GetName().Name);
        Chuoi(dongRequest, "Environment").ShouldBe("Production");
        stdout.ShouldNotContain(GiaTriCanhGac, Case.Sensitive, "Query string khong duoc ghi.");
        stdout.ShouldNotContain(TokenCanhGac, Case.Sensitive, "Authorization khong duoc ghi (NK-13).");
        stdout.ShouldNotContain(CookieCanhGac, Case.Sensitive, "Cookie khong duoc ghi (NK-13).");
    }

    [Fact]
    public async Task LogRequest_KhiCoDiaChiKetNoiVaXForwardedForKhongTinCay_GhiDiaChiKetNoiVaKhongGhiNguyenVanHeader()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu { DiaChiKetNoi = IPAddress.Parse("203.0.113.7") };
        var header = new Dictionary<string, string>(StringComparer.Ordinal) { ["X-Forwarded-For"] = "198.51.100.9" };

        var (stdout, phanHoi) = await ChayAsync(client => GuiAsync(client, HttpMethod.Get, TienToApi + "ip-an-danh", header: header, cancellationToken: ct), tuyChon).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dong = DocCacDongJson(stdout).Select(d => d.RootElement).Single(d => Chuoi(d, "Path")?.EndsWith("/ip-an-danh", StringComparison.Ordinal) == true);
        Chuoi(dong, "DiaChiIp").ShouldBe("203.0.113.7", "Nhanh duong: IP ket noi duoc ghi (CD3-TC-25 'nguon').");
        stdout.ShouldNotContain("198.51.100.9", Case.Sensitive, "X-Forwarded-For tu nguon khong tin cay bi bo qua, khong ghi nguyen van (BM-TQ-07).");
    }

    [Fact]
    public async Task LogRequest_KhiChuaXacThuc_KhongCoChuTheVaKhongNemLoi()
    {
        var ct = TestContext.Current.CancellationToken;

        var (stdout, phanHoi) = await ChayAsync(client => GuiAsync(client, HttpMethod.Get, TienToApi + "ip-an-danh", cancellationToken: ct)).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dong = DocCacDongJson(stdout).Select(d => d.RootElement).Single(d => Chuoi(d, "Path")?.EndsWith("/ip-an-danh", StringComparison.Ordinal) == true);
        dong.TryGetProperty("ChuTheId", out var chuTheId).ShouldBeTrue("Truong co mat nhung de trong khi chua xac thuc.");
        chuTheId.ValueKind.ShouldBe(JsonValueKind.Null);
        Chuoi(dong, "DiaChiIp").ShouldBeNull("Test server khong co ket noi that.");
    }

    [Fact]
    public async Task LogRequest_KhiGoiHealth_KhongGhiLogRequest()
    {
        var ct = TestContext.Current.CancellationToken;

        var (stdout, phanHoi) = await ChayAsync(client => GuiAsync(client, HttpMethod.Get, "/health/live", cancellationToken: ct)).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        stdout.ShouldNotContain("/health/live", Case.Sensitive);
    }

    [Fact]
    public async Task Log_KhiThuocTinhCoTenBiMat_GhiBaSaoKhongLoGiaTri()
    {
        var ct = TestContext.Current.CancellationToken;
        var tuyChon = new TuyChonMayChuThu
        {
            MapThem = nhom => nhom.MapGet("log-bi-mat", (ILogger<NhatKyUngDungHttpTests> logger) =>
            {
                GhiLogThu.ThuCheThuocTinh(logger, "mat-khau-canh-gac", "Bearer " + TokenCanhGac, NguoiB);
                return TypedResults.Ok("da-ghi");
            }).AllowAnonymous(),
        };

        var (stdout, phanHoi) = await ChayAsync(client => GuiAsync(client, HttpMethod.Get, TienToApi + "log-bi-mat", cancellationToken: ct), tuyChon).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dong = DocCacDongJson(stdout).Select(d => d.RootElement).Single(d => Chuoi(d, "@mt")?.StartsWith("Thử che thuộc tính", StringComparison.Ordinal) == true);
        Chuoi(dong, "MatKhau").ShouldBe("***");
        Chuoi(dong, "Authorization").ShouldBe("***");
        Chuoi(dong, "NguoiDungId").ShouldBe(NguoiB.ToString("D"), "Thuoc tinh khong bi mat giu nguyen.");
        stdout.ShouldNotContain("mat-khau-canh-gac", Case.Sensitive);
        stdout.ShouldNotContain(TokenCanhGac, Case.Sensitive);
    }

    [Fact]
    public void TaoDiaChiLog_KhiGiaoThucHttpProtobuf_ThemDuongDanLogMotLan()
    {
        FoundationSerilogExtensions.TaoDiaChiLog("http://bo-thu:4318", "http/protobuf").ShouldBe("http://bo-thu:4318/v1/logs");
        FoundationSerilogExtensions.TaoDiaChiLog("http://bo-thu:4318/", "http/protobuf").ShouldBe("http://bo-thu:4318/v1/logs");
        FoundationSerilogExtensions.TaoDiaChiLog("http://bo-thu:4318/v1/logs", "HTTP/PROTOBUF").ShouldBe("http://bo-thu:4318/v1/logs");
        FoundationSerilogExtensions.TaoDiaChiLog("http://bo-thu:4317", "grpc").ShouldBe("http://bo-thu:4317");
        FoundationSerilogExtensions.TaoDiaChiLog("http://bo-thu:4317", null).ShouldBe("http://bo-thu:4317");
    }

    [Fact]
    public async Task SinkOtlp_KhiCoDiaChiExporter_GuiLogToiBoThuHttp()
    {
        var ct = TestContext.Current.CancellationToken;
        var cong = LayCongTrong();
        using var langNghe = new HttpListener();
        langNghe.Prefixes.Add($"http://127.0.0.1:{cong}/");
        langNghe.Start();
        var nhan = Task.Run(
            async () =>
            {
                var boiCanh = await langNghe.GetContextAsync().ConfigureAwait(false);
                var duongDan = boiCanh.Request.Url!.AbsolutePath;
                using var luong = new MemoryStream();
                await boiCanh.Request.InputStream.CopyToAsync(luong, ct).ConfigureAwait(false);
                boiCanh.Response.StatusCode = 200;
                boiCanh.Response.Close();
                return (duongDan, luong.ToArray());
            },
            ct);
        var tuyChon = new TuyChonMayChuThu();
        tuyChon.CauHinh["OTEL_EXPORTER_OTLP_ENDPOINT"] = $"http://127.0.0.1:{cong}";
        tuyChon.CauHinh["OTEL_EXPORTER_OTLP_PROTOCOL"] = "http/protobuf";
        var ma = KhoaMoi();

        var (_, phanHoi) = await ChayAsync(
            client => GuiAsync(client, HttpMethod.Get, TienToApi + "ip", chuThe: NguoiA, header: new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = ma }, cancellationToken: ct),
            tuyChon).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var (duongDan, than) = await nhan.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);
        duongDan.ShouldBe("/v1/logs");
        than.ShouldNotBeEmpty();
        System.Text.Encoding.UTF8.GetString(than).ShouldContain(ma, Case.Sensitive, "Ban ghi OTLP mang CorrelationId cua request.");
    }

    private static int LayCongTrong()
    {
        var lang = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        lang.Start();
        try
        {
            return ((IPEndPoint)lang.LocalEndpoint).Port;
        }
        finally
        {
            lang.Stop();
        }
    }
}
