using System.Reflection;
using System.Xml.Linq;
using BaseAuth.BuildingBlocks.Contracts;
using BaseAuth.BuildingBlocks.Domain;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

/// <summary>Nghiem thu KTB-BB-01/02: BB.Domain, BB.Contracts khong co PackageReference, khong tham chieu BB nao khac.</summary>
public sealed class CauTrucProjectTests
{
    [Theory]
    [InlineData("BaseAuth.BuildingBlocks.Domain")]
    [InlineData("BaseAuth.BuildingBlocks.Contracts")]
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
    }

    [Fact]
    public void Contracts_KhongThamChieuDomain()
    {
        typeof(PagedResult<>).Assembly.GetReferencedAssemblies()
            .ShouldNotContain(a => a.Name == typeof(Entity<>).Assembly.GetName().Name);
    }

    private static string TimCsproj(string tenProject)
    {
        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMuc is not null && !File.Exists(Path.Combine(thuMuc.FullName, "BaseAuth.slnx")))
        {
            thuMuc = thuMuc.Parent;
        }

        thuMuc.ShouldNotBeNull("Khong tim thay BaseAuth.slnx tu thu muc chay test.");
        var duongDan = Path.Combine(thuMuc.FullName, "BuildingBlocks", tenProject, tenProject + ".csproj");
        File.Exists(duongDan).ShouldBeTrue(duongDan);
        return duongDan;
    }
}
