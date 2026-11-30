# ADR-0023: Quản lý và xoay vòng khóa bằng Data Protection lưu PostgreSQL, khóa dữ liệu AES-256-GCM có phiên bản, chứng thư token nạp từ secret dạng tệp

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đã chấp nhận — agent quản lý theo ủy quyền chủ dự án, 2026-11-30 |
| Ngày | 2026-11-30 |
| Liên quan | ADR-0005 QĐ 5, ADR-0006 QĐ 2, 8, ADR-0007, ADR-0012, ADR-0018 QĐ 1, 7, 10, ADR-0020; `bao-mat.md` BM-MM-01, 04, 05, BM-BI-01 → 03, BM-XT-12; `csdl.md` CSDL-17, mục bảng thư viện; `tu-dien-thuat-ngu.md` `FieldEncryption`, `data_protection_keys`; ma trận cấp độ 3 `CD3-DL-02`, `CD3-DL-03`, `CD3-TC-12`, `CD3-PM-21`, `CD3-UD-02`, mục 5.7; QD-032 (e); `lo-trinh.md` `GD2-BB-05`, `GD3-DINHDANH-03`, `GD5-SAOLUU-01`, `GD7-TAILIEU-01` |

## Bối cảnh

- `GD2-BB-05` cần `FieldEncryption` (AES-GCM, xoay khóa, giải mã được dữ liệu khóa cũ) với khóa qua Data Protection, bảng `data_protection_keys`, khóa bảo vệ bằng chứng thư/khóa ngoài DB "theo ADR" (QD-032 (e)). Chưa có ADR nào chốt vòng đời các loại khóa.
- Đã chốt: thuật toán cho phép/cấm (BM-MM-01); AES-256-GCM, nonce 96 bit, định danh khóa trong bản mã, chỉ mục băm có khóa cho cột cần tìm (BM-MM-04); khóa ký/mã hóa token nạp từ secret tệp, xoay ≤ 90 ngày, khóa cũ ở lại JWKS (BM-MM-05 (2), ADR-0005 QĐ 5); bí mật chỉ qua Docker secrets `/run/secrets/<ten>` (BM-BI-02, ADR-0018 QĐ 7); mỗi bản cài đặt có khóa riêng (ADR-0018 QĐ 1); chỉ thư viện thuộc danh sách duyệt (ADR-0007).
- Ràng buộc của gói: chỉ dùng thư viện có sẵn trong .NET 10 (`System.Security.Cryptography`, shared framework ASP.NET Core). Đã kiểm 2026-11-30 trên SDK 10.0.401: shared framework `Microsoft.AspNetCore.App` 10.0.12 có `Microsoft.AspNetCore.DataProtection*` và `System.Security.Cryptography.Xml`, **không** có `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore`.
- Chuỗi băm nhật ký dùng SHA-256 **không khóa**; ADR-0020 phương án C đã loại HMAC (và `nhat-ky.md` mục chống sửa đổi ghi "Không HMAC").
- Nguồn đang mô tả khác nhau về nơi lưu khóa Data Protection: BM-MM-05 (1) ghi Valkey; `csdl.md` (bảng thư viện) và từ điển ghi `dinh_danh.data_protection_keys` trên PostgreSQL; ADR-0006 QĐ 8 ghi khóa của **BFF** trong Valkey.

## Phương án đã xét

