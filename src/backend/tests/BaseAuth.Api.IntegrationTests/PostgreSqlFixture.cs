using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// PostgreSQL that bang Testcontainers (KTB-TEST-04, CSDL-01): cung major voi <c>ServiceImages.PostgresTag</c> cua AppHost (18.1). Tao san mot co so du lieu mau
/// da ap dung migration cua <see cref="TestDbContext"/>; moi test sao chep mau (nhanh) hoac lay co so du lieu trong de co lap hoan toan.
/// </summary>
public sealed class PostgreSqlFixture : IAsyncLifetime
{
    public const string AnhPostgres = "postgres:18.1";

    private const string TenCsdlMau = "mau_kiem_thu";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(AnhPostgres).Build();

    public string ChuoiKetNoiQuanTri => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync().ConfigureAwait(false);
        await ChayQuanTriAsync($"CREATE DATABASE {TenCsdlMau}").ConfigureAwait(false);
        using var moiTruong = MoiTruongThu.Tao(ChuoiKetNoiCsdl(TenCsdlMau));
        using var scope = moiTruong.TaoScope();
        await scope.ServiceProvider.GetRequiredService<TestDbContext>().Database.MigrateAsync().ConfigureAwait(false);
        NpgsqlConnection.ClearAllPools();
    }

    public async ValueTask DisposeAsync() => await _container.DisposeAsync().ConfigureAwait(false);

    /// <summary>Co so du lieu moi sao chep tu mau (da co bang cua <see cref="TestDbContext"/>).</summary>
    public async Task<string> TaoCsdlTuMauAsync()
    {
        var ten = TenMoi();
        await ChayQuanTriAsync($"CREATE DATABASE {ten} TEMPLATE {TenCsdlMau}").ConfigureAwait(false);
        return ChuoiKetNoiCsdl(ten);
    }

    /// <summary>Co so du lieu trong hoan toan (chua co schema nao cua ung dung).</summary>
    public async Task<string> TaoCsdlTrongAsync()
    {
        var ten = TenMoi();
        await ChayQuanTriAsync($"CREATE DATABASE {ten}").ConfigureAwait(false);
        return ChuoiKetNoiCsdl(ten);
    }

    public string ChuoiKetNoiCsdl(string tenCsdl) =>
        new NpgsqlConnectionStringBuilder(ChuoiKetNoiQuanTri) { Database = tenCsdl, Pooling = true, MaxPoolSize = 20 }.ConnectionString;

    public static async Task<T?> TruyVanDonAsync<T>(string chuoiKetNoi, string cauLenh)
    {
        using var ketNoi = new NpgsqlConnection(chuoiKetNoi);
        await ketNoi.OpenAsync().ConfigureAwait(false);
        using var lenh = new NpgsqlCommand(cauLenh, ketNoi);
        var ketQua = await lenh.ExecuteScalarAsync().ConfigureAwait(false);
        return ketQua is null or DBNull ? default : (T)Convert.ChangeType(ketQua, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T), System.Globalization.CultureInfo.InvariantCulture);
    }

    public static async Task<int> ChayLenhAsync(string chuoiKetNoi, string cauLenh)
    {
        using var ketNoi = new NpgsqlConnection(chuoiKetNoi);
        await ketNoi.OpenAsync().ConfigureAwait(false);
        using var lenh = new NpgsqlCommand(cauLenh, ketNoi);
        return await lenh.ExecuteNonQueryAsync().ConfigureAwait(false);
    }

    private static string TenMoi() => "kt_" + Guid.CreateVersion7(MoiTruongThu.ThoiDiemBatDau).ToString("N");

    private async Task ChayQuanTriAsync(string cauLenh) => _ = await ChayLenhAsync(ChuoiKetNoiQuanTri, cauLenh).ConfigureAwait(false);
}
