# ADR-0006: BFF tự viết bằng YARP, cookie HttpOnly/Secure/SameSite=Strict, token chỉ ở máy chủ

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0005, ADR-0007, ADR-0018; `kien-truc-backend.md` ADR-BE-09, KTB-BFF-01, KTB-BFF-04; `dat-ten.md` DT-API-06, DT-API-07, DT-KHAC-11; `api.md` (CSRF, correlation id) |

## Bối cảnh

- Quyết định đã chốt: BFF tự viết bằng YARP + cookie HttpOnly/Secure/SameSite=Strict — token **không bao giờ** nằm trong trình duyệt; không dùng Duende.
- Frontend Angular là SPA. Nếu SPA giữ access/refresh token, một lỗ hổng XSS bất kỳ (kể cả từ thư viện bên thứ ba) cho phép kẻ tấn công lấy token và dùng ngoài trình duyệt. Tài liệu thực hành tốt của IETF cho ứng dụng OAuth chạy trên trình duyệt (draft "OAuth 2.0 for Browser-Based Applications") xếp mẫu BFF là mẫu an toàn nhất.
- Ràng buộc: ASVS 5.0 V3 (Web Frontend Security), V7 (Session Management), V10 (OAuth and OIDC — client phía máy chủ là confidential client); cấp độ 3 yêu cầu chống chiếm phiên.
- Tra cứu 2026-11-29: `Yarp.ReverseProxy` 2.3.0 (2025-02-27), `MIT`, do Microsoft duy trì, chạy trên .NET 10.

## Các phương án

### Phương án A — SPA giữ token (authorization code + PKCE trong trình duyệt)
- Mô tả: Angular dùng thư viện OIDC phía trình duyệt, giữ access token trong bộ nhớ, refresh token xoay vòng.
- Ưu: không có host BFF; Api nhận bearer token trực tiếp; luồng chuẩn, nhiều thư viện.
- Nhược: token đọc được bằng JavaScript — XSS lấy được token; refresh token trong trình duyệt là public client, không có client secret; trái quyết định đã chốt.

### Phương án B — Duende BFF
- Mô tả: thư viện BFF của Duende trên ASP.NET Core.
- Ưu: trưởng thành, xử lý sẵn quản lý token, chống CSRF bằng header, đăng xuất phía sau (back-channel logout).
- Nhược: giấy phép thương mại, bị cấm (KTB-PT-02, ADR-0007); trái quyết định đã chốt.

### Phương án C — BFF tự viết: host ASP.NET Core riêng dùng handler OpenID Connect của Microsoft + YARP (chọn)
- Mô tả: host `BaseAuth.Bff` là confidential client của OpenIddict; giữ token trong kho ticket phía máy chủ (Redis); trình duyệt chỉ có cookie phiên; YARP chuyển `/api/**`, `/hubs/**` tới Api kèm access token.
- Ưu: token không rời máy chủ; mọi thành phần là gói Microsoft giấy phép MIT; kiểm soát hoàn toàn chống CSRF, CSP nonce, header; một origin duy nhất cho trình duyệt.
- Nhược: base tự viết phần quản lý token (làm mới, thu hồi khi đăng xuất), chống CSRF, chuyển tiếp WebSocket; thêm một tiến trình và một bước nhảy mạng.

### Phương án D — Không dùng OIDC cho trình duyệt: Api tự cấp cookie Identity, SPA gọi thẳng Api cùng origin
- Mô tả: Api phục vụ tệp tĩnh và dùng cookie xác thực của Identity; OpenIddict chỉ cho tài khoản dịch vụ.
- Ưu: không có host BFF, không có token cho người dùng, ít bước nhảy nhất.
- Nhược: Api phải đồng thời xử lý cookie (chống CSRF trên mọi endpoint) và bearer token (tài khoản dịch vụ), hai mô hình xác thực trên một pipeline; mất ranh giới "Api chỉ nhận token"; người dùng không đi qua máy chủ ủy quyền nên SSO/client khác về sau phải làm lại; trái quyết định đã chốt (BFF bằng YARP).

## Đánh giá

