using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using BaseAuth.Foundation.Api.Concurrency;
using BaseAuth.Foundation.Api.Errors;
using BaseAuth.Foundation.Api.Http;
using BaseAuth.Foundation.Api.Idempotency;

namespace BaseAuth.Foundation.Api.OpenApi;

/// <summary>
/// Bo bien doi OpenAPI (API-20): security scheme bearer; moi operation co tham so header <c>Idempotency-Key</c>/<c>If-Match</c> dung <c>required</c>, security bearer (tru <c>AllowAnonymous</c>)
/// va cac ma loi co the tra voi schema <c>ProblemDetails</c> (luon <c>400</c>, <c>401</c>, <c>429</c>, <c>500</c>; <c>403</c> tru route <c>cua-toi</c>; <c>404</c>, <c>409</c>, <c>412</c>, <c>413</c>, <c>415</c>, <c>422</c>, <c>428</c>
/// theo metadata). <c>operationId</c> = <c>WithName</c> cua slice, tag = ten module do <c>WithTags</c> cua nhom module.
/// </summary>
public sealed class OpenApiTaiLieuTransformer : IOpenApiDocumentTransformer, IOpenApiOperationTransformer
{
    public const string TenSecurityScheme = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>(StringComparer.Ordinal);
        document.Components.SecuritySchemes[TenSecurityScheme] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Mã truy cập OAuth 2.0 do máy chủ OpenID Connect của hệ thống phát hành.",
        };
        return Task.CompletedTask;
    }

    public async Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(context);

        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var ifMatch = metadata.OfType<IfMatchMetadata>().FirstOrDefault();
        ThemThamSoHeader(operation, metadata.OfType<IdempotencyMetadata>().Any(), ifMatch);

        var luocDoLoi = await context.GetOrCreateSchemaAsync(typeof(ProblemDetails), null, cancellationToken).ConfigureAwait(false);
        operation.Responses ??= [];
        foreach (var ma in TinhMaLoi(context, ifMatch is not null))
        {
            var khoa = ma.ToString(CultureInfo.InvariantCulture);
            if (!operation.Responses.ContainsKey(khoa))
            {
                operation.Responses[khoa] = new OpenApiResponse
                {
                    Description = HeThongErrors.TheoMaTrangThai(ma).TieuDe,
                    Content = new Dictionary<string, OpenApiMediaType>(StringComparer.Ordinal)
                    {
                        [PhanHoiLoi.LoaiNoiDung] = new OpenApiMediaType { Schema = luocDoLoi },
                    },
                };
            }
        }

        if (!metadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(TenSecurityScheme, context.Document)] = [] });
        }
    }

    private static void ThemThamSoHeader(OpenApiOperation operation, bool coIdempotency, IfMatchMetadata? ifMatch)
    {
        operation.Parameters ??= [];
        if (coIdempotency)
        {
            operation.Parameters.Add(TaoThamSoHeader(HttpHeaderNames.IdempotencyKey, true, "uuid", "Khóa chống lặp, UUID chữ thường 36 ký tự, sinh mới cho mỗi ý định (API-13)."));
        }

        if (ifMatch is not null)
        {
            operation.Parameters.Add(TaoThamSoHeader(HttpHeaderNames.IfMatch, ifMatch.BatBuoc, null, "ETag mạnh của đối tượng, dạng \"<số>\" (API-15)."));
        }
    }

    private static SortedSet<int> TinhMaLoi(OpenApiOperationTransformerContext context, bool coIfMatch)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var thamSo = context.Description.ParameterDescriptions;
        var maLoi = new SortedSet<int>([StatusCodes.Status400BadRequest, StatusCodes.Status401Unauthorized, StatusCodes.Status429TooManyRequests, StatusCodes.Status500InternalServerError]);

        // API-20: moi operation luon co 401 va 403, tru route "cua-toi" (chu the tu doc du lieu cua minh).
        if (!LaRouteCuaToi(context.Description.RelativePath))
        {
            _ = maLoi.Add(StatusCodes.Status403Forbidden);
        }

        if (thamSo.Any(p => p.Source == BindingSource.Path))
        {
            _ = maLoi.Add(StatusCodes.Status404NotFound);
        }

        if (context.Description.HttpMethod is "POST" or "PUT" or "DELETE")
        {
            _ = maLoi.Add(StatusCodes.Status409Conflict);
            _ = maLoi.Add(StatusCodes.Status422UnprocessableEntity);
        }

        if (thamSo.Any(p => p.Source == BindingSource.Body || p.Source == BindingSource.Form))
        {
            _ = maLoi.Add(StatusCodes.Status413PayloadTooLarge);
            _ = maLoi.Add(StatusCodes.Status415UnsupportedMediaType);
        }

        if (coIfMatch)
        {
            _ = maLoi.Add(StatusCodes.Status428PreconditionRequired);
            _ = maLoi.Add(StatusCodes.Status412PreconditionFailed);
        }

        return maLoi;
    }

    private static bool LaRouteCuaToi(string? duongDan) =>
        duongDan is not null && duongDan.Split('/', StringSplitOptions.RemoveEmptyEntries).Any(doan => string.Equals(doan, "cua-toi", StringComparison.Ordinal));

    private static OpenApiParameter TaoThamSoHeader(string ten, bool batBuoc, string? dinhDang, string moTa) => new()
    {
        Name = ten,
        In = ParameterLocation.Header,
        Required = batBuoc,
        Description = moTa,
        Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = dinhDang },
    };
}
