namespace BaseAuth.Foundation.Api.Http;

/// <summary>Ten header do ung dung doc/ghi, khai bao tap trung (DT-API-06, API-16, BM-HDR-01). Tieng Anh, khong header tieng Viet.</summary>
public static class HttpHeaderNames
{
    public const string CorrelationId = "X-Correlation-Id";

    public const string IdempotencyKey = "Idempotency-Key";

    /// <summary>Ten header phat lai phan hoi idempotency; khai bao o day theo CH-27 (A), API-16.</summary>
    public const string IdempotencyReplayed = "Idempotency-Replayed";

    public const string IfMatch = "If-Match";

    public const string ETag = "ETag";

    public const string Location = "Location";

    public const string CacheControl = "Cache-Control";

    public const string RetryAfter = "Retry-After";

    public const string Deprecation = "Deprecation";

    public const string Sunset = "Sunset";

    public const string WwwAuthenticate = "WWW-Authenticate";

    public const string XCsrfToken = "X-CSRF-TOKEN";

    public const string XForwardedFor = "X-Forwarded-For";

    public const string StrictTransportSecurity = "Strict-Transport-Security";

    public const string XContentTypeOptions = "X-Content-Type-Options";

    public const string ReferrerPolicy = "Referrer-Policy";

    public const string PermissionsPolicy = "Permissions-Policy";

    public const string CrossOriginOpenerPolicy = "Cross-Origin-Opener-Policy";

    public const string CrossOriginResourcePolicy = "Cross-Origin-Resource-Policy";

    public const string ContentSecurityPolicy = "Content-Security-Policy";

    public const string Server = "Server";

    public const string XPoweredBy = "X-Powered-By";
}
