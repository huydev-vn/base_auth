using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Chu the hien tai doc tu claim cua scheme thu (ban that do GD2-BB-05 cai); chi dung trong project test cho filter idempotency va cot kiem toan.</summary>
public sealed class ChuTheHttpThu(IHttpContextAccessor httpContextAccessor) : IChuTheHienTai
{
    private System.Security.Claims.ClaimsPrincipal Nguoi => httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("Khong co request hien tai.");

    public Guid ChuTheId => Guid.Parse(Nguoi.FindFirst("sub")?.Value ?? throw new InvalidOperationException("Chua xac thuc."));

    public LoaiChuThe LoaiChuThe => Enum.Parse<LoaiChuThe>(Nguoi.FindFirst("loai_chu_the")?.Value ?? nameof(LoaiChuThe.NguoiDung));

    public Guid? NguoiDungId => LoaiChuThe == LoaiChuThe.NguoiDung ? ChuTheId : null;

    public bool LaXuLyHeThong => false;

    public bool CoQuyenHan(string maQuyenHan) => Nguoi.HasClaim("quyen", maQuyenHan);
}
