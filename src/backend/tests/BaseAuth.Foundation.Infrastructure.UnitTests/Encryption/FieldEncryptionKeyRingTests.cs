using System.Security.Cryptography;
using System.Text;
using BaseAuth.Foundation.Infrastructure.Encryption;
using Microsoft.AspNetCore.DataProtection;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests.Encryption;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-05</c> va kiem chung ADR-0023 (unit): ma hoa, xoay khoa, giai ma; test vector AES-256-GCM; sua ban ma/tag/kid/AAD thi that bai; kid thu hoi thi loi.
/// Kho khoa trong bo nho va Data Protection tam chi trong test (ban that tren PostgreSQL o <c>BaseAuth.Api.IntegrationTests</c>).
/// </summary>
public sealed class FieldEncryptionKeyRingTests
{
    private const string NguCanh = "to_chuc.ho_so_nguoi_dung.email";

    private sealed class KhoTrongBoNho : IFieldEncryptionKeyStore
    {
        public List<FieldEncryptionKey> DanhSach { get; } = [];

        public IReadOnlyList<FieldEncryptionKey> LayDanhSach() => [.. DanhSach];

        public Task<int> TaoAsync(byte[] keyDaBaoVe, DateTimeOffset thoiDiemTao, CancellationToken cancellationToken)
        {
            var phienBan = DanhSach.Count == 0 ? 1 : DanhSach.Max(k => k.PhienBan) + 1;
            for (var i = 0; i < DanhSach.Count; i++)
            {
                if (DanhSach[i].TrangThai == TrangThaiFieldEncryptionKey.DangDung)
                {
                    DanhSach[i] = Doi(DanhSach[i], TrangThaiFieldEncryptionKey.NgungDung, DanhSach[i].KeyDaBaoVe, null);
                }
            }

            DanhSach.Add(new FieldEncryptionKey(Guid.CreateVersion7(thoiDiemTao), phienBan, TrangThaiFieldEncryptionKey.DangDung, keyDaBaoVe, thoiDiemTao, null));
            return Task.FromResult(phienBan);
        }

        public Task CapNhatKeyDaBaoVeAsync(int phienBan, byte[] keyDaBaoVe, CancellationToken cancellationToken)
        {
            var i = DanhSach.FindIndex(k => k.PhienBan == phienBan);
            DanhSach[i] = Doi(DanhSach[i], DanhSach[i].TrangThai, keyDaBaoVe, null);
            return Task.CompletedTask;
        }

        public Task<bool> ThuHoiAsync(int phienBan, DateTimeOffset thoiDiemThuHoi, CancellationToken cancellationToken)
        {
            var i = DanhSach.FindIndex(k => k.PhienBan == phienBan && k.TrangThai == TrangThaiFieldEncryptionKey.NgungDung);
            if (i < 0)
            {
                return Task.FromResult(false);
            }

            DanhSach[i] = Doi(DanhSach[i], TrangThaiFieldEncryptionKey.DaThuHoi, [], thoiDiemThuHoi);
            return Task.FromResult(true);
        }

        private static FieldEncryptionKey Doi(FieldEncryptionKey cu, TrangThaiFieldEncryptionKey trangThai, byte[] key, DateTimeOffset? thuHoi) =>
            new(cu.Id, cu.PhienBan, trangThai, key, cu.ThoiDiemTao, thuHoi);
    }

    private static (FieldEncryptionKeyRing KeyRing, KhoTrongBoNho Kho, IDataProtectionProvider DataProtection) Tao()
    {
        var kho = new KhoTrongBoNho();
        var dataProtection = new EphemeralDataProtectionProvider();
        return (new FieldEncryptionKeyRing(kho, dataProtection, TimeProvider.System), kho, dataProtection);
    }

    private static CancellationToken Huy => TestContext.Current.CancellationToken;

