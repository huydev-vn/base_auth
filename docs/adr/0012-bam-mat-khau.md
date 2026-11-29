# ADR-0012: Băm mật khẩu bằng PasswordHasher của ASP.NET Core Identity (PBKDF2-HMAC-SHA512) với số vòng lặp nâng lên 210 000

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0005, ADR-0007; `lo-trinh.md` GD3-DINHDANH-01 mục 1, GD3-DINHDANH-02; `tu-dien-thuat-ngu.md` `MatKhauHash`, `LichSuMatKhau`, `Hash`; `dat-ten.md` DT-TRON-05 |

## Bối cảnh

- Quyết định đã chốt: ASP.NET Core Identity là kho tài khoản (ADR-0005). Identity có `PasswordHasher<TUser>`; định dạng V3 mặc định ở .NET 10: PBKDF2 với HMAC-SHA512, salt 128 bit, khóa dẫn xuất 256 bit, **100 000 vòng lặp**, các tham số được ghi trong chính chuỗi băm nên đổi số vòng không làm hỏng băm cũ.
- Khuyến nghị hiện hành của OWASP Password Storage Cheat Sheet (tra 2026-11-29): Argon2id (tối thiểu 19 MiB bộ nhớ, 2 lần lặp, song song 1) là lựa chọn ưu tiên; khi dùng PBKDF2-HMAC-SHA512 thì tối thiểu **210 000** vòng lặp; bcrypt cost ≥ 10 với giới hạn đầu vào 72 byte.
- Yêu cầu từ gói việc: độ dài mật khẩu tối đa ít nhất 64 ký tự, chấp nhận mọi ký tự Unicode in được (GD3-DINHDANH-02 mục 1); băm cũng dùng cho `LichSuMatKhau` để chặn dùng lại.
- Ràng buộc: ASVS 5.0 V11 (Cryptography — băm mật khẩu bằng thuật toán chậm được phê duyệt) và V6; cấp độ 3 yêu cầu bảo vệ thông tin xác thực khi lưu trữ; giấy phép và tình trạng bảo trì theo ADR-0007 và NTLV-CAM-12 ("còn được bảo trì").
- Tra cứu 2026-11-29: `Konscious.Security.Cryptography.Argon2` 1.3.1 (2024-06-19, `MIT`) — bản ổn định gần nhất cách ngày tra cứu hơn 2 năm; thư viện lớp cơ sở .NET 10 không có Argon2.

## Các phương án

### Phương án A — Giữ mặc định của Identity (PBKDF2-HMAC-SHA512, 100 000 vòng)
- Ưu: không cấu hình gì; do Microsoft duy trì theo vòng đời .NET 10 LTS.
- Nhược: thấp hơn ngưỡng tối thiểu của OWASP cho PBKDF2-HMAC-SHA512 (210 000); không đạt yêu cầu "theo khuyến nghị hiện hành" của gói GD3-DINHDANH-01.

### Phương án B — PasswordHasher của Identity, định dạng V3, số vòng lặp nâng lên 210 000 (cấu hình được, không thấp hơn) (chọn)
- Ưu: thuật toán PBKDF2 được NIST SP 800-132 phê duyệt; cài đặt nằm trong framework do Microsoft vá theo LTS; đạt ngưỡng OWASP; băm cũ tự nâng cấp khi người dùng đăng nhập thành công (Identity trả kết quả "đúng nhưng cần băm lại" khi số vòng trong chuỗi thấp hơn cấu hình); không thêm phụ thuộc.
- Nhược: PBKDF2 không tốn bộ nhớ nên kẻ tấn công dùng GPU/ASIC có lợi thế hơn so với Argon2id; mỗi lần băm tốn CPU đáng kể (vài chục tới vài trăm mili giây tùy máy).

