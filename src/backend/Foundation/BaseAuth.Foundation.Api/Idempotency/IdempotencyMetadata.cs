using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>Endpoint bat buoc <c>Idempotency-Key</c> (API-13): kich hoat dem than (<c>IdempotencyKeyBufferingMiddleware</c>) va <c>IdempotencyKeyFilter</c>.</summary>
/// <param name="MucThoiGian">Thoi gian xu ly toi da cua endpoint (API-18), dung xac dinh giu cho bo do.</param>
public sealed record IdempotencyMetadata(MucThoiGianXuLy MucThoiGian);
