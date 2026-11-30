namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>
/// Loai su kien an ninh (NK-04), enum dong dung chung cho port, integration event va NhatKy (CH-49 (A)). Luu <c>text</c> theo ten thanh vien
/// (DT-NET-05, DT-DB-09); them thanh vien phai cap nhat tu dien, ma tran cap do 3 va bang NK-04 truoc khi viet ma.
/// </summary>
public enum LoaiSuKien
{
    DangNhapThanhCong = 1,

    DangNhapThatBai = 2,

    DangXuat = 3,

    TamKhoaTaiKhoan = 4,

    KhoaTaiKhoan = 5,

    MoKhoaTaiKhoan = 6,

    DoiMatKhau = 7,

    DatLaiMatKhau = 8,

    DangKyMfa = 9,

    HuyDangKyMfa = 10,

    DatLaiMfa = 11,

    TaoLaiRecoveryCode = 12,

    ThuHoiPhienDangNhap = 13,

    TaoApiKey = 14,

    ThuHoiApiKey = 15,

    ThayDoiVaiTro = 16,

    ThayDoiPhanCongVaiTro = 17,

    ThayDoiChinhSachMatKhau = 18,

    ThayDoiThamSoHeThong = 19,

    TuChoiTruyCap = 20,

    XemDayDuDuLieuCaNhan = 21,

    XuatNhatKy = 22,

    KiemTraToanVenThatBai = 23,

    TepCoMalware = 24,
}
