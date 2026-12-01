using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// Luat dat ten CSDL kiem tren <see cref="IModel"/> (duyet moi entity type cua mot <c>DbContext</c>): DT-DB-01, 02, 03, 04, 05, 06, 07, 08, 09 va TD-81 (bang co trong tu dien).
/// Mo hinh lay tu <c>IDesignTimeModel</c> (co annotation quan he) cua DbContext dung cung provider Npgsql, khong can ket noi that.
/// </summary>
internal static partial class ModelEfLuat
{
    private static readonly string[] TuKhoaSql = ["user", "order", "group", "table", "select", "where", "from", "check", "primary", "references", "default", "column", "constraint", "index", "unique"];

    private static readonly string[] TienToBool = ["la_", "co_", "da_", "duoc_", "yeu_cau_"];

    /// <summary>Lay mo hinh quan he (thiet ke) cua mot DbContext.</summary>
    public static IModel LayMoHinh(DbContext dbContext) =>
        ((IInfrastructure<IServiceProvider>)dbContext).Instance.GetRequiredService<IDesignTimeModel>().Model;

    public static List<string> KiemTra(IModel moHinh, string module, TuDienDaDoc tuDien, bool kiemTraBangTrongTuDien)
    {
        var viPham = new List<string>();
        var schemaModule = ChuyenTen.SangSnake(module);
        var bangTrongTuDien = tuDien.ThuatNgu.SelectMany(d => d.CotDb).Select(c => c.Gia).ToHashSet(StringComparer.Ordinal);

        foreach (var kieu in moHinh.GetEntityTypes().Where(k => k.GetTableName() is not null))
        {
            var bang = kieu.GetTableName()!;
            var schema = kieu.GetSchema();
            var vt = $"{schema}.{bang}";
            var dinhDanh = StoreObjectIdentifier.Table(bang, schema);

            KiemTraTen(bang, $"bang {vt}", viPham);
            if (!string.Equals(schema, schemaModule, StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-02/08 [{vt}]: bang phai nam trong schema module '{schemaModule}', dang o '{schema ?? "(mac dinh)"}'");
            }

            if (bang.Contains("role", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-07 [{vt}]: cam bang role cua Identity; vai tro thuoc phan_quyen.vai_tro");
            }

            if (kiemTraBangTrongTuDien && !bangTrongTuDien.Contains($"{schema}.{bang}") && !TuDienNgoaiLeBang(tuDien, bang))
            {
                viPham.Add($"TD-81 [{vt}]: bang chua co trong tu dien. {TuDienThuatNguKiemTra.ChiDan}");
            }

            KiemTraCot(kieu, bang, vt, dinhDanh, viPham);
            KiemTraRangBuoc(kieu, bang, vt, viPham);
        }

        return viPham;
    }

    private static bool TuDienNgoaiLeBang(TuDienDaDoc tuDien, string bang) =>
        tuDien.NgoaiLe.Any(n => n.DinhDanhMau.Contains($"`{bang}`", StringComparison.Ordinal) || n.DinhDanhMau.Contains($"Bảng `{bang}`", StringComparison.Ordinal));

    private static void KiemTraTen(string ten, string viTri, List<string> viPham)
    {
        if (string.Equals(ten, "__ef_migrations_history", StringComparison.Ordinal))
        {
            return;
        }

        if (!TenDb().IsMatch(ten) || System.Text.Encoding.UTF8.GetByteCount(ten) > 63 || TuKhoaSql.Contains(ten, StringComparer.Ordinal))
        {
            viPham.Add($"DT-DB-01 [{viTri}]: ten '{ten}' phai snake_case ASCII ^[a-z][a-z0-9_]*$, <= 63 byte, khong la tu khoa SQL");
        }
    }

    private static void KiemTraCot(IEntityType kieu, string bang, string vt, StoreObjectIdentifier dinhDanh, List<string> viPham)
    {
        var cacCot = kieu.GetProperties().Select(p => (P: p, Cot: p.GetColumnName(dinhDanh) ?? string.Empty)).ToList();
        var tenCot = cacCot.Select(c => c.Cot).ToHashSet(StringComparer.Ordinal);

        foreach (var (p, cot) in cacCot.Where(c => c.Cot.Length > 0))
        {
            var v = $"{vt}.{cot}";
            if (!string.Equals(cot, "xmin", StringComparison.Ordinal))
            {
                KiemTraTen(cot, $"cot {v}", viPham);
            }

            var loaiClr = Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType;
            var kieuDb = p.GetColumnType();
            if (cot.StartsWith(bang + "_", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-04 [{v}]: cot khong lap ten bang '{bang}'");
            }

            if (loaiClr == typeof(bool) && !TienToBool.Any(t => cot.StartsWith(t, StringComparison.Ordinal)))
            {
                viPham.Add($"DT-DB-04 [{v}]: cot boolean phai bat dau {string.Join(", ", TienToBool)}");
            }

            if ((loaiClr == typeof(DateTimeOffset) || kieuDb.StartsWith("timestamp with time zone", StringComparison.Ordinal) || string.Equals(kieuDb, "timestamptz", StringComparison.Ordinal)) && !cot.StartsWith("thoi_diem_", StringComparison.Ordinal) && cot is not ("hieu_luc_tu" or "hieu_luc_den" or "lockout_end"))
            {
                viPham.Add($"DT-DB-04 [{v}]: cot timestamptz phai bat dau thoi_diem_ hoac la hieu_luc_tu/hieu_luc_den/lockout_end");
            }

            if ((loaiClr == typeof(DateOnly) || string.Equals(kieuDb, "date", StringComparison.Ordinal)) && !cot.StartsWith("ngay_", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-04 [{v}]: cot date phai bat dau ngay_");
            }

            if (loaiClr.IsEnum && !string.Equals(kieuDb, "text", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-09 [{v}]: enum phai luu text (ten thanh vien), dang {kieuDb}");
            }

            if (loaiClr.IsEnum && !kieu.GetCheckConstraints().Any(c => string.Equals(c.Name, $"ck_{bang}_{cot}_hop_le", StringComparison.Ordinal)))
            {
                viPham.Add($"DT-DB-09 [{v}]: thieu check constraint ck_{bang}_{cot}_hop_le");
            }
        }

        foreach (var (ma, loai) in new[] { ("chu_the_id", "loai_chu_the"), ("doi_tuong_id", "loai_doi_tuong") })
        {
            if (tenCot.Contains(ma) != tenCot.Contains(loai))
            {
                viPham.Add($"DT-DB-04 [{vt}]: cot {ma} phai di cung cot {loai}");
            }
        }
    }

    private static void KiemTraRangBuoc(IEntityType kieu, string bang, string vt, List<string> viPham)
    {
        var khoaChinh = kieu.FindPrimaryKey()?.GetName();
        if (khoaChinh is not null && !string.Equals(khoaChinh, $"pk_{bang}", StringComparison.Ordinal))
        {
            viPham.Add($"DT-DB-05 [{vt}]: khoa chinh '{khoaChinh}' phai la pk_{bang}");
        }

        foreach (var fk in kieu.GetForeignKeys())
        {
            var ten = fk.GetConstraintName() ?? string.Empty;
            if (!ten.StartsWith($"fk_{bang}_", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-05 [{vt}]: khoa ngoai '{ten}' phai dang fk_{bang}_<bang_tham_chieu>_<cot>");
            }

            KiemTraTen(ten, $"khoa ngoai {vt}", viPham);
        }

        var dinhDanhBang = StoreObjectIdentifier.Table(bang, kieu.GetSchema());
        var coXoaMem = kieu.GetProperties().Any(p => string.Equals(p.GetColumnName(dinhDanhBang), "da_xoa", StringComparison.Ordinal));
        foreach (var ix in kieu.GetIndexes())
        {
            var ten = ix.GetDatabaseName() ?? string.Empty;
            if (!ten.StartsWith($"ix_{bang}_", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-05 [{vt}]: chi muc '{ten}' phai dang ix_{bang}_<cot>[_<cot>]");
            }

            KiemTraTen(ten, $"chi muc {vt}", viPham);

            // DT-DB-06: bang co xoa mem (cot da_xoa) thi chi muc unique phai co bo loc da_xoa = false.
            if (ix.IsUnique && coXoaMem && !BoLocXoaMem().IsMatch(ix.GetFilter() ?? string.Empty))
            {
                viPham.Add($"DT-DB-06 [{vt}]: chi muc unique '{ten}' tren bang xoa mem phai co bo loc da_xoa = false, dang '{ix.GetFilter() ?? "(khong)"}'");
            }
        }

        foreach (var ck in kieu.GetCheckConstraints())
        {
            if (!(ck.Name ?? string.Empty).StartsWith($"ck_{bang}_", StringComparison.Ordinal))
            {
                viPham.Add($"DT-DB-05 [{vt}]: check '{ck.Name}' phai dang ck_{bang}_<mo_ta>");
            }
        }
    }

    [GeneratedRegex(@"^\(?""?da_xoa""?\)?\s*=\s*false\)?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex BoLocXoaMem();

    [GeneratedRegex(@"^[a-z][a-z0-9_]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TenDb();
}
