using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Infrastructure.Caching;

/// <summary>
/// Bo nho dem dung chung (KTB-BB-01, DT-KHAC-08): <see cref="HybridCache"/> (L1 trong bo nho, L2 phan tan) lam cache duy nhat cho module; L2 la Valkey qua
/// <c>Microsoft.Extensions.Caching.StackExchangeRedis</c> khi co chuoi ket noi <c>ConnectionStrings:valkey</c>, tien to khoa trien khai <see cref="TienToTrienKhai"/> (<c>InstanceName</c>).
/// Khoa tao qua <c>CacheKey.Tao</c>, xoa theo nhom bang tag <c>CacheKey.TaoTag</c> (<see cref="HybridCache.RemoveByTagAsync"/>). Chua cau hinh Valkey (Development, test) thi
/// chi con L1.
/// </summary>
public static class FoundationCachingExtensions
{
    /// <summary>Tien to khoa cache cua trien khai (<c>&lt;maduan&gt;:</c>, DT-KHAC-08), dat qua <c>InstanceName</c>.</summary>
    public const string TienToTrienKhai = "baseauth:";

    /// <summary>Dang ky <see cref="HybridCache"/> va bo nho dem phan tan Valkey (neu co chuoi ket noi).</summary>
    public static IServiceCollection AddFoundationCaching(this IServiceCollection services, IConfiguration cauHinh)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(cauHinh);

        var chuoiKetNoi = cauHinh.GetConnectionString(FoundationInfrastructureExtensions.TenChuoiKetNoiValkey);
        if (!string.IsNullOrWhiteSpace(chuoiKetNoi))
        {
            _ = services.AddStackExchangeRedisCache(tuyChon =>
            {
                tuyChon.Configuration = chuoiKetNoi;
                tuyChon.InstanceName = TienToTrienKhai;
            });
        }

        _ = services.AddHybridCache();
        return services;
    }
}
