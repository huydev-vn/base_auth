using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// Luat hinh dang kieu bang reflection cua KTB-TEST-02 (REF): KTB-AT-10, 12, 14, 16, 18, 19, 20, 34, 35, 40. Moi ham nhan danh sach kieu (assembly that
/// hoac module thu bien dich bang Roslyn) va tra vi pham co ma luat, kieu vi pham va ly do.
/// </summary>
internal static partial class HinhDangKieuLuat
{
    private static readonly string[] DongTuLayDoc = ["Lay", "Co", "La", "Da"];

    /// <summary>Vi tri module cua kieu theo namespace <c>&lt;goc&gt;.Modules.&lt;M&gt;.&lt;Tang&gt;</c>; <c>Module</c> rong khi kieu khong thuoc module.</summary>
    public static (string Module, string Tang) ViTri(Type kieu)
    {
        var khop = KhopNamespaceModule().Match(kieu.Namespace ?? string.Empty);
        return khop.Success ? (khop.Groups["m"].Value, khop.Groups["tang"].Value) : (string.Empty, string.Empty);
    }

    public static bool LaTang(Type kieu, string tang) => string.Equals(ViTri(kieu).Tang, tang, StringComparison.Ordinal);

    public static bool CungViTri(Type kieu, string module, string tang) => ViTri(kieu) is var v && string.Equals(v.Module, module, StringComparison.Ordinal) && string.Equals(v.Tang, tang, StringComparison.Ordinal);

    public static bool LaFoundationContracts(Type kieu) =>
        string.Equals(kieu.Namespace, "BaseAuth.Foundation.Contracts", StringComparison.Ordinal);

