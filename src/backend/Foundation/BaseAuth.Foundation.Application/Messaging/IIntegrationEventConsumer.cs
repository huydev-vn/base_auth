using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Application.Messaging;

/// <summary>
/// Handler integration event o module nhan (KTB-OB-05): dat trong <c>Features/&lt;Slice&gt;/</c> cua slice command ma no thuc hien, ten lop
/// <c>&lt;TenEvent&gt;Handler</c>. Lop boc inbox (KTB-OB-04) mo giao dich, bo qua neu da xu ly, goi <see cref="Handle"/>, ghi inbox va
/// <c>SaveChangesAsync</c> mot lan; handler khong tu goi <c>SaveChangesAsync</c> va khong goi mediator (KTB-SLICE-03, 04).
/// </summary>
/// <typeparam name="TEvent">Kieu integration event.</typeparam>
public interface IIntegrationEventConsumer<in TEvent>
    where TEvent : IntegrationEvent
{
    /// <summary>Xu ly mot event; giao lap duoc (it nhat mot lan) nen phai idempotent ve hieu ung.</summary>
    ValueTask Handle(TEvent suKien, CancellationToken cancellationToken);
}
