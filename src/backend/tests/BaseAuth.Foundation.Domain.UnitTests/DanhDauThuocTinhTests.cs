using System.Reflection;
using BaseAuth.Foundation.Domain.Security;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Domain.UnitTests;

/// <summary>
/// <see cref="DuLieuCaNhanAttribute"/>, <see cref="BiMatAttribute"/> (CSDL-16, NK-08, NK-13; CH-54, CH-55): nam o <c>Foundation.Domain</c> de entity trong <c>M.Domain</c> (chi tham chieu
/// <c>Foundation.Domain</c>, KTB-PT-01) gan duoc; to hop nhay cam + khong che bi tu choi ngay khi tao attribute.
/// </summary>
public sealed class DanhDauThuocTinhTests
{
    /// <summary>Entity mo phong entity cua mot <c>M.Domain</c>: project test nay chi tham chieu <c>Foundation.Domain</c> va <c>Foundation.Contracts</c> nhu <c>M.Domain</c>.</summary>
    private sealed class HoSoMien
    {
        [DuLieuCaNhan(QuyTacChe.Email)]
        public string Email { get; init; } = string.Empty;

        [DuLieuCaNhan(QuyTacChe.NgaySinh, nhayCam: true)]
        public DateOnly? NgaySinh { get; init; }

        [BiMat]
        public string KeyDaBaoVe { get; init; } = string.Empty;
    }

    [Fact]
    public void Attribute_KhiGanTrenEntityCuaProjectChiThamChieuFoundationDomain_DocDuocQuaReflection()
    {
        typeof(DuLieuCaNhanAttribute).Assembly.GetName().Name.ShouldBe("BaseAuth.Foundation.Domain");
        typeof(BiMatAttribute).Assembly.ShouldBe(typeof(DuLieuCaNhanAttribute).Assembly);
        typeof(QuyTacChe).Assembly.ShouldBe(typeof(DuLieuCaNhanAttribute).Assembly);

        var email = typeof(HoSoMien).GetProperty(nameof(HoSoMien.Email))!.GetCustomAttribute<DuLieuCaNhanAttribute>()!;
        email.QuyTacChe.ShouldBe(QuyTacChe.Email);
        email.NhayCam.ShouldBeFalse();
        typeof(HoSoMien).GetProperty(nameof(HoSoMien.NgaySinh))!.GetCustomAttribute<DuLieuCaNhanAttribute>()!.NhayCam.ShouldBeTrue();
        typeof(HoSoMien).GetProperty(nameof(HoSoMien.KeyDaBaoVe))!.GetCustomAttribute<BiMatAttribute>().ShouldNotBeNull();
    }

    [Fact]
    public void DuLieuCaNhanAttribute_KhiGiaTriLaHoacNhayCamKhongChe_TuChoi()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new DuLieuCaNhanAttribute((QuyTacChe)99));
        Should.Throw<ArgumentException>(() => new DuLieuCaNhanAttribute(QuyTacChe.KhongChe, nhayCam: true));
        new DuLieuCaNhanAttribute(QuyTacChe.KhongChe).NhayCam.ShouldBeFalse();
        new DuLieuCaNhanAttribute(QuyTacChe.SoDienThoai, nhayCam: true).NhayCam.ShouldBeTrue();
    }

    [Theory]
    [InlineData(typeof(DuLieuCaNhanAttribute))]
    [InlineData(typeof(BiMatAttribute))]
    public void Attribute_KhiDocAttributeUsage_ChiGanThuocTinh(Type kieu)
    {
        kieu.GetCustomAttribute<AttributeUsageAttribute>()!.ValidOn.ShouldBe(AttributeTargets.Property);
    }
}
