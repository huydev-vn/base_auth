namespace BaseAuth.Foundation.Infrastructure.Messaging;

/// <summary>
/// Danh muc kieu integration event theo ten day du luu o outbox va handler da dang ky (khong quet assembly, ADR-BE-07). Mot kieu nam trong danh muc khi co handler
/// (<see cref="ConsumerRegistration"/>) hoac duoc khai bao rieng (<see cref="IntegrationEventRegistration"/>); kieu trong danh muc nhung khong co handler thi dich vu
/// phat danh dau xong, ten kieu ngoai danh muc thi that bai va thu lai.
/// </summary>
public sealed class IntegrationEventRegistry
{
    private readonly Dictionary<string, Type> _kieuTheoTen;

    private readonly Dictionary<Type, List<ConsumerRegistration>> _handlerTheoKieu;

    public IntegrationEventRegistry(IEnumerable<ConsumerRegistration> danhSachDangKy, IEnumerable<IntegrationEventRegistration> danhSachKieu)
    {
        ArgumentNullException.ThrowIfNull(danhSachDangKy);
        ArgumentNullException.ThrowIfNull(danhSachKieu);

        var danhSach = danhSachDangKy.ToList();
        _kieuTheoTen = danhSach
            .Select(d => d.KieuEvent)
            .Concat(danhSachKieu.Select(k => k.KieuEvent))
            .Distinct()
            .ToDictionary(k => k.FullName ?? k.Name, k => k, StringComparer.Ordinal);
        _handlerTheoKieu = danhSach.GroupBy(d => d.KieuEvent).ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>Tim kieu event theo ten day du; <see langword="null"/> khi ten khong co trong danh muc (khong nhan dien duoc).</summary>
    public Type? TimKieu(string tenKieu) => _kieuTheoTen.GetValueOrDefault(tenKieu);

    /// <summary>Danh sach handler da dang ky cho <paramref name="kieuEvent"/>, theo thu tu dang ky; rong khi kieu co trong danh muc nhung chua co handler.</summary>
    public IReadOnlyList<ConsumerRegistration> LayDanhSachHandler(Type kieuEvent) =>
        _handlerTheoKieu.TryGetValue(kieuEvent, out var danhSach) ? danhSach : [];
}