| Tiêu chí | A — Token trong SPA | B — Duende BFF | C — BFF tự viết YARP | D — Cookie trực tiếp ở Api |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt | Đạt cho người dùng |
| 2. An toàn | Kém: XSS lấy được token | Tốt | Tốt: token chỉ ở máy chủ, cookie `__Host-` HttpOnly/Secure/SameSite=Strict, CSRF hai lớp | Trung bình: hai mô hình xác thực trên một pipeline tăng khả năng cấu hình sai |
| 3. Nhất quán | Trái quyết định đã chốt | Trái quyết định đã chốt, trái ADR-0007 | Đúng quyết định đã chốt, ADR-BE-09 | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt | Tốt | Tốt: `BaseAuth.Bff.IntegrationTests` với WireMock.Net làm Api giả | Tốt |
| 5. Bảo trì được | Tốt | Phụ thuộc giấy phép | Trung bình: base giữ mã quản lý token | Kém khi thêm client |
| 6. Hiệu năng đủ dùng | Tốt nhất | Đủ | Đủ: thêm một bước nhảy trong mạng nội bộ | Tốt |
| 7. Công sức | Thấp | Thấp | Cao | Thấp |
| Giấy phép (SPDX) | Tùy thư viện | Thương mại | `MIT` (YARP, ASP.NET Core) | `MIT` |
| Bảo trì / .NET 10 / lỗ hổng | Không đánh giá | Không đánh giá | YARP 2.3.0 (2025-02-27, tra 2026-11-29), hỗ trợ .NET 10, kiểm bằng NuGetAudit | Không đánh giá |

## Quyết định

Chọn **phương án C**. C thắng A ở tiêu chí 2 và 3; thắng D ở tiêu chí 2, 3, 5; B bị loại ở tiêu chí 3 và giấy phép. C thua A, B, D ở tiêu chí 7 — không phải lý do.

1. **Host riêng** `BaseAuth.Bff` (dự án mới: `<TenDuAn>.Bff`) là **điểm vào duy nhất của trình duyệt**; không tham chiếu module, không truy cập PostgreSQL (KTB-BFF-01).
2. **Token chỉ ở máy chủ**: BFF là confidential client của OpenIddict (ADR-0005), luồng authorization code + PKCE `S256`; access token và refresh token lưu trong kho ticket phía máy chủ trên Redis; cookie trình duyệt chỉ chứa khóa tham chiếu ticket đã được Data Protection bảo vệ. Không có endpoint nào của BFF trả token cho trình duyệt.
3. **Cookie phiên** `__Host-<maduan>-bff`: `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`, không có `Domain` (DT-KHAC-11).
4. **Một origin**: trình duyệt chỉ làm việc với origin của BFF. Các endpoint tương tác của máy chủ ủy quyền mà trình duyệt phải điều hướng tới (`/connect/authorize`, `/connect/logout`) được BFF phục vụ trên cùng origin qua YARP, để mọi cookie đều là cookie cùng site và `SameSite=Strict` không làm mất phiên sau khi quay về từ bước đăng nhập. Endpoint `/connect/token`, `/connect/revoke`, `/connect/introspect` **không** được lộ cho trình duyệt; BFF gọi chúng qua mạng nội bộ. Danh sách route và cookie được phép đi qua mỗi route do quy tắc xác thực quy định (xem việc phải làm thêm).
5. **Chống CSRF hai lớp**: `SameSite=Strict` và header `X-CSRF-TOKEN` khớp cookie `__Host-<maduan>-csrf` cho mọi request không an toàn tới `/api/` và `/bff/logout` (DT-API-06, KTB-BFF-01).
6. **Chuyển tiếp**: YARP cấu hình trong mã; gắn `Authorization: Bearer` lấy từ ticket, làm mới token khi gần hết hạn; xóa header `Cookie` trước khi tới Api; `/api/**` không có phiên trả `401` (không redirect).
7. **Đăng xuất**: BFF thu hồi refresh token tại máy chủ ủy quyền, kết thúc phiên ở OpenIddict, xóa ticket trong Redis và xóa cookie.
8. **Khóa Data Protection** của BFF lưu trong Redis và được mã hóa khi lưu bằng chứng thư do đơn vị triển khai cấp; nằm trong danh sách sao lưu.
9. **Phục vụ frontend**: BFF phục vụ tệp tĩnh Angular, chèn CSP nonce vào `index.html` mỗi request (không có image riêng cho frontend, KTB-BFF-04).

