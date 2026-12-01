using System.Globalization;
using System.Text;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>DT-CHUYEN-01, DT-CHUYEN-02: bo dau tieng Viet va doi kieu viet (Pascal, camel, snake, kebab) theo am tiet.</summary>
internal static class ChuyenTen
{
    /// <summary>NFD, xoa U+0300-U+036F, doi <c>d</c> gach ngang, NFC (DT-CHUYEN-01).</summary>
    public static string BoDau(string chuoi)
    {
        var phan = chuoi.Normalize(NormalizationForm.FormD);
        var ketQua = new StringBuilder(phan.Length);
        foreach (var kyTu in phan)
        {
            if (kyTu is >= '̀' and <= 'ͯ')
            {
                continue;
            }

            ketQua.Append(kyTu switch { 'đ' => 'd', 'Đ' => 'D', _ => kyTu });
        }

        return ketQua.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>"Don vi va cap duoi" thanh <c>DonViVaCapDuoi</c>.</summary>
    public static string SangPascal(string khaiNiem) =>
        string.Concat(TachAmTiet(BoDau(khaiNiem)).Select(t => char.ToUpperInvariant(t[0]) + t[1..].ToLowerInvariant()));

    /// <summary>Tach dinh danh Pascal thanh tu, moi chu hoa mo mot tu (viet tat Anh viet nhu mot tu, DT-CHUYEN-05): <c>PhienDangNhapId</c> thanh <c>Phien, Dang, Nhap, Id</c>; <c>Sha256</c> giu nguyen mot tu.</summary>
    public static IReadOnlyList<string> TachPascal(string dinhDanh)
    {
        var tu = new List<string>();
        var hienTai = new StringBuilder();
        foreach (var kyTu in dinhDanh)
        {
            if (kyTu == '_' || kyTu == '-')
            {
                Chot();
                continue;
            }

            if (char.IsUpper(kyTu) && hienTai.Length > 0)
            {
                Chot();
            }

            hienTai.Append(kyTu);
        }

        Chot();
        return tu;

        void Chot()
        {
            if (hienTai.Length > 0)
            {
                tu.Add(hienTai.ToString());
                hienTai.Clear();
            }
        }
    }

    public static string SangSnake(string dinhDanhPascal) =>
        string.Join('_', TachPascal(dinhDanhPascal).Select(t => t.ToLowerInvariant()));

    public static string SangKebab(string dinhDanhPascal) =>
        string.Join('-', TachPascal(dinhDanhPascal).Select(t => t.ToLowerInvariant()));

    public static string SangCamel(string dinhDanhPascal) =>
        string.IsNullOrEmpty(dinhDanhPascal) ? dinhDanhPascal : char.ToLowerInvariant(dinhDanhPascal[0]) + dinhDanhPascal[1..];

    private static IEnumerable<string> TachAmTiet(string chuoi) =>
        chuoi.Split([' ', '-', '_'], StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim());
}
