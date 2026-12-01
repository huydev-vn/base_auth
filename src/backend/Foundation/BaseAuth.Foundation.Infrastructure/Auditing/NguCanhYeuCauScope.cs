using BaseAuth.Foundation.Application;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>
/// Cai dat mac dinh <see cref="INguCanhYeuCau"/> cho scope khong co HTTP (tac vu nen, outbox, seed, test): moi scope co ma tuong quan rieng (UUID v7 tu
/// <see cref="TimeProvider"/>), khong co IP va user agent (NK-02). Ban HTTP (<c>GD2-BB-04</c>) thay dang ky nay.
/// </summary>
public sealed class NguCanhYeuCauScope(TimeProvider thoiGian) : INguCanhYeuCau
{
    public string CorrelationId { get; } = Guid.CreateVersion7(thoiGian.GetUtcNow()).ToString("D", System.Globalization.CultureInfo.InvariantCulture);

    public string? DiaChiIp => null;

    public string? UserAgent => null;
}
