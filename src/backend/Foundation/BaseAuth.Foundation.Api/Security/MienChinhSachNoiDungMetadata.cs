namespace BaseAuth.Foundation.Api.Security;

/// <summary>
/// Danh dau endpoint mien <c>Content-Security-Policy</c> chat cua Api (<c>default-src 'none'</c>): chi dung cho giao dien tai lieu <c>/scalar</c> (API-20) ma host map o moi truong phat trien;
/// khong co duong tat theo moi truong (BM-CHUNG-04) vi chinh endpoint khong ton tai o <c>Production</c>.
/// </summary>
internal sealed class MienChinhSachNoiDungMetadata
{
    public static MienChinhSachNoiDungMetadata MacDinh { get; } = new();
}
