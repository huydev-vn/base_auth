using System.Reflection;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Domain.Entities;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// Cac phep kiem tu dien theo <c>tu-dien-thuat-ngu.md</c> muc 9 (TD-80..TD-85). Moi ham tra danh sach vi pham da co ma luat va chi dan
/// ("them thuat ngu vao docs/rules/tu-dien-thuat-ngu.md theo muc 6 hoac dung ten da co", TD-85).
/// </summary>
internal static partial class TuDienThuatNguKiemTra
{
    public const string ChiDan = "them thuat ngu vao docs/rules/tu-dien-thuat-ngu.md theo muc 6 hoac dung ten da co";

    /// <summary>TD-80: ban than tu dien.</summary>
    public static List<string> KiemTraBanThan(TuDienDaDoc tuDien)
    {
        var viPham = new List<string>();
        var tapModule = tuDien.TapModule;
        var tapSchema = tuDien.TapSchema;

        KiemTraModule(tuDien, viPham);

        var dinhDanhDaCo = new Dictionary<string, DongThuatNgu>(StringComparer.OrdinalIgnoreCase);
        var khaiNiemDaCo = new Dictionary<string, DongThuatNgu>(StringComparer.OrdinalIgnoreCase);
        var bangDaCo = new Dictionary<string, DongThuatNgu>(StringComparer.Ordinal);
        foreach (var dong in tuDien.ThuatNgu)
        {
            var bonCot = LaMucBonCot(dong.Muc);
            if ((bonCot && dong.SoCot != 4) || (!bonCot && dong.SoCot != 5))
            {
                viPham.Add($"TD-80 [{dong}]: so cot {dong.SoCot} khong dung TD-03 (5 cot, muc 3.10/3.11 la 4 cot). {ChiDan}");
                continue;
            }

            if (dong.DinhDanh.Count == 0)
            {
                viPham.Add($"TD-80 [{dong}]: thieu dinh danh code trong backtick. {ChiDan}");
                continue;
            }

            foreach (var dinhDanh in dong.DinhDanh)
            {
                if (!DinhDanhCode().IsMatch(dinhDanh))
                {
                    viPham.Add($"TD-80 [{dong}]: dinh danh '{dinhDanh}' khong khop ^[A-Z][A-Za-z0-9]*(\\.[A-Z][A-Za-z0-9]*)?$. {ChiDan}");
                }

                if (!bonCot && !dinhDanhDaCo.TryAdd(dinhDanh, dong))
                {
                    viPham.Add($"TD-80 [{dong}]: dinh danh '{dinhDanh}' trung voi {dinhDanhDaCo[dinhDanh]}. {ChiDan}");
                }

                if (!bonCot && tapModule.Contains(dinhDanh, StringComparer.OrdinalIgnoreCase))
                {
                    viPham.Add($"TD-80 [{dong}]: dinh danh '{dinhDanh}' trung ten module (TD-04). {ChiDan}");
                }
            }

            if (!bonCot && !khaiNiemDaCo.TryAdd(dong.KhaiNiem, dong))
            {
                viPham.Add($"TD-80 [{dong}]: khai niem '{dong.KhaiNiem}' trung voi {khaiNiemDaCo[dong.KhaiNiem]}. {ChiDan}");
            }

            KiemTraCotDb(dong, tapSchema, bangDaCo, viPham);
            KiemTraUrl(dong, viPham);
        }

        return viPham;
    }

