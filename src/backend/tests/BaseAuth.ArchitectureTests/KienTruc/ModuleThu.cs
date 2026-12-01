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

    private static readonly Lazy<IReadOnlyList<MetadataReference>> ThamChieu = new(() =>
        AppDomain.CurrentDomain.GetAssemblies()
            .Concat(Assemblies.Foundation)
            .Concat(Assemblies.ThamChieuModuleThu)
            .Distinct()
            .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
            .Select(a => (MetadataReference)MetadataReference.CreateFromFile(a.Location))
            .ToList());

    private static readonly Lock KhoaBienDich = new();

    private static readonly string ThuMucDll = Path.Combine(Path.GetTempPath(), "BaseAuth.ArchitectureTests.ModuleThu");

    /// <summary>Bien dich cac nguon mau thanh mot assembly, ghi ra dia (de ArchUnitNET doc) va nap vao ngu canh mac dinh.</summary>
    public static Assembly BienDich(string tenAssembly, params string[] nguon)
    {
        lock (KhoaBienDich)
        {
            return AssemblyLoadContext.Default.Assemblies.FirstOrDefault(a => string.Equals(a.GetName().Name, tenAssembly, StringComparison.Ordinal))
                ?? AssemblyLoadContext.Default.LoadFromAssemblyPath(BienDichRaDia(tenAssembly, nguon));
        }
    }

    public static string BienDichRaDia(string tenAssembly, params string[] nguon)
    {
        var cay = nguon.Append(UsingToanCuc).Select(n => CSharpSyntaxTree.ParseText(n, new CSharpParseOptions(LanguageVersion.Latest))).ToList();
        var bienDich = CSharpCompilation.Create(
            tenAssembly,
            cay,
            ThamChieu.Value,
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
