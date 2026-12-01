namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Mot quy tac cua tai lieu: danh sach test that (<c>Lop.PhuongThuc</c>, kiem bang reflection la <c>[Fact]</c>/<c>[Theory]</c>) va phan chua phu (neu co).
/// <paramref name="PhanChuaPhu"/> phai neu ma <c>CH-nn</c> hoac goi so huu (<c>GDn-...</c>); quy tac khong co test nao thi toan bo la phan chua phu.
/// </summary>
internal sealed record QuyTac(string[] Test, string? PhanChuaPhu = null);
