using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Application.Querying;
using BaseAuth.Foundation.Domain.Results;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

public sealed class ThamSoSapXepTests
{
    private static readonly string[] TruongChoPhep = ["thoiDiemTao", "ten", "ma", "trangThai"];

    private static readonly TieuChiSapXep[] MacDinh = [new("thoiDiemTao", true)];

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TaoTuChuoi_KhiKhongCoSort_TraMacDinh(string? sort)
    {
        var ketQua = ThamSoSapXep.TaoTuChuoi(sort, TruongChoPhep, MacDinh);

        ketQua.LaThanhCong.ShouldBeTrue();
        ketQua.GiaTri.ShouldBe(MacDinh);
    }

    [Fact]
    public void TaoTuChuoi_KhiSortHopLeNhieuTruong_GiuThuTuVaHuong()
    {
        var ketQua = ThamSoSapXep.TaoTuChuoi("-thoiDiemTao,ten", TruongChoPhep, MacDinh);

        ketQua.LaThanhCong.ShouldBeTrue();
        ketQua.GiaTri.ShouldBe([new TieuChiSapXep("thoiDiemTao", true), new TieuChiSapXep("ten", false)]);
    }

    [Fact]
    public void TaoTuChuoi_KhiSortBaTruong_ChapNhan()
    {
        ThamSoSapXep.TaoTuChuoi("ten,-ma,trangThai", TruongChoPhep, MacDinh).LaThanhCong.ShouldBeTrue();
    }

    [Theory]
    [InlineData("khongTonTai")]
    [InlineData("ten,ma,trangThai,thoiDiemTao")]
    [InlineData("ten,ten")]
    [InlineData("ten,-ten")]
    [InlineData("-")]
    [InlineData("ten,,ma")]
    [InlineData("Ten")]
    [InlineData("ten; DROP TABLE x")]
    public void TaoTuChuoi_KhiSortSai_TraLoiGiaTriKhongHopLeODamSort(string sort)
    {
        var ketQua = ThamSoSapXep.TaoTuChuoi(sort, TruongChoPhep, MacDinh);

        ketQua.LaThatBai.ShouldBeTrue();
        ketQua.Loi.MaLoi.ShouldBe("HeThong.Request.KhongHopLe");
        ketQua.Loi.Loai.ShouldBe(LoaiLoi.KhongHopLe);
        var loiTruong = ketQua.Loi.DanhSachLoiTruong.ShouldHaveSingleItem();
        loiTruong.LoaiViTri.ShouldBe(LoaiViTriLoi.ThamSo);
        loiTruong.ViTri.ShouldBe("sort");
        loiTruong.MaLoi.ShouldBe(MaLoiTruong.GiaTriKhongHopLe);
    }

    [Fact]
    public void TaoTuChuoi_KhiThamSoNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => ThamSoSapXep.TaoTuChuoi("ten", null!, MacDinh));
        Should.Throw<ArgumentNullException>(() => ThamSoSapXep.TaoTuChuoi("ten", TruongChoPhep, null!));
    }
}
