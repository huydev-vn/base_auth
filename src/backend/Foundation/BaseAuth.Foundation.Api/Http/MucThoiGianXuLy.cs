namespace BaseAuth.Foundation.Api.Http;

/// <summary>Muc thoi gian xu ly toi da cua endpoint (API-18); dung xac dinh giu cho idempotency bo do (KTB-IDEM-01 buoc 7).</summary>
public enum MucThoiGianXuLy
{
    /// <summary>30 giay.</summary>
    MacDinh = 1,

    /// <summary>300 giay (<c>TaiLen</c>, <c>Nhap</c>, <c>Xuat</c>).</summary>
    DaiHan = 2,
}
