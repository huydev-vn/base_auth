using System.Reflection;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Contracts;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

/// <summary>Hinh dang abstraction cua Foundation.Application theo KTB-GT-08, KTB-HOST-01, KTB-OB-01, DT-TRON-07.</summary>
public sealed class HinhDangPortTests
{
    private const BindingFlags ThanhVienCongKhai = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    [Fact]
    public void IChuTheHienTai_KhiLietKeThanhVien_ChiCoNamThanhVienTheoDtTron07()
    {
        Ten(typeof(IChuTheHienTai)).ShouldBe(["ChuTheId", "LaXuLyHeThong", "LoaiChuThe", "NguoiDungId", "CoQuyenHan"], ignoreOrder: true);
        typeof(IChuTheHienTai).GetProperty(nameof(IChuTheHienTai.LoaiChuThe))!.PropertyType.ShouldBe(typeof(LoaiChuThe));
        typeof(IChuTheHienTai).GetProperty(nameof(IChuTheHienTai.NguoiDungId))!.PropertyType.ShouldBe(typeof(Guid?));
    }

    [Fact]
    public void IModule_KhiLietKeThanhVien_ChiCoBaThanhVien()
    {
        Ten(typeof(IModule)).ShouldBe(["Ten", "TenSchema", "KieuQuyenHan"], ignoreOrder: true);
    }

    [Fact]
    public void BaPortKtbGt08_KhiLietKe_MoiPortMotPhuongThucBatDongBoCoCancellationTokenCuoi()
    {
        foreach (var port in new[] { typeof(IQuyenHanProvider), typeof(IPhamViDuLieuProvider), typeof(ISuKienAnNinhService) })
        {
            var phuongThuc = port.GetMethods(ThanhVienCongKhai).ShouldHaveSingleItem();
            phuongThuc.Name.ShouldEndWith("Async");
            phuongThuc.GetParameters().Last().ParameterType.ShouldBe(typeof(CancellationToken));
            phuongThuc.GetParameters().Last().Name.ShouldBe("cancellationToken");
        }
    }

    [Fact]
    public void ISignatureService_KhiLietKe_HaiPhuongThucBatDongBoCoCancellationTokenCuoi()
    {
        Ten(typeof(ISignatureService)).ShouldBe(["TaoSignatureAsync", "LaSignatureHopLeAsync"], ignoreOrder: true);
        foreach (var phuongThuc in typeof(ISignatureService).GetMethods(ThanhVienCongKhai))
        {
            phuongThuc.GetParameters()[0].ParameterType.ShouldBe(typeof(Stream));
            phuongThuc.GetParameters().Last().ParameterType.ShouldBe(typeof(CancellationToken));
        }
    }

    [Fact]
    public void DuLieuCaNhanAttribute_KhiTao_GiuQuyTacCheMacDinhKhongNhayCamVaTuChoiGiaTriLa()
    {
        var danhDau = new DuLieuCaNhanAttribute(QuyTacChe.Email);

        danhDau.QuyTacChe.ShouldBe(QuyTacChe.Email);
        danhDau.NhayCam.ShouldBeFalse();
        new DuLieuCaNhanAttribute(QuyTacChe.SoDienThoai) { NhayCam = true }.NhayCam.ShouldBeTrue();
        Should.Throw<ArgumentOutOfRangeException>(() => new DuLieuCaNhanAttribute((QuyTacChe)99));
        typeof(DuLieuCaNhanAttribute).GetCustomAttribute<AttributeUsageAttribute>()!.ValidOn.ShouldBe(AttributeTargets.Property);
    }

    [Fact]
    public void IOutboxService_KhiLietKe_ChiCoGuiDongBoRangBuocIntegrationEvent()
    {
        var phuongThuc = typeof(IOutboxService).GetMethods(ThanhVienCongKhai).ShouldHaveSingleItem();

        phuongThuc.Name.ShouldBe("Gui");
        phuongThuc.ReturnType.ShouldBe(typeof(void));
        phuongThuc.GetGenericArguments().ShouldHaveSingleItem()
            .GetGenericParameterConstraints().ShouldContain(typeof(IntegrationEvent));
    }

    [Fact]
    public void IIntegrationEventConsumer_KhiLietKe_NghichBienTheoKieuEventVaRangBuocIntegrationEvent()
    {
        var kieu = typeof(IIntegrationEventConsumer<>);
        var thamSo = kieu.GetGenericArguments().ShouldHaveSingleItem();

        thamSo.GenericParameterAttributes.HasFlag(GenericParameterAttributes.Contravariant).ShouldBeTrue();
        thamSo.GetGenericParameterConstraints().ShouldContain(typeof(IntegrationEvent));
        kieu.GetMethods(ThanhVienCongKhai).ShouldHaveSingleItem().Name.ShouldBe("Handle");
    }

    private static string[] Ten(Type kieu) =>
        [.. kieu.GetMembers(ThanhVienCongKhai).Where(m => m.MemberType is MemberTypes.Property or MemberTypes.Method)
            .Where(m => !m.Name.StartsWith("get_", StringComparison.Ordinal)).Select(m => m.Name)];
}
