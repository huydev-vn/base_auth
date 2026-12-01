using BaseAuth.Foundation.Infrastructure.Health;
using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Health check Valkey that (Testcontainers, cung major voi <c>ServiceImages.ValkeyTag</c> cua AppHost): chi kiem khi cau hinh bat (KTB-BFF-03).</summary>
public sealed class ValkeyHealthCheckTests
{
    private const string AnhValkey = "valkey/valkey:9.0.1";

    private static int LayCongTrong()
    {
        var lang = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        lang.Start();
        try
        {
            return ((System.Net.IPEndPoint)lang.LocalEndpoint).Port;
        }
        finally
        {
            lang.Stop();
        }
    }

    private static IConfiguration TaoCauHinh(string? chuoiKetNoi) =>
        new ConfigurationBuilder().AddInMemoryCollection(chuoiKetNoi is null
            ? []
            : new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:valkey"] = chuoiKetNoi }).Build();

    [Fact]
    public async Task Kiem_KhiChuaCauHinhValkey_HealthyVoiMoTaKhongBatVaKhongMoKetNoi()
    {
        var kiemTra = new ValkeyHealthCheck(TaoCauHinh(null));

        var ketQua = await kiemTra.CheckHealthAsync(new HealthCheckContext(), TestContext.Current.CancellationToken).ConfigureAwait(true);

        ketQua.Status.ShouldBe(HealthStatus.Healthy);
        ketQua.Description.ShouldNotBeNull().ShouldContain("không bật");
    }

    [Fact]
    public async Task Kiem_KhiValkeyChayRoiDung_HealthyRoiUnhealthyRoiHealthyLai()
    {
        var ct = TestContext.Current.CancellationToken;
        const int congTrongContainer = 6379;
        var congMay = LayCongTrong();
        var container = new ContainerBuilder(AnhValkey)
            .WithPortBinding(congMay, congTrongContainer)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(congTrongContainer))
            .Build();
        try
        {
            await container.StartAsync(ct).ConfigureAwait(true);
            // Cong may co dinh de sau khi dung roi chay lai van cung dia chi (cong ngau nhien se doi khi khoi dong lai container).
            var chuoi = $"127.0.0.1:{congMay},connectTimeout=3000";
            var kiemTra = new ValkeyHealthCheck(TaoCauHinh(chuoi));

            (await kiemTra.CheckHealthAsync(new HealthCheckContext(), ct).ConfigureAwait(true)).Status.ShouldBe(HealthStatus.Healthy);

            await container.StopAsync(ct).ConfigureAwait(true);
            (await kiemTra.CheckHealthAsync(new HealthCheckContext(), ct).ConfigureAwait(true)).Status.ShouldBe(HealthStatus.Unhealthy);

            await container.StartAsync(ct).ConfigureAwait(true);
            var healthy = false;
            for (var lan = 0; lan < 30 && !healthy; lan++)
            {
                healthy = (await kiemTra.CheckHealthAsync(new HealthCheckContext(), ct).ConfigureAwait(true)).Status == HealthStatus.Healthy;
                if (!healthy)
                {
                    await Task.Delay(TimeSpan.FromSeconds(1), ct).ConfigureAwait(true);
                }
            }

            healthy.ShouldBeTrue();
            await kiemTra.DisposeAsync().ConfigureAwait(true);
        }
        finally
        {
            await container.DisposeAsync().ConfigureAwait(true);
        }
    }
}
