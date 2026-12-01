using BaseAuth.Foundation.Domain.Entities;

namespace BaseAuth.Foundation.Application.Messaging;

/// <summary>
/// Handler domain event trong module (KTB-DE-01..03): interceptor <c>SaveChanges</c> goi dong bo, cung scope DI, cung <c>DbContext</c> va cung giao dich voi
/// lenh dang luu. Ten lop <c>&lt;TenEvent&gt;Handler</c> trong <c>Features/&lt;Slice&gt;/</c> cua <c>*.Application</c>; chi cham module minh, khong I/O ngoai DB,
/// khong goi mediator (KTB-AT-17). Ten interface la <c>Consumer</c> vi CA1711 chan hau to <c>EventHandler</c> (QD-031).
/// </summary>
/// <typeparam name="TEvent">Kieu domain event.</typeparam>
public interface IDomainEventConsumer<in TEvent>
    where TEvent : DomainEvent
{
    /// <summary>Xu ly mot domain event; co the doi aggregate/phat them event, nhung khong tu goi <c>SaveChangesAsync</c>.</summary>
    ValueTask Handle(TEvent suKien, CancellationToken cancellationToken);
}
