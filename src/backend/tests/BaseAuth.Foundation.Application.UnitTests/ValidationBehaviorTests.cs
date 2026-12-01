using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using FluentValidation;
using Mediator;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

/// <summary>Nghiem thu GD2-BB-02: request khong hop le khong toi handler; moi vi pham tra mot lan theo API-08.</summary>
public sealed class ValidationBehaviorTests
{
    private sealed record TaoMauCommand(string? Ten, int SoLuong, string?[]? DanhSach, string? KhoaIdempotency) : ICommand<Result>;

    private sealed record TaoMauCoGiaTriCommand(string? Ten) : ICommand<Result<Guid>>;

    private sealed record TraVeSoCommand(string? Ten) : ICommand<int>;

    private sealed record KhongValidatorCommand : ICommand<Result>;

    private sealed class TaoMauValidator : AbstractValidator<TaoMauCommand>
    {
        public TaoMauValidator()
        {
            RuleFor(x => x.Ten).NotEmpty().WithErrorCode(MaLoiTruong.KhongCoGiaTri)
                .MaximumLength(5).WithErrorCode(MaLoiTruong.ViPhamDoDaiToiDa);
            RuleFor(x => x.SoLuong).GreaterThanOrEqualTo(1).WithErrorCode(MaLoiTruong.ViPhamGiaTriToiThieu);
            RuleForEach(x => x.DanhSach).NotEmpty().WithErrorCode(MaLoiTruong.KhongCoGiaTri);
            RuleFor(x => x.KhoaIdempotency).NotEmpty().WithErrorCode(MaLoiTruong.KhongCoGiaTri).WithState(_ => LoaiViTriLoi.ThamSo);
        }
    }

    private sealed class TaoMauThemValidator : AbstractValidator<TaoMauCommand>
    {
        public TaoMauThemValidator() =>
            RuleFor(x => x.SoLuong).LessThanOrEqualTo(10).WithErrorCode(MaLoiTruong.ViPhamGiaTriToiDa);
    }

    private sealed class KhongCodeValidator : AbstractValidator<TaoMauCommand>
    {
        public KhongCodeValidator() =>
            RuleFor(x => x).Custom((_, nguCanh) => nguCanh.AddFailure("Ten", "loi tu do"));
    }

    private sealed class CoGiaTriValidator : AbstractValidator<TaoMauCoGiaTriCommand>
    {
        public CoGiaTriValidator() => RuleFor(x => x.Ten).NotEmpty().WithErrorCode(MaLoiTruong.KhongCoGiaTri);
    }

    private sealed class TraVeSoValidator : AbstractValidator<TraVeSoCommand>
    {
        public TraVeSoValidator() => RuleFor(x => x.Ten).NotEmpty().WithErrorCode(MaLoiTruong.KhongCoGiaTri);
    }

    private static readonly TaoMauCommand HopLe = new("abc", 1, ["a"], "khoa-1");

