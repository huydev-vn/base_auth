using BaseAuth.Foundation.Contracts;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Authorization;

/// <summary>Log cua phan quyen (NK-11: <c>LoggerMessage</c>).</summary>
internal static partial class QuyenHanLog
{
    [LoggerMessage(EventId = 3101, Level = LogLevel.Error, Message = "Không ghi được sự kiện an ninh {LoaiSuKien}; request bị từ chối với lỗi hệ thống.")]
    public static partial void LogGhiSuKienAnNinhThatBai(ILogger logger, LoaiSuKien loaiSuKien, Exception exception);
}
