using BaseAuth.ArchitectureTests.KienTruc;
using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>KTB-AT-27 (csproj + do thi goi da giai), KTB-AT-28 (phan csproj), ADR-0019 QD 8, TV-QT-04: rang buoc project Host, AppHost, ServiceDefaults.</summary>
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
                || string.Equals(ten, "BaseAuth.Foundation.Infrastructure", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Bff_KhiDocCsprojVaDoThiGoiDaGiai_DungKtbAt27()
    {
        var thuMucBff = Path.GetDirectoryName(CsprojCua("BaseAuth.Bff"))!;
        var thamChieu = XDocument.Load(CsprojCua("BaseAuth.Bff")).Descendants("ProjectReference")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Include")!.Value.Replace('\\', '/')))
            .ToList();
        var assets = Path.Combine(thuMucBff, "obj", "project.assets.json");
        File.Exists(assets).ShouldBeTrue("Thieu obj/project.assets.json cua Bff: chay dotnet restore truoc khi test (KTB-AT-27 doc do thi goi da giai)");

        BffLuat.KiemTraAt27(thamChieu, File.ReadAllText(assets)).ShouldBeEmpty();
    }

    [Fact]
    public void Bff_KhiThamChieuProjectNgoaiDanhSachHoacDoThiCoGoiCam_ThatBai()
    {
        const string sach = """{"targets":{"net10.0":{"Serilog/4.0.0":{"type":"package"},"BaseAuth.ServiceDefaults/1.0.0":{"type":"project"}}}}""";
        BffLuat.KiemTraAt27(["BaseAuth.ServiceDefaults", "BaseAuth.Foundation.Api"], sach).ShouldBeEmpty();

        BffLuat.KiemTraAt27(["BaseAuth.ServiceDefaults", "BaseAuth.Foundation.Application"], sach).ShouldHaveSingleItem().ShouldContain("Foundation.Application");
        BffLuat.KiemTraAt27(["BaseAuth.Foundation.Api"], sach).ShouldHaveSingleItem().ShouldContain("ServiceDefaults");

        foreach (var goi in new[] { "Microsoft.EntityFrameworkCore.Relational/10.0.0", "Npgsql/10.0.0", "OpenIddict.Core/7.0.0", "Quartz/3.15.0", "Duende.IdentityModel/7.0.0" })
        {
            var json = "{\"targets\":{\"net10.0\":{\"" + goi + "\":{\"type\":\"package\"}}}}";
            BffLuat.KiemTraAt27(["BaseAuth.ServiceDefaults"], json).ShouldHaveSingleItem().ShouldContain(goi);
        }

        BffLuat.KiemTraAt27(["BaseAuth.ServiceDefaults"], """{"targets":{}}""").ShouldHaveSingleItem().ShouldContain("targets");
    }

    private static string CsprojCua(string tenProject) =>
        ThuMucRepo.LietKeTep(ThuMucBackend, $"{tenProject}.csproj").Single();
}
