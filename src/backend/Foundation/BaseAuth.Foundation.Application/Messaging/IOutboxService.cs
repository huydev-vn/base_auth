using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Application.Messaging;

/// <summary>
/// Abstraction dua integration event vao outbox cua module phat (KTB-OB-01). Chi dua vao change tracker cua <c>&lt;M&gt;DbContext</c>;
/// ban ghi outbox duoc ghi trong cung <c>SaveChangesAsync</c> voi thay doi nghiep vu, rollback thi event khong ton tai. Cai dat o <c>GD2-BB-03</c>.
/// </summary>
public interface IOutboxService
{
    /// <summary>Dua <paramref name="suKien"/> vao outbox cua module phat; khong I/O, khong luu.</summary>
    /// <typeparam name="TEvent">Kieu integration event.</typeparam>
    void Gui<TEvent>(TEvent suKien)
        where TEvent : IntegrationEvent;
}
