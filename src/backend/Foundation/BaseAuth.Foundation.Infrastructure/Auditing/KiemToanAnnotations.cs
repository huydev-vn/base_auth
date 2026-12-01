namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>Ten annotation EF danh dau cach ghi nhat ky kiem toan (NK-08); <c>DuLieuCaNhanAttribute</c>, <c>BiMatAttribute</c> dat cung annotation qua quy uoc model.</summary>
internal static class KiemToanAnnotations
{
    public const string Masking = "BaseAuth:KiemToan:Masking";

    public const string BiMat = "BaseAuth:KiemToan:BiMat";

    public const string LoaiTru = "BaseAuth:KiemToan:LoaiTru";
}
