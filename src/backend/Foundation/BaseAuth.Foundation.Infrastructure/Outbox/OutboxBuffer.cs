using BaseAuth.BuildingBlocks.Contracts;

namespace BaseAuth.BuildingBlocks.Infrastructure;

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

    /// <summary>Lay va go khoi bo dem cac event thoa <paramref name="dieuKien"/>, giu thu tu them.</summary>
    public IReadOnlyList<IntegrationEvent> LayVaXoa(Func<IntegrationEvent, bool> dieuKien)
    {
        ArgumentNullException.ThrowIfNull(dieuKien);

        var lay = _danhSach.Where(dieuKien).ToList();
        foreach (var suKien in lay)
        {
            _danhSach.Remove(suKien);
        }

        return lay;
    }
}