    /// <summary>KTB-AT-10: moi <c>*.Modules.M.Infrastructure</c> co dung mot <c>DbContext</c> ten <c>MDbContext</c> trien khai <c>IMDbContext</c> o Application; khong assembly nao khac co kieu ke thua <c>DbContext</c> (tru lop nen cua Foundation.Infrastructure).</summary>
    public static List<string> KiemTraAt10(IReadOnlyList<Type> kieu)
    {
        var viPham = new List<string>();
        var dbContext = kieu.Where(k => k.IsClass && typeof(DbContext).IsAssignableFrom(k)).ToList();
        foreach (var k in dbContext.Where(k => !(LaTang(k, "Infrastructure") || (k.IsAbstract && k.Namespace?.StartsWith("BaseAuth.Foundation.Infrastructure", StringComparison.Ordinal) == true))))
        {
            viPham.Add($"KTB-AT-10 [{k.FullName}]: kieu ke thua DbContext ngoai *.Modules.<M>.Infrastructure");
        }

        foreach (var module in kieu.Select(ViTri).Where(v => string.Equals(v.Tang, "Infrastructure", StringComparison.Ordinal)).Select(v => v.Module).Distinct(StringComparer.Ordinal))
        {
            var cuaModule = dbContext.Where(k => CungViTri(k, module, "Infrastructure") && !k.IsAbstract).ToList();
            if (cuaModule.Count != 1)
            {
                viPham.Add($"KTB-AT-10 [{module}.Infrastructure]: co {cuaModule.Count} kieu ke thua DbContext, phai dung 1");
                continue;
            }

            var ten = $"{module}DbContext";
            if (!string.Equals(cuaModule[0].Name, ten, StringComparison.Ordinal))
            {
                viPham.Add($"KTB-AT-10 [{cuaModule[0].FullName}]: ten phai la {ten}");
            }

            if (!cuaModule[0].GetInterfaces().Any(i => string.Equals(i.Name, $"I{ten}", StringComparison.Ordinal) && CungViTri(i, module, "Application")))
            {
                viPham.Add($"KTB-AT-10 [{cuaModule[0].FullName}]: phai trien khai I{ten} o *.Modules.{module}.Application");
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-12: thuoc tinh public cua entity/aggregate root khong co setter public; collection la <c>IReadOnlyCollection</c>/<c>IReadOnlyList</c>.</summary>
    public static List<string> KiemTraAt12(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(LaEntityHoacAggregateRoot))
        {
            foreach (var p in k.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (p.SetMethod is { IsPublic: true })
                {
                    viPham.Add($"KTB-AT-12 [{k.FullName}.{p.Name}]: setter public (khong cho phep ca init)");
                }

                if (LaCollection(p.PropertyType) && !LaCollectionChiDoc(p.PropertyType))
                {
                    viPham.Add($"KTB-AT-12 [{k.FullName}.{p.Name}]: collection kieu {p.PropertyType.Name} phai khai bao IReadOnlyCollection<T>/IReadOnlyList<T>");
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-14: integration event o <c>*.Contracts</c>, sealed record, thuoc tinh init-only kieu thuoc tap KTB-GT-06; Foundation.Contracts co dung 2 kieu.</summary>
    public static List<string> KiemTraAt14(IReadOnlyList<Type> kieu)
    {
        var viPham = new List<string>();
        var suKien = kieu.Where(k => k.IsClass && k != typeof(IntegrationEvent) && typeof(IntegrationEvent).IsAssignableFrom(k)).ToList();
        foreach (var k in suKien)
        {
            if (!(LaTang(k, "Contracts") || LaFoundationContracts(k)))
            {
                viPham.Add($"KTB-AT-14 [{k.FullName}]: integration event phai o *.Contracts");
            }

            if (!k.IsSealed)
            {
                viPham.Add($"KTB-AT-14 [{k.FullName}]: phai sealed");
            }

            if (k.GetMethod("<Clone>$") is null)
            {
                viPham.Add($"KTB-AT-14 [{k.FullName}]: phai la record");
            }

            foreach (var p in k.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (!LaInitOnly(p))
                {
                    viPham.Add($"KTB-AT-14 [{k.FullName}.{p.Name}]: thuoc tinh phai init-only");
                }

                if (!KieuChoPhepTrongEvent(p.PropertyType))
                {
                    viPham.Add($"KTB-AT-14 [{k.FullName}.{p.Name}]: kieu {p.PropertyType.Name} ngoai tap cho phep KTB-GT-06 (BCL nguyen thuy, enum/record Contracts, collection cua chung)");
                }
            }
        }

        var soFoundation = suKien.Count(LaFoundationContracts);
        if (suKien.Any(LaFoundationContracts) && soFoundation != 2)
        {
            viPham.Add($"KTB-AT-14 [Foundation.Contracts]: co {soFoundation} integration event, phai dung 2");
        }

        return viPham;
    }

    /// <summary>KTB-AT-16: slice <c>&lt;S&gt;Command</c>/<c>&lt;S&gt;Query</c> co dung mot <c>&lt;S&gt;Handler</c>, <c>Result</c>, <c>&lt;S&gt;Validator</c>; sealed; <c>&lt;S&gt;Endpoint</c> static co dung mot <c>Map&lt;S&gt;Endpoint</c>.</summary>
    public static List<string> KiemTraAt16(IReadOnlyList<Type> kieu)
    {
        var viPham = new List<string>();
        var application = kieu.Where(k => LaTang(k, "Application") && k.DeclaringType is null).ToList();

        foreach (var k in application.Where(k => !k.IsAbstract && (HauTo(k, "Handler") || HauTo(k, "Command") || HauTo(k, "Query") || HauTo(k, "Validator")) && !k.IsSealed))
        {
            viPham.Add($"KTB-AT-16 [{k.FullName}]: kieu *Handler/*Command/*Query/*Validator phai sealed");
        }

        foreach (var lenh in application.Where(k => HauTo(k, "Command") || HauTo(k, "Query")))
        {
            var hau = HauTo(lenh, "Command") ? "Command" : "Query";
            var slice = lenh.Name[..^hau.Length];
            var cungNamespace = application.Where(k => string.Equals(k.Namespace, lenh.Namespace, StringComparison.Ordinal)).ToList();

            var handler = cungNamespace.Where(k => string.Equals(k.Name, slice + "Handler", StringComparison.Ordinal)).ToList();
            if (handler.Count != 1)
            {
                viPham.Add($"KTB-AT-16 [{lenh.FullName}]: co {handler.Count} {slice}Handler cung namespace, phai dung 1");
            }
            else if (!TraVeResult(lenh, handler[0]))
            {
                viPham.Add($"KTB-AT-16 [{handler[0].FullName}]: TResponse phai la Result/Result<T>");
            }

            if (lenh.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Length > 0
                && cungNamespace.Count(k => string.Equals(k.Name, slice + "Validator", StringComparison.Ordinal)) != 1)
            {
                viPham.Add($"KTB-AT-16 [{lenh.FullName}]: co thuoc tinh public nen phai co dung mot {slice}Validator cung namespace");
            }
        }

        foreach (var endpoint in application.Where(k => HauTo(k, "Endpoint")))
        {
            var slice = endpoint.Name[..^"Endpoint".Length];
            var phuongThuc = endpoint.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => !m.IsSpecialName).ToList();
            if (!(endpoint.IsAbstract && endpoint.IsSealed))
            {
                viPham.Add($"KTB-AT-16 [{endpoint.FullName}]: Endpoint phai la static class");
            }

            if (phuongThuc.Count != 1 || !string.Equals(phuongThuc[0].Name, $"Map{slice}Endpoint", StringComparison.Ordinal))
            {
                viPham.Add($"KTB-AT-16 [{endpoint.FullName}]: phai co dung mot phuong thuc public Map{slice}Endpoint");
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-18, 19: hinh dang <c>I&lt;M&gt;Api</c> o Contracts va cai dat <c>&lt;M&gt;Api</c> o Application.</summary>
    public static List<string> KiemTraAt18Va19(IReadOnlyList<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var giaoDien in kieu.Where(k => k.IsInterface && LaTang(k, "Contracts") && KhopTenApi().IsMatch(k.Name)))
        {
            var module = ViTri(giaoDien).Module;
            foreach (var m in giaoDien.GetMethods())
            {
                KiemTraPhuongThucApi(giaoDien, m, viPham);
            }

            foreach (var caiDat in kieu.Where(k => k.IsClass && giaoDien.IsAssignableFrom(k)))
            {
                if (!string.Equals(caiDat.Name, $"{module}Api", StringComparison.Ordinal) || !CungViTri(caiDat, module, "Application"))
                {
                    viPham.Add($"KTB-AT-19 [{caiDat.FullName}]: cai dat {giaoDien.Name} phai ten {module}Api, nam trong *.Modules.{module}.Application");
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-20: kieu ke thua <c>DomainEvent</c> chi o <c>*.Domain</c>; handler domain event o <c>*.Application</c> cung module voi event.</summary>
    public static List<string> KiemTraAt20(IReadOnlyList<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k.IsClass && k != typeof(DomainEvent) && typeof(DomainEvent).IsAssignableFrom(k)))
        {
            if (!LaTang(k, "Domain") && !string.Equals(k.Namespace, "BaseAuth.Foundation.Domain.Entities", StringComparison.Ordinal))
            {
                viPham.Add($"KTB-AT-20 [{k.FullName}]: DomainEvent phai o *.Domain");
            }
        }

        foreach (var handler in kieu.Where(k => k.IsClass && !k.IsAbstract))
        {
            foreach (var suKien in handler.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDomainEventConsumer<>)).Select(i => i.GetGenericArguments()[0]))
            {
                if (!LaTang(handler, "Application") || !string.Equals(ViTri(handler).Module, ViTri(suKien).Module, StringComparison.Ordinal))
                {
                    viPham.Add($"KTB-AT-20 [{handler.FullName}]: handler cua {suKien.Name} phai o *.Modules.{ViTri(suKien).Module}.Application");
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-34: moi <c>DbSet&lt;T&gt;</c> trong <c>I&lt;M&gt;DbContext</c> co <c>T</c> trien khai <c>IAggregateRoot</c>.</summary>
    public static List<string> KiemTraAt34(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var giaoDien in kieu.Where(k => k.IsInterface && LaTang(k, "Application") && KhopTenDbContext().IsMatch(k.Name)))
        {
            foreach (var p in giaoDien.GetProperties().Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)))
            {
                var t = p.PropertyType.GetGenericArguments()[0];
                if (!typeof(IAggregateRoot).IsAssignableFrom(t))
                {
                    viPham.Add($"KTB-AT-34 [{giaoDien.FullName}.{p.Name}]: DbSet<{t.Name}> nhung {t.Name} khong trien khai IAggregateRoot");
                }
            }
        }

        return viPham;
    }

    /// <summary>KTB-AT-35: khong <c>InternalsVisibleTo</c> toi assembly khong phai test (<c>&lt;ten&gt;.UnitTests</c>/<c>.IntegrationTests</c>) cua cung project.</summary>
    public static List<string> KiemTraAt35(IEnumerable<Assembly> assembly)
    {
        var viPham = new List<string>();
        foreach (var a in assembly)
        {
            var ten = a.GetName().Name!;
            foreach (var thuocTinh in a.GetCustomAttributes<InternalsVisibleToAttribute>())
            {
                var dich = thuocTinh.AssemblyName.Split(',')[0].Trim();
                if (!string.Equals(dich, ten + ".UnitTests", StringComparison.Ordinal) && !string.Equals(dich, ten + ".IntegrationTests", StringComparison.Ordinal))
                {
                    viPham.Add($"KTB-AT-35 [{ten}]: InternalsVisibleTo {dich} khong phai test cua cung project");
                }
            }
        }

        return viPham;
    }

    /// <summary>
    /// KTB-AT-40: tap kieu ke thua <c>IdentityUser&lt;&gt;</c> (assembly khong test) chi gom <c>BaseAuth.Modules.DinhDanh.Domain.TaiKhoan</c>; <c>TaiKhoan</c> trien khai <c>IAggregateRoot</c>
    /// va thuoc tinh tu khai bao khong co setter public.
    /// </summary>
    public static List<string> KiemTraAt40(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        var nguoiDung = kieu.Where(k => k.IsClass && KeThuaIdentityUser(k)).ToList();
        foreach (var k in nguoiDung.Where(k => !string.Equals(k.FullName, "BaseAuth.Modules.DinhDanh.Domain.TaiKhoan", StringComparison.Ordinal)))
        {
            viPham.Add($"KTB-AT-40 [{k.FullName}]: chi TaiKhoan duoc ke thua IdentityUser<>");
        }

        foreach (var taiKhoan in nguoiDung.Where(k => string.Equals(k.FullName, "BaseAuth.Modules.DinhDanh.Domain.TaiKhoan", StringComparison.Ordinal)))
        {
            if (!typeof(IAggregateRoot).IsAssignableFrom(taiKhoan))
            {
                viPham.Add($"KTB-AT-40 [{taiKhoan.FullName}]: phai trien khai IAggregateRoot");
            }

            viPham.AddRange(taiKhoan.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(p => p.SetMethod is { IsPublic: true })
                .Select(p => $"KTB-AT-40 [{taiKhoan.FullName}.{p.Name}]: thuoc tinh tu khai bao khong duoc co setter public"));
        }

        return viPham;
    }

    private static bool KeThuaIdentityUser(Type kieu)
    {
        for (var goc = kieu.BaseType; goc is not null; goc = goc.BaseType)
        {
            if (goc.IsGenericType && string.Equals(goc.GetGenericTypeDefinition().FullName, "Microsoft.AspNetCore.Identity.IdentityUser`1", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static bool LaEntityHoacAggregateRoot(Type kieu)
    {
        if (!kieu.IsClass)
        {
            return false;
        }

        if (typeof(IAggregateRoot).IsAssignableFrom(kieu))
        {
            return true;
        }

        for (var goc = kieu.BaseType; goc is not null; goc = goc.BaseType)
        {
            if (goc.IsGenericType && goc.GetGenericTypeDefinition() == typeof(Entity<>))
            {
                return true;
            }
        }

        return false;
    }

    private static bool LaCollection(Type kieu) =>
        kieu != typeof(string) && (kieu.IsArray || kieu.GetInterfaces().Append(kieu).Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)));

    private static bool LaCollectionChiDoc(Type kieu) =>
        kieu.IsGenericType && (kieu.GetGenericTypeDefinition() == typeof(IReadOnlyCollection<>) || kieu.GetGenericTypeDefinition() == typeof(IReadOnlyList<>));

    private static bool LaInitOnly(PropertyInfo thuocTinh) =>
        thuocTinh.SetMethod is not null && thuocTinh.SetMethod.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));

    private static bool KieuChoPhepTrongEvent(Type kieu)
    {
        var goc = Nullable.GetUnderlyingType(kieu) ?? kieu;
        if (goc.IsPrimitive || goc == typeof(string) || goc == typeof(Guid) || goc == typeof(decimal) || goc == typeof(DateTimeOffset) || goc == typeof(DateOnly))
        {
            return true;
        }

        if (goc.IsGenericType && LaCollection(goc))
        {
            return goc.GetGenericArguments().All(KieuChoPhepTrongEvent);
        }

        if (goc.IsEnum || goc.IsClass || goc.IsValueType)
        {
            return goc.Assembly == typeof(IntegrationEvent).Assembly || LaTang(goc, "Contracts");
        }

        return false;
    }

    private static bool HauTo(Type kieu, string hauTo) => kieu.Name.EndsWith(hauTo, StringComparison.Ordinal);

    private static bool TraVeResult(Type lenh, Type handler)
    {
        var giaoDienHandler = handler.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericArguments().Length == 2 && i.GetGenericArguments()[0] == lenh);
        if (giaoDienHandler is null)
        {
            return false;
        }

        var phanHoi = giaoDienHandler.GetGenericArguments()[1];
        var ten = phanHoi.IsGenericType ? phanHoi.GetGenericTypeDefinition().FullName : phanHoi.FullName;
        return string.Equals(ten, "BaseAuth.Foundation.Domain.Results.Result", StringComparison.Ordinal) || string.Equals(ten, "BaseAuth.Foundation.Domain.Results.Result`1", StringComparison.Ordinal);
    }

    private static void KiemTraPhuongThucApi(Type giaoDien, MethodInfo phuongThuc, List<string> viPham)
    {
        var dau = TuDienThuatNgu.ChuyenTen.TachPascal(phuongThuc.Name)[0];
        if (!DongTuLayDoc.Contains(dau, StringComparer.Ordinal))
        {
            viPham.Add($"KTB-AT-18 [{giaoDien.FullName}.{phuongThuc.Name}]: phuong thuc phai bat dau Lay, LayDanhSach, Co, La, Da");
        }

        var tra = phuongThuc.ReturnType;
        if (!(tra.IsGenericType && (tra.GetGenericTypeDefinition() == typeof(Task<>) || tra.GetGenericTypeDefinition() == typeof(ValueTask<>))))
        {
            viPham.Add($"KTB-AT-18 [{giaoDien.FullName}.{phuongThuc.Name}]: phai tra Task<T>/ValueTask<T>");
        }
        else if (!KieuChoPhepTrongApi(tra.GetGenericArguments()[0], ViTri(giaoDien).Module))
        {
            viPham.Add($"KTB-AT-18 [{giaoDien.FullName}.{phuongThuc.Name}]: kieu tra ve {tra.GetGenericArguments()[0].Name} ngoai Contracts cung module, Foundation.Contracts, System.*");
        }

        var thamSo = phuongThuc.GetParameters();
        foreach (var t in thamSo.Where(t => !KieuChoPhepTrongApi(t.ParameterType, ViTri(giaoDien).Module)))
        {
            viPham.Add($"KTB-AT-18 [{giaoDien.FullName}.{phuongThuc.Name}]: tham so {t.Name} kieu {t.ParameterType.Name} khong duoc phep");
        }

        if (thamSo.Length == 0 || thamSo[^1].ParameterType != typeof(CancellationToken))
        {
            viPham.Add($"KTB-AT-18 [{giaoDien.FullName}.{phuongThuc.Name}]: tham so cuoi phai la CancellationToken");
        }
    }

    private static bool KieuChoPhepTrongApi(Type kieu, string module)
    {
        if (kieu.IsGenericType)
        {
            var dinhNghia = kieu.GetGenericTypeDefinition();
            if (string.Equals(dinhNghia.Name, "IQueryable`1", StringComparison.Ordinal) || string.Equals(dinhNghia.Name, "Expression`1", StringComparison.Ordinal))
            {
                return false;
            }

            if (!kieu.GetGenericArguments().All(a => KieuChoPhepTrongApi(a, module)))
            {
                return false;
            }
        }

        if (kieu.IsArray)
        {
            return KieuChoPhepTrongApi(kieu.GetElementType()!, module);
        }

        var ns = kieu.Namespace ?? string.Empty;
        return ns.StartsWith("System", StringComparison.Ordinal) || LaFoundationContracts(kieu) || (LaTang(kieu, "Contracts") && string.Equals(ViTri(kieu).Module, module, StringComparison.Ordinal));
    }

    [GeneratedRegex(@"^(?<goc>[A-Za-z][A-Za-z0-9]*)\.Modules\.(?<m>[A-Z][A-Za-z0-9]*)\.(?<tang>Domain|Application|Infrastructure|Contracts)(\.|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhopNamespaceModule();

    [GeneratedRegex(@"^I[A-Z][A-Za-z0-9]*Api$", RegexOptions.None, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhopTenApi();

    [GeneratedRegex(@"^I[A-Z][A-Za-z0-9]*DbContext$", RegexOptions.None, matchTimeoutMilliseconds: 2000)]
    private static partial Regex KhopTenDbContext();
}
