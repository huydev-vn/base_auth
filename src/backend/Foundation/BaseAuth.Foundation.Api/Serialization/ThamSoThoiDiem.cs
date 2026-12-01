using System.Reflection;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Api.Serialization;

/// <summary>
/// Tham so query la thoi diem (API-19, vi du <c>tuThoiDiem</c>, <c>denThoiDiem</c>): chi nhan ISO 8601 <b>co offset</b> (<c>Z</c> hoac <c>±hh:mm</c>) va doi ve UTC; thieu offset thi
/// nem <see cref="BadHttpRequestException"/> <c>400</c> va ghi ten tham so vao <c>HttpContext.Items[KhoaItemsThamSoSai]</c> de <c>GlobalExceptionHandler</c> tra <c>errors[]</c> <c>SaiDinhDang</c> tai <c>parameter</c>. Khong dung bind <c>DateTimeOffset</c> mac dinh cua minimal API vi no nhan chuoi khong offset nhu gio may chu.
/// Khai bao tham so endpoint kieu <c>ThamSoThoiDiem</c> (bat buoc) hoac <c>ThamSoThoiDiem?</c> (tuy chon, khong co thi <c>null</c>).
/// </summary>
/// <param name="ThoiDiem">Thoi diem UTC da doc.</param>
public readonly record struct ThamSoThoiDiem(DateTimeOffset ThoiDiem)
{
    /// <summary>Khoa <c>HttpContext.Items</c> mang ten tham so query sai dinh dang (chi ten tham so, khong chua gia tri client gui).</summary>
    public const string KhoaItemsThamSoSai = "BaseAuth.Foundation.ThamSoQuerySai";

    /// <summary>Bind tu query theo ten tham so cua endpoint (cho minimal API).</summary>
    public static ValueTask<ThamSoThoiDiem?> BindAsync(HttpContext httpContext, ParameterInfo tham)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(tham);

        var ten = tham.Name!;
        var giaTri = httpContext.Request.Query[ten];
        if (giaTri.Count == 0)
        {
            return new ValueTask<ThamSoThoiDiem?>((ThamSoThoiDiem?)null);
        }

        if (giaTri.Count == 1 && DateTimeOffsetJsonConverter.TryDocCoOffset(giaTri[0], out var thoiDiem))
        {
            return new ValueTask<ThamSoThoiDiem?>(new ThamSoThoiDiem(thoiDiem));
        }

        httpContext.Items[KhoaItemsThamSoSai] = ten;
        throw new BadHttpRequestException("Tham so query sai dinh dang", StatusCodes.Status400BadRequest);
    }
}
