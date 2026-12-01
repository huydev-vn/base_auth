using System.Diagnostics;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Dung va ghi ProblemDetails RFC 9457 theo API-07, API-08: <c>type</c> = <c>urn:baseauth:loi:&lt;MaLoi&gt;</c>, <c>title</c> co dinh theo ma, <c>status</c>, <c>instance</c> khong kem query,
/// <c>code</c>, <c>traceId</c>, <c>correlationId</c>, <c>errors</c> (mang, chi o <c>400</c> validation). Khong bao gio chua thong diep exception, stack trace, SQL, ten kieu.
/// </summary>
public static class PhanHoiLoi
{
    public const string TienToLoaiLoi = "urn:baseauth:loi:";

    public const string LoaiNoiDung = "application/problem+json";

    internal const string KhoaMaLoi = "code";

    internal const string KhoaTraceId = "traceId";

    internal const string KhoaCorrelationId = "correlationId";

    internal const string KhoaDanhSachLoi = "errors";

    /// <summary>Dung ProblemDetails cho mot loi he thong (API-06).</summary>
    public static ProblemDetails Tao(HttpContext httpContext, LoiHeThong loi, IReadOnlyList<LoiTruong>? danhSachLoiTruong = null, string? chiTiet = null)
    {
        ArgumentNullException.ThrowIfNull(loi);

        return Tao(httpContext, loi.MaTrangThai, loi.MaLoi, loi.TieuDe, danhSachLoiTruong, chiTiet);
    }

    /// <summary>Dung ProblemDetails tu ma trang thai, ma loi, tieu de, danh sach loi theo truong va chi tiet (chi nhan du lieu chinh request da gui; cam o <c>500</c>).</summary>
    public static ProblemDetails Tao(
        HttpContext httpContext,
        int maTrangThai,
        string maLoi,
        string tieuDe,
        IReadOnlyList<LoiTruong>? danhSachLoiTruong = null,
        string? chiTiet = null)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentException.ThrowIfNullOrWhiteSpace(maLoi);
        ArgumentException.ThrowIfNullOrWhiteSpace(tieuDe);

        var chiTietDung = maTrangThai >= StatusCodes.Status500InternalServerError ? null : chiTiet;
        var problem = new ProblemDetails
        {
            Type = TienToLoaiLoi + maLoi,
            Title = tieuDe,
            Status = maTrangThai,
            Detail = chiTietDung,
            Instance = LayDuongDanKhongQuery(httpContext),
        };
        problem.Extensions[KhoaMaLoi] = maLoi;
        problem.Extensions[KhoaTraceId] = LayTraceId(httpContext);
        problem.Extensions[KhoaCorrelationId] = httpContext.LayCorrelationId();
        if (danhSachLoiTruong is { Count: > 0 })
        {
            problem.Extensions[KhoaDanhSachLoi] = danhSachLoiTruong.Select(ChuyenLoiTruong).ToList();
        }

        return problem;
    }

    /// <summary>Dung ProblemDetails cho <see cref="LoiMien"/> (ma, tieu de, loi theo truong lay tu loi mien).</summary>
    public static ProblemDetails Tao(HttpContext httpContext, int maTrangThai, LoiMien loi)
    {
        ArgumentNullException.ThrowIfNull(loi);

        return Tao(httpContext, maTrangThai, loi.MaLoi, loi.TieuDe, loi.DanhSachLoiTruong);
    }

    /// <summary>Ghi ProblemDetails voi <c>application/problem+json</c> bat ke header <c>Accept</c>.</summary>
    public static Task GhiAsync(HttpContext httpContext, ProblemDetails problem)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(problem);

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        return httpContext.Response.WriteAsJsonAsync(problem, httpContext.LayJsonSerializerOptions(), LoaiNoiDung, httpContext.RequestAborted);
    }

    /// <summary>
    /// Chuan hoa ProblemDetails do framework tao (<c>AddProblemDetails</c>, routing, challenge): dat <c>type</c>, <c>title</c>, <c>code</c>, <c>traceId</c>, <c>correlationId</c>, <c>instance</c>
    /// theo bang <see cref="HeThongErrors"/>; bo <c>detail</c> o <c>5xx</c>. ProblemDetails do <see cref="Tao(HttpContext, LoiHeThong, IReadOnlyList{LoiTruong}?, string?)"/> da du nen giu nguyen.
    /// </summary>
    public static void ChuanHoa(HttpContext httpContext, ProblemDetails problem)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(problem);

        var maTrangThai = problem.Status ?? httpContext.Response.StatusCode;
        problem.Status = maTrangThai;
        if (!problem.Extensions.ContainsKey(KhoaMaLoi))
        {
            var loi = HeThongErrors.TheoMaTrangThai(maTrangThai);
            problem.Type = TienToLoaiLoi + loi.MaLoi;
            problem.Title = loi.TieuDe;
            problem.Extensions[KhoaMaLoi] = loi.MaLoi;
        }

        problem.Instance ??= LayDuongDanKhongQuery(httpContext);
        problem.Extensions[KhoaTraceId] = LayTraceId(httpContext);
        problem.Extensions[KhoaCorrelationId] = httpContext.LayCorrelationId();
        if (maTrangThai >= StatusCodes.Status500InternalServerError)
        {
            problem.Detail = null;
        }
    }

    private static string LayDuongDanKhongQuery(HttpContext httpContext) => $"{httpContext.Request.PathBase}{httpContext.Request.Path}";

    private static string LayTraceId(HttpContext httpContext) => Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;

    private static Dictionary<string, object?> ChuyenLoiTruong(LoiTruong loiTruong)
    {
        var phanTu = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [loiTruong.LoaiViTri == LoaiViTriLoi.ThanRequest ? "pointer" : "parameter"] = loiTruong.ViTri,
            [KhoaMaLoi] = loiTruong.MaLoi,
        };
        foreach (var gioiHan in loiTruong.GioiHan)
        {
            phanTu[gioiHan.Key] = gioiHan.Value;
        }

        return phanTu;
    }
}
