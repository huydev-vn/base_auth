using System.Security.Claims;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;
using BaseAuth.Foundation.Infrastructure.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests.Authorization;

/// <summary><c>IChuTheHienTai</c> tu claim (GD2-BB-05, DT-TRON-07, DT-KHAC-10): doc <c>sub</c>, <c>loai_chu_the</c>; dong khi loi; scope xu ly he thong uu tien.</summary>
public sealed class ChuTheHienTaiHttpTests
{
    private static readonly Guid NguoiA = Guid.Parse("0193abcd-0000-7000-8000-0000000000a1");

    private sealed class QuyenHanProviderThu : IQuyenHanProvider
    {
        public int SoLanGoi { get; private set; }

        public ValueTask<IReadOnlySet<string>> LayDanhSachMaQuyenHanAsync(Guid chuTheId, LoaiChuThe loaiChuThe, CancellationToken cancellationToken)
        {
            SoLanGoi++;
            IReadOnlySet<string> tap = chuTheId == NguoiA && loaiChuThe == LoaiChuThe.NguoiDung
                ? new HashSet<string>(["PhanQuyen.VaiTro.Xem"], StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);
            return ValueTask.FromResult(tap);
        }
    }

    private static (ChuTheHienTaiHttp ChuThe, ChuTheHienTaiScope Scope, QuyenHanProviderThu Quyen) Tao(params Claim[] claim)
    {
        var httpContext = new DefaultHttpContext();
        if (claim.Length > 0)
        {
            httpContext.User = new ClaimsPrincipal(new ClaimsIdentity(claim, "Thu"));
        }

        var quyen = new QuyenHanProviderThu();
        var dichVu = new ServiceCollection().AddSingleton<IQuyenHanProvider>(quyen).BuildServiceProvider();
        var scope = new ChuTheHienTaiScope();
        return (new ChuTheHienTaiHttp(scope, new HttpContextAccessor { HttpContext = httpContext }, dichVu), scope, quyen);
    }

    [Fact]
    public void DocChuThe_KhiClaimNguoiDungHopLe_TraDungVaKhongPhaiXuLyHeThong()
    {
        var (chuThe, _, _) = Tao(new Claim(ClaimNames.ChuTheId, NguoiA.ToString()), new Claim(ClaimNames.LoaiChuThe, "NguoiDung"));

        chuThe.ChuTheId.ShouldBe(NguoiA);
        chuThe.LoaiChuThe.ShouldBe(LoaiChuThe.NguoiDung);
        chuThe.NguoiDungId.ShouldBe(NguoiA);
        chuThe.LaXuLyHeThong.ShouldBeFalse();
    }

    [Fact]
    public void DocChuThe_KhiTaiKhoanDichVu_NguoiDungIdNull()
    {
        var (chuThe, _, _) = Tao(new Claim(ClaimNames.ChuTheId, NguoiA.ToString()), new Claim(ClaimNames.LoaiChuThe, "TaiKhoanDichVu"));

        chuThe.LoaiChuThe.ShouldBe(LoaiChuThe.TaiKhoanDichVu);
        chuThe.NguoiDungId.ShouldBeNull();
    }

    [Theory]
    [InlineData("khong-phai-guid", "NguoiDung")]
    [InlineData("00000000-0000-0000-0000-000000000000", "NguoiDung")]
    [InlineData("0193abcd-0000-7000-8000-0000000000a1", "HeThong")]
    [InlineData("0193abcd-0000-7000-8000-0000000000a1", "1")]
    [InlineData("0193abcd-0000-7000-8000-0000000000a1", "nguoidung")]
    [InlineData("0193abcd-0000-7000-8000-0000000000a1", null)]
    public void DocChuThe_KhiClaimThieuHoacSai_NemLoi(string sub, string? loai)
    {
        var claim = new List<Claim> { new(ClaimNames.ChuTheId, sub) };
        if (loai is not null)
        {
            claim.Add(new Claim(ClaimNames.LoaiChuThe, loai));
        }

        var (chuThe, _, _) = Tao([.. claim]);

        Should.Throw<InvalidOperationException>(() => chuThe.ChuTheId);
        Should.Throw<InvalidOperationException>(() => chuThe.LaXuLyHeThong);
    }

    [Fact]
    public void DocChuThe_KhiChuaXacThucVaScopeChuaDat_NemLoiKhongNgamDinh()
    {
        var (chuThe, _, _) = Tao();

        Should.Throw<InvalidOperationException>(() => chuThe.ChuTheId);
        Should.Throw<InvalidOperationException>(() => chuThe.CoQuyenHan("PhanQuyen.VaiTro.Xem"));
    }

    [Fact]
    public void DocChuThe_KhiScopeDaDanhDauXuLyHeThong_TheoScope()
    {
        var (chuThe, scope, quyen) = Tao();
        scope.DatXuLyHeThong();

        chuThe.ChuTheId.ShouldBe(ChuTheHeThong.Id);
        chuThe.LoaiChuThe.ShouldBe(LoaiChuThe.HeThong);
        chuThe.LaXuLyHeThong.ShouldBeTrue();
        chuThe.CoQuyenHan("PhanQuyen.VaiTro.Xem").ShouldBeFalse();
        quyen.SoLanGoi.ShouldBe(0);
    }

    [Fact]
    public void CoQuyenHan_KhiTraNhieuLan_GoiPortMotLanMoiScope()
    {
        var (chuThe, _, quyen) = Tao(new Claim(ClaimNames.ChuTheId, NguoiA.ToString()), new Claim(ClaimNames.LoaiChuThe, "NguoiDung"));

        chuThe.CoQuyenHan("PhanQuyen.VaiTro.Xem").ShouldBeTrue();
        chuThe.CoQuyenHan("PhanQuyen.VaiTro.Tao").ShouldBeFalse();
        quyen.SoLanGoi.ShouldBe(1);
    }
}
