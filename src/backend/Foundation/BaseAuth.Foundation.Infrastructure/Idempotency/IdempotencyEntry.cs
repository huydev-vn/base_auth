using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Infrastructure.Idempotency;

/// <summary>Dong <c>idempotency_key</c> trong schema module so huu endpoint (CSDL-20, KTB-IDEM-01). Khong thuoc pham vi nhat ky kiem toan (NK-07).</summary>
public sealed class IdempotencyEntry
{
    public Guid Id { get; set; }

    public Guid ChuTheId { get; set; }

    public LoaiChuThe LoaiChuThe { get; set; }

    /// <summary>Gia tri header <c>Idempotency-Key</c>.</summary>
    public string Khoa { get; set; } = string.Empty;

    /// <summary>Dau van tay SHA-256 cua request, hex thuong 64 ky tu.</summary>
    public string DauVanTay { get; set; } = string.Empty;

    public TrangThaiIdempotency TrangThai { get; set; }

    public int? MaTrangThai { get; set; }

    public string? Location { get; set; }

    public string? ETag { get; set; }

    /// <summary>Than phan hoi JSON (jsonb); rong khi phan hoi chua bi mat.</summary>
    public string? ThanPhanHoi { get; set; }

    public bool CoBiMatTrongPhanHoi { get; set; }

    public DateTimeOffset ThoiDiemTao { get; set; }
}
