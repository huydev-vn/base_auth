using System.Security.Claims;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Api.Logging;

/// <summary>
/// Doc chu the tu claim de ghi log (NK-11: <c>ChuTheId</c>, <c>LoaiChuThe</c>; chi Id, khong ten). Khac <c>IChuTheHienTai</c> o cho khong nem loi khi chua xac thuc: log khong duoc
/// lam hong request. Chi nhan claim hop le (Guid khac rong, loai thuoc <see cref="LoaiChuThe"/>) de khong dua gia tri tuy y cua token vao log.
/// </summary>
public static class ChuTheClaimLog
{
    /// <summary>Id chu the (dinh dang <c>D</c>) va loai chu the, hoac <see langword="null"/> khi chua xac thuc hoac claim khong hop le.</summary>
    public static (string ChuTheId, string LoaiChuThe)? Doc(ClaimsPrincipal? chuThe)
    {
        if (chuThe?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        if (!Guid.TryParse(chuThe.FindFirstValue(ClaimNames.ChuTheId), out var id) || id == Guid.Empty)
        {
            return null;
        }

        var loai = chuThe.FindFirstValue(ClaimNames.LoaiChuThe);
        if (!Enum.TryParse<LoaiChuThe>(loai, ignoreCase: false, out var giaTri) || !string.Equals(giaTri.ToString(), loai, StringComparison.Ordinal))
        {
            return null;
        }

        return (id.ToString("D", System.Globalization.CultureInfo.InvariantCulture), loai);
    }
}
