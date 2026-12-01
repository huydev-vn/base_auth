using System.Data.Common;
using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace BaseAuth.BuildingBlocks.Infrastructure;

/// <summary>
/// Health check PostgreSQL cho <c>/health/ready</c> (KTB-BFF-03): mo ket noi tu <see cref="NpgsqlDataSource"/> va chay <c>SELECT 1</c> trong han <see cref="HanKiemTraGiay"/>.
/// Chua cau hinh chuoi ket noi hoac khong ket noi duoc thi <c>Unhealthy</c> (dong khi loi, BM-CHUNG-03). Mo ta co dinh, khong lo chi tiet loi.
/// </summary>
public sealed class PostgresHealthCheck(IServiceProvider dichVu, IConfiguration cauHinh) : IHealthCheck
{
    /// <summary>Han toi da (giay) cho mot lan kiem tra.</summary>
    public const int HanKiemTraGiay = 5;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cauHinh.GetConnectionString(BuildingBlocksInfrastructureExtensions.TenChuoiKetNoiCsdl)))
        {
            return HealthCheckResult.Unhealthy("Chưa cấu hình chuỗi kết nối PostgreSQL.");
        }

        using var han = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        han.CancelAfter(TimeSpan.FromSeconds(HanKiemTraGiay));
        try
        {
            var dataSource = dichVu.GetRequiredService<NpgsqlDataSource>();
            using var ketNoi = await dataSource.OpenConnectionAsync(han.Token).ConfigureAwait(false);
            using var lenh = ketNoi.CreateCommand();
            lenh.CommandText = "SELECT 1";
            _ = await lenh.ExecuteScalarAsync(han.Token).ConfigureAwait(false);
            return HealthCheckResult.Healthy();
        }
        catch (DbException loi)
        {
            return KhongSanSang(loi);
        }
        catch (SocketException loi)
        {
            return KhongSanSang(loi);
        }
        catch (TimeoutException loi)
        {
            return KhongSanSang(loi);
        }
        catch (OperationCanceledException loi) when (!cancellationToken.IsCancellationRequested)
        {
            return KhongSanSang(loi);
        }
    }

    private static HealthCheckResult KhongSanSang(Exception loi) => HealthCheckResult.Unhealthy("PostgreSQL không sẵn sàng.", loi);
}
