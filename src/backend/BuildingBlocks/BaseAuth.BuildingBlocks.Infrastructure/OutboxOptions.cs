namespace BaseAuth.BuildingBlocks.Infrastructure;

/// <summary>
/// Cau hinh dich vu phat outbox (KTB-OB-03 muc 5, DT-KHAC-06): section <c>BuildingBlocks:Outbox</c>. Mac dinh chot o <c>GD2-BB-03</c>.
/// </summary>
public sealed class OutboxOptions
{
    /// <summary>Duong dan section trong cau hinh.</summary>
    public const string TenSection = "BuildingBlocks:Outbox";

    /// <summary>Thoi gian thue toi thieu (giay) bat buoc luc khoi dong (KTB-OB-03 muc 5).</summary>
    public const int ThoiGianThueToiThieuGiay = 60;

    /// <summary>So ban ghi toi da moi lo (N).</summary>
    public int SoBanGhiMoiLo { get; set; } = 50;

    /// <summary>Thoi gian thue lo (T, giay); phai lon hon thoi gian xu ly toi da mot lo va &gt;= 60.</summary>
    public int ThoiGianThueGiay { get; set; } = 120;

    /// <summary>Chu ky quet khi khong con viec (giay).</summary>
    public int ChuKyQuetGiay { get; set; } = 5;

    /// <summary>Nguong thu lai; dat nguong thi ban ghi khong con duoc chon (giu lai de dieu tra).</summary>
    public int NguongThuLai { get; set; } = 10;

    /// <summary>Co so backoff luy thua (giay): lan that bai thu n cho <c>CoSoBackoffGiay * 2^(n-1)</c> toi da <see cref="TranBackoffGiay"/>.</summary>
    public int CoSoBackoffGiay { get; set; } = 2;

    /// <summary>Tran backoff (giay).</summary>
    public int TranBackoffGiay { get; set; } = 600;

    /// <summary>Tinh thoi gian cho truoc lan thu lai tiep theo sau <paramref name="soLanThatBai"/> lan that bai (&gt;= 1): luy thua, co tran.</summary>
    public TimeSpan TinhBackoff(int soLanThatBai)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(soLanThatBai, 1);

        var mu = Math.Min(soLanThatBai - 1, 30);
        var giay = Math.Min((double)CoSoBackoffGiay * Math.Pow(2, mu), TranBackoffGiay);
        return TimeSpan.FromSeconds(giay);
    }
}
