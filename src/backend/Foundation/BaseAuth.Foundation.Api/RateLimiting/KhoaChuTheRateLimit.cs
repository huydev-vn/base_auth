using System.Security.Claims;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>
/// Khoa phan vung rate limiting cua chu the da xac thuc (KTB-HOST-02): <c>NguoiDung</c> theo <c>chu_the_id</c>; <c>TaiKhoanDichVu</c> client credentials theo <c>client_id</c>, API key theo tien to API key.
/// Tra <see langword="null"/> khi chua xac thuc hoac thieu claim: khi do phan vung theo dia chi IP.
/// </summary>
public static class KhoaChuTheRateLimit
{
    public static string? Lay(ClaimsPrincipal? chuThe)
    {
        if (chuThe?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        if (string.Equals(chuThe.FindFirstValue(ClaimNames.LoaiChuThe), nameof(LoaiChuThe.TaiKhoanDichVu), StringComparison.Ordinal))
        {
            if (chuThe.FindFirstValue(ClaimNames.ClientId) is { Length: > 0 } clientId)
            {
                return "client:" + clientId;
            }

            if (chuThe.FindFirstValue(ClaimNames.TienToApiKey) is { Length: > 0 } tienTo)
            {
                return "apikey:" + tienTo;
            }
        }

        var chuTheId = chuThe.FindFirstValue(ClaimNames.ChuTheId) ?? chuThe.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(chuTheId) ? null : "chu-the:" + chuTheId;
    }
}
