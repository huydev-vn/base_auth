# ADR-0019: .NET Aspire chỉ dùng để điều phối môi trường phát triển; staging/production chạy bằng Docker Compose viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0004 (QĐ 6), ADR-0006, ADR-0007, ADR-0013, ADR-0018; `kien-truc-backend.md` ADR-BE-10, KTB-BFF-02, KTB-BFF-03, KTB-DL-05, KTB-TEST-04; `dat-ten.md` DT-KHAC-06, DT-TK-01; `00-nguyen-tac-lam-viec.md` (khác biệt hợp lệ giữa Development và Production); `lo-trinh.md` GD2-KHUNG-02 |

## Bối cảnh

- Quyết định đã chốt: ".NET Aspire cho dev"; hệ điều hành dev là Windows; triển khai Docker trên Linux (ADR-0018).
- Môi trường dev cần cùng lúc: PostgreSQL, máy chủ cho vai trò `redis`, kho đối tượng S3 (ADR-0013), Mailpit, ClamAV, host `api`, host `bff`, dev server Angular — với địa chỉ, chuỗi kết nối, biến môi trường nối đúng vào nhau, và quan sát được log/trace/metric khi gỡ lỗi.
- Nhiều AI agent và dev cùng làm việc: môi trường phải khởi động bằng một lệnh, giống nhau trên mọi máy, không có bước cài tay.
- Tra cứu nuget.org ngày 2026-11-29: `Aspire.AppHost.Sdk` và `Aspire.Hosting.AppHost` 17.0.0 (phát hành 2026-11-18, `MIT`); dòng trước 13.6.5. Aspire có nhịp phát hành riêng, không trùng số phiên bản .NET.

## Các phương án

### Phương án A — Aspire AppHost cho dev; staging/production dùng compose viết tay (chọn)
- Ưu: một lệnh chạy toàn bộ phụ thuộc và host; chuỗi kết nối/địa chỉ được Aspire tiêm vào cấu hình theo tên tài nguyên (DT-KHAC-06), không ghi cứng; dashboard hiển thị log, trace, metric qua OpenTelemetry; chạy được trên Windows với Docker Desktop; host chạy dưới trình gỡ lỗi của IDE.
- Nhược: hai mô tả hạ tầng (AppHost cho dev, compose cho production) phải giữ đồng bộ phiên bản dịch vụ; thêm một bộ gói phải nâng cấp theo nhịp Aspire.

### Phương án B — Docker Compose cho cả dev
- Ưu: một mô tả hạ tầng duy nhất; dev chạy đúng topology production.
- Nhược: host `api`/`bff` chạy trong container khó gỡ lỗi từ IDE, hoặc phải chạy host ngoài compose và tự nối cấu hình bằng tay; không có dashboard tích hợp; dev server Angular với hot reload chạy ngoài compose; vòng sửa-chạy chậm hơn.

### Phương án C — Aspire cho dev và dùng chức năng xuất bản của Aspire để sinh tệp compose production
- Ưu: một nguồn mô tả; tệp production sinh tự động.
- Nhược: tệp sinh ra thay đổi theo phiên bản Aspire, khó review; không tự áp các thuộc tính gia cố của ADR-0018 QĐ 4–7 (chỉ đọc, bỏ capability, ghim digest, secret dạng tệp, hai mạng) — phải hậu xử lý; tài liệu đối chiếu cấp độ 3 phải mô tả một tệp không do người viết; production phụ thuộc công cụ dev.

### Phương án D — Mỗi dev tự cài dịch vụ lên máy và cấu hình bằng `appsettings.Development.json`
- Ưu: không cần Docker trên máy dev.
- Nhược: phiên bản dịch vụ khác nhau giữa máy; ClamAV khó cài trên Windows; chuỗi kết nối nằm trong tệp dễ bị commit; không tái lập được cho agent.

## Đánh giá

