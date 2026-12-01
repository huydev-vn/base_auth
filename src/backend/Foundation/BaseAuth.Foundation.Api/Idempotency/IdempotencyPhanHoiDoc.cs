using System.Text;
using System.Text.Json;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>
/// Doc ma trang thai, <c>Location</c>, <c>ETag</c>, than tu ket qua endpoint <b>ma khong thuc thi ket qua</b> (KTB-IDEM-01 buoc 5). Than tuan tu hoa vuot 65 536 byte la loi lap trinh
/// (API-13 muc 7) nen nem exception.
/// </summary>
public static class IdempotencyPhanHoiDoc
{
    /// <summary>Gioi han than luu (API-13 muc 7).</summary>
    public const int ThanToiDaByte = 65_536;

    /// <summary>Doc phan hoi can luu tu <paramref name="ketQua"/>.</summary>
    /// <param name="ketQua">Gia tri endpoint tra ve.</param>
    /// <param name="httpContext">Ngu canh request.</param>
    /// <param name="coBiMat">Endpoint danh dau phan hoi thanh cong chua bi mat (khong luu than).</param>
    /// <exception cref="InvalidOperationException">Ket qua khong doc duoc hoac than qua 65 536 byte.</exception>
    public static PhanHoiIdempotency Doc(object? ketQua, HttpContext httpContext, bool coBiMat)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var goc = ketQua;
        while (goc is INestedHttpResult lop)
        {
            goc = lop.Result;
        }

        int maTrangThai;
        string? location = null;
        string? eTag = null;
        object? than;
        switch (goc)
        {
            case null:
                throw new InvalidOperationException("Endpoint co Idempotency-Key tra ve null; phai tra ket qua ToHttpResult.");
            case IKetQuaHttpCoTheLuu coTheLuu:
                maTrangThai = coTheLuu.MaTrangThai;
                location = coTheLuu.LayLocation(httpContext);
                eTag = coTheLuu.ETag;
                than = coTheLuu.LayThan(httpContext);
                break;
            case IStatusCodeHttpResult mang:
                maTrangThai = mang.StatusCode ?? StatusCodes.Status200OK;
                than = (goc as IValueHttpResult)?.Value;
                break;
            case IResult:
                throw new InvalidOperationException("Ket qua cua endpoint co Idempotency-Key khong luu duoc; dung ToHttpResult de Location/ETag/than duoc luu.");
            default:
                maTrangThai = StatusCodes.Status200OK;
                than = goc;
                break;
        }

        var luuThan = than is not null && !(coBiMat && maTrangThai is >= 200 and < 300);
        string? json = null;
        if (luuThan)
        {
            json = JsonSerializer.Serialize(than, than!.GetType(), httpContext.LayJsonSerializerOptions());
            if (Encoding.UTF8.GetByteCount(json) > ThanToiDaByte)
            {
                throw new InvalidOperationException("Than phan hoi tuan tu hoa vuot 65536 byte: phan hoi cua endpoint co Idempotency-Key phai tra id de client goi Lay (API-13 muc 7).");
            }
        }

        return new PhanHoiIdempotency(maTrangThai, location, eTag, json, coBiMat && maTrangThai is >= 200 and < 300);
    }
}
