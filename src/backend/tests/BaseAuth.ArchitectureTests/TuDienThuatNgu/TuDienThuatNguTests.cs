using System.Reflection;
using BaseAuth.ArchitectureTests.KienTruc;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// <c>tu-dien-thuat-ngu.md</c> muc 9 (TD-57, TD-80..TD-85) va DT-CHUYEN-01, DT-CHUYEN-02: doc hai tep tu dien, kiem ban than tu dien, ten entity,
/// permission code, doan dau ma, cap cam tren assembly Foundation that. Moi luat co mot ca "vi pham phai bi bat" tren du lieu thu.
/// </summary>
public sealed class TuDienThuatNguTests
{
    private static readonly string TepBatBuoc = Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu.md");

    private static readonly string TepDuAn = Path.Combine(ThuMucRepo.Goc, "docs", "rules", "tu-dien-thuat-ngu-du-an.md");

    private static readonly Lazy<TuDienDaDoc> TuDienThat = new(() => TuDienDaDoc.DocTep(TepBatBuoc, TepDuAn));

    private const string BangMauTieuDe = "| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |\n|---|---|---|---|---|\n";

    [Fact]
    public void TuDien_KhiDocTepThat_CoDu8ModuleVaCacBang()
    {
        var tuDien = TuDienThat.Value;

        tuDien.TapModule.ShouldBe(["DinhDanh", "PhanQuyen", "ToChuc", "NhatKy", "CauHinh", "ThongBao", "TepTin", "TacVuNen"], ignoreOrder: true);
        tuDien.NghiepVu.Count().ShouldBeGreaterThan(50);
        tuDien.DongTu.SelectMany(d => d.DinhDanh).Contains("LayDanhSach", StringComparer.Ordinal).ShouldBeTrue();
        tuDien.CapCam.ShouldNotBeEmpty();
        tuDien.NgoaiLe.ShouldNotBeEmpty();
    }

    [Fact]
    public void TuDien_KhiKiemTraBanThan_KhongViPhamTd80()
    {
        TuDienThuatNguKiemTra.KiemTraBanThan(TuDienThat.Value).ShouldBeEmpty();
    }

    [Fact]
    public void TuDien_KhiHopNhatHaiTep_KhongTrungDinhDanhKhaiNiemModuleSchema()
    {
        TuDienThuatNguKiemTra.KiemTraHopNhat(TuDienThat.Value).ShouldBeEmpty();
    }

