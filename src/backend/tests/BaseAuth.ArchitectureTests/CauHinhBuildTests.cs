using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

public sealed class CauHinhBuildTests
{
    private static readonly string ThuMucBackend = ThuMucRepo.Backend;

    [Fact]
    public void DirectoryBuildProps_KhiDocCauHinh_DatDayDuCacThuocTinhBatBuoc()
    {
        var thuocTinh = DocThuocTinh(Path.Combine(ThuMucBackend, "Directory.Build.props"));

        thuocTinh["TargetFramework"].ShouldBe("net10.0");
        thuocTinh["Nullable"].ShouldBe("enable");
        thuocTinh["ImplicitUsings"].ShouldBe("enable");
        thuocTinh["TreatWarningsAsErrors"].ShouldBe("true");
        thuocTinh["EnforceCodeStyleInBuild"].ShouldBe("true");
        thuocTinh["AnalysisLevel"].ShouldBe("latest-recommended");
        thuocTinh["NuGetAudit"].ShouldBe("true");
        thuocTinh["NuGetAuditMode"].ShouldBe("all");
        thuocTinh["NuGetAuditLevel"].ShouldBe("low");
        thuocTinh["Deterministic"].ShouldBe("true");
        thuocTinh["RestorePackagesWithLockFile"].ShouldBe("true");
    }

    [Fact]
    public void DirectoryBuildProps_KhiCoNhomDieuKienCi_BatContinuousIntegrationBuildVaRestoreLockedMode()
    {
        var nhom = XDocument.Load(Path.Combine(ThuMucBackend, "Directory.Build.props"))
            .Descendants("PropertyGroup")
            .Single(phanTu => phanTu.Attribute("Condition") is not null);

        var dieuKien = nhom.Attribute("Condition")!.Value;
        dieuKien.ShouldContain("$(CI)");
        dieuKien.ShouldContain("$(GITHUB_ACTIONS)");
        nhom.Element("ContinuousIntegrationBuild")!.Value.ShouldBe("true");
        nhom.Element("RestoreLockedMode")!.Value.ShouldBe("true");
    }

    [Fact]
    public void DirectoryBuildProps_KhiDocCauHinh_KhongThemThuocTinhNgoaiPhamVi()
    {
        var thuocTinh = DocThuocTinh(Path.Combine(ThuMucBackend, "Directory.Build.props"));

        thuocTinh.ShouldNotContainKey("LangVersion");
        thuocTinh.ShouldNotContainKey("RootNamespace");
        thuocTinh.ShouldNotContainKey("NoWarn");
        thuocTinh.ShouldNotContainKey("WarningsNotAsErrors");
    }

    [Fact]
    public void DirectoryBuildProps_KhiDocCauHinh_NapBannedSymbolsLamAdditionalFiles()
    {
        var tep = XDocument.Load(Path.Combine(ThuMucBackend, "Directory.Build.props"))
            .Descendants("AdditionalFiles")
            .Select(phanTu => phanTu.Attribute("Include")!.Value);

        tep.ShouldContain(giaTri => giaTri.EndsWith("BannedSymbols.txt", StringComparison.Ordinal));
    }

    [Fact]
    public void DirectoryPackagesProps_KhiDocCauHinh_BatQuanLyPhienBanTapTrung()
    {
        var thuocTinh = DocThuocTinh(Path.Combine(ThuMucBackend, "Directory.Packages.props"));

        thuocTinh["ManagePackageVersionsCentrally"].ShouldBe("true");
        thuocTinh["CentralPackageTransitivePinningEnabled"].ShouldBe("true");
    }

    [Fact]
    public void DirectoryPackagesProps_KhiQuet_KhongGhiVersionOverrideVaKhongCoGoiCam()
    {
        var tai = XDocument.Load(Path.Combine(ThuMucBackend, "Directory.Packages.props"));

        tai.Descendants().Where(phanTu => phanTu.Attribute("VersionOverride") is not null).ShouldBeEmpty();

        string[] cam =
        [
            "MediatR", "AutoMapper", "MassTransit", "FluentAssertions", "Hangfire", "QuestPDF", "Duende.",
            "Microsoft.EntityFrameworkCore.InMemory", "Microsoft.EntityFrameworkCore.Sqlite", "SonarAnalyzer.CSharp",
        ];
        var goi = tai.Descendants()
            .Where(phanTu => phanTu.Name.LocalName is "PackageVersion" or "GlobalPackageReference")
            .Select(phanTu => phanTu.Attribute("Include")!.Value)
            .ToList();

        goi.Where(ten => cam.Any(c => ten.StartsWith(c, StringComparison.OrdinalIgnoreCase))).ShouldBeEmpty();
        goi.Contains("Meziantou.Analyzer", StringComparer.Ordinal).ShouldBeTrue();
        goi.Contains("Roslynator.Analyzers", StringComparer.Ordinal).ShouldBeTrue();
        goi.Contains("Microsoft.CodeAnalysis.BannedApiAnalyzers", StringComparer.Ordinal).ShouldBeTrue();
    }

