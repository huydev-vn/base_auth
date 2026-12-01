using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;
using BaseAuth.Foundation.Contracts;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

/// <summary>Nghiem thu KTB-BB-01/02, KTB-AT-08, KTB-AT-29: Application chi co goi duoc phep, khong phu thuoc HTTP/EF Core/provider DB.</summary>
public sealed class CauTrucProjectTests
{
    private static readonly string[] GoiDuocPhep = ["Mediator.Abstractions", "FluentValidation", "Microsoft.Extensions.Caching.Hybrid"];

    private static readonly string[] ProjectDuocThamChieu = ["BaseAuth.Foundation.Domain", "BaseAuth.Foundation.Contracts"];

    private static readonly string[] TienToKieuCam =
    [
        "Microsoft.AspNetCore",
        "Microsoft.EntityFrameworkCore",
        "Npgsql",
        "System.Net.Http",
        "Mediator.SourceGenerator",
    ];

    private static readonly string[] TenKieuCam = ["ClaimsPrincipal", "ClaimsIdentity", "HttpContext", "IHttpContextAccessor", "HttpStatusCode", "StatusCodes"];

    [Fact]
    public void Csproj_KhiDocPackageReference_ChiCoGoiOCotGoiDuocThamChieuKtbBb01()
    {
        var goc = DocCsproj();

        var goi = goc.Descendants("PackageReference").Select(p => p.Attribute("Include")!.Value).ToList();

        goi.Order(StringComparer.Ordinal).ShouldBe(GoiDuocPhep.Order(StringComparer.Ordinal));
        goc.Descendants("FrameworkReference").ShouldBeEmpty();
    }

    [Fact]
    public void Csproj_KhiDocProjectReference_ChiThamChieuDomainVaContracts()
    {
        var tham = DocCsproj().Descendants("ProjectReference")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Include")!.Value.Replace('\\', '/')))
            .ToList();

        tham.Order(StringComparer.Ordinal).ShouldBe(ProjectDuocThamChieu.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Assembly_KhiDocThamChieuKieuTrongMetadata_KhongPhuThuocHttpEfCoreHoacClaimsPrincipal()
    {
        var viPham = new List<string>();
        using var luong = File.OpenRead(typeof(IModule).Assembly.Location);
        using var pe = new PEReader(luong);
        var docMetadata = pe.GetMetadataReader();

        foreach (var tham in docMetadata.TypeReferences.Select(docMetadata.GetTypeReference))
        {
            var ten = docMetadata.GetString(tham.Name);
            var khongGian = docMetadata.GetString(tham.Namespace);
            if (TienToKieuCam.Any(t => khongGian.StartsWith(t, StringComparison.Ordinal)) || TenKieuCam.Contains(ten, StringComparer.Ordinal))
            {
                viPham.Add($"{khongGian}.{ten}");
            }
        }

        viPham.ShouldBeEmpty("Application khong duoc phu thuoc HTTP, EF Core, Npgsql, ClaimsPrincipal (KTB-AT-08, KTB-AT-29).");
    }

    [Fact]
    public void Assembly_KhiDocThamChieuAssembly_KhongThamChieuModuleHoacHost()
    {
        var thamChieu = typeof(IModule).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        thamChieu.ShouldNotContain(t => t.StartsWith("BaseAuth.Modules", StringComparison.Ordinal)
            || string.Equals(t, "BaseAuth.Api", StringComparison.Ordinal)
            || string.Equals(t, "BaseAuth.Bff", StringComparison.Ordinal));
        thamChieu.ShouldContain(typeof(LoaiChuThe).Assembly.GetName().Name!, StringComparer.Ordinal);
    }

    [Fact]
    public void KieuCongKhai_KhiLietKe_MoiKieuNamTrongNamespaceGocHoacMotThuMucTinhNangCuaProject()
    {
        const string goc = "BaseAuth.Foundation.Application";
        string[] thuMuc = ["Idempotency", "Pipeline", "Querying", "Authorization", "Messaging", "Security", "Concurrency", "Mapping"];

        typeof(IModule).Assembly.GetExportedTypes()
            .ShouldAllBe(k => string.Equals(k.Namespace, goc, StringComparison.Ordinal)
                || thuMuc.Any(t => string.Equals(k.Namespace, goc + "." + t, StringComparison.Ordinal)));
    }

    private static XElement DocCsproj()
    {
        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMuc is not null && !File.Exists(Path.Combine(thuMuc.FullName, "BaseAuth.slnx")))
        {
            thuMuc = thuMuc.Parent;
        }

        thuMuc.ShouldNotBeNull("Khong tim thay BaseAuth.slnx tu thu muc chay test.");
        const string ten = "BaseAuth.Foundation.Application";
        var duongDan = Path.Combine(thuMuc.FullName, "Foundation", ten, ten + ".csproj");
        File.Exists(duongDan).ShouldBeTrue(duongDan);
        return XDocument.Load(duongDan).Root!;
    }
}
