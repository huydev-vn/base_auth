using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>KTB-IDEM-01, CSDL-20: kho <c>Idempotency-Key</c> bon thao tac (giu cho, chiem giu cho bo do, hoan tat, xoa giu cho) tren PostgreSQL that.</summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class IdempotencyKeyStoreTests(PostgreSqlFixture postgres)
{
    private const string DauVanTay = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

    private const string DauVanTayKhac = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";

    private static readonly Guid NguoiA = new("0193abcd-0000-7000-8000-0000000000a1");

    private static readonly KhoaIdempotency Khoa = new(NguoiA, LoaiChuThe.NguoiDung, "0193abcd-0000-7000-8000-0000000000c1");

    private static Task<int> DemAsync(string chuoi, string cauLenh) => PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, cauLenh);

    [Fact]
    public async Task GiuCho_KhiGoiHaiLanCungKhoa_LanHaiTraBanGhiDangCoKhongGhiDe()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");

        var lanMot = await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true);
        var lanHai = await kho.GiuChoAsync(Khoa, DauVanTayKhac, ct).ConfigureAwait(true);

        lanMot.DaChen.ShouldBeTrue();
        lanMot.BanGhi.TrangThai.ShouldBe(TrangThaiIdempotency.DangXuLy);
        lanMot.BanGhi.ThoiDiemTao.ShouldBe(moiTruong.DongHo.GetUtcNow());
        lanHai.DaChen.ShouldBeFalse();
        lanHai.BanGhi.Id.ShouldBe(lanMot.BanGhi.Id);
        lanHai.BanGhi.DauVanTay.ShouldBe(DauVanTay, "Giu cho dang co khong bi ghi de.");
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.idempotency_key").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task GiuCho_KhiCungKhoaNhungKhacChuThe_HaiBanGhiRieng()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");

        var cuaA = await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true);
        var cuaB = await kho.GiuChoAsync(Khoa with { ChuTheId = new Guid("0193abcd-0000-7000-8000-0000000000b2") }, DauVanTay, ct).ConfigureAwait(true);

        cuaA.DaChen.ShouldBeTrue();
        cuaB.DaChen.ShouldBeTrue();
        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.idempotency_key").ConfigureAwait(true)).ShouldBe(2);
    }

    [Fact]
    public async Task ThayGiuChoBoDo_KhiConDangXuLyVaThoiDiemKhongDoi_ChiemDuocVaDatThoiDiemMoi()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");
        var giuCho = (await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;
        moiTruong.DongHo.Tien(TimeSpan.FromMinutes(10));

        var lanMot = await kho.ThayGiuChoBoDoAsync(giuCho, DauVanTayKhac, ct).ConfigureAwait(true);
        var lanHai = await kho.ThayGiuChoBoDoAsync(giuCho, DauVanTay, ct).ConfigureAwait(true);

        lanMot.ShouldBeTrue();
        lanHai.ShouldBeFalse("Request thu hai chiem sau khi thoi diem da doi: UPDATE co dieu kien khong tac dong.");
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.idempotency_key WHERE id = '{giuCho.Id}' AND dau_van_tay = '{DauVanTayKhac}' AND thoi_diem_tao > '{giuCho.ThoiDiemTao:O}'").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task HoanTat_KhiDaCoGiaoDichMoMuonCuaHandler_CapNhatCungGiaoDichRoiCommit()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        BanGhiIdempotency giuCho;
        using (var scopeGiuCho = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            giuCho = (await scopeGiuCho.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu").GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;
        }

        using (var scope = moiTruong.TaoScopeNguoiDung(NguoiA))
        {
            scope.ServiceProvider.GetRequiredService<IdempotencyScopeState>().BatDau();
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            _ = db.DanhSachVaiTro.Add(ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-idem", "Idem", ModelThu.LoaiThu.Mot, "a@vidu.vn", "h"));
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
            (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(0, "Nghiep vu chua commit truoc khi hoan tat idempotency.");

            await scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu")
                .HoanTatAsync(giuCho, new PhanHoiIdempotency(201, "/api/v1/kiem-thu/vai-tro/1", "\"etag-1\"", "{\"id\":1}", CoBiMatTrongPhanHoi: false), ct).ConfigureAwait(true);
        }

        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.vai_tro_thu").ConfigureAwait(true)).ShouldBe(1, "Nghiep vu va idempotency hoan tat cung commit.");
        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.idempotency_key WHERE id = '{giuCho.Id}' AND trang_thai = 'HoanTat' AND ma_trang_thai = 201 AND location = '/api/v1/kiem-thu/vai-tro/1' AND etag = '\"etag-1\"' AND than_phan_hoi = '{{\"id\": 1}}'::jsonb").ConfigureAwait(true)).ShouldBe(1);
        using var scopeLai = moiTruong.TaoScopeNguoiDung(NguoiA);
        var daCo = await scopeLai.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu").GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true);
        daCo.DaChen.ShouldBeFalse();
        daCo.BanGhi.TrangThai.ShouldBe(TrangThaiIdempotency.HoanTat);
        daCo.BanGhi.MaTrangThai.ShouldBe(201);
    }

    [Fact]
    public async Task HoanTat_KhiHandlerKhongLuuGiVaPhanHoiChuaBiMat_TuMoGiaoDichVaKhongLuuThan()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");
        var giuCho = (await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;

        await kho.HoanTatAsync(giuCho, new PhanHoiIdempotency(422, null, null, "{\"bi-mat\":\"khong-duoc-luu\"}", CoBiMatTrongPhanHoi: true), ct).ConfigureAwait(true);

        (await DemAsync(chuoi, $"SELECT count(*) FROM kiem_thu.idempotency_key WHERE id = '{giuCho.Id}' AND trang_thai = 'HoanTat' AND ma_trang_thai = 422 AND than_phan_hoi IS NULL AND co_bi_mat_trong_phan_hoi").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task HoanTat_KhiGiuChoDaBiXoa_NemLoiVaGiaoDichBiHuy()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");
        var giuCho = (await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;
        await kho.XoaGiuChoAsync(giuCho, ct).ConfigureAwait(true);

        _ = await Should.ThrowAsync<InvalidOperationException>(async () =>
            await kho.HoanTatAsync(giuCho, new PhanHoiIdempotency(200, null, null, null, CoBiMatTrongPhanHoi: false), ct).ConfigureAwait(true));
    }

    [Fact]
    public async Task XoaGiuCho_KhiDangXuLy_XoaVaRequestLapCungKhoaGiuChoDuocLai()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");
        var giuCho = (await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;

        await kho.XoaGiuChoAsync(giuCho, ct).ConfigureAwait(true);
        var lai = await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true);

        lai.DaChen.ShouldBeTrue();
        lai.BanGhi.Id.ShouldNotBe(giuCho.Id);
    }

    [Fact]
    public async Task XoaGiuCho_KhiBanGhiDaHoanTat_KhongXoa()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
        var kho = scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu");
        var giuCho = (await kho.GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(true)).BanGhi;
        await kho.HoanTatAsync(giuCho, new PhanHoiIdempotency(204, null, null, null, CoBiMatTrongPhanHoi: false), ct).ConfigureAwait(true);

        await kho.XoaGiuChoAsync(giuCho, ct).ConfigureAwait(true);

        (await DemAsync(chuoi, "SELECT count(*) FROM kiem_thu.idempotency_key WHERE trang_thai = 'HoanTat'").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task GiuCho_KhiNhieuRequestCungKhoaDongThoi_ChiMotRequestChenDuoc()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);

        var ketQua = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
        {
            using var scope = moiTruong.TaoScopeNguoiDung(NguoiA);
            return await scope.ServiceProvider.GetRequiredKeyedService<IIdempotencyKeyStore>("KiemThu").GiuChoAsync(Khoa, DauVanTay, ct).ConfigureAwait(false);
        }, ct))).ConfigureAwait(true);

        ketQua.Count(k => k.DaChen).ShouldBe(1);
        ketQua.Select(k => k.BanGhi.Id).Distinct().Count().ShouldBe(1);
    }
}
