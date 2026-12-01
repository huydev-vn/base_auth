namespace BaseAuth.Foundation.Application.Querying;

/// <summary>Mot tieu chi sap xep (API-09): ten truong camelCase va huong. <c>-truong</c> la giam dan.</summary>
/// <param name="Truong">Ten truong camelCase thuoc danh sach cho phep cua slice.</param>
/// <param name="Giam"><see langword="true"/> khi giam dan.</param>
public sealed record TieuChiSapXep(string Truong, bool Giam);
