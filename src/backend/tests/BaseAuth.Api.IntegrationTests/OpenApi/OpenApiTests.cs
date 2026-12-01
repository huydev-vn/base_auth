using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaseAuth.Api.IntegrationTests.Routing;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests.OpenApi;

/// <summary>
/// Nghiem thu <c>GD2-KT-02</c> cho DT-API-02, 04, 05, 06, 08, 09, 10 tren <c>/openapi/v1.json</c>: tai lieu cua host Api that (hop le), tai lieu cua may chu thu (phai bi bat) va mau dung tay
/// (moi luat co mau hop le va it nhat mot mau vi pham).
/// </summary>
public sealed partial class OpenApiTests
{
    private static readonly TuDienUrl TuDien = TuDienUrl.DaDoc;

    private static JsonElement TaiLieu(string duongDan, string phuongThuc, string? operationId, string tags = "[\"PhanQuyen\"]", string thamSo = "[]", string thanRequest = "null", string phanHoi = "{}", string thanhPhan = "{}")
    {
        var id = operationId is null ? string.Empty : $"\"operationId\": \"{operationId}\",";
        var json = "{\"openapi\":\"3.1.1\",\"paths\":{\"" + duongDan + "\":{\"" + phuongThuc.ToLowerInvariant() + "\":{" + id + "\"tags\":" + tags + ",\"parameters\":" + thamSo
            + (string.Equals(thanRequest, "null", StringComparison.Ordinal) ? string.Empty : ",\"requestBody\":" + thanRequest) + ",\"responses\":" + phanHoi + "}}},\"components\":" + thanhPhan + "}";
        return JsonDocument.Parse(json).RootElement.Clone();
    }

    private static List<string> Kiem(JsonElement taiLieu) => [.. LuatOpenApi.KiemTraTaiLieu(taiLieu, TuDien)];

