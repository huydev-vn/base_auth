using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>Khoa duy nhat cua <c>Idempotency-Key</c> theo chu the (API-13): (<see cref="ChuTheId"/>, <see cref="LoaiChuThe"/>, <see cref="Key"/>).</summary>
/// <param name="ChuTheId">Id chu the goi.</param>
/// <param name="LoaiChuThe">Loai chu the.</param>
/// <param name="Key">Gia tri header <c>Idempotency-Key</c> (UUID dang chuan hoa).</param>
public sealed record KhoaIdempotency(Guid ChuTheId, LoaiChuThe LoaiChuThe, string Key);
