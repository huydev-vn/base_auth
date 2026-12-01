using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Encryption;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests.Encryption;

/// <summary>
/// Quy uoc model cho <c>DuLieuCaNhanAttribute</c>, <c>BiMatAttribute</c> (CSDL-16, NK-08) va converter <c>FieldEncryption</c> (CSDL-17): ghep converter co san (value object sang chuoi),
/// <see cref="DateOnly"/>, tu choi kieu khong ho tro va cot ma hoa khong co quy tac che/bi mat.
/// </summary>
public sealed class FieldEncryptionModelBuilderExtensionsTests
{
    private const string Schema = "to_chuc";

    public readonly record struct EmailThu(string GiaTri);

    private sealed class HoSoThu
    {
        public Guid Id { get; set; }

        [DuLieuCaNhan(QuyTacChe.Email, nhayCam: true)]
        public EmailThu Email { get; set; }

        [DuLieuCaNhan(QuyTacChe.NgaySinh, nhayCam: true)]
        public DateOnly? NgaySinh { get; set; }

        [BiMat]
        public string KeyDaBaoVe { get; set; } = string.Empty;

        public int SoLan { get; set; }

        public string GhiChu { get; set; } = string.Empty;
    }

    private static async Task<FieldEncryptionKeyRing> TaoKeyRingAsync()
    {
        var keyRing = new FieldEncryptionKeyRing(new KhoTrongBoNho(), new EphemeralDataProtectionProvider(), TimeProvider.System, NullLogger<FieldEncryptionKeyRing>.Instance);
        _ = await keyRing.KhoiTaoAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        return keyRing;
    }

    private static ModelBuilder TaoModel(Action<Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<HoSoThu>> cauHinhThem)
    {
        var modelBuilder = new ModelBuilder();
        modelBuilder.Entity<HoSoThu>(builder =>
        {
            builder.ToTable("ho_so_thu");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Email).HasConversion(email => email.GiaTri, chuoi => new EmailThu(chuoi));
            builder.Property(e => e.NgaySinh);
            builder.Property(e => e.KeyDaBaoVe);
            builder.Property(e => e.GhiChu);
            cauHinhThem(builder);
        });
        return modelBuilder;
    }

    private static IMutableProperty ThuocTinh(ModelBuilder modelBuilder, string ten) => modelBuilder.Model.FindEntityType(typeof(HoSoThu))!.FindProperty(ten)!;

    [Fact]
    public void UseModuleConventions_KhiThuocTinhMangAttribute_DatAnnotationCheMaHoaVaBiMat()
    {
        var modelBuilder = TaoModel(_ => { }).UseModuleConventions(Schema);

        ThuocTinh(modelBuilder, nameof(HoSoThu.Email)).FindAnnotation(FieldEncryptionModelBuilderExtensions.AnnotationFieldEncryption)!.Value.ShouldBe(true);
        ThuocTinh(modelBuilder, nameof(HoSoThu.Email)).FindAnnotation("BaseAuth:KiemToan:Masking")!.Value.ShouldBe(QuyTacChe.Email);
        ThuocTinh(modelBuilder, nameof(HoSoThu.KeyDaBaoVe)).FindAnnotation("BaseAuth:KiemToan:BiMat")!.Value.ShouldBe(true);
        ThuocTinh(modelBuilder, nameof(HoSoThu.GhiChu)).FindAnnotation("BaseAuth:KiemToan:BiMat").ShouldBeNull();
    }

    [Fact]
    public async Task UseFieldEncryptionConverters_KhiValueObjectCoConverterVaDateOnly_GhepConverterVaKhuHoiDung()
    {
        var keyRing = await TaoKeyRingAsync().ConfigureAwait(true);
        var modelBuilder = TaoModel(_ => { }).UseModuleConventions(Schema).UseFieldEncryptionConverters(Schema, keyRing);

        var email = ThuocTinh(modelBuilder, nameof(HoSoThu.Email));
        var ngaySinh = ThuocTinh(modelBuilder, nameof(HoSoThu.NgaySinh));
        email.GetColumnType().ShouldBe("bytea");
        ngaySinh.GetColumnType().ShouldBe("bytea");
        email.GetValueConverter()!.ProviderClrType.ShouldBe(typeof(byte[]));

        var banMaEmail = (byte[])email.GetValueConverter()!.ConvertToProvider(new EmailThu("a.b@example.com"))!;
        banMaEmail[0].ShouldBe(FieldEncryptionKeyRing.PhienBanDinhDang);
        email.GetValueConverter()!.ConvertFromProvider(banMaEmail).ShouldBe(new EmailThu("a.b@example.com"));
        keyRing.Decrypt(banMaEmail, "to_chuc.ho_so_thu.email").ShouldBe("a.b@example.com");

        var banMaNgay = (byte[])ngaySinh.GetValueConverter()!.ConvertToProvider(new DateOnly(1990, 5, 17))!;
        keyRing.Decrypt(banMaNgay, "to_chuc.ho_so_thu.ngay_sinh").ShouldBe("1990-05-17");
        ngaySinh.GetValueConverter()!.ConvertFromProvider(banMaNgay).ShouldBe(new DateOnly(1990, 5, 17));
    }

    [Fact]
    public async Task UseFieldEncryptionConverters_KhiKieuKhongHoTro_NemLoiKhiDungModel()
    {
        var keyRing = await TaoKeyRingAsync().ConfigureAwait(true);
        var modelBuilder = TaoModel(builder => builder.Property(e => e.SoLan).UseFieldEncryption().UseMasking(QuyTacChe.HoTen)).UseModuleConventions(Schema);

        Should.Throw<InvalidOperationException>(() => modelBuilder.UseFieldEncryptionConverters(Schema, keyRing)).Message.ShouldContain("SoLan");
    }

    [Fact]
    public async Task UseFieldEncryptionConverters_KhiCotMaHoaKhongCoQuyTacCheHoacBiMat_NemLoiKhiDungModel()
    {
        var keyRing = await TaoKeyRingAsync().ConfigureAwait(true);
        var khongChe = TaoModel(builder => builder.Property(e => e.GhiChu).UseFieldEncryption()).UseModuleConventions(Schema);
        var cheKhongChe = TaoModel(builder => builder.Property(e => e.GhiChu).UseFieldEncryption().UseMasking(QuyTacChe.KhongChe)).UseModuleConventions(Schema);
        var biMat = TaoModel(builder => builder.Property(e => e.GhiChu).UseFieldEncryption().UseBiMat()).UseModuleConventions(Schema);

        Should.Throw<InvalidOperationException>(() => khongChe.UseFieldEncryptionConverters(Schema, keyRing)).Message.ShouldContain("GhiChu");
        Should.Throw<InvalidOperationException>(() => cheKhongChe.UseFieldEncryptionConverters(Schema, keyRing)).Message.ShouldContain("GhiChu");
        _ = biMat.UseFieldEncryptionConverters(Schema, keyRing);
        ThuocTinh(biMat, nameof(HoSoThu.GhiChu)).GetColumnType().ShouldBe("bytea");
    }
}
