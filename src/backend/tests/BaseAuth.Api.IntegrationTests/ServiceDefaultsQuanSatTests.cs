using System.Diagnostics;
using System.Diagnostics.Metrics;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-06</c> (NK-12): <c>ServiceDefaults</c> lay mau trace <c>ParentBased(TraceIdRatioBased(ty le))</c> theo <c>OpenTelemetry:SamplingRatio</c>, dang ky nguon
/// <c>BaseAuth.*</c> cho trace va metric; ty le ngoai [0, 1] lam host that bai khi khoi tao.
/// </summary>
public sealed class ServiceDefaultsQuanSatTests
{
    private const string NguonThu = "BaseAuth.Thu.QuanSat";

    private sealed class BoThuThapTrace : BaseProcessor<Activity>
    {
        public List<string> TenDaThu { get; } = [];

        public override void OnEnd(Activity data)
        {
            ArgumentNullException.ThrowIfNull(data);
            lock (TenDaThu)
            {
                TenDaThu.Add(data.Source.Name + "|" + data.OperationName);
            }
        }
    }

    private sealed class BoXuatMetricThu : BaseExporter<Metric>
    {
        public List<string> TenDaXuat { get; } = [];

        public override ExportResult Export(in Batch<Metric> batch)
        {
            foreach (var metric in batch)
            {
                lock (TenDaXuat)
                {
                    TenDaXuat.Add(metric.Name);
                }
            }

            return ExportResult.Success;
        }
    }

    private static async Task<WebApplication> TaoAsync(string? tyLe, BoThuThapTrace trace, BoXuatMetricThu? metric = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production", ContentRootPath = AppContext.BaseDirectory });
        _ = builder.WebHost.UseTestServer();
        if (tyLe is not null)
        {
            _ = builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { [ServiceDefaultsExtensions.KhoaTyLeLayMau] = tyLe });
        }

        _ = builder.AddServiceDefaults();
        _ = builder.Services.ConfigureOpenTelemetryTracerProvider(b => b.AddProcessor(trace));
        if (metric is not null)
        {
            _ = builder.Services.ConfigureOpenTelemetryMeterProvider(b => b.AddReader(new BaseExportingMetricReader(metric)));
        }

