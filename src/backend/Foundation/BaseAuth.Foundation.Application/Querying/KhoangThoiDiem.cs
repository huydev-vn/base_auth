namespace BaseAuth.Foundation.Application.Querying;

/// <summary>Khoang loc theo <c>timestamptz</c> (API-09): <c>tuThoiDiem</c> gom dau, <c>denThoiDiem</c> khong gom cuoi; moi dau co the de trong.</summary>
/// <param name="TuThoiDiem">Can duoi (gom).</param>
/// <param name="DenThoiDiem">Can tren (khong gom).</param>
public sealed record KhoangThoiDiem(DateTimeOffset? TuThoiDiem, DateTimeOffset? DenThoiDiem)
{
    /// <summary><paramref name="thoiDiem"/> nam trong khoang <c>[TuThoiDiem, DenThoiDiem)</c> hay khong.</summary>
    public bool ChuaThoiDiem(DateTimeOffset thoiDiem) =>
        (TuThoiDiem is null || thoiDiem >= TuThoiDiem) && (DenThoiDiem is null || thoiDiem < DenThoiDiem);
}
