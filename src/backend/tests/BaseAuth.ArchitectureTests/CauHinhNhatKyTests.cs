using System.Text.Json;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// NK-11, NK-21 (docs/rules/nhat-ky.md): doc <c>appsettings*.json</c> cua host Api, Bff: muc log toi thieu va ghi de dung gia tri chot, khong sink tep, khong muc
/// <c>Debug</c>/<c>Verbose</c> ngoai <c>appsettings.Development.json</c>, khong ghi de namespace <c>BaseAuth</c> cao hon <c>Information</c>.
/// </summary>
public sealed class CauHinhNhatKyTests
{
    private static readonly string[] GhiDeBatBuocWarning =
        ["Microsoft.AspNetCore", "Microsoft.EntityFrameworkCore", "System.Net.Http.HttpClient", "Yarp", "Quartz", "OpenIddict"];

    private static readonly string[] MucThap = ["Debug", "Verbose"];

    private static readonly string[] MucCaoHonInformation = ["Warning", "Error", "Fatal"];

    private static IEnumerable<string> TepCauHinhHost() =>
        Directory.EnumerateFiles(Path.Combine(ThuMucRepo.Backend, "Hosts"), "appsettings*.json", SearchOption.AllDirectories)
            .Where(t => !t.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                && !t.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal));

    private static JsonElement? LaySerilog(string tep)
    {
        using var tai = JsonDocument.Parse(File.ReadAllText(tep));
        return tai.RootElement.TryGetProperty("Serilog", out var serilog) ? serilog.Clone() : null;
    }

    [Fact]
    public void AppSettingsApi_KhiDoc_MucToiThieuVaGhiDeDungNk21()
    {
        var serilog = LaySerilog(Path.Combine(ThuMucRepo.Backend, "Hosts", "BaseAuth.Api", "appsettings.json")).ShouldNotBeNull();
        var mucToiThieu = serilog.GetProperty("MinimumLevel");

        mucToiThieu.GetProperty("Default").GetString().ShouldBe("Information");
        var ghiDe = mucToiThieu.GetProperty("Override");
        foreach (var ten in GhiDeBatBuocWarning)
        {
            ghiDe.GetProperty(ten).GetString().ShouldBe("Warning", $"Ghi de {ten} = Warning (NK-21).");
        }
    }

    [Fact]
    public void AppSettingsHost_KhiDocMoiTep_KhongSinkTepVaKhongMucDebugNgoaiDevelopment()
    {
        foreach (var tep in TepCauHinhHost())
        {
            var serilog = LaySerilog(tep);
            if (serilog is null)
            {
                continue;
            }

            var noiDung = serilog.Value.GetRawText();
            noiDung.ShouldNotContain("\"File\"", Case.Insensitive, $"{tep}: khong sink tep trong container (CD3-MC-03, NK-11).");
            noiDung.ShouldNotContain("PostgreSQL", Case.Insensitive, $"{tep}: khong sink ghi PostgreSQL (NK-11).");
            if (serilog.Value.TryGetProperty("MinimumLevel", out var mucToiThieu))
            {
                KiemMuc(tep, mucToiThieu);
            }
        }
    }

    private static void KiemMuc(string tep, JsonElement mucToiThieu)
    {
        var laDevelopment = Path.GetFileName(tep).Equals("appsettings.Development.json", StringComparison.Ordinal);
        if (mucToiThieu.TryGetProperty("Default", out var macDinh) && !laDevelopment)
        {
            MucThap.Contains(macDinh.GetString(), StringComparer.Ordinal).ShouldBeFalse($"{tep}: Default khong duoc Debug/Verbose ngoai Development (NK-21).");
        }

        if (!mucToiThieu.TryGetProperty("Override", out var ghiDe))
        {
            return;
        }

        foreach (var cap in ghiDe.EnumerateObject())
        {
            if (!laDevelopment)
            {
                MucThap.Contains(cap.Value.GetString(), StringComparer.Ordinal).ShouldBeFalse($"{tep}: ghi de {cap.Name} khong duoc Debug/Verbose ngoai Development (NK-21).");
            }

            if (cap.Name.StartsWith("BaseAuth", StringComparison.Ordinal))
            {
                MucCaoHonInformation.Contains(cap.Value.GetString(), StringComparer.Ordinal).ShouldBeFalse($"{tep}: khong ghi de namespace BaseAuth cao hon Information (NK-21).");
            }
        }
    }
}
