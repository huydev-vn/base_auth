using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using BaseAuth.Foundation.Domain.Security;

namespace BaseAuth.Foundation.Application.Security;

/// <summary>
/// Che mot phan du lieu ca nhan khi ghi nhat ky kiem toan, log, DTO danh sach (NK-08, NK-13, API-10). Ham thuan khiet, khong I/O. Quy tac:
/// email giu ky tu dau cua phan local va ten mien; so dien thoai giu 3 chu so cuoi; ngay sinh giu nam; ho ten giu chu cai dau moi tu; IP giu hai nhom dau (IPv4) hoac nhom dau (IPv6).
/// Gia tri khong dung dinh dang mong doi duoc che toan bo (dong khi gap du lieu la), khong bao gio tra nguyen ban.
/// </summary>
public static class Masking
{
    private const char KyTuChe = '*';

    /// <summary>Che <paramref name="giaTri"/> theo <paramref name="quyTac"/>; <see langword="null"/> giu nguyen <see langword="null"/>.</summary>
    public static string? Che(string? giaTri, QuyTacChe quyTac)
    {
        if (giaTri is null)
        {
            return null;
        }

        return quyTac switch
        {
            QuyTacChe.KhongChe => giaTri,
            QuyTacChe.Email => CheEmail(giaTri),
            QuyTacChe.SoDienThoai => CheSoDienThoai(giaTri),
            QuyTacChe.NgaySinh => CheNgaySinh(giaTri),
            QuyTacChe.HoTen => CheHoTen(giaTri),
            QuyTacChe.DiaChiIp => CheDiaChiIp(giaTri),
            _ => throw new ArgumentOutOfRangeException(nameof(quyTac), quyTac, "Quy tac che khong hop le."),
        };
    }

    private static string CheEmail(string email)
    {
        var viTriAt = email.LastIndexOf('@');
        if (viTriAt < 1 || viTriAt == email.Length - 1)
        {
            return CheToanBo(email);
        }

        return string.Create(CultureInfo.InvariantCulture, $"{email[0]}{KyTuChe}{KyTuChe}{KyTuChe}{email.AsSpan(viTriAt)}");
    }

    private static string CheSoDienThoai(string soDienThoai)
    {
        var soChuSo = soDienThoai.Count(char.IsAsciiDigit);
        if (soChuSo < 4)
        {
            return CheToanBo(soDienThoai);
        }

        var ketQua = new StringBuilder(soDienThoai.Length);
        var chuSoDaDuyet = 0;
        foreach (var kyTu in soDienThoai)
        {
            if (!char.IsAsciiDigit(kyTu))
            {
                ketQua.Append(kyTu);
                continue;
            }

            chuSoDaDuyet++;
            ketQua.Append(chuSoDaDuyet > soChuSo - 3 ? kyTu : KyTuChe);
        }

        return ketQua.ToString();
    }

    private static string CheNgaySinh(string ngaySinh)
    {
        if (ngaySinh.Length >= 4 && ngaySinh.AsSpan(0, 4).ToString().All(char.IsAsciiDigit))
        {
            return string.Create(CultureInfo.InvariantCulture, $"{ngaySinh.AsSpan(0, 4)}-{KyTuChe}{KyTuChe}-{KyTuChe}{KyTuChe}");
        }

        return CheToanBo(ngaySinh);
    }

    private static string CheHoTen(string hoTen)
    {
        var tu = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tu.Length == 0)
        {
            return CheToanBo(hoTen);
        }

        return string.Join(' ', tu.Select(t => string.Create(CultureInfo.InvariantCulture, $"{t[0]}{KyTuChe}{KyTuChe}")));
    }

    private static string CheDiaChiIp(string diaChiIp)
    {
        if (!IPAddress.TryParse(diaChiIp, out var diaChi))
        {
            return CheToanBo(diaChiIp);
        }

        var chuoi = diaChi.ToString();
        if (diaChi.AddressFamily == AddressFamily.InterNetwork)
        {
            var nhom = chuoi.Split('.');
            return string.Create(CultureInfo.InvariantCulture, $"{nhom[0]}.{nhom[1]}.{KyTuChe}.{KyTuChe}");
        }

        var nhomDau = chuoi.Split(':')[0];
        return string.Create(CultureInfo.InvariantCulture, $"{nhomDau}:{KyTuChe}");
    }

    private static string CheToanBo(string giaTri) => new(KyTuChe, giaTri.Length);
}
