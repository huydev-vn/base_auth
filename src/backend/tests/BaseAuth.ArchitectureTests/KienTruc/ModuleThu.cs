using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// Module thu chi ton tai trong project test (khong phan phoi): ma nguon mau duoc bien dich bang Roslyn thanh assembly that, nap vao tien trinh test
/// roi ap luat len do. Moi luat dung no de dung ca "vi pham phai bi bat" ma khong can module that (khung chua co module).
/// </summary>
internal static class ModuleThu
{
    private const string UsingToanCuc = "global using System; global using System.Collections.Generic; global using System.IO; global using System.Linq; global using System.Threading; global using System.Threading.Tasks;";

    private static readonly string ThuMucDll = Path.Combine(Path.GetTempPath(), "BaseAuth.ArchitectureTests.ModuleThu");

    // Moi assembly tham chieu (Microsoft.NETCore.App, Microsoft.AspNetCore.App) cong assembly Foundation va thu vien test dang nap; chi lay assembly managed.
    private static readonly Lazy<IReadOnlyList<MetadataReference>> ThamChieu = new(() =>
        [.. new[] { typeof(object).Assembly.Location, typeof(Microsoft.AspNetCore.Builder.WebApplication).Assembly.Location }
            .Select(Path.GetDirectoryName)
            .SelectMany(thuMuc => Directory.EnumerateFiles(thuMuc!, "*.dll"))
            .Concat(AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location) && !a.Location.StartsWith(ThuMucDll, StringComparison.OrdinalIgnoreCase)).Select(a => a.Location))
            .Concat(Assemblies.Foundation.Concat(Assemblies.ThamChieuModuleThu).Select(a => a.Location))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(LaAssemblyManaged)
            .Select(duongDan => (MetadataReference)MetadataReference.CreateFromFile(duongDan))]);

    private static readonly Lock KhoaBienDich = new();

    // Module thu khac chi la tham chieu khi test chi dinh ro (dung kieu cua module thu khac, vd. entity ngoai module); mac dinh khong, vi cac module thu trung ten kieu.
    private static List<MetadataReference> ThamChieuHienTai(IEnumerable<Assembly> them) =>
    [
        .. ThamChieu.Value,
        .. them.Select(a => (MetadataReference)MetadataReference.CreateFromFile(a.Location)),
    ];

    private static bool LaAssemblyManaged(string duongDan)
    {
        try
        {
            _ = System.Reflection.AssemblyName.GetAssemblyName(duongDan);
            return true;
        }
        catch (BadImageFormatException)
        {
            return false;
        }
    }

    /// <summary>Bien dich cac nguon mau thanh mot assembly, ghi ra dia (de ArchUnitNET doc) va nap vao ngu canh mac dinh.</summary>
    public static Assembly BienDich(string tenAssembly, params string[] nguon) => BienDichCoThamChieu(tenAssembly, [], nguon);

    /// <summary>Nhu <see cref="BienDich"/> nhung tham chieu them cac module thu da bien dich (de dung kieu cua chung).</summary>
    public static Assembly BienDichCoThamChieu(string tenAssembly, IReadOnlyCollection<Assembly> thamChieuThem, params string[] nguon)
    {
        lock (KhoaBienDich)
        {
            return AssemblyLoadContext.Default.Assemblies.FirstOrDefault(a => string.Equals(a.GetName().Name, tenAssembly, StringComparison.Ordinal))
                ?? AssemblyLoadContext.Default.LoadFromAssemblyPath(BienDichRaDia(tenAssembly, thamChieuThem, nguon));
        }
    }

    public static string BienDichRaDia(string tenAssembly, IReadOnlyCollection<Assembly> thamChieuThem, params string[] nguon)
    {
        var cay = nguon.Append(UsingToanCuc).Select(n => CSharpSyntaxTree.ParseText(n, new CSharpParseOptions(LanguageVersion.Latest))).ToList();
        var bienDich = CSharpCompilation.Create(
            tenAssembly,
            cay,
            ThamChieuHienTai(thamChieuThem),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        Directory.CreateDirectory(ThuMucDll);
        var duongDan = Path.Combine(ThuMucDll, tenAssembly + ".dll");
        var ketQua = bienDich.Emit(duongDan);
        if (!ketQua.Success)
        {
            var loi = string.Join(Environment.NewLine, ketQua.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString()));
            throw new InvalidOperationException($"Module thu {tenAssembly} khong bien dich duoc:{Environment.NewLine}{loi}");
        }

        return duongDan;
    }
}
