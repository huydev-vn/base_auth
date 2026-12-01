using System.Text.Json;

namespace BaseAuth.Api.IntegrationTests.OpenApi;

/// <summary>Mot thao tac cua tai lieu OpenAPI: duong dan, phuong thuc HTTP (chu hoa) va noi dung thao tac.</summary>
internal sealed record ThaoTacOpenApi(string DuongDan, string PhuongThuc, JsonElement ThaoTac);
