using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// Luat phu thuoc kieu va loi goi bang ArchUnitNET (KTB-TEST-01, ARCH): KTB-AT-06, 07, 08, 09, 15, 17, 21, 22, 29, 36, 39, 42. Moi ham nhan <see cref="Architecture"/>
/// (Foundation that hoac module thu) va tra vi pham co ma luat; thong bao nen ten kieu vi pham va phu thuoc gay loi (do ArchUnitNET mo ta).
/// </summary>
internal static partial class PhuThuocKieuLuat
{
    private const string MauModule = @"\.Modules\.";

    private const string MauApplication = @"\.Modules\.[A-Za-z0-9]+\.Application(\.|$)";

    private const string MauDomain = @"\.Modules\.[A-Za-z0-9]+\.Domain(\.|$)";

    /// <summary>Nap assembly (kem Foundation de ArchUnitNET giai kieu Entity, Result...) thanh <see cref="Architecture"/>.</summary>
    public static Architecture Nap(IEnumerable<System.Reflection.Assembly> assembly) =>
        new ArchLoader().LoadAssemblies([.. assembly.Concat([typeof(Microsoft.AspNetCore.Http.TypedResults).Assembly, typeof(Microsoft.AspNetCore.Identity.IdentityUser).Assembly]).Distinct()]).Build();

    /// <summary>KTB-AT-06: kieu cua module M khong phu thuoc Domain/Application/Infrastructure cua module N khac.</summary>
    public static List<string> KiemTraAt06(Architecture kienTruc, IEnumerable<string> cacModule) =>
        [.. cacModule.SelectMany(m => Chay(
            "KTB-AT-06",
            Types().That().ResideInNamespaceMatching($@"\.Modules\.{m}\.").Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching($@"\.Modules\.(?!{m}\.)[A-Za-z0-9]+\.(Domain|Application|Infrastructure)(\.|$)"),
            kienTruc))];

    /// <summary>KTB-AT-07 (phan ARCH): kieu Foundation khong phu thuoc namespace <c>*.Modules.*</c>.</summary>
    public static List<string> KiemTraAt07(Architecture kienTruc) =>
        Chay("KTB-AT-07", Types().That().ResideInNamespaceMatching(@"^BaseAuth\.Foundation(\.|$)").Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(MauModule), kienTruc);

    /// <summary>KTB-AT-08 (phan ARCH): <c>*.Domain</c> (tru DinhDanh) khong phu thuoc <c>Microsoft.*</c>, Mediator, FluentValidation, Npgsql, OpenIddict, Quartz, Mapperly, <c>TimeProvider</c>.</summary>
    public static List<string> KiemTraAt08(Architecture kienTruc)
    {
        var domain = Types().That().ResideInNamespaceMatching(@"(^BaseAuth\.Foundation\.Domain(\.|$))|" + MauDomain).And().DoNotResideInNamespaceMatching(@"\.Modules\.DinhDanh\.");
        return Chay("KTB-AT-08", domain.Should().NotDependOnAnyTypesThat().HaveFullNameMatching(@"^((Microsoft|Mediator|FluentValidation|Npgsql|OpenIddict|Quartz|Riok\.Mapperly)\.|System\.TimeProvider$)"), kienTruc);
    }

