using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using BaseAuth.Foundation.Domain.Security;
using BaseAuth.Foundation.Infrastructure.Encryption;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Nghiem thu rieng <c>GD2-BB-05</c> va kiem chung ADR-0023 tren PostgreSQL that: cot <c>FieldEncryption</c> khong chua ban ro; bang khoa khong chua khoa ban ro; key ring
/// Data Protection ma hoa bang chung thu; xoay khoa du lieu van doc duoc du lieu cu; boc lai roi thu hoi moi khoa Data Protection van doc duoc; xoay chung thu bao ve key ring;
/// host ngoai Development thieu chung thu hoac RSA &lt; 3 072 bit thi khong khoi dong; hai ban sao Api cung DB: xoay va thu hoi o ban sao nay thi ban sao kia ma hoa bang khoa
/// moi sau chu ky nap lai va bao loi khoa da thu hoi; khoi tao dong thoi chi tao mot khoa.
/// </summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class FieldEncryptionTests(PostgreSqlFixture postgres)
{
    private const string EmailThu = "nguyen.van.canh.gac@example.com";

    private const string SoDienThoaiThu = "0987654321";

    private static async Task<MayChuHttpThu> TaoMayAsync(
        string chuoi,
        IDictionary<string, string?> cauHinhKeyRing,
        string moiTruong = "Production",
        TimeProvider? thoiGian = null)
    {
        var tuyChon = new TuyChonMayChuThu
        {
            ChuoiKetNoiCsdl = chuoi,
            MoiTruong = moiTruong,
            TuyChinhDichVu = builder =>
            {
                _ = builder.Services.AddFieldEncryption<TestDbContext>(builder.Configuration);
                if (thoiGian is not null)
                {
                    _ = builder.Services.Replace(ServiceDescriptor.Singleton(thoiGian));
                }
            },
        };
        foreach (var cap in cauHinhKeyRing)
        {
            tuyChon.CauHinh[cap.Key] = cap.Value;
        }

        return await MayChuHttpThu.TaoAsync(tuyChon).ConfigureAwait(false);
    }

    private static async Task<Guid> LuuHoSoAsync(MayChuHttpThu may, string email, string? soDienThoai)
    {
        var id = Guid.CreateVersion7(TimeProvider.System.GetUtcNow());
        using var scope = may.UngDung.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        _ = db.DanhSachHoSo.Add(new HoSoThu { Id = id, Email = email, SoDienThoai = soDienThoai, HoTen = "Nguyen Van A", GhiChu = "ghi chu" });
        _ = await db.SaveChangesAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        return id;
    }

    private static async Task<HoSoThu> DocHoSoAsync(MayChuHttpThu may, Guid id)
    {
        using var scope = may.UngDung.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        return await db.DanhSachHoSo.AsNoTracking().SingleAsync(h => h.Id == id, TestContext.Current.CancellationToken).ConfigureAwait(false);
    }

    private static async Task<byte[]> DocCotAsync(string chuoi, string cauLenh, Guid id)
    {
        using var ketNoi = new NpgsqlConnection(chuoi);
        await ketNoi.OpenAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        using var lenh = new NpgsqlCommand(cauLenh, ketNoi);
        _ = lenh.Parameters.AddWithValue(id);
        return (byte[])(await lenh.ExecuteScalarAsync(TestContext.Current.CancellationToken).ConfigureAwait(false))!;
    }

    private static async Task<List<string>> DocDanhSachAsync(string chuoi, string cauLenh)
    {
        using var ketNoi = new NpgsqlConnection(chuoi);
        await ketNoi.OpenAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        using var lenh = new NpgsqlCommand(cauLenh, ketNoi);
        using var docGia = await lenh.ExecuteReaderAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        var ketQua = new List<string>();
        while (await docGia.ReadAsync(TestContext.Current.CancellationToken).ConfigureAwait(false))
        {
            ketQua.Add(docGia.GetString(0));
        }

        return ketQua;
    }

    private static async Task<List<byte[]>> DocDanhSachByteAsync(string chuoi, string cauLenh)
    {
        using var ketNoi = new NpgsqlConnection(chuoi);
        await ketNoi.OpenAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        using var lenh = new NpgsqlCommand(cauLenh, ketNoi);
        using var docGia = await lenh.ExecuteReaderAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
        var ketQua = new List<byte[]>();
        while (await docGia.ReadAsync(TestContext.Current.CancellationToken).ConfigureAwait(false))
        {
            ketQua.Add((byte[])docGia.GetValue(0));
        }

        return ketQua;
    }

    private static bool Chua(byte[] nguon, byte[] canTim) => nguon.AsSpan().IndexOf(canTim) >= 0;

    private static async Task<int> DocKidEmailAsync(string chuoi, Guid id) =>
        System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(
            (await DocCotAsync(chuoi, "SELECT email FROM kiem_thu.ho_so_thu WHERE id = $1", id).ConfigureAwait(false)).AsSpan(1, 4));

    [Fact]
    public async Task LuuHoSo_KhiDocTrucTiepCot_KhongThayBanRoVaDocQuaEfDung()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await TaoMayAsync(chuoi, ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"))).ConfigureAwait(true);

        var id = await LuuHoSoAsync(may, EmailThu, SoDienThoaiThu).ConfigureAwait(true);

        var email = await DocCotAsync(chuoi, "SELECT email FROM kiem_thu.ho_so_thu WHERE id = $1", id).ConfigureAwait(true);
        var soDienThoai = await DocCotAsync(chuoi, "SELECT so_dien_thoai FROM kiem_thu.ho_so_thu WHERE id = $1", id).ConfigureAwait(true);
        Chua(email, Encoding.UTF8.GetBytes(EmailThu)).ShouldBeFalse();
        Chua(email, Encoding.UTF8.GetBytes("canh.gac")).ShouldBeFalse();
        Chua(soDienThoai, Encoding.UTF8.GetBytes(SoDienThoaiThu)).ShouldBeFalse();
        email[0].ShouldBe(FieldEncryptionKeyRing.PhienBanDinhDang);
        email.Length.ShouldBe(1 + 4 + 12 + Encoding.UTF8.GetByteCount(EmailThu) + 16);

        var hoSo = await DocHoSoAsync(may, id).ConfigureAwait(true);
        hoSo.Email.ShouldBe(EmailThu);
        hoSo.SoDienThoai.ShouldBe(SoDienThoaiThu);

        // Ban ma chuyen sang cot khac (AAD theo schema.bang.cot) thi khong giai ma duoc.
        _ = await PostgreSqlFixture.ChayLenhAsync(chuoi, $"UPDATE kiem_thu.ho_so_thu SET so_dien_thoai = email WHERE id = '{id}'").ConfigureAwait(true);
        var loi = await Should.ThrowAsync<Exception>(() => DocHoSoAsync(may, id)).ConfigureAwait(true);
        CoTrongChuoi<CryptographicException>(loi).ShouldBeTrue();
    }

    [Fact]
    public async Task BangKhoa_KhiDocTrucTiep_KhongChuaKhoaBanRoVaKeyRingMaHoaBangChungThu()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await TaoMayAsync(chuoi, ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"))).ConfigureAwait(true);
        _ = await LuuHoSoAsync(may, EmailThu, null).ConfigureAwait(true);

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.field_encryption_key WHERE trang_thai = 'DangDung'").ConfigureAwait(true)).ShouldBe(1);
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT min(octet_length(key_da_bao_ve)) FROM kiem_thu.field_encryption_key").ConfigureAwait(true))
            .ShouldBeGreaterThan(32, "Khoa 32 byte phai duoc boc bang Data Protection, khong luu nguyen.");

        var danhSachXml = await DocDanhSachAsync(chuoi, "SELECT xml FROM kiem_thu.data_protection_keys").ConfigureAwait(true);
        danhSachXml.ShouldNotBeEmpty();
        foreach (var xml in danhSachXml)
        {
            var phanTu = XElement.Parse(xml);
            var duLieuMaHoa = phanTu.Descendants().Where(e => string.Equals(e.Name.LocalName, "EncryptedData", StringComparison.Ordinal)).ToList();
            duLieuMaHoa.ShouldNotBeEmpty("Khoa Data Protection phai ma hoa bang chung thu (ADR-0023 QD 2).");
            phanTu.Descendants().Where(e => string.Equals(e.Name.LocalName, "masterKey", StringComparison.Ordinal)).ShouldBeEmpty("Khong co khoa chu o dang ban ro.");

            // ADR-0023 muc rui ro (chua kiem chung luc viet ADR): XML thuc te cua ProtectKeysWithCertificate (.NET 10.0.12) van chuyen khoa bang RSA PKCS#1 v1.5 (rsa-1_5),
            // noi dung AES-256-CBC. Test ghi nhan dung gia tri quan sat de bao dong khi thu vien doi; ghi vao kiem ke BM-MM-01 la viec cua agent quan ly.
            var thuatToan = phanTu.Descendants().Where(e => string.Equals(e.Name.LocalName, "EncryptionMethod", StringComparison.Ordinal))
                .Select(e => (string?)e.Attribute("Algorithm") ?? string.Empty).Order(StringComparer.Ordinal).ToList();
            thuatToan.ShouldBe(["http://www.w3.org/2001/04/xmlenc#aes256-cbc", "http://www.w3.org/2001/04/xmlenc#rsa-1_5"]);
        }
    }

    [Fact]
    public async Task XoayKhoa_KhiMaHoaTruocVaSau_GiaiMaDuocCaHaiVaThuHoiKhoaCuThiBaoLoi()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cauHinh = ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"));
        var dongHo = new DongHoGia(TimeProvider.System.GetUtcNow());
        await using var may = await TaoMayAsync(chuoi, cauHinh, thoiGian: dongHo).ConfigureAwait(true);
        var keyRing = may.UngDung.Services.GetRequiredService<FieldEncryptionKeyRing>();
        var ct = TestContext.Current.CancellationToken;

        keyRing.PhienBanDangDung.ShouldBe(1);
        var idCu = await LuuHoSoAsync(may, "cu@example.com", null).ConfigureAwait(true);
        (await keyRing.TaoKeyAsync(ct).ConfigureAwait(true)).ShouldBe(2);
        var idMoi = await LuuHoSoAsync(may, "moi@example.com", null).ConfigureAwait(true);

        (await DocCotAsync(chuoi, "SELECT email FROM kiem_thu.ho_so_thu WHERE id = $1", idCu).ConfigureAwait(true))[1..5].ShouldBe(new byte[] { 0, 0, 0, 1 });
        (await DocCotAsync(chuoi, "SELECT email FROM kiem_thu.ho_so_thu WHERE id = $1", idMoi).ConfigureAwait(true))[1..5].ShouldBe(new byte[] { 0, 0, 0, 2 });
        (await DocHoSoAsync(may, idCu).ConfigureAwait(true)).Email.ShouldBe("cu@example.com");
        (await DocHoSoAsync(may, idMoi).ConfigureAwait(true)).Email.ShouldBe("moi@example.com");
        (await PostgreSqlFixture.TruyVanDonAsync<string>(chuoi, "SELECT trang_thai FROM kiem_thu.field_encryption_key WHERE phien_ban = 1").ConfigureAwait(true)).ShouldBe("NgungDung");

        // Ban sao Api khac (host thu hai cung DB, cung chung thu) doc duoc ca hai.
        await using (var maySau = await TaoMayAsync(chuoi, cauHinh).ConfigureAwait(true))
        {
            (await DocHoSoAsync(maySau, idCu).ConfigureAwait(true)).Email.ShouldBe("cu@example.com");
        }

        await Should.ThrowAsync<InvalidOperationException>(() => keyRing.ThuHoiKeyAsync(2, ct)).ConfigureAwait(true);
        await Should.ThrowAsync<InvalidOperationException>(() => keyRing.ThuHoiKeyAsync(1, ct)).ConfigureAwait(true);
        dongHo.Tien(FieldEncryptionKeyRing.ThoiGianChoThuHoi);
        await keyRing.ThuHoiKeyAsync(1, ct).ConfigureAwait(true);

        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT octet_length(key_da_bao_ve) FROM kiem_thu.field_encryption_key WHERE phien_ban = 1").ConfigureAwait(true)).ShouldBe(0);
        var loi = await Should.ThrowAsync<Exception>(() => DocHoSoAsync(may, idCu)).ConfigureAwait(true);
        CoTrongChuoi<CryptographicException>(loi).ShouldBeTrue();
        (await DocHoSoAsync(may, idMoi).ConfigureAwait(true)).Email.ShouldBe("moi@example.com");
    }

    [Fact]
    public async Task HaiBanSaoApi_KhiBanSaoAXoayVaThuHoi_BanSaoBGhiBangKhoaMoiVaBaoLoiKhoaDaThuHoi()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cauHinh = ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"));
        var dongHo = new DongHoGia(TimeProvider.System.GetUtcNow());
        var ct = TestContext.Current.CancellationToken;
        await using var mayA = await TaoMayAsync(chuoi, cauHinh, thoiGian: dongHo).ConfigureAwait(true);
        await using var mayB = await TaoMayAsync(chuoi, cauHinh, thoiGian: dongHo).ConfigureAwait(true);
        var keyRingA = mayA.UngDung.Services.GetRequiredService<FieldEncryptionKeyRing>();

        (await PostgreSqlFixture.TruyVanDonAsync<long>(chuoi, "SELECT count(*) FROM kiem_thu.field_encryption_key").ConfigureAwait(true)).ShouldBe(1);
        var idTruocXoay = await LuuHoSoAsync(mayB, "truoc-xoay@example.com", null).ConfigureAwait(true);
        (await keyRingA.TaoKeyAsync(ct).ConfigureAwait(true)).ShouldBe(2);

        // Trong chu ky nap lai B van ghi bang v1 (NgungDung, giai ma duoc); A khong thu hoi duoc v1 trong khoang cho.
        var idTrongChuKy = await LuuHoSoAsync(mayB, "trong-chu-ky@example.com", null).ConfigureAwait(true);
        (await DocKidEmailAsync(chuoi, idTrongChuKy).ConfigureAwait(true)).ShouldBe(1);
        await Should.ThrowAsync<InvalidOperationException>(() => keyRingA.ThuHoiKeyAsync(1, ct)).ConfigureAwait(true);

        dongHo.Tien(FieldEncryptionKeyRing.ChuKyNapLai);
        var idSauChuKy = await LuuHoSoAsync(mayB, "sau-chu-ky@example.com", null).ConfigureAwait(true);
        (await DocKidEmailAsync(chuoi, idSauChuKy).ConfigureAwait(true)).ShouldBe(2);

        dongHo.Tien(FieldEncryptionKeyRing.ThoiGianChoThuHoi);
        await keyRingA.ThuHoiKeyAsync(1, ct).ConfigureAwait(true);

        var idSauThuHoi = await LuuHoSoAsync(mayB, "sau-thu-hoi@example.com", null).ConfigureAwait(true);
        (await DocKidEmailAsync(chuoi, idSauThuHoi).ConfigureAwait(true)).ShouldBe(2);
        var loi = await Should.ThrowAsync<Exception>(() => DocHoSoAsync(mayB, idTruocXoay)).ConfigureAwait(true);
        CoTrongChuoi<CryptographicException>(loi).ShouldBeTrue();
        (await DocHoSoAsync(mayB, idSauChuKy).ConfigureAwait(true)).Email.ShouldBe("sau-chu-ky@example.com");
    }

    [Fact]
    public async Task KhoiTaoKey_KhiHaiBanSaoGoiDongThoiTrenBangTrong_ChiTaoMotKhoa()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var ct = TestContext.Current.CancellationToken;
        await using var may = await TaoMayAsync(chuoi, ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"))).ConfigureAwait(true);
        var dichVu = may.UngDung.Services;

        // Dua bang khoa ve trang thai trong nhu luc nhieu ban sao khoi dong lan dau.
        using (var ketNoi = new NpgsqlConnection(chuoi))
        {
            await ketNoi.OpenAsync(ct).ConfigureAwait(true);
            using var lenh = new NpgsqlCommand("DELETE FROM kiem_thu.field_encryption_key", ketNoi);
            _ = await lenh.ExecuteNonQueryAsync(ct).ConfigureAwait(true);
        }

        var danhSach = Enumerable.Range(0, 4)
            .Select(_ => new FieldEncryptionKeyRing(
                dichVu.GetRequiredService<IFieldEncryptionKeyStore>(),
                dichVu.GetRequiredService<Microsoft.AspNetCore.DataProtection.IDataProtectionProvider>(),
                TimeProvider.System,
                NullLogger<FieldEncryptionKeyRing>.Instance))
            .ToList();

        var ketQua = await Task.WhenAll(danhSach.Select(k => Task.Run(() => k.KhoiTaoAsync(ct), ct))).ConfigureAwait(true);

        ketQua.Count(daTao => daTao).ShouldBe(1);
        (await PostgreSqlFixture.TruyVanDonAsync<long>(chuoi, "SELECT count(*) FROM kiem_thu.field_encryption_key").ConfigureAwait(true)).ShouldBe(1);
        danhSach.ShouldAllBe(k => k.PhienBanDangDung == 1);
    }

    [Fact]
    public async Task ThuHoiMoiKhoaDataProtection_KhiDaBocLaiKhoaDuLieu_DuLieuVanDocDuoc()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cauHinh = ChungThuThu.CauHinh(chungThu.Tao("hien-hanh"));
        var ct = TestContext.Current.CancellationToken;
        var thoiGian = TimeProvider.System;
        Guid id;
        DateTimeOffset thoiDiemSuCo;
        IKey khoaMoi;

        // ADR-0023 QD 7 (tien trinh van hanh rieng moi buoc, nhu lenh phia may chu): tao khoa Data Protection moi; tien trinh moi nap key ring thay khoa moi la mac dinh,
        // boc lai moi khoa du lieu; roi thu hoi moi khoa Data Protection tao truoc thoi diem su co.
        await using (var may = await TaoMayAsync(chuoi, cauHinh).ConfigureAwait(true))
        {
            id = await LuuHoSoAsync(may, EmailThu, SoDienThoaiThu).ConfigureAwait(true);
            await Task.Delay(TimeSpan.FromMilliseconds(50), ct).ConfigureAwait(true);
            thoiDiemSuCo = thoiGian.GetUtcNow();
            await Task.Delay(TimeSpan.FromMilliseconds(50), ct).ConfigureAwait(true);
            khoaMoi = may.UngDung.Services.GetRequiredService<IKeyManager>().CreateNewKey(thoiGian.GetUtcNow(), thoiGian.GetUtcNow().AddDays(90));
        }

        await using (var mayBocLai = await TaoMayAsync(chuoi, cauHinh).ConfigureAwait(true))
        {
            await mayBocLai.UngDung.Services.GetRequiredService<FieldEncryptionKeyRing>().CapNhatKeyDaBaoVeAsync(ct).ConfigureAwait(true);

            // Payload Data Protection: 4 byte magic header roi 16 byte Id khoa — moi khoa du lieu phai duoc boc bang khoa Data Protection moi truoc khi thu hoi khoa cu.
            var danhSachBoc = await DocDanhSachByteAsync(chuoi, "SELECT key_da_bao_ve FROM kiem_thu.field_encryption_key").ConfigureAwait(true);
            danhSachBoc.ShouldNotBeEmpty();
            danhSachBoc.Select(boc => new Guid(boc.AsSpan(4, 16))).ShouldAllBe(idKhoa => idKhoa == khoaMoi.KeyId);
            mayBocLai.UngDung.Services.GetRequiredService<IKeyManager>().RevokeAllKeys(thoiDiemSuCo, "Kiem thu thu hoi khan ADR-0023 QD 7");
        }

        await using var mayMoi = await TaoMayAsync(chuoi, cauHinh).ConfigureAwait(true);
        mayMoi.UngDung.Services.GetRequiredService<IKeyManager>().GetAllKeys().Where(k => k.KeyId != khoaMoi.KeyId).ShouldAllBe(k => k.IsRevoked);
        var hoSo = await DocHoSoAsync(mayMoi, id).ConfigureAwait(true);
        hoSo.Email.ShouldBe(EmailThu);
        hoSo.SoDienThoai.ShouldBe(SoDienThoaiThu);
    }

    [Fact]
    public async Task XoayChungThuBaoVeKeyRing_KhiGiuChungThuCuDeGiaiMa_DocDuocKhiBoChungThuCuThiKhongKhoiDong()
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cu = chungThu.Tao("cu");
        var moi = chungThu.Tao("moi");
        Guid id;
        await using (var may = await TaoMayAsync(chuoi, ChungThuThu.CauHinh(cu)).ConfigureAwait(true))
        {
            id = await LuuHoSoAsync(may, EmailThu, null).ConfigureAwait(true);
        }

        await using (var mayXoay = await TaoMayAsync(chuoi, ChungThuThu.CauHinh(moi, cu)).ConfigureAwait(true))
        {
            (await DocHoSoAsync(mayXoay, id).ConfigureAwait(true)).Email.ShouldBe(EmailThu);
        }

        await Should.ThrowAsync<Exception>(() => TaoMayAsync(chuoi, ChungThuThu.CauHinh(moi))).ConfigureAwait(true);
    }

    [Fact]
    public async Task KhoiDongProduction_KhiThieuChungThu_KhongKhoiDong()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);

        var loi = await Should.ThrowAsync<OptionsValidationException>(() => TaoMayAsync(chuoi, new Dictionary<string, string?>(StringComparer.Ordinal))).ConfigureAwait(true);
        loi.Message.ShouldContain("CertificateHienHanh");
    }

    [Fact]
    public async Task KhoiDongProduction_KhiBatKhongBaoVeKey_KhongKhoiDong()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cauHinh = new Dictionary<string, string?>(StringComparer.Ordinal) { ["Foundation:KeyRing:ChoPhepKhongBaoVeKey"] = "true" };

        var loi = await Should.ThrowAsync<OptionsValidationException>(() => TaoMayAsync(chuoi, cauHinh)).ConfigureAwait(true);
        loi.Message.ShouldContain("ChoPhepKhongBaoVeKey");
    }

    [Theory]
    [InlineData(2048, 0, 365)]
    [InlineData(3072, -30, -1)]
    public async Task KhoiDongProduction_KhiChungThuRsaNhoHoacHetHan_KhongKhoiDong(int doDaiRsa, int tuNgay, int denNgay)
    {
        using var chungThu = ChungThuThu.TaoThuMuc();
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var bay = TimeProvider.System.GetUtcNow();
        var tep = chungThu.Tao("sai", doDaiRsa, bay.AddDays(tuNgay - 1), bay.AddDays(denNgay));

        var loi = await Should.ThrowAsync<OptionsValidationException>(() => TaoMayAsync(chuoi, ChungThuThu.CauHinh(tep))).ConfigureAwait(true);
        loi.Message.ShouldContain("ADR-0023 QD 1");
    }

    [Fact]
    public async Task KhoiDongDevelopment_KhiBatTuongMinhKhongBaoVeKey_KhoiDongDuoc()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        var cauHinh = new Dictionary<string, string?>(StringComparer.Ordinal) { ["Foundation:KeyRing:ChoPhepKhongBaoVeKey"] = "true" };

        await using var may = await TaoMayAsync(chuoi, cauHinh, "Development").ConfigureAwait(true);

        may.UngDung.Services.GetRequiredService<FieldEncryptionKeyRing>().PhienBanDangDung.ShouldBe(1);
    }

    [Fact]
    public async Task MoHinh_KhiThuocTinhCoDuLieuCaNhanAttribute_DanhDauCheVaMaHoaTheoAttribute()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        await using var scope = may.UngDung.Services.CreateAsyncScope();
        var loai = scope.ServiceProvider.GetRequiredService<TestDbContext>().Model.FindEntityType(typeof(HoSoThu))!;

        loai.FindProperty(nameof(HoSoThu.Email))!.FindAnnotation("BaseAuth:KiemToan:Masking")!.Value.ShouldBe(QuyTacChe.Email);
        loai.FindProperty(nameof(HoSoThu.Email))!.GetColumnType().ShouldBe("bytea");
        loai.FindProperty(nameof(HoSoThu.SoDienThoai))!.GetColumnType().ShouldBe("bytea");
        loai.FindProperty(nameof(HoSoThu.HoTen))!.FindAnnotation("BaseAuth:KiemToan:Masking")!.Value.ShouldBe(QuyTacChe.HoTen);
        loai.FindProperty(nameof(HoSoThu.HoTen))!.FindAnnotation(FieldEncryptionModelBuilderExtensions.AnnotationFieldEncryption).ShouldBeNull();
        loai.FindProperty(nameof(HoSoThu.GhiChu))!.FindAnnotation("BaseAuth:KiemToan:Masking").ShouldBeNull();
    }

    [Fact]
    public async Task HostKhongDangKyFieldEncryption_KhiGhiCotMaHoa_ThatBaiRoRang()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);

        var loi = await Should.ThrowAsync<Exception>(() => LuuHoSoAsync(may, EmailThu, null)).ConfigureAwait(true);

        CoTrongChuoi<InvalidOperationException>(loi).ShouldBeTrue();
        (await PostgreSqlFixture.TruyVanDonAsync<int>(chuoi, "SELECT count(*) FROM kiem_thu.ho_so_thu").ConfigureAwait(true)).ShouldBe(0);
    }

    private static bool CoTrongChuoi<TLoi>(Exception loi)
        where TLoi : Exception
    {
        for (Exception? hienTai = loi; hienTai is not null; hienTai = hienTai.InnerException)
        {
            if (hienTai is TLoi)
            {
                return true;
            }
        }

        return false;
    }
}
