using System.Globalization;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Versioning;

/// <summary>
/// Chinh sach ngung phien ban (API-03): phien ban major co trong <see cref="LichNgungPhienBanOptions"/> thi response co <c>Deprecation</c> (RFC 9745, <c>@&lt;giay unix&gt;</c>) va <c>Sunset</c>
/// (RFC 8594, HTTP-date) neu co thoi diem go. Gan o nhom <c>/api/v{version}</c> boi <c>MapApiVersionGroup</c>.
/// </summary>
public sealed class NgungPhienBanFilter(IOptionsMonitor<LichNgungPhienBanOptions> lich) : IEndpointFilter
{
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var httpContext = context.HttpContext;
        var major = httpContext.GetRequestedApiVersion()?.MajorVersion;
        var ngung = major is null ? null : lich.CurrentValue.DanhSach.FirstOrDefault(m => m.Major == major);
        if (ngung is not null)
        {
            httpContext.Response.OnStarting(
                static trangThai =>
                {
                    var (ngu, lichNgung) = ((HttpContext, NgungPhienBanOptions))trangThai;
                    ngu.Response.Headers[HttpHeaderNames.Deprecation] = "@" + lichNgung.ThoiDiemNgung.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
                    if (lichNgung.ThoiDiemGo is DateTimeOffset go)
                    {
                        ngu.Response.Headers[HttpHeaderNames.Sunset] = go.UtcDateTime.ToString("R", CultureInfo.InvariantCulture);
                    }

                    return Task.CompletedTask;
                },
                (httpContext, ngung));
        }

        return next(context);
    }
}
