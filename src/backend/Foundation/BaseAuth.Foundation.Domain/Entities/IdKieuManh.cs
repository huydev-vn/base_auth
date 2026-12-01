namespace BaseAuth.Foundation.Domain.Entities;

/// <summary>Tien ich sinh Id kieu manh moi bang UUID v7 (ADR-0021 QD 2).</summary>
public static class IdKieuManh
{
    /// <summary>Sinh Id moi: <c>Guid.CreateVersion7(thoiDiem)</c>, <paramref name="thoiDiem"/> lay tu <see cref="TimeProvider"/> o handler (KTB-DOM-03).</summary>
    public static TId TaoMoi<TId>(DateTimeOffset thoiDiem)
        where TId : struct, IIdKieuManh<TId> => TId.Tao(Guid.CreateVersion7(thoiDiem));
}
