# ADR-0019: .NET Aspire chỉ điều phối môi trường phát triển; staging/production chạy Docker Compose viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0002, 0004 (QĐ 6), 0006, 0007, 0013, 0018; `kien-truc-backend.md` ADR-BE-10, KTB-BFF-02, KTB-BFF-03, KTB-DL-05, KTB-TEST-04; `dat-ten.md` DT-KHAC-06, DT-TK-01; `lo-trinh.md` GD2-KHUNG-02 |

## Bối cảnh

- Đã chốt: ".NET Aspire cho dev"; dev trên Windows; triển khai Docker trên Linux (ADR-0018).
- Dev cần một lệnh khởi động: PostgreSQL, `valkey`, kho S3 (ADR-0013), Mailpit, ClamAV, host `api`, `bff`, dev server Angular, nối đúng cấu hình, quan sát được log/trace/metric; giống nhau trên mọi máy.
- Tra nuget.org 2026-11-29: `Aspire.AppHost.Sdk`, `Aspire.Hosting.AppHost` 17.0.0 (2026-11-18, `MIT`); dòng trước 13.6.5; nhịp phát hành riêng, không trùng số phiên bản .NET.

## Phương án đã xét

- A. Aspire AppHost cho dev, compose viết tay cho staging/production — **chọn**.
- B. Compose cho cả dev: khó gỡ lỗi host từ IDE, không có dashboard, hot reload Angular ngoài compose — loại.
- C. Aspire sinh compose production: tệp sinh đổi theo phiên bản, không tự áp gia cố ADR-0018 QĐ 4–7, production phụ thuộc công cụ dev — loại.
- D. Cài tay dịch vụ, cấu hình `appsettings.Development.json`: phiên bản lệch, secret dễ bị commit, không tái lập cho agent — loại.

## Quyết định

Chọn **A**. Hai mô tả hạ tầng được bù bằng test đồng bộ ở QĐ 4.

1. **Phạm vi AppHost**: `BaseAuth.AppHost` (dự án mới: `<TenDuAn>.AppHost`) chỉ dùng cho Development. Tập tài nguyên và tham chiếu theo KTB-BFF-02; tên tài nguyên theo DT-KHAC-06, trùng tên service compose (DT-TK-01). Cấm project nào tham chiếu AppHost; AppHost không nằm trong image `api`/`bff`.
2. **ServiceDefaults chạy mọi môi trường**: `BaseAuth.ServiceDefaults` (OpenTelemetry, health check, service discovery, resilience HTTP — KTB-BFF-03) chạy cả ở production. Production xuất telemetry qua OTLP tới bộ thu của đơn vị (biến môi trường chuẩn OpenTelemetry); không cấu hình địa chỉ OTLP thì không xuất. Service discovery production đọc địa chỉ từ cấu hình.
3. **Cấm dùng Aspire để sinh hay triển khai staging/production** (cấm publish/deploy của Aspire). Compose do người viết, review, kiểm thử theo ADR-0018.
4. **Đồng bộ phiên bản dịch vụ**: image PostgreSQL, `valkey`, kho đối tượng, ClamAV trong AppHost **cùng phiên bản** với `deploy/compose.yaml` và Testcontainers (ADR-0004 QĐ 6, KTB-TEST-04). Khai báo một lần trong một tệp hằng của AppHost; test so khớp với compose.
5. **Secret dev**: mật khẩu dịch vụ dev do tham số Aspire sinh, lưu bằng user-secrets .NET; cấm commit mọi secret, kể cả secret dev. Chứng thư HTTPS dev: `dotnet dev-certs`.
6. **Migration ở dev**: host Api áp dụng migration lúc khởi động chỉ ở Development và môi trường test (KTB-DL-05).
7. **Integration test không dùng AppHost**: dùng Testcontainers (KTB-TEST-04); `Aspire.Hosting.Testing` chỉ cho unit test kiểm tập tài nguyên AppHost (KTB-BFF-02).
8. **Phiên bản**: ghim chính xác qua Central Package Management; mọi gói `Aspire.*` cùng phiên bản. `Aspire.Hosting.*` chỉ được AppHost và project test của AppHost tham chiếu; cấm gói tích hợp client `Aspire.<Dịch vụ>.*` — host đăng ký client (Npgsql, StackExchange.Redis, AWSSDK.S3) trực tiếp trong module.
9. **Máy dev**: Windows + Docker Desktop (container Linux), .NET SDK 10.0.401 trở lên trong dòng 10.0 (ghim `global.json`), Node 24. Tài liệu dev theo GD2-KHUNG-02 phạm vi 4.

## Hệ quả

- Tích cực: một lệnh khởi động môi trường dev; mã production không chứa gói công cụ dev; production giữ gia cố ADR-0018.
- Tiêu cực: hai mô tả hạ tầng (giảm bằng QĐ 4 + test); nâng Aspire bản chính có thể đổi API AppHost; host tự cấu hình health check/telemetry cho từng client.
- Rủi ro: Docker Desktop có thể cần giấy phép trả phí cho tổ chức lớn — là công cụ máy dev, ngoài sản phẩm phân phối (ADR-0007 không áp dụng), tài liệu nêu Podman Desktop (`Apache-2.0`). Khác biệt dev/production — CI chạy compose staging trên Linux mỗi PR đổi `deploy/` hoặc Dockerfile (ADR-0018).
- Việc thêm: GD2-KHUNG-02 (AppHost, ServiceDefaults, hằng phiên bản, tài liệu dev); thêm `Aspire.AppHost.Sdk`, `Aspire.Hosting.*`, `Aspire.Hosting.Testing` vào bảng ADR-0007.
- Ma trận: `CD3-QL-13` (môi trường thử nghiệm chính thức là compose staging).

## Kiểm chứng

- Unit test `DistributedApplicationTestingBuilder`: đúng tập tài nguyên và tham chiếu của KTB-BFF-02.
- Test so tệp hằng phiên bản AppHost với `deploy/compose.yaml`: mỗi dịch vụ cùng phiên bản; cấu hình Testcontainers cùng phiên bản PostgreSQL.
- Test kiến trúc đọc `.csproj`: `Aspire.Hosting.*` chỉ trong AppHost và project test của AppHost; không project nào tham chiếu AppHost; không project nguồn nào tham chiếu `Aspire.*` ngoài AppHost.
- Test đọc `Program.cs` host Api: lời gọi áp dụng migration lúc khởi động nằm trong nhánh môi trường Development/test (KTB-DL-05).
- Thủ công: chạy AppHost trên Windows, mọi tài nguyên "Running/Healthy" trên dashboard (nghiệm thu GD2-KHUNG-02, ảnh chụp trong PR).
