using System.Collections.Concurrent;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Cai dat gia port tra ma quyen han (KTB-GT-08) chi trong project test; PhanQuyen cai that o <c>GD3-PHANQUYEN-03</c>. Mac dinh moi chu the khong co quyen nao.</summary>
public sealed class QuyenHanProviderGia : IQuyenHanProvider
{
    private readonly ConcurrentDictionary<(Guid, LoaiChuThe), IReadOnlySet<string>> _quyenHan = new();

    public int SoLanGoi { get; private set; }

    /// <summary>Khi khac <see langword="null"/>, moi lan tra cuu nem exception nay (mo phong port loi).</summary>
    public Exception? LoiNem { get; set; }

    public void Dat(Guid chuTheId, LoaiChuThe loaiChuThe, params string[] maQuyenHan) =>
        _quyenHan[(chuTheId, loaiChuThe)] = new HashSet<string>(maQuyenHan, StringComparer.Ordinal);

    public ValueTask<IReadOnlySet<string>> LayDanhSachMaQuyenHanAsync(Guid chuTheId, LoaiChuThe loaiChuThe, CancellationToken cancellationToken)
    {
        SoLanGoi++;
        if (LoiNem is not null)
        {
            throw LoiNem;
        }

        return ValueTask.FromResult(_quyenHan.TryGetValue((chuTheId, loaiChuThe), out var tap) ? tap : new HashSet<string>(StringComparer.Ordinal));
    }
}
