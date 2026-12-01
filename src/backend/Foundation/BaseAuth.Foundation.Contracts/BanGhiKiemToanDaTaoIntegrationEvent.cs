namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>
/// Integration event dung chung thu nhat (KTB-GT-06, NK-10): moi module phat (interceptor <c>SaveChanges</c> dua vao outbox cua module dang luu),
/// chi NhatKy nhan. Mot event mang toan bo ban ghi kiem toan cua mot lan luu theo thu tu duyet.
/// </summary>
public sealed record BanGhiKiemToanDaTaoIntegrationEvent(
    Guid Id,
    DateTimeOffset ThoiDiemTao,
    string CorrelationId,
    IReadOnlyList<BanGhiKiemToan> DanhSachBanGhi) : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);
