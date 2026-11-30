namespace BaseAuth.BuildingBlocks.Contracts;

/// <summary>
/// Mot ban ghi kiem toan chup tai module phat luc su viec xay ra (NK-02, NK-08, NK-10). <see cref="GiaTriCu"/>/<see cref="GiaTriMoi"/> la chuoi JSON
/// chuan hoa da che du lieu ca nhan va loai bi mat; chuoi tao mot lan o module phat, luu nguyen byte, khong ai phan tich roi tuan tu hoa lai.
/// </summary>
public sealed record BanGhiKiemToan
{
    public required Guid Id { get; init; }

    public required DateTimeOffset ThoiDiemTao { get; init; }

    public Guid? ChuTheId { get; init; }

    public LoaiChuThe? LoaiChuThe { get; init; }

    public required string CorrelationId { get; init; }

    public string? DiaChiIp { get; init; }

    public string? UserAgent { get; init; }

    public required string HanhDong { get; init; }

    public string? LoaiDoiTuong { get; init; }

    public Guid? DoiTuongId { get; init; }

    public string? GiaTriCu { get; init; }

    public string? GiaTriMoi { get; init; }

    public required KetQuaKiemToan KetQua { get; init; }

    public string? Loi { get; init; }
}
