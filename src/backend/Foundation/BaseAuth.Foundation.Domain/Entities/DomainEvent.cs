namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>
/// Goc cua domain event (KTB-DE-01): chi co hieu luc trong module phat. Ten lop theo mau <c>&lt;KhaiNiem&gt;&lt;DongTuQuaKhu&gt;DomainEvent</c>.
/// Id va thoi diem do nguoi goi truyen vao (KTB-DOM-03), khong doc dong ho he thong.
/// </summary>
public abstract record DomainEvent
{
    protected DomainEvent(Guid id, DateTimeOffset thoiDiemTao)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id su kien khong duoc rong.", nameof(id));
        }

        Id = id;
        ThoiDiemTao = thoiDiemTao;
    }

    public Guid Id { get; }

    public DateTimeOffset ThoiDiemTao { get; }
}
