namespace BaseAuth.BuildingBlocks.Infrastructure;

/// <summary>
/// Tra cuu kieu event theo ten day du luu o outbox va handler da dang ky (khong quet assembly, ADR-BE-07). Event khong co handler nao thi khong co kieu trong so nay:
/// dich vu phat danh dau xong ma khong giai tuan tu hoa.
/// </summary>
public sealed class IntegrationEventRegistry
{
    private readonly Dictionary<string, Type> _kieuTheoTen;

    private readonly Dictionary<Type, List<ConsumerRegistration>> _handlerTheoKieu;

    public IntegrationEventRegistry(IEnumerable<ConsumerRegistration> danhSachDangKy)
    {
        ArgumentNullException.ThrowIfNull(danhSachDangKy);

        var danhSach = danhSachDangKy.ToList();
        _kieuTheoTen = danhSach
            .Select(d => d.KieuEvent)
            .Distinct()
            .ToDictionary(k => k.FullName ?? k.Name, k => k, StringComparer.Ordinal);
        _handlerTheoKieu = danhSach.GroupBy(d => d.KieuEvent).ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>Tim kieu event theo ten day du; <see langword="null"/> khi khong co handler dang ky cho ten do.</summary>
    public Type? TimKieu(string tenKieu) => _kieuTheoTen.GetValueOrDefault(tenKieu);

    /// <summary>Danh sach handler da dang ky cho <paramref name="kieuEvent"/>, theo thu tu dang ky.</summary>
    public IReadOnlyList<ConsumerRegistration> LayDanhSachHandler(Type kieuEvent) =>
        _handlerTheoKieu.TryGetValue(kieuEvent, out var danhSach) ? danhSach : [];
}
