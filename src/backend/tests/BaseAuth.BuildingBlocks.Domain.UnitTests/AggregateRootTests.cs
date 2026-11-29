using BaseAuth.BuildingBlocks.Domain;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

public sealed class AggregateRootTests
{
    private static readonly DateTimeOffset ThoiDiem = new(2026, 11, 30, 0, 0, 0, TimeSpan.Zero);

    private sealed record MauDaTaoDomainEvent(Guid Id, DateTimeOffset ThoiDiemTao, string Ten)
        : DomainEvent(Id, ThoiDiemTao);

    private sealed class MauAggregate : AggregateRoot<Guid>
    {
        private MauAggregate(Guid id)
            : base(id)
        {
        }

        public static MauAggregate Tao(Guid id, string ten, DateTimeOffset thoiDiem)
        {
            var aggregate = new MauAggregate(id);
            aggregate.TaoDomainEvent(new MauDaTaoDomainEvent(Guid.CreateVersion7(thoiDiem), thoiDiem, ten));
            return aggregate;
        }

        public void DangKyNull() => TaoDomainEvent(null!);
    }

    [Fact]
    public void Tao_GhiNhanDomainEvent_LayDuocQuaGiaoDienAggregateRoot()
    {
        IAggregateRoot aggregate = MauAggregate.Tao(Guid.CreateVersion7(ThoiDiem), "vai tro", ThoiDiem);

        var su = aggregate.DanhSachDomainEvent.ShouldHaveSingleItem();
        su.ShouldBeOfType<MauDaTaoDomainEvent>().Ten.ShouldBe("vai tro");
        su.ThoiDiemTao.ShouldBe(ThoiDiem);
    }

    [Fact]
    public void XoaDanhSachDomainEvent_SauKhiLay_DanhSachRong()
    {
        var aggregate = MauAggregate.Tao(Guid.CreateVersion7(ThoiDiem), "vai tro", ThoiDiem);

        aggregate.XoaDanhSachDomainEvent();

        aggregate.DanhSachDomainEvent.ShouldBeEmpty();
    }

    [Fact]
    public void DanhSachDomainEvent_KhongChoSuaTuBenNgoai()
    {
        var aggregate = MauAggregate.Tao(Guid.CreateVersion7(ThoiDiem), "vai tro", ThoiDiem);

        (aggregate.DanhSachDomainEvent is ICollection<DomainEvent> ghiDuoc && !ghiDuoc.IsReadOnly).ShouldBeFalse();
    }

    [Fact]
    public void TaoDomainEvent_Null_NemArgumentNullException()
    {
        var aggregate = MauAggregate.Tao(Guid.CreateVersion7(ThoiDiem), "vai tro", ThoiDiem);

        Should.Throw<ArgumentNullException>(aggregate.DangKyNull);
    }

    [Fact]
    public void DomainEvent_IdRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new MauDaTaoDomainEvent(Guid.Empty, ThoiDiem, "x"));
    }

    [Fact]
    public void Entity_AggregateKeThuaEntity_SoSanhTheoId()
    {
        var id = Guid.CreateVersion7(ThoiDiem);

        MauAggregate.Tao(id, "a", ThoiDiem).ShouldBe(MauAggregate.Tao(id, "b", ThoiDiem));
    }
}
