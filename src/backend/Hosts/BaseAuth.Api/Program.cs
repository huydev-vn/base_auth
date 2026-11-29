using BaseAuth.BuildingBlocks.Application;
using BaseAuth.ServiceDefaults;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.TryAddSingleton(TimeProvider.System);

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
