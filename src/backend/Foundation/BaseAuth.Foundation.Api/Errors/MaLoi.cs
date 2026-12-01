namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Ma loi he thong tang HTTP (API-06, DT-KHAC-01): hang <c>const string</c> de buoc build xuat sang tep ma loi cho frontend (DT-I18N-03, khoa i18n <c>loi.*</c> sinh tu <c>code</c>).
/// Ma <c>HeThong.Request.*</c> theo truong (API-08) o <c>MaLoiTruong</c> cua <c>Foundation.Application</c>.
/// </summary>
public static class MaLoi
{
    public const string IdempotencyKeyKhongHopLe = "HeThong.IdempotencyKey.KhongHopLe";

    public const string IdempotencyKeyXungDot = "HeThong.IdempotencyKey.XungDot";

    public const string IdempotencyKeyViPham = "HeThong.IdempotencyKey.ViPham";

    public const string TokenKhongHopLe = "HeThong.Token.KhongHopLe";

    public const string QuyenHanTuChoiTruyCap = "HeThong.QuyenHan.TuChoiTruyCap";

    public const string PhamViDuLieuTuChoiTruyCap = "HeThong.PhamViDuLieu.TuChoiTruyCap";

    public const string TaiNguyenKhongTimThay = "HeThong.TaiNguyen.KhongTimThay";

    public const string ConcurrencyTokenXungDot = "HeThong.ConcurrencyToken.XungDot";

    public const string ConcurrencyTokenKhongHopLe = "HeThong.ConcurrencyToken.KhongHopLe";

    public const string RequestViPhamKichThuocToiDa = "HeThong.Request.ViPhamKichThuocToiDa";

    public const string ContentTypeKhongHopLe = "HeThong.ContentType.KhongHopLe";

    public const string RateLimitViPham = "HeThong.RateLimit.ViPham";

    public const string LoiKhongXacDinh = "HeThong.Loi.KhongXacDinh";
}
