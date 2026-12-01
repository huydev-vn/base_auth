using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaseAuth.Api.IntegrationTests.Routing;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Api.IntegrationTests.OpenApi;

/// <summary>
/// Luat kiem <c>/openapi/v1.json</c> (DT-API-02, 04, 05, 06, 08, 09, 10): chi doc <see cref="JsonElement"/> nen kiem duoc tren tai lieu cua host that, tai lieu cua may chu thu va mau vi pham dung tay.
/// Moi ham tra danh sach vi pham dang <c>"DT-API-xx: &lt;POST /duong-dan&gt;: &lt;ly do&gt;"</c>; rong = hop le.
/// </summary>
internal static partial class LuatOpenApi
{
    private static readonly string[] PhuongThucHttp = ["get", "put", "post", "delete", "patch", "head", "options", "trace"];

    private static readonly string[] NhanhLuocDoDon = ["items", "additionalProperties"];

    private static readonly string[] NhanhLuocDoDanhSach = ["allOf", "anyOf", "oneOf"];

    private static readonly string[] NhanhMang = ["items"];

    private static readonly string[] ThuocTinhCamTrenCuaToi = ["taiKhoanId", "nguoiDungId", "chuTheId"];

    /// <summary>Ten query ky thuat co dinh va khoang thoi gian/ngay (DT-API-04); moi ten khac phai ket thuc <c>Id</c> hoac la ten thuoc tinh Viet theo tu dien (<see cref="TuDienUrl.TuVung"/>).</summary>
    private static readonly HashSet<string> TenQueryChoPhep = new(StringComparer.Ordinal) { "page", "pageSize", "sort", "q", "tuThoiDiem", "denThoiDiem", "tuNgay", "denNgay" };

    /// <summary>Ten tham so query sai da biet (cam ro ca khi tu cua no nam trong tu dien, vi du <c>to</c> = <c>To</c>Chuc, <c>trang</c> = <c>trang</c>Thai); bo sung cho danh sach cho phep.</summary>
    private static readonly HashSet<string> TenQuerySai = new(StringComparer.Ordinal)
    {
        "trang", "soTrang", "kichThuoc", "kichThuocTrang", "soBanGhi", "sapXep", "tuKhoa", "timKiem",
        "pageNumber", "pageIndex", "pageNo", "limit", "offset", "size", "skip", "take", "orderBy", "sortBy", "search", "query", "keyword",
        "pageNum", "perPage", "sortOrder", "filter", "from", "to", "searchText",
    };

