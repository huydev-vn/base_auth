using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Infrastructure.Caching;
using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Shouldly;
using StackExchange.Redis;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-06</c> (DT-KHAC-08, <c>HybridCache</c> + Valkey, QD-031 muc 6): khoa tao qua <c>CacheKey.Tao</c> mang tien to <c>InstanceName</c> <c>baseauth:</c> tren Valkey that
/// (Testcontainers, cung major voi <c>ServiceImages.ValkeyTag</c>); xoa theo tag lam khoa het hieu luc ca o L2 (ban sao moi khong co L1 phai goi lai nguon).
/// </summary>
public sealed class BoNhoDemValkeyTests
{
    internal const string AnhValkey = "valkey/valkey:9.0.1";

    internal const int CongTrongContainer = 6379;

    private static ServiceProvider TaoDichVu(string? chuoiKetNoi)
    {
        var cauHinh = new ConfigurationBuilder()
            .AddInMemoryCollection(chuoiKetNoi is null ? [] : new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:valkey"] = chuoiKetNoi })
            .Build();
        var dichVu = new ServiceCollection();
        _ = dichVu.AddLogging();
        _ = dichVu.AddFoundationCaching(cauHinh);
        return dichVu.BuildServiceProvider();
    }

    private sealed class MoiTruongGia(string ten) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = ten;

        public string ApplicationName { get; set; } = "BaoCaoThu";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    [InlineData("test")]
    public void KhoiDong_KhiThieuValkeyNgoaiDevelopment_NemLoiTheoBmChung03(string moiTruong)
    {
        using var dich = TaoDichVuCoMoiTruong(moiTruong, null);

        var loi = Should.Throw<OptionsValidationException>(() => _ = dich.GetRequiredService<IOptions<BoNhoDemOptions>>().Value);
        loi.Message.ShouldContain("ConnectionStrings:valkey");
    }

    [Fact]
    public void KhoiDong_KhiThieuValkeyOMoiTruongDevelopment_ChoPhepChiL1()
    {
        using var dich = TaoDichVuCoMoiTruong("Development", null);

        dich.GetRequiredService<IOptions<BoNhoDemOptions>>().Value.ChuoiKetNoiValkey.ShouldBeNull();
        _ = dich.GetRequiredService<HybridCache>().ShouldNotBeNull();
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Development")]
    public void KhoiDong_KhiCoChuoiKetNoiValkey_ChoPhepOMoiMoiTruong(string moiTruong)
    {
        using var dich = TaoDichVuCoMoiTruong(moiTruong, "127.0.0.1:1,abortConnect=false");

        dich.GetRequiredService<IOptions<BoNhoDemOptions>>().Value.ChuoiKetNoiValkey.ShouldBe("127.0.0.1:1,abortConnect=false");
    }

    private static ServiceProvider TaoDichVuCoMoiTruong(string moiTruong, string? chuoiKetNoi)
    {
        var cauHinh = new ConfigurationBuilder()
            .AddInMemoryCollection(chuoiKetNoi is null ? [] : new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:valkey"] = chuoiKetNoi })
            .Build();
        var dichVu = new ServiceCollection();
        _ = dichVu.AddLogging();
        _ = dichVu.AddSingleton<IHostEnvironment>(new MoiTruongGia(moiTruong));
        _ = dichVu.AddFoundationCaching(cauHinh);
        return dichVu.BuildServiceProvider();
    }

    [Fact]
    public async Task HybridCache_KhiChuaCauHinhValkey_ChiConL1VaVanDungDuocTag()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var dich = TaoDichVu(null);
        var cache = dich.GetRequiredService<HybridCache>();
        var khoa = CacheKey.Tao("PhanQuyen", "VaiTro", "mot");
        var tag = CacheKey.TaoTag("PhanQuyen", "VaiTro");
        var soLanGoiNguon = 0;

        ValueTask<string> Nguon(CancellationToken _) => ValueTask.FromResult("gia-tri-" + ++soLanGoiNguon);

        (await cache.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-1");
        (await cache.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-1");
        await cache.RemoveByTagAsync(tag, ct).ConfigureAwait(true);
        (await cache.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-2");
    }

    [Fact]
    public async Task HybridCache_KhiCoValkey_KhoaCoTienToInstanceNameVaXoaTheoTagXoaCaL2()
    {
        var ct = TestContext.Current.CancellationToken;
        var congMay = LayCongTrong();
        var container = new ContainerBuilder(AnhValkey)
            .WithPortBinding(congMay, CongTrongContainer)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(CongTrongContainer))
            .Build();
        try
        {
            await container.StartAsync(ct).ConfigureAwait(true);
            var chuoi = $"127.0.0.1:{congMay},connectTimeout=3000";
            var khoa = CacheKey.Tao("PhanQuyen", "VaiTro", "mot");
            var khoaKhac = CacheKey.Tao("ToChuc", "DonVi", "hai");
            var tag = CacheKey.TaoTag("PhanQuyen", "VaiTro");
            var tagKhac = CacheKey.TaoTag("ToChuc", "DonVi");
            var soLanGoiNguon = 0;

            ValueTask<string> Nguon(CancellationToken _) => ValueTask.FromResult("gia-tri-" + ++soLanGoiNguon);

            await using (var banSaoMot = TaoDichVu(chuoi))
            {
                var cacheMot = banSaoMot.GetRequiredService<HybridCache>();
                (await cacheMot.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-1");
                (await cacheMot.GetOrCreateAsync(khoaKhac, Nguon, tags: [tagKhac], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-2");

                var cacKhoa = await DocKhoaL2Async(chuoi, 2, ct).ConfigureAwait(true);
                cacKhoa.Contains(FoundationCachingExtensions.TienToTrienKhai + khoa, StringComparer.Ordinal).ShouldBeTrue("Khoa L2 = InstanceName + CacheKey.Tao (DT-KHAC-08).");
                cacKhoa.Contains(FoundationCachingExtensions.TienToTrienKhai + khoaKhac, StringComparer.Ordinal).ShouldBeTrue();
            }

            // Ban sao moi (L1 trong): doc tu L2, khong goi nguon.
            await using (var banSaoHai = TaoDichVu(chuoi))
            {
                var cacheHai = banSaoHai.GetRequiredService<HybridCache>();
                (await cacheHai.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-1", "Doc tu L2 Valkey.");
                soLanGoiNguon.ShouldBe(2);

                await cacheHai.RemoveByTagAsync(tag, ct).ConfigureAwait(true);
            }

            await using (var banSaoBa = TaoDichVu(chuoi))
            {
                var cacheBa = banSaoBa.GetRequiredService<HybridCache>();
                (await cacheBa.GetOrCreateAsync(khoa, Nguon, tags: [tag], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-3", "Xoa theo tag: khoa cung tag het hieu luc o L2.");
                (await cacheBa.GetOrCreateAsync(khoaKhac, Nguon, tags: [tagKhac], cancellationToken: ct).ConfigureAwait(true)).ShouldBe("gia-tri-2", "Khoa khac tag con nguyen.");
            }
        }
        finally
        {
            await container.DisposeAsync().ConfigureAwait(true);
        }
    }

    /// <summary>Liet ke khoa du lieu tren Valkey (bo khoa noi bo cua tag); HybridCache co the ghi L2 o nen cho toi da 15 giay den khi du <paramref name="soKhoaToiThieu"/> khoa.</summary>
    private static async Task<List<string>> DocKhoaL2Async(string chuoi, int soKhoaToiThieu, CancellationToken ct)
    {
        var ketNoi = await ConnectionMultiplexer.ConnectAsync(chuoi).ConfigureAwait(false);
        try
        {
            var may = ketNoi.GetServer(ketNoi.GetEndPoints()[0]);
            var cacKhoa = new List<string>();
            for (var lan = 0; lan < 30 && cacKhoa.Count < soKhoaToiThieu; lan++)
            {
                cacKhoa = [.. may.Keys(pattern: FoundationCachingExtensions.TienToTrienKhai + "*").Select(k => k.ToString()).Where(k => !k.Contains("__MSFT_HCT__", StringComparison.Ordinal))];
                if (cacKhoa.Count < soKhoaToiThieu)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(500), ct).ConfigureAwait(false);
                }
            }

            return cacKhoa;
        }
        finally
        {
            await ketNoi.DisposeAsync().ConfigureAwait(false);
        }
    }

    private static int LayCongTrong()
    {
        var lang = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        lang.Start();
        try
        {
            return ((System.Net.IPEndPoint)lang.LocalEndpoint).Port;
        }
        finally
        {
            lang.Stop();
        }
    }
}
