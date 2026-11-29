# ADR-0012: Băm mật khẩu bằng PasswordHasher của Identity (PBKDF2-HMAC-SHA512), nâng lên 210 000 vòng lặp

## Trạng thái
Đề xuất — chờ chủ dự án duyệt (2026-11-29). Liên quan: ADR-0005, 0007; `lo-trinh.md` GD3-DINHDANH-01 mục 1, GD3-DINHDANH-02; `tu-dien-thuat-ngu.md` `MatKhauHash`, `LichSuMatKhau`, `Hash`; DT-TRON-05.

## Bối cảnh
- `PasswordHasher<TUser>` V3 mặc định .NET 10: PBKDF2-HMAC-SHA512, salt 128 bit, khóa 256 bit, **100 000 vòng**; tham số nằm trong chuỗi băm nên đổi số vòng không hỏng băm cũ.
- OWASP Password Storage (2026-11-29): ưu tiên Argon2id (≥ 19 MiB, 2 lần lặp, song song 1); PBKDF2-HMAC-SHA512 tối thiểu **210 000** vòng; bcrypt giới hạn 72 byte.
- Yêu cầu: mật khẩu tối đa ≥ 64 ký tự Unicode (GD3-DINHDANH-02 mục 1); ASVS 5.0 V11, V6; NTLV-CAM-12.
- `Konscious.Security.Cryptography.Argon2` 1.3.1 (2024-06-19, `MIT`) cách > 2 năm; .NET 10 không có Argon2.

## Phương án đã xét
- A — Mặc định 100 000 vòng: dưới ngưỡng OWASP.
- B — PasswordHasher V3, 210 000 vòng, cấu hình được (chọn): PBKDF2 theo NIST SP 800-132, Microsoft vá theo LTS, băm cũ tự nâng khi đăng nhập; kém Argon2id trước GPU/ASIC.
- C — Argon2id qua thư viện thứ ba: không còn bảo trì (NTLV-CAM-12), ≥ 19 MiB/lần băm nguy cơ cạn bộ nhớ.
- D — bcrypt: cắt sau 72 byte, trái yêu cầu ≥ 64 ký tự.
- Kết luận (NTLV-GP-03 mục 7): B thắng A ở an toàn, D ở đúng; Argon2id tốt hơn thuật toán nhưng thua ở bảo trì.

## Quyết định
1. Dùng `PasswordHasher<TaiKhoan>` của Identity, `PasswordHasherCompatibilityMode.IdentityV3` (PBKDF2-HMAC-SHA512, salt 128 bit, khóa 256 bit).
2. `IterationCount` mặc định **210 000**; cấu hình qua Options module DinhDanh; host **từ chối khởi động** khi giá trị < 210 000.
3. Băm cũ có số vòng thấp hơn được **băm lại khi đăng nhập thành công** (kết quả "đúng nhưng cần băm lại" của Identity); cấm ép đặt lại mật khẩu hàng loạt.
4. `LichSuMatKhau.MatKhauHash` dùng cùng hasher; so lịch sử bằng `VerifyHashedPassword`, không so sánh chuỗi băm.
5. Băm mật khẩu và chuỗi băm không bao giờ trả ra API hay ghi log.
6. Bí mật ngẫu nhiên entropy cao do hệ thống sinh (API key ≥ 256 bit) **không** dùng hasher mật khẩu; lưu `Hash` SHA-256, so khớp thời gian hằng (GD3-DINHDANH-08 mục 8, 10). Client secret OpenIddict dùng cơ chế băm của OpenIddict.
7. **Điều kiện quay lại Argon2id**: .NET có Argon2id, hoặc có thư viện giấy phép thuộc ADR-0007 QĐ 1 phát hành trong 12 tháng gần nhất và không lỗ hổng chưa vá — ADR mới thay ADR này; QĐ 3 cho phép chuyển dần.

## Hệ quả
- Tích cực: không thêm phụ thuộc mật mã; nâng số vòng chỉ là đổi cấu hình.
- Tiêu cực: đăng nhập/đổi mật khẩu tốn CPU ≈ 2,1 lần mặc định; kém Argon2id trước phần cứng chuyên dụng khi lộ CSDL.
- Rủi ro: DoS bằng nhiều yêu cầu đăng nhập → rate limiting theo IP và định danh (GD3-DINHDANH-02, GD3-DINHDANH-04), độ dài tối đa không nhỏ hơn 64; lộ CSDL → 210 000 vòng, chặn mật khẩu bị lộ (GD3-DINHDANH-02 mục 2), mã hóa sao lưu.
- Việc thêm: đo thời gian băm trên máy chủ tham chiếu ở giai đoạn 6, ghi vào tài liệu triển khai.
- Ma trận: ASVS 5.0 V11, V6; cấp độ 3 (bảo vệ thông tin xác thực khi lưu).

## Kiểm chứng
- Unit test: chuỗi băm là V3, PRF HMAC-SHA512, số vòng = giá trị cấu hình (mặc định 210 000).
- Test khởi động: `IterationCount` = 100 000 thì host dừng với lỗi cấu hình.
- Integration test: tài khoản seed băm 100 000 vòng đăng nhập thành công, sau đó `password_hash` mang 210 000 vòng.
- Integration test: dùng lại mật khẩu trong `LichSuMatKhau` bị từ chối.
- Reviewer tìm `PasswordHash`, `MatKhauHash` trong log template và DTO; đạt khi không có.

Ranh giới: chính sách mật khẩu, rate limiting, luồng đổi/đặt lại ở `bao-mat.md` BM-XT-*, BM-PH-* và GD3-DINHDANH-02.
