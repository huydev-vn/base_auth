using BaseAuth.Foundation.Domain.Security;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>
/// Danh dau cach ghi nhat ky kiem toan trong <c>&lt;KhaiNiem&gt;Configuration</c> (NK-07, NK-08): che du lieu ca nhan, bo han thuoc tinh bi mat, loai tru ca bang.
/// Day la cach danh dau trong phan model; attribute <see cref="DuLieuCaNhanAttribute"/>, <see cref="BiMatAttribute"/> tren thuoc tinh entity dat cung annotation qua quy uoc
/// <c>UseModuleConventions</c> (CSDL-16).
/// </summary>
public static class KiemToanBuilderExtensions
{
    /// <summary>Thuoc tinh la du lieu ca nhan: ghi nhat ky kiem toan o dang da che theo <paramref name="quyTac"/> (NK-08).</summary>
    public static PropertyBuilder<TThuocTinh> UseMasking<TThuocTinh>(this PropertyBuilder<TThuocTinh> builder, QuyTacChe quyTac)
    {
        ArgumentNullException.ThrowIfNull(builder);
        if (!Enum.IsDefined(quyTac))
        {
            throw new ArgumentOutOfRangeException(nameof(quyTac), quyTac, "Quy tac che khong hop le.");
        }

        return builder.HasAnnotation(KiemToanAnnotations.Masking, quyTac);
    }

    /// <summary>Thuoc tinh la bi mat (CSDL-18): khong bao gio xuat hien trong gia tri cu/moi cua nhat ky kiem toan; bo han khoa, khong ghi ky tu che.</summary>
    public static PropertyBuilder<TThuocTinh> UseBiMat<TThuocTinh>(this PropertyBuilder<TThuocTinh> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.HasAnnotation(KiemToanAnnotations.BiMat, true);
    }

    /// <summary>Loai tru ca entity khoi nhat ky kiem toan (bang trong danh sach loai tru NK-07, vi du bang ky thuat cua thu vien).</summary>
    public static EntityTypeBuilder<TEntity> UseKiemToanLoaiTru<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder.HasAnnotation(KiemToanAnnotations.LoaiTru, true);
    }
}