- A. Data Protection của Api lưu PostgreSQL, key ring bảo vệ bằng chứng thư ngoài DB; khóa dữ liệu AES-256-GCM tự sinh có phiên bản, bọc bằng Data Protection; chứng thư token từ secret tệp — **chọn**: mọi khóa lâu dài nằm trong DB đã sao lưu, có giao dịch; khóa bọc khóa nằm ngoài DB; chỉ dùng thư viện có sẵn.
- B. Dùng `IDataProtector` trực tiếp cho `FieldEncryption`: ưu điểm thật — ít mã, xoay tự động, `kid` có sẵn trong payload; loại vì thuật toán và định dạng do thư viện quyết (mặc định AES-256-CBC + HMAC-SHA256, trái BM-MM-04), không gắn bản mã với cột, và thu hồi một khóa Data Protection làm mất vĩnh viễn dữ liệu cá nhân.
- C. KMS/HSM ngoài (Vault, KMS đám mây): ưu điểm thật — khóa không bao giờ rời thiết bị, có nhật ký dùng khóa; loại vì thêm dịch vụ và phụ thuộc ngoài danh sách duyệt (ADR-0007), bản cài đặt single-tenant tại chỗ (ADR-0018). ĐVTK có HSM vẫn cấp chứng thư qua tệp được (QĐ 9).
- D. Khóa dữ liệu đặt thẳng trong tệp secret, không lưu DB: ưu điểm thật — khóa không nằm trong DB; loại vì mỗi lần xoay phải triển khai lại và mount mọi phiên bản cũ, mất khóa cũ là mất dữ liệu, không có mã hóa lại nền.
- E. Gói `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore` (`MIT`): ưu điểm thật — cài đặt chính thức; loại vì không thuộc danh sách duyệt và trái ràng buộc không thêm gói; phần thay thế là một lớp `IXmlRepository` không chứa mật mã.
- F. Khóa Data Protection của Api trong Valkey (như BFF, ADR-0006 QĐ 8): ưu điểm thật — cùng chỗ với BFF; loại vì khóa dữ liệu bọc bằng Data Protection là khóa lâu dài, còn ADR-0006 chấp nhận mất dữ liệu Valkey — mất Valkey sẽ mất toàn bộ dữ liệu đã mã hóa trường.
- Kết luận (NTLV-GP-01): A không thua B, D, F ở an toàn và đúng đắn; C an toàn hơn về cô lập khóa nhưng bị loại bởi ràng buộc ngoài (ADR-0007, ADR-0018 — NTLV-GP-03 mục 7).

## Quyết định

1. **QĐ 1 — Kiểm kê loại khóa.** Base có đúng các loại khóa sau; mỗi loại một mục đích (BM-BI-03), cấm dùng chéo:

   | Loại | Thuật toán | Lưu ở | Bảo vệ bằng | Chu kỳ xoay |
   |---|---|---|---|---|
   | Chứng thư bảo vệ key ring (khóa mã hóa khóa) | RSA ≥ 3 072 bit, X.509 | Secret tệp | Quyền tệp, chỉ đọc cho tiến trình | ≤ 365 ngày |
   | Khóa Data Protection của Api | Mặc định thư viện (AES-256-CBC + HMAC-SHA256) | `dinh_danh.data_protection_keys` | Chứng thư trên | 90 ngày |
   | Khóa Data Protection của BFF | Mặc định thư viện (AES-256-CBC + HMAC-SHA256) | Valkey (ADR-0006 QĐ 8) | Chứng thư riêng của BFF | 90 ngày |
   | Khóa dữ liệu `FieldEncryption` | AES-256-GCM | Bảng khóa dữ liệu (QĐ 4) | Data Protection của Api | 90 ngày, mã hóa lại nền |
   | Khóa chỉ mục băm có khóa (BM-MM-04) | HMAC-SHA-256, 256 bit | Bảng khóa dữ liệu | Data Protection của Api | Không định kỳ; xoay khi nghi lộ |
   | Chứng thư ký token OpenIddict | RSA 3 072 bit (RS256) | Secret tệp | Quyền tệp | ≤ 90 ngày, chồng lấn |
   | Chứng thư mã hóa token OpenIddict | RSA 3 072 bit (RSA-OAEP) | Secret tệp | Quyền tệp | ≤ 90 ngày, chồng lấn |

   Chuỗi băm nhật ký **không** có khóa (ADR-0020); ADR này không thêm khóa HMAC cho chuỗi. Khóa mã hóa bản sao lưu thuộc `GD5-SAOLUU-01`, khóa TLS thuộc ĐVTK (BM-MM-03).

