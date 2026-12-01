namespace BaseAuth.Api.IntegrationTests.Versioning;

/// <summary>Dang cua phan con lai sau <c>/api/v{major}/{module}[/cua-toi]</c> (DT-API-01 dang 1 -> 7).</summary>
internal enum DangRoute
{
    KhaiNiem = 1,
    KhaiNiemHanhDong = 2,
    KhaiNiemId = 3,
    KhaiNiemIdHanhDong = 4,
    KhaiNiemChaCon = 5,
    KhaiNiemChaConId = 6,
    HanhDongCuaToi = 7,
}
