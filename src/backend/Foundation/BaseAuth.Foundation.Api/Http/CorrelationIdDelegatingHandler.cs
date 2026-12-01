using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Truyen <c>X-Correlation-Id</c> cua request hien tai qua moi HTTP di ra (API-17 muc 3). Dang ky cho moi <c>HttpClient</c> bang <c>ConfigureHttpClientDefaults</c> (<c>AddFoundation</c>).
/// Khong co request hien tai (tac vu nen) thi khong them header; khong ghi de header da co.
/// </summary>
public sealed class CorrelationIdDelegatingHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (httpContextAccessor.HttpContext is HttpContext ngu && !request.Headers.Contains(HttpHeaderNames.CorrelationId))
        {
            request.Headers.TryAddWithoutValidation(HttpHeaderNames.CorrelationId, ngu.LayCorrelationId());
        }

        return base.SendAsync(request, cancellationToken);
    }
}
