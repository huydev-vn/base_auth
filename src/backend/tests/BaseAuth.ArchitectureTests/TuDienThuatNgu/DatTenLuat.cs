using System.Reflection;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Domain.Results;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BaseAuth.ArchitectureTests.TuDienThuatNgu;

/// <summary>
/// Luat dat ten backend cua <c>dat-ten.md</c> kiem bang reflection/Roslyn: DT-NET-01, 07, 09; DT-ANH-02; DT-TRON-02, 03; DT-QH-01, 02; DT-KHAC-01, 02, 04, 07, 09;
/// DT-CHUYEN-07, 08; DT-NEN-05. Moi ham tra vi pham co ma luat va vi tri.
/// </summary>
internal static partial class DatTenLuat
{
    private static readonly string[] DonViThoiLuong = ["Giay", "Phut", "Gio", "Ngay", "Byte"];

    private static readonly string[] NgoaiLeDongTu = ["Add", "Use", "Map", "Log", "To", "Nhan", "Handle", "Dispose", "InitializeAsync", "DisposeAsync", "ExecuteAsync", "Configure", "InvokeAsync", "OnModelCreating", "Up", "Down", "Equals", "GetHashCode", "ToString"];

    private static readonly string[] TenKhoangTheoApi = ["TuNgay", "DenNgay", "TuThoiDiem", "DenThoiDiem"];

    private static readonly string[] TienToBool = ["La", "Co", "Da", "Duoc"];

    private const BindingFlags MoiThanhVien = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    /// <summary>DT-NET-01: ten project/assembly theo regex cua <c>dat-ten.md</c>.</summary>
    public static List<string> KiemTraTenProject(IEnumerable<string> tenProject, string tenDuAn = "BaseAuth")
    {
        var regex = new Regex($@"^({Regex.Escape(tenDuAn)}|BaseAuth)\.(Foundation\.(Domain|Application|Infrastructure|Contracts|Api)|Modules\.[A-Z][A-Za-z0-9]*\.(Domain|Application|Infrastructure|Contracts|Api)|Api|Bff|AppHost|ServiceDefaults)(\.(UnitTests|IntegrationTests))?$|^{Regex.Escape(tenDuAn)}\.ArchitectureTests$|^BaseAuth\.ArchitectureTests$", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(2));
        return [.. tenProject.Where(t => !regex.IsMatch(t)).Select(t => $"DT-NET-01 [{t}]: ten project khong khop mau BaseAuth.Foundation.<Tang>, BaseAuth.Modules.<M>.<Tang>, host, test")];
    }

