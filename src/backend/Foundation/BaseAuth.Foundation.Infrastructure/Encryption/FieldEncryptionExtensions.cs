using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Dang ky Data Protection cua host Api va <c>FieldEncryption</c> (ADR-0023 QD 2, 3, 4): ten ung dung co dinh, khoa 90 ngay, key ring luu <c>data_protection_keys</c> cua
/// <typeparamref name="TContext"/> qua <see cref="KeyRingXmlRepository{TContext}"/>, bao ve bang chung thu hien hanh va giai ma duoc bang moi chung thu cu
/// (<see cref="KeyRingOptions"/>); key ring <c>FieldEncryption</c> tren bang <c>field_encryption_key</c>. Module so huu (<c>AddDinhDanhModule</c>) goi mot lan; khong co
/// duong tat theo moi truong ngoai co <see cref="KeyRingOptions.ChoPhepKhongBaoVeKey"/> chi hop le o Development.
/// </summary>
public static class FieldEncryptionExtensions
{
    /// <summary>Ten ung dung Data Protection co dinh: moi ban sao Api dung chung key ring (ADR-0023 QD 2).</summary>
    public const string TenUngDungDataProtection = "BaseAuth.Api";

    /// <summary>Thoi han khoa Data Protection (ADR-0023 QD 1, 2).</summary>
    public static readonly TimeSpan ThoiHanKeyDataProtection = TimeSpan.FromDays(90);

    /// <summary>Dang ky Data Protection, key ring <c>FieldEncryption</c> va dich vu khoi tao khoa tren <typeparamref name="TContext"/>.</summary>
    /// <typeparam name="TContext"><c>DbContext</c> da goi <see cref="FieldEncryptionModelBuilderExtensions.UseFieldEncryptionKeyTables"/>.</typeparam>
    public static IServiceCollection AddFieldEncryption<TContext>(this IServiceCollection services, IConfiguration cauHinh)
        where TContext : ModuleDbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(cauHinh);

        var section = cauHinh.GetSection(KeyRingOptions.TenSection);
        _ = services.AddOptions<KeyRingOptions>().Bind(section).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<KeyRingOptions>, KeyRingOptionsValidator>());
        services.TryAddSingleton(TimeProvider.System);

        var builder = services.AddDataProtection()
            .SetApplicationName(TenUngDungDataProtection)
            .SetDefaultKeyLifetime(ThoiHanKeyDataProtection);
        DangKyChungThu(builder, section.Get<KeyRingOptions>());

        services.TryAddSingleton<KeyRingXmlRepository<TContext>>();
        _ = services.AddOptions<KeyManagementOptions>()
            .Configure<KeyRingXmlRepository<TContext>>((tuyChon, kho) => tuyChon.XmlRepository = kho);

        services.TryAddSingleton<IFieldEncryptionKeyStore, FieldEncryptionKeyStore<TContext>>();
        services.TryAddSingleton<FieldEncryptionKeyRing>();
        _ = services.AddHostedService<FieldEncryptionKhoiTaoHostedService>();
        return services;
    }

    /// <summary>
    /// Chung thu doc tu cau hinh ngay khi dang ky (API <c>ProtectKeysWithCertificate</c> nhan instance); nap loi thi nem ngay (host khong khoi dong). Thieu chung thu thi
    /// khong dang ky bo ma hoa: <see cref="KeyRingOptionsValidator"/> chan o moi moi truong tru Development co <see cref="KeyRingOptions.ChoPhepKhongBaoVeKey"/>.
    /// </summary>
    private static void DangKyChungThu(IDataProtectionBuilder builder, KeyRingOptions? tuyChon)
    {
        if (tuyChon?.CertificateHienHanh is not { TepCertificate: { Length: > 0 } } hienHanh)
        {
            return;
        }

        var chungThuHienHanh = hienHanh.Tai();
        var danhSachGiaiMa = new List<System.Security.Cryptography.X509Certificates.X509Certificate2> { chungThuHienHanh };
        danhSachGiaiMa.AddRange(tuyChon.DanhSachCertificateCu.Select(cu => cu.Tai()));

        _ = builder.ProtectKeysWithCertificate(chungThuHienHanh)
            .UnprotectKeysWithAnyCertificate([.. danhSachGiaiMa]);
    }
}
