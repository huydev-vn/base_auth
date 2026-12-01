using System.Text.RegularExpressions;
using BaseAuth.ArchitectureTests.TuDienThuatNgu;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>
/// KTB-AT-11 (IModel), 30..32 (BannedSymbols.txt), 33 (Quartz.IJob), 41 (goi setter IdentityUser), 44 (Endpoints, Hub) va phep doi chieu
/// "khong thieu quy tac": moi KTB-AT-xx trong <c>kien-truc-backend.md</c> muc 14 phai co test trong project nay, hoac nam trong danh sach chua phu (co ly do).
/// </summary>
public sealed partial class QuyTacBoSungTests
{
    /// <summary>KTB-AT chua co test o project nay: phai co ly do; test <see cref="BangQuyTac_KhiDoiChieuKtbTest02_KhongThieuQuyTac"/> bat lech hai chieu.</summary>
    private static readonly Dictionary<string, string> ChuaPhu = new(StringComparer.Ordinal)
    {
        ["KTB-AT-13"] = "integration test pg_catalog tren Testcontainers sau migration that (BaseAuth.Api.IntegrationTests, khi module co migration)",
        ["KTB-AT-22"] = "luat nhac kieu ket thuc 'LoiMiens' khong khop DT-NET-06 (<KhaiNiem>Errors); cho agent quan ly lam ro (CL-G)",
        ["KTB-AT-26"] = "integration test EndpointDataSource cua host (GD2-KT-02)",
        ["KTB-AT-43"] = "can assembly BaseAuth.Bff co hang so route/cookie va DinhDanh (GD4-BFF-01)",
    };

    [Fact]
    public void Model_KhiEntityNamNgoaiModuleFoundationVaThuVienMien_ThatBai()
    {
        var ngoai = ModuleThu.BienDich("ModelAt11Ngoai", "namespace Ngoai; public sealed class KhachThu { public Guid Id { get; set; } }");
        var assembly = ModuleThu.BienDichCoThamChieu(
            "ModelAt11Module",
            [ngoai],
            """
            using Microsoft.EntityFrameworkCore;
            using BaseAuth.Foundation.Infrastructure.Persistence;
            namespace BaseAuth.Modules.ToChuc.Infrastructure;
            public sealed class DonVi { public Guid Id { get; set; } }
            public sealed class ToChucThuDbContext(DbContextOptions<ToChucThuDbContext> options) : ModuleDbContext(options)
            {
                public override string TenSchema => "to_chuc";
                protected override void TaoMoHinh(ModelBuilder modelBuilder)
                {
                    modelBuilder.Entity<DonVi>(e => { e.ToTable("don_vi"); e.HasKey(x => x.Id); });
                    modelBuilder.Entity<Ngoai.KhachThu>(e => { e.ToTable("khach_thu"); e.HasKey(x => x.Id); });
                }
            }
            """);
        var kieu = assembly.GetType("BaseAuth.Modules.ToChuc.Infrastructure.ToChucThuDbContext")!;
        var builder = (DbContextOptionsBuilder)Activator.CreateInstance(typeof(DbContextOptionsBuilder<>).MakeGenericType(kieu))!;
        _ = builder.UseNpgsql("Host=localhost;Database=thu", (Action<NpgsqlDbContextOptionsBuilder>?)null);
        using var dbContext = (DbContext)Activator.CreateInstance(kieu, builder.Options)!;

        var viPham = HinhDangKieuLuat.KiemTraAt11(ModelEfLuat.LayMoHinh(dbContext), "ModelAt11Module", ["Microsoft.AspNetCore.", "OpenIddict."]);

        viPham.ShouldHaveSingleItem().ShouldContain("KhachThu");
    }

    [Fact]
    public void Job_KhiNamNgoaiInfrastructureJobs_ThatBai()
    {
        const string quartz = "namespace Quartz { public interface IJob { } }";
        var sai = ModuleThu.BienDich("JobAt33Sai", quartz, "namespace BaseAuth.Modules.TacVuNen.Application { public sealed class DonDepJob : Quartz.IJob { } } namespace BaseAuth.Modules.TacVuNen.Infrastructure { public sealed class GoiJob : Quartz.IJob { } }");
        HinhDangKieuLuat.KiemTraAt33(sai.GetTypes()).Count.ShouldBe(2);

        var dung = ModuleThu.BienDich("JobAt33Dung", quartz, "namespace BaseAuth.Modules.TacVuNen.Infrastructure.Jobs { public sealed class DonDepJob : Quartz.IJob { } }");
        HinhDangKieuLuat.KiemTraAt33(dung.GetTypes()).ShouldBeEmpty();
    }

