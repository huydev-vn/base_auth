using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure.Migrations;
using BaseAuth.Foundation.Infrastructure.Outbox;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Npgsql;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-03</c> (b)..(e): dich vu phat outbox, lop boc inbox tren PostgreSQL that (KTB-OB-01..05). (a) cung commit/rollback nam o
/// <see cref="SaveChangesInterceptorTests"/>.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class OutboxInboxTests(PostgreSqlFixture postgres)
{
    private static readonly string TenKieuSuKien = typeof(ModelThu.ThuDaXuLyIntegrationEvent).FullName!;

    private static ModuleDbContextRegistration LayModule(MoiTruongThu moiTruong) =>
        moiTruong.Dich.GetServices<ModuleDbContextRegistration>().Single();

    private static OutboxProcessor LayBoXuLy(MoiTruongThu moiTruong) => moiTruong.Dich.GetRequiredService<OutboxProcessor>();

    private static async Task<List<Guid>> GuiSuKienAsync(MoiTruongThu moiTruong, int soLuong)
    {
        var ct = TestContext.Current.CancellationToken;
        var danhSachId = new List<Guid>();
        using var scope = moiTruong.TaoScope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var outbox = scope.ServiceProvider.GetRequiredService<IOutboxService>();
        for (var i = 0; i < soLuong; i++)
        {
            var id = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow());
            danhSachId.Add(id);
            outbox.Gui(new ModelThu.ThuDaXuLyIntegrationEvent(id, moiTruong.DongHo.GetUtcNow(), $"corr-{i}", $"noi dung {i}"));
        }

        _ = await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return danhSachId;
    }

    private static Task<int> DemAsync(string chuoi, string cauLenh) => PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, cauLenh);

    [Fact]
    public async Task Phat_KhiTienTrinhDungSauKhiLuuOutboxRoiKhoiDongLai_BanSaoMoiVanPhatDungMotLanMoiHandler()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        List<Guid> danhSachId;
        using (var truocKhiDung = MoiTruongThu.Tao(chuoi))
        {
            danhSachId = await GuiSuKienAsync(truocKhiDung, 1).ConfigureAwait(true);
        }

        using var sauKhoiDong = MoiTruongThu.Tao(chuoi);
        var soXuLy = await LayBoXuLy(sauKhoiDong).QuetMotLanAsync(LayModule(sauKhoiDong), ct).ConfigureAwait(true);

        soXuLy.ShouldBe(1);
        sauKhoiDong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandler)}:{danhSachId[0]}").ShouldBe(1);
        sauKhoiDong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandlerHai)}:{danhSachId[0]}").ShouldBe(1);
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{danhSachId[0]}' AND thoi_diem_xu_ly_xong IS NOT NULL AND ma_lan_thue IS NULL AND thoi_diem_het_han_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(2);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(2);
    }

    [Fact]
    public async Task Phat_KhiHaiBanSaoChayDongThoiTrenCungCsdl_MoiEventMoiHandlerDungMotLan()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var dongHo = new DongHoGia(MoiTruongThu.ThoiDiemBatDau);
        void NhoLo(IServiceCollection dichVu) => dichVu.Configure<OutboxOptions>(o => o.SoBanGhiMoiLo = 3);
        using var banSaoMot = MoiTruongThu.Tao(chuoi, dongHo, NhoLo);
        using var banSaoHai = MoiTruongThu.Tao(chuoi, dongHo, NhoLo);
        const int soSuKien = 30;
        var danhSachId = await GuiSuKienAsync(banSaoMot, soSuKien).ConfigureAwait(true);

        async Task ChayDenKhiHetAsync(MoiTruongThu banSao)
        {
            var ct = TestContext.Current.CancellationToken;
            while (await LayBoXuLy(banSao).QuetMotLanAsync(LayModule(banSao), ct).ConfigureAwait(false) > 0)
            {
            }
        }

        await Task.WhenAll(Task.Run(() => ChayDenKhiHetAsync(banSaoMot), TestContext.Current.CancellationToken), Task.Run(() => ChayDenKhiHetAsync(banSaoHai), TestContext.Current.CancellationToken)).ConfigureAwait(true);

        foreach (var id in danhSachId)
        {
            foreach (var tenHandler in new[] { nameof(ModelThu.ThuDaXuLyHandler), nameof(ModelThu.ThuDaXuLyHandlerHai) })
            {
                var tong = banSaoMot.DieuKhien.Dem($"{tenHandler}:{id}") + banSaoHai.DieuKhien.Dem($"{tenHandler}:{id}");
                tong.ShouldBe(1, $"{tenHandler} cho event {id}");
            }
        }

        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.outbox WHERE thoi_diem_xu_ly_xong IS NOT NULL").ConfigureAwait(true)).ShouldBe(soSuKien);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(soSuKien * 2);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(soSuKien * 2);
    }

    [Fact]
    public async Task Phat_KhiMotDongDangBiKhoaBoiGiaoDichKhac_ThueLoBoQuaDongDoVaKhongCho()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var danhSachId = await GuiSuKienAsync(moiTruong, 3).ConfigureAwait(true);
        var idBiKhoa = danhSachId[0];

        await using var ketNoi = new NpgsqlConnection(chuoi);
        await ketNoi.OpenAsync(ct).ConfigureAwait(true);
        await using var giaoDichGiu = await ketNoi.BeginTransactionAsync(ct).ConfigureAwait(true);
        await using (var lenhKhoa = new NpgsqlCommand($"SELECT id FROM kiem_thu.outbox WHERE id = '{idBiKhoa}' FOR UPDATE", ketNoi, giaoDichGiu))
        {
            _ = await lenhKhoa.ExecuteScalarAsync(ct).ConfigureAwait(true);
        }

        var soXuLy = await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);

        soXuLy.ShouldBe(2, "Dong dang bi khoa phai bi bo qua (SKIP LOCKED), khong cho khoa.");
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{idBiKhoa}' AND thoi_diem_xu_ly_xong IS NULL AND ma_lan_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        moiTruong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandler)}:{idBiKhoa}").ShouldBe(0);

        await giaoDichGiu.CommitAsync(ct).ConfigureAwait(true);
        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(1, "Het khoa thi dong con lai duoc thue va xu ly.");
        moiTruong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandler)}:{idBiKhoa}").ShouldBe(1);
    }

    [Fact]
    public async Task Phat_KhiGiaoLaiCungEventChoCungHandler_ChiXuLyMotLanNhoInbox()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        _ = await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true);

        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, $"UPDATE kiem_thu.outbox SET thoi_diem_xu_ly_xong = NULL WHERE id = '{id}'").ConfigureAwait(true);
        var soXuLyLanHai = await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true);

        soXuLyLanHai.ShouldBe(1);
        moiTruong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandler)}:{id}").ShouldBe(1, "Handler khong duoc chay lai khi inbox da co cap (event, handler).");
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(2);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(2);
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NOT NULL").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task Phat_KhiHandlerThatBaiHaiLanRoiThanhCong_SoLanThuLaiBangHaiVaTuanThuBackoff()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        moiTruong.DieuKhien.SoLanNemLoiTruocKhiThanhCong = 2;
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        var boXuLy = LayBoXuLy(moiTruong);
        var module = LayModule(moiTruong);

        (await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, $"SELECT so_lan_thu_lai FROM kiem_thu.outbox WHERE id = '{id}'").ConfigureAwait(true)).ShouldBe(1);
        (await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true)).ShouldBe(0);

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(2));
        (await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, $"SELECT so_lan_thu_lai FROM kiem_thu.outbox WHERE id = '{id}'").ConfigureAwait(true)).ShouldBe(2);

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(3));
        (await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true)).ShouldBe(0, "Truoc thoi diem thu lai tiep theo (backoff 4 giay) ban ghi khong duoc chon.");

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(1));
        (await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true)).ShouldBe(1);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND so_lan_thu_lai = 2 AND thoi_diem_xu_ly_xong IS NOT NULL AND loi IS NULL").ConfigureAwait(true)).ShouldBe(1);
        moiTruong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandler)}:{id}").ShouldBe(3);
        moiTruong.DieuKhien.Dem($"{nameof(ModelThu.ThuDaXuLyHandlerHai)}:{id}").ShouldBe(1, "Handler da thanh cong o lan dau khong chay lai (inbox).");
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(2);
    }

    [Fact]
    public async Task Phat_KhiDatNguongThuLai_BanGhiGiuLaiKhongConDuocChonVaGhiLoiDaChe()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi, tuyChinh: dichVu => dichVu.Configure<OutboxOptions>(o => o.NguongThuLai = 2));
        moiTruong.DieuKhien.SoLanNemLoiTruocKhiThanhCong = 100;
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        var boXuLy = LayBoXuLy(moiTruong);
        var module = LayModule(moiTruong);

        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);
        moiTruong.DongHo.Tien(TimeSpan.FromHours(1));
        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);
        moiTruong.DongHo.Tien(TimeSpan.FromHours(1));
        var lanBa = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);

        lanBa.ShouldBe(0);
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND so_lan_thu_lai = 2 AND thoi_diem_xu_ly_xong IS NULL").ConfigureAwait(true)).ShouldBe(1);
        var loi = await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, $"SELECT loi FROM kiem_thu.outbox WHERE id = '{id}'").ConfigureAwait(true);
        loi.ShouldNotBeNull().ShouldContain(nameof(InvalidOperationException));
        loi.ShouldNotContain("co chu y", Case.Insensitive, "Chi ghi ten kieu exception, khong ghi thong diep co the chua du lieu (NK-13).");
    }

    [Fact]
    public async Task Phat_KhiBanSaoThueRoiDungQuaHanThue_BanSaoKhacXuLyVaKetQuaCuaBanSaoCuKhongTacDong()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var dongHo = new DongHoGia(MoiTruongThu.ThoiDiemBatDau);
        using var banSaoCu = MoiTruongThu.Tao(chuoi, dongHo);
        using var banSaoMoi = MoiTruongThu.Tao(chuoi, dongHo);
        var id = (await GuiSuKienAsync(banSaoCu, 1).ConfigureAwait(true))[0];
        banSaoCu.DieuKhien.ChoBatDau = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        banSaoCu.DieuKhien.ChoTiepTuc = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var xuLyCu = Task.Run(async () => await LayBoXuLy(banSaoCu).QuetMotLanAsync(LayModule(banSaoCu), ct).ConfigureAwait(false), ct);
        _ = await banSaoCu.DieuKhien.ChoBatDau.Task.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND ma_lan_thue IS NOT NULL").ConfigureAwait(true)).ShouldBe(1);

        (await LayBoXuLy(banSaoMoi).QuetMotLanAsync(LayModule(banSaoMoi), ct).ConfigureAwait(true)).ShouldBe(0, "Con trong han thue T: ban sao khac khong duoc chon ban ghi.");
        dongHo.Tien(TimeSpan.FromSeconds(new OutboxOptions().ThoiGianThueGiay + 1));
        (await LayBoXuLy(banSaoMoi).QuetMotLanAsync(LayModule(banSaoMoi), ct).ConfigureAwait(true)).ShouldBe(1, "Het han thue: ban sao khac lay lai lo.");

        banSaoCu.DieuKhien.ChoTiepTuc.SetResult(true);
        (await xuLyCu.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true)).ShouldBe(1);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NOT NULL AND ma_lan_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(2);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(2, "Hieu ung nghiep vu chi mot lan du handler cua ban sao cu da chay (inbox).");
    }

    [Fact]
    public async Task Phat_KhiEventKhongCoHandlerDangKy_DanhDauXongKhongLoi()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using (var scope = moiTruong.TaoScopeNguoiDung(new Guid("0193abcd-0000-7000-8000-0000000000a1")))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-kiem-toan", "Kiem toan", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        var tenKieuKiemToan = typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName;
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieuKiemToan}' AND thoi_diem_xu_ly_xong IS NULL").ConfigureAwait(true)).ShouldBe(1);

        _ = await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieuKiemToan}' AND thoi_diem_xu_ly_xong IS NOT NULL AND so_lan_thu_lai = 0").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task DichVuNen_KhiChayVoiHostedService_PhatEventDangChoVaDungDuocKhiHuy()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi, tuyChinh: dichVu => dichVu.Configure<OutboxOptions>(o => o.ChuKyQuetGiay = 1));
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        moiTruong.Dich.GetRequiredService<ModuleMigrationState>().DanhDauSanSang();
        var dichVuNen = moiTruong.Dich.GetServices<IHostedService>().OfType<OutboxPublisherService>().Single();

        await dichVuNen.StartAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        var xong = false;
        for (var lan = 0; lan < 100 && !xong; lan++)
        {
            xong = await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NOT NULL").ConfigureAwait(true) == 1;
            await Task.Delay(TimeSpan.FromMilliseconds(200), TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        await dichVuNen.StopAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        xong.ShouldBeTrue("Dich vu nen phai phat event trong vong 20 giay.");
    }

    [Fact]
    public async Task Phat_KhiTenKieuKhongNhanDienDuoc_TinhLaThatBaiVaThuLaiKhongDanhDauXong()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, $"UPDATE kiem_thu.outbox SET ten_kieu = 'Ten.Kieu.Da.Doi.Hoac.Xoa' WHERE id = '{id}'").ConfigureAwait(true);

        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(1);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NULL AND so_lan_thu_lai = 1 AND loi = 'KieuEventKhongNhanDien' AND ma_lan_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(0);

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(2));
        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(1, "Sau backoff ban ghi duoc thu lai (de ban sao co ma moi phat duoc khi trien khai cuon chieu).");
        (await DemAsync(chuoi, $"SELECT so_lan_thu_lai FROM kiem_thu.outbox WHERE id = '{id}'").ConfigureAwait(true)).ShouldBe(2);
    }

    [Fact]
    public async Task Phat_KhiNoiDungJsonNull_BanGhiThatBaiTheoTungDongVaKhongKetCaLo()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var danhSachId = await GuiSuKienAsync(moiTruong, 2).ConfigureAwait(true);
        var hong = danhSachId.Min();
        var tot = danhSachId.Max();
        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, $"UPDATE kiem_thu.outbox SET noi_dung = 'null' WHERE id = '{hong}'").ConfigureAwait(true);

        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(2);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{hong}' AND thoi_diem_xu_ly_xong IS NULL AND so_lan_thu_lai = 1 AND loi LIKE '%NoiDungRong' AND ma_lan_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{tot}' AND thoi_diem_xu_ly_xong IS NOT NULL").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task Phat_KhiBanSaoBiHuyGiuaChungSauKhiThueLo_LoDuocBanSaoKhacPhatDungMotLanSauHanThue()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        moiTruong.DieuKhien.ChoBatDau = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        moiTruong.DieuKhien.ChoTiepTuc = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var huy = CancellationTokenSource.CreateLinkedTokenSource(ct);

        var xuLyDau = Task.Run(async () => await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), huy.Token).ConfigureAwait(false), ct);
        _ = await moiTruong.DieuKhien.ChoBatDau.Task.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);
        await huy.CancelAsync().ConfigureAwait(true);
        var biHuy = false;
        try
        {
            _ = await xuLyDau.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            biHuy = true;
        }

        biHuy.ShouldBeTrue("Host dung: huy phai lan ra ngoai, khong bi coi la loi handler.");
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NULL AND ma_lan_thue IS NOT NULL AND so_lan_thu_lai = 0").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(0);

        moiTruong.DieuKhien.ChoBatDau = null;
        moiTruong.DieuKhien.ChoTiepTuc = null;
        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(0, "Con trong han thue T cua lan bi huy.");
        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(new OutboxOptions().ThoiGianThueGiay + 1));
        (await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(true)).ShouldBe(1);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NOT NULL AND ma_lan_thue IS NULL AND so_lan_thu_lai = 0").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(2);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.ghi_nhan_thu").ConfigureAwait(true)).ShouldBe(2, "Hieu ung nghiep vu dung mot lan du handler da chay hai lan.");
    }

    [Fact]
    [Trait("Toc do", "Cham")]
    public async Task Phat_KhiHandlerChayHonSauMuoiGiayDongHoThat_VanDanhDauXongKhongLoiKetNoiVaKhongGiuKhoaModulePhat()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var id = (await GuiSuKienAsync(moiTruong, 1).ConfigureAwait(true))[0];
        moiTruong.DieuKhien.DoTreXuLy = TimeSpan.FromSeconds(62);
        moiTruong.DieuKhien.ChoBatDau = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var xuLy = Task.Run(async () => await LayBoXuLy(moiTruong).QuetMotLanAsync(LayModule(moiTruong), ct).ConfigureAwait(false), ct);
        _ = await moiTruong.DieuKhien.ChoBatDau.Task.WaitAsync(TimeSpan.FromSeconds(30), ct).ConfigureAwait(true);

        // Trong luc handler dang cho: dong outbox cua module phat khong bi khoa va khong co phien nao treo giao dich tren outbox (lo da commit ngay luc thue).
        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, $"SELECT id FROM kiem_thu.outbox WHERE id = '{id}' FOR UPDATE NOWAIT").ConfigureAwait(true);
        var tenCsdl = new Npgsql.NpgsqlConnectionStringBuilder(chuoi).Database;
        (await DemAsync(chuoi, $"SELECT count(*) FROM pg_stat_activity WHERE datname = '{tenCsdl}' AND state = 'idle in transaction' AND query ILIKE '%outbox%'").ConfigureAwait(true)).ShouldBe(0);

        (await xuLy.WaitAsync(TimeSpan.FromSeconds(120), ct).ConfigureAwait(true)).ShouldBe(1);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{id}' AND thoi_diem_xu_ly_xong IS NOT NULL AND loi IS NULL AND so_lan_thu_lai = 0 AND ma_lan_thue IS NULL").ConfigureAwait(true)).ShouldBe(1);
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.inbox").ConfigureAwait(true)).ShouldBe(2);
    }
}
