using System.Net.Sockets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace BaseAuth.BuildingBlocks.Infrastructure;

/// <summary>
/// Health check Valkey (giao thuc Redis) cho <c>/health/ready</c> (KTB-BFF-03): <c>PING</c> trong han <see cref="HanKiemTraGiay"/>. Chi kiem khi cau hinh bat
/// (co chuoi ket noi <c>ConnectionStrings:valkey</c>); khong cau hinh thi tra <c>Healthy</c> voi mo ta "khong bat" va khong mo ket noi. Dung mot
/// <see cref="ConnectionMultiplexer"/> cho ca vong doi (tu ket noi lai), tao lan dau khi can.
/// </summary>
public sealed class ValkeyHealthCheck(IConfiguration cauHinh) : IHealthCheck, IAsyncDisposable
{
    /// <summary>Han toi da (giay) cho mot lan kiem tra, gom ca thoi gian ket noi.</summary>
    public const int HanKiemTraGiay = 5;

    private readonly SemaphoreSlim _khoa = new(1, 1);

    private ConnectionMultiplexer? _ketNoi;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var chuoiKetNoi = cauHinh.GetConnectionString(BuildingBlocksInfrastructureExtensions.TenChuoiKetNoiValkey);
        if (string.IsNullOrWhiteSpace(chuoiKetNoi))
        {
            return HealthCheckResult.Healthy("Valkey không bật (chưa cấu hình chuỗi kết nối).");
        }

        using var han = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        han.CancelAfter(TimeSpan.FromSeconds(HanKiemTraGiay));
        try
        {
            var ketNoi = await LayKetNoiAsync(chuoiKetNoi, han.Token).ConfigureAwait(false);
            _ = await ketNoi.GetDatabase().PingAsync().WaitAsync(han.Token).ConfigureAwait(false);
            return HealthCheckResult.Healthy();
        }
        catch (RedisException loi)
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

    public async ValueTask DisposeAsync()
    {
        if (_ketNoi is not null)
        {
            await _ketNoi.DisposeAsync().ConfigureAwait(false);
        }

        _khoa.Dispose();
    }

    private static HealthCheckResult KhongSanSang(Exception loi) => HealthCheckResult.Unhealthy("Valkey không sẵn sàng.", loi);

    private async Task<ConnectionMultiplexer> LayKetNoiAsync(string chuoiKetNoi, CancellationToken cancellationToken)
    {
        if (_ketNoi is not null)
        {
            return _ketNoi;
        }

        await _khoa.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_ketNoi is null)
            {
                var tuyChon = ConfigurationOptions.Parse(chuoiKetNoi);
                tuyChon.AbortOnConnectFail = false;
                tuyChon.ConnectTimeout = HanKiemTraGiay * 1000;
                tuyChon.SyncTimeout = HanKiemTraGiay * 1000;
                tuyChon.AsyncTimeout = HanKiemTraGiay * 1000;
                _ketNoi = await ConnectionMultiplexer.ConnectAsync(tuyChon).WaitAsync(cancellationToken).ConfigureAwait(false);
            }

            return _ketNoi;
        }
        finally
        {
            _ = _khoa.Release();
        }
    }
}
