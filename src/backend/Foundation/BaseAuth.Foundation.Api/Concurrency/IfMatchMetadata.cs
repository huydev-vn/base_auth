namespace BaseAuth.Foundation.Api.Concurrency;

/// <summary>Endpoint kiem tra <c>If-Match</c> (API-15): <see cref="BatBuoc"/> cho <c>CapNhat</c>, <c>Xoa</c> dang 3; tuy chon cho hanh dong dang 4.</summary>
/// <param name="BatBuoc">Thieu header thi <c>428</c>.</param>
public sealed record IfMatchMetadata(bool BatBuoc);
