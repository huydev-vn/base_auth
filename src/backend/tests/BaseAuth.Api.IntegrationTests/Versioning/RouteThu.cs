using BaseAuth.Foundation.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>
/// Mot route (mot phuong thuc HTTP) cua <see cref="EndpointDataSource"/>, tach cac metadata can cho luat DT-API-01, DT-API-07, DT-API-09, DT-QH-04: mau route, ten endpoint (<c>WithName</c>),
/// tag, danh sach <see cref="IAuthorizeData"/>, an danh, ten chinh sach rate limiting, ten module cua nhom route (<see cref="ModuleMetadata"/>).
/// </summary>
internal sealed record RouteThu(string Mau, string PhuongThuc, string? Ten, IReadOnlyList<string> Tag, IReadOnlyList<ChinhSachThu> ChinhSach, bool AnDanh, string? RateLimiting, string? TenModule)
{
    /// <summary>Duyet moi route cua nguon endpoint; moi phuong thuc HTTP cua mot endpoint thanh mot route.</summary>
    public static IReadOnlyList<RouteThu> LietKe(EndpointDataSource nguon)
    {
        ArgumentNullException.ThrowIfNull(nguon);

        var ketQua = new List<RouteThu>();
        foreach (var endpoint in nguon.Endpoints.OfType<RouteEndpoint>())
        {
            var phuongThuc = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? [];
            var chinhSach = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => new ChinhSachThu(a.Policy, a.Roles)).ToList();
            var tag = endpoint.Metadata.GetMetadata<ITagsMetadata>()?.Tags ?? [];
            var rateLimit = endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.RateLimiting.EnableRateLimitingAttribute>()?.PolicyName;
            foreach (var pt in phuongThuc.Count == 0 ? ["*"] : phuongThuc)
            {
                ketQua.Add(new RouteThu(
                    endpoint.RoutePattern.RawText ?? string.Empty,
                    pt,
                    endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName,
                    tag,
                    chinhSach,
                    endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null,
                    rateLimit,
                    endpoint.Metadata.GetMetadata<ModuleMetadata>()?.Ten));
            }
        }

        return ketQua;
    }

    public bool LaApi => Mau.StartsWith("/api/", StringComparison.Ordinal);
}
