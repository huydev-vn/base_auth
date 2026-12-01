using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>
/// Bo dem integration event cho outbox trong scope DI (KTB-OB-01): <see cref="OutboxService"/> chi dua event vao day (khong I/O, khong luu); interceptor
/// <c>SaveChanges</c> cua module phat chuyen thanh dong outbox trong cung <c>SaveChangesAsync</c> voi thay doi nghiep vu. Dang ky scoped.
/// </summary>
public sealed class OutboxBuffer
{
    private readonly List<IntegrationEvent> _danhSach = [];

    /// <summary>So event dang cho.</summary>
    public int SoLuong => _danhSach.Count;

    /// <summary>Them mot event cho outbox.</summary>
    public void Them(IntegrationEvent suKien)
    {
        ArgumentNullException.ThrowIfNull(suKien);
        _danhSach.Add(suKien);
    }

    /// <summary>Lay ban sao danh sach event thoa <paramref name="dieuKien"/>, giu thu tu them; KHONG go khoi bo dem (chi go sau khi luu thanh cong, <see cref="Go"/>).</summary>
    public IReadOnlyList<IntegrationEvent> LayDanhSach(Func<IntegrationEvent, bool> dieuKien)
    {
        ArgumentNullException.ThrowIfNull(dieuKien);

        return _danhSach.Where(dieuKien).ToList();
    }

    /// <summary>Go khoi bo dem cac event da ghi thanh cong vao outbox (so sanh theo tham chieu).</summary>
    public void Go(IEnumerable<IntegrationEvent> danhSach)
    {
        ArgumentNullException.ThrowIfNull(danhSach);

        foreach (var suKien in danhSach)
        {
            _ = _danhSach.Remove(suKien);
        }
    }
}
