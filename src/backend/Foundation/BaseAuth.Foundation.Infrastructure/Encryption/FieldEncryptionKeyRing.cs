using System.Buffers.Binary;
using System.Collections.Frozen;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Encryption;

/// <summary>
/// Key ring cua <c>FieldEncryption</c> (ADR-0023 QD 3, 4; BM-MM-04): AES-256-GCM (<see cref="AesGcm"/>), khoa 256 bit sinh bang <see cref="RandomNumberGenerator"/>, boc bang
/// Data Protection (muc dich rieng <see cref="MucDichDataProtection"/>), ban ro cua khoa chi o bo nho tien trinh. Dinh dang ban ma: 1 byte phien ban dinh dang, 4 byte <c>kid</c>
/// (big-endian), 12 byte nonce moi lan, ban ma, 16 byte tag; AAD = phien ban dinh dang + <c>kid</c> + <c>schema.bang.cot</c> (UTF-8). Giai ma chon khoa theo <c>kid</c>;
/// <c>kid</c> khong ton tai, da thu hoi, ban ma/tag/AAD bi sua thi nem <see cref="CryptographicException"/> (khong tra rong, BM-CHUNG-03). Singleton; an toan da luong.
/// <para>
/// Nhieu ban sao Api dung chung bang khoa (ADR-0023 QD 2): anh key ring trong bo nho het han sau <see cref="ChuKyNapLai"/> va duoc nap lai o lan dung ke tiep, nen sau
/// <see cref="ChuKyNapLai"/> ke tu khi mot ban sao xoay khoa thi moi ban sao ma hoa bang khoa moi va biet khoa da thu hoi. <see cref="ThuHoiKeyAsync"/> tu choi khi khoa ke tiep
/// tao chua du <see cref="ThoiGianChoThuHoi"/> (lon hon <see cref="ChuKyNapLai"/>), nen khong ban sao nao con ma hoa bang khoa sap thu hoi. Quy trinh van hanh: xoay khoa, cho
/// it nhat <see cref="ChuKyNapLai"/> roi moi ma hoa lai du lieu cu, sau do moi thu hoi.
/// </para>
/// </summary>
public sealed class FieldEncryptionKeyRing
{
    /// <summary>Muc dich Data Protection dung boc khoa ma hoa truong (khong dung cho muc dich khac, BM-BI-03).</summary>
    public const string MucDichDataProtection = "BaseAuth.Foundation.FieldEncryption.KeyDaBaoVe.v1";

    /// <summary>Phien ban dinh dang ban ma hien hanh.</summary>
    public const byte PhienBanDinhDang = 1;

    private const int DoDaiKid = 4;

    private const int DoDaiNonce = 12;

    private const int DoDaiTag = 16;

    private const int DoDaiKey = 32;

    private const int DoDaiDau = 1 + DoDaiKid + DoDaiNonce;

    /// <summary>Thoi gian toi da mot ban sao dung anh key ring cu truoc khi doc lai bang khoa.</summary>
    public static readonly TimeSpan ChuKyNapLai = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Thoi gian toi thieu tu khi khoa ke tiep duoc tao (khoa can thu hoi chuyen <c>NgungDung</c>) den khi duoc thu hoi; lon hon <see cref="ChuKyNapLai"/> co du phong lech dong ho.
    /// </summary>
    public static readonly TimeSpan ThoiGianChoThuHoi = TimeSpan.FromMinutes(5);

    private readonly IFieldEncryptionKeyStore _store;

    private readonly IDataProtector _protector;

    private readonly TimeProvider _thoiGian;

    private readonly ILogger<FieldEncryptionKeyRing> _logger;

    private readonly Lock _khoaNap = new();

    private volatile AnhKeyRing? _anh;

    public FieldEncryptionKeyRing(
        IFieldEncryptionKeyStore store,
        IDataProtectionProvider dataProtectionProvider,
        TimeProvider thoiGian,
        ILogger<FieldEncryptionKeyRing> logger)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(dataProtectionProvider);
        ArgumentNullException.ThrowIfNull(thoiGian);
        ArgumentNullException.ThrowIfNull(logger);

