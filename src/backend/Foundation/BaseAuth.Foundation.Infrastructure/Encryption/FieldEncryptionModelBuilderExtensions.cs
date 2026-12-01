using System.Globalization;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Cau hinh model cho <c>FieldEncryption</c> (CSDL-17, ADR-0023 QD 2, 4): bang khoa (<see cref="UseFieldEncryptionKeyTables"/>, chi <c>DbContext</c> giu key ring goi — <c>DinhDanhDbContext</c>),
/// danh dau cot ma hoa (<see cref="UseFieldEncryption{TThuocTinh}"/> hoac <c>DuLieuCaNhanAttribute.NhayCam</c>) va gan converter cho moi cot da danh dau (<c>ModuleDbContext</c> goi
/// <see cref="UseFieldEncryptionConverters"/> sau quy uoc chung).
/// </summary>
public static class FieldEncryptionModelBuilderExtensions
{
    public const string TenBangFieldEncryptionKey = "field_encryption_key";

    public const string TenBangDataProtectionKeys = "data_protection_keys";

    /// <summary>Ten annotation danh dau cot ma hoa truong.</summary>
    public const string AnnotationFieldEncryption = "BaseAuth:FieldEncryption";

    /// <summary>Them bang <c>field_encryption_key</c> va <c>data_protection_keys</c> vao model (goi trong <c>TaoMoHinh</c> cua <c>DbContext</c> giu key ring).</summary>
    public static ModelBuilder UseFieldEncryptionKeyTables(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfiguration(new FieldEncryptionKeyConfiguration());
        modelBuilder.ApplyConfiguration(new DataProtectionKeyEntryConfiguration());
        return modelBuilder;
    }

    /// <summary>Cot luu dang ban ma <c>FieldEncryption</c> (<c>bytea</c>); chi thuoc tinh <see cref="string"/>.</summary>
    public static PropertyBuilder<TThuocTinh> UseFieldEncryption<TThuocTinh>(this PropertyBuilder<TThuocTinh> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.HasAnnotation(AnnotationFieldEncryption, true);
    }

    /// <summary>
    /// Gan <see cref="FieldEncryptionConverter"/> cho moi thuoc tinh co annotation <see cref="AnnotationFieldEncryption"/>: cot <c>bytea</c>, ngu canh AAD <c>schema.bang.cot</c>.
    /// <paramref name="keyRing"/> <see langword="null"/> (thiet ke migration, host chua dang ky <c>AddFieldEncryption</c>) thi converter nem loi khi dung (dong khi loi).
    /// </summary>
    public static ModelBuilder UseFieldEncryptionConverters(this ModelBuilder modelBuilder, string tenSchema, FieldEncryptionKeyRing? keyRing)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenSchema);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var thuocTinh in entityType.GetDeclaredProperties().Where(p => p.FindAnnotation(AnnotationFieldEncryption)?.Value is true))
            {
                GanConverter(entityType, thuocTinh, tenSchema, keyRing);
            }
        }

        return modelBuilder;
    }

    private static void GanConverter(IMutableEntityType entityType, IMutableProperty thuocTinh, string tenSchema, FieldEncryptionKeyRing? keyRing)
    {
        if (thuocTinh.ClrType != typeof(string))
        {
            throw new InvalidOperationException(
                $"FieldEncryption chi ho tro thuoc tinh string; {entityType.DisplayName()}.{thuocTinh.Name} co kieu {thuocTinh.ClrType.Name} (CSDL-17).");
        }

        var tenBang = entityType.GetTableName()
            ?? throw new InvalidOperationException($"Entity {entityType.DisplayName()} khong anh xa bang nen khong ma hoa truong duoc.");
        var nguCanh = string.Create(
            CultureInfo.InvariantCulture,
            $"{entityType.GetSchema() ?? tenSchema}.{TenSnakeCase.Chuyen(tenBang)}.{TenSnakeCase.Chuyen(thuocTinh.GetColumnName())}");
        thuocTinh.SetValueConverter(new FieldEncryptionConverter(keyRing, nguCanh));
        thuocTinh.SetColumnType("bytea");
    }
}
