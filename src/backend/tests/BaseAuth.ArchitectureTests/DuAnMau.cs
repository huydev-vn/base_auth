using System.Diagnostics;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Dung project mau tam trong thu muc khong thuoc slnx (duoi <c>src/backend</c> nen nhan <c>Directory.Build.*</c>, <c>Directory.Packages.props</c>, <c>.editorconfig</c>
/// that), chay <c>dotnet</c> tren do roi xoa. Dung cho kiem chung build that cua rule, analyzer, bo sinh ma.
/// </summary>
internal static class DuAnMau
{
    /// <summary>Chay <c>dotnet build</c> (cau hinh Release) cho project mau.</summary>
    public static Task<(int MaThoat, string DauRa)> BuildAsync(string tenCsproj, string noiDungCsproj, IReadOnlyDictionary<string, string> cacTep) =>
        ChayAsync("build", tenCsproj, noiDungCsproj, cacTep);

    /// <summary>Chay <c>dotnet run</c> (cau hinh Release) cho project mau; ma thoat la ma thoat cua ung dung neu build duoc.</summary>
    public static Task<(int MaThoat, string DauRa)> ChayUngDungAsync(string tenCsproj, string noiDungCsproj, IReadOnlyDictionary<string, string> cacTep) =>
        ChayAsync("run", tenCsproj, noiDungCsproj, cacTep);

    private static async Task<(int MaThoat, string DauRa)> ChayAsync(string lenh, string tenCsproj, string noiDungCsproj, IReadOnlyDictionary<string, string> cacTep)
    {
        var thuMuc = Path.Combine(ThuMucRepo.Backend, ThuMucRepo.TenThuMucThu, Guid.CreateVersion7(TimeProvider.System.GetUtcNow()).ToString("N"));
        Directory.CreateDirectory(thuMuc);
        try
        {
            await File.WriteAllTextAsync(Path.Combine(thuMuc, tenCsproj), noiDungCsproj).ConfigureAwait(false);
            foreach (var (tenTep, noiDung) in cacTep)
            {
                await File.WriteAllTextAsync(Path.Combine(thuMuc, tenTep), noiDung).ConfigureAwait(false);
            }

            var thongTin = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = thuMuc,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            var duAn = string.Equals(lenh, "run", StringComparison.Ordinal) ? new[] { "--project", tenCsproj } : new[] { tenCsproj };
            foreach (var doiSo in new[] { lenh }.Concat(duAn).Concat(["-c", "Release", "--nologo", "-nodeReuse:false", "-p:UseSharedCompilation=false", "-p:RestoreLockedMode=false"]))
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
}
