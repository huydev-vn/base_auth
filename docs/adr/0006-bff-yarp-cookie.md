# ADR-0006: BFF tự viết bằng YARP, cookie HttpOnly/Secure/SameSite=Strict, token chỉ ở máy chủ

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-29)
- Liên quan: ADR-0002, 0005, 0007, 0018; `kien-truc-backend.md` ADR-BE-09, KTB-BFF-01, KTB-BFF-04; `dat-ten.md` DT-API-06, DT-API-07, DT-KHAC-11; `api.md` (CSRF, correlation id)

## Bối cảnh

- Đã chốt: BFF tự viết bằng YARP + cookie HttpOnly/Secure/SameSite=Strict; token **không bao giờ** nằm trong trình duyệt; không dùng Duende.
- Ràng buộc: ASVS 5.0 V3, V7, V10 (client phía máy chủ là confidential client); cấp độ 3 yêu cầu chống chiếm phiên.
- `Yarp.ReverseProxy` 2.3.0 (2025-02-27, tra 2026-11-29), `MIT`, Microsoft duy trì, chạy .NET 10; kiểm bằng NuGetAudit.

## Phương án đã xét

- A. SPA giữ token (code + PKCE trong trình duyệt): loại, XSS lấy được token, public client.
- B. Duende BFF: loại, giấy phép thương mại (KTB-PT-02, ADR-0007).
- C. BFF tự viết: OpenID Connect handler của Microsoft + YARP: chọn.
- D. Api tự cấp cookie Identity, SPA gọi thẳng Api: loại, hai mô hình xác thực trên một pipeline, mất ranh giới "Api chỉ nhận token", trái quyết định đã chốt.

## Quyết định

Chọn **C**.

1. **Host riêng** `BaseAuth.Bff` (dự án mới: `<TenDuAn>.Bff`) là **điểm vào duy nhất của trình duyệt**; không tham chiếu module, không truy cập PostgreSQL (KTB-BFF-01).
2. **Token chỉ ở máy chủ**: BFF là confidential client của OpenIddict (ADR-0005), authorization code + PKCE `S256`; access/refresh token lưu trong kho ticket phía máy chủ trên Valkey; cookie chỉ chứa khóa tham chiếu ticket đã được Data Protection bảo vệ. Không endpoint nào của BFF trả token cho trình duyệt.
3. **Cookie phiên** `__Host-<maduan>-bff`: `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`, không có `Domain` (DT-KHAC-11).
4. **Một origin**: trình duyệt chỉ làm việc với origin của BFF. Endpoint tương tác trình duyệt phải điều hướng tới (`/connect/authorize`, `/connect/logout`) do BFF phục vụ cùng origin qua YARP. `/connect/token`, `/connect/revoke`, `/connect/introspect` **không** lộ cho trình duyệt; BFF gọi qua mạng nội bộ. Danh sách route và cookie được phép đi qua mỗi route do `bao-mat.md` BM-XT-*, BM-PH-* quy định.
5. **Chống CSRF hai lớp**: `SameSite=Strict` và header `X-CSRF-TOKEN` khớp cookie `__Host-<maduan>-csrf` cho mọi request không an toàn tới `/api/` và `/bff/logout` (DT-API-06, KTB-BFF-01).
6. **Chuyển tiếp**: YARP cấu hình trong mã; gắn `Authorization: Bearer` từ ticket, làm mới token khi gần hết hạn; xóa header `Cookie` trước khi tới Api; `/api/**` không có phiên trả `401` (không redirect).
7. **Đăng xuất**: BFF thu hồi refresh token tại máy chủ ủy quyền, kết thúc phiên ở OpenIddict, xóa ticket trong Valkey và xóa cookie.
8. **Khóa Data Protection** của BFF lưu trong Valkey, mã hóa khi lưu bằng chứng thư do đơn vị triển khai cấp; nằm trong danh sách sao lưu.
9. **Phục vụ frontend**: BFF phục vụ tệp tĩnh Angular, chèn CSP nonce vào `index.html` mỗi request (không có image riêng cho frontend, KTB-BFF-04).

## Hệ quả

- XSS không lấy được token dùng ngoài trình duyệt; thiệt hại còn "thao tác trong phiên đang mở", tiếp tục bị CSP nonce và Trusted Types hạn chế.
- Api chỉ một mô hình xác thực: bearer token. Không có CORS.
- Thêm một host và phụ thuộc Valkey cho phiên (Valkey không sẵn sàng thì không đăng nhập được); base tự chịu trách nhiệm quản lý token và chống CSRF; SignalR qua YARP bằng WebSocket phải kiểm thử riêng làm mới token với kết nối dài.
- Làm mới đồng thời gây dùng lại refresh token và thu hồi chuỗi: làm mới tuần tự theo phiên (khóa theo khóa ticket); integration test hai request đồng thời khi token gần hết hạn.
- Mất Valkey mất mọi phiên: chấp nhận; Valkey bền vững là trách nhiệm đơn vị triển khai, ghi trong ma trận.
- Route lộ nhầm `/connect/token`: test tích hợp BFF khẳng định `404` từ phía trình duyệt.
- Việc thêm: `bao-mat.md` BM-XT-*, BM-PH-* đặc tả route `/connect/authorize`, `/connect/logout` qua BFF và cookie chuyển tiếp, cập nhật KTB-BFF-01 (hiện chỉ liệt kê `/api/**`, `/hubs/**`); khóa cấu hình cấp 1 cho host Bff (`kien-truc-backend.md` mục 16 dòng 11).
- Ma trận: ASVS 5.0 V3 (cookie, CSRF), V7, V10; cấp độ 3 quản lý phiên, chống chiếm phiên, bảo vệ thông tin xác thực khi truyền.

## Kiểm chứng

- Tự động (`BaseAuth.Bff.IntegrationTests`, Api giả WireMock.Net): `/api/…` không phiên → `401`; `POST /api/…` thiếu/sai `X-CSRF-TOKEN` → `403` và Api giả không nhận request; request hợp lệ tới Api giả có `Authorization: Bearer` và không có `Cookie`; cookie phiên đủ `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`, không `Domain`, tên đúng DT-KHAC-11; `index.html` có nonce khác nhau ở hai request liên tiếp và trùng nonce trong header CSP.
- Tự động: mọi phản hồi của BFF trong bộ test (thân và header) không chứa chuỗi access/refresh token đã cấp trong test.
- Tự động: `/connect/token`, `/connect/revoke`, `/connect/introspect` qua origin BFF trả `404`.
- Tự động: KTB-AT-27 — `BaseAuth.Bff` không tham chiếu `BaseAuth.Modules.*`, EF Core, Npgsql, `Duende.*`.

## Ranh giới với rules

ADR quyết định mẫu BFF, nơi giữ token, thuộc tính cookie, một origin, CSRF hai lớp; phạm vi host, route ở `kien-truc-backend.md` KTB-BFF-01, KTB-BFF-04; tên cookie/header ở `dat-ten.md` DT-KHAC-11, DT-API-06; luồng OIDC, thời hạn phiên ở `bao-mat.md` BM-XT-*, BM-PH-*; CSP và Trusted Types ở quy tắc kiến trúc frontend.
