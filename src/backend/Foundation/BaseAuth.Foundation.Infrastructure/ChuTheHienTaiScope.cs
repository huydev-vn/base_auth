using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;

namespace BaseAuth.Foundation.Infrastructure;

/// <summary>
/// Cai dat mac dinh <see cref="IChuTheHienTai"/> cua scope DI (KTB-GT-04): scope xu ly he thong (dich vu phat outbox, lop boc inbox, seeder, tac vu nen)
/// do Foundation tao va goi <see cref="DatXuLyHeThong"/>; scope chua dat chu the nem loi khi doc (dong khi loi, khong ngam dinh la he thong). <c>IChuTheHienTai</c> cua host
/// la <c>Authorization.ChuTheHienTaiHttp</c>: dung scope nay khi da dat, nguoc lai doc claim cua request.
/// </summary>
public sealed class ChuTheHienTaiScope : IChuTheHienTai
{
    private bool _daDat;

    private Guid _chuTheId;

    private LoaiChuThe _loaiChuThe;

    private bool _laXuLyHeThong;

    public Guid ChuTheId => DocDaDat(_chuTheId);

    public LoaiChuThe LoaiChuThe => DocDaDat(_loaiChuThe);

    public Guid? NguoiDungId => DocDaDat(_loaiChuThe) == LoaiChuThe.NguoiDung ? _chuTheId : null;

    public bool LaXuLyHeThong => DocDaDat(_laXuLyHeThong);

    /// <summary>Scope da duoc dat chu the hay chua.</summary>
    public bool DaDatChuThe => _daDat;

    /// <summary>He thong khong giu quyen hanh cu the: moi kiem tra quyen tra <see langword="false"/>; scope xu ly he thong lay pham vi toan he thong qua <see cref="LaXuLyHeThong"/>.</summary>
    public bool CoQuyenHan(string maQuyenHan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maQuyenHan);
        _ = DocDaDat(_chuTheId);
        return false;
    }

    /// <summary>Danh dau scope la xu ly he thong: chu the <see cref="ChuTheHeThong.Id"/>, <c>LoaiChuThe.HeThong</c>, <see cref="LaXuLyHeThong"/> bat.</summary>
    public void DatXuLyHeThong()
    {
        _chuTheId = ChuTheHeThong.Id;
        _loaiChuThe = LoaiChuThe.HeThong;
        _laXuLyHeThong = true;
        _daDat = true;
    }

    private T DocDaDat<T>(T giaTri) =>
        _daDat ? giaTri : throw new InvalidOperationException("Scope chua xac dinh chu the hien tai (dong khi loi).");
}
