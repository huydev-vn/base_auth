using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Tien ich gui request va doc phan hoi cho test pipeline HTTP.</summary>
public static class HttpThuTienIch
{
    public const string TienToApi = "/api/v1/kiem-thu/";

    public static readonly Guid NguoiA = new("0193abcd-0000-7000-8000-0000000000a1");

    public static readonly Guid NguoiB = new("0193abcd-0000-7000-8000-0000000000b2");

    public static HttpRequestMessage TaoRequest(HttpMethod phuongThuc, string duongDan, string? thanJson = null, Guid? chuThe = null, IReadOnlyDictionary<string, string>? header = null)
    {
        var request = new HttpRequestMessage(phuongThuc, new Uri(duongDan, UriKind.Relative));
        if (thanJson is not null)
        {
            request.Content = new StringContent(thanJson, Encoding.UTF8, new MediaTypeHeaderValue("application/json"));
        }

        if (chuThe is { } id)
        {
            request.Headers.Add(XacThucThuHandler.HeaderChuThe, id.ToString());
        }

        if (header is not null)
        {
            foreach (var cap in header)
            {
                _ = request.Headers.TryAddWithoutValidation(cap.Key, cap.Value);
            }
        }

        return request;
    }

    public static async Task<HttpResponseMessage> GuiAsync(HttpClient client, HttpMethod phuongThuc, string duongDan, string? thanJson = null, Guid? chuThe = null, IReadOnlyDictionary<string, string>? header = null, CancellationToken cancellationToken = default)
    {
        using var request = TaoRequest(phuongThuc, duongDan, thanJson, chuThe, header);
        return await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    public static IReadOnlyDictionary<string, string> Khoa(string khoa) =>
        new Dictionary<string, string>(StringComparer.Ordinal) { ["Idempotency-Key"] = khoa };

    public static string KhoaMoi() => Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString("D", System.Globalization.CultureInfo.InvariantCulture);

    public static async Task<JsonDocument> DocJsonAsync(HttpResponseMessage phanHoi, CancellationToken cancellationToken)
    {
        var noiDung = await phanHoi.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        return JsonDocument.Parse(noiDung);
    }

    public static string? LayHeader(HttpResponseMessage phanHoi, string ten) =>
        phanHoi.Headers.TryGetValues(ten, out var giaTri) ? giaTri.Single() : phanHoi.Content.Headers.TryGetValues(ten, out var giaTriNoiDung) ? giaTriNoiDung.Single() : null;
}