## Hệ quả

### Tích cực
- XSS không lấy được token để dùng ngoài trình duyệt; phạm vi thiệt hại của XSS giảm xuống "thực hiện thao tác trong phiên khi người dùng đang mở trang", tiếp tục được CSP nonce và Trusted Types hạn chế.
- Api chỉ có một mô hình xác thực: bearer token (người dùng qua BFF, tài khoản dịch vụ trực tiếp).
- Không có CORS: trình duyệt chỉ thấy một origin.

### Tiêu cực
- Thêm một host phải build, triển khai, giám sát; thêm phụ thuộc Redis cho phiên (Redis không sẵn sàng thì không đăng nhập được).
- Base tự viết và tự chịu trách nhiệm quản lý token và chống CSRF.
- SignalR đi qua YARP bằng WebSocket: phải kiểm thử riêng việc làm mới token với kết nối dài.

### Rủi ro còn lại và biện pháp giảm thiểu
- Lỗi trong mã quản lý token (làm mới đồng thời gây dùng lại refresh token và bị thu hồi chuỗi): làm mới tuần tự theo phiên (khóa theo khóa ticket), integration test hai request đồng thời khi token gần hết hạn.
- Mất Redis làm mất mọi phiên: chấp nhận (người dùng đăng nhập lại); cấu hình Redis bền vững là trách nhiệm đơn vị triển khai, ghi trong ma trận.
- Cấu hình route lộ nhầm endpoint `/connect/token`: test tích hợp BFF khẳng định các route đó trả `404` từ phía trình duyệt.

### Việc phải làm thêm
- Quy tắc xác thực phải đặc tả route `/connect/authorize`, `/connect/logout` đi qua BFF và cookie nào được chuyển tiếp trên các route đó; đồng thời cập nhật KTB-BFF-01 (hiện chỉ liệt kê `/api/**`, `/hubs/**`) — ghi ở câu hỏi mở của gói ADR.
- Khóa cấu hình cấp 1 cho host Bff (`kien-truc-backend.md` mục 16 dòng 11).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V3 (Web Frontend Security: thuộc tính cookie, CSRF), V7 (Session Management), V10 (OAuth client là confidential client, token không lộ cho user agent).
- Ma trận cấp độ 3: quản lý phiên, chống chiếm phiên, bảo vệ thông tin xác thực khi truyền.

## Kiểm chứng

- Tự động (`BaseAuth.Bff.IntegrationTests`): request `/api/…` không phiên → `401`; `POST /api/…` thiếu hoặc sai `X-CSRF-TOKEN` → `403` và Api giả (WireMock.Net) không nhận request; request hợp lệ tới Api giả có `Authorization: Bearer` và không có `Cookie`; cookie phiên có đủ `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`, không `Domain`, tên đúng DT-KHAC-11; `index.html` có nonce khác nhau ở hai request liên tiếp và trùng nonce trong header CSP.
- Tự động: quét mọi phản hồi của BFF trong bộ test (thân và header) không chứa chuỗi access token/refresh token đã cấp trong test.
- Tự động: `/connect/token`, `/connect/revoke`, `/connect/introspect` gọi qua origin BFF trả `404`.
- Tự động: KTB-AT-27 — `BaseAuth.Bff` không tham chiếu `BaseAuth.Modules.*`, EF Core, Npgsql; không tham chiếu `Duende.*`.

## Ranh giới với rules

ADR này quyết định **mẫu BFF, nơi giữ token, thuộc tính cookie, nguyên tắc một origin và chống CSRF hai lớp**. Phạm vi host, gói, route, kiểm chứng chi tiết ở `kien-truc-backend.md` KTB-BFF-01, KTB-BFF-04; tên cookie/header ở `dat-ten.md` DT-KHAC-11, DT-API-06; luồng OIDC chi tiết, thời hạn phiên và làm mới token ở quy tắc xác thực; CSP và Trusted Types ở quy tắc kiến trúc frontend.
