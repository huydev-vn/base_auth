using Microsoft.AspNetCore.Authorization;

namespace BaseAuth.Foundation.Api.Authorization;

/// <summary>Yeu cau chu the co ma quyen han <see cref="MaQuyenHan"/> (permission code DT-QH-01); tao boi <see cref="QuyenHanPolicyProvider"/>, xu ly boi <see cref="QuyenHanHandler"/>.</summary>
public sealed class QuyenHanRequirement : IAuthorizationRequirement
{
    public QuyenHanRequirement(string maQuyenHan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maQuyenHan);
        MaQuyenHan = maQuyenHan;
    }

    public string MaQuyenHan { get; }
}
