using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Nghiem thu ADR-0009 QD 2 (GD2-BB-02): build THAT mot project mau co ten khop <c>*.Modules.*.Application</c> va tham chieu <c>Riok.Mapperly</c>; thuoc tinh khong anh xa
/// o nguon (RMG020) hoac dich (RMG012) phai lam build loi, anh xa du hai chieu phai build duoc. Chung minh <c>Directory.Build.targets</c> link tep khai bao mac dinh
/// va <c>.editorconfig</c> dua chan doan len muc loi.
/// </summary>
public sealed class MapperlyBuildTests
{
    private const string TenCsproj = "Fixture.Modules.Mau.Application.csproj";

    private const string Csproj = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Library</OutputType>
            <RootNamespace>Fixture</RootNamespace>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Riok.Mapperly" PrivateAssets="all" />
          </ItemGroup>
        </Project>
        """;

    private const string MauMapper = """
        using Riok.Mapperly.Abstractions;

        namespace Fixture;

        [Mapper]
        public static partial class MauMapper
        {
            public static partial Dich ToDich(Nguon nguon);
        }
        """;

    private const string NguonDayDu = """
        namespace Fixture;

        public sealed class Nguon
        {
            public string Ten { get; set; } = string.Empty;
        }
        """;

    private const string NguonThua = """
        namespace Fixture;

        public sealed class Nguon
        {
            public string Ten { get; set; } = string.Empty;

            public string ThuaNguon { get; set; } = string.Empty;
        }
        """;

    private const string DichDayDu = """
        namespace Fixture;

        public sealed class Dich
        {
            public string Ten { get; set; } = string.Empty;
        }
        """;

    private const string DichThieuNguon = """
        namespace Fixture;

        public sealed class Dich
        {
            public string Ten { get; set; } = string.Empty;

            public string ThieuNguon { get; set; } = string.Empty;
        }
        """;

    [Fact]
    public async Task ModuleApplicationMau_KhiAnhXaDuHaiChieu_BuildThanhCong()
    {
        var ketQua = await ChayAsync(NguonDayDu, DichDayDu);

        ketQua.MaThoat.ShouldBe(0, ketQua.DauRa);
    }

    [Theory]
    [InlineData("RMG020", NguonThua, DichDayDu)]
    [InlineData("RMG012", NguonDayDu, DichThieuNguon)]
    public async Task ModuleApplicationMau_KhiThuocTinhKhongAnhXa_BuildLoiDungMaRule(string maRule, string nguon, string dich)
    {
        var ketQua = await ChayAsync(nguon, dich);

        ketQua.MaThoat.ShouldNotBe(0, ketQua.DauRa);
        new Regex($@"error {maRule}\b", RegexOptions.None, TimeSpan.FromSeconds(5)).IsMatch(ketQua.DauRa).ShouldBeTrue($"Khong thay 'error {maRule}':\n{ketQua.DauRa}");
    }

    private static Task<(int MaThoat, string DauRa)> ChayAsync(string nguon, string dich) =>
        DuAnMau.BuildAsync(
            TenCsproj,
            Csproj,
            new Dictionary<string, string>(StringComparer.Ordinal) { ["Nguon.cs"] = nguon, ["Dich.cs"] = dich, ["MauMapper.cs"] = MauMapper });
}
