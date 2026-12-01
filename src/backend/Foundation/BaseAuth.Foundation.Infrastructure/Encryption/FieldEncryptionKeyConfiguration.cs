using BaseAuth.Foundation.Infrastructure.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Anh xa bang <c>&lt;schema&gt;.field_encryption_key</c> (ADR-0023 QD 4): <c>phien_ban</c> duy nhat, dung mot dong <c>DangDung</c> (chi muc duy nhat mot phan), khoa da thu hoi
/// khong con vat lieu khoa (check). Loai khoi nhat ky kiem toan va <c>key_da_bao_ve</c> la bi mat (NK-13, CSDL-18).
/// </summary>
internal sealed class FieldEncryptionKeyConfiguration : IEntityTypeConfiguration<FieldEncryptionKey>
{
    public void Configure(EntityTypeBuilder<FieldEncryptionKey> builder)
    {
        builder.ToTable(FieldEncryptionModelBuilderExtensions.TenBangFieldEncryptionKey, tabl =>
        {
            tabl.HasCheckConstraint("ck_field_encryption_key_phien_ban_hop_le", "phien_ban > 0");
            tabl.HasCheckConstraint(
                "ck_field_encryption_key_thu_hoi_hop_le",
                "(trang_thai = 'DaThuHoi' AND thoi_diem_thu_hoi IS NOT NULL AND octet_length(key_da_bao_ve) = 0) OR (trang_thai <> 'DaThuHoi' AND thoi_diem_thu_hoi IS NULL AND octet_length(key_da_bao_ve) > 0)");
        });
        builder.HasKey(e => e.Id).HasName("pk_field_encryption_key");
        builder.UseKiemToanLoaiTru();

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(e => e.PhienBan).HasColumnName("phien_ban").ValueGeneratedNever();
        builder.Property(e => e.TrangThai).HasColumnName("trang_thai");
        builder.Property(e => e.KeyDaBaoVe).HasColumnName("key_da_bao_ve").HasColumnType("bytea").IsRequired().UseBiMat();
        builder.Property(e => e.ThoiDiemTao).HasColumnName("thoi_diem_tao");
        builder.Property(e => e.ThoiDiemThuHoi).HasColumnName("thoi_diem_thu_hoi");

        // Slice dung: giai ma tim khoa theo kid (phien_ban) trong ban ma; xoay khoa lay phien ban lon nhat.
        builder.HasIndex(e => e.PhienBan).IsUnique().HasDatabaseName("ix_field_encryption_key_phien_ban");

        // ADR-0023 QD 4: tai moi thoi diem dung mot khoa dang dung; hai lan xoay dong thoi thi mot lan that bai.
        builder.HasIndex(e => e.TrangThai).IsUnique().HasDatabaseName("ix_field_encryption_key_trang_thai").HasFilter("trang_thai = 'DangDung'");
    }
}
