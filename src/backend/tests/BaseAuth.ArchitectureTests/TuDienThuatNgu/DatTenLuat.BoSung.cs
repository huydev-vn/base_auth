using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>Luat dat ten backend bo sung: DT-NET-04, 06, 10; DT-TRON-04, 05, 06; DT-QH-03; DT-KHAC-03, 05.</summary>
internal static partial class DatTenLuat
{
    private static readonly string[] NamespaceThuVien = ["Microsoft.AspNetCore.Identity", "OpenIddict", "Quartz", "Hangfire"];

    private static readonly string[] KieuThuVien = ["System.Security.Claims.ClaimsPrincipal", "Microsoft.AspNetCore.Http.HttpContext", "Microsoft.AspNetCore.Http.IFormFile"];

    // Thanh vien ke thua tu IdentityUser<> va tu Viet trung nghia bi cam them (DT-TRON-05).
    private static readonly string[] TenVietTrungNghiaIdentity =
        ["TenDangNhap", "SoDienThoai", "DiaChiEmail", "ThuDienTu", "MatKhauBam", "DaXacNhanEmail", "DaXacNhanSoDienThoai", "DaBatMfa", "SoLanDangNhapSai", "ThoiDiemHetTamKhoa"];

    private static readonly string[] MaVaiTroHeThongHopLe = ["QuanTriHeThong", "QuanTriAnNinh", "KiemToanVien"];

    /// <summary>
    /// DT-NET-04: mot kieu cap cao mot tep, ten tep = ten kieu (generic bo tham so). Cac kieu cung ten khac so tham so generic (<c>Result</c>, <c>Result&lt;T&gt;</c>) tinh la mot;
    /// tep phan manh <c>Kieu.PhanMot.cs</c> hop le.
    /// </summary>
    public static List<string> KiemTraMotKieuMotTep(string tenTep, string nguon)
    {
        var viPham = new List<string>();
        var ten = Path.GetFileNameWithoutExtension(tenTep);
        var khaiBao = CSharpSyntaxTree.ParseText(nguon, new CSharpParseOptions(LanguageVersion.Latest)).GetRoot().DescendantNodes()
            .Where(n => n is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax && !n.Ancestors().Any(a => a is BaseTypeDeclarationSyntax))
            .Select(n => n switch
            {
                TypeDeclarationSyntax t => (Ten: t.Identifier.ValueText, Generic: t.TypeParameterList is not null),
                BaseTypeDeclarationSyntax b => (Ten: b.Identifier.ValueText, Generic: false),
                _ => (Ten: ((DelegateDeclarationSyntax)n).Identifier.ValueText, Generic: ((DelegateDeclarationSyntax)n).TypeParameterList is not null),
            })
            .ToList();
        var kieuCapCao = khaiBao.Select(k => k.Ten).Distinct(StringComparer.Ordinal).ToList();
        if (kieuCapCao.Count > 1)
        {
            viPham.Add($"DT-NET-04 [{tenTep}]: tep chua {kieuCapCao.Count} kieu cap cao ({string.Join(", ", kieuCapCao)}); moi kieu mot tep");
        }
        else if (kieuCapCao.Count == 1)
        {
            // Kieu generic cung ten voi kieu khong generic dat tep <Ten>OfT.cs (Meziantou MA0048 chap nhan, vd. Result.cs + ResultOfT.cs).
            var tenHopLe = khaiBao.Any(k => k.Generic) ? new[] { kieuCapCao[0], kieuCapCao[0] + "OfT" } : [kieuCapCao[0]];
            if (!tenHopLe.Contains(ten, StringComparer.Ordinal) && !ten.StartsWith(kieuCapCao[0] + ".", StringComparison.Ordinal))
            {
                viPham.Add($"DT-NET-04 [{tenTep}]: ten tep '{ten}' phai bang ten kieu '{kieuCapCao[0]}'");
            }
        }

        return viPham;
    }

