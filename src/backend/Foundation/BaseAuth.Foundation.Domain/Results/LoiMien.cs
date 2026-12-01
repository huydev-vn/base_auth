using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace BaseAuth.Foundation.Domain.Results;

/// <summary>
/// Loi mien bat bien (KTB-LOI-01): ma loi <c>&lt;Module&gt;.&lt;KhaiNiem&gt;.&lt;MoTaLoi&gt;</c> (DT-KHAC-01), tieu de co dinh theo ma (API-07),
/// loai loi mien va, voi <see cref="LoaiLoi.KhongHopLe"/>, danh sach loi theo truong (API-08). Khong chua ma HTTP (KTB-AT-39).
/// </summary>
public sealed partial class LoiMien : IEquatable<LoiMien>
{
    private static readonly ReadOnlyCollection<LoiTruong> KhongCoLoiTruong = new([]);

    private readonly ReadOnlyCollection<LoiTruong> _danhSachLoiTruong;

    public LoiMien(string maLoi, string tieuDe, LoaiLoi loai, IReadOnlyCollection<LoiTruong>? danhSachLoiTruong = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maLoi);
        ArgumentException.ThrowIfNullOrWhiteSpace(tieuDe);

        if (!MauMaLoi().IsMatch(maLoi))
        {
            throw new ArgumentException("Ma loi phai co dang <Module>.<KhaiNiem>.<MoTaLoi> (DT-KHAC-01).", nameof(maLoi));
        }

        if (!Enum.IsDefined(loai))
        {
            throw new ArgumentOutOfRangeException(nameof(loai), loai, "Loai loi mien khong hop le.");
        }

        var coLoiTruong = danhSachLoiTruong is { Count: > 0 };
        if (coLoiTruong && loai != LoaiLoi.KhongHopLe)
        {
            throw new ArgumentException("Chi loi KhongHopLe moi co danh sach loi theo truong.", nameof(danhSachLoiTruong));
        }

        if (coLoiTruong && danhSachLoiTruong!.Any(l => l is null))
        {
            throw new ArgumentException("Danh sach loi theo truong khong duoc chua phan tu null.", nameof(danhSachLoiTruong));
        }

        MaLoi = maLoi;
        TieuDe = tieuDe;
        Loai = loai;
        _danhSachLoiTruong = coLoiTruong ? new ReadOnlyCollection<LoiTruong>([.. danhSachLoiTruong!]) : KhongCoLoiTruong;
    }

    public string MaLoi { get; }

    public string TieuDe { get; }

    public LoaiLoi Loai { get; }

    public IReadOnlyList<LoiTruong> DanhSachLoiTruong => _danhSachLoiTruong;

    public bool Equals(LoiMien? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return string.Equals(MaLoi, other.MaLoi, StringComparison.Ordinal)
            && string.Equals(TieuDe, other.TieuDe, StringComparison.Ordinal)
            && Loai == other.Loai
            && _danhSachLoiTruong.SequenceEqual(other._danhSachLoiTruong);
    }

    public override bool Equals(object? obj) => Equals(obj as LoiMien);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(MaLoi, StringComparer.Ordinal);
        hash.Add(TieuDe, StringComparer.Ordinal);
        hash.Add(Loai);
        foreach (var loiTruong in _danhSachLoiTruong)
        {
            hash.Add(loiTruong);
        }

        return hash.ToHashCode();
    }

    public override string ToString() => $"{MaLoi} ({Loai})";

    public static bool operator ==(LoiMien? trai, LoiMien? phai) => trai is null ? phai is null : trai.Equals(phai);

    public static bool operator !=(LoiMien? trai, LoiMien? phai) => !(trai == phai);

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauMaLoi();
}
