# ADR-0005: Máy chủ ủy quyền OpenIddict tự host cùng ASP.NET Core Identity

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0001, ADR-0002, ADR-0006, ADR-0007, ADR-0012, ADR-0020; `kien-truc-backend.md` ADR-BE-09, KTB-HOST-03, KTB-BFF-01; `lo-trinh.md` GD3-DINHDANH-01 → GD3-DINHDANH-09; `dat-ten.md` DT-API-07, DT-KHAC-10; câu hỏi mở CH-10, CH-16 |

## Bối cảnh

- Quyết định đã chốt: tự host OpenIddict + ASP.NET Core Identity; **không** dùng Keycloak, **không** dùng Duende. MFA bằng TOTP và passkey/WebAuthn (có sẵn trong Identity .NET 10), bắt buộc cho tài khoản quản trị. SSO LDAP/AD là tùy chọn mở rộng.
- Base cần: (1) đăng nhập tương tác cho người dùng qua BFF (ADR-0006); (2) xác thực tài khoản dịch vụ (client credentials hoặc API key); (3) thu hồi phiên tức thời; (4) nhật ký an ninh cho mọi sự kiện xác thực đi vào một nơi duy nhất (module NhatKy, ADR-0020); (5) giao diện tiếng Việt.
- Ràng buộc: ASVS 5.0 L2 chương V6 (Authentication), V7 (Session Management), V9 (Self-contained Tokens), V10 (OAuth and OIDC); cấp độ 3 yêu cầu xác thực đa yếu tố cho quản trị, khóa tài khoản sau nhiều lần sai, ghi nhật ký đăng nhập.
- Tra cứu ngày 2026-11-29 trên nuget.org: `OpenIddict.AspNetCore` 7.9.0, phát hành 2026-11-14, giấy phép `Apache-2.0`, hỗ trợ .NET 10.

## Các phương án

### Phương án A — OpenIddict tự host trong module DinhDanh, ASP.NET Core Identity làm kho tài khoản (chọn)
- Mô tả: OpenIddict server và validation chạy trong host Api, cấu hình trong `BaseAuth.Modules.DinhDanh.Infrastructure`; bảng OpenIddict và Identity nằm trong schema `dinh_danh`; giao diện đăng nhập/MFA là màn hình Angular của base.
- Ưu: một nguồn sự thật cho tài khoản, phiên, MFA và nhật ký; sự kiện xác thực đi qua outbox vào NhatKy cùng chuỗi băm (ADR-0020); giao diện tiếng Việt và luồng tùy biến (đổi mật khẩu bắt buộc, đồng ý xử lý dữ liệu cá nhân) không bị giới hạn bởi theme của sản phẩm khác; không thêm tiến trình/JVM phải gia cố; giấy phép Apache-2.0.
- Nhược: base tự chịu trách nhiệm cấu hình đúng một máy chủ ủy quyền — sai cấu hình là lỗ hổng nghiêm trọng; OpenIddict là framework (không phải sản phẩm hoàn chỉnh) nên luồng tương tác, quản lý client, xoay khóa do base viết; dự án do số ít người duy trì (rủi ro "bus factor"); không có giao diện quản trị dựng sẵn.

### Phương án B — Keycloak triển khai như dịch vụ riêng
- Mô tả: Keycloak (Apache-2.0) chạy container riêng với database riêng; Api là resource server; BFF là client.
- Ưu: sản phẩm trưởng thành, có chứng nhận OpenID, có sẵn giao diện quản trị, MFA, liên kết LDAP/AD, xoay khóa; cộng đồng lớn, được nhiều tổ chức kiểm thử bảo mật.
- Nhược: tài khoản nằm ở Keycloak còn hồ sơ, phân quyền, phạm vi dữ liệu nằm ở base — hai nguồn sự thật phải đồng bộ; sự kiện đăng nhập nằm trong kho sự kiện của Keycloak, phải xây cầu nối để đưa vào chuỗi nhật ký chống sửa đổi; thêm một dịch vụ Java và một database phải vá, sao lưu, gia cố ở mỗi đơn vị triển khai; giao diện tiếng Việt và luồng riêng phải viết bằng theme FreeMarker/SPI Java, ngoài ngăn xếp .NET/Angular của đội; trái quyết định đã chốt.

