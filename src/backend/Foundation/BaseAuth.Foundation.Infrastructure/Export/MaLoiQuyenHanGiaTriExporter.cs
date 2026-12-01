using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;

namespace BaseAuth.Foundation.Infrastructure.Export;

/// <summary>
/// Xuat ma loi, permission code va gia tri enum cho frontend (DT-I18N-03, KTF-HTTP-03): tep <c>ma-loi-quyen-han-gia-tri.generated.json</c> sinh o buoc build backend
/// (host Api chay voi <see cref="LenhXuat"/> sau khi build), khong dat tay. Nguon: (1) ma loi — hang <c>const string</c> dang <c>Module.KhaiNiem.MoTa</c> va truong/thuoc tinh
/// tinh kieu <c>LoiMien</c> cua lop tinh cong khai co ten <c>MaLoiTruong</c>, <c>MaLoi</c> hoac ket thuc <c>LoiMiens</c>; (2) permission code — hang <c>const string</c> cua lop tinh
/// cong khai ten ket thuc <c>QuyenHan</c> trong assembly <c>*.Contracts</c> (<c>&lt;TenModule&gt;QuyenHan</c>, DT-QH-02); (3) gia tri — enum cong khai trong assembly <c>*.Contracts</c>.
/// Dau ra on dinh (sap xep ordinal, LF) de khong sinh khac biet vo nghia.
/// </summary>
public static partial class MaLoiQuyenHanGiaTriExporter
{
    /// <summary>Doi so dong lenh host Api: <c>--xuat-ma-loi-quyen-han-gia-tri &lt;duong-dan-tep&gt;</c>.</summary>
    public const string LenhXuat = "--xuat-ma-loi-quyen-han-gia-tri";

    private const string TienToAssembly = "BaseAuth.";

    private const string HauToContracts = ".Contracts";

