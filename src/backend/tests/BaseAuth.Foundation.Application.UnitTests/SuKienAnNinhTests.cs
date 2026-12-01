using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Contracts;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

public sealed class SuKienAnNinhTests
{
    [Fact]
    public void Tao_KhiThamSoHopLe_GiuGiaTri()
    {
        var doiTuongId = Guid.CreateVersion7(new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero));

        var suKien = new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, "VaiTro", doiTuongId, new Dictionary<string, string>(StringComparer.Ordinal) { ["maQuyenHan"] = "PhanQuyen.VaiTro.Tao" });

        suKien.LoaiSuKien.ShouldBe(LoaiSuKien.TuChoiTruyCap);
        suKien.LoaiDoiTuong.ShouldBe("VaiTro");
        suKien.DoiTuongId.ShouldBe(doiTuongId);
        suKien.ChiTiet["maQuyenHan"].ShouldBe("PhanQuyen.VaiTro.Tao");
    }

    [Fact]
    public void Tao_KhiKhongChiTiet_ChiTietRongKhongNull()
    {
        new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap).ChiTiet.ShouldBeEmpty();
    }

    [Fact]
    public void Tao_KhiDoiNguonChiTietSauKhiTao_KhongAnhHuong()
    {
        var nguon = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "1" };
        var suKien = new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, chiTiet: nguon);

        nguon["a"] = "2";
        nguon["b"] = "3";

        suKien.ChiTiet.Count.ShouldBe(1);
        suKien.ChiTiet["a"].ShouldBe("1");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    [InlineData(-1)]
    public void Tao_KhiLoaiSuKienNgoaiEnum_NemArgumentOutOfRangeException(int giaTri)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new SuKienAnNinh((LoaiSuKien)giaTri));
    }

    [Fact]
    public void Tao_KhiLoaiDoiTuongRongNhungKhongNull_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, " "));
    }

    [Fact]
    public void Equals_KhiCungNoiDung_Bang()
    {
        var a = new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, chiTiet: new Dictionary<string, string>(StringComparer.Ordinal) { ["k"] = "v" });
        var b = new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, chiTiet: new Dictionary<string, string>(StringComparer.Ordinal) { ["k"] = "v" });

        a.ShouldBe(b);
        a.ShouldNotBe(new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, chiTiet: new Dictionary<string, string>(StringComparer.Ordinal) { ["k"] = "khac" }));
    }
}
