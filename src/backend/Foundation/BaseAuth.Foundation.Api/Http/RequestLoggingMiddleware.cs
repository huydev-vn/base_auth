using BaseAuth.Foundation.Api.Logging;
using BaseAuth.Foundation.Api.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Log mot ban ghi cho moi request (NK-11, KTB-HOST-02 buoc 4) voi dung nhom truong "truy cap phan mem" (CD3-UD-12, CD3-TC-25): <c>ChuTheId</c>/<c>LoaiChuThe</c> (dien khi hoan tat
/// request, chua xac thuc thi trong), <c>DiaChiIp</c> (da qua proxy tin cay), phuong thuc, route template, duong dan <b>khong kem query string</b>, ma trang thai, thoi luong (ms),
/// <c>User-Agent</c> (truong rieng, cat <see cref="DoDaiToiDaUserAgent"/> ky tu). Khong ghi than request/response, query string, header khac. <c>/health/*</c> khong ghi log request.
/// Ma tuong quan nam o log scope do <see cref="CorrelationIdMiddleware"/> mo.
/// </summary>
public sealed partial class RequestLoggingMiddleware(RequestDelegate next, TimeProvider thoiGian, ILogger<RequestLoggingMiddleware> logger)
{
    /// <summary>Do dai toi da cua <c>User-Agent</c> duoc ghi (chong phinh log do header qua dai).</summary>
    public const int DoDaiToiDaUserAgent = 256;

    private const string TienToHealth = "/health";

    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var batDau = thoiGian.GetTimestamp();
        try
        {
            await next(httpContext).ConfigureAwait(false);
        }
        finally
        {
            GhiLog(httpContext, batDau);
        }
    }

    private static string? CatUserAgent(string? userAgent) =>
        userAgent is { Length: > DoDaiToiDaUserAgent } ? userAgent[..DoDaiToiDaUserAgent] : userAgent;

    private void GhiLog(HttpContext httpContext, long batDau)
    {
        if (!logger.IsEnabled(LogLevel.Information) || httpContext.Request.Path.StartsWithSegments(TienToHealth, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var chuThe = ChuTheClaimLog.Doc(httpContext.User);
        var duongDan = $"{httpContext.Request.PathBase}{httpContext.Request.Path}";
        var routeTemplate = (httpContext.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText;
        var thoiGianMs = thoiGian.GetElapsedTime(batDau).TotalMilliseconds;
        var userAgent = CatUserAgent(httpContext.Request.Headers.UserAgent.ToString());
        var diaChiIp = DiaChiIpNguon.Lay(httpContext);
        LogRequest(
            logger,
            chuThe?.ChuTheId,
            chuThe?.LoaiChuThe,
            diaChiIp,
            httpContext.Request.Method,
            routeTemplate,
            duongDan,
            httpContext.Response.StatusCode,
            thoiGianMs,
            string.IsNullOrEmpty(userAgent) ? null : userAgent);
    }

    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "HTTP {Method} {Path} -> {StatusCode} trong {ThoiGianMs:0.0} ms (route {RouteTemplate}, chủ thể {LoaiChuThe} {ChuTheId}, IP {DiaChiIp}, user agent {UserAgent})")]
    private static partial void LogRequest(
        ILogger logger,
        string? chuTheId,
        string? loaiChuThe,
        string? diaChiIp,
        string method,
        string? routeTemplate,
        string path,
        int statusCode,
        double thoiGianMs,
        string? userAgent);
}
