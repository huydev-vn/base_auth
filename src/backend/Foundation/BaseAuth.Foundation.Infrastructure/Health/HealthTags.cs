namespace BaseAuth.Foundation.Infrastructure.Health;

/// <summary>
/// The health check ma host Api dang ky kiem tra phu thuoc (KTB-BFF-03). Trung gia tri <c>ServiceDefaultsExtensions.ReadyTag</c> (Foundation.Infrastructure khong tham chieu
/// ServiceDefaults, KTB-BB-02); test o <c>BaseAuth.Api.IntegrationTests</c> kiem hai hang bang nhau.
/// </summary>
public static class HealthTags
{
    /// <summary>The kiem tra "san sang phuc vu" (<c>/health/ready</c>).</summary>
    public const string Ready = "ready";
}
