using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using BaseAuth.Foundation.Domain.Security;

namespace BaseAuth.Foundation.Api.Serialization;

/// <summary>
/// Modifier <c>System.Text.Json</c> che du lieu ca nhan trong DTO tra ve (CSDL-16, API-10, BM-TQ-04 (2)(3)): thuoc tinh mang <see cref="DuLieuCaNhanAttribute"/> (quy tac khac
/// <see cref="QuyTacChe.KhongChe"/>) ghi gia tri da che bang <see cref="CheDuLieuCaNhanJsonConverter{T}"/>; thuoc tinh mang <see cref="BiMatAttribute"/> khong bao gio ghi ra response.
/// Chi doi chieu ghi; doc request giu nguyen. Attribute la nguon duy nhat (khong cau hinh theo DTO). Ban day du qua permission <c>XemDayDu</c> chua co (CH-03, CH-57).
/// </summary>
public static class CheDuLieuCaNhanJson
{
    /// <summary>Ap dung len <paramref name="typeInfo"/> (dang ky qua <c>WithAddedModifier</c> o <see cref="JsonCauHinhExtensions.CauHinh"/>).</summary>
    public static void ApDung(JsonTypeInfo typeInfo)
    {
        ArgumentNullException.ThrowIfNull(typeInfo);
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        foreach (var thuocTinh in typeInfo.Properties)
        {
            if (thuocTinh.AttributeProvider is not MemberInfo thanhVien)
            {
                continue;
            }

            if (thanhVien.GetCustomAttribute<BiMatAttribute>(inherit: true) is not null)
            {
                thuocTinh.ShouldSerialize = static (_, _) => false;
                continue;
            }

            var danhDau = thanhVien.GetCustomAttribute<DuLieuCaNhanAttribute>(inherit: true);
            if (danhDau is null || danhDau.QuyTacChe == QuyTacChe.KhongChe)
            {
                continue;
            }

            var kieuConverter = typeof(CheDuLieuCaNhanJsonConverter<>).MakeGenericType(thuocTinh.PropertyType);
            thuocTinh.CustomConverter = (JsonConverter)Activator.CreateInstance(kieuConverter, danhDau.QuyTacChe)!;
        }
    }
}
