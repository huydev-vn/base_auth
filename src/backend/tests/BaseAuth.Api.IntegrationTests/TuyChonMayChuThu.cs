using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Tuy chon dung may chu HTTP thu: moi truong, cau hinh, chuoi ket noi PostgreSQL (co thi dang ky ha tang that), dia chi ket noi gia lap, endpoint them.</summary>
public sealed class TuyChonMayChuThu
{
    public string MoiTruong { get; set; } = "Production";

    public IDictionary<string, string?> CauHinh { get; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Co gia tri thi dang ky <c>AddFoundationInfrastructure</c> va <c>TestDbContext</c> tren co so du lieu nay.</summary>
    public string? ChuoiKetNoiCsdl { get; set; }

    /// <summary>Dia chi ket noi (<c>RemoteIpAddress</c>) mac dinh gia lap truoc <c>UseForwardedHeaders</c>; header <c>X-Thu-Remote-Ip</c> cua request ghi de.</summary>
    public IPAddress? DiaChiKetNoi { get; set; }

    /// <summary>Dung Kestrel that tren cong ngau nhien (kiem gioi han than 413) thay cho TestServer.</summary>
    public bool DungKestrel { get; set; }

    /// <summary>Map <c>/openapi/v1.json</c> an danh (nhu Development) de kiem noi dung tai lieu OpenAPI cua endpoint thu.</summary>
    public bool MapTaiLieuOpenApi { get; set; }

    public Action<WebApplicationBuilder>? TuyChinhDichVu { get; set; }

    public Action<RouteGroupBuilder>? MapThem { get; set; }
}
