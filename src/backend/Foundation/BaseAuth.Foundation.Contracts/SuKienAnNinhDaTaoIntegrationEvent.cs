namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>
/// Integration event dung chung thu hai (KTB-GT-06, NK-06 muc 1): su kien an ninh trong luong co luu thay doi du lieu, dua vao outbox module phat cung
/// lan luu. <see cref="ChiTiet"/> la chuoi JSON chuan hoa (khoa camelCase cua dong NK-04, da che va loai bi mat); NhatKy tu suy ra muc do (NK-05).
/// </summary>
public sealed record SuKienAnNinhDaTaoIntegrationEvent(
    Guid Id,
    DateTimeOffset ThoiDiemTao,
    string CorrelationId,
    LoaiSuKien LoaiSuKien,
    Guid? ChuTheId,
    LoaiChuThe? LoaiChuThe,
    string? DiaChiIp,
    string? UserAgent,
    string? LoaiDoiTuong,
    Guid? DoiTuongId,
    string ChiTiet) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);
