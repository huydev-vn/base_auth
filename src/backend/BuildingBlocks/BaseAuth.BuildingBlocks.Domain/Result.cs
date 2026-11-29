namespace BaseAuth.BuildingBlocks.Domain;

/// <summary>Ket qua khong co gia tri tra ve (KTB-LOI-01): thanh cong, hoac that bai kem <see cref="LoiMien"/>. Bat bien.</summary>
public sealed class Result
{
    private static readonly Result ThanhCongDuyNhat = new(null);

    private readonly LoiMien? _loi;

    private Result(LoiMien? loi) => _loi = loi;

    public bool LaThanhCong => _loi is null;

    public bool LaThatBai => _loi is not null;

    /// <summary>Loi cua ket qua that bai; ket qua thanh cong khong co loi.</summary>
    /// <exception cref="InvalidOperationException">Ket qua thanh cong.</exception>
    public LoiMien Loi => _loi ?? throw new InvalidOperationException("Ket qua thanh cong khong co loi.");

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
