# ADR-0018: Triển khai bằng Docker Compose trên một máy chủ Linux, mỗi đơn vị một bản cài đặt riêng (single-tenant)

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0001, ADR-0002, ADR-0004, ADR-0006, ADR-0007 (QĐ 5), ADR-0011, ADR-0013, ADR-0017, ADR-0019; `kien-truc-backend.md` KTB-BFF-04, KTB-DL-05, KTB-DL-06; `dat-ten.md` DT-TK-01, DT-TK-02, DT-TK-04, DT-KHAC-06; `lo-trinh.md` GD2-TK-01, GD5-SAOLUU-01, GD7-GOI-01 |

## Bối cảnh

- Quyết định đã chốt (trích nguyên ý): "Triển khai Docker trên Linux, mỗi dự án triển khai riêng (single-tenant, KHÔNG multi-tenant)"; hệ điều hành dev là Windows; base chỉ đáp ứng phần ứng dụng, hạ tầng và quản lý do đơn vị triển khai lo nhưng base phải có tài liệu đối chiếu (ADR-0001).
- Người vận hành điển hình: bộ phận CNTT của một cơ quan, đơn vị; một hoặc vài máy chủ Linux; không có đội vận hành Kubernetes chuyên trách.
- Thành phần chạy production: hai image của ta `api`, `bff` (KTB-BFF-04, ADR-0002, ADR-0006); dịch vụ bên thứ ba PostgreSQL, máy chủ cho vai trò `redis` (Valkey theo ADR-0007 QĐ 5), kho đối tượng tương thích S3 (ADR-0013), ClamAV.
- Yêu cầu cấp độ 3 liên quan phần ứng dụng: mã hóa đường truyền (`CD3-UD-15`, `CD3-UD-16`), lưu trữ có mã hóa thông tin xác thực và dữ liệu (`CD3-UD-02`, `CD3-DL-02`), sao lưu (`CD3-DL-04`), giới hạn truy cập dịch vụ không cung cấp (`CD3-MG-02`).
- Vấn đề: chọn nền tảng triển khai chuẩn mà base cung cấp tệp mô tả, kiểm thử trong CI và viết tài liệu đối chiếu; và chốt mô hình cô lập dữ liệu giữa các đơn vị dùng cùng một sản phẩm.

## Các phương án

### Phương án A — Docker Compose trên một máy chủ Linux, mỗi đơn vị một bản cài đặt (chọn)
- Ưu: đúng quyết định đã chốt; một tệp mô tả đọc được, chạy được bằng `docker compose` có sẵn trên mọi bản phân phối Linux phổ biến; CI kiểm được toàn bộ cấu hình trên runner Linux; cô lập dữ liệu giữa các đơn vị ở mức bản cài đặt (DB, khóa, secret riêng) — không có lỗi phân quyền nào trong mã làm lộ dữ liệu đơn vị khác.
- Nhược: không tự phục hồi khi máy chủ hỏng, không dàn trải nhiều máy; mỗi đơn vị vận hành một bộ dịch vụ riêng (tốn tài nguyên hơn chia sẻ).

### Phương án B — Kubernetes với Helm chart
- Ưu: tự phục hồi, mở rộng ngang, cập nhật cuốn chiếu, quản lý secret và chính sách mạng chuẩn.
- Nhược: vượt khả năng vận hành của đơn vị điển hình; base phải duy trì Helm chart và môi trường kiểm thử Kubernetes; nhiều cấu hình an ninh (RBAC cụm, admission, network policy) chuyển thành rủi ro cấu hình sai của đơn vị.

### Phương án C — Cài trực tiếp lên hệ điều hành (dịch vụ systemd, ứng dụng phụ thuộc runtime cài sẵn)
- Ưu: không cần Docker; quen thuộc với quản trị viên Linux truyền thống.
- Nhược: môi trường chạy không tái lập được (phiên bản runtime, thư viện hệ thống khác nhau giữa máy); không có image đã quét lỗ hổng làm đơn vị phân phối; nâng cấp thủ công; khó kiểm trong CI.

