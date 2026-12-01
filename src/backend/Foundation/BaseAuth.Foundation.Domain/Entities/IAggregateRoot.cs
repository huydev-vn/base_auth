namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>
/// Danh dau aggregate root va lo danh sach domain event cho ha tang (KTB-DOM-04, KTB-DE-02).
/// Ha tang nhan dien aggregate qua giao dien nay, khong qua lop nen.
/// </summary>
public interface IAggregateRoot
{
    /// <summary>Domain event da ghi nhan, chua duoc phat.</summary>
    IReadOnlyCollection<DomainEvent> DanhSachDomainEvent { get; }

    /// <summary>Xoa danh sach domain event sau khi ha tang da lay de phat (khong phai xoa mem).</summary>
    void XoaDanhSachDomainEvent();

    /// <summary>Chi xoa cac domain event da phat (theo tham chieu), giu lai event do handler vua ghi them trong luc phat de vong sau xu ly (KTB-DE-02).</summary>
    void XoaDomainEventDaPhat(IReadOnlyCollection<DomainEvent> daPhat);
}
