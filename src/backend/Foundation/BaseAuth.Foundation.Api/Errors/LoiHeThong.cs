namespace BaseAuth.Foundation.Api.Errors;

/// <summary>
/// Loi tang HTTP do <c>Foundation.Api</c> tao (khong phai loi mien): ma loi, tieu de co dinh theo ma (tieng Viet co dau, khong du lieu dong, API-07) va ma trang thai HTTP.
/// Loi mien di qua <c>ToHttpResult</c>; loi o day do idempotency, <c>If-Match</c>, rate limit, kich thuoc, xac thuc, loi khong xu ly.
/// </summary>
/// <param name="MaLoi">Ma loi <c>&lt;Module&gt;.&lt;KhaiNiem&gt;.&lt;MoTaLoi&gt;</c> (DT-KHAC-01).</param>
/// <param name="TieuDe">Tieu de co dinh theo ma.</param>
/// <param name="MaTrangThai">Ma trang thai HTTP.</param>
public sealed record LoiHeThong(string MaLoi, string TieuDe, int MaTrangThai);
