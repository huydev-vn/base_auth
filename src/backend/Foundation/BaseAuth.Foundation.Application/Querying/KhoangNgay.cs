namespace BaseAuth.Foundation.Application.Querying;

/// <summary>Khoang loc theo <c>date</c> (API-09): <c>tuNgay</c> va <c>denNgay</c> deu gom; moi dau co the de trong.</summary>
/// <param name="TuNgay">Can duoi (gom).</param>
/// <param name="DenNgay">Can tren (gom).</param>
public sealed record KhoangNgay(DateOnly? TuNgay, DateOnly? DenNgay)
{
    /// <summary><paramref name="ngay"/> nam trong khoang <c>[TuNgay, DenNgay]</c> hay khong.</summary>
    public bool ChuaNgay(DateOnly ngay) =>
        (TuNgay is null || ngay >= TuNgay) && (DenNgay is null || ngay <= DenNgay);
}
