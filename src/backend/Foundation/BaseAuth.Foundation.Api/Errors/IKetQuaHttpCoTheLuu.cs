using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Ket qua HTTP cua Foundation ma filter idempotency doc duoc ma trang thai, <c>Location</c>, <c>ETag</c> va than <b>khong can thuc thi ket qua</b> (KTB-IDEM-01 buoc 5).
/// Endpoint co <c>Idempotency-Key</c> phai tra ket qua tu <c>ToHttpResult</c> de <c>Location</c>/<c>ETag</c> duoc luu va phat lai nguyen van.
/// </summary>
public interface IKetQuaHttpCoTheLuu
{
    int MaTrangThai { get; }

    string? ETag { get; }

    /// <summary>Gia tri header <c>Location</c> (duong dan tuong doi), hoac <see langword="null"/>.</summary>
    string? LayLocation(HttpContext httpContext);

    /// <summary>Doi tuong se duoc tuan tu hoa lam than phan hoi, hoac <see langword="null"/> khi khong co than.</summary>
    object? LayThan(HttpContext httpContext);
}
