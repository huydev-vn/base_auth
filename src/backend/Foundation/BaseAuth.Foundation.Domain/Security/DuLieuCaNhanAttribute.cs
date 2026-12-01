namespace BaseAuth.Foundation.Domain.Security;

/// <summary>
/// Danh dau thuoc tinh chua du lieu ca nhan (CSDL-16, BM-DL-02): quy tac che (<see cref="QuyTacChe"/>) va co <see cref="NhayCam"/> (du lieu ca nhan nhay cam, bat buoc
/// <c>FieldEncryption</c>, CSDL-17). Attribute la nguon duy nhat cho che trong DTO tra ve (<c>System.Text.Json</c> cua <c>Foundation.Api</c>), che trong log (destructuring Serilog),
/// che gia tri nhat ky kiem toan (NK-08, quy uoc model cua <c>Foundation.Infrastructure</c>) va quyet dinh ma hoa truong. Khai bao o <c>Foundation.Domain</c> de thuoc tinh entity
/// cua <c>M.Domain</c> gan duoc (KTB-PT-01); ham che (<c>Masking</c>) o <c>Foundation.Application</c>. Record vi tri dung <c>[property: DuLieuCaNhan(...)]</c> de attribute nam tren thuoc tinh.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class DuLieuCaNhanAttribute : Attribute
{
    /// <summary>Danh dau du lieu ca nhan co ban voi quy tac che <paramref name="quyTacChe"/>.</summary>
    /// <param name="quyTacChe">Quy tac che khi hien thi, ghi log, ghi nhat ky kiem toan.</param>
    public DuLieuCaNhanAttribute(QuyTacChe quyTacChe)
        : this(quyTacChe, nhayCam: false)
    {
    }

    /// <summary>Danh dau du lieu ca nhan; <paramref name="nhayCam"/> = <see langword="true"/> la <c>DuLieuCaNhanNhayCam</c> (khong duoc <see cref="QuyTacChe.KhongChe"/>).</summary>
    /// <param name="quyTacChe">Quy tac che khi hien thi, ghi nhat ky kiem toan.</param>
    /// <param name="nhayCam">Du lieu ca nhan nhay cam: ma hoa truong, log ghi <c>***</c>.</param>
    public DuLieuCaNhanAttribute(QuyTacChe quyTacChe, bool nhayCam)
    {
        if (!Enum.IsDefined(quyTacChe))
        {
            throw new ArgumentOutOfRangeException(nameof(quyTacChe), quyTacChe, "Quy tac che khong hop le.");
        }

        if (nhayCam && quyTacChe == QuyTacChe.KhongChe)
        {
            throw new ArgumentException("Du lieu ca nhan nhay cam khong duoc dung QuyTacChe.KhongChe (NK-13, BM-TQ-04).", nameof(quyTacChe));
        }

        QuyTacChe = quyTacChe;
        NhayCam = nhayCam;
    }

    public QuyTacChe QuyTacChe { get; }

    /// <summary>Du lieu ca nhan nhay cam (<c>DuLieuCaNhanNhayCam</c>): cot luu DB qua <c>FieldEncryption</c>; log ghi <c>***</c> (NK-13).</summary>
    public bool NhayCam { get; }
}
