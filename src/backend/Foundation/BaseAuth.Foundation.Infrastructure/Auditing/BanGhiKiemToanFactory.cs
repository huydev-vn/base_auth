using System.Text.Json;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Idempotency;
using BaseAuth.Foundation.Infrastructure.Inbox;
using BaseAuth.Foundation.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BaseAuth.Foundation.Infrastructure.Auditing;

/// <summary>
/// Bo tao ban ghi kiem toan tu change tracker (NK-07, NK-08): moi entity thay doi trong mot lan luu sinh mot ban ghi.
/// Them: moi thuoc tinh duoc kiem toan o <c>GiaTriMoi</c>; cap nhat: chi thuoc tinh da doi; xoa mem va khoi phuc: <c>{"daXoa":...}</c>; xoa vat ly: moi thuoc tinh o
/// <c>GiaTriCu</c>. Thuoc tinh du lieu ca nhan ghi o dang da che (<c>UseMasking</c>); thuoc tinh bi mat bo han khoa (<c>UseBiMat</c> hoac ten theo NK-13).
/// Bo qua cot kiem toan chuan, <c>xmin</c>, cot Identity <c>security_stamp</c>, <c>concurrency_stamp</c>, <c>access_failed_count</c>, <c>lockout_end</c> (NK-07).
/// </summary>
public static class BanGhiKiemToanFactory
{
    private static readonly HashSet<string> TenCotBoQua = new(StringComparer.Ordinal)
    {
        nameof(IKiemToanTao.ThoiDiemTao),
        nameof(IKiemToanTao.TaoBoiId),
        nameof(IKiemToanCapNhat.ThoiDiemCapNhat),
        nameof(IKiemToanCapNhat.CapNhatBoiId),
        nameof(IXoaMem.ThoiDiemXoa),
        nameof(IXoaMem.XoaBoiId),
        nameof(IConcurrencyToken.ConcurrencyToken),
        "SecurityStamp",
        "ConcurrencyStamp",
        "AccessFailedCount",
        "LockoutEnd",
    };

    private static readonly string[] TuKhoaDanhDauBiMat =
    [
        "matkhau", "password", "passwd", "hash", "totp", "recoverycode", "secret", "apikey", "privatekey",
    ];

    private static readonly string[] TuDonBiMat = ["token", "otp", "cookie", "key"];

    /// <summary>Tao danh sach ban ghi kiem toan theo thu tu duyet cua <paramref name="danhSachEntry"/>; entity bi loai tru va thay doi chi gom cot bo qua khong sinh ban ghi.</summary>
    public static IReadOnlyList<BanGhiKiemToan> Tao(IEnumerable<EntityEntry> danhSachEntry, BoiCanhKiemToan boiCanh)
    {
        ArgumentNullException.ThrowIfNull(boiCanh);
        return Tao(danhSachEntry, () => boiCanh);
    }

    /// <summary>
    /// Nhu <see cref="Tao(IEnumerable{EntityEntry}, BoiCanhKiemToan)"/> nhung chi goi <paramref name="layBoiCanh"/> (doc chu the, ngu canh) khi co it nhat mot entity
    /// can kiem toan, de luu chi gom bang ky thuat khong doi hoi chu the.
    /// </summary>
    public static IReadOnlyList<BanGhiKiemToan> Tao(IEnumerable<EntityEntry> danhSachEntry, Func<BoiCanhKiemToan> layBoiCanh)
    {
        ArgumentNullException.ThrowIfNull(danhSachEntry);
        ArgumentNullException.ThrowIfNull(layBoiCanh);

        var canKiemToan = danhSachEntry
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && !LaLoaiTru(e.Metadata))
            .ToList();
        if (canKiemToan.Count == 0)
        {
            return [];
        }

        var boiCanh = layBoiCanh();
        var ketQua = new List<BanGhiKiemToan>();
        foreach (var entry in canKiemToan)
        {
            var banGhi = entry.State switch
            {
                EntityState.Added => TaoKhiThem(entry, boiCanh),
                EntityState.Deleted => TaoKhiXoaVatLy(entry, boiCanh),
                _ => TaoKhiCapNhat(entry, boiCanh),
            };

            if (banGhi is not null)
            {
                ketQua.Add(banGhi);
            }
        }

