namespace BaseAuth.BuildingBlocks.Domain;

/// <summary>Ket qua co gia tri (KTB-LOI-01): thanh cong kem gia tri, hoac that bai kem <see cref="LoiMien"/>. Bat bien.</summary>
/// <typeparam name="T">Kieu gia tri cua ket qua thanh cong.</typeparam>
public sealed class Result<T>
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
}
