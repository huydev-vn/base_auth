using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using BaseAuth.Foundation.Infrastructure.Migrations;
using BaseAuth.Foundation.Infrastructure.Persistence;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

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
        // Vong quet chay thanh Task rieng va doi bang WhenAny (khong nem): loi duoc doc tu Task va ghi log Error, vong sau thu lai, tien trinh khong sap vi mot lo hong (CAM-07).
        var tacVu = boXuLy.QuetMotLanAsync(module, stoppingToken);
        _ = await Task.WhenAny(tacVu).ConfigureAwait(false);
        if (tacVu.IsCompletedSuccessfully)
        {
            return await tacVu.ConfigureAwait(false);
        }

        stoppingToken.ThrowIfCancellationRequested();
        var loi = tacVu.Exception?.InnerExceptions[0] ?? new OperationCanceledException();
        OutboxLog.VongQuetLoi(logger, loi, module.Module.Ten, loi.GetType().FullName ?? loi.GetType().Name);
        return 0;
    }
}