    /// <summary>DT-NET-09: ten kieu (bo <c>`n</c>) khong trung doan namespace nao.</summary>
    public static List<string> KiemTraTenKieuKhongTrungNamespace(IReadOnlyList<Type> kieu)
    {
        var doanNamespace = kieu.Where(k => k.Namespace is not null).SelectMany(k => k.Namespace!.Split('.')).ToHashSet(StringComparer.Ordinal);
        return [.. kieu.Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k) && k.DeclaringType is null && doanNamespace.Contains(TuDienThuatNguKiemTra.TenKhongSoNhieu(k))).Select(k => $"DT-NET-09 [{k.FullName}]: ten kieu trung doan namespace trong solution")];
    }

    /// <summary>DT-ANH-02: kieu trong Domain/Contracts/Application khong chua token <c>Session</c>.</summary>
    public static List<string> KiemTraSession(IEnumerable<Type> kieu) =>
        [.. kieu.Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k) && DuongDanMienNghiepVu().IsMatch(k.Namespace ?? string.Empty) && ChuyenTen.TachPascal(k.Name).Contains("Session", StringComparer.Ordinal))
            .Select(k => $"DT-ANH-02 [{k.FullName}]: Session chi cho ha tang; nghiep vu dung PhienDangNhap")];

    /// <summary>DT-TRON-02: token <c>Async</c> chi o cuoi ten phuong thuc.</summary>
    public static List<string> KiemTraAsync(IEnumerable<Type> kieu) =>
        [.. LayPhuongThucTaDat(kieu).Where(m => m.Name.Contains("Async", StringComparison.Ordinal) && !m.Name.EndsWith("Async", StringComparison.Ordinal))
            .Select(m => $"DT-TRON-02 [{m.DeclaringType!.FullName}.{m.Name}]: token Async chi o cuoi ten phuong thuc")];

    /// <summary>DT-TRON-03: phuong thuc do ta dat bat dau bang dong tu chuan 3.10 hoac ngoai le (b)-(g).</summary>
    public static List<string> KiemTraDongTu(IEnumerable<Type> kieu, TuDienDaDoc tuDien)
    {
        var dongTu = tuDien.DongTu.SelectMany(d => d.DinhDanh).ToHashSet(StringComparer.Ordinal);
        var viPham = new List<string>();
        foreach (var m in LayPhuongThucTaDat(kieu))
        {
            var ten = m.Name.EndsWith("Async", StringComparison.Ordinal) ? m.Name[..^5] : m.Name;
            var dau = ChuyenTen.TachPascal(ten);
            var boolHopLe = m.ReturnType == typeof(bool) && TienToBool.Contains(dau[0], StringComparer.Ordinal);
            var batDauDongTu = Enumerable.Range(1, dau.Count).Any(n => dongTu.Contains(string.Concat(dau.Take(n))));
            if (!batDauDongTu && !boolHopLe && !NgoaiLeDongTu.Contains(dau[0], StringComparer.Ordinal))
            {
                viPham.Add($"DT-TRON-03 [{m.DeclaringType!.FullName}.{m.Name}]: phuong thuc phai bat dau bang dong tu chuan (tu dien 3.10), Add/Use/Map, Log, To, hoac La/Co/Da/Duoc tra bool");
            }
        }

        return viPham;
    }

    /// <summary>DT-QH-01, 02: lop tinh <c>*QuyenHan</c>, lop long = khai niem, hang = hanh dong, gia tri = ghep ten, regex 3 doan, khong trung.</summary>
    public static List<string> KiemTraQuyenHan(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        var daCo = new HashSet<string>(StringComparer.Ordinal);
        foreach (var goc in kieu.Where(k => k.IsAbstract && k.IsSealed && k.DeclaringType is null && k.Name.EndsWith("QuyenHan", StringComparison.Ordinal) && k.GetNestedTypes().Length > 0))
        {
            var module = goc.Name[..^"QuyenHan".Length];
            foreach (var khaiNiem in goc.GetNestedTypes())
            {
                foreach (var hang in khaiNiem.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string)))
                {
                    var giaTri = (string)hang.GetRawConstantValue()!;
                    var kyVong = $"{module}.{khaiNiem.Name}.{hang.Name}";
                    if (!string.Equals(giaTri, kyVong, StringComparison.Ordinal))
                    {
                        viPham.Add($"DT-QH-02 [{goc.FullName}.{khaiNiem.Name}.{hang.Name}]: gia tri '{giaTri}' phai bang ghep ten '{kyVong}'");
                    }

                    if (!BaDoanPascal().IsMatch(giaTri))
                    {
                        viPham.Add($"DT-QH-01 [{goc.FullName}.{khaiNiem.Name}.{hang.Name}]: permission code '{giaTri}' khong khop 3 doan Pascal");
                    }

                    if (!daCo.Add(giaTri))
                    {
                        viPham.Add($"DT-QH-01 [{goc.FullName}.{khaiNiem.Name}.{hang.Name}]: permission code '{giaTri}' bi trung");
                    }
                }
            }
        }

        return viPham;
    }

    /// <summary>DT-KHAC-01: ma loi (hang <c>MaLoi</c>, truong <c>LoiMien</c> trong <c>*Errors</c>) 3 doan Pascal, doan dau thuoc module hoac HeThong, khong trung.</summary>
    public static List<string> KiemTraMaLoi(IEnumerable<Type> kieu, IReadOnlySet<string> tapModule)
    {
        var ma = new List<(string Ma, string ViTri)>();
        foreach (var k in kieu.Where(k => k.IsAbstract && k.IsSealed))
        {
            if (string.Equals(k.Name, "MaLoi", StringComparison.Ordinal))
            {
                ma.AddRange(k.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (Ma: (string)f.GetRawConstantValue()!, ViTri: $"{k.FullName}.{f.Name}")));
            }

            if (k.Name.EndsWith("Errors", StringComparison.Ordinal))
            {
                ma.AddRange(k.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.FieldType == typeof(LoiMien)).Select(f => (Ma: ((LoiMien)f.GetValue(null)!).MaLoi, ViTri: $"{k.FullName}.{f.Name}")));
            }
        }

        var viPham = new List<string>();
        foreach (var (maLoi, viTri) in ma)
        {
            if (!BaDoanPascal().IsMatch(maLoi))
            {
                viPham.Add($"DT-KHAC-01 [{viTri}]: ma loi '{maLoi}' khong khop <Module>.<KhaiNiem>.<MoTaLoi>");
            }
            else if (!tapModule.Contains(maLoi.Split('.')[0]) && !string.Equals(maLoi.Split('.')[0], "HeThong", StringComparison.Ordinal))
            {
                viPham.Add($"DT-KHAC-01 [{viTri}]: doan dau '{maLoi.Split('.')[0]}' phai thuoc module hoac HeThong");
            }
        }

        viPham.AddRange(ma.GroupBy(m => m.Ma, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => $"DT-KHAC-01 [{string.Join(", ", g.Select(x => x.ViTri))}]: ma loi '{g.Key}' bi trung"));
        return viPham;
    }

    /// <summary>
    /// DT-KHAC-02, 04, 07: hang trong lop <c>*ThamSoHeThong</c> (3 doan), <c>*MauThongBao</c>, <c>*FeatureFlag</c> (2 doan, doan dau thuoc module) va co tien to ten module cua lop.
    /// </summary>
    public static List<string> KiemTraHangMa(IEnumerable<Type> kieu, IReadOnlySet<string> tapModule)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => k.IsAbstract && k.IsSealed))
        {
            var (hauTo, soDoan) = k.Name switch
            {
                var t when t.EndsWith("ThamSoHeThong", StringComparison.Ordinal) => ("ThamSoHeThong", 3),
                var t when t.EndsWith("MauThongBao", StringComparison.Ordinal) => ("MauThongBao", 2),
                var t when t.EndsWith("FeatureFlag", StringComparison.Ordinal) => ("FeatureFlag", 2),
                _ => (string.Empty, 0),
            };
            if (soDoan == 0)
            {
                continue;
            }

            var module = k.Name[..^hauTo.Length];
            if (!tapModule.Contains(module))
            {
                viPham.Add($"DT-KHAC-02/04/07 [{k.FullName}]: tien to '{module}' khong phai module");
            }

            foreach (var f in k.GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string)))
            {
                var giaTri = (string)f.GetRawConstantValue()!;
                var doan = giaTri.Split('.');
                if (doan.Length != soDoan || doan.Any(d => !DoanPascal().IsMatch(d)) || !string.Equals(doan[0], module, StringComparison.Ordinal))
                {
                    viPham.Add($"DT-KHAC-02/04/07 [{k.FullName}.{f.Name}]: gia tri '{giaTri}' phai co {soDoan} doan Pascal bat dau '{module}.'");
                }
            }
        }

        return viPham;
    }

    /// <summary>DT-KHAC-09: hang <c>TenNguon</c> (Meter/ActivitySource) = namespace goc assembly; hang <c>TenInstrument*</c> khop <c>&lt;maduan&gt;.&lt;module&gt;.&lt;ten&gt;</c>.</summary>
    public static List<string> KiemTraTelemetry(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu)
        {
            var goc = k.Assembly.GetName().Name!;
            foreach (var f in k.GetFields(MoiThanhVien).Where(f => f.IsLiteral && f.FieldType == typeof(string)))
            {
                var giaTri = (string)f.GetRawConstantValue()!;
                if (string.Equals(f.Name, "TenNguon", StringComparison.Ordinal) && !string.Equals(giaTri, goc, StringComparison.Ordinal))
                {
                    viPham.Add($"DT-KHAC-09 [{k.FullName}.{f.Name}]: ten Meter/ActivitySource '{giaTri}' phai bang namespace goc assembly '{goc}'");
                }

                if (f.Name.StartsWith("TenInstrument", StringComparison.Ordinal) && !TenInstrument().IsMatch(giaTri))
                {
                    viPham.Add($"DT-KHAC-09 [{k.FullName}.{f.Name}]: instrument '{giaTri}' khong khop ^[a-z]+\\.[a-z]+(_[a-z]+)*\\.[a-z0-9]+(_[a-z0-9]+)*$");
                }
            }
        }

        return viPham;
    }

    /// <summary>DT-CHUYEN-07, 08: thoi luong/kich thuoc la so nguyen kem don vi, khong <c>TimeSpan</c> o Domain/Contracts/DTO; thoi diem la <c>DateTimeOffset</c> tien to <c>ThoiDiem</c>; ngay la <c>DateOnly</c> tien to <c>Ngay</c>.</summary>
    public static List<string> KiemTraThoiGian(IEnumerable<Type> kieu)
    {
        var viPham = new List<string>();
        foreach (var k in kieu.Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k) && k.IsPublic))
        {
            var laMienDto = DuongDanMienDto().IsMatch(k.Namespace ?? string.Empty) || DauKieuDto().IsMatch(k.Name);
            foreach (var p in k.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                var loai = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;
                var vt = $"{k.FullName}.{p.Name}";
                if (laMienDto && loai == typeof(TimeSpan))
                {
                    viPham.Add($"DT-CHUYEN-07 [{vt}]: cam TimeSpan o Domain/Contracts/DTO; dung so nguyen kem don vi (Giay, Phut, Gio, Ngay, Byte)");
                }

                if ((loai == typeof(int) || loai == typeof(long)) && (p.Name.StartsWith("ThoiGian", StringComparison.Ordinal) || p.Name.StartsWith("KichThuoc", StringComparison.Ordinal)) && !DonViThoiLuong.Any(d => p.Name.EndsWith(d, StringComparison.Ordinal)))
                {
                    viPham.Add($"DT-CHUYEN-07 [{vt}]: so nguyen ThoiGian*/KichThuoc* phai ket thuc bang mot trong {string.Join(", ", DonViThoiLuong)}");
                }

                if (loai == typeof(DateTime))
                {
                    viPham.Add($"DT-CHUYEN-08 [{vt}]: cam DateTime, dung DateTimeOffset UTC");
                }

                // DT-API-04 dat san ten tham so khoang tuNgay/denNgay, tuThoiDiem/denThoiDiem; kieu khoang (KhoangNgay, KhoangThoiDiem) mang dung ten do.
                if (TenKhoangTheoApi.Contains(p.Name, StringComparer.Ordinal))
                {
                    continue;
                }

                if (loai == typeof(DateTimeOffset) && !p.Name.StartsWith("ThoiDiem", StringComparison.Ordinal) && !p.Name.Equals("HieuLucTu", StringComparison.Ordinal) && !p.Name.Equals("HieuLucDen", StringComparison.Ordinal))
                {
                    viPham.Add($"DT-CHUYEN-08 [{vt}]: DateTimeOffset phai bat dau ThoiDiem hoac la HieuLucTu/HieuLucDen");
                }

                if (loai == typeof(DateOnly) && !p.Name.StartsWith("Ngay", StringComparison.Ordinal))
                {
                    viPham.Add($"DT-CHUYEN-08 [{vt}]: DateOnly phai bat dau Ngay");
                }

                if (p.Name.StartsWith("ThoiDiem", StringComparison.Ordinal) && loai != typeof(DateTimeOffset))
                {
                    viPham.Add($"DT-CHUYEN-08 [{vt}]: ThoiDiem* phai la DateTimeOffset");
                }
            }
        }

        return viPham;
    }

    /// <summary>DT-NEN-05: duong dan tep nguon (git) chi ky tu ASCII theo mau tung loai.</summary>
    public static List<string> KiemTraDuongDanTep(IEnumerable<string> duongDan)
    {
        var viPham = new List<string>();
        foreach (var d in duongDan)
        {
            var doan = d.Split('/');
            var ten = doan[^1];
            if (d.StartsWith("src/backend/", StringComparison.Ordinal) && ten.EndsWith(".cs", StringComparison.Ordinal))
            {
                // Tep migration do EF Core dat ten <yyyyMMddHHmmss>_<Ten>[.Designer].cs (ten cong cu, DT-NEN-05 chi cam ky tu ngoai ASCII o day).
                if (TenTepMigration().IsMatch(ten) && doan.Contains("Migrations", StringComparer.Ordinal) && doan.All(x => x.All(c => c < 128)))
                {
                    continue;
                }

                if (!TepBackend().IsMatch(ten) || doan.Any(x => !x.All(c => c < 128)))
                {
                    viPham.Add($"DT-NEN-05 [{d}]: tep backend khong khop ^[A-Za-z0-9]+(\\.[A-Za-z0-9]+)*$");
                }
            }
            else if (d.StartsWith("src/frontend/src/", StringComparison.Ordinal) || d.StartsWith("deploy/", StringComparison.Ordinal) || d.StartsWith(".github/workflows/", StringComparison.Ordinal))
            {
                if (!doan.Skip(1).All(x => x.All(c => c < 128)))
                {
                    viPham.Add($"DT-NEN-05 [{d}]: duong dan chua ky tu khong phai ASCII");
                }
            }
            else if (d.StartsWith("src/", StringComparison.Ordinal) && d.Any(c => c > 127))
            {
                viPham.Add($"DT-NEN-05 [{d}]: duong dan chua ky tu khong phai ASCII");
            }
        }

        return viPham;
    }

    /// <summary>DT-NET-07: lop chua <c>[Fact]</c>/<c>[Theory]</c> ket thuc <c>Tests</c>; phuong thuc khop <c>&lt;HanhVi&gt;_Khi&lt;DieuKien&gt;_&lt;KetQua&gt;</c>.</summary>
    public static List<string> KiemTraTenTest(string tenTep, string nguon)
    {
        var viPham = new List<string>();
        foreach (var kieu in CSharpSyntaxTree.ParseText(nguon).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>())
        {
            var phuongThucTest = kieu.Members.OfType<MethodDeclarationSyntax>()
                .Where(m => m.AttributeLists.SelectMany(a => a.Attributes).Any(a => a.Name.ToString() is "Fact" or "Theory" or "Xunit.Fact" or "Xunit.Theory"))
                .ToList();
            if (phuongThucTest.Count == 0)
            {
                continue;
            }

            if (!kieu.Identifier.ValueText.EndsWith("Tests", StringComparison.Ordinal))
            {
                viPham.Add($"DT-NET-07 [{tenTep}]: lop {kieu.Identifier.ValueText} chua test phai ket thuc Tests");
            }

            viPham.AddRange(phuongThucTest.Where(m => !TenTest().IsMatch(m.Identifier.ValueText)).Select(m => $"DT-NET-07 [{tenTep}]: phuong thuc {m.Identifier.ValueText} khong khop <HanhVi>_Khi<DieuKien>_<KetQua>"));
        }

        return viPham;
    }

    private static IEnumerable<MethodInfo> LayPhuongThucTaDat(IEnumerable<Type> kieu) =>
        kieu.Where(k => !TuDienThuatNguKiemTra.TenLaSinhTuDong(k))
            .SelectMany(k => k.GetMethods(MoiThanhVien).Where(m => !m.IsPrivate && TuDienThuatNguKiemTra.LaThanhVienDoTaDat(m)));

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex BaDoanPascal();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DoanPascal();

    [GeneratedRegex(@"^[a-z]+\.[a-z]+(_[a-z]+)*\.[a-z0-9]+(_[a-z0-9]+)*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TenInstrument();

    [GeneratedRegex(@"(^BaseAuth\.Foundation\.(Domain|Contracts|Application)(\.|$))|\.Modules\.[A-Za-z0-9]+\.(Domain|Contracts|Application)(\.|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DuongDanMienNghiepVu();

    [GeneratedRegex(@"(^BaseAuth\.Foundation\.(Domain|Contracts)(\.|$))|\.Modules\.[A-Za-z0-9]+\.(Domain|Contracts)(\.|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DuongDanMienDto();

    [GeneratedRegex(@"(Command|Query|Request|Response|Dto)$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex DauKieuDto();

    [GeneratedRegex(@"^\d{14}_[A-Za-z0-9]+(\.Designer)?\.cs$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TenTepMigration();

    [GeneratedRegex(@"^[A-Za-z0-9]+(\.[A-Za-z0-9]+)*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TepBackend();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*_Khi[A-Z][A-Za-z0-9]*_[A-Z][A-Za-z0-9]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TenTest();
}