    /// <summary>TD-57: khong trung dinh danh code, khai niem, ten module, schema giua cac tep.</summary>
    public static List<string> KiemTraHopNhat(TuDienDaDoc tuDien)
    {
        var viPham = new List<string>();

        void KiemTraTrung(IEnumerable<(string Gia, string Nguon)> muc, string loai)
        {
            foreach (var nhom in muc.GroupBy(m => m.Gia, StringComparer.OrdinalIgnoreCase).Where(n => n.Select(m => m.Nguon).Distinct(StringComparer.Ordinal).Count() > 1))
            {
                viPham.Add($"TD-57: {loai} '{nhom.Key}' trung giua cac tep ({string.Join(", ", nhom.Select(m => m.Nguon).Distinct(StringComparer.Ordinal))}). {ChiDan}");
            }
        }

        KiemTraTrung(tuDien.NghiepVu.SelectMany(d => d.DinhDanh.Select(i => (i, d.Nguon))), "dinh danh code");
        KiemTraTrung(tuDien.NghiepVu.Select(d => (d.KhaiNiem, d.Nguon)), "khai niem");
        KiemTraTrung(tuDien.Modules.Select(m => (m.DinhDanh, m.Nguon)), "ten module");
        KiemTraTrung(tuDien.Modules.Select(m => (m.Schema, m.Nguon)), "schema");
        return viPham;
    }

    /// <summary>TD-81: ten entity (kieu ke thua <c>Entity</c>/<c>AggregateRoot</c>) phai co trong tu dien.</summary>
    public static List<string> KiemTraTenEntity(IEnumerable<Type> kieu, TuDienDaDoc tuDien)
    {
        var tapDinhDanh = tuDien.ThuatNgu.SelectMany(d => d.DinhDanh).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var viPham = new List<string>();
        foreach (var k in kieu.Where(LaEntity))
        {
            var ten = TenKhongSoNhieu(k);
            if (!tapDinhDanh.Contains(ten))
            {
                viPham.Add($"TD-81 [{k.FullName}]: ten entity '{ten}' chua co trong tu dien. {ChiDan}");
            }
        }

        return viPham;
    }

    /// <summary>TD-81: permission code <c>Module.KhaiNiem.DongTu</c>: doan 1 la module, doan 2 khai niem trong tu dien, doan 3 dong tu chuan muc 3.10.</summary>
    public static List<string> KiemTraQuyenHan(string ma, TuDienDaDoc tuDien)
    {
        var doan = ma.Split('.');
        if (doan.Length != 3)
        {
            return [$"TD-81 [{ma}]: permission code phai co 3 doan. {ChiDan}"];
        }

        var viPham = new List<string>();
        if (!tuDien.TapModule.Contains(doan[0]))
        {
            viPham.Add($"TD-81 [{ma}]: doan 1 '{doan[0]}' khong phai module. {ChiDan}");
        }

        if (!tuDien.NghiepVu.SelectMany(d => d.DinhDanh).Contains(doan[1], StringComparer.Ordinal))
        {
            viPham.Add($"TD-81 [{ma}]: doan 2 '{doan[1]}' chua co trong tu dien. {ChiDan}");
        }

        if (!tuDien.DongTu.SelectMany(d => d.DinhDanh).Contains(doan[2], StringComparer.Ordinal))
        {
            viPham.Add($"TD-81 [{ma}]: doan 3 '{doan[2]}' khong phai dong tu chuan muc 3.10. {ChiDan}");
        }

        return viPham;
    }

    /// <summary>TD-82: doan dau ma thuoc module (hoac <c>HeThong</c> khi cho phep).</summary>
    public static List<string> KiemTraDoanDauMa(string ma, bool choPhepHeThong, TuDienDaDoc tuDien)
    {
        var doanDau = ma.Split('.')[0];
        return tuDien.TapModule.Contains(doanDau) || (choPhepHeThong && string.Equals(doanDau, "HeThong", StringComparison.Ordinal))
            ? []
            : [$"TD-82 [{ma}]: doan dau '{doanDau}' khong thuoc module{(choPhepHeThong ? " hoac HeThong" : string.Empty)}. {ChiDan}"];
    }

