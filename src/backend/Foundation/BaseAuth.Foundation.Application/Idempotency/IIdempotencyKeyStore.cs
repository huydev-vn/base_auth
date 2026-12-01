namespace BaseAuth.Foundation.Application.Idempotency;

/// <summary>
/// Port kho <c>Idempotency-Key</c> (KTB-IDEM-01, bon thao tac). Cai dat o <c>Foundation.Infrastructure</c>, mot the hien keyed theo <c>IModule.Ten</c> gan
/// <c>&lt;TenModule&gt;DbContext</c>. <see cref="GiuChoAsync"/>, <see cref="ThayGiuChoBoDoAsync"/>, <see cref="XoaGiuChoAsync"/> dung <c>DbContext</c> rieng trong
/// giao dich rieng (commit ngay); <see cref="HoanTatAsync"/> dung <c>DbContext</c> cua scope request, trong giao dich dang mo roi commit.
/// </summary>
public interface IIdempotencyKeyStore
{
    /// <summary>Giu cho: chen ban ghi <c>DangXuLy</c> trong giao dich rieng, commit ngay; tra "da chen" hoac ban ghi dang co cung khoa (khong ghi de).</summary>
    ValueTask<KetQuaGiuChoIdempotency> GiuChoAsync(KhoaIdempotency khoa, string dauVanTay, CancellationToken cancellationToken);

    /// <summary>
    /// Chiem giu cho bo do bang mot <c>UPDATE</c> co dieu kien (con <c>DangXuLy</c> va <c>thoi_diem_tao</c> khong doi): dat dau van tay va thoi diem moi.
    /// Tra <see langword="true"/> neu chiem duoc; <see langword="false"/> neu request khac da chiem hoac hoan tat truoc.
    /// </summary>
    ValueTask<bool> ThayGiuChoBoDoAsync(BanGhiIdempotency giuChoCu, string dauVanTay, CancellationToken cancellationToken);

    /// <summary>
    /// Hoan tat: cap nhat ban ghi thanh <c>HoanTat</c> cung phan hoi tren <c>DbContext</c> cua scope request, trong giao dich dang mo (mo muon boi lan luu cua handler)
    /// roi commit; neu handler khong luu (nhanh <c>4xx</c>) thi tu mo giao dich cho lan cap nhat nay.
    /// </summary>
    ValueTask HoanTatAsync(BanGhiIdempotency giuCho, PhanHoiIdempotency phanHoi, CancellationToken cancellationToken);

    /// <summary>Xoa giu cho dang xu ly trong giao dich rieng (nhanh loi); khong xoa ban ghi da hoan tat.</summary>
    ValueTask XoaGiuChoAsync(BanGhiIdempotency giuCho, CancellationToken cancellationToken);
}
