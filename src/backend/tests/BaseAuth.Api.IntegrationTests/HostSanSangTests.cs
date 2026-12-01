using System.Net;
using System.Net.Sockets;
using BaseAuth.Api;
using BaseAuth.Foundation.Infrastructure;
using BaseAuth.Foundation.Infrastructure.Health;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Testcontainers.PostgreSql;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Host Api that (<c>Program.cs</c>) voi PostgreSQL that: <c>/health/ready</c> (KTB-BFF-03, nghiem thu (h) cua GD2-BB-03 con thieu tu GD2-KHUNG-02) va migration luc
/// khoi dong theo moi truong (KTB-DL-05, CSDL-22, nghiem thu (g)).
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class HostSanSangTests(PostgreSqlFixture postgres)
{
    private const string DuongDanReady = "/health/ready";

    private const string DuongDanLive = "/health/live";

    private static WebApplicationFactory<ApiEntryPoint> TaoNhaMay(string chuoiKetNoi, string moiTruong, string? chuoiValkey = null, bool choPhepHaTls = true, bool khongDatValkeyMacDinh = false) =>
        new WebApplicationFactory<ApiEntryPoint>().WithWebHostBuilder(builder =>
        {
            _ = builder.UseEnvironment(moiTruong);
            _ = builder.UseSetting("ConnectionStrings:baseauth-db", chuoiKetNoi);
            if (choPhepHaTls)
            {
                // Testcontainers khong co TLS: ha yeu cau TLS bang co tuong minh (BM-MM-03, DV-05).
                _ = builder.UseSetting("Foundation:KetNoiCsdl:ChoPhepHaYeuCauTls", "true");
            }
            // HybridCache ngoai Development bat buoc ConnectionStrings:valkey (BM-CHUNG-03): test khong ban ve Valkey dung dia chi khong ket noi (ready se 503 vi Valkey chet).
            chuoiValkey ??= !khongDatValkeyMacDinh && !string.Equals(moiTruong, Environments.Development, StringComparison.Ordinal) ? "127.0.0.1:1,connectTimeout=500,abortConnect=false" : null;
            if (chuoiValkey is not null)
            {
                _ = builder.UseSetting("ConnectionStrings:valkey", chuoiValkey);
            }

            _ = builder.ConfigureTestServices(dichVu => dichVu.AddModuleDbContext<TestDbContext>(new ModuleThu()));
        });

    private static async Task<HttpStatusCode> LayMaAsync(HttpClient client, string duongDan, CancellationToken ct)
    {
        using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), ct).ConfigureAwait(false);
        return phanHoi.StatusCode;
    }

    private static int LayCongTrong()
    {
        var lang = new TcpListener(IPAddress.Loopback, 0);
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

    [Fact]
    public void HealthTags_KhiSoSanhVoiServiceDefaults_BangNhau()
    {
        HealthTags.Ready.ShouldBe(ServiceDefaultsExtensions.ReadyTag);
    }

    [Fact]
    public async Task Production_KhiChuoiKetNoiKhongVerifyFullVaKhongCoCoHaTls_HostKhongKhoiDong()
    {
        var chuoi = await postgres.TaoCsdlTrongAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Production, choPhepHaTls: false);

        var loi = Should.Throw<Exception>(() => nhaMay.CreateClient());

        loi.ToString().ShouldContain("BM-MM-03");
    }

    [Fact]
    public async Task Production_KhiCsdlTrong_HostKhongTaoBangVaReadyTra503()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTrongAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Production);
        using var client = nhaMay.CreateClient();

        (await LayMaAsync(client, DuongDanLive, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.ServiceUnavailable);

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname NOT IN ('pg_catalog', 'information_schema', 'pg_toast') AND c.relkind IN ('r','v','m','p')").ConfigureAwait(true)).ShouldBe(0, "Host Production khong duoc tao bang nao (CSDL-22).");
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM pg_namespace WHERE nspname = 'kiem_thu'").ConfigureAwait(true)).ShouldBe(0, "Khong tao ca schema cua module.");
    }

    [Fact]
    public async Task Production_KhiDaApDungMigrationBangBundleVaCoValkey_ReadyTra200()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var congValkey = LayCongTrong();
        var container = new ContainerBuilder(BoNhoDemValkeyTests.AnhValkey)
            .WithPortBinding(congValkey, BoNhoDemValkeyTests.CongTrongContainer)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(BoNhoDemValkeyTests.CongTrongContainer))
            .Build();
        try
        {
            await container.StartAsync(ct).ConfigureAwait(true);
            using var nhaMay = TaoNhaMay(chuoi, Environments.Production, chuoiValkey: $"127.0.0.1:{congValkey},connectTimeout=3000");
            using var client = nhaMay.CreateClient();

            (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        }
        finally
        {
            await container.DisposeAsync().ConfigureAwait(true);
        }
    }

    [Fact]
    public async Task Production_KhiThieuChuoiKetNoiValkey_HostKhongKhoiDongTheoBmChung03()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Production, khongDatValkeyMacDinh: true);

        var loi = Should.Throw<Exception>(() => nhaMay.CreateClient());

        loi.ToString().ShouldContain("ConnectionStrings:valkey");
    }

    [Fact]
    public async Task Development_KhiCsdlTrong_TuApDungMigrationVaReadyTra200()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTrongAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Development);
        using var client = nhaMay.CreateClient();

        (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM information_schema.tables WHERE table_schema = 'kiem_thu' AND table_name IN ('outbox','inbox','idempotency_key','vai_tro_thu','__ef_migrations_history')").ConfigureAwait(true)).ShouldBe(5);
    }

    [Fact]
    public async Task Ready_KhiChuaCauHinhChuoiKetNoiPostgreSql_Tra503NhungLiveVan200()
    {
        var ct = TestContext.Current.CancellationToken;
        using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();
        using var client = nhaMay.CreateClient();

        (await LayMaAsync(client, DuongDanLive, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);
        (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task Ready_KhiValkeyDuocCauHinhNhungKhongKhaDung_Tra503VaKhongCauHinhThiBoQua()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var congDong = LayCongTrong();

        using (var khongValkey = TaoNhaMay(chuoi, Environments.Development))
        using (var client = khongValkey.CreateClient())
        {
            (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK, "Valkey chi duoc kiem khi cau hinh bat.");
        }

        using var coValkey = TaoNhaMay(chuoi, Environments.Development, chuoiValkey: $"127.0.0.1:{congDong},connectTimeout=1000,abortConnect=false");
        using var clientCo = coValkey.CreateClient();
        (await LayMaAsync(clientCo, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task Ready_KhiDungContainerPostgreSqlRoiChayLai_503RoiTro200()
    {
        var ct = TestContext.Current.CancellationToken;
        var cong = LayCongTrong();
        var container = new PostgreSqlBuilder(PostgreSqlFixture.AnhPostgres).WithPortBinding(cong, 5432).Build();
        try
        {
            await container.StartAsync(ct).ConfigureAwait(true);
            using var nhaMay = TaoNhaMay(container.GetConnectionString(), Environments.Development);
            using var client = nhaMay.CreateClient();

            (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK);

            await container.StopAsync(ct).ConfigureAwait(true);
            (await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.ServiceUnavailable, "Dung PostgreSQL thi /health/ready phai tra 503 (KTB-BFF-03).");
            (await LayMaAsync(client, DuongDanLive, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.OK, "Live van song khi phu thuoc chet.");

            await container.StartAsync(ct).ConfigureAwait(true);
            var tro200 = false;
            for (var lan = 0; lan < 60 && !tro200; lan++)
            {
                tro200 = await LayMaAsync(client, DuongDanReady, ct).ConfigureAwait(true) == HttpStatusCode.OK;
                if (!tro200)
                {
                    await Task.Delay(TimeSpan.FromSeconds(1), ct).ConfigureAwait(true);
                }
            }

            tro200.ShouldBeTrue("Chay lai PostgreSQL thi /health/ready phai tro lai 200 trong 60 giay.");
        }
        finally
        {
            await container.DisposeAsync().ConfigureAwait(true);
        }
    }
}
