using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Ghi <c>DateTimeOffset</c> xuong <c>timestamptz</c> o UTC (offset 0) va lam tron xuong micro giay (CSDL-09): Npgsql tu choi offset khac 0, con so sanh bang va
/// chuoi bam can micro giay. Doc ve giu nguyen (Npgsql tra offset 0).
/// </summary>
public sealed class DateTimeOffsetMicroConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
{
    private const long TickMoiMicroGiay = 10;

    public DateTimeOffsetMicroConverter()
        : base(giaTri => LamTron(giaTri), giaTri => giaTri)
    {
    }

    /// <summary>Doi sang UTC va cat phan duoi micro giay.</summary>
    public static DateTimeOffset LamTron(DateTimeOffset giaTri)
    {
        var tick = giaTri.UtcTicks;
        return new DateTimeOffset(tick - (tick % TickMoiMicroGiay), TimeSpan.Zero);
    }
}
