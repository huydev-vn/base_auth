using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Khoa cache model EF Core gom ca instance <see cref="FieldEncryptionKeyRing"/> cua host: converter <c>FieldEncryption</c> giu tham chieu key ring, nen hai host trong cung tien trinh
/// (test, nhieu <c>WebApplication</c>) khong dung chung model (va key ring) cua nhau.
/// </summary>
public sealed class FieldEncryptionModelCacheKeyFactory : IModelCacheKeyFactory
{
    public object Create(DbContext context, bool designTime)
    {
        ArgumentNullException.ThrowIfNull(context);
        return (context.GetType(), designTime, LayKeyRing(context));
    }

    /// <summary>Key ring dang ky trong service provider ung dung cua <paramref name="context"/>; <see langword="null"/> khi host chua goi <c>AddFieldEncryption</c>.</summary>
    public static FieldEncryptionKeyRing? LayKeyRing(DbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var dichVuUngDung = context.GetService<IDbContextOptions>().FindExtension<CoreOptionsExtension>()?.ApplicationServiceProvider;
        return dichVuUngDung?.GetService<FieldEncryptionKeyRing>();
    }
}
