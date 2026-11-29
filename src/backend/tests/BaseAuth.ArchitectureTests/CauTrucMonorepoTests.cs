using System.Diagnostics;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>KTB-CAU-01 (KC): duyet <c>git ls-files</c>.</summary>
public sealed class CauTrucMonorepoTests
{
    private static readonly string[] CapMotThuMuc = [".github", ".husky", "deploy", "docs", "src"];
    private static readonly string[] CapSrc = ["backend", "frontend"];
    private static readonly string[] CapBackend = ["BuildingBlocks", "Modules", "Hosts", "tests"];
    private static readonly string[] CapDocs = ["adr", "ke-hoach", "rules", "tuan-thu"];
    private static readonly string[] CapDeploy = ["postgres", "sao-luu"];

    [Fact]
    public void CauTruc_KhiDuyetGitLsFiles_TonTaiMoiDuongDanBatBuoc()
    {
        var tep = LietKeTepGit();
        string[] thuMucBatBuoc =
        [
            ".github/workflows", "deploy", "src/frontend",
            "src/backend/BuildingBlocks", "src/backend/Modules", "src/backend/Hosts", "src/backend/tests",
        ];
        string[] tepBatBuoc =
        [
            "docs/adr/README.md", "docs/tuan-thu/ma-tran-cap-do-3.md", "src/backend/BaseAuth.slnx",
            "src/backend/Directory.Build.props", "src/backend/Directory.Packages.props", "src/backend/BannedSymbols.txt",
            "src/backend/.editorconfig", "src/backend/tests/.editorconfig", "global.json", "nuget.config",
            "README.md", ".editorconfig", ".gitattributes", ".gitignore",
        ];

        foreach (var thuMuc in thuMucBatBuoc)
        {
            tep.ShouldContain(t => t.StartsWith(thuMuc + "/", StringComparison.Ordinal), $"Thieu thu muc duoc git theo doi: {thuMuc}");
        }

        foreach (var duongDan in tepBatBuoc)
        {
            tep.Contains(duongDan, StringComparer.Ordinal).ShouldBeTrue($"Thieu tep: {duongDan}");
        }
    }

    [Fact]
    public void CauTruc_KhiDuyetGitLsFiles_CapMotKhopQuyTacDong()
    {
        var tep = LietKeTepGit();

        CapThuMuc(tep, "").Except(CapMotThuMuc, StringComparer.Ordinal).ShouldBeEmpty();
        CapThuMuc(tep, "src/").Except(CapSrc, StringComparer.Ordinal).ShouldBeEmpty();
        CapThuMuc(tep, "src/backend/").Except(CapBackend, StringComparer.Ordinal).ShouldBeEmpty();
        CapThuMuc(tep, "docs/").Except(CapDocs, StringComparer.Ordinal).ShouldBeEmpty();
        CapThuMuc(tep, "deploy/").Except(CapDeploy, StringComparer.Ordinal).ShouldBeEmpty();
    }

    [Fact]
    public void CauTruc_KhiDuyetGitLsFiles_KhongConScaffoldApi()
    {
        LietKeTepGit().Where(t => t.StartsWith("api/", StringComparison.Ordinal)).ShouldBeEmpty();
    }

    [Fact]
    public void CauTruc_KhiDuyetCsproj_ProjectNamDungKhuVuc()
    {
        var csproj = LietKeTepGit().Where(t => t.EndsWith(".csproj", StringComparison.Ordinal)).ToList();

        csproj.ShouldAllBe(t => t.StartsWith("src/backend/BuildingBlocks/", StringComparison.Ordinal)
            || t.StartsWith("src/backend/Modules/", StringComparison.Ordinal)
            || t.StartsWith("src/backend/Hosts/", StringComparison.Ordinal)
            || t.StartsWith("src/backend/tests/", StringComparison.Ordinal));

        var test = csproj.Where(t => t.Contains("Tests/", StringComparison.Ordinal) || t.Contains("Tests.csproj", StringComparison.Ordinal));
        test.ShouldAllBe(t => t.StartsWith("src/backend/tests/", StringComparison.Ordinal));
        csproj.Where(t => t.StartsWith("src/backend/tests/", StringComparison.Ordinal))
            .ShouldAllBe(t => t.Contains("Tests", StringComparison.Ordinal));
    }

    private static IEnumerable<string> CapThuMuc(List<string> tep, string tienTo) =>
        tep.Where(t => t.StartsWith(tienTo, StringComparison.Ordinal))
            .Select(t => t[tienTo.Length..])
            .Where(t => t.Contains('/', StringComparison.Ordinal))
            .Select(t => t[..t.IndexOf('/', StringComparison.Ordinal)])
            .Distinct(StringComparer.Ordinal);

    private static List<string> LietKeTepGit()
    {
        var thongTin = new ProcessStartInfo("git", "ls-files")
        {
            WorkingDirectory = ThuMucRepo.Goc,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };
        using var tienTrinh = Process.Start(thongTin) ?? throw new InvalidOperationException("Khong chay duoc git.");
        var dau = tienTrinh.StandardOutput.ReadToEnd();
        tienTrinh.WaitForExit();
        tienTrinh.ExitCode.ShouldBe(0);

        var tep = dau.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        tep.ShouldNotBeEmpty();
        return tep;
    }
}