    /// <summary>KTB-AT-09: trong <c>*.Application</c>, chi kieu ten ket thuc Endpoint/Request (va kieu sinh tu dong long trong chung) duoc phu thuoc <c>Microsoft.AspNetCore</c>, <c>Asp.Versioning</c>.</summary>
    public static List<string> KiemTraAt09(Architecture kienTruc)
    {
        var khac = Types().That().ResideInNamespaceMatching(MauApplication)
            .And().DoNotHaveNameEndingWith("Endpoint").And().DoNotHaveNameEndingWith("Request")
            .And().DoNotHaveFullNameMatching(@"(Endpoint|Request)\+.*");
        return Chay("KTB-AT-09", khac.Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"^(Microsoft\.AspNetCore|Asp\.Versioning)(\.|$)"), kienTruc);
    }

    /// <summary>KTB-AT-15: <c>...Application.Features.&lt;S1&gt;</c> khong phu thuoc <c>...Features.&lt;S2&gt;</c> trong cung module.</summary>
    public static List<string> KiemTraAt15(Architecture kienTruc)
    {
        var slice = kienTruc.Types
            .Select(t => System.Text.RegularExpressions.Regex.Match(t.Namespace.FullName, @"^(?<goc>.*\.Modules\.[A-Za-z0-9]+\.Application\.Features)\.(?<slice>[A-Za-z0-9]+)(\.|$)", System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(2)))
            .Where(m => m.Success)
            .Select(m => (Goc: m.Groups["goc"].Value, Slice: m.Groups["slice"].Value))
            .Distinct()
            .ToList();
        return [.. slice.SelectMany(s => Chay(
            "KTB-AT-15",
            Types().That().ResideInNamespaceMatching($@"^{System.Text.RegularExpressions.Regex.Escape(s.Goc)}\.{s.Slice}(\.|$)").Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching($@"^{System.Text.RegularExpressions.Regex.Escape(s.Goc)}\.(?!{s.Slice}(\.|$))[A-Za-z0-9]+(\.|$)"),
            kienTruc))];
    }

    /// <summary>KTB-AT-17: handler khong phu thuoc <c>IMediator</c>, <c>ISender</c>, <c>IPublisher</c>.</summary>
    public static List<string> KiemTraAt17(Architecture kienTruc) =>
        Chay("KTB-AT-17", Types().That().HaveNameEndingWith("Handler").Should().NotDependOnAnyTypesThat().HaveFullNameMatching(@"^Mediator\.(IMediator|ISender|IPublisher)$"), kienTruc);

    /// <summary>KTB-AT-21: handler domain event khong phu thuoc HttpClient, <c>System.Net</c>, kieu <c>*.Infrastructure</c>.</summary>
    public static List<string> KiemTraAt21(Architecture kienTruc) =>
        Chay(
            "KTB-AT-21",
            Types().That().ResideInNamespaceMatching(MauApplication).And().DependOnAny(Types().That().HaveFullNameMatching(@"^BaseAuth\.Foundation\.Application\.Messaging\.IDomainEventConsumer`1$")).Should().NotDependOnAnyTypesThat().ResideInNamespaceMatching(@"(^System\.Net(\.|$))|(\.Infrastructure(\.|$))"),
            kienTruc);

    /// <summary>KTB-AT-29: <c>*.Domain</c>, <c>*.Application</c> khong phu thuoc <c>ClaimsPrincipal</c>, <c>HttpContext</c>, <c>IHttpContextAccessor</c> (DT-TRON-07).</summary>
    public static List<string> KiemTraAt29(Architecture kienTruc) =>
        Chay(
            "KTB-AT-29",
            Types().That().ResideInNamespaceMatching(@"(^BaseAuth\.Foundation\.(Domain|Application)(\.|$))|\.Modules\.[A-Za-z0-9]+\.(Domain|Application)(\.|$)").Should()
                .NotDependOnAnyTypesThat().HaveFullNameMatching(@"^(System\.Security\.Claims\.ClaimsPrincipal|Microsoft\.AspNetCore\.Http\.(HttpContext|IHttpContextAccessor))$"),
            kienTruc);

    /// <summary>KTB-AT-36: kieu ten ket thuc Endpoint/Handler khong goi <c>TypedResults.Problem</c>, <c>Results.Problem</c>, <c>StatusCode</c>, <c>ValidationProblem</c>.</summary>
    public static List<string> KiemTraAt36(Architecture kienTruc) =>
        Chay(
            "KTB-AT-36",
            Types().That().HaveNameEndingWith("Endpoint").Or().HaveNameEndingWith("Handler").Should().NotCallAny(
                MethodMembers().That().HaveFullNameMatching(@"Microsoft\.AspNetCore\.Http\.(TypedResults|Results)(\.|::).*(Problem|StatusCode|ValidationProblem).*")),
            kienTruc);

    /// <summary>KTB-AT-39 (phan ARCH): <c>*.Domain</c> khong phu thuoc <c>StatusCodes</c>, <c>HttpStatusCode</c>.</summary>
    public static List<string> KiemTraAt39(Architecture kienTruc) =>
        Chay(
            "KTB-AT-39",
            Types().That().ResideInNamespaceMatching(@"(^BaseAuth\.Foundation\.Domain(\.|$))|" + MauDomain).Should().NotDependOnAnyTypesThat().HaveFullNameMatching(@"^(Microsoft\.AspNetCore\.Http\.StatusCodes|System\.Net\.HttpStatusCode)$"),
            kienTruc);

    /// <summary>KTB-AT-42: kieu trong <c>Foundation.{Infrastructure,Application,Api}</c> khong phu thuoc <c>Entity&lt;&gt;</c>, <c>AggregateRoot&lt;&gt;</c>.</summary>
    public static List<string> KiemTraAt42(Architecture kienTruc) =>
        Chay(
            "KTB-AT-42",
            Types().That().ResideInNamespaceMatching(@"^BaseAuth\.Foundation\.(Infrastructure|Application|Api)(\.|$)").Should().NotDependOnAnyTypesThat().HaveFullNameMatching(@"^BaseAuth\.Foundation\.Domain\.Entities\.(Entity|AggregateRoot)`1$"),
            kienTruc);

    // Tap kieu chu the rong (vd. chua co module nao) khong la vi pham; ca vi pham co that duoc kiem o PhuThuocKieuTests.
    private static List<string> Chay(string ma, ArchUnitNET.Fluent.Syntax.Elements.Types.TypesShouldConjunction luat, Architecture kienTruc) =>
        [.. luat.Evaluate(kienTruc).Where(k => !k.Passed && !k.Description.Contains("requires positive evaluation", StringComparison.Ordinal)).Select(k => $"{ma}: {k.Description}")];
}
