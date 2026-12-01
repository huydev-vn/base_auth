using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace BaseAuth.Foundation.Api.Serialization;

/// <summary>
/// Thoi diem JSON theo API-19: <b>ghi</b> UTC dinh dang co dinh <c>yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'</c>; <b>doc</b> chi nhan ISO 8601 <b>co offset</b> (<c>Z</c> hoac <c>±hh:mm</c>) roi doi ve UTC.
/// Thieu offset thi nem <see cref="JsonException"/> mang <see cref="ThongDiepSaiDinhDang"/> de tang HTTP tra <c>errors[].code</c> = <c>SaiDinhDang</c> (API-08).
/// </summary>
public sealed partial class DateTimeOffsetJsonConverter : JsonConverter<DateTimeOffset>
{
    /// <summary>Thong diep noi bo danh dau loi sai dinh dang; khong bao gio tra ra client.</summary>
    public const string ThongDiepSaiDinhDang = "HeThong.Request.SaiDinhDang";

    private const string DinhDangGhi = "yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException(ThongDiepSaiDinhDang);
        }

        if (!TryDocCoOffset(reader.GetString(), out var giaTri))
        {
            throw new JsonException(ThongDiepSaiDinhDang);
        }

        return giaTri;
    }

    /// <summary>Doc chuoi ISO 8601 <b>co offset</b> (<c>Z</c> hoac <c>±hh:mm</c>) roi doi ve UTC; dung chung cho than JSON va query (API-19). Thieu offset hoac sai dinh dang thi tra <c>false</c>.</summary>
    public static bool TryDocCoOffset(string? chuoi, out DateTimeOffset giaTri)
    {
        giaTri = default;
        if (chuoi is null || !MauCoOffset().IsMatch(chuoi) || !DateTimeOffset.TryParse(chuoi, CultureInfo.InvariantCulture, DateTimeStyles.None, out var docDuoc))
        {
            return false;
        }

        giaTri = docDuoc.ToUniversalTime();
        return true;
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteStringValue(value.UtcDateTime.ToString(DinhDangGhi, CultureInfo.InvariantCulture));
    }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d{1,7})?(Z|[+-]\d{2}:\d{2})$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauCoOffset();
}
