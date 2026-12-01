using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>Mot project .NET da doc tu <c>.csproj</c> (KTB-TEST-01: System.Xml.Linq doc <c>.slnx</c>/<c>.csproj</c>) hoac dung tay cho ca "vi pham phai bi bat".</summary>
internal sealed partial record DuAnCsproj(string Ten, IReadOnlyList<string> ThamChieuProject, IReadOnlyList<GoiThamChieu> ThamChieuGoi)
{
    public bool LaTest => Ten.EndsWith("Tests", StringComparison.Ordinal);

    /// <summary>Ten module khi la <c>*.Modules.&lt;M&gt;.&lt;Tang&gt;</c>, nguoc lai rong.</summary>
    public string Module => KhopModule().Match(Ten) is { Success: true } m ? m.Groups["m"].Value : string.Empty;

    /// <summary>Tang khi la <c>Foundation.&lt;Tang&gt;</c> hoac <c>Modules.&lt;M&gt;.&lt;Tang&gt;</c>, nguoc lai rong.</summary>
    public string Tang
    {
        get
        {
            var khop = KhopTang().Match(Ten);
            return khop.Success ? khop.Groups["tang"].Value : string.Empty;
        }
    }

    public bool LaFoundation => Ten.StartsWith("BaseAuth.Foundation.", StringComparison.Ordinal) && !LaTest;

    public bool LaModule => Module.Length > 0 && !LaTest;

    public static DuAnCsproj Doc(string duongDan) => TuXml(Path.GetFileNameWithoutExtension(duongDan), XDocument.Load(duongDan));

    public static DuAnCsproj TuXml(string ten, XDocument xml) => new(
        ten,
        xml.Descendants("ProjectReference").Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Include")!.Value.Replace('\\', '/'))).ToList(),
        xml.Descendants("PackageReference").Select(p => new GoiThamChieu(p.Attribute("Include")?.Value ?? p.Attribute("Update")!.Value, p.Attribute("Version")?.Value ?? p.Attribute("VersionOverride")?.Value)).ToList());

    public static DuAnCsproj Mau(string ten, string[]? project = null, string[]? goi = null) =>
        new(ten, project ?? [], (goi ?? []).Select(g => new GoiThamChieu(g, null)).ToList());

    public static IReadOnlyList<DuAnCsproj> DocToanBo() =>
        ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.csproj").Select(Doc).ToList();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.Modules\.(?<m>[A-Z][A-Za-z0-9]*)\.(Domain|Application|Infrastructure|Contracts)$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhopModule();

    [GeneratedRegex(@"^(BaseAuth\.Foundation|[A-Z][A-Za-z0-9]*\.Modules\.[A-Z][A-Za-z0-9]*)\.(?<tang>Domain|Application|Infrastructure|Contracts|Api)$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhopTang();
}
