using BaseAuth.ArchitectureTests.KienTruc;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// <c>dat-ten.md</c> backend bo sung: DT-NET-04, 06, 10; DT-TRON-04, 05, 06; DT-QH-03; DT-KHAC-03, 05. Moi luat co ca vi pham phai bi bat tren module thu bien dich bang Roslyn
/// (hoac gia tri tuong minh); phan can module that (GD3) ghi o <c>BangQuyTac</c> kem ma CH.
/// </summary>
public sealed class DatTenBoSungTests
{
    private static readonly TuDienDaDoc TuDien = TuDienDaDoc.DocTep(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md"), null);

    // Lop trien khai IKetQuaHttpCoTheLuu (giao dien khang nang, khong phai adapter) ten khong chua "KetQuaHttpCoTheLuu": cho agent quan ly quyet (CH-69 b).
    private static readonly string[] LopCho69 =
    [
        "BaseAuth.Foundation.Api.Errors.KetQuaLoiHeThongHttp",
        "BaseAuth.Foundation.Api.Errors.KetQuaLoiHttp",
        "BaseAuth.Foundation.Api.Errors.KetQuaThanhCongHttp",
    ];

    private static readonly IReadOnlyList<Type> KieuFoundation = [.. Assemblies.Foundation.SelectMany(a => a.GetTypes())];

    [Fact]
    public void NguonBackend_KhiQuetMoiTepCs_MotKieuCapCaoMotTepDungTenKhopDtNet04()
    {
        var viPham = new List<string>();
        var tep = ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs")
            .Where(t => !t.EndsWith(".g.cs", StringComparison.Ordinal) && !t.Contains($"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToList();
        foreach (var t in tep)
        {
            viPham.AddRange(DatTenLuat.KiemTraMotKieuMotTep(Path.GetRelativePath(ThuMucRepo.Backend, t), File.ReadAllText(t)));
        }

        tep.ShouldNotBeEmpty();
        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void KieuCapCao_KhiHaiKieuMotTepHoacSaiTenTep_ThatBai()
    {
        DatTenLuat.KiemTraMotKieuMotTep("A.cs", "namespace X; public class A { } public class B { }").ShouldHaveSingleItem().ShouldContain("2 kieu cap cao");
        DatTenLuat.KiemTraMotKieuMotTep("Khac.cs", "namespace X { public record A(int X); }").ShouldHaveSingleItem().ShouldContain("phai bang ten kieu 'A'");
        DatTenLuat.KiemTraMotKieuMotTep("A.cs", "namespace X { public class A { public class B { } } }").ShouldBeEmpty();
        DatTenLuat.KiemTraMotKieuMotTep("Result.cs", "namespace X { public class Result { } public class Result<T> { } }").ShouldBeEmpty();
        DatTenLuat.KiemTraMotKieuMotTep("A.PhanMot.cs", "namespace X { public partial class A { } }").ShouldBeEmpty();
    }

    [Fact]
    public void Foundation_KhiDuyetReflection_KhongViPhamDtNet06DtTron04DtTron06DtKhac05()
    {
        var viPham = DatTenLuat.KiemTraTenSliceDuyNhat(KieuFoundation)
            .Concat(DatTenLuat.KiemTraKieuThuVienTrongContractsDomain(KieuFoundation))
            .Concat(DatTenLuat.KiemTraThuocTinhTrungNghiaIdentity(KieuFoundation))
            .Concat(DatTenLuat.KiemTraTenAdapter(KieuFoundation).Where(v => !LopCho69.Any(l => v.Contains($"[{l}]", StringComparison.Ordinal))))
            .Concat(DatTenLuat.KiemTraMaTacVu(KieuFoundation))
            .ToList();

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void Foundation_KhiLopTrienKhaiGiaoDienKhaNangChoCh69_VanViPhamDtTron06()
    {
        // Danh sach cho quyet dinh CH-69 (b): khong phai ngoai le da duyet. Khi CH ket luan (doi ten hoac them ngoai le co duyet), xoa LopCho69; test nay buoc phai xoa khi het vi pham.
        var viPham = DatTenLuat.KiemTraTenAdapter(KieuFoundation);

        viPham.Count.ShouldBe(LopCho69.Length);
        foreach (var lop in LopCho69)
        {
            viPham.ShouldContain(v => v.Contains($"[{lop}]", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void TenSlice_KhiTrungOHaiModule_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenNet06",
            """
            namespace BaseAuth.Modules.ToChuc.Application.Features.TaoVaiTro { public sealed class TaoVaiTroHandler { } }
            namespace BaseAuth.Modules.ToChuc.Application.Features.LayDonVi { public sealed class LayDonViHandler { } }
            namespace BaseAuth.Modules.PhanQuyen.Application.Features.TaoVaiTro { public sealed class TaoVaiTroHandler { } }
            """);

        DatTenLuat.KiemTraTenSliceDuyNhat(assembly.GetTypes()).ShouldHaveSingleItem().ShouldContain("TaoVaiTro");
    }

    [Fact]
    public void KieuThuVien_KhiLoRaODomainHoacContracts_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenTron04",
            """
            namespace BaseAuth.Modules.ToChuc.Contracts
            {
                public sealed record DungDto(string Ten, System.Collections.Generic.IReadOnlyList<string> DanhSach);
                public sealed record SaiDto(System.Security.Claims.ClaimsPrincipal ChuThe);
                public sealed record SaiGenericDto(System.Collections.Generic.IReadOnlyList<Microsoft.AspNetCore.Identity.IdentityResult> KetQua);
            }
            namespace BaseAuth.Modules.ToChuc.Domain
            {
                public sealed class SaiDomain { public void Lam(Microsoft.AspNetCore.Http.HttpContext ngu) { } }
            }
            namespace BaseAuth.Modules.ToChuc.Infrastructure
            {
                public sealed class HopLeInfra { public Microsoft.AspNetCore.Http.HttpContext? Ngu { get; set; } }
            }
            """);

        var viPham = DatTenLuat.KiemTraKieuThuVienTrongContractsDomain(assembly.GetTypes());

        viPham.ShouldContain(v => v.Contains("SaiDto", StringComparison.Ordinal) && v.Contains("ClaimsPrincipal", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("SaiGenericDto", StringComparison.Ordinal) && v.Contains("IdentityResult", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("SaiDomain", StringComparison.Ordinal) && v.Contains("HttpContext", StringComparison.Ordinal));
        viPham.ShouldNotContain(v => v.Contains("DungDto", StringComparison.Ordinal) || v.Contains("HopLeInfra", StringComparison.Ordinal));
    }

    [Fact]
    public void TaiKhoan_KhiThemThuocTinhVietTrungNghiaVoiIdentityUser_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenTron05",
            """
            namespace BaseAuth.Modules.DinhDanh.Domain
            {
                public sealed class TaiKhoanDung : Microsoft.AspNetCore.Identity.IdentityUser<Guid> { public string HoTen { get; set; } = ""; }
                public sealed class TaiKhoanSai : Microsoft.AspNetCore.Identity.IdentityUser<Guid> { public string TenDangNhap { get; set; } = ""; public string SoDienThoai { get; set; } = ""; }
                public sealed class KhongPhaiTaiKhoan { public string TenDangNhap { get; set; } = ""; }
            }
            """);

        var viPham = DatTenLuat.KiemTraThuocTinhTrungNghiaIdentity(assembly.GetTypes());

        viPham.Count.ShouldBe(2);
        viPham.ShouldContain(v => v.Contains("TaiKhoanSai.TenDangNhap", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("TaiKhoanSai.SoDienThoai", StringComparison.Ordinal));
    }

    [Fact]
    public void Adapter_KhiLopKhongChuaTenInterfaceBoI_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenTron06",
            """
            namespace BaseAuth.Modules.ToChuc.Infrastructure
            {
                public interface IThongBaoGui { }
                public interface IKhongLien { }
                public sealed class ThongBaoGuiSmtp : IThongBaoGui { }
                public sealed class GuiMail : IThongBaoGui { }
                public sealed class LopKhac : IDisposable { public void Dispose() { } }
            }
            """);

        var viPham = DatTenLuat.KiemTraTenAdapter(assembly.GetTypes());

        viPham.ShouldHaveSingleItem().ShouldContain("GuiMail");
    }

    [Fact]
    public void MaTacVu_KhiThieuHoacSaiGiaTri_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenKhac05",
            """
            namespace BaseAuth.Modules.TacVuNen.Infrastructure.Jobs
            {
                public sealed class DonDepJob { public const string MaTacVu = "TacVuNen.DonDep"; }
                public sealed class ThieuJob { }
                public sealed class SaiJob { public const string MaTacVu = "Khac.Sai"; }
            }
            """);

        var viPham = DatTenLuat.KiemTraMaTacVu(assembly.GetTypes());

        viPham.Count.ShouldBe(2);
        viPham.ShouldContain(v => v.Contains("ThieuJob", StringComparison.Ordinal) && v.Contains("thieu hang", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("SaiJob", StringComparison.Ordinal) && v.Contains("TacVuNen.Sai", StringComparison.Ordinal));
    }

    [Fact]
    public void MaVaiTro_KhiSaiMauHoacNgoaiTapHeThong_ThatBai()
    {
        foreach (var ma in new[] { "QuanTriHeThong", "QuanTriAnNinh", "KiemToanVien" })
        {
            DatTenLuat.KiemTraMaVaiTro(ma, laVaiTroHeThong: true, TuDien).ShouldBeEmpty();
        }

        DatTenLuat.KiemTraMaVaiTro("QuanTri", laVaiTroHeThong: true, TuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaVaiTro("TruongPhong", laVaiTroHeThong: false, TuDien).ShouldBeEmpty();
        DatTenLuat.KiemTraMaVaiTro("truongPhong", laVaiTroHeThong: false, TuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaVaiTro("A", laVaiTroHeThong: false, TuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaVaiTro("Truong_Phong", laVaiTroHeThong: false, TuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaVaiTro("T" + new string('a', 64), laVaiTroHeThong: false, TuDien).ShouldHaveSingleItem();
    }

    [Fact]
    public void MaDanhMuc_KhiSaiPascalNgoaiTuDienHoacMaMucSai_ThatBai()
    {
        var tapTuDien = TuDien.ThuatNgu.SelectMany(d => d.DinhDanh).SelectMany(ChuyenTen.TachPascal).ToHashSet(StringComparer.Ordinal);

        DatTenLuat.KiemTraMaDanhMuc("LoaiDonVi", ["PHONG-BAN", "so_1", "a.b"], tapTuDien).ShouldBeEmpty();
        // "ChucVu" (vi du trong dat-ten.md DT-KHAC-03) chua co trong tu dien: xem CH-69 (a).
        DatTenLuat.KiemTraMaDanhMuc("ChucVu", [], tapTuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaDanhMuc("loaiDonVi", [], tapTuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaDanhMuc("QuyetDinhBayBa", [], tapTuDien).ShouldHaveSingleItem();
        DatTenLuat.KiemTraMaDanhMuc("LoaiDonVi", ["co dau cach", string.Empty, new string('a', 65)], tapTuDien).Count.ShouldBe(3);
    }

    [Fact]
    public void TenDuAn_KhiKhongPascalKhongDauHoacTrungTenKhung_ThatBai()
    {
        DatTenLuat.KiemTraTenDuAn("DuAnThu").ShouldBeEmpty();
        DatTenLuat.KiemTraTenDuAn("duAn").ShouldHaveSingleItem();
        DatTenLuat.KiemTraTenDuAn("Dự").ShouldHaveSingleItem();
        DatTenLuat.KiemTraTenDuAn("Du-An").ShouldHaveSingleItem();
        DatTenLuat.KiemTraTenDuAn("Foundation").ShouldHaveSingleItem();
    }
}
