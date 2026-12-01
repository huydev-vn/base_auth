using System.Net;
using Asp.Versioning;
using BaseAuth.Foundation.Api.Authorization;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Idempotency;
using BaseAuth.Foundation.Api.OpenApi;
using BaseAuth.Foundation.Api.RateLimiting;
using BaseAuth.Foundation.Api.Security;
using BaseAuth.Foundation.Api.Serialization;
using BaseAuth.Foundation.Api.Versioning;
using BaseAuth.Foundation.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using IPNetwork = System.Net.IPNetwork;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api;

/// <summary>
/// Dang ky va thu tu middleware cua pipeline HTTP dung chung (KTB-HOST-01, KTB-HOST-02): <see cref="AddFoundation{TBuilder}"/> goi sau <c>AddServiceDefaults()</c> (host Api goi them
/// <c>AddFoundationInfrastructure()</c> cua <c>Foundation.Infrastructure</c> vi <c>Foundation.Api</c> khong tham chieu Infrastructure, KTB-BB-02), <see cref="UseFoundation"/> sau <c>Build()</c>.
/// </summary>
public static class FoundationApiExtensions
{
    /// <summary>
    /// Dang ky Options, JSON, ProblemDetails, exception handler, phien ban API, OpenAPI, rate limiting, request timeout, xac thuc/phan quyen mac dinh (policy theo permission code
    /// <see cref="QuyenHanPolicyProvider"/>, <see cref="QuyenHanHandler"/>), ngu canh request HTTP.
    /// </summary>
    public static TBuilder AddFoundation<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        var dichVu = builder.Services;
        var cauHinh = builder.Configuration;

        DangKyOptions(dichVu, cauHinh);
        dichVu.TryAddSingleton(TimeProvider.System);
        _ = dichVu.AddHttpContextAccessor();
        dichVu.Replace(ServiceDescriptor.Scoped<INguCanhYeuCau, NguCanhYeuCauHttp>());

        _ = dichVu.AddFoundationJson();
        _ = dichVu.Configure<RouteHandlerOptions>(tuyChon => tuyChon.ThrowOnBadRequest = true);
        _ = dichVu.AddProblemDetails(tuyChon => tuyChon.CustomizeProblemDetails = ngu => PhanHoiLoi.ChuanHoa(ngu.HttpContext, ngu.ProblemDetails));
        _ = dichVu.AddExceptionHandler<GlobalExceptionHandler>();

        _ = dichVu.AddApiVersioning(tuyChon =>
        {
            tuyChon.ApiVersionReader = new UrlSegmentApiVersionReader();
            tuyChon.AssumeDefaultVersionWhenUnspecified = false;
            tuyChon.ReportApiVersions = false;
        });
        _ = dichVu.AddFoundationOpenApi();

        _ = dichVu.AddFoundationRateLimiting();
        DangKyRequestTimeouts(dichVu);
        DangKyKestrel(dichVu, cauHinh);
        DangKyProxyTinCay(dichVu);

        _ = dichVu.AddAuthentication();
        _ = dichVu.AddAuthorization(tuyChon => tuyChon.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        dichVu.Replace(ServiceDescriptor.Singleton<IAuthorizationMiddlewareResultHandler, ProblemDetailsAuthorizationMiddlewareResultHandler>());
        dichVu.Replace(ServiceDescriptor.Singleton<IAuthorizationPolicyProvider, QuyenHanPolicyProvider>());
        dichVu.TryAddEnumerable(ServiceDescriptor.Scoped<IAuthorizationHandler, QuyenHanHandler>());

        _ = dichVu.AddTransient<CorrelationIdDelegatingHandler>();
        _ = dichVu.ConfigureHttpClientDefaults(http => http.AddHttpMessageHandler<CorrelationIdDelegatingHandler>());
        return builder;
    }

    /// <summary>
    /// Ap dung middleware theo dung thu tu KTB-HOST-02 (dinh tuyen tu chay truoc buoc 1): <c>UseForwardedHeaders</c>; <see cref="CorrelationIdMiddleware"/>; <see cref="SecurityHeadersMiddleware"/>;
    /// log request; <c>UseExceptionHandler</c> + <c>UseStatusCodePages</c>; <c>UseRequestTimeouts</c>; <c>UseAuthentication</c>; <c>UseRateLimiter</c> (sau xac thuc, truoc phan quyen);
    /// <c>UseAuthorization</c>; dem than idempotency. Filter <c>Idempotency-Key</c>/<c>If-Match</c> la buoc 11 tai endpoint.
    /// </summary>
    public static IApplicationBuilder UseFoundation(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        _ = app.UseForwardedHeaders();
        _ = app.UseMiddleware<CorrelationIdMiddleware>();
        _ = app.UseMiddleware<SecurityHeadersMiddleware>();
        _ = app.UseMiddleware<RequestLoggingMiddleware>();
        _ = app.UseExceptionHandler();
        _ = app.UseStatusCodePages(ngu => PhanHoiLoi.GhiAsync(ngu.HttpContext, PhanHoiLoi.Tao(ngu.HttpContext, HeThongErrors.TheoMaTrangThai(ngu.HttpContext.Response.StatusCode))));
        _ = app.UseRequestTimeouts();
        _ = app.UseAuthentication();
        _ = app.UseMiddleware<RateLimitDinhDanhNhapMiddleware>();
        _ = app.UseRateLimiter();
        _ = app.UseAuthorization();
        _ = app.UseMiddleware<IdempotencyKeyBufferingMiddleware>();
        return app;
    }

