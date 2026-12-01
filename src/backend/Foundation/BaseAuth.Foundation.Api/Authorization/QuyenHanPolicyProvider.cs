using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Authorization;

/// <summary>
/// Policy provider theo permission code (KTB-BB-01, DT-QH-01: ten policy = ma quyen han <c>&lt;Module&gt;.&lt;KhaiNiem&gt;.&lt;HanhDong&gt;</c>): policy da dang ky tuong minh duoc uu tien;
/// ten khop DT-QH-01 thi tao policy "da xac thuc + <see cref="QuyenHanRequirement"/>"; ten khac thi <see langword="null"/> (ASP.NET Core bao loi khi endpoint dung policy khong ton tai).
/// </summary>
public sealed partial class QuyenHanPolicyProvider(IOptions<AuthorizationOptions> options) : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(policyName);

        var daDangKy = await base.GetPolicyAsync(policyName).ConfigureAwait(false);
        if (daDangKy is not null || !LaMaQuyenHan(policyName))
        {
            return daDangKy;
        }

        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new QuyenHanRequirement(policyName))
            .Build();
    }

    /// <summary>Ten khop DT-QH-01 (so sanh Ordinal, dung 3 doan Pascal khong dau).</summary>
    public static bool LaMaQuyenHan(string ten) => MauMaQuyenHan().IsMatch(ten);

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauMaQuyenHan();
}
