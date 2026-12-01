using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using BaseAuth.Foundation.Api.Authorization;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// <c>IAuthorizationMiddlewareResultHandler</c> (KTB-LOI-03): thieu/sai token (challenge) -> <c>401</c> <c>HeThong.Token.KhongHopLe</c> kem <c>WWW-Authenticate: Bearer</c>; thieu quyen (forbid) -> <c>403</c>
/// <c>HeThong.QuyenHan.TuChoiTruyCap</c>. Tra ProblemDetails truc tiep, khong chuyen huong, khong goi <c>ChallengeAsync</c> cua cookie (Api khong nhan cookie lam bang chung, KTB-HOST-03).
/// Moi <c>403</c> ghi su kien an ninh <c>TuChoiTruyCap</c> truoc khi tra response (<see cref="SuKienTuChoiTruyCap"/>; NK-04 dong 20).
/// </summary>
public sealed class ProblemDetailsAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private const string GiaTriWwwAuthenticate = "Bearer";

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(authorizeResult);

        // Duong dan khong khop route nao (vi du /scalar, /openapi/v1.json o Production, API-20) khong co gi de bao ve: de routing tra 404 thay vi 401 de khong lo route nao ton tai.
        if (context.GetEndpoint() is null)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (authorizeResult.Challenged)
        {
            context.Response.Headers[HttpHeaderNames.WwwAuthenticate] = GiaTriWwwAuthenticate;
            await PhanHoiLoi.GhiAsync(context, PhanHoiLoi.Tao(context, HeThongErrors.TokenKhongHopLe)).ConfigureAwait(false);
            return;
        }

        if (authorizeResult.Forbidden)
        {
            await SuKienTuChoiTruyCap.GhiAsync(context, policy).ConfigureAwait(false);
            await PhanHoiLoi.GhiAsync(context, PhanHoiLoi.Tao(context, HeThongErrors.QuyenHanTuChoiTruyCap)).ConfigureAwait(false);
            return;
        }

        await next(context).ConfigureAwait(false);
    }
}
