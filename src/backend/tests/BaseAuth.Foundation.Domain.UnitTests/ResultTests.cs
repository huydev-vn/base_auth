using BaseAuth.Foundation.Domain.Results;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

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

    [Fact]
    public void SoSanhBang_KhongGiaTri_ThanhCongBangThanhCongVaThatBaiTheoLoi()
    {
        var loiBang = new LoiMien("PhanQuyen.VaiTro.MaDaTonTai", "Ma vai tro da ton tai", LoaiLoi.XungDot);
        var loiKhac = new LoiMien("PhanQuyen.VaiTro.KhongTimThay", "Khong tim thay", LoaiLoi.KhongTimThay);

        (Result.ThanhCong() == Result.ThanhCong()).ShouldBeTrue();
        (Result.ThatBai(LoiMau) == Result.ThatBai(loiBang)).ShouldBeTrue();
        Result.ThatBai(LoiMau).GetHashCode().ShouldBe(Result.ThatBai(loiBang).GetHashCode());
        (Result.ThatBai(LoiMau) != Result.ThatBai(loiKhac)).ShouldBeTrue();
        (Result.ThanhCong() == Result.ThatBai(LoiMau)).ShouldBeFalse();
        Result.ThanhCong().Equals(null).ShouldBeFalse();
    }

    [Fact]
    public void SoSanhBang_CoGiaTri_TheoGiaTriVaLoi()
    {
        (Result.ThanhCong(42) == Result.ThanhCong(42)).ShouldBeTrue();
        Result.ThanhCong(42).GetHashCode().ShouldBe(Result.ThanhCong(42).GetHashCode());
        (Result.ThanhCong(42) == Result.ThanhCong(43)).ShouldBeFalse();
        (Result.ThanhCong<string?>(null) == Result.ThanhCong<string?>(null)).ShouldBeTrue();
        (Result.ThatBai<int>(LoiMau) == Result.ThatBai<int>(LoiMau)).ShouldBeTrue();
        (Result.ThatBai<int>(LoiMau) == Result.ThanhCong(0)).ShouldBeFalse();
        (Result.ThanhCong(1) != Result.ThanhCong(2)).ShouldBeTrue();
    }

    [Fact]
    public void BatBien_KetQuaKhongCoSetterCongKhai()
    {
        typeof(Result).GetProperties().ShouldAllBe(p => p.SetMethod == null);
        typeof(Result<int>).GetProperties().ShouldAllBe(p => p.SetMethod == null);
    }
}
