using Shouldly;
using Xunit;
using BaseAuth.Foundation.Application.Authorization;

namespace BaseAuth.Foundation.Application.UnitTests;

public sealed class PhamViDonViTests
{
    private static readonly Guid DonViA = Guid.Parse("00000000-0000-7000-8000-00000000000a");
    private static readonly Guid DonViB = Guid.Parse("00000000-0000-7000-8000-00000000000b");

    [Fact]
    public void TaoToanHeThong_KhiHoiBatKyDonVi_ChoPhepVaKhongLietKe()
    {
        var phamVi = PhamViDonVi.TaoToanHeThong();

        phamVi.ToanHeThong.ShouldBeTrue();
        phamVi.DanhSachDonViId.ShouldBeEmpty();
        phamVi.ChoPhepDonVi(DonViA).ShouldBeTrue();
    }

    [Fact]
    public void TaoTheoDonVi_KhiHoiDonViNgoaiTap_TuChoi()
    {
        var phamVi = PhamViDonVi.TaoTheoDonVi([DonViA, DonViA]);

        phamVi.ToanHeThong.ShouldBeFalse();
        phamVi.DanhSachDonViId.Count.ShouldBe(1);
        phamVi.ChoPhepDonVi(DonViA).ShouldBeTrue();
        phamVi.ChoPhepDonVi(DonViB).ShouldBeFalse();
    }

    [Fact]
    public void TaoTheoDonVi_KhiTapRong_TuChoiMoiDonVi()
    {
        PhamViDonVi.TaoTheoDonVi([]).ChoPhepDonVi(DonViA).ShouldBeFalse();
    }

    [Fact]
    public void TaoTheoDonVi_KhiDoiNguonSauKhiTao_KhongAnhHuong()
    {
        var nguon = new List<Guid> { DonViA };
        var phamVi = PhamViDonVi.TaoTheoDonVi(nguon);

        nguon.Add(DonViB);

        phamVi.ChoPhepDonVi(DonViB).ShouldBeFalse();
    }

    [Fact]
    public void Equals_KhiCungTap_Bang()
    {
        PhamViDonVi.TaoTheoDonVi([DonViA, DonViB]).ShouldBe(PhamViDonVi.TaoTheoDonVi([DonViB, DonViA]));
        PhamViDonVi.TaoToanHeThong().ShouldNotBe(PhamViDonVi.TaoTheoDonVi([]));
    }

    [Fact]
    public void GetHashCode_KhiCungTapKhacThuTu_BangNhauVaTapKhacCungSoLuongKhacMaBam()
    {
        var a = PhamViDonVi.TaoTheoDonVi([DonViA, DonViB]);
        var b = PhamViDonVi.TaoTheoDonVi([DonViB, DonViA]);
        var khac = PhamViDonVi.TaoTheoDonVi([DonViA, Guid.Parse("00000000-0000-7000-8000-00000000000c")]);

        a.GetHashCode().ShouldBe(b.GetHashCode());
        a.GetHashCode().ShouldNotBe(khac.GetHashCode());
        PhamViDonVi.TaoToanHeThong().GetHashCode().ShouldBe(PhamViDonVi.TaoToanHeThong().GetHashCode());
    }

    [Fact]
    public void TaoCaNhan_KhiHoiDonVi_TuChoiVaKhacHaiLoaiConLai()
    {
        var phamVi = PhamViDonVi.TaoCaNhan();

        phamVi.CaNhan.ShouldBeTrue();
        phamVi.ToanHeThong.ShouldBeFalse();
        phamVi.DanhSachDonViId.ShouldBeEmpty();
        phamVi.ChoPhepDonVi(DonViA).ShouldBeFalse();
        phamVi.ShouldBe(PhamViDonVi.TaoCaNhan());
        phamVi.GetHashCode().ShouldBe(PhamViDonVi.TaoCaNhan().GetHashCode());
        phamVi.ShouldNotBe(PhamViDonVi.TaoTheoDonVi([]));
        phamVi.ShouldNotBe(PhamViDonVi.TaoToanHeThong());
        PhamViDonVi.TaoTheoDonVi([DonViA]).CaNhan.ShouldBeFalse();
    }

    [Fact]
    public void TaoTheoDonVi_KhiNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => PhamViDonVi.TaoTheoDonVi(null!));
    }
}
