using BaseAuth.Api;
using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Api.Logging;
using BaseAuth.Foundation.Api.OpenApi;
using BaseAuth.Foundation.Api.Versioning;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Infrastructure;
using BaseAuth.ServiceDefaults;

// Buoc build backend xuat ma loi, permission code, enum cho frontend (DT-I18N-03): Api.csproj chay host voi lenh nay sau khi build, khong khoi dong may chu.
if (args.Length == 2 && string.Equals(args[0], MaLoiQuyenHanGiaTriExporter.LenhXuat, StringComparison.Ordinal))
{
    _ = MaLoiQuyenHanGiaTriExporter.XuatRaTep(typeof(ApiEntryPoint).Assembly, args[1]);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// NK-11: Serilog la provider log duy nhat (JSON ra console, enricher ma tuong quan/chu the, che gia tri bi mat); muc log theo section Serilog cua appsettings.
builder.AddFoundationSerilog();

// KTB-HOST-01: pipeline HTTP dung chung (Foundation.Api): Options, JSON, ProblemDetails, exception handler, phien ban API, OpenAPI, rate limiting, timeout, ngu canh request HTTP.
builder.AddFoundation();

// KTB-HOST-01: ha tang dung chung (luu tru, outbox/inbox, migration luc khoi dong, health check PostgreSQL/Valkey cho /health/ready); TimeProvider dang ky o day.
builder.AddFoundationInfrastructure();

// ADR-BE-03: bo sinh ma Mediator doc cau hinh luc bien dich nen danh sach behavior phai la mang literal (khong dung bien/hang).
// Thu tu: ghi log ngoai cung, validation ben trong, roi toi handler (nghiem thu GD2-BB-02: request khong hop le khong toi handler).
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
});

var app = builder.Build();

// KTB-HOST-02: thu tu middleware (UseForwardedHeaders -> ... -> UseAuthorization -> dem than idempotency).
app.UseFoundation();

// KTB-HOST-01: nhom /api/v{version} cho Map<TenModule>Endpoints (GD3); chua co module nen chua co route nao duoi /api/.
_ = app.MapApiVersionGroup();

// API-20, BM-HDR-02: OpenAPI o Development/Staging (Staging yeu cau xac thuc), Scalar chi o Development; Production khong map nen tra 404. Chi Program.cs chon theo moi truong (BM-CHUNG-04).
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    _ = app.MapOpenApiDocument(yeuCauXacThuc: !app.Environment.IsDevelopment());
}

if (app.Environment.IsDevelopment())
{
    _ = app.MapScalarReference();
}

app.MapDefaultEndpoints();

app.Run();
