using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Value converter EF Core cua <c>FieldEncryption</c> (CSDL-17, ADR-0023 QD 4): <see cref="string"/> sang ban ma <c>bytea</c> qua <see cref="FieldEncryptionKeyRing"/>, ngu canh
/// <c>schema.bang.cot</c> gan vao AAD nen ban ma chuyen sang cot khac khong giai ma duoc. <see langword="null"/> giu <see langword="null"/> (EF khong goi converter).
/// </summary>
public sealed class FieldEncryptionConverter : ValueConverter<string, byte[]>
{
    public FieldEncryptionConverter(FieldEncryptionKeyRing? keyRing, string nguCanh)
        : base(banRo => Encrypt(keyRing, banRo, nguCanh), banMa => Decrypt(keyRing, banMa, nguCanh))
    {
        NguCanh = nguCanh;
    }

    /// <summary>Ngu canh AAD <c>schema.bang.cot</c>.</summary>
    public string NguCanh { get; }

    private static byte[] Encrypt(FieldEncryptionKeyRing? keyRing, string banRo, string nguCanh) =>
        (keyRing ?? throw KhongCoKeyRing()).Encrypt(banRo, nguCanh);

    private static string Decrypt(FieldEncryptionKeyRing? keyRing, byte[] banMa, string nguCanh) =>
        (keyRing ?? throw KhongCoKeyRing()).Decrypt(banMa, nguCanh);

    private static InvalidOperationException KhongCoKeyRing() =>
        new("Host chua dang ky AddFieldEncryption nen cot FieldEncryption khong doc/ghi duoc (dong khi loi, ADR-0023).");
}
