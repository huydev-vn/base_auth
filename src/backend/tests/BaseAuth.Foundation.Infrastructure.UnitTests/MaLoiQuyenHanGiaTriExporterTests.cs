using System.Text.Json;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

/// <summary>DT-I18N-03: xuat ma loi, permission code, enum cho frontend.</summary>
public sealed class MaLoiQuyenHanGiaTriExporterTests
{
    private static readonly System.Reflection.Assembly[] AssemblyFoundation = [typeof(MaLoiTruong).Assembly, typeof(LoaiSuKien).Assembly];

    [Fact]
    public void Tao_KhiXetAssemblyFoundation_ChuaMaLoiTruongVaEnumContracts()
    {
        using var tai = JsonDocument.Parse(MaLoiQuyenHanGiaTriExporter.Tao(AssemblyFoundation));

        var maLoi = tai.RootElement.GetProperty("maLoi").EnumerateArray().Select(p => p.GetString()).ToList();
        maLoi.ShouldContain(MaLoiTruong.KhongHopLe, StringComparer.Ordinal);
        maLoi.ShouldContain(MaLoiTruong.ViPhamDoDaiToiDa, StringComparer.Ordinal);
        maLoi.Count.ShouldBe(8);

        var giaTri = tai.RootElement.GetProperty("giaTri");
        giaTri.GetProperty(nameof(LoaiSuKien)).GetArrayLength().ShouldBe(Enum.GetValues<LoaiSuKien>().Length);
        giaTri.GetProperty(nameof(MucDo)).EnumerateArray().Select(p => p.GetString()).ShouldBe(["BinhThuong", "CanhBao", "NghiemTrong"]);
        giaTri.TryGetProperty(nameof(QuyTacChe), out _).ShouldBeFalse("Chi enum trong assembly *.Contracts duoc xuat.");
    }

    [Fact]
    public void Tao_KhiChayHaiLan_CungNoiDungOnDinhKetThucBangLf()
    {
        var lanMot = MaLoiQuyenHanGiaTriExporter.Tao(AssemblyFoundation);
        var lanHai = MaLoiQuyenHanGiaTriExporter.Tao(AssemblyFoundation.Reverse());

        lanMot.ShouldBe(lanHai);
        lanMot.ShouldEndWith("}\n");
        lanMot.ShouldNotContain("\r");
    }

    [Fact]
    public void Tao_KhiAssemblyNgoaiDuAn_BoQua()
    {
        using var tai = JsonDocument.Parse(MaLoiQuyenHanGiaTriExporter.Tao([typeof(string).Assembly]));

        tai.RootElement.GetProperty("maLoi").GetArrayLength().ShouldBe(0);
        tai.RootElement.GetProperty("giaTri").EnumerateObject().ShouldBeEmpty();
    }

    [Fact]
    public void XuatRaTep_KhiNoiDungKhongDoi_KhongGhiLai()
    {
        var thuMuc = Path.Combine(Path.GetTempPath(), "ba-xuat-" + Guid.CreateVersion7(new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero)).ToString("N"));
        var tep = Path.Combine(thuMuc, "con", "ket-qua.json");
        try
        {
            MaLoiQuyenHanGiaTriExporter.XuatRaTep(typeof(LoaiSuKien).Assembly, tep).ShouldBeTrue();
            MaLoiQuyenHanGiaTriExporter.XuatRaTep(typeof(LoaiSuKien).Assembly, tep).ShouldBeFalse();
            File.ReadAllText(tep).ShouldContain("LoaiSuKien");
        }
        finally
        {
            Directory.Delete(thuMuc, recursive: true);
        }
    }
}
