namespace BaseAuth.Foundation.Application.Security;

/// <summary>
/// Port chu ky so (QD-029, CH-40; <c>CD3-UD-17</c>, <c>CD3-PM-22</c>): tao va kiem tra <c>Signature</c> tren du lieu/tep (vi du tep xuat nhat ky, <c>GD3-NHATKY-02</c>).
/// Base <b>khong</b> co cai dat mac dinh: du an cai dat theo chung thu so do co quan co tham quyen cap va dang ky trong host. Host khong dang ky thi moi lan lay port
/// tu DI that bai (<see cref="InvalidOperationException"/>), khong co duong ky gia. Dinh dang <c>Signature</c> (vi du CMS/PKCS#7 tach roi) do cai dat quyet dinh.
/// </summary>
public interface ISignatureService
{
    /// <summary>Tao <c>Signature</c> cho toan bo <paramref name="noiDung"/> (doc tu vi tri hien tai toi het luong).</summary>
    ValueTask<byte[]> TaoSignatureAsync(Stream noiDung, CancellationToken cancellationToken);

    /// <summary><c>Signature</c> <paramref name="signature"/> hop le voi <paramref name="noiDung"/> hay khong; sai mot byte noi dung hoac chu ky thi <see langword="false"/>.</summary>
    ValueTask<bool> LaSignatureHopLeAsync(Stream noiDung, ReadOnlyMemory<byte> signature, CancellationToken cancellationToken);
}