    [Fact]
    public void Endpoints_KhiNamNgoaiDinhDanhThongBaoHoacHubLa_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "RefAt44",
            """
            namespace BaseAuth.Modules.ToChuc.Infrastructure.Endpoints { public sealed class SaiEndpoint { } }
            namespace BaseAuth.Modules.ThongBao.Infrastructure.Endpoints { public sealed class DungEndpoint { } }
            namespace BaseAuth.Modules.ThongBao.Infrastructure { public sealed class ThongBaoHub : Microsoft.AspNetCore.SignalR.Hub { } public sealed class KhacHub : Microsoft.AspNetCore.SignalR.Hub { } }
            """);

        var viPham = HinhDangKieuLuat.KiemTraAt44(assembly.GetTypes());

        viPham.Count.ShouldBe(2);
        viPham.ShouldContain(v => v.Contains("SaiEndpoint", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("KhacHub", StringComparison.Ordinal));
    }

    [Fact]
    public void KienTrucThu_KhiEndpointsPhuThuocDbContextHoacModuleKhacVaGoiSetterIdentity_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "ArchAt41At44",
            """
            using Microsoft.EntityFrameworkCore;
            namespace BaseAuth.Modules.ToChuc.Contracts { public sealed class ToChucDto { } }
            namespace BaseAuth.Modules.PhanQuyen.Contracts { public sealed class VaiTroDto { } }
            namespace BaseAuth.Modules.ToChuc.Infrastructure { public sealed class ToChucDbContext : DbContext { } }
            namespace BaseAuth.Modules.ToChuc.Infrastructure.Endpoints
            {
                public sealed class SaiEndpoint { public BaseAuth.Modules.ToChuc.Infrastructure.ToChucDbContext? Db { get; set; } public BaseAuth.Modules.PhanQuyen.Contracts.VaiTroDto? Vai { get; set; } public BaseAuth.Modules.ToChuc.Contracts.ToChucDto? Dto { get; set; } }
            }
            namespace BaseAuth.Modules.ToChuc.Application
            {
                public sealed class DoiTenService { public void Doi(Microsoft.AspNetCore.Identity.IdentityUser<Guid> u) { u.UserName = "x"; } }
            }
            namespace BaseAuth.Modules.DinhDanh.Infrastructure { public sealed class DongBoService { public void Doi(Microsoft.AspNetCore.Identity.IdentityUser<Guid> u) { u.Email = "x"; } } }
            """);
        var kienTruc = PhuThuocKieuLuat.Nap([assembly, .. Assemblies.Foundation]);

        var at41 = PhuThuocKieuLuat.KiemTraAt41(kienTruc);
        at41.ShouldContain(v => v.Contains("DoiTenService", StringComparison.Ordinal));
        at41.ShouldNotContain(v => v.Contains("DongBoService", StringComparison.Ordinal));

        var at44 = PhuThuocKieuLuat.KiemTraAt44(kienTruc, ["ToChuc"]);
        at44.ShouldContain(v => v.Contains("ToChucDbContext", StringComparison.Ordinal));
        at44.ShouldContain(v => v.Contains("VaiTroDto", StringComparison.Ordinal));
    }

    [Fact]
    public void Foundation_KhiApDungAt11At33At41At44_KhongViPham()
    {
        var kieu = Assemblies.Foundation.SelectMany(a => a.GetTypes()).ToList();
        var kienTruc = PhuThuocKieuLuat.Nap(Assemblies.Foundation);

        HinhDangKieuLuat.KiemTraAt33(kieu).ShouldBeEmpty();
        HinhDangKieuLuat.KiemTraAt44(kieu).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt41(kienTruc).ShouldBeEmpty();
        PhuThuocKieuLuat.KiemTraAt44(kienTruc, []).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("KTB-AT-30", "P:System.DateTime.UtcNow;P:System.DateTimeOffset.Now;M:System.Guid.NewGuid();M:System.Guid.CreateVersion7();")]
    [InlineData("KTB-AT-31", "T:System.Transactions.TransactionScope;M:System.Console.WriteLine(System.String);M:System.Diagnostics.Debug.WriteLine(System.String);N:Newtonsoft.Json;")]
    [InlineData("KTB-AT-32", "FromSqlRaw;ExecuteSqlRaw;ExecuteSqlRawAsync")]
    public void BannedSymbols_KhiDocTep_ChuaCacMucCuaLuat(string ma, string mucCanCo)
    {
        var noiDung = File.ReadAllText(Path.Combine(ThuMucRepo.Backend, "BannedSymbols.txt"));

        foreach (var muc in mucCanCo.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            noiDung.ShouldContain(muc, customMessage: $"{ma}: BannedSymbols.txt thieu {muc}");
        }

        noiDung.ShouldContain(ma);
    }

    [Fact]
    public void BangQuyTac_KhiDoiChieuKtbTest02_KhongThieuQuyTac()
    {
        var luat = File.ReadAllText(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "kien-truc-backend.md"));
        var phan = luat[luat.IndexOf("**KTB-TEST-02", StringComparison.Ordinal)..luat.IndexOf("**KTB-TEST-03", StringComparison.Ordinal)];
        var tatCa = MaLuat().Matches(phan).Select(m => $"KTB-AT-{m.Groups["so"].Value}").ToHashSet(StringComparer.Ordinal);
        // Bo cac dong khai bao ChuaPhu de danh sach khong tu phu chinh no.
        var nguonTest = string.Join('\n', ThuMucRepo.LietKeTep(Path.Combine(ThuMucRepo.Backend, "tests", "BaseAuth.ArchitectureTests"), "*.cs").SelectMany(File.ReadAllLines).Where(d => !d.TrimStart().StartsWith("[\"KTB-AT-", StringComparison.Ordinal)));
        var daPhu = MaLuat().Matches(nguonTest).Select(m => $"KTB-AT-{m.Groups["so"].Value}").ToHashSet(StringComparer.Ordinal);

        tatCa.Count.ShouldBe(45);
        var thieu = tatCa.Except(daPhu, StringComparer.Ordinal).Except(ChuaPhu.Keys, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        thieu.ShouldBeEmpty($"KTB-AT chua co test va chua ghi ly do: {string.Join(", ", thieu)}");
        ChuaPhu.Keys.Where(daPhu.Contains).ShouldBeEmpty("KTB-AT da co test nhung con nam trong danh sach chua phu; xoa khoi ChuaPhu");
        ChuaPhu.Values.ShouldAllBe(l => l.Length > 10);
    }

    [GeneratedRegex(@"KTB-AT-(?<so>\d{2})", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MaLuat();
}
