using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Log mot dong cho moi request (KTB-HOST-02 buoc 4): phuong thuc, duong dan <b>khong kem query</b>, ma trang thai, thoi gian. Khong ghi than request/response,
/// khong ghi header (<c>Authorization</c>, <c>Cookie</c>). Ma tuong quan nam o log scope do <see cref="CorrelationIdMiddleware"/> mo.
/// </summary>
public sealed partial class RequestLoggingMiddleware(RequestDelegate next, TimeProvider thoiGian, ILogger<RequestLoggingMiddleware> logger)
{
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

    private void GhiLog(HttpContext httpContext, long batDau)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            var duongDan = $"{httpContext.Request.PathBase}{httpContext.Request.Path}";
            var thoiGianMs = thoiGian.GetElapsedTime(batDau).TotalMilliseconds;
            LogRequest(logger, httpContext.Request.Method, duongDan, httpContext.Response.StatusCode, thoiGianMs);
        }
    }

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "HTTP {Method} {Path} -> {StatusCode} trong {ThoiGianMs:0.0} ms")]
    private static partial void LogRequest(ILogger logger, string method, string path, int statusCode, double thoiGianMs);
}
