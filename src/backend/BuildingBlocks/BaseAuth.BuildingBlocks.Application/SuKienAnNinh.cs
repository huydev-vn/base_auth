using System.Collections.ObjectModel;

namespace BaseAuth.BuildingBlocks.Application;

/// <summary>
/// Su kien an ninh ghi qua <see cref="ISuKienAnNinhService"/> khi khong co thay doi du lieu nao duoc luu (NK-06 muc 2). Chu the, <c>CorrelationId</c>,
/// dia chi IP do ben cai dat lay tu <see cref="IChuTheHienTai"/> va ngu canh request. Chi tiet khong duoc chua mat khau, token, bi mat (NK-13).
/// </summary>
public sealed record SuKienAnNinh
{
    private static readonly ReadOnlyDictionary<string, string> KhongChiTiet = new(new Dictionary<string, string>(0, StringComparer.Ordinal));

    public SuKienAnNinh(
        string loaiSuKien,
        string? loaiDoiTuong = null,
        Guid? doiTuongId = null,
        IReadOnlyDictionary<string, string>? chiTiet = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(loaiSuKien);
        if (loaiDoiTuong is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(loaiDoiTuong);
        }

        LoaiSuKien = loaiSuKien;
        LoaiDoiTuong = loaiDoiTuong;
        DoiTuongId = doiTuongId;
        ChiTiet = chiTiet is null || chiTiet.Count == 0
            ? KhongChiTiet
            : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(chiTiet, StringComparer.Ordinal));
    }

    /// <summary>Ten thanh vien cua enum <c>LoaiSuKien</c> cua NhatKy (NK-04), vi du <c>TuChoiTruyCap</c>; NhatKy tu choi gia tri ngoai enum.</summary>
    public string LoaiSuKien { get; }

    public string? LoaiDoiTuong { get; }

    public Guid? DoiTuongId { get; }

    /// <summary>Chi tiet theo khoa camelCase cua dong NK-04.</summary>
    public IReadOnlyDictionary<string, string> ChiTiet { get; }

    public bool Equals(SuKienAnNinh? other) =>
        other is not null
        && string.Equals(LoaiSuKien, other.LoaiSuKien, StringComparison.Ordinal)
        && string.Equals(LoaiDoiTuong, other.LoaiDoiTuong, StringComparison.Ordinal)
        && DoiTuongId == other.DoiTuongId
        && ChiTiet.Count == other.ChiTiet.Count
        && ChiTiet.All(c => other.ChiTiet.TryGetValue(c.Key, out var giaTri) && string.Equals(giaTri, c.Value, StringComparison.Ordinal));

    public override int GetHashCode() => HashCode.Combine(LoaiSuKien, LoaiDoiTuong, DoiTuongId, ChiTiet.Count);
}
