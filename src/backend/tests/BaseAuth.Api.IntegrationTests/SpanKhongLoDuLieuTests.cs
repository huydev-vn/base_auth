using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Trace;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-06</c> (NK-12, NK-13): tag span (HTTP server, <c>HttpClient</c>, Npgsql) khong chua gia tri nhay cam. Request mang query <c>?q=bimat-canh-gac</c> toi endpoint
/// co truy van PostgreSQL that; bo xuat trong bo nho khong thay gia tri canh gac o ten span, tag, hay su kien span; <c>url.query</c> khong mang gia tri query.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class SpanKhongLoDuLieuTests(PostgreSqlFixture postgres)
{
    private const string GiaTriCanhGac = "bimat-canh-gac";

    private sealed class BoThuThapSpan : BaseProcessor<Activity>
    {
        public List<(string Nguon, string Ten, ActivityKind Loai, Dictionary<string, string?> Tag)> DaThu { get; } = [];

        public override void OnEnd(Activity data)
        {
            ArgumentNullException.ThrowIfNull(data);
            var tag = new Dictionary<string, string?>(StringComparer.Ordinal);
            foreach (var cap in data.TagObjects)
            {
                tag[cap.Key] = cap.Value?.ToString();
            }

            foreach (var suKien in data.Events)
            {
                foreach (var cap in suKien.Tags)
                {
                    tag[$"event:{suKien.Name}:{cap.Key}"] = cap.Value?.ToString();
                }
            }

            lock (DaThu)
            {
                DaThu.Add((data.Source.Name, data.DisplayName, data.Kind, tag));
            }
        }
    }

    [Fact]
    public async Task Span_KhiRequestMangQueryCanhGacTuyVanPostgres_KhongSpanNaoChuaGiaTriCanhGac()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var thuThap = new BoThuThapSpan();
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu
        {
            ChuoiKetNoiCsdl = chuoi,
            TuyChinhDichVu = builder => builder.Services.ConfigureOpenTelemetryTracerProvider(b => b.AddProcessor(thuThap)),
        }).ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, $"{TienToApi}vai-tro/{Guid.CreateVersion7(TimeProvider.System.GetUtcNow()):D}?q={GiaTriCanhGac}", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.NotFound, "Endpoint co truy van PostgreSQL that (khong tim thay vai tro).");
        _ = may.UngDung.Services.GetRequiredService<TracerProvider>().ForceFlush(10_000);
        List<(string Nguon, string Ten, ActivityKind Loai, Dictionary<string, string?> Tag)> daThu = [];
        // Span server ket thuc sau khi phan hoi da gui ve client nen cho toi da 15 giay den khi co.
        for (var lan = 0; lan < 30; lan++)
        {
            lock (thuThap.DaThu)
            {
                daThu = [.. thuThap.DaThu];
            }

            if (daThu.Any(s => s.Loai == ActivityKind.Server))
            {
                break;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), ct).ConfigureAwait(true);
        }

        var spanHttp = daThu.Where(s => s.Loai == ActivityKind.Server).ToList();
        spanHttp.ShouldNotBeEmpty("Co span HTTP server de kiem (khong vacuous). Da thu: " + string.Join("; ", daThu.Select(d => $"{d.Nguon}|{d.Loai}|{d.Ten}")));
        daThu.ShouldContain(s => string.Equals(s.Nguon, "Npgsql", StringComparison.Ordinal), "Co span Npgsql de kiem tag db.* (AddSource(\"Npgsql\"), NK-12).");
        foreach (var span in spanHttp)
        {
            if (span.Tag.TryGetValue("url.query", out var query))
            {
                (query ?? string.Empty).ShouldNotContain(GiaTriCanhGac, Case.Sensitive, "url.query khong mang gia tri query (NK-12).");
            }
        }

        foreach (var span in daThu)
        {
            span.Ten.ShouldNotContain(GiaTriCanhGac, Case.Sensitive);
            foreach (var (khoa, giaTri) in span.Tag)
            {
                (giaTri ?? string.Empty).ShouldNotContain(GiaTriCanhGac, Case.Sensitive, $"Tag {khoa} cua span {span.Ten} ({span.Nguon}) khong duoc chua gia tri canh gac (NK-12, NK-13).");
            }
        }
    }
}
