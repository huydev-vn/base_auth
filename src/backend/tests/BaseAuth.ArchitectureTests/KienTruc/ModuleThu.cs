using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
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

    private static readonly string ThuMucGoc = Path.Combine(Path.GetTempPath(), "BaseAuth.ArchitectureTests.ModuleThu");

    // Moi tien trinh test ghi vao thu muc rieng (theo ma tien trinh) de chay song song khong ghi de nhau; thu muc cua tien trinh da ket thuc duoc don o lan chay sau.
    private static readonly string ThuMucDll = Path.Combine(ThuMucGoc, Environment.ProcessId.ToString(CultureInfo.InvariantCulture));

    // Dau van nguon (SHA-256 cua ten, tham chieu them va nguon) theo ten assembly: cung ten khac nguon la loi, khong am tham dung assembly cu.
    private static readonly Dictionary<string, string> DauVetNguon = new(StringComparer.Ordinal);

    // Moi assembly tham chieu (Microsoft.NETCore.App, Microsoft.AspNetCore.App) cong assembly Foundation va thu vien test dang nap; chi lay assembly managed.
    private static readonly Lazy<IReadOnlyList<MetadataReference>> ThamChieu = new(() =>
        [.. new[] { typeof(object).Assembly.Location, typeof(Microsoft.AspNetCore.Builder.WebApplication).Assembly.Location }
            .Select(Path.GetDirectoryName)
            .SelectMany(thuMuc => Directory.EnumerateFiles(thuMuc!, "*.dll"))
            .Concat(AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location) && !a.Location.StartsWith(ThuMucGoc, StringComparison.OrdinalIgnoreCase)).Select(a => a.Location))
            .Concat(Assemblies.Foundation.Concat(Assemblies.ThamChieuModuleThu).Select(a => a.Location))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(LaAssemblyManaged)
            .Select(duongDan => (MetadataReference)MetadataReference.CreateFromFile(duongDan))]);

    private static readonly Lock KhoaBienDich = new();

    static ModuleThu() => DonThuMucCuaTienTrinhDaKetThuc();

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

    /// <summary>Bien dich cac nguon mau thanh mot assembly, ghi ra dia (de ArchUnitNET doc) va nap vao ngu canh mac dinh. Cung ten khac nguon thi that bai.</summary>
    public static Assembly BienDich(string tenAssembly, params string[] nguon) => BienDichCoThamChieu(tenAssembly, [], nguon);

    /// <summary>Nhu <see cref="BienDich"/> nhung tham chieu them cac module thu da bien dich (de dung kieu cua chung).</summary>
    public static Assembly BienDichCoThamChieu(string tenAssembly, IReadOnlyCollection<Assembly> thamChieuThem, params string[] nguon)
    {
        var dauVet = TinhDauVet(tenAssembly, thamChieuThem, nguon);
        lock (KhoaBienDich)
        {
            var daNap = AssemblyLoadContext.Default.Assemblies.FirstOrDefault(a => string.Equals(a.GetName().Name, tenAssembly, StringComparison.Ordinal));
            if (daNap is null)
            {
                var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(BienDichRaDia(tenAssembly, thamChieuThem, nguon));
                DauVetNguon[tenAssembly] = dauVet;
                return assembly;
            }

            if (!DauVetNguon.TryGetValue(tenAssembly, out var dauVetDaNap) || !string.Equals(dauVetDaNap, dauVet, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Assembly '{tenAssembly}' da duoc nap tu nguon khac (hoac khong phai module thu); dung ten assembly khac cho nguon moi.");
            }

            return daNap;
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

    private static string TinhDauVet(string tenAssembly, IReadOnlyCollection<Assembly> thamChieuThem, string[] nguon)
    {
        var noiDung = string.Join('\u0001', [tenAssembly, .. thamChieuThem.Select(a => a.GetName().FullName).Order(StringComparer.Ordinal), .. nguon]);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(noiDung)));
    }

    private static void DonThuMucCuaTienTrinhDaKetThuc()
    {
        if (!Directory.Exists(ThuMucGoc))
        {
            return;
        }

        var dangChay = Process.GetProcesses().Select(p => p.Id.ToString(CultureInfo.InvariantCulture)).ToHashSet(StringComparer.Ordinal);
        foreach (var thuMuc in Directory.EnumerateDirectories(ThuMucGoc).Where(t => !dangChay.Contains(Path.GetFileName(t))))
        {
            Directory.Delete(thuMuc, recursive: true);
        }
    }
}
