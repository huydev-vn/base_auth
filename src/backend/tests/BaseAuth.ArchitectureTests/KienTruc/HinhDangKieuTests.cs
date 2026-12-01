using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// KTB-AT-10, 12, 14, 16, 18, 19, 20, 34, 35, 40 (REF): reflection tren assembly Foundation that va tren module thu <c>ToChuc</c> bien dich bang Roslyn
/// (module chua co trong khung). Moi luat co mot ca vi pham phai bi bat.
/// </summary>
public sealed class HinhDangKieuTests
{
    private static readonly IReadOnlyList<Type> KieuFoundation = [.. Assemblies.Foundation.SelectMany(a => a.GetTypes())];

    [Fact]
    public void Foundation_KhiDuyetReflection_KhongViPhamLuatHinhDangKieu()
    {
        var viPham = HinhDangKieuLuat.KiemTraAt10(KieuFoundation)
            .Concat(HinhDangKieuLuat.KiemTraAt12(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt14(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt16(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt18Va19(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt20(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt34(KieuFoundation))
            .Concat(HinhDangKieuLuat.KiemTraAt35(Assemblies.Foundation))
            .Concat(HinhDangKieuLuat.KiemTraAt40(KieuFoundation))
            .ToList();

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void FoundationContracts_KhiDemIntegrationEvent_DungHai()
    {
        KieuFoundation.Count(k => HinhDangKieuLuat.LaFoundationContracts(k) && k.IsClass && typeof(BaseAuth.Foundation.Contracts.IntegrationEvent).IsAssignableFrom(k) && k != typeof(BaseAuth.Foundation.Contracts.IntegrationEvent)).ShouldBe(2);
    }

    [Fact]
    public void ModuleThuDung_KhiApDungMoiLuatReflection_KhongViPham()
    {
        var assembly = MauModuleThu.BienDichVoi("ModuleThuDung");
        var kieu = assembly.GetTypes();

        HinhDangKieuLuat.KiemTraAt10(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt12(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt14(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt16(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt18Va19(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt20(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt34(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt35([assembly]).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt40(kieu).ShouldBeEmpty();
    }

    [Fact]
    public void DbContext_KhiNamNgoaiInfrastructureHoacTrungLap_ThatBai()
    {
        var ngoai = MauModuleThu.BienDichVoi("ModuleThuAt10Ngoai", "namespace BaseAuth.Modules.ToChuc.Domain; public sealed class DbThuNgoai : Microsoft.EntityFrameworkCore.DbContext { }");
        HinhDangKieuLuat.KiemTraAt10(ngoai.GetTypes()).ShouldContain(v => v.Contains("KTB-AT-10", StringComparison.Ordinal) && v.Contains("DbThuNgoai", StringComparison.Ordinal));

        var doi = MauModuleThu.BienDichVoi("ModuleThuAt10Doi", "namespace BaseAuth.Modules.ToChuc.Infrastructure; public sealed class ToChucKhacDbContext : Microsoft.EntityFrameworkCore.DbContext { }");
        HinhDangKieuLuat.KiemTraAt10(doi.GetTypes()).ShouldContain(v => v.Contains("co 2 kieu", StringComparison.Ordinal));

        var saiTen = ModuleThu.BienDich("ModuleThuAt10SaiTen", "namespace BaseAuth.Modules.ToChuc.Infrastructure; public sealed class KhacDbContext : Microsoft.EntityFrameworkCore.DbContext { }");
        HinhDangKieuLuat.KiemTraAt10(saiTen.GetTypes()).ShouldContain(v => v.Contains("ten phai la ToChucDbContext", StringComparison.Ordinal));
    }

    [Fact]
    public void Entity_KhiCoSetterPublicHoacCollectionKhongChiDoc_ThatBai()
    {
        var assembly = MauModuleThu.BienDichVoi(
            "ModuleThuAt12",
            """
            using BaseAuth.Foundation.Domain.Entities;
            namespace BaseAuth.Modules.ToChuc.Domain;
            public sealed class ChucVuThu(DonViId id) : Entity<DonViId>(id) { public string Ten { get; set; } = ""; public List<string> DanhSach { get; } = []; public string TenInit { get; init; } = ""; }
            """);

        var viPham = HinhDangKieuLuat.KiemTraAt12(assembly.GetTypes());

        viPham.ShouldContain(v => v.Contains("ChucVuThu.Ten]", StringComparison.Ordinal) && v.Contains("setter public", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("ChucVuThu.TenInit]", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("ChucVuThu.DanhSach]", StringComparison.Ordinal) && v.Contains("IReadOnlyList", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public record SuKienKhongSealed(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);", "phai sealed")]
    [InlineData("public sealed record SuKienSet(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId) { public string Ten { get; set; } = \"\"; }", "init-only")]
    [InlineData("public sealed record SuKienKieuLa(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId) { public Dictionary<string, object> Map { get; init; } = []; }", "ngoai tap cho phep")]
    [InlineData("public sealed record SuKienEntity(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId, BaseAuth.Modules.ToChuc.Domain.DonVi DonVi) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);", "ngoai tap cho phep")]
    public void IntegrationEvent_KhiViPhamHinhDang_ThatBai(string kieuViPham, string noiDung)
    {
        var assembly = MauModuleThu.BienDichVoi($"ModuleThuAt14{Math.Abs(kieuViPham.GetHashCode(StringComparison.Ordinal))}", "using BaseAuth.Foundation.Contracts; namespace BaseAuth.Modules.ToChuc.Contracts; " + kieuViPham);

        HinhDangKieuLuat.KiemTraAt14(assembly.GetTypes()).ShouldContain(v => v.Contains("KTB-AT-14", StringComparison.Ordinal) && v.Contains(noiDung, StringComparison.Ordinal));
    }

    [Fact]
    public void IntegrationEvent_KhiNamNgoaiContracts_ThatBai()
    {
        var assembly = MauModuleThu.BienDichVoi("ModuleThuAt14Ngoai", "using BaseAuth.Foundation.Contracts; namespace BaseAuth.Modules.ToChuc.Application; public sealed record SuKienNgoai(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);");

        HinhDangKieuLuat.KiemTraAt14(assembly.GetTypes()).ShouldContain(v => v.Contains("phai o *.Contracts", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public sealed record MoTaCommand(string Ten) : Mediator.ICommand<Result<Guid>>;", "co 0 MoTaHandler")]
    [InlineData("public sealed record BoCommand(string Ten) : Mediator.ICommand<Result<Guid>>; public class BoHandler : Mediator.ICommandHandler<BoCommand, Result<Guid>> { public ValueTask<Result<Guid>> Handle(BoCommand c, CancellationToken t) => default; } public sealed class BoValidator : FluentValidation.AbstractValidator<BoCommand> { }", "phai sealed")]
    [InlineData("public sealed record SaiCommand(string Ten) : Mediator.ICommand<int>; public sealed class SaiHandler : Mediator.ICommandHandler<SaiCommand, int> { public ValueTask<int> Handle(SaiCommand c, CancellationToken t) => default; } public sealed class SaiValidator : FluentValidation.AbstractValidator<SaiCommand> { }", "Result")]
    [InlineData("public sealed record ThieuCommand(string Ten) : Mediator.ICommand<Result<Guid>>; public sealed class ThieuHandler : Mediator.ICommandHandler<ThieuCommand, Result<Guid>> { public ValueTask<Result<Guid>> Handle(ThieuCommand c, CancellationToken t) => default; }", "Validator")]
    [InlineData("public class LopEndpoint { public static void MapLopEndpoint(object b) { } }", "static class")]
    [InlineData("public static class HaiEndpoint { public static void MapHaiEndpoint(object b) { } public static void MapKhac(object b) { } }", "dung mot phuong thuc")]
    public void Slice_KhiViPhamHinhDang_ThatBai(string kieuViPham, string noiDung)
    {
        var tenNamespace = $"Slice{Math.Abs(kieuViPham.GetHashCode(StringComparison.Ordinal))}";
        var assembly = MauModuleThu.BienDichVoi($"ModuleThuAt16{tenNamespace}", $"using BaseAuth.Foundation.Domain.Results; namespace BaseAuth.Modules.ToChuc.Application.Features.{tenNamespace}; " + kieuViPham);

        HinhDangKieuLuat.KiemTraAt16(assembly.GetTypes()).ShouldContain(v => v.Contains("KTB-AT-16", StringComparison.Ordinal) && v.Contains(noiDung, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("Task<DonViDto> GetDonViAsync(Guid id, CancellationToken cancellationToken);", "bat dau Lay")]
    [InlineData("Task<DonViDto> LayKhacAsync(Guid id);", "CancellationToken")]
    [InlineData("DonViDto LayDongBo(Guid id, CancellationToken cancellationToken);", "Task<T>")]
    [InlineData("Task<IQueryable<DonViDto>> LayDanhSachAsync(CancellationToken cancellationToken);", "ngoai Contracts")]
    [InlineData("Task<BaseAuth.Modules.ToChuc.Domain.DonVi> LayEntityAsync(CancellationToken cancellationToken);", "ngoai Contracts")]
    [InlineData("Task<DonViDto> LayTheoAsync(System.Linq.Expressions.Expression<Func<DonViDto, bool>> dieuKien, CancellationToken cancellationToken);", "khong duoc phep")]
    public void GiaoDienApi_KhiViPhamHinhDang_ThatBai(string phuongThuc, string noiDung)
    {
        var ten = $"IKhac{Math.Abs(phuongThuc.GetHashCode(StringComparison.Ordinal))}Api";
        var assembly = ModuleThu.BienDich($"ModuleThuAt18{ten}", MauModuleThu.Domain, MauModuleThu.Contracts, $"using BaseAuth.Modules.ToChuc.Contracts; namespace BaseAuth.Modules.ToChuc.Contracts; public interface {ten} {{ {phuongThuc} }}");

        HinhDangKieuLuat.KiemTraAt18Va19(assembly.GetTypes()).ShouldContain(v => v.Contains("KTB-AT-18", StringComparison.Ordinal) && v.Contains(noiDung, StringComparison.Ordinal));
    }

    [Fact]
    public void CaiDatApi_KhiSaiTenHoacSaiNoiDat_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "ModuleThuAt19",
            MauModuleThu.Domain,
            MauModuleThu.Contracts,
            "using BaseAuth.Modules.ToChuc.Contracts; namespace BaseAuth.Modules.ToChuc.Infrastructure; public sealed class ToChucApiThu : IToChucApi { public Task<DonViDto> LayDonViAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(new DonViDto(id, \"x\")); }");

        HinhDangKieuLuat.KiemTraAt18Va19(assembly.GetTypes()).ShouldContain(v => v.Contains("KTB-AT-19", StringComparison.Ordinal) && v.Contains("ToChucApiThu", StringComparison.Ordinal));
    }

    [Fact]
    public void DomainEvent_KhiNamNgoaiDomainHoacHandlerSaiModule_ThatBai()
    {
        var ngoai = MauModuleThu.BienDichVoi("ModuleThuAt20Ngoai", "using BaseAuth.Foundation.Domain.Entities; namespace BaseAuth.Modules.ToChuc.Application; public sealed record SuKienSaiNoi(Guid Id, DateTimeOffset ThoiDiemTao) : DomainEvent(Id, ThoiDiemTao);");
        HinhDangKieuLuat.KiemTraAt20(ngoai.GetTypes()).ShouldContain(v => v.Contains("DomainEvent phai o *.Domain", StringComparison.Ordinal));

        var khacModule = ModuleThu.BienDich(
            "ModuleThuAt20Khac",
            MauModuleThu.Domain,
            "using BaseAuth.Foundation.Application.Messaging; using BaseAuth.Modules.ToChuc.Domain; namespace BaseAuth.Modules.PhanQuyen.Application; public sealed class HandlerSaiModule : IDomainEventConsumer<DonViDaTaoDomainEvent> { public ValueTask Handle(DonViDaTaoDomainEvent suKien, CancellationToken cancellationToken) => default; }");
        HinhDangKieuLuat.KiemTraAt20(khacModule.GetTypes()).ShouldContain(v => v.Contains("handler cua DonViDaTaoDomainEvent", StringComparison.Ordinal));
    }

    [Fact]
    public void DbSet_KhiKhongPhaiAggregateRoot_ThatBai()
    {
        var assembly = MauModuleThu.BienDichVoi(
            "ModuleThuAt34",
            "using Microsoft.EntityFrameworkCore; namespace BaseAuth.Modules.ToChuc.Application; public sealed class BanGhiThu { } public interface IKhacDbContext { DbSet<BanGhiThu> BanGhi { get; } }");

        HinhDangKieuLuat.KiemTraAt34(assembly.GetTypes()).ShouldHaveSingleItem().ShouldContain("BanGhiThu");
    }

    [Fact]
    public void InternalsVisibleTo_KhiTroToiAssemblyKhongPhaiTestCuaCungProject_ThatBai()
    {
        var khac = ModuleThu.BienDich("ModuleThuAt35Khac", "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"BaseAuth.Khac\")] namespace X; public sealed class Y { }");
        HinhDangKieuLuat.KiemTraAt35([khac]).ShouldHaveSingleItem().ShouldContain("BaseAuth.Khac");

        var dung = ModuleThu.BienDich("ModuleThuAt35Dung", "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"ModuleThuAt35Dung.UnitTests\")] namespace X; public sealed class Y { }");
        HinhDangKieuLuat.KiemTraAt35([dung]).ShouldBeEmpty();
    }

    [Fact]
    public void IdentityUser_KhiKeThuaNgoaiTaiKhoan_ThatBai()
    {
        var khac = ModuleThu.BienDich("ModuleThuAt40Khac", "namespace BaseAuth.Modules.ToChuc.Domain; public sealed class NguoiDungKhac : Microsoft.AspNetCore.Identity.IdentityUser<Guid> { }");
        HinhDangKieuLuat.KiemTraAt40(khac.GetTypes()).ShouldHaveSingleItem().ShouldContain("chi TaiKhoan");

        var taiKhoan = ModuleThu.BienDich(
            "ModuleThuAt40TaiKhoan",
            "namespace BaseAuth.Modules.DinhDanh.Domain; public sealed class TaiKhoan : Microsoft.AspNetCore.Identity.IdentityUser<Guid> { public string HoTen { get; set; } = \"\"; }");
        var viPham = HinhDangKieuLuat.KiemTraAt40(taiKhoan.GetTypes());
        viPham.ShouldContain(v => v.Contains("IAggregateRoot", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("TaiKhoan.HoTen", StringComparison.Ordinal));
    }
}