    [Fact]
    public void AesGcm_KhiChayTestVectorGcm256_KhopBanMaVaTagChuan()
    {
        // McGrew-Viega, "The Galois/Counter Mode of Operation (GCM)", Test Case 16 (khoa 256 bit, IV 96 bit, co AAD) — cung tap vector NIST CAVP.
        var key = Convert.FromHexString("feffe9928665731c6d6a8f9467308308feffe9928665731c6d6a8f9467308308");
        var iv = Convert.FromHexString("cafebabefacedbaddecaf888");
        var banRo = Convert.FromHexString("d9313225f88406e5a55909c5aff5269a86a7a9531534f7da2e4c303d8a318a721c3c0c95956809532fcf0e2449a6b525b16aedf5aa0de657ba637b39");
        var aad = Convert.FromHexString("feedfacedeadbeeffeedfacedeadbeefabaddad2");
        var banMaChuan = Convert.FromHexString("522dc1f099567d07f47f37a32a84427d643a8cdcbfe5c0c97598a2bd2555d1aa8cb08e48590dbb3da7b08b1056828838c5f61e6393ba7a0abcc9f662");
        var tagChuan = Convert.FromHexString("76fc6ece0f4e1768cddf8853bb2d551b");

        var banMa = new byte[banRo.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(key, 16);
        aes.Encrypt(iv, banRo, banMa, tag, aad);

        banMa.ShouldBe(banMaChuan);
        tag.ShouldBe(tagChuan);
    }

    [Fact]
    public async Task Decrypt_KhiBanMaDungDinhDangAdrTaoDocLap_GiaiMaDung()
    {
        var (keyRing, kho, dataProtection) = Tao();
        var key = Convert.FromHexString("000102030405060708090a0b0c0d0e0f101112131415161718191a1b1c1d1e1f");
        var protector = dataProtection.CreateProtector(FieldEncryptionKeyRing.MucDichDataProtection);
        _ = await kho.TaoAsync(protector.Protect(key), TimeProvider.System.GetUtcNow(), Huy).ConfigureAwait(true);
        keyRing.TaiLai();

        // Dung ban ma theo dac ta ADR-0023 QD 4 (khong qua Encrypt cua key ring): 0x01 | kid BE | nonce | ban ma | tag; AAD = 0x01 | kid BE | ngu canh UTF-8.
        var nonce = Convert.FromHexString("cafebabefacedbaddecaf888");
        var dau = new byte[] { 0x01, 0x00, 0x00, 0x00, 0x01 };
        var banRo = Encoding.UTF8.GetBytes("a@example.com");
        var banMa = new byte[banRo.Length];
        var tag = new byte[16];
        using (var aes = new AesGcm(key, 16))
        {
            byte[] aad = [.. dau, .. Encoding.UTF8.GetBytes(NguCanh)];
            aes.Encrypt(nonce, banRo, banMa, tag, aad);
        }

        keyRing.Decrypt([.. dau, .. nonce, .. banMa, .. tag], NguCanh).ShouldBe("a@example.com");
    }

    [Fact]
    public async Task XoayKhoa_KhiMaHoaBangKid1RoiKid2_GiaiMaDuocCaHai()
    {
        var (keyRing, _, _) = Tao();
        (await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true)).ShouldBeTrue();
        (await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true)).ShouldBeFalse();

        var banMa1 = keyRing.Encrypt("du-lieu-1", NguCanh);
        (await keyRing.TaoKeyAsync(Huy).ConfigureAwait(true)).ShouldBe(2);
        var banMa2 = keyRing.Encrypt("du-lieu-2", NguCanh);

