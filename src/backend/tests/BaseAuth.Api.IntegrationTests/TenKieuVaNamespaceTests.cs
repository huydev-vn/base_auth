using System.Reflection;
using BaseAuth.Api;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// DT-NET-09 (kiem chung bang reflection): ten kieu (ke ca kieu long, bo hau to <c>`n</c>) khong trung doan namespace nao cua cac assembly <c>BaseAuth.*</c>
/// ma host Api keo vao. ADR-0024 (rui ro 3): chia thu muc theo tinh nang them nhieu doan namespace moi (<c>Results</c>, <c>Errors</c>, <c>Http</c>, <c>Security</c>...).
/// Test nay khong can Docker; pham vi la cac assembly host Api tham chieu truc tiep va gian tiep, nen module moi chi duoc kiem sau khi host tham chieu no.
/// </summary>
public sealed class TenKieuVaNamespaceTests
{
    private const string TienToAssembly = "BaseAuth.";

    [Fact]
    public void Assembly_KhiDuyetMoiKieuBaseAuth_TenKieuKhongTrungDoanNamespace()
    {
        var assembly = LietKeAssemblyBaseAuth();
        assembly.Count.ShouldBeGreaterThanOrEqualTo(5, "phai thay it nhat 5 assembly BaseAuth.* (host Api va cac project Foundation)");

        var viPham = TimTrungTenKieuVaDoanNamespace(assembly.SelectMany(LayKieu));

        viPham.ShouldBeEmpty("DT-NET-09: doi ten kieu hoac thu muc/namespace. " + string.Join("; ", viPham));
    }

    [Fact]
    public void TimTrung_KhiTenKieuTrungDoanNamespace_PhatHien()
    {
        (string Namespace, string Ten)[] kieu = [("BaseAuth.Foundation.Api.Http", "Http"), ("BaseAuth.Foundation.Api", "Khac`1")];

        TimTrungTenKieuVaDoanNamespace(kieu).ShouldContain(v => v.Contains("Http", StringComparison.Ordinal));
    }

    [Fact]
    public void TimTrung_KhiBoHauToThamSoKieu_VanPhatHien()
    {
        (string Namespace, string Ten)[] kieu = [("BaseAuth.Foundation.Domain.Results", "Results`1"), ("BaseAuth.Foundation.Domain", "Khac")];

        TimTrungTenKieuVaDoanNamespace(kieu).ShouldNotBeEmpty();
    }

    [Fact]
    public void TimTrung_KhiKhongTrung_KhongViPham()
    {
        (string Namespace, string Ten)[] kieu = [("BaseAuth.Foundation.Api.Http", "HttpHeaderNames"), ("BaseAuth.Foundation.Domain.Results", "Result`1")];

        TimTrungTenKieuVaDoanNamespace(kieu).ShouldBeEmpty();
    }

    private static List<string> TimTrungTenKieuVaDoanNamespace(IEnumerable<(string Namespace, string Ten)> kieu)
    {
        var danhSach = kieu.ToList();
        var doan = danhSach
            .SelectMany(k => k.Namespace.Split('.', StringSplitOptions.RemoveEmptyEntries))
            .ToHashSet(StringComparer.Ordinal);

        return danhSach
            .Select(k => (k.Namespace, Ten: BoHauToThamSo(k.Ten)))
            .Where(k => doan.Contains(k.Ten))
            .Select(k => $"{k.Namespace}.{k.Ten}")
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    private static string BoHauToThamSo(string ten)
    {
        var viTri = ten.IndexOf('`', StringComparison.Ordinal);
        return viTri < 0 ? ten : ten[..viTri];
    }

    private static IEnumerable<(string Namespace, string Ten)> LayKieu(Assembly assembly) =>
        assembly.GetTypes()
            .Where(k => !k.Name.Contains('<', StringComparison.Ordinal) && k.Namespace is not null && LaNamespaceBaseAuth(k.Namespace))
            .Select(k => (k.Namespace!, k.Name));

    // Chi xet namespace cua BaseAuth: kieu sinh boi thu vien ben thu ba (vd. Mediator.Mediator do source generator dat vao host) nam ngoai pham vi DT-NET-09.
    private static bool LaNamespaceBaseAuth(string ns) =>
        string.Equals(ns, "BaseAuth", StringComparison.Ordinal) || ns.StartsWith(TienToAssembly, StringComparison.Ordinal);

    private static List<Assembly> LietKeAssemblyBaseAuth()
    {
        var daThay = new Dictionary<string, Assembly>(StringComparer.Ordinal);
        var hangDoi = new Queue<Assembly>();
        hangDoi.Enqueue(typeof(ApiEntryPoint).Assembly);

        while (hangDoi.TryDequeue(out var hienTai))
        {
            var ten = hienTai.GetName().Name ?? string.Empty;
            if (!ten.StartsWith(TienToAssembly, StringComparison.Ordinal) || !daThay.TryAdd(ten, hienTai))
            {
                continue;
            }

            foreach (var thamChieu in hienTai.GetReferencedAssemblies().Where(t => t.Name?.StartsWith(TienToAssembly, StringComparison.Ordinal) == true))
            {
                hangDoi.Enqueue(Assembly.Load(thamChieu));
            }
        }

        return [.. daThay.Values];
    }
}