| Tiêu chí | A — Aspire dev + compose tay | B — Compose cho dev | C — Aspire sinh compose | D — Cài tay |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt; tệp sinh cần hậu xử lý | Đạt một phần |
| 2. An toàn | Tốt: production gia cố theo ADR-0018, không phụ thuộc công cụ dev | Tốt | Trung bình: thuộc tính gia cố không do generator đảm bảo | Kém: secret dev trong tệp |
| 3. Nhất quán | Đúng quyết định đã chốt và ADR-0018 | Lệch "Aspire cho dev" | Lệch ADR-0018 (compose do người viết, review được) | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt: test `DistributedApplicationTestingBuilder`, test so phiên bản image hai phía | Tốt | Trung bình: đầu ra thay đổi theo phiên bản | Kém |
| 5. Bảo trì được | Trung bình: hai mô tả, có test đồng bộ | Tốt | Trung bình | Kém |
| 6. Hiệu năng đủ dùng | Tốt: host chạy trực tiếp, gỡ lỗi nhanh | Trung bình | Tốt | Tốt |
| 7. Công sức | Trung bình | Trung bình | Thấp ban đầu, cao khi hậu xử lý | Thấp ban đầu |
| Giấy phép (SPDX) | `MIT` | Không áp dụng | `MIT` | Không áp dụng |
| Bảo trì (tra 2026-11-29) | 17.0.0, 2026-11-18 | Không áp dụng | 17.0.0 | Không áp dụng |
| Hỗ trợ .NET 10 | Có | Không áp dụng | Có | Không áp dụng |
| Lỗ hổng đã biết | Không có cảnh báo tại ngày tra cứu; kiểm lại ở GD2 bằng NuGetAudit | Không áp dụng | Như A | Không áp dụng |

## Quyết định

Chọn **phương án A**. A thắng B ở tiêu chí 3, 6; thắng C ở tiêu chí 2, 3, 4; thắng D ở tiêu chí 2, 3, 4, 5. B hơn A ở tiêu chí 5 (một mô tả) — được bù bằng test đồng bộ ở mục Kiểm chứng.

1. **Phạm vi của AppHost**: `BaseAuth.AppHost` (dự án mới: `<TenDuAn>.AppHost`) chỉ dùng cho môi trường Development. Tập tài nguyên và quan hệ tham chiếu theo KTB-BFF-02; tên tài nguyên theo DT-KHAC-06, trùng tên service compose (DT-TK-01). Không project nào tham chiếu AppHost; AppHost không nằm trong image `api`/`bff`.
2. **ServiceDefaults chạy ở mọi môi trường**: `BaseAuth.ServiceDefaults` (OpenTelemetry, health check, service discovery, resilience HTTP — KTB-BFF-03) được host tham chiếu và chạy cả ở production. Ở production, telemetry xuất qua OTLP tới bộ thu do đơn vị triển khai cung cấp (cấu hình bằng biến môi trường chuẩn của OpenTelemetry); khi không cấu hình địa chỉ OTLP thì không xuất. Service discovery ở production đọc địa chỉ từ cấu hình, không cần AppHost.
3. **Không dùng Aspire để sinh hay triển khai môi trường staging/production** (không dùng chức năng publish/deploy của Aspire). Tệp compose do người viết, review và kiểm thử theo ADR-0018.
4. **Đồng bộ phiên bản dịch vụ**: image của PostgreSQL, máy chủ `redis`, kho đối tượng, ClamAV trong AppHost dùng **cùng phiên bản** với `deploy/compose.yaml` và với Testcontainers (ADR-0004 QĐ 6, KTB-TEST-04). Giá trị phiên bản khai báo một lần trong một tệp hằng của AppHost và được test so khớp với compose.
5. **Secret dev**: mật khẩu dịch vụ dev do tham số của Aspire sinh và lưu bằng user-secrets của .NET trên máy dev; không secret nào được commit, kể cả secret dev. Chứng thư HTTPS dev là `dotnet dev-certs`.
6. **Migration ở dev**: host Api áp dụng migration lúc khởi động chỉ ở Development và môi trường test (KTB-DL-05).
7. **Integration test không dùng AppHost**: test cần dịch vụ thật dùng Testcontainers (KTB-TEST-04); `Aspire.Hosting.Testing` chỉ dùng cho unit test kiểm tập tài nguyên của AppHost (KTB-BFF-02).
8. **Phiên bản Aspire**: ghim chính xác qua Central Package Management; mọi gói `Aspire.*` cùng một phiên bản. Gói `Aspire.Hosting.*` chỉ được tham chiếu bởi AppHost và project test của AppHost; gói tích hợp phía client `Aspire.<Dịch vụ>.*` không dùng — host đăng ký client (Npgsql, StackExchange.Redis, AWSSDK.S3) trực tiếp trong module, để mã chạy production không phụ thuộc gói của công cụ dev.
9. **Yêu cầu máy dev**: Windows với Docker Desktop (container Linux), .NET SDK 10.0.401 trở lên trong dòng 10.0 (ghim bằng `global.json`), Node 24. Tài liệu chạy dev theo `GD2-KHUNG-02` phạm vi 4.