        banMa1[1..5].ShouldBe(new byte[] { 0, 0, 0, 1 });
        banMa2[1..5].ShouldBe(new byte[] { 0, 0, 0, 2 });
        keyRing.Decrypt(banMa1, NguCanh).ShouldBe("du-lieu-1");
        keyRing.Decrypt(banMa2, NguCanh).ShouldBe("du-lieu-2");
    }

    [Fact]
    public async Task Encrypt_KhiHaiLanCungBanRo_BanMaKhacNhau()
    {
        var (keyRing, _, _) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);

        keyRing.Encrypt("giong-nhau", NguCanh).ShouldNotBe(keyRing.Encrypt("giong-nhau", NguCanh));
    }

    [Theory]
    [InlineData("ban-ma")]
    [InlineData("tag")]
    [InlineData("nonce")]
    [InlineData("kid")]
    [InlineData("phien-ban-dinh-dang")]
    public async Task Decrypt_KhiSuaMotByte_ThatBai(string viTri)
    {
        var (keyRing, _, _) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);
        _ = await keyRing.TaoKeyAsync(Huy).ConfigureAwait(true);
        var banMa = keyRing.Encrypt("du-lieu-ca-nhan", NguCanh);

        var chiSo = viTri switch
        {
            "phien-ban-dinh-dang" => 0,
            "kid" => 4,
            "nonce" => 6,
            "ban-ma" => 1 + 4 + 12,
            _ => banMa.Length - 1,
        };
        banMa[chiSo] ^= 0x01;

        Should.Throw<CryptographicException>(() => keyRing.Decrypt(banMa, NguCanh));
    }

    [Fact]
    public async Task Decrypt_KhiNguCanhCotKhac_ThatBai()
    {
        var (keyRing, _, _) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);
        var banMa = keyRing.Encrypt("du-lieu", NguCanh);

        Should.Throw<CryptographicException>(() => keyRing.Decrypt(banMa, "to_chuc.ho_so_nguoi_dung.so_dien_thoai"));
    }

    [Fact]
    public async Task Decrypt_KhiKidDaThuHoi_BaoLoiVaKhongTraRong()
    {
        var (keyRing, _, _) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);
        var banMaCu = keyRing.Encrypt("du-lieu-cu", NguCanh);
        _ = await keyRing.TaoKeyAsync(Huy).ConfigureAwait(true);

        await Should.ThrowAsync<InvalidOperationException>(() => keyRing.ThuHoiKeyAsync(2, Huy)).ConfigureAwait(true);
        await keyRing.ThuHoiKeyAsync(1, Huy).ConfigureAwait(true);

        Should.Throw<CryptographicException>(() => keyRing.Decrypt(banMaCu, NguCanh)).Message.ShouldContain("thu hoi");
        await Should.ThrowAsync<InvalidOperationException>(() => keyRing.ThuHoiKeyAsync(1, Huy)).ConfigureAwait(true);
    }

    [Fact]
    public void Decrypt_KhiKidKhongTonTaiHoacBanMaQuaNgan_BaoLoi()
    {
        var (keyRing, _, _) = Tao();
        var banMa = new byte[1 + 4 + 12 + 1 + 16];
        banMa[0] = FieldEncryptionKeyRing.PhienBanDinhDang;
        banMa[4] = 9;

        Should.Throw<CryptographicException>(() => keyRing.Decrypt(banMa, NguCanh));
        Should.Throw<CryptographicException>(() => keyRing.Decrypt([0x01, 0x00], NguCanh));
    }

    [Fact]
    public void Encrypt_KhiChuaCoKhoaDangDung_BaoLoiKhongMaHoaTam()
    {
        var (keyRing, _, _) = Tao();

        Should.Throw<InvalidOperationException>(() => keyRing.Encrypt("du-lieu", NguCanh));
    }

    [Fact]
    public async Task KhoDangLuu_KhiDocVatLieuKhoa_KhongPhaiKhoaBanRo()
    {
        var (keyRing, kho, _) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);

        var dong = kho.DanhSach.ShouldHaveSingleItem();
        dong.KeyDaBaoVe.Length.ShouldBeGreaterThan(32);
    }

    [Fact]
    public async Task CapNhatKeyDaBaoVe_KhiBocLaiBangDataProtection_KeyRingMoiVanGiaiMaDuoc()
    {
        var (keyRing, kho, dataProtection) = Tao();
        _ = await keyRing.KhoiTaoAsync(Huy).ConfigureAwait(true);
        var banMa = keyRing.Encrypt("du-lieu", NguCanh);
        var truoc = kho.DanhSach.Single().KeyDaBaoVe;

        await keyRing.CapNhatKeyDaBaoVeAsync(Huy).ConfigureAwait(true);

        kho.DanhSach.Single().KeyDaBaoVe.ShouldNotBe(truoc);
        new FieldEncryptionKeyRing(kho, dataProtection, TimeProvider.System).Decrypt(banMa, NguCanh).ShouldBe("du-lieu");
    }
}