    /// <summary>TD-83: khong ten do ta dat trung mot day token cua cot "Cam" muc 8 (token lien tiep, khong phan biet hoa thuong).</summary>
    public static List<string> KiemTraCapCam(IEnumerable<(string Ten, string ViTri)> tenTaDat, TuDienDaDoc tuDien)
    {
        var chuoiCam = tuDien.CapCam
            .Where(c => !c.Cam.Contains("(tên component)", StringComparison.Ordinal) && !c.Cam.Contains("(tên route/trang)", StringComparison.Ordinal))
            .SelectMany(c => TuDienDaDoc.LayBackTick(c.Cam).Select(cam => (Cam: cam, c.Dung)))
            .Select(x => (Token: ChuyenTen.TachPascal(x.Cam).Select(t => t.ToLowerInvariant()).ToArray(), x.Cam, x.Dung))
            .ToList();
        var viPham = new List<string>();
        foreach (var (ten, viTri) in tenTaDat)
        {
            var token = BoCumAnhChuan(ten);
            foreach (var cam in chuoiCam.Where(c => ChuaDay(token, c.Token)))
            {
                viPham.Add($"TD-83 [{viTri}]: ten '{ten}' chua token cam '{cam.Cam}' (dung {cam.Dung}). {ChiDan}");
            }
        }

        return viPham;
    }

    /// <summary>
    /// Cum Anh chuan <c>UserAgent</c> (header HTTP) nam trong danh sach "luon Anh" cua DT-ANH-01 nen khong tinh la <c>User</c> cua cap cam; cac token con lai van duoc doi chieu.
    /// </summary>
    private static string[] BoCumAnhChuan(string ten)
    {
        var token = ChuyenTen.TachPascal(ten).Select(t => t.ToLowerInvariant()).ToList();
        for (var i = 0; i + 1 < token.Count; i++)
        {
            if (string.Equals(token[i], "user", StringComparison.Ordinal) && string.Equals(token[i + 1], "agent", StringComparison.Ordinal))
            {
                token[i] = "#";
                token[i + 1] = "#";
            }
        }

        return [.. token];
    }

    public static bool LaEntity(Type kieu)
    {
        if (kieu.IsAbstract || !kieu.IsClass)
        {
            return false;
        }

        for (var goc = kieu.BaseType; goc is not null; goc = goc.BaseType)
        {
            if (goc.IsGenericType && (goc.GetGenericTypeDefinition() == typeof(Entity<>) || goc.GetGenericTypeDefinition() == typeof(AggregateRoot<>)))
            {
                return true;
            }
        }

        return false;
    }

    public static string TenKhongSoNhieu(Type kieu)
    {
        var ten = kieu.Name;
        var dau = ten.IndexOf('`', StringComparison.Ordinal);
        return dau >= 0 ? ten[..dau] : ten;
    }

    /// <summary>Thanh vien do ta khai bao: khong sinh tu dong, khong override, khong trien khai interface cua thu vien.</summary>
    public static bool LaThanhVienDoTaDat(MemberInfo thanhVien)
    {
        if (thanhVien.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null || thanhVien.Name.Contains('<', StringComparison.Ordinal))
        {
            return false;
        }

        if (thanhVien is MethodInfo phuongThuc)
        {
            if (phuongThuc.IsSpecialName || phuongThuc.GetBaseDefinition().DeclaringType != phuongThuc.DeclaringType)
            {
                return false;
            }

            if (phuongThuc.DeclaringType is { IsInterface: false } khai
                && khai.GetInterfaces().Any(i => !DoTaDat(i) && khai.GetInterfaceMap(i).TargetMethods.Contains(phuongThuc)))
            {
                return false;
            }
        }

        if (thanhVien is PropertyInfo thuocTinh
            && thuocTinh.DeclaringType is { } kieuChua
            && (thuocTinh.GetMethod?.GetBaseDefinition().DeclaringType != kieuChua
                || kieuChua.GetInterfaces().Any(i => !DoTaDat(i) && i.GetProperty(thuocTinh.Name) is not null)))
        {
            return false;
        }

        return true;
    }

    /// <summary>Kieu do compiler sinh (closure, state machine, ham sinh ma): khong thuoc ten do ta dat (TD-84).</summary>
    public static bool TenLaSinhTuDong(Type kieu) =>
        kieu.Name.Contains('<', StringComparison.Ordinal)
        || kieu.Name.StartsWith("__", StringComparison.Ordinal)
        || kieu.GetCustomAttribute<System.CodeDom.Compiler.GeneratedCodeAttribute>() is not null
        || kieu.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() is not null
        || (kieu.DeclaringType is { } chua && TenLaSinhTuDong(chua))
        || !DoTaDat(kieu);

