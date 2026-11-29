using Microsoft.Extensions.Logging;

namespace BaseAuth.BuildingBlocks.Application.UnitTests;

/// <summary>Logger gia ghi lai moi dong log de test kiem tra muc, EventId va noi dung.</summary>
internal sealed class LoggerGia<T> : ILogger<T>
{
    public List<BanGhiLog> DanhSachBanGhi { get; } = [];

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        ArgumentNullException.ThrowIfNull(formatter);
        DanhSachBanGhi.Add(new BanGhiLog(logLevel, eventId.Id, formatter(state, exception), exception));
    }
}
