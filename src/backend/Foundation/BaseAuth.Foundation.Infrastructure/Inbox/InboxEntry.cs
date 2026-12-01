namespace BaseAuth.Foundation.Infrastructure.Inbox;

/// <summary>
/// Dong inbox o module nhan (KTB-OB-04): cap (<see cref="SuKienId"/>, <see cref="TenHandler"/>) da xu ly; ghi cung giao dich voi thay doi nghiep vu cua handler.
/// Khoa chinh mot cot <c>id</c> (CSDL-04), cap duy nhat bang unique index.
/// </summary>
public sealed class InboxEntry
{
    public Guid Id { get; set; }

    /// <summary>Id integration event da xu ly.</summary>
    public Guid SuKienId { get; set; }

    /// <summary>Ten day du cua kieu handler.</summary>
    public string TenHandler { get; set; } = string.Empty;

    public DateTimeOffset ThoiDiemTao { get; set; }
}
