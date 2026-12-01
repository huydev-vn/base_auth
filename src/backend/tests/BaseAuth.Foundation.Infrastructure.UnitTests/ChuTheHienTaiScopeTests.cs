using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Infrastructure.Auditing;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

/// <summary>KTB-GT-04: scope chua dat chu the thi dong khi loi; scope xu ly he thong do Foundation dat.</summary>
public sealed class ChuTheHienTaiScopeTests
{
    [Fact]
    public void DocChuThe_KhiChuaDat_NemInvalidOperationException()
    {
        var chuThe = new ChuTheHienTaiScope();

        chuThe.DaDatChuThe.ShouldBeFalse();
        Should.Throw<InvalidOperationException>(() => chuThe.ChuTheId);
        Should.Throw<InvalidOperationException>(() => chuThe.LoaiChuThe);
        Should.Throw<InvalidOperationException>(() => chuThe.LaXuLyHeThong);
        Should.Throw<InvalidOperationException>(() => chuThe.CoQuyenHan("PhanQuyen.VaiTro.Xem"));
    }

    [Fact]
    public void DatXuLyHeThong_KhiGoi_ChuTheLaHeThongVoiHangUuidCoDinhVaCoXuLyHeThong()
    {
        var chuThe = new ChuTheHienTaiScope();

        chuThe.DatXuLyHeThong();

        chuThe.DaDatChuThe.ShouldBeTrue();
        chuThe.ChuTheId.ShouldBe(ChuTheHeThong.Id);
        chuThe.ChuTheId.ShouldNotBe(Guid.Empty);
        chuThe.LoaiChuThe.ShouldBe(LoaiChuThe.HeThong);
        chuThe.NguoiDungId.ShouldBeNull();
        chuThe.LaXuLyHeThong.ShouldBeTrue();
        chuThe.CoQuyenHan("PhanQuyen.VaiTro.Xem").ShouldBeFalse("He thong khong giu quyen hanh cu the; pham vi toan he thong di qua LaXuLyHeThong.");
    }

    [Fact]
    public void ChuTheHeThongId_KhiKiemTra_LaUuidV7KhacToanSoKhong()
    {
        var bytes = ChuTheHeThong.Id.ToByteArray(bigEndian: true);

        (bytes[6] >> 4).ShouldBe(7);
        ChuTheHeThong.Id.ShouldNotBe(Guid.Empty);
    }
}
