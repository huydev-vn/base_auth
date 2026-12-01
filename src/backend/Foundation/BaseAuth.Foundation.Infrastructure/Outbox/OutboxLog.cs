using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

internal static partial class OutboxLog
{
    [LoggerMessage(EventId = 2001, Level = LogLevel.Debug, Message = "Outbox {TenModule}: thuê {SoBanGhi} bản ghi")]
    internal static partial void DaThueLo(ILogger logger, string tenModule, int soBanGhi);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Warning, Message = "Outbox {TenModule}: event {SuKienId} thất bại lần {SoLanThuLai} ở handler {TenHandler} ({KieuException}), thử lại lúc {ThoiDiemThuLai:o}, CorrelationId {CorrelationId}")]
    internal static partial void HandlerThatBai(ILogger logger, string tenModule, Guid suKienId, int soLanThuLai, string tenHandler, string kieuException, DateTimeOffset thoiDiemThuLai, string correlationId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Error, Message = "Outbox {TenModule}: event {SuKienId} ({TenKieu}) đạt ngưỡng thử lại {SoLanThuLai}, không còn được phát tự động; CorrelationId {CorrelationId}")]
    internal static partial void DatNguongThuLai(ILogger logger, string tenModule, Guid suKienId, string tenKieu, int soLanThuLai, string correlationId);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Warning, Message = "Outbox {TenModule}: không ghi được kết quả cho event {SuKienId} vì lần thuê đã bị bản sao khác chiếm")]
    internal static partial void MatLanThue(ILogger logger, string tenModule, Guid suKienId);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Error, Message = "Outbox {TenModule}: vòng quét lỗi ({KieuException})")]
    internal static partial void VongQuetLoi(ILogger logger, Exception exception, string tenModule, string kieuException);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Warning, Message = "Outbox {TenModule}: event {SuKienId} có tên kiểu không nhận diện được ({TenKieu}); tính là thất bại và thử lại theo backoff, CorrelationId {CorrelationId}")]
    internal static partial void KieuKhongNhanDien(ILogger logger, string tenModule, Guid suKienId, string tenKieu, string correlationId);
}
