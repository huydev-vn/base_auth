using BaseAuth.ArchitectureTests;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Bang anh xa tuong minh ma quy tac HTTP -> test (nghiem thu GD2-KT-02, nhu GD2-KT-01): DT-API-01 -> 10, DT-QH-04, DT-KHAC-06, DT-KHAC-11, KTB-AT-26. Doi chieu o <c>BangQuyTacHttpTests</c> bang reflection;
/// quy tac chi phu mot phan phai ghi phan chua phu kem ma goi so huu.
/// </summary>
internal static class BangQuyTacHttp
{
    private const string TestDuongDan = "DuongDanEndpointTests";

    private const string TestOpenApi = "OpenApiTests";

    public static IReadOnlyDictionary<string, QuyTac> DatTen { get; } = new Dictionary<string, QuyTac>(StringComparer.Ordinal)
    {
        ["DT-API-01"] = new([
            $"{TestDuongDan}.RouteApi_KhiDungBayDangDtApi01_KhongViPham",
            $"{TestDuongDan}.RouteApi_KhiSaiHinhDangHoacTenTrongTuDien_BatDungQuyTac",
            $"{TestDuongDan}.HostApi_KhiDuyetEndpointDataSource_MoiRouteHopLeDtApi01Va07VaTenVaTag",
            $"{TestDuongDan}.MayChuThu_KhiDuyetEndpointDataSource_BatDuocMoiRouteViPhamTrongNhomKiemThu",
            $"{TestOpenApi}.OpenApiMayChuThu_KhiTaiTuNhomKiemThu_BatDuocThaoTacViPham",
        ]),
        ["DT-API-02"] = new([
            $"{TestOpenApi}.ThaoTac_KhiDongTuMethodVaDangKhopDtApi02_KhongViPham",
            $"{TestOpenApi}.ThaoTac_KhiDongTuMethodHoacDangSai_BatDtApi02",
        ], "slice that cua module (GD3-*): dong tu `Lay` o dang 1 duoi cua-toi (tai nguyen don le) chua co trong DT-API-02 nen luat dang doc nghiem (CH-71)"),
        ["DT-API-03"] = new([$"{TestDuongDan}.RouteApi_KhiSaiHinhDangHoacTenTrongTuDien_BatDungQuyTac"], "ngu nghia 'khai niem khong co Id thi dung {ma}' chi kiem duoc tren khai niem that (GD3-TACVUNEN-01)"),
        ["DT-API-04"] = new([$"{TestOpenApi}.ThamSoQuery_KhiDungTenKyThuatVaDinhDang_KhongViPham", $"{TestOpenApi}.ThamSoQuery_KhiSaiTenHoacDinhDang_BatDtApi04"], "ten loc bang thuoc tinh Viet (donViId) la ngu nghia, kiem tren query that cua module (GD3-TOCHUC-01)"),
        ["DT-API-05"] = new([$"{TestOpenApi}.ThanhPhan_KhiThuocTinhCamelCaseVaEnumLaChuoiTenThanhVien_KhongViPham", $"{TestOpenApi}.ThanhPhan_KhiThuocTinhHoacEnumSai_BatDungQuyTac", $"{TestOpenApi}.ThanJson_KhiGoiEndpointThu_EnumLaChuoiTenThanhVienVaThoiDiemIso8601UtcHauToZ"], "tham chieu mang ten khai niem (vaiTroId, khong maVaiTro) la ngu nghia, kiem tren DTO that (GD3-PHANQUYEN-01)"),
        ["DT-API-06"] = new([$"{TestOpenApi}.Header_KhiDungTenTrongHttpHeaderNames_KhongViPham", $"{TestOpenApi}.Header_KhiTenNgoaiHttpHeaderNames_BatDtApi06"], "FE withXsrfConfiguration (GD2-FE-01); HttpHeaderNames co dung tap header o BaseAuth.ArchitectureTests (TenHeaderVaClaimTests)"),
        ["DT-API-07"] = new([
            $"{TestDuongDan}.RouteNgoaiApi_KhiThuocTapDtApi07_KhongViPham",
            $"{TestDuongDan}.RouteNgoaiApi_KhiNgoaiTapDtApi07_BatViPham",
            $"{TestDuongDan}.HostApi_KhiDuyetEndpointDataSource_MoiRouteHopLeDtApi01Va07VaTenVaTag",
        ], "route /connect/*, /.well-known/*, /hubs/* cua host that (GD3-DINHDANH-01, GD3-THONGBAO-01); route /bff/* cua host Bff that (GD4-BFF-01)"),
        ["DT-API-08"] = new([$"{TestOpenApi}.ThanhPhan_KhiThuocTinhHoacEnumSai_BatDungQuyTac", $"{TestOpenApi}.ThanJson_KhiGoiEndpointThu_EnumLaChuoiTenThanhVienVaThoiDiemIso8601UtcHauToZ"]),
        ["DT-API-09"] = new([
            $"{TestOpenApi}.ThaoTac_KhiTagSai_BatDtApi09",
            $"{TestOpenApi}.ThaoTac_KhiOperationIdThieuHoacSaiDinhDang_BatDtApi09",
            $"{TestOpenApi}.TaiLieu_KhiHaiThaoTacCungOperationId_BatDtApi09",
            $"{TestDuongDan}.TenVaTag_KhiThieuTenSaiTagSaiModuleHoacTrung_BatDungQuyTac",
        ], "operationId bang ten slice that (`<S>Endpoint`) cua module: KTB-AT-26 duyet khi co module that (GD3-*)"),
        ["DT-API-10"] = new([
            $"{TestOpenApi}.ThaoTac_KhiCuaToiVaOperationIdLech_BatDtApi10",
            $"{TestOpenApi}.ThaoTacCuaToi_KhiRouteQueryHoacThanChuaDinhDanhChuThe_BatDtApi10",
            $"{TestOpenApi}.ThaoTacCuaToi_KhiKhongChuaDinhDanhChuThe_KhongViPham",
            "QuyenHanEndpointTests.RouteCuaToi_KhiCoPermissionHoacKhongYeuCauXacThuc_BatViPham",
        ], "test chuc nang chu the A khong doc/sua du lieu chu the B va yeu cau LoaiChuThe.NguoiDung tren cua-toi (Foundation chua co kieu yeu cau nay): GD3-DINHDANH-01"),
        ["DT-QH-04"] = new([
            "QuyenHanEndpointTests.RouteNghiepVu_KhiDungMotPermissionCoTrongHang_KhongViPham",
            "QuyenHanEndpointTests.RouteNghiepVu_KhiThieuSaiHoacThuaPermission_BatDtQh04",
            "QuyenHanEndpointTests.RouteCuaToi_KhiChiYeuCauXacThucKhongPermission_KhongViPham",
            "QuyenHanEndpointTests.RouteAnDanh_KhiCoTrongLopHangVaCoRateLimitTenRieng_KhongViPham",
            "QuyenHanEndpointTests.RouteAnDanh_KhiNgoaiDanhSachHoacThieuRateLimit_BatViPham",
            "QuyenHanEndpointTests.AnDanhNgoaiApi_KhiDoiChieuDanhSachApi12_ChiTapChoPhepDuocBoQua",
            "QuyenHanEndpointTests.MaQuyenHan_KhiGomHangSoLopTinhVaLopLong_DuTatCaGiaTri",
            "QuyenHanEndpointTests.HostApi_KhiDuyetEndpointDataSource_MoiRouteApiDungPermissionVaAnDanhChiTrongDanhSach",
            "QuyenHanEndpointTests.MayChuThu_KhiDuyetEndpointDataSource_BatDuocRouteKhongDungPermissionCodeHopLe",
        ], "goi 403 tung route bang chu the khong quyen (KTH-BM-02) va tap permission code bang tap 'Permission code (dong)' cua goi: GD3-PHANQUYEN-01"),
        ["DT-KHAC-06"] = new([
            "CauHinhAppsettingsTests.Appsettings_KhiDungKhoaCap1VaSectionDaKhaiBao_KhongViPham",
            "CauHinhAppsettingsTests.Appsettings_KhiSaiTenKhoa_BatDungQuyTac",
            "CauHinhAppsettingsTests.Appsettings_KhiDocTepThatCuaHostApiVaBff_KhongViPhamDtKhac06",
            "CauHinhAppsettingsTests.SectionFoundation_KhiDocHangSoTenSectionCuaKieuOptions_DungDtKhac06VaKhongRong",
        ], "bien moi truong Modules__X__Y, ten tai nguyen trong deploy/compose*.yaml, test TLS appsettings/compose (NTLV-CAM-10) va kieu Options cua Modules:<M>:<X> (CH-73); section cau hinh cua host Bff (CH-70); ten tai nguyen AppHost do BaseAuth.AppHost.UnitTests"),
        ["DT-KHAC-11"] = new([
            "CookieTests.SetCookie_KhiDungTenVaThuocTinh_KhongViPham",
            "CookieTests.SetCookie_KhiSaiTenHoacThuocTinh_BatDungQuyTac",
            "CookieTests.SetCookie_KhiVuot4096Byte_BatViPham",
            "CookieTests.SetCookie_KhiKhongCoCapTenGiaTri_BatViPham",
            "CookieTests.HostApi_KhiGoiRouteCongKhai_MoiSetCookieThuocTapDongDtKhac11",
            "CookieTests.MayChuThu_KhiGoiEndpointThu_KhongDatCookie",
        ], "cookie cua luong dang nhap that do Bff dat (test trong BaseAuth.Bff.IntegrationTests dung cung LuatCookie, khung da co o CookieBffTests): GD4-BFF-01; cookie Identity cua Api: GD3-DINHDANH-01; hau to chu hoa cua cookie OIDC that (CH-72)"),
    };

    public static IReadOnlyDictionary<string, QuyTac> KtbAt { get; } = new Dictionary<string, QuyTac>(StringComparer.Ordinal)
    {
        ["KTB-AT-26"] = new([
            $"{TestDuongDan}.Slice_KhiEndpointCuaSliceKhongCoRouteCungTen_BatKtbAt26",
            $"{TestDuongDan}.HostApi_KhiModuleThatCoTrongSlnx_SliceNapDuocVaMoiEndpointCoRoute",
        ], "slice that cua module (GD3-*): hien chua co module that nen tap slice rong; test Slnx bao do khi project module vao .slnx ma chua duoc nap"),
    };
}
