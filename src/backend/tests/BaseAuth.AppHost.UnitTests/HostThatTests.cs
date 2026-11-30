using System.Net;
using BaseAuth.Api;
using BaseAuth.Bff;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace BaseAuth.AppHost.UnitTests;

/// <summary>
/// KTB-BFF-03, GD2-KHUNG-02: <c>Program.cs</c> that cua Api va Bff map <c>/health/live</c> va <c>/health/ready</c>. Api co check PostgreSQL (GD2-BB-03, QD-032 (d)) nen khi chua
/// cau hinh chuoi ket noi thi <c>/health/ready</c> la <c>503</c> (dong khi loi); nghiem thu 200 khi PostgreSQL san sang va 503 khi dung PostgreSQL nam o
/// <c>BaseAuth.Api.IntegrationTests</c> (Testcontainers).
/// </summary>
public sealed class HostThatTests
{
    [Fact]
    public async Task Health_KhiGoiApiThatChuaCauHinhPostgreSql_LiveTra200ReadyTra503()
    {
        await using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();
        using var client = nhaMay.CreateClient();

        using var live = await client.GetAsync(new Uri(ServiceDefaultsExtensions.LivePath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);
        using var ready = await client.GetAsync(new Uri(ServiceDefaultsExtensions.ReadyPath, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);

        live.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await live.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ShouldBe("Healthy");
        ready.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        (await ready.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ShouldBe("Unhealthy", "Than chi la chuoi trang thai, khong lo chi tiet loi.");
    }

    [Fact]
    public async Task Health_KhiGoiBffThat_LiveVaReadyTra200ThanChiLaTrangThai()
    {
        await using var nhaMay = new WebApplicationFactory<BffEntryPoint>();

        await KiemTraHealthAsync(nhaMay, "Bff").ConfigureAwait(true);
    }

    private static async Task KiemTraHealthAsync<T>(WebApplicationFactory<T> nhaMay, string tenHost)
        where T : class
    {
        using var client = nhaMay.CreateClient();

        foreach (var duongDan in new[] { ServiceDefaultsExtensions.LivePath, ServiceDefaultsExtensions.ReadyPath })
        {
            using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), TestContext.Current.CancellationToken).ConfigureAwait(true);

            phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK, $"{tenHost} {duongDan}");
            (await phanHoi.Content.ReadAsStringAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).ShouldBe("Healthy");
        }
    }
}
