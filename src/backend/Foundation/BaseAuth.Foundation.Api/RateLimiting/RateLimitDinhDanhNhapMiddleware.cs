using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>
/// Chuan bi khoa "dinh danh nguoi dung nhap" cho rate limiting route an danh dang nhap/quen mat khau (KTB-HOST-02, API-12): doc truong JSON da cau hinh tu than (dem, tua ve dau), chuan hoa
/// (cat khoang trang, FormKC, chu thuong), bam SHA-256 roi dat vao <c>HttpContext.Items</c>; gia tri khong doc duoc (khong phai JSON, qua 16 KiB, khong chunked) dung chung phan vung
/// <see cref="KhoaKhongRo"/> (that bai thi dong). Dung giua <c>UseAuthentication</c> va <c>UseRateLimiter</c>; chi chay voi endpoint co chinh sach <c>DangNhap</c>/<c>QuenMatKhau</c>.
/// </summary>
public sealed class RateLimitDinhDanhNhapMiddleware(RequestDelegate next, IOptionsMonitor<RateLimitingOptions> tuyChon)
{
    /// <summary>Khoa dung chung khi khong doc duoc dinh danh nhap.</summary>
    public const string KhoaKhongRo = "khong-ro";

    private const int KichThuocDocToiDa = 16 * 1024;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var cauHinh = tuyChon.CurrentValue;
        var ten = RateLimitPhanVung.LayChinhSachDinhDanhNhap(httpContext, cauHinh);
        if (ten is not null)
        {
            var tenTruong = RateLimitPhanVung.LayCauHinhChinhSach(ten, cauHinh)!.TenTruongJson;
            httpContext.Items[Http.HttpContextExtensions.KhoaDinhDanhNhap] = await DocKhoaAsync(httpContext.Request, tenTruong, httpContext.RequestAborted).ConfigureAwait(false);
        }

        await next(httpContext).ConfigureAwait(false);
    }

    /// <summary>Chuan hoa roi bam SHA-256 (hex chu thuong) dinh danh nguoi dung nhap.</summary>
    public static string BamDinhDanh(string dinhDanh)
    {
        ArgumentNullException.ThrowIfNull(dinhDanh);

        var chuanHoa = dinhDanh.Trim().Normalize(NormalizationForm.FormKC).ToLowerInvariant();
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(chuanHoa)));
    }

    private static async Task<string> DocKhoaAsync(HttpRequest request, string tenTruong, CancellationToken cancellationToken)
    {
        if (request.ContentLength is not long doDai || doDai is 0 or > KichThuocDocToiDa || !request.HasJsonContentType())
        {
            return KhoaKhongRo;
        }

        request.EnableBuffering();
        try
        {
            using var taiLieu = await JsonDocument.ParseAsync(request.Body, new JsonDocumentOptions { MaxDepth = 8, AllowDuplicateProperties = false }, cancellationToken).ConfigureAwait(false);
            if (taiLieu.RootElement.ValueKind == JsonValueKind.Object)
            {
                // Khoa JSON khong phan biet hoa thuong (nhu bind cua API-11): trung ten o bat ky kieu chu nao thi khong tin duoc gia tri nao se vao handler -> khoa khong ro (that bai thi dong).
                string? giaTriTim = null;
                var soLanKhop = 0;
                foreach (var thuocTinh in taiLieu.RootElement.EnumerateObject())
                {
                    if (!string.Equals(thuocTinh.Name, tenTruong, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    soLanKhop++;
                    if (thuocTinh.Value.ValueKind == JsonValueKind.String)
                    {
                        giaTriTim = thuocTinh.Value.GetString();
                    }
                }

                if (soLanKhop == 1 && giaTriTim is { Length: > 0 })
                {
                    return BamDinhDanh(giaTriTim);
                }
            }
        }
        catch (JsonException)
        {
            // Than khong phai JSON hop le hoac co khoa JSON trung ten (AllowDuplicateProperties = false): handler se tra 400; o day chi can khoa phan vung an toan.
        }
        finally
        {
            request.Body.Position = 0;
        }

        return KhoaKhongRo;
    }
}
