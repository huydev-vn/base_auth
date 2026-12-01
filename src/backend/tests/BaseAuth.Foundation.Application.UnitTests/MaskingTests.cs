using BaseAuth.Foundation.Domain.Security;
using Shouldly;
using Xunit;
using BaseAuth.Foundation.Application.Security;

namespace BaseAuth.Foundation.Application.UnitTests;

/// <summary>NK-08, NK-13: che du lieu ca nhan khi ghi nhat ky; gia tri la thi che toan bo, khong tra nguyen ban.</summary>
public sealed class MaskingTests
{
    [Theory]
    [InlineData("an.nguyen@vidu.vn", QuyTacChe.Email, "a***@vidu.vn")]
    [InlineData("0912 345 678", QuyTacChe.SoDienThoai, "**** *** 678")]
    [InlineData("+84912345678", QuyTacChe.SoDienThoai, "+********678")]
    [InlineData("2000-01-02", QuyTacChe.NgaySinh, "2000-**-**")]
    [InlineData("Nguyễn Văn An", QuyTacChe.HoTen, "N** V** A**")]
    [InlineData("203.0.113.45", QuyTacChe.DiaChiIp, "203.0.*.*")]
    [InlineData("2001:db8::1", QuyTacChe.DiaChiIp, "2001:*")]
    [InlineData("khong-che", QuyTacChe.KhongChe, "khong-che")]
    public void Che_KhiDinhDangDung_TraGiaTriDaChe(string dauVao, QuyTacChe quyTac, string mongDoi)
    {
        Masking.Che(dauVao, quyTac).ShouldBe(mongDoi);
    }

    [Theory]
    [InlineData("khong-phai-email", QuyTacChe.Email)]
    [InlineData("@vidu.vn", QuyTacChe.Email)]
    [InlineData("12", QuyTacChe.SoDienThoai)]
    [InlineData("hai muoi", QuyTacChe.NgaySinh)]
    [InlineData("   ", QuyTacChe.HoTen)]
    [InlineData("khong-phai-ip", QuyTacChe.DiaChiIp)]
    public void Che_KhiDinhDangLa_CheToanBoKhongTraNguyenBan(string dauVao, QuyTacChe quyTac)
    {
        var ketQua = Masking.Che(dauVao, quyTac);

        ketQua.ShouldNotBeNull();
        ketQua.ShouldNotBe(dauVao, StringComparer.Ordinal);
        ketQua.ShouldAllBe(k => k == '*');
        ketQua.Length.ShouldBe(dauVao.Length);
    }

    [Fact]
    public void Che_KhiNull_TraNull()
    {
        Masking.Che(null, QuyTacChe.Email).ShouldBeNull();
    }

    [Fact]
    public void Che_KhiQuyTacNgoaiEnum_NemArgumentOutOfRangeException()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Masking.Che("x", (QuyTacChe)99));
    }
}
