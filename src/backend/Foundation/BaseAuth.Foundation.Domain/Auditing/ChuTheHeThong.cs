namespace BaseAuth.Foundation.Domain.Auditing;

/// <summary>
/// Hang UUID co dinh cua chu the <c>LoaiChuThe.HeThong</c> (CSDL-06): ghi vao cot <c>*_boi_id</c> khi hanh dong do he thong thuc hien (tac vu nen, seed, xu ly
/// outbox). Khac toan so 0 (DB tu choi UUID toan so 0), dang UUID phien ban 7 de de nhan biet.
/// </summary>
public static class ChuTheHeThong
{
    public static readonly Guid Id = new("00000000-0000-7000-8000-000000000001");
}
