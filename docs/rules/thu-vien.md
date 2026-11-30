# Thư viện được duyệt

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-THU-VIEN |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi người và AI agent thêm, nâng, thay phụ thuộc của base_auth và dự án tạo từ template |
| Căn cứ | ADR-0007 (tập giấy phép, danh sách cấm), ADR-0008 → ADR-0015, ADR-0019; `00-nguyen-tac-lam-viec.md` NTLV-CAM-12; `kien-truc-backend.md` KTB-PT-02, KTB-AT-25, KTB-TEST-01; `kien-truc-frontend.md` KTF-IMP-03; `git-ci.md` GCI-CI-05 |
| Ngày tra cứu | 2026-11-29 |

## 0. Cách đọc

- Mã luật `TV-<NHÓM>-<SỐ>`: `QT` (quy tắc chung), `QY` (quy trình đề xuất). Mọi luật BẮT BUỘC.
- Cột **XM** (xác minh bằng tìm kiếm web ngày 2026-11-29): `Đ` = đã xác minh; `CHƯA XÁC MINH` = giấy phép/phiên bản lấy từ tài liệu dự án hoặc hiểu biết chung, chưa có nguồn độc lập. Dòng chưa xác minh được job CI giấy phép (mục 5) xác nhận khi gói vào repo; kết quả CI khác bảng thì bảng sai, sửa theo TV-QY-04.
- Cột **Phiên bản chính**: chỉ ghi khi có nguồn; không có nguồn thì `ghim ở GD2` (giá trị thật nằm ở `Directory.Packages.props`, `package-lock.json`, `dotnet-tools.json`).
- Tên gói theo họ gói (`Microsoft.EntityFrameworkCore.`) hiểu theo NTLV-CAM-12 mục "Họ gói".

## 1. Quy tắc chung

