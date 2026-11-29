# ADR-0018: Triển khai Docker Compose trên một máy chủ Linux, mỗi đơn vị một bản cài đặt riêng (single-tenant)

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0001, 0002, 0004, 0006, 0007 (QĐ 5), 0011, 0013, 0017, 0019; `kien-truc-backend.md` KTB-BFF-04, KTB-DL-05, KTB-DL-06; `dat-ten.md` DT-TK-01, 02, 04, DT-KHAC-06; `lo-trinh.md` GD2-TK-01, GD5-SAOLUU-01, GD7-GOI-01 |

## Bối cảnh

- Đã chốt: Docker trên Linux, mỗi dự án triển khai riêng (single-tenant, KHÔNG multi-tenant); dev trên Windows; base chỉ đáp ứng phần ứng dụng, hạ tầng do đơn vị lo nhưng base phải có tài liệu đối chiếu (ADR-0001).
- Người vận hành điển hình: CNTT của một cơ quan; một hoặc vài máy chủ Linux; không có đội Kubernetes.
- Thành phần production: image `api`, `bff` (KTB-BFF-04); PostgreSQL, `valkey` (Valkey, ADR-0007 QĐ 5), `kho-doi-tuong` (S3, máy chủ tham chiếu SeaweedFS, ADR-0013), ClamAV.
- Yêu cầu cấp độ 3 liên quan: `CD3-UD-15`, `CD3-UD-16`, `CD3-UD-02`, `CD3-DL-02`, `CD3-DL-04`, `CD3-MG-02`.

## Phương án đã xét

- A. Docker Compose một máy chủ Linux, mỗi đơn vị một bản cài đặt — **chọn** (CI kiểm được; cô lập dữ liệu ở mức bản cài đặt).
- B. Kubernetes + Helm: vượt khả năng vận hành của đơn vị, tăng rủi ro cấu hình sai — loại.
- C. Cài trực tiếp systemd: môi trường không tái lập, không có image quét lỗ hổng — loại.
- D. Multi-tenant: lỗi lọc là lộ dữ liệu chéo đơn vị, trái quyết định đã chốt — loại.

## Quyết định

Chọn **A**.

1. **Single-tenant**: mỗi đơn vị có bản cài đặt riêng gồm DB, `valkey`, kho đối tượng, khóa Data Protection, chứng thư, secret riêng. Mã nguồn **không** có khái niệm đơn vị thuê: cấm cột, claim, header, bộ lọc truy vấn phân tách đơn vị thuê. `DonVi` trong mã là cây tổ chức của module ToChuc, không phải đơn vị thuê.
2. **Nền tảng chuẩn**: Docker Engine + Compose v2 trên Linux x86-64; chỉ nền tảng này được kiểm thử, viết tài liệu và đối chiếu cấp độ 3. Không có Helm chart, không hỗ trợ container Windows.
3. **Tệp mô tả**: `deploy/compose.yaml`, `compose.staging.yaml`, `compose.production.yaml` (DT-TK-01); dev không dùng compose (ADR-0019). Tên service kho đối tượng theo ADR-0013 QĐ 3.
4. **Image của ta**: chỉ `api`, `bff` (DT-TK-02); người dùng không phải root, `read_only: true` (trừ thư mục tạm khai báo tường minh), `cap_drop: [ALL]`, `no-new-privileges`. Image bên thứ ba ghim `<image>:<phiên bản>@sha256:<digest>`; cấm tag `latest` ở mọi tệp compose.
5. **Mạng**:
   - Hai mạng: nội bộ `internal: true` chứa `postgres`, `valkey`, `kho-doi-tuong`, `clamav`, `api`; biên chứa `bff` và `api`.
   - Mặc định chỉ `bff` công bố cổng. `api` chỉ công bố cổng khi dùng tài khoản dịch vụ gọi trực tiếp (API key chỉ chấp nhận ở Api — GD3-DINHDANH-08), nêu trong tài liệu triển khai. Cấm dịch vụ dữ liệu công bố cổng.
   - Topology chuẩn **một máy chủ** (bridge nội bộ). Tách nhiều máy phải bật TLS cho các kết nối đó (địa chỉ `https`, `SslMode=VerifyFull`) — trách nhiệm đơn vị trong ma trận cấp độ 3.
