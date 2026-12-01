using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Formatting.Compact;
using Serilog.Sinks.OpenTelemetry;

namespace BaseAuth.Foundation.Api.Logging;

/// <summary>
/// Cau hinh Serilog dung chung cho Api va Bff (NK-11): provider log duy nhat; muc toi thieu va ghi de theo section <c>Serilog</c> (NK-21); sink bat buoc la console
/// <see cref="CompactJsonFormatter"/> (moi ban ghi mot dong JSON, <c>@t</c> UTC); sink OTLP (<c>Serilog.Sinks.OpenTelemetry</c>) chi bat khi co dia chi exporter
/// <see cref="KhoaDiaChiOtlp"/> (cung khoa voi <c>ServiceDefaults</c>, ADR-0019 QD 2); khong co sink tep hay sink ghi PostgreSQL. Enricher: <c>CorrelationId</c> (log scope cua
/// <see cref="Http.CorrelationIdMiddleware"/>), <c>TraceId</c>/<c>SpanId</c> (truong <c>@tr</c>/<c>@sp</c> cua CLEF), <see cref="ChuTheEnricher"/>, ten ung dung, moi truong, phien ban;
/// <see cref="ThuocTinhBiMatEnricher"/> va <see cref="MaskingDestructuringPolicy"/> che gia tri bi mat (NK-13).
/// </summary>
public static class FoundationSerilogExtensions
{
    /// <summary>Khoa cau hinh dia chi bo thu OTLP (bien moi truong chuan OpenTelemetry).</summary>
    public const string KhoaDiaChiOtlp = "OTEL_EXPORTER_OTLP_ENDPOINT";

    /// <summary>Khoa cau hinh giao thuc OTLP (<c>grpc</c> mac dinh hoac <c>http/protobuf</c>).</summary>
    public const string KhoaGiaoThucOtlp = "OTEL_EXPORTER_OTLP_PROTOCOL";

    internal const string GiaoThucHttpProtobuf = "http/protobuf";

    internal const string DuongDanLogHttp = "v1/logs";

    /// <summary>
    /// Dang ky Serilog lam provider log duy nhat (goi ngay sau <c>AddServiceDefaults()</c>, KTB-HOST-01). Cac provider khac khong nhan log nua nen test can bo ghi rieng
    /// phai dang ky qua <paramref name="tuyChinhThem"/> (them sink), khong qua <c>ILoggerProvider</c>.
    /// </summary>
    /// <param name="builder">Builder cua host.</param>
    /// <param name="tuyChinhThem">Tuy chinh them <see cref="LoggerConfiguration"/> sau cau hinh chuan (test them sink); khong dung de bo sink bat buoc.</param>
    public static TBuilder AddFoundationSerilog<TBuilder>(this TBuilder builder, Action<LoggerConfiguration>? tuyChinhThem = null)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        var cauHinh = builder.Configuration;
        var tenUngDung = builder.Environment.ApplicationName;
        var tenMoiTruong = builder.Environment.EnvironmentName;
        _ = builder.Services.AddHttpContextAccessor();
        _ = builder.Services.AddSerilog((dichVu, logger) =>
        {
            _ = logger
                .ReadFrom.Configuration(cauHinh)
                .Enrich.FromLogContext()
                .Enrich.With(new ChuTheEnricher(dichVu.GetRequiredService<IHttpContextAccessor>()))
                .Enrich.With<ThuocTinhBiMatEnricher>()
                .Enrich.WithProperty("Application", tenUngDung)
                .Enrich.WithProperty("Environment", tenMoiTruong)
                .Destructure.With<MaskingDestructuringPolicy>()
                .WriteTo.Console(new CompactJsonFormatter());

            if (DocPhienBan() is string phienBan)
            {
                _ = logger.Enrich.WithProperty("Version", phienBan);
            }

            if (cauHinh[KhoaDiaChiOtlp] is string { Length: > 0 } diaChi)
            {
                var giaoThuc = cauHinh[KhoaGiaoThucOtlp];
                _ = logger.WriteTo.OpenTelemetry(tuyChon =>
                {
                    tuyChon.Endpoint = TaoDiaChiLog(diaChi, giaoThuc);
                    tuyChon.Protocol = string.Equals(giaoThuc, GiaoThucHttpProtobuf, StringComparison.OrdinalIgnoreCase) ? OtlpProtocol.HttpProtobuf : OtlpProtocol.Grpc;
                    tuyChon.ResourceAttributes = new Dictionary<string, object>(StringComparer.Ordinal) { ["service.name"] = tenUngDung };
                });
            }

            tuyChinhThem?.Invoke(logger);
        });
        return builder;
    }

    /// <summary>Dia chi nhan log: giao thuc HTTP thi them duong dan <c>v1/logs</c> (nhu bo xuat OpenTelemetry), gRPC giu nguyen.</summary>
    public static string TaoDiaChiLog(string diaChiCoSo, string? giaoThuc)
    {
        if (!string.Equals(giaoThuc, GiaoThucHttpProtobuf, StringComparison.OrdinalIgnoreCase))
        {
            return diaChiCoSo;
        }

        var coSo = diaChiCoSo.TrimEnd('/');
        return coSo.EndsWith("/" + DuongDanLogHttp, StringComparison.Ordinal) ? coSo : coSo + "/" + DuongDanLogHttp;
    }

    private static string? DocPhienBan()
    {
        var phienBan = Assembly.GetEntryAssembly()?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (string.IsNullOrWhiteSpace(phienBan))
        {
            return null;
        }

        var dauCong = phienBan.IndexOf('+', StringComparison.Ordinal);
        return dauCong < 0 ? phienBan : phienBan[..dauCong];
    }
}
