namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>Ket qua giu cho (KTB-IDEM-01 (a)): da chen giu cho moi, hoac tra ban ghi dang co cung khoa.</summary>
/// <param name="DaChen">Dung khi vua chen giu cho moi.</param>
/// <param name="BanGhi">Ban ghi vua chen hoac ban ghi dang co.</param>
public sealed record KetQuaGiuChoIdempotency(bool DaChen, BanGhiIdempotency BanGhi);
