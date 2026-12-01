using BaseAuth.Foundation.Api.Concurrency;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Idempotency;
using BaseAuth.Foundation.Api.RateLimiting;
using BaseAuth.Foundation.Api.Serialization;
using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Application.Concurrency;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using BaseAuth.Foundation.Domain.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Endpoint thu duoi <c>/api/v1/kiem-thu/</c> cho test pipeline HTTP (KTB-HOST-02, KTB-LOI-03, API-13, API-15): moi endpoint mang mot tinh huong. Chi dung trong project test (khong phan phoi).
/// Cac endpoint ghi DB dung <see cref="TestDbContext"/> that tren PostgreSQL.
/// </summary>
public static class EndpointThu
{
    public const string QuyenThu = "Thu.CoQuyen";

    /// <summary>Permission code thu (DT-QH-01) dung policy cua <c>QuyenHanPolicyProvider</c>.</summary>
    public const string MaQuyenHanThu = "KiemThu.VaiTro.Xem";

    public const string TenLayVaiTro = "LayVaiTroThu";

    public sealed record TaoVaiTroRequest(string Ma, string Ten);

    public sealed record CapNhatVaiTroRequest(string Ten);

    public sealed record VaiTroResponse(Guid Id);

    public sealed record VaiTroDto(Guid Id, string Ma, string Ten);

    public sealed record EchoRequest(string Ten, DateTimeOffset ThoiDiem, ModelThu.LoaiThu Loai);

    public sealed record BiMatResponse(string RecoveryCode);

    public sealed record DangNhapRequest(string TenDangNhap, string MatKhau);

    public sealed record KhoangThoiDiemResponse(DateTimeOffset? TuThoiDiem, DateTimeOffset? DenThoiDiem);

    public sealed record LonResponse(string NoiDung);

    public sealed record ThongTinIpResponse(string? Ip, string CorrelationId);

    /// <summary>DTO thu cho che du lieu ca nhan trong response (CSDL-16, BM-TQ-04): moi loai danh dau mot thuoc tinh.</summary>
    public sealed record HoSoDto(
        Guid Id,
        [property: DuLieuCaNhan(QuyTacChe.Email)] string Email,
        [property: DuLieuCaNhan(QuyTacChe.NgaySinh, nhayCam: true)] DateOnly? NgaySinh,
        [property: DuLieuCaNhan(QuyTacChe.SoDienThoai)] string? SoDienThoai,
        [property: DuLieuCaNhan(QuyTacChe.DiaChiIp)] string DiaChiIpCuoi,
        [property: BiMat] string KeyDaBaoVe,
        string Ten);

    /// <summary>Map moi endpoint thu vao nhom route cua module thu.</summary>
    /// <param name="nhom">Nhom route cua module thu.</param>
    /// <param name="coCsdl"><c>true</c> khi may chu da dang ky <see cref="TestDbContext"/>: chi khi do moi map endpoint ghi DB.</param>
    public static RouteGroupBuilder MapEndpointThu(this RouteGroupBuilder nhom, bool coCsdl = true)
    {
        ArgumentNullException.ThrowIfNull(nhom);

        MapHeThong(nhom);
        MapKetQuaMien(nhom);
        MapIdempotency(nhom);
        if (coCsdl)
        {
            MapVaiTro(nhom);
        }

        return nhom;
    }

