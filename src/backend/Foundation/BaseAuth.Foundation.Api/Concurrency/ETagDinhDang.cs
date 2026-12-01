using System.Globalization;

namespace BaseAuth.Foundation.Api.Concurrency;

/// <summary><c>ETag</c> manh dang <c>"&lt;ConcurrencyToken thap phan&gt;"</c> tu cot <c>xmin</c> (API-14); cam ETag yeu <c>W/"..."</c>.</summary>
public static class ETagDinhDang
{
    /// <summary>Tao gia tri header <c>ETag</c> tu token dong thoi, vi du <c>"40921"</c>.</summary>
    public static string Tao(uint concurrencyToken) => string.Create(CultureInfo.InvariantCulture, $"\"{concurrencyToken}\"");
}
