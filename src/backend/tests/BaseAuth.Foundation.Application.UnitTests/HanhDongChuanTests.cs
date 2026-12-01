using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Application.UnitTests;

/// <summary>NK-08: tach dong tu chuan theo tien to dai nhat.</summary>
public sealed class HanhDongChuanTests
{
    [Theory]
    [InlineData("KhoiPhucVaiTroCommand", "KhoiPhuc", "VaiTro")]
    [InlineData("TaoLaiRecoveryCodeCommand", "TaoLai", "RecoveryCode")]
    [InlineData("TaoVaiTroCommand", "Tao", "VaiTro")]
    [InlineData("DatLaiMatKhauCommand", "DatLaiMatKhau", "")]
    [InlineData("ChayNgayCommand", "ChayNgay", "")]
    [InlineData("DatLaiMatKhauTaiKhoanCommand", "DatLaiMatKhau", "TaiKhoan")]
    [InlineData("HuyKichHoatUngDungClientCommand", "HuyKichHoat", "UngDungClient")]
    [InlineData("KiemTraToanVenNhatKyCommand", "KiemTraToanVen", "NhatKy")]
    public void Tach_KhiTenCommandHopLe_TraDongTuDaiNhatVaKhaiNiem(string tenKieu, string hanhDong, string khaiNiem)
    {
        var ketQua = HanhDongChuan.Tach(tenKieu);

        ketQua.ShouldNotBeNull();
        ketQua.Value.HanhDong.ShouldBe(hanhDong);
        ketQua.Value.KhaiNiem.ShouldBe(khaiNiem);
    }

    [Theory]
    [InlineData("VaiTroCommand")]
    [InlineData("TaoovaiTroCommand")]
    public void Tach_KhiKhongKhopDongTuChuan_TraNull(string tenKieu)
    {
        HanhDongChuan.Tach(tenKieu).ShouldBeNull();
    }

    [Fact]
    public void Dat_KhiTenCommandKhongKhop_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new LenhDangChay().Dat("VaiTroCommand"));
    }

    [Fact]
    public void Dat_KhiTenCommandHopLe_GhiNhoDongTu()
    {
        var lenh = new LenhDangChay();

        lenh.HanhDong.ShouldBeNull();
        lenh.Dat("KhoiPhucVaiTroCommand");
        lenh.HanhDong.ShouldBe("KhoiPhuc");
    }
}