        var app = builder.Build();
        _ = app.MapGet("/ping", () => TypedResults.Ok("pong"));
        await app.StartAsync().ConfigureAwait(false);
        return app;
    }

    [Fact]
    public async Task LayMau_KhiTyLeMotHoacMacDinh_RequestVaNguonBaseAuthDuocGhiNhan()
    {
        var ct = TestContext.Current.CancellationToken;
        var trace = new BoThuThapTrace();
        await using var app = await TaoAsync(null, trace).ConfigureAwait(true);
        using var nguon = new ActivitySource(NguonThu);

        using var phanHoi = await app.GetTestClient().GetAsync(new Uri("/ping", UriKind.Relative), ct).ConfigureAwait(true);
        using (var hoatDong = nguon.StartActivity("viec-thu"))
        {
            hoatDong.ShouldNotBeNull("Nguon BaseAuth.* duoc dang ky (DT-KHAC-09).");
        }

        phanHoi.EnsureSuccessStatusCode();
        lock (trace.TenDaThu)
        {
            trace.TenDaThu.Contains(NguonThu + "|viec-thu", StringComparer.Ordinal).ShouldBeTrue();
        }
    }

    [Theory]
    [InlineData("0", SamplingDecision.Drop)]
    [InlineData("1", SamplingDecision.RecordAndSample)]
    [InlineData(null, SamplingDecision.RecordAndSample)]
    public void BoLayMau_KhiTraceGoc_QuyetDinhTheoTyLe(string? tyLe, SamplingDecision mongDoi)
    {
        var bo = ServiceDefaultsExtensions.TaoBoLayMau(TaoCauHinh(tyLe));

        bo.ShouldSample(new SamplingParameters(default, ActivityTraceId.CreateRandom(), "goc", ActivityKind.Server)).Decision.ShouldBe(mongDoi);
    }

    [Fact]
    public void BoLayMau_KhiTraceChaDaDuocLayMau_TheoQuyetDinhCuaCha()
    {
        var bo = ServiceDefaultsExtensions.TaoBoLayMau(TaoCauHinh("0"));
        var cha = new ActivityContext(ActivityTraceId.CreateRandom(), ActivitySpanId.CreateRandom(), ActivityTraceFlags.Recorded, isRemote: true);

        bo.ShouldSample(new SamplingParameters(cha, cha.TraceId, "con", ActivityKind.Server)).Decision.ShouldBe(SamplingDecision.RecordAndSample, "ParentBased: theo cha da lay mau (NK-12).");
    }

    private static IConfiguration TaoCauHinh(string? tyLe) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(tyLe is null ? [] : new Dictionary<string, string?>(StringComparer.Ordinal) { [ServiceDefaultsExtensions.KhoaTyLeLayMau] = tyLe })
            .Build();

    [Theory]
    [InlineData("-0.1")]
    [InlineData("1.5")]
    [InlineData("nhieu")]
    public async Task LayMau_KhiTyLeNgoaiKhoang_HostThatBai(string tyLe)
    {
        var trace = new BoThuThapTrace();

        _ = await Should.ThrowAsync<InvalidOperationException>(async () =>
        {
            var app = await TaoAsync(tyLe, trace).ConfigureAwait(false);
            await app.DisposeAsync().ConfigureAwait(false);
        }).ConfigureAwait(true);
    }

    private sealed class MayGiaLoiTamThoi : HttpMessageHandler
    {
        private int _soLanGoi;

        public int SoLanGoi => Volatile.Read(ref _soLanGoi);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(Interlocked.Increment(ref _soLanGoi) == 1 ? System.Net.HttpStatusCode.ServiceUnavailable : System.Net.HttpStatusCode.OK));
    }

    [Fact]
    public async Task HttpClient_KhiGoiRaNgoaiGapLoiTamThoi_ResilienceMacDinhThuLaiRoiThanhCong()
    {
        var ct = TestContext.Current.CancellationToken;
        var mayGia = new MayGiaLoiTamThoi();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production", ContentRootPath = AppContext.BaseDirectory });
        _ = builder.WebHost.UseTestServer();
        _ = builder.AddServiceDefaults();
        _ = builder.Services.AddHttpClient("ben-ngoai", client => client.BaseAddress = new Uri("http://ben-ngoai.invalid/")).ConfigurePrimaryHttpMessageHandler(() => mayGia);
        var app = builder.Build();
        await app.StartAsync(ct).ConfigureAwait(true);
        try
        {
            using var phanHoi = await app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("ben-ngoai").GetAsync(new Uri("ping", UriKind.Relative), ct).ConfigureAwait(true);

            phanHoi.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK, "Polly v8 qua Microsoft.Extensions.Http.Resilience: 503 duoc thu lai (ServiceDefaults).");
            mayGia.SoLanGoi.ShouldBe(2);
        }
        finally
        {
            await app.DisposeAsync().ConfigureAwait(true);
        }
    }

    [Fact]
    public async Task Metric_KhiMeterTenBaseAuth_DuocXuatQuaMeterProvider()
    {
        var trace = new BoThuThapTrace();
        var metric = new BoXuatMetricThu();
        await using var app = await TaoAsync(null, trace, metric).ConfigureAwait(true);
        using var meter = new Meter("BaseAuth.Thu.QuanSat");
        var dem = meter.CreateCounter<long>("baseauth.foundation.thu_quan_sat");

        dem.Add(1);
        _ = app.Services.GetRequiredService<MeterProvider>().ForceFlush(10_000);

        lock (metric.TenDaXuat)
        {
            metric.TenDaXuat.Contains("baseauth.foundation.thu_quan_sat", StringComparer.Ordinal).ShouldBeTrue("Meter BaseAuth.* duoc dang ky (DT-KHAC-09, NK-12).");
        }
    }
}
