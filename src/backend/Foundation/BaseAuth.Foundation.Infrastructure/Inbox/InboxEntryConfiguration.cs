using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Inbox;

/// <summary>Anh xa bang <c>&lt;schema&gt;.inbox</c> (KTB-OB-04, CSDL-20): cap (su_kien_id, ten_handler) duy nhat.</summary>
internal sealed class InboxEntryConfiguration : IEntityTypeConfiguration<InboxEntry>
{
    public void Configure(EntityTypeBuilder<InboxEntry> builder)
    {
        builder.ToTable("inbox");
        builder.HasKey(e => e.Id).HasName("pk_inbox");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(e => e.SuKienId).HasColumnName("su_kien_id");
        builder.Property(e => e.TenHandler).HasColumnName("ten_handler").HasColumnType("varchar(512)").HasMaxLength(512).IsRequired();
        builder.Property(e => e.ThoiDiemTao).HasColumnName("thoi_diem_tao");

        // Slice dung: lop boc inbox (KTB-OB-04) kiem tra cap da xu ly; chi muc dau la su_kien_id cung phuc vu truy van theo event.
        builder.HasIndex(e => new { e.SuKienId, e.TenHandler }).IsUnique().HasDatabaseName("ix_inbox_su_kien_id_ten_handler");
    }
}