    [Theory]
    [InlineData("GET", "/api/v{version}/phan-quyen/vai-tro", "LayDanhSachVaiTro", "PhanQuyen")]
    [InlineData("GET", "/api/v{version}/phan-quyen/vai-tro/{id}", "LayVaiTro", "PhanQuyen")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "TaoVaiTro", "PhanQuyen")]
    [InlineData("PUT", "/api/v{version}/phan-quyen/vai-tro/{id}", "CapNhatVaiTro", "PhanQuyen")]
    [InlineData("DELETE", "/api/v{version}/phan-quyen/vai-tro/{id}", "XoaVaiTro", "PhanQuyen")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro/{id}/khoi-phuc", "KhoiPhucVaiTro", "PhanQuyen")]
    [InlineData("GET", "/api/v{version}/tep-tin/tep/{id}/tai-xuong", "TaiXuongTep", "TepTin")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro/{vaiTroId}/quyen-han", "GanVaiTroQuyenHan", "PhanQuyen")]
    [InlineData("DELETE", "/api/v{version}/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}", "HuyGanVaiTroQuyenHan", "PhanQuyen")]
    [InlineData("POST", "/api/v{version}/tep-tin/tep/tai-len", "TaiLenTep", "TepTin")]
    [InlineData("POST", "/api/v{version}/nhat-ky/nhat-ky-kiem-toan/xuat", "XuatNhatKyKiemToan", "NhatKy")]
    [InlineData("POST", "/api/v{version}/nhat-ky/nhat-ky-kiem-toan/kiem-tra-toan-ven", "KiemTraToanVenNhatKyKiemToan", "NhatKy")]
    [InlineData("POST", "/api/v{version}/dinh-danh/tai-khoan/{id}/khoa", "KhoaTaiKhoan", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/dinh-danh/tai-khoan/{id}/mo-khoa", "MoKhoaTaiKhoan", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/dinh-danh/tai-khoan/{id}/dat-lai-mfa", "DatLaiMfaTaiKhoan", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/tac-vu-nen/tac-vu/{ma}/chay-ngay", "ChayNgayTacVu", "TacVuNen")]
    [InlineData("POST", "/api/v{version}/thong-bao/thong-diep/{id}/danh-dau-da-doc", "DanhDauDaDocThongDiep", "ThongBao")]
    [InlineData("POST", "/api/v{version}/dinh-danh/cua-toi/doi-mat-khau", "DoiMatKhauCuaToi", "DinhDanh")]
    [InlineData("GET", "/api/v{version}/dinh-danh/cua-toi/phien-dang-nhap", "LayDanhSachPhienDangNhapCuaToi", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/dinh-danh/cua-toi/phien-dang-nhap/{id}/thu-hoi", "ThuHoiPhienDangNhapCuaToi", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/dinh-danh/cua-toi/totp/dang-ky", "DangKyTotpCuaToi", "DinhDanh")]
    [InlineData("POST", "/api/v{version}/dinh-danh/cua-toi/totp/xac-nhan", "XacNhanTotpCuaToi", "DinhDanh")]
    public void ThaoTac_KhiDongTuMethodVaDangKhopDtApi02_KhongViPham(string phuongThuc, string duongDan, string operationId, string tag)
    {
        Kiem(TaiLieu(duongDan, phuongThuc, operationId, $"[\"{tag}\"]")).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "CapNhatVaiTro", "phai dung PUT")]
    [InlineData("GET", "/api/v{version}/phan-quyen/vai-tro/{id}", "TaoVaiTro", "phai dung POST")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro/{id}", "XoaVaiTro", "phai dung DELETE")]
    [InlineData("GET", "/api/v{version}/phan-quyen/vai-tro", "LayVaiTro", "phai o dang 3/6")]
    [InlineData("GET", "/api/v{version}/phan-quyen/vai-tro/{id}", "LayDanhSachVaiTro", "phai o dang 1/5")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro/{id}/mo-khoa", "KhoaVaiTro", "doan hanh dong cuoi phai la 'khoa'")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "DonDepVaiTro", "khong co endpoint HTTP")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "XemVaiTro", "khong co endpoint HTTP")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "LamGiDoVaiTro", "khong bat dau bang dong tu chuan")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "Tao", "phai co khai niem")]
    [InlineData("POST", "/api/v{version}/dinh-danh/tai-khoan/{id}/dang-ky", "DangKyTaiKhoan", "chi duoc o route tu phuc vu")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro/{vaiTroId}/quyen-han", "TaoVaiTroQuyenHan", "phai o dang 1")]
    [InlineData("POST", "/api/v{version}/nhat-ky/nhat-ky-kiem-toan/{id}/xuat", "XuatNhatKyKiemToan", "phai o dang 2")]
    public void ThaoTac_KhiDongTuMethodHoacDangSai_BatDtApi02(string phuongThuc, string duongDan, string operationId, string dauHieuTrongLoi)
    {
        var loi = Kiem(TaiLieu(duongDan, phuongThuc, operationId));

        loi.ShouldNotBeEmpty();
        string.Join('\n', loi).ShouldContain("DT-API-02");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Theory]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "[\"PhanQuyen\",\"ToChuc\"]", "dung mot tag")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "[]", "dung mot tag")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "[\"phan-quyen\"]", "khong thuoc tap module M")]
    [InlineData("POST", "/api/v{version}/phan-quyen/vai-tro", "[\"ToChuc\"]", "khac module cua duong dan")]
    public void ThaoTac_KhiTagSai_BatDtApi09(string phuongThuc, string duongDan, string tags, string dauHieuTrongLoi)
    {
        var loi = Kiem(TaiLieu(duongDan, phuongThuc, "TaoVaiTro", tags));

        string.Join('\n', loi).ShouldContain("DT-API-09");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Theory]
    [InlineData(null, "thieu operationId")]
    [InlineData("taoVaiTro", "khong phai ten slice")]
    [InlineData("Tao_Vai_Tro", "khong phai ten slice")]
    public void ThaoTac_KhiOperationIdThieuHoacSaiDinhDang_BatDtApi09(string? operationId, string dauHieuTrongLoi)
    {
        var loi = Kiem(TaiLieu("/api/v{version}/phan-quyen/vai-tro", "POST", operationId));

        string.Join('\n', loi).ShouldContain("DT-API-09");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Fact]
    public void TaiLieu_KhiHaiThaoTacCungOperationId_BatDtApi09()
    {
        var taiLieu = JsonDocument.Parse("""
            {"paths":{
              "/api/v{version}/phan-quyen/vai-tro":{"post":{"operationId":"TaoVaiTro","tags":["PhanQuyen"]},"get":{"operationId":"TaoVaiTro","tags":["PhanQuyen"]}}
            }}
            """).RootElement;

        Kiem(taiLieu).ShouldContain(l => l.Contains("operationId 'TaoVaiTro' xuat hien 2 lan", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("POST", "/api/v{version}/dinh-danh/cua-toi/doi-mat-khau", "DoiMatKhau", "co 'cua-toi' nhung operationId")]
    [InlineData("GET", "/api/v{version}/dinh-danh/tai-khoan", "LayDanhSachTaiKhoanCuaToi", "khong co 'cua-toi' nhung operationId")]
    public void ThaoTac_KhiCuaToiVaOperationIdLech_BatDtApi10(string phuongThuc, string duongDan, string operationId, string dauHieuTrongLoi)
    {
        var loi = Kiem(TaiLieu(duongDan, phuongThuc, operationId, "[\"DinhDanh\"]"));

        string.Join('\n', loi).ShouldContain("DT-API-10");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Theory]
    [InlineData("""[{"name":"taiKhoanId","in":"query","schema":{"type":"string"}}]""", "null", "{}", "taiKhoanId")]
    [InlineData("[]", """{"content":{"application/json":{"schema":{"$ref":"#/components/schemas/YeuCau"}}}}""", """{"schemas":{"YeuCau":{"type":"object","properties":{"ten":{"type":"string"},"nguoiDungId":{"type":"string"}}}}}""", "nguoiDungId")]
    [InlineData("[]", """{"content":{"application/json":{"schema":{"$ref":"#/components/schemas/Goc"}}}}""", """{"schemas":{"Goc":{"type":"object","properties":{"con":{"$ref":"#/components/schemas/Con"}}},"Con":{"type":"object","properties":{"chuTheId":{"type":"string"}}}}}""", "chuTheId")]
    public void ThaoTacCuaToi_KhiRouteQueryHoacThanChuaDinhDanhChuThe_BatDtApi10(string thamSo, string thanRequest, string thanhPhan, string thuocTinhCam)
    {
        var loi = Kiem(TaiLieu("/api/v{version}/dinh-danh/cua-toi/doi-mat-khau", "POST", "DoiMatKhauCuaToi", "[\"DinhDanh\"]", thamSo, thanRequest, "{}", thanhPhan));

        string.Join('\n', loi).ShouldContain($"chua '{thuocTinhCam}'");
    }

    [Fact]
    public void ThaoTacCuaToi_KhiKhongChuaDinhDanhChuThe_KhongViPham()
    {
        var thanhPhan = """{"schemas":{"DoiMatKhauRequest":{"type":"object","properties":{"matKhauCu":{"type":"string"},"matKhauMoi":{"type":"string"}}}}}""";
        var than = """{"content":{"application/json":{"schema":{"$ref":"#/components/schemas/DoiMatKhauRequest"}}}}""";

        Kiem(TaiLieu("/api/v{version}/dinh-danh/cua-toi/doi-mat-khau", "POST", "DoiMatKhauCuaToi", "[\"DinhDanh\"]", "[]", than, "{}", thanhPhan)).ShouldBeEmpty();
    }

    [Fact]
    public void ThamSoQuery_KhiDungTenKyThuatVaDinhDang_KhongViPham()
    {
        var thamSo = """
            [{"name":"page","in":"query","schema":{"type":"integer"}},{"name":"pageSize","in":"query","schema":{"type":"integer"}},
             {"name":"sort","in":"query","schema":{"type":"string"}},{"name":"q","in":"query","schema":{"type":"string"}},
             {"name":"donViId","in":"query","schema":{"type":"string","format":"uuid"}},{"name":"trangThai","in":"query","schema":{"type":"string"}},
             {"name":"tuThoiDiem","in":"query","schema":{"type":"string","format":"date-time"}},{"name":"denThoiDiem","in":"query","schema":{"type":["null","string"],"format":"date-time"}},
             {"name":"tuNgay","in":"query","schema":{"type":"string","format":"date"}},{"name":"denNgay","in":"query","schema":{"type":"string","format":"date"}}]
            """;

        Kiem(TaiLieu("/api/v{version}/phan-quyen/vai-tro", "GET", "LayDanhSachVaiTro", thamSo: thamSo)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("don_vi_id", "string", "khong phai camelCase")]
    [InlineData("DonViId", "string", "khong phai camelCase")]
    [InlineData("trang", "string", "sai ten ky thuat")]
    [InlineData("pageNumber", "string", "sai ten ky thuat")]
    [InlineData("pageNum", "string", "sai ten ky thuat")]
    [InlineData("perPage", "string", "sai ten ky thuat")]
    [InlineData("sortOrder", "string", "sai ten ky thuat")]
    [InlineData("filter", "string", "sai ten ky thuat")]
    [InlineData("from", "string", "sai ten ky thuat")]
    [InlineData("to", "string", "sai ten ky thuat")]
    [InlineData("searchText", "string", "sai ten ky thuat")]
    [InlineData("kichThuocTrang", "string", "sai ten ky thuat")]
    [InlineData("tuThoiDiem", "none", "phai co dinh dang date-time")]
    [InlineData("denThoiDiem", "date", "phai co dinh dang date-time")]
    [InlineData("tuNgay", "date-time", "phai co dinh dang date")]
    [InlineData("denNgay", "none", "phai co dinh dang date")]
    public void ThamSoQuery_KhiSaiTenHoacDinhDang_BatDtApi04(string ten, string dinhDang, string dauHieuTrongLoi)
    {
        var luocDo = string.Equals(dinhDang, "none", StringComparison.Ordinal) || string.Equals(dinhDang, "string", StringComparison.Ordinal)
            ? "{\"type\":\"string\"}"
            : "{\"type\":\"string\",\"format\":\"" + dinhDang + "\"}";
        var thamSo = "[{\"name\":\"" + ten + "\",\"in\":\"query\",\"schema\":" + luocDo + "}]";

        var loi = Kiem(TaiLieu("/api/v{version}/phan-quyen/vai-tro", "GET", "LayDanhSachVaiTro", thamSo: thamSo));

        string.Join('\n', loi).ShouldContain("DT-API-04");
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Fact]
    public void Header_KhiDungTenTrongHttpHeaderNames_KhongViPham()
    {
        var thamSo = """[{"name":"Idempotency-Key","in":"header"},{"name":"If-Match","in":"header"},{"name":"X-Correlation-Id","in":"header"}]""";
        var phanHoi = """{"200":{"headers":{"ETag":{},"Idempotency-Replayed":{},"X-Correlation-Id":{}}}}""";

        Kiem(TaiLieu("/api/v{version}/phan-quyen/vai-tro", "POST", "TaoVaiTro", thamSo: thamSo, phanHoi: phanHoi)).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("""[{"name":"X-Ma-Tuong-Quan","in":"header"}]""", "{}", "X-Ma-Tuong-Quan")]
    [InlineData("""[{"name":"Khoa-Chong-Trung","in":"header"}]""", "{}", "Khoa-Chong-Trung")]
    [InlineData("[]", """{"201":{"headers":{"X-Tong-So":{}}}}""", "X-Tong-So")]
    public void Header_KhiTenNgoaiHttpHeaderNames_BatDtApi06(string thamSo, string phanHoi, string tenHeader)
    {
        var loi = Kiem(TaiLieu("/api/v{version}/phan-quyen/vai-tro", "POST", "TaoVaiTro", thamSo: thamSo, phanHoi: phanHoi));

        string.Join('\n', loi).ShouldContain("DT-API-06");
        string.Join('\n', loi).ShouldContain(tenHeader);
    }

    [Fact]
    public void ThanhPhan_KhiThuocTinhCamelCaseVaEnumLaChuoiTenThanhVien_KhongViPham()
    {
        var thanhPhan = """
            {"schemas":{"VaiTroDto":{"type":"object","properties":{"id":{"type":"string"},"loaiChuThe":{"$ref":"#/components/schemas/LoaiChuThe"},"thoiDiemTao":{"type":"string","format":"date-time"},"phamVi":{"type":["null","string"],"enum":["ToanHeThong","DonVi",null]}}},
              "LoaiChuThe":{"type":"string","enum":["NguoiDung","TaiKhoanDichVu","HeThong"]}}}
            """;
        var taiLieu = JsonDocument.Parse("{\"components\":" + thanhPhan + "}").RootElement;

        LuatOpenApi.KiemTraThanhPhan(taiLieu).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("""{"schemas":{"A":{"type":"object","properties":{"MaVaiTro":{"type":"string"}}}}}""", "DT-API-05", "MaVaiTro")]
    [InlineData("""{"schemas":{"A":{"type":"object","properties":{"ma_vai_tro":{"type":"string"}}}}}""", "DT-API-05", "ma_vai_tro")]
    [InlineData("""{"schemas":{"A":{"type":"object","properties":{"con":{"type":"object","properties":{"Ten":{"type":"string"}}}}}}}""", "DT-API-05", "A.con")]
    [InlineData("""{"schemas":{"A":{"type":"object","properties":{"danhSach":{"type":"array","items":{"type":"object","properties":{"Ten":{"type":"string"}}}}}}}}""", "DT-API-05", "A.danhSach.items")]
    [InlineData("""{"schemas":{"A":{"type":"object","properties":{"concurrencyToken":{"type":"string"}}}}}""", "API-14", "concurrencyToken")]
    [InlineData("""{"schemas":{"LoaiChuThe":{"type":"integer","enum":[1,2]}}}""", "DT-API-08", "phai la chuoi ten thanh vien")]
    [InlineData("""{"schemas":{"LoaiChuThe":{"type":"string","enum":["nguoi_dung","NguoiDung"]}}}""", "DT-API-08", "nguoi_dung")]
    public void ThanhPhan_KhiThuocTinhHoacEnumSai_BatDungQuyTac(string thanhPhan, string maLuat, string dauHieuTrongLoi)
    {
        var taiLieu = JsonDocument.Parse("{\"components\":" + thanhPhan + "}").RootElement;

        var loi = LuatOpenApi.KiemTraThanhPhan(taiLieu);

        string.Join('\n', loi).ShouldContain(maLuat);
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Theory]
    [InlineData("2026-11-28T03:00:00Z")]
    [InlineData("2026-11-28T03:00:00.123Z")]
    [InlineData("2026-11-28T03:00:00.1234567Z")]
    public void ThoiDiem_KhiIso8601UtcHauToZ_KhongViPham(string giaTri)
    {
        LuatOpenApi.KiemTraThoiDiem("thoiDiem", giaTri).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("2026-11-28T10:00:00+07:00")]
    [InlineData("2026-11-28T03:00:00")]
    [InlineData("2026-11-28T03:00:00z")]
    [InlineData("2026-11-28 03:00:00Z")]
    [InlineData("2026-11-28Z")]
    [InlineData("28/11/2026")]
    [InlineData("")]
    [InlineData(null)]
    public void ThoiDiem_KhiKhongPhaiIso8601UtcHauToZ_BatDtApi08(string? giaTri)
    {
        LuatOpenApi.KiemTraThoiDiem("thoiDiem", giaTri).ShouldHaveSingleItem().ShouldContain("DT-API-08");
    }

    [Fact]
    public async Task OpenApiHostApi_KhiTaiTuHostThat_HopLeDtApi()
    {
        using var taiLieu = await HostApiThat.LayOpenApiAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);

        taiLieu.RootElement.GetProperty("openapi").GetString().ShouldStartWith("3.1");
        taiLieu.RootElement.TryGetProperty("paths", out _).ShouldBeTrue("Tai lieu OpenAPI phai co 'paths' (neu doi dinh dang, luat duyet nham tap rong).");
        LuatOpenApi.KiemTraTaiLieu(taiLieu.RootElement, TuDien).ShouldBeEmpty();
    }

    [Fact]
    public async Task OpenApiMayChuThu_KhiTaiTuNhomKiemThu_BatDuocThaoTacViPham()
    {
        var ketQua = await HostApiThat.LayTuMayChuThuAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        using var taiLieu = ketQua.OpenApi;

        var thaoTac = LuatOpenApi.LietKeThaoTac(taiLieu.RootElement);
        thaoTac.Count.ShouldBeGreaterThan(10, "May chu thu dang ky nhieu endpoint: neu it hon la LietKeThaoTac doc sai tai lieu.");
        var loi = LuatOpenApi.KiemTraTaiLieu(taiLieu.RootElement, TuDien);

        var van = string.Join('\n', loi);
        van.ShouldContain("DT-API-01", customMessage: "module kiem-thu ngoai tap M.");
        van.ShouldContain("DT-API-02");
        van.ShouldContain("DT-API-09");
        van.ShouldContain("NemLoiThu");
        // Tai lieu cua may chu thu khong co vi pham header/camelCase (HttpHeaderNames va JsonNamingPolicy.CamelCase la cau hinh that cua Foundation).
        loi.Where(l => l.StartsWith("DT-API-05", StringComparison.Ordinal) || l.StartsWith("DT-API-06", StringComparison.Ordinal) || l.StartsWith("DT-API-08", StringComparison.Ordinal)).ShouldBeEmpty();
    }

    [Fact]
    public async Task ThanJson_KhiGoiEndpointThu_EnumLaChuoiTenThanhVienVaThoiDiemIso8601UtcHauToZ()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "echo", """{"ten":"A","thoiDiem":"2026-11-28T10:00:00+07:00","loai":"Hai"}""", NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.EnumerateObject().Select(p => p.Name).ShouldBe(["ten", "thoiDiem", "loai"], ignoreOrder: true);
        json.RootElement.GetProperty("loai").GetString().ShouldBe("Hai", "DT-API-08: enum la chuoi ten thanh vien, khong phai so.");
        LuatOpenApi.KiemTraThoiDiem("thoiDiem", json.RootElement.GetProperty("thoiDiem").GetString()).ShouldBeEmpty("DT-API-08: ISO 8601 UTC hau to Z.");
        json.RootElement.GetProperty("thoiDiem").GetString().ShouldStartWith("2026-11-28T03:00:00");
    }
}