    [Fact]
    public void KiemTraHopNhat_KhiHaiTepTrungDinhDanh_PhatHien()
    {
        var tepDuAn = TuDienDaDoc.DocVanBan(BangMauTieuDe.Insert(0, "## Thuật ngữ\n\n") + "| nhân viên | `NguoiDung` | `to_chuc.nguoi_dung_du_an` | — | Trùng. |\n", "tu-dien-thuat-ngu-du-an.md");
        var hopNhat = TuDienDaDoc.HopNhat(TuDienThat.Value, tepDuAn);

        TuDienThuatNguKiemTra.KiemTraHopNhat(hopNhat).ShouldContain(v => v.Contains("TD-57", StringComparison.Ordinal) && v.Contains("NguoiDung", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("| a | `NguoiDung` | — | — | x |\n| b | `NguoiDung` | — | — | y |", "trung voi")]
    [InlineData("| a | `nguoiDung` | — | — | x |", "khong khop ^[A-Z]")]
    [InlineData("| a | `DinhDanh` | — | — | x |", "trung ten module")]
    [InlineData("| a | `CotThu` | `to_chuc.cot_khac` | — | x |", "khac snake_case")]
    [InlineData("| a | `CotThu` | `Cot_Hoa` | — | x |", "khong khop ^[a-z_]")]
    [InlineData("| a | `CotThu` | `xx_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx` | — | x |", "63 byte")]
    [InlineData("| a | `CotThu` | — | `Url_Hoa` | x |", "khong khop ^[a-z]")]
    [InlineData("| a | `CotThu` | — | `url-khac` | x |", "khac kebab-case")]
    [InlineData("| a | `CotThu` | — | — |", "so cot")]
    [InlineData("| a | `CotThu` | `to_chuc.cot_thu` | — | x |\n| b | `KhacCot` | `to_chuc.cot_thu` (thư viện) | — | y |", "trung voi")]
    public void KiemTraBanThan_KhiBangViPham_PhatHienTd80(string dongViPham, string noiDungLoi)
    {
        var tuDien = DocBangMau(dongViPham);

        TuDienThuatNguKiemTra.KiemTraBanThan(tuDien).ShouldContain(v => v.Contains(noiDungLoi, StringComparison.Ordinal) && v.Contains("TD-80", StringComparison.Ordinal) && v.Contains(TuDienThuatNguKiemTra.ChiDan, StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTraBanThan_KhiTrungKhaiNiem_PhatHien()
    {
        var tuDien = DocBangMau("| tài khoản | `TaiKhoanMot` | — | — | x |\n| Tài khoản | `TaiKhoanHai` | — | — | y |");

        TuDienThuatNguKiemTra.KiemTraBanThan(tuDien).ShouldContain(v => v.Contains("khai niem", StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTraBanThan_KhiBangDungCauTruc_KhongViPham()
    {
        var tuDien = DocBangMau("| cột thử | `CotThu` | `to_chuc.cot_thu`; `cot_thu.ma` | `cot-thu` | x |\n| mã thư viện | `MaThuVien` | `cot_thu.user_name` (thư viện) | — | y |");

        TuDienThuatNguKiemTra.KiemTraBanThan(tuDien).ShouldBeEmpty();
    }

    [Fact]
    public void KiemTraBanThan_KhiSchemaModuleSaiSnakeCase_PhatHien()
    {
        var tuDien = TuDienDaDoc.DocVanBan("## 2. Tên chốt của 8 module hệ thống\n\n| Tên module | Định danh code | Schema DB | Đoạn URL | Thư mục FE | Tiền tố permission | Trách nhiệm |\n|---|---|---|---|---|---|---|\n| Thử | `ToChuc` | `tochuc` | `to-chuc` | f | `ToChuc.` | t |\n", "thu.md");

        TuDienThuatNguKiemTra.KiemTraBanThan(tuDien).ShouldContain(v => v.Contains("schema", StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTraTenEntity_KhiEntityThatKhongTrongTuDien_PhatHien()
    {
        var thu = ModuleThu.BienDich(
            "TuDienEntityThu",
            """
            using BaseAuth.Foundation.Domain.Entities;
            namespace TuDienEntityThu;
            public readonly record struct NhanVienThuId(Guid GiaTri) : IIdKieuManh<NhanVienThuId> { public static NhanVienThuId Tao(Guid giaTri) => new(giaTri); }
            public sealed class NhanVienThu(NhanVienThuId id) : Entity<NhanVienThuId>(id) { }
            public readonly record struct NguoiDungId(Guid GiaTri) : IIdKieuManh<NguoiDungId> { public static NguoiDungId Tao(Guid giaTri) => new(giaTri); }
            public sealed class NguoiDung(NguoiDungId id) : AggregateRoot<NguoiDungId>(id) { }
            """);

        TuDienThuatNguKiemTra.KiemTraTenEntity(thu.GetTypes(), TuDienThat.Value)
            .ShouldContain(v => v.Contains("TD-81", StringComparison.Ordinal) && v.Contains("NhanVienThu", StringComparison.Ordinal));
        TuDienThuatNguKiemTra.KiemTraTenEntity(thu.GetTypes().Where(k => string.Equals(k.Name, "NguoiDung", StringComparison.Ordinal)), TuDienThat.Value).ShouldBeEmpty();
    }

    [Fact]
    public void Foundation_KhiDuyetKieuEntity_TenCoTrongTuDien()
    {
        TuDienThuatNguKiemTra.KiemTraTenEntity(Assemblies.Foundation.SelectMany(a => a.GetTypes()), TuDienThat.Value).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("PhanQuyen.VaiTro.Tao", 0)]
    [InlineData("PhanQuyen.VaiTro.QuanLy", 1)]
    [InlineData("PhanQuyen.NhanVien.Tao", 1)]
    [InlineData("KhacModule.VaiTro.Tao", 1)]
    [InlineData("PhanQuyen.VaiTro", 1)]
    public void KiemTraQuyenHan_KhiMaSaiTungDoan_PhatHienTd81(string ma, int soViPhamToiThieu)
    {
        var viPham = TuDienThuatNguKiemTra.KiemTraQuyenHan(ma, TuDienThat.Value);

        if (soViPhamToiThieu == 0)
        {
            viPham.ShouldBeEmpty();
        }
        else
        {
            viPham.Count.ShouldBeGreaterThanOrEqualTo(soViPhamToiThieu);
            viPham.ShouldAllBe(v => v.Contains("TD-81", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData("HeThong.Request.KhongHopLe", true, true)]
    [InlineData("HeThong.Request.KhongHopLe", false, false)]
    [InlineData("PhanQuyen.VaiTro.MaDaTonTai", false, true)]
    [InlineData("KhacModule.VaiTro.MaDaTonTai", true, false)]
    public void KiemTraDoanDauMa_KhiDoanDauSai_PhatHienTd82(string ma, bool choPhepHeThong, bool hopLe)
    {
        var viPham = TuDienThuatNguKiemTra.KiemTraDoanDauMa(ma, choPhepHeThong, TuDienThat.Value);

        (viPham.Count == 0).ShouldBe(hopLe);
        viPham.ShouldAllBe(v => v.Contains("TD-82", StringComparison.Ordinal));
    }

    [Fact]
    public void Foundation_KhiDuyetMaLoi_DoanDauThuocModuleHoacHeThong()
    {
        var ma = Assemblies.Foundation.SelectMany(a => a.GetTypes())
            .Where(k => string.Equals(k.Name, "MaLoi", StringComparison.Ordinal) && k.IsAbstract && k.IsSealed)
            .SelectMany(k => k.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToList();

        ma.ShouldNotBeEmpty();
        foreach (var m in ma)
        {
            TuDienThuatNguKiemTra.KiemTraDoanDauMa(m, choPhepHeThong: true, TuDienThat.Value).ShouldBeEmpty();
        }
    }

    [Theory]
    [InlineData("UserService")]
    [InlineData("RoleDto")]
    [InlineData("TaoVaiTroRoleHandler")]
    [InlineData("DanhSachPermission")]
    [InlineData("auditlog")]
    public void KiemTraCapCam_KhiTenChuaTokenCam_PhatHienTd83(string ten)
    {
        var viPham = TuDienThuatNguKiemTra.KiemTraCapCam([(ten, "kieu thu")], TuDienThat.Value);

        if (string.Equals(ten, "auditlog", StringComparison.Ordinal))
        {
            viPham.ShouldBeEmpty();
            return;
        }

        viPham.ShouldNotBeEmpty();
        viPham.ShouldAllBe(v => v.Contains("TD-83", StringComparison.Ordinal) && v.Contains(TuDienThuatNguKiemTra.ChiDan, StringComparison.Ordinal));
    }

    [Fact]
    public void KiemTraCapCam_KhiDayTokenNhieuTu_PhatHienDungDayLienTiep()
    {
        TuDienThuatNguKiemTra.KiemTraCapCam([("MyAuditLogService", "kieu thu")], TuDienThat.Value).ShouldNotBeEmpty();
        TuDienThuatNguKiemTra.KiemTraCapCam([("AuditCuaLog", "kieu thu")], TuDienThat.Value).ShouldBeEmpty();
        TuDienThuatNguKiemTra.KiemTraCapCam([("NhatKyKiemToan", "kieu thu")], TuDienThat.Value).ShouldBeEmpty();
    }

    [Fact]
    public void Foundation_KhiDuyetTenKieuVaThanhVienDoTaDat_KhongChuaTokenCamTd83()
    {
        var ten = new List<(string, string)>();
        foreach (var kieu in Assemblies.Foundation.SelectMany(a => a.GetTypes()).Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k)))
        {
            ten.Add((TuDienThuatNguKiemTra.TenKhongSoNhieu(kieu), kieu.FullName ?? kieu.Name));
            foreach (var thanhVien in kieu.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                         .Where(m => m.MemberType is MemberTypes.Method or MemberTypes.Property or MemberTypes.Field or MemberTypes.Event)
                         .Where(TuDienThuatNguKiemTra.LaThanhVienDoTaDat))
            {
                ten.Add((thanhVien.Name, $"{kieu.FullName}.{thanhVien.Name}"));
            }
        }

        TuDienThuatNguKiemTra.KiemTraCapCam(ten, TuDienThat.Value).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("Đơn vị và cấp dưới", "Don vi va cap duoi")]
    [InlineData("Đường dẫn Ơ ư", "Duong dan O u")]
    [InlineData("đăng nhập", "dang nhap")]
    [InlineData("ASCII giữ nguyên", "ASCII giu nguyen")]
    public void BoDau_KhiChuoiCoDau_BoDauVaDoiD(string vao, string ketQua)
    {
        ChuyenTen.BoDau(vao).ShouldBe(ketQua);
    }

    [Theory]
    [InlineData("Đơn vị và cấp dưới", "DonViVaCapDuoi")]
    [InlineData("lịch sử mật khẩu", "LichSuMatKhau")]
    public void SangPascal_KhiCumTuViet_TachTheoAmTiet(string vao, string ketQua)
    {
        ChuyenTen.SangPascal(vao).ShouldBe(ketQua);
    }

    [Theory]
    [InlineData("LichSuMatKhau", "lich_su_mat_khau", "lich-su-mat-khau", "lichSuMatKhau")]
    [InlineData("DiaChiIp", "dia_chi_ip", "dia-chi-ip", "diaChiIp")]
    [InlineData("MatKhauSha256Hash", "mat_khau_sha256_hash", "mat-khau-sha256-hash", "matKhauSha256Hash")]
    public void SangSnakeKebabCamel_KhiPascalHopLe_TachTungTu(string pascal, string snake, string kebab, string camel)
    {
        ChuyenTen.SangSnake(pascal).ShouldBe(snake);
        ChuyenTen.SangKebab(pascal).ShouldBe(kebab);
        ChuyenTen.SangCamel(pascal).ShouldBe(camel);
    }

    private static TuDienDaDoc DocBangMau(string cacDong) =>
        TuDienDaDoc.DocVanBan("## 3.2. Module Thử\n\n" + BangMauTieuDe + cacDong + "\n\n## 2. Tên chốt của 8 module hệ thống\n\n| Tên module | Định danh code | Schema DB | Đoạn URL | Thư mục FE | Tiền tố permission | Trách nhiệm |\n|---|---|---|---|---|---|---|\n| Tổ chức | `ToChuc` | `to_chuc` | `to-chuc` | f | `ToChuc.` | t |\n| Định danh | `DinhDanh` | `dinh_danh` | `dinh-danh` | f | `DinhDanh.` | t |\n", "thu.md");
}
