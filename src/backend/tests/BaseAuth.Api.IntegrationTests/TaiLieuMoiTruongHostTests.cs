using System.Net;
using BaseAuth.Api;
using BaseAuth.Foundation.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-04</c> muc 6 (API-20, BM-HDR-02, BM-CHUNG-04) tren host Api that (<c>Program.cs</c>): <c>/openapi/v1.json</c> va <c>/scalar</c> chi map o Development,
/// OpenAPI them o Staging nhung yeu cau xac thuc; Production tra <c>404</c> cho ca hai.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class TaiLieuMoiTruongHostTests(PostgreSqlFixture postgres)
{
    private const string DuongDanOpenApi = "/openapi/v1.json";

    private const string DuongDanScalar = "/scalar";

    private static WebApplicationFactory<ApiEntryPoint> TaoNhaMay(string chuoiKetNoi, string moiTruong) =>
        new WebApplicationFactory<ApiEntryPoint>().WithWebHostBuilder(builder =>
        {
            _ = builder.UseEnvironment(moiTruong);
            _ = builder.UseSetting("ConnectionStrings:baseauth-db", chuoiKetNoi);
            _ = builder.UseSetting("Foundation:KetNoiCsdl:ChoPhepHaYeuCauTls", "true");
            if (!string.Equals(moiTruong, Environments.Development, StringComparison.Ordinal))
            {
                // HybridCache ngoai Development bat buoc ConnectionStrings:valkey (BM-CHUNG-03); test nay khong dung L2 nen dat dia chi khong ket noi.
                _ = builder.UseSetting("ConnectionStrings:valkey", "127.0.0.1:1,connectTimeout=500,abortConnect=false");
            }
            _ = builder.ConfigureTestServices(dichVu => dichVu.AddModuleDbContext<TestDbContext>(new ModuleThu()));
        });

    private static async Task<HttpStatusCode> LayMaAsync(HttpClient client, string duongDan, CancellationToken ct)
    {
        using var phanHoi = await client.GetAsync(new Uri(duongDan, UriKind.Relative), ct).ConfigureAwait(false);
        return phanHoi.StatusCode;
    }

    [Fact]
    public async Task Production_KhiGoiOpenApiVaScalar_Tra404()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Production);
        using var client = nhaMay.CreateClient();

        (await LayMaAsync(client, DuongDanOpenApi, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.NotFound);
        (await LayMaAsync(client, DuongDanScalar, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Staging_KhiGoiOpenApiKhongToken_Tra401ConScalarTra404()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Staging);
        using var client = nhaMay.CreateClient();

        (await LayMaAsync(client, DuongDanOpenApi, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.Unauthorized);
        (await LayMaAsync(client, DuongDanScalar, ct).ConfigureAwait(true)).ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Development_KhiGoiOpenApiVaScalar_AnDanhVaCoNoiDung()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var nhaMay = TaoNhaMay(chuoi, Environments.Development);
        using var client = nhaMay.CreateClient();

        using var openApi = await client.GetAsync(new Uri(DuongDanOpenApi, UriKind.Relative), ct).ConfigureAwait(true);
        using var scalar = await client.GetAsync(new Uri(DuongDanScalar + "/v1", UriKind.Relative), ct).ConfigureAwait(true);

        openApi.StatusCode.ShouldBe(HttpStatusCode.OK);
        openApi.Content.Headers.ContentType!.MediaType.ShouldBe("application/json");
        scalar.StatusCode.ShouldBe(HttpStatusCode.OK);
        scalar.Content.Headers.ContentType!.MediaType.ShouldBe("text/html");
        var html = await scalar.Content.ReadAsStringAsync(ct).ConfigureAwait(true);
        System.Text.RegularExpressions.Regex.Matches(html, @"(?:src|href)\s*=\s*[""']https?://[^""']+", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1))
            .Select(m => m.Value).ShouldBeEmpty("Trang /scalar khong duoc tai tai nguyen tu ben ngoai (BM-DL-06): font, script, css.");
    }
}
