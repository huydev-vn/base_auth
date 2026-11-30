using BaseAuth.BuildingBlocks.Application;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Ngu canh request gia: gia tri cho truoc de kiem tra ban ghi kiem toan chup dung ma tuong quan, IP, user agent.</summary>
public sealed class NguCanhYeuCauGia : INguCanhYeuCau
{
    public string CorrelationId { get; set; } = "0193abcd-0000-7000-8000-000000000001";

    public string? DiaChiIp { get; set; } = "203.0.113.45";

    public string? UserAgent { get; set; } = "Mozilla/5.0 (kiem-thu)\u0007";
}
