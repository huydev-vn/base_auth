namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>
/// Goc cua integration event di qua outbox giua cac module (KTB-GT-06). Id, thoi diem va correlation do nguoi phat truyen vao
/// (khong doc dong ho he thong; KTB-AT-30).
/// </summary>
public abstract record IntegrationEvent
{
    protected IntegrationEvent(Guid id, DateTimeOffset thoiDiemTao, string correlationId)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id su kien khong duoc rong.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        Id = id;
        ThoiDiemTao = thoiDiemTao;
        CorrelationId = correlationId;
    }

    public Guid Id { get; }

    public DateTimeOffset ThoiDiemTao { get; }

    public string CorrelationId { get; }
}
