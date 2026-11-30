using BaseAuth.BuildingBlocks.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Infrastructure.UnitTests;

/// <summary>KTB-OB-03 muc 5: Options <c>BuildingBlocks:Outbox:...</c>, backoff luy thua co tran, kiem tra luc khoi dong T &gt;= 60 giay.</summary>
public sealed class OutboxOptionsTests
{
    private readonly OutboxOptionsValidator _boKiemTra = new();

    [Fact]
    public void MacDinh_KhiKiemTra_HopLe()
    {
        _boKiemTra.Validate(null, new OutboxOptions()).Succeeded.ShouldBeTrue();
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    [InlineData(3, 8)]
    [InlineData(8, 256)]
    [InlineData(9, 512)]
    [InlineData(10, 600)]
    [InlineData(500, 600)]
    public void TinhBackoff_KhiTangLanThatBai_LuyThuaCoTran(int soLanThatBai, int giayMongDoi)
    {
        new OutboxOptions().TinhBackoff(soLanThatBai).ShouldBe(TimeSpan.FromSeconds(giayMongDoi));
    }

    [Fact]
    public void TinhBackoff_KhiKhongLanThatBai_NemLoi()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new OutboxOptions().TinhBackoff(0));
    }

    [Fact]
    public void Validate_KhiThoiGianThueDuoi60Giay_That()
    {
        var ketQua = _boKiemTra.Validate(null, new OutboxOptions { ThoiGianThueGiay = 59 });

        ketQua.Failed.ShouldBeTrue();
        ketQua.Failures.ShouldHaveSingleItem().ShouldContain("ThoiGianThueGiay");
    }

    [Theory]
    [InlineData(0, 120, 5, 10, 2, 600)]
    [InlineData(50, 120, 0, 10, 2, 600)]
    [InlineData(50, 120, 5, 0, 2, 600)]
    [InlineData(50, 120, 5, 10, 0, 600)]
    [InlineData(50, 120, 5, 10, 10, 5)]
    public void Validate_KhiGiaTriKhongDuong_That(int soBanGhi, int thue, int chuKy, int nguong, int coSo, int tran)
    {
        var tuyChon = new OutboxOptions
        {
            SoBanGhiMoiLo = soBanGhi,
            ThoiGianThueGiay = thue,
            ChuKyQuetGiay = chuKy,
            NguongThuLai = nguong,
            CoSoBackoffGiay = coSo,
            TranBackoffGiay = tran,
        };

        _boKiemTra.Validate(null, tuyChon).Failed.ShouldBeTrue();
    }
}
