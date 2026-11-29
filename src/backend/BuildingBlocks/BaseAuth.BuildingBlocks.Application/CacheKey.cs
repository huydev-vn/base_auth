using System.Globalization;
using System.Text;

namespace BaseAuth.BuildingBlocks.Application;

/// <summary>
/// Tao khoa va tag cache theo DT-KHAC-08: khoa <c>&lt;module-kebab&gt;:&lt;khai-niem-kebab&gt;:&lt;gia-tri&gt;</c>, tag <c>&lt;module-kebab&gt;:&lt;khai-niem-kebab&gt;</c>.
/// Khoa chi tao qua lop nay; cam khoa literal. Tien to trien khai (<c>&lt;maduan&gt;:</c>) do <c>InstanceName</c> cua bo nho dem Valkey them.
/// </summary>
public static class CacheKey
{
    private const char DauPhanCach = ':';

    /// <summary>Tao khoa cache cho mot gia tri chuoi.</summary>
    /// <param name="module">Ten module Pascal (vi du <c>PhanQuyen</c>).</param>
    /// <param name="khaiNiem">Ten khai niem Pascal (vi du <c>VaiTro</c>).</param>
    /// <param name="giaTri">Gia tri dinh danh doi tuong; khong rong, khong chua dau hai cham hay ky tu dieu khien.</param>
    public static string Tao(string module, string khaiNiem, string giaTri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(giaTri);
        if (giaTri.Any(k => k == DauPhanCach || char.IsControl(k)))
        {
            throw new ArgumentException("Gia tri khoa cache khong duoc chua dau ':' hoac ky tu dieu khien.", nameof(giaTri));
        }

        return string.Concat(TaoTag(module, khaiNiem), DauPhanCach, giaTri);
    }

    /// <summary>Tao khoa cache cho Id (chu thuong, dinh dang <c>D</c>).</summary>
    public static string Tao(string module, string khaiNiem, Guid giaTri)
    {
        if (giaTri == Guid.Empty)
        {
            throw new ArgumentException("Id khong duoc rong.", nameof(giaTri));
        }

        return Tao(module, khaiNiem, giaTri.ToString("D", CultureInfo.InvariantCulture));
    }

    /// <summary>Tao tag cache de xoa mot nhom khoa cung khai niem (<c>&lt;module-kebab&gt;:&lt;khai-niem-kebab&gt;</c>).</summary>
    public static string TaoTag(string module, string khaiNiem) =>
        string.Concat(ChuyenSangKebab(module, nameof(module)), DauPhanCach, ChuyenSangKebab(khaiNiem, nameof(khaiNiem)));

    private static string ChuyenSangKebab(string ten, string tenThamSo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ten, tenThamSo);
        if (!char.IsAsciiLetterUpper(ten[0]) || !ten.All(char.IsAsciiLetterOrDigit))
        {
            throw new ArgumentException("Ten phai la PascalCase chi gom chu cai/chu so ASCII, bat dau bang chu hoa.", tenThamSo);
        }

        var ketQua = new StringBuilder(ten.Length + 4);
        for (var i = 0; i < ten.Length; i++)
        {
            var kyTu = ten[i];
            if (i > 0 && char.IsAsciiLetterUpper(kyTu))
            {
                var truoc = ten[i - 1];
                var sau = i + 1 < ten.Length ? ten[i + 1] : '\0';
                if (!char.IsAsciiLetterUpper(truoc) || char.IsAsciiLetterLower(sau))
                {
                    ketQua.Append('-');
                }
            }

            ketQua.Append(char.ToLowerInvariant(kyTu));
        }

        return ketQua.ToString();
    }
}
