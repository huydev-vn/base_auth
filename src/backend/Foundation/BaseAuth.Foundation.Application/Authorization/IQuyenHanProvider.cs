using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Foundation.Application.Authorization;

/// <summary>
/// Port tra danh sach ma quyen han hieu luc cua chu the (KTB-GT-08). Dung mot module cai dat: PhanQuyen (<c>Infrastructure</c>). Ket qua cache
/// bang HybridCache voi khoa tao qua <see cref="CacheKey"/> cua PhanQuyen; dung boi <c>QuyenHanPolicyProvider</c>/handler
/// <c>QuyenHanRequirement</c> va <see cref="IChuTheHienTai.CoQuyenHan"/>.
/// </summary>
public interface IQuyenHanProvider
{
    /// <summary>Tap ma quyen han hieu luc cua chu the; rong neu khong co quyen nao (tu choi mac dinh).</summary>
    ValueTask<IReadOnlySet<string>> LayDanhSachMaQuyenHanAsync(Guid chuTheId, LoaiChuThe loaiChuThe, CancellationToken cancellationToken);
}
