using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>
/// Dem than request cho endpoint co <see cref="IdempotencyMetadata"/> (KTB-IDEM-01, KTB-HOST-02 buoc 10): <c>EnableBuffering</c> <b>truoc</b> model binding (vuot nguong bo nho thi ghi tep tam)
/// de filter tinh dau van tay roi tua ve dau.
/// </summary>
public sealed class IdempotencyKeyBufferingMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        if (httpContext.GetEndpoint()?.Metadata.GetMetadata<IdempotencyMetadata>() is not null)
        {
            httpContext.Request.EnableBuffering();
        }

        return next(httpContext);
    }
}
