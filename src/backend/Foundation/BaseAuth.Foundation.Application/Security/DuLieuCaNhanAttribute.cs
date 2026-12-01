namespace BaseAuth.Foundation.Application.Security;

/// <summary>
/// Danh dau thuoc tinh chua du lieu ca nhan (CSDL-16, BM-DL-02): quy tac che (<see cref="QuyTacChe"/>) va co <see cref="NhayCam"/> (du lieu ca nhan nhay cam, bat buoc
/// <c>FieldEncryption</c>, CSDL-17). Attribute la nguon duy nhat cho che trong log (destructuring Serilog cua <c>Foundation.Api</c>), che gia tri nhat ky kiem toan (NK-08,
/// quy uoc model cua <c>Foundation.Infrastructure</c>) va quyet dinh ma hoa truong. Record vi tri dung <c>[property: DuLieuCaNhan(...)]</c> de attribute nam tren thuoc tinh.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class DuLieuCaNhanAttribute : Attribute
{
    /// <summary>Danh dau du lieu ca nhan voi quy tac che <paramref name="quyTacChe"/>.</summary>
    /// <param name="quyTacChe">Quy tac che khi hien thi, ghi log, ghi nhat ky kiem toan.</param>
    public DuLieuCaNhanAttribute(QuyTacChe quyTacChe)
    {
        if (!Enum.IsDefined(quyTacChe))
        {
            throw new ArgumentOutOfRangeException(nameof(quyTacChe), quyTacChe, "Quy tac che khong hop le.");
        }

        QuyTacChe = quyTacChe;
    }

    public QuyTacChe QuyTacChe { get; }

    /// <summary>Du lieu ca nhan nhay cam (<c>DuLieuCaNhanNhayCam</c>): cot luu DB qua <c>FieldEncryption</c>.</summary>
    public bool NhayCam { get; init; }
}