### Phương án C — Duende IdentityServer
- Mô tả: framework máy chủ ủy quyền .NET phổ biến nhất.
- Ưu: tài liệu và mẫu phong phú; có chứng nhận OpenID; tích hợp sẵn với Duende BFF.
- Nhược: giấy phép thương mại (bản miễn phí chỉ cho doanh nghiệp nhỏ), bị cấm (KTB-PT-02, ADR-0007); trái quyết định đã chốt.

### Phương án D — Chỉ ASP.NET Core Identity với endpoint API Identity (`MapIdentityApi`), không có OAuth/OIDC
- Mô tả: Identity phát bearer token riêng hoặc cookie; không có máy chủ ủy quyền chuẩn.
- Ưu: ít thành phần nhất; không có bảng OpenIddict; Identity do Microsoft duy trì theo vòng đời LTS.
- Nhược: token độc quyền không theo chuẩn OAuth 2.x/OIDC, không có PKCE, không có xoay vòng refresh token có phát hiện dùng lại, không có client credentials cho tài khoản dịch vụ; tích hợp hệ thống khác và SSO về sau phải làm lại; không đáp ứng chương V10 của ASVS khi có client bên ngoài.

## Đánh giá

| Tiêu chí | A — OpenIddict tự host | B — Keycloak | C — Duende | D — Chỉ Identity |
|---|---|---|---|---|
| 1. Đúng | Đạt; mọi luồng cần thiết có trong OpenIddict, luồng tương tác do base viết | Đạt; luồng tùy biến (đồng ý dữ liệu cá nhân, đổi mật khẩu bắt buộc theo chính sách của base) cần SPI | Đạt | Không đạt cho tài khoản dịch vụ và client chuẩn |
| 2. An toàn | Tốt nếu cấu hình đúng (rủi ro ở cấu hình, xem mục rủi ro); nhật ký thống nhất một chuỗi | Tốt về sản phẩm; kém về nhật ký phân tán và thêm bề mặt tấn công (dịch vụ, console quản trị, DB thứ hai) | Tốt | Trung bình: thiếu cơ chế chuẩn phát hiện dùng lại refresh token |
| 3. Nhất quán | Đúng quyết định đã chốt; nằm trong module DinhDanh theo ADR-0002 | Trái quyết định đã chốt | Trái quyết định đã chốt và ADR-0007 | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt: integration test trong cùng host với Testcontainers | Trung bình: cần container Keycloak trong test, cấu hình realm phải đồng bộ | Tốt | Tốt |
| 5. Bảo trì được | Trung bình: base giữ mã luồng tương tác; nâng OpenIddict theo major | Trung bình: mỗi đơn vị nâng Keycloak theo chu kỳ của Keycloak | Phụ thuộc giấy phép | Tốt nhưng phải tự làm lại khi cần OIDC |
| 6. Hiệu năng đủ dùng | Đủ | Đủ | Đủ | Đủ |
| 7. Công sức | Cao | Trung bình | Trung bình | Thấp |
| Giấy phép (SPDX) | `Apache-2.0` | `Apache-2.0` | Thương mại | `MIT` |
| Bảo trì | 7.9.0, 2026-11-14 (tra 2026-11-29) | Hoạt động | Hoạt động | Theo .NET 10 LTS |
| Hỗ trợ .NET 10 | Có | Không áp dụng (Java) | Có | Có |
| Lỗ hổng đã biết | Không có cảnh báo chưa vá trên nuget.org tại ngày tra cứu; kiểm lại bằng NuGetAudit ở GD2 | Không đánh giá (bị loại) | Không đánh giá (bị loại) | Không đánh giá (bị loại) |

## Quyết định

Chọn **phương án A**. A ngang B ở tiêu chí 1; thắng B ở tiêu chí 2 (một chuỗi nhật ký, ít bề mặt), 3 và 4; C và D bị loại ở tiêu chí 3 (và D ở tiêu chí 1). A thua B ở tiêu chí 7 — không được dùng làm lý do loại A.

