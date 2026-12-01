using System.Text.RegularExpressions;
using BaseAuth.Foundation.Api.Versioning;

namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>
/// Luat duong dan HTTP (DT-API-01, DT-API-03, DT-API-07) tren mau route (<c>RoutePattern.RawText</c>) hoac duong dan OpenAPI: khong phu thuoc host nen kiem duoc bang mau dung va mau vi pham.
/// Moi ham tra danh sach vi pham dang <c>"DT-API-xx: &lt;route&gt;: &lt;ly do&gt;"</c>; rong = hop le.
/// </summary>
internal static partial class LuatDuongDan
{
    /// <summary>Doan <c>cua-toi</c> (DT-API-10).</summary>
    public const string DoanCuaToi = "cua-toi";

    // Nguyen van regex DT-API-01 (dat-ten.md muc 7, "Kiem chung").
    [GeneratedRegex(@"^/api/v[1-9][0-9]*/[a-z]+(-[a-z]+)*(/cua-toi)?(/[a-z0-9]+(-[a-z0-9]+)*(/\{(id|ma)\}(/[a-z0-9]+(-[a-z0-9]+)*)?|/\{[a-z][A-Za-z0-9]*Id\}/[a-z0-9]+(-[a-z0-9]+)*(/\{[a-z][A-Za-z0-9]*Id\})?|/[a-z0-9]+(-[a-z0-9]+)*)?)?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MauDtApi01();

    [GeneratedRegex(@"\{(?<ten>[A-Za-z_][A-Za-z0-9_]*)(:[^}]*)?\}", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ThamSoRoute();

    [GeneratedRegex(@"^\{(id|ma)\}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ThamSoId();

    [GeneratedRegex(@"^\{(?<ten>[a-z][A-Za-z0-9]*)Id\}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ThamSoKhaiNiemId();

    /// <summary>
    /// Dua mau route cua Minimal API ve dang trong DT-API-01: <c>v{version:apiVersion}</c> va <c>v{version}</c> (OpenAPI) -> <c>v1</c> (moi major cung mot hinh dang), bo rang buoc tham so (<c>{id:guid}</c> -> <c>{id}</c>);
    /// khong bo dau <c>?</c> hay <c>*</c> nen tham so tuy chon/catch-all van bi regex tu choi.
    /// </summary>
    public static string ChuanHoa(string mau)
    {
        ArgumentNullException.ThrowIfNull(mau);

        // RawText cua endpoint co "v{version:apiVersion}"; duong dan trong tai lieu OpenAPI da bo rang buoc ("v{version}").
        var voiPhienBan = mau.Replace("v{version:apiVersion}", "v1", StringComparison.Ordinal).Replace("v{version}", "v1", StringComparison.Ordinal);
        return ThamSoRoute().Replace(voiPhienBan, khop => "{" + khop.Groups["ten"].Value + "}");
    }

    /// <summary>Route <c>/api/...</c>: DT-API-01 (regex nguyen van, module thuoc M, doan tinh co trong tu dien, vi tri khai niem/hanh dong) va DT-API-03 (ten tham so route).</summary>
    public static IReadOnlyList<string> KiemTraRouteApi(string mau, TuDienUrl tuDien, out PhanTichRoute? phanTich)
    {
        ArgumentNullException.ThrowIfNull(tuDien);

        phanTich = null;
        var route = ChuanHoa(mau);
        if (!MauDtApi01().IsMatch(route))
        {
            return [$"DT-API-01: {mau}: khong khop regex DT-API-01 (/api/v{{major}}/{{module}}[/cua-toi]/{{phan con lai}}, kebab chu thuong, tham so {{id}}/{{ma}}/{{<khaiNiem>Id}})."];
        }

        var doan = route.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var moduleKebab = doan[2];
        var phan = doan.Skip(3).ToList();
        var cuaToi = phan.Count > 0 && string.Equals(phan[0], DoanCuaToi, StringComparison.Ordinal);
        if (cuaToi)
        {
            phan.RemoveAt(0);
        }

        var loi = new List<string>();
        if (!tuDien.ModuleTheoDoan.ContainsKey(moduleKebab))
        {
            loi.Add($"DT-API-01: {mau}: module '{moduleKebab}' khong thuoc tap M (tu dien muc 2).");
        }

        if (phan.Count == 0)
        {
            loi.Add($"DT-API-01: {mau}: thieu phan con lai sau module{(cuaToi ? " va cua-toi" : string.Empty)} (phai la mot trong dang 1 -> 7).");
            return loi;
        }

        if (phan.Contains(DoanCuaToi, StringComparer.Ordinal))
        {
            loi.Add($"DT-API-10: {mau}: '{DoanCuaToi}' chi duoc dung ngay sau module.");
            return loi;
        }

        var dang = XacDinhDang(phan, cuaToi);
        if (dang.Count == 0)
        {
            loi.Add($"DT-API-01: {mau}: phan con lai '{string.Join('/', phan)}' khong thuoc dang 1 -> 7.");
            return loi;
        }

        loi.AddRange(KiemTraDoanTinh(mau, phan, dang, tuDien));
        loi.AddRange(KiemTraThamSo(mau, phan, dang));
        phanTich = new PhanTichRoute(moduleKebab, cuaToi, dang, phan);
        return loi;
    }

    /// <summary>Route khong bat dau <c>/api/</c> chi duoc thuoc tap DT-API-07 (<paramref name="laDevelopment"/>: <c>/scalar</c> chi o Development; <paramref name="coBff"/>: <c>/bff/*</c> chi o host Bff).</summary>
    public static IReadOnlyList<string> KiemTraRouteNgoaiApi(string mau, TuDienUrl tuDien, bool laDevelopment, bool coBff)
    {
        ArgumentNullException.ThrowIfNull(tuDien);

        var route = mau.Length > 1 ? mau.TrimEnd('/') : mau;
        if (HopLeNgoaiApi(route, tuDien, laDevelopment, coBff))
        {
            return [];
        }

        return [$"DT-API-07: {mau}: route khong bat dau /api/ nam ngoai tap cho phep (OIDC /connect/*, /.well-known/*, /bff/* chi o Bff, /health/live|ready, /openapi/v1.json, /scalar chi o Development, /hubs/<module-kebab>)."];
    }

    /// <summary><c>vai-tro</c> -> <c>vaiTro</c>.</summary>
    internal static string Camel(string kebab)
    {
        var phan = kebab.Split('-');
        return phan[0] + string.Concat(phan.Skip(1).Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
    }

    /// <summary>Kebab cua dinh danh Pascal, dung <c>TenKebab</c> cua Foundation (<c>DatLaiMfa</c> -> <c>dat-lai-mfa</c>).</summary>
    internal static string Kebab(string pascal) => ApiVersionEndpointExtensions.TenKebab(pascal);

    private static bool HopLeNgoaiApi(string route, TuDienUrl tuDien, bool laDevelopment, bool coBff)
    {
        string[] coDinh =
        [
            "/connect/authorize", "/connect/token", "/connect/userinfo", "/connect/logout", "/connect/revoke", "/connect/introspect",
            "/.well-known/openid-configuration", "/.well-known/jwks",
            "/health/live", "/health/ready",
            "/openapi/v1.json",
            // Mau cua MapOpenApi (khop /openapi/v1.json khi chay); cung mot route (API-20).
            "/openapi/{documentName}.json",
        ];
        if (coDinh.Contains(route, StringComparer.Ordinal))
        {
            return true;
        }

        if (coBff && route is "/bff/login" or "/bff/logout" or "/bff/session")
        {
            return true;
        }

        if (laDevelopment && (string.Equals(route, "/scalar", StringComparison.Ordinal) || route.StartsWith("/scalar/", StringComparison.Ordinal)))
        {
            return true;
        }

        const string tienToHub = "/hubs/";
        if (route.StartsWith(tienToHub, StringComparison.Ordinal))
        {
            var phan = route[tienToHub.Length..].Split('/');
            return tuDien.ModuleTheoDoan.ContainsKey(phan[0]) && (phan.Length == 1 || (phan.Length == 2 && string.Equals(phan[1], "negotiate", StringComparison.Ordinal)));
        }

        return false;
    }

    private static List<DangRoute> XacDinhDang(List<string> phan, bool cuaToi)
    {
        var loai = new string(phan.Select(p => p.StartsWith('{') ? (ThamSoId().IsMatch(p) ? 'i' : 'x') : 'l').ToArray());
        var dang = new List<DangRoute>();
        switch (loai)
        {
            case "l":
                dang.Add(DangRoute.KhaiNiem);
                if (cuaToi)
                {
                    dang.Add(DangRoute.HanhDongCuaToi);
                }

                break;
            case "ll":
                dang.Add(DangRoute.KhaiNiemHanhDong);
                break;
            case "li":
                dang.Add(DangRoute.KhaiNiemId);
                break;
            case "lil":
                dang.Add(DangRoute.KhaiNiemIdHanhDong);
                break;
            case "lxl":
                dang.Add(DangRoute.KhaiNiemChaCon);
                break;
            case "lxlx":
                dang.Add(DangRoute.KhaiNiemChaConId);
                break;
            default:
                break;
        }

        return dang;
    }

    private static IEnumerable<string> KiemTraDoanTinh(string mau, List<string> phan, List<DangRoute> dang, TuDienUrl tuDien)
    {
        // Vi tri khai niem / hanh dong theo dang; mot doan duy nhat sau cua-toi co the la khai niem (dang 1) hoac hanh dong (dang 7).
        var viTriKhaiNiem = new List<int>();
        var viTriHanhDong = new List<int>();
        var khaiNiemHoacHanhDong = new List<int>();
        if (dang.Contains(DangRoute.HanhDongCuaToi))
        {
            khaiNiemHoacHanhDong.Add(0);
        }
        else
        {
            viTriKhaiNiem.Add(0);
        }

        if (dang.Contains(DangRoute.KhaiNiemHanhDong))
        {
            viTriHanhDong.Add(1);
        }

        if (dang.Contains(DangRoute.KhaiNiemIdHanhDong))
        {
            viTriHanhDong.Add(2);
        }

        if (dang.Contains(DangRoute.KhaiNiemChaCon) || dang.Contains(DangRoute.KhaiNiemChaConId))
        {
            viTriKhaiNiem.Add(2);
        }

        foreach (var vi in viTriKhaiNiem.Where(vi => !tuDien.KhaiNiem.Contains(phan[vi])))
        {
            yield return TuDienUrl.LaDoanChiChoGiaoDien(phan[vi])
                ? $"DT-API-01: {mau}: doan khai niem '{phan[vi]}' chi danh cho route giao dien quan tri, API dung doan khac (tu dien muc 3.2)."
                : $"DT-API-01: {mau}: doan khai niem '{phan[vi]}' khong co trong cot Doan URL cua tu dien.";
        }

        foreach (var vi in viTriHanhDong.Where(vi => !tuDien.DoanDongTu.Contains(phan[vi])))
        {
            yield return $"DT-API-01: {mau}: doan hanh dong '{phan[vi]}' khong phai doan URL cua dong tu chuan (tu dien muc 3.10).";
        }

        foreach (var vi in khaiNiemHoacHanhDong.Where(vi => !tuDien.KhaiNiem.Contains(phan[vi]) && !tuDien.DoanDongTu.Contains(phan[vi])))
        {
            yield return $"DT-API-01: {mau}: doan '{phan[vi]}' sau cua-toi khong phai khai niem (cot Doan URL) cung khong phai dong tu chuan (tu dien muc 3).";
        }
    }

    private static IEnumerable<string> KiemTraThamSo(string mau, List<string> phan, List<DangRoute> dang)
    {
        // DT-API-03: {<khaiNiem>Id} la camelCase cua khai niem lien truoc (cha: doan 0; con: doan 2).
        if (!dang.Contains(DangRoute.KhaiNiemChaCon) && !dang.Contains(DangRoute.KhaiNiemChaConId))
        {
            yield break;
        }

        var cha = ThamSoKhaiNiemId().Match(phan[1]).Groups["ten"].Value;
        if (!string.Equals(cha, Camel(phan[0]), StringComparison.Ordinal))
        {
            yield return $"DT-API-03: {mau}: tham so cha '{phan[1]}' phai la '{{{Camel(phan[0])}Id}}' (camelCase cua khai niem '{phan[0]}').";
        }

        if (dang.Contains(DangRoute.KhaiNiemChaConId))
        {
            var con = ThamSoKhaiNiemId().Match(phan[3]).Groups["ten"].Value;
            if (!string.Equals(con, Camel(phan[2]), StringComparison.Ordinal))
            {
                yield return $"DT-API-03: {mau}: tham so con '{phan[3]}' phai la '{{{Camel(phan[2])}Id}}' (camelCase cua khai niem con '{phan[2]}').";
            }
        }
    }
}
