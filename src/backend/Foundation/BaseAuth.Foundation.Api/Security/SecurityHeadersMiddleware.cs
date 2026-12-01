using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Security;

/// <summary>
/// Dat moi header bao mat theo BM-HDR-01 (KTB-HOST-02 buoc 3) qua <c>Response.OnStarting</c>; dung <b>truoc</b> <c>UseExceptionHandler</c> vi
/// <c>ExceptionHandlerMiddleware</c> goi <c>Response.Clear()</c>. HSTS tu middleware (khong dung <c>UseHsts</c>); khong dat <c>X-Frame-Options</c> (thay bang <c>frame-ancestors</c>);
/// <c>Cache-Control: no-store</c> cho duong dan <c>/api/</c> (API-05); go <c>Server</c>, <c>X-Powered-By</c>.
/// </summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next, IOptionsMonitor<SecurityHeadersOptions> tuyChon)
{
    private const string GiaTriHsts = "max-age=31536000; includeSubDomains";

    private const string GiaTriPermissionsPolicy = "camera=(), microphone=(), geolocation=(), payment=()";

    public Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        httpContext.Response.OnStarting(
            static trangThai =>
            {
                var (ngu, cauHinh) = ((HttpContext, SecurityHeadersOptions))trangThai;
                DatHeader(ngu, cauHinh);
                return Task.CompletedTask;
            },
            (httpContext, tuyChon.CurrentValue));

        return next(httpContext);
    }

    private static void DatHeader(HttpContext httpContext, SecurityHeadersOptions cauHinh)
    {
        var header = httpContext.Response.Headers;
        if (cauHinh.BatHsts)
        {
            header[HttpHeaderNames.StrictTransportSecurity] = GiaTriHsts;
        }

        header[HttpHeaderNames.XContentTypeOptions] = "nosniff";
        header[HttpHeaderNames.ReferrerPolicy] = "no-referrer";
        header[HttpHeaderNames.PermissionsPolicy] = GiaTriPermissionsPolicy;
        header[HttpHeaderNames.CrossOriginOpenerPolicy] = "same-origin";
        header[HttpHeaderNames.CrossOriginResourcePolicy] = "same-origin";
        if (httpContext.GetEndpoint()?.Metadata.GetMetadata<MienChinhSachNoiDungMetadata>() is null)
        {
            header[HttpHeaderNames.ContentSecurityPolicy] = cauHinh.ContentSecurityPolicy;
        }

        var duongDan = httpContext.Request.Path;
        if (cauHinh.TienToKhongLuuDem.Any(tienTo => duongDan.StartsWithSegments(tienTo.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)))
        {
            header[HttpHeaderNames.CacheControl] = "no-store";
        }

        _ = header.Remove(HttpHeaderNames.Server);
        _ = header.Remove(HttpHeaderNames.XPoweredBy);
    }
}
