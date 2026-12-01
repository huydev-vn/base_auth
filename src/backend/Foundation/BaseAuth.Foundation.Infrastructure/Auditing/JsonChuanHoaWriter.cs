using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using BaseAuth.Foundation.Domain.Entities;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>
/// Tao chuoi JSON chuan hoa cho nhat ky (NK-08, CSDL-19): mot doi tuong, khoa sap xep ordinal tang dan, khong khoang trang thua, UTF-8,
/// <c>UnsafeRelaxedJsonEscaping</c>. Gia tri: chuoi; so theo <c>InvariantCulture</c>; <c>true</c>/<c>false</c>; <c>null</c>; <c>DateTimeOffset</c> dang
/// <c>yyyy-MM-ddTHH:mm:ss.ffffffZ</c>; <c>DateOnly</c> dang <c>yyyy-MM-dd</c>; enum bang ten; <c>Guid</c> chu thuong co gach noi; Id kieu manh ghi <c>Guid</c>.
/// Chuoi tao mot lan o module phat, khong ai phan tich roi tuan tu hoa lai.
/// </summary>
public static class JsonChuanHoaWriter
{
    private static readonly JsonWriterOptions TuyChonViet = new()
    {
        Indented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        SkipValidation = false,
    };

    /// <summary>Viet doi tuong tu cac cap (khoa, gia tri); khoa trung nhau la loi lap trinh.</summary>
    public static string Viet(IEnumerable<KeyValuePair<string, object?>> thanhPhan)
    {
        ArgumentNullException.ThrowIfNull(thanhPhan);

        var daSapXep = thanhPhan.OrderBy(t => t.Key, StringComparer.Ordinal).ToList();
        for (var i = 1; i < daSapXep.Count; i++)
        {
            if (string.Equals(daSapXep[i - 1].Key, daSapXep[i].Key, StringComparison.Ordinal))
            {
                throw new ArgumentException($"Khoa JSON trung: {daSapXep[i].Key}.", nameof(thanhPhan));
            }
        }

        using var luong = new MemoryStream();
        using (var viet = new Utf8JsonWriter(luong, TuyChonViet))
        {
            viet.WriteStartObject();
            foreach (var (khoa, giaTri) in daSapXep)
            {
                viet.WritePropertyName(khoa);
                VietGiaTri(viet, giaTri);
            }

            viet.WriteEndObject();
        }

        return System.Text.Encoding.UTF8.GetString(luong.GetBuffer(), 0, (int)luong.Length);
    }

    private static void VietGiaTri(Utf8JsonWriter viet, object? giaTri)
    {
        switch (giaTri)
        {
            case null:
                viet.WriteNullValue();
                break;
            case string chuoi:
                viet.WriteStringValue(chuoi);
                break;
            case bool coKhong:
                viet.WriteBooleanValue(coKhong);
                break;
            case IIdKieuManh id:
                viet.WriteStringValue(id.GiaTri.ToString("D", CultureInfo.InvariantCulture));
                break;
            case Guid guid:
                viet.WriteStringValue(guid.ToString("D", CultureInfo.InvariantCulture));
                break;
            case DateTimeOffset thoiDiem:
                viet.WriteStringValue(thoiDiem.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'", CultureInfo.InvariantCulture));
                break;
            case DateOnly ngay:
                viet.WriteStringValue(ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                break;
            case Enum enumGiaTri:
                viet.WriteStringValue(enumGiaTri.ToString());
                break;
            case int so:
                viet.WriteNumberValue(so);
                break;
            case long so:
                viet.WriteNumberValue(so);
                break;
            case short so:
                viet.WriteNumberValue(so);
                break;
            case byte so:
                viet.WriteNumberValue(so);
                break;
            case uint so:
                viet.WriteNumberValue(so);
                break;
            case ulong so:
                viet.WriteNumberValue(so);
                break;
            case decimal so:
                viet.WriteRawValue(so.ToString(CultureInfo.InvariantCulture));
                break;
            case double so:
                viet.WriteRawValue(so.ToString("R", CultureInfo.InvariantCulture));
                break;
            case float so:
                viet.WriteRawValue(so.ToString("R", CultureInfo.InvariantCulture));
                break;
            default:
                viet.WriteStringValue(Convert.ToString(giaTri, CultureInfo.InvariantCulture));
                break;
        }
    }
}
