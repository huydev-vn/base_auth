using System.Net;
using System.Text.Json;
using BaseAuth.Api.IntegrationTests.Routing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Lay <see cref="EndpointDataSource"/> va <c>/openapi/v1.json</c> tu host Api that (<c>Program.cs</c>, moi truong Development cua <c>WebApplicationFactory</c>; khong can PostgreSQL: giong <c>Ready_KhiChuaCauHinh...</c>)
/// va tu may chu thu (<see cref="MayChuHttpThu"/>) dang ky nhieu endpoint thu de chung minh luat bat duoc vi pham.
/// </summary>
internal static class HostApiThat
{
    /// <summary>Moi route cua host Api that o moi truong Development (mac dinh cua <c>WebApplicationFactory</c>).</summary>
    public static IReadOnlyList<RouteThu> LietKeRoute()
    {
        using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();
        return RouteThu.LietKe(nhaMay.Services.GetRequiredService<EndpointDataSource>());
    }

    /// <summary>
    /// Host Api that (<c>Program.cs</c>) o moi truong <paramref name="moiTruong"/> voi cau hinh toi thieu cho Production (chuoi ket noi PostgreSQL verify-full va Valkey gia, khong ket noi thuc: /health/ready khong duoc goi,
    /// migration khong chay o Production nen khong can CSDL). Dung de chung minh <c>/scalar</c> va <c>/openapi/*</c> khong duoc map ngoai Development (DT-API-07, API-20, BM-HDR-02).
    /// </summary>
    public static WebApplicationFactory<ApiEntryPoint> TaoNhaMayMoiTruong(string moiTruong)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moiTruong);

        return new WebApplicationFactory<ApiEntryPoint>().WithWebHostBuilder(builder =>
        {
            _ = builder.UseEnvironment(moiTruong);
            _ = builder.UseSetting("ConnectionStrings:baseauth-db", "Host=127.0.0.1;Port=1;Database=khong_ket_noi;Username=khong;Password=khong;SSL Mode=VerifyFull");
            _ = builder.UseSetting("ConnectionStrings:valkey", "127.0.0.1:1,connectTimeout=500,abortConnect=false");
        });
    }

    /// <summary>Moi route cua host Api that o moi truong <paramref name="moiTruong"/> (xem <see cref="TaoNhaMayMoiTruong"/>).</summary>
    public static IReadOnlyList<RouteThu> LietKeRoute(string moiTruong)
    {
        using var nhaMay = TaoNhaMayMoiTruong(moiTruong);
        return RouteThu.LietKe(nhaMay.Services.GetRequiredService<EndpointDataSource>());
    }

    /// <summary>Tai lieu <c>/openapi/v1.json</c> cua host Api that (Development: an danh).</summary>
    public static async Task<JsonDocument> LayOpenApiAsync(CancellationToken cancellationToken)
    {
        using var nhaMay = new WebApplicationFactory<ApiEntryPoint>();
        using var client = nhaMay.CreateClient();
        using var phanHoi = await client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative), cancellationToken).ConfigureAwait(false);
        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        return JsonDocument.Parse(await phanHoi.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Moi route va tai lieu OpenAPI cua may chu thu (route duoi <c>/api/v1/kiem-thu/</c>, khong CSDL).</summary>
    public static async Task<(IReadOnlyList<RouteThu> Route, JsonDocument OpenApi)> LayTuMayChuThuAsync(CancellationToken cancellationToken)
    {
        var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { MoiTruong = "Development", MapTaiLieuOpenApi = true }).ConfigureAwait(false);
        try
        {
            var route = RouteThu.LietKe(may.UngDung.Services.GetRequiredService<EndpointDataSource>());
            using var phanHoi = await may.Client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative), cancellationToken).ConfigureAwait(false);
            phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
            return (route, JsonDocument.Parse(await phanHoi.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false)));
        }
        finally
        {
            await may.DisposeAsync().ConfigureAwait(false);
        }
    }
}
