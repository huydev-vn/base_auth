using System.Globalization;
using System.Text;
using BaseAuth.Foundation.Domain.Results;
using FluentValidation.Results;

namespace BaseAuth.Foundation.Application.Pipeline;

/// <summary>
/// Chuyen danh sach <see cref="ValidationFailure"/> sang <see cref="LoiMien"/> <c>HeThong.Request.KhongHopLe</c> theo API-08: moi vi pham mot phan tu, ma loi
/// truong lay nguyen tu <c>ErrorCode</c>, khong tra thong diep cua FluentValidation. Vi tri: <c>pointer</c> JSON Pointer cho than request (mac dinh), hoac
/// <c>parameter</c> khi validator gan <see cref="LoaiViTriLoi.ThamSo"/> qua <c>WithState</c> (khi do lay ten cuoi cua duong dan thuoc tinh, camelCase).
/// </summary>
internal static class ChuyenDoiLoiValidation
{
    internal const string KhoaGiaTriSoSanh = "ComparisonValue";

    private const string KhoaDoDaiToiDa = "MaxLength";

    private const string KhoaDoDaiToiThieu = "MinLength";

    internal static LoiMien TaoLoi(IEnumerable<ValidationFailure> danhSachViPham)
    {
        var danhSachLoiTruong = danhSachViPham.Select(TaoLoiTruong).ToList();
        return RequestErrors.TaoKhongHopLe(danhSachLoiTruong);
    }

    private static LoiTruong TaoLoiTruong(ValidationFailure viPham)
    {
        var thamSo = viPham.CustomState is LoaiViTriLoi.ThamSo;
        var maLoi = string.IsNullOrWhiteSpace(viPham.ErrorCode) ? MaLoiTruong.KhongHopLe : viPham.ErrorCode;
        var viTri = thamSo ? TaoTenThamSo(viPham.PropertyName) : TaoPointer(viPham.PropertyName);
        return new LoiTruong(thamSo ? LoaiViTriLoi.ThamSo : LoaiViTriLoi.ThanRequest, viTri, maLoi, TaoGioiHan(viPham, maLoi));
    }

    private static Dictionary<string, long> TaoGioiHan(ValidationFailure viPham, string maLoi)
    {
        var gioiHan = new Dictionary<string, long>(StringComparer.Ordinal);
        var giaTri = viPham.FormattedMessagePlaceholderValues;
        if (giaTri is null)
        {
            return gioiHan;
        }

        var (khoaGioiHan, khoaGiaTri) = maLoi switch
        {
            MaLoiTruong.ViPhamDoDaiToiDa => ("doDaiToiDa", KhoaDoDaiToiDa),
            MaLoiTruong.ViPhamDoDaiToiThieu => ("doDaiToiThieu", KhoaDoDaiToiThieu),
            MaLoiTruong.ViPhamGiaTriToiDa => ("giaTriToiDa", KhoaGiaTriSoSanh),
            MaLoiTruong.ViPhamGiaTriToiThieu => ("giaTriToiThieu", KhoaGiaTriSoSanh),
            _ => (null, null),
        };

        if (khoaGioiHan is not null && giaTri.TryGetValue(khoaGiaTri!, out var nguon) && TryDocSoNguyen(nguon, out var soNguyen))
        {
            gioiHan[khoaGioiHan] = soNguyen;
        }

        return gioiHan;
    }

    private static bool TryDocSoNguyen(object? nguon, out long soNguyen)
    {
        switch (nguon)
        {
            case sbyte or byte or short or ushort or int or uint or long:
                soNguyen = Convert.ToInt64(nguon, CultureInfo.InvariantCulture);
                return true;
            case ulong lonKhongDau when lonKhongDau <= long.MaxValue:
                soNguyen = (long)lonKhongDau;
                return true;
            default:
                soNguyen = 0;
                return false;
        }
    }

    private static string TaoTenThamSo(string tenThuocTinh)
    {
        var duongDan = tenThuocTinh ?? string.Empty;
        var cuoi = duongDan[(duongDan.LastIndexOf('.') + 1)..];
        var chiSo = cuoi.IndexOf('[', StringComparison.Ordinal);
        var ten = chiSo < 0 ? cuoi : cuoi[..chiSo];
        return ten.Length == 0 ? "request" : VietThuongChuDau(ten);
    }

    private static string TaoPointer(string tenThuocTinh)
    {
        if (string.IsNullOrEmpty(tenThuocTinh))
        {
            return "#";
        }

        var pointer = new StringBuilder("#");
        foreach (var doan in tenThuocTinh.Split('.'))
        {
            var chiSo = doan.IndexOf('[', StringComparison.Ordinal);
            var ten = chiSo < 0 ? doan : doan[..chiSo];
            if (ten.Length > 0)
            {
                pointer.Append('/').Append(ThoatPointer(VietThuongChuDau(ten)));
            }

            for (var i = chiSo; i >= 0 && i < doan.Length;)
            {
                var dong = doan.IndexOf(']', i);
                if (dong < 0)
                {
                    break;
                }

                pointer.Append('/').Append(ThoatPointer(doan[(i + 1)..dong]));
                i = doan.IndexOf('[', dong);
            }
        }

        return pointer.ToString();
    }

    private static string VietThuongChuDau(string ten) =>
        char.ToLowerInvariant(ten[0]) + ten[1..];

    private static string ThoatPointer(string doan) =>
        doan.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal);
}
