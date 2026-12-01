using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Infrastructure.Idempotency;

/// <summary>Anh xa bang <c>&lt;schema&gt;.idempotency_key</c> (CSDL-20, KTB-IDEM-01): khoa duy nhat theo chu the; enum luu text kem check do <c>UseModuleConventions</c> them.</summary>
internal sealed class IdempotencyEntryConfiguration : IEntityTypeConfiguration<IdempotencyEntry>
{
    public void Configure(EntityTypeBuilder<IdempotencyEntry> builder)
    {
        builder.ToTable("idempotency_key", tabl =>
        {
            tabl.HasCheckConstraint("ck_idempotency_key_chu_the_id_hop_le", "chu_the_id <> '00000000-0000-0000-0000-000000000000'");
            tabl.HasCheckConstraint("ck_idempotency_key_dau_van_tay_hop_le", "dau_van_tay ~ '^[0-9a-f]{64}$'");
            tabl.HasCheckConstraint("ck_idempotency_key_ma_trang_thai_hop_le", "ma_trang_thai IS NULL OR (ma_trang_thai >= 100 AND ma_trang_thai <= 599)");
        });
        builder.HasKey(e => e.Id).HasName("pk_idempotency_key");

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(e => e.ChuTheId).HasColumnName("chu_the_id");
        builder.Property(e => e.LoaiChuThe).HasColumnName("loai_chu_the");
        builder.Property(e => e.Khoa).HasColumnName("khoa").HasColumnType("varchar(64)").HasMaxLength(64).IsRequired();
        builder.Property(e => e.DauVanTay).HasColumnName("dau_van_tay").HasColumnType("varchar(64)").HasMaxLength(64).IsRequired();
        builder.Property(e => e.TrangThai).HasColumnName("trang_thai");
        builder.Property(e => e.MaTrangThai).HasColumnName("ma_trang_thai");
        builder.Property(e => e.Location).HasColumnName("location").HasColumnType("varchar(2048)").HasMaxLength(2048);
        builder.Property(e => e.ETag).HasColumnName("etag").HasColumnType("varchar(256)").HasMaxLength(256);
        builder.Property(e => e.ThanPhanHoi).HasColumnName("than_phan_hoi").HasColumnType("jsonb");
        builder.Property(e => e.CoBiMatTrongPhanHoi).HasColumnName("co_bi_mat_trong_phan_hoi");
        builder.Property(e => e.ThoiDiemTao).HasColumnName("thoi_diem_tao");

        // Slice dung: filter Idempotency-Key giu cho/tra cuu theo khoa (chu the, loai chu the, khoa); chu_the_id la cot dau nen phuc vu cot tham chieu (CSDL-05).
        builder.HasIndex(e => new { e.ChuTheId, e.LoaiChuThe, e.Khoa }).IsUnique().HasDatabaseName("ix_idempotency_key_chu_the_id_loai_chu_the_khoa");
    }
}
