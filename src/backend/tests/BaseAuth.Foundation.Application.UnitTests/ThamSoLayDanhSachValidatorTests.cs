using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Application.Querying;
using BaseAuth.Foundation.Domain.Results;
using FluentValidation;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

/// <summary>Bien cua API-09: page=0, pageSize=0, 101, tich 10 001; q 1..200 ky tu sau trim.</summary>
public sealed class ThamSoLayDanhSachValidatorTests
{
    private static readonly ThamSoLayDanhSachValidator Validator = new();

    [Fact]
    public void MacDinh_KhiKhongTruyenGi_PageMotPageSizeHaiMuoi()
    {
        var thamSo = new ThamSoLayDanhSach();

        thamSo.Page.ShouldBe(1);
        thamSo.PageSize.ShouldBe(20);
        thamSo.SoBanGhiBoQua.ShouldBe(0);
        Validator.Validate(thamSo).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 100)]
    [InlineData(100, 100)]
    [InlineData(10_000, 1)]
    [InlineData(500, 20)]
    public void Validate_KhiTrongBienHopLe_HopLe(int page, int pageSize)
    {
        Validator.Validate(new ThamSoLayDanhSach { Page = page, PageSize = pageSize }).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void SoBanGhiBoQua_KhiTrangBaCoHaiMuoi_LaBonMuoi()
    {
        new ThamSoLayDanhSach { Page = 3, PageSize = 20 }.SoBanGhiBoQua.ShouldBe(40);
    }

    [Fact]
    public void Validate_KhiPageBangKhong_LoiViPhamGiaTriToiThieuODamPage()
    {
        var ketQua = Validator.Validate(new ThamSoLayDanhSach { Page = 0 });

        var loi = ketQua.Errors.ShouldHaveSingleItem();
        loi.PropertyName.ShouldBe("Page");
        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamGiaTriToiThieu);
        loi.CustomState.ShouldBe(LoaiViTriLoi.ThamSo);
    }

    [Fact]
    public void Validate_KhiPageSizeBangKhong_LoiViPhamGiaTriToiThieu()
    {
        var loi = Validator.Validate(new ThamSoLayDanhSach { PageSize = 0 }).Errors.ShouldHaveSingleItem();

        loi.PropertyName.ShouldBe("PageSize");
        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamGiaTriToiThieu);
    }

    [Fact]
    public void Validate_KhiPageSizeMotTramLinhMot_LoiViPhamGiaTriToiDaKhongAmThamCat()
    {
        var loi = Validator.Validate(new ThamSoLayDanhSach { PageSize = 101 }).Errors.ShouldHaveSingleItem();

        loi.PropertyName.ShouldBe("PageSize");
        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamGiaTriToiDa);
    }

    [Theory]
    [InlineData(101, 100)]
    [InlineData(10_001, 1)]
    [InlineData(501, 20)]
    public void Validate_KhiTichVuotMuoiNgan_LoiViPhamGiaTriToiDaODamPage(int page, int pageSize)
    {
        var loi = Validator.Validate(new ThamSoLayDanhSach { Page = page, PageSize = pageSize }).Errors.ShouldHaveSingleItem();

        loi.PropertyName.ShouldBe("Page");
        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamGiaTriToiDa);
        loi.CustomState.ShouldBe(LoaiViTriLoi.ThamSo);
        loi.FormattedMessagePlaceholderValues["ComparisonValue"].ShouldBe(10_000L / pageSize);
    }

    [Fact]
    public void Validate_KhiTichVuotNhungPageSizeSai_KhongBaoThemLoiTich()
    {
        var ketQua = Validator.Validate(new ThamSoLayDanhSach { Page = 1_000_000, PageSize = 101 });

        ketQua.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe("PageSize");
    }

    [Fact]
    public void Validate_KhiNhieuThamSoSai_TraMoiViPhamMotLan()
    {
        var ketQua = Validator.Validate(new ThamSoLayDanhSach { Page = 0, PageSize = 500, Q = new string('a', 201) });

        ketQua.Errors.Select(e => e.PropertyName).ShouldBe(["Page", "PageSize", "Q"], ignoreOrder: true);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("  abc  ")]
    public void Validate_KhiQHopLeSauTrim_HopLe(string q)
    {
        var thamSo = new ThamSoLayDanhSach { Q = q };

        Validator.Validate(thamSo).IsValid.ShouldBeTrue();
        thamSo.TuKhoa.ShouldBe(q.Trim());
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void Validate_KhiQRongSauTrim_LoiViPhamDoDaiToiThieuODamQ(string q)
    {
        var loi = Validator.Validate(new ThamSoLayDanhSach { Q = q }).Errors.ShouldHaveSingleItem();

        loi.PropertyName.ShouldBe("Q");
        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamDoDaiToiThieu);
    }

    [Fact]
    public void Validate_KhiQDaiHonHaiTramSauTrim_LoiViPhamDoDaiToiDa()
    {
        var loi = Validator.Validate(new ThamSoLayDanhSach { Q = new string('a', 201) }).Errors.ShouldHaveSingleItem();

        loi.ErrorCode.ShouldBe(MaLoiTruong.ViPhamDoDaiToiDa);
        Validator.Validate(new ThamSoLayDanhSach { Q = " " + new string('a', 200) + " " }).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void TuKhoa_KhiKhongCoQ_LaNull()
    {
        new ThamSoLayDanhSach().TuKhoa.ShouldBeNull();
    }

    [Fact]
    public void LaSapXepHopLe_KhiSortSai_LoiGiaTriKhongHopLeODamSort()
    {
        var validator = new SapXepValidatorMau(["ten", "ma"]);

        validator.Validate(new SapXepMau("ten,-ma")).IsValid.ShouldBeTrue();
        validator.Validate(new SapXepMau(null)).IsValid.ShouldBeTrue();
        var loi = validator.Validate(new SapXepMau("khongTonTai")).Errors.ShouldHaveSingleItem();
        loi.ErrorCode.ShouldBe(MaLoiTruong.GiaTriKhongHopLe);
        loi.CustomState.ShouldBe(LoaiViTriLoi.ThamSo);
        loi.PropertyName.ShouldBe("Sort");
    }

    private sealed record SapXepMau(string? Sort);

    private sealed class SapXepValidatorMau : AbstractValidator<SapXepMau>
    {
        public SapXepValidatorMau(string[] truongChoPhep) => RuleFor(x => x.Sort).LaSapXepHopLe(truongChoPhep);
    }
}
