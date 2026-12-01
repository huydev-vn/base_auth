namespace BaseAuth.Foundation.Domain.Results;

/// <summary>
/// Loai loi mien (KTB-LOI-01). Khong mang ma HTTP (KTB-AT-39); anh xa sang HTTP chi o <c>ToHttpResult</c> (KTB-LOI-03).
/// Ba loai dau do module tao; hai loai sau chi do Foundation tao.
/// </summary>
public enum LoaiLoi
{
    /// <summary>Khong ton tai, da xoa mem hoac ngoai pham vi du lieu khi chi dinh tren route.</summary>
    KhongTimThay = 1,

    /// <summary>Xung dot trang thai: trung gia tri duy nhat, hanh dong khong ap dung duoc o trang thai hien tai.</summary>
    XungDot = 2,

    /// <summary>Dung hinh thuc nhung trai quy tac nghiep vu dua tren du lieu da luu.</summary>
    ViPhamQuyTac = 3,

    /// <summary>Than hoac query tham chieu don vi, doi tuong ngoai pham vi du lieu.</summary>
    NgoaiPhamViDuLieu = 4,

    /// <summary>Request khong hop le (validator that bai), kem loi theo truong.</summary>
    KhongHopLe = 5,
}
