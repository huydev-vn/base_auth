using BaseAuth.Foundation.Domain.Entities;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

public sealed class EntityTests
{
    private readonly record struct MauId(Guid GiaTri) : IIdKieuManh;

    private sealed class MauEntity : Entity<MauId>
    {
        public MauEntity(MauId id)
            : base(id)
        {
        }
    }

    private sealed class MauEntityKhac : Entity<MauId>
    {
        public MauEntityKhac(MauId id)
            : base(id)
        {
        }
    }

    private static MauId TaoId(DateTimeOffset thoiDiem) => new(Guid.CreateVersion7(thoiDiem));

    [Fact]
    public void SoSanh_CungKieuCungId_BangNhau()
    {
        var id = TaoId(new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero));
        var a = new MauEntity(id);
        var b = new MauEntity(id);

        a.Equals(b).ShouldBeTrue();
        (a == b).ShouldBeTrue();
        (a != b).ShouldBeFalse();
        a.GetHashCode().ShouldBe(b.GetHashCode());
    }

    [Fact]
    public void SoSanh_KhacId_KhongBangNhau()
    {
        var a = new MauEntity(new MauId(Guid.Parse("00000000-0000-7000-8000-000000000001")));
        var b = new MauEntity(new MauId(Guid.Parse("00000000-0000-7000-8000-000000000002")));

        (a == b).ShouldBeFalse();
    }

    [Fact]
    public void SoSanh_KhacKieuCungId_KhongBangNhau()
    {
        var id = new MauId(Guid.Parse("00000000-0000-7000-8000-000000000001"));

        new MauEntity(id).Equals(new MauEntityKhac(id)).ShouldBeFalse();
    }

    [Fact]
    public void SoSanh_VoiNull_KhongBangNhau()
    {
        var a = new MauEntity(new MauId(Guid.Parse("00000000-0000-7000-8000-000000000001")));
        MauEntity? khong = null;

        a.Equals(null).ShouldBeFalse();
        (a == khong).ShouldBeFalse();
        (khong == null).ShouldBeTrue();
    }

    [Fact]
    public void Tao_IdMacDinh_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => new MauEntity(default));
    }

    [Fact]
    public void Tao_IdSinhTuUuidV7_GiuNguyenId()
    {
        var id = TaoId(new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero));

        new MauEntity(id).Id.ShouldBe(id);
        ((id.GiaTri.ToByteArray(bigEndian: true)[6] >> 4) & 0x0F).ShouldBe(7);
    }

    private sealed class MauEntityCon : Entity<MauId>
    {
        public MauEntityCon(MauId id)
            : base(id)
        {
        }
    }

    [Fact]
    public void SoSanh_LopConKeThua_KhacKieuKhongBangNhauDuCungId()
    {
        var id = new MauId(Guid.Parse("00000000-0000-7000-8000-000000000001"));

        new MauEntity(id).Equals(new MauEntityCon(id)).ShouldBeFalse();
        new MauEntityCon(id).Equals(new MauEntityCon(id)).ShouldBeTrue();
    }

    [Fact]
    public void Id_KhongCoSetterCongKhaiVaKhongInitKeThua()
    {
        var thuocTinh = typeof(Entity<MauId>).GetProperty(nameof(Entity<MauId>.Id))!;

        thuocTinh.SetMethod.ShouldBeNull();
    }
}
