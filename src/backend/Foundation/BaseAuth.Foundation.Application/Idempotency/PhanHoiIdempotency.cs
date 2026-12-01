namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>Phan hoi can luu khi hoan tat (KTB-IDEM-01 (c)); than phai la JSON hop le va khong qua 65 536 byte (API-13 muc 7), do filter bao dam.</summary>
/// <param name="MaTrangThai">Ma trang thai HTTP.</param>
/// <param name="Location">Header <c>Location</c> hoac <see langword="null"/>.</param>
/// <param name="ETag">Header <c>ETag</c> hoac <see langword="null"/>.</param>
/// <param name="ThanPhanHoi">Than JSON; <see langword="null"/> khi khong co than hoac phan hoi chua bi mat.</param>
/// <param name="CoBiMatTrongPhanHoi">Phan hoi chua bi mat nen khong luu than.</param>
public sealed record PhanHoiIdempotency(int MaTrangThai, string? Location, string? ETag, string? ThanPhanHoi, bool CoBiMatTrongPhanHoi);
