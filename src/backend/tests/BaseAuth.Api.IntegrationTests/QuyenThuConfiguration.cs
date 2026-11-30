using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Api.IntegrationTests;

internal sealed class QuyenThuConfiguration : IEntityTypeConfiguration<ModelThu.QuyenThu>
{
    public void Configure(EntityTypeBuilder<ModelThu.QuyenThu> builder)
    {
        builder.ToTable("quyen_thu");
        builder.HasKey(e => e.Id).HasName("pk_quyen_thu");
        builder.Property(e => e.Ma).HasMaxLength(64);

        // Slice dung: cot tham chieu khoa ngoai phai co chi muc cot dau (CSDL-05).
        builder.HasIndex(e => e.VaiTroId).HasDatabaseName("ix_quyen_thu_vai_tro_id");
    }
}
