using BaseAuth.Api.IntegrationTests.Versioning;

namespace BaseAuth.Api.IntegrationTests.OpenApi;

/// <summary>Quy tac HTTP cho mot dong tu chuan (DT-API-02): phuong thuc, cac dang route cho phep, co doan hanh dong khong, chi tu phuc vu.</summary>
internal sealed record LuatDongTu(string PhuongThuc, DangRoute[] Dang, bool CoHanhDong, bool ChiCuaToi);
