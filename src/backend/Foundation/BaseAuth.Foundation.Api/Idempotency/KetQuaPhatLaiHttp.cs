using System.Text;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Application.Idempotency;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>
/// Phat lai nguyen van phan hoi da luu cua <c>Idempotency-Key</c> (API-13 muc 5): ma trang thai, <c>Location</c>, <c>ETag</c>, than da luu kem <c>Idempotency-Replayed: true</c>.
/// Khong chay lai handler, khong ghi kiem toan lan hai.
/// </summary>
public sealed class KetQuaPhatLaiHttp : IResult
{
    public KetQuaPhatLaiHttp(BanGhiIdempotency banGhi)
    {
        ArgumentNullException.ThrowIfNull(banGhi);

        if (banGhi.TrangThai != TrangThaiIdempotency.HoanTat || banGhi.MaTrangThai is null)
        {
            throw new ArgumentException("Chi phat lai ban ghi da hoan tat.", nameof(banGhi));
        }

        BanGhi = banGhi;
    }

    public BanGhiIdempotency BanGhi { get; }

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var phanHoi = httpContext.Response;
        var maTrangThai = BanGhi.MaTrangThai!.Value;
        phanHoi.StatusCode = maTrangThai;
        phanHoi.Headers[HttpHeaderNames.IdempotencyReplayed] = "true";
        if (BanGhi.Location is not null)
        {
            phanHoi.Headers[HttpHeaderNames.Location] = BanGhi.Location;
        }

        if (BanGhi.ETag is not null)
        {
            phanHoi.Headers[HttpHeaderNames.ETag] = BanGhi.ETag;
        }

        if (BanGhi.ThanPhanHoi is string than)
        {
            phanHoi.ContentType = maTrangThai >= StatusCodes.Status400BadRequest ? PhanHoiLoi.LoaiNoiDung : "application/json; charset=utf-8";
            var byteThan = Encoding.UTF8.GetBytes(than);
            phanHoi.ContentLength = byteThan.Length;
            await phanHoi.Body.WriteAsync(byteThan, httpContext.RequestAborted).ConfigureAwait(false);
        }
    }
}
