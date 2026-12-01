using Microsoft.EntityFrameworkCore;
using BaseAuth.Foundation.Infrastructure.Encryption;
using BaseAuth.Foundation.Infrastructure.Idempotency;
using BaseAuth.Foundation.Infrastructure.Inbox;
using BaseAuth.Foundation.Infrastructure.Outbox;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Lop nen <c>DbContext</c> cua moi module (KTB-DL-01): dung mot schema, them ba bang ky thuat <c>outbox</c>, <c>inbox</c>, <c>idempotency_key</c> vao schema do
/// (KTB-OB-02, CSDL-20) roi ap dung quy uoc chung (<see cref="ModuleModelExtensions.UseModuleConventions"/>) <b>sau</b> khi lop con cau hinh entity cua minh.
/// Cuoi cung gan converter <c>FieldEncryption</c> cho cot da danh dau (CSDL-17) bang key ring cua host (<see cref="FieldEncryptionModelCacheKeyFactory"/>).
/// Lop con chi trien khai <see cref="TenSchema"/> va <see cref="TaoMoHinh"/>; tuy chon (Npgsql, snake_case, interceptor) do <c>AddModuleDbContext</c> lo.
/// </summary>
public abstract class ModuleDbContext : DbContext
{
    protected ModuleDbContext(DbContextOptions options)
        : base(options)
    {
    }

    /// <summary>Ten schema PostgreSQL cua module (snake_case, vi du <c>phan_quyen</c>), trung <c>IModule.TenSchema</c>.</summary>
    public abstract string TenSchema { get; }

    /// <summary>Cau hinh entity cua module (vi du <c>ApplyConfigurationsFromAssembly</c>); khong goi <c>UseModuleConventions</c> o day.</summary>
    protected abstract void TaoMoHinh(ModelBuilder modelBuilder);

    protected sealed override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);

        base.ConfigureConventions(configurationBuilder);
        _ = configurationBuilder.UseModuleConventions();
    }

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);
        TaoMoHinh(modelBuilder);
        modelBuilder.ApplyConfiguration(new OutboxEntryConfiguration());
        modelBuilder.ApplyConfiguration(new InboxEntryConfiguration());
        modelBuilder.ApplyConfiguration(new IdempotencyEntryConfiguration());
        modelBuilder.UseModuleConventions(TenSchema);
        modelBuilder.UseFieldEncryptionConverters(TenSchema, FieldEncryptionModelCacheKeyFactory.LayKeyRing(this));
    }
}
