using BaseAuth.Foundation.Application.Concurrency;
using Microsoft.EntityFrameworkCore;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Nhan dien <see cref="DbUpdateConcurrencyException"/> (token dong thoi <c>xmin</c> khong khop trong <c>UPDATE</c>, API-15) thanh
/// <see cref="LoaiLoiHeThong.ConcurrencyTokenXungDot"/> de tang HTTP tra <c>412</c>. Duyet ca exception ben trong (KTB-LOI-02).
/// </summary>
public sealed class EfCoreNhanDienLoiHeThong : INhanDienLoiHeThong
{
    public LoaiLoiHeThong? NhanDien(Exception loi)
    {
        ArgumentNullException.ThrowIfNull(loi);

        for (var hienTai = loi; hienTai is not null; hienTai = hienTai.InnerException)
        {
            if (hienTai is DbUpdateConcurrencyException)
            {
                return LoaiLoiHeThong.ConcurrencyTokenXungDot;
            }
        }

        return null;
    }
}
