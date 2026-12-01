using BaseAuth.Foundation.Domain.Security;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Entity thu cho <c>FieldEncryption</c> (GD2-BB-05): <see cref="Email"/> danh dau bang attribute (nhay cam nen ma hoa), <see cref="SoDienThoai"/> ma hoa va che bang cau hinh model,
/// <see cref="HoTen"/> du lieu ca nhan khong nhay cam (chi che), <see cref="GhiChu"/> khong phai du lieu ca nhan.
/// </summary>
public sealed class HoSoThu
{
    public Guid Id { get; set; }

    [DuLieuCaNhan(QuyTacChe.Email, nhayCam: true)]
    public string Email { get; set; } = string.Empty;

    public string? SoDienThoai { get; set; }

    [DuLieuCaNhan(QuyTacChe.HoTen)]
    public string HoTen { get; set; } = string.Empty;

    public string GhiChu { get; set; } = string.Empty;
}
