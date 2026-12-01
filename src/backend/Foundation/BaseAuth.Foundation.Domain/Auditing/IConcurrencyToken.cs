namespace BaseAuth.Foundation.Domain.Auditing;

/// <summary>Token dong thoi lac quan; anh xa vao cot he thong <c>xmin</c> cua PostgreSQL (GD2-BB-03).</summary>
public interface IConcurrencyToken
{
    uint ConcurrencyToken { get; }
}
