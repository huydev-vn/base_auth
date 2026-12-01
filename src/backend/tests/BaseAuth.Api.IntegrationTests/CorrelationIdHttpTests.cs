using System.Diagnostics;
using System.Net;
using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 3 (API-17 muc 3): ma tuong quan cua request vao dong <c>correlation_id</c> cua outbox (su kien kiem toan), tag <c>Activity</c> <c>correlation_id</c>,
/// va <c>X-Correlation-Id</c> tren HTTP di ra qua <c>HttpClient</c> tu DI (handler mac dinh <c>ConfigureHttpClientDefaults</c>).
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class CorrelationIdHttpTests(PostgreSqlFixture postgres)
{
    private const string TenClientGia = "may-gia";

    private sealed class HandlerGhiNhan : HttpMessageHandler
    {
        public List<HttpRequestMessage> DaNhan { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            DaNhan.Add(request);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }

    [Fact]
    public async Task Outbox_KhiRequestGhiDuLieuKemMaTuongQuanHopLe_DongKiemToanMangDungCorrelationId()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        var ma = KhoaMoi();
        var header = new Dictionary<string, string>(Khoa(KhoaMoi()), StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = ma };

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "vai-tro", """{"ma":"tuong-quan","ten":"Tuong quan"}""", NguoiA, header, ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Created);
        LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldBe(ma);
        var tenKieu = typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName;
        (await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, $"SELECT correlation_id FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieu}'").ConfigureAwait(true)).ShouldBe(ma);
        (await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, $"SELECT noi_dung::text FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieu}'").ConfigureAwait(true)).ShouldNotBeNull().ShouldContain(ma);
    }

    [Fact]
    public async Task Outbox_KhiMaTuongQuanKhongHopLe_DongKiemToanMangMaMoiKhopDungHeaderResponse()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        var header = new Dictionary<string, string>(Khoa(KhoaMoi()), StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = "<script>" };

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "vai-tro", """{"ma":"tuong-quan-xau","ten":"Tuong quan"}""", NguoiA, header, ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Created);
        var maResponse = LayHeader(phanHoi, HttpHeaderNames.CorrelationId).ShouldNotBeNull();
        DinhDangUuid.LaHopLe(maResponse).ShouldBeTrue();
        var tenKieu = typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName;
        (await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, $"SELECT correlation_id FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieu}'").ConfigureAwait(true)).ShouldBe(maResponse);
    }

    [Fact]
    public async Task Activity_KhiRequestCoMaTuongQuan_ActivityCuaRequestCoTagCorrelationId()
    {
        var ct = TestContext.Current.CancellationToken;
        var ma = KhoaMoi();
        var thay = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var nguoiNghe = new ActivityListener
        {
            ShouldListenTo = nguon => string.Equals(nguon.Name, "Microsoft.AspNetCore", StringComparison.Ordinal),
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = hoatDong =>
            {
                if (hoatDong.GetTagItem(CorrelationIdMiddleware.TenTagActivity) is string giaTri && string.Equals(giaTri, ma, StringComparison.Ordinal))
                {
                    _ = thay.TrySetResult(giaTri);
                }
            },
        };
        ActivitySource.AddActivityListener(nguoiNghe);
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ip-an-danh", header: new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = ma }, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        CorrelationIdMiddleware.TenTagActivity.ShouldBe("correlation_id");
        // Activity cua hosting dung sau khi response gui di nen cho tuong minh, khong gia dinh da dung.
        (await thay.Task.WaitAsync(TimeSpan.FromSeconds(10), ct).ConfigureAwait(true)).ShouldBe(ma, "Activity cua request phai mang tag correlation_id.");
    }

    [Fact]
    public async Task HttpClientTuDi_KhiGoiRaTrongRequest_GuiXCorrelationIdCuaRequest()
    {
        var ct = TestContext.Current.CancellationToken;
        var mayGia = new HandlerGhiNhan();
        var tuyChon = new TuyChonMayChuThu
        {
            TuyChinhDichVu = builder => builder.Services.AddHttpClient(TenClientGia, client => client.BaseAddress = new Uri("http://may-gia.invalid/")).ConfigurePrimaryHttpMessageHandler(() => mayGia),
            MapThem = nhom => nhom.MapGet("goi-ra", async (IHttpClientFactory nhaMay, CancellationToken huy) =>
            {
                using var phanHoi = await nhaMay.CreateClient(TenClientGia).GetAsync(new Uri("ben-ngoai", UriKind.Relative), huy).ConfigureAwait(false);
                return TypedResults.Ok((int)phanHoi.StatusCode);
            }).AllowAnonymous(),
        };
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
        var ma = KhoaMoi();

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "goi-ra", header: new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.CorrelationId] = ma }, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var daNhan = mayGia.DaNhan.ShouldHaveSingleItem();
        daNhan.Headers.GetValues(HttpHeaderNames.CorrelationId).ShouldBe([ma]);
    }

    [Fact]
    public async Task CorrelationIdDelegatingHandler_KhiKhongCoRequestHoacDaCoHeader_KhongThemVaKhongGhiDe()
    {
        var ct = TestContext.Current.CancellationToken;
        var ghiNhan = new HandlerGhiNhan();
        using var khongRequest = new HttpClient(new CorrelationIdDelegatingHandler(new HttpContextAccessor()) { InnerHandler = ghiNhan });

        using var truoc = await khongRequest.GetAsync(new Uri("http://may-gia.invalid/a"), ct).ConfigureAwait(true);

        ghiNhan.DaNhan.ShouldHaveSingleItem().Headers.Contains(HttpHeaderNames.CorrelationId).ShouldBeFalse("Tac vu nen khong co request: khong them header.");

        using var nhaCungCap = new ServiceCollection().BuildServiceProvider();
        var ngu = new DefaultHttpContext { RequestServices = nhaCungCap };
        var maCuaRequest = BaseAuth.Foundation.Api.Http.HttpContextExtensions.LayCorrelationId(ngu);
        using var coRequest = new HttpClient(new CorrelationIdDelegatingHandler(new HttpContextAccessor { HttpContext = ngu }) { InnerHandler = ghiNhan });
        using var yeuCau = new HttpRequestMessage(HttpMethod.Get, new Uri("http://may-gia.invalid/b"));
        _ = yeuCau.Headers.TryAddWithoutValidation(HttpHeaderNames.CorrelationId, "ma-da-co");

        using var sau = await coRequest.SendAsync(yeuCau, ct).ConfigureAwait(true);

        ghiNhan.DaNhan[^1].Headers.GetValues(HttpHeaderNames.CorrelationId).ShouldBe(["ma-da-co"]);

        using var chuaCo = await coRequest.GetAsync(new Uri("http://may-gia.invalid/c"), ct).ConfigureAwait(true);

        ghiNhan.DaNhan[^1].Headers.GetValues(HttpHeaderNames.CorrelationId).ShouldBe([maCuaRequest]);
    }
}
