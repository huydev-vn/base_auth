namespace BaseAuth.BuildingBlocks.Application;

/// <summary>
/// Tach dong tu chuan cua command (NK-08): tu ten kieu <c>&lt;DongTu&gt;&lt;KhaiNiem&gt;Command</c> khop <b>tien to dai nhat</b> voi danh sach dong tu chuan
/// (tu dien 3.10), phan con lai la khai niem (rong khi ten chi gom dong tu, vi du <c>DatLaiMatKhauCommand</c>). Vi du <c>KhoiPhucVaiTroCommand</c> thanh (<c>KhoiPhuc</c>, <c>VaiTro</c>); <c>TaoLaiRecoveryCodeCommand</c> thanh
/// (<c>TaoLai</c>, <c>RecoveryCode</c>), khong phai (<c>Tao</c>, <c>LaiRecoveryCode</c>).
/// </summary>
public static class HanhDongChuan
{
    private const string HauToCommand = "Command";

    private static readonly string[] DanhSachDongTu = [.. new[]
    {
        "Xem", "XemDayDu", "Lay", "LayDanhSach", "Tao", "TaoLai", "CapNhat", "Xoa", "KhoiPhuc", "Xuat", "Nhap", "Khoa", "MoKhoa", "ThuHoi",
        "Gan", "HuyGan", "KichHoat", "HuyKichHoat", "DatLaiMatKhau", "DatLaiMfa", "DoiMatKhau", "DangKy", "HuyDangKy", "Gui", "GuiLai",
        "DanhDauDaDoc", "TaiLen", "TaiXuong", "CachLy", "ChayNgay", "KiemTraToanVen", "DongBo", "RutLai", "DonDep", "KhoiTao", "XacNhan",
        "DoiTen", "ThayDoiKieu", "Luu", "Huy",
    }.OrderByDescending(d => d.Length)];

    /// <summary>Tach <paramref name="tenKieuCommand"/>; <see langword="null"/> neu khong khop dong tu chuan nao hoac khong con khai niem.</summary>
    public static (string HanhDong, string KhaiNiem)? Tach(string tenKieuCommand)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenKieuCommand);

        var ten = tenKieuCommand.EndsWith(HauToCommand, StringComparison.Ordinal) ? tenKieuCommand[..^HauToCommand.Length] : tenKieuCommand;
        foreach (var dongTu in DanhSachDongTu)
        {
            if (ten.StartsWith(dongTu, StringComparison.Ordinal) && (ten.Length == dongTu.Length || char.IsUpper(ten[dongTu.Length])))
            {
                return (dongTu, ten[dongTu.Length..]);
            }
        }

        return null;
    }
}
