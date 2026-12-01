using BaseAuth.BuildingBlocks.Contracts;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

public sealed class ContractsTests
{
    private static readonly DateTimeOffset ThoiDiem = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);

    private sealed record MauIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId)
        : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    [Fact]
    public void IntegrationEvent_ThamSoHopLe_GiuIdThoiDiemVaCorrelationId()
    {
        var id = Guid.CreateVersion7(ThoiDiem);

        var su = new MauIntegrationEvent(id, ThoiDiem, "corr-1");

        su.Id.ShouldBe(id);
        su.ThoiDiemTao.ShouldBe(ThoiDiem);
        su.CorrelationId.ShouldBe("corr-1");
    }

    [Fact]
    public void IntegrationEvent_IdRongHoacCorrelationRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new MauIntegrationEvent(Guid.Empty, ThoiDiem, "corr"));
        Should.Throw<ArgumentException>(() => new MauIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, " "));
    }

    [Fact]
    public void PagedResult_ThamSoHopLe_GiuDungBonThuocTinh()
    {
        var ketQua = new PagedResult<int>([1, 2, 3], 2, 20, 43);

        ketQua.DanhSach.ShouldBe([1, 2, 3]);
        ketQua.Page.ShouldBe(2);
        ketQua.PageSize.ShouldBe(20);
        ketQua.SoBanGhi.ShouldBe(43);
        typeof(PagedResult<int>).GetProperties().Select(p => p.Name)
            .ShouldBe(["DanhSach", "Page", "PageSize", "SoBanGhi"], ignoreOrder: true);
    }

    [Fact]
    public void PagedResult_TrangVuotSoTrang_DanhSachRongKhongNull()
    {
        var ketQua = new PagedResult<string>([], 99, 20, 5);

        ketQua.DanhSach.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 20, -1)]
    public void PagedResult_ThamSoSai_NemArgumentOutOfRangeException(int page, int pageSize, long soBanGhi)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new PagedResult<int>([], page, pageSize, soBanGhi));
    }

    [Fact]
    public void PagedResult_DanhSachNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new PagedResult<int>(null!, 1, 20, 0));
    }

    [Fact]
    public void LoaiChuThe_BaThanhVien_GanSoTuongMinh()
    {
        ((int)LoaiChuThe.NguoiDung).ShouldBe(1);
        ((int)LoaiChuThe.TaiKhoanDichVu).ShouldBe(2);
        ((int)LoaiChuThe.HeThong).ShouldBe(3);
        Enum.GetValues<LoaiChuThe>().Length.ShouldBe(3);
    }
}
