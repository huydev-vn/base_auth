using BaseAuth.BuildingBlocks.Contracts;
using BaseAuth.BuildingBlocks.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Infrastructure.UnitTests;

public sealed class IntegrationEventRegistryTests
{
    private sealed record MauAIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    private sealed record MauBIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    [Fact]
    public void TimKieu_KhiDaDangKy_TraKieuTheoTenDayDu()
    {
        var soDangKy = new IntegrationEventRegistry([new ConsumerRegistration(typeof(MauAIntegrationEvent), typeof(object), "ModuleA")], []);

        soDangKy.TimKieu(typeof(MauAIntegrationEvent).FullName!).ShouldBe(typeof(MauAIntegrationEvent));
        soDangKy.TimKieu(typeof(MauBIntegrationEvent).FullName!).ShouldBeNull();
    }

    [Fact]
    public void LayDanhSachHandler_KhiNhieuHandlerMotEvent_GiuThuTuDangKy()
    {
        var mot = new ConsumerRegistration(typeof(MauAIntegrationEvent), typeof(string), "ModuleA");
        var hai = new ConsumerRegistration(typeof(MauAIntegrationEvent), typeof(int), "ModuleB");
        var soDangKy = new IntegrationEventRegistry([mot, hai], []);

        soDangKy.LayDanhSachHandler(typeof(MauAIntegrationEvent)).ShouldBe([mot, hai]);
        soDangKy.LayDanhSachHandler(typeof(MauBIntegrationEvent)).ShouldBeEmpty();
    }

    [Fact]
    public void TimKieu_KhiKhaiBaoKieuKhongCoHandler_NhanDienDuocVaKhongCoHandler()
    {
        var soDangKy = new IntegrationEventRegistry([], [new IntegrationEventRegistration(typeof(MauBIntegrationEvent))]);

        soDangKy.TimKieu(typeof(MauBIntegrationEvent).FullName!).ShouldBe(typeof(MauBIntegrationEvent));
        soDangKy.LayDanhSachHandler(typeof(MauBIntegrationEvent)).ShouldBeEmpty();
        soDangKy.TimKieu("Ten.Khong.Co.IntegrationEvent").ShouldBeNull();
    }
}
