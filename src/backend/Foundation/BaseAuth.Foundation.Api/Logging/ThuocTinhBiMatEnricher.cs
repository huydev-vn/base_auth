using Serilog.Core;
using Serilog.Events;

namespace BaseAuth.Foundation.Api.Logging;

/// <summary>
/// Bo loc theo <b>ten thuoc tinh</b> (NK-11, NK-13): thuoc tinh cap cao cua ban ghi log co ten chua tu khoa bi mat (<see cref="MaskingDestructuringPolicy.TuKhoaDanhDauBiMat"/>,
/// khong phan biet hoa thuong; vi du <c>{Authorization}</c>, <c>{MatKhau}</c>) bi thay bang <see cref="MaskingDestructuringPolicy.GiaTriBiMat"/> truoc khi toi sink. Bo sung
/// cho <see cref="MaskingDestructuringPolicy"/> (che thuoc tinh long ben trong doi tuong ghi bang <c>{@...}</c>); chi la luoi an toan, quy tac van la chi ghi Id.
/// </summary>
public sealed class ThuocTinhBiMatEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        ArgumentNullException.ThrowIfNull(logEvent);
        ArgumentNullException.ThrowIfNull(propertyFactory);

        foreach (var ten in logEvent.Properties.Keys.Where(MaskingDestructuringPolicy.LaTenBiMat).ToList())
        {
            logEvent.AddOrUpdateProperty(new LogEventProperty(ten, new ScalarValue(MaskingDestructuringPolicy.GiaTriBiMat)));
        }
    }
}