    [Fact]
    public void Csproj_KhiQuetToanBoProject_KhongGhiVersionHoacVersionOverride()
    {
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucBackend, "*.csproj"))
        {
            var goi = XDocument.Load(tep).Descendants("PackageReference");
            foreach (var phanTu in goi)
            {
                if (phanTu.Attribute("Version") is not null || phanTu.Attribute("VersionOverride") is not null)
                {
                    viPham.Add($"{Path.GetRelativePath(ThuMucBackend, tep)}: {phanTu.Attribute("Include")?.Value}");
                }
            }
        }

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void EditorConfig_KhiDocMucDoRule_DatErrorChoCacRuleBatBuoc()
    {
        var noiDung = File.ReadAllText(Path.Combine(ThuMucBackend, ".editorconfig"));
        string[] ruleBatBuoc =
        [
            "IDE0130", "IDE0161", "IDE1006", "CA1715", "MA0048", "RCS1161", "CA1707",
            "CA1031", "RCS1075", "CA2012", "CS4014", "RS0030",
        ];

        foreach (var rule in ruleBatBuoc)
        {
            noiDung.ShouldContain($"dotnet_diagnostic.{rule}.severity = error");
        }

        noiDung.ShouldContain("csharp_style_namespace_declarations = file_scoped:error");
    }

    [Fact]
    public void EditorConfig_KhiDocQuyTacDatTen_MoiDotnetNamingRuleDeuMucError()
    {
        var dong = File.ReadAllLines(Path.Combine(ThuMucBackend, ".editorconfig"))
            .Where(d => d.StartsWith("dotnet_naming_rule.", StringComparison.Ordinal) && d.Contains(".severity", StringComparison.Ordinal))
            .ToList();

        dong.ShouldNotBeEmpty();
        dong.ShouldAllBe(d => d.EndsWith("= error", StringComparison.Ordinal));
    }

    [Fact]
    public void BannedSymbols_KhiDoiChieuKtbAt30Den32_ChuaDayDuCacKyHieuBatBuoc()
    {
        var dong = File.ReadAllLines(Path.Combine(ThuMucBackend, "BannedSymbols.txt"));
        string[] batBuoc =
        [
            "T:System.NotImplementedException;",
            "P:System.DateTime.Now;", "P:System.DateTime.UtcNow;", "P:System.DateTime.Today;",
            "P:System.DateTimeOffset.Now;", "P:System.DateTimeOffset.UtcNow;",
            "M:System.Guid.NewGuid();", "M:System.Guid.CreateVersion7();",
            "T:System.Transactions.TransactionScope;",
            "M:System.Console.Write(System.Object);", "M:System.Console.WriteLine(System.Object);",
            "M:System.Console.WriteLine(System.String,System.Object[]);",
            "M:System.Diagnostics.Debug.WriteLine(System.String);", "M:System.Diagnostics.Debug.Write(System.String);",
            "N:Newtonsoft.Json;",
            "M:Microsoft.EntityFrameworkCore.RelationalQueryableExtensions.FromSqlRaw``1(",
            "M:Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw(",
            "M:Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRawAsync(",
            "P:System.Net.Http.HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;",
        ];

        foreach (var ky in batBuoc)
        {
            dong.ShouldContain(d => d.StartsWith(ky, StringComparison.Ordinal), $"Thieu: {ky}");
        }

        dong.ShouldAllBe(d => d.Contains(';', StringComparison.Ordinal));
    }

    [Fact]
    public void Slnx_KhiLietKeProject_ChuaMoiCsprojVaTepEditorConfig()
    {
        var slnx = XDocument.Load(Path.Combine(ThuMucBackend, "BaseAuth.slnx"));
        var duongDan = slnx.Descendants().Select(phanTu => phanTu.Attribute("Path")?.Value).Where(giaTri => giaTri is not null)
            .Select(giaTri => giaTri!.Replace('\\', '/')).ToList();

        foreach (var csproj in ThuMucRepo.LietKeTep(ThuMucBackend, "*.csproj"))
        {
            duongDan.Contains(Path.GetRelativePath(ThuMucBackend, csproj).Replace('\\', '/'), StringComparer.Ordinal).ShouldBeTrue($"Slnx thieu: {csproj}");
        }

        duongDan.Contains(".editorconfig", StringComparer.Ordinal).ShouldBeTrue();
        duongDan.Contains("tests/.editorconfig", StringComparer.Ordinal).ShouldBeTrue();
        duongDan.Contains("BannedSymbols.txt", StringComparer.Ordinal).ShouldBeTrue();
    }

    private static Dictionary<string, string> DocThuocTinh(string duongDan) =>
        XDocument.Load(duongDan)
            .Descendants("PropertyGroup")
            .Where(nhom => nhom.Attribute("Condition") is null)
            .Elements()
            .ToDictionary(phanTu => phanTu.Name.LocalName, phanTu => phanTu.Value, StringComparer.Ordinal);
}
