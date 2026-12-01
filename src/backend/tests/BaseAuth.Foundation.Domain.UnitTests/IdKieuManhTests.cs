using BaseAuth.Foundation.Domain.Entities;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

/// <summary>Kiem chung ADR-0021: Id kieu manh la UUID v7, nibble phien ban 7, bien the RFC 9562, 48 bit dau la mili giay Unix.</summary>
public sealed class IdKieuManhTests
{
    private static readonly DateTimeOffset ThoiDiem = new(2026, 11, 30, 1, 2, 3, 456, TimeSpan.Zero);

    private readonly record struct MauId(Guid GiaTri) : IIdKieuManh<MauId>
    {
        public static MauId Tao(Guid giaTri) => new(giaTri);
    }

    [Fact]
    public void TaoMoi_SinhUuidV7TheoThoiDiem()
    {
        var id = IdKieuManh.TaoMoi<MauId>(ThoiDiem);
        var byteId = id.GiaTri.ToByteArray(bigEndian: true);

        ((byteId[6] >> 4) & 0x0F).ShouldBe(7);
        ((byteId[8] >> 6) & 0x03).ShouldBe(2);
        var mili = byteId.Take(6).Aggregate(0L, (tong, b) => (tong << 8) | b);
        mili.ShouldBe(ThoiDiem.ToUnixTimeMilliseconds());
    }

    [Fact]
    public void TaoMoi_HaiLanCungThoiDiem_KhacNhau()
    {
        IdKieuManh.TaoMoi<MauId>(ThoiDiem).ShouldNotBe(IdKieuManh.TaoMoi<MauId>(ThoiDiem));
    }

    [Fact]
    public void Tao_TuGuid_GiuNguyenGiaTri()
    {
        var guid = Guid.CreateVersion7(ThoiDiem);

        MauId.Tao(guid).GiaTri.ShouldBe(guid);
        ((IIdKieuManh)MauId.Tao(guid)).GiaTri.ShouldBe(guid);
    }
}
