using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using Mediator;
using Microsoft.Extensions.Logging;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests;

public sealed class LoggingBehaviorTests
{
    private sealed record DangNhapMauCommand(string TenDangNhap, string MatKhau) : ICommand<Result>;

    private sealed record TraVeSoCommand : ICommand<int>;


    private static readonly LoiMien LoiMauMien = new("PhanQuyen.VaiTro.MaDaTonTai", "Mã vai trò đã tồn tại", LoaiLoi.XungDot);

    [Fact]
    public async Task Handle_KhiThanhCong_GhiBatDauVaThanhCongVoiThoiGian()
    {
        var logger = new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result>>();
        var dongHo = new DongHoGia();
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result>(logger, dongHo);

        var ketQua = await behavior.Handle(
            new DangNhapMauCommand("nguoidung", "MatKhauBiMat!1"),
            (_, _) => { dongHo.Tien(TimeSpan.FromMilliseconds(250)); return ValueTask.FromResult(Result.ThanhCong()); },
            TestContext.Current.CancellationToken);

        ketQua.LaThanhCong.ShouldBeTrue();
        logger.DanhSachBanGhi.Select(b => (b.Muc, b.MaSuKien)).ShouldBe([(LogLevel.Debug, 1001), (LogLevel.Information, 1002)]);
        logger.DanhSachBanGhi[1].NoiDung.ShouldContain("DangNhapMauCommand");
        logger.DanhSachBanGhi[1].NoiDung.ShouldContain("250");
    }

    [Fact]
    public async Task Handle_KhiResultThatBai_GhiCanhBaoMaLoiVaTraNguyenKetQua()
    {
        var logger = new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result>>();
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result>(logger, new DongHoGia());

        var ketQua = await behavior.Handle(new DangNhapMauCommand("a", "b"), (_, _) => ValueTask.FromResult(Result.ThatBai(LoiMauMien)), TestContext.Current.CancellationToken);

        ketQua.Loi.ShouldBe(LoiMauMien);
        var ban = logger.DanhSachBanGhi.Last();
        ban.Muc.ShouldBe(LogLevel.Warning);
        ban.MaSuKien.ShouldBe(1003);
        ban.NoiDung.ShouldContain("PhanQuyen.VaiTro.MaDaTonTai");
        ban.NoiDung.ShouldContain("XungDot");
    }

    [Fact]
    public async Task Handle_KhiResultCoGiaTriThatBai_GhiCanhBaoMaLoi()
    {
        var logger = new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result<Guid>>>();
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result<Guid>>(logger, new DongHoGia());

        await behavior.Handle(new DangNhapMauCommand("a", "b"), (_, _) => ValueTask.FromResult(Result.ThatBai<Guid>(LoiMauMien)), TestContext.Current.CancellationToken);

        logger.DanhSachBanGhi.Last().MaSuKien.ShouldBe(1003);
    }

    [Fact]
    public async Task Handle_KhiPhanHoiKhongPhaiResult_GhiThanhCong()
    {
        var logger = new LoggerGia<LoggingBehavior<TraVeSoCommand, int>>();
        var behavior = new LoggingBehavior<TraVeSoCommand, int>(logger, new DongHoGia());

        var ketQua = await behavior.Handle(new TraVeSoCommand(), (_, _) => ValueTask.FromResult(7), TestContext.Current.CancellationToken);

        ketQua.ShouldBe(7);
        logger.DanhSachBanGhi.Last().MaSuKien.ShouldBe(1002);
    }

    [Fact]
    public async Task Handle_KhiHandlerNemException_GhiCanhBaoKieuExceptionVaNemLaiNguyenBan()
    {
        var logger = new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result>>();
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result>(logger, new DongHoGia());

        var ngoaiLe = await Should.ThrowAsync<InvalidOperationException>(() =>
            behavior.Handle(new DangNhapMauCommand("a", "b"), (_, _) => throw new InvalidOperationException("noi dung bi mat khong duoc ghi log"), TestContext.Current.CancellationToken).AsTask()).ConfigureAwait(true);

        ngoaiLe.ShouldNotBeNull();
        var ban = logger.DanhSachBanGhi.Last();
        ban.Muc.ShouldBe(LogLevel.Warning);
        ban.MaSuKien.ShouldBe(1004);
        ban.NoiDung.ShouldContain(nameof(InvalidOperationException));
        ban.NgoaiLe.ShouldBeNull();
        ban.NoiDung.ShouldNotContain("bi mat");
    }

    [Fact]
    public async Task Handle_KhiRequestChuaDuLieuNhayCam_KhongGhiNoiDungRequest()
    {
        var logger = new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result>>();
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result>(logger, new DongHoGia());

        await behavior.Handle(new DangNhapMauCommand("nguoidung-rieng-tu", "MatKhauBiMat!1"), (_, _) => ValueTask.FromResult(Result.ThanhCong()), TestContext.Current.CancellationToken);

        logger.DanhSachBanGhi.ShouldAllBe(b => !b.NoiDung.Contains("MatKhauBiMat", StringComparison.Ordinal)
            && !b.NoiDung.Contains("nguoidung-rieng-tu", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Handle_KhiNextNull_NemArgumentNullException()
    {
        var behavior = new LoggingBehavior<DangNhapMauCommand, Result>(new LoggerGia<LoggingBehavior<DangNhapMauCommand, Result>>(), new DongHoGia());

        await Should.ThrowAsync<ArgumentNullException>(() =>
            behavior.Handle(new DangNhapMauCommand("a", "b"), null!, TestContext.Current.CancellationToken).AsTask()).ConfigureAwait(true);
    }
}
