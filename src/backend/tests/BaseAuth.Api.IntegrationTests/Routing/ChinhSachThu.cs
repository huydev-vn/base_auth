using Microsoft.AspNetCore.Authorization;

namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>Mot <see cref="IAuthorizeData"/> (<c>RequireAuthorization(...)</c> / <c>[Authorize]</c>): ten policy (rong neu chi can xac thuc) va cac vai tro (cam, API-12).</summary>
internal sealed record ChinhSachThu(string? Policy, string? Roles);
