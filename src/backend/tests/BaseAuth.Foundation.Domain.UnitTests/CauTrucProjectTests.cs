using System.Reflection;
using System.Xml.Linq;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Entities;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

/// <summary>Nghiem thu KTB-BB-01/02: Foundation.Domain, Foundation.Contracts khong co PackageReference, khong tham chieu BB nao khac.</summary>
public sealed class CauTrucProjectTests
{
    [Theory]
    [InlineData("BaseAuth.Foundation.Domain")]
    [InlineData("BaseAuth.Foundation.Contracts")]
    public void Csproj_BuildingBlockLop_KhongCoPackageReferenceVaProjectReference(string tenProject)
    {
        var duongDan = TimCsproj(tenProject);
        var goc = XDocument.Load(duongDan).Root!;

        goc.Descendants("PackageReference").ShouldBeEmpty();
        goc.Descendants("ProjectReference").ShouldBeEmpty();
        goc.Descendants("FrameworkReference").ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(Entity<>))]
    [InlineData(typeof(PagedResult<>))]
    public void Assembly_BuildingBlockLop_ChiThamChieuBclVaKhongThuVien(Type kieu)
    {
        var thamChieu = kieu.Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        thamChieu.ShouldNotContain(t => t.StartsWith("Microsoft.", StringComparison.Ordinal)
            && !string.Equals(t, "Microsoft.CSharp", StringComparison.Ordinal));
        thamChieu.ShouldNotContain(t => t.Contains("AspNetCore", StringComparison.Ordinal)
            || t.StartsWith("Npgsql", StringComparison.Ordinal)
            || t.StartsWith("BaseAuth.Modules", StringComparison.Ordinal));
        thamChieu.ShouldNotContain(t => ThuVienCam.Any(tienTo => t.StartsWith(tienTo, StringComparison.Ordinal)));
        thamChieu.ShouldNotContain(t => t.StartsWith("System.Net", StringComparison.Ordinal), "Khong dung kieu HTTP (KTB-AT-39).");
    }

    [Theory]
    [InlineData(typeof(Entity<>))]
    public void Domain_ChuKyKieu_KhongDungTimeProviderVaKieuHttp(Type kieuTrongAssembly)
    {
        const BindingFlags tatCa = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var cam = new[] { typeof(TimeProvider), typeof(System.Net.HttpStatusCode) };

        var viPham = new List<string>();
        foreach (var kieu in kieuTrongAssembly.Assembly.GetTypes())
        {
            var kieuDuocDung = kieu.GetFields(tatCa).Select(f => f.FieldType)
                .Concat(kieu.GetProperties(tatCa).Select(p => p.PropertyType))
                .Concat(kieu.GetMethods(tatCa).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)))
                .Concat(kieu.GetConstructors(tatCa).SelectMany(c => c.GetParameters().Select(p => p.ParameterType)));
            viPham.AddRange(kieuDuocDung.Where(cam.Contains).Select(k => $"{kieu.FullName} dung {k.FullName}"));
        }

        viPham.ShouldBeEmpty("Domain khong dung TimeProvider (KTB-DOM-03) va kieu HTTP (KTB-AT-39).");
    }

    [Fact]
    public void Contracts_KhongThamChieuDomain()
    {
        typeof(PagedResult<>).Assembly.GetReferencedAssemblies()
            .ShouldNotContain(a => a.Name == typeof(Entity<>).Assembly.GetName().Name);
    }

    private static readonly string[] ThuVienCam =
    [
        "Mediator",
        "FluentValidation",
        "OpenIddict",
        "Quartz",
        "Riok.Mapperly",
    ];

    private static string TimCsproj(string tenProject)
    {
        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMuc is not null && !File.Exists(Path.Combine(thuMuc.FullName, "BaseAuth.slnx")))
        {
            thuMuc = thuMuc.Parent;
        }

        thuMuc.ShouldNotBeNull("Khong tim thay BaseAuth.slnx tu thu muc chay test.");
        var duongDan = Path.Combine(thuMuc.FullName, "Foundation", tenProject, tenProject + ".csproj");
        File.Exists(duongDan).ShouldBeTrue(duongDan);
        return duongDan;
    }
}
