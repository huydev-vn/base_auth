namespace BaseAuth.Foundation.Application.Concurrency;

/// <summary>
/// Loai loi he thong ma <c>Foundation.Infrastructure</c> nhan dien tu exception cua thu vien (KTB-LOI-02) de <c>Foundation.Api</c> chon ma HTTP o dung mot cho (KTB-LOI-03).
/// Khong thuoc <c>LoaiLoi</c> mien vi khong do module tao.
/// </summary>
public enum LoaiLoiHeThong
{
    /// <summary><c>DbUpdateConcurrencyException</c>: token dong thoi (<c>xmin</c>) khong khop trong cau <c>UPDATE</c> (API-15).</summary>
    ConcurrencyTokenXungDot = 1,
}
