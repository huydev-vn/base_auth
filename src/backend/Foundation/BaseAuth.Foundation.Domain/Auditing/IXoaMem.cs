namespace BaseAuth.Foundation.Domain.Auditing;

/// <summary>Xoa mem: dong van ton tai voi <see cref="DaXoa"/> la true; bo loc toan cuc an dong da xoa (csdl.md).</summary>
public interface IXoaMem
{
    bool DaXoa { get; }

    DateTimeOffset? ThoiDiemXoa { get; }

    Guid? XoaBoiId { get; }
}
