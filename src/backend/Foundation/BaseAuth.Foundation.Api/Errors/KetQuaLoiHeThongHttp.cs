using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>Ket qua loi cua tang HTTP (idempotency, <c>If-Match</c>, ...): ghi ProblemDetails theo <see cref="LoiHeThong"/> (API-06, API-07).</summary>
public sealed class KetQuaLoiHeThongHttp : IResult, IKetQuaHttpCoTheLuu
{
    private readonly IReadOnlyList<LoiTruong>? _danhSachLoiTruong;

    private readonly string? _chiTiet;

    public KetQuaLoiHeThongHttp(LoiHeThong loi, IReadOnlyList<LoiTruong>? danhSachLoiTruong = null, string? chiTiet = null)
    {
        ArgumentNullException.ThrowIfNull(loi);

        Loi = loi;
        _danhSachLoiTruong = danhSachLoiTruong;
        _chiTiet = chiTiet;
    }

    public LoiHeThong Loi { get; }

    public int MaTrangThai => Loi.MaTrangThai;

    public string? ETag => null;

    public string? LayLocation(HttpContext httpContext) => null;

    public object? LayThan(HttpContext httpContext) => PhanHoiLoi.Tao(httpContext, Loi, _danhSachLoiTruong, _chiTiet);

    public Task ExecuteAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        return PhanHoiLoi.GhiAsync(httpContext, PhanHoiLoi.Tao(httpContext, Loi, _danhSachLoiTruong, _chiTiet));
    }
}