    [Fact]
    public async Task Handle_KhiRequestKhongHopLe_KhongToiHandlerVaTraLoiKhongHopLeDayDuBonViPham()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator()]);
        var soLanGoi = 0;
        var yeuCau = new TaoMauCommand(null, 0, ["a", "", "c"], null);

        var ketQua = await behavior.Handle(yeuCau, (_, _) => { soLanGoi++; return ValueTask.FromResult(Result.ThanhCong()); }, TestContext.Current.CancellationToken);

        soLanGoi.ShouldBe(0);
        ketQua.LaThatBai.ShouldBeTrue();
        ketQua.Loi.MaLoi.ShouldBe("HeThong.Request.KhongHopLe");
        ketQua.Loi.Loai.ShouldBe(LoaiLoi.KhongHopLe);
        ketQua.Loi.TieuDe.ShouldBe("Yêu cầu không hợp lệ");
        var danhSach = ketQua.Loi.DanhSachLoiTruong;
        danhSach.Count.ShouldBe(4);
        danhSach.ShouldContain(l => l.LoaiViTri == LoaiViTriLoi.ThanRequest && l.ViTri == "#/ten" && l.MaLoi == MaLoiTruong.KhongCoGiaTri);
        danhSach.ShouldContain(l => l.LoaiViTri == LoaiViTriLoi.ThanRequest && l.ViTri == "#/soLuong" && l.MaLoi == MaLoiTruong.ViPhamGiaTriToiThieu);
        danhSach.ShouldContain(l => l.LoaiViTri == LoaiViTriLoi.ThanRequest && l.ViTri == "#/danhSach/1" && l.MaLoi == MaLoiTruong.KhongCoGiaTri);
        danhSach.ShouldContain(l => l.LoaiViTri == LoaiViTriLoi.ThamSo && l.ViTri == "khoaIdempotency" && l.MaLoi == MaLoiTruong.KhongCoGiaTri);
    }

    [Fact]
    public async Task Handle_KhiViPhamGiaTriToiThieu_GioiHanCoGiaTriToiThieu()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator()]);

        var ketQua = await behavior.Handle(HopLe with { SoLuong = 0 }, (_, _) => ValueTask.FromResult(Result.ThanhCong()), TestContext.Current.CancellationToken);

        var loi = ketQua.Loi.DanhSachLoiTruong.ShouldHaveSingleItem();
        loi.GioiHan["giaTriToiThieu"].ShouldBe(1);
    }

    [Fact]
    public async Task Handle_KhiViPhamDoDaiToiDa_GioiHanCoDoDaiToiDa()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator()]);

        var ketQua = await behavior.Handle(HopLe with { Ten = "abcdefghij" }, (_, _) => ValueTask.FromResult(Result.ThanhCong()), TestContext.Current.CancellationToken);

        var loi = ketQua.Loi.DanhSachLoiTruong.ShouldHaveSingleItem();
        loi.ViTri.ShouldBe("#/ten");
        loi.MaLoi.ShouldBe(MaLoiTruong.ViPhamDoDaiToiDa);
        loi.GioiHan["doDaiToiDa"].ShouldBe(5);
    }

    [Fact]
    public async Task Handle_KhiHopLe_GoiHandlerDungMotLanVaTraKetQuaCuaHandler()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator()]);
        var soLanGoi = 0;

        var ketQua = await behavior.Handle(HopLe, (_, _) => { soLanGoi++; return ValueTask.FromResult(Result.ThanhCong()); }, TestContext.Current.CancellationToken);

        soLanGoi.ShouldBe(1);
        ketQua.LaThanhCong.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_KhiKhongCoValidator_DiQuaNguyenVen()
    {
        var behavior = new ValidationBehavior<KhongValidatorCommand, Result>([]);
        var soLanGoi = 0;

        var ketQua = await behavior.Handle(new KhongValidatorCommand(), (_, _) => { soLanGoi++; return ValueTask.FromResult(Result.ThanhCong()); }, TestContext.Current.CancellationToken);

        soLanGoi.ShouldBe(1);
        ketQua.LaThanhCong.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_KhiNhieuValidator_GomViPhamCuaTatCa()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator(), new TaoMauThemValidator()]);

        var ketQua = await behavior.Handle(HopLe with { SoLuong = 50, Ten = null }, (_, _) => ValueTask.FromResult(Result.ThanhCong()), TestContext.Current.CancellationToken);

        ketQua.Loi.DanhSachLoiTruong.Select(l => l.ViTri).ShouldBe(["#/ten", "#/soLuong"], ignoreOrder: true);
        ketQua.Loi.DanhSachLoiTruong.Single(l => string.Equals(l.ViTri, "#/soLuong", StringComparison.Ordinal)).MaLoi.ShouldBe(MaLoiTruong.ViPhamGiaTriToiDa);
    }

    [Fact]
    public async Task Handle_KhiViPhamKhongCoErrorCode_DungMaKhongHopLeChung()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new KhongCodeValidator()]);

        var ketQua = await behavior.Handle(HopLe, (_, _) => ValueTask.FromResult(Result.ThanhCong()), TestContext.Current.CancellationToken);

        ketQua.Loi.DanhSachLoiTruong.ShouldHaveSingleItem().MaLoi.ShouldBe(MaLoiTruong.KhongHopLe);
    }

    [Fact]
    public async Task Handle_KhiPhanHoiLaResultCoGiaTri_TraResultCoGiaTriThatBaiVaKhongToiHandler()
    {
        var behavior = new ValidationBehavior<TaoMauCoGiaTriCommand, Result<Guid>>([new CoGiaTriValidator()]);
        var soLanGoi = 0;

        var ketQua = await behavior.Handle(new TaoMauCoGiaTriCommand(null), (_, _) => { soLanGoi++; return ValueTask.FromResult(Result.ThanhCong(Guid.Empty)); }, TestContext.Current.CancellationToken);

        soLanGoi.ShouldBe(0);
        ketQua.LaThatBai.ShouldBeTrue();
        ketQua.Loi.MaLoi.ShouldBe("HeThong.Request.KhongHopLe");
        ketQua.Loi.DanhSachLoiTruong.ShouldHaveSingleItem().ViTri.ShouldBe("#/ten");
    }

    [Fact]
    public async Task Handle_KhiPhanHoiKhongPhaiResultVaKhongHopLe_NemValidationExceptionVaKhongToiHandler()
    {
        var behavior = new ValidationBehavior<TraVeSoCommand, int>([new TraVeSoValidator()]);
        var soLanGoi = 0;

        await Should.ThrowAsync<ValidationException>(() =>
            behavior.Handle(new TraVeSoCommand(null), (_, _) => { soLanGoi++; return ValueTask.FromResult(1); }, TestContext.Current.CancellationToken).AsTask()).ConfigureAwait(true);

        soLanGoi.ShouldBe(0);
    }

    [Fact]
    public async Task Handle_KhiNextNull_NemArgumentNullException()
    {
        var behavior = new ValidationBehavior<TaoMauCommand, Result>([new TaoMauValidator()]);

        await Should.ThrowAsync<ArgumentNullException>(() =>
            behavior.Handle(HopLe, null!, TestContext.Current.CancellationToken).AsTask()).ConfigureAwait(true);
    }
}
