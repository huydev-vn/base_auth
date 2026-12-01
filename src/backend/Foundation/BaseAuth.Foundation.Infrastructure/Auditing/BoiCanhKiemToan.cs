using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>Thong tin chup tai module phat luc su viec xay ra, dung chung cho moi ban ghi kiem toan cua mot lan luu (NK-02, NK-10 muc 1).</summary>
/// <param name="ThoiDiem">Thoi diem su viec (<c>TimeProvider</c>), da lam tron micro giay.</param>
/// <param name="ChuTheId">Id chu the thuc hien.</param>
/// <param name="LoaiChuThe">Loai chu the.</param>
/// <param name="CorrelationId">Ma tuong quan.</param>
/// <param name="DiaChiIp">Dia chi IP nguon hoac <see langword="null"/>.</param>
/// <param name="UserAgent">User agent da lam sach hoac <see langword="null"/>.</param>
/// <param name="HanhDongLenh">Dong tu chuan cua command dang chay hoac <see langword="null"/> (dung dong tu mac dinh).</param>
public sealed record BoiCanhKiemToan(
    DateTimeOffset ThoiDiem,
    Guid ChuTheId,
    LoaiChuThe LoaiChuThe,
    string CorrelationId,
    string? DiaChiIp,
    string? UserAgent,
    string? HanhDongLenh);
