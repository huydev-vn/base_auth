namespace BaseAuth.Foundation.Application.Concurrency;

/// <summary>Cai dat <see cref="IDuLieuCoPhienBan"/>: gia tri <typeparamref name="T"/> kem token dong thoi (API-14).</summary>
/// <typeparam name="T">Kieu du lieu tra ve cho client.</typeparam>
/// <param name="DuLieu">Gia tri tra ve cho client.</param>
/// <param name="ConcurrencyToken">Token dong thoi hien tai.</param>
public sealed record DuLieuCoPhienBan<T>(T DuLieu, uint ConcurrencyToken) : IDuLieuCoPhienBan
{
    object? IDuLieuCoPhienBan.DuLieu => DuLieu;
}
