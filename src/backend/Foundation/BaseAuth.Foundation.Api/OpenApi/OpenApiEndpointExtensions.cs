using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using BaseAuth.Foundation.Api.Security;

namespace BaseAuth.Foundation.Api.OpenApi;

/// <summary>
/// OpenAPI va Scalar (API-20, BM-HDR-02, DT-API-07): mot tai lieu moi major (<c>/openapi/v1.json</c>); <b>chi host quyet dinh moi truong</b> goi <see cref="MapOpenApiDocument"/>/<see cref="MapScalarReference"/>
/// o <c>Program.cs</c> (BM-CHUNG-04): Development/Staging map OpenAPI, Development map Scalar, Production khong map (404).
/// </summary>
public static class OpenApiEndpointExtensions
{
    /// <summary>Ten tai lieu OpenAPI cua phien ban major 1.</summary>
    public const string TenTaiLieuV1 = "v1";

    public static IServiceCollection AddFoundationOpenApi(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        _ = services.AddOpenApi(TenTaiLieuV1, tuyChon =>
        {
            tuyChon.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
            var boBienDoi = new OpenApiTaiLieuTransformer();
            _ = tuyChon.AddDocumentTransformer(boBienDoi);
            _ = tuyChon.AddOperationTransformer(boBienDoi);
        });
        return services;
    }

    /// <summary>Map <c>/openapi/v1.json</c>. <paramref name="yeuCauXacThuc"/> (Staging, API-20) yeu cau chu the da xac thuc; nguoc lai an danh (Development).</summary>
    public static IEndpointConventionBuilder MapOpenApiDocument(this IEndpointRouteBuilder app, bool yeuCauXacThuc)
    {
        ArgumentNullException.ThrowIfNull(app);

        var builder = app.MapOpenApi("/openapi/{documentName}.json");
        return yeuCauXacThuc ? builder.RequireAuthorization() : builder.AllowAnonymous();
    }

    /// <summary>Map giao dien tai lieu Scalar tai <c>/scalar</c>, an danh, mien CSP chat cua Api (chi goi o Development).</summary>
    public static IEndpointConventionBuilder MapScalarReference(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        return app.MapScalarApiReference("/scalar", tuyChon => tuyChon.AddDocument(TenTaiLieuV1))
            .AllowAnonymous()
            .WithMetadata(MienChinhSachNoiDungMetadata.MacDinh);
    }
}
