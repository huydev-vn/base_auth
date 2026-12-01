using BaseAuth.Foundation.Infrastructure.Migrations;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Luc khoi dong (sau dich vu migration, cung thu tu dang ky): tao khoa ma hoa truong dau tien neu chua co (ADR-0023 QD 4). Migration chua san sang thi bo qua kem log
/// <c>Warning</c>; ghi du lieu ma hoa khi chua co khoa se bao loi (dong khi loi), khong ma hoa bang khoa tam.
/// </summary>
public sealed class FieldEncryptionKhoiTaoHostedService(
    FieldEncryptionKeyRing keyRing,
    ModuleMigrationState trangThaiMigration,
    ILogger<FieldEncryptionKhoiTaoHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!trangThaiMigration.SanSang)
        {
            FieldEncryptionLog.LogChuaKhoiTaoKey(logger, trangThaiMigration.LyDoChuaSanSang);
            return;
        }

        if (await keyRing.KhoiTaoAsync(cancellationToken).ConfigureAwait(false))
        {
            FieldEncryptionLog.LogDaTaoKeyDauTien(logger);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
