namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// Luat doc <c>.csproj</c> cua KTB-TEST-02 (CSPROJ): KTB-AT-01..05, 07, 08 (phan goi), 25, 38. Moi ham nhan danh sach project (that hoac thu)
/// va tra vi pham co ma luat, project, phu thuoc gay loi.
/// </summary>
internal static class ThamChieuProjectLuat
{
    public const string HostApi = "BaseAuth.Api";

    private static readonly string[] GoiCam = ["MediatR", "AutoMapper", "MassTransit", "FluentAssertions", "QuestPDF", "Microsoft.EntityFrameworkCore.InMemory", "Microsoft.EntityFrameworkCore.Sqlite", "SonarAnalyzer.CSharp"];

    private static readonly string[] TienToGoiCam = ["Duende.", "Hangfire"];

    /// <summary>KTB-BB-01 "Goi" cua tung project Foundation (cong StackExchange.Redis cho health check Valkey, ghi o thu-vien.md va csproj Infrastructure).</summary>
    private static readonly Dictionary<string, string[]> GoiFoundation = new(StringComparer.Ordinal)
    {
        ["Domain"] = [],
        ["Contracts"] = [],
        ["Application"] = ["Mediator.Abstractions", "FluentValidation", "Microsoft.Extensions.Caching.Hybrid"],
        ["Infrastructure"] = ["Microsoft.EntityFrameworkCore", "Npgsql.EntityFrameworkCore.PostgreSQL", "EFCore.NamingConventions", "Microsoft.Extensions.Caching.StackExchangeRedis", "Quartz.Extensions.Hosting", "StackExchange.Redis"],
        ["Api"] = ["Asp.Versioning.Http", "Microsoft.AspNetCore.OpenApi", "Scalar.AspNetCore", "Serilog", "Serilog.AspNetCore", "Serilog.Formatting.Compact", "Serilog.Sinks.OpenTelemetry"],
    };

    /// <summary>KTB-AT-01: <c>M.Domain</c> chi co <c>ProjectReference</c> toi <c>Foundation.Domain</c>.</summary>
    public static List<string> KiemTraAt01(IEnumerable<DuAnCsproj> duAn) =>
        KiemTraTapChoPhep(duAn, "KTB-AT-01", "Domain", (_, _) => ["BaseAuth.Foundation.Domain"]);

    /// <summary>KTB-AT-02: <c>M.Contracts</c> chi co <c>ProjectReference</c> toi <c>Foundation.Contracts</c>.</summary>
    public static List<string> KiemTraAt02(IEnumerable<DuAnCsproj> duAn) =>
        KiemTraTapChoPhep(duAn, "KTB-AT-02", "Contracts", (_, _) => ["BaseAuth.Foundation.Contracts"]);

    /// <summary>KTB-AT-03: <c>M.Application</c> toi <c>M.Domain</c>, <c>M.Contracts</c>, <c>Foundation.{Domain,Contracts,Application,Api}</c>, <c>N.Contracts</c>.</summary>
    public static List<string> KiemTraAt03(IEnumerable<DuAnCsproj> duAn) =>
        KiemTraTapChoPhep(duAn, "KTB-AT-03", "Application", (p, goc) => [$"{goc}.Modules.{p.Module}.Domain", $"{goc}.Modules.{p.Module}.Contracts", "BaseAuth.Foundation.Domain", "BaseAuth.Foundation.Contracts", "BaseAuth.Foundation.Application", "BaseAuth.Foundation.Api"]);

    /// <summary>KTB-AT-04: <c>M.Infrastructure</c> toi <c>M.Domain</c>, <c>M.Contracts</c>, <c>M.Application</c>, <c>Foundation.*</c>, <c>N.Contracts</c>.</summary>
    public static List<string> KiemTraAt04(IEnumerable<DuAnCsproj> duAn) =>
        KiemTraTapChoPhep(duAn, "KTB-AT-04", "Infrastructure", (p, goc) => [$"{goc}.Modules.{p.Module}.Domain", $"{goc}.Modules.{p.Module}.Contracts", $"{goc}.Modules.{p.Module}.Application", "BaseAuth.Foundation.Domain", "BaseAuth.Foundation.Contracts", "BaseAuth.Foundation.Application", "BaseAuth.Foundation.Infrastructure", "BaseAuth.Foundation.Api"]);