2. **QĐ 2 — Data Protection của Api.** Tên ứng dụng cố định (`SetApplicationName`), thời hạn khóa 90 ngày (`SetDefaultKeyLifetime`); key ring lưu `dinh_danh.data_protection_keys` (cột `id`, `friendly_name`, `xml` theo từ điển) qua lớp `IXmlRepository` tự viết trên EF Core + Npgsql đã duyệt, câu lệnh tham số hóa, cài thêm khả năng xóa khóa của .NET 10 để dọn khóa đã ngưng (QĐ 6); bảo vệ bằng `ProtectKeysWithCertificate` (chứng thư hiện hành) và `UnprotectKeysWithAnyCertificate` (các chứng thư cũ còn khóa phụ thuộc). Các bản sao Api dùng chung key ring. Cấm `UseEphemeralDataProtectionProvider`, DPAPI, lưu khóa không bảo vệ ngoài Development.

3. **QĐ 3 — Phạm vi dùng Data Protection.** Data Protection chỉ bảo vệ dữ liệu ngắn hạn (cookie, antiforgery, token tạm của Identity) và bọc khóa ở bảng khóa dữ liệu. Dữ liệu lâu dài khác (khóa TOTP — BM-XT-12, dữ liệu cá nhân) đi qua `FieldEncryption`, không dùng `IDataProtector` trực tiếp, để thu hồi khóa Data Protection không làm mất dữ liệu.

4. **QĐ 4 — Khóa dữ liệu `FieldEncryption`.**
   - Khóa 256 bit sinh bằng `RandomNumberGenerator`; mỗi khóa có số phiên bản nguyên tăng dần (`kid`), trạng thái (đang dùng / chỉ giải mã / đã thu hồi), thời điểm tạo; tại mọi thời điểm đúng một khóa "đang dùng". Bản rõ của khóa chỉ ở bộ nhớ tiến trình.
   - Bảng khóa dữ liệu thuộc schema `dinh_danh`; tên bảng, cột và trạng thái **cần thuật ngữ — từ điển mục 6** (ADR-14), chốt ở `GD2-BB-05` trước khi viết mã.
   - Định dạng bản mã (`bytea`): 1 byte phiên bản định dạng ‖ 4 byte `kid` (big-endian) ‖ 12 byte nonce mới mỗi lần mã hóa ‖ bản mã ‖ 16 byte tag. AAD = phiên bản định dạng ‖ `kid` ‖ tên `schema.bang.cot` (UTF-8), để bản mã chuyển sang cột khác không giải mã được. Dùng `System.Security.Cryptography.AesGcm`.
   - Giải mã chọn khóa theo `kid` trong bản mã; `kid` không tồn tại hoặc đã thu hồi → lỗi, không trả giá trị rỗng (BM-CHUNG-03).
   - Xoay định kỳ 90 ngày: sinh khóa mới "đang dùng", khóa cũ chuyển "chỉ giải mã"; tác vụ nền (ADR-0011) mã hóa lại theo lô các bản ghi mang `kid` cũ; khi không còn bản ghi nào dùng `kid` cũ thì khóa đó đủ điều kiện thu hồi. Tên tác vụ **cần thuật ngữ**.
   - Khóa chỉ mục băm có khóa cùng bảng, mục đích riêng; xoay khi nghi lộ kèm tác vụ tính lại toàn bộ chỉ mục.

5. **QĐ 5 — Chứng thư token OpenIddict.** Nạp từ secret tệp PEM (chứng thư + khóa riêng) bằng `X509Certificate2.CreateFromPemFile`; không mật khẩu PFX trong cấu hình. Cấu hình liệt kê tường minh chứng thư **hiện hành** và các chứng thư **công bố** (sắp dùng hoặc vừa ngưng); chứng thư hiện hành đăng ký đầu tiên. Xoay chồng lấn:
   1. Đưa chứng thư mới vào danh sách công bố (có trong JWKS, chưa ký) ít nhất 48 giờ.
   2. Đổi chứng thư mới thành hiện hành; chứng thư cũ ở lại danh sách công bố.
   3. Gỡ chứng thư ký cũ khi token cuối ký bằng nó hết hạn; gỡ chứng thư mã hóa cũ khi hết thời hạn dài nhất của token mã hóa bằng nó (refresh token theo `GD3-DINHDANH-03`).
   Chứng thư phát triển chỉ ở `Development` (ADR-0005 QĐ 5). Production: thiếu chứng thư, hết hạn, RSA < 3 072 bit → host dừng; còn ≤ 30 ngày hết hạn → health check `Degraded` và log cảnh báo.

