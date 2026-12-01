using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>KTB-DL-02, KTB-DE-02, KTB-OB-01, CSDL-06..08: interceptor <c>SaveChanges</c> tren PostgreSQL that.</summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class SaveChangesInterceptorTests(PostgreSqlFixture postgres)
{
    private static readonly Guid NguoiA = new("0193abcd-0000-7000-8000-0000000000a1");

    private static readonly System.Text.Json.JsonSerializerOptions TuyChonJson = new(System.Text.Json.JsonSerializerDefaults.Web);

    private static readonly Guid NguoiB = new("0193abcd-0000-7000-8000-0000000000b2");

    private static async Task<ModelThu.VaiTroThuId> TaoVaiTroAsync(MoiTruongThu moiTruong, Guid nguoi, string ma = "vai-tro-1", bool giuQuyen = false)
    {
        var ct = TestContext.Current.CancellationToken;
        using var scope = moiTruong.TaoScopeNguoiDung(nguoi);
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var vaiTro = ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), ma, "Ten goc", ModelThu.LoaiThu.Mot, "an.nguyen@vidu.vn", "hash-bi-mat-123");
        if (giuQuyen)
        {
            vaiTro.GanQuyen(moiTruong.DongHo.GetUtcNow(), "Quyen.Mot");
        }

        _ = db.DanhSachVaiTro.Add(vaiTro);
        _ = await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return vaiTro.Id;
    }

    [Fact]
    public async Task Luu_KhiTaoRoiCapNhatVoiHaiChuThe_DienDungCotKiemToanTuTimeProvider()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var luc1 = moiTruong.DongHo.GetUtcNow();
        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);

        moiTruong.DongHo.Tien(TimeSpan.FromMinutes(5));
        var luc2 = moiTruong.DongHo.GetUtcNow();
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            var vaiTro = await db.DanhSachVaiTro.SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
            // Ma tu gan cot tao tuy y van bi bo qua (CSDL-06): ep gia tri roi danh dau da doi.
            var thoiDiemTao = db.Entry(vaiTro).Property(nameof(ModelThu.VaiTroThu.ThoiDiemTao));
            thoiDiemTao.CurrentValue = luc2.AddYears(-10);
            thoiDiemTao.IsModified = true;
            vaiTro.DoiTen("Ten moi");
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        using var scopeDoc = moiTruong.TaoScope();
        var dbDoc = scopeDoc.ServiceProvider.GetRequiredService<TestDbContext>();
        var daLuu = await dbDoc.DanhSachVaiTro.AsNoTracking().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        daLuu.TaoBoiId.ShouldBe(NguoiA);
        daLuu.ThoiDiemTao.ShouldBe(luc1);
        daLuu.CapNhatBoiId.ShouldBe(NguoiB);
        daLuu.ThoiDiemCapNhat.ShouldBe(luc2);
        daLuu.Ten.ShouldBe("Ten moi");
    }

    [Fact]
    public async Task Luu_KhiTaoMoi_ThoiDiemCapNhatBangThoiDiemTaoVaCapNhatBoiIdBangTaoBoiId()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);

        using var scope = moiTruong.TaoScope();
        var daLuu = await scope.ServiceProvider.GetRequiredService<TestDbContext>().DanhSachVaiTro.AsNoTracking().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);

        daLuu.ThoiDiemCapNhat.ShouldBe(daLuu.ThoiDiemTao);
        daLuu.CapNhatBoiId.ShouldBe(daLuu.TaoBoiId);
    }

    [Fact]
    public async Task Luu_KhiChuTheLaUuidToanSoKhong_DbTuChoi()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        using var scope = moiTruong.TaoScopeNguoiDung(Guid.Empty);
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-khong", "Khong", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));

        var loi = await Should.ThrowAsync<DbUpdateException>(async () => await db.SaveChangesAsync(ct).ConfigureAwait(true));

        loi.InnerException.ShouldBeOfType<Npgsql.PostgresException>().ConstraintName.ShouldBeOneOf("ck_vai_tro_thu_tao_boi_id_khac_khong", "ck_vai_tro_thu_cap_nhat_boi_id_khac_khong");
    }

    [Fact]
    public async Task Xoa_KhiRemoveEntityXoaMem_DongConVoiDaXoaTrueVaDauVetXoa()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        var id = await TaoVaiTroAsync(moiTruong, NguoiA, giuQuyen: true).ConfigureAwait(true);
        moiTruong.DongHo.Tien(TimeSpan.FromHours(1));
        var lucXoa = moiTruong.DongHo.GetUtcNow();

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            var vaiTro = await db.DanhSachVaiTro.Include(v => v.DanhSachQuyen).SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
            _ = db.DanhSachVaiTro.Remove(vaiTro);
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        using var scopeDoc = moiTruong.TaoScope();
        var dbDoc = scopeDoc.ServiceProvider.GetRequiredService<TestDbContext>();
        (await dbDoc.DanhSachVaiTro.AnyAsync(ct).ConfigureAwait(true)).ShouldBeFalse("Loc toan cuc xoa mem phai an dong da xoa.");
        var daXoa = await dbDoc.DanhSachVaiTro.IgnoreQueryFilters().AsNoTracking().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        daXoa.DaXoa.ShouldBeTrue();
        daXoa.ThoiDiemXoa.ShouldBe(lucXoa);
        daXoa.XoaBoiId.ShouldBe(NguoiB);
        (await dbDoc.Set<ModelThu.QuyenThu>().CountAsync(ct).ConfigureAwait(true)).ShouldBe(1, "Entity con khong bi xoa vat ly khi root xoa mem (CSDL-05).");
    }

    [Fact]
    public async Task Luu_KhiXoaMemRoiTaoMaCungMa_ThanhCongVaKhoiPhucVoiTrungMaBiTuChoi()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        var cu = await TaoVaiTroAsync(moiTruong, NguoiA, "ma-trung").ConfigureAwait(true);
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Remove(await db.DanhSachVaiTro.SingleAsync(v => v.Id == cu, ct).ConfigureAwait(true));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        _ = await TaoVaiTroAsync(moiTruong, NguoiA, "ma-trung").ConfigureAwait(true);

        using var scopeKhoiPhuc = moiTruong.TaoScopeNguoiDung(NguoiA);
        var dbKhoiPhuc = scopeKhoiPhuc.ServiceProvider.GetRequiredService<TestDbContext>();
        var daXoa = await dbKhoiPhuc.DanhSachVaiTro.IgnoreQueryFilters().SingleAsync(v => v.Id == cu, ct).ConfigureAwait(true);
        daXoa.KhoiPhuc();
        var loi = await Should.ThrowAsync<DbUpdateException>(async () => await dbKhoiPhuc.SaveChangesAsync(ct).ConfigureAwait(true));
        loi.InnerException.ShouldBeOfType<Npgsql.PostgresException>().ConstraintName.ShouldBe("ix_vai_tro_thu_ma");
    }

    [Fact]
    public async Task Luu_KhiHaiNguoiCungSuaMotDong_NguoiSauNhanXungDotConcurrencyToken()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);
        using var scopeMot = moiTruong.TaoScopeNguoiDung(NguoiA);
        using var scopeHai = moiTruong.TaoScopeNguoiDung(NguoiB);
        var dbMot = scopeMot.ServiceProvider.GetRequiredService<TestDbContext>();
        var dbHai = scopeHai.ServiceProvider.GetRequiredService<TestDbContext>();
        var dongMot = await dbMot.DanhSachVaiTro.SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        var dongHai = await dbHai.DanhSachVaiTro.SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        dongMot.ConcurrencyToken.ShouldBe(dongHai.ConcurrencyToken);

        dongMot.DoiTen("Nguoi A sua truoc");
        _ = await dbMot.SaveChangesAsync(ct).ConfigureAwait(true);
        dongHai.DoiTen("Nguoi B sua sau voi token cu");

        _ = await Should.ThrowAsync<DbUpdateConcurrencyException>(async () => await dbHai.SaveChangesAsync(ct).ConfigureAwait(true));
        dongMot.ConcurrencyToken.ShouldNotBe(dongHai.ConcurrencyToken, "xmin phai doi sau khi cap nhat (ETag, API-14).");
    }

    [Fact]
    public async Task Luu_KhiThemEntityConVaoRootKhongDoiRoot_RootDoiCotCapNhatTrongCungLanLuu()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);
        moiTruong.DongHo.Tien(TimeSpan.FromMinutes(10));
        var luc2 = moiTruong.DongHo.GetUtcNow();

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            var vaiTro = await db.DanhSachVaiTro.Include(v => v.DanhSachQuyen).SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
            vaiTro.GanQuyen(luc2, "Quyen.Moi");
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        using var scopeDoc = moiTruong.TaoScope();
        var daLuu = await scopeDoc.ServiceProvider.GetRequiredService<TestDbContext>().DanhSachVaiTro.AsNoTracking().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        daLuu.CapNhatBoiId.ShouldBe(NguoiB);
        daLuu.ThoiDiemCapNhat.ShouldBe(luc2);
    }

    [Fact]
    public async Task Luu_KhiDomainEventSinhDomainEvent_HandlerChayTrongCungLanLuuVaEntityDoHandlerSuaDuocLuu()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));

        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);

        moiTruong.DieuKhien.Dem(nameof(ModelThu.VaiTroThuDaTaoDomainEvent)).ShouldBe(1);
        moiTruong.DieuKhien.Dem(nameof(ModelThu.VaiTroThuDaDoiTenDomainEvent)).ShouldBe(1);
        using var scope = moiTruong.TaoScope();
        var daLuu = await scope.ServiceProvider.GetRequiredService<TestDbContext>().DanhSachVaiTro.AsNoTracking().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
        daLuu.Ten.ShouldBe("Ten-qua-vong-1");
    }

    [Fact]
    public async Task Luu_KhiDomainEventVuotNamVong_NemLoiVaKhongLuuGiCaThayDoi()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        moiTruong.DieuKhien.DomainEventVongLap = true;

        var loi = await Should.ThrowAsync<InvalidOperationException>(async () => _ = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true));

        loi.Message.ShouldContain("5 vong");
        moiTruong.DieuKhien.Dem(nameof(ModelThu.VaiTroThuDaDoiTenDomainEvent)).ShouldBe(ModuleSaveChangesInterceptor.SoVongDomainEventToiDa - 1);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(0);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(0);
        _ = ct;
    }

    [Fact]
    public async Task Luu_KhiHandlerDomainEventNemLoi_KhongLuuThayDoiNaoCuaLenh()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        moiTruong.DieuKhien.DomainEventNemLoi = true;

        _ = await Should.ThrowAsync<InvalidOperationException>(async () => _ = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true));

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(0);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(0);
    }

    [Fact]
    public async Task Luu_KhiScopeDangTrongIdempotency_MoGiaoDichMuonVaRollbackKhiScopeBoDo()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            scope.ServiceProvider.GetRequiredService<IdempotencyScopeState>().BatDau();
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            db.Database.CurrentTransaction.ShouldBeNull();
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-gd", "Gd", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);

            db.Database.CurrentTransaction.ShouldNotBeNull("Giao dich phai duoc mo muon va giu den khi kho hoan tat (KTB-IDEM-01).");
            (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(0, "Chua commit nen ket noi khac khong thay.");
        }

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(0);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(0);
    }

    [Fact]
    public async Task Luu_KhiGuiIntegrationEventRoiLuuLoi_KhongCoDongOutboxVaKhongCoEntity()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        _ = await TaoVaiTroAsync(moiTruong, NguoiA, "ma-dup").ConfigureAwait(true);
        var truoc = await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true);

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            scope.ServiceProvider.GetRequiredService<IOutboxService>().Gui(new ModelThu.ThuDaXuLyIntegrationEvent(Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow()), moiTruong.DongHo.GetUtcNow(), "corr", "noi dung"));
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-dup", "Trung ma", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));
            _ = await Should.ThrowAsync<DbUpdateException>(async () => await db.SaveChangesAsync(ct).ConfigureAwait(true));
        }

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(truoc);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task Luu_KhiLuuLoiRoiLuuLaiTrongCungScope_OutboxCoDungMotDongMoiEventVaKhongNhanDoiKiemToan()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        _ = await TaoVaiTroAsync(moiTruong, NguoiA, "ma-dup").ConfigureAwait(true);
        var idSuKien = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow());
        var tenKieuKiemToan = typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName;
        var kiemToanTruoc = await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieuKiemToan}'").ConfigureAwait(true);

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            scope.ServiceProvider.GetRequiredService<IOutboxService>().Gui(new ModelThu.ThuDaXuLyIntegrationEvent(idSuKien, moiTruong.DongHo.GetUtcNow(), "corr", "noi dung"));
            var vaiTroTrung = ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-dup", "Trung ma", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h");
            _ = db.DanhSachVaiTro.Add(vaiTroTrung);
            _ = await Should.ThrowAsync<DbUpdateException>(async () => await db.SaveChangesAsync(ct).ConfigureAwait(true));

            // Caller bo thay doi gay loi roi luu lai: event van phai vao outbox dung mot lan, ban ghi kiem toan cua lan loi khong duoc luu hay nhan doi.
            db.Entry(vaiTroTrung).State = EntityState.Detached;
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE id = '{idSuKien}'").ConfigureAwait(true)).ShouldBe(1);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieuKiemToan}'").ConfigureAwait(true)).ShouldBe(kiemToanTruoc);
    }

    [Fact]
    public async Task Luu_KhiHandlerDomainEventNemLoiRoiLuuLaiTrongCungScope_EventKhongMatVaHandlerChayLai()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        moiTruong.DieuKhien.DomainEventNemLoi = true;

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-thu-lai", "Ten", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));
            _ = await Should.ThrowAsync<InvalidOperationException>(async () => await db.SaveChangesAsync(ct).ConfigureAwait(true));

            moiTruong.DieuKhien.DomainEventNemLoi = false;
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        moiTruong.DieuKhien.Dem(nameof(ModelThu.VaiTroThuDaTaoDomainEvent)).ShouldBe(2, "Lan dau nem loi, lan luu lai handler van duoc goi (event khong bi mat).");
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu WHERE ma = 'ma-thu-lai'").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task Luu_KhiGuiIntegrationEventRoiLuuThanhCong_CoDungMotDongOutboxCungLanLuu()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var idSuKien = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow());

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            scope.ServiceProvider.GetRequiredService<IOutboxService>().Gui(new ModelThu.ThuDaXuLyIntegrationEvent(idSuKien, moiTruong.DongHo.GetUtcNow(), "corr-1", "noi dung"));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        var tenKieu = await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, $"SELECT ten_kieu FROM kiem_thu.outbox WHERE id = '{idSuKien}'").ConfigureAwait(true);
        tenKieu.ShouldBe(typeof(ModelThu.ThuDaXuLyIntegrationEvent).FullName);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(1);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT so_lan_thu_lai FROM kiem_thu.outbox WHERE id = '{idSuKien}'").ConfigureAwait(true)).ShouldBe(0);
    }

    [Fact]
    public async Task Luu_KhiThayDoiNhieuLoaiDong_ChiMotEventKiemToanTrongOutboxMangDuBanGhiTheoNk08()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var luc1 = moiTruong.DongHo.GetUtcNow();

        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);

        var json = await PostgreSqlFixture.TruyVanDonAsync<string>(
            chuoi,
            $"SELECT noi_dung::text FROM kiem_thu.outbox WHERE ten_kieu = '{typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName}'").ConfigureAwait(true);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT count(*) FROM kiem_thu.outbox WHERE ten_kieu = '{typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName}'").ConfigureAwait(true)).ShouldBe(1);
        var suKien = System.Text.Json.JsonSerializer.Deserialize<BanGhiKiemToanDaTaoIntegrationEvent>(json!, TuyChonJson)!;
        var banGhi = suKien.DanhSachBanGhi.ShouldHaveSingleItem();
        banGhi.HanhDong.ShouldBe("Tao");
        banGhi.LoaiDoiTuong.ShouldBe(nameof(ModelThu.VaiTroThu));
        banGhi.DoiTuongId.ShouldBe(id.GiaTri);
        banGhi.ChuTheId.ShouldBe(NguoiA);
        banGhi.LoaiChuThe.ShouldBe(LoaiChuThe.NguoiDung);
        banGhi.ThoiDiemTao.ShouldBe(luc1);
        banGhi.CorrelationId.ShouldBe("0193abcd-0000-7000-8000-000000000001");
        banGhi.DiaChiIp.ShouldBe("203.0.113.45");
        banGhi.UserAgent.ShouldBe("Mozilla/5.0 (kiem-thu)", "Ky tu dieu khien bi loai (NK-02).");
        banGhi.GiaTriCu.ShouldBeNull();
        banGhi.KetQua.ShouldBe(KetQuaKiemToan.ThanhCong);
        banGhi.GiaTriMoi.ShouldNotBeNull();
        banGhi.GiaTriMoi.ShouldContain("\"email\":\"a***@vidu.vn\"");
        banGhi.GiaTriMoi.ShouldNotContain("an.nguyen", Case.Insensitive);
        banGhi.GiaTriMoi.ShouldNotContain("matKhau", Case.Insensitive, "Thuoc tinh bi mat bo han khoa (NK-08).");
        banGhi.GiaTriMoi.ShouldNotContain("hash-bi-mat-123");
        banGhi.GiaTriMoi.ShouldContain("\"ma\":\"vai-tro-1\"");
        banGhi.GiaTriMoi.ShouldNotContain("thoiDiemTao", Case.Insensitive, "Cot kiem toan chuan bi bo qua (NK-07).");
        banGhi.GiaTriMoi.ShouldNotContain("concurrencyToken", Case.Insensitive);
        _ = ct;
    }

    [Fact]
    public async Task Luu_KhiCapNhatXoaMemVaKhoiPhuc_GiaTriCuMoiTheoBangNk08()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var id = await TaoVaiTroAsync(moiTruong, NguoiA).ConfigureAwait(true);
        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, "DELETE FROM kiem_thu.outbox").ConfigureAwait(true);

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(1));
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            var vaiTro = await db.DanhSachVaiTro.SingleAsync(v => v.Id == id, ct).ConfigureAwait(true);
            vaiTro.DoiTen("Ten da doi");
            vaiTro.DoiMatKhauHash("hash-moi-khac");
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(1));
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Remove(await db.DanhSachVaiTro.SingleAsync(v => v.Id == id, ct).ConfigureAwait(true));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(1));
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiB))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            (await db.DanhSachVaiTro.IgnoreQueryFilters().SingleAsync(v => v.Id == id, ct).ConfigureAwait(true)).KhoiPhuc();
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        var danhSach = await LayBanGhiKiemToanAsync(chuoi).ConfigureAwait(true);
        danhSach.Count.ShouldBe(3);
        var capNhat = danhSach[0];
        capNhat.HanhDong.ShouldBe("CapNhat");
        capNhat.GiaTriCu.ShouldBe("{\"ten\":\"Ten-qua-vong-1\"}", "Handler domain event da doi ten luc tao.");
        capNhat.GiaTriMoi.ShouldBe("{\"ten\":\"Ten da doi\"}");
        var xoa = danhSach[1];
        xoa.HanhDong.ShouldBe("Xoa");
        xoa.GiaTriMoi.ShouldBe("{\"daXoa\":true}");
        xoa.GiaTriCu.ShouldNotBeNull().ShouldContain("\"ten\":\"Ten da doi\"");
        xoa.GiaTriCu.ShouldContain("\"daXoa\":false");
        var khoiPhuc = danhSach[2];
        khoiPhuc.HanhDong.ShouldBe("KhoiPhuc");
        khoiPhuc.GiaTriCu.ShouldBe("{\"daXoa\":true}");
        khoiPhuc.GiaTriMoi.ShouldBe("{\"daXoa\":false}");
    }

    [Fact]
    public async Task Luu_KhiLenhDangChayCoDongTu_DungDongTuLamHanhDongKiemToan()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            scope.ServiceProvider.GetRequiredService<LenhDangChay>().Dat("TaoLaiVaiTroCommand");
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-lenh", "Lenh", ModelThu.LoaiThu.Hai, "a@vidu.vn", "h"));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
        }

        (await LayBanGhiKiemToanAsync(chuoi).ConfigureAwait(true)).ShouldHaveSingleItem().HanhDong.ShouldBe("TaoLai");
    }

    [Fact]
    public async Task Luu_KhiChiLuuBangKyThuatKhongCoChuThe_KhongDoiHoiChuTheVaKhongSinhKiemToan()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi, tuyChinh: dichVu => dichVu.AddScoped<IChuTheHienTai, ChuTheKhongXacDinh>());
        using var scope = moiTruong.TaoScope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        _ = db.Set<ModelThu.DongGhiNhanThu>().Add(new ModelThu.DongGhiNhanThu { Id = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow()), SuKienId = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow()), TenHandler = "h" });

        _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.outbox").ConfigureAwait(true)).ShouldBe(0);
    }

    private static async Task<List<BanGhiKiemToan>> LayBanGhiKiemToanAsync(string chuoi)
    {
        var tenKieu = typeof(BanGhiKiemToanDaTaoIntegrationEvent).FullName;
        using var ketNoi = new Npgsql.NpgsqlConnection(chuoi);
        await ketNoi.OpenAsync().ConfigureAwait(false);
        using var lenh = new Npgsql.NpgsqlCommand($"SELECT noi_dung::text FROM kiem_thu.outbox WHERE ten_kieu = '{tenKieu}' ORDER BY thoi_diem_tao, id", ketNoi);
        using var doc = await lenh.ExecuteReaderAsync().ConfigureAwait(false);
        var ketQua = new List<BanGhiKiemToan>();
        while (await doc.ReadAsync().ConfigureAwait(false))
        {
            var suKien = System.Text.Json.JsonSerializer.Deserialize<BanGhiKiemToanDaTaoIntegrationEvent>(doc.GetString(0), TuyChonJson)!;
            ketQua.AddRange(suKien.DanhSachBanGhi);
        }

        return ketQua;
    }
}
