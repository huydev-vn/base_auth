using System.Diagnostics;
using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Nghiem thu rieng GD2-KHUNG-01: lop vi pham co y (project mau dung tam trong thu muc khong thuoc slnx)
/// phai lam <c>dotnet build</c> loi dung ma rule; project sach phai build duoc.
/// </summary>
public sealed partial class ViPhamBuildTests
{
    private const string CsprojMau = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Library</OutputType>
          </PropertyGroup>
        </Project>
        """;

    public static TheoryData<string, string, string> CaViPham() => new()
    {
        { "IDE0130", "Mau.cs", "namespace Khac.Ten;\n\npublic sealed class Mau\n{\n}\n" },
        { "IDE0161", "Mau.cs", "namespace Fixture\n{\n    public sealed class Mau\n    {\n    }\n}\n" },
        { "MA0048", "Tep.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n}\n" },
        { "CA1707", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public int Ten_Sai { get; set; }\n}\n" },
        { "RCS1161", "Mau.cs", "namespace Fixture;\n\npublic enum Mau\n{\n    A,\n    B,\n}\n" },
        { "IDE1006", "Mau.cs", "namespace Fixture;\n\npublic interface Mau\n{\n}\n" },
        { "CA1715", "Mau.cs", "namespace Fixture;\n\npublic interface Mau\n{\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static DateTime Lay() => DateTime.UtcNow;\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static Guid Lay() => Guid.NewGuid();\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static void Ghi() => Console.WriteLine(1);\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static void Ghi() => Console.Write((object)\"a\");\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static void Ghi() => System.Diagnostics.Debug.Write(\"a\");\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static void Ghi() => throw new NotImplementedException();\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static System.Transactions.TransactionScope Mo() => new();\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static DateTime Lay() => DateTime.Now;\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static DateTime Lay() => DateTime.Today;\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static DateTimeOffset Lay() => DateTimeOffset.UtcNow;\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static DateTimeOffset Lay() => DateTimeOffset.Now;\n}\n" },
        { "RS0030", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static Guid Lay() => Guid.CreateVersion7();\n}\n" },
        { "CA1031", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public int Lay()\n    {\n        try\n        {\n            return int.Parse(\"1\", System.Globalization.CultureInfo.InvariantCulture);\n        }\n        catch (Exception)\n        {\n            return 0;\n        }\n    }\n}\n" },
        { "RCS1075", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static void Chay()\n    {\n        try\n        {\n            Console.Error.Flush();\n        }\n        catch (Exception)\n        {\n        }\n    }\n}\n" },
        { "CS4014", "Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public async Task ChayAsync()\n    {\n        Khac();\n        await Task.Delay(1);\n    }\n\n    private static Task Khac() => Task.CompletedTask;\n}\n" },
    };

    [Fact]
    public async Task DuAnMauSach_KhiBuild_ThanhCong()
    {
        var ketQua = await ChayBuildAsync("Mau.cs", "namespace Fixture;\n\npublic sealed class Mau\n{\n    public static int Lay() => 1;\n}\n");

        ketQua.MaThoat.ShouldBe(0, ketQua.DauRa);
    }

    [Theory]
    [MemberData(nameof(CaViPham))]
    public async Task DuAnMauViPham_KhiBuild_LoiDungMaRule(string maRule, string tenTep, string noiDung)
    {
        var ketQua = await ChayBuildAsync(tenTep, noiDung);

        ketQua.MaThoat.ShouldNotBe(0, ketQua.DauRa);
        MaLoi(maRule).IsMatch(ketQua.DauRa).ShouldBeTrue($"Khong thay 'error {maRule}' trong dau ra build:\n{ketQua.DauRa}");
    }

    private static async Task<(int MaThoat, string DauRa)> ChayBuildAsync(string tenTep, string noiDung)
    {
        var thuMuc = Path.Combine(ThuMucRepo.Backend, ThuMucRepo.TenThuMucThu, Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString("N"));
        Directory.CreateDirectory(thuMuc);
        try
        {
            await File.WriteAllTextAsync(Path.Combine(thuMuc, "Fixture.csproj"), CsprojMau).ConfigureAwait(false);
            await File.WriteAllTextAsync(Path.Combine(thuMuc, tenTep), noiDung).ConfigureAwait(false);

            var thongTin = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = thuMuc,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var doiSo in new[] { "build", "Fixture.csproj", "-c", "Release", "--nologo", "-nodeReuse:false", "-p:UseSharedCompilation=false", "-p:RestoreLockedMode=false" })
            {
                thongTin.ArgumentList.Add(doiSo);
            }

            using var tienTrinh = Process.Start(thongTin) ?? throw new InvalidOperationException("Khong chay duoc dotnet.");
            var doc = tienTrinh.StandardOutput.ReadToEndAsync();
            var docLoi = tienTrinh.StandardError.ReadToEndAsync();
            await tienTrinh.WaitForExitAsync().ConfigureAwait(false);
            return (tienTrinh.ExitCode, await doc.ConfigureAwait(false) + await docLoi.ConfigureAwait(false));
        }
        finally
        {
            Directory.Delete(thuMuc, recursive: true);
        }
    }

    private static Regex MaLoi(string maRule) => new($@"error {Regex.Escape(maRule)}\b", RegexOptions.None, TimeSpan.FromSeconds(5));
}