6. **QĐ 6 — Xoay chứng thư bảo vệ key ring.** Chứng thư mới thành chứng thư bảo vệ; chứng thư cũ chuyển sang danh sách chỉ giải mã. Sau khi mọi khóa dữ liệu (QĐ 4) đã được bọc lại bằng khóa Data Protection mới và các khóa Data Protection tạo dưới chứng thư cũ đã hết hạn quá thời hạn dữ liệu ngắn hạn, xóa các khóa đó khỏi key ring rồi gỡ chứng thư cũ. Bọc lại khóa dữ liệu chạy trong tác vụ nền mỗi khi khóa Data Protection mặc định đổi.

7. **QĐ 7 — Thu hồi khi lộ** (ghi nhật ký an ninh mỗi bước; loại sự kiện **cần thuật ngữ** theo `nhat-ky.md`):
   - Chứng thư ký token: gỡ ngay khỏi JWKS, không chồng lấn; thu hồi mọi authorization còn hiệu lực (người dùng đăng nhập lại); chứng thư mới thành hiện hành.
   - Chứng thư mã hóa token: gỡ ngay; thu hồi mọi refresh token và authorization.
   - Chứng thư bảo vệ key ring (kèm nghi lộ DB): sinh chứng thư mới, tạo khóa Data Protection mới, bọc lại mọi khóa dữ liệu, rồi thu hồi mọi khóa Data Protection tạo trước thời điểm sự cố (`RevokeAllKeys`); phiên và cookie cũ mất hiệu lực.
   - Khóa dữ liệu: sinh khóa mới, mã hóa lại khẩn mọi bản ghi mang `kid` bị lộ, rồi chuyển "đã thu hồi" và xóa vật liệu khóa.
   - Khóa chỉ mục: sinh khóa mới, tính lại chỉ mục, xóa khóa cũ.
   - Bí mật đã vào lịch sử git coi là đã lộ (BM-BI-01).

8. **QĐ 8 — Nguồn bí mật.** Staging/Production: chỉ Docker secrets mount `/run/secrets/<ten>`, đọc qua key-per-file/`*_FILE` (ADR-0018 QĐ 7), tệp chỉ đọc cho người dùng không root của tiến trình. Biến môi trường và user-secrets chỉ ở `Development`. Cấm khóa, chứng thư, mật khẩu trong mã, `appsettings*.json`, `ARG`/`ENV`, image, log (BM-BI-01, 02). Base không sinh hay nhúng chứng thư mẫu dùng được ở Production; ĐVTK sinh mới mọi khóa (`DV-03`).

9. **QĐ 9 — Phân tách vai trò.** Người quản trị khóa của ĐVTK (sinh, cất, cấp chứng thư; giữ bản sao lưu chứng thư tách khỏi bản sao lưu DB — `DV-10`) không đồng thời là quản trị CSDL; quản trị CSDL có DB nhưng không có chứng thư nên không mở được khóa; lập trình viên base không có bí mật Production; vai trò quản trị trong ứng dụng không xem, xuất được vật liệu khóa (không endpoint nào trả khóa). Thao tác xoay/thu hồi chạy bằng lệnh vận hành phía máy chủ, không qua giao diện.

## Hệ quả

- Tích cực: không thêm gói; mọi khóa lâu dài có sao lưu và giao dịch cùng DB nhưng vô dụng khi thiếu chứng thư ngoài DB; xoay khóa dữ liệu không làm gián đoạn đọc; thu hồi Data Protection không mất dữ liệu cá nhân.
- Tiêu cực: tự viết `IXmlRepository`, bảng khóa dữ liệu, hai tác vụ nền (mã hóa lại, bọc lại); mỗi 90 ngày mã hóa lại toàn bộ cột `FieldEncryption`; mất chứng thư bảo vệ key ring đồng nghĩa mất dữ liệu mã hóa trường — sao lưu chứng thư là bắt buộc.
- Rủi ro + giảm thiểu:
  - `ProtectKeysWithCertificate` dùng `EncryptedXml`, theo hiểu biết hiện tại vận chuyển khóa bằng RSA PKCS#1 v1.5 — **chưa kiểm chứng**. Dữ liệu lưu nghỉ, không có đường giải mã trực tuyến làm oracle; `GD2-BB-05` đọc XML thực tế, ghi thuật toán vào kiểm kê BM-MM-01.
  - Giới hạn nonce ngẫu nhiên GCM (2³² lần mã hóa mỗi khóa, NIST SP 800-38D): chu kỳ 90 ngày trên một bản cài đặt single-tenant thấp hơn nhiều bậc; kiểm kê ghi giới hạn này.
  - Cấu hình chứng thư sai thứ tự (ký bằng chứng thư chưa công bố): test QĐ 5 bên dưới.
