using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;

namespace BaseAuth.Foundation.Application.Querying;

/// <summary>
/// Doc tham so <c>sort</c> (API-09): camelCase, phan cach <c>,</c>, <c>-</c> la giam dan (<c>-thoiDiemTao,ten</c>), toi da 3 truong, thuoc danh sach cho phep cua
/// slice, khong lap truong. Truong hop sai tra <c>400</c> <c>HeThong.Request.GiaTriKhongHopLe</c> o tham so <c>sort</c>. Ket qua dung de tra cuu bang tra
/// trong slice; cam ghep ten cot vao SQL.
/// </summary>
public static class ThamSoSapXep
{
    public const int SoTruongToiDa = 3;

    public const string TenThamSo = "sort";

    /// <summary>Phan tich <paramref name="sort"/>; trong hoac khong co thi tra <paramref name="macDinh"/>.</summary>
    /// <param name="sort">Gia tri query <c>sort</c>.</param>
    /// <param name="truongChoPhep">Cac truong camelCase slice cho phep sap xep.</param>
    /// <param name="macDinh">Thu tu mac dinh cua slice khi khong co <c>sort</c>.</param>
    public static Result<IReadOnlyList<TieuChiSapXep>> TaoTuChuoi(
        string? sort,
        IReadOnlyCollection<string> truongChoPhep,
        IReadOnlyList<TieuChiSapXep> macDinh)
    {
        ArgumentNullException.ThrowIfNull(truongChoPhep);
        ArgumentNullException.ThrowIfNull(macDinh);

        if (string.IsNullOrWhiteSpace(sort))
        {
            return Result.ThanhCong(macDinh);
        }

        var tieuChi = new List<TieuChiSapXep>();
        foreach (var phan in sort.Split(',', StringSplitOptions.TrimEntries))
        {
            var giam = phan.StartsWith('-');
            var truong = giam ? phan[1..] : phan;
            if (truong.Length == 0
                || !truongChoPhep.Contains(truong, StringComparer.Ordinal)
                || tieuChi.Exists(t => string.Equals(t.Truong, truong, StringComparison.Ordinal)))
            {
                return Result.ThatBai<IReadOnlyList<TieuChiSapXep>>(TaoLoiKhongHopLe());
            }

            tieuChi.Add(new TieuChiSapXep(truong, giam));
        }

        return tieuChi.Count > SoTruongToiDa
            ? Result.ThatBai<IReadOnlyList<TieuChiSapXep>>(TaoLoiKhongHopLe())
            : Result.ThanhCong<IReadOnlyList<TieuChiSapXep>>(tieuChi);
    }

    private static LoiMien TaoLoiKhongHopLe() =>
        RequestErrors.TaoKhongHopLe([new LoiTruong(LoaiViTriLoi.ThamSo, TenThamSo, MaLoiTruong.GiaTriKhongHopLe)]);
}
