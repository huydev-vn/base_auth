using System.Globalization;
using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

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

    private static readonly ValueConverter<DateOnly, string> NgaySangChuoi = new(
        ngay => ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        chuoi => DateOnly.ParseExact(chuoi, "yyyy-MM-dd", CultureInfo.InvariantCulture));

    /// <summary>Them bang <c>field_encryption_key</c> va <c>data_protection_keys</c> vao model (goi trong <c>TaoMoHinh</c> cua <c>DbContext</c> giu key ring).</summary>
    public static ModelBuilder UseFieldEncryptionKeyTables(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfiguration(new FieldEncryptionKeyConfiguration());
        modelBuilder.ApplyConfiguration(new DataProtectionKeyEntryConfiguration());
        return modelBuilder;
    }

    /// <summary>
    /// Cot luu dang ban ma <c>FieldEncryption</c> (<c>bytea</c>): thuoc tinh <see cref="string"/>, <see cref="DateOnly"/> hoac co converter sang chuoi; phai kem quy tac che
    /// (<c>UseMasking</c>/<c>DuLieuCaNhanAttribute</c>) hoac bi mat (<c>UseBiMat</c>/<c>BiMatAttribute</c>).
    /// </summary>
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
        KiemCheVaBiMat(entityType, thuocTinh);
        var tenBang = entityType.GetTableName()
            ?? throw new InvalidOperationException($"Entity {entityType.DisplayName()} khong anh xa bang nen khong ma hoa truong duoc.");
        var nguCanh = string.Create(
            CultureInfo.InvariantCulture,
            $"{entityType.GetSchema() ?? tenSchema}.{TenSnakeCase.Chuyen(tenBang)}.{TenSnakeCase.Chuyen(thuocTinh.GetColumnName())}");
        var maHoa = new FieldEncryptionConverter(keyRing, nguCanh);
        thuocTinh.SetValueConverter(GhepConverter(entityType, thuocTinh, maHoa));
        thuocTinh.SetColumnType("bytea");
    }

    /// <summary>
    /// Converter cuoi cung cua cot ma hoa: converter co san cua thuoc tinh (vi du value object <c>HasConversion</c> sang chuoi) ghep truoc <paramref name="maHoa"/>; khong co thi
    /// <see cref="string"/> ma hoa truc tiep, <see cref="DateOnly"/> doi sang chuoi <c>yyyy-MM-dd</c> roi ma hoa. Kieu khac (so, enum co check constraint, thoi diem) thi nem loi khi dung model.
    /// </summary>
    private static ValueConverter GhepConverter(IMutableEntityType entityType, IMutableProperty thuocTinh, FieldEncryptionConverter maHoa)
    {
        var kieu = Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType;
        if (kieu.IsEnum)
        {
            throw KieuKhongHoTro(entityType, thuocTinh);
        }

        var coSan = thuocTinh.GetValueConverter();
        if (coSan is not null)
        {
            return coSan.ProviderClrType == typeof(string) ? coSan.ComposeWith(maHoa) : throw KieuKhongHoTro(entityType, thuocTinh);
        }

        if (kieu == typeof(string))
        {
            return maHoa;
        }

        return kieu == typeof(DateOnly) ? NgaySangChuoi.ComposeWith(maHoa) : throw KieuKhongHoTro(entityType, thuocTinh);
    }

    /// <summary>
    /// Cot ma hoa phai co quy tac che khac <c>KhongChe</c> (nhat ky kiem toan ghi ban ro da che, NK-08) hoac la bi mat (bo han khoa, CSDL-18); thieu ca hai thi nem loi khi dung
    /// model, khong de ban ro day du lot vao nhat ky kiem toan.
    /// </summary>
    private static void KiemCheVaBiMat(IMutableEntityType entityType, IMutableProperty thuocTinh)
    {
        var biMat = thuocTinh.FindAnnotation(KiemToanAnnotations.BiMat)?.Value is true;
        var coChe = thuocTinh.FindAnnotation(KiemToanAnnotations.Masking)?.Value is QuyTacChe quyTac && quyTac != QuyTacChe.KhongChe;
        if (!biMat && !coChe)
        {
            throw new InvalidOperationException(
                $"Cot FieldEncryption {entityType.DisplayName()}.{thuocTinh.Name} phai co quy tac che khac KhongChe (DuLieuCaNhanAttribute hoac UseMasking) hoac la bi mat (BiMatAttribute hoac UseBiMat) (NK-08, CSDL-17).");
        }
    }

    private static InvalidOperationException KieuKhongHoTro(IMutableEntityType entityType, IMutableProperty thuocTinh) =>
        new($"FieldEncryption chi ho tro string, DateOnly hoac thuoc tinh co converter sang string; {entityType.DisplayName()}.{thuocTinh.Name} co kieu {thuocTinh.ClrType.Name} (CSDL-17).");
}
