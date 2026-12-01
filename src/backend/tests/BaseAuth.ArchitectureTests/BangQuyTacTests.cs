using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Bang nghiem thu GD2-KT-01: tung KTB-AT-01 -> 45 va tung ma <c>dat-ten.md</c> backend -> ten test. Doi chieu qua reflection tren phuong thuc test that, khong qua chuoi trong chu thich;
/// ma khong co test phai nam trong bang voi ly do va ma CH/goi so huu. Bang in ra o dau ra test de dan vao PR.
/// </summary>
public sealed partial class BangQuyTacTests(ITestOutputHelper dauRa)
{
    private static readonly Assembly AssemblyTest = typeof(BangQuyTacTests).Assembly;

    // Ma dat-ten.md phan backend theo pham vi GD2-KT-01 (lo-trinh.md): DT-NET-01, 03, 04, 06, 07, 09, 10; DT-ANH-01, 02; DT-TRON-02..07; DT-QH-01..03; DT-KHAC-01..05, 07, 09, 10; DT-CHUYEN-07, 08; DT-DB-01..09; DT-NEN-05.
    private static readonly string[] MaDatTenPhamVi =
    [
        "DT-NET-01", "DT-NET-03", "DT-NET-04", "DT-NET-06", "DT-NET-07", "DT-NET-09", "DT-NET-10",
        "DT-ANH-01", "DT-ANH-02",
        "DT-TRON-02", "DT-TRON-03", "DT-TRON-04", "DT-TRON-05", "DT-TRON-06", "DT-TRON-07",
        "DT-QH-01", "DT-QH-02", "DT-QH-03",
        "DT-KHAC-01", "DT-KHAC-02", "DT-KHAC-03", "DT-KHAC-04", "DT-KHAC-05", "DT-KHAC-07", "DT-KHAC-09", "DT-KHAC-10",
        "DT-CHUYEN-07", "DT-CHUYEN-08",
        "DT-DB-01", "DT-DB-02", "DT-DB-03", "DT-DB-04", "DT-DB-05", "DT-DB-06", "DT-DB-07", "DT-DB-08", "DT-DB-09",
        "DT-NEN-05",
    ];

    [Fact]
    public void KtbAt_KhiDoiChieuKtbTest02_MoiMaCoTestThatHoacLyDoChuaPhu()
    {
        var luat = File.ReadAllText(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "kien-truc-backend.md"));
        var phan = luat[luat.IndexOf("**KTB-TEST-02", StringComparison.Ordinal)..luat.IndexOf("**KTB-TEST-03", StringComparison.Ordinal)];
        var maTaiLieu = DongKhaiBaoKtbAt().Matches(phan).Select(m => $"KTB-AT-{m.Groups["so"].Value}").ToList();