        _store = store;
        _protector = dataProtectionProvider.CreateProtector(MucDichDataProtection);
        _thoiGian = thoiGian;
        _logger = logger;
    }

    /// <summary>Phien ban (<c>kid</c>) cua khoa dang dung; <see langword="null"/> khi chua co khoa nao.</summary>
    public int? PhienBanDangDung => LayAnh().PhienBanDangDung;

    /// <summary>Ma hoa <paramref name="banRo"/> bang khoa dang dung, nonce ngau nhien moi lan; <paramref name="nguCanh"/> (<c>schema.bang.cot</c>) vao AAD.</summary>
    public byte[] Encrypt(string banRo, string nguCanh)
    {
        ArgumentNullException.ThrowIfNull(banRo);
        ArgumentException.ThrowIfNullOrWhiteSpace(nguCanh);

        var anh = LayAnh();
        if (anh.PhienBanDangDung is null)
        {
            anh = NapLai();
        }

        var kid = anh.PhienBanDangDung
            ?? throw new InvalidOperationException("Chua co khoa ma hoa truong DangDung (ADR-0023 QD 4); khoi tao key ring truoc khi ghi du lieu ma hoa.");
        var key = anh.DanhSachKey[kid];

        var banRoByte = Encoding.UTF8.GetBytes(banRo);
        try
        {
            var ketQua = new byte[DoDaiDau + banRoByte.Length + DoDaiTag];
            ketQua[0] = PhienBanDinhDang;
            BinaryPrimitives.WriteInt32BigEndian(ketQua.AsSpan(1, DoDaiKid), kid);
            RandomNumberGenerator.Fill(ketQua.AsSpan(1 + DoDaiKid, DoDaiNonce));
            var aad = TaoAad(ketQua.AsSpan(0, 1 + DoDaiKid), nguCanh);
            using var aes = new AesGcm(key, DoDaiTag);
            aes.Encrypt(
                ketQua.AsSpan(1 + DoDaiKid, DoDaiNonce),
                banRoByte,
                ketQua.AsSpan(DoDaiDau, banRoByte.Length),
                ketQua.AsSpan(DoDaiDau + banRoByte.Length, DoDaiTag),
                aad);
            return ketQua;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(banRoByte);
        }
    }

    /// <summary>Giai ma ban ma do <see cref="Encrypt"/> tao voi cung <paramref name="nguCanh"/>; khoa chon theo <c>kid</c> trong ban ma.</summary>
    public string Decrypt(byte[] banMa, string nguCanh)
    {
        ArgumentNullException.ThrowIfNull(banMa);
        ArgumentException.ThrowIfNullOrWhiteSpace(nguCanh);

        if (banMa.Length < DoDaiDau + DoDaiTag || banMa[0] != PhienBanDinhDang)
        {
            throw new CryptographicException("Ban ma FieldEncryption sai dinh dang.");
        }

        var kid = BinaryPrimitives.ReadInt32BigEndian(banMa.AsSpan(1, DoDaiKid));
        var anh = LayAnh();
        if (!anh.DanhSachKey.ContainsKey(kid) && !anh.DanhSachThuHoi.Contains(kid))
        {
            // Ban sao Api khac vua xoay khoa: nap lai mot lan truoc khi bao loi.
            anh = NapLai();
        }

        if (anh.DanhSachThuHoi.Contains(kid))
        {
            throw new CryptographicException($"Khoa ma hoa truong phien ban {kid} da thu hoi.");
        }

        if (!anh.DanhSachKey.TryGetValue(kid, out var key))
        {
            throw new CryptographicException($"Khong co khoa ma hoa truong phien ban {kid}.");
        }

        var doDaiBanRo = banMa.Length - DoDaiDau - DoDaiTag;
        var banRoByte = new byte[doDaiBanRo];
        try
        {
            var aad = TaoAad(banMa.AsSpan(0, 1 + DoDaiKid), nguCanh);
            using var aes = new AesGcm(key, DoDaiTag);
            aes.Decrypt(
                banMa.AsSpan(1 + DoDaiKid, DoDaiNonce),
                banMa.AsSpan(DoDaiDau, doDaiBanRo),
                banMa.AsSpan(DoDaiDau + doDaiBanRo, DoDaiTag),
                banRoByte,
                aad);
            return Encoding.UTF8.GetString(banRoByte);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(banRoByte);
        }
    }

    /// <summary>
    /// Tao khoa dau tien khi chua co khoa <c>DangDung</c> nao; da co thi khong lam gi. Tra <see langword="true"/> neu da tao. Nhieu ban sao khoi dong dong thoi tren DB trong thi
    /// kho tuan tu hoa (advisory lock) va chi mot ban sao tao khoa, cac ban sao khac nap lai khoa do (khong xoay them).
    /// </summary>
    public async Task<bool> KhoiTaoAsync(CancellationToken cancellationToken)
    {
        if (NapLai().PhienBanDangDung is not null)
        {
            return false;
        }

        var key = RandomNumberGenerator.GetBytes(DoDaiKey);
        try
        {
            var phienBan = await _store.TaoKeyDauTienAsync(_protector.Protect(key), _thoiGian.GetUtcNow(), cancellationToken).ConfigureAwait(false);
            _ = NapLai();
            if (phienBan is null)
            {
                return false;
            }

            FieldEncryptionLog.LogDaTaoKey(_logger, phienBan.Value);
            return true;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    /// <summary>
    /// Xoay khoa (ADR-0023 QD 4): sinh khoa moi <c>DangDung</c>, khoa dang dung cu chuyen <c>NgungDung</c> (van giai ma duoc du lieu cu). Tra phien ban khoa moi.
    /// </summary>
    public async Task<int> TaoKeyAsync(CancellationToken cancellationToken)
    {
        var key = RandomNumberGenerator.GetBytes(DoDaiKey);
        try
        {
            var phienBan = await _store.TaoAsync(_protector.Protect(key), _thoiGian.GetUtcNow(), cancellationToken).ConfigureAwait(false);
            _ = NapLai();
            FieldEncryptionLog.LogDaXoayKey(_logger, phienBan);
            return phienBan;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    /// <summary>
    /// Boc lai moi khoa chua thu hoi bang khoa Data Protection mac dinh hien tai (ADR-0023 QD 6, 7): goi sau khi khoa Data Protection mac dinh doi, truoc khi thu hoi khoa
    /// Data Protection cu, de thu hoi do khong lam mat du lieu ma hoa truong.
    /// </summary>
    public async Task CapNhatKeyDaBaoVeAsync(CancellationToken cancellationToken)
    {
        var anh = NapLai();
        foreach (var (phienBan, key) in anh.DanhSachKey)
        {
            await _store.CapNhatKeyDaBaoVeAsync(phienBan, _protector.Protect(key), cancellationToken).ConfigureAwait(false);
        }

        FieldEncryptionLog.LogDaBocLaiKey(_logger, anh.DanhSachKey.Count);
    }

    /// <summary>
    /// Thu hoi khoa <c>NgungDung</c> <paramref name="phienBan"/> (ADR-0023 QD 4, 7): xoa vat lieu khoa; ban ma con mang <c>kid</c> nay se giai ma bao loi. Khoa dang dung phai xoay
    /// truoc, va khoa ke tiep phai da tao it nhat <see cref="ThoiGianChoThuHoi"/> (moi ban sao da nap lai, khong con ghi ban ma moi bang khoa nay).
    /// </summary>
    public async Task ThuHoiKeyAsync(int phienBan, CancellationToken cancellationToken)
    {
        var danhSach = _store.LayDanhSach();
        var khoa = danhSach.SingleOrDefault(k => k.PhienBan == phienBan);
        if (khoa?.TrangThai == TrangThaiFieldEncryptionKey.DangDung)
        {
            throw new InvalidOperationException($"Khoa phien ban {phienBan} dang dung; xoay khoa (TaoKeyAsync) truoc khi thu hoi.");
        }

        var khoaKeTiep = danhSach.Where(k => k.PhienBan > phienBan).MinBy(k => k.PhienBan);
        var bayGio = _thoiGian.GetUtcNow();
        if (khoa is not null && khoaKeTiep is not null && bayGio - khoaKeTiep.ThoiDiemTao < ThoiGianChoThuHoi)
        {
            throw new InvalidOperationException(
                $"Khoa phien ban {phienBan} moi ngung dung; cho du {ThoiGianChoThuHoi} ke tu khi tao khoa phien ban {khoaKeTiep.PhienBan} de moi ban sao Api nap lai key ring roi moi thu hoi.");
        }

        if (!await _store.ThuHoiAsync(phienBan, bayGio, cancellationToken).ConfigureAwait(false))
        {
            throw new InvalidOperationException($"Khong co khoa NgungDung phien ban {phienBan} de thu hoi.");
        }

        _ = NapLai();
        FieldEncryptionLog.LogDaThuHoiKey(_logger, phienBan);
    }

    /// <summary>Doc lai bang khoa va mo boc vat lieu khoa (vi du sau khi ban sao Api khac xoay khoa).</summary>
    public void TaiLai() => _ = NapLai();

    private static byte[] TaoAad(ReadOnlySpan<byte> dau, string nguCanh)
    {
        var aad = new byte[dau.Length + Encoding.UTF8.GetByteCount(nguCanh)];
        dau.CopyTo(aad);
        _ = Encoding.UTF8.GetBytes(nguCanh, aad.AsSpan(dau.Length));
        return aad;
    }

    private AnhKeyRing LayAnh()
    {
        var anh = _anh;
        return anh is not null && _thoiGian.GetUtcNow() - anh.ThoiDiemNap < ChuKyNapLai ? anh : NapLai();
    }

    private AnhKeyRing NapLai()
    {
        lock (_khoaNap)
        {
            var danhSachKey = new Dictionary<int, byte[]>();
            var danhSachThuHoi = new HashSet<int>();
            int? phienBanDangDung = null;
            foreach (var dong in _store.LayDanhSach())
            {
                if (dong.TrangThai == TrangThaiFieldEncryptionKey.DaThuHoi)
                {
                    _ = danhSachThuHoi.Add(dong.PhienBan);
                    continue;
                }

                var key = _protector.Unprotect(dong.KeyDaBaoVe);
                if (key.Length != DoDaiKey)
                {
                    throw new CryptographicException($"Khoa ma hoa truong phien ban {dong.PhienBan} khong dai {DoDaiKey} byte.");
                }

                danhSachKey[dong.PhienBan] = key;
                if (dong.TrangThai == TrangThaiFieldEncryptionKey.DangDung)
                {
                    phienBanDangDung = dong.PhienBan;
                }
            }

            var anhMoi = new AnhKeyRing(danhSachKey.ToFrozenDictionary(), danhSachThuHoi.ToFrozenSet(), phienBanDangDung, _thoiGian.GetUtcNow());
            _anh = anhMoi;
            return anhMoi;
        }
    }

    private sealed record AnhKeyRing(FrozenDictionary<int, byte[]> DanhSachKey, FrozenSet<int> DanhSachThuHoi, int? PhienBanDangDung, DateTimeOffset ThoiDiemNap);
}
