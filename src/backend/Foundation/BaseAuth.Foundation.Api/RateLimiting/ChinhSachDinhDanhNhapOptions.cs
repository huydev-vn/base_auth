namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>Gioi han cua mot route an danh dang nhap/quen mat khau (API-12): hai gioi han dong thoi theo dia chi IP va theo dinh danh nguoi dung nhap (da chuan hoa, bam SHA-256).</summary>
public sealed class ChinhSachDinhDanhNhapOptions
{
    public GioiHanRateLimit TheoDiaChiIp { get; } = GioiHanRateLimit.Tao(20, 60);

    public GioiHanRateLimit TheoDinhDanh { get; } = GioiHanRateLimit.Tao(5, 60);

    /// <summary>Ten thuoc tinh JSON trong than request chua dinh danh nguoi dung nhap (khong phan biet hoa thuong).</summary>
    public string TenTruongJson { get; set; } = "tenDangNhap";
}
