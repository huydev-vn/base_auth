using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Domain.Security;

namespace BaseAuth.Foundation.Api.Serialization;

/// <summary>
/// Converter cap thuoc tinh do <see cref="CheDuLieuCaNhanJson"/> gan: ghi chuoi da che (<see cref="Masking"/>) theo <see cref="QuyTac"/> cho moi kieu (chuoi, <see cref="DateOnly"/>,
/// kieu dinh dang duoc); doc thi dung converter mac dinh cua <typeparamref name="T"/> (request khong bi che). <see langword="null"/> ghi <c>null</c>.
/// </summary>
/// <typeparam name="T">Kieu thuoc tinh DTO.</typeparam>
public sealed class CheDuLieuCaNhanJsonConverter<T> : JsonConverter<T>
{
    public CheDuLieuCaNhanJsonConverter(QuyTacChe quyTac)
    {
        if (!Enum.IsDefined(quyTac))
        {
            throw new ArgumentOutOfRangeException(nameof(quyTac), quyTac, "Quy tac che khong hop le.");
        }

        QuyTac = quyTac;
    }

    public QuyTacChe QuyTac { get; }

    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        ((JsonConverter<T>)options.GetConverter(typeof(T))).Read(ref reader, typeToConvert, options);

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        var chuoi = value switch
        {
            null => null,
            string giaTri => giaTri,
            DateOnly ngay => ngay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IFormattable dinhDang => dinhDang.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString(),
        };
        if (chuoi is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(Masking.Che(chuoi, QuyTac));
    }
}