### Phương án D — Một bản cài đặt phục vụ nhiều đơn vị (multi-tenant)
- Ưu: tiết kiệm tài nguyên, một lần nâng cấp cho mọi đơn vị.
- Nhược: mọi truy vấn phải lọc theo đơn vị thuê — một lỗi lọc là lộ dữ liệu giữa các đơn vị; khóa mã hóa, nhật ký, sao lưu, thời hạn lưu phải tách theo đơn vị thuê; mỗi đơn vị là một hệ thống thông tin riêng phải lập hồ sơ cấp độ riêng; trái quyết định đã chốt.

## Đánh giá

| Tiêu chí | A — Compose single-tenant | B — Kubernetes | C — Cài trực tiếp | D — Multi-tenant |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt | Đạt chức năng |
| 2. An toàn | Tốt: cô lập theo bản cài đặt; image không root, chỉ đọc | Tốt nếu cấu hình cụm đúng; rủi ro cấu hình sai cao | Trung bình: tiến trình chạy chung môi trường hệ điều hành | Kém: rủi ro lộ dữ liệu chéo đơn vị |
| 3. Nhất quán | Đúng quyết định đã chốt | Lệch: đúng "Docker trên Linux" nhưng thêm nền tảng không được chốt | Trái "Docker" | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt: `docker compose up` trên runner CI | Trung bình: cần cụm thử | Kém | Trung bình |
| 5. Bảo trì được | Tốt: một bộ tệp, tag image theo phiên bản | Trung bình: chart và cụm | Kém | Trung bình |
| 6. Hiệu năng đủ dùng | Đủ cho quy mô một đơn vị; Api chạy được nhiều bản sao (ADR-0011 cluster, ADR-0010) | Tốt | Đủ | Tốt |
| 7. Công sức | Thấp | Cao | Trung bình | Cao |

## Quyết định

Chọn **phương án A**. A thắng B ở tiêu chí 2, 3, 4, 5; thắng C ở tiêu chí 2, 3, 4, 5; thắng D ở tiêu chí 2, 3. B chỉ hơn A ở tiêu chí 6 (mở rộng) — quy mô một đơn vị không cần.

1. **Single-tenant**: mỗi đơn vị sử dụng có một bản cài đặt riêng gồm DB, máy chủ `redis`, kho đối tượng, khóa Data Protection, chứng thư và secret riêng. Mã nguồn **không** có khái niệm đơn vị thuê: không cột, claim, header, bộ lọc truy vấn nào phân tách đơn vị thuê. Khái niệm "đơn vị" trong mã là `DonVi` của module ToChuc (cây tổ chức trong một bản cài đặt), không phải đơn vị thuê.
2. **Nền tảng chuẩn**: Docker Engine với Compose v2 trên Linux x86-64. Image của ta là OCI chuẩn nên chạy được trên nền tảng khác, nhưng base chỉ kiểm thử, viết tài liệu và đối chiếu cấp độ 3 cho nền tảng chuẩn. Không cung cấp Helm chart, không hỗ trợ container Windows.
3. **Tệp mô tả**: `deploy/compose.yaml` và tệp ghi đè `compose.staging.yaml`, `compose.production.yaml` (DT-TK-01); môi trường dev không dùng compose (ADR-0019). Tên service theo DT-TK-01; tên service kho đối tượng theo kết luận của ADR-0013 QĐ 3.
4. **Image của ta**: chỉ `api` và `bff` (KTB-BFF-04, DT-TK-02); chạy bằng người dùng không phải root, hệ thống tệp gốc chỉ đọc (`read_only: true`) trừ thư mục tạm khai báo tường minh, bỏ mọi Linux capability (`cap_drop: [ALL]`), `no-new-privileges`. Image bên thứ ba ghim **phiên bản và digest** (`<image>:<phiên bản>@sha256:<digest>`) trong `compose.yaml`; tag `latest` bị cấm ở mọi tệp compose.
5. **Mạng**:
   - Hai mạng compose: mạng nội bộ `internal: true` chứa `postgres`, `redis`, kho đối tượng, `clamav`, `api`; mạng biên chứa `bff` và `api`.
   - Chỉ `bff` công bố cổng ra máy chủ theo mặc định. `api` chỉ công bố cổng khi đơn vị dùng tài khoản dịch vụ gọi trực tiếp Api (API key chỉ chấp nhận ở Api — `lo-trinh.md` GD3-DINHDANH-08); việc bật được mô tả trong tài liệu triển khai. Dịch vụ dữ liệu không bao giờ công bố cổng.
   - Topology chuẩn là **một máy chủ**: lưu lượng `bff` → `api` và `api` → dịch vụ dữ liệu đi trên mạng bridge nội bộ của Docker trong cùng máy, không qua mạng vật lý. Đơn vị tách thành phần ra nhiều máy phải bật TLS cho các kết nối đó (cấu hình địa chỉ `https` và chuỗi kết nối `SslMode=VerifyFull`) — ghi trong ma trận cấp độ 3 là trách nhiệm đơn vị.
