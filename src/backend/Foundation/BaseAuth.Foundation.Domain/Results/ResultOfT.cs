namespace BaseAuth.Foundation.Domain.Results;

/// <summary>Ket qua co gia tri (KTB-LOI-01): thanh cong kem gia tri, hoac that bai kem <see cref="LoiMien"/>. Bat bien; bang nhau khi cung thanh cong voi gia tri bang nhau (<see cref="EqualityComparer{T}.Default"/>) hoac cung that bai voi loi bang nhau. Gia tri thanh cong duoc phep null neu <typeparamref name="T"/> cho phep.</summary>
/// <typeparam name="T">Kieu gia tri cua ket qua thanh cong.</typeparam>
public sealed class Result<T> : IEquatable<Result<T>>
{
    private readonly T? _giaTri;
    private readonly LoiMien? _loi;

    internal Result(T? giaTri, LoiMien? loi)
    {
        _giaTri = giaTri;
        _loi = loi;
    }

    public bool LaThanhCong => _loi is null;

    public bool LaThatBai => _loi is not null;

    /// <summary>Gia tri cua ket qua thanh cong.</summary>
    /// <exception cref="InvalidOperationException">Ket qua that bai.</exception>
    public T GiaTri => _loi is null
        ? _giaTri!
        : throw new InvalidOperationException("Ket qua that bai khong co gia tri.");

    /// <summary>Loi cua ket qua that bai.</summary>
    /// <exception cref="InvalidOperationException">Ket qua thanh cong.</exception>
    public LoiMien Loi => _loi ?? throw new InvalidOperationException("Ket qua thanh cong khong co loi.");

    public bool Equals(Result<T>? other) =>
        other is not null
        && Equals(_loi, other._loi)
        && EqualityComparer<T?>.Default.Equals(_giaTri, other._giaTri);

    public override bool Equals(object? obj) => Equals(obj as Result<T>);

    public override int GetHashCode() => HashCode.Combine(_loi, _giaTri);

    public static bool operator ==(Result<T>? trai, Result<T>? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(Result<T>? trai, Result<T>? phai) => !(trai == phai);
}
