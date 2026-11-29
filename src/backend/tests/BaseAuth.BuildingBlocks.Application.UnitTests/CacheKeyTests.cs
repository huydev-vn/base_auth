using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Application.UnitTests;

public sealed class CacheKeyTests
{
    [Theory]
    [InlineData("PhanQuyen", "VaiTro", "phan-quyen:vai-tro")]
    [InlineData("ToChuc", "DonViCapDuoi", "to-chuc:don-vi-cap-duoi")]
    [InlineData("NhatKy", "NhatKyAnNinh", "nhat-ky:nhat-ky-an-ninh")]
    [InlineData("DinhDanh", "TaiKhoan", "dinh-danh:tai-khoan")]
    [InlineData("CauHinh", "IPCho", "cau-hinh:ip-cho")]
    [InlineData("TepTin", "Oidc2Client", "tep-tin:oidc2-client")]
    public void TaoTag_KhiTenPascal_TraKebabCoDauHaiCham(string module, string khaiNiem, string mongDoi)
    {
        CacheKey.TaoTag(module, khaiNiem).ShouldBe(mongDoi);
    }

    [Fact]
    public void Tao_KhiGiaTriChuoi_TraKhoaTheoDtKhac08()
    {
        CacheKey.Tao("PhanQuyen", "QuyenHanChuThe", "abc-123").ShouldBe("phan-quyen:quyen-han-chu-the:abc-123");
    }

    [Fact]
    public void Tao_KhiGiaTriLaGuid_TraChuThuongDinhDangD()
    {
        var id = Guid.Parse("0197C0DE-1234-7ABC-8DEF-0123456789AB");

        CacheKey.Tao("PhanQuyen", "VaiTro", id).ShouldBe("phan-quyen:vai-tro:0197c0de-1234-7abc-8def-0123456789ab");
    }

    [Fact]
    public void Tao_KhiKhoaThuocTag_BatDauBangTag()
    {
        var tag = CacheKey.TaoTag("PhanQuyen", "VaiTro");

        CacheKey.Tao("PhanQuyen", "VaiTro", "x").ShouldStartWith(tag + ":");
    }

    [Theory]
    [InlineData("phanQuyen", "VaiTro")]
    [InlineData("Phan-Quyen", "VaiTro")]
    [InlineData("PhanQuyen", "")]
    [InlineData("PhanQuyen", "Vai Tro")]
    [InlineData("PhanQuyen", "Vai_Tro")]
    [InlineData("1PhanQuyen", "VaiTro")]
    public void TaoTag_KhiTenKhongPhaiPascal_NemArgumentException(string module, string khaiNiem)
    {
        Should.Throw<ArgumentException>(() => CacheKey.TaoTag(module, khaiNiem));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a:b")]
    [InlineData("a\nb")]
    public void Tao_KhiGiaTriRongHoacChuaKyTuCam_NemArgumentException(string giaTri)
    {
        Should.Throw<ArgumentException>(() => CacheKey.Tao("PhanQuyen", "VaiTro", giaTri));
    }

    [Fact]
    public void Tao_KhiGuidRong_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => CacheKey.Tao("PhanQuyen", "VaiTro", Guid.Empty));
    }

    [Fact]
    public void Tao_KhiThamSoNull_NemArgumentNullException()
    {
        Should.Throw<ArgumentNullException>(() => CacheKey.Tao(null!, "VaiTro", "x"));
        Should.Throw<ArgumentNullException>(() => CacheKey.Tao("PhanQuyen", "VaiTro", (string)null!));
    }
}
