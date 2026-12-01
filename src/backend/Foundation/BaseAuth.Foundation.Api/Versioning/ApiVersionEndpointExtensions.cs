using System.Text;
using Asp.Versioning;
using Asp.Versioning.Builder;
using BaseAuth.Foundation.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BaseAuth.Foundation.Api.Versioning;

/// <summary>Nhom route phien ban va nhom module (KTB-HOST-01, API-01, API-03): <c>/api/v{version:apiVersion}</c> do host tao, <c>&lt;module-kebab&gt;</c> do <c>Map&lt;TenModule&gt;Endpoints</c> tao.</summary>
public static class ApiVersionEndpointExtensions
{
    /// <summary>Mau duong dan nhom phien ban (DT-API-01).</summary>
    public const string MauDuongDanPhienBan = "/api/v{version:apiVersion}";

    /// <summary>
    /// Tao nhom <c>/api/v{version:apiVersion}</c> (chi major, doc tu doan duong dan; khong doc query/header) cho cac phien ban <paramref name="cacPhienBanMajor"/> (mac dinh <c>1</c>),
    /// kem chinh sach ngung phien ban (<see cref="NgungPhienBanFilter"/>).
    /// </summary>
    public static RouteGroupBuilder MapApiVersionGroup(this IEndpointRouteBuilder app, params int[] cacPhienBanMajor)
    {
        ArgumentNullException.ThrowIfNull(app);

        var cacPhienBan = cacPhienBanMajor is { Length: > 0 } ? cacPhienBanMajor : [1];
        IVersionedEndpointRouteBuilder api = app.NewVersionedApi();
        var nhom = api.MapGroup(MauDuongDanPhienBan);
        foreach (var major in cacPhienBan)
        {
            _ = nhom.HasApiVersion(new ApiVersion(major));
        }

        _ = nhom.AddEndpointFilter<RouteGroupBuilder, NgungPhienBanFilter>();
        return nhom;
    }

    /// <summary>Tao nhom con <c>&lt;module-kebab&gt;</c> gan tag OpenAPI <c>&lt;TenModule&gt;</c> va metadata ten module (filter idempotency chon <c>DbContext</c> theo ten).</summary>
    public static RouteGroupBuilder MapModuleGroup(this IEndpointRouteBuilder nhomPhienBan, IModule module)
    {
        ArgumentNullException.ThrowIfNull(module);

        return nhomPhienBan.MapModuleGroup(module.Ten);
    }

    /// <summary>Tao nhom con theo ten module (<c>DinhDanh</c> -> <c>dinh-danh</c>).</summary>
    public static RouteGroupBuilder MapModuleGroup(this IEndpointRouteBuilder nhomPhienBan, string tenModule)
    {
        ArgumentNullException.ThrowIfNull(nhomPhienBan);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenModule);

        return nhomPhienBan.MapGroup(TenKebab(tenModule))
            .WithTags(tenModule)
            .WithMetadata(new ModuleMetadata(tenModule));
    }

    /// <summary>Chuyen <c>PascalCase</c> sang <c>kebab-case</c> chu thuong (<c>TacVuNen</c> -> <c>tac-vu-nen</c>).</summary>
    public static string TenKebab(string tenPascal)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenPascal);

        var ketQua = new StringBuilder(tenPascal.Length + 4);
        for (var i = 0; i < tenPascal.Length; i++)
        {
            var kyTu = tenPascal[i];
            if (char.IsUpper(kyTu) && i > 0)
            {
                _ = ketQua.Append('-');
            }

            _ = ketQua.Append(char.ToLowerInvariant(kyTu));
        }

        return ketQua.ToString();
    }
}
