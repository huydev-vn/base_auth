using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Log cua <c>FieldEncryption</c> (NK-11: <c>LoggerMessage</c>); khong bao gio ghi vat lieu khoa hay ban ro (NK-13).</summary>
internal static partial class FieldEncryptionLog
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Đã tạo khóa mã hóa trường đầu tiên, phiên bản {PhienBan}.")]
    public static partial void LogDaTaoKey(ILogger logger, int phienBan);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Warning, Message = "Chưa khởi tạo khóa mã hóa trường vì migration chưa sẵn sàng: {LyDo}.")]
    public static partial void LogChuaKhoiTaoKey(ILogger logger, string? lyDo);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Warning, Message = "Đã xoay khóa mã hóa trường, phiên bản đang dùng mới {PhienBan}.")]
    public static partial void LogDaXoayKey(ILogger logger, int phienBan);

    [LoggerMessage(EventId = 3004, Level = LogLevel.Warning, Message = "Đã thu hồi khóa mã hóa trường phiên bản {PhienBan}.")]
    public static partial void LogDaThuHoiKey(ILogger logger, int phienBan);

    [LoggerMessage(EventId = 3005, Level = LogLevel.Warning, Message = "Đã bọc lại {SoKhoa} khóa mã hóa trường bằng khóa Data Protection mặc định hiện tại.")]
    public static partial void LogDaBocLaiKey(ILogger logger, int soKhoa);
}
