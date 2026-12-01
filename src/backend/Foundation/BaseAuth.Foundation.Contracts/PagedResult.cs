namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>Ket qua phan trang chuan (API-10): <c>danhSach</c> khong bao gio null, <c>page</c>, <c>pageSize</c>, <c>soBanGhi</c>.</summary>
/// <typeparam name="T">Kieu phan tu.</typeparam>
public sealed record PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> danhSach, int page, int pageSize, long soBanGhi)
    {
        ArgumentNullException.ThrowIfNull(danhSach);
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(soBanGhi);

        DanhSach = danhSach;
        Page = page;
        PageSize = pageSize;
        SoBanGhi = soBanGhi;
    }

    public IReadOnlyList<T> DanhSach { get; }

    public int Page { get; }

    public int PageSize { get; }

    public long SoBanGhi { get; }
}
