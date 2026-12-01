using System.Diagnostics;
using System.Xml.Linq;
using BaseAuth.ArchitectureTests.KienTruc;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// <c>dat-ten.md</c> backend: DT-NET-01, 07, 09; DT-ANH-02; DT-TRON-02, 03; DT-QH-01, 02; DT-KHAC-01, 02, 04, 07, 09; DT-CHUYEN-07, 08; DT-NEN-05.
/// Chay tren assembly Foundation that va tep git that; moi luat co ca vi pham phai bi bat tren module thu bien dich bang Roslyn.
/// </summary>
public sealed class DatTenTests
{
    private static readonly TuDienDaDoc TuDien = TuDienDaDoc.DocTep(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md"), null);

    private static readonly IReadOnlyList<Type> KieuFoundation = [.. Assemblies.Foundation.SelectMany(a => a.GetTypes())];

    [Fact]
    public void Slnx_KhiDocDanhSachProject_TenKhopDtNet01()
    {
        var ten = XDocument.Load(Path.Combine(ThuMucRepo.Backend, "BaseAuth.slnx")).Descendants("Project").Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Path")!.Value)).ToList();

        ten.ShouldNotBeEmpty();
        DatTenLuat.KiemTraTenProject(ten).ShouldBeEmpty();
        DatTenLuat.KiemTraTenProject(["BaseAuth.Foundation.Common", "BaseAuth.Modules.ToChuc.Services", "BaseAuth.Web", "baseauth.Api"]).Count.ShouldBe(4);
    }

    [Fact]
    public void Foundation_KhiDuyetReflection_KhongViPhamLuatDatTenBackend()
    {
        var viPham = DatTenLuat.KiemTraTenKieuKhongTrungNamespace(KieuFoundation)
            .Concat(DatTenLuat.KiemTraSession(KieuFoundation))
            .Concat(DatTenLuat.KiemTraAsync(KieuFoundation))
            .Concat(DatTenLuat.KiemTraQuyenHan(KieuFoundation))
            .Concat(DatTenLuat.KiemTraMaLoi(KieuFoundation, TuDien.TapModule))
            .Concat(DatTenLuat.KiemTraHangMa(KieuFoundation, TuDien.TapModule))
            .Concat(DatTenLuat.KiemTraTelemetry(KieuFoundation))
            .Concat(DatTenLuat.KiemTraThoiGian(KieuFoundation))
            .ToList();

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void KieuModule_KhiDuyetPhuongThucDoTaDat_BatDauBangDongTuChuanHoacNgoaiLe()
    {
        // Module chua co trong khung (module that: GD3). Foundation chua ap dung DT-TRON-03: 76 phuong thuc ky thuat tieng Viet (Result.ThanhCong, Masking.Che...) nam ngoai
        // dong tu chuan 3.10, can quyet dinh cua agent quan ly (bo sung tu dien/ngoai le hoac doi ten) truoc khi bat; xem bao cao GD2-KT-01.
        DatTenLuat.KiemTraDongTu(KieuFoundation.Where(k => k.Namespace?.Contains(".Modules.", StringComparison.Ordinal) == true), TuDien).ShouldBeEmpty();
    }

    [Fact]
    public void TepGit_KhiDuyetDuongDan_KhopDtNen05()
    {
        var tep = LietKeTepGit();

        tep.ShouldNotBeEmpty();
        DatTenLuat.KiemTraDuongDanTep(tep).ShouldBeEmpty();
        DatTenLuat.KiemTraDuongDanTep(["src/backend/Foundation/BaseAuth.Foundation.Api/Tên.cs", "src/backend/Foundation/A/Ten_Sai.cs", "deploy/tệp.yaml"]).Count.ShouldBe(3);
    }

    [Fact]
    public void TestBackend_KhiQuetNguonTest_TenLopVaPhuongThucKhopDtNet07()
    {
        var viPham = new List<string>();
        // Pham vi gop: BaseAuth.ArchitectureTests (project cua goi). Cac project test khac cua GD2-BB-xx co ten khong co "Khi" (61 phuong thuc), cho agent quan ly quyet dinh.
        foreach (var tep in ThuMucRepo.LietKeTep(Path.Combine(ThuMucRepo.Backend, "tests", "BaseAuth.ArchitectureTests"), "*.cs"))
        {
            viPham.AddRange(DatTenLuat.KiemTraTenTest(Path.GetRelativePath(ThuMucRepo.Backend, tep), File.ReadAllText(tep)));
        }

        viPham.ShouldBeEmpty();
        DatTenLuat.KiemTraTenTest("a.cs", "public class ThuNghiem { [Fact] public void Test1() { } [Fact] public void TaoVaiTro_KhiMaDaTonTai_TraVeLoi() { } }").Count.ShouldBe(2);
        DatTenLuat.KiemTraTenTest("a.cs", "public class MauTests { [Theory] public void Should_Return_Error_When_Code_Exists() { } }").ShouldHaveSingleItem();
    }

    [Fact]
    public void TenKieu_KhiTrungDoanNamespace_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenAt09",
            "namespace BaseAuth.Modules.ThongBao.Domain { public sealed class ThongBao { } } namespace BaseAuth.Modules.TepTin.Domain { public sealed class Tep { } }");

        DatTenLuat.KiemTraTenKieuKhongTrungNamespace(assembly.GetTypes()).ShouldHaveSingleItem().ShouldContain("ThongBao");
    }

