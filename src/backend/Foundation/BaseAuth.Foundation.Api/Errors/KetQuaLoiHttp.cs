using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Ket qua that bai cua <c>Result</c> (KTB-LOI-03): ghi ProblemDetails voi ma HTTP chon tu <see cref="LoaiLoi"/> o <see cref="MaTrangThaiTheoLoai"/>, <b>noi duy nhat</b>
/// biet bang loai loi mien den ma HTTP (API-06). Endpoint khong tu tao ProblemDetails.
/// </summary>
public sealed class KetQuaLoiHttp : IResult, IKetQuaHttpCoTheLuu
{
    public KetQuaLoiHttp(LoiMien loi)
    {
        ArgumentNullException.ThrowIfNull(loi);

        Loi = loi;
        MaTrangThai = MaTrangThaiTheoLoai(loi.Loai);
    }

    public LoiMien Loi { get; }

    public int MaTrangThai { get; }

    public string? ETag => null;

    /// <summary>Ma HTTP theo loai loi mien: khong tim thay 404, xung dot 409, vi pham quy tac 422, ngoai pham vi du lieu 403, khong hop le 400.</summary>
    public static int MaTrangThaiTheoLoai(LoaiLoi loai) => loai switch
    {
        LoaiLoi.KhongTimThay => StatusCodes.Status404NotFound,
        LoaiLoi.XungDot => StatusCodes.Status409Conflict,
        LoaiLoi.ViPhamQuyTac => StatusCodes.Status422UnprocessableEntity,
        LoaiLoi.NgoaiPhamViDuLieu => StatusCodes.Status403Forbidden,
        LoaiLoi.KhongHopLe => StatusCodes.Status400BadRequest,
        _ => throw new ArgumentOutOfRangeException(nameof(loai), loai, "Loai loi mien chua duoc anh xa sang ma HTTP."),
    };

    public string? LayLocation(HttpContext httpContext) => null;

    public object? LayThan(HttpContext httpContext) => PhanHoiLoi.Tao(httpContext, MaTrangThai, Loi);

    public Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        return PhanHoiLoi.GhiAsync(httpContext, PhanHoiLoi.Tao(httpContext, MaTrangThai, Loi));
    }
}