    private static void DangKyOptions(IServiceCollection dichVu, IConfiguration cauHinh)
    {
        _ = dichVu.AddOptions<ProxyTinCayOptions>().Bind(cauHinh.GetSection(ProxyTinCayOptions.TenSection)).ValidateOnStart();
        dichVu.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<ProxyTinCayOptions>, ProxyTinCayOptionsValidator>());
        _ = dichVu.AddOptions<RateLimitingOptions>().Bind(cauHinh.GetSection(RateLimitingOptions.TenSection)).ValidateOnStart();
        dichVu.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<RateLimitingOptions>, RateLimitingOptionsValidator>());
        _ = dichVu.AddOptions<GioiHanRequestOptions>().Bind(cauHinh.GetSection(GioiHanRequestOptions.TenSection)).ValidateOnStart();
        dichVu.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<GioiHanRequestOptions>, GioiHanRequestOptionsValidator>());
        _ = dichVu.AddOptions<SecurityHeadersOptions>().Bind(cauHinh.GetSection(SecurityHeadersOptions.TenSection)).ValidateOnStart();
        dichVu.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<SecurityHeadersOptions>, SecurityHeadersOptionsValidator>());
        _ = dichVu.AddOptions<LichNgungPhienBanOptions>().Bind(cauHinh.GetSection(LichNgungPhienBanOptions.TenSection));
    }

    private static void DangKyRequestTimeouts(IServiceCollection dichVu)
    {
        _ = dichVu.AddRequestTimeouts(_ => { });
        _ = dichVu.AddOptions<RequestTimeoutOptions>().Configure<IOptions<GioiHanRequestOptions>>((tuyChon, gioiHan) =>
        {
            // API-06 cam 502/503/504: het gio la 500, ProblemDetails do UseStatusCodePages ghi.
            tuyChon.DefaultPolicy = new RequestTimeoutPolicy
            {
                Timeout = TimeSpan.FromSeconds(gioiHan.Value.ThoiGianXuLyMacDinhGiay),
                TimeoutStatusCode = StatusCodes.Status500InternalServerError,
            };
            tuyChon.AddPolicy(
                ChinhSachRequestTimeout.DaiHan,
                new RequestTimeoutPolicy
                {
                    Timeout = TimeSpan.FromSeconds(gioiHan.Value.ThoiGianXuLyDaiHanGiay),
                    TimeoutStatusCode = StatusCodes.Status500InternalServerError,
                });
        });
    }

    private static void DangKyKestrel(IServiceCollection dichVu, IConfiguration cauHinh)
    {
        _ = dichVu.Configure<KestrelServerOptions>(tuyChon =>
        {
            tuyChon.AddServerHeader = false;
            tuyChon.Limits.MaxRequestBodySize = cauHinh.GetValue<long?>("Kestrel:Limits:MaxRequestBodySize") ?? GioiHanRequestOptions.KichThuocThanMacDinhByte;
        });
    }

    private static void DangKyProxyTinCay(IServiceCollection dichVu)
    {
        _ = dichVu.AddOptions<ForwardedHeadersOptions>().Configure<IOptions<ProxyTinCayOptions>>((tuyChon, proxy) =>
        {
            var cauHinh = proxy.Value;
            tuyChon.KnownProxies.Clear();
            tuyChon.KnownIPNetworks.Clear();
            foreach (var diaChi in cauHinh.DanhSachDiaChi)
            {
                tuyChon.KnownProxies.Add(IPAddress.Parse(diaChi));
            }

            foreach (var daiMang in cauHinh.DanhSachDaiMang)
            {
                tuyChon.KnownIPNetworks.Add(IPNetwork.Parse(daiMang));
            }

            tuyChon.ForwardLimit = cauHinh.SoProxyToiDa;
            tuyChon.RequireHeaderSymmetry = false;

            // Hai danh sach rong: ForwardedHeadersMiddleware se tin MOI nguon neu bat chuyen tiep (khong kiem dia chi). Mac dinh phai bo qua X-Forwarded-*, nen tat han (BM-TQ-07).
            tuyChon.ForwardedHeaders = cauHinh.DanhSachDiaChi.Count == 0 && cauHinh.DanhSachDaiMang.Count == 0
                ? ForwardedHeaders.None
                : ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });
    }
}
