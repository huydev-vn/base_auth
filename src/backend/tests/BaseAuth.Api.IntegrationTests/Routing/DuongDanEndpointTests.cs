using System.Net;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Nghiem thu <c>GD2-KT-02</c> cho DT-API-01, DT-API-03, DT-API-07, DT-API-09 (phia ma), KTB-AT-26: duyet <see cref="Microsoft.AspNetCore.Routing.EndpointDataSource"/> cua host Api that va cua may chu thu;
/// moi luat co mau hop le va it nhat mot mau vi pham phai bi bat (khong de luat "xanh" tren tap rong).
/// </summary>
public sealed class DuongDanEndpointTests
{
    private static readonly TuDienUrl TuDien = TuDienUrl.DaDoc;

    [Theory]
    [InlineData("/api/v1/phan-quyen/vai-tro")]
    [InlineData("/api/v1/nhat-ky/nhat-ky-kiem-toan/xuat")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{id}")]
    [InlineData("/api/v1/dinh-danh/tai-khoan/{id}/khoa")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}")]
    [InlineData("/api/v1/tac-vu-nen/tac-vu/{ma}/chay-ngay")]
    [InlineData("/api/v1/dinh-danh/cua-toi/doi-mat-khau")]
    [InlineData("/api/v1/dinh-danh/cua-toi/phien-dang-nhap")]
    [InlineData("/api/v1/dinh-danh/cua-toi/phien-dang-nhap/{id}/thu-hoi")]
    [InlineData("/api/v{version:apiVersion}/phan-quyen/vai-tro/{id:guid}")]
    [InlineData("/api/v{version}/phan-quyen/vai-tro")]
    [InlineData("/api/v12/to-chuc/don-vi")]
    public void RouteApi_KhiDungBayDangDtApi01_KhongViPham(string mau)
    {
        LuatDuongDan.KiemTraRouteApi(mau, TuDien, out var phanTich).ShouldBeEmpty();

        phanTich.ShouldNotBeNull();
    }

    [Theory]
    [InlineData("/api/v1/Phan-Quyen/vai-tro", "DT-API-01")]
    [InlineData("/api/v1/phan_quyen/vai-tro", "DT-API-01")]
    [InlineData("/api/v0/phan-quyen/vai-tro", "DT-API-01")]
    [InlineData("/api/phan-quyen/vai-tro", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{Id}", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{vai_tro_id}", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{id?}", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{**duongDan}", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{id}/quyen-han/{quyenHanId}", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}/khoa", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen", "DT-API-01")]
    [InlineData("/api/v1/phan-quyen/cua-toi", "DT-API-01")]
    [InlineData("/api/v1/kiem-thu/vai-tro", "tap M")]
    [InlineData("/api/v1/phan-quyen/chuc-nang-la", "Doan URL")]
    [InlineData("/api/v1/phan-quyen/nguoi-dung", "giao dien quan tri")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{id}/lam-cho-khoe", "dong tu chuan")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{quyenHanId}/quyen-han", "DT-API-03")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{donViId}/quyen-han", "DT-API-03")]
    [InlineData("/api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{vaiTroId}", "DT-API-03")]
    [InlineData("/api/v1/phan-quyen/vai-tro/cua-toi", "DT-API-10")]
    public void RouteApi_KhiSaiHinhDangHoacTenTrongTuDien_BatDungQuyTac(string mau, string dauHieuTrongLoi)
    {
        var loi = LuatDuongDan.KiemTraRouteApi(mau, TuDien, out _);

        loi.ShouldNotBeEmpty($"Route sai phai bi bat: {mau}");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Theory]
    [InlineData("/connect/authorize", false, false)]
    [InlineData("/connect/token", false, false)]
    [InlineData("/.well-known/openid-configuration", false, false)]
    [InlineData("/.well-known/jwks", false, false)]
    [InlineData("/health/live", false, false)]
    [InlineData("/health/ready", false, false)]
    [InlineData("/openapi/v1.json", false, false)]
    [InlineData("/openapi/{documentName}.json", false, false)]
    [InlineData("/scalar", true, false)]
    [InlineData("/scalar/{documentName?}", true, false)]
    [InlineData("/hubs/thong-bao", false, false)]
    [InlineData("/hubs/thong-bao/negotiate", false, false)]
    [InlineData("/bff/login", false, true)]
    [InlineData("/bff/session", false, true)]
    public void RouteNgoaiApi_KhiThuocTapDtApi07_KhongViPham(string mau, bool development, bool coBff)
    {
        LuatDuongDan.KiemTraRouteNgoaiApi(mau, TuDien, development, coBff).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("/scalar", false, false)]
    [InlineData("/bff/login", false, false)]
    [InlineData("/bff/xoa-het", false, true)]
    [InlineData("/hubs/khong-ton-tai", false, false)]
    [InlineData("/hubs/thong-bao/khac", false, false)]
    [InlineData("/connect/dang-ky", false, false)]
    [InlineData("/health", false, false)]
    [InlineData("/swagger", true, false)]
    [InlineData("/admin", true, true)]
    public void RouteNgoaiApi_KhiNgoaiTapDtApi07_BatViPham(string mau, bool development, bool coBff)
    {
        LuatDuongDan.KiemTraRouteNgoaiApi(mau, TuDien, development, coBff).ShouldHaveSingleItem().ShouldContain("DT-API-07");
    }

    [Fact]
    public void HostApi_KhiDuyetEndpointDataSource_MoiRouteHopLeDtApi01Va07VaTenVaTag()
    {
        var route = HostApiThat.LietKeRoute();

        route.ShouldNotBeEmpty("Host Api that phai co it nhat /health/live, /health/ready, /openapi/v1.json: neu rong la duyet sai nguon.");
        route.ShouldContain(r => string.Equals(r.Mau, "/health/live", StringComparison.Ordinal));
        var loi = new List<string>();
        foreach (var r in route)
        {
            loi.AddRange(r.LaApi
                ? [.. LuatDuongDan.KiemTraRouteApi(r.Mau, TuDien, out _), .. LuatRouteHost.KiemTraTenVaTag(r, TuDien)]
                : LuatDuongDan.KiemTraRouteNgoaiApi(r.Mau, TuDien, laDevelopment: true, coBff: false));
        }

        loi.AddRange(LuatRouteHost.KiemTraTenDuyNhat(route.Where(r => r.LaApi)));
        loi.ShouldBeEmpty();
    }

    [Fact]
    public async Task HostApiProduction_KhiDuyetEndpointDataSourceVaGoiScalarOpenApi_KhongMapVaTra404()
    {
        var ct = TestContext.Current.CancellationToken;

        // Doi chung Development: /scalar va /openapi co that, de test Production khong "xanh" vi duyet nham nguon.
        var routeDev = HostApiThat.LietKeRoute("Development");
        routeDev.ShouldContain(r => r.Mau.StartsWith("/scalar", StringComparison.Ordinal));
        routeDev.ShouldContain(r => r.Mau.StartsWith("/openapi", StringComparison.Ordinal));

        using var nhaMay = HostApiThat.TaoNhaMayMoiTruong("Production");
        var route = RouteThu.LietKe(nhaMay.Services.GetRequiredService<EndpointDataSource>());
        route.ShouldContain(r => string.Equals(r.Mau, "/health/live", StringComparison.Ordinal), "Phai duyet duoc host that (co /health/live).");
        route.ShouldNotContain(r => r.Mau.StartsWith("/scalar", StringComparison.Ordinal) || r.Mau.StartsWith("/openapi", StringComparison.Ordinal));
        route.Where(r => !r.LaApi).SelectMany(r => LuatDuongDan.KiemTraRouteNgoaiApi(r.Mau, TuDien, laDevelopment: false, coBff: false)).ShouldBeEmpty();
        route.Where(r => r.LaApi).SelectMany(r => LuatDuongDan.KiemTraRouteApi(r.Mau, TuDien, out _)).ShouldBeEmpty();

        using var client = nhaMay.CreateClient();
        foreach (var duongDan in new[] { "/scalar", "/scalar/v1", "/openapi/v1.json" })
        {
            using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), ct).ConfigureAwait(true);
            phanHoi.StatusCode.ShouldBe(HttpStatusCode.NotFound, duongDan);
        }
    }

    [Fact]
    public async Task MayChuThu_KhiDuyetEndpointDataSource_BatDuocMoiRouteViPhamTrongNhomKiemThu()
    {
        var (route, _) = await HostApiThat.LayTuMayChuThuAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

        var routeApi = route.Where(r => r.LaApi).ToList();
        routeApi.Count.ShouldBeGreaterThan(10, "May chu thu dang ky nhieu endpoint duoi /api/v1/kiem-thu/.");
        // Module thu "kiem-thu" khong thuoc tap M va nhieu route dung tham so ngoai DT-API-01 ({loai}): moi route thu deu phai bi DT-API-01 bat (chung minh luat thay duoc endpoint that, ke ca mau co rang buoc {id:guid}).
        var loiTheoRoute = routeApi.ToDictionary(r => $"{r.PhuongThuc} {r.Mau}", r => LuatDuongDan.KiemTraRouteApi(r.Mau, TuDien, out _), StringComparer.Ordinal);
        loiTheoRoute.Where(c => !c.Value.Any(l => l.StartsWith("DT-API-01", StringComparison.Ordinal))).Select(c => c.Key).ShouldBeEmpty();
        loiTheoRoute.Values.SelectMany(l => l).ShouldContain(l => l.Contains("module 'kiem-thu' khong thuoc tap M", StringComparison.Ordinal));

        route.Where(r => !r.LaApi).SelectMany(r => LuatDuongDan.KiemTraRouteNgoaiApi(r.Mau, TuDien, laDevelopment: true, coBff: false)).ShouldBeEmpty();
        var biMat = routeApi.Single(r => string.Equals(r.Ten, "BiMatThu", StringComparison.Ordinal));
        LuatRouteHost.KiemTraTenVaTag(biMat, TuDien).ShouldContain(l => l.Contains("tag KiemThu khong thuoc tap module M", StringComparison.Ordinal));
    }

    [Fact]
    public void TenVaTag_KhiThieuTenSaiTagSaiModuleHoacTrung_BatDungQuyTac()
    {
        var tot = new RouteThu("/api/v{version:apiVersion}/phan-quyen/vai-tro", "POST", "TaoVaiTro", ["PhanQuyen"], [], false, null, "PhanQuyen");
        LuatRouteHost.KiemTraTenVaTag(tot, TuDien).ShouldBeEmpty();

        LuatRouteHost.KiemTraTenVaTag(tot with { Ten = null }, TuDien).ShouldHaveSingleItem().ShouldContain("WithName");
        LuatRouteHost.KiemTraTenVaTag(tot with { Ten = "tao-vai-tro" }, TuDien).ShouldHaveSingleItem().ShouldContain("WithName");
        LuatRouteHost.KiemTraTenVaTag(tot with { Tag = [] }, TuDien).ShouldHaveSingleItem().ShouldContain("dung mot tag");
        LuatRouteHost.KiemTraTenVaTag(tot with { Tag = ["PhanQuyen", "ToChuc"] }, TuDien).ShouldHaveSingleItem().ShouldContain("dung mot tag");
        LuatRouteHost.KiemTraTenVaTag(tot with { Tag = ["KhongCoModule"] }, TuDien).ShouldHaveSingleItem().ShouldContain("khong thuoc tap module M");
        LuatRouteHost.KiemTraTenVaTag(tot with { Tag = ["ToChuc"] }, TuDien).ShouldHaveSingleItem().ShouldContain("khac module cua duong dan");
        LuatRouteHost.KiemTraTenVaTag(tot with { TenModule = "ToChuc" }, TuDien).ShouldHaveSingleItem().ShouldContain("metadata module");
        LuatRouteHost.KiemTraTenDuyNhat([tot, tot with { PhuongThuc = "PUT" }]).ShouldHaveSingleItem().ShouldContain("TaoVaiTro");
    }

    [Fact]
    public void Slice_KhiEndpointCuaSliceKhongCoRouteCungTen_BatKtbAt26()
    {
        var route = new[] { new RouteThu("/api/v1/phan-quyen/vai-tro", "POST", "TaoVaiTro", ["PhanQuyen"], [], false, null, "PhanQuyen") };

        LuatRouteHost.KiemTraSliceCoRoute(["TaoVaiTro"], route).ShouldBeEmpty();
        LuatRouteHost.KiemTraSliceCoRoute(["TaoVaiTro", "XoaVaiTro"], route).ShouldHaveSingleItem().ShouldContain("XoaVaiTro");
    }

    [Fact]
    public void HostApi_KhiModuleThatCoTrongSlnx_SliceNapDuocVaMoiEndpointCoRoute()
    {
        SliceTrongMa.LayModuleChuaNap().ShouldBeEmpty("Project module that co trong .slnx nhung assembly khong nap duoc vao BaseAuth.Api.IntegrationTests: them ProjectReference (hoac tham chieu qua host Api) de luat KTB-AT-26 va DT-QH-04 chay tren module that.");

        var route = HostApiThat.LietKeRoute();

        LuatRouteHost.KiemTraSliceCoRoute(SliceTrongMa.LaySlice(), route).ShouldBeEmpty();
    }
}
