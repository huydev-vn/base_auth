namespace BaseAuth.Foundation.Domain.Auditing;

/// <summary>Cot kiem toan luc tao; interceptor <c>SaveChanges</c> dien (GD2-BB-03).</summary>
public interface IKiemToanTao
{
    DateTimeOffset ThoiDiemTao { get; }

    Guid TaoBoiId { get; }
}
