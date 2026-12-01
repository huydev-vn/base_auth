using System.Reflection;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>DT-ANH-01 (hau to bat buoc theo kieu nen) va DT-NET-05 (enum).</summary>
internal static partial class DatTenLuat
{
    /// <summary>Hau to bat buoc: ten nen (class goc) hoac giao dien (generic bo tham so) quyet dinh hau to cua kieu.</summary>
    private static readonly (string HauTo, string[] Nen, string[] GiaoDien)[] QuyTacHauTo =
    [
        ("DbContext", ["Microsoft.EntityFrameworkCore.DbContext"], []),
        ("Exception", ["System.Exception"], []),
        ("Validator", ["FluentValidation.AbstractValidator`1"], []),
        ("Configuration", [], ["Microsoft.EntityFrameworkCore.IEntityTypeConfiguration`1"]),
        ("Hub", ["Microsoft.AspNetCore.SignalR.Hub", "Microsoft.AspNetCore.SignalR.Hub`1"], []),
        ("Requirement", [], ["Microsoft.AspNetCore.Authorization.IAuthorizationRequirement"]),
        ("PolicyProvider", [], ["Microsoft.AspNetCore.Authorization.IAuthorizationPolicyProvider"]),
        ("Job", [], ["Quartz.IJob"]),
    ];

    /// <summary>DT-ANH-01: hau to bat buoc theo kieu nen (DbContext, Exception, Validator, Configuration, Hub, Middleware, Requirement, PolicyProvider, Handler, Job).</summary>
    public static List<string> KiemTraHauToBatBuoc(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k.IsClass && !TuDienThuatNguKiemTra.TenLaSinhTuDong(k)))
        {
            var ten = TuDienThuatNguKiemTra.TenKhongSoNhieu(k);
            var goc = TenKieuNen(k);
            var giaoDien = k.GetInterfaces().Select(i => i.IsGenericType ? i.GetGenericTypeDefinition().FullName! : i.FullName!).ToList();

            var yeuCau = QuyTacHauTo.Where(q => q.Nen.Any(n => goc.Contains(n, StringComparer.Ordinal)) || q.GiaoDien.Any(g => giaoDien.Contains(g, StringComparer.Ordinal))).Select(q => q.HauTo).ToList();
            if (giaoDien.Any(i => i.StartsWith("Mediator.", StringComparison.Ordinal) && i.Contains("Handler", StringComparison.Ordinal))
                || goc.Contains("Microsoft.AspNetCore.Authorization.AuthorizationHandler`1", StringComparer.Ordinal))
            {
                yeuCau.Add("Handler");
            }

            if (LaMiddleware(k))
            {
                yeuCau.Add("Middleware");
            }

            viPham.AddRange(yeuCau.Where(h => !ten.EndsWith(h, StringComparison.Ordinal)).Select(h => $"DT-ANH-01 [{k.FullName}]: kieu ke thua/trien khai {h} phai co hau to {h}"));
        }

        return viPham;
    }

    /// <summary>DT-NET-05: enum khong co thanh vien <c>None</c>/<c>Unknown</c> (dung <c>KhongXacDinh = 0</c>); enum <c>[Flags]</c> dat ten <c>DanhSach...</c>.</summary>
    public static List<string> KiemTraEnum(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k.IsEnum && !TuDienThuatNguKiemTra.TenLaSinhTuDong(k)))
        {
            viPham.AddRange(Enum.GetNames(k).Where(t => t is "None" or "Unknown").Select(t => $"DT-NET-05 [{k.FullName}.{t}]: cam None/Unknown, dung KhongXacDinh = 0"));
            if (k.GetCustomAttribute<FlagsAttribute>() is not null && !k.Name.StartsWith("DanhSach", StringComparison.Ordinal))
            {
                viPham.Add($"DT-NET-05 [{k.FullName}]: enum [Flags] phai dat ten DanhSach...");
            }
        }

        return viPham;
    }

    private static bool LaMiddleware(Type kieu) =>
        kieu.GetMethod("InvokeAsync", BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly) is { } invoke
        && invoke.GetParameters().Any(p => string.Equals(p.ParameterType.FullName, "Microsoft.AspNetCore.Http.HttpContext", StringComparison.Ordinal))
        && kieu.GetConstructors().Any(c => c.GetParameters().Any(p => string.Equals(p.ParameterType.FullName, "Microsoft.AspNetCore.Http.RequestDelegate", StringComparison.Ordinal)));

    private static List<string> TenKieuNen(Type kieu)
    {
        var ten = new List<string>();
        for (var goc = kieu.BaseType; goc is not null; goc = goc.BaseType)
        {
            ten.Add(goc.IsGenericType ? goc.GetGenericTypeDefinition().FullName! : goc.FullName!);
        }

        return ten;
    }
}
