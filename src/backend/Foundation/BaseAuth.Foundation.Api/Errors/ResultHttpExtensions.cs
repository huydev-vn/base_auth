using BaseAuth.Foundation.Application.Concurrency;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// <c>Result</c> sang HTTP (KTB-LOI-03): <b>noi duy nhat</b> anh xa loai loi mien sang ma HTTP (API-06). Thanh cong theo API-05; endpoint chi goi <c>ToHttpResult</c>,
/// khong goi <c>TypedResults.Problem</c>, <c>Results.Problem</c>, <c>TypedResults.StatusCode</c> (KTB-AT-36).
/// </summary>
public static class ResultHttpExtensions
{
    /// <summary><c>Result</c> khong gia tri: thanh cong <c>204</c> khong than (hoac <paramref name="maThanhCong"/>), that bai ProblemDetails.</summary>
    /// <param name="ketQua">Ket qua cua handler.</param>
    /// <param name="maThanhCong">Ma thanh cong khac <c>204</c> khi can (vi du <c>202</c>), thuoc 2xx.</param>
    public static IResult ToHttpResult(this Result ketQua, int maThanhCong = StatusCodes.Status204NoContent)
    {
        ArgumentNullException.ThrowIfNull(ketQua);

        return ketQua.LaThanhCong
            ? new KetQuaThanhCongHttp(maThanhCong, null, null, null, null)
            : new KetQuaLoiHttp(ketQua.Loi);
    }

    /// <summary>
    /// <c>Result&lt;T&gt;</c>: thanh cong <c>200</c> kem than; co <paramref name="tenEndpointLay"/> thi <c>201</c> kem <c>Location</c> la duong dan <c>GET</c> cua doi tuong; gia tri
    /// <see cref="IDuLieuCoPhienBan"/> duoc boc va dat <c>ETag</c> (API-14). That bai ProblemDetails theo loai loi mien.
    /// </summary>
    /// <typeparam name="T">Kieu gia tri thanh cong.</typeparam>
    /// <param name="ketQua">Ket qua cua handler.</param>
    /// <param name="tenEndpointLay"><c>WithName</c> cua endpoint <c>Lay</c> de dung <c>Location</c> (slice <c>Tao</c>); <see langword="null"/> thi khong co <c>Location</c>.</param>
    /// <param name="giaTriRoute">Tao gia tri route (vi du <c>new { id = ... }</c>) cho endpoint lay; bat buoc khi co <paramref name="tenEndpointLay"/>.</param>
    /// <param name="maThanhCong">Ma thanh cong; mac dinh <c>200</c>, hoac <c>201</c> khi co <paramref name="tenEndpointLay"/>.</param>
    public static IResult ToHttpResult<T>(this Result<T> ketQua, string? tenEndpointLay = null, Func<T, object>? giaTriRoute = null, int? maThanhCong = null)
    {
        ArgumentNullException.ThrowIfNull(ketQua);

        if (ketQua.LaThatBai)
        {
            return new KetQuaLoiHttp(ketQua.Loi);
        }

        if (tenEndpointLay is not null && giaTriRoute is null)
        {
            throw new ArgumentException("Co ten endpoint lay thi phai co ham tao gia tri route.", nameof(giaTriRoute));
        }

        var giaTri = ketQua.GiaTri;
        var maDung = maThanhCong ?? (tenEndpointLay is null ? StatusCodes.Status200OK : StatusCodes.Status201Created);
        var duLieu = giaTri is IDuLieuCoPhienBan coPhienBan ? coPhienBan.DuLieu : giaTri;
        uint? token = giaTri is IDuLieuCoPhienBan phienBan ? phienBan.ConcurrencyToken : null;
        var route = tenEndpointLay is null ? null : giaTriRoute!(giaTri);
        return new KetQuaThanhCongHttp(maDung, duLieu, tenEndpointLay, route, token);
    }
}
