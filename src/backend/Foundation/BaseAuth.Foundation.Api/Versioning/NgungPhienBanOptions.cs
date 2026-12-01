namespace BaseAuth.Foundation.Api.Versioning;

/// <summary>Lich ngung mot phien ban major cua API (API-03): response co <c>Deprecation</c> (RFC 9745) va <c>Sunset</c> (RFC 8594).</summary>
public sealed class NgungPhienBanOptions
{
    public int Major { get; set; }

    /// <summary>Thoi diem phien ban bi danh dau ngung (<c>Deprecation</c>).</summary>
    public DateTimeOffset ThoiDiemNgung { get; set; }

    /// <summary>Thoi diem go bo (<c>Sunset</c>), toi thieu 6 thang sau ban chua phien ban moi (API-03); rong thi khong gui <c>Sunset</c>.</summary>
    public DateTimeOffset? ThoiDiemGo { get; set; }
}
