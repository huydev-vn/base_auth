using System.Collections.ObjectModel;

namespace BaseAuth.Foundation.Domain.Results;

/// <summary>Mot loi validation theo truong (API-08): vi tri, ma loi va cac gioi han di kem (<c>doDaiToiDa</c>, <c>giaTriToiThieu</c>...).</summary>
public sealed class LoiTruong : IEquatable<LoiTruong>
{
    private static readonly ReadOnlyDictionary<string, long> KhongGioiHan =
        new(new Dictionary<string, long>(0, StringComparer.Ordinal));

    private readonly ReadOnlyDictionary<string, long> _gioiHan;

    public LoiTruong(
        LoaiViTriLoi loaiViTri,
        string viTri,
        string maLoi,
        IReadOnlyDictionary<string, long>? gioiHan = null)
    {
        if (!Enum.IsDefined(loaiViTri))
        {
            throw new ArgumentOutOfRangeException(nameof(loaiViTri), loaiViTri, "Loai vi tri loi khong hop le.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(viTri);
        ArgumentException.ThrowIfNullOrWhiteSpace(maLoi);

        LoaiViTri = loaiViTri;
        ViTri = viTri;
        MaLoi = maLoi;
        _gioiHan = gioiHan is null || gioiHan.Count == 0
            ? KhongGioiHan
            : new ReadOnlyDictionary<string, long>(new Dictionary<string, long>(gioiHan, StringComparer.Ordinal));
    }

    public LoaiViTriLoi LoaiViTri { get; }

    public string ViTri { get; }

    /// <summary>Ma loi theo truong, vi du <c>ViPhamDoDaiToiDa</c>, <c>SaiDinhDang</c>.</summary>
    public string MaLoi { get; }

    public IReadOnlyDictionary<string, long> GioiHan => _gioiHan;

    public bool Equals(LoiTruong? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return LoaiViTri == other.LoaiViTri
            && string.Equals(ViTri, other.ViTri, StringComparison.Ordinal)
            && string.Equals(MaLoi, other.MaLoi, StringComparison.Ordinal)
            && _gioiHan.Count == other._gioiHan.Count
            && _gioiHan.All(c => other._gioiHan.TryGetValue(c.Key, out var giaTri) && giaTri == c.Value);
    }

    public override bool Equals(object? obj) => Equals(obj as LoiTruong);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(LoaiViTri);
        hash.Add(ViTri, StringComparer.Ordinal);
        hash.Add(MaLoi, StringComparer.Ordinal);
        foreach (var cap in _gioiHan.OrderBy(c => c.Key, StringComparer.Ordinal))
        {
            hash.Add(cap.Key, StringComparer.Ordinal);
            hash.Add(cap.Value);
        }

        return hash.ToHashCode();
    }

    public static bool operator ==(LoiTruong? trai, LoiTruong? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(LoiTruong? trai, LoiTruong? phai) => !(trai == phai);
}