    /// <summary>DT-NET-06: ten slice (namespace <c>*.Modules.&lt;M&gt;.Application.Features.&lt;S&gt;</c>) duy nhat toan he thong, khong xuat hien o hai module.</summary>
    public static List<string> KiemTraTenSliceDuyNhat(IEnumerable<Type> kieu) =>
        [.. kieu.Select(k => SliceCuaKieu().Match(k.Namespace ?? string.Empty))
            .Where(m => m.Success)
            .Select(m => (Module: m.Groups["m"].Value, Slice: m.Groups["s"].Value))
            .Distinct()
            .GroupBy(x => x.Slice, StringComparer.Ordinal)
            .Where(g => g.Select(x => x.Module).Distinct(StringComparer.Ordinal).Count() > 1)
            .Select(g => $"DT-NET-06 [{g.Key}]: ten slice trung o cac module {string.Join(", ", g.Select(x => x.Module))}")];

    /// <summary>DT-TRON-04: kieu thu vien (Identity, OpenIddict, Quartz, Hangfire, ClaimsPrincipal, HttpContext, IFormFile) khong lo ra thanh vien cua kieu trong <c>*.Contracts</c>, <c>*.Domain</c> (tru <c>TaiKhoan</c> theo DT-TRON-05).</summary>
    public static List<string> KiemTraKieuThuVienTrongContractsDomain(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k) && DuongDanMienDto().IsMatch(k.Namespace ?? string.Empty) && !string.Equals(k.FullName, "BaseAuth.Modules.DinhDanh.Domain.TaiKhoan", StringComparison.Ordinal)))
        {
            var cacKieu = new List<(string ViTri, Type Kieu)>();
            if (k.BaseType is not null)
            {
                cacKieu.Add(("ke thua", k.BaseType));
            }

            cacKieu.AddRange(k.GetInterfaces().Select(i => ("giao dien", i)));
            foreach (var p in k.GetProperties(MoiThanhVien).Where(p => !(p.GetMethod?.IsPrivate ?? true) || (p.SetMethod is { IsPrivate: false })))
            {
                cacKieu.Add(($"thuoc tinh {p.Name}", p.PropertyType));
            }

            foreach (var f in k.GetFields(MoiThanhVien).Where(f => !f.IsPrivate))
            {
                cacKieu.Add(($"truong {f.Name}", f.FieldType));
            }

            foreach (var m in k.GetMethods(MoiThanhVien).Where(m => !m.IsPrivate && !m.IsSpecialName))
            {
                cacKieu.Add(($"phuong thuc {m.Name} (tra ve)", m.ReturnType));
                cacKieu.AddRange(m.GetParameters().Select(t => ($"phuong thuc {m.Name} (tham so {t.Name})", t.ParameterType)));
            }

            foreach (var (viTri, loai) in cacKieu)
            {
                var thuVien = TimKieuThuVien(loai);
                if (thuVien is not null)
                {
                    viPham.Add($"DT-TRON-04 [{k.FullName}]: {viTri} dung kieu thu vien {thuVien}; chi Infrastructure/Api cua module so huu va Foundation duoc dung");
                }
            }
        }

        return viPham;
    }

    /// <summary>DT-TRON-05: kieu ke thua <c>IdentityUser&lt;&gt;</c> giu ten thanh vien ke thua, khong them thuoc tinh Viet trung nghia (<c>TenDangNhap</c>, <c>SoDienThoai</c>...).</summary>
    public static List<string> KiemTraThuocTinhTrungNghiaIdentity(IEnumerable<Type> kieu) =>
        [.. kieu.Where(KeThuaIdentityUser)
            .SelectMany(k => k.GetProperties(MoiThanhVien).Where(p => TenVietTrungNghiaIdentity.Contains(p.Name, StringComparer.Ordinal)).Select(p => $"DT-TRON-05 [{k.FullName}.{p.Name}]: cam them thuoc tinh Viet trung nghia voi thanh vien ke thua cua IdentityUser; ten Viet chi o DTO"))];

    /// <summary>DT-TRON-06: lop trien khai interface cua ta (<c>BaseAuth.*</c>, <c>I&lt;Ten&gt;</c>) trong <c>Infrastructure</c>/<c>Api</c>/<c>Application</c> chua nguyen ten interface bo <c>I</c> (it nhat mot interface khai bao truc tiep).</summary>
    public static List<string> KiemTraTenAdapter(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k is { IsClass: true, IsAbstract: false } && !TuDienThuatNguKiemTra.TenLaSinhTuDong(k) && k.DeclaringType is null && TangTrienKhai().IsMatch(k.Namespace ?? string.Empty)))
        {
            var cuaTa = k.GetInterfaces()
                .Where(i => (i.Namespace ?? string.Empty).StartsWith("BaseAuth.", StringComparison.Ordinal) && TenInterfaceCuaTa().IsMatch(TenGoc(i)))
                .Where(i => k.BaseType is null || !k.BaseType.GetInterfaces().Contains(i))
                .ToList();
            if (cuaTa.Count > 0 && !cuaTa.Any(i => k.Name.Contains(TenGoc(i)[1..], StringComparison.Ordinal)))
            {
                viPham.Add($"DT-TRON-06 [{k.FullName}]: lop trien khai {string.Join(", ", cuaTa.Select(TenGoc))} phai chua nguyen ten interface bo I");
            }
        }

        return viPham;
    }

    /// <summary>DT-QH-03: ma vai tro he thong thuoc tap tu dien; vai tro runtime khop <c>^[A-Z][A-Za-z0-9]{1,63}$</c>.</summary>
    public static List<string> KiemTraMaVaiTro(string ma, bool laVaiTroHeThong, TuDienDaDoc tuDien)
    {
        var viPham = new List<string>();
        if (laVaiTroHeThong && !(tuDien.ThuatNgu.Any(d => d.DinhDanh.Contains(ma, StringComparer.Ordinal)) && MaVaiTroHeThongHopLe.Contains(ma, StringComparer.Ordinal)))
        {
            viPham.Add($"DT-QH-03 [{ma}]: ma vai tro he thong phai thuoc {string.Join(", ", MaVaiTroHeThongHopLe)} va co trong tu dien");
        }

        if (!laVaiTroHeThong && !MaVaiTroRuntime().IsMatch(ma))
        {
            viPham.Add($"DT-QH-03 [{ma}]: ma vai tro runtime phai khop ^[A-Z][A-Za-z0-9]{{1,63}}$");
        }

        return viPham;
    }

    /// <summary>
    /// DT-KHAC-03: ma danh muc Pascal khong dau, moi tu (tach theo Pascal) co trong tu dien (ma nhu <c>LoaiDonVi</c> la du lieu, khong la dong tu dien rieng; CH-69); ma muc do nguoi dung nhap khop
    /// <c>^[A-Za-z0-9_.-]{1,64}$</c>.
    /// </summary>
    public static List<string> KiemTraMaDanhMuc(string maDanhMuc, IEnumerable<string> maMuc, IReadOnlySet<string> tapTuTrongTuDien)
    {
        var viPham = new List<string>();
        if (!DoanPascal().IsMatch(maDanhMuc) || ChuyenTen.TachPascal(maDanhMuc).Any(t => !tapTuTrongTuDien.Contains(t)))
        {
            viPham.Add($"DT-KHAC-03 [{maDanhMuc}]: ma danh muc phai Pascal khong dau, moi tu co trong tu dien");
        }

        viPham.AddRange(maMuc.Where(m => !MaMucDanhMuc().IsMatch(m)).Select(m => $"DT-KHAC-03 [{maDanhMuc}/{m}]: ma muc phai khop ^[A-Za-z0-9_.-]{{1,64}}$"));
        return viPham;
    }

    /// <summary>DT-KHAC-05: kieu <c>*Job</c> thuoc <c>*.Modules.&lt;M&gt;.*</c> co hang <c>MaTacVu</c> = <c>&lt;M&gt;.&lt;TenJob bo Job&gt;</c>.</summary>
    public static List<string> KiemTraMaTacVu(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k.IsClass && !k.IsAbstract && k.Name.EndsWith("Job", StringComparison.Ordinal) && ModuleCuaKieu().IsMatch(k.Namespace ?? string.Empty)))
        {
            var module = ModuleCuaKieu().Match(k.Namespace!).Groups["m"].Value;
            var kyVong = $"{module}.{k.Name[..^"Job".Length]}";
            var hang = k.GetField("MaTacVu", BindingFlags.Public | BindingFlags.Static);
            if (hang is null || !hang.IsLiteral || hang.FieldType != typeof(string))
            {
                viPham.Add($"DT-KHAC-05 [{k.FullName}]: thieu hang const string MaTacVu = \"{kyVong}\"");
            }
            else if (!string.Equals((string)hang.GetRawConstantValue()!, kyVong, StringComparison.Ordinal))
            {
                viPham.Add($"DT-KHAC-05 [{k.FullName}.MaTacVu]: gia tri '{hang.GetRawConstantValue()}' phai la '{kyVong}'");
            }
        }

        return viPham;
    }

    /// <summary>DT-NET-10: ten du an tu template <c>dotnet new</c> la PascalCase khong dau, khac Foundation/Modules.</summary>
    public static List<string> KiemTraTenDuAn(string tenDuAn) =>
        !DoanPascal().IsMatch(tenDuAn) || tenDuAn is "Foundation" or "Modules"
            ? [$"DT-NET-10 [{tenDuAn}]: <TenDuAn> phai PascalCase khong dau ^[A-Z][A-Za-z0-9]*$, khac Foundation/Modules"]
            : [];

    private static string? TimKieuThuVien(Type loai)
    {
        var goc = loai.HasElementType ? loai.GetElementType()! : loai;
        var ten = goc.IsGenericType ? goc.GetGenericTypeDefinition().FullName : goc.FullName;
        if (ten is not null && (KieuThuVien.Contains(ten, StringComparer.Ordinal) || NamespaceThuVien.Any(n => (goc.Namespace ?? string.Empty).StartsWith(n, StringComparison.Ordinal))))
        {
            return ten;
        }

        return goc.IsGenericType ? goc.GetGenericArguments().Select(TimKieuThuVien).FirstOrDefault(t => t is not null) : null;
    }

    private static bool KeThuaIdentityUser(Type k)
    {
        for (var t = k.BaseType; t is not null; t = t.BaseType)
        {
            if (t.IsGenericType
                ? t.GetGenericTypeDefinition().FullName?.StartsWith("Microsoft.AspNetCore.Identity.IdentityUser`", StringComparison.Ordinal) == true
                : string.Equals(t.FullName, "Microsoft.AspNetCore.Identity.IdentityUser", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static string TenGoc(Type loai)
    {
        var ten = loai.Name;
        var dau = ten.IndexOf('`', StringComparison.Ordinal);
        return dau >= 0 ? ten[..dau] : ten;
    }

    [GeneratedRegex(@"\.Modules\.(?<m>[A-Za-z0-9]+)\.Application\.Features\.(?<s>[A-Za-z0-9]+)(\.|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex SliceCuaKieu();

    [GeneratedRegex(@"\.Modules\.(?<m>[A-Za-z0-9]+)\.", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex ModuleCuaKieu();

    [GeneratedRegex(@"(^BaseAuth\.Foundation\.(Infrastructure|Api|Application)(\.|$))|\.Modules\.[A-Za-z0-9]+\.(Infrastructure|Application)(\.|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TangTrienKhai();

    [GeneratedRegex(@"^I[A-Z][A-Za-z0-9]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TenInterfaceCuaTa();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]{1,63}$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MaVaiTroRuntime();

    [GeneratedRegex(@"^[A-Za-z0-9_.-]{1,64}$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex MaMucDanhMuc();
}
