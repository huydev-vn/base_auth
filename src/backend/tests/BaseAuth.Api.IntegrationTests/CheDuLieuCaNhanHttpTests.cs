using System.Net;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Che du lieu ca nhan trong DTO tra ve qua pipeline HTTP that (CSDL-16, API-10, BM-TQ-04 (2)(3); <c>GD2-BB-05</c>): thuoc tinh mang <c>DuLieuCaNhanAttribute</c> ra JSON dang che,
/// thuoc tinh <c>BiMatAttribute</c> khong co trong response, thuoc tinh thuong giu nguyen; doc request khong bi che.
/// </summary>
public sealed class CheDuLieuCaNhanHttpTests
{
    [Fact]
    public async Task LayDto_KhiCoDuLieuCaNhanVaBiMat_ResponseChiCoGiaTriCheVaKhongCoBiMat()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "ho-so", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var than = await phanHoi.Content.ReadAsStringAsync(ct).ConfigureAwait(true);
        than.ShouldNotContain("canh.gac");
        than.ShouldNotContain("05-17");
        than.ShouldNotContain("45.67");
        than.ShouldNotContain("khoa-bi-mat-canh-gac");
        using var json = System.Text.Json.JsonDocument.Parse(than);
        var goc = json.RootElement;
        goc.GetProperty("email").GetString().ShouldBe("n***@example.com");
        goc.GetProperty("ngaySinh").GetString().ShouldBe("1990-**-**");
        goc.GetProperty("soDienThoai").ValueKind.ShouldBe(System.Text.Json.JsonValueKind.Null);
        goc.GetProperty("diaChiIpCuoi").GetString().ShouldBe("203.113.*.*");
        goc.TryGetProperty("keyDaBaoVe", out _).ShouldBeFalse();
        goc.GetProperty("ten").GetString().ShouldBe("ten thuong");
        goc.GetProperty("id").GetString().ShouldBe("0193abcd-0000-7000-8000-0000000000b1");
    }

    [Fact]
    public async Task GuiDto_KhiRequestCoThuocTinhDanhDau_DocGiaTriDayDuKhongChe()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        const string than = """{"id":"0193abcd-0000-7000-8000-0000000000b2","email":"a.b@example.com","ngaySinh":"1990-05-17","soDienThoai":null,"diaChiIpCuoi":"10.0.0.1","keyDaBaoVe":"k1","ten":"t"}""";

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Post, TienToApi + "ho-so", than, NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("noiDung").GetString().ShouldBe("a.b@example.com|1990-05-17|k1");
    }
}
