using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// KTB-AT-01..05, 07, 08, 25, 38 (CSPROJ): doc <c>.csproj</c> that cua repo (phai sach) va dung ca vi pham tren du an thu (module chua co trong khung).
/// </summary>
public sealed class ThamChieuProjectTests
{
    private const string Fd = "BaseAuth.Foundation.Domain";
    private const string Fc = "BaseAuth.Foundation.Contracts";
    private const string Fa = "BaseAuth.Foundation.Application";
    private const string Fi = "BaseAuth.Foundation.Infrastructure";

    private static readonly IReadOnlyList<DuAnCsproj> DuAnThat = DuAnCsproj.DocToanBo();

    [Fact]
    public void Repo_KhiDocToanBoCsproj_CoNamProjectFoundationVaKhongViPhamLuatCsproj()
    {
        DuAnThat.Count(p => p.LaFoundation).ShouldBe(5);
        var viPham = ThamChieuProjectLuat.KiemTraAt01(DuAnThat)
            .Concat(ThamChieuProjectLuat.KiemTraAt02(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt03(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt04(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt05(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt07(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt08(DuAnThat))
            .Concat(ThamChieuProjectLuat.KiemTraAt38(DuAnThat))
            .ToList();

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void Domain_KhiThamChieuProjectKhac_ThatBai()
    {
        var duAn = new[] { DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Domain", [Fd, "BaseAuth.Modules.PhanQuyen.Domain"]) };

        ThamChieuProjectLuat.KiemTraAt01(duAn).ShouldHaveSingleItem().ShouldContain("BaseAuth.Modules.PhanQuyen.Domain");
        ThamChieuProjectLuat.KiemTraAt01([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Domain", [Fd])]).ShouldBeEmpty();
    }

    [Fact]
    public void Contracts_KhiThamChieuNgoaiFoundationContracts_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt02([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Contracts", [Fc, Fd])]).ShouldHaveSingleItem().ShouldContain(Fd);
        ThamChieuProjectLuat.KiemTraAt02([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Contracts", [Fc])]).ShouldBeEmpty();
    }

    [Fact]
    public void Application_KhiThamChieuDomainHoacInfrastructureCuaModuleKhac_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt03([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", ["BaseAuth.Modules.ToChuc.Domain", "BaseAuth.Modules.ToChuc.Contracts", Fa, "BaseAuth.Modules.PhanQuyen.Contracts"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt03([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", ["BaseAuth.Modules.PhanQuyen.Domain"])]).ShouldHaveSingleItem().ShouldContain("KTB-AT-03");
        ThamChieuProjectLuat.KiemTraAt03([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", [Fi])]).ShouldHaveSingleItem().ShouldContain(Fi);
    }

    [Fact]
    public void Infrastructure_KhiThamChieuApplicationCuaModuleKhac_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt04([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Infrastructure", ["BaseAuth.Modules.ToChuc.Application", Fi, "BaseAuth.Modules.PhanQuyen.Contracts"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt04([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Infrastructure", ["BaseAuth.Modules.PhanQuyen.Application"])]).ShouldHaveSingleItem().ShouldContain("KTB-AT-04");
    }

    [Fact]
    public void HostVaModule_KhiThamChieuInfrastructureHoacModuleKhac_ThatBai()
    {
        var duAn = new[]
        {
            DuAnCsproj.Mau("BaseAuth.Api", ["BaseAuth.Modules.ToChuc.Infrastructure"]),
            DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", ["BaseAuth.Modules.PhanQuyen.Contracts"]),
            DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Tests", ["BaseAuth.Modules.PhanQuyen.Infrastructure"]),
        };
        ThamChieuProjectLuat.KiemTraAt05(duAn).ShouldBeEmpty();

        ThamChieuProjectLuat.KiemTraAt05([DuAnCsproj.Mau("BaseAuth.Bff", ["BaseAuth.Modules.ToChuc.Infrastructure"])]).ShouldHaveSingleItem().ShouldContain("BaseAuth.Bff");
        ThamChieuProjectLuat.KiemTraAt05([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", ["BaseAuth.Modules.PhanQuyen.Domain"])]).ShouldHaveSingleItem().ShouldContain("PhanQuyen");
    }

    [Fact]
    public void Foundation_KhiThamChieuSaiHuongHoacModule_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt07([DuAnCsproj.Mau(Fd, [Fc])]).ShouldNotBeEmpty();
        ThamChieuProjectLuat.KiemTraAt07([DuAnCsproj.Mau(Fa, [Fi])]).ShouldNotBeEmpty();
        ThamChieuProjectLuat.KiemTraAt07([DuAnCsproj.Mau(Fi, ["BaseAuth.Modules.ToChuc.Domain"])]).ShouldNotBeEmpty();
        ThamChieuProjectLuat.KiemTraAt07([DuAnCsproj.Mau("BaseAuth.Foundation.Api", [Fd, Fc, Fa])]).ShouldBeEmpty();
    }

    [Fact]
    public void Domain_KhiCoPackageReference_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt08([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Domain", goi: ["Mediator.Abstractions"])]).ShouldHaveSingleItem().ShouldContain("KTB-AT-08");
        ThamChieuProjectLuat.KiemTraAt08([DuAnCsproj.Mau("BaseAuth.Modules.DinhDanh.Domain", goi: ["Microsoft.Extensions.Identity.Stores"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt08([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Domain", goi: ["Microsoft.Extensions.Identity.Stores"])]).ShouldNotBeEmpty();
    }

    [Fact]
    public void FoundationApplication_KhiCoGoiNgoaiDanhSachHoacEfCore_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt08([DuAnCsproj.Mau(Fa, goi: ["Microsoft.EntityFrameworkCore"])]).Count.ShouldBeGreaterThanOrEqualTo(2);
        ThamChieuProjectLuat.KiemTraAt08([DuAnCsproj.Mau(Fd, goi: ["FluentValidation"])]).ShouldHaveSingleItem();
    }

    [Theory]
    [InlineData("MediatR")]
    [InlineData("AutoMapper")]
    [InlineData("FluentAssertions")]
    [InlineData("Hangfire.Core")]
    [InlineData("Duende.IdentityServer")]
    [InlineData("Microsoft.EntityFrameworkCore.InMemory")]
    public void Goi_KhiCoGoiCamTrongProps_ThatBai(string goi)
    {
        ThamChieuProjectLuat.KiemTraAt25([], [goi, "Shouldly"]).ShouldHaveSingleItem().ShouldContain(goi);
        ThamChieuProjectLuat.KiemTraAt25([DuAnCsproj.Mau("BaseAuth.Api", goi: [goi])], []).ShouldHaveSingleItem().ShouldContain(goi);
    }

    [Fact]
    public void Goi_KhiPackageReferenceGhiVersion_ThatBai()
    {
        var xml = XDocument.Parse("<Project><ItemGroup><PackageReference Include=\"Shouldly\" Version=\"4.3.0\" /><PackageReference Include=\"xunit.v3\" /></ItemGroup></Project>");

        ThamChieuProjectLuat.KiemTraAt25([DuAnCsproj.TuXml("BaseAuth.Thu", xml)], []).ShouldHaveSingleItem().ShouldContain("Version 4.3.0");
    }

    [Fact]
    public void Repo_KhiDocDirectoryPackagesProps_KhongGoiCamVaKhongPackageReferenceCoVersion()
    {
        var props = XDocument.Load(Path.Combine(ThuMucRepo.Backend, "Directory.Packages.props"));
        var goi = props.Descendants().Where(e => e.Name.LocalName is "PackageVersion" or "GlobalPackageReference").Select(e => e.Attribute("Include")!.Value).ToList();

        goi.ShouldNotBeEmpty();
        ThamChieuProjectLuat.KiemTraAt25(DuAnThat, goi).ShouldBeEmpty();
    }

    [Fact]
    public void Application_KhiCoGoiCamHoacNgoaiTap_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", goi: ["Microsoft.EntityFrameworkCore", "Riok.Mapperly"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", goi: ["Npgsql"])]).ShouldHaveSingleItem();
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Application", goi: ["Quartz"])]).ShouldHaveSingleItem();
    }

    [Fact]
    public void Infrastructure_KhiOpenIddictQuartzNgoaiModuleChoPhep_ThatBai()
    {
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.DinhDanh.Infrastructure", goi: ["OpenIddict.EntityFrameworkCore", "Microsoft.AspNetCore.Identity.EntityFrameworkCore"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.TacVuNen.Infrastructure", goi: ["Quartz.Extensions.Hosting"])]).ShouldBeEmpty();
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Infrastructure", goi: ["OpenIddict.Core"])]).ShouldHaveSingleItem();
        ThamChieuProjectLuat.KiemTraAt38([DuAnCsproj.Mau("BaseAuth.Modules.ToChuc.Infrastructure", goi: ["Quartz"])]).ShouldHaveSingleItem();
    }
}
