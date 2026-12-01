using System.Net;
using System.Net.Sockets;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Security;

/// <summary>
/// Thanh phan dung chung cap dia chi IP nguon <b>da xu ly proxy tin cay</b> (BM-TQ-07, KTB-HOST-02 buoc 1): rate limiting, nhat ky, phien dang nhap, gioi han mang quan tri
/// deu dung gia tri nay. Khong thanh phan nao doc truc tiep <c>X-Forwarded-For</c>; gia tri do <c>UseForwardedHeaders</c> ghi vao <c>Connection.RemoteIpAddress</c>.
/// </summary>
public static class DiaChiIpNguon
{
    /// <summary>Dia chi IP nguon dang chuoi (IPv4 anh xa IPv6 chuyen ve IPv4, bo scope id; NK-02), hoac <see langword="null"/> neu khong co ket noi that (test).</summary>
    public static string? Lay(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);

        var diaChi = httpContext.Connection.RemoteIpAddress;
        return diaChi is null ? null : ChuanHoa(diaChi).ToString();
    }

    /// <summary>Chuan hoa dia chi: IPv4 anh xa IPv6 thanh IPv4; IPv6 bo scope id.</summary>
    public static IPAddress ChuanHoa(IPAddress diaChi)
    {
        ArgumentNullException.ThrowIfNull(diaChi);

        if (diaChi.IsIPv4MappedToIPv6)
        {
            return diaChi.MapToIPv4();
        }

        if (diaChi.AddressFamily != AddressFamily.InterNetworkV6)
        {
            return diaChi;
        }

        // ScopeId chi co nghia voi IPv6: doc tren IPv4 nem SocketException.
        return diaChi.ScopeId == 0 ? diaChi : new IPAddress(diaChi.GetAddressBytes());
    }
}
