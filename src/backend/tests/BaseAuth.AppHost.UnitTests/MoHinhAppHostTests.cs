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

    // Tai nguyen phu: do Aspire tu sinh quanh Api, Bff, dev server Angular va hai tham so mat khau dev (ADR-0019 QD 5).
    private static readonly string[] TaiNguyenPhuAspire =
    [
        "frontend-installer", "__dotnet-project-build", "api-rebuilder", "bff-rebuilder", "postgres-password", "valkey-password",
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

        ten.ShouldBe([.. TaiNguyenDuAn, .. TaiNguyenPhuAspire], ignoreOrder: true);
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
