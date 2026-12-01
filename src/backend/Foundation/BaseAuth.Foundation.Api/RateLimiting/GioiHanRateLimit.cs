namespace BaseAuth.Foundation.Api.RateLimiting;

/// <summary>Mot gioi han cua so co dinh: toi da <see cref="SoYeuCauToiDa"/> request trong <see cref="CuaSoGiay"/> giay moi phan vung.</summary>
public sealed class GioiHanRateLimit
{
    public int SoYeuCauToiDa { get; set; }

    public int CuaSoGiay { get; set; }

    public static GioiHanRateLimit Tao(int soYeuCauToiDa, int cuaSoGiay) => new() { SoYeuCauToiDa = soYeuCauToiDa, CuaSoGiay = cuaSoGiay };
}
