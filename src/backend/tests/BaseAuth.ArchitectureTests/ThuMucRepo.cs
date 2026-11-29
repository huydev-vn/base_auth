namespace BaseAuth.ArchitectureTests;

internal static class ThuMucRepo
{
    public const string TenThuMucThu = ".fixture-tmp";

    public static string Backend { get; } = TimThuMucChua("BaseAuth.slnx");

    public static string Goc { get; } = Path.GetFullPath(Path.Combine(Backend, "..", ".."));

    public static IEnumerable<string> LietKeTep(string thuMuc, string mau) =>
        Directory.Exists(thuMuc)
            ? Directory.EnumerateFiles(thuMuc, mau, SearchOption.AllDirectories).Where(tep => !LaThuMucSinhRa(tep))
            : [];

    public static bool LaThuMucSinhRa(string tep)
    {
        var phanCach = Path.DirectorySeparatorChar;
        return tep.Contains($"{phanCach}obj{phanCach}", StringComparison.Ordinal)
            || tep.Contains($"{phanCach}bin{phanCach}", StringComparison.Ordinal)
            || tep.Contains($"{phanCach}{TenThuMucThu}{phanCach}", StringComparison.Ordinal);
    }

    public static bool NamTrongTests(string tep) =>
        tep.Contains($"{Path.DirectorySeparatorChar}tests{Path.DirectorySeparatorChar}", StringComparison.Ordinal);

    private static string TimThuMucChua(string tenTep)
    {
        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        while (thuMuc is not null && !File.Exists(Path.Combine(thuMuc.FullName, tenTep)))
        {
            thuMuc = thuMuc.Parent;
        }

        return thuMuc?.FullName ?? throw new InvalidOperationException($"Khong tim thay thu muc chua {tenTep}.");
    }
}
