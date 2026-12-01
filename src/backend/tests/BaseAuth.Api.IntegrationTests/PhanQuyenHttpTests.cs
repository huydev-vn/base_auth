using System.Net;
using BaseAuth.Foundation.Api.Authorization;
using BaseAuth.Foundation.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shouldly;
using Xunit;
using static BaseAuth.Api.IntegrationTests.HttpThuTienIch;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-05</c> (BM-TQ-01, NK-04 dong 20, BC-05): endpoint thu co policy permission code qua <see cref="QuyenHanPolicyProvider"/>, chu the that tu claim
/// (<c>ChuTheHienTaiHttp</c>), port tra quyen han va port ghi su kien an ninh gia chi trong project test.
/// </summary>
public sealed class PhanQuyenHttpTests
{
    private const string DuongDan = TienToApi + "quyen-han";

    private static Dictionary<string, string> Loai(LoaiChuThe loai) => new(StringComparer.Ordinal) { [XacThucThuHandler.HeaderLoai] = loai.ToString() };

    [Fact]
    public async Task EndpointCoPolicy_KhiChuaXacThuc_Tra401KhongGhiSuKienKhongTraQuyen()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        may.UngDung.Services.GetRequiredService<SuKienAnNinhServiceGia>().DanhSach.ShouldBeEmpty();
    }

    [Fact]
    public async Task EndpointCoPolicy_KhiThieuQuyenHan_Tra403VaGhiDungMotSuKienTuChoiTruyCap()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        may.UngDung.Services.GetRequiredService<QuyenHanProviderGia>().Dat(NguoiA, LoaiChuThe.NguoiDung, "KiemThu.VaiTro.Tao");

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        using var json = await DocJsonAsync(phanHoi, ct).ConfigureAwait(true);
        json.RootElement.GetProperty("code").GetString().ShouldBe("HeThong.QuyenHan.TuChoiTruyCap");
        var suKien = may.UngDung.Services.GetRequiredService<SuKienAnNinhServiceGia>().DanhSach.ShouldHaveSingleItem();
        suKien.LoaiSuKien.ShouldBe(LoaiSuKien.TuChoiTruyCap);
        suKien.ChiTiet[SuKienTuChoiTruyCap.KhoaMaLoi].ShouldBe("HeThong.QuyenHan.TuChoiTruyCap");
        suKien.ChiTiet[SuKienTuChoiTruyCap.KhoaMaQuyenHan].ShouldBe(EndpointThu.MaQuyenHanThu);
    }

    [Theory]
    [InlineData(LoaiChuThe.NguoiDung)]
    [InlineData(LoaiChuThe.TaiKhoanDichVu)]
    public async Task EndpointCoPolicy_KhiCoQuyenHan_Tra200KhongGhiSuKien(LoaiChuThe loai)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        may.UngDung.Services.GetRequiredService<QuyenHanProviderGia>().Dat(NguoiA, loai, EndpointThu.MaQuyenHanThu);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, header: Loai(loai), cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        may.UngDung.Services.GetRequiredService<SuKienAnNinhServiceGia>().DanhSach.ShouldBeEmpty();
    }

    [Fact]
    public async Task EndpointCoPolicy_KhiQuyenCuaLoaiChuTheKhac_Tra403()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        may.UngDung.Services.GetRequiredService<QuyenHanProviderGia>().Dat(NguoiA, LoaiChuThe.TaiKhoanDichVu, EndpointThu.MaQuyenHanThu);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("HeThong")]
    [InlineData("1")]
    [InlineData("nguoidung")]
    public async Task EndpointCoPolicy_KhiClaimLoaiChuTheKhongHopLe_KhongCapQuyen(string loai)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        var header = new Dictionary<string, string>(StringComparer.Ordinal) { [XacThucThuHandler.HeaderLoai] = loai };

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, header: header, cancellationToken: ct).ConfigureAwait(true);

        // Token tu xung HeThong hoac sai dinh dang: dong khi loi (500), khong bao gio 200.
        phanHoi.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        may.UngDung.Services.GetRequiredService<QuyenHanProviderGia>().SoLanGoi.ShouldBe(0);
    }

    [Fact]
    public async Task EndpointCoPolicy_KhiPortSuKienAnNinhLoi_Tra500VaLogErrorCoLoaiSuKien()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        may.UngDung.Services.GetRequiredService<SuKienAnNinhServiceGia>().NemLoi = true;

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
        may.NhatKy.DanhSachDong.ShouldContain(d => d.MucDo == LogLevel.Error && d.ThongDiep.Contains(nameof(LoaiSuKien.TuChoiTruyCap), StringComparison.Ordinal));
    }

    [Fact]
    public async Task EndpointCoPolicy_KhiPortQuyenHanLoi_Tra500KhongCapQuyen()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        may.UngDung.Services.GetRequiredService<QuyenHanProviderGia>().LoiNem = new InvalidOperationException("Port quyen han loi co chu y.");

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, DuongDan, chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task PolicyDangKyTuongMinh_KhiThieuQuyen_Tra403VaCungGhiSuKien()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);

        using var phanHoi = await GuiAsync(may.Client, HttpMethod.Get, TienToApi + "co-quyen", chuThe: NguoiA, cancellationToken: ct).ConfigureAwait(true);

        phanHoi.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        var suKien = may.UngDung.Services.GetRequiredService<SuKienAnNinhServiceGia>().DanhSach.ShouldHaveSingleItem();
        suKien.LoaiSuKien.ShouldBe(LoaiSuKien.TuChoiTruyCap);
        suKien.ChiTiet.ContainsKey(SuKienTuChoiTruyCap.KhoaMaQuyenHan).ShouldBeFalse();
    }

    [Theory]
    [InlineData("PhanQuyen.VaiTro.Tao", true)]
    [InlineData("PhanQuyen.VaiTro", false)]
    [InlineData("phanQuyen.VaiTro.Tao", false)]
    [InlineData("PhanQuyen.VaiTro.Tao.Them", false)]
    [InlineData("Thu.CoQuyen", false)]
    public async Task QuyenHanPolicyProvider_KhiTenPolicy_ChiTaoPolicyChoMaQuyenHan(string ten, bool coPolicy)
    {
        await using var may = await MayChuHttpThu.TaoAsync().ConfigureAwait(true);
        var provider = may.UngDung.Services.GetRequiredService<IAuthorizationPolicyProvider>();

        provider.ShouldBeOfType<QuyenHanPolicyProvider>();
        var policy = await provider.GetPolicyAsync(ten).ConfigureAwait(true);

        if (string.Equals(ten, EndpointThu.QuyenThu, StringComparison.Ordinal))
        {
            policy.ShouldNotBeNull("Policy dang ky tuong minh duoc uu tien.");
            policy.Requirements.OfType<QuyenHanRequirement>().ShouldBeEmpty();
            return;
        }

        if (coPolicy)
        {
            policy.ShouldNotBeNull();
            policy.Requirements.OfType<QuyenHanRequirement>().ShouldHaveSingleItem().MaQuyenHan.ShouldBe(ten);
            policy.Requirements.OfType<Microsoft.AspNetCore.Authorization.Infrastructure.DenyAnonymousAuthorizationRequirement>().ShouldHaveSingleItem();
        }
        else
        {
            policy.ShouldBeNull();
        }
    }
}
