using System.Buffers;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>
/// Dau van tay SHA-256 cua request (API-13 muc 3): phuong thuc HTTP, route template, gia tri tham so route (xep theo ten) va than. Than <c>multipart/form-data</c> bam theo tung phan
/// (ten truong, ten tep, noi dung) de khong phu thuoc ranh gioi multipart. Khong luu than request. Than phai da dem (<c>EnableBuffering</c>); tinh xong tua ve dau.
/// </summary>
public static class IdempotencyDauVanTay
{
    private const int KichThuocBoDem = 8192;

    /// <summary>Tinh dau van tay dang hex chu thuong 64 ky tu.</summary>
    /// <exception cref="InvalidOperationException">Than chua duoc dem de tua lai.</exception>
    public static async ValueTask<string> TinhAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!request.Body.CanSeek)
        {
            throw new InvalidOperationException("Than request chua duoc dem (EnableBuffering) nen khong tinh duoc dau van tay idempotency.");
        }

        using var bam = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        ThemChuoi(bam, request.Method);
        ThemChuoi(bam, (request.HttpContext.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? string.Empty);
        foreach (var giaTri in request.RouteValues.OrderBy(c => c.Key, StringComparer.Ordinal))
        {
            ThemChuoi(bam, giaTri.Key);
            ThemChuoi(bam, Convert.ToString(giaTri.Value, CultureInfo.InvariantCulture) ?? string.Empty);
        }

        request.Body.Position = 0;
        if (LayRanhGioiMultipart(request) is string ranhGioi)
        {
            await BamMultipartAsync(bam, request.Body, ranhGioi, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await BamLuongAsync(bam, request.Body, cancellationToken).ConfigureAwait(false);
        }

        request.Body.Position = 0;
        return Convert.ToHexStringLower(bam.GetHashAndReset());
    }

    private static string? LayRanhGioiMultipart(HttpRequest request)
    {
        if (!MediaTypeHeaderValue.TryParse(request.ContentType, out var loaiNoiDung)
            || !loaiNoiDung.MediaType.Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var ranhGioi = HeaderUtilities.RemoveQuotes(loaiNoiDung.Boundary).Value;
        return string.IsNullOrEmpty(ranhGioi) ? null : ranhGioi;
    }

    private static async ValueTask BamMultipartAsync(IncrementalHash bam, Stream luong, string ranhGioi, CancellationToken cancellationToken)
    {
        var docDen = new MultipartReader(ranhGioi, luong);
        while (await docDen.ReadNextSectionAsync(cancellationToken).ConfigureAwait(false) is MultipartSection phan)
        {
            var phanDau = ContentDispositionHeaderValue.TryParse(phan.ContentDisposition, out var disposition) ? disposition : null;
            ThemChuoi(bam, phanDau?.Name.Value ?? string.Empty);
            ThemChuoi(bam, phanDau?.FileName.Value ?? phanDau?.FileNameStar.Value ?? string.Empty);
            await BamLuongAsync(bam, phan.Body, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async ValueTask BamLuongAsync(IncrementalHash bam, Stream luong, CancellationToken cancellationToken)
    {
        var boDem = ArrayPool<byte>.Shared.Rent(KichThuocBoDem);
        try
        {
            int soByte;
            while ((soByte = await luong.ReadAsync(boDem.AsMemory(0, KichThuocBoDem), cancellationToken).ConfigureAwait(false)) > 0)
            {
                bam.AppendData(boDem, 0, soByte);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(boDem);
        }
    }

    private static void ThemChuoi(IncrementalHash bam, string giaTri)
    {
        var byteGiaTri = Encoding.UTF8.GetBytes(giaTri);
        Span<byte> doDai = stackalloc byte[sizeof(int)];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(doDai, byteGiaTri.Length);
        bam.AppendData(doDai);
        bam.AppendData(byteGiaTri);
    }
}
