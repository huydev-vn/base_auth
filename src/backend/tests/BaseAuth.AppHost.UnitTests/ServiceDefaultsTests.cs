using System.Net;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Shouldly;
using Xunit;

namespace BaseAuth.AppHost.UnitTests;

/// <summary>KTB-BFF-03 (KC): health check, service discovery va resilience cua <c>ServiceDefaults</c> tren Kestrel that (cong ngau nhien).</summary>
public sealed class ServiceDefaultsTests
{
    private const string TenKiemTraGia = "kiem-tra-phu-thuoc-gia";

    [Fact]
    public async Task HealthReady_KhiHostKhongDangKyKiemTra_TraVe200()
    {
        await using var host = await KhoiDongAsync(sanSang: null).ConfigureAwait(true);

        using var phanHoi = await host.Client.GetAsync(new Uri(ServiceDefaultsExtensions.ReadyPath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task HealthReady_KhiPhuThuocSanSang_Tra200VaThanChiLaTrangThai()
    {
        await using var host = await KhoiDongAsync(sanSang: true).ConfigureAwait(true);

        using var phanHoi = await host.Client.GetAsync(new Uri(ServiceDefaultsExtensions.ReadyPath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await phanHoi.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ShouldBe("Healthy");
    }

    [Fact]
    public async Task HealthReady_KhiPhuThuocKhongSanSang_Tra503ThanKhongLoTenKiemTraHayThongDiep()
    {
        await using var host = await KhoiDongAsync(sanSang: false).ConfigureAwait(true);

        using var phanHoi = await host.Client.GetAsync(new Uri(ServiceDefaultsExtensions.ReadyPath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);
        var than = await phanHoi.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        than.ShouldBe("Unhealthy");
        than.ShouldNotContain(TenKiemTraGia, Case.Insensitive);
        than.ShouldNotContain("npgsql", Case.Insensitive);
    }

    [Fact]
    public async Task HealthLive_KhiPhuThuocKhongSanSang_VanTra200()
    {
        await using var host = await KhoiDongAsync(sanSang: false).ConfigureAwait(true);

        using var phanHoi = await host.Client.GetAsync(new Uri(ServiceDefaultsExtensions.LivePath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await phanHoi.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ShouldBe("Healthy");
    }

    [Fact]
    public async Task HttpClient_KhiGoiTheoTenDichVu_ServiceDiscoveryPhanGiaiVaResilienceHoatDong()
    {
        await using var host = await KhoiDongAsync(sanSang: true).ConfigureAwait(true);
        var builderKhach = Host.CreateApplicationBuilder();
        builderKhach.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["services:backend:http:0"] = host.Client.BaseAddress!.ToString(),
        });
        builderKhach.AddServiceDefaults();
        builderKhach.Services.AddHttpClient("kiem-tra");
        using var khach = builderKhach.Build();
        using var client = khach.Services.GetRequiredService<IHttpClientFactory>().CreateClient("kiem-tra");

        using var phanHoi = await client.GetAsync(new Uri("http://backend/health/live"), TestContext.Current.CancellationToken).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    private static async Task<HostThu> KhoiDongAsync(bool? sanSang)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.AddServiceDefaults();
        if (sanSang is { } giaTri)
        {
            builder.Services.AddHealthChecks().AddCheck(
                TenKiemTraGia,
                () => giaTri ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("npgsql khong ket noi duoc"),
                [ServiceDefaultsExtensions.ReadyTag]);
        }

        var app = builder.Build();
        app.MapDefaultEndpoints();
        await app.StartAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        var client = new HttpClient { BaseAddress = new Uri(app.Urls.Single()) };
        return new HostThu(app, client);
    }

    private sealed class HostThu(WebApplication app, HttpClient client) : IAsyncDisposable
    {
        public HttpClient Client { get; } = client;

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await app.StopAsync().ConfigureAwait(true);
            await app.DisposeAsync().ConfigureAwait(true);
        }
    }
}