6. **TLS ở biên**: `bff` (và `api` khi công bố cổng) tự phục vụ HTTPS bằng Kestrel với chứng thư nạp từ tệp secret; đơn vị đặt reverse proxy/WAF phía trước (`CD3-TK-08`) và proxy kết nối tới `bff` bằng HTTPS. Header chuyển tiếp chỉ được tin từ địa chỉ proxy khai báo trong cấu hình (`ForwardedHeaders` với danh sách proxy/mạng tin cậy rỗng theo mặc định). HSTS bật ở staging/production.
7. **Cấu hình và secret**: cấu hình không bí mật truyền bằng biến môi trường theo DT-TK-04; **giá trị bí mật** (mật khẩu DB, khóa truy cập kho đối tượng, client secret OIDC của BFF, mật khẩu SMTP, chứng thư và khóa riêng) truyền bằng **secret dạng tệp** của Compose gắn vào `/run/secrets/`, đọc bằng configuration provider key-per-file của .NET với tên tệp là khóa cấu hình dạng `__`. Không giá trị bí mật nào nằm trong biến môi trường, `compose*.yaml` hay image.
8. **Migration**: chạy bằng migration bundle với tài khoản DB có quyền DDL **trước** khi khởi động phiên bản `api` mới; `api` dùng tài khoản runtime không có DDL (KTB-DL-05, KTB-DL-06, ADR-0004 QĐ 5).
9. **Nhiều bản sao Api** được phép (Quartz cluster theo ADR-0011, outbox `SKIP LOCKED` theo ADR-0010, ticket BFF trong `redis` theo ADR-0006); compose mặc định một bản sao. Tính sẵn sàng cao của PostgreSQL, `redis`, kho đối tượng là trách nhiệm đơn vị.
10. **Sao lưu và khôi phục**: base cung cấp script sao lưu/khôi phục cho PostgreSQL, kho đối tượng, khóa Data Protection và quy trình kiểm thử khôi phục (`GD5-SAOLUU-01`); nơi lưu bản sao lưu độc lập là trách nhiệm đơn vị (`CD3-DL-06`).

## Hệ quả

### Tích cực
- Không có lớp lỗi "lộ dữ liệu chéo đơn vị thuê" vì không có đơn vị thuê.
- Một bộ tệp compose được CI khởi động và kiểm tra ở mỗi PR thay đổi `deploy/`.
- Hồ sơ cấp độ của mỗi đơn vị đối chiếu với một topology chuẩn duy nhất.