        maTaiLieu.Count.ShouldBe(45);
        maTaiLieu.Distinct(StringComparer.Ordinal).Count().ShouldBe(45);
        KiemTraBang("KTB-AT", maTaiLieu, BangQuyTac.KtbAt);
        InBang(BangQuyTac.KtbAt);
    }

    [Fact]
    public void DatTenBackend_KhiDoiChieuDatTenMuc15_MoiMaCoTestThatHoacLyDoChuaPhu()
    {
        var luat = File.ReadAllText(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "dat-ten.md"));
        var maTaiLieu = DongKhaiBaoDt().Matches(luat).Select(m => m.Groups["ma"].Value).ToHashSet(StringComparer.Ordinal);

        MaDatTenPhamVi.Where(m => !maTaiLieu.Contains(m)).ShouldBeEmpty("Ma phamvi khong con trong dat-ten.md; cap nhat MaDatTenPhamVi");
        KiemTraBang("DT", MaDatTenPhamVi, BangQuyTac.DatTenBackend);
        InBang(BangQuyTac.DatTenBackend);
    }

    [Fact]
    public void BangQuyTac_KhiThamChieuKhongPhaiTestHoacKhongTonTai_BiTuChoi()
    {
        LaPhuongThucTest("ThamChieuProjectTests.Domain_KhiThamChieuProjectKhac_ThatBai").ShouldBeTrue();
        LaPhuongThucTest("BangQuyTacTests.TimPhuongThucTest").ShouldBeFalse();
        LaPhuongThucTest("CuPhapLuat.KiemTraAt23").ShouldBeFalse();
        LaPhuongThucTest("CuPhapTests.Khong_TonTai").ShouldBeFalse();
        LaPhuongThucTest("KhongCoLop.Khong_TonTai").ShouldBeFalse();
    }

    [Fact]
    public void Slnx_KhiCoProjectModuleThat_PhaiNapAssemblyVaoTapDuyet()
    {
        // Luat reflection/ARCH hien chi duyet assembly Foundation; module that (GD3) xuat hien thi phai them ProjectReference vao project nay va nap vao tap duyet, khong de luat "xanh" tren tap rong.
        var moduleThat = XDocument.Load(Path.Combine(ThuMucRepo.Backend, "BaseAuth.slnx")).Descendants("Project")
            .Select(p => Path.GetFileNameWithoutExtension(p.Attribute("Path")!.Value))
            .Where(ten => ten.StartsWith("BaseAuth.Modules.", StringComparison.Ordinal) && !ten.EndsWith("Tests", StringComparison.Ordinal))
            .ToList();

        var chuaNap = moduleThat.Where(ten => !LaAssemblyNapDuoc(ten)).ToList();

        chuaNap.ShouldBeEmpty($"Module that da co trong .slnx nhung chua duoc nap vao tap duyet cua luat kien truc: {string.Join(", ", chuaNap)}. Them ProjectReference vao BaseAuth.ArchitectureTests va ap luat tren assembly do.");
    }

    private static void KiemTraBang(string tienTo, IEnumerable<string> maTaiLieu, IReadOnlyDictionary<string, QuyTac> bang)
    {
        var danhSach = maTaiLieu.ToList();
        danhSach.Where(m => !bang.ContainsKey(m)).ShouldBeEmpty($"{tienTo}: ma co trong tai lieu nhung khong co trong bang anh xa");
        bang.Keys.Where(m => !danhSach.Contains(m)).ShouldBeEmpty($"{tienTo}: ma co trong bang anh xa nhung khong con trong pham vi tai lieu");

        foreach (var (ma, quyTac) in bang)
        {
            foreach (var ten in quyTac.Test)
            {
                LaPhuongThucTest(ten).ShouldBeTrue($"{ma}: '{ten}' khong phai phuong thuc [Fact]/[Theory] (duy nhat) trong project test");
            }

            if (quyTac.Test.Length == 0)
            {
                quyTac.PhanChuaPhu.ShouldNotBeNullOrWhiteSpace($"{ma}: khong co test thi phai co ly do chua phu");
            }

            if (quyTac.PhanChuaPhu is not null)
            {
                MaCoNguoiSoHuu().IsMatch(quyTac.PhanChuaPhu).ShouldBeTrue($"{ma}: phan chua phu phai neu ma CH-nn hoac goi so huu GDn-...: {quyTac.PhanChuaPhu}");
            }
        }
    }

    private static bool LaPhuongThucTest(string ten) =>
        TimPhuongThucTest(ten) is { } phuongThuc && phuongThuc.GetCustomAttributes<FactAttribute>(inherit: true).Any();

    private static bool LaAssemblyNapDuoc(string ten)
    {
        try
        {
            _ = Assembly.Load(new AssemblyName(ten));
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
    }

    // Tra ve phuong thuc cung ten "Lop.PhuongThuc" neu duy nhat; khong co thi null.
    private static MethodInfo? TimPhuongThucTest(string ten)
    {
        var phan = ten.Split('.');
        var lop = AssemblyTest.GetTypes().Where(t => string.Equals(t.Name, phan[0], StringComparison.Ordinal)).ToList();
        if (lop.Count != 1)
        {
            return null;
        }

        var phuongThuc = lop[0].GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(m => string.Equals(m.Name, phan[1], StringComparison.Ordinal)).ToList();
        return phuongThuc.Count == 1 ? phuongThuc[0] : null;
    }

    private void InBang(IReadOnlyDictionary<string, QuyTac> bang)
    {
        foreach (var (ma, quyTac) in bang.OrderBy(b => b.Key, StringComparer.Ordinal))
        {
            dauRa.WriteLine($"| {ma} | {(quyTac.Test.Length == 0 ? "(chua co test)" : string.Join("; ", quyTac.Test))} | {quyTac.PhanChuaPhu ?? string.Empty} |");
        }
    }

    [GeneratedRegex(@"^- \*\*KTB-AT-(?<so>\d{2})\*\*", RegexOptions.ExplicitCapture | RegexOptions.Multiline, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DongKhaiBaoKtbAt();

    [GeneratedRegex(@"^- \*\*(?<ma>DT-[A-Z]+-\d+)", RegexOptions.ExplicitCapture | RegexOptions.Multiline, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DongKhaiBaoDt();

    [GeneratedRegex(@"CH-\d+|GD\d-(\*|[A-Z]+(-\d+)?)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MaCoNguoiSoHuu();
}