    [Fact]
    public void TenKieu_KhiChuaTokenSession_ThatBai()
    {
        var assembly = ModuleThu.BienDich("DatTenAnh02", "namespace BaseAuth.Modules.DinhDanh.Domain { public sealed class UserSession { } public sealed class PhienDangNhap { } } namespace BaseAuth.Modules.DinhDanh.Infrastructure { public sealed class BffSessionStore { } }");

        DatTenLuat.KiemTraSession(assembly.GetTypes()).ShouldHaveSingleItem().ShouldContain("UserSession");
    }

    [Fact]
    public void PhuongThuc_KhiAsyncKhongOCuoiHoacKhongBatDauDongTu_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenTron",
            """
            namespace BaseAuth.Modules.ToChuc.Application
            {
                public sealed class DonViService
                {
                    public Task LayAsyncDanhSach() => Task.CompletedTask;
                    public Task LayDanhSachAsync() => Task.CompletedTask;
                    public Task GetDonViAsync() => Task.CompletedTask;
                    public Task CreateAsync() => Task.CompletedTask;
                    public bool CoQuyenHan() => true;
                    public bool KiemTra() => true;
                    public void TaoDonVi() { }
                    public static string ToDto(int x) => x.ToString();
                }
            }
            """);

        DatTenLuat.KiemTraAsync(assembly.GetTypes()).ShouldHaveSingleItem().ShouldContain("LayAsyncDanhSach");
        var dongTu = DatTenLuat.KiemTraDongTu(assembly.GetTypes(), TuDien);
        dongTu.ShouldContain(v => v.Contains("GetDonViAsync", StringComparison.Ordinal));
        dongTu.ShouldContain(v => v.Contains("CreateAsync", StringComparison.Ordinal));
        dongTu.ShouldContain(v => v.Contains(".KiemTra]", StringComparison.Ordinal));
        dongTu.ShouldNotContain(v => v.Contains("LayDanhSachAsync", StringComparison.Ordinal) || v.Contains("CoQuyenHan", StringComparison.Ordinal) || v.Contains("TaoDonVi", StringComparison.Ordinal) || v.Contains("ToDto", StringComparison.Ordinal));
    }

    [Fact]
    public void QuyenHan_KhiGiaTriKhongKhopTenHoacTrung_ThatBai()
    {
        var dung = ModuleThu.BienDich("DatTenQhDung", "namespace BaseAuth.Modules.PhanQuyen.Contracts { public static class PhanQuyenQuyenHan { public static class VaiTro { public const string Tao = \"PhanQuyen.VaiTro.Tao\"; public const string Xoa = \"PhanQuyen.VaiTro.Xoa\"; } } }");
        DatTenLuat.KiemTraQuyenHan(dung.GetTypes()).ShouldBeEmpty();

        var sai = ModuleThu.BienDich("DatTenQhSai", "namespace BaseAuth.Modules.PhanQuyen.Contracts { public static class PhanQuyenQuyenHan { public static class VaiTro { public const string Tao = \"PhanQuyen.VaiTro.Sua\"; public const string Xoa = \"phanQuyen.vaiTro.Xoa\"; } } }");
        var viPham = DatTenLuat.KiemTraQuyenHan(sai.GetTypes());
        viPham.ShouldContain(v => v.Contains("DT-QH-02", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("DT-QH-01", StringComparison.Ordinal) && v.Contains("3 doan Pascal", StringComparison.Ordinal));

        var trung = ModuleThu.BienDich("DatTenQhTrung", "namespace BaseAuth.Modules.PhanQuyen.Contracts { public static class PhanQuyenQuyenHan { public static class VaiTro { public const string Tao = \"PhanQuyen.VaiTro.Tao\"; } public static class VaiTroKhac { public const string Tao = \"PhanQuyen.VaiTro.Tao\"; } } }");
        DatTenLuat.KiemTraQuyenHan(trung.GetTypes()).ShouldContain(v => v.Contains("bi trung", StringComparison.Ordinal));
    }

    [Fact]
    public void MaLoi_KhiSaiDinhDangDoanDauHoacTrung_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenMaLoi",
            """
            using BaseAuth.Foundation.Domain.Results;
            namespace BaseAuth.Modules.ToChuc.Domain
            {
                public static class DonViErrors
                {
                    public static readonly LoiMien MaDaTonTai = new("ToChuc.DonVi.MaDaTonTai", "x", LoaiLoi.XungDot);
                    public static readonly LoiMien LoiLaModule = new("KhacModule.DonVi.MaDaTonTai", "x", LoaiLoi.XungDot);
                    public static readonly LoiMien TrungMa = new("ToChuc.DonVi.MaDaTonTai", "x", LoaiLoi.XungDot);
                }
            }
            """);

        var viPham = DatTenLuat.KiemTraMaLoi(assembly.GetTypes(), TuDien.TapModule);

        viPham.ShouldContain(v => v.Contains("doan dau 'KhacModule'", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("bi trung", StringComparison.Ordinal));
        viPham.Count.ShouldBe(2);
    }

    [Fact]
    public void HangMa_KhiSaiTienToHoacSoDoan_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenHangMa",
            """
            namespace BaseAuth.Modules.NhatKy.Contracts
            {
                public static class NhatKyThamSoHeThong { public const string SoNgayGiuLai = "NhatKy.NhatKyKiemToan.SoNgayGiuLai"; public const string Sai = "NhatKy.SoNgay"; }
                public static class NhatKyFeatureFlag { public const string Dung = "NhatKy.GhiThem"; public const string SaiTienTo = "ToChuc.GhiThem"; }
                public static class KhacMauThongBao { public const string Dung = "Khac.DatLai"; }
            }
            """);

        var viPham = DatTenLuat.KiemTraHangMa(assembly.GetTypes(), TuDien.TapModule);

        viPham.Count.ShouldBe(3);
        viPham.ShouldContain(v => v.Contains("NhatKyThamSoHeThong.Sai", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("SaiTienTo", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("'Khac' khong phai module", StringComparison.Ordinal));
    }

    [Fact]
    public void Telemetry_KhiTenNguonKhacNamespaceGocHoacInstrumentSai_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "BaseAuth.Modules.ToChuc.Infrastructure",
            """
            namespace BaseAuth.Modules.ToChuc.Infrastructure
            {
                public sealed class ToChucTelemetry
                {
                    public const string TenNguon = "BaseAuth.Khac";
                    public const string TenInstrumentDung = "baseauth.to_chuc.don_vi_da_tao";
                    public const string TenInstrumentSai = "BaseAuth.ToChuc.DonViDaTao";
                }
            }
            """);

        var viPham = DatTenLuat.KiemTraTelemetry(assembly.GetTypes());

        viPham.Count.ShouldBe(2);
        viPham.ShouldContain(v => v.Contains("TenNguon", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("TenInstrumentSai", StringComparison.Ordinal));
    }

    [Fact]
    public void ThoiGian_KhiTimeSpanTrongDtoHoacTenKhongKhop_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenChuyen",
            """
            namespace BaseAuth.Modules.ToChuc.Contracts
            {
                public sealed record ThamSoDto(TimeSpan ThoiHan);
                public sealed class MauDto
                {
                    public int ThoiGianTamKhoa { get; init; }
                    public int ThoiGianTamKhoaPhut { get; init; }
                    public long KichThuocToiDa { get; init; }
                    public long KichThuocToiDaByte { get; init; }
                    public DateTime TaoLuc { get; init; }
                    public DateTimeOffset TaoLucUtc { get; init; }
                    public DateTimeOffset ThoiDiemTao { get; init; }
                    public DateTimeOffset? HieuLucTu { get; init; }
                    public DateOnly SinhNhat { get; init; }
                    public DateOnly NgaySinh { get; init; }
                    public string ThoiDiemChuoi { get; init; } = "";
                }
            }
            """);

        var viPham = DatTenLuat.KiemTraThoiGian(assembly.GetTypes());

        string[] mongDoi = ["ThamSoDto.ThoiHan", "MauDto.ThoiGianTamKhoa]", "MauDto.KichThuocToiDa]", "MauDto.TaoLuc]", "MauDto.TaoLucUtc]", "MauDto.SinhNhat]", "MauDto.ThoiDiemChuoi]"];
        foreach (var vt in mongDoi)
        {
            viPham.ShouldContain(v => v.Contains(vt, StringComparison.Ordinal), $"thieu vi pham {vt}");
        }

        viPham.Count.ShouldBe(mongDoi.Length);
    }

    private static List<string> LietKeTepGit()
    {
        var thongTin = new ProcessStartInfo("git")
        {
            WorkingDirectory = ThuMucRepo.Goc,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
        };
        foreach (var doiSo in new[] { "-c", "core.quotepath=false", "ls-files", "--cached", "--others", "--exclude-standard" })
        {
            thongTin.ArgumentList.Add(doiSo);
        }

        using var tienTrinh = Process.Start(thongTin) ?? throw new InvalidOperationException("Khong chay duoc git.");
        var dau = tienTrinh.StandardOutput.ReadToEnd();
        tienTrinh.WaitForExit();
        return [.. dau.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Where(t => t.StartsWith("src/", StringComparison.Ordinal) || t.StartsWith("deploy/", StringComparison.Ordinal) || t.StartsWith(".github/", StringComparison.Ordinal))];
    }
}
