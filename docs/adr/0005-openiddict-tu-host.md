# ADR-0005: Máy chủ ủy quyền OpenIddict tự host cùng ASP.NET Core Identity

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-29)
- Liên quan: ADR-0001, 0002, 0006, 0007, 0012, 0020; `kien-truc-backend.md` ADR-BE-09, KTB-HOST-03, KTB-BFF-01; `lo-trinh.md` GD3-DINHDANH-01 → 09; `dat-ten.md` DT-API-07, DT-KHAC-10; câu hỏi mở CH-10, CH-16

## Bối cảnh

- Đã chốt: tự host OpenIddict + ASP.NET Core Identity; **không** Keycloak, **không** Duende. MFA bằng TOTP và passkey/WebAuthn (có sẵn trong Identity .NET 10), bắt buộc cho tài khoản quản trị. SSO LDAP/AD là tùy chọn mở rộng.
- Cần: đăng nhập tương tác qua BFF (ADR-0006); xác thực tài khoản dịch vụ; thu hồi phiên tức thời; nhật ký an ninh vào một nơi (NhatKy, ADR-0020); giao diện tiếng Việt.
- Ràng buộc: ASVS 5.0 L2 V6, V7, V9, V10; cấp độ 3 yêu cầu MFA cho quản trị, khóa tài khoản sau nhiều lần sai, ghi nhật ký đăng nhập.
- nuget.org 2026-11-29: `OpenIddict.AspNetCore` 7.9.0 (2026-11-14), `Apache-2.0`, hỗ trợ .NET 10; không có cảnh báo chưa vá, kiểm lại bằng NuGetAudit ở GD2.

## Phương án đã xét

- A. OpenIddict tự host trong DinhDanh + Identity: chọn.
- B. Keycloak riêng: loại, hai nguồn sự thật, nhật ký phân tán, thêm dịch vụ Java + DB, trái quyết định đã chốt.
- C. Duende IdentityServer: loại, giấy phép thương mại (KTB-PT-02, ADR-0007).
- D. Chỉ Identity (`MapIdentityApi`), không OAuth/OIDC: loại, token độc quyền, không PKCE/xoay refresh token/client credentials, không đạt ASVS V10.

## Quyết định

Chọn **A**.

1. **Vị trí:** OpenIddict server (`OpenIddict.AspNetCore`, `OpenIddict.EntityFrameworkCore`) và validation chạy trong host `BaseAuth.Api`, cấu hình trong `BaseAuth.Modules.DinhDanh.Infrastructure`; bảng OpenIddict và Identity trong schema `dinh_danh` (ADR-0004). `TaiKhoan` kế thừa `IdentityUser<Guid>` (ADR-0003 QĐ 3).
2. **Luồng bật:** authorization code + PKCE bắt buộc, chỉ `S256`, cho BFF là confidential client; refresh token xoay vòng, dùng lại refresh token đã đổi thì thu hồi toàn bộ authorization liên quan; client credentials cho tài khoản dịch vụ theo kết luận CH-10. **Tắt** implicit, resource owner password, device code; không chấp nhận PKCE `plain`.
3. **Thu hồi tức thời:** Api xác thực access token bằng OpenIddict validation cục bộ **có kiểm tra bản ghi authorization trong DB** mỗi request (không chỉ chữ ký và hạn); thu hồi phiên thì access token đã cấp mất hiệu lực ở request kế tiếp. Access token ngắn hạn (mặc định 5 phút, GD3-DINHDANH-03). Cách gắn phiên đăng nhập với authorization do `bao-mat.md` BM-XT-*, BM-PH-* quy định.
4. **Không đưa quyền hạn vào token.** Token chỉ mang `sub`, `loai_chu_the`, `don_vi_id` (DT-KHAC-10); Api đánh giá quyền qua port của PhanQuyen mỗi request.
5. **Khóa ký và mã hóa token** nạp từ chứng thư do đơn vị triển khai cấp; khóa phát triển của OpenIddict chỉ bật khi `Development`. Có quy trình xoay khóa: công bố khóa cũ trong JWKS tới khi token cuối cùng ký bằng nó hết hạn.
6. **MFA:** dùng TOTP và passkey/WebAuthn có sẵn của Identity .NET 10, không thêm thư viện WebAuthn bên thứ ba; `Otp.NET` chỉ thêm khi chứng minh API Identity không đáp ứng chống dùng lại mã TOTP (ASVS V6), qua ADR bổ sung.
7. **Giao diện tương tác** (đăng nhập, MFA, đổi mật khẩu bắt buộc, đồng ý) là màn hình Angular của base, qua BFF cùng origin (ADR-0006 QĐ 4).
8. **LDAP/AD** là mở rộng tùy chọn của DinhDanh (`GD3-DINHDANH-09`), không bắt buộc; khi làm phải có ADR riêng.

