using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Provider log thu: gom moi dong log kem cac scope dang mo (de kiem ma tuong quan trong log scope va khong ro ri du lieu nhay cam).</summary>
public sealed class BoGhiLogThu : ILoggerProvider, ISupportExternalScope
{
    private IExternalScopeProvider _scope = new LoggerExternalScopeProvider();

    public ConcurrentQueue<DongLog> DanhSachDong { get; } = new();

    public sealed record DongLog(string TenLogger, LogLevel MucDo, string ThongDiep, IReadOnlyList<object?> DanhSachScope, Exception? LoiKemTheo);

    public ILogger CreateLogger(string categoryName) => new BoGhi(this, categoryName);

    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scope = scopeProvider;

    public void Dispose()
    {
    }

    private sealed class BoGhi(BoGhiLogThu cha, string ten) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => cha._scope.Push(state);

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            ArgumentNullException.ThrowIfNull(formatter);

            var scope = new List<object?>();
            cha._scope.ForEachScope(static (s, danhSach) => danhSach.Add(s), scope);
            cha.DanhSachDong.Enqueue(new DongLog(ten, logLevel, formatter(state, exception), scope, exception));
        }
    }
}
