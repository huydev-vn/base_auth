using BaseAuth.Foundation.Infrastructure.Persistence;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

public sealed class DateTimeOffsetMicroConverterTests
{
    [Fact]
    public void LamTron_KhiCoTickLe_CatXuongMicroGiay()
    {
        var goc = new DateTimeOffset(2026, 11, 30, 10, 20, 30, TimeSpan.Zero).AddTicks(1234567);

        var ketQua = DateTimeOffsetMicroConverter.LamTron(goc);

        ketQua.UtcTicks.ShouldBe(goc.UtcTicks - (goc.UtcTicks % 10));
        (ketQua.UtcTicks % 10).ShouldBe(0);
        ketQua.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public void LamTron_KhiOffsetKhacKhong_DoiSangUtc()
    {
        var goc = new DateTimeOffset(2026, 11, 30, 17, 0, 0, TimeSpan.FromHours(7));

        var ketQua = DateTimeOffsetMicroConverter.LamTron(goc);

        ketQua.Offset.ShouldBe(TimeSpan.Zero);
        ketQua.UtcDateTime.ShouldBe(new DateTime(2026, 11, 30, 10, 0, 0, DateTimeKind.Utc));
    }
}