### Tiêu cực
- Mỗi đơn vị vận hành một bộ dịch vụ dữ liệu riêng; nâng cấp phải làm ở từng bản cài đặt.
- Không tự phục hồi khi máy chủ hỏng; thời gian khôi phục phụ thuộc quy trình sao lưu của đơn vị.
- QĐ 7 (secret dạng tệp) bổ sung cho DT-TK-04 — `dat-ten.md` phải ghi quy ước tên tệp secret.

### Rủi ro còn lại và biện pháp giảm thiểu
- Đơn vị công bố cổng dịch vụ dữ liệu hoặc chạy compose với tệp sửa tay: tài liệu triển khai có danh sách kiểm tra sau cài đặt; ma trận cấp độ 3 ghi rõ phần thuộc đơn vị.
- Image bên thứ ba có lỗ hổng mới sau khi ghim digest: quét image trong CI theo lịch (`GD6-QUET-01`), ghi chú phát hành nêu digest mới.
- Đơn vị tự chạy trên Kubernetes: không được base hỗ trợ; tài liệu nêu các thuộc tính bắt buộc tương đương QĐ 4–7 để đơn vị tự đối chiếu.

### Việc phải làm thêm
- `GD2-TK-01`: dựng compose theo QĐ 3–8, script cấp quyền DB.
- Bổ sung `dat-ten.md` DT-TK-04 quy ước secret dạng tệp (QĐ 7), tên hai mạng compose (câu hỏi mở của gói ADR).
- Tài liệu triển khai (giai đoạn 5): yêu cầu máy chủ, cài đặt, bật cổng `api`, TLS, proxy tin cậy, nâng cấp, sao lưu/khôi phục.

### Dòng ma trận tuân thủ bị ảnh hưởng
- `CD3-UD-15`, `CD3-UD-16` (mã hóa đường truyền — QĐ 5, 6), `CD3-MG-02` (chặn dịch vụ không cung cấp — QĐ 5), `CD3-UD-02`, `CD3-DL-02` (secret không ở dạng rõ trong cấu hình — QĐ 7), `CD3-DL-04`, `CD3-DL-06` (sao lưu — QĐ 10), `CD3-MC-04` (giảm bề mặt tấn công máy chủ — QĐ 4).
- ASVS 5.0 V13 (Configuration): secret không nằm trong mã/cấu hình, thành phần không cần thiết bị loại.

## Kiểm chứng

- Tự động: job CI `docker compose -f deploy/compose.yaml -f deploy/compose.staging.yaml up` trên runner Linux; `/health/ready` của `api` trả `200` (`GD2-TK-01` nghiệm thu).
- Tự động: script đọc các tệp compose — mọi `image:` bên thứ ba có dạng `<image>:<phiên bản>@sha256:<64 hex>`; không có `latest`; service dữ liệu không có khóa `ports`; `api`, `bff` có `read_only: true`, `cap_drop: [ALL]`, `security_opt: [no-new-privileges:true]`; không biến môi trường nào có tên chứa `Password`, `Secret`, `Key` mang giá trị trực tiếp.
- Tự động: `docker inspect` image `api`, `bff` — `User` khác `root`/`0`.
- Tự động: test kiến trúc — không thuộc tính, cột, claim nào có tên chứa token mang nghĩa "đơn vị thuê" (danh sách từ cấm của từ điển mục 8 bao gồm `Tenant`).
- Thủ công: reviewer kiểm tài liệu triển khai có danh sách kiểm tra sau cài đặt khớp QĐ 4–7.

## Ranh giới với rules

ADR này quyết định **nền tảng triển khai, mô hình single-tenant, topology mạng chuẩn, cách truyền secret và phân định trách nhiệm base/đơn vị**. Dockerfile, nội dung compose, script cấp quyền ở `lo-trinh.md` GD2-TK-01 và `kien-truc-backend.md` KTB-BFF-04, KTB-DL-05, KTB-DL-06; tên service, image, tag, biến môi trường ở `dat-ten.md` mục 13; quy trình sao lưu ở GD5-SAOLUU-01 và tài liệu vận hành.
