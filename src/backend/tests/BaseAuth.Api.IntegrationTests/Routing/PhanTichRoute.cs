namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>Ket qua phan tich mot route <c>/api/</c> da dung DT-API-01: module (kebab), co <c>cua-toi</c> khong, cac dang co the, cac doan con lai.</summary>
internal sealed record PhanTichRoute(string ModuleKebab, bool CuaToi, IReadOnlyList<DangRoute> DangCoThe, IReadOnlyList<string> PhanConLai);