### Phương án C — Argon2id qua thư viện bên thứ ba, viết `IPasswordHasher<TaiKhoan>` tùy biến
- Ưu: thuật toán được OWASP ưu tiên; tốn bộ nhớ nên chống tấn công bằng phần cứng chuyên dụng tốt hơn.
- Nhược: thư viện .NET quản lý Argon2 có giấy phép phù hợp (`Konscious.Security.Cryptography.Argon2`) không có bản phát hành từ 2024-06, không đạt điều kiện "còn được bảo trì" (NTLV-CAM-12); mã mật mã tự tích hợp (định dạng chuỗi băm, nâng cấp từ băm cũ, so sánh thời gian hằng) là bề mặt lỗi mới; mỗi lần băm cần ≥ 19 MiB bộ nhớ — đăng nhập đồng thời số lượng lớn có thể làm cạn bộ nhớ container nếu không giới hạn song song.

### Phương án D — bcrypt (`BCrypt.Net-Next`)
- Ưu: phổ biến, có thư viện `MIT`, chi phí điều chỉnh bằng cost.
- Nhược: chỉ dùng 72 byte đầu của mật khẩu — mật khẩu 64 ký tự Unicode (tiếng Việt có dấu chiếm 2–3 byte UTF-8 mỗi ký tự) bị cắt im lặng, trái yêu cầu độ dài tối đa ≥ 64 ký tự; phải thêm bước tiền băm làm phức tạp định dạng.

## Đánh giá

| Tiêu chí | A — Mặc định 100 000 | B — PBKDF2 210 000 | C — Argon2id | D — bcrypt |
|---|---|---|---|---|
| 1. Đúng | Đạt chức năng | Đạt | Đạt | Không đạt với mật khẩu dài > 72 byte |
| 2. An toàn | Kém: dưới ngưỡng OWASP | Tốt: đạt ngưỡng OWASP, cài đặt của framework | Tốt nhất về thuật toán; kém về rủi ro thư viện ít bảo trì và DoS bộ nhớ | Trung bình |
| 3. Nhất quán | Tốt | Tốt: dùng `IPasswordHasher` của Identity như ADR-0005 | Trung bình: hasher tùy biến | Trung bình |
| 4. Kiểm chứng được | Tốt | Tốt: số vòng đọc được từ chuỗi băm | Tốt | Tốt |
| 5. Bảo trì được | Tốt | Tốt: không phụ thuộc thêm | Kém: thư viện không bảo trì | Trung bình |
| 6. Hiệu năng đủ dùng | Tốt | Đủ: kèm rate limiting đăng nhập | Đủ nếu giới hạn song song | Đủ |
| 7. Công sức | Thấp | Thấp | Trung bình | Trung bình |
| Giấy phép (SPDX) | `MIT` (ASP.NET Core) | `MIT` | `MIT` | `MIT` |
| Bảo trì | Theo .NET 10 LTS | Theo .NET 10 LTS | 1.3.1, 2024-06-19 (tra 2026-11-29) | Không đánh giá (bị loại ở tiêu chí 1) |
| Hỗ trợ .NET 10 | Có | Có | Có (netstandard) | Có |
| Lỗ hổng đã biết | Không | Không | Không có cảnh báo tại ngày tra cứu | Không đánh giá |

## Quyết định

Chọn **phương án B**. Đây là trường hợp NTLV-GP-03 mục 7: về thuật toán thuần túy, Argon2id (C) tốt hơn ở tiêu chí 2, nhưng ràng buộc bên ngoài — không có thư viện Argon2 có giấy phép phù hợp còn được bảo trì và thư viện lớp cơ sở .NET 10 không cung cấp Argon2 — làm C thua ở tiêu chí 5 và tạo rủi ro an toàn mới ở tiêu chí 2. B thắng A ở tiêu chí 2; thắng D ở tiêu chí 1.

