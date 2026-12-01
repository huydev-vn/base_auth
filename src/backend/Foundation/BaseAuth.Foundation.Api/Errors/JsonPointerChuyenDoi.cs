using System.Text;

namespace BaseAuth.Foundation.Api.Errors;

/// <summary>Doi <c>JsonException.Path</c> (vi du <c>$.danhSach[2].ten</c>) sang JSON Pointer RFC 6901 co tien to <c>#</c> (API-08), vi du <c>#/danhSach/2/ten</c>. Khong dung <c>JsonException.Message</c>.</summary>
public static class JsonPointerChuyenDoi
{
    public static string TuDuongDanJson(string? duongDanJson)
    {
        if (string.IsNullOrEmpty(duongDanJson) || string.Equals(duongDanJson, "$", StringComparison.Ordinal))
        {
            return "#";
        }

        var ketQua = new StringBuilder("#");
        var doan = new StringBuilder();
        var trongNgoacVuong = false;
        var trongNgoacKep = false;
        foreach (var kyTu in duongDanJson.AsSpan(duongDanJson.StartsWith('$') ? 1 : 0))
        {
            if (trongNgoacKep)
            {
                if (kyTu == '\'')
                {
                    trongNgoacKep = false;
                }
                else
                {
                    _ = doan.Append(kyTu);
                }
            }
            else if (kyTu == '.')
            {
                DayDoan(ketQua, doan);
            }
            else if (kyTu == '[')
            {
                DayDoan(ketQua, doan);
                trongNgoacVuong = true;
            }
            else if (kyTu == ']')
            {
                DayDoan(ketQua, doan);
                trongNgoacVuong = false;
            }
            else if (kyTu == '\'' && trongNgoacVuong)
            {
                trongNgoacKep = true;
            }
            else
            {
                _ = doan.Append(kyTu);
            }
        }

        DayDoan(ketQua, doan);
        return ketQua.ToString();
    }

    private static void DayDoan(StringBuilder ketQua, StringBuilder doan)
    {
        if (doan.Length == 0)
        {
            return;
        }

        var thoat = doan.ToString().Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);
        _ = ketQua.Append('/').Append(thoat);
        _ = doan.Clear();
    }
}
