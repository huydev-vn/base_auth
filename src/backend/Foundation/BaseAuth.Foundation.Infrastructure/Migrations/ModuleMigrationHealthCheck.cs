using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace BaseAuth.Foundation.Infrastructure.Migrations;

/// <summary>Health check <c>/health/ready</c>: <c>Unhealthy</c> khi con migration chua ap dung ngoai Development (CSDL-22).</summary>
public sealed class ModuleMigrationHealthCheck(ModuleMigrationState trangThai) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(trangThai.SanSang ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("Còn migration chưa được áp dụng."));
}
