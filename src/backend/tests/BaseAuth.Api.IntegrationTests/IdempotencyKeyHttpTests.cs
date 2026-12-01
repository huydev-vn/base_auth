using System.Net;
using System.Text.Json;
using BaseAuth.Foundation.Api.Http;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 4 (API-13, KTB-IDEM-01): filter <c>Idempotency-Key</c> tren pipeline HTTP that va PostgreSQL that
/// (giu cho cung giao dich voi du lieu nghiep vu, phat lai kem <c>Idempotency-Replayed</c>, dau van tay, phan hoi chua bi mat, exception huy giao dich).
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class IdempotencyKeyHttpTests(PostgreSqlFixture postgres)
{
    private const string DuongDanTaoVaiTro = TienToApi + "vai-tro";

    private static string ThanVaiTro(string ma) => $$"""{"ma":"{{ma}}","ten":"Ten {{ma}}"}""";

    private static Task<int> DemVaiTroAsync(string chuoi, string ma) =>
        PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, $"SELECT count(*) FROM kiem_thu.vai_tro_thu WHERE ma = '{ma}'");

    private static Task<int> DemKhoaAsync(string chuoi) =>
        PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.idempotency_key");

    private async Task<(MayChuHttpThu May, string Chuoi)> TaoMayAsync()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        return (may, chuoi);
    }

    [Theory]
    [InlineData(null, "HeThong.Request.KhongCoGiaTri")]
    [InlineData("khong-phai-uuid", "HeThong.Request.SaiDinhDang")]
    [InlineData("0193ABCD-0000-7000-8000-0000000000C1", "HeThong.Request.SaiDinhDang")]
    public async Task HeaderKhoa_KhiThieuHoacSaiDinhDang_Tra400KhongChamCsdl(string? khoa, string maLoiTruong)
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("khong-khoa"), NguoiA, khoa is null ? null : Khoa(khoa), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.IdempotencyKey.KhongHopLe");
        var loiTruong = json.RootElement.GetProperty("errors")[0];
        loiTruong.GetProperty("parameter").GetString().ShouldBe(HttpHeaderNames.IdempotencyKey);
        loiTruong.GetProperty("code").GetString().ShouldBe(maLoiTruong);
        (await DemKhoaAsync(chuoi).ConfigureAwait(true)).ShouldBe(0);
        (await DemVaiTroAsync(chuoi, "khong-khoa").ConfigureAwait(true)).ShouldBe(0);
    }

    [Fact]
    public async Task LanDau_KhiThanhCong_LuuKhoaCungGiaoDichVoiDuLieuVaKhongCoHeaderPhatLai()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("lan-dau"), NguoiA, Khoa(KhoaMoi()), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Created);
        LayHeader(phanHoi, HttpHeaderNames.IdempotencyReplayed).ShouldBeNull();
        LayHeader(phanHoi, HttpHeaderNames.Location).ShouldNotBeNullOrWhiteSpace();
        LayHeader(phanHoi, HttpHeaderNames.ETag).ShouldNotBeNullOrWhiteSpace();
        (await DemVaiTroAsync(chuoi, "lan-dau").ConfigureAwait(true)).ShouldBe(1);
        (await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, "SELECT trang_thai FROM kiem_thu.idempotency_key").ConfigureAwait(true)).ShouldBe("HoanTat");
    }

    [Fact]
    public async Task PhatLai_KhiCungKhoaCungThan_TraDungPhanHoiGocKemHeaderPhatLaiVaKhongGhiLan2()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();

        using var lanMot = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("phat-lai"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);
        using var lanHai = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("phat-lai"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);

        lanMot.StatusCode.ShouldBe(HttpStatusCode.Created);
        lanHai.StatusCode.ShouldBe(HttpStatusCode.Created);
        LayHeader(lanHai, HttpHeaderNames.IdempotencyReplayed).ShouldBe("true");
        LayHeader(lanHai, HttpHeaderNames.Location).ShouldBe(LayHeader(lanMot, HttpHeaderNames.Location));
        LayHeader(lanHai, HttpHeaderNames.ETag).ShouldBe(LayHeader(lanMot, HttpHeaderNames.ETag));
        using var thanMot = await DocJsonAsync(lanMot, ct).ConfigureAwait(true);
        using var thanHai = await DocJsonAsync(lanHai, ct).ConfigureAwait(true);
        thanHai.RootElement.GetProperty("id").GetGuid().ShouldBe(thanMot.RootElement.GetProperty("id").GetGuid(), "Than phat lai lay tu jsonb nen chi dung ve ngu nghia JSON.");
        (await DemVaiTroAsync(chuoi, "phat-lai").ConfigureAwait(true)).ShouldBe(1, "Phat lai khong chay lai handler.");
        (await DemKhoaAsync(chuoi).ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task KhoaDaDung_KhiKhacDauVanTayThan_Tra422VaKhongGhi()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();

        using var lanMot = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("van-tay-a"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);
        using var lanHai = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("van-tay-b"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);

        lanMot.StatusCode.ShouldBe(HttpStatusCode.Created);
        lanHai.StatusCode.ShouldBe((HttpStatusCode)422);
        using var json = await DocJsonAsync(lanHai, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.IdempotencyKey.ViPham");
        (await DemVaiTroAsync(chuoi, "van-tay-b").ConfigureAwait(true)).ShouldBe(0);
    }

    [Fact]
    public async Task KhoaTheoChuThe_KhiHaiNguoiDungCungKhoa_MoiNguoiChayRiengKhongPhatLaiCheo()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();

        using var cuaA = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("chu-the-a"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);
        using var cuaB = await GuiAsync(may.Client, HttpMethod.Post, DuongDanTaoVaiTro, ThanVaiTro("chu-the-b"), NguoiB, Khoa(khoa), ct).ConfigureAwait(true);

        cuaA.StatusCode.ShouldBe(HttpStatusCode.Created);
        cuaB.StatusCode.ShouldBe(HttpStatusCode.Created);
        LayHeader(cuaB, HttpHeaderNames.IdempotencyReplayed).ShouldBeNull();
        (await DemVaiTroAsync(chuoi, "chu-the-b").ConfigureAwait(true)).ShouldBe(1);
        (await DemKhoaAsync(chuoi).ConfigureAwait(true)).ShouldBe(2);
    }

    [Fact]
    public async Task PhanHoiChuaBiMat_KhiPhatLai_Tra409VaKhongLuuThanBiMat()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();

        using var lanMot = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "bi-mat", "{}", NguoiA, Khoa(khoa), ct).ConfigureAwait(true);
        using var lanHai = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "bi-mat", "{}", NguoiA, Khoa(khoa), ct).ConfigureAwait(true);

        lanMot.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await lanMot.Content.ReadAsStringAsync(ct).ConfigureAwait(true)).ShouldContain("recovery-code-bi-mat");
        lanHai.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        using var json = await DocJsonAsync(lanHai, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.IdempotencyKey.XungDot");
        (await lanHai.Content.ReadAsStringAsync(ct).ConfigureAwait(true)).ShouldNotContain("recovery-code-bi-mat");
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.idempotency_key WHERE than_phan_hoi::text LIKE '%recovery-code%'").ConfigureAwait(true)).ShouldBe(0, "Than phan hoi chua bi mat khong duoc luu (API-13).");
    }

    [Fact]
    public async Task Handler_KhiNemLoiSauKhiLuu_Tra500HuyGiaoDichXoaGiuChoVaThuLaiThanhCong()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();
        var header = new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.IdempotencyKey] = khoa, ["X-Thu-Nem-Loi"] = "1" };

        using var thatBai = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "loi-sau-luu", ThanVaiTro("loi-sau-luu"), NguoiA, header, ct).ConfigureAwait(true);

        thatBai.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        (await DemVaiTroAsync(chuoi, "loi-sau-luu").ConfigureAwait(true)).ShouldBe(0, "Giao dich huy: du lieu da luu trong handler khong duoc con.");
        (await DemKhoaAsync(chuoi).ConfigureAwait(true)).ShouldBe(0, "Giu cho bi xoa de client thu lai bang cung khoa.");

        using var thuLai = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "loi-sau-luu", ThanVaiTro("loi-sau-luu"), NguoiA, Khoa(khoa), ct).ConfigureAwait(true);

        thuLai.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await DemVaiTroAsync(chuoi, "loi-sau-luu").ConfigureAwait(true)).ShouldBe(1);
    }

    [Fact]
    public async Task DangXuLy_KhiYeuCauThuHaiDenTrongLucYeuCauMotChuaXong_Tra409()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        var khoa = KhoaMoi();
        using var huyYeuCauMot = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var yeuCauMot = GuiAsync(may.Client, HttpMethod.Post, TienToApi + "cham-co-key", "{}", NguoiA, Khoa(khoa), huyYeuCauMot.Token);

        try
        {
            await ChoGiuChoAsync(chuoi, ct).ConfigureAwait(true);

            using var yeuCauHai = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "cham-co-key", "{}", NguoiA, Khoa(khoa), ct).ConfigureAwait(true);

            yeuCauHai.StatusCode.ShouldBe(HttpStatusCode.Conflict);
            using var json = await DocJsonAsync(yeuCauHai, ct).ConfigureAwait(true);
            json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.IdempotencyKey.XungDot");
        }
        finally
        {
            await huyYeuCauMot.CancelAsync().ConfigureAwait(true);
            (await Should.ThrowAsync<OperationCanceledException>(yeuCauMot).ConfigureAwait(true)).ShouldNotBeNull();
        }
    }

    [Fact]
    public async Task PhanHoiVuotGioiHanLuu_KhiEndpointTraThanQuaLon_Tra500VaKhongLuuKhoa()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, chuoi) = await TaoMayAsync().ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "lon", "{}", NguoiA, Khoa(KhoaMoi()), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        (await DemKhoaAsync(chuoi).ConfigureAwait(true)).ShouldBe(0);
    }

    private static async Task ChoGiuChoAsync(string chuoi, CancellationToken ct)
    {
        using var han = CancellationTokenSource.CreateLinkedTokenSource(ct);
        han.CancelAfter(TimeSpan.FromSeconds(20));
        while (await DemKhoaAsync(chuoi).ConfigureAwait(true) == 0)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50), han.Token).ConfigureAwait(true);
        }
    }
}
