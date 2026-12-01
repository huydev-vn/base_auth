using BaseAuth.Api;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Infrastructure;
using BaseAuth.Foundation.Infrastructure.Export;
using BaseAuth.ServiceDefaults;

// Buoc build backend xuat ma loi, permission code, enum cho frontend (DT-I18N-03): Api.csproj chay host voi lenh nay sau khi build, khong khoi dong may chu.
if (args.Length == 2 && string.Equals(args[0], MaLoiQuyenHanGiaTriExporter.LenhXuat, StringComparison.Ordinal))
{
    _ = MaLoiQuyenHanGiaTriExporter.XuatRaTep(typeof(ApiEntryPoint).Assembly, args[1]);
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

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

app.MapDefaultEndpoints();

app.Run();