    public static bool DoTaDat(Type kieu) =>
        kieu.Namespace is { } ns && (ns.StartsWith("BaseAuth.", StringComparison.Ordinal) || string.Equals(ns, "BaseAuth", StringComparison.Ordinal));

    private static bool LaMucBonCot(string muc) =>
        string.Equals(muc, "3.10", StringComparison.Ordinal) || string.Equals(muc, "3.11", StringComparison.Ordinal);

    private static bool ChuaDay(string[] token, string[] day)
    {
        if (day.Length == 0 || day.Length > token.Length)
        {
            return false;
        }

        for (var i = 0; i <= token.Length - day.Length; i++)
        {
            if (token.Skip(i).Take(day.Length).SequenceEqual(day, StringComparer.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static void KiemTraModule(TuDienDaDoc tuDien, List<string> viPham)
    {
        foreach (var m in tuDien.Modules)
        {
            if (!DinhDanhCode().IsMatch(m.DinhDanh)
                || !string.Equals(m.Schema, ChuyenTen.SangSnake(m.DinhDanh), StringComparison.Ordinal)
                || !string.Equals(m.DoanUrl, ChuyenTen.SangKebab(m.DinhDanh), StringComparison.Ordinal))
            {
                viPham.Add($"TD-80 [module {m.DinhDanh}]: schema/doan URL khong la snake/kebab cua dinh danh. {ChiDan}");
            }
        }
    }

    private static void KiemTraCotDb(DongThuatNgu dong, IReadOnlySet<string> tapSchema, Dictionary<string, DongThuatNgu> bangDaCo, List<string> viPham)
    {
        foreach (var (gia, thuVien) in dong.CotDb)
        {
            if (!CotDb().IsMatch(gia))
            {
                viPham.Add($"TD-80 [{dong}]: cot DB '{gia}' khong khop ^[a-z_][a-z0-9_]*(\\.[a-z][a-z0-9_]*)?$. {ChiDan}");
                continue;
            }

            var doan = gia.Split('.');
            foreach (var d in doan.Where(d => System.Text.Encoding.UTF8.GetByteCount(d) > 63))
            {
                viPham.Add($"TD-80 [{dong}]: doan '{d}' dai hon 63 byte. {ChiDan}");
            }

            if (doan.Length != 2 || !tapSchema.Contains(doan[0]))
            {
                continue;
            }

            // schema.bang: bang = snake_case cua dinh danh code (tru thu vien); khong hai dong cung mot bang.
            if (!thuVien && !dong.DinhDanh.Any(i => string.Equals(ChuyenTen.SangSnake(i), doan[1], StringComparison.Ordinal)))
            {
                viPham.Add($"TD-80 [{dong}]: bang '{gia}' khac snake_case cua dinh danh code. {ChiDan}");
            }

            if (!bangDaCo.TryAdd(gia, dong))
            {
                viPham.Add($"TD-80 [{dong}]: bang '{gia}' trung voi {bangDaCo[gia]}. {ChiDan}");
            }
        }
    }

    private static void KiemTraUrl(DongThuatNgu dong, List<string> viPham)
    {
        foreach (var url in dong.DoanUrl)
        {
            if (!DoanUrl().IsMatch(url))
            {
                viPham.Add($"TD-80 [{dong}]: doan URL '{url}' khong khop ^[a-z][a-z0-9-]*$. {ChiDan}");
            }
            else if (!dong.DinhDanh.Any(i => string.Equals(ChuyenTen.SangKebab(i), url, StringComparison.Ordinal)))
            {
                viPham.Add($"TD-80 [{dong}]: doan URL '{url}' khac kebab-case cua dinh danh code. {ChiDan}");
            }
        }
    }

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*)?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DinhDanhCode();

    [GeneratedRegex(@"^[a-z_][a-z0-9_]*(\.[a-z][a-z0-9_]*)?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex CotDb();

    [GeneratedRegex(@"^[a-z][a-z0-9-]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DoanUrl();
}
