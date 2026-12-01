using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using BaseAuth.Foundation.Infrastructure.Persistence;

namespace BaseAuth.Foundation.Infrastructure.Migrations;

/// <summary>
/// Xu ly migration luc host khoi dong (KTB-DL-05, CSDL-22). Chi o <c>Development</c> (gom test: <c>WebApplicationFactory</c> mac dinh la Development) moi tu ap dung
/// bang <c>MigrateAsync</c> theo thu tu dang ky module. Moi truong khac (staging, production) <b>khong bao gio</b> goi <c>Migrate</c>/<c>EnsureCreated</c>: chi kiem
/// <c>GetPendingMigrationsAsync</c> moi <c>DbContext</c>; con migration cho thi log <c>Critical</c> neu ro <c>DbContext</c> va ten migration, host bao chua san sang
/// (<c>/health/ready</c> <c>503</c>, <see cref="ModuleMigrationHealthCheck"/>) va khong tao bang nao.
/// </summary>
public sealed class ModuleMigrationHostedService(
    IServiceScopeFactory scopeFactory,
    IEnumerable<ModuleDbContextRegistration> danhSachModule,
    IHostEnvironment moiTruong,
    ModuleMigrationState trangThai,
    ILogger<ModuleMigrationHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var lyDo = new List<string>();
        foreach (var module in danhSachModule)
        {
            using var scope = scopeFactory.CreateScope();
            var db = (ModuleDbContext)scope.ServiceProvider.GetRequiredService(module.KieuDbContext);
            if (moiTruong.IsDevelopment())
            {
                await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
                continue;
            }

            var conCho = (await db.Database.GetPendingMigrationsAsync(cancellationToken).ConfigureAwait(false)).ToList();
            if (conCho.Count > 0)
            {
                var danhSachMigration = string.Join(", ", conCho);
                MigrationLog.ConMigrationCho(logger, module.KieuDbContext.Name, danhSachMigration);
                lyDo.Add($"{module.KieuDbContext.Name}: {danhSachMigration}");
            }
        }

        if (lyDo.Count == 0)
        {
            trangThai.DanhDauSanSang();
        }
        else
        {
            trangThai.DanhDauChuaSanSang(string.Join("; ", lyDo));
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
