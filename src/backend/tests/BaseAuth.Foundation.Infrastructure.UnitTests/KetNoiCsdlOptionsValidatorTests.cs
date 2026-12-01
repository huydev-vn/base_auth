using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

/// <summary>BM-MM-03, BM-CHUNG-03, csdl.md muc TLS: ket noi PostgreSQL ngoai Development bat buoc <c>SSL Mode=VerifyFull</c>, cam <c>Trust Server Certificate</c>.</summary>
public sealed class KetNoiCsdlOptionsValidatorTests
{
    private const string GocChuoi = "Host=db;Database=baseauth;Username=u;Password=p";

    private sealed class MoiTruongGia(string ten) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = ten;

        public string ApplicationName { get; set; } = "thu";

        public string ContentRootPath { get; set; } = "/";

        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }

    private static KetNoiCsdlOptionsValidator TaoBoKiem(string? chuoi, string? tenMoiTruong)
    {
        var du = new Dictionary<string, string?>(StringComparer.Ordinal);
        if (chuoi is not null)
        {
            du["ConnectionStrings:baseauth-db"] = chuoi;
        }

        var cauHinh = new ConfigurationBuilder().AddInMemoryCollection(du).Build();
        var dichVu = new ServiceCollection();
        if (tenMoiTruong is not null)
        {
            _ = dichVu.AddSingleton<IHostEnvironment>(new MoiTruongGia(tenMoiTruong));
        }

        return new KetNoiCsdlOptionsValidator(cauHinh, dichVu.BuildServiceProvider());
    }

    [Theory]
    [InlineData("Production", ";SSL Mode=VerifyFull")]
    [InlineData("Staging", ";SSL Mode=VerifyFull")]
    [InlineData("Development", "")]
    [InlineData("Development", ";SSL Mode=Disable")]
    public void Validate_KhiDatYeuCauTlsTheoMoiTruong_ThanhCong(string moiTruong, string hauTo)
    {
        var ketQua = TaoBoKiem(GocChuoi + hauTo, moiTruong).Validate(null, new KetNoiCsdlOptions());

        ketQua.Succeeded.ShouldBeTrue();
    }

    [Theory]
    [InlineData("Production", "")]
    [InlineData("Staging", ";SSL Mode=Require")]
    [InlineData("Production", ";SSL Mode=VerifyCA")]
    [InlineData("Production", ";SSL Mode=Prefer")]
    [InlineData("Production", ";SSL Mode=Disable")]
    [InlineData("Production", ";SSL Mode=VerifyFull;Trust Server Certificate=true")]
    [InlineData("Production", ";Trust Server Certificate=true")]
    public void Validate_KhiNgoaiDevelopmentThieuVerifyFullHoacTinCayChungThu_ThatBai(string moiTruong, string hauTo)
    {
        var ketQua = TaoBoKiem(GocChuoi + hauTo, moiTruong).Validate(null, new KetNoiCsdlOptions());

        ketQua.Failed.ShouldBeTrue();
        ketQua.FailureMessage.ShouldContain("BM-MM-03");
        ketQua.FailureMessage.ShouldNotContain("Password", Case.Insensitive, "Thong bao loi khong duoc lo chuoi ket noi (BM-F).");
    }

    [Fact]
    public void Validate_KhiKhongXacDinhDuocMoiTruong_CoiLaNgoaiDevelopmentVaThatBai()
    {
        TaoBoKiem(GocChuoi, null).Validate(null, new KetNoiCsdlOptions()).Failed.ShouldBeTrue();
    }

    [Fact]
    public void Validate_KhiCoCoHaYeuCauTlsTuongMinh_ChoPhepKhongTlsNgoaiDevelopment()
    {
        var ketQua = TaoBoKiem(GocChuoi, "Production").Validate(null, new KetNoiCsdlOptions { ChoPhepHaYeuCauTls = true });

        ketQua.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public void Validate_KhiThieuChuoiKetNoi_BoQuaDeHostKhoiDongVaReadyTra503()
    {
        TaoBoKiem(null, "Development").Validate(null, new KetNoiCsdlOptions()).Succeeded.ShouldBeTrue();
    }
}
