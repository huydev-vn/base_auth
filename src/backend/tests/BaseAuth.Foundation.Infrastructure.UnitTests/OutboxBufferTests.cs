using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure.Outbox;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

public sealed class OutboxBufferTests
{
    private static readonly DateTimeOffset ThoiDiem = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);

    private sealed record MauAIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    private sealed record MauBIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    [Fact]
    public void LayDanhSachVaGo_KhiLocTheoKieu_ChiLayEventThoaDieuKienVaGiuThuTu()
    {
        var boDem = new OutboxBuffer();
        var a1 = new MauAIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c1");
        var b = new MauBIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c2");
        var a2 = new MauAIntegrationEvent(Guid.CreateVersion7(ThoiDiem), ThoiDiem, "c3");
        boDem.Them(a1);
        boDem.Them(b);
        boDem.Them(a2);

        var lay = boDem.LayDanhSach(e => e is MauAIntegrationEvent);

        lay.ShouldBe([a1, a2]);
        boDem.SoLuong.ShouldBe(3, "Lay danh sach khong go khoi bo dem.");
        boDem.Go(lay);
        boDem.SoLuong.ShouldBe(1);
        boDem.LayDanhSach(_ => true).ShouldBe([b]);
        boDem.Go([b]);
        boDem.SoLuong.ShouldBe(0);
    }

    [Fact]
    public void Them_KhiNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => new OutboxBuffer().Them(null!));
    }
}