    private static void MapHeThong(RouteGroupBuilder nhom)
    {
        _ = nhom.MapGet("nem-loi", NemLoi).WithName("NemLoiThu");
        _ = nhom.MapGet("ip", (INguCanhYeuCau nguCanh) => new ThongTinIpResponse(nguCanh.DiaChiIp, nguCanh.CorrelationId)).WithName("LayIpThu");
        _ = nhom.MapGet("ip-an-danh", (INguCanhYeuCau nguCanh) => new ThongTinIpResponse(nguCanh.DiaChiIp, nguCanh.CorrelationId)).WithName("LayIpAnDanhThu").AllowAnonymous();
        _ = nhom.MapGet("co-quyen", () => TypedResults.Ok("co-quyen")).WithName("CoQuyenThu").RequireAuthorization(QuyenThu);
        _ = nhom.MapGet("quyen-han", () => TypedResults.Ok("quyen-han")).WithName("QuyenHanThu").RequireAuthorization(MaQuyenHanThu);
        _ = nhom.MapGet("cham", ChamAsync).WithName("ChamThu");
        _ = nhom.MapGet("ho-so", () => TypedResults.Ok(new HoSoDto(
            Guid.Parse("0193abcd-0000-7000-8000-0000000000b1"),
            "nguyen.van.canh.gac@example.com",
            new DateOnly(1990, 5, 17),
            null,
            "203.113.45.67",
            "khoa-bi-mat-canh-gac",
            "ten thuong"))).WithName("LayHoSoThu");
        _ = nhom.MapPost("ho-so", (HoSoDto yeuCau) => TypedResults.Ok(new LonResponse(string.Join('|', yeuCau.Email, yeuCau.NgaySinh?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), yeuCau.KeyDaBaoVe)))).WithName("GuiHoSoThu");
        _ = nhom.MapGet("thoi-diem", (ThamSoThoiDiem? tuThoiDiem, ThamSoThoiDiem? denThoiDiem) => TypedResults.Ok(new KhoangThoiDiemResponse(tuThoiDiem?.ThoiDiem, denThoiDiem?.ThoiDiem))).WithName("KhoangThoiDiemThu");
        _ = nhom.MapPost("echo", (EchoRequest yeuCau) => Result.ThanhCong(yeuCau).ToHttpResult()).WithName("EchoThu");
        _ = nhom.MapPost("dang-nhap", (DangNhapRequest yeuCau) => Result.ThanhCong(yeuCau.TenDangNhap).ToHttpResult())
            .WithName("DangNhapThu").AllowAnonymous().RequireRateLimiting(ChinhSachRateLimit.DangNhap);
    }

    private static void MapKetQuaMien(RouteGroupBuilder nhom)
    {
        _ = nhom.MapGet("ket-qua-loi/{loai}", (string loai) => TaoKetQuaLoi(Enum.Parse<LoaiLoi>(loai)).ToHttpResult()).WithName("KetQuaLoiThu");
        _ = nhom.MapPost("khong-luu", () => Result.ThatBai(new LoiMien("KiemThu.VaiTro.ViPham", "Vi phạm quy tắc thử", LoaiLoi.ViPhamQuyTac)).ToHttpResult())
            .WithName("KhongLuuThu").WithIdempotencyKey();
    }

    private static void MapIdempotency(RouteGroupBuilder nhom)
    {
        _ = nhom.MapPost("bi-mat", () => Result.ThanhCong(new BiMatResponse("recovery-code-bi-mat")).ToHttpResult())
            .WithName("BiMatThu").WithIdempotencyKey().WithSecretResponse();
        _ = nhom.MapPost("lon", () => Result.ThanhCong(new LonResponse(new string('x', IdempotencyPhanHoiDoc.ThanToiDaByte))).ToHttpResult())
            .WithName("LonThu").WithIdempotencyKey();
        _ = nhom.MapPost("cham-co-key", ChamAsync).WithName("ChamCoKeyThu").WithIdempotencyKey();
    }

    private static void MapVaiTro(RouteGroupBuilder nhom)
    {
        _ = nhom.MapPost("loi-sau-luu", LoiSauLuuAsync).WithName("LoiSauLuuThu").WithIdempotencyKey();
        _ = nhom.MapPost("vai-tro", TaoVaiTroAsync).WithName("TaoVaiTroThu").WithIdempotencyKey();
        _ = nhom.MapGet("vai-tro/{id:guid}", LayVaiTroAsync).WithName(TenLayVaiTro);
        _ = nhom.MapPut("vai-tro/{id:guid}", CapNhatVaiTroAsync).WithName("CapNhatVaiTroThu").WithIfMatch();
        _ = nhom.MapPost("vai-tro/{id:guid}/khoa", KhoaVaiTroAsync).WithName("KhoaVaiTroThu").WithIfMatch(batBuoc: false);
    }

    private static IResult NemLoi() =>
        throw new InvalidOperationException("SELECT * FROM kiem_thu.vai_tro_thu Npgsql ix_vai_tro_thu_ma BaseAuth.Secret stack-trace");

    private static async Task<IResult> ChamAsync(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
        return TypedResults.Ok();
    }

    private static Result TaoKetQuaLoi(LoaiLoi loai) => loai switch
    {
        LoaiLoi.KhongHopLe => Result.ThatBai(RequestErrors.TaoKhongHopLe([new LoiTruong(LoaiViTriLoi.ThanRequest, "#/ten", MaLoiTruong.KhongCoGiaTri), new LoiTruong(LoaiViTriLoi.ThamSo, "pageSize", MaLoiTruong.ViPhamGiaTriToiDa, new Dictionary<string, long>(StringComparer.Ordinal) { ["giaTriToiDa"] = 100 })])),
        LoaiLoi.NgoaiPhamViDuLieu => Result.ThatBai(new LoiMien(MaLoi.PhamViDuLieuTuChoiTruyCap, "Đối tượng ngoài phạm vi dữ liệu", loai)),
        _ => Result.ThatBai(new LoiMien("KiemThu.VaiTro.Loi" + loai, "Lỗi thử " + loai, loai)),
    };

    private static async Task<IResult> TaoVaiTroAsync(TaoVaiTroRequest yeuCau, TestDbContext db, TimeProvider thoiGian, CancellationToken cancellationToken)
    {
        var vaiTro = ModelThu.VaiTroThu.Tao(thoiGian.GetUtcNow(), yeuCau.Ma, yeuCau.Ten, ModelThu.LoaiThu.Mot, "thu@example.com", "hash");
        _ = db.DanhSachVaiTro.Add(vaiTro);
        _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.ThanhCong(new DuLieuCoPhienBan<VaiTroResponse>(new VaiTroResponse(vaiTro.Id.GiaTri), vaiTro.ConcurrencyToken))
            .ToHttpResult(TenLayVaiTro, ketQua => new { id = ketQua.DuLieu.Id });
    }

    private static async Task<IResult> LoiSauLuuAsync(HttpContext httpContext, TaoVaiTroRequest yeuCau, TestDbContext db, TimeProvider thoiGian, CancellationToken cancellationToken)
    {
        var vaiTro = ModelThu.VaiTroThu.Tao(thoiGian.GetUtcNow(), yeuCau.Ma, yeuCau.Ten, ModelThu.LoaiThu.Mot, "thu@example.com", "hash");
        _ = db.DanhSachVaiTro.Add(vaiTro);
        _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (httpContext.Request.Headers.ContainsKey("X-Thu-Nem-Loi"))
        {
            throw new InvalidOperationException("Handler loi sau khi da luu");
        }

        return Result.ThanhCong(new VaiTroResponse(vaiTro.Id.GiaTri)).ToHttpResult();
    }

    private static async Task<IResult> LayVaiTroAsync(Guid id, TestDbContext db, CancellationToken cancellationToken)
    {
        var vaiTro = await db.DanhSachVaiTro.AsNoTracking().FirstOrDefaultAsync(v => v.Id == new ModelThu.VaiTroThuId(id), cancellationToken).ConfigureAwait(false);
        return vaiTro is null
            ? Result.ThatBai<DuLieuCoPhienBan<VaiTroDto>>(new LoiMien("KiemThu.VaiTro.KhongTimThay", "Không tìm thấy vai trò thử", LoaiLoi.KhongTimThay)).ToHttpResult()
            : Result.ThanhCong(new DuLieuCoPhienBan<VaiTroDto>(new VaiTroDto(id, vaiTro.Ma, vaiTro.Ten), vaiTro.ConcurrencyToken)).ToHttpResult();
    }

    private static async Task<IResult> CapNhatVaiTroAsync(Guid id, CapNhatVaiTroRequest yeuCau, HttpContext httpContext, TestDbContext db, CancellationToken cancellationToken)
    {
        var vaiTro = await db.DanhSachVaiTro.FirstOrDefaultAsync(v => v.Id == new ModelThu.VaiTroThuId(id), cancellationToken).ConfigureAwait(false);
        if (vaiTro is null)
        {
            return Result.ThatBai<DuLieuCoPhienBan<VaiTroDto>>(new LoiMien("KiemThu.VaiTro.KhongTimThay", "Không tìm thấy vai trò thử", LoaiLoi.KhongTimThay)).ToHttpResult();
        }

        // API-15: token If-Match tro thanh gia tri goc cua xmin nen so khop xay ra trong WHERE cua cau UPDATE.
        db.Entry(vaiTro).Property(v => v.ConcurrencyToken).OriginalValue = httpContext.LayGiaTriIfMatch()!.Value;
        vaiTro.DoiTen(yeuCau.Ten);
        _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.ThanhCong(new DuLieuCoPhienBan<VaiTroDto>(new VaiTroDto(id, vaiTro.Ma, vaiTro.Ten), vaiTro.ConcurrencyToken)).ToHttpResult();
    }

    private static async Task<IResult> KhoaVaiTroAsync(Guid id, HttpContext httpContext, TestDbContext db, CancellationToken cancellationToken)
    {
        var vaiTro = await db.DanhSachVaiTro.FirstOrDefaultAsync(v => v.Id == new ModelThu.VaiTroThuId(id), cancellationToken).ConfigureAwait(false);
        if (vaiTro is null)
        {
            return Result.ThatBai(new LoiMien("KiemThu.VaiTro.KhongTimThay", "Không tìm thấy vai trò thử", LoaiLoi.KhongTimThay)).ToHttpResult();
        }

        if (httpContext.LayGiaTriIfMatch() is { } token)
        {
            db.Entry(vaiTro).Property(v => v.ConcurrencyToken).OriginalValue = token;
        }

        vaiTro.DoiTen(vaiTro.Ten + "-khoa");
        _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.ThanhCong().ToHttpResult();
    }
}