    /// <summary>Tap <c>HttpHeaderNames</c> cua Foundation (hang so la nguon duy nhat cua ten header, DT-API-06) cung header chuan cua HTTP.</summary>
    private static readonly HashSet<string> HeaderChoPhep = new(
        typeof(HttpHeaderNames).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (string)f.GetRawConstantValue()!)
            .Concat(["Content-Type", "Content-Length", "Content-Disposition", "Accept", "Authorization", "WWW-Authenticate"]),
        StringComparer.OrdinalIgnoreCase);

    /// <summary>Luat HTTP cua tung dong tu (nguyen van DT-API-02); dong tu ngoai bang khong co endpoint.</summary>
    private static readonly Dictionary<string, LuatDongTu> LuatTheoDongTu = TaoBangDongTu();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenSlice();

    [GeneratedRegex(@"^[a-z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenCamelCase();

    /// <summary>Duyet <c>paths</c> thanh danh sach thao tac.</summary>
    public static IReadOnlyList<ThaoTacOpenApi> LietKeThaoTac(JsonElement taiLieu)
    {
        var ketQua = new List<ThaoTacOpenApi>();
        if (!taiLieu.TryGetProperty("paths", out var paths))
        {
            return ketQua;
        }

        foreach (var duongDan in paths.EnumerateObject())
        {
            foreach (var thaoTac in duongDan.Value.EnumerateObject().Where(t => PhuongThucHttp.Contains(t.Name, StringComparer.Ordinal)))
            {
                ketQua.Add(new ThaoTacOpenApi(duongDan.Name, thaoTac.Name.ToUpperInvariant(), thaoTac.Value));
            }
        }

        return ketQua;
    }

    /// <summary>Kiem mot tai lieu day du: moi thao tac duoi <c>/api/</c>, <c>operationId</c> duy nhat, thanh phan (DT-API-05, 08).</summary>
    public static IReadOnlyList<string> KiemTraTaiLieu(JsonElement taiLieu, TuDienUrl tuDien)
    {
        var loi = new List<string>();
        var thaoTac = LietKeThaoTac(taiLieu);
        foreach (var t in thaoTac.Where(t => t.DuongDan.StartsWith("/api/", StringComparison.Ordinal)))
        {
            loi.AddRange(KiemTraThaoTac(t, taiLieu, tuDien));
        }

        var trung = thaoTac.Select(t => t.ThaoTac.TryGetProperty("operationId", out var id) ? id.GetString() : null).Where(id => id is not null).GroupBy(id => id, StringComparer.Ordinal).Where(g => g.Count() > 1);
        loi.AddRange(trung.Select(g => $"DT-API-09: operationId '{g.Key}' xuat hien {g.Count()} lan (phai duy nhat trong tai lieu, DT-NET-06)."));
        loi.AddRange(KiemTraThanhPhan(taiLieu));
        return loi;
    }

    /// <summary>DT-API-09, 02, 10, 04, 06 cho mot thao tac duoi <c>/api/</c>.</summary>
    public static IReadOnlyList<string> KiemTraThaoTac(ThaoTacOpenApi t, JsonElement taiLieu, TuDienUrl tuDien)
    {
        ArgumentNullException.ThrowIfNull(tuDien);

        var ten = $"{t.PhuongThuc} {t.DuongDan}";
        var loi = new List<string>();
        var loiRoute = LuatDuongDan.KiemTraRouteApi(t.DuongDan, tuDien, out var phanTich);
        loi.AddRange(loiRoute);
        var operationId = t.ThaoTac.TryGetProperty("operationId", out var id) && id.ValueKind == JsonValueKind.String ? id.GetString() : null;
        loi.AddRange(KiemTraOperationIdVaTag(ten, operationId, t.ThaoTac, phanTich, tuDien));
        if (operationId is not null && phanTich is not null)
        {
            loi.AddRange(KiemTraDongTu(ten, operationId, t.PhuongThuc, phanTich, tuDien));
        }

        loi.AddRange(KiemTraCuaToi(ten, t.DuongDan, operationId, t.ThaoTac, taiLieu));
        loi.AddRange(KiemTraThamSoQuery(ten, t.ThaoTac));
        loi.AddRange(KiemTraHeader(ten, t.ThaoTac));
        return loi;
    }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?Z$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ThoiDiemUtcHauToZ();

    /// <summary>DT-API-08: gia tri thoi diem trong than JSON phai khop <c>^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?Z$</c> (ISO 8601 UTC, hau to <c>Z</c>; <c>+07:00</c> hay thieu <c>Z</c> la sai).</summary>
    public static IReadOnlyList<string> KiemTraThoiDiem(string tenTruong, string? giaTri) =>
        giaTri is not null && ThoiDiemUtcHauToZ().IsMatch(giaTri)
            ? []
            : [$"DT-API-08: truong '{tenTruong}': thoi diem '{giaTri}' khong phai ISO 8601 UTC hau to Z."];

    /// <summary>DT-API-05 (thuoc tinh camelCase) va DT-API-08 (enum la chuoi ten thanh vien) tren <c>components.schemas</c>.</summary>
    public static IReadOnlyList<string> KiemTraThanhPhan(JsonElement taiLieu)
    {
        var loi = new List<string>();
        if (!taiLieu.TryGetProperty("components", out var thanhPhan) || !thanhPhan.TryGetProperty("schemas", out var luocDo))
        {
            return loi;
        }

        foreach (var s in luocDo.EnumerateObject())
        {
            DuyetLuocDo(s.Name, s.Value, loi);
        }

        return loi;
    }

    private static void DuyetLuocDo(string vet, JsonElement luocDo, List<string> loi)
    {
        if (luocDo.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        if (luocDo.TryGetProperty("enum", out var giaTri) && giaTri.ValueKind == JsonValueKind.Array)
        {
            var loai = LayLoai(luocDo);
            // Bo sinh tai lieu cua ASP.NET Core co the bo "type" cho enum chuoi: khi do chi xet gia tri; khi co "type" thi phai gom "string".
            if (loai.Count > 0 && !loai.Contains("string"))
            {
                loi.Add($"DT-API-08: schema {vet}: enum phai la chuoi ten thanh vien, hien la {string.Join('/', loai)}.");
            }

            foreach (var gt in giaTri.EnumerateArray().Where(g => g.ValueKind != JsonValueKind.Null))
            {
                if (gt.ValueKind != JsonValueKind.String || !TenSlice().IsMatch(gt.GetString()!))
                {
                    loi.Add($"DT-API-08: schema {vet}: gia tri enum '{gt}' khong phai ten thanh vien PascalCase.");
                }
            }
        }

        if (luocDo.TryGetProperty("properties", out var thuocTinh) && thuocTinh.ValueKind == JsonValueKind.Object)
        {
            foreach (var p in thuocTinh.EnumerateObject())
            {
                if (!TenCamelCase().IsMatch(p.Name))
                {
                    loi.Add($"DT-API-05: schema {vet}: thuoc tinh '{p.Name}' khong phai camelCase khong dau (JsonNamingPolicy.CamelCase).");
                }

                if (string.Equals(p.Name, "concurrencyToken", StringComparison.Ordinal))
                {
                    loi.Add($"API-14: schema {vet}: thuoc tinh 'concurrencyToken' khong duoc dung, token di qua ETag/If-Match.");
                }

                DuyetLuocDo($"{vet}.{p.Name}", p.Value, loi);
            }
        }

        foreach (var nhanh in NhanhLuocDoDon.Where(n => luocDo.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Object))
        {
            DuyetLuocDo($"{vet}.{nhanh}", luocDo.GetProperty(nhanh), loi);
        }

        foreach (var nhanh in NhanhLuocDoDanhSach.Where(n => luocDo.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Array))
        {
            var chiSo = 0;
            foreach (var con in luocDo.GetProperty(nhanh).EnumerateArray())
            {
                DuyetLuocDo($"{vet}.{nhanh}[{chiSo++}]", con, loi);
            }
        }
    }

    private static IEnumerable<string> KiemTraOperationIdVaTag(string ten, string? operationId, JsonElement thaoTac, PhanTichRoute? phanTich, TuDienUrl tuDien)
    {
        if (operationId is null)
        {
            yield return $"DT-API-09: {ten}: thieu operationId (= ten slice, WithName).";
        }
        else if (!TenSlice().IsMatch(operationId))
        {
            yield return $"DT-API-09: {ten}: operationId '{operationId}' khong phai ten slice PascalCase khong dau.";
        }

        var tag = thaoTac.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array ? tags.EnumerateArray().Select(x => x.GetString()).ToList() : [];
        if (tag.Count != 1)
        {
            yield return $"DT-API-09: {ten}: phai co dung mot tag (ten module Pascal), hien co {tag.Count}.";
            yield break;
        }

        if (!tuDien.TapTenModule.Contains(tag[0]!))
        {
            yield return $"DT-API-09: {ten}: tag '{tag[0]}' khong thuoc tap module M.";
        }
        else if (phanTich is not null && tuDien.ModuleTheoDoan.TryGetValue(phanTich.ModuleKebab, out var module) && !string.Equals(module, tag[0], StringComparison.Ordinal))
        {
            yield return $"DT-API-09: {ten}: tag '{tag[0]}' khac module cua duong dan '{module}'.";
        }
    }

    private static IEnumerable<string> KiemTraDongTu(string ten, string operationId, string phuongThuc, PhanTichRoute phanTich, TuDienUrl tuDien)
    {
        var dongTu = tuDien.DongTuChuan.Where(d => operationId.StartsWith(d, StringComparison.Ordinal)).OrderByDescending(d => d.Length).FirstOrDefault();
        if (dongTu is null)
        {
            yield return $"DT-API-02: {ten}: operationId '{operationId}' khong bat dau bang dong tu chuan (tu dien muc 3.10).";
            yield break;
        }

        if (operationId.Length == dongTu.Length || !char.IsUpper(operationId[dongTu.Length]))
        {
            yield return $"DT-API-02: {ten}: operationId '{operationId}' phai co khai niem sau dong tu '{dongTu}'.";
            yield break;
        }

        if (!LuatTheoDongTu.TryGetValue(dongTu, out var luat))
        {
            yield return $"DT-API-02: {ten}: dong tu '{dongTu}' khong co endpoint HTTP (chay noi bo hoac chi o ten migration/permission).";
            yield break;
        }

        if (!string.Equals(phuongThuc, luat.PhuongThuc, StringComparison.Ordinal))
        {
            yield return $"DT-API-02: {ten}: dong tu '{dongTu}' phai dung {luat.PhuongThuc}.";
        }

        if (luat.ChiCuaToi && !phanTich.CuaToi)
        {
            yield return $"DT-API-02: {ten}: dong tu '{dongTu}' chi duoc o route tu phuc vu cua-toi.";
        }

        var khop = phanTich.DangCoThe.Where(luat.Dang.Contains).ToList();
        if (khop.Count == 0)
        {
            yield return $"DT-API-02: {ten}: dong tu '{dongTu}' phai o dang {string.Join('/', luat.Dang.Select(d => (int)d))} (hien la dang {string.Join('/', phanTich.DangCoThe.Select(d => (int)d))}).";
            yield break;
        }

        var doanHanhDong = khop.Exists(d => d is DangRoute.KhaiNiemHanhDong or DangRoute.KhaiNiemIdHanhDong or DangRoute.HanhDongCuaToi);
        if (luat.CoHanhDong && doanHanhDong && !string.Equals(phanTich.PhanConLai[^1], LuatDuongDan.Kebab(dongTu), StringComparison.Ordinal))
        {
            yield return $"DT-API-02: {ten}: doan hanh dong cuoi phai la '{LuatDuongDan.Kebab(dongTu)}' (kebab cua dong tu dau slice), hien la '{phanTich.PhanConLai[^1]}'.";
        }
    }

    private static IEnumerable<string> KiemTraCuaToi(string ten, string duongDan, string? operationId, JsonElement thaoTac, JsonElement taiLieu)
    {
        var coCuaToi = duongDan.Contains("/cua-toi/", StringComparison.Ordinal) || duongDan.EndsWith("/cua-toi", StringComparison.Ordinal);
        var ketThucCuaToi = operationId is not null && operationId.EndsWith("CuaToi", StringComparison.Ordinal);
        if (coCuaToi != ketThucCuaToi)
        {
            yield return $"DT-API-10: {ten}: route {(coCuaToi ? "co" : "khong co")} 'cua-toi' nhung operationId '{operationId}' {(ketThucCuaToi ? "ket thuc" : "khong ket thuc")} bang 'CuaToi' (hai ve phai trung nhau).";
        }

        if (!coCuaToi)
        {
            yield break;
        }

        var ten2 = ThuocTinhThamSoVaThan(thaoTac, taiLieu);
        foreach (var cam in ThuocTinhCamTrenCuaToi.Where(c => ten2.Contains(c)))
        {
            yield return $"DT-API-10: {ten}: route/query/than cua endpoint tu phuc vu chua '{cam}' (chu the lay tu IChuTheHienTai).";
        }
    }

    private static HashSet<string> ThuocTinhThamSoVaThan(JsonElement thaoTac, JsonElement taiLieu)
    {
        var ten = new HashSet<string>(StringComparer.Ordinal);
        if (thaoTac.TryGetProperty("parameters", out var thamSo) && thamSo.ValueKind == JsonValueKind.Array)
        {
            foreach (var p in thamSo.EnumerateArray().Where(p => p.TryGetProperty("name", out _)))
            {
                _ = ten.Add(p.GetProperty("name").GetString()!);
            }
        }

        if (thaoTac.TryGetProperty("requestBody", out var than) && than.ValueKind == JsonValueKind.Object && than.TryGetProperty("content", out var noiDung))
        {
            foreach (var kieu in noiDung.EnumerateObject().Where(k => k.Value.TryGetProperty("schema", out _)))
            {
                GomThuocTinh(kieu.Value.GetProperty("schema"), taiLieu, ten, []);
            }
        }

        return ten;
    }

    private static void GomThuocTinh(JsonElement luocDo, JsonElement taiLieu, HashSet<string> ten, HashSet<string> daThamQuan)
    {
        if (luocDo.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        if (luocDo.TryGetProperty("$ref", out var tham) && tham.GetString() is { } duongDanTham)
        {
            const string tienTo = "#/components/schemas/";
            if (duongDanTham.StartsWith(tienTo, StringComparison.Ordinal) && daThamQuan.Add(duongDanTham)
                && taiLieu.TryGetProperty("components", out var tp) && tp.TryGetProperty("schemas", out var ds) && ds.TryGetProperty(duongDanTham[tienTo.Length..], out var dich))
            {
                GomThuocTinh(dich, taiLieu, ten, daThamQuan);
            }

            return;
        }

        if (luocDo.TryGetProperty("properties", out var thuocTinh))
        {
            foreach (var p in thuocTinh.EnumerateObject())
            {
                _ = ten.Add(p.Name);
                GomThuocTinh(p.Value, taiLieu, ten, daThamQuan);
            }
        }

        foreach (var nhanh in NhanhMang.Where(n => luocDo.TryGetProperty(n, out _)))
        {
            GomThuocTinh(luocDo.GetProperty(nhanh), taiLieu, ten, daThamQuan);
        }

        foreach (var nhanh in NhanhLuocDoDanhSach.Where(n => luocDo.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.Array))
        {
            foreach (var con in luocDo.GetProperty(nhanh).EnumerateArray())
            {
                GomThuocTinh(con, taiLieu, ten, daThamQuan);
            }
        }
    }

    /// <summary>Ten query hop le: nam trong tap co dinh, ket thuc <c>Id</c> (sau mot tu), hoac moi tu (tach camelCase) co trong tu dien (ten thuoc tinh Viet).</summary>
    private static bool LaTenQueryHopLe(string ten) =>
        TenQueryChoPhep.Contains(ten)
        || (ten.Length > 2 && ten.EndsWith("Id", StringComparison.Ordinal))
        || TuDienUrl.TachTu(ten) is { Count: > 0 } tu && tu.All(TuDienUrl.DaDoc.TuVung.Contains);

    private static IEnumerable<string> KiemTraThamSoQuery(string ten, JsonElement thaoTac)
    {
        if (!thaoTac.TryGetProperty("parameters", out var thamSo) || thamSo.ValueKind != JsonValueKind.Array)
        {
            yield break;
        }

        foreach (var p in thamSo.EnumerateArray().Where(p => string.Equals(LayChuoi(p, "in"), "query", StringComparison.Ordinal)))
        {
            var tenThamSo = LayChuoi(p, "name") ?? string.Empty;
            if (!TenCamelCase().IsMatch(tenThamSo))
            {
                yield return $"DT-API-04: {ten}: tham so query '{tenThamSo}' khong phai camelCase khong dau.";
            }
            else if (TenQuerySai.Contains(tenThamSo) || !LaTenQueryHopLe(tenThamSo))
            {
                yield return $"DT-API-04: {ten}: tham so query '{tenThamSo}' sai ten ky thuat co dinh (page, pageSize, sort, q), khong ket thuc Id va khong phai ten thuoc tinh Viet trong tu dien.";
            }

            var dinhDang = p.TryGetProperty("schema", out var luocDo) ? LayChuoi(luocDo, "format") : null;
            if (tenThamSo is "tuThoiDiem" or "denThoiDiem" && !string.Equals(dinhDang, "date-time", StringComparison.Ordinal))
            {
                yield return $"DT-API-04: {ten}: khoang thoi diem '{tenThamSo}' phai co dinh dang date-time (timestamptz), hien la '{dinhDang}'.";
            }

            if (tenThamSo is "tuNgay" or "denNgay" && !string.Equals(dinhDang, "date", StringComparison.Ordinal))
            {
                yield return $"DT-API-04: {ten}: khoang ngay '{tenThamSo}' phai co dinh dang date, hien la '{dinhDang}'.";
            }
        }
    }

    private static IEnumerable<string> KiemTraHeader(string ten, JsonElement thaoTac)
    {
        var tenHeader = new List<string>();
        if (thaoTac.TryGetProperty("parameters", out var thamSo) && thamSo.ValueKind == JsonValueKind.Array)
        {
            tenHeader.AddRange(thamSo.EnumerateArray().Where(p => string.Equals(LayChuoi(p, "in"), "header", StringComparison.Ordinal)).Select(p => LayChuoi(p, "name") ?? string.Empty));
        }

        if (thaoTac.TryGetProperty("responses", out var phanHoi))
        {
            foreach (var p in phanHoi.EnumerateObject().Where(p => p.Value.TryGetProperty("headers", out _)))
            {
                tenHeader.AddRange(p.Value.GetProperty("headers").EnumerateObject().Select(h => h.Name));
            }
        }

        foreach (var h in tenHeader.Where(h => !HeaderChoPhep.Contains(h)))
        {
            yield return $"DT-API-06: {ten}: header '{h}' khong co trong HttpHeaderNames (header ten Anh chuan, cam header tieng Viet).";
        }
    }

    private static HashSet<string> LayLoai(JsonElement luocDo)
    {
        var tap = new HashSet<string>(StringComparer.Ordinal);
        if (!luocDo.TryGetProperty("type", out var loai))
        {
            return tap;
        }

        if (loai.ValueKind == JsonValueKind.String)
        {
            _ = tap.Add(loai.GetString()!);
        }
        else if (loai.ValueKind == JsonValueKind.Array)
        {
            foreach (var x in loai.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String && !string.Equals(x.GetString(), "null", StringComparison.Ordinal)))
            {
                _ = tap.Add(x.GetString()!);
            }
        }

        return tap;
    }

    private static string? LayChuoi(JsonElement doiTuong, string ten) =>
        doiTuong.ValueKind == JsonValueKind.Object && doiTuong.TryGetProperty(ten, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static Dictionary<string, LuatDongTu> TaoBangDongTu()
    {
        var bang = new Dictionary<string, LuatDongTu>(StringComparer.Ordinal)
        {
            ["LayDanhSach"] = new("GET", [DangRoute.KhaiNiem, DangRoute.KhaiNiemChaCon], CoHanhDong: false, ChiCuaToi: false),
            ["Lay"] = new("GET", [DangRoute.KhaiNiemId, DangRoute.KhaiNiemChaConId], CoHanhDong: false, ChiCuaToi: false),
            ["Tao"] = new("POST", [DangRoute.KhaiNiem], CoHanhDong: false, ChiCuaToi: false),
            ["CapNhat"] = new("PUT", [DangRoute.KhaiNiemId], CoHanhDong: false, ChiCuaToi: false),
            ["Xoa"] = new("DELETE", [DangRoute.KhaiNiemId], CoHanhDong: false, ChiCuaToi: false),
            ["KhoiPhuc"] = new("POST", [DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: false),
            ["TaiXuong"] = new("GET", [DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: false),
            ["Gan"] = new("POST", [DangRoute.KhaiNiemChaCon], CoHanhDong: false, ChiCuaToi: false),
            ["HuyGan"] = new("DELETE", [DangRoute.KhaiNiemChaConId], CoHanhDong: false, ChiCuaToi: false),
            ["DangKy"] = new("POST", [DangRoute.KhaiNiemHanhDong, DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: true),
            ["HuyDangKy"] = new("POST", [DangRoute.KhaiNiemHanhDong, DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: true),
            ["TaoLai"] = new("POST", [DangRoute.KhaiNiemHanhDong, DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: true),
            ["XacNhan"] = new("POST", [DangRoute.KhaiNiemHanhDong, DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: true),
            ["DoiMatKhau"] = new("POST", [DangRoute.HanhDongCuaToi], CoHanhDong: true, ChiCuaToi: true),
        };
        foreach (var dongTu in new[] { "TaiLen", "Xuat", "Nhap", "KiemTraToanVen" })
        {
            bang[dongTu] = new("POST", [DangRoute.KhaiNiemHanhDong], CoHanhDong: true, ChiCuaToi: false);
        }

        foreach (var dongTu in new[] { "Khoa", "MoKhoa", "ThuHoi", "KichHoat", "HuyKichHoat", "DatLaiMatKhau", "DatLaiMfa", "Gui", "GuiLai", "DanhDauDaDoc", "ChayNgay", "RutLai" })
        {
            bang[dongTu] = new("POST", [DangRoute.KhaiNiemIdHanhDong], CoHanhDong: true, ChiCuaToi: false);
        }

        return bang;
    }
}
