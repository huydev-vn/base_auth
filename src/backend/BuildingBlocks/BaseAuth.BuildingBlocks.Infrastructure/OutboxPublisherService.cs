using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BaseAuth.BuildingBlocks.Infrastructure;

/// <summary>
/// Dich vu nen phat outbox trong host Api (KTB-OB-03): voi moi module da dang ky, lap theo chu ky goi <see cref="OutboxProcessor"/>. Con viec thi quet tiep ngay;
/// het viec thi cho <see cref="OutboxOptions.ChuKyQuetGiay"/> giay (theo <see cref="TimeProvider"/>). Chua quet khi migration chua san sang
/// (<see cref="ModuleMigrationState"/>): bang outbox co the chua ton tai o moi truong khong tu ap dung migration (CSDL-22).
/// </summary>
public sealed class OutboxPublisherService(
    OutboxProcessor boXuLy,
    IEnumerable<ModuleDbContextRegistration> danhSachModule,
    IOptions<OutboxOptions> tuyChon,
    ModuleMigrationState trangThaiMigration,
    TimeProvider thoiGian,
    ILogger<OutboxPublisherService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var danhSach = danhSachModule.ToList();
        while (!stoppingToken.IsCancellationRequested)
        {
            var soBanGhi = 0;
            foreach (var module in danhSach.Where(_ => trangThaiMigration.SanSang))
            {
                soBanGhi += await QuetModuleAsync(module, stoppingToken).ConfigureAwait(false);
            }

            if (soBanGhi > 0)
            {
                continue;
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(tuyChon.Value.ChuKyQuetGiay), thoiGian, stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task<int> QuetModuleAsync(ModuleDbContextRegistration module, CancellationToken stoppingToken)
    {
        // NTLV-NL-002 vi tri 2 (CAM-07): bien quanh mot vong quet cua BackgroundService; loi duoc ghi log Error va vong sau thu lai, bao ve tien trinh khoi sap vi mot lo hong.
#pragma warning disable CA1031 // NTLV-NL-002
        try
        {
            return await boXuLy.QuetMotLanAsync(module, stoppingToken).ConfigureAwait(false);
        }
        catch (Exception loi) when (loi is not OperationCanceledException || !stoppingToken.IsCancellationRequested)
        {
            OutboxLog.VongQuetLoi(logger, loi, module.Module.Ten, loi.GetType().FullName ?? loi.GetType().Name);
            return 0;
        }
#pragma warning restore CA1031
    }
}
