namespace BaseAuth.Foundation.Api.Security;

/// <summary>
/// Proxy tin cay (BM-TQ-07, KTB-HOST-02 buoc 1), section <c>Foundation:ProxyTinCay</c>. Mac dinh <b>rong</b>: khong tin <c>X-Forwarded-*</c> cua ai.
/// O trien khai Api chi khai bao dia chi mang cua BFF.
/// </summary>
public sealed class ProxyTinCayOptions
{
    public const string TenSection = "Foundation:ProxyTinCay";

    /// <summary>Dia chi IP cua tung proxy tin cay (vi du <c>10.0.0.5</c>).</summary>
    public IList<string> DanhSachDiaChi { get; } = [];

    /// <summary>Dai mang CIDR tin cay (vi du <c>10.0.0.0/24</c>).</summary>
    public IList<string> DanhSachDaiMang { get; } = [];

    /// <summary>So proxy toi da duoc doc trong chuoi <c>X-Forwarded-For</c> (<c>ForwardLimit</c>); dung bang so proxy noi tiep.</summary>
    public int SoProxyToiDa { get; set; } = 1;
}
