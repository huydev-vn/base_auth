using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

public sealed class TenSnakeCaseTests
{
    [Theory]
    [InlineData("LoaiChuThe", "loai_chu_the")]
    [InlineData("ThoiDiemTao", "thoi_diem_tao")]
    [InlineData("DaXoa", "da_xoa")]
    [InlineData("TaoBoiId", "tao_boi_id")]
    [InlineData("Id", "id")]
    [InlineData("ConcurrencyToken", "concurrency_token")]
    [InlineData("vai_tro", "vai_tro")]
    [InlineData("DiaChiIP", "dia_chi_ip")]
    public void Chuyen_KhiGapTenPascal_TraSnakeCase(string dauVao, string mongDoi)
    {
        TenSnakeCase.Chuyen(dauVao).ShouldBe(mongDoi);
    }

    [Fact]
    public void Chuyen_KhiChuyenLapLai_GiuNguyenKetQua()
    {
        TenSnakeCase.Chuyen(TenSnakeCase.Chuyen("ThoiDiemXuLyXong")).ShouldBe("thoi_diem_xu_ly_xong");
    }

    [Fact]
    public void Chuyen_KhiRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => TenSnakeCase.Chuyen(string.Empty));
    }
}
