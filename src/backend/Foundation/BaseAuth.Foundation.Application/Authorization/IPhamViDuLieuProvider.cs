namespace BaseAuth.Foundation.Application.Authorization;

/// <summary>
/// Port tra tap Id don vi chu the duoc thao tac cho mot ma quyen han (pham vi du lieu; KTB-GT-08). Dung mot module cai dat: PhanQuyen
/// (<c>Infrastructure</c>, dung <c>IToChucApi</c> mo rong cay don vi). Chu the lay tu <see cref="IChuTheHienTai"/> cua scope DI hien tai; scope co
/// <see cref="IChuTheHienTai.LaXuLyHeThong"/> nhan <see cref="PhamViDonVi.TaoToanHeThong"/> bat ke chu the (KTB-GT-04).
/// </summary>
public interface IPhamViDuLieuProvider
{
    /// <summary>Pham vi don vi cua chu the hien tai cho <paramref name="maQuyenHan"/>.</summary>
    ValueTask<PhamViDonVi> LayPhamViDonViAsync(string maQuyenHan, CancellationToken cancellationToken);
}
