using System.Text.Json;

namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>KTB-AT-27: <c>BaseAuth.Bff</c> chi tham chieu project cho phep va do thi goi da giai (gom bac cau) khong co goi cam.</summary>
internal static class BffLuat
{
    private static readonly string[] ProjectChoPhep = ["BaseAuth.ServiceDefaults", "BaseAuth.Foundation.Api"];

    private static readonly string[] TienToGoiCam = ["Microsoft.EntityFrameworkCore", "Npgsql", "OpenIddict", "Quartz", "Duende"];

    /// <summary>
    /// Vi pham KTB-AT-27. <paramref name="thamChieuProject"/>: ten project trong <c>.csproj</c>; <paramref name="projectAssetsJson"/>: noi dung <c>obj/project.assets.json</c> sau restore.
    /// Luat noi "chi co" nen tap tham chieu phai la tap con cua {ServiceDefaults, Foundation.Api} va co ServiceDefaults (KTB-BFF-01); Foundation.Api them o GD4-BFF-01.
    /// </summary>
    public static List<string> KiemTraAt27(IEnumerable<string> thamChieuProject, string projectAssetsJson)
    {
        var viPham = new List<string>();
        var thamChieu = thamChieuProject.ToList();
        viPham.AddRange(thamChieu.Where(t => !ProjectChoPhep.Contains(t, StringComparer.Ordinal)).Select(t => $"KTB-AT-27: Bff tham chieu project ngoai danh sach ({t})"));
        if (!thamChieu.Contains("BaseAuth.ServiceDefaults", StringComparer.Ordinal))
        {
            viPham.Add("KTB-AT-27: Bff phai tham chieu BaseAuth.ServiceDefaults");
        }

        using var tai = JsonDocument.Parse(projectAssetsJson);
        if (!tai.RootElement.TryGetProperty("targets", out var targets) || targets.ValueKind != JsonValueKind.Object || !targets.EnumerateObject().Any())
        {
            viPham.Add("KTB-AT-27: project.assets.json khong co muc targets (chua restore?)");
            return viPham;
        }

        foreach (var khungDich in targets.EnumerateObject())
        {
            foreach (var goi in khungDich.Value.EnumerateObject())
            {
                var ten = goi.Name[..goi.Name.IndexOf('/', StringComparison.Ordinal)];
                if (goi.Value.TryGetProperty("type", out var loai) && string.Equals(loai.GetString(), "package", StringComparison.Ordinal)
                    && TienToGoiCam.Any(tienTo => ten.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase)))
                {
                    viPham.Add($"KTB-AT-27: do thi goi da giai cua Bff co goi cam ({goi.Name}) o {khungDich.Name}");
                }
            }
        }

        return viPham;
    }
}
