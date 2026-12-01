using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Kho key ring Data Protection cua Api tren bang <c>data_protection_keys</c> cua <typeparamref name="TContext"/> (ADR-0023 QD 2; thay goi
/// <c>Microsoft.AspNetCore.DataProtection.EntityFrameworkCore</c> ngoai danh sach duyet). Khong chua ma mat ma: phan tu den day da duoc <c>XmlEncryptor</c> (chung thu) ma hoa.
/// Giao dien thu vien la dong bo nen ghi bang cau lenh tham so hoa <c>ExecuteSql</c> (interceptor <c>SaveChanges</c> chi ho tro bat dong bo); ho tro xoa khoa (.NET 10,
/// <see cref="IDeletableXmlRepository"/>) de don khoa da ngung (QD 6). Moi thao tac mot scope DI rieng; cac ban sao Api dung chung key ring.
/// </summary>
/// <typeparam name="TContext"><c>DbContext</c> co bang <c>data_protection_keys</c>.</typeparam>
public sealed partial class KeyRingXmlRepository<TContext>(IServiceScopeFactory scopeFactory) : IDeletableXmlRepository
    where TContext : ModuleDbContext
{
    public IReadOnlyCollection<XElement> GetAllElements()
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        return db.Set<DataProtectionKeyEntry>().AsNoTracking().OrderBy(e => e.Id).Select(e => e.Xml).ToList()
            .Select(xml => XElement.Parse(xml))
            .ToList();
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        ArgumentNullException.ThrowIfNull(element);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        var thoiGian = scope.ServiceProvider.GetRequiredService<TimeProvider>();
        var bang = TenBangDayDu(db);
        var lenh = FormattableStringFactory.Create(
            "INSERT INTO " + bang + " (id, friendly_name, xml) VALUES ({0}, {1}, {2})",
            Guid.CreateVersion7(thoiGian.GetUtcNow()),
            friendlyName,
            element.ToString(SaveOptions.DisableFormatting));
        _ = db.Database.ExecuteSql(lenh);
    }

    public bool DeleteElements(Action<IReadOnlyCollection<IDeletableElement>> chooseElements)
    {
        ArgumentNullException.ThrowIfNull(chooseElements);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TContext>();
        var danhSach = db.Set<DataProtectionKeyEntry>().AsNoTracking().OrderBy(e => e.Id).ToList()
            .Select(e => new PhanTuCoTheXoa(e.Id, XElement.Parse(e.Xml)))
            .ToList();
        chooseElements(danhSach);

        var canXoa = danhSach.Where(p => p.DeletionOrder is not null).OrderBy(p => p.DeletionOrder).ToList();
        if (canXoa.Count == 0)
        {
            return true;
        }

        using var giaoDich = db.Database.BeginTransaction();
        foreach (var phanTu in canXoa)
        {
            _ = db.Set<DataProtectionKeyEntry>().Where(e => e.Id == phanTu.Id).ExecuteDelete();
        }

        giaoDich.Commit();
        return true;
    }

    private static string TenBangDayDu(DbContext db)
    {
        var loai = db.Model.FindEntityType(typeof(DataProtectionKeyEntry))
            ?? throw new InvalidOperationException($"{typeof(TContext).Name} chua co bang data_protection_keys (goi UseFieldEncryptionKeyTables trong TaoMoHinh).");
        var schema = loai.GetSchema() ?? throw new InvalidOperationException("Bang data_protection_keys phai co schema module.");
        var bang = loai.GetTableName() ?? FieldEncryptionModelBuilderExtensions.TenBangDataProtectionKeys;

        // Ten doi tuong DB lay tu model (khong tu dau vao); van kiem mau DT-DB truoc khi ghep vao cau lenh.
        if (!TenDoiTuongDb().IsMatch(schema) || !TenDoiTuongDb().IsMatch(bang))
        {
            throw new InvalidOperationException("Ten schema/bang key ring khong hop le.");
        }

        return "\"" + schema + "\".\"" + bang + "\"";
    }

    [GeneratedRegex("^[a-z][a-z0-9_]*$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TenDoiTuongDb();

    private sealed class PhanTuCoTheXoa(Guid id, XElement element) : IDeletableElement
    {
        public Guid Id { get; } = id;

        public XElement Element { get; } = element;

        public int? DeletionOrder { get; set; }
    }
}
