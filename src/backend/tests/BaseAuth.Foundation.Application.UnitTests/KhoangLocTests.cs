using Shouldly;
using Xunit;
using BaseAuth.Foundation.Application.Querying;

namespace BaseAuth.Foundation.Application.UnitTests;

public sealed class KhoangLocTests
{
    private static readonly DateTimeOffset Dau = new(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Cuoi = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ChuaThoiDiem_KhiTrungCanDuoi_LaCo()
    {
        new KhoangThoiDiem(Dau, Cuoi).ChuaThoiDiem(Dau).ShouldBeTrue();
    }

    [Fact]
    public void ChuaThoiDiem_KhiTrungCanTren_LaKhongVaKhongGomCuoi()
    {
        new KhoangThoiDiem(Dau, Cuoi).ChuaThoiDiem(Cuoi).ShouldBeFalse();
        new KhoangThoiDiem(Dau, Cuoi).ChuaThoiDiem(Cuoi.AddTicks(-1)).ShouldBeTrue();
    }

    [Fact]
    public void ChuaThoiDiem_KhiThieuMotDau_ChiKiemDauCon()
    {
        new KhoangThoiDiem(null, Cuoi).ChuaThoiDiem(Dau.AddYears(-10)).ShouldBeTrue();
        new KhoangThoiDiem(Dau, null).ChuaThoiDiem(Cuoi.AddYears(10)).ShouldBeTrue();
        new KhoangThoiDiem(null, null).ChuaThoiDiem(Dau).ShouldBeTrue();
        new KhoangThoiDiem(Dau, null).ChuaThoiDiem(Dau.AddTicks(-1)).ShouldBeFalse();
    }

    [Fact]
    public void ChuaNgay_KhiTrungHaiCan_GomCaHai()
    {
        var khoang = new KhoangNgay(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));

        khoang.ChuaNgay(new DateOnly(2026, 11, 1)).ShouldBeTrue();
        khoang.ChuaNgay(new DateOnly(2026, 11, 30)).ShouldBeTrue();
        khoang.ChuaNgay(new DateOnly(2026, 10, 31)).ShouldBeFalse();
        khoang.ChuaNgay(new DateOnly(2026, 12, 1)).ShouldBeFalse();
    }

    [Fact]
    public void ChuaNgay_KhiThieuMotDau_ChiKiemDauCon()
    {
        new KhoangNgay(null, new DateOnly(2026, 11, 30)).ChuaNgay(new DateOnly(2000, 1, 1)).ShouldBeTrue();
        new KhoangNgay(new DateOnly(2026, 11, 1), null).ChuaNgay(new DateOnly(2999, 1, 1)).ShouldBeTrue();
    }
}
