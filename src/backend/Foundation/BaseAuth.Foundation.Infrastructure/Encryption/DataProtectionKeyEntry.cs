namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Dong bang <c>data_protection_keys</c> cua ASP.NET Core Data Protection (ten thu vien, tu dien muc 7; ADR-0023 QD 2): mot phan tu XML cua key ring. Phan tu khoa
/// duoc ma hoa bang chung thu bao ve key ring truoc khi luu (ngoai Development), nen cot <see cref="Xml"/> khong chua khoa chu o dang ban ro.
/// </summary>
public sealed class DataProtectionKeyEntry
{
    public DataProtectionKeyEntry(Guid id, string? friendlyName, string xml)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(xml);
        Id = id;
        FriendlyName = friendlyName;
        Xml = xml;
    }

    public Guid Id { get; private set; }

    public string? FriendlyName { get; private set; }

    public string Xml { get; private set; }
}
