using System.Text.Json;
using System.Text.RegularExpressions;

namespace BaseAuth.Api.IntegrationTests.Configuration;

/// <summary>
/// Luat ten khoa cau hinh <c>appsettings*.json</c> (DT-KHAC-06, DT-KHAC-07): khoa cap 1 chi <c>Modules</c>, <c>Foundation</c> va tap giu Anh (host Bff them <c>Bff</c>); <c>Modules:&lt;TenModule&gt;</c> thuoc M;
/// <c>Foundation:&lt;TenOptions bo Options&gt;</c> co kieu <c>&lt;Ten&gt;Options</c>; khoa <c>ConnectionStrings</c> thuoc ten tai nguyen kebab; khoa <c>FeatureManagement</c> la <c>&lt;Module&gt;.&lt;TenTinhNang&gt;</c>.
/// </summary>
internal static partial class LuatCauHinh
{
    private static readonly HashSet<string> KhoaCap1GiuAnh = new(StringComparer.Ordinal)
    {
        "Serilog", "OpenTelemetry", "RateLimiting", "ConnectionStrings", "FeatureManagement", "Logging", "AllowedHosts", "Kestrel",
    };

    /// <summary>Ten tai nguyen Aspire/chuoi ket noi (DT-KHAC-06): <c>postgres</c>, <c>&lt;maduan&gt;-db</c>, <c>valkey</c>, <c>mailpit</c>, <c>clamav</c>, <c>kho-doi-tuong</c>.</summary>
    private static readonly HashSet<string> TenTaiNguyen = new(StringComparer.Ordinal) { "postgres", "baseauth-db", "valkey", "mailpit", "clamav", "kho-doi-tuong" };

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Pascal();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HaiDoanPascal();

    /// <summary>Kiem noi dung mot tep <c>appsettings*.json</c>; <paramref name="tapTenOptionsFoundation"/> la tap ten Options trong Foundation (<c>SecurityHeaders</c> khi co <c>SecurityHeadersOptions</c>).</summary>
    public static IReadOnlyList<string> KiemTra(string noiDungJson, string tenTep, bool laHostBff, IReadOnlySet<string> tapModule, IReadOnlySet<string> tapTenOptionsFoundation)
    {
        ArgumentNullException.ThrowIfNull(noiDungJson);

        using var tai = JsonDocument.Parse(noiDungJson, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        var loi = new List<string>();
        if (tai.RootElement.ValueKind != JsonValueKind.Object)
        {
            return [$"DT-KHAC-06: {tenTep}: goc tep phai la doi tuong JSON."];
        }

        foreach (var cap1 in tai.RootElement.EnumerateObject())
        {
            switch (cap1.Name)
            {
                case "Modules":
                    loi.AddRange(KiemTraModules(tenTep, cap1.Value, tapModule));
                    break;
                case "Foundation":
                    loi.AddRange(KiemTraFoundation(tenTep, cap1.Value, tapTenOptionsFoundation));
                    break;
                case "Bff" when laHostBff:
                    break;
                case "ConnectionStrings":
                    loi.AddRange(KiemTraTenCon(tenTep, cap1));
                    break;
                case "FeatureManagement":
                    loi.AddRange(KiemTraFeatureFlag(tenTep, cap1.Value, tapModule));
                    break;
                case "ReverseProxy":
                    loi.Add($"DT-KHAC-06: {tenTep}: khong dung section ReverseProxy, route/cluster YARP khai bao trong ma (KTB-BFF-01).");
                    break;
                default:
                    if (!KhoaCap1GiuAnh.Contains(cap1.Name))
                    {
                        loi.Add($"DT-KHAC-06: {tenTep}: khoa cap 1 {cap1.Name} khong thuoc Modules, Foundation{(laHostBff ? ", Bff" : string.Empty)} hoac tap giu Anh ({string.Join(", ", KhoaCap1GiuAnh.Order(StringComparer.Ordinal))}).");
                    }

                    break;
            }
        }

        return loi;
    }

    private static IEnumerable<string> KiemTraModules(string tenTep, JsonElement modules, IReadOnlySet<string> tapModule)
    {
        if (modules.ValueKind != JsonValueKind.Object)
        {
            yield return $"DT-KHAC-06: {tenTep}: Modules phai la doi tuong Modules:<TenModule>:<TenOptions>.";
            yield break;
        }

        foreach (var m in modules.EnumerateObject())
        {
            if (!tapModule.Contains(m.Name))
            {
                yield return $"DT-KHAC-06: {tenTep}: Modules:{m.Name}: ten module khong thuoc tap M.";
                continue;
            }

            if (m.Value.ValueKind != JsonValueKind.Object)
            {
                yield return $"DT-KHAC-06: {tenTep}: Modules:{m.Name} phai la doi tuong Modules:<TenModule>:<TenOptions bo Options>.";
                continue;
            }

            foreach (var o in m.Value.EnumerateObject().Where(o => !Pascal().IsMatch(o.Name) || o.Name.EndsWith("Options", StringComparison.Ordinal)))
            {
                yield return $"DT-KHAC-06: {tenTep}: Modules:{m.Name}:{o.Name} phai la PascalCase khong dau, ten Options bo hau to Options.";
            }
        }
    }

    private static IEnumerable<string> KiemTraFoundation(string tenTep, JsonElement foundation, IReadOnlySet<string> tapTenOptions)
    {
        if (foundation.ValueKind != JsonValueKind.Object)
        {
            yield return $"DT-KHAC-06: {tenTep}: Foundation phai la doi tuong Foundation:<TenOptions bo Options>.";
            yield break;
        }

        foreach (var o in foundation.EnumerateObject())
        {
            if (!Pascal().IsMatch(o.Name) || o.Name.EndsWith("Options", StringComparison.Ordinal))
            {
                yield return $"DT-KHAC-06: {tenTep}: Foundation:{o.Name} phai la PascalCase khong dau, ten Options bo hau to Options.";
            }
            else if (!tapTenOptions.Contains(o.Name))
            {
                yield return $"DT-KHAC-06: {tenTep}: Foundation:{o.Name} khong co kieu {o.Name}Options trong Foundation.";
            }
        }
    }

    private static IEnumerable<string> KiemTraTenCon(string tenTep, JsonProperty cha)
    {
        if (cha.Value.ValueKind != JsonValueKind.Object)
        {
            yield break;
        }

        foreach (var con in cha.Value.EnumerateObject().Where(c => !TenTaiNguyen.Contains(c.Name)))
        {
            yield return $"DT-KHAC-06: {tenTep}: ConnectionStrings:{con.Name} phai la ten tai nguyen kebab Anh (postgres, baseauth-db, valkey, mailpit, clamav, kho-doi-tuong).";
        }
    }

    private static IEnumerable<string> KiemTraFeatureFlag(string tenTep, JsonElement cacCo, IReadOnlySet<string> tapModule)
    {
        if (cacCo.ValueKind != JsonValueKind.Object)
        {
            yield break;
        }

        foreach (var co in cacCo.EnumerateObject())
        {
            if (!HaiDoanPascal().IsMatch(co.Name) || !tapModule.Contains(co.Name[..co.Name.IndexOf('.', StringComparison.Ordinal)]))
            {
                yield return $"DT-KHAC-07: {tenTep}: FeatureManagement:{co.Name} phai la <Module>.<TenTinhNang> voi Module thuoc M.";
            }
        }
    }
}
