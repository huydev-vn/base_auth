namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>Ban ghi <c>Idempotency-Key</c> da luu (KTB-IDEM-01, CSDL-20). Khi dang xu ly cac cot phan hoi la rong.</summary>
/// <param name="Id">Id ban ghi (UUID v7).</param>
/// <param name="Khoa">Khoa duy nhat.</param>
/// <param name="DauVanTay">Dau van tay SHA-256 cua request (API-13 muc 3), hex thuong 64 ky tu.</param>
/// <param name="TrangThai">Trang thai.</param>
/// <param name="MaTrangThai">Ma trang thai HTTP phan hoi da luu khi hoan tat.</param>
/// <param name="Location">Header <c>Location</c> da luu.</param>
/// <param name="ETag">Header <c>ETag</c> da luu.</param>
/// <param name="ThanPhanHoi">Than phan hoi JSON da luu; rong khi phan hoi chua bi mat (API-13 muc 6).</param>
/// <param name="CoBiMatTrongPhanHoi">Phan hoi chua bi mat nen khong luu than; phat lai tra <c>409</c>.</param>
/// <param name="ThoiDiemTao">Thoi diem chen/chiem giu cho; dung xac dinh giu cho bo do (KTB-IDEM-01 buoc 7).</param>
public sealed record BanGhiIdempotency(
    Guid Id,
    KhoaIdempotency Khoa,
    string DauVanTay,
    TrangThaiIdempotency TrangThai,
    int? MaTrangThai,
    string? Location,
    string? ETag,
    string? ThanPhanHoi,
    bool CoBiMatTrongPhanHoi,
    DateTimeOffset ThoiDiemTao);
