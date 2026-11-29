# Chạy môi trường dev (.NET Aspire)

Nguồn: ADR-0019, `rules/kien-truc-backend.md` KTB-BFF-02, KTB-BFF-03. AppHost chỉ dành cho dev; staging/production chạy Docker Compose (`deploy/`).

## 1. Điều kiện

| Công cụ | Yêu cầu |
|---|---|
| Hệ điều hành | Windows, Docker Desktop chạy container Linux (hoặc Podman Desktop) |
| .NET SDK | 10.0.401 trở lên trong dòng 10.0 (ghim ở `global.json`) |
| Node | 24 (dev server Angular ở `src/frontend`) |
| Chứng thư HTTPS dev | `dotnet dev-certs https --trust` (chỉ cần khi dùng profile `https`) |

## 2. Khởi động

Từ thư mục gốc repo:

```
dotnet run --project src/backend/Hosts/BaseAuth.AppHost --launch-profile http
```

Dùng `--launch-profile https` nếu đã tin cậy chứng thư dev. Lần chạy đầu kéo image (ClamAV nặng nhất) và mất vài phút; ClamAV tải cơ sở dữ liệu virus nên là tài nguyên cuối cùng chuyển sang Healthy. Dừng bằng `Ctrl+C` để Aspire gỡ container; tắt cưỡng bức tiến trình sẽ để lại container, xóa bằng `docker rm -f <tên>`.

## 3. Địa chỉ

| Thành phần | Địa chỉ |
|---|---|
| Dashboard Aspire | profile `http`: `http://localhost:15180`; profile `https`: `https://localhost:17180`. URL kèm token đăng nhập in ra ở đầu ra lệnh khởi động. |
| Api, Bff, dev server Angular, Mailpit (giao diện web 8025, SMTP 1025), SeaweedFS (S3 8333, master 9333), PostgreSQL, Valkey, ClamAV (clamd 3310) | Cổng host do Aspire cấp ngẫu nhiên mỗi lần chạy; xem cột "Endpoints" trên dashboard. |
| Health | `/health/live` và `/health/ready` của Api và Bff (chuỗi `Healthy`/`Degraded`/`Unhealthy`, không chi tiết) |
| Endpoint S3 dev (`kho-doi-tuong`) | endpoint `s3` (cổng đích 8333) của tài nguyên `kho-doi-tuong`; chế độ dev không bật xác thực S3: rủi ro chỉ chấp nhận ở dev, cổng chỉ bind 127.0.0.1, không dùng cấu hình này ngoài máy dev |

## 4. Thông tin đăng nhập dev

Mật khẩu PostgreSQL và Valkey do Aspire sinh ngẫu nhiên (tham số `postgres-password`, `valkey-password`), lưu ngoài repo tại `%USERPROFILE%\.aspire\secrets\baseauth-apphost-dev\<môi trường>.json` (khóa `Parameters:postgres-password`, `Parameters:valkey-password`), với `<môi trường>` là `Development` khi chạy bằng lệnh ở mục 2. Không commit tệp này. Chuỗi kết nối đầy đủ của từng tài nguyên xem ở dashboard (chi tiết tài nguyên, mục Environment/Connection string).

Lưu ý: volume dữ liệu PostgreSQL (`baseauth.apphost-…-postgres-data`) giữ mật khẩu đã dùng lần tạo đầu. Nếu xóa tệp secret hoặc đổi `<môi trường>` thì mật khẩu sinh mới không khớp volume, PostgreSQL không bao giờ Healthy; khắc phục: dừng AppHost rồi `docker volume rm` volume đó (mất dữ liệu dev).

## 5. Tài nguyên

`postgres` (database `baseauth-db`), `valkey`, `kho-doi-tuong` (SeaweedFS), `mailpit`, `clamav`, `api`, `bff`, `frontend` (dev server Angular, script `start` của `src/frontend/package.json`). Dev server Angular nhận cổng qua biến `PORT` (Angular CLI đọc biến này); có health check HTTP `/`. `bff` tham chiếu `api` và `frontend`; `api` tham chiếu `baseauth-db`, `valkey`, `kho-doi-tuong`, `mailpit`, `clamav` và chờ PostgreSQL, Valkey, kho đối tượng sẵn sàng. Phiên bản image khai báo một lần ở `src/backend/Hosts/BaseAuth.AppHost/ServiceImages.cs` (ADR-0019 QĐ 4).

Health check của AppHost: `postgres`, `valkey` (do Aspire cấp), `kho-doi-tuong` (`/cluster/status`), `mailpit` (`/livez`), `frontend` (`/`), `api` và `bff` (`/health/ready`). `clamav` không có health check của Aspire (clamd là TCP); image tự có HEALTHCHECK của Docker, nên `api` chưa `WaitFor` `clamav` và `mailpit` (chỉ tham chiếu). Hiện `/health/ready` của Api chưa kiểm PostgreSQL/Valkey (thuộc `GD2-BB-03`), nên luôn 200 khi tiến trình sống.

## 6. Kiểm thử không cần Docker

```
dotnet test --solution src/backend/BaseAuth.slnx -c Release
```

`BaseAuth.AppHost.UnitTests` dựng mô hình AppHost bằng `DistributedApplicationTestingBuilder` (không khởi động container) và kiểm tập tài nguyên, tham chiếu, health check, image; cùng dự án có test `WebApplicationFactory` trên `Program.cs` thật của Api và Bff (`/health/live`, `/health/ready`).
