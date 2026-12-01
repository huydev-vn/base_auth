using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>Log cua <c>FieldEncryption</c> (NK-11: <c>LoggerMessage</c>); khong bao gio ghi vat lieu khoa hay ban ro (NK-13).</summary>
internal static partial class FieldEncryptionLog
{
    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Đã tạo khóa mã hóa trường đầu tiên.")]
    public static partial void LogDaTaoKeyDauTien(ILogger logger);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Warning, Message = "Chưa khởi tạo khóa mã hóa trường vì migration chưa sẵn sàng: {LyDo}.")]
    public static partial void LogChuaKhoiTaoKey(ILogger logger, string? lyDo);
}
