using BaseAuth.Foundation.Api.Logging;
using BaseAuth.Foundation.Domain.Security;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-05</c> va NK-13 co che 2: log Serilog cua DTO chua email chi co gia tri che; ten bi mat ghi <c>***</c>; dung logger Serilog that voi
/// <see cref="MaskingDestructuringPolicy"/> va sink bo nho.
/// </summary>
public sealed class MaskingDestructuringPolicyTests
{
    public sealed record DoiMatKhauDto(
        Guid Id,
        [property: DuLieuCaNhan(QuyTacChe.Email)] string Email,
        string MatKhauMoi,
        string ClientSecret,
        [property: DuLieuCaNhan(QuyTacChe.NgaySinh)] DateOnly NgaySinh,
        LongNhauDto LongNhau);

    public sealed record LongNhauDto([property: DuLieuCaNhan(QuyTacChe.SoDienThoai)] string SoDienThoai, string GhiChu);

    public sealed record KhongNhayCamDto(Guid Id, string Ten);

    public sealed record BiMatDto(
        Guid Id,
        [property: BiMat] string KeyDaBaoVe,
        [property: DuLieuCaNhan(QuyTacChe.SoDienThoai, nhayCam: true)] string SoCanCuoc,
        string Hash,
        string PrivateKey,
        string ChuoiKetNoi,
        string SecurityStamp,
        string GhiChu);

    private sealed class SinkBoNho : ILogEventSink
    {
        public List<LogEvent> DanhSach { get; } = [];

        public void Emit(LogEvent logEvent) => DanhSach.Add(logEvent);
    }

    private static (Logger Logger, SinkBoNho Sink) TaoLogger()
    {
        var sink = new SinkBoNho();
        var logger = new LoggerConfiguration().Destructure.With<MaskingDestructuringPolicy>().WriteTo.Sink(sink).CreateLogger();
        return (logger, sink);
    }

    [Fact]
    public void LogDto_KhiCoEmailVaBiMat_ChiGhiGiaTriDaCheVaBaSao()
    {
        var (logger, sink) = TaoLogger();
        using var _ = logger;
        var dto = new DoiMatKhauDto(
            Guid.Parse("0193abcd-0000-7000-8000-0000000000a1"),
            "nguyen.van.a@example.com",
            "MatKhau-Canh-Gac-123",
            "client-secret-canh-gac",
            new DateOnly(1990, 5, 17),
            new LongNhauDto("0912345678", "ghi chu thuong"));

        logger.Information("Doi mat khau {@Dto}", dto);

        var dong = sink.DanhSach.ShouldHaveSingleItem().RenderMessage(System.Globalization.CultureInfo.InvariantCulture);
        dong.ShouldContain("n***@example.com");
        dong.ShouldNotContain("nguyen.van.a");
        dong.ShouldNotContain("MatKhau-Canh-Gac-123");
        dong.ShouldNotContain("client-secret-canh-gac");
        dong.ShouldContain("MatKhauMoi: \"***\"");
        dong.ShouldContain("ClientSecret: \"***\"");
        dong.ShouldContain("1990-**-**");
        dong.ShouldNotContain("05-17");
        dong.ShouldContain("*******678");
        dong.ShouldNotContain("0912345678");
        dong.ShouldContain("ghi chu thuong");
    }

    [Fact]
    public void LogDto_KhiKhongCoThuocTinhNhayCam_GiuCachDestructureMacDinh()
    {
        var (logger, sink) = TaoLogger();
        using var _ = logger;

        logger.Information("{@Dto}", new KhongNhayCamDto(Guid.Empty, "ten thuong"));

        sink.DanhSach.ShouldHaveSingleItem().RenderMessage(System.Globalization.CultureInfo.InvariantCulture).ShouldContain("ten thuong");
    }

