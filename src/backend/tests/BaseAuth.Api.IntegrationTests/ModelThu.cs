using System.Collections.Concurrent;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Mo hinh thu cho test tich hop: aggregate root co du cot kiem toan, xoa mem, concurrency; entity con; domain event; integration event; bo dem handler.</summary>
public static class ModelThu
{
    public enum LoaiThu
    {
        Mot = 1,

        Hai = 2,
    }

    public readonly record struct VaiTroThuId(Guid GiaTri) : IIdKieuManh<VaiTroThuId>
    {
        public static VaiTroThuId Tao(Guid giaTri) => new(giaTri);
    }

    public readonly record struct QuyenThuId(Guid GiaTri) : IIdKieuManh<QuyenThuId>
    {
        public static QuyenThuId Tao(Guid giaTri) => new(giaTri);
    }

    public sealed record VaiTroThuDaTaoDomainEvent(Guid Id, DateTimeOffset ThoiDiemTao, VaiTroThuId VaiTroId) : DomainEvent(Id, ThoiDiemTao);

    public sealed record VaiTroThuDaDoiTenDomainEvent(Guid Id, DateTimeOffset ThoiDiemTao, VaiTroThuId VaiTroId) : DomainEvent(Id, ThoiDiemTao);

    public sealed record ThuDaXuLyIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId, string NoiDung)
        : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);

    /// <summary>Aggregate root thu: tao/cap nhat/xoa mem, concurrency <c>xmin</c>, du lieu ca nhan (email), bi mat (bam mat khau).</summary>
    public sealed class VaiTroThu : AggregateRoot<VaiTroThuId>, IKiemToanTao, IKiemToanCapNhat, IXoaMem, IConcurrencyToken
    {
        private readonly List<QuyenThu> _danhSachQuyen = [];

        private VaiTroThu(VaiTroThuId id)
            : base(id)
        {
        }

        public string Ma { get; private set; } = string.Empty;

        public string Ten { get; private set; } = string.Empty;

        public LoaiThu Loai { get; private set; }

        public LoaiThu? LoaiPhu { get; private set; }

        public string Email { get; private set; } = string.Empty;

        public string MatKhauHash { get; private set; } = string.Empty;

        public DateTimeOffset? HetHan { get; private set; }

        public DateTimeOffset ThoiDiemTao { get; private set; }

        public Guid TaoBoiId { get; private set; }

        public DateTimeOffset? ThoiDiemCapNhat { get; private set; }

        public Guid? CapNhatBoiId { get; private set; }

        public bool DaXoa { get; private set; }

        public DateTimeOffset? ThoiDiemXoa { get; private set; }

        public Guid? XoaBoiId { get; private set; }

        public uint ConcurrencyToken { get; private set; }

        public IReadOnlyCollection<QuyenThu> DanhSachQuyen => _danhSachQuyen;

        public static VaiTroThu Tao(DateTimeOffset thoiDiem, string ma, string ten, LoaiThu loai, string email, string matKhauHash)
        {
            var vaiTro = new VaiTroThu(IdKieuManh.TaoMoi<VaiTroThuId>(thoiDiem)) { Ma = ma, Ten = ten, Loai = loai, Email = email, MatKhauHash = matKhauHash };
            vaiTro.TaoDomainEvent(new VaiTroThuDaTaoDomainEvent(Guid.CreateVersion7(thoiDiem), thoiDiem, vaiTro.Id));
            return vaiTro;
        }

        public void DoiTen(string ten) => Ten = ten;

        /// <summary>Khoi phuc sau xoa mem (CSDL-07 muc 4): dua <c>da_xoa</c> ve false va xoa dau vet xoa.</summary>
        public void KhoiPhuc()
        {
            DaXoa = false;
            ThoiDiemXoa = null;
            XoaBoiId = null;
        }

        public void DatHetHan(DateTimeOffset? hetHan) => HetHan = hetHan;

        public void DatLoaiPhu(LoaiThu? loaiPhu) => LoaiPhu = loaiPhu;

        public void DoiMatKhauHash(string matKhauHash) => MatKhauHash = matKhauHash;

        public void PhatSuKienDoiTen(DateTimeOffset thoiDiem) => TaoDomainEvent(new VaiTroThuDaDoiTenDomainEvent(Guid.CreateVersion7(thoiDiem), thoiDiem, Id));

        public void GanQuyen(DateTimeOffset thoiDiem, string maQuyen) =>
            _danhSachQuyen.Add(new QuyenThu(IdKieuManh.TaoMoi<QuyenThuId>(thoiDiem), Id, maQuyen));
    }

    /// <summary>Entity con thu: co cot kiem toan tao/cap nhat, khong xoa mem, khong concurrency (CSDL-06, CSDL-08).</summary>
    public sealed class QuyenThu : Entity<QuyenThuId>, IKiemToanTao, IKiemToanCapNhat
    {
        internal QuyenThu(QuyenThuId id, VaiTroThuId vaiTroId, string ma)
            : base(id)
        {
            VaiTroId = vaiTroId;
            Ma = ma;
        }

        public VaiTroThuId VaiTroId { get; private set; }

        public string Ma { get; private set; } = string.Empty;

        public DateTimeOffset ThoiDiemTao { get; private set; }

        public Guid TaoBoiId { get; private set; }

        public DateTimeOffset? ThoiDiemCapNhat { get; private set; }

        public Guid? CapNhatBoiId { get; private set; }
    }

    /// <summary>Dong ghi nhan hieu ung cua handler integration event (bang ky thuat cua bai thu, loai tru kiem toan).</summary>
    public sealed class DongGhiNhanThu
    {
        public Guid Id { get; set; }

        public Guid SuKienId { get; set; }

        public string TenHandler { get; set; } = string.Empty;
    }

    /// <summary>Cau hinh va bo dem dung chung giua test va handler (singleton).</summary>
    public sealed class DieuKhienThu
    {
        public ConcurrentDictionary<string, int> SoLanGoi { get; } = new(StringComparer.Ordinal);

        /// <summary>So lan handler dau tien se nem loi truoc khi thanh cong.</summary>
        public int SoLanNemLoiTruocKhiThanhCong { get; set; }

        public bool DomainEventNemLoi { get; set; }

        public bool DomainEventVongLap { get; set; }

        /// <summary>Do tre that (dong ho he thong, khong qua <see cref="TimeProvider"/>) cua handler dau tien sau khi bao bat dau.</summary>
        public TimeSpan DoTreXuLy { get; set; }

        public TaskCompletionSource<bool>? ChoBatDau { get; set; }

        public TaskCompletionSource<bool>? ChoTiepTuc { get; set; }

        public int Dem(string khoa) => SoLanGoi.GetValueOrDefault(khoa);

        public int Tang(string khoa) => SoLanGoi.AddOrUpdate(khoa, 1, (_, cu) => cu + 1);
    }

    public sealed class VaiTroThuDaTaoHandler(TestDbContext db, DieuKhienThu dieuKhien, TimeProvider thoiGian) : IDomainEventConsumer<VaiTroThuDaTaoDomainEvent>
    {
        public async ValueTask Handle(VaiTroThuDaTaoDomainEvent suKien, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(suKien);

            _ = dieuKhien.Tang(nameof(VaiTroThuDaTaoDomainEvent));
            if (dieuKhien.DomainEventNemLoi)
            {
                throw new InvalidOperationException("Handler domain event that bai co chu y.");
            }

            var vaiTro = await db.DanhSachVaiTro.FindAsync([suKien.VaiTroId], cancellationToken).ConfigureAwait(false);
            vaiTro!.PhatSuKienDoiTen(thoiGian.GetUtcNow());
        }
    }

    public sealed class VaiTroThuDaDoiTenHandler(TestDbContext db, DieuKhienThu dieuKhien, TimeProvider thoiGian) : IDomainEventConsumer<VaiTroThuDaDoiTenDomainEvent>
    {
        public async ValueTask Handle(VaiTroThuDaDoiTenDomainEvent suKien, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(suKien);

            var soLan = dieuKhien.Tang(nameof(VaiTroThuDaDoiTenDomainEvent));
            var vaiTro = await db.DanhSachVaiTro.FindAsync([suKien.VaiTroId], cancellationToken).ConfigureAwait(false);
            vaiTro!.DoiTen($"Ten-qua-vong-{soLan}");
            if (dieuKhien.DomainEventVongLap)
            {
                vaiTro.PhatSuKienDoiTen(thoiGian.GetUtcNow());
            }
        }
    }

    public sealed class ThuDaXuLyHandler(TestDbContext db, DieuKhienThu dieuKhien, TimeProvider thoiGian) : IIntegrationEventConsumer<ThuDaXuLyIntegrationEvent>
    {
        public async ValueTask Handle(ThuDaXuLyIntegrationEvent suKien, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(suKien);

            var khoa = $"{nameof(ThuDaXuLyHandler)}:{suKien.Id}";
            var soLan = dieuKhien.Tang(khoa);
            if (dieuKhien.ChoBatDau is { } choBatDau)
            {
                _ = choBatDau.TrySetResult(true);
                if (dieuKhien.ChoTiepTuc is { } choTiepTuc)
                {
                    _ = await choTiepTuc.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
                }
            }

            if (dieuKhien.DoTreXuLy > TimeSpan.Zero)
            {
                await Task.Delay(dieuKhien.DoTreXuLy, cancellationToken).ConfigureAwait(false);
            }

            if (soLan <= dieuKhien.SoLanNemLoiTruocKhiThanhCong)
            {
                throw new InvalidOperationException($"Handler that bai co chu y lan {soLan}.");
            }

            db.Set<DongGhiNhanThu>().Add(new DongGhiNhanThu { Id = Guid.CreateVersion7(thoiGian.GetUtcNow()), SuKienId = suKien.Id, TenHandler = nameof(ThuDaXuLyHandler) });
            await ValueTask.CompletedTask.ConfigureAwait(false);
        }
    }

    public sealed class ThuDaXuLyHandlerHai(TestDbContext db, DieuKhienThu dieuKhien, TimeProvider thoiGian) : IIntegrationEventConsumer<ThuDaXuLyIntegrationEvent>
    {
        public ValueTask Handle(ThuDaXuLyIntegrationEvent suKien, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(suKien);

            _ = dieuKhien.Tang($"{nameof(ThuDaXuLyHandlerHai)}:{suKien.Id}");
            db.Set<DongGhiNhanThu>().Add(new DongGhiNhanThu { Id = Guid.CreateVersion7(thoiGian.GetUtcNow()), SuKienId = suKien.Id, TenHandler = nameof(ThuDaXuLyHandlerHai) });
            return ValueTask.CompletedTask;
        }
    }
}
