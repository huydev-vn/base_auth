using System.Reflection;
using System.Text.RegularExpressions;
using BaseAuth.ArchitectureTests;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests.Routing;

/// <summary>
/// Bang nghiem thu <c>GD2-KT-02</c> (nhu <c>GD2-KT-01</c> cho quy tac HTTP): tung ma DT-API-01 -> 10, DT-QH-04, DT-KHAC-06, DT-KHAC-11, KTB-AT-26 -> ten test. Doi chieu bang reflection tren phuong thuc test that;
/// ma khong du test phai ghi phan chua phu kem goi so huu. Bang in ra o dau ra test de dan vao PR.
/// </summary>
public sealed partial class BangQuyTacHttpTests(ITestOutputHelper dauRa)
{
    private static readonly Assembly AssemblyTest = typeof(BangQuyTacHttpTests).Assembly;

    // Ma dat-ten.md phan HTTP theo pham vi GD2-KT-02 (lo-trinh.md): DT-API-01 -> 10, DT-QH-04, DT-KHAC-06, DT-KHAC-11.
    private static readonly string[] MaDatTenPhamVi =
    [
        "DT-API-01", "DT-API-02", "DT-API-03", "DT-API-04", "DT-API-05", "DT-API-06", "DT-API-07", "DT-API-08", "DT-API-09", "DT-API-10",
        "DT-QH-04", "DT-KHAC-06", "DT-KHAC-11",
    ];

    [Fact]
    public void DatTenHttp_KhiDoiChieuDatTen_MoiMaCoTestThatHoacLyDoChuaPhu()
    {
        var luat = File.ReadAllText(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "dat-ten.md"));
        var maTaiLieu = DongKhaiBaoDt().Matches(luat).Select(m => m.Groups["ma"].Value).ToHashSet(StringComparer.Ordinal);

        MaDatTenPhamVi.Where(m => !maTaiLieu.Contains(m)).ShouldBeEmpty("Ma pham vi khong con trong dat-ten.md; cap nhat MaDatTenPhamVi");
        KiemTraBang(MaDatTenPhamVi, BangQuyTacHttp.DatTen);
        InBang(BangQuyTacHttp.DatTen);
    }

    [Fact]
    public void KtbAt26_KhiDoiChieuKienTrucBackend_CoDongKhaiBaoVaTestThat()
    {
        var luat = File.ReadAllText(Path.Combine(ThuMucRepo.Goc, "docs", "rules", "kien-truc-backend.md"));

        DongKhaiBaoKtbAt26().IsMatch(luat).ShouldBeTrue("kien-truc-backend.md khong con dong KTB-AT-26.");
        KiemTraBang(["KTB-AT-26"], BangQuyTacHttp.KtbAt);
        InBang(BangQuyTacHttp.KtbAt);
    }

    [Fact]
    public void BangQuyTacHttp_KhiThamChieuKhongPhaiTestHoacKhongTonTai_BiTuChoi()
    {
        LaPhuongThucTest("DuongDanEndpointTests.RouteApi_KhiDungBayDangDtApi01_KhongViPham").ShouldBeTrue();
        LaPhuongThucTest("BangQuyTacHttpTests.LaPhuongThucTest").ShouldBeFalse();
        LaPhuongThucTest("LuatDuongDan.KiemTraRouteApi").ShouldBeFalse();
        LaPhuongThucTest("DuongDanEndpointTests.Khong_TonTai").ShouldBeFalse();
        LaPhuongThucTest("KhongCoLop.Khong_TonTai").ShouldBeFalse();
    }

    private static void KiemTraBang(IEnumerable<string> maTaiLieu, IReadOnlyDictionary<string, QuyTac> bang)
    {
        var danhSach = maTaiLieu.ToList();
        danhSach.Where(m => !bang.ContainsKey(m)).ShouldBeEmpty("Ma co trong pham vi nhung khong co trong bang anh xa");
        bang.Keys.Where(m => !danhSach.Contains(m)).ShouldBeEmpty("Ma co trong bang anh xa nhung khong con trong pham vi");

        foreach (var (ma, quyTac) in bang)
        {
            foreach (var ten in quyTac.Test)
            {
                LaPhuongThucTest(ten).ShouldBeTrue($"{ma}: '{ten}' khong phai phuong thuc [Fact]/[Theory] (duy nhat) trong project test");
            }

            quyTac.Test.Length.ShouldBeGreaterThan(0, $"{ma}: phai co it nhat mot test that");
            if (quyTac.PhanChuaPhu is not null)
            {
                MaCoNguoiSoHuu().IsMatch(quyTac.PhanChuaPhu).ShouldBeTrue($"{ma}: phan chua phu phai neu ma CH-nn hoac goi so huu GDn-...: {quyTac.PhanChuaPhu}");
            }
        }
    }

    private static bool LaPhuongThucTest(string ten) =>
        TimPhuongThucTest(ten) is { } phuongThuc && phuongThuc.GetCustomAttributes<FactAttribute>(inherit: true).Any();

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
            dauRa.WriteLine($"| {ma} | {string.Join("; ", quyTac.Test)} | {quyTac.PhanChuaPhu ?? string.Empty} |");
        }
    }

    [GeneratedRegex(@"^- \*\*(?<ma>DT-[A-Z]+-\d+)", RegexOptions.ExplicitCapture | RegexOptions.Multiline, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DongKhaiBaoDt();

    [GeneratedRegex(@"^- \*\*KTB-AT-26\*\*", RegexOptions.ExplicitCapture | RegexOptions.Multiline, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DongKhaiBaoKtbAt26();

    [GeneratedRegex(@"CH-\d+|GD\d-(\*|[A-Z]+(-\d+)?)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MaCoNguoiSoHuu();
}