1. Dùng `PasswordHasher<TaiKhoan>` của ASP.NET Core Identity, `PasswordHasherCompatibilityMode.IdentityV3` (PBKDF2-HMAC-SHA512, salt 128 bit, khóa 256 bit).
2. `IterationCount` mặc định **210 000**; cấu hình được qua Options của module DinhDanh; host **từ chối khởi động** khi giá trị cấu hình nhỏ hơn 210 000.
3. Băm cũ có số vòng thấp hơn được **băm lại khi đăng nhập thành công** (dùng kết quả "đúng nhưng cần băm lại" của Identity); không ép đặt lại mật khẩu hàng loạt.
4. `LichSuMatKhau.MatKhauHash` dùng cùng hasher; so khớp mật khẩu mới với lịch sử bằng `VerifyHashedPassword`, không so sánh chuỗi băm.
5. Băm mật khẩu và chuỗi băm không bao giờ trả ra API hay ghi log (từ điển `MatKhauHash`).
6. Bí mật ngẫu nhiên entropy cao do hệ thống sinh (API key ≥ 256 bit) **không** dùng hasher mật khẩu; lưu `Hash` SHA-256 và so khớp thời gian hằng (`lo-trinh.md` GD3-DINHDANH-08 mục 8, 10). Client secret của OpenIddict dùng cơ chế băm của OpenIddict.
7. **Điều kiện quay lại Argon2id**: khi thư viện lớp cơ sở .NET cung cấp Argon2id, hoặc có thư viện giấy phép thuộc ADR-0007 QĐ 1 phát hành trong 12 tháng gần nhất và không có lỗ hổng chưa vá — viết ADR mới thay thế ADR này; QĐ 3 cho phép chuyển dần qua băm lại khi đăng nhập.

## Hệ quả

### Tích cực
- Không thêm phụ thuộc mật mã; vá lỗi theo .NET 10 LTS.
- Nâng số vòng về sau chỉ là đổi cấu hình; băm cũ nâng dần.

### Tiêu cực
- Mỗi lần đăng nhập/đổi mật khẩu tốn CPU nhiều hơn mặc định khoảng 2,1 lần.
- Kém hơn Argon2id trước tấn công bằng phần cứng chuyên dụng khi CSDL bị lộ.

### Rủi ro còn lại và biện pháp giảm thiểu
- Tấn công từ chối dịch vụ bằng cách gửi nhiều yêu cầu đăng nhập (mỗi yêu cầu tốn CPU băm): rate limiting theo IP và theo định danh nhập vào cho endpoint đăng nhập và quên mật khẩu (GD3-DINHDANH-02, GD3-DINHDANH-04); độ dài mật khẩu tối đa giới hạn trên (giá trị cụ thể do quy tắc xác thực chốt, không nhỏ hơn 64).
- CSDL bị lộ: số vòng 210 000, danh sách mật khẩu bị lộ bị chặn khi đặt (GD3-DINHDANH-02 mục 2), tạm khóa không giúp được khi tấn công ngoại tuyến — chấp nhận; mã hóa sao lưu là trách nhiệm theo gói sao lưu.

### Việc phải làm thêm
- Đo thời gian băm trên cấu hình máy chủ tham chiếu ở giai đoạn 6 và ghi vào tài liệu triển khai cùng khuyến nghị số vòng cho máy mạnh hơn.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V11 (Cryptography — lưu trữ mật khẩu), V6 (Authentication — chính sách mật khẩu).
- Ma trận cấp độ 3: bảo vệ thông tin xác thực khi lưu trữ.

## Kiểm chứng

- Tự động: unit test — chuỗi băm sinh ra giải mã định dạng V3 có PRF HMAC-SHA512 và số vòng = giá trị cấu hình (mặc định 210 000).
- Tự động: test khởi động host với `IterationCount` = 100 000 thì dừng với lỗi cấu hình.
- Tự động: integration test — tài khoản seed với băm 100 000 vòng đăng nhập thành công, sau đó `password_hash` trong DB mang số vòng 210 000.
- Tự động: integration test — dùng lại mật khẩu trong `LichSuMatKhau` bị từ chối.
- Thủ công: reviewer tìm `PasswordHash`, `MatKhauHash` trong log template và DTO; đạt khi không có.

## Ranh giới với rules

ADR này quyết định **thuật toán, tham số tối thiểu và điều kiện thay thế**. Chính sách mật khẩu (độ dài, độ phức tạp, lịch sử, hết hạn), rate limiting, luồng đổi/đặt lại mật khẩu nằm ở quy tắc xác thực và gói GD3-DINHDANH-02.
