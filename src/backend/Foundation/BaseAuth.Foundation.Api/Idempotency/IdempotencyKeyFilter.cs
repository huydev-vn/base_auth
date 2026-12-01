using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Versioning;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>
/// Endpoint filter <c>Idempotency-Key</c> (API-13, KTB-IDEM-01). Luong: (1) header thieu/sai dinh dang -> <c>400</c>, khong cham DB; (2) dau van tay SHA-256 tu than da dem; (3) giu cho:
/// da hoan tat cung dau van tay -> phat lai kem <c>Idempotency-Replayed</c> (hoac <c>409</c> khi phan hoi chua bi mat), khac dau van tay -> <c>422</c>, dang xu ly chua qua han -> <c>409</c>,
/// dang xu ly qua han -> chiem lai; (4) danh dau scope "dang trong idempotency" roi goi endpoint; (5) doc phan hoi ma khong thuc thi, hoan tat trong giao dich dang mo roi commit, sau do moi tra ket qua;
/// (6) exception -> giao dich dang mo bi huy khi scope giai phong (chua commit), xoa giu cho, nem lai de <c>IExceptionHandler</c> tra <c>500</c>.
/// </summary>
public sealed partial class IdempotencyKeyFilter(
    IOptionsMonitor<GioiHanRequestOptions> gioiHan,
    TimeProvider thoiGian,
    ILogger<IdempotencyKeyFilter> logger) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        var httpContext = context.HttpContext;
        var endpoint = httpContext.GetEndpoint();
        var metadata = endpoint?.Metadata.GetMetadata<IdempotencyMetadata>()
            ?? throw new InvalidOperationException("Endpoint co IdempotencyKeyFilter nhung thieu IdempotencyMetadata.");
        var tenModule = endpoint!.Metadata.GetMetadata<ModuleMetadata>()?.Ten
            ?? throw new InvalidOperationException("Endpoint co Idempotency-Key phai nam trong nhom module tao boi MapModuleGroup (thieu ModuleMetadata).");

        var loiHeader = KiemHeader(httpContext, out var khoa);
        if (loiHeader is not null)
        {
            return loiHeader;
        }

        var cancellationToken = httpContext.RequestAborted;
        var chuThe = httpContext.RequestServices.GetRequiredService<IChuTheHienTai>();
        var kho = httpContext.RequestServices.GetRequiredKeyedService<IIdempotencyKeyStore>(tenModule);
        var dauVanTay = await IdempotencyDauVanTay.TinhAsync(httpContext.Request, cancellationToken).ConfigureAwait(false);

        var giuCho = await kho.GiuChoAsync(new KhoaIdempotency(chuThe.ChuTheId, chuThe.LoaiChuThe, khoa!), dauVanTay, cancellationToken).ConfigureAwait(false);
        var banGhi = giuCho.BanGhi;
        if (!giuCho.DaChen)
        {
            var ketQuaCoSan = await XuLyBanGhiCoSanAsync(kho, banGhi, dauVanTay, metadata, cancellationToken).ConfigureAwait(false);
            if (ketQuaCoSan is not null)
            {
                return ketQuaCoSan;
            }
        }

        httpContext.RequestServices.GetRequiredService<IdempotencyScopeState>().BatDau();
        try
        {
            var ketQua = await next(context).ConfigureAwait(false);
            var coBiMat = endpoint.Metadata.GetMetadata<PhanHoiChuaBiMatMetadata>() is not null;
            var phanHoi = IdempotencyPhanHoiDoc.Doc(ketQua, httpContext, coBiMat);
            await kho.HoanTatAsync(banGhi, phanHoi, cancellationToken).ConfigureAwait(false);
            return ketQua;
        }
        catch (Exception loi)
        {
            LogHuyGiuCho(logger, loi.GetType().Name);
            await kho.XoaGiuChoAsync(banGhi, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }

    private static KetQuaLoiHeThongHttp? KiemHeader(HttpContext httpContext, out string? khoa)
    {
        khoa = null;
        var giaTri = httpContext.Request.Headers[HttpHeaderNames.IdempotencyKey];
        if (giaTri.Count == 0 || string.IsNullOrWhiteSpace(giaTri[0]))
        {
            return LoiHeader(MaLoiTruong.KhongCoGiaTri);
        }

        if (giaTri.Count > 1 || !DinhDangUuid.LaHopLe(giaTri[0]))
        {
            return LoiHeader(MaLoiTruong.SaiDinhDang);
        }

        khoa = giaTri[0];
        return null;
    }

    private static KetQuaLoiHeThongHttp LoiHeader(string maLoiTruong) =>
        new(HeThongErrors.IdempotencyKeyKhongHopLe, [new LoiTruong(LoaiViTriLoi.ThamSo, HttpHeaderNames.IdempotencyKey, maLoiTruong)]);

    private async ValueTask<IResult?> XuLyBanGhiCoSanAsync(
        IIdempotencyKeyStore kho,
        BanGhiIdempotency banGhi,
        string dauVanTay,
        IdempotencyMetadata metadata,
        CancellationToken cancellationToken)
    {
        if (banGhi.TrangThai == TrangThaiIdempotency.HoanTat)
        {
            if (!string.Equals(banGhi.DauVanTay, dauVanTay, StringComparison.Ordinal))
            {
                return new KetQuaLoiHeThongHttp(HeThongErrors.IdempotencyKeyViPham);
            }

            return banGhi.CoBiMatTrongPhanHoi
                ? new KetQuaLoiHeThongHttp(HeThongErrors.IdempotencyKeyXungDot, chiTiet: "Phản hồi của thao tác này chứa thông tin bí mật nên không thể phát lại; hãy dùng khóa chống lặp mới.")
                : new KetQuaPhatLaiHttp(banGhi);
        }

        var cauHinh = gioiHan.CurrentValue;
        var thoiGianToiDa = metadata.MucThoiGian == MucThoiGianXuLy.DaiHan ? cauHinh.ThoiGianXuLyDaiHanGiay : cauHinh.ThoiGianXuLyMacDinhGiay;
        var nguongBoDo = TimeSpan.FromSeconds(thoiGianToiDa + cauHinh.ThoiGianBuGiuChoBoDoGiay);
        if (thoiGian.GetUtcNow() - banGhi.ThoiDiemTao <= nguongBoDo
            || !await kho.ThayGiuChoBoDoAsync(banGhi, dauVanTay, cancellationToken).ConfigureAwait(false))
        {
            return new KetQuaLoiHeThongHttp(HeThongErrors.IdempotencyKeyXungDot);
        }

        return null;
    }

    [LoggerMessage(EventId = 1201, Level = LogLevel.Warning, Message = "Endpoint idempotency that bai ({KieuException}); xoa giu cho va nem lai")]
    private static partial void LogHuyGiuCho(ILogger logger, string kieuException);
}
