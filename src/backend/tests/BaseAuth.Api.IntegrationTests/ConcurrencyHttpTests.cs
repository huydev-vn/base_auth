using System.Net;
using BaseAuth.Foundation.Api.Concurrency;
using BaseAuth.Foundation.Api.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 5 (API-14, API-15, KTB-LOI-03): <c>ETag</c> manh tu <c>xmin</c> that cua PostgreSQL, <c>If-Match</c> thieu/sai -> <c>428</c>,
/// token cu -> <c>412</c> do <c>UPDATE ... WHERE xmin</c> khong khop dong nao.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class ConcurrencyHttpTests(PostgreSqlFixture postgres)
{
    private static readonly string DuongDanGoc = TienToApi + "vai-tro";

    private static string DocETag(HttpResponseMessage phanHoi) => LayHeader(phanHoi, HttpHeaderNames.ETag).ShouldNotBeNull();

    private static Dictionary<string, string> IfMatch(string giaTri) =>
        new Dictionary<string, string>(StringComparer.Ordinal) { [HttpHeaderNames.IfMatch] = giaTri };

    private static string CapNhat(string ten) => $$"""{"ten":"{{ten}}"}""";

    private async Task<(MayChuHttpThu May, string DuongDan, string ETag)> TaoVaiTroAsync(string ma)
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        using var taoMoi = await GuiAsync(may.Client, HttpMethod.Post, DuongDanGoc, $$"""{"ma":"{{ma}}","ten":"Ten dau"}""", NguoiA, Khoa(KhoaMoi()), ct).ConfigureAwait(true);
        taoMoi.StatusCode.ShouldBe(HttpStatusCode.Created);
        return (may, LayHeader(taoMoi, HttpHeaderNames.Location).ShouldNotBeNull(), DocETag(taoMoi));
    }

    [Fact]
    public async Task IfMatch_KhiHaiPutSongSongCungToken_DungMotThanhCongVaMotTra412()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var denRaoChan = 0;
        var choDuHai = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var tuyChon = new TuyChonMayChuThu
        {
            ChuoiKetNoiCsdl = chuoi,
            MapThem = nhom => nhom.MapPut("vai-tro-song-song/{id:guid}", async (Guid id, EndpointThu.CapNhatVaiTroRequest yeuCau, HttpContext httpContext, TestDbContext db, CancellationToken huy) =>
            {
                var vaiTro = await db.DanhSachVaiTro.FirstAsync(v => v.Id == new ModelThu.VaiTroThuId(id), huy).ConfigureAwait(false);

                // Rao chan: ca hai request da doc xong (cung xmin cu) moi duoc ghi, de ep so khop xay ra trong WHERE cua UPDATE chu khong phai o ma doc-roi-so.
                if (Interlocked.Increment(ref denRaoChan) == 2)
                {
                    _ = choDuHai.TrySetResult();
                }

                await choDuHai.Task.WaitAsync(TimeSpan.FromSeconds(15), huy).ConfigureAwait(false);
                db.Entry(vaiTro).Property(v => v.ConcurrencyToken).OriginalValue = httpContext.LayGiaTriIfMatch()!.Value;
                vaiTro.DoiTen(yeuCau.Ten);
                _ = await db.SaveChangesAsync(huy).ConfigureAwait(false);
                return TypedResults.Ok(vaiTro.Ten);
            }).WithIfMatch(),
        };
        await using var may = await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(true);
        using var taoMoi = await GuiAsync(may.Client, HttpMethod.Post, DuongDanGoc, """{"ma":"song-song","ten":"Ten dau"}""", NguoiA, Khoa(KhoaMoi()), ct).ConfigureAwait(true);
        var duongDan = TienToApi + "vai-tro-song-song/" + LayHeader(taoMoi, HttpHeaderNames.Location)!.Split('/')[^1];
        var eTag = DocETag(taoMoi);

        var phanHoi = await Task.WhenAll(
            GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Nguoi 1"), NguoiA, IfMatch(eTag), ct),
            GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Nguoi 2"), NguoiB, IfMatch(eTag), ct)).ConfigureAwait(true);

        try
        {
            phanHoi.Select(p => (int)p.StatusCode).Order().ShouldBe([200, 412]);
        }
        finally
        {
            foreach (var p in phanHoi)
            {
                p.Dispose();
            }
        }
    }

    [Fact]
    public async Task ETag_KhiTaoVaDoc_LaETagManhDangSoThapPhanBangXminThat()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, duongDan, eTagTao) = await TaoVaiTroAsync("etag-manh").ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var doc = await GuiAsync(may.Client, HttpMethod.Get, duongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        doc.StatusCode.ShouldBe(HttpStatusCode.OK);
        eTagTao.ShouldMatch("^\"[0-9]{1,10}\"$", "ETag manh (khong W/), gia tri thap phan cua xmin (API-14).");
        DocETag(doc).ShouldBe(eTagTao);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("*")]
    [InlineData("W/\"123\"")]
    [InlineData("123")]
    [InlineData("\"abc\"")]
    [InlineData("\"1\", \"2\"")]
    public async Task IfMatch_KhiThieuHoacSaiDinhDang_Tra428VaKhongSua(string? giaTri)
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, duongDan, _) = await TaoVaiTroAsync("thieu-if-match").ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Ten moi"), NguoiA, giaTri is null ? null : IfMatch(giaTri), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe((HttpStatusCode)428);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.ConcurrencyToken.KhongHopLe");
        using var sauDo = await GuiAsync(may.Client, HttpMethod.Get, duongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);
        using var jsonSau = await DocJsonAsync(sauDo, ct).ConfigureAwait(true);
        jsonSau.RootElement.GetProperty("ten").GetString().ShouldBe("Ten dau");
    }

    [Fact]
    public async Task IfMatch_KhiKhopToken_CapNhatThanhCongVaTraETagMoiKhac()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, duongDan, eTagCu) = await TaoVaiTroAsync("khop-token").ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Ten moi"), NguoiA, IfMatch(eTagCu), ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        string.Equals(DocETag(phanHoi), eTagCu, StringComparison.Ordinal).ShouldBeFalse("xmin doi sau UPDATE.");
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("ten").GetString().ShouldBe("Ten moi");
    }

    [Fact]
    public async Task IfMatch_KhiTokenDaCu_Tra412ProblemDetailsVaKhongGhiDe()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, duongDan, eTagCu) = await TaoVaiTroAsync("token-cu").ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);
        using var nguoiMotSua = await GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Nguoi mot"), NguoiA, IfMatch(eTagCu), ct).ConfigureAwait(true);
        nguoiMotSua.StatusCode.ShouldBe(HttpStatusCode.OK);

        using var nguoiHaiSua = await GuiAsync(may.Client, HttpMethod.Put, duongDan, CapNhat("Nguoi hai"), NguoiB, IfMatch(eTagCu), ct).ConfigureAwait(true);

        nguoiHaiSua.StatusCode.ShouldBe(HttpStatusCode.PreconditionFailed);
        using var json = await DocJsonAsync(nguoiHaiSua, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.ConcurrencyToken.XungDot");
        using var sauDo = await GuiAsync(may.Client, HttpMethod.Get, duongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);
        using var jsonSau = await DocJsonAsync(sauDo, ct).ConfigureAwait(true);
        jsonSau.RootElement.GetProperty("ten").GetString().ShouldBe("Nguoi mot");
    }

    [Fact]
    public async Task IfMatchTuyChon_KhiKhongGuiHeader_ChayBinhThuongNhungGuiSaiThi428()
    {
        var ct = TestContext.Current.CancellationToken;
        var (may, duongDan, _) = await TaoVaiTroAsync("tuy-chon").ConfigureAwait(true);
        await using var _ = may.ConfigureAwait(true);

        using var khongHeader = await GuiAsync(may.Client, HttpMethod.Post, duongDan + "/khoa", "{}", NguoiA, cancellationToken: ct).ConfigureAwait(true);
        using var saiDinhDang = await GuiAsync(may.Client, HttpMethod.Post, duongDan + "/khoa", "{}", NguoiA, IfMatch("*"), ct).ConfigureAwait(true);

        khongHeader.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        saiDinhDang.StatusCode.ShouldBe((HttpStatusCode)428);
    }
}
