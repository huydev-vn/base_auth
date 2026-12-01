namespace BaseAuth.Foundation.Domain.Auditing;

/// <summary>Cot kiem toan lan cap nhat gan nhat; rong cho toi khi co cap nhat dau tien.</summary>
public interface IKiemToanCapNhat
{
    DateTimeOffset? ThoiDiemCapNhat { get; }

    Guid? CapNhatBoiId { get; }
}
