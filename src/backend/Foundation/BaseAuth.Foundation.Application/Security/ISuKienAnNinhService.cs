namespace BaseAuth.Foundation.Application.Security;

/// <summary>
/// Port ghi su kien an ninh khong gan giao dich nghiep vu, vi du <c>TuChoiTruyCap</c> (KTB-GT-08, NK-06 muc 2). Dung mot module cai dat: NhatKy
/// (<c>Infrastructure</c>); ghi dong bo trong giao dich rieng cua <c>NhatKyDbContext</c> truoc khi tra response; that bai thi nem exception (dong khi loi).
/// Dung boi handler <c>QuyenHanRequirement</c>, middleware/handler xac thuc.
/// </summary>
public interface ISuKienAnNinhService
{
    /// <summary>Tao mot ban ghi su kien an ninh; that bai nem exception, khong nuot.</summary>
    ValueTask TaoAsync(SuKienAnNinh suKien, CancellationToken cancellationToken);
}
