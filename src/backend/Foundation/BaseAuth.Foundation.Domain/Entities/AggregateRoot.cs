namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>Lop nen aggregate root: ghi nhan domain event khi trang thai doi, ha tang lay qua <see cref="IAggregateRoot"/>.</summary>
/// <typeparam name="TId">Id kieu manh <c>&lt;KhaiNiem&gt;Id</c>.</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : struct, IIdKieuManh
{
    private readonly List<DomainEvent> _danhSachDomainEvent = [];

    protected AggregateRoot(TId id)
        : base(id)
    {
    }

    public IReadOnlyCollection<DomainEvent> DanhSachDomainEvent => _danhSachDomainEvent.AsReadOnly();

    public void XoaDanhSachDomainEvent() => _danhSachDomainEvent.Clear();

    public void XoaDomainEventDaPhat(IReadOnlyCollection<DomainEvent> daPhat)
    {
        ArgumentNullException.ThrowIfNull(daPhat);
        _ = _danhSachDomainEvent.RemoveAll(daPhat.Contains);
    }

    /// <summary>Ghi nhan mot domain event; goi tu phuong thuc doi trang thai cua aggregate.</summary>
    protected void TaoDomainEvent(DomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _danhSachDomainEvent.Add(domainEvent);
    }
}
