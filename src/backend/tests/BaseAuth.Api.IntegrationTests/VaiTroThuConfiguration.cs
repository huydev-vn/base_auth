using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Infrastructure.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Api.IntegrationTests;

internal sealed class VaiTroThuConfiguration : IEntityTypeConfiguration<ModelThu.VaiTroThu>
{
    public void Configure(EntityTypeBuilder<ModelThu.VaiTroThu> builder)
    {
        builder.ToTable("vai_tro_thu");
        builder.HasKey(e => e.Id).HasName("pk_vai_tro_thu");

        builder.Property(e => e.Ma).HasMaxLength(64);
        builder.Property(e => e.Ten).HasMaxLength(256);
        builder.Property(e => e.Email).HasMaxLength(256).UseMasking(QuyTacChe.Email);
        builder.Property(e => e.MatKhauHash).HasMaxLength(256);
        builder.Property(e => e.ConcurrencyToken);

        // Slice dung: test tich hop tra theo ma con hieu luc; unique co dieu kien xoa mem (CSDL-07, DT-DB-06).
        builder.HasIndex(e => e.Ma).IsUnique().HasDatabaseName("ix_vai_tro_thu_ma").HasFilter("da_xoa = false");
        builder.HasMany(e => e.DanhSachQuyen).WithOne().HasForeignKey(q => q.VaiTroId).OnDelete(DeleteBehavior.Cascade);
    }
}
