using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Nghiem thu rieng GD2-BB-03 (KTB-AT-32, CSDL-13): sau khi co EF Core, <c>BannedSymbols.txt</c> phai chan that <c>FromSqlRaw</c>, <c>ExecuteSqlRaw</c>, <c>ExecuteSqlRawAsync</c>
/// (moi overload) bang <c>RS0030</c>; API tham so hoa <c>FromSql</c>/<c>ExecuteSql</c> nhan chuoi noi suy van build duoc.
/// </summary>
public sealed partial class ViPhamEfCoreBuildTests
{
    private const string CsprojMauEfCore = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Library</OutputType>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="Microsoft.EntityFrameworkCore" />
            <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" />
          </ItemGroup>
        </Project>
        """;

    private const string DauMau = "using Microsoft.EntityFrameworkCore;\n\nnamespace Fixture;\n\npublic sealed class Mau(DbContextOptions<Mau> tuyChon) : DbContext(tuyChon)\n{\n    public sealed class Dong\n    {\n        public int Id { get; set; }\n    }\n\n";

    public static TheoryData<string, string> CaViPham() => new()
    {
        { "FromSqlRaw", "    public IReadOnlyList<Dong> Chay() => Set<Dong>().FromSqlRaw(\"SELECT 1\").ToList();\n}\n" },
        { "FromSqlRaw co tham so", "    public IReadOnlyList<Dong> Chay(int giaTri) => Set<Dong>().FromSqlRaw(\"SELECT {0}\", giaTri).ToList();\n}\n" },
        { "ExecuteSqlRaw (string, params object[])", "    public int Chay() => Database.ExecuteSqlRaw(\"SELECT 1\");\n}\n" },
        { "ExecuteSqlRaw (string, IEnumerable<object>)", "    public int Chay() => Database.ExecuteSqlRaw(\"SELECT 1\", new List<object>());\n}\n" },
        { "ExecuteSqlRawAsync (string, params object[])", "    public Task<int> ChayAsync() => Database.ExecuteSqlRawAsync(\"SELECT 1\");\n}\n" },
        { "ExecuteSqlRawAsync (string, CancellationToken)", "    public Task<int> ChayAsync(CancellationToken cancellationToken) => Database.ExecuteSqlRawAsync(\"SELECT 1\", cancellationToken);\n}\n" },
        { "ExecuteSqlRawAsync (string, IEnumerable<object>, CancellationToken)", "    public Task<int> ChayAsync(CancellationToken cancellationToken) => Database.ExecuteSqlRawAsync(\"SELECT 1\", new List<object>(), cancellationToken);\n}\n" },
    };

    [Fact]
    public async Task DuAnMauEfCoreSach_KhiDungApiThamSoHoa_BuildThanhCong()
    {
        const string ma = "    public IReadOnlyList<Dong> Chay(int giaTri) => Set<Dong>().FromSql($\"SELECT {giaTri} AS \\\"Id\\\"\").ToList();\n\n"
            + "    public Task<int> GhiAsync(int giaTri, CancellationToken cancellationToken) => Database.ExecuteSqlAsync($\"SELECT {giaTri}\", cancellationToken);\n}\n";

        var ketQua = await ChayBuildAsync(DauMau + ma);

        ketQua.MaThoat.ShouldBe(0, ketQua.DauRa);
    }

    [Theory]
    [MemberData(nameof(CaViPham))]
    public async Task DuAnMauEfCoreViPham_KhiGoiApiSqlTho_LoiRs0030(string moTa, string thanThuVien)
    {
        var ketQua = await ChayBuildAsync(DauMau + thanThuVien);

        ketQua.MaThoat.ShouldNotBe(0, $"{moTa}: build phai that bai.\n{ketQua.DauRa}");
        MaLoiRs0030().IsMatch(ketQua.DauRa).ShouldBeTrue($"{moTa}: khong thay 'error RS0030' trong dau ra build:\n{ketQua.DauRa}");
    }

    private static Task<(int MaThoat, string DauRa)> ChayBuildAsync(string noiDungMau) =>
        DuAnMau.BuildAsync("Fixture.csproj", CsprojMauEfCore, new Dictionary<string, string>(StringComparer.Ordinal) { ["Mau.cs"] = noiDungMau });

    [GeneratedRegex(@"error RS0030\b", RegexOptions.None, matchTimeoutMilliseconds: 5000)]
    private static partial Regex MaLoiRs0030();
}
