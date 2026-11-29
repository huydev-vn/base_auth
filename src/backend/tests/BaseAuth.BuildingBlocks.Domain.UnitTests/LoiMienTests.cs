using BaseAuth.BuildingBlocks.Domain;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

public sealed class LoiMienTests
{
    private static LoiTruong TaoLoiTruong(string viTri = "#/ten") =>
        new(LoaiViTriLoi.ThanRequest, viTri, "ViPhamDoDaiToiDa", GioiHanMau.Tao(("doDaiToiDa", 100)));

    [Fact]
    public void Tao_ThamSoHopLe_GiuMaLoiTieuDeVaLoai()
    {
        var loi = new LoiMien("HeThong.TaiNguyen.KhongTimThay", "Khong tim thay", LoaiLoi.KhongTimThay);

        loi.MaLoi.ShouldBe("HeThong.TaiNguyen.KhongTimThay");
        loi.TieuDe.ShouldBe("Khong tim thay");
        loi.Loai.ShouldBe(LoaiLoi.KhongTimThay);
        loi.DanhSachLoiTruong.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("MaDaTonTai")]
    [InlineData("PhanQuyen.MaDaTonTai")]
    [InlineData("PhanQuyen.VaiTro.MaDaTonTai.ThemMot")]
    [InlineData("phanQuyen.VaiTro.MaDaTonTai")]
    [InlineData("PhanQuyen.VaiTro.ma_da_ton_tai")]
    [InlineData("ROLE_CODE_EXISTS")]
    public void Tao_MaLoiSaiDinhDang_NemArgumentException(string maLoi)
    {
        Should.Throw<ArgumentException>(() => new LoiMien(maLoi, "Tieu de", LoaiLoi.XungDot));
    }

    [Fact]
    public void Tao_TieuDeRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", " ", LoaiLoi.XungDot));
    }

    [Fact]
    public void Tao_LoaiNgoaiEnum_NemArgumentOutOfRangeException()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Tieu de", (LoaiLoi)99));
    }

    [Fact]
    public void Tao_LoiTruongChoLoaiKhacKhongHopLe_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() =>
            new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Tieu de", LoaiLoi.XungDot, [TaoLoiTruong()]));
    }

    [Fact]
    public void Tao_LoiKhongHopLeCoLoiTruong_GiuDanhSachBatBienTruocThayDoiNguon()
    {
        var nguon = new List<LoiTruong> { TaoLoiTruong() };

        var loi = new LoiMien("HeThong.Request.KhongHopLe", "Request khong hop le", LoaiLoi.KhongHopLe, nguon);
        nguon.Add(TaoLoiTruong("#/khac"));

        loi.DanhSachLoiTruong.Count.ShouldBe(1);
        loi.DanhSachLoiTruong[0].ViTri.ShouldBe("#/ten");
    }

    [Fact]
    public void Tao_LoiTruongChuaPhanTuNull_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() =>
            new LoiMien("HeThong.Request.KhongHopLe", "Request khong hop le", LoaiLoi.KhongHopLe, [null!]));
    }

    [Fact]
    public void SoSanh_CungGiaTri_BangNhauVaCungBamHash()
    {
        var a = new LoiMien("HeThong.Request.KhongHopLe", "Request khong hop le", LoaiLoi.KhongHopLe, [TaoLoiTruong()]);
        var b = new LoiMien("HeThong.Request.KhongHopLe", "Request khong hop le", LoaiLoi.KhongHopLe, [TaoLoiTruong()]);

        a.ShouldBe(b);
        (a == b).ShouldBeTrue();
        (a != b).ShouldBeFalse();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void SoSanh_KhacLoaiHoacMaHoacLoiTruong_KhongBangNhau()
    {
        var goc = new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Tieu de", LoaiLoi.XungDot);

        goc.ShouldNotBe(new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Tieu de", LoaiLoi.ViPhamQuyTac));
        goc.ShouldNotBe(new LoiMien("PhanQuyen.VaiTro.KhongTimThay", "Tieu de", LoaiLoi.XungDot));
        goc.ShouldNotBe(new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Tieu de khac", LoaiLoi.XungDot));
        (goc == null).ShouldBeFalse();

        var khongHopLe1 = new LoiMien("HeThong.Request.KhongHopLe", "T", LoaiLoi.KhongHopLe, [TaoLoiTruong("#/a")]);
        var khongHopLe2 = new LoiMien("HeThong.Request.KhongHopLe", "T", LoaiLoi.KhongHopLe, [TaoLoiTruong("#/b")]);
        khongHopLe1.ShouldNotBe(khongHopLe2);
    }

    [Fact]
    public void LoaiLoi_NamThanhVien_KhongMangMaHttp()
    {
        Enum.GetNames<LoaiLoi>().ShouldBe(
            ["KhongTimThay", "XungDot", "ViPhamQuyTac", "NgoaiPhamViDuLieu", "KhongHopLe"],
            ignoreOrder: true);
        typeof(LoiMien).GetProperties().ShouldNotContain(p =>
            p.Name.Contains("Http", StringComparison.OrdinalIgnoreCase) || p.Name.Contains("Status", StringComparison.OrdinalIgnoreCase));
    }
}