1. **Vị trí:** OpenIddict server (`OpenIddict.AspNetCore`, `OpenIddict.EntityFrameworkCore`) và OpenIddict validation chạy trong host `BaseAuth.Api`, cấu hình trong `BaseAuth.Modules.DinhDanh.Infrastructure`; bảng OpenIddict và Identity nằm trong schema `dinh_danh` (ADR-0004). `TaiKhoan` kế thừa `IdentityUser<Guid>` (ADR-0003 QĐ 3).
2. **Luồng được bật:** authorization code + PKCE bắt buộc, chỉ phương thức `S256`, cho BFF là confidential client; refresh token xoay vòng, dùng lại refresh token đã đổi thì thu hồi toàn bộ authorization liên quan; client credentials cho tài khoản dịch vụ theo kết luận CH-10. **Tắt** implicit, resource owner password, device code; không chấp nhận `plain` PKCE.
3. **Thu hồi tức thời:** Api xác thực access token bằng OpenIddict validation cục bộ **có kiểm tra bản ghi authorization trong DB** cho mỗi request (không chỉ kiểm chữ ký và hạn), để khi một phiên đăng nhập bị thu hồi, access token đã cấp mất hiệu lực ngay ở request kế tiếp chứ không chờ hết hạn. Access token có thời hạn ngắn (mặc định 5 phút, `lo-trinh.md` GD3-DINHDANH-03). Cách gắn phiên đăng nhập với authorization của OpenIddict do quy tắc xác thực quy định.
4. **Không đưa quyền hạn vào token.** Token chỉ mang `sub`, `loai_chu_the`, `don_vi_id` (DT-KHAC-10); Api tự đánh giá quyền hạn qua port của PhanQuyen mỗi request, để thu hồi vai trò có hiệu lực ngay.
5. **Khóa ký và khóa mã hóa token** nạp từ chứng thư do đơn vị triển khai cấp; khóa phát triển của OpenIddict chỉ được bật khi `Development`. Có quy trình xoay khóa: công bố khóa cũ trong JWKS tới khi token cuối cùng ký bằng nó hết hạn.
6. **MFA:** dùng cơ chế TOTP authenticator và passkey/WebAuthn có sẵn của ASP.NET Core Identity .NET 10, không thêm thư viện WebAuthn bên thứ ba; `Otp.NET` chỉ được thêm khi gói việc chứng minh API của Identity không đáp ứng được yêu cầu chống dùng lại mã TOTP (ASVS V6), qua ADR bổ sung.
7. **Giao diện tương tác** (đăng nhập, MFA, đổi mật khẩu bắt buộc, đồng ý) là màn hình Angular của base, đi qua BFF trên cùng origin (ADR-0006 QĐ 4).
8. **LDAP/AD** là phần mở rộng tùy chọn của module DinhDanh (một nguồn xác thực ngoài, gói `GD3-DINHDANH-09`), không thuộc phạm vi bắt buộc của base; khi làm phải có ADR riêng.

## Hệ quả

### Tích cực
- Tài khoản, phiên, MFA, client, nhật ký an ninh nằm trong một module, một schema, một chuỗi nhật ký; ma trận cấp độ 3 trỏ tới một nơi.
- Không thêm dịch vụ chạy riêng cho xác thực; đơn vị triển khai vẫn chỉ vận hành `api`, `bff` (ADR-0002).
- Giao thức chuẩn OAuth 2.x/OIDC giữ khả năng thay máy chủ ủy quyền về sau mà BFF và client ngoài không phải đổi luồng.

### Tiêu cực
- Base phải viết và kiểm thử luồng tương tác, quản lý client, xoay khóa, dọn token hết hạn (gói GD3-DINHDANH-03 → GD3-DINHDANH-08).
- Mỗi request tới Api có thêm một truy vấn kiểm tra authorization (QĐ 3).
- Nâng major OpenIddict có thể đổi API cấu hình; phải đọc ghi chú nâng cấp và chạy lại toàn bộ test xác thực.