- Việc phải làm thêm (agent quản lý sắp xếp, không tự sửa trong ADR này):
  - `bao-mat.md` BM-MM-05 (1) đổi "khóa lưu Valkey" thành: Api lưu `dinh_danh.data_protection_keys`, BFF lưu Valkey (ADR-0006 QĐ 8); thêm định dạng bản mã QĐ 4 vào BM-MM-04.
  - Ma trận `CD3-UD-02` ("Khóa TOTP: Data Protection") đổi theo QĐ 3; `CD3-PM-21` bỏ "biến môi trường" cho Production theo QĐ 8; mục 5.7 thêm chu kỳ Data Protection, khóa dữ liệu, chứng thư bảo vệ key ring.
  - Từ điển mục 6: bảng, cột, trạng thái khóa dữ liệu; hai tác vụ nền; loại sự kiện an ninh cho xoay/thu hồi khóa.
  - Gói cài tác vụ mã hóa lại và bọc lại (cần TacVuNen); quy trình vận hành xoay/thu hồi vào `GD7-TAILIEU-01` mục "xoay khóa"; chứng thư bảo vệ key ring vào danh mục sao lưu `GD5-SAOLUU-01`.
- Ma trận: `CD3-DL-02`, `CD3-DL-03`, `CD3-TC-12`, `CD3-PM-21`, `CD3-UD-02`; ASVS 11.1.1, 11.1.2, 11.2.1, 11.2.2, 11.3.2, 13.3.1, 13.3.2, 14.1.2, 9.1.1.

## Kiểm chứng

- Unit test `FieldEncryption`: mã hóa bằng `kid` 1 → xoay → mã hóa bằng `kid` 2 → giải mã được cả hai; hai lần mã hóa cùng bản rõ cho bản mã khác nhau; sửa 1 byte bản mã, tag, `kid` hoặc AAD (đổi tên cột) → giải mã thất bại; `kid` đã thu hồi → lỗi.
- Integration test PostgreSQL thật: đọc trực tiếp cột không thấy bản rõ; bảng khóa dữ liệu không chứa khóa ở dạng bản rõ; `data_protection_keys.xml` chứa phần tử mã hóa bằng chứng thư, không có khóa chủ ở dạng bản rõ; tác vụ mã hóa lại xong thì không còn bản ghi mang `kid` cũ; thu hồi mọi khóa Data Protection sau khi bọc lại → dữ liệu `FieldEncryption` vẫn đọc được.
- Test host: `Production` thiếu chứng thư token, chứng thư bảo vệ key ring, hoặc RSA < 3 072 bit → host dừng; không nạp chứng thư phát triển; chứng thư còn ≤ 30 ngày → `/health/ready` báo `Degraded`.
- Integration test OpenIddict: sau bước 1 QĐ 5, JWKS có hai khóa và token mới mang `kid` chứng thư cũ; sau bước 2 token mới mang `kid` chứng thư mới, token cũ vẫn xác minh được; thu hồi khẩn → token cũ bị từ chối.
- CI: gitleaks (BM-BI-01); job kiểm compose/Dockerfile không có `ENV`/`ARG` chứa bí mật (ADR-0018); test kiến trúc cấm `UseEphemeralDataProtectionProvider`, `ProtectKeysWithDpapi`, `IDataProtector` ngoài lớp bọc khóa dữ liệu và hạ tầng phiên/antiforgery.
- Review (đạt/không đạt): không `appsettings*.json` nào chứa khóa, chứng thư, mật khẩu; kiểm kê BM-MM-01 có đủ 7 dòng QĐ 1.
