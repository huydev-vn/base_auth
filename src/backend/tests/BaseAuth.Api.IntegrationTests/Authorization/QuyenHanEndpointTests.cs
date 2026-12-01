using BaseAuth.Api.IntegrationTests.Versioning;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests.Authorization;

/// <summary>
/// Nghiem thu <c>GD2-KT-02</c> cho DT-QH-04 (BM-TQ-01, API-12): duyet <see cref="Microsoft.AspNetCore.Routing.EndpointDataSource"/>; route nghiep vu dung mot policy permission code co trong hang <c>*QuyenHan</c>,
/// route <c>cua-toi</c> chi xac thuc, <c>AllowAnonymous</c> chi o danh sach dong kem rate limiting ten rieng. Moi luat co mau hop le va mau vi pham phai bi bat.
/// </summary>
public sealed class QuyenHanEndpointTests
{
    private const string MauRoute = "/api/v{version:apiVersion}/phan-quyen/vai-tro";

    private static readonly TuDienUrl TuDien = TuDienUrl.DaDoc;

    private static readonly HashSet<string> TapMa = new(StringComparer.Ordinal) { "PhanQuyen.VaiTro.Tao", "PhanQuyen.VaiTro.Xem" };

    private static readonly HashSet<string> AnDanhChoPhep = new(StringComparer.Ordinal) { "/api/v1/dinh-danh/dang-nhap" };

    private static RouteThu Route(string mau, string? ten, string tag, ChinhSachThu[] chinhSach, bool anDanh = false, string? rateLimit = null, string module = "PhanQuyen") =>
        new(mau, "POST", ten, [tag], chinhSach, anDanh, rateLimit, module);

    private static List<string> Kiem(RouteThu route) => [.. LuatQuyenHan.KiemTraRouteApi(route, TuDien, TapMa, AnDanhChoPhep)];

    [Fact]
    public void RouteNghiepVu_KhiDungMotPermissionCoTrongHang_KhongViPham()
    {
        Kiem(Route(MauRoute, "TaoVaiTro", "PhanQuyen", [new ChinhSachThu("PhanQuyen.VaiTro.Tao", null)])).ShouldBeEmpty();
    }

    [Fact]
    public void RouteCuaToi_KhiChiYeuCauXacThucKhongPermission_KhongViPham()
    {
        var route = Route("/api/v{version:apiVersion}/dinh-danh/cua-toi/phien-dang-nhap", "LayDanhSachPhienDangNhapCuaToi", "DinhDanh", [new ChinhSachThu(null, null)], module: "DinhDanh");

        Kiem(route).ShouldBeEmpty();
    }

    [Fact]
    public void RouteAnDanh_KhiCoTrongLopHangVaCoRateLimitTenRieng_KhongViPham()
    {
        var route = Route("/api/v{version:apiVersion}/dinh-danh/dang-nhap", "DangNhap", "DinhDanh", [], anDanh: true, rateLimit: "DangNhap", module: "DinhDanh");

        Kiem(route).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("khong policy", "hien co 0")]
    [InlineData("hai policy", "hien co 2")]
    [InlineData("roles", "Roles")]
    [InlineData("literal hai doan", "khong khop DT-QH-01")]
    [InlineData("literal chu thuong", "khong khop DT-QH-01")]
    [InlineData("module ngoai M", "module ngoai tap M")]
    [InlineData("khong co trong hang", "khong ton tai trong hang")]
    public void RouteNghiepVu_KhiThieuSaiHoacThuaPermission_BatDtQh04(string tinhHuong, string dauHieuTrongLoi)
    {
        ChinhSachThu[] chinhSach = tinhHuong switch
        {
            "khong policy" => [new ChinhSachThu(null, null)],
            "hai policy" => [new ChinhSachThu("PhanQuyen.VaiTro.Tao", null), new ChinhSachThu("PhanQuyen.VaiTro.Xem", null)],
            "roles" => [new ChinhSachThu("PhanQuyen.VaiTro.Tao", null), new ChinhSachThu(null, "QuanTri")],
            "literal hai doan" => [new ChinhSachThu("Thu.CoQuyen", null)],
            "literal chu thuong" => [new ChinhSachThu("phanQuyen.vaiTro.tao", null)],
            "module ngoai M" => [new ChinhSachThu("KiemThu.VaiTro.Xem", null)],
            _ => [new ChinhSachThu("PhanQuyen.VaiTro.Xoa", null)],
        };

        var loi = Kiem(Route(MauRoute, "TaoVaiTro", "PhanQuyen", chinhSach));

        loi.ShouldNotBeEmpty();
        string.Join('\n', loi).ShouldContain("DT-QH-04");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Fact]
    public void RouteCuaToi_KhiCoPermissionHoacKhongYeuCauXacThuc_BatViPham()
    {
        const string mau = "/api/v{version:apiVersion}/dinh-danh/cua-toi/phien-dang-nhap";

        Kiem(Route(mau, "LayDanhSachPhienDangNhapCuaToi", "DinhDanh", [new ChinhSachThu("PhanQuyen.VaiTro.Xem", null)], module: "DinhDanh"))
            .ShouldHaveSingleItem().ShouldContain("route cua-toi khong duoc co permission code");
        Kiem(Route(mau, "LayDanhSachPhienDangNhapCuaToi", "DinhDanh", [], module: "DinhDanh"))
            .ShouldHaveSingleItem().ShouldContain("RequireAuthorization()");
    }

