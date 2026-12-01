using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Encryption;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Quy uoc mo hinh EF dung chung cho moi <c>DbContext</c> module (KTB-DL-01, KTB-DL-02, CSDL-03, 06..09). Goi o <b>cuoi</b> <c>OnModelCreating</c>
/// (sau khi da ap dung cau hinh tung entity); <c>DinhDanhDbContext</c> (ke thua <c>IdentityUserContext</c>) goi cung phuong thuc nay (KTB-DL-01).
/// Ten cot/bang snake_case do <c>UseSnakeCaseNamingConvention()</c> ben tuy chon DbContext lo.
/// </summary>
public static class ModuleModelExtensions
{
    private const int DoDaiTenToiDa = 63;

    private const string UuidToanKhong = "00000000-0000-0000-0000-000000000000";

    /// <summary>
    /// Ap dung: schema mac dinh; <c>DateTimeOffset</c> thanh <c>timestamptz</c> UTC lam tron micro giay; enum thanh <c>text</c> kem check <c>ck_&lt;bang&gt;_&lt;cot&gt;_hop_le</c>;
    /// <c>ConcurrencyToken</c> thanh <c>xmin</c>; cot kiem toan not null va check khac UUID toan so 0; loc toan cuc xoa mem kem check <c>ck_&lt;bang&gt;_da_xoa_hop_le</c>;
    /// thuoc tinh mang <see cref="BiMatAttribute"/> bi bo khoi nhat ky kiem toan; thuoc tinh mang <see cref="DuLieuCaNhanAttribute"/> duoc danh dau che trong nhat ky kiem toan (NK-08) va, khi <see cref="DuLieuCaNhanAttribute.NhayCam"/>, ma hoa truong (CSDL-17).
    /// </summary>
    public static ModelBuilder UseModuleConventions(this ModelBuilder modelBuilder, string tenSchema)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenSchema);

        modelBuilder.HasDefaultSchema(tenSchema);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().ToList())
        {
            CapNhatKieuIdKieuManh(entityType);
            CapNhatKieuThoiGian(entityType);
            CapNhatKieuEnum(entityType);
            CapNhatConcurrencyToken(entityType);
            CapNhatCotKiemToan(entityType);
            CapNhatXoaMem(entityType);
            CapNhatDuLieuCaNhan(entityType);
        }

        return modelBuilder;
    }

    /// <summary>
    /// Quy uoc cho <see cref="ModelConfigurationBuilder"/> (goi trong <c>ConfigureConventions</c>): <see cref="DomainEvent"/> khong bao gio la entity va thuoc tinh
    /// <c>IAggregateRoot.DanhSachDomainEvent</c> khong duoc anh xa (KTB-DE-02). <c>DinhDanhDbContext</c> goi cung phuong thuc nay (KTB-DL-01).
    /// </summary>
    public static ModelConfigurationBuilder UseModuleConventions(this ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);

        _ = configurationBuilder.IgnoreAny<DomainEvent>();
        return configurationBuilder;
    }

    /// <summary>Id kieu manh <c>&lt;KhaiNiem&gt;Id</c> (ADR-0021 QD 4): converter sang <c>Guid</c>, cot <c>uuid</c>, khoa chinh khong tu sinh (CSDL-04).</summary>
    private static void CapNhatKieuIdKieuManh(IMutableEntityType entityType)
    {
        foreach (var thuocTinh in entityType.GetDeclaredProperties())
        {
            var kieu = Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType;
            if (!kieu.IsValueType || !typeof(IIdKieuManh).IsAssignableFrom(kieu) || thuocTinh.GetValueConverter() is not null)
            {
                continue;
            }

            thuocTinh.SetValueConverter(TaoBoChuyenDoiId(kieu));
            thuocTinh.SetColumnType("uuid");
            if (thuocTinh.IsPrimaryKey())
            {
                thuocTinh.ValueGenerated = ValueGenerated.Never;
            }
        }
    }

    private static ValueConverter TaoBoChuyenDoiId(Type kieuId)
    {
        var thamSoId = Expression.Parameter(kieuId, "id");
        var sangGuid = Expression.Lambda(Expression.Property(thamSoId, nameof(IIdKieuManh.GiaTri)), thamSoId);
        var thamSoGuid = Expression.Parameter(typeof(Guid), "giaTri");
        var hamTao = kieuId.GetConstructor([typeof(Guid)])
            ?? throw new InvalidOperationException($"Id kieu manh {kieuId.Name} phai co constructor nhan mot Guid (ADR-0021 QD 3).");
        var tuGuid = Expression.Lambda(Expression.New(hamTao, thamSoGuid), thamSoGuid);
        var kieuBoChuyenDoi = typeof(ValueConverter<,>).MakeGenericType(kieuId, typeof(Guid));
        return (ValueConverter)Activator.CreateInstance(kieuBoChuyenDoi, sangGuid, tuGuid, null)!;
    }

    private static void CapNhatKieuThoiGian(IMutableEntityType entityType)
    {
        foreach (var thuocTinh in entityType.GetDeclaredProperties())
        {
            var kieu = Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType;
            if (kieu != typeof(DateTimeOffset) || thuocTinh.GetValueConverter() is not null)
            {
                continue;
            }

            thuocTinh.SetValueConverter(new DateTimeOffsetMicroConverter());
            thuocTinh.SetColumnType("timestamptz");
        }
    }

    private static void CapNhatKieuEnum(IMutableEntityType entityType)
    {
        var tenBang = entityType.GetTableName();
        foreach (var thuocTinh in entityType.GetDeclaredProperties())
        {
            var kieu = Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType;
            if (!kieu.IsEnum || thuocTinh.GetValueConverter() is not null)
            {
                continue;
            }

            var boChuyenDoi = (ValueConverter)Activator.CreateInstance(typeof(EnumToStringConverter<>).MakeGenericType(kieu))!;
            thuocTinh.SetValueConverter(boChuyenDoi);
            thuocTinh.SetColumnType("text");

            var tenCot = TenSnakeCase.Chuyen(thuocTinh.GetColumnName());
            thuocTinh.SetColumnName(tenCot);
            if (tenBang is null)
            {
                continue;
            }

            var danhSachGiaTri = string.Join(", ", Enum.GetNames(kieu).Select(ten => string.Create(CultureInfo.InvariantCulture, $"'{ten}'")));
            ThemCheck(entityType, tenBang, $"{tenCot}_hop_le", string.Create(CultureInfo.InvariantCulture, $"{tenCot} IN ({danhSachGiaTri})"));
        }
    }

    private static void CapNhatConcurrencyToken(IMutableEntityType entityType)
    {
        if (entityType.BaseType is not null || !typeof(IConcurrencyToken).IsAssignableFrom(entityType.ClrType))
        {
            return;
        }

        var thuocTinh = entityType.FindProperty(nameof(IConcurrencyToken.ConcurrencyToken));
        if (thuocTinh is null)
        {
            return;
        }

        thuocTinh.SetColumnName("xmin");
        thuocTinh.SetColumnType("xid");
        thuocTinh.IsConcurrencyToken = true;
        thuocTinh.ValueGenerated = ValueGenerated.OnAddOrUpdate;
    }

    private static void CapNhatCotKiemToan(IMutableEntityType entityType)
    {
        var tenBang = entityType.GetTableName();
        var kieuClr = entityType.ClrType;
        if (typeof(IKiemToanTao).IsAssignableFrom(kieuClr))
        {
            DatBatBuocKhacKhong(entityType, tenBang, nameof(IKiemToanTao.ThoiDiemTao), nameof(IKiemToanTao.TaoBoiId));
        }

        if (typeof(IKiemToanCapNhat).IsAssignableFrom(kieuClr))
        {
            DatBatBuocKhacKhong(entityType, tenBang, nameof(IKiemToanCapNhat.ThoiDiemCapNhat), nameof(IKiemToanCapNhat.CapNhatBoiId));
        }
    }

    private static void DatBatBuocKhacKhong(IMutableEntityType entityType, string? tenBang, string tenThoiDiem, string tenChuThe)
    {
        var thoiDiem = entityType.FindProperty(tenThoiDiem);
        if (thoiDiem is not null)
        {
            thoiDiem.IsNullable = false;
        }

        var chuThe = entityType.FindProperty(tenChuThe);
        if (chuThe is null)
        {
            return;
        }

        chuThe.IsNullable = false;
        if (tenBang is not null)
        {
            var tenCot = TenSnakeCase.Chuyen(chuThe.Name);
            ThemCheck(entityType, tenBang, $"{tenCot}_khac_khong", KhacKhong(tenCot));
        }
    }

    private static void CapNhatXoaMem(IMutableEntityType entityType)
    {
        if (entityType.BaseType is not null || !typeof(IXoaMem).IsAssignableFrom(entityType.ClrType))
        {
            return;
        }

        var daXoa = entityType.ClrType.GetProperty(nameof(IXoaMem.DaXoa));
        if (daXoa is not null)
        {
            var thamSo = Expression.Parameter(entityType.ClrType, "e");
            var boLoc = Expression.Lambda(Expression.Not(Expression.Property(thamSo, daXoa)), thamSo);
            entityType.SetQueryFilter("XoaMem", boLoc);
        }

        var tenBang = entityType.GetTableName();
        if (tenBang is null)
        {
            return;
        }

        var cotDaXoa = TenSnakeCase.Chuyen(nameof(IXoaMem.DaXoa));
        var cotThoiDiemXoa = TenSnakeCase.Chuyen(nameof(IXoaMem.ThoiDiemXoa));
        var cotXoaBoiId = TenSnakeCase.Chuyen(nameof(IXoaMem.XoaBoiId));
        ThemCheck(
            entityType,
            tenBang,
            "da_xoa_hop_le",
            string.Create(
                CultureInfo.InvariantCulture,
                $"({cotDaXoa} = false AND {cotThoiDiemXoa} IS NULL AND {cotXoaBoiId} IS NULL) OR ({cotDaXoa} = true AND {cotThoiDiemXoa} IS NOT NULL AND {cotXoaBoiId} IS NOT NULL)"));
        ThemCheck(entityType, tenBang, $"{cotXoaBoiId}_khac_khong", KhacKhong(cotXoaBoiId));
    }

    /// <summary>
    /// <see cref="DuLieuCaNhanAttribute"/> la nguon duy nhat (CSDL-16, BM-DL-02): dat annotation che nhat ky kiem toan neu cau hinh chua dat tuong minh, va annotation
    /// <c>FieldEncryption</c> cho du lieu ca nhan nhay cam. <see cref="BiMatAttribute"/> dat annotation bi mat (nhat ky kiem toan bo han khoa, NK-08).
    /// </summary>
    private static void CapNhatDuLieuCaNhan(IMutableEntityType entityType)
    {
        foreach (var thuocTinh in entityType.GetDeclaredProperties())
        {
            if (thuocTinh.PropertyInfo?.GetCustomAttribute<BiMatAttribute>(inherit: true) is not null)
            {
                thuocTinh.SetAnnotation(KiemToanAnnotations.BiMat, true);
            }

            var danhDau = thuocTinh.PropertyInfo?.GetCustomAttribute<DuLieuCaNhanAttribute>(inherit: true);
            if (danhDau is null)
            {
                continue;
            }

            if (thuocTinh.FindAnnotation(KiemToanAnnotations.Masking) is null)
            {
                thuocTinh.SetAnnotation(KiemToanAnnotations.Masking, danhDau.QuyTacChe);
            }

            if (danhDau.NhayCam)
            {
                thuocTinh.SetAnnotation(FieldEncryptionModelBuilderExtensions.AnnotationFieldEncryption, true);
            }
        }
    }

    private static string KhacKhong(string tenCot) => string.Create(CultureInfo.InvariantCulture, $"{tenCot} <> '{UuidToanKhong}'");

    private static void ThemCheck(IMutableEntityType entityType, string tenBang, string moTa, string sql)
    {
        var ten = string.Create(CultureInfo.InvariantCulture, $"ck_{TenSnakeCase.Chuyen(tenBang)}_{moTa}");
        if (ten.Length > DoDaiTenToiDa)
        {
            throw new InvalidOperationException($"Ten check constraint '{ten}' dai hon {DoDaiTenToiDa} byte; dat ten tuong minh (DT-DB-05).");
        }

        if (entityType.FindCheckConstraint(ten) is null)
        {
            entityType.AddCheckConstraint(ten, sql);
        }
    }
}
