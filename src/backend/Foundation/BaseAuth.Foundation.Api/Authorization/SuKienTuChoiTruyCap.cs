using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Api.Authorization;

/// <summary>
/// Ghi <c>LoaiSuKien.TuChoiTruyCap</c> (NK-04 dong 20, BM-TQ-02) khi request bi <c>403</c> vi thieu quyen han: qua port <see cref="ISuKienAnNinhService"/> (KTB-GT-08; NhatKy cai dat),
/// chi tiet <c>maLoi</c> va <c>maQuyenHan</c> (cac permission code cua policy). Port chua dang ky hoac ghi that bai thi log <c>Error</c> roi nem tiep (request thanh <c>500</c>,
/// khong tra <c>403</c> ma thieu nhat ky; NK-06 muc 2, dong khi loi).
/// </summary>
public static class SuKienTuChoiTruyCap
{
    public const string KhoaMaLoi = "maLoi";

    public const string KhoaMaQuyenHan = "maQuyenHan";

    public static async Task GhiAsync(HttpContext context, AuthorizationPolicy? policy)
    {
        ArgumentNullException.ThrowIfNull(context);

        var chiTiet = new Dictionary<string, string>(StringComparer.Ordinal) { [KhoaMaLoi] = MaLoi.QuyenHanTuChoiTruyCap };
        var maQuyenHan = policy?.Requirements.OfType<QuyenHanRequirement>().Select(r => r.MaQuyenHan).ToList() ?? [];
        if (maQuyenHan.Count > 0)
        {
            chiTiet[KhoaMaQuyenHan] = string.Join(',', maQuyenHan);
        }

        var suKien = new SuKienAnNinh(LoaiSuKien.TuChoiTruyCap, chiTiet: chiTiet);
        try
        {
            var dichVu = context.RequestServices.GetRequiredService<ISuKienAnNinhService>();
            await dichVu.TaoAsync(suKien, context.RequestAborted).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(SuKienTuChoiTruyCap).FullName!);
            QuyenHanLog.LogGhiSuKienAnNinhThatBai(logger, LoaiSuKien.TuChoiTruyCap, ex);
            throw;
        }
    }
}
