using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace BaseAuth.ServiceDefaults;

/// <summary>
/// Cau hinh dung chung cho moi host (KTB-BFF-03): OpenTelemetry, ha tang health check, service discovery, resilience HttpClient.
/// Khong kiem tra phu thuoc cu the; host tu dang ky kiem tra voi the <see cref="ReadyTag"/>.
/// </summary>
public static class ServiceDefaultsExtensions
{
    /// <summary>The kiem tra "tien trinh con song".</summary>
    public const string LiveTag = "live";

    /// <summary>The kiem tra phu thuoc san sang; host dang ky kiem tra cua minh voi the nay.</summary>
    public const string ReadyTag = "ready";

    /// <summary>Duong dan health check "tien trinh con song".</summary>
    public const string LivePath = "/health/live";

    /// <summary>Duong dan health check "san sang phuc vu".</summary>
    public const string ReadyPath = "/health/ready";

    private const string OtlpEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT";

    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ConfigureOpenTelemetry();
        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            http.AddStandardResilienceHandler();
            http.AddServiceDiscovery();
        });

        return builder;
    }

    public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        var openTelemetry = builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation())
            .WithTracing(tracing => tracing
                .AddAspNetCoreInstrumentation(options => options.Filter = context => !LaDuongDanHealth(context.Request.Path))
                .AddHttpClientInstrumentation());

        // ADR-0019 QD 2: khong cau hinh dia chi OTLP thi khong xuat telemetry.
        if (!string.IsNullOrWhiteSpace(builder.Configuration[OtlpEndpointKey]))
        {
            openTelemetry.UseOtlpExporter();
        }

        return builder;
    }

    public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), [LiveTag]);

        return builder;
    }

    /// <summary>Map <c>/health/live</c> va <c>/health/ready</c> o moi moi truong: an danh, khong rate limiting, than chi la chuoi trang thai.</summary>
    public static IEndpointRouteBuilder MapDefaultEndpoints(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapHealthChecks(LivePath, new HealthCheckOptions { Predicate = dangKy => dangKy.Tags.Contains(LiveTag) })
            .AllowAnonymous()
            .DisableRateLimiting();
        app.MapHealthChecks(ReadyPath, new HealthCheckOptions { Predicate = dangKy => dangKy.Tags.Contains(ReadyTag) })
            .AllowAnonymous()
            .DisableRateLimiting();

        return app;
    }

    private static bool LaDuongDanHealth(PathString duongDan) =>
        duongDan.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase);
}
