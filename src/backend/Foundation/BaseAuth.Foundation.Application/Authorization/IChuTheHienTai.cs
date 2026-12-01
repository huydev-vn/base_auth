using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Application.Authorization;

/// <summary>
/// Chu the dang thuc hien request/tac vu cua scope DI hien tai (DT-TRON-07). Ma nghiep vu khong doc <c>ClaimsPrincipal</c>/<c>HttpContext</c>
/// (KTB-AT-29); chi la abstraction, cai dat o <c>GD2-BB-05</c> doc tu claim.
/// </summary>
public interface IChuTheHienTai
{
    /// <summary>Id chu the; di cap voi <see cref="LoaiChuThe"/>.</summary>
    Guid ChuTheId { get; }

    /// <summary>Loai chu the (nguoi dung, tai khoan dich vu, he thong).</summary>
    LoaiChuThe LoaiChuThe { get; }

    /// <summary>Id nguoi dung khi <see cref="LoaiChuThe"/> la nguoi dung; nguoc lai <see langword="null"/>.</summary>
    Guid? NguoiDungId { get; }

    /// <summary>
    /// Scope xu ly he thong (tac vu nen, dich vu phat outbox, seeder) do Foundation tao va danh dau; ma nghiep vu khong tu dat co nay (KTB-GT-04).
    /// </summary>
    bool LaXuLyHeThong { get; }

    /// <summary>Chu the co ma quyen han <paramref name="maQuyenHan"/> hay khong (vi du <c>PhanQuyen.VaiTro.Tao</c>).</summary>
    /// <param name="maQuyenHan">Ma quyen han day du.</param>
    bool CoQuyenHan(string maQuyenHan);
}
