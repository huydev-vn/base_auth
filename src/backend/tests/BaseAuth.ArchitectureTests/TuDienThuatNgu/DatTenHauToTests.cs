using BaseAuth.ArchitectureTests.KienTruc;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>DT-ANH-01 (hau to bat buoc theo kieu nen) va DT-NET-05 (enum): Foundation that va module thu vi pham.</summary>
public sealed class DatTenHauToTests
{
    private static readonly IReadOnlyList<Type> KieuFoundation = [.. Assemblies.Foundation.SelectMany(a => a.GetTypes())];

    [Fact]
    public void Foundation_KhiDuyetKieuNenVaEnum_KhongViPhamDtAnh01VaDtNet05()
    {
        DatTenLuat.KiemTraHauToBatBuoc(KieuFoundation).ShouldBeEmpty();
        DatTenLuat.KiemTraEnum(KieuFoundation).ShouldBeEmpty();
    }

    [Fact]
    public void HauTo_KhiKieuNenKhongCoHauToBatBuoc_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenHauTo",
            """
            using Microsoft.EntityFrameworkCore;
            namespace BaseAuth.Modules.ToChuc.Application
            {
                public sealed class SaiNen : DbContext { }
                public sealed class DungDbContext : DbContext { }
                public sealed class LoiSai : InvalidOperationException { }
                public sealed class LoiDungException : InvalidOperationException { }
                public sealed class KiemTraDonVi : FluentValidation.AbstractValidator<string> { }
                public sealed class DonViRequirement : Microsoft.AspNetCore.Authorization.IAuthorizationRequirement { }
                public sealed class SaiYeuCau : Microsoft.AspNetCore.Authorization.IAuthorizationRequirement { }
                public sealed class GiuNguyen { }
            }
            """);

        var viPham = DatTenLuat.KiemTraHauToBatBuoc(assembly.GetTypes());

        viPham.Count.ShouldBe(4);
        viPham.ShouldContain(v => v.Contains("SaiNen", StringComparison.Ordinal) && v.Contains("DbContext", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("LoiSai", StringComparison.Ordinal) && v.Contains("Exception", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("KiemTraDonVi", StringComparison.Ordinal) && v.Contains("Validator", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("SaiYeuCau", StringComparison.Ordinal) && v.Contains("Requirement", StringComparison.Ordinal));
    }

    [Fact]
    public void Enum_KhiCoNoneUnknownHoacFlagsSaiTen_ThatBai()
    {
        var assembly = ModuleThu.BienDich(
            "DatTenEnum",
            """
            namespace BaseAuth.Modules.ToChuc.Domain
            {
                public enum TrangThaiThu { None = 0, Mot = 1 }
                public enum KhacThu { Unknown = 0, Mot = 1 }
                [System.Flags] public enum QuyenThu { KhongXacDinh = 0, Doc = 1, Ghi = 2 }
                [System.Flags] public enum DanhSachQuyenThu { KhongXacDinh = 0, Doc = 1 }
                public enum DungThu { KhongXacDinh = 0, Mot = 1 }
            }
            """);

        var viPham = DatTenLuat.KiemTraEnum(assembly.GetTypes());

        viPham.Count.ShouldBe(3);
        viPham.ShouldContain(v => v.Contains("TrangThaiThu.None", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("KhacThu.Unknown", StringComparison.Ordinal));
        viPham.ShouldContain(v => v.Contains("QuyenThu]", StringComparison.Ordinal) && v.Contains("DanhSach", StringComparison.Ordinal));
    }
}
