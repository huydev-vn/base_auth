namespace BaseAuth.Foundation.Api.Versioning;

/// <summary>Danh sach phien ban dang ngung, section <c>Foundation:LichNgungPhienBan</c>; mac dinh rong (khong phien ban nao ngung).</summary>
public sealed class LichNgungPhienBanOptions
{
    public const string TenSection = "Foundation:LichNgungPhienBan";

    public IList<NgungPhienBanOptions> DanhSach { get; } = [];
}
