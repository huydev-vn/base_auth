using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>NTLV muc 10: CAM-01 (tu khoa viec dang do), CAM-03 (chi thi chan canh bao), CAM-07 (khoi rong).</summary>
public sealed partial class KiemSoatMaNguonTests
{
    private sealed record DongSoNgoaiLe(string Ma, string ViTri, bool DaDuyet);

    private static readonly string[] MauMsBuild = ["*.csproj", "*.props", "*.targets"];

    private static readonly string[] CumTuViecDangDo =
    [
        "làm sau", "lam sau", "tạm thời", "tam thoi", "sẽ bổ sung", "se bo sung",
    ];

    [Fact]
    public void MaNguon_KhiQuetChuThich_KhongCoTuKhoaViecDangDo()
    {
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs").Where(tep => !ThuMucRepo.NamTrongTests(tep)))
        {
            viPham.AddRange(TimViPhamTrongNoiDung(File.ReadAllLines(tep), tep, chiTrongChuThich: true));
        }

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void DeployVaGithub_KhiQuetMoiTep_KhongCoTuKhoaViecDangDo()
    {
        var viPham = new List<string>();
        foreach (var thuMuc in new[] { "deploy", ".github" })
        {
            foreach (var tep in ThuMucRepo.LietKeTep(Path.Combine(ThuMucRepo.Goc, thuMuc), "*"))
            {
                viPham.AddRange(TimViPhamTrongNoiDung(File.ReadAllLines(tep), tep, chiTrongChuThich: false));
            }
        }

        viPham.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("// TODO: viet them", true)]
    [InlineData("var x = 1; /* FIXME */", true)]
    [InlineData("// se bo sung sau", true)]
    [InlineData("var thongBao = \"Tạm thời chưa hỗ trợ\";", true)]
    [InlineData("// Mo ta binh thuong", false)]
    [InlineData("var todoList = 1;", false)]
    [InlineData("var tuKhoa = \"TBD\";", false)]
    public void TimViPhamTrongNoiDung_KhiGapDongMau_PhatHienDungTuKhoa(string dong, bool coViPham)
    {
        TimViPhamTrongNoiDung([dong], "mau.cs", chiTrongChuThich: true).Any().ShouldBe(coViPham);
    }

    [Fact]
    public void ChiThiChanCanhBao_KhiQuetMaVaCauHinh_MoiChiThiCoNgoaiLeDaDuyetDungViTri()
    {
        var viPham = new List<string>();
        var goc = ThuMucRepo.Goc;
        var soNgoaiLe = DocSoNgoaiLe(File.ReadAllLines(Path.Combine(goc, "docs", "rules", "00-nguyen-tac-lam-viec.md")));
        soNgoaiLe.ShouldNotBeEmpty("Khong doc duoc so ngoai le NTLV muc 11.");
        var tepMa = ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs");
        foreach (var tep in tepMa)
        {
            viPham.AddRange(TimChiThiKhongCoNgoaiLeDuyet(File.ReadAllLines(tep), tep, LaChiThiMa, soNgoaiLe));
        }

        var tepCauHinh = ThuMucRepo.LietKeTep(ThuMucRepo.Backend, ".editorconfig")
            .Append(Path.Combine(goc, ".editorconfig"));
        foreach (var tep in tepCauHinh)
        {
            viPham.AddRange(TimChiThiKhongCoNgoaiLeDuyet(File.ReadAllLines(tep), tep, LaHaMucEditorConfig, soNgoaiLe));
        }

        var tepMsBuild = MauMsBuild.SelectMany(mau => ThuMucRepo.LietKeTep(ThuMucRepo.Backend, mau));
        foreach (var tep in tepMsBuild)
        {
            viPham.AddRange(TimChiThiKhongCoNgoaiLeDuyet(File.ReadAllLines(tep), tep, LaChiThiMsBuild, soNgoaiLe));
        }

        viPham.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("#pragma warning disable CA1031", true)]
    [InlineData("[SuppressMessage(\"Design\", \"CA1031\")]", true)]
    [InlineData("<NoWarn>$(NoWarn);CA1031</NoWarn>", true)]
    [InlineData("dotnet_diagnostic.CA1707.severity = none", true)]
    [InlineData("dotnet_diagnostic.CA1707.severity = error", false)]
    [InlineData("var x = 1;", false)]
    public void ChiThiChanCanhBao_KhiGapDongMau_NhanDienDung(string dong, bool laChiThi)
    {
        (LaChiThiMa(dong) || LaHaMucEditorConfig(dong) || LaChiThiMsBuild(dong)).ShouldBe(laChiThi);
    }

    private static readonly string[] SoMau =
    [
        "| Mã | Luật | Vị trí | Lý do | Người duyệt | Trạng thái | Ngày duyệt |",
        "|---|---|---|---|---|---|---|",
        "| NTLV-NL-001 | `CA1707` | `src/backend/tests/.editorconfig` | Ten test | Chủ dự án | Đã duyệt | 2026-11-30 |",
        "| NTLV-NL-002 | `CA1031` | `OutboxProcessor.cs` | Bien handler | Chủ dự án | Chờ duyệt | — |",
        "| NTLV-NL-003 | `RS0030` | `Khac.cs` | Ly do | Chủ dự án | Đã duyệt | — |",
    ];

    [Fact]
    public void DocSoNgoaiLe_KhiGapBangMau_ChiDanhDauDaDuyetKhiCoTrangThaiVaNgayThat()
    {
        var soNgoaiLe = DocSoNgoaiLe(SoMau);

        soNgoaiLe.Count.ShouldBe(3);
        soNgoaiLe["NTLV-NL-001"].DaDuyet.ShouldBeTrue();
        soNgoaiLe["NTLV-NL-002"].DaDuyet.ShouldBeFalse();
        soNgoaiLe["NTLV-NL-003"].DaDuyet.ShouldBeFalse("Trang thai Da duyet ma thieu ngay duyet that khong co hieu luc.");
    }

    [Fact]
    public void TimChiThiKhongCoNgoaiLeDuyet_KhiThieuChoDuyetHoacSaiViTri_PhanBietDung()
    {
        var soNgoaiLe = DocSoNgoaiLe(SoMau);
        string[] thieu = ["#pragma warning disable CA1031", "try { }"];
        string[] choDuyet = ["// NTLV-NL-002", "#pragma warning disable CA1031"];
        string[] choDuyetCungDong = ["#pragma warning disable CA1031 // NTLV-NL-002"];
        string[] khongCoTrongSo = ["#pragma warning disable CA1031 // NTLV-NL-099"];
        string[] daDuyetDungTep = ["dotnet_diagnostic.CA1707.severity = none # NTLV-NL-001"];

        TimChiThiKhongCoNgoaiLeDuyet(thieu, "mau.cs", LaChiThiMa, soNgoaiLe).Count().ShouldBe(1);
        TimChiThiKhongCoNgoaiLeDuyet(choDuyet, "OutboxProcessor.cs", LaChiThiMa, soNgoaiLe).Count().ShouldBe(1, "NL Cho duyet khong co hieu luc (CAM-03).");
        TimChiThiKhongCoNgoaiLeDuyet(choDuyetCungDong, "OutboxProcessor.cs", LaChiThiMa, soNgoaiLe).Count().ShouldBe(1);
        TimChiThiKhongCoNgoaiLeDuyet(khongCoTrongSo, "mau.cs", LaChiThiMa, soNgoaiLe).Count().ShouldBe(1);
        TimChiThiKhongCoNgoaiLeDuyet(daDuyetDungTep, ".editorconfig", LaHaMucEditorConfig, soNgoaiLe).ShouldBeEmpty();
        TimChiThiKhongCoNgoaiLeDuyet(daDuyetDungTep, "KhacTep.editorconfig.cs", LaHaMucEditorConfig, soNgoaiLe).Count().ShouldBe(1);
        TimChiThiKhongCoNgoaiLeDuyet(daDuyetDungTep, "ModuleKhac.props", LaHaMucEditorConfig, soNgoaiLe).Count().ShouldBe(1, "NL da duyet nhung o tep khong ghi trong cot Vi tri.");
    }

    [Fact]
    public void MaNguon_KhiQuetKhoiLenhRong_KhongCoKhoiRongTrongProjectNguon()
    {
        var viPham = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs").Where(tep => !ThuMucRepo.NamTrongTests(tep)))
        {
            viPham.AddRange(TimKhoiRong(File.ReadAllText(tep)).Select(viTri => $"{Path.GetRelativePath(ThuMucRepo.Backend, tep)}: {viTri}"));
        }

        viPham.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("if (a) { }", 1)]
    [InlineData("try { x(); } catch (Exception) {\n}", 1)]
    [InlineData("while (a) { b(); }", 0)]
    [InlineData("using var f = new Foo { };", 0)]
    [InlineData("var x = new Foo { };", 0)]
    [InlineData("else { }", 1)]
    public void TimKhoiRong_KhiGapMaMau_PhatHienDungSoKhoiRong(string ma, int soKhoiRong)
    {
        TimKhoiRong(ma).Count().ShouldBe(soKhoiRong);
    }

    private static IEnumerable<string> TimViPhamTrongNoiDung(string[] dong, string tep, bool chiTrongChuThich)
    {
        for (var chiSo = 0; chiSo < dong.Length; chiSo++)
        {
            var noiDung = dong[chiSo];
            var phanXet = noiDung;
            if (chiTrongChuThich)
            {
                var viTriChuThich = noiDung.IndexOf("//", StringComparison.Ordinal);
                var viTriKhoi = noiDung.IndexOf("/*", StringComparison.Ordinal);
                var batDau = viTriChuThich >= 0 ? viTriChuThich : viTriKhoi;
                phanXet = batDau >= 0 ? noiDung[batDau..] : string.Empty;
            }

            var coTuKhoa = TuKhoaAscii().IsMatch(phanXet);
            var coCumTu = CumTuViecDangDo.Any(cum => noiDung.Contains(cum, StringComparison.OrdinalIgnoreCase));
            if (coTuKhoa || coCumTu)
            {
                yield return $"{tep}:{chiSo + 1}";
            }
        }
    }

    private static Dictionary<string, DongSoNgoaiLe> DocSoNgoaiLe(IEnumerable<string> dong)
    {
        var ketQua = new Dictionary<string, DongSoNgoaiLe>(StringComparer.Ordinal);
        foreach (var d in dong.Where(d => d.StartsWith("| NTLV-NL-", StringComparison.Ordinal)))
        {
            var o = d.Split('|').Select(x => x.Trim()).ToArray();
            if (o.Length < 9)
            {
                continue;
            }

            var daDuyet = string.Equals(o[6], "Đã duyệt", StringComparison.Ordinal) && NgayDuyet().IsMatch(o[7]);
            ketQua[o[1]] = new DongSoNgoaiLe(o[1], o[3], daDuyet);
        }

        return ketQua;
    }

    private static IEnumerable<string> TimChiThiKhongCoNgoaiLeDuyet(string[] dong, string tep, Func<string, bool> laChiThi, Dictionary<string, DongSoNgoaiLe> soNgoaiLe)
    {
        var tenTep = Path.GetFileName(tep);
        for (var chiSo = 0; chiSo < dong.Length; chiSo++)
        {
            if (!laChiThi(dong[chiSo]))
            {
                continue;
            }

            var khop = NgoaiLe().Match(dong[chiSo]);
            if (!khop.Success && chiSo > 0)
            {
                khop = NgoaiLe().Match(dong[chiSo - 1]);
            }

            var hopLe = khop.Success
                && soNgoaiLe.TryGetValue(khop.Value, out var dongSo)
                && dongSo.DaDuyet
                && dongSo.ViTri.Contains(tenTep, StringComparison.Ordinal);
            if (!hopLe)
            {
                yield return $"{tep}:{chiSo + 1}";
            }
        }
    }

    private static bool LaChiThiMa(string dong)
    {
        var cat = dong.TrimStart();
        return cat.StartsWith("#pragma warning disable", StringComparison.Ordinal)
            || SuppressMessage().IsMatch(cat);
    }

    private static bool LaHaMucEditorConfig(string dong) => HaMuc().IsMatch(dong);

    private static bool LaChiThiMsBuild(string dong) =>
        dong.Contains("<NoWarn>", StringComparison.Ordinal)
        || dong.Contains("<WarningsNotAsErrors>", StringComparison.Ordinal)
        || dong.Contains("<TreatWarningsAsErrors>false", StringComparison.OrdinalIgnoreCase);

    private static IEnumerable<string> TimKhoiRong(string ma) =>
        KhoiRong().Matches(ma)
            .Where(khop => !khop.Value.Contains("new ", StringComparison.Ordinal))
            .Select(khop => $"offset {khop.Index}");

    [GeneratedRegex(@"\b(TODO|FIXME|HACK|XXX|TBD)\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TuKhoaAscii();

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex NgayDuyet();

    [GeneratedRegex(@"NTLV-NL-\d{3}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex NgoaiLe();

    [GeneratedRegex(@"^\[(assembly:\s*)?(System\.Diagnostics\.CodeAnalysis\.)?SuppressMessage\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex SuppressMessage();

    [GeneratedRegex(@"^\s*dotnet_diagnostic\.[A-Za-z0-9]+\.severity\s*=\s*(none|silent|suggestion|warning|default)\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex HaMuc();

    [GeneratedRegex(@"\b(if|else|for|foreach|while|do|try|finally|catch|lock|using|switch|checked|unchecked)\b[^;{}]*\{\s*\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhoiRong();
}
