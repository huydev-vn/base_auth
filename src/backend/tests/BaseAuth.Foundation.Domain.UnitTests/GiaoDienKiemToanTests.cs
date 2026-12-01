using BaseAuth.Foundation.Domain.Auditing;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

public sealed class GiaoDienKiemToanTests
{
    [Fact]
    public void GiaoDien_CotKiemToanVaXoaMem_CoDungTenThanhVien()
    {
        TenThanhVien<IKiemToanTao>().ShouldBe(["TaoBoiId", "ThoiDiemTao"], ignoreOrder: true);
        TenThanhVien<IKiemToanCapNhat>().ShouldBe(["CapNhatBoiId", "ThoiDiemCapNhat"], ignoreOrder: true);
        TenThanhVien<IXoaMem>().ShouldBe(["DaXoa", "ThoiDiemXoa", "XoaBoiId"], ignoreOrder: true);
        TenThanhVien<IConcurrencyToken>().ShouldBe(["ConcurrencyToken"]);
    }

    [Fact]
    public void GiaoDien_ChiCoGetter_DeHaTangDienQuaEntry()
    {
        typeof(IKiemToanTao).GetProperties().ShouldAllBe(p => p.CanRead && !p.CanWrite);
        typeof(IKiemToanCapNhat).GetProperties().ShouldAllBe(p => p.CanRead && !p.CanWrite);
        typeof(IXoaMem).GetProperties().ShouldAllBe(p => p.CanRead && !p.CanWrite);
        typeof(IConcurrencyToken).GetProperties().ShouldAllBe(p => p.CanRead && !p.CanWrite);
    }

    private static string[] TenThanhVien<T>() => [.. typeof(T).GetProperties().Select(p => p.Name)];
}
