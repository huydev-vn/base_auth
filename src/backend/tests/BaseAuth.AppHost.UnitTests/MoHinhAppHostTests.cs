using System.Globalization;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.AppHost.UnitTests;

/// <summary>KTB-BFF-02 (KC), GD2-KHUNG-02: tap tai nguyen, quan he tham chieu, image theo ADR-0007 QD 5; khong khoi dong container.</summary>
public sealed class MoHinhAppHostTests : IClassFixture<MoHinhFixture>
{
    private static readonly string[] TaiNguyenDuAn =
    [
        ResourceNames.Postgres, ResourceNames.Database, ResourceNames.Valkey, ResourceNames.ObjectStore,
        ResourceNames.Mailpit, ResourceNames.ClamAv, ResourceNames.Api, ResourceNames.Bff, ResourceNames.Frontend,
    ];

    private readonly DistributedApplicationModel _mo;

    public MoHinhAppHostTests(MoHinhFixture fixture)
    {
        _mo = fixture.MoHinh;
    }

    [Fact]
    public void TaiNguyen_KhiLietKeMoHinh_DungTapTenTheoKtbBff02()
    {
        var ten = _mo.Resources.Select(r => r.Name).ToList();

        // Chi doi chieu tai nguyen cua du an; tai nguyen phu Aspire tu sinh (installer, rebuilder, build, tham so) khong xet.
        foreach (var mong in TaiNguyenDuAn)
        {
            ten.ShouldContain(mong, StringComparer.Ordinal);
        }

        var container = _mo.Resources.OfType<ContainerResource>().Select(r => r.Name).ToList();
        container.ShouldBe(
            [ResourceNames.Postgres, ResourceNames.Valkey, ResourceNames.ObjectStore, ResourceNames.Mailpit, ResourceNames.ClamAv],
            ignoreOrder: true);
    }

    [Fact]
    public void ThamChieu_KhiDocQuanHeApi_ThamChieuDungNamTaiNguyenHaTang()
    {
        ThamChieuCua(ResourceNames.Api).ShouldBe(
            [ResourceNames.Database, ResourceNames.Valkey, ResourceNames.ObjectStore, ResourceNames.Mailpit, ResourceNames.ClamAv],
            ignoreOrder: true);
    }

    [Fact]
    public void ThamChieu_KhiDocQuanHeBff_ThamChieuApiVaDevServerAngular()
    {
        ThamChieuCua(ResourceNames.Bff).ShouldBe([ResourceNames.Api, ResourceNames.Frontend], ignoreOrder: true);
    }

    [Fact]
    public void HealthCheck_KhiDocTaiNguyenHttp_ApiBffFrontendVaMailpitCoKiemTra()
    {
        foreach (var ten in new[] { ResourceNames.Api, ResourceNames.Bff, ResourceNames.Frontend, ResourceNames.Mailpit })
        {
            _mo.Resources.Single(r => string.Equals(r.Name, ten, StringComparison.Ordinal)).Annotations
                .OfType<HealthCheckAnnotation>().ShouldNotBeEmpty($"{ten} phai co health check");
        }
    }

    [Fact]
    public void ThamChieu_KhiDocQuanHeCacTaiNguyenKhac_KhongThamChieuTaiNguyenNao()
    {
        foreach (var ten in TaiNguyenDuAn.Except([ResourceNames.Api, ResourceNames.Bff], StringComparer.Ordinal))
        {
            ThamChieuCua(ten).ShouldBeEmpty($"{ten} khong duoc co tham chieu");
        }
    }

    [Fact]
    public void Image_KhiLietKeContainer_KhopBangDichVuAdr0007Qd5()
    {
        var image = ImageCuaTaiNguyen();

        image[ResourceNames.Postgres].ShouldBe(Anh(ServiceImages.PostgresImage, ServiceImages.PostgresTag));
        image[ResourceNames.Valkey].ShouldBe(Anh(ServiceImages.ValkeyImage, ServiceImages.ValkeyTag));
        image[ResourceNames.ObjectStore].ShouldBe(Anh(ServiceImages.ObjectStoreImage, ServiceImages.ObjectStoreTag));
        image[ResourceNames.Mailpit].ShouldBe(Anh(ServiceImages.MailpitImage, ServiceImages.MailpitTag));
        image[ResourceNames.ClamAv].ShouldBe(Anh(ServiceImages.ClamAvImage, ServiceImages.ClamAvTag));
        image.Count.ShouldBe(5);
    }

    [Fact]
    public void Image_KhiDoiChieuTenAnhVoiBangAdr0007Qd5_DungKhoDichVuTheoVaiTro()
    {
        // Ten anh viet thang (khong qua hang so) theo ADR-0007 QD 5: PostgreSQL, Valkey (thay Redis), SeaweedFS (thay MinIO), ClamAV, Mailpit.
        var ten = ImageCuaTaiNguyen().ToDictionary(x => x.Key, x => x.Value[..x.Value.LastIndexOf(':')], StringComparer.Ordinal);

        ten[ResourceNames.Postgres].ShouldBe("postgres");
        ten[ResourceNames.Valkey].ShouldBe("valkey/valkey");
        ten[ResourceNames.ObjectStore].ShouldBe("chrislusf/seaweedfs");
        ten[ResourceNames.Mailpit].ShouldBe("axllent/mailpit");
        ten[ResourceNames.ClamAv].ShouldBe("clamav/clamav");
    }

    [Fact]
    public void Image_KhiQuetToanBoContainer_KhongMinioVaKhongRedisServer()
    {
        var image = ImageCuaTaiNguyen().Values.ToList();

        image.ShouldAllBe(i => !i.Contains("minio", StringComparison.OrdinalIgnoreCase));
        image.ShouldAllBe(i => !i.StartsWith("redis", StringComparison.OrdinalIgnoreCase) && !i.Contains("/redis", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Image_KhiKiemPhienBan_MoiAnhGhimPhienBanChinhXacKhongDungLatest()
    {
        var image = ImageCuaTaiNguyen().Values.ToList();

        image.ShouldAllBe(i => i.Contains(':', StringComparison.Ordinal) && !i.EndsWith(":latest", StringComparison.Ordinal));
    }

    private static string Anh(string ten, string phienBan) =>
        string.Create(CultureInfo.InvariantCulture, $"{ten}:{phienBan}");

    private List<string> ThamChieuCua(string ten) =>
        [.. _mo.Resources.Single(r => string.Equals(r.Name, ten, StringComparison.Ordinal)).Annotations
            .OfType<ResourceRelationshipAnnotation>()
            .Where(a => string.Equals(a.Type, "Reference", StringComparison.Ordinal))
            .Select(a => a.Resource.Name)];

    private Dictionary<string, string> ImageCuaTaiNguyen() =>
        _mo.Resources
            .Select(r => (r.Name, Anh: r.Annotations.OfType<ContainerImageAnnotation>().SingleOrDefault()))
            .Where(x => x.Anh is not null)
            .ToDictionary(x => x.Name, x => Anh(x.Anh!.Image, x.Anh.Tag ?? string.Empty), StringComparer.Ordinal);
}
