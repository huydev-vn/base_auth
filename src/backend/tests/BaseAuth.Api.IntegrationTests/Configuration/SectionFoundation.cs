using System.Reflection;
using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Infrastructure;

namespace BaseAuth.Api.IntegrationTests.Configuration;

/// <summary>
/// Cac section cau hinh ma Foundation khai bao qua hang <c>TenSection</c> tren kieu <c>*Options</c> (DT-KHAC-06): <c>Foundation:&lt;TenOptions bo Options&gt;</c> hoac khoa cap 1 giu Anh cung ten voi Options bo hau to.
/// </summary>
internal static class SectionFoundation
{
    private const string TienTo = "Foundation:";

    private const string HauTo = "Options";

    private static readonly Assembly[] AssemblyFoundation =
    [
        typeof(ModuleMetadata).Assembly,
        typeof(IModule).Assembly,
        typeof(FoundationInfrastructureExtensions).Assembly,
    ];

    /// <summary>Moi (kieu Options, gia tri <c>TenSection</c>) trong Foundation.</summary>
    public static IReadOnlyList<(Type Kieu, string Section)> LietKe() =>
    [
        .. AssemblyFoundation.SelectMany(a => a.GetTypes())
            .Where(k => k.IsPublic && k.Name.EndsWith(HauTo, StringComparison.Ordinal))
            .Select(k => (Kieu: k, Truong: k.GetField("TenSection", BindingFlags.Public | BindingFlags.Static)))
            .Where(c => c.Truong is { IsLiteral: true } && c.Truong.FieldType == typeof(string))
            .Select(c => (c.Kieu, (string)c.Truong!.GetRawConstantValue()!))
            .OrderBy(c => c.Item2, StringComparer.Ordinal),
    ];

    /// <summary>Tap ten <c>X</c> cua cac section <c>Foundation:X</c> do Foundation khai bao.</summary>
    public static IReadOnlySet<string> TapTenSectionFoundation() =>
        LietKe().Where(c => c.Section.StartsWith(TienTo, StringComparison.Ordinal)).Select(c => c.Section[TienTo.Length..]).ToHashSet(StringComparer.Ordinal);

    /// <summary>Section ma ten khong theo DT-KHAC-06: phai la <c>Foundation:&lt;Kieu bo Options&gt;</c> hoac mot khoa cap 1 giu Anh cung ten Options bo hau to.</summary>
    public static IReadOnlyList<string> LietKeViPham(IReadOnlySet<string> khoaCap1GiuAnh) =>
    [
        .. LietKe().Select(c => (c.Kieu, c.Section, Mong: c.Kieu.Name[..^HauTo.Length]))
            .Where(c => !string.Equals(c.Section, TienTo + c.Mong, StringComparison.Ordinal) && !(khoaCap1GiuAnh.Contains(c.Section) && string.Equals(c.Section, c.Mong, StringComparison.Ordinal)))
            .Select(c => $"DT-KHAC-06: {c.Kieu.FullName}.TenSection = {c.Section}, mong doi {TienTo}{c.Mong} (hoac khoa cap 1 giu Anh trung ten)."),
    ];
}
