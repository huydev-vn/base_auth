namespace BaseAuth.Foundation.Api;

/// <summary>Metadata ten module tren nhom route (<c>IModule.Ten</c>, KTB-HOST-01): filter idempotency dung de chon <c>IIdempotencyKeyStore</c> keyed theo ten module.</summary>
/// <param name="Ten">Ten module (dinh danh code, vi du <c>PhanQuyen</c>).</param>
public sealed record ModuleMetadata(string Ten);
