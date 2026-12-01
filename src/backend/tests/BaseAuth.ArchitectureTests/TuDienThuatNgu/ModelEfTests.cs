using BaseAuth.ArchitectureTests.KienTruc;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;
using EFCore.NamingConventions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// DT-DB-01, 02, 04, 05, 07, 08, 09 va TD-81 (bang co trong tu dien) tren <c>IModel</c>: duyet moi entity type cua DbContext dan xuat <c>ModuleDbContext</c>
/// (kem bang Foundation outbox, inbox, idempotency) bien dich bang Roslyn trong module thu <c>ToChuc</c>; khong ket noi CSDL.
/// </summary>
public sealed class ModelEfTests
{
    private static readonly TuDienDaDoc TuDien = TuDienDaDoc.DocTep(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md"), null);

    [Fact]
    public void Model_KhiDatTenDung_KhongViPhamDtDbChoBangModule()
    {
        var moHinh = LayMoHinh(
            "ModelEfDung",
            """
            public sealed class DonVi { public Guid Id { get; set; } public string Ma { get; set; } = ""; public bool DaXoa { get; set; } public DateTimeOffset ThoiDiemTao { get; set; } public DateOnly NgayHieuLuc { get; set; } public LoaiThu Loai { get; set; } public Guid ChuTheId { get; set; } public string LoaiChuThe { get; set; } = ""; }
            """,
            """
            modelBuilder.Entity<DonVi>(e =>
            {
                e.ToTable("don_vi", t => t.HasCheckConstraint("ck_don_vi_loai_hop_le", "loai in ('Mot', 'Hai')"));
                e.HasKey(x => x.Id).HasName("pk_don_vi");
                e.Property(x => x.Loai).HasConversion<string>().HasColumnType("text");
                e.HasIndex(x => x.Ma).HasDatabaseName("ix_don_vi_ma").IsUnique().HasFilter("da_xoa = false");
            });
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        // Bang don_vi dung cau truc; chi bang he thong cua Foundation (outbox, inbox, idempotency) co the vi pham, kiem rieng o test Foundation.
        viPham.Where(v => v.Contains("to_chuc.don_vi", StringComparison.Ordinal)).ShouldBeEmpty();
    }

    [Fact]
    public void Model_KhiBangFoundationDuocDuyet_BaoViPhamHoacSach()
    {
        var moHinh = LayMoHinh("ModelEfFoundation", string.Empty, string.Empty);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        viPham.ShouldBeEmpty();
    }

    [Fact]
    public void Model_KhiTenBangSaiSchemaHoacTuKhoa_ThatBai()
    {
        var moHinh = LayMoHinh(
            "ModelEfSaiTen",
            """
            public sealed class Nhom { public Guid Id { get; set; } }
            public sealed class VaiTroThu { public Guid Id { get; set; } }
            """,
            """
            modelBuilder.Entity<Nhom>(e => { e.ToTable("group"); });
            modelBuilder.Entity<VaiTroThu>(e => { e.ToTable("identity_role_thu", "phan_quyen"); });
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        viPham.ShouldContain(v => v.Contains("DT-DB-01", StringComparison.Ordinal) && v.Contains("group", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("DT-DB-07", StringComparison.Ordinal) && v.Contains("identity_role_thu", StringComparison.Ordinal));
    }

    [Fact]
    public void Model_KhiCotSaiTienTo_ThatBai()
    {
        var moHinh = LayMoHinh(
            "ModelEfSaiCot",
            """
            public sealed class DonVi { public Guid Id { get; set; } public bool KhoaTam { get; set; } public DateTimeOffset TaoLuc { get; set; } public DateOnly SinhNhat { get; set; } public LoaiThu Loai { get; set; } public Guid ChuTheId { get; set; } public string DonViMa { get; set; } = ""; }
            """,
            """
            modelBuilder.Entity<DonVi>(e => { e.ToTable("don_vi"); e.HasKey(x => x.Id); e.Property(x => x.TaoLuc).HasColumnType("timestamp with time zone"); e.Property(x => x.SinhNhat).HasColumnType("date"); e.Property(x => x.Loai).HasColumnType("integer"); });
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        viPham.ShouldContain(v => v.Contains("khoa_tam", StringComparison.Ordinal) && v.Contains("boolean", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("tao_luc", StringComparison.Ordinal) && v.Contains("timestamptz", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("sinh_nhat", StringComparison.Ordinal) && v.Contains("date", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("chu_the_id", StringComparison.Ordinal) && v.Contains("loai_chu_the", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("khong lap ten bang", StringComparison.Ordinal) && v.Contains("don_vi_ma", StringComparison.Ordinal));
    }

    [Fact]
    public void Model_KhiEnumLuuSoHoacThieuCheck_ThatBaiDtDb09()
    {
        // UseModuleConventions cua Foundation ep enum thanh text kem check ck_<bang>_<cot>_hop_le; DbContext thuan (khong qua convention) moi con ca vi pham de bat.
        var moHinh = LayMoHinhTho(
            "ModelEfEnumSo",
            """
            using Microsoft.EntityFrameworkCore;
            namespace BaseAuth.Modules.ToChuc.Infrastructure;
            public enum LoaiThu { Mot = 1, Hai = 2 }
            public sealed class DonVi { public Guid Id { get; set; } public LoaiThu Loai { get; set; } public LoaiThu LoaiText { get; set; } }
            public sealed class ToChucThuDbContext(DbContextOptions<ToChucThuDbContext> options) : DbContext(options)
            {
                protected override void OnModelCreating(ModelBuilder modelBuilder)
                {
                    modelBuilder.HasDefaultSchema("to_chuc");
                    modelBuilder.Entity<DonVi>(e => { e.ToTable("don_vi"); e.HasKey(x => x.Id).HasName("pk_don_vi"); e.Property(x => x.LoaiText).HasConversion<string>().HasColumnType("text"); });
                }
            }
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        viPham.ShouldContain(v => v.Contains("DT-DB-09", StringComparison.Ordinal) && v.Contains("don_vi.loai]", StringComparison.Ordinal) && v.Contains("dang integer", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("DT-DB-09", StringComparison.Ordinal) && v.Contains("ck_don_vi_loai_text_hop_le", StringComparison.Ordinal));
    }

    [Fact]
    public void Model_KhiRangBuocSaiTen_ThatBai()
    {
        var moHinh = LayMoHinh(
            "ModelEfSaiRangBuoc",
            """
            public sealed class DonVi { public Guid Id { get; set; } public string Ma { get; set; } = ""; }
            """,
            """
            modelBuilder.Entity<DonVi>(e =>
            {
                e.ToTable("don_vi", t => t.HasCheckConstraint("kiem_tra_ma", "length(ma) > 0"));
                e.HasKey(x => x.Id).HasName("khoa_chinh");
                e.HasIndex(x => x.Ma).HasDatabaseName("chi_muc_ma");
            });
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false);

        viPham.ShouldContain(v => v.Contains("pk_don_vi", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("ix_don_vi_", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("ck_don_vi_", StringComparison.Ordinal));
    }

    [Fact]
    public void Model_KhiUniqueTrenBangXoaMemThieuBoLoc_ThatBaiDtDb06()
    {
        var moHinh = LayMoHinh(
            "ModelEfXoaMem",
            "public sealed class DonVi { public Guid Id { get; set; } public string Ma { get; set; } = \"\"; public string Ten { get; set; } = \"\"; public bool DaXoa { get; set; } } public sealed class VaiTro { public Guid Id { get; set; } public string Ma { get; set; } = \"\"; }",
            """
            modelBuilder.Entity<DonVi>(e =>
            {
                e.ToTable("don_vi"); e.HasKey(x => x.Id).HasName("pk_don_vi");
                e.HasIndex(x => x.Ma).HasDatabaseName("ix_don_vi_ma").IsUnique();
                e.HasIndex(x => x.Ten).HasDatabaseName("ix_don_vi_ten").IsUnique().HasFilter("da_xoa = true");
                e.HasIndex(x => new { x.Ten, x.Ma }).HasDatabaseName("ix_don_vi_ten_ma");
            });
            modelBuilder.Entity<VaiTro>(e => { e.ToTable("vai_tro"); e.HasKey(x => x.Id).HasName("pk_vai_tro"); e.HasIndex(x => x.Ma).HasDatabaseName("ix_vai_tro_ma").IsUnique(); });
            """);

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: false).Where(v => v.Contains("DT-DB-06", StringComparison.Ordinal)).ToList();

        viPham.Count.ShouldBe(2);
        viPham.ShouldContain(v => v.Contains("ix_don_vi_ma", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("ix_don_vi_ten'", StringComparison.Ordinal));
    }

    [Fact]
    public void Model_KhiBangKhongCoTrongTuDien_ThatBaiTd81()
    {
        var moHinh = LayMoHinh(
            "ModelEfTuDien",
            "public sealed class NhanVienThu { public Guid Id { get; set; } }",
            "modelBuilder.Entity<NhanVienThu>(e => { e.ToTable(\"nhan_vien_thu\"); e.HasKey(x => x.Id).HasName(\"pk_nhan_vien_thu\"); });");

        var viPham = ModelEfLuat.KiemTra(moHinh, "ToChuc", TuDien, kiemTraBangTrongTuDien: true);

        viPham.ShouldContain(v => v.Contains("TD-81", StringComparison.Ordinal) && v.Contains("nhan_vien_thu", StringComparison.Ordinal) && v.Contains(TuDienThuatNguKiemTra.ChiDan, StringComparison.Ordinal));
    }

    private static Microsoft.EntityFrameworkCore.Metadata.IModel LayMoHinh(string tenAssembly, string entity, string cauHinh) =>
        LayMoHinhTho(tenAssembly, SapXepNguon(entity, cauHinh));

    private static Microsoft.EntityFrameworkCore.Metadata.IModel LayMoHinhTho(string tenAssembly, string nguon)
    {
        var assembly = ModuleThu.BienDich(tenAssembly, nguon);
        var kieu = assembly.GetType("BaseAuth.Modules.ToChuc.Infrastructure.ToChucThuDbContext")!;
        var builder = (DbContextOptionsBuilder)Activator.CreateInstance(typeof(DbContextOptionsBuilder<>).MakeGenericType(kieu))!;
        _ = builder.UseNpgsql("Host=localhost;Database=thu;Username=thu;Password=thu", (Action<NpgsqlDbContextOptionsBuilder>?)null).UseSnakeCaseNamingConvention();
        using var dbContext = (DbContext)Activator.CreateInstance(kieu, builder.Options)!;
        return ModelEfLuat.LayMoHinh(dbContext);
    }

    private static string SapXepNguon(string entity, string cauHinh) =>
        $"using Microsoft.EntityFrameworkCore;\nusing BaseAuth.Foundation.Infrastructure.Persistence;\nnamespace BaseAuth.Modules.ToChuc.Infrastructure;\npublic enum LoaiThu {{ Mot = 1, Hai = 2 }}\n{entity}\npublic sealed class ToChucThuDbContext(DbContextOptions<ToChucThuDbContext> options) : ModuleDbContext(options)\n{{\n    public override string TenSchema => \"to_chuc\";\n    protected override void TaoMoHinh(ModelBuilder modelBuilder)\n    {{\n{cauHinh}\n    }}\n}}\n";
}
