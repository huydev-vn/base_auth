using BaseAuth.Foundation.Domain.Entities;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

public sealed class ValueObjectTests
{
    private sealed class DiaChi : ValueObject
    {
        public DiaChi(string duong, string? thanhPho)
        {
            Duong = duong;
            ThanhPho = thanhPho;
        }

        public string Duong { get; }

        public string? ThanhPho { get; }

        protected override IEnumerable<object?> LayThanhPhanSoSanh()
        {
            yield return Duong;
            yield return ThanhPho;
        }
    }

    private sealed class ToaDo : ValueObject
    {
        public ToaDo(string duong, string? thanhPho)
        {
            Duong = duong;
            ThanhPho = thanhPho;
        }

        public string Duong { get; }

        public string? ThanhPho { get; }

        protected override IEnumerable<object?> LayThanhPhanSoSanh()
        {
            yield return Duong;
            yield return ThanhPho;
        }
    }

    [Fact]
    public void SoSanh_CungThanhPhan_BangNhauVaCungBamHash()
    {
        var a = new DiaChi("1 Le Loi", "Ha Noi");
        var b = new DiaChi("1 Le Loi", "Ha Noi");

        a.Equals(b).ShouldBeTrue();
        a.Equals((object)b).ShouldBeTrue();
        (a == b).ShouldBeTrue();
        (a != b).ShouldBeFalse();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void SoSanh_KhacThanhPhan_KhongBangNhau()
    {
        var a = new DiaChi("1 Le Loi", "Ha Noi");

        (a == new DiaChi("2 Le Loi", "Ha Noi")).ShouldBeFalse();
        (a != new DiaChi("1 Le Loi", null)).ShouldBeTrue();
    }

    [Fact]
    public void SoSanh_ThanhPhanNull_BangNhauKhiCungNull()
    {
        (new DiaChi("x", null) == new DiaChi("x", null)).ShouldBeTrue();
    }

    [Fact]
    public void SoSanh_KhacKieuCungThanhPhan_KhongBangNhau()
    {
        var diaChi = new DiaChi("1 Le Loi", "Ha Noi");
        var toaDo = new ToaDo("1 Le Loi", "Ha Noi");

        diaChi.Equals(toaDo).ShouldBeFalse();
    }

    [Fact]
    public void SoSanh_VoiNull_KhongBangNhau()
    {
        var a = new DiaChi("1 Le Loi", "Ha Noi");
        DiaChi? khong = null;

        a.Equals(null).ShouldBeFalse();
        (a == khong).ShouldBeFalse();
        (khong == null).ShouldBeTrue();
    }
}
