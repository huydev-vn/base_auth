using Microsoft.AspNetCore.Http;
using Serilog.Core;
using Serilog.Events;

namespace BaseAuth.Foundation.Api.Logging;

/// <summary>Enricher <c>ChuTheId</c>, <c>LoaiChuThe</c> (NK-11) tu claim cua request dang xu ly; ngoai request hoac chua xac thuc thi khong them thuoc tinh.</summary>
public sealed class ChuTheEnricher(IHttpContextAccessor httpContextAccessor) : ILogEventEnricher
{
    public const string TenChuTheId = "ChuTheId";

    public const string TenLoaiChuThe = "LoaiChuThe";

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        ArgumentNullException.ThrowIfNull(logEvent);
        ArgumentNullException.ThrowIfNull(propertyFactory);

        if (ChuTheClaimLog.Doc(httpContextAccessor.HttpContext?.User) is not var (chuTheId, loaiChuThe))
        {
            return;
        }

        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(TenChuTheId, chuTheId));
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(TenLoaiChuThe, loaiChuThe));
    }
}
