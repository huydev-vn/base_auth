using System.Text.RegularExpressions;
using BaseAuth.ArchitectureTests;
using BaseAuth.ArchitectureTests.TuDienThuatNgu;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Phan tu dien dung cho luat HTTP (DT-API-01, DT-API-02): doan URL cua module (tap M), cua khai niem va cua dong tu chuan. Doc bang bo doc cua <c>BaseAuth.ArchitectureTests</c> (TD-57).
/// </summary>
internal sealed partial class TuDienUrl
{
    /// <summary>Doan URL cua khai niem nghiep vu khong duoc dung trong route API du tu dien co ghi: <c>nguoi-dung</c> chi cho route giao dien quan tri (tu-dien-thuat-ngu.md muc 3.2).</summary>
    private static readonly HashSet<string> DoanChiChoGiaoDien = new(StringComparer.Ordinal) { "nguoi-dung" };

    private TuDienUrl(IReadOnlyDictionary<string, string> moduleTheoDoan, IReadOnlySet<string> khaiNiem, IReadOnlySet<string> dongTu, IReadOnlySet<string> dongTuMaDinhDanh, IReadOnlySet<string> tuVung)
    {
        TuVung = tuVung;
        ModuleTheoDoan = moduleTheoDoan;
        KhaiNiem = khaiNiem;
        DoanDongTu = dongTu;
        DongTuChuan = dongTuMaDinhDanh;
    }

    public static TuDienUrl DaDoc { get; } = Doc();

    /// <summary>Doan URL module (kebab) -> dinh danh module Pascal (tap M).</summary>
    public IReadOnlyDictionary<string, string> ModuleTheoDoan { get; }

    /// <summary>Dinh danh code cua module (tap M), Pascal.</summary>
    public IReadOnlySet<string> TapTenModule => ModuleTheoDoan.Values.ToHashSet(StringComparer.Ordinal);

    /// <summary>Doan URL cua khai niem nghiep vu (cot "Doan URL" cac bang 5 cot cua muc 3), da bo doan chi danh cho giao dien.</summary>
    public IReadOnlySet<string> KhaiNiem { get; }

    /// <summary>Doan URL cua dong tu chuan (muc 3.10): dung lam <c>{hanh-dong}</c>.</summary>
    public IReadOnlySet<string> DoanDongTu { get; }

    /// <summary>Dinh danh code cua dong tu chuan (muc 3.10): <c>Tao</c>, <c>LayDanhSach</c>, ...</summary>
    public IReadOnlySet<string> DongTuChuan { get; }

    /// <summary>Tu (tach theo Pascal, viet thuong) trong moi dinh danh code cua tu dien: dung kiem ten thuoc tinh Viet (DT-API-04: <c>trangThai</c> = <c>trang</c> + <c>thai</c>).</summary>
    public IReadOnlySet<string> TuVung { get; }

    [GeneratedRegex(@"[A-Z]?[a-z0-9]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TuPascal();

    /// <summary>Tach ten camelCase/PascalCase thanh cac tu viet thuong.</summary>
    public static IReadOnlyList<string> TachTu(string ten) => [.. TuPascal().Matches(ten).Select(m => m.Value.ToLowerInvariant())];

    private static TuDienUrl Doc()
    {
        var tuDien = TuDienDaDoc.DocTep(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md"), null);
        var module = tuDien.Modules.ToDictionary(m => m.DoanUrl, m => m.DinhDanh, StringComparer.Ordinal);
        var khaiNiem = tuDien.NghiepVu.SelectMany(d => d.DoanUrl).Where(d => !DoanChiChoGiaoDien.Contains(d)).ToHashSet(StringComparer.Ordinal);
        var doanDongTu = tuDien.DongTu.SelectMany(d => d.DoanUrl).ToHashSet(StringComparer.Ordinal);
        var dongTu = tuDien.DongTu.SelectMany(d => d.DinhDanh).ToHashSet(StringComparer.Ordinal);
        var tuVung = tuDien.ThuatNgu.SelectMany(d => d.DinhDanh).SelectMany(TachTu).ToHashSet(StringComparer.Ordinal);
        return new TuDienUrl(module, khaiNiem, doanDongTu, dongTu, tuVung);
    }

    /// <summary>Doan URL cua khai niem mang chu thich "chi cho giao dien" (khong hop le trong route API).</summary>
    public static bool LaDoanChiChoGiaoDien(string doan) => DoanChiChoGiaoDien.Contains(doan);
}
