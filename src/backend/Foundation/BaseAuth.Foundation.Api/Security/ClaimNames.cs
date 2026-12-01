using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Api.Security;

/// <summary>Ten claim ma ung dung doc (DT-KHAC-10): claim tuy bien snake_case; claim chuan giu ten chuan.</summary>
public static class ClaimNames
{
    /// <summary>Claim chuan: id chu the (nguoi dung hoac tai khoan dich vu).</summary>
    public const string ChuTheId = "sub";

    /// <summary>Claim chuan OAuth: <c>client_id</c> cua tai khoan dich vu dung client credentials.</summary>
    public const string ClientId = "client_id";

    public const string LoaiChuThe = "loai_chu_the";

    public const string DonViId = "don_vi_id";

    /// <summary>Tien to API key cua tai khoan dich vu (BM-XT-01), khoa phan vung rate limiting (KTB-HOST-02).</summary>
    public const string TienToApiKey = "tien_to_api_key";
}
