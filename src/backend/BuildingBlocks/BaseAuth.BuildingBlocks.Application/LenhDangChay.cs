namespace BaseAuth.BuildingBlocks.Application;

/// <summary>
/// Command dang chay trong scope DI (NK-08): pipeline behavior cua command dat <see cref="Dat"/> truoc khi goi handler; interceptor <c>SaveChanges</c> doc
/// <see cref="HanhDong"/> de ghi <c>hanh_dong</c> cua ban ghi kiem toan. Ngoai command (handler integration event, seed) <see cref="HanhDong"/> rong va nhat ky dung
/// dong tu mac dinh <c>Tao</c>, <c>CapNhat</c>, <c>Xoa</c>, <c>KhoiPhuc</c>. Dang ky scoped.
/// </summary>
public sealed class LenhDangChay
{
    /// <summary>Dong tu chuan cua command dang chay; <see langword="null"/> khi khong co command.</summary>
    public string? HanhDong { get; private set; }

    /// <summary>Dat command dang chay tu ten kieu <c>&lt;DongTu&gt;&lt;KhaiNiem&gt;Command</c>; khong khop dong tu chuan thi nem loi (khong doan).</summary>
    public void Dat(string tenKieuCommand)
    {
        var ketQua = HanhDongChuan.Tach(tenKieuCommand)
            ?? throw new ArgumentException($"Ten command '{tenKieuCommand}' khong bat dau bang dong tu chuan (tu dien 3.10).", nameof(tenKieuCommand));
        HanhDong = ketQua.HanhDong;
    }
}
