using BaseAuth.Foundation.Infrastructure.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Anh xa bang <c>&lt;schema&gt;.data_protection_keys</c> (cot <c>id</c>, <c>friendly_name</c>, <c>xml</c> theo tu dien muc 7). Loai khoi nhat ky kiem toan: noi dung la vat lieu khoa
/// (NK-13), moi thay doi do Data Protection tu quan ly.
/// </summary>
internal sealed class DataProtectionKeyEntryConfiguration : IEntityTypeConfiguration<DataProtectionKeyEntry>
{
    public void Configure(EntityTypeBuilder<DataProtectionKeyEntry> builder)
    {
        builder.ToTable(FieldEncryptionModelBuilderExtensions.TenBangDataProtectionKeys);
        builder.HasKey(e => e.Id).HasName("pk_data_protection_keys");
        builder.UseKiemToanLoaiTru();

        builder.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(e => e.FriendlyName).HasColumnName("friendly_name").HasColumnType("varchar(256)").HasMaxLength(256);
        builder.Property(e => e.Xml).HasColumnName("xml").HasColumnType("text").IsRequired();
    }
}