## Hệ quả

- Tài khoản, phiên, MFA, client, nhật ký an ninh trong một module, một schema, một chuỗi nhật ký; đơn vị triển khai vẫn chỉ vận hành `api`, `bff` (ADR-0002).
- Base tự viết luồng tương tác, quản lý client, xoay khóa, dọn token hết hạn (GD3-DINHDANH-03 → 08); mỗi request thêm một truy vấn kiểm tra authorization; nâng major OpenIddict phải chạy lại toàn bộ test xác thực.
- Rủi ro 1, cấu hình sai (bật nhầm luồng, redirect URI không khớp chính xác, PKCE `plain`, khóa phát triển ở production): integration test ca âm bắt buộc (nghiệm thu riêng GD3-DINHDANH-03); test host `Production` khẳng định khóa phát triển không nạp; giai đoạn 6 chạy OpenID Foundation conformance suite, lưu kết quả làm bằng chứng ASVS V10.
- Rủi ro 2, dự án ít người duy trì: tham chiếu `OpenIddict.*` chỉ ở `BaseAuth.Modules.DinhDanh.Infrastructure` và host (KTB-AT-08 cấm ở `Domain`); BFF/client chỉ dùng giao thức chuẩn; NuGetAudit trong CI; theo dõi thông báo bảo mật GitHub; ngừng bảo trì thì ADR mới chọn sản phẩm khác mà không đổi BFF.
- Rủi ro 3, lộ khóa ký: chứng thư cấp qua secret, không nằm trong image/repo; xoay khóa theo QĐ 5; sao lưu chứng thư tách biệt; ma trận "quản lý khóa" ghi phần của đơn vị triển khai.
- Rủi ro 4, dò mật khẩu/nhồi thông tin đăng nhập: rate limiting riêng cho endpoint đăng nhập, tạm khóa theo chính sách, thông báo lỗi chung (GD3-DINHDANH-04); băm mật khẩu theo ADR-0012.
- Việc thêm: `bao-mat.md` BM-XT-*, BM-PH-* (luồng chi tiết, liên kết phiên với authorization, endpoint tương tác, cookie); kết luận CH-10, CH-16; gói giai đoạn 6 chạy conformance suite và lưu báo cáo.
- Ma trận: ASVS 5.0 V6, V7, V9, V10, V11 (khóa ký); cấp độ 3 xác thực, MFA quản trị, khóa tài khoản, quản lý phiên, nhật ký đăng nhập.

## Kiểm chứng

- Tự động: integration test — authorization code không PKCE bị từ chối; `code_challenge_method=plain` bị từ chối; code dùng hai lần bị từ chối và token đã cấp bị thu hồi; refresh token cũ dùng lại thì cả chuỗi bị thu hồi; redirect URI lệch một ký tự bị từ chối; grant `password` và `implicit` trả `unsupported_grant_type`/`unsupported_response_type`.
- Tự động: thu hồi phiên đăng nhập rồi gọi Api bằng access token còn hạn của phiên đó nhận `401`.
- Tự động: test kiến trúc — chỉ `BaseAuth.Modules.DinhDanh.Infrastructure` và host tham chiếu `OpenIddict.*`; KTB-PT-02 cấm `Duende.*`.
- Tự động: host khởi động ở `Production` không có chứng thư cấu hình thì dừng với lỗi, không rơi về khóa phát triển.
- Thủ công: giai đoạn 6, báo cáo conformance suite đính kèm ma trận ASVS; đạt khi không kiểm tra nào thất bại cho các luồng đã bật.

## Ranh giới với rules

ADR quyết định sản phẩm, vị trí, luồng bật, cơ chế thu hồi, nguyên tắc token và khóa; luồng chi tiết, thời hạn, MFA, cookie ở `bao-mat.md` BM-XT-*, BM-PH-*; endpoint chuẩn ở `dat-ten.md` DT-API-07; pipeline xác thực ở `kien-truc-backend.md` KTB-HOST-03.
