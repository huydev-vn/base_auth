using ArchUnitNET.Domain;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// KTB-AT-06, 07, 08, 09, 15, 17, 21, 22, 29, 36, 39, 42 (ARCH): ArchUnitNET tren assembly Foundation that va tren module thu bien dich bang Roslyn.
/// Moi luat co mot ca vi pham phai bi bat, thong bao nen ma luat, kieu vi pham va phu thuoc gay loi.
/// </summary>
public sealed class PhuThuocKieuTests
{
    private static readonly Architecture KienTrucFoundation = PhuThuocKieuLuat.Nap(Assemblies.Foundation);

    [Fact]
    public void Foundation_KhiDuyetArchUnit_KhongViPhamLuatPhuThuocKieu()
    {
        var viPham = PhuThuocKieuLuat.KiemTraAt06(KienTrucFoundation, [])
            .Concat(PhuThuocKieuLuat.KiemTraAt07(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt08(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt09(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt15(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt17(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt21(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt22(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt29(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt36(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt39(KienTrucFoundation))
            .Concat(PhuThuocKieuLuat.KiemTraAt42(KienTrucFoundation))
            .ToList();

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void ModuleThuDung_KhiApDungMoiLuatArchUnit_KhongViPham()
    {
        var kienTruc = NapThu("ArchModuleThuDung");

        PhuThuocKieuLuat.KiemTraAt06(kienTruc, ["ToChuc"]).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt08(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt09(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt15(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt17(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt21(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt22(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt29(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt36(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt39(kienTruc).ShouldBeEmpty();
    }

    [Fact]
    public void Module_KhiPhuThuocDomainCuaModuleKhac_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt06",
            "namespace BaseAuth.Modules.PhanQuyen.Domain { public sealed class VaiTroThu { } } namespace BaseAuth.Modules.ToChuc.Domain { public sealed class DonViSaiThu { public BaseAuth.Modules.PhanQuyen.Domain.VaiTroThu VaiTro { get; } = new(); } }");

        PhuThuocKieuLuat.KiemTraAt06(kienTruc, ["ToChuc"]).ShouldContain(v => v.Contains("KTB-AT-06", StringComparison.Ordinal) && v.Contains("DonViSaiThu", StringComparison.Ordinal) && v.Contains("VaiTroThu", StringComparison.Ordinal));
    }

    [Fact]
    public void Foundation_KhiPhuThuocNamespaceModule_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt07",
            "namespace BaseAuth.Modules.ToChuc.Domain { public sealed class MauThu { } } namespace BaseAuth.Foundation.Application.Thu { public sealed class FoundationSaiThu { public BaseAuth.Modules.ToChuc.Domain.MauThu Mau { get; } = new(); } }");

        PhuThuocKieuLuat.KiemTraAt07(kienTruc).ShouldContain(v => v.Contains("KTB-AT-07", StringComparison.Ordinal) && v.Contains("FoundationSaiThu", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public System.TimeProvider Gio { get; } = System.TimeProvider.System;", "TimeProvider")]
    [InlineData("public Microsoft.Extensions.Logging.ILogger? Log { get; set; }", "ILogger")]
    [InlineData("public Mediator.IMediator? Mediator { get; set; }", "IMediator")]
    public void Domain_KhiPhuThuocThuVien_ThatBai(string thanhVien, string phuThuoc)
    {
        var kienTruc = NapThu($"ArchAt08{phuThuoc}", $"namespace BaseAuth.Modules.ToChuc.Domain {{ public sealed class DomainSaiThu {{ {thanhVien} }} }}");

        PhuThuocKieuLuat.KiemTraAt08(kienTruc).ShouldContain(v => v.Contains("KTB-AT-08", StringComparison.Ordinal) && v.Contains("DomainSaiThu", StringComparison.Ordinal) && v.Contains(phuThuoc, StringComparison.Ordinal));
    }

    [Fact]
    public void Application_KhiKieuKhongPhaiEndpointPhuThuocAspNetCore_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt09",
            """
            namespace BaseAuth.Modules.ToChuc.Application.Features.TaoThu
            {
                public sealed class TaoThuHandler { public Microsoft.AspNetCore.Http.HttpContext? Ngu { get; set; } }
                public static class TaoThuEndpoint { public static void MapTaoThuEndpoint(Microsoft.AspNetCore.Http.HttpContext? ngu) { } }
            }
            """);

        var viPham = PhuThuocKieuLuat.KiemTraAt09(kienTruc);

        viPham.ShouldContain(v => v.Contains("KTB-AT-09", StringComparison.Ordinal) && v.Contains("TaoThuHandler", StringComparison.Ordinal));
        viPham.ShouldNotContain(v => v.Contains("TaoThuEndpoint", StringComparison.Ordinal));
    }

    [Fact]
    public void Slice_KhiPhuThuocSliceKhac_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt15",
            """
            namespace BaseAuth.Modules.ToChuc.Application.Features.TaoA { public sealed class TaoAHelper { public BaseAuth.Modules.ToChuc.Application.Features.TaoB.TaoBThu? Thu { get; set; } } }
            namespace BaseAuth.Modules.ToChuc.Application.Features.TaoB { public sealed class TaoBThu { } }
            """);

        PhuThuocKieuLuat.KiemTraAt15(kienTruc).ShouldNotBeEmpty();
    }

    [Fact]
    public void Handler_KhiPhuThuocMediator_ThatBai()
    {
        var kienTruc = NapThu("ArchAt17", "namespace BaseAuth.Modules.ToChuc.Application { public sealed class SaiThuHandler(Mediator.IMediator mediator) { public Mediator.IMediator M { get; } = mediator; } }");

        PhuThuocKieuLuat.KiemTraAt17(kienTruc).ShouldContain(v => v.Contains("KTB-AT-17", StringComparison.Ordinal) && v.Contains("SaiThuHandler", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public System.Net.Http.HttpClient? Khach { get; set; }")]
    [InlineData("public BaseAuth.Modules.ToChuc.Infrastructure.HaTangThu? HaTang { get; set; }")]
    public void HandlerDomainEvent_KhiPhuThuocHttpHoacInfrastructure_ThatBai(string thanhVien)
    {
        var kienTruc = NapThu(
            $"ArchAt21{Math.Abs(thanhVien.GetHashCode(StringComparison.Ordinal))}",
            $$"""
            namespace BaseAuth.Modules.ToChuc.Infrastructure { public sealed class HaTangThu { } }
            namespace BaseAuth.Modules.ToChuc.Application
            {
                public sealed class SuKienSaiThuHandler : BaseAuth.Foundation.Application.Messaging.IDomainEventConsumer<BaseAuth.Modules.ToChuc.Domain.DonViDaTaoDomainEvent>
                {
                    {{thanhVien}}
                    public ValueTask Handle(BaseAuth.Modules.ToChuc.Domain.DonViDaTaoDomainEvent suKien, CancellationToken cancellationToken) => default;
                }
            }
            """);

        PhuThuocKieuLuat.KiemTraAt21(kienTruc).ShouldContain(v => v.Contains("KTB-AT-21", StringComparison.Ordinal) && v.Contains("SuKienSaiThuHandler", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public System.Security.Claims.ClaimsPrincipal? Nguoi { get; set; }", "ClaimsPrincipal")]
    [InlineData("public Microsoft.AspNetCore.Http.HttpContext? Ngu { get; set; }", "HttpContext")]
    [InlineData("public Microsoft.AspNetCore.Http.IHttpContextAccessor? Truy { get; set; }", "IHttpContextAccessor")]
    public void Application_KhiPhuThuocClaimsPrincipalHoacHttpContext_ThatBai(string thanhVien, string phuThuoc)
    {
        var kienTruc = NapThu($"ArchAt29{phuThuoc}", $"namespace BaseAuth.Modules.ToChuc.Application {{ public sealed class ApplicationSaiThu {{ {thanhVien} }} }}");

        PhuThuocKieuLuat.KiemTraAt29(kienTruc).ShouldContain(v => v.Contains("KTB-AT-29", StringComparison.Ordinal) && v.Contains("ApplicationSaiThu", StringComparison.Ordinal) && v.Contains(phuThuoc, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("Microsoft.AspNetCore.Http.TypedResults.Problem(\"loi\");")]
    [InlineData("Microsoft.AspNetCore.Http.Results.Problem(\"loi\");")]
    [InlineData("Microsoft.AspNetCore.Http.TypedResults.StatusCode(500);")]
    [InlineData("Microsoft.AspNetCore.Http.Results.ValidationProblem(new Dictionary<string, string[]>());")]
    public void Endpoint_KhiGoiTypedResultsProblem_ThatBai(string loiGoi)
    {
        var kienTruc = NapThu($"ArchAt36{Math.Abs(loiGoi.GetHashCode(StringComparison.Ordinal))}", $"namespace BaseAuth.Modules.ToChuc.Application.Features.SaiThu {{ public static class SaiThuEndpoint {{ public static void MapSaiThuEndpoint(object b) {{ {loiGoi} }} }} }}");

        PhuThuocKieuLuat.KiemTraAt36(kienTruc).ShouldContain(v => v.Contains("KTB-AT-36", StringComparison.Ordinal) && v.Contains("SaiThuEndpoint", StringComparison.Ordinal));
    }

    [Fact]
    public void LoiMien_KhiTaoNgoaiKieuLoiMiensHoacErrors_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt22",
            """
            using BaseAuth.Foundation.Domain.Results;
            namespace BaseAuth.Modules.ToChuc.Domain
            {
                public static class DonViLoiMiens { public static readonly LoiMien MaDaTonTai = new("ToChuc.DonVi.MaDaTonTai", "x", LoaiLoi.XungDot); }
                public static class VaiTroErrors { public static readonly LoiMien MaDaTonTai = new("ToChuc.VaiTro.MaDaTonTai", "x", LoaiLoi.XungDot); }
                public sealed class DonViSaiThu { public LoiMien Tao() => new("ToChuc.DonVi.Sai", "x", LoaiLoi.XungDot); }
            }
            """);

        var viPham = PhuThuocKieuLuat.KiemTraAt22(kienTruc);

        viPham.ShouldContain(v => v.Contains("KTB-AT-22", StringComparison.Ordinal) && v.Contains("DonViSaiThu", StringComparison.Ordinal));
        viPham.ShouldNotContain(v => v.Contains("DonViLoiMiens", StringComparison.Ordinal) || v.Contains("VaiTroErrors", StringComparison.Ordinal));
    }

    [Fact]
    public void Domain_KhiPhuThuocHttpStatusCode_ThatBai()
    {
        var kienTruc = NapThu("ArchAt39", "namespace BaseAuth.Modules.ToChuc.Domain { public sealed class LoiSaiThu { public System.Net.HttpStatusCode Ma { get; set; } } }");

        PhuThuocKieuLuat.KiemTraAt39(kienTruc).ShouldContain(v => v.Contains("KTB-AT-39", StringComparison.Ordinal) && v.Contains("LoiSaiThu", StringComparison.Ordinal));
    }

    [Fact]
    public void Foundation_KhiKeThuaEntityTrongInfrastructure_ThatBai()
    {
        var kienTruc = NapThu(
            "ArchAt42",
            """
            using BaseAuth.Foundation.Domain.Entities;
            namespace BaseAuth.Foundation.Infrastructure.Thu
            {
                public readonly record struct ThuId(Guid GiaTri) : IIdKieuManh<ThuId> { public static ThuId Tao(Guid giaTri) => new(giaTri); }
                public sealed class InfraSaiThu(ThuId id) : Entity<ThuId>(id) { }
            }
            """);

        PhuThuocKieuLuat.KiemTraAt42(kienTruc).ShouldContain(v => v.Contains("KTB-AT-42", StringComparison.Ordinal) && v.Contains("InfraSaiThu", StringComparison.Ordinal));
    }

    private static Architecture NapThu(string ten, params string[] nguonThem)
    {
        var assembly = ModuleThu.BienDich(ten, [.. MauModuleThu.ToanBo, .. nguonThem]);
        return PhuThuocKieuLuat.Nap([assembly, .. Assemblies.Foundation, .. Assemblies.ThamChieuModuleThu.Take(2)]);
    }
}
