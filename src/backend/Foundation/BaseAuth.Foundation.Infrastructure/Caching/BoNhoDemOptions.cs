namespace BaseAuth.Foundation.Infrastructure.Caching;

/// <summary>Chuoi ket noi L2 (Valkey) cua <c>HybridCache</c> da doc luc dang ky, de <see cref="BoNhoDemOptionsValidator"/> kiem tra luc khoi dong (BM-CHUNG-03).</summary>
public sealed class BoNhoDemOptions
{
    /// <summary>Chuoi ket noi <c>ConnectionStrings:valkey</c>; <see langword="null"/> hoac rong la chua cau hinh.</summary>
    public string? ChuoiKetNoiValkey { get; set; }
}
