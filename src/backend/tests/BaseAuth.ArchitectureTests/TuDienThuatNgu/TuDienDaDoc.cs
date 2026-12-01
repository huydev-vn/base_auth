namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// Tu dien thuat ngu da doc (<c>tu-dien-thuat-ngu.md</c> bat buoc, <c>tu-dien-thuat-ngu-du-an.md</c> neu co) va hop nhat theo muc (TD-57).
/// </summary>
internal sealed class TuDienDaDoc
{
    public IReadOnlyList<DongModule> Modules { get; init; } = [];

    public IReadOnlyList<DongThuatNgu> ThuatNgu { get; init; } = [];

    public IReadOnlyList<DongNgoaiLe> NgoaiLe { get; init; } = [];

    public IReadOnlyList<DongCam> CapCam { get; init; } = [];

    /// <summary>Dong ghi o muc 3.10 (dong tu chuan, 4 cot).</summary>
    public IEnumerable<DongThuatNgu> DongTu => ThuatNgu.Where(d => string.Equals(d.Muc, "3.10", StringComparison.Ordinal));

    /// <summary>Dong thuat ngu nghiep vu (muc 3.1-3.9 va muc "Thuat ngu" cua tep du an), khong gom dong tu va tu giao dien.</summary>
    public IEnumerable<DongThuatNgu> NghiepVu => ThuatNgu.Where(d => d.SoCot == 5);

    public IReadOnlySet<string> TapModule => Modules.Select(m => m.DinhDanh).ToHashSet(StringComparer.Ordinal);

    public IReadOnlySet<string> TapSchema => Modules.Select(m => m.Schema).ToHashSet(StringComparer.Ordinal);

    public static TuDienDaDoc DocTep(string duongDanBatBuoc, string? duongDanDuAn)
    {
        var chinh = DocVanBan(File.ReadAllText(duongDanBatBuoc), Path.GetFileName(duongDanBatBuoc));
        if (duongDanDuAn is null || !File.Exists(duongDanDuAn))
        {
            return chinh;
        }

        return HopNhat(chinh, DocVanBan(File.ReadAllText(duongDanDuAn), Path.GetFileName(duongDanDuAn)));
    }

    public static TuDienDaDoc HopNhat(TuDienDaDoc a, TuDienDaDoc b) => new()
    {
        Modules = [.. a.Modules, .. b.Modules],
        ThuatNgu = [.. a.ThuatNgu, .. b.ThuatNgu],
        NgoaiLe = [.. a.NgoaiLe, .. b.NgoaiLe],
        CapCam = [.. a.CapCam, .. b.CapCam],
    };

    public static TuDienDaDoc DocVanBan(string noiDung, string nguon)
    {
        var modules = new List<DongModule>();
        var thuatNgu = new List<DongThuatNgu>();
        var ngoaiLe = new List<DongNgoaiLe>();
        var capCam = new List<DongCam>();

        var tieuDe = string.Empty;
        string[]? dauBang = null;
        foreach (var dong in noiDung.Split('\n').Select(d => d.TrimEnd('\r')))
        {
            if (dong.StartsWith("## ", StringComparison.Ordinal) || dong.StartsWith("### ", StringComparison.Ordinal))
            {
                tieuDe = dong.TrimStart('#').Trim();
                dauBang = null;
                continue;
            }

            if (!dong.StartsWith('|'))
            {
                dauBang = null;
                continue;
            }

            var cot = TachCot(dong);
            if (cot.All(c => c.Length > 0 && c.All(k => k is '-' or ':' or ' ')))
            {
                continue;
            }

            if (dauBang is null)
            {
                dauBang = cot;
                continue;
            }

            GhiDong(tieuDe, dauBang, cot, nguon, modules, thuatNgu, ngoaiLe, capCam);
        }

        return new TuDienDaDoc { Modules = modules, ThuatNgu = thuatNgu, NgoaiLe = ngoaiLe, CapCam = capCam };
    }

    public static string[] TachCot(string dong) =>
        dong.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();

    /// <summary>Moi chuoi trong cap backtick cua o (o "—" khong co backtick tra ve rong).</summary>
    public static IReadOnlyList<string> LayBackTick(string o) =>
        System.Text.RegularExpressions.Regex.Matches(o, "`(?<g>[^`]+)`", System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(2)).Select(m => m.Groups["g"].Value.Trim()).ToList();

    public static string BoBackTick(string o) => o.Trim().Trim('`').Trim();

    private static List<GiaTriDb> LayGiaTriDb(string o)
    {
        var ketQua = new List<GiaTriDb>();
        foreach (var phan in o.Split(';'))
        {
            foreach (var gia in LayBackTick(phan))
            {
                ketQua.Add(new GiaTriDb(gia, phan.Contains("(thư viện)", StringComparison.Ordinal)));
            }
        }

        return ketQua;
    }

    private static void GhiDong(string tieuDe, string[] dau, string[] cot, string nguon, List<DongModule> modules, List<DongThuatNgu> thuatNgu, List<DongNgoaiLe> ngoaiLe, List<DongCam> capCam)
    {
        var muc = tieuDe.Split(' ', 2)[0].TrimEnd('.');
        if (tieuDe.StartsWith("2.", StringComparison.Ordinal) || tieuDe.StartsWith("Module", StringComparison.OrdinalIgnoreCase))
        {
            if (cot.Length >= 6 && dau[0].StartsWith("Tên module", StringComparison.Ordinal))
            {
                modules.Add(new DongModule(cot[0], BoBackTick(cot[1]), BoBackTick(cot[2]), BoBackTick(cot[3]), BoBackTick(cot[4]), BoBackTick(cot[5]), nguon));
            }

            return;
        }

        if (tieuDe.StartsWith("7.", StringComparison.Ordinal) || tieuDe.StartsWith("Ngoại lệ", StringComparison.Ordinal))
        {
            if (cot.Length == 3)
            {
                ngoaiLe.Add(new DongNgoaiLe(cot[0], cot[1], cot[2]));
            }

            return;
        }

        if (tieuDe.StartsWith("8.", StringComparison.Ordinal) || tieuDe.StartsWith("Cặp cấm", StringComparison.Ordinal))
        {
            if (cot.Length == 2)
            {
                capCam.Add(new DongCam(cot[0], cot[1]));
            }

            return;
        }

        var laMucThuatNgu = muc.Length > 0 && muc.StartsWith("3.", StringComparison.Ordinal)
            || tieuDe.StartsWith("Thuật ngữ", StringComparison.Ordinal);
        if (!laMucThuatNgu)
        {
            return;
        }

        var maMuc = muc.StartsWith("3.", StringComparison.Ordinal) ? muc : "3.x";
        if (cot.Length == 5)
        {
            thuatNgu.Add(new DongThuatNgu(maMuc, cot[0], LayBackTick(cot[1]), LayGiaTriDb(cot[2]), LayBackTick(cot[3]), cot[4], 5, nguon));
        }
        else
        {
            // Muc 3.10, 3.11 co 4 cot (khong cot DB); dong sai so cot van duoc ghi lai de TD-80 bao loi.
            thuatNgu.Add(new DongThuatNgu(maMuc, cot.ElementAtOrDefault(0) ?? string.Empty, LayBackTick(cot.ElementAtOrDefault(1) ?? string.Empty), [], LayBackTick(cot.ElementAtOrDefault(2) ?? string.Empty), cot.LastOrDefault() ?? string.Empty, cot.Length, nguon));
        }
    }
}
