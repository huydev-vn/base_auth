namespace BaseAuth.Foundation.Domain.Results;

/// <summary>Ket qua khong co gia tri tra ve (KTB-LOI-01): thanh cong, hoac that bai kem <see cref="LoiMien"/>. Bat bien; bang nhau khi cung thanh cong hoac cung that bai voi loi bang nhau.</summary>
public sealed class Result : IEquatable<Result>
{
    private static readonly Result ThanhCongDuyNhat = new(null);

    private readonly LoiMien? _loi;

    private Result(LoiMien? loi) => _loi = loi;

    public bool LaThanhCong => _loi is null;

    public bool LaThatBai => _loi is not null;

    /// <summary>Loi cua ket qua that bai; ket qua thanh cong khong co loi.</summary>
    /// <exception cref="InvalidOperationException">Ket qua thanh cong.</exception>
    public LoiMien Loi => _loi ?? throw new InvalidOperationException("Ket qua thanh cong khong co loi.");

    public bool Equals(Result? other) => other is not null && Equals(_loi, other._loi);

    public override bool Equals(object? obj) => Equals(obj as Result);

    public override int GetHashCode() => _loi?.GetHashCode() ?? 0;

    public static bool operator ==(Result? trai, Result? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(Result? trai, Result? phai) => !(trai == phai);

    public static Result ThanhCong() => ThanhCongDuyNhat;

    public static Result ThatBai(LoiMien loi)
    {
        ArgumentNullException.ThrowIfNull(loi);
        return new Result(loi);
    }

    public static Result<T> ThanhCong<T>(T giaTri) => new(giaTri, null);

    public static Result<T> ThatBai<T>(LoiMien loi)
    {
        ArgumentNullException.ThrowIfNull(loi);
        return new Result<T>(default, loi);
    }
}
