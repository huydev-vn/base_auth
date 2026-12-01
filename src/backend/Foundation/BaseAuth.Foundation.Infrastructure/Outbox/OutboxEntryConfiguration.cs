using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>Anh xa bang <c>&lt;schema&gt;.outbox</c> (KTB-OB-02, CSDL-19, CSDL-20): chi muc mot phan tren dong chua xu ly xong.</summary>
internal sealed class OutboxEntryConfiguration : IEntityTypeConfiguration<OutboxEntry>
{
    public void Configure(EntityTypeBuilder<OutboxEntry> builder)
    {
        builder.ToTable("outbox", tabl => tabl.HasCheckConstraint("ck_outbox_so_lan_thu_lai_hop_le", "so_lan_thu_lai >= 0"));
        builder.HasKey(e => e.Id).HasName("pk_outbox");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(e => e.TenKieu).HasColumnName("ten_kieu").HasColumnType("varchar(512)").HasMaxLength(512).IsRequired();
        builder.Property(e => e.NoiDung).HasColumnName("noi_dung").HasColumnType("jsonb").IsRequired();
        builder.Property(e => e.ThoiDiemTao).HasColumnName("thoi_diem_tao");
        builder.Property(e => e.ThoiDiemXuLyXong).HasColumnName("thoi_diem_xu_ly_xong");
        builder.Property(e => e.SoLanThuLai).HasColumnName("so_lan_thu_lai");
        builder.Property(e => e.ThoiDiemThuLaiTiepTheo).HasColumnName("thoi_diem_thu_lai_tiep_theo");
        builder.Property(e => e.ThoiDiemHetHanThue).HasColumnName("thoi_diem_het_han_thue");
        builder.Property(e => e.MaLanThue).HasColumnName("ma_lan_thue");
        builder.Property(e => e.Loi).HasColumnName("loi").HasColumnType("text");
        builder.Property(e => e.CorrelationId).HasColumnName("correlation_id").HasColumnType("varchar(64)").HasMaxLength(64).IsRequired();

        // Slice dung: dich vu phat outbox thue lo (KTB-OB-03 buoc 1) loc dong chua xu ly xong theo thoi diem thu lai tiep theo va thoi_diem_tao.
        builder.HasIndex(e => new { e.ThoiDiemThuLaiTiepTheo, e.ThoiDiemTao })
            .HasDatabaseName("ix_outbox_thoi_diem_thu_lai_tiep_theo_thoi_diem_tao")
            .HasFilter("thoi_diem_xu_ly_xong IS NULL");
    }
}
