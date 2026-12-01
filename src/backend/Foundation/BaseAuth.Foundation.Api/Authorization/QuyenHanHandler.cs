using BaseAuth.Foundation.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Api.Authorization;

/// <summary>
/// Xu ly <see cref="QuyenHanRequirement"/> moi request (BM-TQ-01, BM-A: tu choi mac dinh, danh gia o backend, khong tin token/FE): chu the lay tu <see cref="IChuTheHienTai"/>, tap ma quyen han
/// hieu luc qua port <see cref="IQuyenHanProvider"/> (KTB-GT-08; PhanQuyen cai dat). Chua xac thuc hoac khong co ma thi khong <c>Succeed</c> (403/401 do pipeline quyet).
/// Port loi hoac chua dang ky thi exception di tiep (500), khong coi la co quyen. Port lay luc danh gia (khong qua constructor) de host chua co PhanQuyen van chay endpoint
/// khong can permission code.
/// </summary>
public sealed class QuyenHanHandler(IServiceProvider dichVu) : AuthorizationHandler<QuyenHanRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, QuyenHanRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(requirement);

        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var chuTheHienTai = dichVu.GetRequiredService<IChuTheHienTai>();
        var quyenHanProvider = dichVu.GetRequiredService<IQuyenHanProvider>();
        var huy = context.Resource is HttpContext httpContext ? httpContext.RequestAborted : CancellationToken.None;
        var danhSach = await quyenHanProvider.LayDanhSachMaQuyenHanAsync(chuTheHienTai.ChuTheId, chuTheHienTai.LoaiChuThe, huy).ConfigureAwait(false);
        if (danhSach.Contains(requirement.MaQuyenHan))
        {
            context.Succeed(requirement);
        }
    }
}
