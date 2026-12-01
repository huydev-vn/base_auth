using BaseAuth.Foundation.Application.Pipeline;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>Bang loi he thong tang HTTP (API-06, API-07): moi tinh huong dung mot ma HTTP va mot <c>code</c>; <c>title</c> khai bao cung ma loi.</summary>
public static class HeThongErrors
{
    public static readonly LoiHeThong RequestKhongHopLe = new(MaLoiTruong.KhongHopLe, RequestErrors.TieuDeKhongHopLe, StatusCodes.Status400BadRequest);

    public static readonly LoiHeThong IdempotencyKeyKhongHopLe = new(MaLoi.IdempotencyKeyKhongHopLe, "Khóa chống lặp không hợp lệ", StatusCodes.Status400BadRequest);

    public static readonly LoiHeThong TokenKhongHopLe = new(MaLoi.TokenKhongHopLe, "Chưa xác thực hoặc mã truy cập không hợp lệ", StatusCodes.Status401Unauthorized);

    public static readonly LoiHeThong QuyenHanTuChoiTruyCap = new(MaLoi.QuyenHanTuChoiTruyCap, "Không đủ quyền thực hiện thao tác", StatusCodes.Status403Forbidden);

    public static readonly LoiHeThong TaiNguyenKhongTimThay = new(MaLoi.TaiNguyenKhongTimThay, "Không tìm thấy tài nguyên", StatusCodes.Status404NotFound);

    public static readonly LoiHeThong IdempotencyKeyXungDot = new(MaLoi.IdempotencyKeyXungDot, "Khóa chống lặp đang được xử lý hoặc không thể phát lại", StatusCodes.Status409Conflict);

    public static readonly LoiHeThong ConcurrencyTokenXungDot = new(MaLoi.ConcurrencyTokenXungDot, "Dữ liệu đã bị thay đổi bởi thao tác khác", StatusCodes.Status412PreconditionFailed);

    public static readonly LoiHeThong RequestViPhamKichThuocToiDa = new(MaLoi.RequestViPhamKichThuocToiDa, "Nội dung yêu cầu vượt quá kích thước tối đa", StatusCodes.Status413PayloadTooLarge);

    public static readonly LoiHeThong ContentTypeKhongHopLe = new(MaLoi.ContentTypeKhongHopLe, "Định dạng nội dung không được chấp nhận", StatusCodes.Status415UnsupportedMediaType);

    public static readonly LoiHeThong IdempotencyKeyViPham = new(MaLoi.IdempotencyKeyViPham, "Khóa chống lặp đã được dùng cho nội dung khác", StatusCodes.Status422UnprocessableEntity);

    public static readonly LoiHeThong ConcurrencyTokenKhongHopLe = new(MaLoi.ConcurrencyTokenKhongHopLe, "Thiếu hoặc sai điều kiện phiên bản dữ liệu", StatusCodes.Status428PreconditionRequired);

    public static readonly LoiHeThong RateLimitViPham = new(MaLoi.RateLimitViPham, "Vượt quá tần suất cho phép", StatusCodes.Status429TooManyRequests);

    public static readonly LoiHeThong LoiKhongXacDinh = new(MaLoi.LoiKhongXacDinh, "Lỗi hệ thống không xác định", StatusCodes.Status500InternalServerError);

    /// <summary>Chon loi he thong cho phan hoi rong cua framework (routing 404/405, challenge, ...) theo ma trang thai; 5xx luon la <see cref="LoiKhongXacDinh"/>.</summary>
    /// <param name="maTrangThai">Ma trang thai 400..599.</param>
    public static LoiHeThong TheoMaTrangThai(int maTrangThai) => maTrangThai switch
    {
        StatusCodes.Status401Unauthorized => TokenKhongHopLe,
        StatusCodes.Status403Forbidden => QuyenHanTuChoiTruyCap,
        StatusCodes.Status404NotFound => TaiNguyenKhongTimThay,
        StatusCodes.Status412PreconditionFailed => ConcurrencyTokenXungDot,
        StatusCodes.Status413PayloadTooLarge => RequestViPhamKichThuocToiDa,
        StatusCodes.Status415UnsupportedMediaType => ContentTypeKhongHopLe,
        StatusCodes.Status428PreconditionRequired => ConcurrencyTokenKhongHopLe,
        StatusCodes.Status429TooManyRequests => RateLimitViPham,
        >= 500 => LoiKhongXacDinh with { MaTrangThai = maTrangThai },
        _ => RequestKhongHopLe with { MaTrangThai = maTrangThai },
    };
}
