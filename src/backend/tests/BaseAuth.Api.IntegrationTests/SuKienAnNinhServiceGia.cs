using System.Collections.Concurrent;
using BaseAuth.Foundation.Application.Security;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Cai dat gia port ghi su kien an ninh (KTB-GT-08) chi trong project test (NhatKy cai that o <c>GD3-NHATKY-01</c>): ghi nho su kien de test doc lai.</summary>
public sealed class SuKienAnNinhServiceGia : ISuKienAnNinhService
{
    public ConcurrentQueue<SuKienAnNinh> DanhSach { get; } = new();

    /// <summary>Mo phong port luon that bai (NK-06 muc 2: request thanh 500).</summary>
    public bool NemLoi { get; set; }

    public ValueTask TaoAsync(SuKienAnNinh suKien, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(suKien);
        if (NemLoi)
        {
            throw new InvalidOperationException("Port ghi su kien an ninh that bai co chu y.");
        }

        DanhSach.Enqueue(suKien);
        return ValueTask.CompletedTask;
    }
}
