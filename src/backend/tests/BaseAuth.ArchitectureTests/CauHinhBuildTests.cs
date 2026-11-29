using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

public sealed class CauHinhBuildTests
{
    private static readonly string ThuMucBackend = TimThuMucBackend();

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
    public void DirectoryPackagesProps_KhiDocCauHinh_BatQuanLyPhienBanTapTrung()
    {
        var thuocTinh = DocThuocTinh(Path.Combine(ThuMucBackend, "Directory.Packages.props"));

        thuocTinh["ManagePackageVersionsCentrally"].ShouldBe("true");
        thuocTinh["CentralPackageTransitivePinningEnabled"].ShouldBe("true");
    }

    [Fact]
    public void Csproj_KhiQuetToanBoProject_KhongGhiVersionHoacVersionOverride()
    {
        var viPham = new List<string>();
        foreach (var tep in LietKeTep("*.csproj"))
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
        string[] ruleBatBuoc = ["IDE0130", "IDE0161", "IDE1006", "CA1715", "MA0048", "RCS1161", "CA1707", "CA1031", "RCS1075", "CA2012"];

        foreach (var rule in ruleBatBuoc)
        {
            noiDung.ShouldContain($"dotnet_diagnostic.{rule}.severity = error");
        }
    }

    [Fact]
    public void MaNguon_KhiQuetChuThich_KhongCoTuKhoaViecDangDo()
    {
        string[] tuKhoa = ["TODO", "FIXME", "HACK", "XXX", "TBD", "làm sau", "lam sau", "tạm thời", "tam thoi", "sẽ bổ sung", "se bo sung"];
        var viPham = new List<string>();
        var thuMucTest = $"{Path.DirectorySeparatorChar}tests{Path.DirectorySeparatorChar}";
        foreach (var tep in LietKeTep("*.cs").Where(tep => !tep.Contains(thuMucTest, StringComparison.Ordinal)))
        {
            foreach (var (dong, chiSo) in File.ReadLines(tep).Select((dong, chiSo) => (dong, chiSo)))
            {
                var viTriChuThich = dong.IndexOf("//", StringComparison.Ordinal);
                var viTriKhoi = dong.IndexOf("/*", StringComparison.Ordinal);
                var batDau = viTriChuThich >= 0 ? viTriChuThich : viTriKhoi;
                if (batDau >= 0 && tuKhoa.Any(tu => dong.AsSpan(batDau).Contains(tu, StringComparison.OrdinalIgnoreCase)))
                {
                    viPham.Add($"{Path.GetRelativePath(ThuMucBackend, tep)}:{chiSo + 1}");
                }
            }
        }

        viPham.ShouldBeEmpty();
    }

    private static Dictionary<string, string> DocThuocTinh(string duongDan) =>
        XDocument.Load(duongDan)
            .Descendants("PropertyGroup")
            .Where(nhom => nhom.Attribute("Condition") is null)
            .Elements()
            .ToDictionary(phanTu => phanTu.Name.LocalName, phanTu => phanTu.Value, StringComparer.Ordinal);

    private static IEnumerable<string> LietKeTep(string mau) =>
        Directory.EnumerateFiles(ThuMucBackend, mau, SearchOption.AllDirectories)
            .Where(tep => !tep.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                       && !tep.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal));

    private static string TimThuMucBackend()
    {
        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMuc is not null && !File.Exists(Path.Combine(thuMuc.FullName, "BaseAuth.slnx")))
        {
            thuMuc = thuMuc.Parent;
        }

        return thuMuc?.FullName ?? throw new InvalidOperationException("Khong tim thay thu muc chua BaseAuth.slnx.");
    }
}
