using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>KTB-AT-27, KTB-AT-28 (phan csproj), ADR-0019 QD 8, TV-QT-04: rang buoc project Host, AppHost, ServiceDefaults.</summary>
public sealed class AppHostVaServiceDefaultsTests
{
    private static readonly string ThuMucBackend = ThuMucRepo.Backend;

    private static readonly string[] TenGoiCamTrongServiceDefaults =
        ["Npgsql", "EntityFrameworkCore", "HealthChecks.NpgSql", "HealthChecks.Redis"];

    [Fact]
    public void ServiceDefaults_KhiDocCsproj_KhongProjectReferenceVaKhongGoiPhuThuocCuThe()
    {
        var csproj = XDocument.Load(CsprojCua("BaseAuth.ServiceDefaults"));

        csproj.Descendants("ProjectReference").ShouldBeEmpty();
        var goi = csproj.Descendants("PackageReference").Select(p => p.Attribute("Include")!.Value).ToList();
        goi.ShouldNotBeEmpty();
        goi.Where(ten => TenGoiCamTrongServiceDefaults.Any(cam => ten.Contains(cam, StringComparison.OrdinalIgnoreCase))).ShouldBeEmpty();
    }

    [Fact]
    public void AppHost_KhiQuetToanBoCsproj_KhongProjectNaoThamChieuNgoaiProjectTestCuaAppHost()
    {
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucBackend, "*.csproj"))
        {
            var ten = Path.GetFileNameWithoutExtension(tep);
            var thamChieuAppHost = XDocument.Load(tep).Descendants("ProjectReference")
                .Any(p => p.Attribute("Include")!.Value.Contains("BaseAuth.AppHost", StringComparison.Ordinal));
            if (thamChieuAppHost && !string.Equals(ten, "BaseAuth.AppHost.UnitTests", StringComparison.Ordinal))
            {
                viPham.Add(ten);
            }
        }

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void GoiAspire_KhiQuetToanBoCsproj_ChiAppHostVaTestAppHostThamChieuVaChiGoiHosting()
    {
        var choPhep = new[] { "BaseAuth.AppHost", "BaseAuth.AppHost.UnitTests" };
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucBackend, "*.csproj"))
        {
            var ten = Path.GetFileNameWithoutExtension(tep);
            var goiAspire = XDocument.Load(tep).Descendants("PackageReference")
                .Select(p => p.Attribute("Include")!.Value)
                .Where(g => g.StartsWith("Aspire.", StringComparison.Ordinal))
                .ToList();
            if (goiAspire.Count > 0 && !choPhep.Contains(ten, StringComparer.Ordinal))
            {
                viPham.Add($"{ten}: {string.Join(", ", goiAspire)}");
            }

            viPham.AddRange(goiAspire.Where(g => !g.StartsWith("Aspire.Hosting.", StringComparison.Ordinal)).Select(g => $"{ten}: goi khong thuoc Aspire.Hosting.* ({g})"));
        }

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void GoiAspire_KhiDocDirectoryPackages_MoiGoiAspireCungMotPhienBan()
    {
        var phienBan = XDocument.Load(Path.Combine(ThuMucBackend, "Directory.Packages.props"))
            .Descendants("PackageVersion")
            .Where(p => p.Attribute("Include")!.Value.StartsWith("Aspire.", StringComparison.Ordinal))
            .Select(p => p.Attribute("Version")!.Value)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        phienBan.Count.ShouldBe(1);
    }

    [Fact]
    public void AppHost_KhiDocCsproj_KhongDungAspireAppHostSdkDaLoiThoi()
    {
        var csproj = XDocument.Load(CsprojCua("BaseAuth.AppHost"));

        csproj.Root!.Attribute("Sdk")!.Value.ShouldBe("Microsoft.NET.Sdk");
    }

    [Theory]
    [InlineData("BaseAuth.Api")]
    [InlineData("BaseAuth.Bff")]
    public void Host_KhiDocCsproj_ThamChieuServiceDefaultsVaKhongThamChieuModule(string tenHost)
    {
        var thamChieu = XDocument.Load(CsprojCua(tenHost)).Descendants("ProjectReference")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Include")!.Value.Replace('\\', '/')))
            .ToList();

        thamChieu.Contains("BaseAuth.ServiceDefaults", StringComparer.Ordinal).ShouldBeTrue("Host phai tham chieu ServiceDefaults");
        thamChieu.ShouldNotContain(ten => ten.StartsWith("BaseAuth.AppHost", StringComparison.Ordinal));
        if (string.Equals(tenHost, "BaseAuth.Bff", StringComparison.Ordinal))
        {
            thamChieu.ShouldNotContain(ten => ten.StartsWith("BaseAuth.Modules.", StringComparison.Ordinal)
                || string.Equals(ten, "BaseAuth.BuildingBlocks.Infrastructure", StringComparison.Ordinal));
        }
    }

    private static string CsprojCua(string tenProject) =>
        ThuMucRepo.LietKeTep(ThuMucBackend, $"{tenProject}.csproj").Single();
}
