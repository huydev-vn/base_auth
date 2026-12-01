using BaseAuth.Foundation.Application.Security;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>Ten annotation EF danh dau cach ghi nhat ky kiem toan (NK-08); attribute cua <c>GD2-BB-05</c> se dat cung annotation qua convention.</summary>
internal static class KiemToanAnnotations
{
    public const string Masking = "BaseAuth:KiemToan:Masking";

    public const string BiMat = "BaseAuth:KiemToan:BiMat";

    public const string LoaiTru = "BaseAuth:KiemToan:LoaiTru";
}