    /// <summary>Tao noi dung JSON tu cac assembly (chi xet assembly cua <c>BaseAuth.</c>).</summary>
    public static string Tao(IEnumerable<Assembly> danhSachAssembly)
    {
        ArgumentNullException.ThrowIfNull(danhSachAssembly);

        var assemblyCuaDuAn = danhSachAssembly
            .Where(a => a.GetName().Name?.StartsWith(TienToAssembly, StringComparison.Ordinal) == true)
            .DistinctBy(a => a.GetName().Name, StringComparer.Ordinal)
            .ToList();
        var kieuCongKhai = assemblyCuaDuAn.SelectMany(a => a.GetExportedTypes()).ToList();

        var maLoi = LayMaLoi(kieuCongKhai);
        var quyenHan = LayQuyenHan(kieuCongKhai);
        var giaTri = LayGiaTri(kieuCongKhai);

        using var luong = new MemoryStream();
        var tuyChon = new JsonWriterOptions { Indented = true, NewLine = "\n", IndentSize = 2, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        using (var viet = new Utf8JsonWriter(luong, tuyChon))
        {
            viet.WriteStartObject();
            VietMang(viet, "maLoi", maLoi);
            VietMang(viet, "quyenHan", quyenHan);
            viet.WriteStartObject("giaTri");
            foreach (var (tenEnum, danhSachThanhVien) in giaTri)
            {
                VietMang(viet, tenEnum, danhSachThanhVien);
            }

            viet.WriteEndObject();
            viet.WriteEndObject();
        }

        return Encoding.UTF8.GetString(luong.GetBuffer(), 0, (int)luong.Length) + "\n";
    }

    /// <summary>Lay assembly cua <c>BaseAuth.</c> ma <paramref name="diemVao"/> tham chieu truc tiep va gian tiep (host Api gom module qua tham chieu tuong minh).</summary>
    public static IReadOnlyList<Assembly> LayAssemblyDuAn(Assembly diemVao)
    {
        ArgumentNullException.ThrowIfNull(diemVao);

        var daThay = new Dictionary<string, Assembly>(StringComparer.Ordinal);
        var hangDoi = new Queue<Assembly>();
        hangDoi.Enqueue(diemVao);
        while (hangDoi.Count > 0)
        {
            var hienTai = hangDoi.Dequeue();
            var ten = hienTai.GetName().Name!;
            if (!ten.StartsWith(TienToAssembly, StringComparison.Ordinal) || !daThay.TryAdd(ten, hienTai))
            {
                continue;
            }

            foreach (var thamChieu in hienTai.GetReferencedAssemblies().Where(t => t.Name!.StartsWith(TienToAssembly, StringComparison.Ordinal)))
            {
                hangDoi.Enqueue(Assembly.Load(thamChieu));
            }
        }

        return [.. daThay.Values];
    }

    /// <summary>Xuat tu <paramref name="diemVao"/> ra <paramref name="duongDan"/>; chi ghi khi noi dung doi. Tra <see langword="true"/> neu da ghi.</summary>
    public static bool XuatRaTep(Assembly diemVao, string duongDan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(duongDan);

        var noiDung = Tao(LayAssemblyDuAn(diemVao));
        var duongDanDayDu = Path.GetFullPath(duongDan);
        if (File.Exists(duongDanDayDu) && string.Equals(File.ReadAllText(duongDanDayDu, Encoding.UTF8), noiDung, StringComparison.Ordinal))
        {
            return false;
        }

        _ = Directory.CreateDirectory(Path.GetDirectoryName(duongDanDayDu)!);
        File.WriteAllText(duongDanDayDu, noiDung, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        return true;
    }

    private static List<string> LayMaLoi(List<Type> kieuCongKhai)
    {
        var maLoi = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var kieu in kieuCongKhai.Where(k => LaLopTinh(k) && LaLopMaLoi(k.Name)))
        {
            foreach (var truong in kieu.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (truong.IsLiteral && truong.FieldType == typeof(string) && truong.GetRawConstantValue() is string chuoi && MauMa().IsMatch(chuoi))
                {
                    _ = maLoi.Add(chuoi);
                }
                else if (truong.FieldType == typeof(LoiMien) && truong.GetValue(null) is LoiMien loiMien)
                {
                    _ = maLoi.Add(loiMien.MaLoi);
                }
            }

            foreach (var thuocTinh in kieu.GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (thuocTinh.PropertyType == typeof(LoiMien) && thuocTinh.GetIndexParameters().Length == 0 && thuocTinh.GetValue(null) is LoiMien loiMien)
                {
                    _ = maLoi.Add(loiMien.MaLoi);
                }
            }
        }

        return [.. maLoi];
    }

    private static List<string> LayQuyenHan(List<Type> kieuCongKhai)
    {
        var quyenHan = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var kieu in kieuCongKhai.Where(k => LaLopTinh(k) && k.Name.EndsWith("QuyenHan", StringComparison.Ordinal) && k.Assembly.GetName().Name!.EndsWith(HauToContracts, StringComparison.Ordinal)))
        {
            foreach (var truong in kieu.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (truong.IsLiteral && truong.FieldType == typeof(string) && truong.GetRawConstantValue() is string chuoi && MauMa().IsMatch(chuoi))
                {
                    _ = quyenHan.Add(chuoi);
                }
            }
        }

        return [.. quyenHan];
    }

    private static SortedDictionary<string, List<string>> LayGiaTri(List<Type> kieuCongKhai)
    {
        var giaTri = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var kieu in kieuCongKhai.Where(k => k.IsEnum && k.Assembly.GetName().Name!.EndsWith(HauToContracts, StringComparison.Ordinal)))
        {
            giaTri[kieu.Name] = [.. Enum.GetNames(kieu)];
        }

        return giaTri;
    }

    private static bool LaLopTinh(Type kieu) => kieu is { IsClass: true, IsAbstract: true, IsSealed: true };

    private static bool LaLopMaLoi(string ten) =>
        string.Equals(ten, "MaLoiTruong", StringComparison.Ordinal)
        || string.Equals(ten, "MaLoi", StringComparison.Ordinal)
        || ten.EndsWith("LoiMiens", StringComparison.Ordinal);

    private static void VietMang(Utf8JsonWriter viet, string ten, IEnumerable<string> phanTu)
    {
        viet.WriteStartArray(ten);
        foreach (var gia in phanTu)
        {
            viet.WriteStringValue(gia);
        }

        viet.WriteEndArray();
    }

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*){2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MauMa();
}
