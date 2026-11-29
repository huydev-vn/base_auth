using System.Xml.Linq;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>nuget.config: nguon goi va packageSourceMapping (git-ci.md ghi repo <c>huydev-vn/base_auth</c>).</summary>
public sealed class NuGetConfigTests
{
    private const string NguonGitHub = "https://nuget.pkg.github.com/huydev-vn/index.json";
    private const string NguonNuGetOrg = "https://api.nuget.org/v3/index.json";

    private static XDocument Doc() => XDocument.Load(Path.Combine(ThuMucRepo.Goc, "nuget.config"));

    [Fact]
    public void NuGetConfig_KhiDocNguon_XoaNguonMacDinhVaChiCoHaiNguon()
    {
        var goc = Doc().Root!.Element("packageSources")!;

        goc.Elements("clear").ShouldHaveSingleItem();
        goc.Elements("add").ToDictionary(p => p.Attribute("key")!.Value, p => p.Attribute("value")!.Value, StringComparer.Ordinal)
            .Values.ShouldBe([NguonNuGetOrg, NguonGitHub], ignoreOrder: true);
    }

    [Fact]
    public void NuGetConfig_KhiDocMapping_MoiNguonCoMappingVaBaoPhuDungMau()
    {
        var doc = Doc();
        var nguon = doc.Root!.Element("packageSources")!.Elements("add").Select(p => p.Attribute("key")!.Value).ToList();
        var mapping = doc.Root.Element("packageSourceMapping")!.Elements("packageSource")
            .ToDictionary(p => p.Attribute("key")!.Value, p => p.Elements("package").Select(g => g.Attribute("pattern")!.Value).ToList(), StringComparer.Ordinal);

        mapping.Keys.ShouldBe(nguon, ignoreOrder: true);
        var khoaGitHub = doc.Root.Element("packageSources")!.Elements("add").Single(p => string.Equals(p.Attribute("value")!.Value, NguonGitHub, StringComparison.Ordinal)).Attribute("key")!.Value;
        var khoaNuGetOrg = doc.Root.Element("packageSources")!.Elements("add").Single(p => string.Equals(p.Attribute("value")!.Value, NguonNuGetOrg, StringComparison.Ordinal)).Attribute("key")!.Value;
        mapping[khoaGitHub].ShouldBe(["BaseAuth.*"]);
        mapping[khoaNuGetOrg].ShouldBe(["*"]);
    }

    [Fact]
    public void NuGetConfig_KhiQuet_KhongChuaThongTinXacThucDangVanBan()
    {
        var doc = Doc();
        var matKhau = doc.Descendants("add").Where(p => p.Attribute("key")?.Value is "ClearTextPassword" or "Password");

        matKhau.ShouldAllBe(p => p.Attribute("value")!.Value.StartsWith('%') && p.Attribute("value")!.Value.EndsWith('%'));
    }

    [Fact]
    public void NuGetConfig_KhiDocChuThich_GhiHuongDanXacThucCi()
    {
        var chuThich = string.Concat(Doc().DescendantNodes().OfType<XComment>().Select(c => c.Value));

        chuThich.ShouldContain("GITHUB_TOKEN");
        chuThich.ShouldContain("packages: read");
    }
}
