using Microsoft.AspNetCore.Http;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Concurrency;

/// <summary>
/// Endpoint filter kiem tra <c>If-Match</c> (API-15): thieu/sai -> <c>428</c> truoc khi chay handler; hop le thi dat token vao <see cref="HttpContextExtensions.LayGiaTriIfMatch"/> de endpoint dua vao command,
/// handler gan <c>OriginalValue</c> cua token dong thoi roi <c>SaveChangesAsync</c> (so khop trong <c>UPDATE</c>).
/// </summary>
public sealed class IfMatchFilter : IEndpointFilter
{
    public ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var httpContext = context.HttpContext;
        var metadata = httpContext.GetEndpoint()?.Metadata.GetMetadata<IfMatchMetadata>()
            ?? throw new InvalidOperationException("Endpoint co IfMatchFilter nhung thieu IfMatchMetadata.");

        var (token, loi) = IfMatchHeader.Doc(httpContext.Request, metadata.BatBuoc);
        if (loi is not null)
        {
            return ValueTask.FromResult<object?>(new KetQuaLoiHeThongHttp(loi));
        }

        if (token is uint giaTri)
        {
            httpContext.Items[Http.HttpContextExtensions.KhoaIfMatch] = giaTri;
        }

        return next(context);
    }
}