### Rủi ro còn lại và biện pháp giảm thiểu
- **Rủi ro 1 — cấu hình sai máy chủ ủy quyền** (bật nhầm luồng, redirect URI không khớp chính xác, chấp nhận PKCE `plain`, dùng khóa phát triển ở production). Biện pháp: bộ integration test ca âm bắt buộc (QĐ 2, `lo-trinh.md` GD3-DINHDANH-03 nghiệm thu riêng); test cấu hình chạy host ở môi trường `Production` và khẳng định khóa phát triển không được nạp; ở giai đoạn 6 chạy bộ kiểm thử tuân thủ OpenID (OpenID Foundation conformance suite, mã nguồn mở) với cấu hình base, lưu kết quả làm bằng chứng ma trận ASVS V10.
- **Rủi ro 2 — phụ thuộc vào dự án ít người duy trì.** Biện pháp: mọi tham chiếu OpenIddict chỉ nằm trong `BaseAuth.Modules.DinhDanh.Infrastructure` và host (test kiến trúc KTB-AT-08 cấm ở `Domain`); BFF và client chỉ dùng giao thức chuẩn; NuGetAudit trong CI; theo dõi thông báo bảo mật GitHub của dự án; nếu dự án ngừng bảo trì, phương án thay thế là ADR mới chọn sản phẩm khác mà không đổi BFF.
- **Rủi ro 3 — lộ khóa ký token.** Biện pháp: chứng thư do đơn vị triển khai cấp qua secret, không nằm trong image/repo; xoay khóa theo QĐ 5; sao lưu chứng thư tách biệt (`lo-trinh.md` gói sao lưu); dòng ma trận "quản lý khóa" ghi phần trách nhiệm của đơn vị triển khai.
- **Rủi ro 4 — tấn công dò mật khẩu và nhồi thông tin đăng nhập.** Biện pháp: rate limiting riêng cho endpoint đăng nhập, tạm khóa theo chính sách, thông báo lỗi chung (GD3-DINHDANH-04); băm mật khẩu theo ADR-0012.

### Việc phải làm thêm
- Tài liệu quy tắc xác thực (giai đoạn 1, nhóm khác): luồng chi tiết, liên kết phiên đăng nhập với authorization, endpoint tương tác, cookie.
- Kết luận CH-10 (client credentials hay API key cho tài khoản dịch vụ) và CH-16 (header API key).
- Gói giai đoạn 6: chạy conformance suite và lưu báo cáo.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V6 (Authentication), V7 (Session Management), V9 (Self-contained Tokens), V10 (OAuth and OIDC), V11 (Cryptography — quản lý khóa ký).
- Ma trận cấp độ 3: xác thực, xác thực đa yếu tố cho quản trị, khóa tài khoản, quản lý phiên, nhật ký đăng nhập.

## Kiểm chứng

- Tự động: integration test — authorization code không có PKCE bị từ chối; `code_challenge_method=plain` bị từ chối; code dùng hai lần bị từ chối và token đã cấp bị thu hồi; refresh token cũ dùng lại thì cả chuỗi bị thu hồi; redirect URI lệch một ký tự bị từ chối; grant `password` và `implicit` trả `unsupported_grant_type`/`unsupported_response_type`.
- Tự động: integration test thu hồi — thu hồi phiên đăng nhập rồi gọi Api bằng access token còn hạn của phiên đó nhận `401`.
- Tự động: test kiến trúc — chỉ `BaseAuth.Modules.DinhDanh.Infrastructure` và host tham chiếu `OpenIddict.*`; KTB-PT-02 cấm `Duende.*`.
- Tự động: test cấu hình — host khởi động ở `Production` không có chứng thư cấu hình thì dừng với lỗi, không rơi về khóa phát triển.
- Thủ công: giai đoạn 6, báo cáo conformance suite đính kèm ma trận ASVS; đạt khi không có kiểm tra nào ở trạng thái thất bại cho các luồng đã bật.

## Ranh giới với rules

ADR này quyết định **sản phẩm, vị trí, luồng được bật, cơ chế thu hồi, nguyên tắc token và khóa**. Luồng chi tiết, endpoint tương tác, thời hạn cụ thể, liên kết phiên đăng nhập, MFA và cookie nằm ở tài liệu quy tắc xác thực; endpoint chuẩn ở `dat-ten.md` DT-API-07; pipeline xác thực của Api ở `kien-truc-backend.md` KTB-HOST-03.
