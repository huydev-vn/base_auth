namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>
/// Co "dang trong idempotency" cua scope DI (KTB-IDEM-01): filter endpoint dat <see cref="DangTrongIdempotency"/> truoc khi goi endpoint; khi co nay bat va
/// <c>DbContext</c> chua co giao dich, <c>SaveChangesAsync</c> mo giao dich truoc khi luu va giu den khi kho goi <see cref="IIdempotencyKeyStore.HoanTatAsync"/>.
/// Dang ky scoped; ma nghiep vu khong tu dat co nay.
/// </summary>
public sealed class IdempotencyScopeState
{
    /// <summary>Scope dang xu ly request co metadata idempotency.</summary>
    public bool DangTrongIdempotency { get; private set; }

    /// <summary>Danh dau scope dang trong idempotency.</summary>
    public void BatDau() => DangTrongIdempotency = true;
}
