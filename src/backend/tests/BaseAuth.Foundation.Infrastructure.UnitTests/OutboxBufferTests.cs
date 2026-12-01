using BaseAuth.BuildingBlocks.Contracts;
using BaseAuth.BuildingBlocks.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Infrastructure.UnitTests;

public sealed class OutboxBufferTests
{
    private static readonly DateTimeOffset ThoiDiem = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);

    private sealed record MauAIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    private sealed record MauBIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    [Fact]
    public void LayVaXoa_KhiLocTheoKieu_ChiLayEventThoaDieuKienVaGiuThuTu()
    {
        var boDem = new OutboxBuffer();
        var a1 = new MauAIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c1");
        var b = new MauBIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c2");
        var a2 = new MauAIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c3");
        boDem.Them(a1);
        boDem.Them(b);
        boDem.Them(a2);

        var lay = boDem.LayVaXoa(e => e is MauAIntegrationEvent);

        lay.ShouldBe([a1, a2]);
        boDem.SoLuong.ShouldBe(1);
        boDem.LayVaXoa(_ => true).ShouldBe([b]);
        boDem.SoLuong.ShouldBe(0);
    }

    [Fact]
    public void Them_KhiNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new OutboxBuffer().Them(null!));
    }
}
