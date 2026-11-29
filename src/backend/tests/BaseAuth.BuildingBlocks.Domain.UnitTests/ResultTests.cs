using BaseAuth.BuildingBlocks.Domain;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

public sealed class ResultTests
{
    private static readonly LoiMien LoiMau = new("PhanQuyen.VaiTro.MaDaTonTai", "Ma vai tro da ton tai", LoaiLoi.XungDot);

    [Fact]
    public void ThanhCong_KhongGiaTri_LaThanhCongVaKhongCoLoi()
    {
        var ketQua = Result.ThanhCong();

        ketQua.LaThanhCong.ShouldBeTrue();
        ketQua.LaThatBai.ShouldBeFalse();
        Should.Throw<InvalidOperationException>(() => ketQua.Loi);
    }

    [Fact]
    public void ThatBai_KhongGiaTri_GiuNguyenLoi()
    {
        var ketQua = Result.ThatBai(LoiMau);

        ketQua.LaThatBai.ShouldBeTrue();
        ketQua.LaThanhCong.ShouldBeFalse();
        ketQua.Loi.ShouldBeSameAs(LoiMau);
    }

    [Fact]
    public void ThatBai_LoiNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => Result.ThatBai(null!));
        Should.Throw<ArgumentNullException>(() => Result.ThatBai<int>(null!));
    }

    [Fact]
    public void ThanhCong_CoGiaTri_TraVeGiaTri()
    {
        var ketQua = Result.ThanhCong<int>(42);

        ketQua.LaThanhCong.ShouldBeTrue();
        ketQua.GiaTri.ShouldBe(42);
        Should.Throw<InvalidOperationException>(() => ketQua.Loi);
    }

    [Fact]
    public void ThatBai_CoGiaTri_TruyCapGiaTriNemException()
    {
        var ketQua = Result.ThatBai<string>(LoiMau);

        ketQua.LaThatBai.ShouldBeTrue();
        ketQua.Loi.ShouldBeSameAs(LoiMau);
        Should.Throw<InvalidOperationException>(() => ketQua.GiaTri);
    }

    [Fact]
    public void ThanhCong_GiaTriNullChoKieuThamChieu_VanLaThanhCong()
    {
        var ketQua = Result.ThanhCong<string?>(null);

        ketQua.LaThanhCong.ShouldBeTrue();
        ketQua.GiaTri.ShouldBeNull();
    }
}
