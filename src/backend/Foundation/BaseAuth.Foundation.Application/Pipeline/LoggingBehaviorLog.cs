using BaseAuth.Foundation.Domain.Results;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Application.Pipeline;

internal static partial class LoggingBehaviorLog
{
    [LoggerMessage(EventId = 1001, Level = LogLevel.Debug, Message = "Bắt đầu xử lý {TenYeuCau}")]
    internal static partial void BatDau(ILogger logger, string tenYeuCau);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Xử lý {TenYeuCau} thành công sau {ThoiGianMs} ms")]
    internal static partial void ThanhCong(ILogger logger, string tenYeuCau, double thoiGianMs);

    [LoggerMessage(EventId = 1003, Level = LogLevel.Warning, Message = "Xử lý {TenYeuCau} trả lỗi {MaLoi} ({LoaiLoi}) sau {ThoiGianMs} ms")]
    internal static partial void ThatBai(ILogger logger, string tenYeuCau, string maLoi, LoaiLoi loaiLoi, double thoiGianMs);

    [LoggerMessage(EventId = 1004, Level = LogLevel.Warning, Message = "Xử lý {TenYeuCau} ném exception {KieuException} sau {ThoiGianMs} ms")]
    internal static partial void NgoaiLe(ILogger logger, string tenYeuCau, string kieuException, double thoiGianMs);
}
