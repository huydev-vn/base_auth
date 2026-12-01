using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Api.OpenApi;
using BaseAuth.Foundation.Api.Versioning;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Infrastructure.Authorization;
using BaseAuth.Foundation.Infrastructure;
using BaseAuth.ServiceDefaults;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// May chu HTTP thu dung dung <c>AddFoundation</c>/<c>UseFoundation</c>/<c>MapApiVersionGroup</c>/<c>MapModuleGroup</c> nhu <c>Program.cs</c>, kem scheme xac thuc thu va endpoint thu
/// (<see cref="EndpointThu"/>) duoi <c>/api/v1/kiem-thu/</c>; TestServer (hoac Kestrel that khi <see cref="TuyChonMayChuThu.DungKestrel"/>).
/// </summary>
public sealed class MayChuHttpThu : IAsyncDisposable
{
    public const string HeaderDiaChiKetNoi = "X-Thu-Remote-Ip";

    private MayChuHttpThu(WebApplication ungDung, HttpClient client, BoGhiLogThu nhatKy)
    {
        UngDung = ungDung;
        Client = client;
        NhatKy = nhatKy;
    }

    public WebApplication UngDung { get; }

    public HttpClient Client { get; }

    public BoGhiLogThu NhatKy { get; }

    public static async Task<MayChuHttpThu> TaoAsync(TuyChonMayChuThu? tuyChon = null)
    {
        tuyChon ??= new TuyChonMayChuThu();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = tuyChon.MoiTruong, ContentRootPath = AppContext.BaseDirectory });
        if (tuyChon.DungKestrel)
        {
            _ = builder.WebHost.UseUrls("http://127.0.0.1:0");
        }
        else
        {
            _ = builder.WebHost.UseTestServer();
        }

        builder.AddServiceDefaults();
        var nhatKy = new BoGhiLogThu();
        builder.Logging.ClearProviders();
        _ = builder.Logging.SetMinimumLevel(LogLevel.Trace).AddProvider(nhatKy);
        _ = builder.Configuration.AddInMemoryCollection(tuyChon.CauHinh);

        builder.AddFoundation();
        DangKyXacThucVaChuThe(builder);
        if (tuyChon.ChuoiKetNoiCsdl is { } chuoi)
        {
            // Testcontainers khong co TLS: ha yeu cau TLS bang co tuong minh (BM-MM-03, DV-05), nhu HostSanSangTests.
            _ = builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:baseauth-db"] = chuoi, ["Foundation:KetNoiCsdl:ChoPhepHaYeuCauTls"] = "true" });
            // HybridCache ngoai Development bat buoc ConnectionStrings:valkey (BM-CHUNG-03); test nay khong dung L2 nen dat dia chi khong ket noi (abortConnect=false).
            if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("valkey")))
            {
                _ = builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:valkey"] = "127.0.0.1:1,abortConnect=false" });
            }

            _ = builder.Services.AddFoundationInfrastructure(builder.Configuration);
            _ = builder.Services.AddModuleDbContext<TestDbContext>(new ModuleThu());
        }
        else
        {
            // Khong CSDL: van dung IChuTheHienTai that tu claim (Foundation.Infrastructure) cho handler quyen han.
            builder.Services.TryAddScoped<ChuTheHienTaiScope>();
            builder.Services.TryAddScoped<IChuTheHienTai, ChuTheHienTaiHttp>();
        }

        tuyChon.TuyChinhDichVu?.Invoke(builder);
        var app = builder.Build();
        DatMiddlewareGiaLapDiaChi(app, tuyChon);
        _ = app.UseFoundation();
        var nhomModule = app.MapApiVersionGroup().MapModuleGroup(new ModuleThu());
        _ = nhomModule.MapEndpointThu(coCsdl: tuyChon.ChuoiKetNoiCsdl is not null);
        tuyChon.MapThem?.Invoke(nhomModule);
        app.MapDefaultEndpoints();
        if (tuyChon.MapTaiLieuOpenApi)
        {
            _ = app.MapOpenApiDocument(yeuCauXacThuc: false);
        }

        await app.StartAsync().ConfigureAwait(false);
        var client = tuyChon.DungKestrel
            ? new HttpClient { BaseAddress = new Uri(LayDiaChiKestrel(app)) }
            : app.GetTestClient();
        return new MayChuHttpThu(app, client, nhatKy);
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await UngDung.StopAsync().ConfigureAwait(false);
        await UngDung.DisposeAsync().ConfigureAwait(false);
    }

    private static void DangKyXacThucVaChuThe(WebApplicationBuilder builder)
    {
        _ = builder.Services.AddAuthentication(XacThucThuHandler.TenScheme)
            .AddScheme<AuthenticationSchemeOptions, XacThucThuHandler>(XacThucThuHandler.TenScheme, null);
        // Port KTB-GT-08 gia chi trong project test (PhanQuyen, NhatKy cai that o GD3).
        _ = builder.Services.AddSingleton<QuyenHanProviderGia>();
        _ = builder.Services.AddSingleton<IQuyenHanProvider>(sp => sp.GetRequiredService<QuyenHanProviderGia>());
        _ = builder.Services.AddSingleton<SuKienAnNinhServiceGia>();
        _ = builder.Services.AddSingleton<ISuKienAnNinhService>(sp => sp.GetRequiredService<SuKienAnNinhServiceGia>());
        _ = builder.Services.AddAuthorizationBuilder()
            .AddPolicy(EndpointThu.QuyenThu, chinhSach => chinhSach.RequireClaim("quyen", EndpointThu.QuyenThu));
    }

    private static void DatMiddlewareGiaLapDiaChi(WebApplication app, TuyChonMayChuThu tuyChon)
    {
        _ = app.Use(async (ngu, tiep) =>
        {
            if (ngu.Request.Headers.TryGetValue(HeaderDiaChiKetNoi, out var diaChi) && System.Net.IPAddress.TryParse(diaChi.ToString(), out var ip))
            {
                ngu.Connection.RemoteIpAddress = ip;
            }
            else if (tuyChon.DiaChiKetNoi is not null)
            {
                ngu.Connection.RemoteIpAddress = tuyChon.DiaChiKetNoi;
            }

            await tiep(ngu).ConfigureAwait(false);
        });
    }

    private static string LayDiaChiKestrel(WebApplication app) =>
        app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
}
