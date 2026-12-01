using System.Text.RegularExpressions;

namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>
/// Luat dat ten endpoint tren <see cref="RouteThu"/> (DT-API-09 phia ma: <c>WithName</c> = ten slice, dung mot tag la ten module Pascal, metadata module khop duong dan; KTB-AT-26: moi <c>&lt;S&gt;Endpoint</c>
/// cua <c>*.Application</c> co route ten <c>&lt;S&gt;</c>).
/// </summary>
internal static partial class LuatRouteHost
{
    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenSlice();

    /// <summary>DT-API-09 cho mot route <c>/api/</c>.</summary>
    public static IReadOnlyList<string> KiemTraTenVaTag(RouteThu route, TuDienUrl tuDien)
    {
        ArgumentNullException.ThrowIfNull(route);
        ArgumentNullException.ThrowIfNull(tuDien);

        var ten = $"{route.PhuongThuc} {route.Mau}";
        var loi = new List<string>();
        if (route.Ten is null || !TenSlice().IsMatch(route.Ten))
        {
            loi.Add($"DT-API-09: {ten}: WithName phai la ten slice PascalCase khong dau (operationId), hien la {route.Ten ?? "(khong co)"}.");
        }

        var moduleDuongDan = LayModuleTuDuongDan(route.Mau, tuDien);
        if (route.Tag.Count != 1)
        {
            loi.Add($"DT-API-09: {ten}: phai co dung mot tag (ten module Pascal), hien co {route.Tag.Count}.");
        }
        else if (!tuDien.TapTenModule.Contains(route.Tag[0]))
        {
            loi.Add($"DT-API-09: {ten}: tag {route.Tag[0]} khong thuoc tap module M.");
        }
        else if (moduleDuongDan is not null && !string.Equals(route.Tag[0], moduleDuongDan, StringComparison.Ordinal))
        {
            loi.Add($"DT-API-09: {ten}: tag {route.Tag[0]} khac module cua duong dan {moduleDuongDan}.");
        }

        if (moduleDuongDan is not null && !string.Equals(route.TenModule, moduleDuongDan, StringComparison.Ordinal))
        {
            loi.Add($"DT-API-09: {ten}: metadata module cua nhom route la {route.TenModule ?? "(khong co)"}, duong dan thuoc module {moduleDuongDan}.");
        }

        return loi;
    }

    /// <summary>Ten endpoint (<c>WithName</c>) khong trung nhau giua cac route <c>/api/</c> (DT-API-09, DT-NET-06).</summary>
    public static IReadOnlyList<string> KiemTraTenDuyNhat(IEnumerable<RouteThu> route)
    {
        ArgumentNullException.ThrowIfNull(route);

        return
        [
            .. route.Where(r => r.Ten is not null).GroupBy(r => r.Ten, StringComparer.Ordinal).Where(g => g.Count() > 1)
                .Select(g => $"DT-API-09: ten endpoint {g.Key} xuat hien o {g.Count()} route ({string.Join(", ", g.Select(r => r.PhuongThuc + " " + r.Mau))})."),
        ];
    }

    /// <summary>KTB-AT-26: moi slice co route tuong ung (<paramref name="tenSlice"/>: <c>TaoVaiTro</c>).</summary>
    public static IReadOnlyList<string> KiemTraSliceCoRoute(IEnumerable<string> tenSlice, IEnumerable<RouteThu> route)
    {
        ArgumentNullException.ThrowIfNull(tenSlice);
        ArgumentNullException.ThrowIfNull(route);

        var tenRoute = route.Select(r => r.Ten).Where(t => t is not null).ToHashSet(StringComparer.Ordinal);
        return [.. tenSlice.Where(s => !tenRoute.Contains(s)).Select(s => $"KTB-AT-26: slice {s} co {s}Endpoint nhung khong co route ten {s} trong EndpointDataSource cua host.")];
    }

    private static string? LayModuleTuDuongDan(string mau, TuDienUrl tuDien)
    {
        var doan = LuatDuongDan.ChuanHoa(mau).Split('/', StringSplitOptions.RemoveEmptyEntries);
        return doan.Length > 2 && tuDien.ModuleTheoDoan.TryGetValue(doan[2], out var module) ? module : null;
    }
}