6. **TLS ở biên**: `bff` (và `api` khi công bố cổng) tự phục vụ HTTPS bằng Kestrel, chứng thư nạp từ tệp secret; đơn vị đặt reverse proxy/WAF phía trước (`CD3-TK-08`), proxy nối `bff` bằng HTTPS. Header chuyển tiếp chỉ tin từ proxy khai báo (`ForwardedHeaders`, danh sách tin cậy rỗng mặc định). HSTS bật ở staging/production.
7. **Cấu hình và secret**: cấu hình không bí mật qua biến môi trường (DT-TK-04); **giá trị bí mật** (mật khẩu DB, khóa kho đối tượng, client secret OIDC của BFF, mật khẩu SMTP, chứng thư và khóa riêng) qua **secret dạng tệp** Compose tại `/run/secrets/`, đọc bằng key-per-file configuration provider với tên tệp là khóa dạng `__`. Cấm giá trị bí mật trong biến môi trường, `compose*.yaml`, image.
8. **Migration**: migration bundle với tài khoản DB có DDL, chạy **trước** khi khởi động `api` mới; `api` dùng tài khoản runtime không có DDL (KTB-DL-05, KTB-DL-06, ADR-0004 QĐ 5).
9. **Nhiều bản sao Api** được phép (Quartz cluster ADR-0011, outbox `SKIP LOCKED` ADR-0010, ticket BFF trong `valkey` ADR-0006); compose mặc định một bản sao. HA của PostgreSQL, `valkey`, kho đối tượng là trách nhiệm đơn vị.
10. **Sao lưu/khôi phục**: base cung cấp script cho PostgreSQL, kho đối tượng, khóa Data Protection và quy trình thử khôi phục (GD5-SAOLUU-01); nơi lưu bản sao lưu độc lập là trách nhiệm đơn vị (`CD3-DL-06`).

## Hệ quả

- Tích cực: không có lớp lỗi lộ dữ liệu chéo đơn vị thuê; CI khởi động compose mỗi PR sửa `deploy/`; hồ sơ cấp độ đối chiếu một topology chuẩn.
- Tiêu cực: mỗi đơn vị vận hành bộ dịch vụ riêng, nâng cấp từng bản cài đặt; không tự phục hồi khi máy chủ hỏng; QĐ 7 bổ sung DT-TK-04 (`dat-ten.md` ghi quy ước tên tệp secret).
- Rủi ro: đơn vị công bố cổng dữ liệu hoặc sửa tay compose — tài liệu có danh sách kiểm tra sau cài đặt, ma trận ghi rõ phần của đơn vị. Image bên thứ ba có lỗ hổng mới — quét theo lịch (GD6-QUET-01), ghi chú phát hành nêu digest mới. Đơn vị tự chạy Kubernetes — không hỗ trợ, tài liệu nêu thuộc tính tương đương QĐ 4–7.
- Việc thêm: GD2-TK-01 (compose theo QĐ 3–8, script cấp quyền DB); `dat-ten.md` bổ sung secret dạng tệp và tên hai mạng; tài liệu triển khai GD5.
- Ma trận: `CD3-UD-15`, `CD3-UD-16`, `CD3-MG-02`, `CD3-UD-02`, `CD3-DL-02`, `CD3-DL-04`, `CD3-DL-06`, `CD3-MC-04`; ASVS 5.0 V13.

## Kiểm chứng

- CI `docker compose -f deploy/compose.yaml -f deploy/compose.staging.yaml up` trên runner Linux; `/health/ready` của `api` trả `200` (nghiệm thu GD2-TK-01).
- Script đọc compose: mọi `image:` bên thứ ba dạng `<image>:<phiên bản>@sha256:<64 hex>`; không `latest`; service dữ liệu không có `ports`; `api`, `bff` có `read_only: true`, `cap_drop: [ALL]`, `security_opt: [no-new-privileges:true]`; không biến môi trường nào có tên chứa `Password`, `Secret`, `Key` mang giá trị trực tiếp.
- `docker inspect` image `api`, `bff`: `User` khác `root`/`0`.
- Test kiến trúc: không thuộc tính, cột, claim nào chứa token nghĩa "đơn vị thuê" (từ cấm từ điển mục 8 gồm `Tenant`).
- Reviewer kiểm tài liệu triển khai có danh sách kiểm tra sau cài đặt khớp QĐ 4–7.
