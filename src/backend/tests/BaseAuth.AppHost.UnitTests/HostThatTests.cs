using System.Net;
using BaseAuth.Api;
using BaseAuth.Bff;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;
using Xunit;

namespace BaseAuth.AppHost.UnitTests;

/// <summary>KTB-BFF-03, GD2-KHUNG-02: <c>Program.cs</c> that cua Api va Bff map <c>/health/live</c> va <c>/health/ready</c>.</summary>
public sealed class HostThatTests
{
    [Fact]
    public async Task Health_KhiGoiApiThat_LiveVaReadyTra200ThanChiLaTrangThai()
    {
        await using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();

        await KiemTraHealthAsync(nhaMay, "Api").ConfigureAwait(true);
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
