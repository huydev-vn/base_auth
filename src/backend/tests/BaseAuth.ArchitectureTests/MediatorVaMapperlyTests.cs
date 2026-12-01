using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>KTB-AT-24 (chi host Api tham chieu bo sinh ma Mediator), KTB-AT-38 va ADR-0009 QD 2 (Mapperly bat buoc hai chieu, chan doan la loi build).</summary>
public sealed class MediatorVaMapperlyTests
{
    private const string BoSinhMaMediator = "Mediator.SourceGenerator";

    [Fact]
    public void Csproj_KhiQuetMoiProject_ChiHostApiThamChieuMediatorSourceGenerator()
    {
        var coBoSinh = new List<string>();
        foreach (var tep in ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.csproj"))
        {
            var goi = XDocument.Load(tep).Descendants("PackageReference").Select(p => p.Attribute("Include")?.Value);
            if (goi.Contains(BoSinhMaMediator, StringComparer.Ordinal))
            {
                coBoSinh.Add(Path.GetFileNameWithoutExtension(tep));
            }
        }

        coBoSinh.ShouldBe(["BaseAuth.Api"]);
    }

    [Fact]
    public void Csproj_KhiQuetMoiProject_MediatorSourceGeneratorKhongLotRaProjectPhuThuoc()
    {
        var tep = Path.Combine(ThuMucRepo.Backend, "Hosts", "BaseAuth.Api", "BaseAuth.Api.csproj");

        var thamChieu = XDocument.Load(tep).Descendants("PackageReference")
            .Single(p => string.Equals(p.Attribute("Include")?.Value, BoSinhMaMediator, StringComparison.Ordinal));

        thamChieu.Attribute("PrivateAssets")?.Value.ShouldBe("all");
    }

    [Fact]
    public void ProgramApi_KhiDocCauHinhMediator_PipelineGhiLogNgoaiCungRoiValidationVaPhaiLaMangLiteral()
    {
        var noiDung = File.ReadAllText(Path.Combine(ThuMucRepo.Backend, "Hosts", "BaseAuth.Api", "Program.cs"));

        noiDung.ShouldContain("options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];");
        noiDung.ShouldContain("options.ServiceLifetime = ServiceLifetime.Scoped;");
    }

    [Fact]
    public void EditorConfig_KhiDocQuyTacMapperly_ChanDoanThieuAnhXaLaLoiBuild()
    {
        var noiDung = File.ReadAllLines(Path.Combine(ThuMucRepo.Backend, ".editorconfig"));

        noiDung.ShouldContain("dotnet_diagnostic.RMG012.severity = error", StringComparer.Ordinal);
        noiDung.ShouldContain("dotnet_diagnostic.RMG020.severity = error", StringComparer.Ordinal);
    }

    [Fact]
    public void MauMapperly_KhiDocKhaiBaoMacDinh_BatBuocAnhXaCaHaiPhia()
    {
        var mau = File.ReadAllText(Path.Combine(ThuMucRepo.Backend, "Foundation", "BaseAuth.Foundation.Application", "Mapping", "MapperlyMacDinh.cs"));

        mau.ShouldContain("[assembly: MapperDefaults(RequiredMappingStrategy = RequiredMappingStrategy.Both)]");
    }

    [Fact]
    public void DirectoryBuildTargets_KhiDoc_ThemMauMapperlyChoMoiAssemblyApplicationCuaModule()
    {
        var tep = XDocument.Load(Path.Combine(ThuMucRepo.Backend, "Directory.Build.targets"));

        var nhom = tep.Descendants("ItemGroup").Single(g => g.Attribute("Condition")?.Value.Contains(".Modules.", StringComparison.Ordinal) == true);
        nhom.Attribute("Condition")!.Value.ShouldContain(".Application");
        nhom.Elements("Compile").Single().Attribute("Include")!.Value.ShouldEndWith("Foundation/BaseAuth.Foundation.Application/Mapping/MapperlyMacDinh.cs");
    }

    [Fact]
    public void DirectoryPackages_KhiDocPhienBan_GhimDungBonGoiFoundationApplication()
    {
        var phienBan = XDocument.Load(Path.Combine(ThuMucRepo.Backend, "Directory.Packages.props")).Descendants("PackageVersion")
            .ToDictionary(p => p.Attribute("Include")!.Value, p => p.Attribute("Version")!.Value, StringComparer.Ordinal);

        foreach (var goi in new[] { "Mediator.Abstractions", "Mediator.SourceGenerator", "FluentValidation", "Microsoft.Extensions.Caching.Hybrid", "Riok.Mapperly" })
        {
            phienBan.ShouldContainKey(goi);
            phienBan[goi].ShouldMatch(@"^\d+\.\d+\.\d+$");
        }

        phienBan["Mediator.Abstractions"].ShouldBe(phienBan["Mediator.SourceGenerator"]);
    }
}
