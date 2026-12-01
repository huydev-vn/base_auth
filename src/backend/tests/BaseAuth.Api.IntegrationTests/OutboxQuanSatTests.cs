using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Infrastructure.Outbox;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-06</c> (NK-12, DT-KHAC-09, CH-53): <see cref="MeterListener"/> thay instrument cua Foundation dung ten <c>baseauth.foundation.&lt;ten_snake&gt;</c> va tang dung khi
/// dich vu phat outbox xu ly that tren PostgreSQL that; span <c>ActivitySource</c> mang module/kieu/ket qua.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed partial class OutboxQuanSatTests(PostgreSqlFixture postgres)
{
    [GeneratedRegex(@"^[a-z]+\.[a-z]+(_[a-z]+)*\.[a-z0-9]+(_[a-z0-9]+)*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauInstrument();

    private static readonly string TenKieuSuKien = typeof(ModelThu.ThuDaXuLyIntegrationEvent).FullName!;

    private sealed class GhiDo : IDisposable
    {
        private readonly MeterListener _nguoiNghe = new();

        public GhiDo(IMeterFactory nhaMay)
        {
            _nguoiNghe.InstrumentPublished = (instrument, nguoiNghe) =>
            {
                // Meter tao boi IMeterFactory cua rieng moi truong test (Scope) de test song song khong lan so do.
                if (ReferenceEquals(instrument.Meter.Scope, nhaMay) && string.Equals(instrument.Meter.Name, OutboxTelemetry.TenNguon, StringComparison.Ordinal))
                {
                    nguoiNghe.EnableMeasurementEvents(instrument);
                }
            };
            _nguoiNghe.SetMeasurementEventCallback<long>((instrument, giaTri, tag, _) =>
            {
                lock (DanhSach)
                {
                    DanhSach.Add((instrument.Name, giaTri, tag.ToArray().ToDictionary(t => t.Key, t => t.Value?.ToString(), StringComparer.Ordinal)));
                }
            });
            _nguoiNghe.Start();
        }

        public List<(string Instrument, long GiaTri, Dictionary<string, string?> Tag)> DanhSach { get; } = [];

        public long Tong(string instrument)
        {
            lock (DanhSach)
            {
                return DanhSach.Where(d => string.Equals(d.Instrument, instrument, StringComparison.Ordinal)).Sum(d => d.GiaTri);
            }
        }

        public void Dispose() => _nguoiNghe.Dispose();
    }

    [Fact]
    public void TenInstrument_KhiSoVoiDtKhac09_DungMauVaDoanModuleLaFoundation()
    {
        string[] tenInstrument = [OutboxTelemetry.TenInstrumentDaPhat, OutboxTelemetry.TenInstrumentThatBai];

        foreach (var ten in tenInstrument)
        {
            MauInstrument().IsMatch(ten).ShouldBeTrue($"{ten} khop regex DT-KHAC-09.");
            ten.Split('.')[..2].ShouldBe(["baseauth", "foundation"], "Instrument Foundation: doan duoi 1 = baseauth, doan module = foundation (CH-53).");
        }

        OutboxTelemetry.TenNguon.ShouldBe("BaseAuth.Foundation.Infrastructure", "Meter/ActivitySource = namespace goc assembly (CH-53).");
    }

    [Fact]
    public async Task Phat_KhiHandlerThatBaiRoiThanhCong_MeterThayThatBaiMotVaDaPhatMotVoiTagModule()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        using var ghiDo = new GhiDo(moiTruong.Dich.GetRequiredService<IMeterFactory>());
        moiTruong.DieuKhien.SoLanNemLoiTruocKhiThanhCong = 1;
        await GuiMotSuKienAsync(moiTruong).ConfigureAwait(true);
        var boXuLy = moiTruong.Dich.GetRequiredService<OutboxProcessor>();
        var module = moiTruong.Dich.GetServices<ModuleDbContextRegistration>().Single();

        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);
        ghiDo.Tong(OutboxTelemetry.TenInstrumentThatBai).ShouldBe(1);
        ghiDo.Tong(OutboxTelemetry.TenInstrumentDaPhat).ShouldBe(0);

        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(10));
        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);

        ghiDo.Tong(OutboxTelemetry.TenInstrumentThatBai).ShouldBe(1);
        ghiDo.Tong(OutboxTelemetry.TenInstrumentDaPhat).ShouldBe(1);
        lock (ghiDo.DanhSach)
        {
            ghiDo.DanhSach.ShouldAllBe(d => d.Tag[OutboxTelemetry.TenTagModule] == "KiemThu" && d.Tag[OutboxTelemetry.TenTagTenKieu] == TenKieuSuKien);
        }
    }

    [Fact]
    public async Task Phat_KhiXuLyBanGhi_SpanMangModuleKieuVaTrangThaiLoiKhiThatBai()
    {
        var ct = TestContext.Current.CancellationToken;
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        using var moiTruong = MoiTruongThu.Tao(chuoi);
        moiTruong.DieuKhien.SoLanNemLoiTruocKhiThanhCong = 1;
        var suKienId = await GuiMotSuKienAsync(moiTruong).ConfigureAwait(true);
        var daDung = new List<Activity>();
        using var nguoiNghe = new ActivityListener
        {
            ShouldListenTo = nguon => string.Equals(nguon.Name, OutboxTelemetry.TenNguon, StringComparison.Ordinal),
            Sample = static (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = hoatDong =>
            {
                lock (daDung)
                {
                    daDung.Add(hoatDong);
                }
            },
        };
        ActivitySource.AddActivityListener(nguoiNghe);
        var boXuLy = moiTruong.Dich.GetRequiredService<OutboxProcessor>();
        var module = moiTruong.Dich.GetServices<ModuleDbContextRegistration>().Single();

        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);
        moiTruong.DongHo.Tien(TimeSpan.FromSeconds(10));
        _ = await boXuLy.QuetMotLanAsync(module, ct).ConfigureAwait(true);

        Activity[] cuaToi;
        lock (daDung)
        {
            cuaToi = [.. daDung.Where(h => h.GetTagItem(OutboxTelemetry.TenTagSuKienId) is Guid id && id == suKienId)];
        }

        cuaToi.Length.ShouldBe(2);
        cuaToi.ShouldAllBe(h => string.Equals((string?)h.GetTagItem(OutboxTelemetry.TenTagModule), "KiemThu", StringComparison.Ordinal)
            && string.Equals((string?)h.GetTagItem(OutboxTelemetry.TenTagTenKieu), TenKieuSuKien, StringComparison.Ordinal));
        cuaToi.Count(h => h.Status == ActivityStatusCode.Error).ShouldBe(1);
    }

    private static async Task<Guid> GuiMotSuKienAsync(MoiTruongThu moiTruong)
    {
        var ct = TestContext.Current.CancellationToken;
        using var scope = moiTruong.TaoScope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var outbox = scope.ServiceProvider.GetRequiredService<BaseAuth.Foundation.Application.Messaging.IOutboxService>();
        var id = Guid.CreateVersion7(moiTruong.DongHo.GetUtcNow());
        outbox.Gui(new ModelThu.ThuDaXuLyIntegrationEvent(id, moiTruong.DongHo.GetUtcNow(), "quan-sat", "noi dung"));
        _ = await db.SaveChangesAsync(ct).ConfigureAwait(false);
        return id;
    }
}
