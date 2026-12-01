using BaseAuth.ArchitectureTests;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests.Configuration;

/// <summary>
/// Nghiem thu <c>GD2-KT-02</c> cho DT-KHAC-06, DT-KHAC-07: doc moi <c>appsettings*.json</c> cua host (Api, Bff) va kiem ten khoa; moi luat co mau hop le va mau vi pham phai bi bat.
/// Cau hinh trong <c>compose</c>/bien moi truong (<c>Modules__X__Y</c>) chua co o day vi <c>deploy/compose*.yaml</c> thuoc <c>GD2-TK-01</c>.
/// </summary>
public sealed class CauHinhAppsettingsTests
{
    private static readonly IReadOnlySet<string> TapModule = TuDienUrl.DaDoc.TapTenModule;

    private static readonly IReadOnlySet<string> TapSection = SectionFoundation.TapTenSectionFoundation();

    private static List<string> Kiem(string json, bool laBff = false) => [.. LuatCauHinh.KiemTra(json, "mau.json", laBff, TapModule, TapSection)];

    [Fact]
    public void Appsettings_KhiDungKhoaCap1VaSectionDaKhaiBao_KhongViPham()
    {
        const string json = """
            {
              "Serilog": { "MinimumLevel": { "Default": "Information" } },
              "AllowedHosts": "*",
              "Kestrel": { "Limits": { "MaxRequestBodySize": 1048576 } },
              "ConnectionStrings": { "baseauth-db": "x", "valkey": "y", "kho-doi-tuong": "z" },
              "FeatureManagement": { "DinhDanh.Passkey": true, "DinhDanh.DangNhapLdap": false },
              "Modules": { "ThongBao": { "Smtp": { "Host": "mailpit" } } },
              "Foundation": { "SecurityHeaders": { "BatHsts": false }, "Outbox": { } }
            }
            """;

        Kiem(json).ShouldBeEmpty();
    }

    [Fact]
    public void Appsettings_KhiHostBffCoKhoaBff_KhongViPhamNhungHostApiThiBat()
    {
        const string json = """{ "Bff": { "Oidc": { } } }""";

        Kiem(json, laBff: true).ShouldBeEmpty();
        Kiem(json).ShouldHaveSingleItem().ShouldContain("khoa cap 1 Bff");
    }

    [Theory]
    [InlineData("""{ "ReverseProxy": { } }""", "khong dung section ReverseProxy")]
    [InlineData("""{ "OidcClient": { } }""", "khoa cap 1 OidcClient")]
    [InlineData("""{ "foundation": { } }""", "khoa cap 1 foundation")]
    [InlineData("""{ "Modules": { "KiemThu": { "Smtp": { } } } }""", "Modules:KiemThu: ten module khong thuoc tap M")]
    [InlineData("""{ "Modules": { "thongBao": { } } }""", "Modules:thongBao: ten module khong thuoc tap M")]
    [InlineData("""{ "Modules": { "ThongBao": { "smtp": { } } } }""", "Modules:ThongBao:smtp phai la PascalCase")]
    [InlineData("""{ "Modules": { "ThongBao": { "SmtpOptions": { } } } }""", "ten Options bo hau to Options")]
    [InlineData("""{ "Modules": { "ThongBao": 1 } }""", "Modules:ThongBao phai la doi tuong")]
    [InlineData("""{ "Foundation": { "securityHeaders": { } } }""", "Foundation:securityHeaders phai la PascalCase")]
    [InlineData("""{ "Foundation": { "ChinhSachKhongTonTai": { } } }""", "khong co kieu ChinhSachKhongTonTaiOptions")]
    [InlineData("""{ "ConnectionStrings": { "Valkey": "x" } }""", "ConnectionStrings:Valkey phai la ten tai nguyen kebab Anh")]
    [InlineData("""{ "ConnectionStrings": { "redis": "x" } }""", "ConnectionStrings:redis")]
    [InlineData("""{ "FeatureManagement": { "Passkey": true } }""", "DT-KHAC-07")]
    [InlineData("""{ "FeatureManagement": { "KiemThu.Passkey": true } }""", "DT-KHAC-07")]
    public void Appsettings_KhiSaiTenKhoa_BatDungQuyTac(string json, string dauHieuTrongLoi)
    {
        var loi = Kiem(json);

        loi.ShouldNotBeEmpty();
        string.Join('\n', loi).ShouldContain(dauHieuTrongLoi);
    }

    [Fact]
    public void Appsettings_KhiDocTepThatCuaHostApiVaBff_KhongViPhamDtKhac06()
    {
        var thuMucHost = Path.Combine(ThuMucRepo.Backend, "Hosts");
        var tep = ThuMucRepo.LietKeTep(thuMucHost, "appsettings*.json").ToList();

        tep.ShouldContain(t => t.Contains("BaseAuth.Api", StringComparison.Ordinal), "Phai doc appsettings cua Api.");
        tep.ShouldContain(t => t.Contains("BaseAuth.Bff", StringComparison.Ordinal), "Phai doc appsettings cua Bff.");
        var loi = new List<string>();
        foreach (var t in tep)
        {
            var laBff = t.Contains($"{Path.DirectorySeparatorChar}BaseAuth.Bff{Path.DirectorySeparatorChar}", StringComparison.Ordinal);
            loi.AddRange(LuatCauHinh.KiemTra(File.ReadAllText(t), Path.GetRelativePath(ThuMucRepo.Goc, t), laBff, TapModule, TapSection));
        }

        loi.ShouldBeEmpty();
    }

    [Fact]
    public void SectionFoundation_KhiDocHangSoTenSectionCuaKieuOptions_DungDtKhac06VaKhongRong()
    {
        var khoaGiuAnh = new HashSet<string>(StringComparer.Ordinal) { "RateLimiting" };

        SectionFoundation.LietKe().ShouldNotBeEmpty("Foundation phai co kieu Options khai bao TenSection; rong la quet sai assembly.");
        TapSection.Contains("SecurityHeaders").ShouldBeTrue();
        SectionFoundation.LietKeViPham(khoaGiuAnh).ShouldBeEmpty();
    }
}
