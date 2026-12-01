using System.Text.RegularExpressions;
using BaseAuth.Api.IntegrationTests.Versioning;

namespace BaseAuth.Api.IntegrationTests.Authorization;

/// <summary>
/// Luat phan quyen tren route (DT-QH-04, API-12, BM-TQ-01): route <c>/api/</c> nghiep vu co dung mot policy la permission code ton tai trong hang <c>*QuyenHan</c>; route <c>cua-toi</c> chi yeu cau
/// xac thuc, khong permission code; <c>AllowAnonymous</c> chi o danh sach dong (route ngoai <c>/api/</c> theo API-12; route an danh duoi <c>/api/</c> theo lop hang cua DinhDanh, kem rate limiting ten rieng).
/// </summary>
internal static partial class LuatQuyenHan
{
    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauMaQuyenHan();

    /// <summary>Kiem mot route <c>/api/</c>. <paramref name="tapMaQuyenHan"/>: moi gia tri hang <c>*QuyenHan</c> trong assembly nap; <paramref name="routeAnDanhChoPhep"/>: mau route an danh da khai bao (rong khi chua co module DinhDanh).</summary>
    public static IReadOnlyList<string> KiemTraRouteApi(RouteThu route, TuDienUrl tuDien, IReadOnlySet<string> tapMaQuyenHan, IReadOnlySet<string> routeAnDanhChoPhep)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(tuDien);

        var ten = $"{route.PhuongThuc} {route.Mau}";
        if (route.AnDanh)
        {
            return KiemTraAnDanhDuoiApi(route, routeAnDanhChoPhep);
        }

        var loi = new List<string>();
        foreach (var cs in route.ChinhSach.Where(c => !string.IsNullOrWhiteSpace(c.Roles)))
        {
            loi.Add($"DT-QH-04: {ten}: dung Roles = '{cs.Roles}' (cam, API-12: chi policy permission code).");
        }

        var policy = route.ChinhSach.Where(c => !string.IsNullOrWhiteSpace(c.Policy)).Select(c => c.Policy!).ToList();
        _ = LuatDuongDan.KiemTraRouteApi(route.Mau, tuDien, out var phanTich);
        if (phanTich is { CuaToi: true })
        {
            if (route.ChinhSach.Count == 0)
            {
                loi.Add($"DT-QH-04: {ten}: route cua-toi phai RequireAuthorization() (yeu cau xac thuc).");
            }

            loi.AddRange(policy.Select(p => $"DT-QH-04: {ten}: route cua-toi khong duoc co permission code/policy '{p}' (DT-API-10)."));
            return loi;
        }

        if (policy.Count != 1)
        {
            loi.Add($"DT-QH-04: {ten}: phai co dung mot policy permission code, hien co {policy.Count}.");
            return loi;
        }

        var ma = policy[0];
        if (!MauMaQuyenHan().IsMatch(ma))
        {
            loi.Add($"DT-QH-04: {ten}: policy '{ma}' khong khop DT-QH-01 (<Module>.<KhaiNiem>.<HanhDong>; cam chuoi literal tu dat).");
        }
        else if (!tuDien.TapTenModule.Contains(ma[..ma.IndexOf('.', StringComparison.Ordinal)]))
        {
            loi.Add($"DT-QH-04: {ten}: permission '{ma}' co module ngoai tap M.");
        }
        else if (!tapMaQuyenHan.Contains(ma))
        {
            loi.Add($"DT-QH-04: {ten}: permission '{ma}' khong ton tai trong hang <TenModule>QuyenHan.");
        }

        return loi;
    }

    private static List<string> KiemTraAnDanhDuoiApi(RouteThu route, IReadOnlySet<string> routeAnDanhChoPhep)
    {
        var ten = $"{route.PhuongThuc} {route.Mau}";
        var loi = new List<string>();
        if (!routeAnDanhChoPhep.Contains(LuatDuongDan.ChuanHoa(route.Mau)))
        {
            loi.Add($"DT-QH-04: {ten}: AllowAnonymous ngoai danh sach route an danh (API-12: chi lop hang cua DinhDanh).");
        }

        if (string.IsNullOrWhiteSpace(route.RateLimiting))
        {
            loi.Add($"DT-QH-04: {ten}: route an danh phai co rate limiting ten rieng (API-12).");
        }

        return loi;
    }

    /// <summary>Route khong bat dau <c>/api/</c>: chi cac route cua API-12 duoc <c>AllowAnonymous</c> (<paramref name="laDevelopment"/>: <c>/scalar</c> va <c>/openapi</c> o Development).</summary>
    public static IReadOnlyList<string> KiemTraAnDanhNgoaiApi(RouteThu route, bool laDevelopment)
    {
        ArgumentNullException.ThrowIfNull(route);

        if (!route.AnDanh)
        {
            return [];
        }

        var mau = route.Mau;
        var hopLe = mau is "/health/live" or "/health/ready"
            || mau.StartsWith("/connect/", StringComparison.Ordinal)
            || mau.StartsWith("/.well-known/", StringComparison.Ordinal)
            || (laDevelopment && (string.Equals(mau, "/scalar", StringComparison.Ordinal) || mau.StartsWith("/scalar/", StringComparison.Ordinal) || mau.StartsWith("/openapi/", StringComparison.Ordinal)));
        return hopLe ? [] : [$"DT-QH-04: {route.PhuongThuc} {mau}: AllowAnonymous ngoai danh sach API-12 (/health/live|ready, /connect/*, /.well-known/*, /openapi va /scalar o Development)."];
    }
}