    [Fact]
    public void LogDto_KhiThuocTinhDanhDauBiMatNhayCamHoacTenBiMatMoRong_GhiBaSao()
    {
        var (logger, sink) = TaoLogger();
        using var _ = logger;
        var dto = new BiMatDto(Guid.Empty, "khoa-canh-gac", "001099012345", "hash-canh-gac", "private-canh-gac", "Host=db;Password=canh-gac", "stamp-canh-gac", "ghi chu thuong");

        logger.Information("{@Dto}", dto);

        var dong = sink.DanhSach.ShouldHaveSingleItem().RenderMessage(System.Globalization.CultureInfo.InvariantCulture);
        foreach (var giaTri in new[] { "khoa-canh-gac", "001099012345", "345", "hash-canh-gac", "private-canh-gac", "canh-gac", "stamp-canh-gac" })
        {
            dong.ShouldNotContain(giaTri);
        }

        foreach (var ten in new[] { "KeyDaBaoVe", "SoCanCuoc", "Hash", "PrivateKey", "ChuoiKetNoi", "SecurityStamp" })
        {
            dong.ShouldContain($"{ten}: \"***\"");
        }

        dong.ShouldContain("ghi chu thuong");
    }

    [Theory]
    [InlineData("MatKhauMoi", true)]
    [InlineData("ClientSecret", true)]
    [InlineData("AccessToken", true)]
    [InlineData("Authorization", true)]
    [InlineData("RecoveryCode", true)]
    [InlineData("MaTotp", true)]
    [InlineData("XCsrfToken", true)]
    [InlineData("MatKhauHash", true)]
    [InlineData("PrivateKey", true)]
    [InlineData("ChuoiKetNoi", true)]
    [InlineData("ConnectionString", true)]
    [InlineData("SecurityStamp", true)]
    [InlineData("Email", false)]
    [InlineData("Ten", false)]
    public void LaTenBiMat_KhiTenThuocTinh_TheoDanhSachNk13(string ten, bool biMat)
    {
        MaskingDestructuringPolicy.LaTenBiMat(ten).ShouldBe(biMat);
    }

    [Theory]
    [InlineData("Id")]
    [InlineData("Path")]
    [InlineData("StatusCode")]
    [InlineData("CorrelationId")]
    [InlineData("DiaChiIp")]
    [InlineData("ThoiGianXuLyMs")]
    public void LaTenBiMat_KhiTenThuocTinhThongThuong_KhongChe(string ten)
    {
        MaskingDestructuringPolicy.LaTenBiMat(ten).ShouldBeFalse();
    }

    // Dac tinh hien hanh (NK-13 co che 2 khop chuoi con, khong phan biet hoa thuong): ten hop le chua tu khoa bi che thua. Quy tac khop theo token PascalCase can CH-64, khong tu doi.
    [Theory]
    [InlineData("CancellationToken")]
    [InlineData("Hashtag")]
    [InlineData("FootPrint")]
    public void LaTenBiMat_KhiTenHopLeChuaTuKhoaBiMat_CheThuaTheoKhopChuoiCon(string ten)
    {
        MaskingDestructuringPolicy.LaTenBiMat(ten).ShouldBeTrue();
    }

    [Fact]
    public void ThuocTinhBiMatEnricher_KhiThuocTinhDoLogContextDayVao_CheTenBiMatVaGiuTenThuong()
    {
        var sink = new SinkBoNho();
        using var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.With<ThuocTinhBiMatEnricher>()
            .WriteTo.Sink(sink)
            .CreateLogger();

        using (Serilog.Context.LogContext.PushProperty("Authorization", "Bearer gia-tri-canh-gac"))
        using (Serilog.Context.LogContext.PushProperty("Path", "/api/x"))
        {
            logger.Information("thu");
        }

        var ban = sink.DanhSach.ShouldHaveSingleItem();
        ((ScalarValue)ban.Properties["Authorization"]).Value.ShouldBe(MaskingDestructuringPolicy.GiaTriBiMat);
        ((ScalarValue)ban.Properties["Path"]).Value.ShouldBe("/api/x");
    }
}
