using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Ma tuong quan (API-17, KTB-HOST-02 buoc 2): doc <c>X-Correlation-Id</c> neu khop UUID chu thuong 36 ky tu (API-13 muc 1), nguoc lai sinh moi (UUID v7), khong loi,
/// khong ghi gia tri khong hop le vao log. Gan vao log scope <c>CorrelationId</c>, tag <c>Activity</c> va header response (qua <c>OnStarting</c> de song sot <c>Response.Clear()</c>
/// cua <c>ExceptionHandlerMiddleware</c>).
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next, TimeProvider thoiGian, ILogger<CorrelationIdMiddleware> logger)
{
    /// <summary>Ten tag <c>Activity</c> mang ma tuong quan.</summary>
    public const string TenTagActivity = "correlation_id";

    /// <summary>Khoa log scope mang ma tuong quan.</summary>
    public const string TenKhoaLogScope = "CorrelationId";

    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var maTuongQuan = DocHoacSinh(httpContext, thoiGian);
        httpContext.Items[HttpContextExtensions.KhoaCorrelationId] = maTuongQuan;
        _ = Activity.Current?.SetTag(TenTagActivity, maTuongQuan);
        httpContext.Response.OnStarting(
            static trangThai =>
            {
                var (ngu, ma) = ((HttpContext, string))trangThai;
                ngu.Response.Headers[HttpHeaderNames.CorrelationId] = ma;
                return Task.CompletedTask;
            },
            (httpContext, maTuongQuan));

        using (logger.BeginScope(new Dictionary<string, object>(StringComparer.Ordinal) { [TenKhoaLogScope] = maTuongQuan }))
        {
            await next(httpContext).ConfigureAwait(false);
        }
    }

    private static string DocHoacSinh(HttpContext httpContext, TimeProvider thoiGian)
    {
        var giaTri = httpContext.Request.Headers[HttpHeaderNames.CorrelationId];
        return giaTri.Count == 1 && DinhDangUuid.LaHopLe(giaTri[0])
            ? giaTri[0]!
            : Guid.CreateVersion7(thoiGian.GetUtcNow()).ToString("D", CultureInfo.InvariantCulture);
    }
}
