using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using BaseAuth.Foundation.Api.Concurrency;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Ket qua thanh cong cua <c>Result</c> (API-05): ma 2xx, than JSON (neu co), <c>Location</c> dung ten endpoint lay (<c>201</c>), <c>ETag</c> manh tu token dong thoi (API-14).
/// </summary>
public sealed class KetQuaThanhCongHttp : IResult, IKetQuaHttpCoTheLuu
{
    private readonly object? _than;

    private readonly string? _tenEndpointLay;

    private readonly object? _giaTriRoute;

    public KetQuaThanhCongHttp(int maTrangThai, object? than, string? tenEndpointLay, object? giaTriRoute, uint? concurrencyToken)
    {
        if (maTrangThai is < 200 or > 299)
        {
            throw new ArgumentOutOfRangeException(nameof(maTrangThai), maTrangThai, "Ma thanh cong phai thuoc 2xx.");
        }

        if (than is not null && maTrangThai == StatusCodes.Status204NoContent)
        {
            throw new ArgumentException("204 khong co than.", nameof(than));
        }

        if (tenEndpointLay is not null && giaTriRoute is null)
        {
            throw new ArgumentException("Co ten endpoint lay thi phai co gia tri route.", nameof(giaTriRoute));
        }

        MaTrangThai = maTrangThai;
        _than = than;
        _tenEndpointLay = tenEndpointLay;
        _giaTriRoute = giaTriRoute;
        ETag = concurrencyToken is { } token ? ETagDinhDang.Tao(token) : null;
    }

    public int MaTrangThai { get; }

    public string? ETag { get; }

    public string? LayLocation(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        if (_tenEndpointLay is null)
        {
            return null;
        }

        var duongDan = httpContext.RequestServices.GetRequiredService<LinkGenerator>()
            .GetPathByName(httpContext, _tenEndpointLay, new RouteValueDictionary(_giaTriRoute));
        return duongDan ?? throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"Khong tao duoc Location: endpoint '{_tenEndpointLay}' khong ton tai hoac thieu gia tri route."));
    }

    public object? LayThan(HttpContext httpContext) => _than;

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var location = LayLocation(httpContext);
        httpContext.Response.StatusCode = MaTrangThai;
        if (location is not null)
        {
            httpContext.Response.Headers[HttpHeaderNames.Location] = location;
        }

        if (ETag is not null)
        {
            httpContext.Response.Headers[HttpHeaderNames.ETag] = ETag;
        }

        if (_than is not null)
        {
            await httpContext.Response.WriteAsJsonAsync(_than, _than.GetType(), httpContext.LayJsonSerializerOptions(), contentType: null, httpContext.RequestAborted).ConfigureAwait(false);
        }
    }
}
