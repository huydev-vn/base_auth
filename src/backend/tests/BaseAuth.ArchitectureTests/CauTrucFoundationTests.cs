using System.Diagnostics;
using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// KTB-AT-45 (KTB-CAU-01 quy tac dong 1, KTB-CAU-03, DT-NET-03 (b)): cau truc thu muc Foundation theo danh sach cho phep cua tung project, mot cap,
/// namespace khop thu muc, khong thu muc cam (git ls-files gom ca tep chua theo doi, loai tep da xoa khoi dia; doc nguon).
/// </summary>
public sealed partial class CauTrucFoundationTests
{
    private const string GocFoundation = "src/backend/Foundation/";

    private static readonly string[] CacProject = ["Domain", "Contracts", "Application", "Infrastructure", "Api"];

    private const string TepLuat = "docs/rules/kien-truc-backend.md";

    private static readonly string[] ThuMucCam = ["Common", "Helpers", "Services", "Utils", "Adapters"];

    /// <summary>
    /// Danh sach cho phep, chep tu KTB-CAU-03 (<c>docs/rules/kien-truc-backend.md</c>, muc "Cau truc trong Foundation"); test
    /// <see cref="DanhSachTrongTest_KhiSoVoiLuat_KhopKtbCau03"/> doc lai luat de bat lech. Sua luat bang PR tai lieu truoc, roi moi sua danh sach nay.
    /// </summary>
    private static readonly Dictionary<string, string[]> ThuMucChoPhep = new(StringComparer.Ordinal)
    {
        ["Domain"] = ["Entities", "Auditing", "Results", "Security"],
        ["Contracts"] = [],
        ["Application"] = ["Idempotency", "Pipeline", "Querying", "Authorization", "Messaging", "Security", "Concurrency", "Mapping"],
        ["Infrastructure"] = ["Outbox", "Inbox", "Idempotency", "Persistence", "Migrations", "Auditing", "Health", "Messaging", "Export", "Encryption", "Authorization", "Caching"],
        ["Api"] = ["Idempotency", "Concurrency", "Errors", "RateLimiting", "Security", "Versioning", "OpenApi", "Http", "Serialization", "Authorization", "Logging"],
    };

    [Fact]
    public void Foundation_KhiDuyetGitLsFiles_ThuMucVaNamespaceKhopKtbCau03()
    {
        var tep = LietKeTepGit();

        var viPham = KiemTra(tep, DocNoiDungTuDia);

        viPham.ShouldBeEmpty("KTB-AT-45: sua KTB-CAU-03 va DT-NET-03 bang PR tai lieu truoc khi tao thu muc moi. " + string.Join("; ", viPham));
    }

    [Fact]
    public void DanhSachTrongTest_KhiSoVoiLuat_KhopKtbCau03()
    {
        var luat = File.ReadAllLines(Path.Combine(ThuMucRepo.Goc, TepLuat));
        foreach (var tang in CacProject)
        {
            var dong = luat.Single(d => d.StartsWith($"  - `Foundation.{tang}`:", StringComparison.Ordinal));
            var tuLuat = ThuMucTrongBackTick().Matches(dong).Select(m => m.Groups["ten"].Value).ToHashSet(StringComparer.Ordinal);

            tuLuat.SetEquals(ThuMucChoPhep[tang]).ShouldBeTrue($"Foundation.{tang}: luat {string.Join(",", tuLuat.Order(StringComparer.Ordinal))} khac test {string.Join(",", ThuMucChoPhep[tang].Order(StringComparer.Ordinal))} ({TepLuat}, KTB-CAU-03)");
        }
    }

    [Fact]
    public void LocTepConTrenDia_KhiTepDaXoaKhoiDia_BoQua()
    {
        string[] tep = ["a/con.cs", "a/da-xoa.cs"];

        LocTepConTrenDia(tep, t => string.Equals(t, "a/con.cs", StringComparison.Ordinal)).ShouldBe(["a/con.cs"]);
    }

    [Fact]
    public void KiemTra_KhiTepChuaTheoDoiNamTrongThuMucLa_PhatHien()
    {
        // Tep chua git add van nam trong danh sach (git ls-files --others --exclude-standard), nen thu muc la bi bat.
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Domain/Thu/Mau.cs"];

        LocTepConTrenDia(tep, _ => true).Count.ShouldBe(1);
        KiemTra(tep, DocMau).ShouldNotBeEmpty();
    }