    /// <summary>
    /// KTB-AT-05: chi host Api va project test tham chieu <c>*.Infrastructure</c> cua module; khong project nguon nao tham chieu
    /// <c>N.Domain</c>, <c>N.Application</c>, <c>N.Infrastructure</c> tu module M.
    /// </summary>
    public static List<string> KiemTraAt05(IEnumerable<DuAnCsproj> duAn)
    {
        var viPham = new List<string>();
        foreach (var p in duAn.Where(p => !p.LaTest))
        {
            foreach (var dich in p.ThamChieuProject.Select(t => DuAnCsproj.Mau(t)).Where(d => d.LaModule))
            {
                if (string.Equals(dich.Tang, "Infrastructure", StringComparison.Ordinal) && !string.Equals(p.Ten, HostApi, StringComparison.Ordinal))
                {
                    viPham.Add($"KTB-AT-05 [{p.Ten}]: tham chieu {dich.Ten}; chi host {HostApi} va project test duoc tham chieu *.Infrastructure cua module");
                }

                if (p.LaModule && !string.Equals(p.Module, dich.Module, StringComparison.Ordinal) && !string.Equals(dich.Tang, "Contracts", StringComparison.Ordinal))
                {
                    viPham.Add($"KTB-AT-05 [{p.Ten}]: module {p.Module} tham chieu {dich.Ten} cua module {dich.Module}; chi duoc tham chieu Contracts");
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-07 (phan csproj): <c>Foundation.*</c> tuan KTB-BB-02, khong tham chieu module hay host.</summary>
    public static List<string> KiemTraAt07(IEnumerable<DuAnCsproj> duAn)
    {
        var choPhep = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["Domain"] = [],
            ["Contracts"] = [],
            ["Application"] = ["Domain", "Contracts"],
            ["Infrastructure"] = ["Domain", "Contracts", "Application"],
            ["Api"] = ["Domain", "Contracts", "Application"],
        };
        var viPham = new List<string>();
        foreach (var p in duAn.Where(p => p.LaFoundation))
        {
            if (!choPhep.TryGetValue(p.Tang, out var tapChoPhep))
            {
                viPham.Add($"KTB-AT-07 [{p.Ten}]: khong thuoc 5 project Foundation (KTB-BB-01)");
                continue;
            }

            var hopLe = tapChoPhep.Select(t => "BaseAuth.Foundation." + t).ToHashSet(StringComparer.Ordinal);
            viPham.AddRange(p.ThamChieuProject.Where(t => !hopLe.Contains(t)).Select(t => $"KTB-AT-07 [{p.Ten}]: tham chieu {t}; Foundation.{p.Tang} chi duoc tham chieu {{{string.Join(", ", tapChoPhep)}}} cua Foundation (KTB-BB-02)"));
        }

        return viPham;
    }

    /// <summary>KTB-AT-08 (phan goi): <c>*.Domain</c> khong <c>PackageReference</c> (tru DinhDanh/Identity); goi Foundation thuoc danh sach KTB-BB-01.</summary>
    public static List<string> KiemTraAt08(IEnumerable<DuAnCsproj> duAn)
    {
        var viPham = new List<string>();
        foreach (var p in duAn.Where(p => !p.LaTest))
        {
            if (string.Equals(p.Tang, "Domain", StringComparison.Ordinal) && p.LaModule)
            {
                var duocMien = string.Equals(p.Module, "DinhDanh", StringComparison.Ordinal);
                viPham.AddRange(p.ThamChieuGoi
                    .Where(g => !(duocMien && string.Equals(g.Ten, "Microsoft.Extensions.Identity.Stores", StringComparison.Ordinal)))
                    .Select(g => $"KTB-AT-08 [{p.Ten}]: PackageReference {g.Ten}; Domain khong co goi (KTB-TANG-03)"));
            }

            if (p.LaFoundation && GoiFoundation.TryGetValue(p.Tang, out var tapGoi))
            {
                viPham.AddRange(p.ThamChieuGoi.Where(g => !tapGoi.Contains(g.Ten, StringComparer.Ordinal))
                    .Select(g => $"KTB-AT-08 [{p.Ten}]: PackageReference {g.Ten} ngoai danh sach goi cua Foundation.{p.Tang} (KTB-BB-01)"));
                if (string.Equals(p.Tang, "Application", StringComparison.Ordinal))
                {
                    viPham.AddRange(p.ThamChieuGoi.Where(g => g.Ten.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal))
                        .Select(g => $"KTB-AT-08 [{p.Ten}]: Foundation.Application khong co Microsoft.EntityFrameworkCore* ({g.Ten})"));
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-25: khong goi cam KTB-PT-02 muc 3 o <c>Directory.Packages.props</c> hay <c>.csproj</c>; moi <c>PackageReference</c> khong ghi <c>Version</c> (CPM).</summary>
    public static List<string> KiemTraAt25(IEnumerable<DuAnCsproj> duAn, IEnumerable<string> goiTrongDirectoryPackages)
    {
        var viPham = new List<string>();
        bool LaGoiCam(string ten) => GoiCam.Contains(ten, StringComparer.OrdinalIgnoreCase) || TienToGoiCam.Any(t => ten.StartsWith(t, StringComparison.OrdinalIgnoreCase));

        viPham.AddRange(goiTrongDirectoryPackages.Where(LaGoiCam).Select(g => $"KTB-AT-25 [Directory.Packages.props]: goi cam {g} (KTB-PT-02 muc 3)"));
        foreach (var p in duAn)
        {
            viPham.AddRange(p.ThamChieuGoi.Where(g => LaGoiCam(g.Ten)).Select(g => $"KTB-AT-25 [{p.Ten}]: goi cam {g.Ten} (KTB-PT-02 muc 3)"));
            viPham.AddRange(p.ThamChieuGoi.Where(g => g.Version is not null).Select(g => $"KTB-AT-25 [{p.Ten}]: PackageReference {g.Ten} ghi Version {g.Version}; phai dung Central Package Management"));
        }

        return viPham;
    }

    /// <summary>KTB-AT-38: goi cua <c>*.Application</c> chi {EF Core, Mapperly}; Npgsql/OpenIddict/Quartz/Identity/Yarp khong o Application; OpenIddict+Identity chi DinhDanh.Infrastructure, Quartz chi TacVuNen.Infrastructure.</summary>
    public static List<string> KiemTraAt38(IEnumerable<DuAnCsproj> duAn)
    {
        var viPham = new List<string>();
        string[] cam = ["Npgsql", "OpenIddict", "Quartz", "Microsoft.AspNetCore.Identity", "Yarp"];
        foreach (var p in duAn.Where(p => p.LaModule))
        {
            if (string.Equals(p.Tang, "Application", StringComparison.Ordinal))
            {
                viPham.AddRange(p.ThamChieuGoi
                    .Where(g => !(string.Equals(g.Ten, "Microsoft.EntityFrameworkCore", StringComparison.Ordinal) || string.Equals(g.Ten, "Riok.Mapperly", StringComparison.Ordinal)) || cam.Any(c => g.Ten.StartsWith(c, StringComparison.Ordinal)))
                    .Select(g => $"KTB-AT-38 [{p.Ten}]: PackageReference {g.Ten}; Application chi duoc Microsoft.EntityFrameworkCore, Riok.Mapperly"));
            }

            if (string.Equals(p.Tang, "Infrastructure", StringComparison.Ordinal))
            {
                viPham.AddRange(p.ThamChieuGoi
                    .Where(g => (g.Ten.StartsWith("OpenIddict", StringComparison.Ordinal) || g.Ten.StartsWith("Microsoft.AspNetCore.Identity", StringComparison.Ordinal)) && !string.Equals(p.Module, "DinhDanh", StringComparison.Ordinal))
                    .Select(g => $"KTB-AT-38 [{p.Ten}]: {g.Ten} chi o DinhDanh.Infrastructure"));
                viPham.AddRange(p.ThamChieuGoi
                    .Where(g => g.Ten.StartsWith("Quartz", StringComparison.Ordinal) && !string.Equals(p.Module, "TacVuNen", StringComparison.Ordinal))
                    .Select(g => $"KTB-AT-38 [{p.Ten}]: {g.Ten} chi o TacVuNen.Infrastructure"));
            }
        }

        return viPham;
    }

    private static List<string> KiemTraTapChoPhep(IEnumerable<DuAnCsproj> duAn, string ma, string tang, Func<DuAnCsproj, string, string[]> tapChoPhep)
    {
        var viPham = new List<string>();
        foreach (var p in duAn.Where(p => p.LaModule && string.Equals(p.Tang, tang, StringComparison.Ordinal)))
        {
            var goc = p.Ten[..p.Ten.IndexOf(".Modules.", StringComparison.Ordinal)];
            var hopLe = tapChoPhep(p, goc).ToHashSet(StringComparer.Ordinal);
            foreach (var t in p.ThamChieuProject.Where(t => !hopLe.Contains(t) && !LaContractsModuleKhac(t, p, goc)))
            {
                viPham.Add($"{ma} [{p.Ten}]: ProjectReference {t} khong thuoc tap cho phep cua {goc}.Modules.{p.Module}.{tang}");
            }
        }

        return viPham;
    }

    // N.Contracts chi duoc phep o Application va Infrastructure (AT-03, AT-04).
    private static bool LaContractsModuleKhac(string ten, DuAnCsproj p, string goc) =>
        (string.Equals(p.Tang, "Application", StringComparison.Ordinal) || string.Equals(p.Tang, "Infrastructure", StringComparison.Ordinal))
        && ten.StartsWith($"{goc}.Modules.", StringComparison.Ordinal)
        && ten.EndsWith(".Contracts", StringComparison.Ordinal);
}
