using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>Tien ich doc trang thai do pipeline Foundation dat tren <see cref="HttpContext"/> (ma tuong quan, token <c>If-Match</c>, cau hinh JSON).</summary>
public static class HttpContextExtensions
{
    internal const string KhoaCorrelationId = "BaseAuth.CorrelationId";

    internal const string KhoaIfMatch = "BaseAuth.IfMatch";

    internal const string KhoaDinhDanhNhap = "BaseAuth.RateLimit.DinhDanhNhap";

    /// <summary>
    /// Ma tuong quan cua request (API-17): do <see cref="CorrelationIdMiddleware"/> dat; khi chua qua middleware (test, khoi dong som) sinh ma moi va nho lai de nhat quan.
    /// </summary>
    public static string LayCorrelationId(this HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        if (httpContext.Items.TryGetValue(KhoaCorrelationId, out var daCo) && daCo is string chuoi)
        {
            return chuoi;
        }

        var thoiGian = httpContext.RequestServices.GetService<TimeProvider>() ?? TimeProvider.System;
        var moi = Guid.CreateVersion7(thoiGian.GetUtcNow()).ToString("D", System.Globalization.CultureInfo.InvariantCulture);
        httpContext.Items[KhoaCorrelationId] = moi;
        return moi;
    }

    /// <summary>Token <c>If-Match</c> da duoc <c>IfMatchFilter</c> kiem tra va doc (API-15); <see langword="null"/> khi khong gui header va endpoint khong bat buoc.</summary>
    public static uint? LayGiaTriIfMatch(this HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        return httpContext.Items.TryGetValue(KhoaIfMatch, out var giaTri) && giaTri is uint token ? token : null;
    }

    /// <summary>Cau hinh <c>System.Text.Json</c> dung chung cua ung dung (API-11, API-19).</summary>
    public static JsonSerializerOptions LayJsonSerializerOptions(this HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        return httpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
    }
}
