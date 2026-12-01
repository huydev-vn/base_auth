using System.Globalization;
using BaseAuth.Foundation.Api.Security;
using BaseAuth.Foundation.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Ban HTTP cua <see cref="INguCanhYeuCau"/> (NK-02, API-17): ma tuong quan cua request (<see cref="CorrelationIdMiddleware"/>), dia chi IP da xu ly proxy tin cay (<see cref="DiaChiIpNguon"/>),
/// <c>User-Agent</c>. Ngoai request (tac vu nen, outbox khoi dong tu scope khong co HTTP) tra ma tuong quan rieng cua scope va khong co IP/user agent, giong ban mac dinh cua <c>Foundation.Infrastructure</c>.
/// </summary>
public sealed class NguCanhYeuCauHttp(IHttpContextAccessor httpContextAccessor, TimeProvider thoiGian) : INguCanhYeuCau
{
    private readonly Lazy<string> _maRiengCuaScope = new(() => Guid.CreateVersion7(thoiGian.GetUtcNow()).ToString("D", CultureInfo.InvariantCulture));

    public string CorrelationId => httpContextAccessor.HttpContext?.LayCorrelationId() ?? _maRiengCuaScope.Value;

    public string? DiaChiIp => httpContextAccessor.HttpContext is { } ngu ? DiaChiIpNguon.Lay(ngu) : null;

    public string? UserAgent => httpContextAccessor.HttpContext is { } ngu && ngu.Request.Headers[HeaderNames.UserAgent] is { Count: > 0 } giaTri
        ? giaTri.ToString()
        : null;
}