- **TV-QT-01** — Tệp máy đọc được duy nhất có hiệu lực là `docs/adr/thu-vien-duoc-duyet.json` (NTLV-CAM-12). Bảng ở tài liệu này là bản đọc của người: mỗi dòng phải có bản ghi tương ứng trong JSON. Hai bên lệch nhau → JSON thắng, báo agent quản lý sửa tài liệu. Tới khi `GD2-CI-01` tạo JSON, bảng của tài liệu này có hiệu lực.
- **TV-QT-02** — Tập giấy phép theo tầng, theo ADR-0007:
  - Phụ thuộc trực tiếp: D = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`} + ngoại lệ có tên `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` (`PostgreSQL`).
  - Gián tiếp trong sản phẩm: G = D ∪ {`ISC`, `0BSD`, `BlueOak-1.0.0`, `PostgreSQL`, `CC0-1.0`, `Unlicense`}.
  - Gián tiếp chỉ build/test: G ∪ {`MPL-2.0`, `CC-BY-4.0`}, dùng nguyên bản.
  - Dịch vụ container: giấy phép nguồn mở được OSI công nhận, dùng nguyên bản, không cần khóa giấy phép.
  - Image cơ sở Docker (`FROM`; tầng riêng, **không** theo tập D, G, không xét giấy phép từng gói hệ điều hành; ADR-0007 QĐ 9, QD-027): chỉ image chính thức của Microsoft (`mcr.microsoft.com/dotnet/*` chiseled), image Node/nginx chính thức, hoặc distroless/chiseled từ nhà phân phối uy tín; ghim digest; quét Trivy `image` bắt buộc; ngoài danh mục này cần ADR.
- **TV-QT-03** — Phiên bản ghim chính xác: NuGet qua Central Package Management (cấm `VersionOverride`, cấm `Version` trong `.csproj`); npm ghi phiên bản trong `package.json` và commit `package-lock.json`; Action ghim SHA commit đầy đủ; image ghim digest.
- **TV-QT-04** — Mọi gói `Aspire.*` cùng một phiên bản; `Aspire.Hosting.*` chỉ AppHost và project test AppHost tham chiếu; không dùng gói client `Aspire.<Dịch vụ>.*` (ADR-0019 QĐ 8).
- **TV-QT-05** — Phiên bản chính của `@angular/material`, `@angular/cdk`, `@ngrx/signals`, `@angular/material-date-fns-adapter` bằng phiên bản chính của `@angular/core`; nâng bằng `ng update` cùng lúc (ADR-0014 QĐ 1, ADR-0015 QĐ 9).
- **TV-QT-06** — Thư viện chỉ được dùng đúng phạm vi ghi ở cột Ràng buộc; dùng ngoài phạm vi là thêm phụ thuộc mới (TV-QY-01).
- **TV-QT-07** — Danh sách cấm (mục 4) thắng họ gói và thắng bản ghi trong bảng.

## 2. Backend (NuGet và công cụ .NET)

Đích: .NET 10 (SDK 10.0.401 trở lên, ghim `global.json`, ADR-0019 QĐ 9).

### 2.1 Ứng dụng

| Thư viện | Mục đích | Giấy phép | Phiên bản chính | Ràng buộc | XM |
|---|---|---|---|---|---|
| `Mediator.Abstractions` (martinothamar) | Interface `ICommand`, `IQuery`, `ISender`, `IPipelineBehavior` | `MIT` | 3.x (3.0.2 thấy trên NuGet) | Mọi project nguồn cần interface; chỉ dùng tính năng ở ADR-0008 QĐ 2; ADR-0008 | CHƯA XÁC MINH (giấy phép và hỗ trợ .NET 10) |
| `Mediator.SourceGenerator` | Bộ sinh mã mediator | `MIT` | 3.x | **Chỉ** `BaseAuth.Api` tham chiếu (ADR-BE-03); ADR-0008 | CHƯA XÁC MINH |
| `FluentValidation` | Validator command/query | `Apache-2.0` | ghim ở GD2 | `BuildingBlocks.Application` và `M.Application`; không đổi sang `FluentAssertions` (khác gói) | CHƯA XÁC MINH (tìm kiếm chỉ cho biết không đổi giấy phép) |
| `Riok.Mapperly` | Ánh xạ trong bộ nhớ, bắt buộc hai chiều | `Apache-2.0` | 4.x (4.3.1) | `M.Application` ở lớp `<KhaiNiem>Mapper`; `Domain` không tham chiếu (KTB-AT-08); ADR-0009 | Đ (giấy phép, netstandard2.0 không phụ thuộc) |
| `Quartz`, `Quartz.Extensions.Hosting` | Tác vụ nền, job store ADO.NET cluster | `Apache-2.0` | 4.x | Scheduler trong host Api; không RAM store ngoài unit test; ADR-0011 | CHƯA XÁC MINH |
| `Microsoft.EntityFrameworkCore.` (họ) | ORM | `MIT` | 10.x | Trừ `.InMemory`, `.Sqlite` (cấm); `Application` không tham chiếu trừ `M.Application` theo ADR-BE-06 | CHƯA XÁC MINH |
| `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` | Provider PostgreSQL | `PostgreSQL` | 10.x | Ngoại lệ có tên ADR-0007 QĐ 3, cần chủ dự án duyệt | CHƯA XÁC MINH |
| `EFCore.NamingConventions` | Đặt tên snake_case | `Apache-2.0` | ghim ở GD2 | `BuildingBlocks.Infrastructure` | CHƯA XÁC MINH |
| `Microsoft.Extensions.Caching.Hybrid` | HybridCache | `MIT` | 10.x | `BuildingBlocks.Application` | CHƯA XÁC MINH |
| `Microsoft.Extensions.Caching.StackExchangeRedis`, `StackExchange.Redis` | Bộ nhớ đệm phân tán, client giao thức Redis | `MIT` | ghim ở GD2 | Chạy với máy chủ vai trò `valkey` (mục 2.4; QD-025) | CHƯA XÁC MINH |
| `OpenIddict.` (họ) | Máy chủ OIDC tự host | `Apache-2.0` | ghim ở GD2 | Chỉ `DinhDanh.Infrastructure` và host Api (KTB-AT); ADR-0005 | CHƯA XÁC MINH |
| `Microsoft.AspNetCore.Identity.*` | Tài khoản, băm mật khẩu (`PasswordHasher<TaiKhoan>`), TOTP, passkey | `MIT` | 10.x | Chỉ `DinhDanh`; không thêm thư viện WebAuthn bên thứ ba; `Otp.NET` chỉ khi có ADR (ADR-0005, ADR-0012) | CHƯA XÁC MINH |
| `Microsoft.AspNetCore.Authentication.OpenIdConnect` | Handler OIDC của BFF | `MIT` | 10.x | Chỉ host `BaseAuth.Bff` (KTB-BFF-01) | CHƯA XÁC MINH |
| Gói lưu khóa Data Protection trong Valkey (giao thức Redis) | Khóa Data Protection dùng chung Bff/Api (KTB-BFF-01, BM-MM-05) | CHƯA XÁC MINH | CHƯA XÁC MINH | Chọn gói và ghi bản ghi ở GD2 | CHƯA XÁC MINH |
| Client LDAP cho `GD3-DINHDANH-09` | Đăng nhập ngoài LDAP/AD (tùy chọn) | CHƯA XÁC MINH | CHƯA XÁC MINH | Chọn bằng ADR trước khi gói bắt đầu (QD-013) | CHƯA XÁC MINH |
| `Yarp.ReverseProxy` | Reverse proxy của BFF | `MIT` | ghim ở GD2 | Chỉ host `BaseAuth.Bff`; ADR-0006 | CHƯA XÁC MINH |
| `AWSSDK.S3` | Client giao thức S3 | `Apache-2.0` | ghim ở GD2 | Chỉ `TepTin.Infrastructure`; địa chỉ kiểu đường dẫn; ADR-0013 QĐ 1 | CHƯA XÁC MINH |
| `Asp.Versioning.Http` | Phiên bản hóa API | `MIT` | ghim ở GD2 | `BuildingBlocks.Api` | CHƯA XÁC MINH |
| `Microsoft.AspNetCore.OpenApi` | Sinh `/openapi/v1.json` | `MIT` | 10.x | `BuildingBlocks.Api`; map theo `api.md` API-20 | CHƯA XÁC MINH |
| Gói giao diện tài liệu API cho `/scalar` | Trang Scalar | CHƯA XÁC MINH | CHƯA XÁC MINH | Chỉ `Development`; chọn gói và ghi bản ghi ở GD2 | CHƯA XÁC MINH |
| `Microsoft.Extensions.Http.Resilience` | Resilience HTTP | `MIT` | 10.x | Qua `ServiceDefaults` | CHƯA XÁC MINH |
| `Serilog` (+ `Serilog.AspNetCore`, `Serilog.Formatting.Compact`) | Ghi log JSON ra Console | `Apache-2.0` | 4.x | Provider log duy nhất của Api, Bff (`nhat-ky.md`) | CHƯA XÁC MINH |
| `Serilog.Sinks.OpenTelemetry` | Sink OTLP | `Apache-2.0` | ghim ở GD2 | Phiên bản không chứa `-` (`nhat-ky.md`) | CHƯA XÁC MINH |
| `OpenTelemetry.` (họ) | Trace, metric, log | `Apache-2.0` | ghim ở GD2 | Qua `ServiceDefaults`; không xuất khi không cấu hình OTLP (ADR-0019 QĐ 2) | CHƯA XÁC MINH |
| Gói health check PostgreSQL và Valkey (giao thức Redis) | Health check | CHƯA XÁC MINH | CHƯA XÁC MINH | Chọn ở `GD2-BB-03`; tên gói ghi vào bản ghi tại đó | CHƯA XÁC MINH |

### 2.2 Kiểm thử

| Thư viện | Mục đích | Giấy phép | Phiên bản chính | Ràng buộc | XM |
|---|---|---|---|---|---|
| `xunit.v3` | Khung test | `Apache-2.0` | 3.x | Mọi project test .NET | Đ |
| `NSubstitute` | Giả lập | `BSD-3-Clause` | ghim ở GD2 | Project test | Đ |
| `Shouldly` | Khẳng định | `BSD-3-Clause` | ghim ở GD2 | Project test; chọn theo KTB-TEST-01 thay `AwesomeAssertions` | Đ |
| `Bogus` | Dữ liệu giả | `MIT` | ghim ở GD2 | Project test | CHƯA XÁC MINH |
| `ArchUnitNET` | Test kiến trúc | `Apache-2.0` | ghim ở GD2 | Chỉ `BaseAuth.ArchitectureTests`; thay `NetArchTest` (KTB-TEST-01) | CHƯA XÁC MINH |
| `Microsoft.CodeAnalysis.CSharp` | Luật cú pháp trong test kiến trúc (KTB-AT-23) | `MIT` | ghim ở GD2 | Chỉ project test | CHƯA XÁC MINH |
| `Testcontainers`, `Testcontainers.PostgreSql` | Container thật trong test | `MIT` | 4.x (4.11) | Cùng phiên bản chính PostgreSQL với production (KTB-TEST-04) | Đ (MIT qua một nguồn phụ) |
| `Respawn` | Dọn dữ liệu giữa test | `MIT` | ghim ở GD2 | `BaseAuth.Api.IntegrationTests` | CHƯA XÁC MINH |
| `WireMock.Net` | Giả HTTP | `Apache-2.0` | 2.x | Api giả cho BFF test, dịch vụ ngoài | CHƯA XÁC MINH |
| `Verify` (gói tích hợp xUnit) | Snapshot | `MIT` | ghim ở GD2 | Project integration test; tên gói chính xác ghi ở GD2 | CHƯA XÁC MINH |
| `Microsoft.AspNetCore.Mvc.Testing` | `WebApplicationFactory` | `MIT` | 10.x (10.0.13) | Project integration test; thuộc danh sách duyệt mục test (QD-032 (c)) | Đ (nuspec gói 10.0.13 khôi phục từ nuget.org: `MIT`, 2026-11-30) |
| `Aspire.Hosting.Testing` | Test tập tài nguyên AppHost | `MIT` | cùng phiên bản `Aspire.*` | Chỉ `BaseAuth.AppHost.UnitTests` (dev); ADR-0019 QĐ 7 | CHƯA XÁC MINH |
| `ReportGenerator` | Ngưỡng coverage (CI) | `Apache-2.0` | ghim ở GD2 | `dotnet tool` | CHƯA XÁC MINH |

### 2.3 Analyzer và công cụ

| Thư viện | Mục đích | Giấy phép | Phiên bản chính | Ràng buộc | XM |
|---|---|---|---|---|---|
| `Microsoft.CodeAnalysis.BannedApiAnalyzers` | Cấm API (`BannedSymbols.txt`) | `MIT` | ghim ở GD2 | `GlobalPackageReference` | CHƯA XÁC MINH |
| `Microsoft.CodeAnalysis.PublicApiAnalyzers` | `PublicAPI.Shipped.txt` / `Unshipped.txt`, RS0016/RS0017 | `MIT` | ghim ở GD2 | Chỉ project phát hành thành package (GD7-GOI-01) | CHƯA XÁC MINH |
| `Meziantou.Analyzer` | Analyzer | `MIT` | ghim ở GD2 | `GlobalPackageReference` (`git-ci.md` GCI-CI-05) | CHƯA XÁC MINH |
| `Roslynator.Analyzers` | Analyzer | `Apache-2.0` | ghim ở GD2 | `GlobalPackageReference`; gói chính xác ghi ở GD2 | CHƯA XÁC MINH |
| `dotnet-ef` | Migration | `MIT` | 10.x | `dotnet tool` trong `dotnet-tools.json` | CHƯA XÁC MINH |
| `CycloneDX` (dotnet tool) | SBOM | `Apache-2.0` | ghim ở GD2 | Khi phát hành (`release.yml`) | CHƯA XÁC MINH |
| `Aspire.Hosting.` (họ) | AppHost môi trường dev | `MIT` | một phiên bản cho mọi `Aspire.*` | **Chỉ Development**; không vào image `api`/`bff`; ADR-0019 | CHƯA XÁC MINH |

### 2.4 Dịch vụ container và công cụ chạy riêng (ADR-0007 QĐ 5)

| Thành phần | Mục đích | Giấy phép | Phiên bản | Ràng buộc | XM |
|---|---|---|---|---|---|
| PostgreSQL | CSDL | `PostgreSQL` | ghim ở GD2 | Cùng phiên bản ở AppHost, compose, Testcontainers (ADR-0019 QĐ 4) | CHƯA XÁC MINH |
| Valkey (vai trò `valkey`) | Cache, phiên BFF | `BSD-3-Clause` | ghim ở GD2 | Chốt 2026-11-29 (QD-025, ADR-0007 QĐ 5); thay Redis server (Redis 8 không còn giấy phép BSD); tên service `valkey`; client `StackExchange.Redis` + HybridCache giữ nguyên | CHƯA XÁC MINH |
| ClamAV | Quét malware qua `clamd` | `GPL-2.0-only` | ghim ở GD2 | Container riêng, dùng nguyên bản, giao tiếp `INSTREAM` qua TCP (ADR-0013) | CHƯA XÁC MINH |
| SeaweedFS (vai trò `kho-doi-tuong`) | Kho đối tượng S3 | `Apache-2.0` | ghim ở GD2 | Chốt 2026-11-29 (QD-025, ADR-0013 QĐ 3); chế độ một tiến trình, bản Enterprise không dùng; mã chỉ dùng client S3 chuẩn `AWSSDK.S3`; cấm MinIO (mục 4.2) | Đ |
| `rclone` | Sao lưu kho đối tượng bằng giao thức S3 (`GD5-SAOLUU-01`, thay `mc mirror`) | `MIT` | ghim ở GD2 | Binary tải theo phiên bản ghim, kiểm SHA-256; chỉ script sao lưu (ADR-0013 QĐ 9) | CHƯA XÁC MINH |
| Mailpit | SMTP giả | `MIT` | ghim ở GD2 | Chỉ dev và test | CHƯA XÁC MINH |

## 3. Frontend và công cụ repo (npm)

Đích: Angular 22 (Node 24, TypeScript 6 — Angular 22 bỏ hỗ trợ TypeScript ≤ 5.9; Đ), zoneless, signals.

| Thư viện | Mục đích | Giấy phép | Phiên bản chính | Ràng buộc | XM |
|---|---|---|---|---|---|
| `@angular/core`, `common`, `router`, `forms`, `platform-browser`, `cli`, `build` | Khung ứng dụng | `MIT` | 22 | Không `zone.js`, `@angular/ssr`, `@angular/platform-server`, `@angular/localize` (KTF-IMP-03) | Đ (phiên bản), CHƯA XÁC MINH (giấy phép) |
| `typescript` | Ngôn ngữ | `Apache-2.0` | 6 | Theo yêu cầu Angular 22 | Đ (phiên bản), CHƯA XÁC MINH (giấy phép) |
| `rxjs` | Ranh giới bất đồng bộ | `Apache-2.0` | ghim ở GD2 | Không giữ trạng thái bằng `BehaviorSubject`; hậu tố `$` (ADR-0015 QĐ 8) | CHƯA XÁC MINH |
| `@angular/material`, `@angular/cdk` | Thư viện giao diện (phương án ADR-0014) | `MIT` | 22 | Chốt 2026-11-29 (QD-026, ADR-0014 đã chấp nhận; mục 6.1) | CHƯA XÁC MINH |
| `@angular/material-date-fns-adapter` | Bộ điều hợp ngày, locale `vi` | `MIT` | 22 | Đi cùng `@angular/material` | CHƯA XÁC MINH |
| `tailwindcss` (+ plugin PostCSS/Vite đi kèm) | Bố cục, tiện ích; v4 | `MIT` | 4 | Một nguồn token màu/khoảng cách với theme; gián tiếp `lightningcss` (`MPL-2.0`, chỉ build, ADR-0007 QĐ 4) | CHƯA XÁC MINH |
| `@ngrx/signals` | SignalStore | `MIT` | 22 | Không `@ngrx/store`, `effects`, `entity` (ADR-0015) | CHƯA XÁC MINH (cả việc phát hành bản 22) |
| `@jsverse/transloco` | i18n | `MIT` | ghim ở GD2 | Không `@ngx-translate/*` (ADR-FE-07) | CHƯA XÁC MINH |
| `date-fns` | Ngày giờ, locale `vi` | `MIT` | ghim ở GD2 | Không `moment`, `dayjs`, `luxon` | CHƯA XÁC MINH |
| `@date-fns/tz` | Múi giờ `Asia/Ho_Chi_Minh` | `MIT` | ghim ở GD2 | KTF-I18N-05; thêm cùng `date-fns` | CHƯA XÁC MINH |
| `@microsoft/signalr` | Client SignalR (hub `ThongBao`) | `MIT` | ghim ở GD2 | Chỉ `thong-diep-hub.service.ts`; tên gói chưa chốt trong tài liệu khác | CHƯA XÁC MINH |
| `openapi-typescript` | Sinh kiểu `api.generated.ts` từ OpenAPI | `MIT` | 7.x (7.13.0) | ADR-0022 đã chấp nhận 2026-11-30 (QD-033); chỉ sinh kiểu (KTF-HTTP-03); CI `api-client-sync`; cài ở `GD4-FE-01` mục 9, chưa có trong `package.json` | CHƯA XÁC MINH |
| `dompurify` | Làm sạch HTML | `Apache-2.0` hoặc `MPL-2.0` (`OR`) | ghim ở GD2 | **Chỉ khi có ADR** cho vị trí hiển thị HTML (KTF-AN-06); nằm trong Trusted Types policy duy nhất; dùng nhánh `Apache-2.0` | CHƯA XÁC MINH |
| `vitest` | Khung test | `MIT` | ghim ở GD2 | Builder `@angular/build:unit-test` | CHƯA XÁC MINH |
| `@testing-library/angular` | Test component | `MIT` | ghim ở GD2 | `*.spec.ts` | CHƯA XÁC MINH |
| `msw` | Giả HTTP ở tầng mạng | `MIT` | ghim ở GD2 | Cách duy nhất giả HTTP trong test FE | CHƯA XÁC MINH |
| `@playwright/test` | e2e | `Apache-2.0` | ghim ở GD2 | `forbidOnly: true`, `retries: 0` (NTLV-CAM-02) | CHƯA XÁC MINH |
| `cross-env` | Biến `TZ` cho script `test:tz` | `MIT` | ghim ở GD2 | Chỉ thêm nếu builder Vitest không nhận `TZ` trực tiếp (GD2-FE-01 xác minh) | CHƯA XÁC MINH |
| `eslint`, `angular-eslint`, `typescript-eslint` | Lint | `MIT` | ghim ở GD2 | Bắt buộc | CHƯA XÁC MINH |
| `eslint-plugin-boundaries` | Luật vùng thư mục | `MIT` | ghim ở GD2 | Không sửa `eslint.config.js` khi thêm feature | CHƯA XÁC MINH |
| `@vitest/eslint-plugin` | Lint test Vitest | `MIT` | ghim ở GD2 | Chỉ thêm theo bảng này (NTLV-CAM-02) | CHƯA XÁC MINH |
| `eslint-plugin-testing-library`, `eslint-plugin-playwright` | Lint test | `MIT` | ghim ở GD2 | `devDependencies` | CHƯA XÁC MINH |
| `prettier` | Định dạng | `MIT` | ghim ở GD2 | `npx prettier --check .` | CHƯA XÁC MINH |
| `husky`, `lint-staged`, `@commitlint/cli`, `@commitlint/config-conventional` | Hook git (package.json gốc repo, chỉ `devDependencies`) | `MIT` | ghim ở GD2 | `git-ci.md` | CHƯA XÁC MINH |
| `@cyclonedx/cyclonedx-npm` | SBOM | `Apache-2.0` | ghim ở GD2 | Khi phát hành | CHƯA XÁC MINH |
| `actionlint` | Kiểm workflow GitHub | `MIT` | ghim ở GD2 | Binary tải theo phiên bản ghim, kiểm SHA-256 (`ci-common.yml`) | CHƯA XÁC MINH |

### 3.1 Công cụ CI (GitHub Action, binary)

| Công cụ | Giấy phép | Ràng buộc | XM |
|---|---|---|---|
| gitleaks (CLI) | `MIT` | Chạy binary phát hành, kiểm SHA-256; **không** `gitleaks/gitleaks-action` (EULA thương mại, `git-ci.md` GCI-CI-05) | CHƯA XÁC MINH |
| Trivy (`image`, `config`) | `Apache-2.0` | Ghim phiên bản/SHA (bài học sự cố `trivy-action` 03/2026, `git-ci.md`) | CHƯA XÁC MINH |
| OWASP ZAP | `Apache-2.0` | Trước phát hành | CHƯA XÁC MINH |
| `github/codeql-action` | `MIT` | Chỉ khi CH-17 kết luận A hoặc B | CHƯA XÁC MINH |
| OSV-Scanner | CHƯA XÁC MINH | Bổ sung ở `GD6-QUET-01`, cần ADR bộ công cụ quét | CHƯA XÁC MINH |

## 4. Danh sách cấm

Danh sách cấm thắng họ gói và bản ghi (TV-QT-07). Gói cấm xuất hiện trong `Directory.Packages.props`, `.csproj`, `package.json`, `dotnet-tools.json`, `uses:`, `FROM`, `image:` làm job `dependency-allowlist` đỏ.

### 4.1 Cấm theo quyết định chủ dự án — chỉ chủ dự án gỡ

| Gói | Phiên bản cấm | Tình trạng giấy phép đã tra | XM |
|---|---|---|---|
| `MediatR` | ≥ 13.0.0 | Giấy phép thương mại của Lucky Penny Software từ 13.0.0; ra mắt 2025-07-02; bản < 13.0.0 vẫn `MIT`. Đã có bản 15.0.0 trên NuGet; vẫn cấm | Đ |
| `AutoMapper` | ≥ 15.0.0 | Song giấy phép: thương mại hoặc `RPL-1.5` (copyleft); bản < 15.0.0 `Apache-2.0`. Đã có bản 16.x; vẫn cấm | Đ |
| `MassTransit` | ≥ 9.0.0 | v9 giấy phép thương mại (phát hành dự kiến Q1 2026); v8 còn mã nguồn mở. Mốc `9.0.0` suy từ "v9" | Đ (v9 thương mại), CHƯA XÁC MINH (số bản vá đầu tiên) |
| `FluentAssertions` | ≥ 8.0.0 | v8.0 giấy phép trả phí cho mục đích thương mại; bản < 8 `Apache-2.0` | Đ |
| `Duende.*` (gồm IdentityServer) | mọi bản | Giấy phép thương mại | CHƯA XÁC MINH |
| Keycloak, Duende IdentityServer | mọi hình thức (gói, image, dịch vụ ngoài) | Quyết định đã chốt về xác thực (NTLV-GP-05) | — |

### 4.2 Cấm theo ADR hoặc quy tắc — đổi bằng ADR mới được duyệt

| Gói | Căn cứ |
|---|---|
| `MediatR` < 13.0.0, `AutoMapper` < 15.0.0 | ADR-0008, ADR-0009; KTB-PT-02 cấm theo tên gói |
| `Hangfire*` (`Hangfire.Core` là `LGPL-3.0`) | ADR-0007 QĐ 6, ADR-0011 |
| Wolverine làm outbox; `DotNetCore.CAP` | ADR-0010 |
| `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` | KTB-PT-02, KTB-TEST-04 |
| `QuestPDF` (Community có điều kiện doanh thu) | ADR-0007 QĐ 6; dùng được chỉ khi có ADR riêng |
| `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui` (PrimeUI License: điều kiện doanh thu, bắt buộc khóa giấy phép, cấm phân phối lại; đã tra ngày 2026-11-29 trên bản 22.1.6, 19.1.4, 20.x, 21.x) | ADR-0007 QĐ 6, ADR-0014 QĐ 5 (đã chấp nhận, QD-026) — xem 6.1 |
| `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngxs/*`, `@datorama/akita`, `@ngneat/elf`, `@tanstack/*-query*` | ADR-0015 QĐ 8 |
| `zone.js`, `@angular/ssr`, `@angular/platform-server`, `@angular/localize`, `@ngx-translate/*`, `moment`, `dayjs`, `luxon`, `angular-oauth2-oidc`, `angular-auth-oidc-client`, `oidc-client-ts` và mọi thư viện OIDC/OAuth phía trình duyệt | KTF-IMP-03 |
| `SonarAnalyzer.CSharp` ("SONAR Source-Available License v1.0") | Không bản ghi và không dùng (CH-01 (B), kết luận 2026-11-30) |
| Redis server ≥ 7.4 (`RSALv2`/`SSPLv1`/`AGPLv3`; Redis 8 không còn giấy phép BSD), MinIO mọi hình thức: image, SDK `Minio`, công cụ `mc` (`AGPL-3.0`, ngừng phát hành bản cộng đồng) | ADR-0007 QĐ 5, QĐ 6, ADR-0013 QĐ 3, 9 (QD-025) |
| `gitleaks/gitleaks-action`, Semgrep (`LGPL-2.1`, bộ luật không mở) | `git-ci.md` GCI-CI-05 |

## 5. Công cụ kiểm giấy phép và cổng CI

- **TV-QT-08** — Công cụ liệt kê giấy phép cho NuGet (`license-nuget`) và npm (`license-npm`) **chưa được chọn**: do ADR "Công cụ kiểm tra giấy phép" chốt ở `GD2-CI-01`. Ràng buộc: chính công cụ thuộc tập D; chấp nhận biểu thức `OR` khi một vế thuộc D, `AND` khi mọi vế thuộc tập áp dụng.
- **TV-QT-09** — Job CI đạt khi đồng thời: (1) mọi phụ thuộc trực tiếp có bản ghi (tên chính xác hoặc họ gói) và giấy phép thuộc D hoặc ngoại lệ có tên; (2) gián tiếp trong sản phẩm thuộc G; (3) gián tiếp chỉ build/test thuộc G ∪ {`MPL-2.0`, `CC-BY-4.0`}; (4) bundle `wwwroot` không chứa mã gói của (3); (5) không gói nào thuộc mục 4.
- **TV-QT-10** — Gói khai báo `SEE LICENSE IN …` hoặc không có trường giấy phép bị coi là không đạt cho tới khi reviewer đọc tệp giấy phép và thêm dòng phân loại thủ công có lý do (ADR-0007, rủi ro còn lại).
- **TV-QT-11** — Dependabot/Renovate (nếu dùng) không tự merge; chỉ PR minor/patch; nâng major theo NTLV-GP-03 (`git-ci.md`).

## 6. Điểm mở đã chốt (2026-11-29) và mục còn chờ

### 6.1 Thư viện giao diện frontend (ADR-0014, QD-026)

| Phương án | Giấy phép | Trạng thái |
|---|---|---|
| PrimeNG + Tailwind CSS v4 (quyết định đã chốt ban đầu) | PrimeUI License (npm `primeng` 19–22: `SEE LICENSE IN LICENSE.md`, đã xác minh 2026-11-29; xem 4.2) | Loại (ADR-0007 QĐ 6) |
| Angular Material + `@angular/cdk` + Tailwind CSS v4 (ADR-0014) | `MIT` | **Đã chấp nhận** (QD-026) |

- **TV-QT-12** — Cấm `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui`; thư viện thành phần là `@angular/material` + `@angular/cdk` (ADR-0014 đã chấp nhận). Quay lại PrimeNG chỉ bằng ADR mới thay ADR-0007 QĐ 6 và ADR-0014 (ADR-0014 QĐ 6).

### 6.2 Máy chủ kho đối tượng S3 (ADR-0013, QD-025)

| Phương án | Giấy phép | Trạng thái |
|---|---|---|
| MinIO (quyết định đã chốt ban đầu) | `AGPL-3.0`; Community ngừng phát hành image/binary (ADR-0007) | Loại, cấm |
| SeaweedFS chế độ một tiến trình (ADR-0013 QĐ 3) | `Apache-2.0`; cổng S3 nằm trong binary chuẩn; bản Enterprise là sản phẩm trả phí riêng, không dùng | Đ; **Đã chấp nhận** (QD-025) |

- **TV-QT-13** — Mã chỉ phụ thuộc giao thức S3 qua client chuẩn `AWSSDK.S3` để đơn vị triển khai thay được bằng kho S3 khác; image kho đối tượng trong compose/AppHost/Testcontainers (SeaweedFS) không được ghim vào mã ngoài hằng phiên bản AppHost; tên service/tài nguyên là `kho-doi-tuong` (DT-KHAC-06, DT-TK-01, KTB-BFF-02), không `minio`. Sao lưu kho đối tượng bằng công cụ tương thích S3 (`rclone`), không `mc`. Đơn vị triển khai dùng máy chủ khác phải chạy bộ test tương thích S3 (ADR-0013 QĐ 8).

### 6.3 Mục chờ khác

- `MailKit` (SMTP, `MIT`, CHƯA XÁC MINH): chưa có bản ghi; cần ADR thư viện SMTP hoặc bản ghi theo `tien-do.md` mục 1.3.4 trước khi dùng.
- `ClosedXML` hay `MiniExcel`; `QuestPDF`: cần ADR trước khi gói việc dùng (NTLV-GP-03 mục 2).
- `SonarAnalyzer.CSharp`: không dùng (CH-01 (B), kết luận 2026-11-30).
- `dompurify`: chờ ADR vị trí hiển thị HTML.

## 7. Quy trình đề xuất thêm hoặc thay thư viện

- **TV-QY-01** — Cần ADR (NTLV-GP-03 mục 1) khi thêm bất kỳ phụ thuộc trực tiếp nào chưa có bản ghi (NuGet, npm kể cả `devDependencies`, `dotnet tool`, Action, image `FROM`, dịch vụ container) hoặc nâng major không đủ điều kiện ADR rút gọn. Gói con thuộc họ gói đã có bản ghi không cần ADR.
- **TV-QY-02** — ADR đề xuất ghi tối thiểu: tên chính xác; mục đích và slice/project dùng; giấy phép SPDX đọc từ tệp giấy phép của đúng phiên bản (không chỉ metadata); ít nhất hai phương án (kể cả "tự viết" và "không thêm"); xác nhận hỗ trợ .NET 10 hoặc Angular 22/Node 24; ngày phát hành gần nhất và lỗ hổng chưa vá (ngưỡng NTLV-CAM-03); phụ thuộc bắc cầu và giấy phép của chúng; tầng giấy phép áp dụng (D, G, QĐ 4, QĐ 5); điều kiện quay lại.
- **TV-QY-03** — Gói giấy phép ngoài tập áp dụng, hoặc thuộc mục 4: agent không được đề xuất gỡ cấm mục 4.1; mục 4.2 chỉ gỡ bằng ADR thay thế ADR/quy tắc gốc, chủ dự án duyệt.
- **TV-QY-04** — Sau khi ADR được duyệt, một PR riêng (NTLV-CAM-14) thêm bản ghi vào `docs/adr/thu-vien-duoc-duyet.json` và dòng vào bảng của tài liệu này, trước PR dùng gói. Cột XM chuyển `CHƯA XÁC MINH` → `Đ` chỉ khi có nguồn (tệp giấy phép trong gói hoặc kho mã).
- **TV-QY-05** — PR dùng gói ghi trong mô tả: SPDX từng gói thêm (kể cả bắc cầu mới), mã ADR/căn cứ, bản ghi JSON (`git-ci.md` mục mô tả PR dòng 9); phiên bản ghim theo TV-QT-03.
- **TV-QY-06** — Nâng major của gói đã có bản ghi: ADR rút gọn theo NTLV-GP-03 (mục nhật ký ghi phiên bản cũ → mới, SPDX, release notes, bảng thay đổi phá vỡ, SHA, CI xanh); cùng PR cập nhật cột phiên bản của bản ghi JSON. Vùng nhạy cảm (xác thực, mật mã, OpenIddict, Identity, YARP) luôn cần ADR đầy đủ.
- **TV-QY-07** — Gói đổi giấy phép ở bản vá hoặc minor chỉ vào repo qua PR nơi `license-nuget`/`license-npm` chạy lại; job đỏ thì không merge, không ghim lùi bằng `VersionOverride`.

## 8. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Áp quyết định của quản lý dự án theo ủy quyền: Valkey, SeaweedFS, `rclone`, cấm MinIO/Redis server (QD-025); Angular Material (QD-026); tầng image cơ sở (QD-027) | Quản lý dự án theo ủy quyền của chủ dự án |
