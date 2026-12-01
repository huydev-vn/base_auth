namespace BaseAuth.Foundation.Api.Http;

/// <summary>
/// Gioi han request (API-18), section <c>Foundation:GioiHanRequest</c>. Kich thuoc than mac dinh con dat o <c>Kestrel:Limits:MaxRequestBodySize</c> (neu thieu: 1 MiB).
/// </summary>
public sealed class GioiHanRequestOptions
{
    public const string TenSection = "Foundation:GioiHanRequest";

    public const long KichThuocThanMacDinhByte = 1_048_576;

    public const long KichThuocThanNhapByte = 10_485_760;

    /// <summary>Thoi gian xu ly toi da moi endpoint, giay (API-18).</summary>
    public int ThoiGianXuLyMacDinhGiay { get; set; } = 30;

    /// <summary>Thoi gian xu ly toi da cua <c>TaiLen</c>, <c>Nhap</c>, <c>Xuat</c>, giay (API-18).</summary>
    public int ThoiGianXuLyDaiHanGiay { get; set; } = 300;

    /// <summary>Thoi gian cong them vao thoi gian xu ly toi da truoc khi coi giu cho idempotency la bo do (KTB-IDEM-01 buoc 7), giay.</summary>
    public int ThoiGianBuGiuChoBoDoGiay { get; set; } = 60;
}