    [Fact]
    public void KiemTra_KhiCoThuMucCamVietThuong_PhatHien()
    {
        KiemTra(["src/backend/Foundation/BaseAuth.Foundation.Api/common/Mau.cs"], DocMau).ShouldContain(v => v.Contains("thu muc cam", StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTra_KhiCauTrucDung_KhongViPham()
    {
        string[] tep =
        [
            GocFoundation + "BaseAuth.Foundation.Api/BaseAuth.Foundation.Api.csproj",
            GocFoundation + "BaseAuth.Foundation.Api/FoundationApiExtensions.cs",
            GocFoundation + "BaseAuth.Foundation.Api/Http/HttpHeaderNames.cs",
            GocFoundation + "BaseAuth.Foundation.Contracts/PagedResult.cs",
        ];

        KiemTra(tep, DocMau).ShouldBeEmpty();
    }

    [Fact]
    public void KiemTra_KhiCoThuMucNgoaiDanhSach_PhatHien()
    {
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Api/Thu/Mau.cs"];

        KiemTra(tep, DocMau).ShouldContain(v => v.Contains("Thu", StringComparison.Ordinal) && v.Contains("BaseAuth.Foundation.Api", StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTra_KhiThuMucDungNhungSaiProject_PhatHien()
    {
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Domain/Errors/Mau.cs"];

        KiemTra(tep, DocMau).ShouldNotBeEmpty();
    }

    [Fact]
    public void KiemTra_KhiContractsCoThuMucCon_PhatHien()
    {
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Contracts/Results/Mau.cs"];

        KiemTra(tep, DocMau).ShouldNotBeEmpty();
    }

    [Fact]
    public void KiemTra_KhiCoThuMucCapHai_PhatHien()
    {
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Api/Http/Con/Mau.cs"];

        KiemTra(tep, DocMau).ShouldContain(v => v.Contains("cap hai", StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTra_KhiFoundationCoThuMucLaHoacTepLe_PhatHien()
    {
        string[] tep = [GocFoundation + "README.md", GocFoundation + "BaseAuth.Foundation.Khac/Mau.cs"];

        KiemTra(tep, DocMau).Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void KiemTra_KhiNamespaceKhongKhopThuMuc_PhatHien()
    {
        string[] tep = [GocFoundation + "BaseAuth.Foundation.Api/Http/Mau.cs"];

        KiemTra(tep, _ => "namespace BaseAuth.Foundation.Api;\n").ShouldContain(v => v.Contains("namespace", StringComparison.Ordinal));
        KiemTra(tep, _ => "namespace BaseAuth.Foundation.Api.Errors;\n").ShouldContain(v => v.Contains("namespace", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("src/backend/Foundation/BaseAuth.Foundation.Api/Common/Mau.cs")]
    [InlineData("src/backend/Modules/ThongBao/BaseAuth.Modules.ThongBao.Application/Helpers/Mau.cs")]
    [InlineData("src/backend/Hosts/BaseAuth.Api/Services/Mau.cs")]
    public void KiemTra_KhiCoThuMucCamTrongProjectNguon_PhatHien(string duongDan)
    {
        KiemTra([duongDan], DocMau).ShouldContain(v => v.Contains("thu muc cam", StringComparison.Ordinal));
    }

    private static List<string> KiemTra(IReadOnlyList<string> tep, Func<string, string> docNoiDung)
    {
        var viPham = new List<string>();
        var tepFoundation = tep.Where(t => t.StartsWith(GocFoundation, StringComparison.Ordinal)).ToList();

        KiemTraThuMucCam(tep, viPham);
        KiemTraGocFoundation(tepFoundation, viPham);
        foreach (var tang in CacProject)
        {
            KiemTraMotProject(tepFoundation, tang, docNoiDung, viPham);
        }

        return viPham;
    }

    // (5) Khong project nguon nao co thu muc cam.
    private static void KiemTraThuMucCam(IReadOnlyList<string> tep, List<string> viPham)
    {
        foreach (var t in tep.Where(t => !t.StartsWith("src/backend/tests/", StringComparison.Ordinal) && t.StartsWith("src/backend/", StringComparison.Ordinal)))
        {
            var doan = t.Split('/')[..^1];
            foreach (var cam in doan.Where(d => ThuMucCam.Contains(d, StringComparer.OrdinalIgnoreCase)))
            {
                viPham.Add($"{t}: thu muc cam {cam} (KTB-CAU-03)");
            }
        }
    }

    // (1) Foundation/ chi co dung 5 thu muc project, khong tep le.
    private static void KiemTraGocFoundation(List<string> tepFoundation, List<string> viPham)
    {
        var tenProjectHopLe = CacProject.Select(p => "BaseAuth.Foundation." + p).ToHashSet(StringComparer.Ordinal);
        foreach (var t in tepFoundation)
        {
            var phanConLai = t[GocFoundation.Length..];
            if (!phanConLai.Contains('/', StringComparison.Ordinal))
            {
                viPham.Add($"{t}: tep le o goc Foundation (KTB-CAU-01)");
                continue;
            }

            var tenProject = phanConLai[..phanConLai.IndexOf('/', StringComparison.Ordinal)];
            if (!tenProjectHopLe.Contains(tenProject))
            {
                viPham.Add($"{t}: thu muc {tenProject} khong thuoc 5 project Foundation (KTB-CAU-01)");
            }
        }
    }

    private static void KiemTraMotProject(List<string> tepFoundation, string tang, Func<string, string> docNoiDung, List<string> viPham)
    {
        var tenProject = "BaseAuth.Foundation." + tang;
        var tienTo = GocFoundation + tenProject + "/";
        foreach (var t in tepFoundation.Where(t => t.StartsWith(tienTo, StringComparison.Ordinal)))
        {
            var doan = t[tienTo.Length..].Split('/');
            if (doan.Length == 1)
            {
                KiemTraNamespace(t, tenProject, tenProject, tang, docNoiDung, viPham);
                continue;
            }

            var thuMuc = doan[0];

            // (2) thu muc con thuoc danh sach cua dung tang; Contracts khong co thu muc con.
            if (!ThuMucChoPhep[tang].Contains(thuMuc, StringComparer.Ordinal))
            {
                viPham.Add($"{t}: thu muc {thuMuc} khong thuoc danh sach cua {tenProject} (KTB-CAU-03)");
                continue;
            }

            // (3) khong thu muc cap hai.
            if (doan.Length > 2)
            {
                viPham.Add($"{t}: thu muc cap hai trong {tenProject}/{thuMuc} (KTB-CAU-03)");
                continue;
            }

            // (4) namespace = project + thu muc.
            KiemTraNamespace(t, tenProject, $"{tenProject}.{thuMuc}", tang, docNoiDung, viPham);
        }
    }

    private static void KiemTraNamespace(string tep, string tenProject, string kyVong, string tang, Func<string, string> docNoiDung, List<string> viPham)
    {
        if (!tep.EndsWith(".cs", StringComparison.Ordinal))
        {
            return;
        }

        var khop = KhaiBaoNamespace().Match(docNoiDung(tep));
        if (!khop.Success)
        {
            // Duy nhat tep khai bao mac dinh Mapperly duoc de o namespace toan cuc (Compile Remove trong project, link vao module).
            if (!(string.Equals(tang, "Application", StringComparison.Ordinal) && tep.EndsWith("/Mapping/MapperlyMacDinh.cs", StringComparison.Ordinal)))
            {
                viPham.Add($"{tep}: thieu khai bao namespace (can {kyVong})");
            }

            return;
        }

        if (!string.Equals(khop.Groups["ns"].Value, kyVong, StringComparison.Ordinal))
        {
            viPham.Add($"{tep}: namespace {khop.Groups["ns"].Value} khong khop {kyVong} ({tenProject}, DT-NET-03 (b))");
        }
    }

    private static string DocNoiDungTuDia(string tep) => File.ReadAllText(Path.Combine(ThuMucRepo.Goc, tep));

    private static string DocMau(string tep)
    {
        // Tep mau trong test: dung namespace theo vi tri, de kiem tra rieng quy tac thu muc.
        var phanConLai = tep.StartsWith(GocFoundation, StringComparison.Ordinal) ? tep[GocFoundation.Length..] : tep;
        var doan = phanConLai.Split('/');
        var ns = doan.Length >= 3 ? $"{doan[0]}.{doan[1]}" : doan[0];
        return $"namespace {ns};\n";
    }

    private static List<string> LocTepConTrenDia(IEnumerable<string> tep, Func<string, bool> tonTai) => tep.Where(tonTai).ToList();

    private static List<string> LietKeTepGit()
    {
        // --cached --others --exclude-standard: gom tep da theo doi va tep chua theo doi (tru .gitignore); tep da xoa chua stage van nam trong --cached nen loc theo dia.
        var thongTin = new ProcessStartInfo("git", "ls-files --cached --others --exclude-standard")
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

    [GeneratedRegex(@"`(?<ten>[A-Z]\w+)/`", RegexOptions.None, matchTimeoutMilliseconds: 2000)]
    private static partial Regex ThuMucTrongBackTick();

    [GeneratedRegex(@"^namespace\s+(?<ns>[\w.]+)\s*;", RegexOptions.Multiline, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhaiBaoNamespace();
}
