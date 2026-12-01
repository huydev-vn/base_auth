namespace BaseAuth.Foundation.Api.Security;

/// <summary>Cau hinh header bao mat (BM-HDR-01), section <c>Foundation:SecurityHeaders</c>.</summary>
public sealed class SecurityHeadersOptions
{
    public const string TenSection = "Foundation:SecurityHeaders";

    /// <summary>Bat <c>Strict-Transport-Security</c> (KTB-HOST-02 buoc 3). Chi tat bang cau hinh cua moi truong phat trien cuc bo khong co TLS.</summary>
    public bool BatHsts { get; set; } = true;

    /// <summary><c>Content-Security-Policy</c> cua phan hoi Api; Bff dat gia tri rieng (BM-FE-01).</summary>
    public string ContentSecurityPolicy { get; set; } = "default-src 'none'; frame-ancestors 'none'";

    /// <summary>Tien to duong dan co <c>Cache-Control: no-store</c> (API-05, BM-HDR-01).</summary>
    public IList<string> TienToKhongLuuDem { get; } = ["/api/", "/connect/"];
}
