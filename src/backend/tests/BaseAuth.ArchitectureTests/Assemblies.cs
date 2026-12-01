using System.Reflection;
using BaseAuth.Foundation.Api;
using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Infrastructure;

namespace BaseAuth.ArchitectureTests;

/// <summary>Assembly Foundation that (5 project), cho reflection va ArchUnitNET.</summary>
internal static class Assemblies
{
    /// <summary>Assembly thu vien module thu can de bien dich (Mediator, FluentValidation, EF Core, ASP.NET Core, Identity).</summary>
    public static IReadOnlyList<Assembly> ThamChieuModuleThu { get; } =
    [
        typeof(Mediator.ICommand<>).Assembly,
        typeof(FluentValidation.IValidator).Assembly,
        typeof(Microsoft.EntityFrameworkCore.DbContext).Assembly,
        typeof(Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions).Assembly,
        typeof(Microsoft.AspNetCore.Builder.WebApplication).Assembly,
        typeof(Microsoft.AspNetCore.Http.HttpContext).Assembly,
        typeof(Microsoft.AspNetCore.Routing.IEndpointRouteBuilder).Assembly,
        typeof(Microsoft.AspNetCore.Identity.IdentityUser).Assembly,
        typeof(Microsoft.Extensions.Hosting.IHost).Assembly,
        typeof(System.Security.Claims.ClaimsPrincipal).Assembly,
    ];

    public static IReadOnlyList<Assembly> Foundation { get; } =
    [
        typeof(IAggregateRoot).Assembly,
        typeof(IntegrationEvent).Assembly,
        typeof(CacheKey).Assembly,
        typeof(FoundationInfrastructureExtensions).Assembly,
        typeof(FoundationApiExtensions).Assembly,
    ];
}
