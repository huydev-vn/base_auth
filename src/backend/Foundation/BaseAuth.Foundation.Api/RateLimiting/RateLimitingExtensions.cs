using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>
/// Dang ky rate limiting built-in cua ASP.NET Core (BM-RL-01, KTB-HOST-02): <c>RejectionStatusCode = 429</c>, <c>OnRejected</c> ghi ProblemDetails <c>HeThong.RateLimit.ViPham</c> kem <c>Retry-After</c> (giay).
/// Gioi han chung qua <c>GlobalLimiter</c> noi hai bo gioi han (mac dinh theo chu the/IP; dinh danh nhap); hai chinh sach co ten <c>DangNhap</c>, <c>QuenMatKhau</c> giu gioi han IP.
/// </summary>
public static partial class RateLimitingExtensions
{
    public static IServiceCollection AddFoundationRateLimiting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _ = services.AddRateLimiter(_ => { });
        _ = services.AddOptions<RateLimiterOptions>().Configure<IOptionsMonitor<RateLimitingOptions>>((rateLimiter, tuyChon) =>
        {
            rateLimiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            rateLimiter.GlobalLimiter = PartitionedRateLimiter.CreateChained(
                PartitionedRateLimiter.Create<HttpContext, string>(ngu => RateLimitPhanVung.TaoMacDinh(ngu, tuyChon.CurrentValue)),
                PartitionedRateLimiter.Create<HttpContext, string>(ngu => RateLimitPhanVung.TaoTheoDinhDanh(ngu, tuyChon.CurrentValue)));
            _ = rateLimiter.AddPolicy<string>(ChinhSachRateLimit.DangNhap, ngu => RateLimitPhanVung.TaoTheoDiaChiIpCuaChinhSach(ChinhSachRateLimit.DangNhap, ngu, tuyChon.CurrentValue));
            _ = rateLimiter.AddPolicy<string>(ChinhSachRateLimit.QuenMatKhau, ngu => RateLimitPhanVung.TaoTheoDiaChiIpCuaChinhSach(ChinhSachRateLimit.QuenMatKhau, ngu, tuyChon.CurrentValue));
            rateLimiter.OnRejected = (ngu, _) => GhiTuChoiAsync(ngu, tuyChon.CurrentValue);
        });
        return services;
    }

    private static async ValueTask GhiTuChoiAsync(OnRejectedContext ngu, RateLimitingOptions tuyChon)
    {
        var httpContext = ngu.HttpContext;
        var coThoiGianCho = ngu.Lease.TryGetMetadata(MetadataName.RetryAfter, out var thoiGianCho);
        var giay = coThoiGianCho
            ? Math.Max(1, (int)Math.Ceiling(thoiGianCho.TotalSeconds))
            : Math.Max(1, LayCuaSoMacDinhGiay(httpContext, tuyChon));
        httpContext.Response.Headers[HttpHeaderNames.RetryAfter] = giay.ToString(CultureInfo.InvariantCulture);
        LogVuotHan(httpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(RateLimitingExtensions)), httpContext.Request.Path.Value ?? string.Empty);
        await PhanHoiLoi.GhiAsync(httpContext, PhanHoiLoi.Tao(httpContext, HeThongErrors.RateLimitViPham)).ConfigureAwait(false);
    }

    private static int LayCuaSoMacDinhGiay(HttpContext httpContext, RateLimitingOptions tuyChon) =>
        RateLimitPhanVung.LayCauHinhChinhSach(RateLimitPhanVung.LayChinhSachDinhDanhNhap(httpContext, tuyChon), tuyChon)?.TheoDiaChiIp.CuaSoGiay
        ?? (KhoaChuTheRateLimit.Lay(httpContext.User) is null ? tuyChon.TheoDiaChiIp.CuaSoGiay : tuyChon.TheoChuThe.CuaSoGiay);

    [LoggerMessage(EventId = 1301, Level = LogLevel.Warning, Message = "Vuot gioi han tan suat tai {Path}")]
    private static partial void LogVuotHan(ILogger logger, string path);
}
