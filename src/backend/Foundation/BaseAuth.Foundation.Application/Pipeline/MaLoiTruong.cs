namespace BaseAuth.Foundation.Application.Pipeline;

/// <summary>Ma loi theo truong cua loi validation (API-08), dung cho <c>WithErrorCode</c> cua validator. Tap dong theo bang API-08.</summary>
public static class MaLoiTruong
{
    public const string KhongCoGiaTri = "HeThong.Request.KhongCoGiaTri";

    public const string ViPhamDoDaiToiDa = "HeThong.Request.ViPhamDoDaiToiDa";

    public const string ViPhamDoDaiToiThieu = "HeThong.Request.ViPhamDoDaiToiThieu";

    public const string ViPhamGiaTriToiDa = "HeThong.Request.ViPhamGiaTriToiDa";

    public const string ViPhamGiaTriToiThieu = "HeThong.Request.ViPhamGiaTriToiThieu";

    public const string SaiDinhDang = "HeThong.Request.SaiDinhDang";

    public const string GiaTriKhongHopLe = "HeThong.Request.GiaTriKhongHopLe";

    public const string KhongHopLe = "HeThong.Request.KhongHopLe";
}
