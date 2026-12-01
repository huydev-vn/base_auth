namespace BaseAuth.Foundation.Application.Security;

/// <summary>Quy tac che (<c>Masking</c>) theo loai du lieu ca nhan (CSDL-16). <see cref="KhongChe"/> ghi day du.</summary>
public enum QuyTacChe
{
    KhongChe = 1,

    Email = 2,

    SoDienThoai = 3,

    NgaySinh = 4,

    HoTen = 5,

    DiaChiIp = 6,
}
