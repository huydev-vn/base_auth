using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using BaseAuth.ArchitectureTests;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Du lieu cua module that trong ma ma luat HTTP can (KTB-AT-26, DT-QH-04): ten slice (<c>&lt;S&gt;Endpoint</c> trong <c>BaseAuth.Modules.*.Application</c>) va moi permission code (hang <c>*QuyenHan</c>).
/// Chua co module that thi hai tap rong; project module xuat hien trong <c>.slnx</c> ma assembly chua nap duoc thi test bao do (khong de luat "xanh" tren tap rong).
/// </summary>
internal static partial class SliceTrongMa
{
    [GeneratedRegex(@"^BaseAuth\.Modules\.[A-Za-z0-9]+\.Application$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenAssemblyApplication();

    [GeneratedRegex(@"^BaseAuth\.(Modules\.[A-Za-z0-9]+\.Contracts|Foundation\.[A-Za-z0-9]+)$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenAssemblyCoQuyenHan();

    /// <summary>Ten slice cua moi <c>&lt;S&gt;Endpoint</c> trong assembly <c>BaseAuth.Modules.*.Application</c> da nap.</summary>
    public static IReadOnlyList<string> LaySlice() =>
    [
        .. NapAssembly(TenAssemblyApplication()).SelectMany(LayKieu)
            .Where(k => k is { IsClass: true, IsAbstract: false } && k.Name.EndsWith("Endpoint", StringComparison.Ordinal) && k.Name.Length > "Endpoint".Length)
            .Select(k => k.Name[..^"Endpoint".Length]).Order(StringComparer.Ordinal),
    ];

    /// <summary>Moi gia tri hang trong lop tinh <c>*QuyenHan</c> (va lop long) o <c>BaseAuth.Modules.*.Contracts</c> va <c>BaseAuth.Foundation.*</c>.</summary>
    public static IReadOnlySet<string> LayMaQuyenHan()
    {
        var ketQua = new HashSet<string>(StringComparer.Ordinal);
        foreach (var kieu in NapAssembly(TenAssemblyCoQuyenHan()).SelectMany(LayKieu).Where(k => k is { IsAbstract: true, IsSealed: true, IsNested: false } && k.Name.EndsWith("QuyenHan", StringComparison.Ordinal)))
        {
            GomHangSo(kieu, ketQua);
        }

        return ketQua;
    }

    /// <summary>Project <c>BaseAuth.Modules.*.Application</c>/<c>Contracts</c> co trong <c>.slnx</c> ma assembly khong nap duoc.</summary>
    public static IReadOnlyList<string> LayModuleChuaNap() =>
    [
        .. XDocument.Load(Path.Combine(ThuMucRepo.Backend, "BaseAuth.slnx")).Descendants("Project")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Path")!.Value))
            .Where(ten => TenAssemblyApplication().IsMatch(ten) || (ten.StartsWith("BaseAuth.Modules.", StringComparison.Ordinal) && ten.EndsWith(".Contracts", StringComparison.Ordinal)))
            .Where(ten => !DaNap(ten)),
    ];

    /// <summary>
    /// Ten project module (<c>Application</c>, <c>Contracts</c>) va <c>Foundation.*</c> trong <c>.slnx</c>; dung de nap tuong minh truoc khi quet (hang <c>const</c> bi inline nen assembly co the khong bao gio duoc CLR nap).
    /// </summary>
    private static IEnumerable<string> TenProjectCanQuet() =>
        XDocument.Load(Path.Combine(ThuMucRepo.Backend, "BaseAuth.slnx")).Descendants("Project")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Path")!.Value))
            .Where(ten => TenAssemblyApplication().IsMatch(ten) || TenAssemblyCoQuyenHan().IsMatch(ten));

    /// <summary>Nap tuong minh moi assembly can quet, khong phu thuoc thu tu chay test hay viec CLR da nap hay chua; assembly khong nap duoc de <see cref="LayModuleChuaNap"/> bao.</summary>
    private static readonly Lazy<bool> DaNapTuSlnx = new(() =>
    {
        foreach (var ten in TenProjectCanQuet())
        {
            _ = DaNap(ten);
        }

        return true;
    });

    private static bool DaNap(string ten)
    {
        try
        {
            _ = Assembly.Load(new AssemblyName(ten));
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
    }

    private static IEnumerable<Assembly> NapAssembly(Regex mau) =>
        DaNapTuSlnx.Value ? AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name is { } ten && mau.IsMatch(ten)) : [];

    private static IEnumerable<Type> LayKieu(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException loi)
        {
            return loi.Types.OfType<Type>();
        }
    }

    /// <summary>Moi gia tri hang chuoi trong lop <paramref name="kieu"/> va cac lop long (DT-QH-02).</summary>
    public static IReadOnlySet<string> GomMaQuyenHan(Type kieu)
    {
        ArgumentNullException.ThrowIfNull(kieu);

        var ketQua = new HashSet<string>(StringComparer.Ordinal);
        GomHangSo(kieu, ketQua);
        return ketQua;
    }

    private static void GomHangSo(Type kieu, HashSet<string> ketQua)
    {
        foreach (var truong in kieu.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string)))
        {
            _ = ketQua.Add((string)truong.GetRawConstantValue()!);
        }

        foreach (var lop in kieu.GetNestedTypes(BindingFlags.Public))
        {
            GomHangSo(lop, ketQua);
        }
    }
}
