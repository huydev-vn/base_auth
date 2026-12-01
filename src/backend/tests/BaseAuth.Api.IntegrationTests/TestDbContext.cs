using BaseAuth.Foundation.Infrastructure.Encryption;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BaseAuth.Api.IntegrationTests;

/// <summary><c>DbContext</c> thu ke thua lop nen cua <c>Foundation.Infrastructure</c> (KTB-DL-01), schema <c>kiem_thu</c>; migration that nam o <c>Persistence/Migrations</c>.</summary>
public sealed class TestDbContext(DbContextOptions<TestDbContext> options) : ModuleDbContext(options)
{
    public const string Schema = "kiem_thu";

    public override string TenSchema => Schema;

    public DbSet<ModelThu.VaiTroThu> DanhSachVaiTro => Set<ModelThu.VaiTroThu>();

    public DbSet<HoSoThu> DanhSachHoSo => Set<HoSoThu>();

    protected override void TaoMoHinh(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfiguration(new VaiTroThuConfiguration());
        modelBuilder.ApplyConfiguration(new QuyenThuConfiguration());
        modelBuilder.ApplyConfiguration(new DongGhiNhanThuConfiguration());
        modelBuilder.ApplyConfiguration(new HoSoThuConfiguration());

        // Context thu dong vai DinhDanhDbContext: giu key ring Data Protection va khoa ma hoa truong (ADR-0023).
        modelBuilder.UseFieldEncryptionKeyTables();
    }
}
