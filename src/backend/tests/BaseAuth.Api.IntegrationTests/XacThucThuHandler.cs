using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Scheme xac thuc thu cho test pipeline HTTP: header <c>X-Thu-Chu-The</c> (guid) tao chu the; <c>X-Thu-Loai</c> (<c>NguoiDung</c> mac dinh, <c>TaiKhoanDichVu</c>); <c>X-Thu-Client-Id</c> dat claim <c>client_id</c>;
/// <c>X-Thu-Quyen</c> dat claim <c>quyen</c>. Khong co header thi khong xac thuc (de kiem <c>401</c>).
/// </summary>
public sealed class XacThucThuHandler(IOptionsMonitor<AuthenticationSchemeOptions> tuyChon, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(tuyChon, logger, encoder)
{
    public const string TenScheme = "Thu";

    public const string HeaderChuThe = "X-Thu-Chu-The";

    public const string HeaderLoai = "X-Thu-Loai";

    public const string HeaderClientId = "X-Thu-Client-Id";

    public const string HeaderQuyen = "X-Thu-Quyen";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderChuThe, out var chuThe) || !Guid.TryParse(chuThe.ToString(), out var chuTheId))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var loai = Request.Headers.TryGetValue(HeaderLoai, out var giaTriLoai) ? giaTriLoai.ToString() : "NguoiDung";
        var claim = new List<Claim> { new("sub", chuTheId.ToString()), new("loai_chu_the", loai) };
        if (Request.Headers.TryGetValue(HeaderClientId, out var clientId))
        {
            claim.Add(new Claim("client_id", clientId.ToString()));
        }

        if (Request.Headers.TryGetValue(HeaderQuyen, out var quyen))
        {
            claim.Add(new Claim("quyen", quyen.ToString()));
        }

        var chuTheXacThuc = new ClaimsPrincipal(new ClaimsIdentity(claim, TenScheme));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(chuTheXacThuc, TenScheme)));
    }
}
