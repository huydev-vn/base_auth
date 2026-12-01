using BaseAuth.Foundation.Infrastructure.Idempotency;
using BaseAuth.Foundation.Infrastructure.Inbox;
using BaseAuth.Foundation.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>KTB-DL-01, KTB-DL-02, CSDL-03, CSDL-06..09: quy uoc mo hinh EF cua lop nen, kiem tra tren model va tren PostgreSQL that sau migration.</summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class ModelEfTests(PostgreSqlFixture postgres)
{
    private static readonly Guid ChuThe = new("0193abcd-0000-7000-8000-0000000000a1");

    [Fact]
    public async Task Model_KhiDuyetDesignTimeModel_DungQuyUocLopNen()
    {
        var ct = TestContext.Current.CancellationToken;
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        using var scope = moiTruong.TaoScope();
        var mohinh = scope.ServiceProvider.GetRequiredService<TestDbContext>().GetService<IDesignTimeModel>().Model;
        _ = ct;

        var vaiTro = mohinh.FindEntityType(typeof(ModelThu.VaiTroThu))!;
        vaiTro.GetSchema().ShouldBe("kiem_thu");
        vaiTro.GetTableName().ShouldBe("vai_tro_thu");
        var xmin = vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.ConcurrencyToken))!;
        xmin.GetColumnName().ShouldBe("xmin");
        xmin.GetColumnType().ShouldBe("xid");
        xmin.IsConcurrencyToken.ShouldBeTrue();
        xmin.ValueGenerated.ShouldBe(ValueGenerated.OnAddOrUpdate);

        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.Loai))!.GetColumnType().ShouldBe("text");
        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.Id))!.GetColumnType().ShouldBe("uuid");
        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.ThoiDiemTao))!.GetColumnType().ShouldBe("timestamptz");
        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.ThoiDiemCapNhat))!.IsNullable.ShouldBeFalse();
        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.CapNhatBoiId))!.IsNullable.ShouldBeFalse();
        vaiTro.FindProperty(nameof(ModelThu.VaiTroThu.ThoiDiemXoa))!.IsNullable.ShouldBeTrue();
        vaiTro.FindDeclaredQueryFilter("XoaMem").ShouldNotBeNull();
        vaiTro.GetCheckConstraints().Select(c => c.Name).ShouldBe(
            [
                "ck_vai_tro_thu_cap_nhat_boi_id_khac_khong",
                "ck_vai_tro_thu_da_xoa_hop_le",
                "ck_vai_tro_thu_loai_hop_le",
                "ck_vai_tro_thu_loai_phu_hop_le",
                "ck_vai_tro_thu_tao_boi_id_khac_khong",
                "ck_vai_tro_thu_xoa_boi_id_khac_khong",
            ],
            ignoreOrder: true);

        // Entity con: co cot kiem toan tao/cap nhat, khong xoa mem, khong concurrency (CSDL-06).
        var quyen = mohinh.FindEntityType(typeof(ModelThu.QuyenThu))!;
        quyen.FindDeclaredQueryFilter("XoaMem").ShouldBeNull();
        quyen.FindProperty(nameof(ModelThu.VaiTroThu.ConcurrencyToken)).ShouldBeNull();

        foreach (var kieu in mohinh.GetEntityTypes())
        {
            foreach (var thuocTinh in kieu.GetProperties())
            {
                (Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType).ShouldNotBe(typeof(DateTime), $"{kieu.Name}.{thuocTinh.Name} (CSDL-03)");
                if (thuocTinh.IsPrimaryKey())
                {
                    thuocTinh.ValueGenerated.ShouldBe(ValueGenerated.Never, $"{kieu.Name} khoa chinh (CSDL-04)");
                    thuocTinh.GetColumnType().ShouldBe("uuid");
                }

                if ((Nullable.GetUnderlyingType(thuocTinh.ClrType) ?? thuocTinh.ClrType) == typeof(DateTimeOffset))
                {
                    thuocTinh.GetColumnType().ShouldBe("timestamptz", $"{kieu.Name}.{thuocTinh.Name} (CSDL-09)");
                }
            }
        }
    }

    [Fact]
    public async Task Model_KhiDuyetTungDbContext_ChiMotEntityOutboxInboxIdempotencyTrongSchemaModule()
    {
        using var moiTruong = MoiTruongThu.Tao(await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true));
        using var scope = moiTruong.TaoScope();
        var mohinh = scope.ServiceProvider.GetRequiredService<TestDbContext>().GetService<IDesignTimeModel>().Model;

        foreach (var kieu in new[] { typeof(OutboxEntry), typeof(InboxEntry), typeof(IdempotencyEntry) })
        {
            mohinh.GetEntityTypes().Count(e => e.ClrType == kieu).ShouldBe(1, kieu.Name);
            mohinh.FindEntityType(kieu)!.GetSchema().ShouldBe("kiem_thu");
        }

        mohinh.FindEntityType(typeof(OutboxEntry))!.GetTableName().ShouldBe("outbox");
        mohinh.FindEntityType(typeof(InboxEntry))!.GetTableName().ShouldBe("inbox");
        mohinh.FindEntityType(typeof(IdempotencyEntry))!.GetTableName().ShouldBe("idempotency_key");
        var chiMuc = mohinh.FindEntityType(typeof(OutboxEntry))!.GetIndexes().Single(i => string.Equals(i.GetDatabaseName(), "ix_outbox_thoi_diem_thu_lai_tiep_theo_thoi_diem_tao", StringComparison.Ordinal));
        chiMuc.GetFilter().ShouldBe("thoi_diem_xu_ly_xong IS NULL");
        chiMuc.Properties.Select(p => p.Name).ShouldBe([nameof(OutboxEntry.ThoiDiemThuLaiTiepTheo), nameof(OutboxEntry.ThoiDiemTao)]);
    }

    [Fact]
    public async Task SauMigration_KhiDocPgCatalog_KhongBangONgoaiSchemaModuleVaHistoryTrongSchemaModule()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);

        var soBangTrongPublic = await PostgreSqlFixture.TruyVanDonAsync<int>(
            chuoi,
            "SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname = 'public' AND c.relkind IN ('r','v','m','p')").ConfigureAwait(true);
        var soBangKiemThu = await PostgreSqlFixture.TruyVanDonAsync<int>(
            chuoi,
            "SELECT count(*) FROM information_schema.tables WHERE table_schema = 'kiem_thu' AND table_name IN ('outbox','inbox','idempotency_key','__ef_migrations_history','vai_tro_thu','quyen_thu')").ConfigureAwait(true);
        var chiMucMotPhan = await PostgreSqlFixture.TruyVanDonAsync<string>(
            chuoi,
            "SELECT indexdef FROM pg_indexes WHERE schemaname = 'kiem_thu' AND indexname = 'ix_outbox_thoi_diem_thu_lai_tiep_theo_thoi_diem_tao'").ConfigureAwait(true);
        var soKhoaNgoaiXuyenSchema = await PostgreSqlFixture.TruyVanDonAsync<int>(
            chuoi,
            "SELECT count(*) FROM pg_constraint c JOIN pg_class s ON s.oid = c.conrelid JOIN pg_class t ON t.oid = c.confrelid WHERE c.contype = 'f' AND s.relnamespace <> t.relnamespace").ConfigureAwait(true);

        soBangTrongPublic.ShouldBe(0);
        soBangKiemThu.ShouldBe(6);
        chiMucMotPhan.ShouldNotBeNull().ShouldContain("WHERE (thoi_diem_xu_ly_xong IS NULL)");
        soKhoaNgoaiXuyenSchema.ShouldBe(0);
    }

    [Theory]
    [InlineData("INSERT INTO kiem_thu.vai_tro_thu (id, ma, ten, loai, email, mat_khau_hash, thoi_diem_tao, tao_boi_id, thoi_diem_cap_nhat, cap_nhat_boi_id, da_xoa) VALUES ('0193abcd-0000-7000-8000-00000000b001', 'm', 't', 'KhongCo', 'e', 'h', now(), '0193abcd-0000-7000-8000-0000000000a1', now(), '0193abcd-0000-7000-8000-0000000000a1', false)", "ck_vai_tro_thu_loai_hop_le")]
    [InlineData("INSERT INTO kiem_thu.vai_tro_thu (id, ma, ten, loai, email, mat_khau_hash, thoi_diem_tao, tao_boi_id, thoi_diem_cap_nhat, cap_nhat_boi_id, da_xoa) VALUES ('0193abcd-0000-7000-8000-00000000b002', 'm', 't', 'Mot', 'e', 'h', now(), '00000000-0000-0000-0000-000000000000', now(), '0193abcd-0000-7000-8000-0000000000a1', false)", "ck_vai_tro_thu_tao_boi_id_khac_khong")]
    [InlineData("INSERT INTO kiem_thu.vai_tro_thu (id, ma, ten, loai, email, mat_khau_hash, thoi_diem_tao, tao_boi_id, thoi_diem_cap_nhat, cap_nhat_boi_id, da_xoa) VALUES ('0193abcd-0000-7000-8000-00000000b003', 'm', 't', 'Mot', 'e', 'h', now(), '0193abcd-0000-7000-8000-0000000000a1', now(), '0193abcd-0000-7000-8000-0000000000a1', true)", "ck_vai_tro_thu_da_xoa_hop_le")]
    [InlineData("INSERT INTO kiem_thu.idempotency_key (id, chu_the_id, loai_chu_the, khoa, dau_van_tay, trang_thai, co_bi_mat_trong_phan_hoi, thoi_diem_tao) VALUES ('0193abcd-0000-7000-8000-00000000b004', '0193abcd-0000-7000-8000-0000000000a1', 'NguoiDung', 'k', 'khong-phai-hex', 'DangXuLy', false, now())", "ck_idempotency_key_dau_van_tay_hop_le")]
    [InlineData("INSERT INTO kiem_thu.idempotency_key (id, chu_the_id, loai_chu_the, khoa, dau_van_tay, trang_thai, co_bi_mat_trong_phan_hoi, thoi_diem_tao) VALUES ('0193abcd-0000-7000-8000-00000000b005', '0193abcd-0000-7000-8000-0000000000a1', 'NguoiLa', 'k', 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa', 'DangXuLy', false, now())", "ck_idempotency_key_loai_chu_the_hop_le")]
    [InlineData("INSERT INTO kiem_thu.outbox (id, ten_kieu, noi_dung, thoi_diem_tao, so_lan_thu_lai, thoi_diem_thu_lai_tiep_theo, correlation_id) VALUES ('0193abcd-0000-7000-8000-00000000b006', 'k', '{}', now(), -1, now(), 'c')", "ck_outbox_so_lan_thu_lai_hop_le")]
    public async Task Csdl_KhiChenDongViPhamCheck_BiTuChoi(string cauLenh, string tenCheck)
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);

        var loi = await Should.ThrowAsync<PostgresException>(async () => await PostgreSqlFixture.ChayLenhAsync(chuoi, cauLenh).ConfigureAwait(true));

        loi.SqlState.ShouldBe(PostgresErrorCodes.CheckViolation);
        loi.ConstraintName.ShouldBe(tenCheck);
    }

    [Fact]
    public async Task Luu_KhiDateTimeOffsetCoTickLeVaOffsetKhacKhong_DocLaiLaUtcLamTronMicroGiay()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        var hetHan = new DateTimeOffset(2030, 1, 2, 17, 30, 45, TimeSpan.FromHours(7)).AddTicks(1234567);
        Guid id;
        using (var scope = moiTruong.TaoScopeNguoiDung(ChuThe))
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            var vaiTro = ModelThu.VaiTroThu.Tao(moiTruong.DongHo.GetUtcNow(), "ma-gio", "Gio", ModelThu.LoaiThu.Mot, "a@vidu.vn", "hash");
            vaiTro.DatHetHan(hetHan);
            _ = db.DanhSachVaiTro.Add(vaiTro);
            _ = await db.SaveChangesAsync(ct).ConfigureAwait(true);
            id = vaiTro.Id.GiaTri;
        }

        using var scopeDoc = moiTruong.TaoScope();
        var dbDoc = scopeDoc.ServiceProvider.GetRequiredService<TestDbContext>();
        var daLuu = await dbDoc.DanhSachVaiTro.AsNoTracking().SingleAsync(v => v.Id == new ModelThu.VaiTroThuId(id), ct).ConfigureAwait(true);

        daLuu.HetHan.ShouldNotBeNull().Offset.ShouldBe(TimeSpan.Zero);
        daLuu.HetHan.Value.UtcTicks.ShouldBe(hetHan.UtcTicks - (hetHan.UtcTicks % 10));
        var mui = await dbDoc.Database.SqlQuery<string>($"SELECT current_setting('TimeZone') AS \"Value\"").SingleAsync(ct).ConfigureAwait(true);
        mui.ShouldBe("UTC");
    }
}
