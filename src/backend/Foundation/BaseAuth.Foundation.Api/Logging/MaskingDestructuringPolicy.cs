using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using BaseAuth.Foundation.Application.Security;
using BaseAuth.Foundation.Domain.Security;
using Serilog.Core;
using Serilog.Events;

namespace BaseAuth.Foundation.Api.Logging;

/// <summary>
/// Destructuring Serilog dung chung cho Api va Bff (NK-13 co che 2, BM-LOG-01): doi tuong ghi bang <c>{@...}</c> co thuoc tinh mang <see cref="BiMatAttribute"/>, thuoc tinh
/// <c>DuLieuCaNhanNhayCam</c> (<see cref="DuLieuCaNhanAttribute.NhayCam"/>) hoac thuoc tinh co ten (khong phan biet hoa thuong) chua mot trong <see cref="TuKhoaDanhDauBiMat"/> thi ghi
/// <see cref="GiaTriBiMat"/> (khong phu thuoc quy tac che); thuoc tinh mang <see cref="DuLieuCaNhanAttribute"/> khac thi ghi gia tri da che (<see cref="Masking"/>); thuoc tinh
/// khac destructure binh thuong (de quy qua chinh sach nay). Kieu khong co thuoc tinh nao nhu vay thi de Serilog xu ly mac dinh. Chi la luoi an toan: quy tac van la chi ghi Id.
/// Dang ky: <c>LoggerConfiguration.Destructure.With&lt;MaskingDestructuringPolicy&gt;()</c> khi host cau hinh Serilog.
/// </summary>
public sealed class MaskingDestructuringPolicy : IDestructuringPolicy
{
    /// <summary>Gia tri thay cho bi mat (NK-13 co che 2).</summary>
    public const string GiaTriBiMat = "***";

    /// <summary>
    /// Tu khoa ten thuoc tinh bi mat, so khong phan biet hoa thuong: danh sach NK-13 co che 2 cong cac ten bi mat CSDL-18/NK-13 hay gap (<c>hash</c>, <c>privatekey</c>,
    /// <c>securitystamp</c>, <c>chuoiketnoi</c>, <c>connectionstring</c>). Ten khong chua tu khoa nao thi thuoc tinh bi mat phai mang <see cref="BiMatAttribute"/>.
    /// </summary>
    public static readonly IReadOnlyList<string> TuKhoaDanhDauBiMat =
    [
        "password", "matkhau", "secret", "token", "apikey", "authorization", "cookie", "recoverycode", "otp", "totp", "csrf",
        "hash", "privatekey", "securitystamp", "chuoiketnoi", "connectionstring",
    ];

    private static readonly ConcurrentDictionary<Type, ThuocTinhCanXuLy[]?> KeHoachTheoKieu = new();

    public bool TryDestructure(object value, ILogEventPropertyValueFactory propertyValueFactory, [NotNullWhen(true)] out LogEventPropertyValue? result)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(propertyValueFactory);

        var keHoach = KeHoachTheoKieu.GetOrAdd(value.GetType(), LapKeHoach);
        if (keHoach is null)
        {
            result = null;
            return false;
        }

        var danhSach = new List<LogEventProperty>(keHoach.Length);
        foreach (var thuocTinh in keHoach)
        {
            var giaTri = thuocTinh.Doc.GetValue(value);
            danhSach.Add(new LogEventProperty(thuocTinh.Doc.Name, TaoGiaTri(thuocTinh, giaTri, propertyValueFactory)));
        }

        result = new StructureValue(danhSach, value.GetType().Name);
        return true;
    }

    /// <summary>Ten thuoc tinh la bi mat theo NK-13 co che 2.</summary>
    public static bool LaTenBiMat(string tenThuocTinh)
    {
        ArgumentNullException.ThrowIfNull(tenThuocTinh);
        return TuKhoaDanhDauBiMat.Any(tuKhoa => tenThuocTinh.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
    }

    private static LogEventPropertyValue TaoGiaTri(ThuocTinhCanXuLy thuocTinh, object? giaTri, ILogEventPropertyValueFactory propertyValueFactory)
    {
        if (thuocTinh.BiMat)
        {
            return new ScalarValue(giaTri is null ? null : GiaTriBiMat);
        }

        if (thuocTinh.QuyTacChe.HasValue)
        {
            return new ScalarValue(Masking.Che(SangChuoi(giaTri), thuocTinh.QuyTacChe.Value));
        }

        return propertyValueFactory.CreatePropertyValue(giaTri, destructureObjects: true);
    }

    private static string? SangChuoi(object? giaTri) => giaTri switch
    {
        null => null,
        string chuoi => chuoi,
        DateOnly ngay => ngay.ToString("O", CultureInfo.InvariantCulture),
        DateTime thoiGian => thoiGian.ToString("O", CultureInfo.InvariantCulture),
        DateTimeOffset thoiDiem => thoiDiem.ToString("O", CultureInfo.InvariantCulture),
        IFormattable dinhDang => dinhDang.ToString(null, CultureInfo.InvariantCulture),
        _ => giaTri.ToString(),
    };

    private static ThuocTinhCanXuLy[]? LapKeHoach(Type kieu)
    {
        if (kieu.IsPrimitive || kieu.IsEnum || kieu == typeof(string) || typeof(IEnumerable).IsAssignableFrom(kieu)
            || string.Equals(kieu.Namespace, "System", StringComparison.Ordinal))
        {
            return null;
        }

        var danhSach = kieu.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .Select(p => TaoThuocTinh(p))
            .ToArray();
        return danhSach.Any(p => p.BiMat || p.QuyTacChe is not null) ? danhSach : null;
    }

    private static ThuocTinhCanXuLy TaoThuocTinh(PropertyInfo thuocTinh)
    {
        var duLieuCaNhan = thuocTinh.GetCustomAttribute<DuLieuCaNhanAttribute>(inherit: true);
        var biMat = thuocTinh.GetCustomAttribute<BiMatAttribute>(inherit: true) is not null || duLieuCaNhan?.NhayCam == true || LaTenBiMat(thuocTinh.Name);
        return new ThuocTinhCanXuLy(thuocTinh, biMat, duLieuCaNhan?.QuyTacChe);
    }

    private sealed record ThuocTinhCanXuLy(PropertyInfo Doc, bool BiMat, QuyTacChe? QuyTacChe);
}
