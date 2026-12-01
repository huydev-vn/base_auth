using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// ADR-0023 muc Kiem chung (CI), BM-BI-03: <c>IDataProtector</c>/<c>CreateProtector</c> chi duoc dung trong lop boc khoa du lieu va kho key ring
/// (<c>Foundation.Infrastructure/Encryption/</c>); ma san pham khac khong tu tao protector (muc dich Data Protection dung chung, lo vat lieu khoa). Doc nguon, bo qua chu thich.
/// </summary>
public sealed partial class PhamViDataProtectorTests
{
    private static readonly string[] ThuMucChoPhep =
    [
        Path.Combine("Foundation", "BaseAuth.Foundation.Infrastructure", "Encryption") + Path.DirectorySeparatorChar,
    ];

    [Fact]
    public void MaSanPham_KhiQuetNguon_ChiThuMucEncryptionDungIDataProtector()
    {
        var viPham = ThuMucRepo.LietKeTep(ThuMucRepo.Backend, "*.cs")
            .Where(tep => !ThuMucRepo.NamTrongTests(tep))
            .Where(tep => !ThuMucChoPhep.Any(thuMuc => Path.GetRelativePath(ThuMucRepo.Backend, tep).StartsWith(thuMuc, StringComparison.Ordinal)))
            .SelectMany(tep => TimViPham(File.ReadAllLines(tep)).Select(dong => $"{Path.GetRelativePath(ThuMucRepo.Goc, tep)}:{dong}"))
            .ToList();

        viPham.ShouldBeEmpty("Chi Foundation.Infrastructure/Encryption duoc tao/dung IDataProtector (ADR-0023, BM-BI-03).");
    }

    [Fact]
    public void ThuMucEncryption_KhiQuetNguon_CoDungIDataProtector()
    {
        // Chong test rong: neu thu muc cho phep doi ten/di chuyen thi test tren khong con kiem gi.
        var tep = ThuMucRepo.LietKeTep(Path.Combine(ThuMucRepo.Backend, ThuMucChoPhep[0]), "*.cs");

        tep.SelectMany(t => TimViPham(File.ReadAllLines(t))).ShouldNotBeEmpty();
    }

    [Theory]
    [InlineData("var p = provider.CreateProtector(\"x\");", true)]
    [InlineData("private readonly IDataProtector _protector;", true)]
    [InlineData("services.AddDataProtection();", false)]
    [InlineData("// goi CreateProtector o day", false)]
    [InlineData("/// <see cref=\"IDataProtector\"/>", false)]
    public void TimViPham_KhiGapDongMau_PhatHienDung(string dong, bool coViPham)
    {
        TimViPham([dong]).Any().ShouldBe(coViPham);
    }

    private static IEnumerable<int> TimViPham(string[] dongNguon)
    {
        for (var i = 0; i < dongNguon.Length; i++)
        {
            var dong = dongNguon[i].TrimStart();
            if (dong.StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            if (MauDataProtector().IsMatch(dong))
            {
                yield return i + 1;
            }
        }
    }

    [GeneratedRegex(@"\b(CreateProtector\s*\(|IDataProtector\b|IPersistedDataProtector\b|ITimeLimitedDataProtector\b)", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauDataProtector();
}
