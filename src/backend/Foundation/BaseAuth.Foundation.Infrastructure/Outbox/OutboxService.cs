using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>Cai dat <see cref="IOutboxService"/> (KTB-OB-01): chi dua event vao <see cref="OutboxBuffer"/> cua scope; viec ghi dong outbox do interceptor lo.</summary>
internal sealed class OutboxService(OutboxBuffer boDem) : IOutboxService
{
    public void Gui<TEvent>(TEvent suKien)
        where TEvent : IntegrationEvent
    {
        ArgumentNullException.ThrowIfNull(suKien);
        boDem.Them(suKien);
    }
}
