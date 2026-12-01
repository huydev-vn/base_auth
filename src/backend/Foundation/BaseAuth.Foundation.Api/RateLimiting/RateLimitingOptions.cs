namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>
/// Gia tri rate limiting (KTB-HOST-02), section <c>RateLimiting</c> (DT-KHAC-06). Phan vung: chu the da xac thuc theo <c>chu_the_id</c>/<c>client_id</c>/tien to API key,
/// chua xac thuc theo dia chi IP da xu ly proxy (BM-TQ-07).
/// </summary>
public sealed class RateLimitingOptions
{
    public const string TenSection = "RateLimiting";

    public GioiHanRateLimit TheoDiaChiIp { get; } = GioiHanRateLimit.Tao(300, 60);

    public GioiHanRateLimit TheoChuThe { get; } = GioiHanRateLimit.Tao(600, 60);

    public ChinhSachDinhDanhNhapOptions DangNhap { get; } = new();

    public ChinhSachDinhDanhNhapOptions QuenMatKhau { get; } = new() { TenTruongJson = "email" };
}
