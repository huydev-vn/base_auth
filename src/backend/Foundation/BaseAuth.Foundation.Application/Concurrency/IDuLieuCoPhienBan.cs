namespace BaseAuth.Foundation.Application.Concurrency;

/// <summary>
/// Gia tri tra ve cua handler kem token dong thoi de tang HTTP dat <c>ETag</c> manh (API-14): token khong nam trong DTO/than JSON.
/// <c>ToHttpResult</c> boc <see cref="DuLieu"/> vao than va dat <c>ETag</c> tu <see cref="ConcurrencyToken"/>.
/// </summary>
public interface IDuLieuCoPhienBan
{
    /// <summary>Gia tri tra ve cho client (than phan hoi).</summary>
    object? DuLieu { get; }

    /// <summary>Token dong thoi hien tai cua aggregate (cot <c>xmin</c>).</summary>
    uint ConcurrencyToken { get; }
}
