namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>Phan hoi thanh cong cua endpoint chua bi mat (recovery code, API key, TOTP; API-13 muc 6): khong luu than, lap lai khoa da hoan tat tra <c>409</c>.</summary>
public sealed class PhanHoiChuaBiMatMetadata
{
    public static PhanHoiChuaBiMatMetadata MacDinh { get; } = new();
}
