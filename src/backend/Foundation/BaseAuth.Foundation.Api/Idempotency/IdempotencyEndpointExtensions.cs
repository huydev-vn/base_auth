using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using BaseAuth.Foundation.Api.Http;

namespace BaseAuth.Foundation.Api.Idempotency;

/// <summary>Gan metadata va filter <c>Idempotency-Key</c> len endpoint (API-13, KTB-SLICE-05): <c>POST</c> thuoc <c>Tao</c>, <c>TaoLai</c>, <c>TaiLen</c>, <c>Nhap</c>, <c>Gui</c>, <c>GuiLai</c>, <c>ChayNgay</c>, <c>DatLaiMatKhau</c>, <c>DangKy</c>, <c>DoiMatKhau</c>.</summary>
public static class IdempotencyEndpointExtensions
{
    /// <summary>
    /// Bat buoc <c>Idempotency-Key</c>: them <see cref="IdempotencyMetadata"/> va <see cref="IdempotencyKeyFilter"/>. Endpoint phai nam trong nhom tao boi <c>MapModuleGroup</c> va tra ket qua
    /// <c>ToHttpResult</c>. Slice <c>TaiLen</c>, <c>Nhap</c>, <c>Xuat</c> dung <see cref="MucThoiGianXuLy.DaiHan"/> va kem <c>WithRequestTimeout(ChinhSachRequestTimeout.DaiHan)</c>.
    /// </summary>
    public static TBuilder WithIdempotencyKey<TBuilder>(this TBuilder builder, MucThoiGianXuLy mucThoiGian = MucThoiGianXuLy.MacDinh)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.WithMetadata(new IdempotencyMetadata(mucThoiGian));
        return builder.AddEndpointFilter<TBuilder, IdempotencyKeyFilter>();
    }

    /// <summary>Danh dau phan hoi thanh cong chua bi mat (<c>TaoLai</c> recovery code, tao API key, <c>DangKy</c> TOTP; API-13 muc 6): khong luu than, lap lai khoa tra <c>409</c>.</summary>
    public static TBuilder WithSecretResponse<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        return builder.WithMetadata(PhanHoiChuaBiMatMetadata.MacDinh);
    }
}
