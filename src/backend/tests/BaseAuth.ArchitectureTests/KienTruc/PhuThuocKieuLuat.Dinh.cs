using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Extensions;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>KTB-AT-41 (loi goi setter <c>IdentityUser</c>) va KTB-AT-44 (phan ARCH cua kieu trong <c>Infrastructure.Endpoints</c>).</summary>
internal static partial class PhuThuocKieuLuat
{
    /// <summary>KTB-AT-41: loi goi setter thuoc tinh cua <c>IdentityUser&lt;&gt;</c> chi tu <c>TaiKhoan</c> hoac kieu thuoc <c>BaseAuth.Modules.DinhDanh.Infrastructure</c>.</summary>
    public static List<string> KiemTraAt41(Architecture kienTruc) =>
        // Loi goi toi phuong thuc cua <IdentityUser<Guid>> la thuc the hoa generic, khac MethodMember dinh nghia generic, nen doi chieu theo ten day du cua dich goi.
        [.. kienTruc.Types
            .Where(t => t.Namespace.FullName.StartsWith("BaseAuth", StringComparison.Ordinal) && !string.Equals(t.FullName, "BaseAuth.Modules.DinhDanh.Domain.TaiKhoan", StringComparison.Ordinal) && !System.Text.RegularExpressions.Regex.IsMatch(t.Namespace.FullName, @"\.Modules\.DinhDanh\.Infrastructure(\.|$)", System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(2)))
            .SelectMany(t => t.GetMethodMembers().SelectMany(m => m.GetMethodCallDependencies())
                .Where(d => System.Text.RegularExpressions.Regex.IsMatch(d.TargetMember.FullName, @"Microsoft\.AspNetCore\.Identity\.IdentityUser.*::set_", System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(2)))
                .Select(d => $"KTB-AT-41: {t.FullName} goi {d.TargetMember.FullName}"))];

    /// <summary>KTB-AT-44 (ARCH): kieu trong <c>*.Infrastructure.Endpoints</c> khong phu thuoc <c>DbContext</c> va <c>*.Contracts</c> cua module khac.</summary>
    public static List<string> KiemTraAt44(Architecture kienTruc, IEnumerable<string> cacModule) =>
    [
        .. Chay(
            "KTB-AT-44",
            Types().That().ResideInNamespaceMatching(@"\.Modules\.[A-Za-z0-9]+\.Infrastructure\.Endpoints(\.|$)").Should().NotDependOnAnyTypesThat().HaveFullNameMatching(@"(^Microsoft\.EntityFrameworkCore\.DbContext$)|(DbContext$)"),
            kienTruc),
        .. cacModule.SelectMany(m => Chay(
            "KTB-AT-44",
            Types().That().ResideInNamespaceMatching($@"\.Modules\.{m}\.Infrastructure\.Endpoints(\.|$)").Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching($@"\.Modules\.(?!{m}\.)[A-Za-z0-9]+\.Contracts(\.|$)"),
            kienTruc)),
    ];
}