    [Fact]
    public void RouteAnDanh_KhiNgoaiDanhSachHoacThieuRateLimit_BatViPham()
    {
        var ngoaiDanhSach = Route("/api/v{version:apiVersion}/dinh-danh/tai-khoan", "TaoTaiKhoan", "DinhDanh", [], anDanh: true, rateLimit: "DangNhap", module: "DinhDanh");
        var thieuRateLimit = Route("/api/v{version:apiVersion}/dinh-danh/dang-nhap", "DangNhap", "DinhDanh", [], anDanh: true, module: "DinhDanh");

        Kiem(ngoaiDanhSach).ShouldHaveSingleItem().ShouldContain("AllowAnonymous ngoai danh sach route an danh");
        Kiem(thieuRateLimit).ShouldHaveSingleItem().ShouldContain("rate limiting ten rieng");
    }

    [Theory]
    [InlineData("/health/live", true, true)]
    [InlineData("/connect/token", true, true)]
    [InlineData("/.well-known/jwks", true, true)]
    [InlineData("/openapi/{documentName}.json", true, true)]
    [InlineData("/scalar/{documentName?}", true, true)]
    [InlineData("/openapi/{documentName}.json", false, false)]
    [InlineData("/scalar", false, false)]
    [InlineData("/hubs/thong-bao", false, false)]
    [InlineData("/bff/login", false, false)]
    [InlineData("/health", false, false)]
    public void AnDanhNgoaiApi_KhiDoiChieuDanhSachApi12_ChiTapChoPhepDuocBoQua(string mau, bool development, bool hopLe)
    {
        var route = new RouteThu(mau, "GET", null, [], [], true, null, null);

        var loi = LuatQuyenHan.KiemTraAnDanhNgoaiApi(route, development);

        if (hopLe)
        {
            loi.ShouldBeEmpty();
        }
        else
        {
            loi.ShouldHaveSingleItem().ShouldContain("DT-QH-04");
        }
    }

    [Fact]
    public void MaQuyenHan_KhiGomHangSoLopTinhVaLopLong_DuTatCaGiaTri()
    {
        SliceTrongMa.GomMaQuyenHan(typeof(MauQuyenHan)).ShouldBe(TapMa, ignoreOrder: true);
    }

    [Fact]
    public void HostApi_KhiDuyetEndpointDataSource_MoiRouteApiDungPermissionVaAnDanhChiTrongDanhSach()
    {
        var route = HostApiThat.LietKeRoute();
        var tapMa = SliceTrongMa.LayMaQuyenHan();

        route.ShouldNotBeEmpty();
        var loi = new List<string>();
        foreach (var r in route)
        {
            loi.AddRange(r.LaApi
                ? LuatQuyenHan.KiemTraRouteApi(r, TuDien, tapMa, new HashSet<string>(StringComparer.Ordinal))
                : LuatQuyenHan.KiemTraAnDanhNgoaiApi(r, laDevelopment: true));
        }

        loi.ShouldBeEmpty();
    }

    [Fact]
    public async Task MayChuThu_KhiDuyetEndpointDataSource_BatDuocRouteKhongDungPermissionCodeHopLe()
    {
        var (route, taiLieu) = await HostApiThat.LayTuMayChuThuAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        taiLieu.Dispose();

        var theoTen = route.Where(r => r.LaApi).ToDictionary(r => r.Ten!, r => LuatQuyenHan.KiemTraRouteApi(r, TuDien, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal)), StringComparer.Ordinal);
        theoTen["LayIpThu"].ShouldHaveSingleItem().ShouldContain("hien co 0");
        string.Join('\n', theoTen["CoQuyenThu"]).ShouldContain("khong khop DT-QH-01");
        string.Join('\n', theoTen["QuyenHanThu"]).ShouldContain("module ngoai tap M");
        string.Join('\n', theoTen["LayIpAnDanhThu"]).ShouldContain("AllowAnonymous ngoai danh sach route an danh");
        theoTen["DangNhapThu"].ShouldHaveSingleItem().ShouldContain("AllowAnonymous ngoai danh sach route an danh");
    }
}
