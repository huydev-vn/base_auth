using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Npgsql;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Kiem tra TLS cua chuoi ket noi PostgreSQL luc khoi dong (BM-MM-03, BM-CHUNG-03, csdl.md muc TLS): ngoai Development phai <c>SSL Mode=VerifyFull</c> va khong
/// <c>Trust Server Certificate</c>, tru khi co <see cref="KetNoiCsdlOptions.ChoPhepHaYeuCauTls"/>. Moi truong khong xac dinh duoc coi la khong phai Development.
/// </summary>
public sealed class KetNoiCsdlOptionsValidator(IConfiguration cauHinh, IServiceProvider dichVu) : IValidateOptions<KetNoiCsdlOptions>
{
    /// <summary>Tra thong bao loi neu chuoi ket noi khong dat yeu cau TLS; <c>null</c> neu dat.</summary>
    public static string? KiemTraTls(string chuoiKetNoi, bool laDevelopment, bool choPhepHaYeuCauTls)
    {
        ArgumentNullException.ThrowIfNull(chuoiKetNoi);

        if (laDevelopment || choPhepHaYeuCauTls)
        {
            return null;
        }

        var xayDung = new NpgsqlConnectionStringBuilder(chuoiKetNoi);
        // Npgsql 10 bo qua tu khoa nay (thuoc tinh da obsolete) nhung chuoi co no van bi cam (BM-MM-03, NTLV-CAM-10): kiem theo khoa chuoi, moi cach viet.
        // NpgsqlConnectionStringBuilder.ContainsKey tra true cho moi tu khoa hop le (ke ca khi chua dat): dung bo phan tich tong quat, chuan hoa khoa (bo khoang trang, gach duoi, khong phan biet hoa thuong).
        var cacKhoaDaDat = new DbConnectionStringBuilder { ConnectionString = chuoiKetNoi };
        if (cacKhoaDaDat.Keys.Cast<string>().Any(khoa => string.Equals(ChuanHoaKhoa(khoa), "trustservercertificate", StringComparison.Ordinal)))
        {
            return $"ConnectionStrings:{FoundationInfrastructureExtensions.TenChuoiKetNoiCsdl} khong duoc dat Trust Server Certificate ngoai Development (BM-MM-03).";
        }

        return xayDung.SslMode == SslMode.VerifyFull
            ? null
            : $"ConnectionStrings:{FoundationInfrastructureExtensions.TenChuoiKetNoiCsdl} phai co SSL Mode=VerifyFull ngoai Development (BM-MM-03); "
                + $"ngoai le mang Docker noi bo phai bat tuong minh {KetNoiCsdlOptions.TenSection}:{nameof(KetNoiCsdlOptions.ChoPhepHaYeuCauTls)} va ghi vao ma tran cap do 3 (DV-05).";
    }

    private static string ChuanHoaKhoa(string khoa) => khoa.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant();

    public ValidateOptionsResult Validate(string? name, KetNoiCsdlOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var chuoi = cauHinh.GetConnectionString(FoundationInfrastructureExtensions.TenChuoiKetNoiCsdl);
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            // Thieu chuoi ket noi khong chan host khoi dong: /health/live van 200, /health/ready tra 503 (KTB-BFF-03, PostgresHealthCheck); data source tu bao loi khi duoc dung.
            return ValidateOptionsResult.Success;
        }

        var laDevelopment = dichVu.GetService(typeof(IHostEnvironment)) is IHostEnvironment moiTruong && moiTruong.IsDevelopment();
        var loi = KiemTraTls(chuoi, laDevelopment, options.ChoPhepHaYeuCauTls);
        return loi is null ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(loi);
    }
}
