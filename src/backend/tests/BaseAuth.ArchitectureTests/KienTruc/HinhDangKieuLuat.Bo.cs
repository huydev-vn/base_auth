using Microsoft.EntityFrameworkCore.Metadata;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>KTB-AT-11 (IModel), KTB-AT-33 (Quartz.IJob), KTB-AT-44 (phan REF: thu muc/namespace Endpoints va Hub).</summary>
internal static partial class HinhDangKieuLuat
{
    /// <summary>KTB-AT-11: kieu CLR cua moi entity type thuoc assembly module M, Foundation.Infrastructure (outbox, inbox, idempotency) hoac thu vien duoc mien (tien to assembly cho phep).</summary>
    public static List<string> KiemTraAt11(IModel moHinh, string tenAssemblyModule, IReadOnlyCollection<string> tienToThuVienMien) =>
        [.. moHinh.GetEntityTypes()
            .Where(k => k.ClrType.Assembly.GetName().Name is { } ten
                        && !string.Equals(ten, tenAssemblyModule, StringComparison.Ordinal)
                        && !string.Equals(ten, "BaseAuth.Foundation.Infrastructure", StringComparison.Ordinal)
                        && !tienToThuVienMien.Any(t => ten.StartsWith(t, StringComparison.Ordinal)))
            .Select(k => $"KTB-AT-11 [{k.ClrType.FullName}]: entity thuoc assembly {k.ClrType.Assembly.GetName().Name}, ngoai module {tenAssemblyModule}, Foundation.Infrastructure va thu vien mien")];

    /// <summary>KTB-AT-33: kieu trien khai <c>Quartz.IJob</c> chi o <c>*.Infrastructure</c>, namespace ket thuc <c>.Jobs</c>.</summary>
    public static List<string> KiemTraAt33(IEnumerable<Type> kieu) =>
        [.. kieu.Where(k => k.IsClass && k.GetInterfaces().Any(i => string.Equals(i.FullName, "Quartz.IJob", StringComparison.Ordinal)))
            .Where(k => !LaTang(k, "Infrastructure") || !(k.Namespace ?? string.Empty).EndsWith(".Jobs", StringComparison.Ordinal))
            .Select(k => $"KTB-AT-33 [{k.FullName}]: job Quartz chi o *.Infrastructure, namespace ket thuc .Jobs")];

    /// <summary>KTB-AT-44 (REF): <c>Endpoints</c> chi o <c>DinhDanh.Infrastructure</c>, <c>ThongBao.Infrastructure</c>; tap kieu ke thua <c>Hub</c> la dung {<c>ThongBaoHub</c>}.</summary>
    public static List<string> KiemTraAt44(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu)
        {
            var doan = (k.Namespace ?? string.Empty).Split('.');
            if (doan.Contains("Endpoints", StringComparer.Ordinal))
            {
                var (module, tang) = ViTri(k);
                if (!string.Equals(tang, "Infrastructure", StringComparison.Ordinal) || !(string.Equals(module, "DinhDanh", StringComparison.Ordinal) || string.Equals(module, "ThongBao", StringComparison.Ordinal)))
                {
                    viPham.Add($"KTB-AT-44 [{k.FullName}]: namespace Endpoints chi co trong DinhDanh.Infrastructure, ThongBao.Infrastructure");
                }
            }

            if (k.IsClass && TenNen(k).Any(n => n.StartsWith("Microsoft.AspNetCore.SignalR.Hub", StringComparison.Ordinal)) && !string.Equals(k.Name, "ThongBaoHub", StringComparison.Ordinal))
            {
                viPham.Add($"KTB-AT-44 [{k.FullName}]: chi ThongBaoHub duoc ke thua Hub");
            }
        }

        return viPham;
    }

    private static IEnumerable<string> TenNen(Type kieu)
    {
        for (var goc = kieu.BaseType; goc is not null; goc = goc.BaseType)
        {
            yield return goc.IsGenericType ? goc.GetGenericTypeDefinition().FullName! : goc.FullName!;
        }
    }
}
