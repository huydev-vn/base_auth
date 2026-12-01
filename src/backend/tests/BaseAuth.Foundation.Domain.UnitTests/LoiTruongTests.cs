using BaseAuth.Foundation.Domain.Results;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

public sealed class LoiTruongTests
{
    [Fact]
    public void Tao_ThamSoHopLe_GiuGiaTri()
    {
        var loi = new LoiTruong(LoaiViTriLoi.ThamSo, "pageSize", "ViPhamGiaTriToiDa", GioiHanMau.Tao(("giaTriToiDa", 100)));

        loi.LoaiViTri.ShouldBe(LoaiViTriLoi.ThamSo);
        loi.ViTri.ShouldBe("pageSize");
        loi.MaLoi.ShouldBe("ViPhamGiaTriToiDa");
        loi.GioiHan["giaTriToiDa"].ShouldBe(100);
    }

    [Fact]
    public void Tao_KhongGioiHan_GioiHanRong()
    {
        new LoiTruong(LoaiViTriLoi.ThanRequest, "#/ten", "SaiDinhDang").GioiHan.ShouldBeEmpty();
    }

    [Fact]
    public void Tao_ViTriHoacMaRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new LoiTruong(LoaiViTriLoi.ThanRequest, " ", "SaiDinhDang"));
        Should.Throw<ArgumentException>(() => new LoiTruong(LoaiViTriLoi.ThanRequest, "#/ten", ""));
        Should.Throw<ArgumentOutOfRangeException>(() => new LoiTruong((LoaiViTriLoi)0, "#/ten", "SaiDinhDang"));
    }

    [Fact]
    public void Tao_ThayDoiGioiHanNguon_KhongAnhHuong()
    {
        var nguon = GioiHanMau.Tao(("doDaiToiDa", 10));
        var loi = new LoiTruong(LoaiViTriLoi.ThanRequest, "#/ten", "ViPhamDoDaiToiDa", nguon);

        nguon["doDaiToiDa"] = 99;

        loi.GioiHan["doDaiToiDa"].ShouldBe(10);
    }

    [Fact]
    public void SoSanh_CungGiaTriKhacThuTuKhoa_BangNhau()
    {
        var a = new LoiTruong(LoaiViTriLoi.ThanRequest, "#/x", "M", GioiHanMau.Tao(("a", 1), ("b", 2)));
        var b = new LoiTruong(LoaiViTriLoi.ThanRequest, "#/x", "M", GioiHanMau.Tao(("b", 2), ("a", 1)));

        a.ShouldBe(b);
        (a == b).ShouldBeTrue();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void SoSanh_KhacGioiHanHoacViTri_KhongBangNhau()
    {
        var a = new LoiTruong(LoaiViTriLoi.ThanRequest, "#/x", "M", GioiHanMau.Tao(("a", 1)));

        a.ShouldNotBe(new LoiTruong(LoaiViTriLoi.ThanRequest, "#/x", "M", GioiHanMau.Tao(("a", 2))));
        a.ShouldNotBe(new LoiTruong(LoaiViTriLoi.ThanRequest, "#/y", "M", GioiHanMau.Tao(("a", 1))));
        a.ShouldNotBe(new LoiTruong(LoaiViTriLoi.ThamSo, "#/x", "M", GioiHanMau.Tao(("a", 1))));
        (a != null).ShouldBeTrue();
    }
}