## Hệ quả

### Tích cực
- Một lệnh khởi động toàn bộ môi trường dev trên Windows; agent và dev có môi trường giống nhau.
- Mã chạy production không chứa gói của công cụ dev (QĐ 8); thay Aspire bằng công cụ khác không đổi mã module.
- Production giữ đầy đủ gia cố của ADR-0018 vì compose do người viết.

### Tiêu cực
- Hai mô tả hạ tầng phải đồng bộ (giảm bằng QĐ 4 và test).
- Nhịp phát hành Aspire nhanh; nâng phiên bản chính có thể đổi API AppHost.
- Không dùng gói tích hợp client của Aspire nên host phải tự cấu hình health check, telemetry cho từng client — thêm mã trong ServiceDefaults/module.

### Rủi ro còn lại và biện pháp giảm thiểu
- Docker Desktop yêu cầu giấy phép trả phí cho tổ chức lớn theo điều khoản của Docker Inc.: đây là công cụ của máy dev, không nằm trong sản phẩm phân phối (ADR-0007 không áp dụng); tài liệu dev nêu phương án thay thế tương thích (Podman Desktop, `Apache-2.0`) mà Aspire hỗ trợ.
- Khác biệt dev/production làm lỗi chỉ xuất hiện ở production (ví dụ hệ thống tệp chỉ đọc): CI chạy compose staging trên Linux ở mỗi PR thay đổi `deploy/` hoặc Dockerfile (ADR-0018 Kiểm chứng).

### Việc phải làm thêm
- `GD2-KHUNG-02`: AppHost, ServiceDefaults, tệp hằng phiên bản image, tài liệu chạy dev.
- Thêm `Aspire.AppHost.Sdk`, `Aspire.Hosting.*`, `Aspire.Hosting.Testing` vào bảng thư viện của ADR-0007.

### Dòng ma trận tuân thủ bị ảnh hưởng
- `CD3-QL-13` (kiểm thử trên môi trường thử nghiệm trước khi đưa vào sử dụng): môi trường dev/test tái lập được; môi trường thử nghiệm chính thức là compose staging (ADR-0018).
- Không dòng nào khác; AppHost không chạy ở production.

## Kiểm chứng

- Tự động: unit test `DistributedApplicationTestingBuilder` — đúng tập tài nguyên và quan hệ tham chiếu của KTB-BFF-02.
- Tự động: test đọc tệp hằng phiên bản image của AppHost và `deploy/compose.yaml` — mỗi dịch vụ cùng phiên bản; test đọc cấu hình Testcontainers — cùng phiên bản PostgreSQL.
- Tự động: test kiến trúc đọc `.csproj` — gói `Aspire.Hosting.*` chỉ có trong AppHost và project test của AppHost; không project nào tham chiếu project AppHost; không project nguồn nào tham chiếu gói `Aspire.*` ngoài AppHost.
- Tự động: test đọc `Program.cs` của host Api — lời gọi áp dụng migration lúc khởi động nằm trong nhánh điều kiện môi trường Development/test (KTB-DL-05).
- Thủ công: chạy AppHost trên Windows, mọi tài nguyên "Running/Healthy" trên dashboard (`GD2-KHUNG-02` nghiệm thu, ảnh chụp trong PR).

## Ranh giới với rules

ADR này quyết định **vai trò của Aspire (chỉ dev), việc không dùng Aspire cho production, nguyên tắc đồng bộ phiên bản dịch vụ và giới hạn gói Aspire**. Danh sách tài nguyên và nội dung ServiceDefaults ở `kien-truc-backend.md` KTB-BFF-02, KTB-BFF-03; tên tài nguyên ở `dat-ten.md` DT-KHAC-06; topology production ở ADR-0018.
