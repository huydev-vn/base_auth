using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Security;

namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>
/// Chon phan vung rate limiting (KTB-HOST-02): route xac thuc theo chu the, chua xac thuc theo dia chi IP da xu ly proxy (BM-TQ-07); route an danh dang nhap/quen mat khau co chinh sach co ten
/// voi hai gioi han dong thoi (IP va dinh danh nhap); <c>/health/*</c> va endpoint <c>DisableRateLimiting</c> khong bi gioi han.
/// </summary>
public static class RateLimitPhanVung
{
    private const string KhoaKhongGioiHan = "khong-gioi-han";

    /// <summary>Gioi han mac dinh cua request (bo qua route co chinh sach dang nhap/quen mat khau - da co gioi han IP rieng).</summary>
    public static RateLimitPartition<string> TaoMacDinh(HttpContext httpContext, RateLimitingOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(tuyChon);

        if (KhongGioiHan(httpContext) || LayChinhSachDinhDanhNhap(httpContext, tuyChon) is not null)
        {
            return RateLimitPartition.GetNoLimiter(KhoaKhongGioiHan);
        }

        var khoaChuThe = KhoaChuTheRateLimit.Lay(httpContext.User);
        return khoaChuThe is not null
            ? CuaSoCoDinh(khoaChuThe, tuyChon.TheoChuThe)
            : CuaSoCoDinh("ip:" + (DiaChiIpNguon.Lay(httpContext) ?? "khong-ro"), tuyChon.TheoDiaChiIp);
    }

    /// <summary>Gioi han theo dia chi IP cua chinh sach co ten (<see cref="ChinhSachRateLimit.DangNhap"/>, <see cref="ChinhSachRateLimit.QuenMatKhau"/>).</summary>
    public static RateLimitPartition<string> TaoTheoDiaChiIpCuaChinhSach(string tenChinhSach, HttpContext httpContext, RateLimitingOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(tuyChon);

        var chinhSach = LayCauHinhChinhSach(tenChinhSach, tuyChon)
            ?? throw new ArgumentException("Chinh sach rate limiting khong co trong cau hinh.", nameof(tenChinhSach));
        return CuaSoCoDinh($"dn-ip:{tenChinhSach}:{DiaChiIpNguon.Lay(httpContext) ?? "khong-ro"}", chinhSach.TheoDiaChiIp);
    }

    /// <summary>Gioi han theo dinh danh nguoi dung nhap (da bam SHA-256 boi <see cref="RateLimitDinhDanhNhapMiddleware"/>) cua route dang nhap/quen mat khau.</summary>
    public static RateLimitPartition<string> TaoTheoDinhDanh(HttpContext httpContext, RateLimitingOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(tuyChon);

        var ten = LayChinhSachDinhDanhNhap(httpContext, tuyChon);
        if (ten is null || KhongGioiHan(httpContext))
        {
            return RateLimitPartition.GetNoLimiter(KhoaKhongGioiHan);
        }

        var dinhDanh = httpContext.Items.TryGetValue(Http.HttpContextExtensions.KhoaDinhDanhNhap, out var giaTri) && giaTri is string bam
            ? bam
            : RateLimitDinhDanhNhapMiddleware.KhoaKhongRo;
        return CuaSoCoDinh($"dn-id:{ten}:{dinhDanh}", LayCauHinhChinhSach(ten, tuyChon)!.TheoDinhDanh);
    }

    /// <summary>Ten chinh sach dang nhap/quen mat khau gan tren endpoint, hoac <see langword="null"/>.</summary>
    public static string? LayChinhSachDinhDanhNhap(HttpContext httpContext, RateLimitingOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(tuyChon);

        var ten = httpContext.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;
        return LayCauHinhChinhSach(ten, tuyChon) is null ? null : ten;
    }

    /// <summary>Cau hinh cua chinh sach co ten, hoac <see langword="null"/> khi khong phai chinh sach dinh danh nhap.</summary>
    public static ChinhSachDinhDanhNhapOptions? LayCauHinhChinhSach(string? tenChinhSach, RateLimitingOptions tuyChon)
    {
        ArgumentNullException.ThrowIfNull(tuyChon);

        return tenChinhSach switch
        {
            ChinhSachRateLimit.DangNhap => tuyChon.DangNhap,
            ChinhSachRateLimit.QuenMatKhau => tuyChon.QuenMatKhau,
            _ => null,
        };
    }

    private static bool KhongGioiHan(HttpContext httpContext) =>
        httpContext.GetEndpoint()?.Metadata.GetMetadata<DisableRateLimitingAttribute>() is not null
        || httpContext.Request.Path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase);

    private static RateLimitPartition<string> CuaSoCoDinh(string khoa, GioiHanRateLimit gioiHan) =>
        RateLimitPartition.GetFixedWindowLimiter(
            khoa,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = gioiHan.SoYeuCauToiDa,
                Window = TimeSpan.FromSeconds(gioiHan.CuaSoGiay),
                QueueLimit = 0,
                AutoReplenishment = true,
            });
}
