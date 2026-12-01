using System.Text.Json;
using BaseAuth.Foundation.Api.Serialization;
using BaseAuth.Foundation.Application.Concurrency;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// <c>IExceptionHandler</c> toan cuc (KTB-LOI-02, KTB-LOI-03, API-07): doi exception sang ProblemDetails, <b>khong bao gio</b> lo stack trace, ten kieu, thong diep, SQL.
/// Loi bind/deserialize JSON (<c>400</c>, kem <c>errors[].pointer</c> tu <c>JsonException.Path</c>), <c>413</c>, <c>415</c> tu <c>BadHttpRequestException</c>;
/// token dong thoi (<c>412</c>) qua <see cref="INhanDienLoiHeThong"/>; con lai <c>500</c> <c>HeThong.Loi.KhongXacDinh</c> va ghi log kem exception.
/// </summary>
public sealed partial class GlobalExceptionHandler(IEnumerable<INhanDienLoiHeThong> boNhanDien, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const int MaClientDongKetNoi = 499;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = MaClientDongKetNoi;
            return true;
        }

        var problem = TaoProblem(httpContext, exception);
        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            LogLoiKhongXuLy(logger, exception);
        }
        else
        {
            LogLoiRequest(logger, problem.Status ?? 0);
        }

        await PhanHoiLoi.GhiAsync(httpContext, problem).ConfigureAwait(false);
        return true;
    }

    private Microsoft.AspNetCore.Mvc.ProblemDetails TaoProblem(HttpContext httpContext, Exception exception)
    {
        var loiJson = TimExceptionTrongChuoi<JsonException>(exception);
        var loiHttp = TimExceptionTrongChuoi<BadHttpRequestException>(exception);

        if (loiHttp is { StatusCode: StatusCodes.Status413PayloadTooLarge or StatusCodes.Status415UnsupportedMediaType })
        {
            return PhanHoiLoi.Tao(httpContext, HeThongErrors.TheoMaTrangThai(loiHttp.StatusCode));
        }

        if (loiHttp is { StatusCode: StatusCodes.Status400BadRequest } && httpContext.Items[ThamSoThoiDiem.KhoaItemsThamSoSai] is string tenThamSoSai)
        {
            return PhanHoiLoi.Tao(httpContext, HeThongErrors.RequestKhongHopLe, [new LoiTruong(LoaiViTriLoi.ThamSo, tenThamSoSai, MaLoiTruong.SaiDinhDang)]);
        }

        if (loiJson is not null)
        {
            // STJ noi them duong dan vao thong diep cua JsonException do converter nem nen chi so khop theo "chua".
            var maTruong = loiJson.Message.Contains(DateTimeOffsetJsonConverter.ThongDiepSaiDinhDang, StringComparison.Ordinal)
                ? MaLoiTruong.SaiDinhDang
                : MaLoiTruong.KhongHopLe;
            var loiTruong = new LoiTruong(LoaiViTriLoi.ThanRequest, JsonPointerChuyenDoi.TuDuongDanJson(loiJson.Path), maTruong);
            return PhanHoiLoi.Tao(httpContext, HeThongErrors.RequestKhongHopLe, [loiTruong]);
        }

        if (loiHttp is not null)
        {
            return PhanHoiLoi.Tao(httpContext, HeThongErrors.TheoMaTrangThai(loiHttp.StatusCode));
        }

        foreach (var nhanDien in boNhanDien)
        {
            if (nhanDien.NhanDien(exception) == LoaiLoiHeThong.ConcurrencyTokenXungDot)
            {
                return PhanHoiLoi.Tao(httpContext, HeThongErrors.ConcurrencyTokenXungDot);
            }
        }

        return PhanHoiLoi.Tao(httpContext, HeThongErrors.LoiKhongXacDinh);
    }

    private static T? TimExceptionTrongChuoi<T>(Exception exception)
        where T : Exception
    {
        for (var hienTai = exception; hienTai is not null; hienTai = hienTai.InnerException)
        {
            if (hienTai is T khop)
            {
                return khop;
            }
        }

        return null;
    }

    [LoggerMessage(EventId = 1101, Level = LogLevel.Error, Message = "Loi khong xu ly trong request")]
    private static partial void LogLoiKhongXuLy(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Information, Message = "Request khong hop le o muc framework (ma {MaTrangThai})")]
    private static partial void LogLoiRequest(ILogger logger, int maTrangThai);
}
