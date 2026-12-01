using BaseAuth.Foundation.Infrastructure.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Api.IntegrationTests;

internal sealed class DongGhiNhanThuConfiguration : IEntityTypeConfiguration<ModelThu.DongGhiNhanThu>
{
    public void Configure(EntityTypeBuilder<ModelThu.DongGhiNhanThu> builder)
    {
        builder.ToTable("ghi_nhan_thu");
        builder.HasKey(e => e.Id).HasName("pk_ghi_nhan_thu");
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.TenHandler).HasMaxLength(256);
        builder.UseKiemToanLoaiTru();

        // Slice dung: test kiem so dong hieu ung theo event.
        builder.HasIndex(e => e.SuKienId).HasDatabaseName("ix_ghi_nhan_thu_su_kien_id");
    }
}
