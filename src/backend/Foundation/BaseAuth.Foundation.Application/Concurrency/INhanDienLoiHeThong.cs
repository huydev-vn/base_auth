namespace BaseAuth.Foundation.Application.Concurrency;

/// <summary>
/// Nhan dien exception cua thu vien ha tang thanh <see cref="LoaiLoiHeThong"/> (KTB-LOI-02): <c>Foundation.Api</c> khong tham chieu EF Core (KTB-BFF-01, KTB-AT-27) nen
/// <c>IExceptionHandler</c> hoi cac cai dat dang ky o <c>Foundation.Infrastructure</c>. Tra <see langword="null"/> khi khong nhan dien duoc exception.
/// </summary>
public interface INhanDienLoiHeThong
{
    /// <summary>Nhan dien <paramref name="loi"/> (va exception ben trong) thanh loi he thong, hoac <see langword="null"/>.</summary>
    /// <param name="loi">Exception chua xu ly.</param>
    LoaiLoiHeThong? NhanDien(Exception loi);
}