        return ketQua;
    }

    /// <summary>Thuoc tinh co ten thuoc nhom bi mat theo NK-13 (khong phan biet hoa thuong; tu doc lap tach theo chu hoa).</summary>
    public static bool LaTenBiMat(string tenThuocTinh)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tenThuocTinh);

        if (TuKhoaDanhDauBiMat.Any(tuKhoa => tenThuocTinh.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        var tuDon = TachTu(tenThuocTinh);
        return TuDonBiMat.Any(tu => tuDon.Contains(tu, StringComparer.OrdinalIgnoreCase));
    }

    private static BanGhiKiemToan? TaoKhiThem(EntityEntry entry, BoiCanhKiemToan boiCanh)
    {
        var moi = LayThuocTinh(entry, chiThuocTinhDoi: false, dungGiaTriGoc: false);
        return TaoBanGhi(entry, boiCanh, boiCanh.HanhDongLenh ?? "Tao", cu: null, moi: JsonChuanHoaWriter.Viet(moi));
    }

    private static BanGhiKiemToan? TaoKhiXoaVatLy(EntityEntry entry, BoiCanhKiemToan boiCanh)
    {
        var cu = LayThuocTinh(entry, chiThuocTinhDoi: false, dungGiaTriGoc: true);
        return TaoBanGhi(entry, boiCanh, boiCanh.HanhDongLenh ?? "Xoa", cu: JsonChuanHoaWriter.Viet(cu), moi: null);
    }

    private static BanGhiKiemToan? TaoKhiCapNhat(EntityEntry entry, BoiCanhKiemToan boiCanh)
    {
        if (entry.Entity is IXoaMem && entry.Metadata.FindProperty(nameof(IXoaMem.DaXoa)) is not null)
        {
            var daXoa = entry.Property(nameof(IXoaMem.DaXoa));
            if (daXoa.IsModified && !Equals(daXoa.OriginalValue, daXoa.CurrentValue))
            {
                return (bool)daXoa.CurrentValue! ? TaoKhiXoaMem(entry, boiCanh) : TaoKhiKhoiPhuc(entry, boiCanh);
            }
        }

        var cu = LayThuocTinh(entry, chiThuocTinhDoi: true, dungGiaTriGoc: true);
        if (cu.Count == 0)
        {
            return null;
        }

        var moi = LayThuocTinh(entry, chiThuocTinhDoi: true, dungGiaTriGoc: false);
        return TaoBanGhi(entry, boiCanh, boiCanh.HanhDongLenh ?? "CapNhat", JsonChuanHoaWriter.Viet(cu), JsonChuanHoaWriter.Viet(moi));
    }

    private static BanGhiKiemToan? TaoKhiXoaMem(EntityEntry entry, BoiCanhKiemToan boiCanh)
    {
        var cu = LayThuocTinh(entry, chiThuocTinhDoi: false, dungGiaTriGoc: true);
        var moi = JsonChuanHoaWriter.Viet([new KeyValuePair<string, object?>("daXoa", true)]);
        return TaoBanGhi(entry, boiCanh, boiCanh.HanhDongLenh ?? "Xoa", JsonChuanHoaWriter.Viet(cu), moi);
    }

    private static BanGhiKiemToan? TaoKhiKhoiPhuc(EntityEntry entry, BoiCanhKiemToan boiCanh)
    {
        var cu = JsonChuanHoaWriter.Viet([new KeyValuePair<string, object?>("daXoa", true)]);
        var moi = JsonChuanHoaWriter.Viet([new KeyValuePair<string, object?>("daXoa", false)]);
        return TaoBanGhi(entry, boiCanh, boiCanh.HanhDongLenh ?? "KhoiPhuc", cu, moi);
    }

    private static BanGhiKiemToan TaoBanGhi(EntityEntry entry, BoiCanhKiemToan boiCanh, string hanhDong, string? cu, string? moi)
    {
        var doiTuongId = LayDoiTuongId(entry);
        return new BanGhiKiemToan
        {
            Id = Guid.CreateVersion7(boiCanh.ThoiDiem),
            ThoiDiemTao = boiCanh.ThoiDiem,
            ChuTheId = boiCanh.ChuTheId,
            LoaiChuThe = boiCanh.LoaiChuThe,
            CorrelationId = boiCanh.CorrelationId,
            DiaChiIp = boiCanh.DiaChiIp,
            UserAgent = boiCanh.UserAgent,
            HanhDong = hanhDong,
            LoaiDoiTuong = doiTuongId is null ? null : entry.Metadata.ClrType.Name,
            DoiTuongId = doiTuongId,
            GiaTriCu = cu,
            GiaTriMoi = moi,
            KetQua = KetQuaKiemToan.ThanhCong,
        };
    }

    private static List<KeyValuePair<string, object?>> LayThuocTinh(EntityEntry entry, bool chiThuocTinhDoi, bool dungGiaTriGoc)
    {
        var ketQua = new List<KeyValuePair<string, object?>>();
        foreach (var thuocTinh in entry.Properties)
        {
            var sieuDuLieu = thuocTinh.Metadata;
            if (sieuDuLieu.IsShadowProperty() || sieuDuLieu.IsPrimaryKey() || TenCotBoQua.Contains(sieuDuLieu.Name) || LaBiMat(sieuDuLieu))
            {
                continue;
            }

            if (chiThuocTinhDoi && (!thuocTinh.IsModified || Equals(thuocTinh.OriginalValue, thuocTinh.CurrentValue)))
            {
                continue;
            }

            var giaTri = dungGiaTriGoc && entry.State != EntityState.Added ? thuocTinh.OriginalValue : thuocTinh.CurrentValue;
            ketQua.Add(new KeyValuePair<string, object?>(JsonNamingPolicy.CamelCase.ConvertName(sieuDuLieu.Name), CheNeuCan(sieuDuLieu, giaTri)));
        }

        return ketQua;
    }

    private static object? CheNeuCan(IProperty thuocTinh, object? giaTri)
    {
        if (giaTri is null || thuocTinh.FindAnnotation(KiemToanAnnotations.Masking)?.Value is not QuyTacChe quyTac)
        {
            return giaTri;
        }

        var chuoi = giaTri switch
        {
            DateOnly ngay => ngay.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            _ => Convert.ToString(giaTri, System.Globalization.CultureInfo.InvariantCulture),
        };
        return Masking.Che(chuoi, quyTac);
    }

    private static bool LaBiMat(IProperty thuocTinh) =>
        thuocTinh.FindAnnotation(KiemToanAnnotations.BiMat)?.Value is true || LaTenBiMat(thuocTinh.Name);

    private static bool LaLoaiTru(IEntityType loaiEntity) =>
        loaiEntity.ClrType == typeof(OutboxEntry)
        || loaiEntity.ClrType == typeof(InboxEntry)
        || loaiEntity.ClrType == typeof(IdempotencyEntry)
        || loaiEntity.FindAnnotation(KiemToanAnnotations.LoaiTru)?.Value is true;

    private static Guid? LayDoiTuongId(EntityEntry entry)
    {
        var khoa = entry.Metadata.FindPrimaryKey();
        if (khoa is null || khoa.Properties.Count != 1)
        {
            return null;
        }

        return entry.Property(khoa.Properties[0].Name).CurrentValue switch
        {
            IIdKieuManh id => id.GiaTri,
            Guid guid => guid,
            _ => null,
        };
    }

    private static List<string> TachTu(string ten)
    {
        var tu = new List<string>();
        var batDau = 0;
        for (var i = 1; i < ten.Length; i++)
        {
            if (char.IsUpper(ten[i]) && !char.IsUpper(ten[i - 1]))
            {
                tu.Add(ten[batDau..i]);
                batDau = i;
            }
        }

        tu.Add(ten[batDau..]);
        return tu;
    }
}
