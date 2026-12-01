using Mediator;
using Microsoft.Extensions.Logging;
using BaseAuth.Foundation.Application.Authorization;

namespace BaseAuth.Foundation.Application.Pipeline;

/// <summary>
/// Pipeline behavior ghi log moi request (ngoai cung, boc <see cref="ValidationBehavior{TMessage, TResponse}"/>): ten kieu request, ket qua, thoi gian. KHONG ghi
/// noi dung request/phan hoi (co the chua du lieu ca nhan, bi mat; BM-F), chi ten kieu, ma loi co dinh va ten kieu exception. Exception duoc de di tiep
/// (khong nuot; NTLV-CAM-07), <c>IExceptionHandler</c> cua Foundation.Api ghi log chi tiet.
/// </summary>
/// <typeparam name="TMessage">Kieu command/query.</typeparam>
/// <typeparam name="TResponse">Kieu phan hoi cua handler.</typeparam>
public sealed class LoggingBehavior<TMessage, TResponse>(ILogger<LoggingBehavior<TMessage, TResponse>> logger, TimeProvider timeProvider)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private static readonly string TenYeuCau = typeof(TMessage).Name;

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        var batDau = timeProvider.GetTimestamp();
        LoggingBehaviorLog.BatDau(logger, TenYeuCau);
        try
        {
            var phanHoi = await next(message, cancellationToken).ConfigureAwait(false);
            var thoiGian = timeProvider.GetElapsedTime(batDau);
            var loi = KetQuaTruyCap<TResponse>.LayLoi?.Invoke(phanHoi);
            if (loi is null)
            {
                LoggingBehaviorLog.ThanhCong(logger, TenYeuCau, thoiGian.TotalMilliseconds);
            }
            else
            {
                LoggingBehaviorLog.ThatBai(logger, TenYeuCau, loi.MaLoi, loi.Loai, thoiGian.TotalMilliseconds);
            }

            return phanHoi;
        }
        catch (Exception ngoaiLe) when (GhiNgoaiLe(ngoaiLe, batDau))
        {
            throw;
        }
    }

    private bool GhiNgoaiLe(Exception ngoaiLe, long batDau)
    {
        LoggingBehaviorLog.NgoaiLe(logger, TenYeuCau, ngoaiLe.GetType().Name, timeProvider.GetElapsedTime(batDau).TotalMilliseconds);
        return false;
    }
}
