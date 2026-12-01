using BaseAuth.Foundation.Domain.Results;

namespace BaseAuth.Foundation.Application.Pipeline;

/// <summary>Loi mien xuyen suot cua request (DT-KHAC-01, API-07): tieu de co dinh theo ma, tieng Viet co dau, khong du lieu dong.</summary>
public static class RequestErrors
{
    public const string TieuDeKhongHopLe = "Yêu cầu không hợp lệ";

    /// <summary>Loi validation <c>HeThong.Request.KhongHopLe</c> kem toan bo loi theo truong (API-08).</summary>
    public static LoiMien TaoKhongHopLe(IReadOnlyCollection<LoiTruong> danhSachLoiTruong)
    {
        ArgumentNullException.ThrowIfNull(danhSachLoiTruong);
        if (danhSachLoiTruong.Count == 0)
        {
            throw new ArgumentException("Loi validation phai co it nhat mot loi theo truong.", nameof(danhSachLoiTruong));
        }

        return new LoiMien(MaLoiTruong.KhongHopLe, TieuDeKhongHopLe, LoaiLoi.KhongHopLe, danhSachLoiTruong);
    }
}
