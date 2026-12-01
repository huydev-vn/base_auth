namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>
/// Dong outbox trong schema tung module (KTB-OB-02, CSDL-20): mot dong mot integration event, ghi cung <c>SaveChangesAsync</c> voi thay doi nghiep vu.
/// Khong ke thua <c>Entity&lt;&gt;</c> (KTB-AT-42); khong thuoc pham vi nhat ky kiem toan (NK-07).
/// </summary>
public sealed class OutboxEntry
{
    /// <summary>Id event (khoa chinh = <c>IntegrationEvent.Id</c>).</summary>
    public Guid Id { get; set; }

    /// <summary>Ten day du, on dinh cua kieu event (<c>Type.FullName</c>).</summary>
    public string TenKieu { get; set; } = string.Empty;

    /// <summary>Noi dung event dang JSON (jsonb).</summary>
    public string NoiDung { get; set; } = string.Empty;

    public DateTimeOffset ThoiDiemTao { get; set; }

    /// <summary>Thoi diem moi handler xu ly xong; rong khi chua xong.</summary>
    public DateTimeOffset? ThoiDiemXuLyXong { get; set; }

    public int SoLanThuLai { get; set; }

    /// <summary>Thoi diem duoc thu lai tiep theo (= <see cref="ThoiDiemTao"/> khi chen; cap nhat theo backoff sau moi that bai).</summary>
    public DateTimeOffset ThoiDiemThuLaiTiepTheo { get; set; }

    /// <summary>Thoi diem het han thue lo; rong khi khong giu.</summary>
    public DateTimeOffset? ThoiDiemHetHanThue { get; set; }

    /// <summary>Ma lan thue ngau nhien do ban sao thue sinh; chi ban sao do moi ghi duoc ket qua.</summary>
    public Guid? MaLanThue { get; set; }

    /// <summary>Loi lan cuoi, da che du lieu nhay cam (chi ten kieu exception, khong thong diep).</summary>
    public string? Loi { get; set; }

    public string CorrelationId { get; set; } = string.Empty;
}
