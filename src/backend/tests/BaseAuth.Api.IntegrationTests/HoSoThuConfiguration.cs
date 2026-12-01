using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Encryption;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Api.IntegrationTests;

internal sealed class HoSoThuConfiguration : IEntityTypeConfiguration<HoSoThu>
{
    public void Configure(EntityTypeBuilder<HoSoThu> builder)
    {
        builder.ToTable("ho_so_thu");
        builder.HasKey(e => e.Id).HasName("pk_ho_so_thu");
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.SoDienThoai).UseFieldEncryption().UseMasking(QuyTacChe.SoDienThoai);
        builder.Property(e => e.HoTen).HasMaxLength(256);
        builder.Property(e => e.GhiChu).HasMaxLength(256);
        builder.UseKiemToanLoaiTru();
    }
}
