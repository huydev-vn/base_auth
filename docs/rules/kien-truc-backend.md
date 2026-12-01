# Kiến trúc backend

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-KIEN-TRUC-BE |
| Phiên bản | 1.9 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | `src/backend/`, cấu trúc monorepo, Dockerfile, cấu hình triển khai của base_auth và dự án tạo từ template |
| Đi kèm | [`dat-ten.md`](./dat-ten.md), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md), [`api.md`](./api.md), [`kien-truc-frontend.md`](./kien-truc-frontend.md), [ADR](../adr/README.md) |

## 0. Cách đọc

- Mã `KTB-<NHÓM>-<SỐ>`, **BẮT BUỘC**, vi phạm không merge. *KC* = kiểm chứng; công cụ tự động dựng ở giai đoạn 2, trước đó reviewer kiểm thủ công theo đúng tiêu chí. Test kiến trúc: mục 14.
- Tài liệu này quyết định **cấu trúc**; `dat-ten.md` quyết định **cách viết tên**; `api.md` quyết định **hành vi HTTP** (`API-<SỐ>`). Tên chưa có trong từ điển: mục 16.
- `<TenModule>` ∈ tập M (từ điển 9.1); `<module_snake>`/`<module-kebab>` là dạng snake/kebab; `<TenDuAn>` theo DT-NET-10. `M`, `N` = hai module khác nhau bất kỳ; `Foundation` = tầng nền dùng chung `BaseAuth.Foundation.*` (trước 2026-12-01 tên `BuildingBlocks`, viết tắt `BB`; QD-034, ADR-0024). Mã luật `KTB-BB-*` và mã gói `GD2-BB-*` giữ nguyên làm mã ổn định.

## 1. Quyết định kiến trúc

- **ADR-BE-01 — Modular monolith.** 8 module hệ thống + module nghiệp vụ trong **một** tiến trình `BaseAuth.Api` (`<TenDuAn>.Api`), **một** DB PostgreSQL, mỗi module một schema. Ranh giới cưỡng chế bằng tham chiếu project và test kiến trúc. Quyền DB **không** cưỡng chế ranh giới module (không tách role theo module — QD-024; một role ứng dụng DML mọi schema; KTB-DL-03, KTB-DL-06, CSDL-26), chỉ cưỡng chế "không DDL" và, riêng schema `nhat_ky`, "nhật ký chỉ thêm" (REVOKE + trigger, NK-14). Host thứ hai `BaseAuth.Bff` chỉ làm BFF. Loại: microservices, monolith không chia module.
- **ADR-BE-02 — 4 project/module** (`Domain`, `Application`, `Infrastructure`, `Contracts`), không tầng `Api`; `<Slice>Endpoint` nằm trong `Features/<Slice>/` của `Application`. Endpoint giao thức do thư viện điều khiển (`/connect/authorize`, `/connect/logout`, hub SignalR) là adapter trong `M.Infrastructure/Endpoints/` theo KTB-TANG-05 (DT-TRON-04, DT-TRON-07, KTB-AT-29).
- **ADR-BE-03 — Mediator (martinothamar, MIT).** Project nguồn chỉ tham chiếu `Mediator.Abstractions`; **chỉ** host Api tham chiếu `Mediator.SourceGenerator` (KTB-AT-24). Cấm MediatR; loại Wolverine. Handler thiếu/trùng phải là lỗi biên dịch (chẩn đoán bộ sinh mã + `TreatWarningsAsErrors`).
- **ADR-BE-04 — Outbox/Inbox tự viết** trong `Foundation.Infrastructure`; bảng nằm **trong schema từng module**, ánh xạ trong `<TenModule>DbContext` (DT-DB-08). Mục 8. Loại: Wolverine outbox, DotNetCore.CAP, gọi trực tiếp handler module khác. Base tự chịu integration test: ghi nguyên tử, thử lại, không giao trùng khi nhiều bản sao Api chạy song song, inbox chặn lặp.
- **ADR-BE-05 — Result cho lỗi dự kiến, exception cho lỗi bất thường.** `LoiMien` mang mã lỗi DT-KHAC-01 và **loại lỗi miền** (không phải mã HTTP); mã HTTP chọn ở `ToHttpResult` (KTB-LOI-03).
- **ADR-BE-06 — `Application` dùng EF Core qua `I<TenModule>DbContext`, không repository chung.** Interface chỉ gồm `DbSet<T>` aggregate root và `SaveChangesAsync`; đọc: projection `Select` sang DTO + `AsNoTracking`; ghi: nạp aggregate, gọi phương thức miền, `SaveChangesAsync` một lần. `Application` tham chiếu `Microsoft.EntityFrameworkCore` (lõi), **không** `Npgsql.*`. Chỉ tạo `I<KhaiNiem>Repository` (interface ở `Application`, cài đặt ở `Infrastructure/Persistence`) khi logic nạp aggregate dùng lại ở ≥ 2 slice; cấm `IRepository<T>` chung. Test truy vấn bằng PostgreSQL thật (KTB-TEST-04).
- **ADR-BE-07 — Đăng ký module tường minh** trong `Program.cs`; không quét assembly.
- **ADR-BE-08 — Quartz.NET (Apache-2.0)**, job store ADO.NET PostgreSQL cluster, bảng ở schema `tac_vu_nen`; mỗi lần kích hoạt chạy trên một bản sao. Cấm Hangfire (LGPL-3.0).
- **ADR-BE-09 — BFF là host riêng dùng YARP**, điểm vào duy nhất của trình duyệt: phục vụ tệp tĩnh Angular (CSP nonce), OIDC authorization code + PKCE với OpenIddict của Api (confidential client), token giữ phía máy chủ, cookie `__Host-<maduan>-bff` (HttpOnly, Secure, SameSite=Strict), chuyển tiếp `/api/**`, `/hubs/**` kèm access token, và `/connect/authorize`, `/connect/logout` cùng route ẩn danh đăng nhập (ADR-0006 QĐ 4). `/connect/token`, `/connect/revoke`, `/connect/introspect` không bao giờ lộ qua origin BFF. Cấm Duende BFF; cấm SPA giữ token.
- **ADR-BE-10 — Aspire chỉ cho dev.** `BaseAuth.AppHost` (PostgreSQL, Valkey, kho đối tượng S3 (SeaweedFS), Mailpit, ClamAV, Api, Bff, dev server Angular); `BaseAuth.ServiceDefaults`: OpenTelemetry, health check, service discovery, resilience HTTP. Staging/production chạy Docker Compose (`deploy/`).
- **ADR-BE-11 — Phân phối.** `Foundation.*` + 8 module hệ thống là NuGet nội bộ (GitHub Packages); khung dự án (solution, host, AppHost, ServiceDefaults, cấu hình, `deploy/`, frontend) là template `dotnet new`. Không `InternalsVisibleTo` giữa module (KTB-AT-35); module chỉ lộ qua `Contracts` và `<TenModule>ModuleExtensions`.

## 2. Cấu trúc monorepo

**KTB-CAU-01 — Thư mục gốc.** Repo gồm đúng các mục sau, ngoài ra chỉ thêm theo quy tắc đóng:
- Gốc: `.github/` (`workflows/*.yml` theo `git-ci.md`, `dependabot.yml`, `pull_request_template.md` NTLV-BC-01), `.husky/` (pre-commit lint-staged, commit-msg commitlint), `deploy/`, `docs/`, `src/`, `.editorconfig`, `.gitattributes`, `.gitignore`, `commitlint.config.mjs`, `global.json` (SDK 10.0.401, rollForward latestPatch), `nuget.config` (nuget.org + GitHub Packages, packageSourceMapping), `package.json`, `package-lock.json` (chỉ husky, lint-staged, commitlint), `README.md`.
- `deploy/`: `compose.yaml`, `compose.staging.yaml`, `compose.production.yaml`, `api.dockerfile`, `bff.dockerfile` (build Bff + frontend, chép dist vào `wwwroot`), `postgres/` (CSDL-26, KTB-DL-06; script: `GD2-TK-01`), `sao-luu/` (CSDL-28; `GD5-SAOLUU-01`).
- `docs/`: `adr/`, `ke-hoach/`, `rules/`, `tuan-thu/` (`ma-tran-cap-do-3.md`).
- `src/frontend/`: `kien-truc-frontend.md` mục 2.
- `src/backend/`: `BaseAuth.slnx`, `Directory.Build.props` (TreatWarningsAsErrors, EnforceCodeStyleInBuild, AnalysisLevel, Nullable, analyzer), `Directory.Packages.props` (CPM, NuGetAudit), `BannedSymbols.txt` (KTB-AT-30..32), `.editorconfig`; `Foundation/BaseAuth.Foundation.{Domain,Contracts,Application,Infrastructure,Api}/`; `Modules/{DinhDanh,PhanQuyen,ToChuc,NhatKy,CauHinh,ThongBao,TepTin,TacVuNen}/BaseAuth.Modules.<M>.{Domain,Contracts,Application,Infrastructure}/`; `Hosts/{BaseAuth.Api,BaseAuth.Bff,BaseAuth.AppHost,BaseAuth.ServiceDefaults}/`; `tests/` gồm `.editorconfig` (DT-NET-07), `BaseAuth.ArchitectureTests`, `BaseAuth.Foundation.{Domain,Application,Infrastructure}.UnitTests`, `BaseAuth.Modules.<M>.UnitTests` (8 module), `BaseAuth.AppHost.UnitTests` (KTB-BFF-02), `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests`.
- `api/`, `client/` (scaffold mặc định) bị xóa ở giai đoạn 2 sau khi `client/` chuyển sang `src/frontend/` (DT-NG-01).

Quy tắc đóng:
1. Cấp 1 repo ∈ {`.github`, `.husky`, `deploy`, `docs`, `src`}; `src/` ∈ {`backend`, `frontend`}; `src/backend/` ∈ {`Foundation`, `Modules`, `Hosts`, `tests`}; `src/backend/Foundation/` chỉ gồm đúng 5 thư mục project của KTB-BB-01, không thư mục hay tệp nào khác (tệp nguồn dùng chung không thuộc project nằm trong project sở hữu nó, ví dụ `MapperlyMacDinh.cs` ở KTB-CAU-03); `docs/` ∈ {`adr`, `ke-hoach`, `rules`, `tuan-thu`}; `deploy/` ∈ {`postgres`, `sao-luu`}. Thêm thư mục cấp 1 phải sửa quy tắc này bằng PR tài liệu trước.
2. Module nghiệp vụ thêm `src/backend/Modules/<TenModule>/` đúng 4 project (mục 15) và `<TenDuAn>.Modules.<TenModule>.UnitTests` trong `tests/`.

*KC:* `BaseAuth.ArchitectureTests` duyệt `git ls-files`: (1) tồn tại mọi đường dẫn liệt kê (≥ 1 tệp dưới `deploy/postgres/`, `deploy/sao-luu/` từ khi gói tạo ra chúng xong; `docs/adr/README.md`; `docs/tuan-thu/ma-tran-cap-do-3.md`; thư mục mọi project); (2) cấp 1 khớp quy tắc đóng 1; (3) không có `api/`, `client/` sau giai đoạn 2; (4) project nguồn chỉ dưới `Foundation/`, `Modules/<TenModule>/`, `Hosts/`; project test chỉ dưới `tests/` (DT-TK-05).

**KTB-CAU-02 — Cấu trúc trong module** (chỉ project `Modules/<TenModule>/*`; Foundation theo KTB-CAU-03; thư mục kỹ thuật trong danh sách trắng DT-NET-03 (a) hoặc slice dưới `Features/`; đóng):
- `M.Domain`, `M.Contracts`: gốc, mọi kiểu, không thư mục con.
- `M.Application` gốc: `I<TenModule>DbContext`, `<TenModule>Api`, DTO/mapper (Mapperly) dùng chung, interface repository, port do `M.Infrastructure` cài đặt. `Features/<Slice>/`: thành phần slice (KTB-SLICE-01), handler domain event và integration event (KTB-OB-05).
- `M.Infrastructure` gốc: `<TenModule>Module`, `<TenModule>ModuleExtensions`, `<TenModule>Seeder` (CSDL-25), adapter thư viện (Identity, OpenIddict, S3, ClamAV, SMTP, SMS; DT-TRON-06), cài đặt port của `M.Application` và Foundation (KTB-GT-08). Thư mục con: `Persistence/` (`<TenModule>DbContext`, repository), `Persistence/Configurations/` (`<KhaiNiem>Configuration`), `Persistence/Migrations/`, `Jobs/` (`<Slice>Job`, KTB-TV-01), `Endpoints/` (**chỉ** KTB-TANG-05).
- Cấm thư mục `Adapters`, `Services`, `Common`, `Helpers`, `Utils` hay mang tên khái niệm. `M.Contracts` chứa `<TenModule>QuyenHan` (DT-QH-02), `I<TenModule>Api`, DTO interface trả về, integration event.

*KC:* test reflection DT-NET-03; KTB-AT-01..04, 44; duyệt cây `Modules/<TenModule>/`: đúng 4 project `<goc>.Modules.<TenModule>.{Domain,Contracts,Application,Infrastructure}`, thư mục con khớp danh sách trên.

**KTB-CAU-03 — Cấu trúc trong Foundation** (ngoại lệ có chủ đích của DT-NET-03 (b), KTB-CAU-02; QD-034, ADR-0024; đóng). Lý do: Foundation không có slice nghiệp vụ để chia theo `Features/`, mà mỗi project gom nhiều tính năng kỹ thuật độc lập; khi tách thư mục (2026-12-01) `Api` có 62 tệp `.cs`, `Infrastructure` 42, `Application` 41 (tính cả tệp chưa commit của `GD2-BB-04`), `Domain` 18 và sẽ tăng ở `GD2-BB-04` → `-06`; để phẳng thì không nhìn ra ranh giới tính năng, review và tìm mã chậm. Module giữ KTB-CAU-02.
- Thư mục con theo **tính năng kỹ thuật**, tên Anh PascalCase, **đúng một cấp** (không thư mục cấp hai), chỉ thuộc danh sách cho phép của project đó:
  - `Foundation.Domain`: `Entities/` (`Entity<TId>`, `AggregateRoot<TId>`, `IAggregateRoot`, `ValueObject`, `DomainEvent`, `IdKieuManh`, `IIdKieuManh`), `Auditing/` (`IKiemToanTao`, `IKiemToanCapNhat`, `IXoaMem`, `IConcurrencyToken`, `ChuTheHeThong`), `Results/` (`Result`, `Result<T>`, `LoiMien`, `LoaiLoi`, `LoaiViTriLoi`, `LoiTruong`), `Security/` (`DuLieuCaNhanAttribute`, `QuyTacChe`, `BiMatAttribute`: đánh dấu thuộc tính entity/DTO; ở `Domain` để `M.Domain` gắn được, CSDL-16, KTB-PT-01; CH-54, CH-55).
  - `Foundation.Contracts`: không thư mục con (9 tệp, phẳng).
  - `Foundation.Application`: `Idempotency/`, `Pipeline/` (behavior validation, log, chuyển lỗi validation, `MaLoiTruong`, `RequestErrors`), `Querying/` (tham số danh sách, sắp xếp, khoảng ngày/thời điểm), `Authorization/` (`IChuTheHienTai`, `ClaimNames`, port quyền hạn, phạm vi dữ liệu), `Messaging/` (`IOutboxService`, consumer domain/integration event), `Security/` (`Masking`, sự kiện an ninh, port ký số), `Concurrency/` (dữ liệu có phiên bản, nhận diện lỗi hệ thống), `Mapping/` (`MapperlyMacDinh.cs`: loại khỏi biên dịch của chính project bằng `Compile Remove`, chỉ link vào `*.Modules.*.Application` qua `src/backend/Directory.Build.targets`; ADR-0009 QĐ 2).
  - `Foundation.Infrastructure`: `Outbox/`, `Inbox/`, `Idempotency/`, `Persistence/` (lớp nền `DbContext`, interceptor `SaveChanges`, mở rộng model, converter, `TenSnakeCase`, Options kết nối CSDL), `Migrations/` (áp dụng và kiểm migration lúc khởi động), `Auditing/` (tạo bản ghi kiểm toán), `Health/`, `Messaging/` (registry, đăng ký consumer), `Export/` (`MaLoiQuyenHanGiaTriExporter`: xuất mã lỗi, permission code, enum ra frontend; CH-50), `Encryption/` (`FieldEncryption`: converter EF Core AES-GCM, khóa mã hóa trường, kho key ring Data Protection trên EF Core, chứng thư bảo vệ key ring; ADR-0023), `Authorization/` (`IChuTheHienTai` từ claim HTTP), `Caching/` (đăng ký `HybridCache` + bộ nhớ đệm phân tán Valkey qua `StackExchangeRedis`, `InstanceName` `<maduan>:`; DT-KHAC-08). Ba tác vụ dọn KTB-TV-03 nằm trong thư mục tính năng tương ứng (`Outbox/`, `Inbox/`, `Idempotency/`).
  - `Foundation.Api`: `Idempotency/`, `Concurrency/` (`If-Match`, `ETag`), `Errors/` (ProblemDetails, `IExceptionHandler`, `ToHttpResult`), `RateLimiting/`, `Security/` (security header, proxy tin cậy, IP nguồn), `Versioning/`, `OpenApi/`, `Http/` (correlation ID, log request, `HttpHeaderNames`, timeout, giới hạn request), `Serialization/`, `Authorization/` (`QuyenHanRequirement`, `QuyenHanPolicyProvider`, handler quyền hạn), `Logging/` (cấu hình Serilog JSON ra console, enricher, lọc thuộc tính bí mật, destructuring che dữ liệu cá nhân và bí mật: NK-11, NK-13 cơ chế 2).
- Gốc project chỉ chứa: (a) lớp đăng ký DI/pipeline của cả project (`Foundation<Tang>Extensions` chứa `AddFoundation`, `UseFoundation`); (b) kiểu là port/khái niệm cắt ngang không thuộc một tính năng, hoặc được ≥ 2 thư mục tính năng của cùng project dùng (ví dụ `Foundation.Application`: `IModule`, `CacheKey`, `INguCanhYeuCau`, `LenhDangChay`, `HanhDongChuan`); kiểu chỉ thuộc một tính năng thì vào thư mục tính năng đó.
- Cấm `Common`, `Helpers`, `Services`, `Utils`, `Adapters`, thư mục tên khái niệm nghiệp vụ. Thêm thư mục ngoài danh sách phải sửa luật này và DT-NET-03 bằng PR tài liệu **trước** khi tạo thư mục.
- Namespace theo DT-NET-02: `BaseAuth.Foundation.<Tang>[.<ThuMuc>]`; tên kiểu không trùng tên thư mục nào (DT-NET-09).

- Project test `BaseAuth.Foundation.<Tang>.{UnitTests,IntegrationTests}` chia thư mục theo tính năng tương ứng thư mục của project được test, không danh sách đóng; cấm `Common`, `Helpers`, `Utils`, `Services` (CH-51, DT-NET-03 (c)). Chưa bắt buộc chuyển tệp test hiện có khi project test < 15 tệp.
- Host `BaseAuth.Api`, `BaseAuth.Bff` để phẳng khi < 25 tệp `.cs`; vượt thì sửa luật (DT-NET-03 (a), KTB-CAU-02) bằng PR tài liệu trước khi chia thư mục (CH-52).

*KC:* KTB-AT-45 (danh sách thư mục, namespace, thư mục cấm); điều kiện (b) cho kiểu ở gốc do reviewer kiểm (không tự động hóa được).

## 3. Foundation

**KTB-BB-01 — Đúng 5 project** (DT-NET-01); không tạo project khác; trách nhiệm mới phải thuộc một trong 5.
- **`Foundation.Domain`** — DDD thuần, không I/O, không thư viện, không gói. Chứa: `IAggregateRoot` (domain event: đọc, ghi nhận, xóa — mục 16 dòng 8), `Entity<TId>`, `AggregateRoot<TId>`, `ValueObject`, `DomainEvent`, `Result`, `Result<T>`, `LoiMien`, enum loại lỗi miền (mục 16 dòng 3), giao diện đánh dấu cột kiểm toán chuẩn và xóa mềm (`ThoiDiemTao`, `TaoBoiId`, `ThoiDiemCapNhat`, `CapNhatBoiId`, `DaXoa`, `ThoiDiemXoa`, `XoaBoiId`, `ConcurrencyToken`); attribute đánh dấu dữ liệu cá nhân (`DuLieuCaNhanAttribute`, enum `QuyTacChe`) và bí mật (`BiMatAttribute`) — chỉ khai báo, không logic; `Masking` (hàm che) ở `Foundation.Application` (CSDL-16, NK-08, NK-13; CH-54, CH-55). Hạ tầng nhận diện aggregate root, cột kiểm toán, xóa mềm **qua giao diện**, không qua lớp nền (KTB-DOM-04).
- **`Foundation.Contracts`** — kiểu dùng trong `Contracts` module (chỉ tham chiếu project này), không gói. Chứa: `IntegrationEvent` (Id, `ThoiDiemTao`, `CorrelationId`), `PagedResult<T>`, enum `LoaiChuThe`, enum `LoaiSuKien` (NK-04) và enum `MucDo` (NK-05) — khai báo ở đây vì port `ISuKienAnNinhService` (`Foundation.Application`) và hai integration event dùng chung đều cần, mà Foundation không được tham chiếu module (KTB-BB-02; CH-49 (A), 2026-11-30); `SuKienAnNinh.LoaiSuKien` kiểu enum, không phải chuỗi; **đúng hai** integration event dùng chung (bản ghi kiểm toán, sự kiện an ninh; mọi module phát, chỉ NhatKy nhận; NK-06 mục 1, NK-10; KTB-GT-06).
- **`Foundation.Application`** — port và hành vi dùng chung, không phụ thuộc HTTP/EF Core/provider DB. Chứa: `IChuTheHienTai`; interface handler integration event; abstraction đưa event vào outbox (KTB-OB-01); pipeline behavior validation + log; port tra quyền hạn, phạm vi dữ liệu, ghi nhật ký an ninh (KTB-GT-08); port kho idempotency (KTB-IDEM-01); `CacheKey.Tao` (DT-KHAC-08); `IModule` (KTB-HOST-01); kiểu tham số phân trang/sắp xếp/lọc (API-09, API-10); `Masking` (che dữ liệu cá nhân, dùng chung cho interceptor kiểm toán và handler; QD-034); `ClaimNames` (DT-KHAC-10; ở đây vì `IChuTheHienTai` từ claim nằm ở `Foundation.Infrastructure`, rate limiting ở `Foundation.Api`, mà hai project không tham chiếu nhau — KTB-BB-02; `GD2-BB-05`). Gói: `Mediator.Abstractions`, `FluentValidation`, `Microsoft.Extensions.Caching.Hybrid`; **không** `Microsoft.EntityFrameworkCore` (gói đi bắc cầu vào image `bff`; KTB-BFF-01, KTB-AT-27).
- **`Foundation.Infrastructure`** — cài đặt hạ tầng dùng chung. Chứa: lớp nền DbContext + phương thức mở rộng (schema mặc định, snake_case, `xmin` → `ConcurrencyToken`, lọc xóa mềm, enum → `text`, mở giao dịch muộn — KTB-IDEM-01); interceptor `SaveChanges` đúng thứ tự (1) cột kiểm toán, (2) chuyển xóa mềm, (3) phát domain event tới hết (KTB-DE-02), (4) tạo bản ghi kiểm toán (NK-07, NK-08) và đưa **một** event kiểm toán dùng chung vào outbox (NK-10 mục 1), (5) ghi outbox mọi integration event chờ; Outbox/Inbox + dịch vụ phát (mục 8); cài đặt kho idempotency; ba tác vụ dọn (KTB-TV-03); `IChuTheHienTai` từ claim; `FieldEncryption`; HybridCache + Valkey; tích hợp Quartz; health check PostgreSQL/Valkey của host Api (KTB-BFF-03). Gói: `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions`, `Microsoft.Extensions.Caching.StackExchangeRedis`, `Quartz.Extensions.Hosting`, health check PostgreSQL/Valkey (`GD2-BB-03`, ADR-0007), framework reference `Microsoft.AspNetCore.App`.
- **`Foundation.Api`** — thành phần HTTP dùng chung. Chứa: `ToHttpResult` (`Result` → `TypedResults`/ProblemDetails; nơi **duy nhất** ánh xạ loại lỗi → mã HTTP; API-06, KTB-LOI-03); `IExceptionHandler`; `CorrelationIdMiddleware`, `SecurityHeadersMiddleware`; middleware đệm thân + endpoint filter `Idempotency-Key` (API-13); kiểm tra `If-Match` (API-15); `QuyenHanRequirement`, `QuyenHanPolicyProvider`; rate limiting (KTB-HOST-02); Asp.Versioning, OpenAPI, System.Text.Json (API-11, API-19); `HttpHeaderNames`; cấu hình Serilog (`AddFoundationSerilog`: sink console `CompactJsonFormatter`, sink OTLP khi có địa chỉ exporter, enricher) và destructuring che dữ liệu cá nhân/bí mật dùng chung cho Api và Bff (NK-11, NK-13). Gói: `Microsoft.AspNetCore.App`, `Asp.Versioning.Http`, `Microsoft.AspNetCore.OpenApi`, `Serilog`, `Serilog.AspNetCore`, `Serilog.Formatting.Compact`, `Serilog.Sinks.OpenTelemetry` (`GD2-BB-05`, `GD2-BB-06`).

*KC:* duyệt `.slnx`: project `BaseAuth.Foundation.*` thuộc đúng 5 tên (cộng project test); KTB-AT-07, 08 (gói), 27, 42.

**KTB-BB-02 — Phụ thuộc giữa các project Foundation.** Chỉ được: `Application` → `Domain`, `Contracts`; `Infrastructure` → `Domain`, `Contracts`, `Application`; `Api` → `Domain`, `Contracts`, `Application`. `Domain`, `Contracts` không tham chiếu project Foundation nào. Không project Foundation nào tham chiếu `BaseAuth.Modules.*` hay host. *KC:* KTB-AT-07.

**KTB-BB-03 — Tiêu chí đưa mã vào Foundation.** Đồng thời: (1) không chứa khái niệm nghiệp vụ thuộc riêng một module ("Module sở hữu" ≠ `Foundation` trong từ điển); (2) dùng bởi ≥ 2 module **hoặc** là hạ tầng bắt buộc cho mọi module. Port do Foundation định nghĩa, một module cài đặt, được mang khái niệm module đó trong **tên** port. *KC:* thủ công — tên kiểu mới không chứa định danh có "Module sở hữu" là module cụ thể, trừ port của KTB-GT-08.

## 4. Cấu trúc module và vertical slice

### 4.1. Tầng

**KTB-TANG-01 — Nội dung từng tầng.**
- `Domain`: aggregate root, entity, value object, Id kiểu mạnh, enum, domain event, `<KhaiNiem>Errors`, `<KhaiNiem>Service` thuần. Cấm: I/O, EF Core, HTTP (kể cả mã trạng thái), DTO, logging, `System.TimeProvider` (KTB-DOM-03).
- `Contracts`: `<TenModule>QuyenHan`, `<TenModule>ThamSoHeThong`, `<TenModule>MauThongBao`, `<TenModule>FeatureFlag`, integration event, `I<TenModule>Api` và DTO. Cấm: kiểu Domain, kiểu thư viện (DT-TRON-04), logic, phụ thuộc DI.
- `Application`: `I<TenModule>DbContext`, slice, DTO/Mapper dùng chung, `<TenModule>Api`, handler domain/integration event, interface repository. Cấm: cài đặt EF (DbContext, configuration, migration), `HttpContext`/`ClaimsPrincipal` (DT-TRON-07), gọi HTTP ra ngoài, SQL thô.
- `Infrastructure`: DbContext, `Configurations/`, `Migrations/`, repository, adapter thư viện, `Jobs/`, `<TenModule>Module`, `<TenModule>ModuleExtensions`, `Endpoints/` (chỉ KTB-TANG-05). Cấm: endpoint nghiệp vụ dưới `/api/`, quy tắc nghiệp vụ.

*KC:* KTB-AT-01..06, 08, 11..14, 44; thủ công — `Infrastructure` không có nhánh `if` theo trạng thái nghiệp vụ của entity ngoài ánh xạ dữ liệu.

**KTB-TANG-02 — Tham chiếu project.** Chỉ được:
- `M.Domain` → `Foundation.Domain`.
- `M.Contracts` → `Foundation.Contracts`.
- `M.Application` → `M.Domain`, `M.Contracts`, `Foundation.{Domain,Contracts,Application,Api}`, `N.Contracts`.
- `M.Infrastructure` → `M.Domain`, `M.Contracts`, `M.Application`, `Foundation.*`, `N.Contracts`.
- Host Api → `Infrastructure` của mọi module. Ngoài host Api và project test, không project nào tham chiếu `M.Infrastructure`. Không project nguồn nào tham chiếu `Domain`/`Application`/`Infrastructure` của module N ≠ M.

*KC:* KTB-AT-01..05.

**KTB-TANG-03 — Domain không phụ thuộc thư viện.** `M.Domain` chỉ tham chiếu `Foundation.Domain` và BCL. Ngoại lệ duy nhất: `DinhDanh.Domain` tham chiếu `Microsoft.Extensions.Identity.Stores` cho `TaiKhoan : IdentityUser<Guid>` (DT-TRON-04, DT-TRON-05; KTB-DOM-04). *KC:* KTB-AT-08.

**KTB-TANG-04 — Chỉ endpoint và request thấy HTTP.** Trong `M.Application`, chỉ kiểu hậu tố `Endpoint` hoặc `Request` (và kiểu compiler sinh lồng trong chúng) được phụ thuộc `Microsoft.AspNetCore.*`, `Asp.Versioning.*`; không hub SignalR hay endpoint giao thức. *KC:* KTB-AT-09.

**KTB-TANG-05 — Endpoint giao thức: danh sách đóng trong `M.Infrastructure/Endpoints/`** (thêm mục phải sửa luật này bằng PR tài liệu trước, và bảng route BFF KTB-BFF-01 nếu trình duyệt cần tới):
- DinhDanh: `GET /connect/authorize`, `GET /connect/logout` (passthrough OpenIddict; OpenIddict tự xử lý `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo`, `/.well-known/*`); lớp `static` có phương thức map (tên theo `bao-mat.md` BM-XT-*, BM-PH-*, CH-09); map bằng `MapDinhDanhOidcEndpoints`.
- ThongBao: hub SignalR `/hubs/thong-bao`; `ThongBaoHub : Hub<IThongBaoClient>`, `IThongBaoClient` (DT-TRON-03 g); map bằng `MapThongBaoHubEndpoints`.
- Phương thức map gọi tường minh trong `Program.cs`.

Ràng buộc mọi thành phần trong `Endpoints/`:
1. Adapter mỏng: đọc yêu cầu giao thức, gửi command/query của **chính module** qua `ISender`, chuyển kết quả thành hành động giao thức (`SignIn`/`SignOut`/`Challenge`, chuyển hướng). Không `DbContext`, không quy tắc nghiệp vụ, không gọi `I<TenModuleKhac>Api`.
2. Hub không có phương thức nhận lời gọi từ client (chỉ máy chủ → trình duyệt); đẩy thông điệp bằng cài đặt (gốc `M.Infrastructure`) của port khai báo ở `ThongBao.Application`, dùng `IHubContext<ThongBaoHub, IThongBaoClient>`; hub yêu cầu chủ thể `LoaiChuThe.NguoiDung` (BM-XT-16).
3. `/connect/*`: `AllowAnonymous`, rate limiting theo IP (KTB-HOST-02), không dưới `/api/`.

*KC:* KTB-AT-44; integration test duyệt `EndpointDataSource`: route không bắt đầu `/api/` = đúng tập {`/connect/authorize`, `/connect/logout`, `/hubs/thong-bao`, `/hubs/thong-bao/negotiate`, `/health/live`, `/health/ready`} cộng `/openapi/v1.json`, `/scalar` chỉ ở `Development`.

### 4.2. Vertical slice

**KTB-SLICE-01 — Thành phần slice** (`Features/<Slice>/` trong `M.Application`; tên theo `dat-ten.md` bảng 6.3):
- `<Slice>Command`/`<Slice>Query` — luôn; `sealed record`; `ICommand<Result>`/`ICommand<Result<T>>`/`IQuery<Result<T>>`.
- `<Slice>Handler` — luôn; `sealed class`, `ICommandHandler<,>`/`IQueryHandler<,>`.
- `<Slice>Validator` — khi có ≥ 1 thuộc tính đầu vào; FluentValidation, chạy trong pipeline behavior trước handler.
- `<Slice>Endpoint` — khi có giao diện HTTP; `static class`, đúng một `Map<Slice>Endpoint(this IEndpointRouteBuilder app)` (API-01); slice nội bộ (job/handler event kích hoạt) không có.
- `<Slice>Request` — khi thân HTTP khác command (ví dụ id trên route).
- `<Slice>Response` — khi command trả dữ liệu; query trả DTO.

*KC:* KTB-AT-16.

**KTB-SLICE-02 — Slice không phụ thuộc slice khác** (`…Features.<S1>` ↛ `…Features.<S2>`); mã dùng chung ở gốc `M.Application` hoặc `M.Domain`. *KC:* KTB-AT-15.

**KTB-SLICE-03 — Handler không gọi mediator.** Handler (command, query, domain event, integration event) không phụ thuộc `IMediator`, `ISender`, `IPublisher`. Cần kết quả use case khác: quy tắc Domain hoặc service ở gốc `M.Application`; kích hoạt module khác: integration event. *KC:* KTB-AT-17.

**KTB-SLICE-04 — Command ghi đúng một lần.** Handler command gọi `SaveChangesAsync` **tối đa một lần**, ở cuối luồng thành công, không trong vòng lặp; domain event, cột kiểm toán, outbox xử lý trong lần lưu đó. Handler query không gọi `SaveChangesAsync`, dùng `AsNoTracking()` hoặc projection. Ngoại lệ duy nhất, **ngoài** handler: endpoint thuộc tập API-13 có giao dịch idempotency bao lần lưu của handler và lần ghi idempotency hoàn tất (KTB-IDEM-01). *KC:* thủ công theo tiêu chí; integration test slice kiểm DB và outbox sau một request.

**KTB-SLICE-05 — Endpoint mỏng.** `<Slice>Endpoint` chỉ: route tương đối trong nhóm module (DT-API-01, DT-API-02); `.RequireAuthorization(<permission code>)` (slice `CuaToi` chỉ yêu cầu xác thực, DT-QH-04); `.WithName("<Slice>")`; metadata OpenAPI, idempotency, `If-Match`, giới hạn kích thước khi `api.md` yêu cầu; `Request` → `Command`; `ISender`; `ToHttpResult`. Không logic nghiệp vụ, không DB, không tự chọn mã lỗi HTTP.
- Route là phần sau `/api/v{version}/<module-kebab>/`; nhóm `/api/v{version:apiVersion}` do host tạo, nhóm con `<module-kebab>` + tag OpenAPI `<TenModule>` do `Map<TenModule>Endpoints` tạo (KTB-HOST-01).
- Cấm viết đường dẫn tuyệt đối hay số phiên bản: `Location` của `201` do `ToHttpResult` dựng bằng `LinkGenerator` từ **tên endpoint** `Lay<KhaiNiem>` (literal, không tham chiếu kiểu slice khác) và `version` của request hiện tại.
- `WithIdempotencyKey` (mục 16 dòng 13) bắt buộc trên mọi endpoint thuộc tập API-13, cấm trên endpoint khác; metadata "phản hồi chứa bí mật" (API-13 mục 6) đi cùng khi áp dụng.

*KC:* integration test `EndpointDataSource` (DT-API-01..10, DT-QH-04); KTB-AT-16, 36; thủ công — thân lambda chỉ gồm tạo command/query, `sender.Send`, `ToHttpResult`; không literal `"/api/v` trong assembly `*.Application`; metadata idempotency ⇔ `POST` và động từ đầu tên slice thuộc tập API-13; `TaoVaiTro` qua `/api/v1/...` nhận `Location` bắt đầu `/api/v1/phan-quyen/vai-tro/`.

### 4.3. Domain

**KTB-DOM-01 — Đóng gói trạng thái.** Thuộc tính entity/aggregate root có setter `private`/`protected`/`init`; đổi qua phương thức động từ chuẩn (`Tao`, `CapNhat`, `Xoa`, `Khoa`, `MoKhoa`…) trả `Result` khi có thể vi phạm quy tắc; collection lộ `IReadOnlyCollection<T>`. Ngoại lệ duy nhất: thuộc tính **kế thừa** từ `IdentityUser<Guid>` trên `TaiKhoan` (KTB-DOM-04). *KC:* KTB-AT-12, 40.

**KTB-DOM-02 — Aggregate root là đơn vị nhất quán.** Aggregate root triển khai `IAggregateRoot`; chỉ aggregate root có `DbSet<T>` trong `I<TenModule>DbContext`; entity con chỉ đổi qua root; tham chiếu aggregate khác (kể cả cùng module) bằng Id kiểu mạnh, không navigation. *KC:* KTB-AT-34; test model EF — navigation chỉ từ root tới entity con cùng aggregate, trừ navigation giữa bảng thư viện Identity/OpenIddict (từ điển mục 7).

**KTB-DOM-03 — Thời gian và chủ thể được truyền vào.** Phương thức Domain nhận thời điểm/chủ thể qua tham số (`DateTimeOffset thoiDiem`, `Guid chuTheId`); handler lấy từ `TimeProvider`, `IChuTheHienTai`. Id mới: `Guid.CreateVersion7(thoiDiem)` (CSDL-04). *KC:* KTB-AT-30, 08.

**KTB-DOM-04 — Ngoại lệ có tên `TaiKhoan : IdentityUser<Guid>`.**
1. `TaiKhoan` kế thừa `IdentityUser<Guid>`, **triển khai trực tiếp** `IAggregateRoot` (tự giữ danh sách domain event riêng tư) và giao diện đánh dấu cột kiểm toán/xóa mềm; nhờ nhận diện theo giao diện được ghi cột kiểm toán, xóa mềm, phát domain event, có `ETag`. `ConcurrencyStamp` giữ vai trò của thư viện (cột bỏ qua của nhật ký, NK-07).
2. `Id` kiểu `Guid` kế thừa; gán trong phương thức tạo bằng `Guid.CreateVersion7(thoiDiem)`, không để thư viện/DB sinh. Module khác tham chiếu bằng cột `nguoi_dung_id` (từ điển 3.2).
3. Thuộc tính kế thừa từ `IdentityUser<Guid>` **chỉ được gán** bởi phương thức của `TaiKhoan` và adapter Identity trong `DinhDanh.Infrastructure` (`UserManager<TaiKhoan>`, store, validator).
4. Store Identity `AutoSaveChanges = false`; handler gọi `SaveChangesAsync` đúng một lần (KTB-SLICE-04) để tài khoản, domain event, kiểm toán, outbox cùng một giao dịch.
5. `DbSet<TaiKhoan>` có trong `IDinhDanhDbContext`; bảng con `identity_user_*` là bảng thư viện, không `DbSet`.

Không kiểu nào khác được áp dụng ngoại lệ; thêm kiểu kế thừa lớp thư viện phải sửa luật này bằng PR tài liệu trước. `TaiKhoan` đạt KTB-DOM-02 nhờ `IAggregateRoot`; ngoại lệ duy nhất là kiểu khóa `Guid`.
*KC:* KTB-AT-40, 41; integration test: khóa tài khoản → bản ghi kiểm toán, domain event, `TaiKhoanDaKhoaIntegrationEvent` cùng commit một lần lưu; `cap_nhat_boi_id`, `thoi_diem_cap_nhat` của `dinh_danh.tai_khoan` được điền; `Xoa` để lại dòng `da_xoa = true`; Id mới có nibble phiên bản `7`.

## 5. Luật phụ thuộc tổng hợp

**KTB-PT-01 — Hướng phụ thuộc.** Host → `M.Infrastructure` → `M.Application` → `M.Domain` → `Foundation.Domain`; `M.Application`/`M.Infrastructure` → `N.Contracts` → `Foundation.Contracts`. Không chu trình (kể cả qua `Contracts`): `M.Contracts` không tham chiếu `N.Contracts`. *KC:* KTB-AT-01..07; build thất bại nếu có chu trình.

**KTB-PT-02 — Giấy phép và gói cấm theo ADR-0007** (nguồn duy nhất của tập giấy phép, ngoại lệ, danh sách cấm):
1. **Trực tiếp** (`PackageReference`, `GlobalPackageReference`, `dotnet tool`): SPDX ∈ {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`} (QĐ 1) **hoặc** ngoại lệ có tên QĐ 3: `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL`.
2. **Gián tiếp** trong image `api`/`bff`: giấy phép thuộc tập G (QĐ 2).
3. **Cấm** ở mọi project: `MediatR`, `AutoMapper`, `MassTransit` (≥ 9), `FluentAssertions` (≥ 8), mọi `Duende.*`, mọi `Hangfire*`, `QuestPDF` (chỉ khi có ADR riêng được duyệt), `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`. ADR-0007 đổi danh sách thì sửa mục này và KTB-AT-25 cùng PR.
4. Không dùng `SonarAnalyzer.CSharp` (CH-01 (B), đã kết luận 2026-11-30; QĐ 8).

*KC:* KTB-AT-25; job `GD2-CI-01` (mục 1, 2); thủ công — dòng giấy phép trong mô tả PR thêm gói.

## 6. Giao tiếp giữa module

**KTB-GT-01 — Ba kênh duy nhất.** M tương tác với N chỉ qua: (1) đọc đồng bộ `I<TenModuleN>Api` trong `N.Contracts`; (2) integration event trong `N.Contracts`, phát qua outbox của N, nhận qua inbox của M (mục 8); (3) port Foundation do N cài đặt (KTB-GT-08). Cấm: HTTP nội bộ giữa module, dùng chung bảng/`DbContext`, đọc cache key module khác. *KC:* KTB-AT-03..06, 11, 13; thủ công — không `HttpClient` gọi chính host Api, không `CacheKey.Tao` với đoạn module khác module chứa lời gọi.

**KTB-GT-02 — Không truy cập dữ liệu module khác.** `<TenModule>DbContext` chỉ ánh xạ bảng schema của module; không entity nào có kiểu CLR thuộc assembly module khác; không SQL thô nhắc schema module khác; không khóa ngoại xuyên schema; tham chiếu module khác lưu bằng cột Id không FK (DT-DB-04). PostgreSQL **không** cưỡng chế (không tách role theo module — QD-024; KTB-DL-03, KTB-DL-06, CSDL-26); bảo vệ bằng tham chiếu project, test kiến trúc và review SQL. *KC:* KTB-AT-11, 13, 37; thủ công — reviewer đọc mọi chuỗi SQL mới.

**KTB-GT-03 — Không sao chép nguồn sự thật.** Không lưu bản sao dữ liệu mà từ điển ghi nguồn sự thật ở module khác (email, số điện thoại chỉ ở `dinh_danh.tai_khoan`); đọc qua `I<TenModule>Api`. Ngoại lệ: bản ghi lịch sử từ điển định nghĩa rõ (ví dụ `thong_diep.dia_chi_nhan`). *KC:* test model EF DT-TRON-05 (không cột `email`, `so_dien_thoai` ngoài `dinh_danh.tai_khoan`); thủ công đối chiếu từ điển.

**KTB-GT-04 — Hình dạng `I<TenModule>Api`.**
- Tối đa một interface/module trong `<goc>.Modules.<TenModule>.Contracts`, cài đặt `<TenModule>Api` trong `…Application` (DT-TRON-06), DI scoped.
- Chỉ phương thức **đọc**: tên bắt đầu `Lay`, `LayDanhSach`, `Co`, `La`, `Da` (DT-TRON-03 f); trả `Task<T>`/`ValueTask<T>`, `T` thuộc `Contracts` module đó, `Foundation.Contracts` hoặc BCL; tham số cuối `CancellationToken cancellationToken`. Không trả entity/`IQueryable`, không nhận lambda.
- Cài đặt đọc qua `I<TenModule>DbContext` với `AsNoTracking`, không qua mediator, không kiểm permission code (đã kiểm ở endpoint gọi), nhưng **phải** áp phạm vi dữ liệu khi trả dữ liệu gắn đơn vị hoặc cá nhân, và trả dữ liệu cá nhân đã che trừ phương thức tên kết thúc `DayDu`.
- Phạm vi luôn lấy qua port phạm vi dữ liệu (KTB-GT-08) cho chủ thể của scope DI hiện tại; ba ngữ cảnh đóng:
  - Request HTTP (pipeline host Api): chủ thể đã xác thực; phạm vi chủ thể cho permission code của endpoint đang chạy; `…DayDu` chỉ khi endpoint có permission code `…XemDayDu` của khái niệm đó, mỗi lần ghi `LoaiSuKien.XemDayDuDuLieuCaNhan`.
  - Tác vụ nền (KTB-TV-02): `LoaiChuThe.HeThong` hoặc chủ thể gọi `ChayNgay`; toàn hệ thống (chủ thể `ChayNgay` đã được kiểm quyền ở endpoint); `…DayDu` được gọi, kết quả không trả qua HTTP.
  - Handler integration event, dịch vụ phát outbox, seeder: `LoaiChuThe.HeThong`; toàn hệ thống; `…DayDu` như trên.
- Scope của tác vụ nền, dịch vụ phát outbox, seeder do Foundation tạo và đánh dấu "xử lý hệ thống" (cờ: mục 16 dòng 17); port phạm vi trả "toàn hệ thống" cho scope có cờ bất kể chủ thể, phạm vi thật cho scope request. Mã nghiệp vụ không tự đặt cờ.

*KC:* KTB-AT-18, 19; integration test trên `IToChucApi.LayDanhSachDonViCapDuoiAsync` và một phương thức trả dữ liệu cá nhân của ToChuc: (a) request phạm vi `DonVi` → chỉ đơn vị trong phạm vi, dữ liệu đã che; (b) `ChayNgay` tác vụ mẫu → xử lý cả đơn vị ngoài phạm vi, `tac_vu_nen.lan_chay` ghi chủ thể đó; (c) handler integration event mẫu → toàn bộ đơn vị; tên cờ "xử lý hệ thống" chỉ xuất hiện trong `BaseAuth.Foundation.*`; thủ công — mọi lời gọi `…DayDu` trong handler có endpoint thuộc slice có permission code `…XemDayDu`.

**KTB-GT-05 — Ghi xuyên module chỉ qua integration event.** M cần đổi dữ liệu N thì phát event; N quyết định trong handler của nó; không phương thức ghi trong `I<TenModule>Api`. *KC:* KTB-AT-18.

**KTB-GT-06 — Hình dạng integration event.** `sealed record` trong `M.Contracts`, kế thừa `IntegrationEvent`, tên `<KhaiNiem><DongTuQuaKhu>IntegrationEvent` (DT-ANH-01). Thuộc tính chỉ là BCL nguyên thủy (`Guid`, `string`, số, `bool`, `DateTimeOffset`, `DateOnly`), enum thuộc `Contracts`, hoặc collection/record của các kiểu đó; tất cả `init`. Event mô tả **sự việc đã xảy ra**, đủ dữ liệu để module nhận không gọi ngược trong trường hợp thông thường, **không** chứa `DuLieuCaNhanNhayCam` hay bí mật (mật khẩu, token, API key).
Ngoại lệ có tên: đúng hai event dùng chung trong `Foundation.Contracts` (bản ghi kiểm toán, sự kiện an ninh; NK-06 mục 1, NK-10; tên: `nhat-ky.md` mục 13 dòng 5): không theo mẫu tên module, mọi module phát (interceptor đưa vào outbox của module đang lưu), chỉ NhatKy nhận; giá trị cũ/mới là chuỗi JSON đã che và loại bí mật (NK-08).
*KC:* KTB-AT-14; thủ công — không trường nhạy cảm.

**KTB-GT-07 — Tiến hóa event.** Event đã phát hành chỉ được **thêm** thuộc tính có giá trị mặc định; đổi tên/xóa/đổi kiểu là phá vỡ: tạo event mới, giữ event cũ tới khi không còn bản ghi outbox/inbox mang nó. *KC:* snapshot (Verify) lược đồ JSON mọi integration event; đạt khi diff chỉ thêm thuộc tính.

**KTB-GT-08 — Port của Foundation (danh sách đóng).** Khai báo tại `Foundation.Application`, đúng một module cài đặt:
- Tra danh sách mã quyền hạn hiệu lực của chủ thể — PhanQuyen (`Infrastructure`) — dùng bởi `QuyenHanPolicyProvider`/handler `QuyenHanRequirement`, `IChuTheHienTai.CoQuyenHan`.
- Tra tập Id đơn vị chủ thể được thao tác cho một permission code (phạm vi dữ liệu) — PhanQuyen (`Infrastructure`, dùng `IToChucApi` mở rộng cây đơn vị) — dùng bởi handler mọi module có dữ liệu gắn đơn vị.
- Ghi sự kiện an ninh (`LoaiSuKien`) không gắn giao dịch nghiệp vụ (ví dụ `TuChoiTruyCap`) — NhatKy (`Infrastructure`) — dùng bởi handler `QuyenHanRequirement`, middleware/handler xác thực.

Kết quả tra quyền hạn/phạm vi cache bằng HybridCache với khóa `CacheKey.Tao` của PhanQuyen; PhanQuyen xóa tag cache khi phân công vai trò, vai trò hoặc quyền hạn của vai trò đổi. Tên interface: mục 16 dòng 6.
*KC:* test DI trong `BaseAuth.Api.IntegrationTests`: mỗi port có đúng một đăng ký, kiểu cài đặt thuộc assembly module ghi ở trên; port mới phải thêm vào danh sách bằng PR tài liệu trước.

## 7. Dữ liệu và PostgreSQL

**KTB-DL-01 — Một schema, một DbContext/module.** Đúng một `<TenModule>DbContext` kế thừa lớp nền của `Foundation.Infrastructure`, `HasDefaultSchema("<module_snake>")`, `MigrationsHistoryTable("__ef_migrations_history", "<module_snake>")` (DT-DB-02). Ngoại lệ lớp cha: `DinhDanhDbContext` kế thừa `IdentityUserContext<TaiKhoan, Guid, …>` (DT-DB-07) và tự áp dụng cùng quy ước qua phương thức mở rộng chung. *KC:* KTB-AT-10; test model EF DT-DB-02, DT-DB-08.

**KTB-DL-02 — Quy ước tự động.** Lớp nền/phương thức mở rộng áp dụng: `UseSnakeCaseNamingConvention()`; `ConcurrencyToken` → `xmin` (`IsRowVersion`); lọc toàn cục `DaXoa == false`; enum → `text` kèm check `ck_<bang>_<cot>_hop_le` (DT-DB-09); `DateTimeOffset` → `timestamptz` UTC; interceptor điền cột kiểm toán từ `TimeProvider`, `IChuTheHienTai` và chuyển `Remove` của entity xóa mềm thành `da_xoa = true`.
*KC:* test model EF (DT-DB-01..09); integration test: tạo rồi xóa entity xóa mềm → dòng còn với `da_xoa = true`, `thoi_diem_xoa`, `xoa_boi_id` đúng; hai `PUT` cùng `If-Match`, lần sau 412 `HeThong.ConcurrencyToken.XungDot` (API-15).

**KTB-DL-03 — Một DB, một chuỗi kết nối.** Mọi `DbContext` dùng `ConnectionStrings:<maduan>-db` (DT-KHAC-06). Không giao dịch nào trải hai `DbContext`; cấm `TransactionScope`, chia sẻ `DbConnection`. Giao dịch tường minh chỉ do Foundation mở ở: idempotency (KTB-IDEM-01), lớp bọc inbox (KTB-OB-04), thuê/cập nhật lô outbox (KTB-OB-03), port ghi sự kiện an ninh trên `NhatKyDbContext` (NK-06 mục 2), seeder (CSDL-25) — mỗi chỗ trên đúng một `<M>DbContext`. *KC:* KTB-AT-31; thủ công — không `Database.UseTransaction`/`SetDbConnection`.

**KTB-DL-04 — Migration theo module.** Nằm trong `M.Infrastructure/Persistence/Migrations/`, chỉ tạo/đổi đối tượng schema của module. SQL thủ công (trigger chống sửa của NhatKy, bảng Quartz của TacVuNen) bằng `migrationBuilder.Sql(...)` trong migration module sở hữu. *KC:* sau mọi migration trên Testcontainers, mọi bảng/hàm/trigger trong schema `x` thuộc module `x` (DT-DB-08); `migrationBuilder.Sql` không chứa schema module khác (KTB-AT-37).

**KTB-DL-05 — Cách áp dụng migration.** Dev (Aspire) và test (Testcontainers): host Api áp dụng lúc khởi động. Staging/production: host Api **không** tự áp dụng; chạy EF migration bundle (một bundle/`DbContext`, sinh trong job `release.yml`) bằng tài khoản có DDL, trước khi khởi động Api mới. *KC:* integration test `ASPNETCORE_ENVIRONMENT=Production` với DB trống: host không tạo bảng; `release.yml` có bước tạo bundle đủ `DbContext` (script đếm bundle = số module).

**KTB-DL-06 — Tài khoản runtime không DDL.** Chỉ `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên bảng schema module, `USAGE` trên schema và sequence; không `CREATE`, `ALTER`, `DROP`, `TRUNCATE`. Trên bảng nhật ký NhatKy chỉ `SELECT`, `INSERT` (`REVOKE UPDATE, DELETE, TRUNCATE` + trigger chặn sửa/xóa, NK-14). Script ở `deploy/postgres/` (CSDL-26). Quyền này **không** cưỡng chế ranh giới module; không tách role theo module (QD-024, mục 16 dòng 20). *KC:* integration test chạy host bằng tài khoản runtime: `ALTER TABLE` bất kỳ thất bại; `UPDATE`/`DELETE` trên bảng nhật ký thất bại.

**KTB-IDEM-01 — Thành phần và giao dịch của `Idempotency-Key`.** Hành vi HTTP: API-13. Tên: mục 16 dòng 12, 13.
- **Port kho idempotency** (`Foundation.Application`), bốn thao tác: (a) **giữ chỗ** — chèn bản ghi đang xử lý trong giao dịch riêng, commit ngay, trả "đã chèn" hoặc bản ghi đang có; (b) **thay giữ chỗ bỏ dở** — chiếm bản ghi đang xử lý quá hạn (bước 7) bằng một `UPDATE` có điều kiện; (c) **hoàn tất** — cập nhật bản ghi thành hoàn tất kèm mã trạng thái, `Location`, `ETag`, thân (rỗng khi phản hồi chứa bí mật) trên `DbContext` của scope request, **trong** giao dịch đang mở rồi commit; (d) **xóa giữ chỗ** — xóa bản ghi đang xử lý trong giao dịch riêng.
- **Cài đặt** (`Foundation.Infrastructure`): generic theo kiểu `DbContext`; mỗi `Add<TenModule>Module` đăng ký thể hiện **keyed** theo `IModule.Ten` gắn `<TenModule>DbContext`. (a), (b), (d) dùng `<TenModule>DbContext` riêng tạo bằng factory (không chung change tracker với handler); (c) dùng thể hiện của scope request.
- **Mở giao dịch muộn** (lớp nền DbContext và phương thức chung `DinhDanhDbContext` gọi): khi scope được đánh dấu "đang trong idempotency" và `DbContext` chưa có giao dịch, `SaveChangesAsync` mở giao dịch **trước khi** lưu, **không** commit, giữ tới khi filter gọi (c). I/O ngoài của handler trước lần lưu cuối (ví dụ đẩy tệp `TaiLen` lên S3) nằm ngoài giao dịch (CSDL-27).
- **Middleware đệm thân** (`Foundation.Api`): với endpoint có metadata idempotency, `EnableBuffering` **trước** model binding (vượt ngưỡng bộ nhớ ghi tệp tạm).
- **Endpoint filter** (`Foundation.Api`): thực hiện luồng dưới; xác định module bằng metadata tên module trên nhóm route (KTB-HOST-01), lấy port keyed theo tên.

Luồng filter:
1. Thiếu/sai định dạng header → `400` `HeThong.IdempotencyKey.KhongHopLe`, không chạm DB.
2. Dấu vân tay SHA-256 theo API-13 mục 3 từ thân đã đệm (tua về đầu).
3. (a) giữ chỗ. Đã có bản ghi: hoàn tất + cùng dấu vân tay → phát lại nguyên văn kèm `Idempotency-Replayed: true` (hoặc `409` khi phản hồi chứa bí mật); hoàn tất + khác dấu vân tay → `422` `HeThong.IdempotencyKey.ViPham`; đang xử lý chưa quá hạn → `409` `HeThong.IdempotencyKey.XungDot`; đang xử lý quá hạn → (b) rồi bước 4.
4. Đánh dấu scope "đang trong idempotency", gọi endpoint.
5. Endpoint trả kết quả (thành công hoặc `4xx` từ `Result`): đọc mã trạng thái, `Location`, `ETag`, thân **mà không thực thi kết quả**; thân tuần tự hóa vượt 65 536 byte → ném exception (lỗi lập trình, API-13 mục 7) và đi nhánh 6; ngược lại (c): handler đã lưu thì cập nhật trong giao dịch đang mở rồi commit, handler không lưu (nhánh `4xx`) thì port tự mở giao dịch cho lần cập nhật này; sau commit mới trả kết quả.
6. Exception sau bước 3 → rollback giao dịch đang mở, (d), ném lại (`IExceptionHandler` trả `500`).
7. **Giữ chỗ bỏ dở:** bản ghi đang xử lý có `thoi_diem_tao` cũ hơn thời gian xử lý tối đa của endpoint (API-18: 30 giây hoặc 300 giây) cộng 60 giây bị coi là bỏ dở, request kế tiếp cùng khóa chiếm bằng (b).

Domain event, cột kiểm toán, bản ghi kiểm toán, outbox chạy trong `SaveChangesAsync` của handler; chúng và idempotency hoàn tất cùng commit/rollback. Bảng idempotency thuộc danh sách loại trừ của nhật ký (NK-07). Dọn bản ghi quá 24 giờ: KTB-TV-03.
*KC:* integration test (theory mọi endpoint có metadata idempotency) đúng *Kiểm chứng* API-13; thêm: (1) handler ném exception sau `SaveChangesAsync` (bản giả) → bảng nghiệp vụ, outbox, idempotency của module không có bản ghi mới, request lặp cùng khóa được thực thi; (2) lỗi khi commit bước 5 → không lưu thay đổi nghiệp vụ; (3) chèn tay bản ghi đang xử lý `thoi_diem_tao` cũ hơn ngưỡng → request cùng khóa thực thi, `201`; chưa quá ngưỡng → `409`; (4) `TaiLen` với `FakeTimeProvider` và kho đối tượng giả có độ trễ: không `idle in transaction` trong `pg_stat_activity` lúc đẩy tệp; (5) endpoint PhanQuyen ghi idempotency vào `phan_quyen`, TepTin vào `tep_tin`; (6) unit test filter: thân 65 537 byte → exception, giữ chỗ bị xóa.

## 8. Outbox và Inbox

**KTB-OB-01 — Phát integration event.** Mã module M không gọi trực tiếp handler module khác; đưa event vào outbox của M qua abstraction của `Foundation.Application` (chỉ đưa vào change tracker của `<M>DbContext`); bản ghi outbox ghi trong **cùng** `SaveChangesAsync` với thay đổi nghiệp vụ; rollback thì event không tồn tại. *KC:* handler phát event rồi lỗi trước commit → outbox M không có bản ghi; thành công → đúng một bản ghi.

**KTB-OB-02 — Bảng outbox.** Mỗi schema module một bảng outbox, tối thiểu: Id event (PK = `IntegrationEvent.Id`), tên kiểu event (đầy đủ, ổn định), nội dung JSON, `thoi_diem_tao`, thời điểm xử lý xong (rỗng khi chưa), số lần thử lại, **thời điểm được thử lại tiếp theo** (= `thoi_diem_tao` khi chèn; cập nhật theo backoff sau mỗi thất bại), **thời điểm hết hạn thuê** (rỗng khi không giữ), **mã lần thuê** (ngẫu nhiên do bản sao thuê sinh), lỗi lần cuối (đã che dữ liệu nhạy cảm), `correlation_id`. Chỉ mục một phần (thời điểm được thử lại tiếp theo, `thoi_diem_tao`) với điều kiện chưa xử lý xong. Tên bảng/cột: mục 16 dòng 1. *KC:* test model EF: mỗi `<M>DbContext` có đúng một entity outbox trong schema M, đủ cột và chỉ mục một phần.

**KTB-OB-03 — Dịch vụ phát: thuê lô, xử lý ngoài giao dịch.** `BackgroundService` trong host Api, với mỗi module đã đăng ký, lặp theo chu kỳ:
1. **Thuê lô** — giao dịch ngắn trên `<M>DbContext`: chọn tối đa N bản ghi có thời điểm xử lý xong rỗng, số lần thử lại < ngưỡng, thời điểm được thử lại tiếp theo ≤ hiện tại, (hết hạn thuê rỗng hoặc < hiện tại), theo `thoi_diem_tao` tăng dần, `FOR UPDATE SKIP LOCKED`; đặt hết hạn thuê = hiện tại + T và mã lần thuê mới; **commit ngay**. "Hiện tại" lấy từ `TimeProvider` (truyền làm tham số), không từ `now()` của DB.
2. **Xử lý ngoài giao dịch** — mỗi bản ghi: giải tuần tự hóa, gọi lần lượt mọi handler đã đăng ký cho kiểu đó, mỗi handler trong scope DI riêng với giao dịch riêng của module nhận (KTB-OB-04). Không giữ giao dịch/khóa của module phát, nên không bị giới hạn bởi `idle_in_transaction_session_timeout` (60 giây) hay `statement_timeout` (30 giây) của role ứng dụng (CSDL-26).
3. **Ghi kết quả** — sau mỗi bản ghi, một `UPDATE` có điều kiện "mã lần thuê bằng mã của bản sao này": mọi handler thành công → đặt thời điểm xử lý xong, xóa thuê; có handler thất bại → tăng số lần thử lại, ghi lỗi, thời điểm thử lại tiếp theo = hiện tại + backoff lũy thừa (cơ số, trần trong `Options`), xóa thuê; số lần thử lại đạt ngưỡng → không còn được chọn, log `Error` kèm `correlation_id` (giữ bản ghi, không dọn tự động — KTB-TV-03).
4. T phải lớn hơn thời gian xử lý tối đa một lô; bản sao dừng giữa chừng thì lô được bản sao khác lấy lại sau T (giao lặp được inbox chặn).
5. N, T, chu kỳ quét, ngưỡng thử lại, cơ số/trần backoff là `Options` (`Foundation:Outbox:…`, DT-KHAC-06); mặc định chốt ở `GD2-BB-03`; kiểm lúc khởi động: T ≥ 60 giây.

Giao **ít nhất một lần**; "đúng một lần về hiệu ứng" do inbox bảo đảm; không bảo đảm thứ tự giao, handler không giả định thứ tự.
*KC:* hai instance dịch vụ phát song song trên cùng DB: mỗi event mỗi handler xử lý đúng một lần (đếm qua inbox); `FakeTimeProvider`: handler ném exception 2 lần rồi thành công → xử lý xong, số lần thử lại = 2, trước thời điểm thử lại tiếp theo bản ghi không được chọn; handler chạy > 60 giây (đồng hồ thật) → vẫn đánh dấu xong, không lỗi kết nối; A thuê rồi dừng, sau T B xử lý, A tỉnh lại ghi kết quả → `UPDATE` của A không tác động dòng nào.

**KTB-OB-04 — Inbox ở module nhận.** Handler integration event của N được Foundation bọc: mở giao dịch trên `<N>DbContext`; inbox có cặp (Id event, tên handler) thì bỏ qua; ngược lại chạy handler, ghi inbox, `SaveChangesAsync` một lần. Handler tuân KTB-SLICE-03, KTB-SLICE-04 (lưu một lần do lớp bọc thực hiện). *KC:* giao cùng event hai lần cho một handler → thay đổi nghiệp vụ một lần, inbox một bản ghi.

**KTB-OB-05 — Vị trí handler integration event.** Trong `N.Application`, triển khai interface handler integration event của `Foundation.Application`, đặt trong `Features/<Slice>/` của slice command mà nó thực hiện (qua cùng logic Domain). Tên lớp: mục 16 dòng 4. Ngoại lệ có tên: handler của hai event dùng chung (KTB-GT-06) nằm trong `NhatKy.Application`; NhatKy nhận chúng từ outbox của chính `nhat_ky`.
*KC:* test reflection — kiểu triển khai interface handler event nằm trong `*.Application`, namespace `…Features.<S>` có `<S>Command`; event thuộc `*.Modules.<X>.Contracts` thì module event ≠ module handler; event thuộc `Foundation.Contracts` thì handler thuộc `BaseAuth.Modules.NhatKy.Application`.

## 9. Domain event

**KTB-DE-01 — Phạm vi.** Domain event (`<KhaiNiem><DongTuQuaKhu>DomainEvent`, kế thừa `DomainEvent`) chỉ có hiệu lực **trong module** phát: aggregate root ghi nhận khi trạng thái đổi, handler cùng module xử lý **đồng bộ, cùng giao dịch**. Không rời module; muốn module khác biết thì phát integration event qua outbox. *KC:* KTB-AT-20.

**KTB-DE-02 — Thời điểm phát.** Interceptor `SaveChanges`, trước khi ghi DB: lấy domain event từ mọi entity đang theo dõi **triển khai `IAggregateRoot`** (theo giao diện, KTB-DOM-04), xóa danh sách trên aggregate, gọi handler (cùng scope DI, cùng `DbContext`); lặp tới khi hết event mới, tối đa 5 vòng (vượt thì ném exception); sau đó ghi outbox và lưu toàn bộ trong một giao dịch. *KC:* handler domain event ném exception → không lưu thay đổi nào của command; unit test interceptor: event sinh event, và vượt 5 vòng.

**KTB-DE-03 — Handler domain event chỉ chạm module mình.** Chỉ dùng `I<TenModule>DbContext` cùng module, `I<TenModuleKhac>Api` để đọc, và abstraction outbox; không I/O ngoài DB (email, S3, HTTP) — dùng integration event cho module chuyên trách hoặc job. *KC:* KTB-AT-21.

## 10. Result, lỗi và ProblemDetails

**KTB-LOI-01 — Kiểu Result.** `Result`, `Result<T>` (`Foundation.Domain`) bất biến: thành công (có giá trị với `Result<T>`) hoặc thất bại với `LoiMien`. `LoiMien` gồm `MaLoi` (DT-KHAC-01), `title` cố định theo mã (API-07), **loại lỗi miền** và, với lỗi validation, danh sách lỗi theo trường (API-08). Loại lỗi miền là enum của `Foundation.Domain` (tên: mục 16 dòng 3); Domain không chứa mã HTTP, không tham chiếu `StatusCodes`/`HttpStatusCode`. Ánh xạ do `ToHttpResult` chọn (API-06):
- Không tìm thấy (không tồn tại, đã xóa mềm, hoặc ngoài phạm vi dữ liệu khi chỉ định trên route — KTB-LOI-04) → `404`.
- Xung đột trạng thái (trùng giá trị duy nhất, hành động không áp dụng được ở trạng thái hiện tại) → `409`.
- Vi phạm quy tắc nghiệp vụ (đúng hình thức nhưng trái quy tắc dựa trên dữ liệu đã lưu) → `422`.
- Ngoài phạm vi dữ liệu (thân/query tham chiếu đơn vị/đối tượng ngoài phạm vi) → `403` `HeThong.PhamViDuLieu.TuChoiTruyCap`.
- Request không hợp lệ (validator thất bại, pipeline behavior tạo, kèm lỗi theo trường) → `400` `HeThong.Request.KhongHopLe`.

`<KhaiNiem>Errors` của module chỉ dùng ba loại đầu (tập {404, 409, 422} của API-06); hai loại sau chỉ do Foundation tạo. Lỗi miền là thành viên `static readonly` của `<KhaiNiem>Errors` (DT-KHAC-01); không tạo `LoiMien` bằng literal trong handler.
*KC:* test reflection DT-KHAC-01 trên mọi `*Errors`; mọi thành viên `*Errors` có loại lỗi thuộc ba loại đầu; KTB-AT-22, 39; unit test `ToHttpResult` ánh xạ đúng bảng trên.

**KTB-LOI-02 — Khi nào dùng exception.** Chỉ ném khi: (1) đối số vi phạm hợp đồng do lỗi lập trình (`ArgumentException` và lớp con); (2) bất biến aggregate bị phá do lỗi lập trình (`<MoTa>Exception` của Domain); (3) lỗi hạ tầng (DB, Valkey, S3, SMTP) — giữ nguyên exception thư viện. Không bắt exception thành `Result` ngoài hai trường hợp: `DbUpdateConcurrencyException` (→ `HeThong.ConcurrencyToken.XungDot`, 412, API-15) và vi phạm unique index biết trước (→ lỗi miền, ví dụ `PhanQuyen.VaiTro.MaDaTonTai`) — chuyển đổi đặt trong `IExceptionHandler` của Foundation và cài đặt repository, không rải trong handler. *KC:* KTB-AT-23.

**KTB-LOI-03 — Ánh xạ sang HTTP ở đúng một chỗ.** Tình huống → mã HTTP → mã lỗi: API-06; thân lỗi: API-07, API-08; mã thành công: API-05. Thành phần (đều ở `Foundation.Api` trừ khi ghi khác):
- `Result` thất bại từ handler (404/409/422, ngoài phạm vi → 403): `ToHttpResult`, nơi duy nhất biết bảng loại lỗi → mã HTTP.
- Validator thất bại (400 `HeThong.Request.KhongHopLe` kèm `errors`): pipeline behavior (`Foundation.Application`) trả `Result` thất bại → `ToHttpResult`.
- Lỗi bind/deserialize JSON, routing 404/405, 413, 415: `IExceptionHandler` + `UseStatusCodePages`.
- Thiếu/sai permission code (403 `HeThong.QuyenHan.TuChoiTruyCap`), thiếu token (401): handler `QuyenHanRequirement`, `IAuthorizationMiddlewareResultHandler`.
- `Idempotency-Key` (400/409/422), `If-Match` (412/428): endpoint filter idempotency, kiểm tra `If-Match`, `IExceptionHandler` cho `DbUpdateConcurrencyException`.
- Rate limit (429): `OnRejected` (`RejectionStatusCode = 429`, `Retry-After`).
- Exception không xử lý (500 `HeThong.Loi.KhongXacDinh`): `IExceptionHandler`.

Endpoint, handler, module không tự tạo ProblemDetails, không gọi `TypedResults.Problem`/`Results.Problem`/`TypedResults.StatusCode`. `title` là câu tiếng Việt cố định theo mã lỗi, khai báo cùng chỗ với mã lỗi (API-07); frontend không hiển thị `title`/`detail`, dựng thông điệp từ khóa `loi.*` sinh từ `code` (DT-I18N-03).
*KC:* test tích hợp API-06 (theory từng tình huống: cặp mã HTTP + `code`, có `traceId`, `correlationId`); test `Production` API-07 (thân 500 không chứa tên exception, stack trace); KTB-AT-36.

**KTB-LOI-04 — Không tiết lộ tồn tại qua lỗi.** Đối tượng chỉ định bằng tham số route (`{id}`, `{<khaiNiem>Id}`, `{ma}`) nằm ngoài phạm vi dữ liệu của chủ thể, ở **mọi** phương thức HTTP, trả 404 `HeThong.TaiNguyen.KhongTimThay` (không 403); nhật ký an ninh vẫn ghi đúng sự thật (`LoaiSuKien.TuChoiTruyCap`). 403 `HeThong.PhamViDuLieu.TuChoiTruyCap` chỉ khi thân/query **tham chiếu** đơn vị/đối tượng ngoài phạm vi (API-06).
*KC:* chủ thể phạm vi `DonVi` gọi `GET`, `PUT`, `DELETE` và một `POST …/{id}/<hanh-dong>` trên bản ghi đơn vị khác → mỗi lời gọi 404 `HeThong.TaiNguyen.KhongTimThay`, nhật ký an ninh có bản ghi `TuChoiTruyCap` tương ứng.

## 11. Host API và pipeline request

**KTB-HOST-01 — Đăng ký module.** Mỗi module có `<TenModule>ModuleExtensions` trong `M.Infrastructure`:
- `Add<TenModule>Module(this IHostApplicationBuilder builder)`: đăng ký `<TenModule>DbContext` (qua phương thức chung, gắn interceptor), `I<TenModule>DbContext`, `I<TenModule>Api`, validator, handler event, cài đặt port, kho idempotency keyed theo tên module, ba tác vụ dọn (KTB-TV-03), `Options` (`Modules:<TenModule>:…`), job, health check phụ thuộc riêng (S3, ClamAV, SMTP) và singleton `IModule` (`<TenModule>Module`).
- `Map<TenModule>Endpoints(this IEndpointRouteBuilder endpoints)`: trên nhóm đã có `/api/v{version:apiVersion}`, tạo nhóm con `<module-kebab>` gắn tag OpenAPI `<TenModule>`, tập phiên bản và **metadata tên module** (`IModule.Ten`, filter idempotency dùng chọn `DbContext`), rồi gọi **tường minh** `Map<Slice>Endpoint` của mọi slice có endpoint (API-01); không quét assembly.
- `MapDinhDanhOidcEndpoints`, `MapThongBaoHubEndpoints` (chỉ hai module này, KTB-TANG-05): gọi trên `app`, không dưới `/api`.

`IModule` (`Foundation.Application`; tên thành viên: mục 16 dòng 16) có đúng ba thành viên: tên module (∈ M), tên schema, kiểu lớp hằng `<TenModule>QuyenHan` (`System.Type`). PhanQuyen đồng bộ quyền hạn (mục 15 bước 9) bằng cách duyệt mọi `IModule` trong DI.

`Program.cs` host Api theo thứ tự: `AddServiceDefaults()`; `AddFoundationSerilog()` (provider log duy nhất, NK-11); `AddFoundation()`; `Services.AddMediator()`; `Add<M>Module()` cho 8 module hệ thống rồi module nghiệp vụ; `Build()`; `UseFoundation()` (KTB-HOST-02); `MapApiVersionGroup()` (mục 16 dòng 14) rồi `Map<M>Endpoints()` từng module (hệ thống trước, nghiệp vụ sau); `MapDinhDanhOidcEndpoints()`; `MapThongBaoHubEndpoints()`; `MapDefaultEndpoints()` (`/health/live`, `/health/ready` ở MỌI môi trường, KTB-BFF-03); `Run()`.

*KC:* integration test: tập `IModule.Ten` trong DI = tập module có assembly `*.Modules.*.Infrastructure` được host tham chiếu; kiểu lớp hằng quyền hạn thuộc `*.Modules.<Ten>.Contracts`, tên `<Ten>QuyenHan`; mọi endpoint dưới `/api/v{n}/<m-kebab>/` có metadata tên module = `<M>`; mỗi assembly `*.Modules.<M>.Application` có ≥ 1 route dưới `/api/v{n}/<m-kebab>/`; KTB-AT-26.

**KTB-HOST-02 — Thứ tự middleware host Api.** `UseFoundation()` áp dụng đúng thứ tự (định tuyến tự động chạy trước bước 1):
1. `UseForwardedHeaders` (chỉ tin proxy khai báo trong `Options`, BM-TQ-07).
2. `CorrelationIdMiddleware` (đọc/tạo `X-Correlation-Id`, log scope, `Activity`; header phản hồi qua `Response.OnStarting`).
3. `SecurityHeadersMiddleware` — đặt **mọi** security header (gồm `Strict-Transport-Security` khi không phải Development; không dùng `UseHsts`) qua `Response.OnStarting`; đứng **trước** `UseExceptionHandler` vì `ExceptionHandlerMiddleware` gọi `Response.Clear()`.
4. Log request (Serilog, không ghi thân request/response).
5. `UseExceptionHandler` + `UseStatusCodePages`.
6. `UseRequestTimeouts` (API-18).
7. `UseAuthentication`.
8. `UseRateLimiter` — **sau** xác thực (chính sách theo chủ thể đọc `HttpContext.User`), **trước** phân quyền (request bị từ chối quyền vẫn bị tính).
9. `UseAuthorization`.
10. Middleware đệm thân cho endpoint có metadata idempotency (KTB-IDEM-01).
11. Endpoint (filter `Idempotency-Key`; kiểm tra `If-Match`, API-15).

Khóa phân vùng rate limiting (giá trị giới hạn là `Options`, `GD2-BB-04`; tên chính sách: API-12, mục 16):
- Mặc định route đã xác thực (mọi endpoint dưới `/api/` không `AllowAnonymous`): `NguoiDung` → `chu_the_id`; `TaiKhoanDichVu` client credentials → `client_id`; `TaiKhoanDichVu` API key → `TienTo` API key (BM-XT-01); chưa xác thực (sẽ nhận `401`) → `DiaChiIp`.
- Route ẩn danh đăng nhập/quên mật khẩu (từng route trong lớp hằng route ẩn danh của DinhDanh; API-12): hai giới hạn đồng thời `DiaChiIp` **và** định danh người dùng nhập (đã chuẩn hóa, băm SHA-256 trước khi làm khóa).
- `/connect/*` (`MapDinhDanhOidcEndpoints`): `DiaChiIp`.
- Hub `/hubs/thong-bao` (request bắt tay): `chu_the_id`.
- `/health/*` không bị rate limiting. OpenAPI (`/openapi/v1.json`) và Scalar (`/scalar`) map theo API-20 (DT-API-07).

*KC:* integration test: (1) endpoint thử nghiệm ném exception → `500` ProblemDetails có `X-Correlation-Id`, `Strict-Transport-Security` (`Production`), `X-Content-Type-Options`, `Content-Security-Policy`; (2) proxy tin cậy + `X-Forwarded-For` khác nhau → hai phân vùng IP khác nhau; (3) hai chủ thể đã xác thực cùng IP: A vượt giới hạn → `429` có `Retry-After`, B vẫn `200`; (4) chủ thể không có permission code gửi dồn dập → sau ngưỡng `429` thay vì `403`; (5) route ẩn danh đăng nhập: cùng IP đổi tên đăng nhập vẫn bị chặn theo IP, cùng tên đổi IP vẫn bị chặn theo tên; (6) `/scalar` → `404` ở `Production`; (7) `/health/ready` vượt ngưỡng mặc định không nhận `429`.

**KTB-HOST-03 — Xác thực tại Api.** Api chấp nhận: (1) access token do OpenIddict của chính nó phát hành (validation cục bộ), từ BFF hoặc client máy-với-máy; (2) API key tài khoản dịch vụ (scheme riêng của DinhDanh). Cookie duy nhất Api đặt là **tập đóng cookie tương tác của Identity**: cookie phiên đăng nhập Identity và cookie trung gian bước MFA; tên theo DT-KHAC-11 (tiền tố `__Host-`, mục 16 dòng 18), `Secure`, `HttpOnly`, `SameSite=Strict`, `Path=/`, không `Domain`; cookie "ghi nhớ trình duyệt cho MFA" tắt. Tập tên khai báo trong một lớp hằng của DinhDanh, BFF dùng để lọc (KTB-BFF-01). Cookie chỉ do route ẩn danh của luồng tương tác dưới `/api/` và `/connect/authorize`, `/connect/logout` đặt; Api **không** nhận cookie làm bằng chứng xác thực ở endpoint nào khác (scheme mặc định mọi endpoint dưới `/api/` là bearer/API key). Mọi endpoint dưới `/api/` yêu cầu xác thực, trừ danh sách công khai DinhDanh khai báo bằng `AllowAnonymous` trong **một** lớp hằng route ẩn danh (CH-09, API-12).
*KC:* duyệt `EndpointDataSource`: mọi route dưới `/api/` có metadata xác thực, trừ route trong lớp hằng DinhDanh (so khớp nguyên văn); endpoint có permission code chỉ kèm cookie Identity hợp lệ (không bearer) → `401`; mọi phản hồi có `Set-Cookie` thì tên cookie thuộc tập đóng và route thuộc route ẩn danh của luồng tương tác hoặc `/connect/authorize`, `/connect/logout`.

**KTB-HOST-04 — Phân quyền luôn ở backend.** Kiểm tra quyền ở frontend chỉ phục vụ trải nghiệm; backend luôn kiểm tra lại bằng policy permission code ở endpoint (DT-QH-04) và phạm vi dữ liệu trong handler; không endpoint nào dựa vào việc frontend ẩn nút. *KC:* mỗi endpoint có permission code: gọi trực tiếp API bằng chủ thể không có quyền → 403; e2e giai đoạn 5 gọi API trực tiếp với tài khoản thiếu quyền.

## 12. BFF, AppHost, ServiceDefaults

**KTB-BFF-01 — Phạm vi `BaseAuth.Bff`.**
- Tham chiếu `BaseAuth.ServiceDefaults` và `Foundation.Api`; **không** tham chiếu `BaseAuth.Modules.*`, `Foundation.Infrastructure`; đồ thị gói đã giải (kể cả bắc cầu) không chứa `Microsoft.EntityFrameworkCore*`, `Npgsql*`, `OpenIddict*`, `Quartz*`, `Duende*`; không truy cập PostgreSQL, không chuỗi kết nối DB.
- Gói: `Yarp.ReverseProxy`, `Microsoft.AspNetCore.Authentication.OpenIdConnect`, `Microsoft.Extensions.Caching.StackExchangeRedis` (kho ticket phía máy chủ trong Valkey), Data Protection lưu khóa trong Valkey.
- Route/cluster YARP khai báo **trong mã** (`LoadFromMemory`), địa chỉ cluster qua service discovery (`https+http://api`); không dùng section `ReverseProxy` trong appsettings (DT-KHAC-06).

**Bảng route origin BFF (đóng).** Đường dẫn không khớp dòng nào trả `404` do BFF sinh. Cột: xử lý; phiên BFF; cookie chuyển tới Api; header BFF gắn; `Set-Cookie` từ Api về trình duyệt; CSRF.
- **A** `/bff/login` (`GET`), `/bff/logout` (`POST`), `/bff/session` (`GET`), callback handler OpenID Connect (DT-API-07): BFF xử lý; phiên: `/bff/logout`, `/bff/session` có (không phiên → `/bff/session` trả chưa xác thực, `/bff/logout` trả `401`), `/bff/login` không; không chuyển cookie; CSRF `X-CSRF-TOKEN` cho `/bff/logout`.
- **B** Route ẩn danh luồng đăng nhập dưới `/api/v{n}/dinh-danh/…` — đúng tập lớp hằng route ẩn danh DinhDanh (KTB-HOST-03), mọi phương thức Api khai báo: YARP → `api`; không cần phiên; chuyển **chỉ** cookie thuộc tập đóng Identity; không gắn `Authorization` (kể cả có phiên); `Set-Cookie` chỉ cookie thuộc tập đóng, tên khác bị xóa; CSRF `X-CSRF-TOKEN` cho phương thức khác `GET`/`HEAD`/`OPTIONS`.
- **C** `/connect/authorize` (`GET`), `/connect/logout` (`GET`): YARP → `api`; không cần phiên; chuyển **chỉ** cookie tập đóng Identity; không gắn `Authorization`; `Set-Cookie` chỉ tập đóng; không CSRF (`GET`; `SameSite=Strict`).
- **D** `/api/{**}` trừ dòng B: YARP → `api`; cần phiên, không phiên → `401` ProblemDetails (không redirect; frontend điều hướng `/bff/login`); **không** chuyển cookie — xóa toàn bộ header `Cookie`; gắn `Authorization: Bearer <access token>` từ ticket phía máy chủ, làm mới khi gần hết hạn; xóa mọi `Set-Cookie`; CSRF `X-CSRF-TOKEN` cho phương thức khác `GET`/`HEAD`/`OPTIONS`.
- **E** `/hubs/{**}` (kể cả WebSocket): YARP → `api`; cần phiên, không phiên → `401`; xóa header `Cookie`; `Authorization: Bearer`; kiểm `Origin` = origin BFF cho request bắt tay; không chuyển `Set-Cookie`; CSRF: `SameSite=Strict` và kiểm `Origin` (KTF-AN-08).
- **F** `/health/live`, `/health/ready` (`GET`): health check của BFF (KTB-BFF-03); không phiên, không chuyển cookie.
- **G** Mọi đường dẫn khác, **chỉ** `GET`/`HEAD`, **không** bắt đầu `/api/`, `/hubs/`, `/bff/`, `/connect/`, `/.well-known/`, `/health/`: tệp tĩnh Angular; không khớp tệp → fallback `index.html` (chèn CSP nonce mỗi request); không phiên. Dev: dòng G chuyển tới dev server Angular.

Quy tắc kèm theo:
- **Back-channel không lộ qua BFF:** `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo`, `/.well-known/*` trả `404` từ BFF. Handler OIDC của BFF gọi trực tiếp cluster `api` qua mạng nội bộ: đọc discovery từ địa chỉ nội bộ và ghi đè endpoint token, thu hồi, userinfo bằng địa chỉ nội bộ; chỉ `authorization_endpoint`, `end_session_endpoint` dùng origin công khai BFF.
- **Origin công khai:** issuer OpenIddict và RP ID passkey (BM-XT-14) là origin công khai BFF, lấy từ `Options` DinhDanh (`Modules:DinhDanh`), không suy từ request; Api không dùng `Host` của request để dựng URL.
- Hai phản hồi lỗi do BFF sinh: `401` `HeThong.Token.KhongHopLe`, `403` `HeThong.Csrf.KhongHopLe` (API-06).
- Danh sách route dòng B giữ trong lớp hằng của BFF; KTB-AT-43 so khớp nguyên văn với DinhDanh; tập tên cookie tương tác cũng vậy.
- **Cookie CSRF** `__Host-<maduan>-csrf`: BFF đặt khi phục vụ `index.html` cho request chưa có cookie này, thay giá trị khi tạo phiên BFF (BM-PH-03), xóa khi đăng xuất.
- **Cookie trình duyệt giữ** (cơ sở e2e KTF-AN-01): lúc đăng nhập — CSRF, cookie tạm handler OIDC (tương quan, nonce; tên theo DT-KHAC-11), cookie tương tác Identity; sau đăng nhập — `__Host-<maduan>-bff`, `__Host-<maduan>-csrf`, cookie phiên Identity (giữ tới đăng xuất/hết hạn); sau đăng xuất (`/bff/logout` rồi `/connect/logout`) — không còn `__Host-<maduan>-bff` và cookie Identity.
- BFF ghi đè (không nối) `X-Forwarded-For`, `X-Forwarded-Proto` trước khi chuyển (BM-TQ-07) và chuyển nguyên văn `X-Correlation-Id` (API-17).
- Luồng OIDC chi tiết: `bao-mat.md` BM-XT-*, BM-PH-*.

*KC:* KTB-AT-27, 43; `BaseAuth.Bff.IntegrationTests` (WireMock.Net làm Api giả, Valkey Testcontainers), mỗi ý một test:
1. `GET /api/v1/phan-quyen/vai-tro` không phiên → `401` `HeThong.Token.KhongHopLe`, Api giả không nhận request.
2. `POST /api/…` (D) thiếu/sai `X-CSRF-TOKEN` → `403` `HeThong.Csrf.KhongHopLe`, Api giả không nhận.
3. Request D có phiên, trình duyệt gửi cookie BFF, cookie Identity, cookie lạ → Api giả nhận `Authorization: Bearer`, **không** header `Cookie`; Api giả trả `Set-Cookie` → trình duyệt không nhận.
4. Request B cùng ba cookie → Api giả nhận `Cookie` chỉ chứa cookie Identity, không `Authorization`; `Set-Cookie` thuộc tập đóng chuyển về, tên khác bị xóa; `POST` thiếu `X-CSRF-TOKEN` → `403`.
5. `GET /connect/authorize?…`, `GET /connect/logout?…` cùng ba cookie → Api giả nhận như ý 4; `POST /connect/authorize` → `404`, Api giả không nhận.
6. `GET`, `POST` tới `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo`, `/.well-known/openid-configuration` → `404` do BFF (thân không phải `index.html`), Api giả không nhận.
7. `POST /khong-ton-tai` và `GET /api/v1/khong-ton-tai` không phiên → không trả `index.html` (lần lượt `404`, `401`).
8. `/hubs/thong-bao` WebSocket có `Origin` khác origin BFF → từ chối; đúng origin, có phiên → Api giả nhận `Authorization: Bearer`, không `Cookie`.
9. `index.html` có nonce khác nhau ở hai request liên tiếp và trùng nonce trong `Content-Security-Policy`; request đầu không có cookie CSRF nhận `Set-Cookie` `__Host-<maduan>-csrf`.
10. Cookie do BFF đặt theo DT-KHAC-11 và BM-PH-02; mọi phản hồi của BFF trong bộ test không chứa chuỗi access/refresh token đã cấp (ADR-0006 mục Kiểm chứng).

**KTB-BFF-02 — `BaseAuth.AppHost`.** Tài nguyên dev: `postgres` với database `<maduan>-db`, `valkey`, `kho-doi-tuong`, `mailpit`, `clamav`, project `api`, project `bff`, dev server Angular (`src/frontend`); `bff` tham chiếu `api` và dev server; `api` tham chiếu `<maduan>-db`, `valkey`, `kho-doi-tuong`, `mailpit`, `clamav`. Tên theo DT-KHAC-06. AppHost không được project nào tham chiếu. *KC:* `BaseAuth.AppHost.UnitTests` (KTB-TEST-03) dùng `DistributedApplicationTestingBuilder` (không khởi động container): đúng tập tên và quan hệ tham chiếu.

**KTB-BFF-03 — `ServiceDefaults` và health check.** ServiceDefaults: OpenTelemetry (OTLP qua biến môi trường), **hạ tầng** health check, service discovery, resilience `HttpClient` (`Microsoft.Extensions.Http.Resilience`); `Api` và `Bff` tham chiếu; không mã nghiệp vụ, **không** kiểm tra phụ thuộc cụ thể (không Npgsql, không gói health check DB/Valkey) vì gói đi vào image `bff`.
- `AddHealthChecks()` với kiểm tra "tiến trình còn sống" thẻ `live`; `MapDefaultEndpoints` map `/health/live` (thẻ `live`) và `/health/ready` (mọi kiểm tra thẻ `ready`) ở **mọi môi trường**, `AllowAnonymous`, không rate limiting, thân chỉ là chuỗi trạng thái (`Healthy`/`Degraded`/`Unhealthy`), không chi tiết từng kiểm tra.
- Thẻ `ready` do host đăng ký: Api — PostgreSQL, Valkey (`Foundation.Infrastructure`, gọi từ `AddFoundation`), migration chờ áp dụng (CSDL-22), phụ thuộc riêng module (S3, ClamAV, SMTP — trong `Add<TenModule>Module`); Bff — Valkey (kho ticket, khóa Data Protection) trong `Program.cs` Bff bằng gói không kéo `Npgsql*`/`Microsoft.EntityFrameworkCore*` (KTB-AT-27).

*KC:* Api ở `Production`: `/health/live`, `/health/ready` → `200`; dừng PostgreSQL → `/health/ready` `503`, `/health/live` `200`; thân không chứa tên kiểm tra hay thông điệp exception; Bff ở `Production`: `/health/ready` `503` khi dừng Valkey; KTB-AT-28.

**KTB-BFF-04 — Triển khai.** Hai image `api`, `bff` (DT-TK-02). `deploy/bff.dockerfile` build frontend (Node 24) và host Bff, chép build Angular vào `wwwroot` của Bff; không image riêng cho frontend.
- Image runtime cả hai: `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` (ghim `@sha256:…`); biến thể `-extra` (ICU, tzdata) vì cần giờ `Asia/Ho_Chi_Minh` và văn hóa `vi`.
- Chạy bằng người dùng không phải root (người dùng `app` của image chiseled).
- Image chiseled không có shell/`curl`/`wget`: Dockerfile **không** khai báo `HEALTHCHECK`; giám sát qua HTTP `/health/live`, `/health/ready` từ bên ngoài container (proxy/hệ thống giám sát đơn vị triển khai; bước kiểm tra của job CI chạy compose). Không thêm công cụ thăm dò vào image.

*KC:* job CI build image: `FROM` giai đoạn runtime trong `deploy/api.dockerfile`, `deploy/bff.dockerfile` khớp `^FROM mcr\.microsoft\.com/dotnet/aspnet:10\.0-noble-chiseled-extra@sha256:[0-9a-f]{64}( AS .+)?$`; không dòng `HEALTHCHECK`; `docker inspect` `User` khác `root`/`0`; image `bff` chứa `wwwroot/index.html`; image `bff` không có `Microsoft.EntityFrameworkCore*.dll`, `Npgsql*.dll`.

## 13. Tác vụ nền

**KTB-TV-01 — Vị trí và hình dạng job.** Job của M là `<Slice>Job` (DT-KHAC-05) trong `M.Infrastructure/Jobs/`, triển khai `IJob` Quartz.NET, khai báo hằng `MaTacVu` và lịch mặc định. Thân job chỉ: tạo scope, gửi `<Slice>Command` của M qua `ISender`, ghi log kết quả; logic ở handler. Đăng ký trong `Add<TenModule>Module` qua phương thức chung; TacVuNen cấu hình scheduler (job store PostgreSQL schema `tac_vu_nen`, cluster), ghi `LanChay` qua listener Quartz, cung cấp API xem/chạy ngay.
Ngoại lệ có tên: ba tác vụ dọn của KTB-TV-03 nằm trong `Foundation.Infrastructure` ở thư mục tính năng `Outbox/`, `Inbox/`, `Idempotency/` (KTB-CAU-03), không có hằng `MaTacVu` (một lớp đăng ký một lần mỗi module với mã khác nhau) và thao tác trực tiếp trên `DbContext` module thay vì gửi command.
*KC:* KTB-AT-33; kiểu thuộc `*.Modules.*` có hằng `MaTacVu` đúng DT-KHAC-05; tập kiểu `IJob` trong `Foundation.Infrastructure` = đúng ba kiểu KTB-TV-03; `ChayNgay` một job mẫu tạo `tac_vu_nen.lan_chay` kết quả `ThanhCong`.

**KTB-TV-02 — Chủ thể job.** Chạy với `LoaiChuThe.HeThong` (theo lịch) hoặc chủ thể đã gọi `ChayNgay`; `IChuTheHienTai` trong scope job trả đúng chủ thể đó. Phạm vi dữ liệu trong scope job là toàn hệ thống bất kể chủ thể (KTB-GT-04). *KC:* job theo lịch ghi `tao_boi_id`/`loai_chu_the` của hệ thống; `ChayNgay` bởi người dùng A ghi chủ thể A trong `lan_chay`.

**KTB-TV-03 — Dọn bảng kỹ thuật mọi module.** Mỗi module đã đăng ký (8 hệ thống và mọi nghiệp vụ) có đúng ba tác vụ, do `Add<TenModule>Module` đăng ký qua phương thức chung; thời hạn theo CSDL-20 và API-13 mục 7. Tên: mục 16 dòng 19.
- Dọn outbox: xóa vật lý bản ghi đã xử lý xong quá 7 ngày; **không bao giờ** xóa bản ghi chưa xử lý xong, kể cả vượt ngưỡng thử lại (KTB-OB-03 bước 3).
- Dọn inbox: xóa bản ghi quá 7 ngày.
- Dọn idempotency: xóa bản ghi (mọi trạng thái) có `thoi_diem_tao` quá 24 giờ.
- Lịch mặc định mỗi giờ (dữ liệu của TacVuNen, đổi được lúc chạy); xóa theo lô tối đa 1 000 dòng/giao dịch (CSDL-24) bằng `ExecuteDelete`, kèm bản ghi kiểm toán tổng hợp trong cùng giao dịch (NK-07 mục 4). Chủ thể `LoaiChuThe.HeThong` (KTB-TV-02); mốc thời gian từ `TimeProvider`.

*KC:* `FakeTimeProvider` trên module mẫu: outbox xử lý xong 7 ngày 1 giây bị xóa, 6 ngày 23 giờ 59 phút còn, vượt ngưỡng thử lại 30 ngày còn; inbox tương tự; idempotency 24 giờ 1 giây bị xóa, 23 giờ 59 phút còn; khởi động host: Quartz có đúng 3 × (số `IModule`) tác vụ dọn với mã đúng mẫu.

## 14. Test kiến trúc

**KTB-TEST-01 — Công cụ và vị trí.** `src/backend/tests/BaseAuth.ArchitectureTests/`: ArchUnitNET (Apache-2.0) cho phụ thuộc kiểu và lời gọi; `System.Xml.Linq` đọc `.slnx`/`.csproj`; reflection cho hình dạng kiểu; Roslyn (`Microsoft.CodeAnalysis.CSharp`) cho cú pháp (KTB-AT-23, 37). Luật cấm API: `Microsoft.CodeAnalysis.BannedApiAnalyzers` (MIT) với `src/backend/BannedSymbols.txt`. *KC:* CI chạy `dotnet test` cho `BaseAuth.ArchitectureTests` mỗi PR; thất bại chặn merge.

**KTB-TEST-02 — Danh sách luật.** "Phụ thuộc" gồm kế thừa, trường, tham số, kiểu trả về, biến cục bộ, attribute, lời gọi. Cách kiểm trong ngoặc cuối: CSPROJ = đọc `.csproj`; ARCH = ArchUnitNET; REF = reflection; ROS = Roslyn; BAN = BannedApiAnalyzers.
- **KTB-AT-01** `M.Domain` chỉ có `ProjectReference` tới `Foundation.Domain` (CSPROJ).
- **KTB-AT-02** `M.Contracts` chỉ có `ProjectReference` tới `Foundation.Contracts` (CSPROJ).
- **KTB-AT-03** `M.Application` chỉ có `ProjectReference` tới `M.Domain`, `M.Contracts`, `Foundation.{Domain,Contracts,Application,Api}`, `N.Contracts` (CSPROJ).
- **KTB-AT-04** `M.Infrastructure` chỉ có `ProjectReference` tới `M.Domain`, `M.Contracts`, `M.Application`, `Foundation.*`, `N.Contracts` (CSPROJ).
- **KTB-AT-05** Chỉ host `BaseAuth.Api` (`<TenDuAn>.Api`) và project test được tham chiếu `*.Infrastructure` của module; không project nguồn nào tham chiếu `N.Domain`, `N.Application`, `N.Infrastructure` từ M (CSPROJ).
- **KTB-AT-06** Không kiểu trong assembly module M phụ thuộc kiểu trong `*.Modules.N.Domain`, `.Application`, `.Infrastructure` (ARCH).
- **KTB-AT-07** `Foundation.*` tuân KTB-BB-02 và không phụ thuộc namespace `*.Modules.*` (CSPROJ + ARCH).
- **KTB-AT-08** `*.Domain` (trừ ngoại lệ DinhDanh/Identity KTB-TANG-03) không phụ thuộc `Microsoft.*`, `Mediator`, `FluentValidation`, `Npgsql`, `OpenIddict`, `Quartz`, `Riok.Mapperly`, `System.TimeProvider` (liệt kê đích danh); không `PackageReference` ngoài ngoại lệ; gói từng project Foundation thuộc danh sách "Gói" KTB-BB-01 (`Foundation.Application` không có `Microsoft.EntityFrameworkCore*`) (ARCH + CSPROJ).
- **KTB-AT-09** Trong `*.Application`, chỉ kiểu tên kết thúc `Endpoint`/`Request`, và kiểu `[CompilerGenerated]` lồng (trực tiếp/gián tiếp) trong kiểu như vậy (`<>c`, `<>c__DisplayClass…`), được phụ thuộc `Microsoft.AspNetCore`, `Asp.Versioning`; `[CompilerGenerated]` lồng trong kiểu khác không được miễn (ARCH).
- **KTB-AT-10** Mỗi `*.Modules.<M>.Infrastructure` có đúng một kiểu kế thừa `DbContext`, tên `<M>DbContext`, triển khai `I<M>DbContext` ở `*.Modules.<M>.Application`; không assembly nào khác (trừ test) có kiểu kế thừa `DbContext` (REF).
- **KTB-AT-11** Mọi entity type trong model `<M>DbContext` có kiểu CLR thuộc assembly module M, `Foundation.Infrastructure` (outbox, inbox, idempotency) hoặc thư viện được miễn (từ điển mục 7) (duyệt `IModel`).
- **KTB-AT-12** Thuộc tính public của kiểu kế thừa `Entity<>` hoặc triển khai `IAggregateRoot` không có setter `public`; collection khai báo `IReadOnlyCollection<T>`/`IReadOnlyList<T>`. Miễn đúng: thuộc tính có `DeclaringType` là `IdentityUser<>` trên `TaiKhoan` (duy nhất do KTB-AT-40 kiểm) (REF).
- **KTB-AT-13** Sau mọi migration trên Testcontainers: không khóa ngoại (`pg_constraint`, `contype = 'f'`) nào có bảng nguồn và đích khác schema; không bảng ứng dụng nào trong schema `public` (integration test `pg_catalog`).
- **KTB-AT-14** Kiểu kế thừa `IntegrationEvent`: trong `*.Contracts`, `sealed`, record, mọi thuộc tính `init`-only, kiểu thuộc tập cho phép KTB-GT-06; trong `Foundation.Contracts` có đúng 2 kiểu (REF).
- **KTB-AT-15** `…Application.Features.<S1>` không phụ thuộc `…Features.<S2>` (ARCH slice rule).
- **KTB-AT-16** Mỗi `<S>Command`/`<S>Query` có đúng một `<S>Handler` cùng namespace; `TResponse` là `Result`/`Result<T>`; có thuộc tính public thì có đúng một `<S>Validator` cùng namespace; mọi kiểu `*Handler`, `*Command`, `*Query`, `*Validator` `sealed`; mọi `<S>Endpoint` là `static class` có đúng một phương thức public `Map<S>Endpoint` (API-01) (REF).
- **KTB-AT-17** Handler (command, query, domain event, integration event) không phụ thuộc `Mediator.IMediator`, `ISender`, `IPublisher` (ARCH).
- **KTB-AT-18** Mọi `I<M>Api` trong `*.Contracts`: phương thức bắt đầu `Lay`, `LayDanhSach`, `Co`, `La`, `Da`; trả `Task<T>`/`ValueTask<T>`; `T` và mọi kiểu tham số thuộc `*.Contracts` cùng module, `Foundation.Contracts` hoặc `System.*`; không `IQueryable<>`, không `Expression<>`; tham số cuối `CancellationToken` (REF).
- **KTB-AT-19** Cài đặt `I<M>Api` tên `<M>Api`, trong `*.Modules.<M>.Application` (REF).
- **KTB-AT-20** Kiểu kế thừa `DomainEvent` chỉ trong `*.Domain`; handler domain event trong `*.Application` cùng module với event (REF).
- **KTB-AT-21** Handler domain event không phụ thuộc `HttpClient`, namespace `System.Net`, kiểu trong `*.Infrastructure` (ARCH).
- **KTB-AT-22** Constructor/phương thức tạo `LoiMien` chỉ được gọi từ kiểu tên kết thúc `LoiMiens` và `Foundation.*` (ARCH lời gọi).
- **KTB-AT-23** Kiểu tên kết thúc `Handler` không có khối `catch` (ROS).
- **KTB-AT-24** Chỉ `BaseAuth.Api` (`<TenDuAn>.Api`) có `PackageReference` `Mediator.SourceGenerator` (CSPROJ).
- **KTB-AT-25** Không gói cấm KTB-PT-02 mục 3 trong `Directory.Packages.props` hay `.csproj`; mọi `PackageReference` không ghi `Version` (CPM) (đọc tệp).
- **KTB-AT-26** Mọi `<S>Endpoint` trong `*.Application` có route tên `<S>` trong `EndpointDataSource` của host (integration test).
- **KTB-AT-27** `BaseAuth.Bff` chỉ có `ProjectReference` tới `ServiceDefaults`, `Foundation.Api`; đồ thị gói **đã giải** (mục `targets` của `obj/project.assets.json` sau `dotnet restore`, gồm bắc cầu) không có gói tên bắt đầu `Microsoft.EntityFrameworkCore`, `Npgsql`, `OpenIddict`, `Quartz`, `Duende`; thư mục publish của Bff (job CI build image) không có `Microsoft.EntityFrameworkCore*.dll`, `Npgsql*.dll` (CSPROJ + `project.assets.json` + CI).
- **KTB-AT-28** `ServiceDefaults` không có `ProjectReference` và không `PackageReference` tên chứa `Npgsql`, `EntityFrameworkCore`, `HealthChecks.NpgSql`, `HealthChecks.Redis`; `AppHost` không được project nào tham chiếu ngoài `AppHost.UnitTests` (CSPROJ).
- **KTB-AT-29** `*.Domain`, `*.Application` không phụ thuộc `ClaimsPrincipal`, `HttpContext`, `IHttpContextAccessor` (DT-TRON-07) (ARCH).
- **KTB-AT-30** Cấm `DateTime.Now`, `UtcNow`, `Today`, `DateTimeOffset.Now`, `UtcNow`, `Guid.NewGuid()`, `Guid.CreateVersion7()` không tham số (dùng `TimeProvider`, `Guid.CreateVersion7(thoiDiem)`; CSDL-04, ADR-0021 QĐ 2) trong mọi project nguồn (không áp dụng test) (BAN).
- **KTB-AT-31** Cấm `System.Transactions.TransactionScope`, `Console.Write`, `Console.WriteLine`, `Debug.WriteLine`, `Newtonsoft.Json.*` trong mọi project nguồn (BAN).
- **KTB-AT-32** Cấm `ExecuteSqlRaw*`, `FromSqlRaw` (chỉ `ExecuteSql`/`FromSql` với chuỗi nội suy tham số hóa) (BAN).
- **KTB-AT-33** Kiểu triển khai `Quartz.IJob` chỉ trong `*.Infrastructure`, namespace kết thúc `.Jobs` (REF).
- **KTB-AT-34** Mọi `DbSet<T>` trong `I<M>DbContext` có `T` triển khai `IAggregateRoot` (REF).
- **KTB-AT-35** Không `[assembly: InternalsVisibleTo]` trỏ tới assembly không phải test của cùng project (REF).
- **KTB-AT-36** Kiểu tên kết thúc `Endpoint`/`Handler` không gọi `TypedResults.Problem`, `Results.Problem`, `TypedResults.StatusCode`, `TypedResults.ValidationProblem` (ARCH lời gọi).
- **KTB-AT-37** Trong `*.Modules.<M>.*`, đối số chuỗi (literal, nội suy, hằng) của `FromSql`, `FromSqlInterpolated`, `SqlQuery`, `ExecuteSql`, `ExecuteSqlAsync`, `ExecuteSqlInterpolated*`, `MigrationBuilder.Sql` không chứa tên schema module N ≠ M dạng `<schema_n>.` hoặc `"<schema_n>".` (không phân biệt hoa thường); tập schema từ tập M (từ điển 9.1) (ROS).
- **KTB-AT-38** `PackageReference` của `*.Modules.<M>.Application` chỉ thuộc {`Microsoft.EntityFrameworkCore`, `Riok.Mapperly`}; `Npgsql*`, `OpenIddict*`, `Quartz*`, `Microsoft.AspNetCore.Identity*`, `Yarp*` không có trong `.csproj` `*.Application` nào; ở `*.Modules.<M>.Infrastructure`, `OpenIddict*` và `Microsoft.AspNetCore.Identity*` chỉ ở DinhDanh, `Quartz*` chỉ ở TacVuNen (ngoài `Foundation.Infrastructure`) (CSPROJ).
- **KTB-AT-39** `*.Domain` không phụ thuộc `StatusCodes`, `HttpStatusCode`; `LoiMien` và enum loại lỗi miền không có thành viên số mang mã HTTP (không thuộc tính/trường tên chứa `Http` hay `Status`) (ARCH + REF).
- **KTB-AT-40** Tập kiểu kế thừa `IdentityUser<>` trong mọi assembly không phải test = đúng {`BaseAuth.Modules.DinhDanh.Domain.TaiKhoan`}; `TaiKhoan` triển khai `IAggregateRoot` và mọi giao diện đánh dấu kiểm toán, xóa mềm; thuộc tính `TaiKhoan` tự khai báo không có setter public (REF).
- **KTB-AT-41** Lời gọi setter thuộc tính có `DeclaringType` `IdentityUser<>` chỉ từ `TaiKhoan` hoặc kiểu thuộc `BaseAuth.Modules.DinhDanh.Infrastructure` (ARCH lời gọi).
- **KTB-AT-42** Kiểu trong `Foundation.Infrastructure`, `.Application`, `.Api` không phụ thuộc `Entity<>`, `AggregateRoot<>` (ARCH).
- **KTB-AT-43** Lớp hằng route ẩn danh và lớp hằng tên cookie tương tác trong `BaseAuth.Bff` có tập giá trị bằng nguyên văn hai lớp hằng của DinhDanh; project test tham chiếu cả hai assembly (REF).
- **KTB-AT-44** Thư mục/namespace `Endpoints` chỉ có trong `DinhDanh.Infrastructure`, `ThongBao.Infrastructure`; tập kiểu kế thừa `Hub`/`Hub<>` = đúng {`ThongBaoHub`}; kiểu trong `*.Infrastructure.Endpoints` không phụ thuộc kiểu kế thừa `DbContext`, không phụ thuộc `*.Contracts` module khác (thư mục + REF + ARCH).
- **KTB-AT-45** Cấu trúc thư mục Foundation (KTB-CAU-01 quy tắc đóng 1, KTB-CAU-03, DT-NET-03 (b)): (1) `src/backend/Foundation/` chỉ có đúng 5 thư mục `BaseAuth.Foundation.{Domain,Contracts,Application,Infrastructure,Api}`, không tệp; (2) với mỗi project, thư mục con trực tiếp (bỏ `bin`, `obj`) ⊆ danh sách cho phép của đúng tầng đó, `Contracts` không có thư mục con; (3) không thư mục cấp hai; (4) namespace mọi kiểu = tên project hoặc tên project + một đoạn thuộc danh sách đó; (5) không project nguồn nào (Foundation, module, host) có thư mục `Common`, `Helpers`, `Services`, `Utils`, `Adapters`. Thông báo lỗi nêu project, thư mục và chỉ dẫn "sửa KTB-CAU-03 và DT-NET-03 bằng PR tài liệu trước" (git ls-files + REF).

*KC:* mỗi luật là một test riêng, tên theo DT-NET-07 (ví dụ lớp `ThamChieuProjectTests`, phương thức `Domain_KhiThamChieuProjectKhac_ThatBai`), thông báo lỗi nêu mã luật, kiểu/project vi phạm và phụ thuộc gây lỗi.

**KTB-TEST-03 — Phân loại test** (project: phạm vi; công cụ):
- Unit — `BaseAuth.Modules.<M>.UnitTests`, `BaseAuth.Foundation.<Tang>.UnitTests`: Domain, validator, handler phụ thuộc thuần (không DB); xUnit v3, NSubstitute, Shouldly, Bogus.
- Kiến trúc — `BaseAuth.ArchitectureTests`: mục 14, `dat-ten.md` mục 15, test từ điển; xUnit v3, ArchUnitNET, Roslyn.
- Integration — `BaseAuth.Api.IntegrationTests`: toàn host Api qua HTTP (`WebApplicationFactory`), PostgreSQL/Valkey/SeaweedFS (kho đối tượng S3) thật bằng Testcontainers, dọn bằng Respawn, dịch vụ ngoài giả bằng WireMock.Net, snapshot Verify; xUnit v3, Testcontainers, Respawn, WireMock.Net, Verify.
- Integration BFF — `BaseAuth.Bff.IntegrationTests`: host Bff với Api giả (WireMock.Net), Valkey Testcontainers; công cụ như trên.
- Mô hình AppHost — `BaseAuth.AppHost.UnitTests`: tập tài nguyên và quan hệ tham chiếu (KTB-BFF-02), không khởi động container; xUnit v3, `Aspire.Hosting.Testing`.

Integration test mỗi module đặt trong `BaseAuth.Api.IntegrationTests`, không tạo project `IntegrationTests` riêng cho module. *KC:* duyệt `.slnx`: mọi project test khớp một mẫu tên ở trên.

**KTB-TEST-04 — DB trong test.** PostgreSQL thật (Testcontainers, cùng phiên bản chính với production); cấm InMemory và SQLite của EF Core (KTB-PT-02). *KC:* KTB-AT-25.

## 15. Thêm module nghiệp vụ cho dự án

Áp dụng cho dự án từ template (`<TenDuAn>`). Bước sau chỉ bắt đầu khi bước trước đạt.
1. **Đăng ký thuật ngữ:** thêm module vào `## Module của dự án` và khái niệm, động từ vào `## Thuật ngữ` của `docs/rules/tu-dien-thuat-ngu-du-an.md` (từ điển mục 6 bước 7), commit riêng đứng trước. *Đạt khi:* test từ điển xanh.
2. **Tạo 4 project** dưới `src/backend/Modules/<TenModule>/`: `<TenDuAn>.Modules.<TenModule>.{Domain,Contracts,Application,Infrastructure}`; thêm vào `<TenDuAn>.slnx`; `ProjectReference` đúng KTB-TANG-02; không thêm `Version` vào `PackageReference`. *Đạt khi:* `dotnet build` và test kiến trúc của dự án xanh.
3. **Contracts:** `<TenModule>QuyenHan` (DT-QH-02); `I<TenModule>Api` nếu module khác cần đọc (KTB-GT-04); integration event nếu có (KTB-GT-06).
4. **Domain:** aggregate root, entity, value object, Id kiểu mạnh, enum, domain event, `<KhaiNiem>Errors` ở gốc project; unit test mọi phương thức đổi trạng thái trong `<TenDuAn>.Modules.<TenModule>.UnitTests`.
5. **Application:** `I<TenModule>DbContext` (chỉ `DbSet` aggregate root); từng slice đủ KTB-SLICE-01; DTO và `<KhaiNiem>Mapper` dùng chung ở gốc; `<TenModule>Api` nếu có.
6. **Infrastructure:** `Persistence/<TenModule>DbContext.cs` (schema `<module_snake>`), `Persistence/Configurations/<KhaiNiem>Configuration.cs`; migration đầu tên `KhoiTao` (`dotnet ef migrations add KhoiTao --project <Infrastructure> --startup-project <Host Api> --output-dir Persistence/Migrations`); `<TenModule>Module`, `<TenModule>ModuleExtensions` (KTB-HOST-01); job trong `Jobs/`. *Đạt khi:* `dotnet ef migrations script` của `KhoiTao` chỉ chứa đối tượng trong schema `<module_snake>`.
7. **Đăng ký vào host:** `ProjectReference` từ `<TenDuAn>.Api` tới `.Infrastructure`; `builder.Add<TenModule>Module();` sau 8 module hệ thống và `api.Map<TenModule>Endpoints();` trong `Program.cs`; section `Modules:<TenModule>` trong `appsettings.json` nếu có `Options`.
8. **Quyền DB và triển khai:** thêm schema vào script cấp quyền runtime trong `deploy/postgres/` (KTB-DL-06, CSDL-26); thêm bundle migration của `DbContext` mới vào `release.yml` (KTB-DL-05).
9. **Seed quyền hạn và menu:** permission code đồng bộ tự động khi khởi động (PhanQuyen duyệt mọi `IModule`, đọc hằng từ kiểu lớp hằng quyền hạn — `<TenModule>Module` phải trả đúng `<TenModule>QuyenHan`); thêm menu vào seed PhanQuyen theo hướng dẫn module PhanQuyen; thêm khóa i18n `quyenHan.*` (sinh tự động) và khóa họ A1 của module.
10. **Test:** integration test trong `<TenDuAn>.Api.IntegrationTests` cho mỗi endpoint theo DoD-UC (`lo-trinh.md` mục 1.5): thành công, 401, 400 (validator), 403 (thiếu quyền), 404/409/422 theo lỗi miền, 412/428 với `PUT`/`DELETE` (API-15), lặp `Idempotency-Key` với slice thuộc API-13, phạm vi dữ liệu (nếu gắn đơn vị).
11. **Frontend:** thêm feature theo `kien-truc-frontend.md` mục 13.
12. **Kiểm chứng cuối:** CI xanh toàn bộ: build, test kiến trúc, test từ điển, unit, integration, lint frontend, e2e của module.

## 16. Phụ thuộc vào bổ sung từ điển và `dat-ten.md`

Điều kiện để viết mã giai đoạn 2–3; tài liệu này **không** tự đặt các tên đó, xử lý theo từ điển mục 6 trước khi gói việc tương ứng bắt đầu. Định dạng: dòng. Cần bổ sung (dùng ở) — đề xuất.
1. Tên bảng/cột outbox, inbox (mỗi schema), gồm cột mới KTB-OB-02 (âm tiết `Thue` chưa có; cân nhắc thêm `Lease` vào danh sách trắng "Hạ tầng/dữ liệu kỹ thuật") (KTB-OB-02..04) — "Module sở hữu" = `Foundation`, bảng `<schema>.outbox`, `<schema>.inbox`; ngoại lệ mục 7 cho cùng tên bảng ở mọi schema module.
2. Bảng `Idempotency-Key` (mỗi schema module; API-13, CSDL-20) (KTB-BB-01, KTB-HOST-02 bước 10) — `<schema>.idempotency_key`; ngoại lệ mục 7 như dòng 1.
3. Tên enum loại lỗi miền, 5 thành viên, thuộc tính của `LoiMien` (KTB-LOI-01, 03; KTB-AT-39) — enum `LoaiLoi` (`Loi` cần cụm mới ở từ điển mục 5): `KhongTimThay`, `XungDot`, `ViPhamQuyTac`, `NgoaiPhamViDuLieu`, `KhongHopLe` (`QuyTac`, `Ngoai` cần dòng mới); `LoiMien.Loai`.
4. Mẫu tên handler domain event và integration event (bảng 6.3 chỉ cho `<Slice>Handler`) (KTB-OB-05, KTB-DE-01) — `<TenEvent>Handler` trong `Features/<Slice>/`; test bảng 6.3 miễn kiểu triển khai interface handler event.
5. Mẫu `I<TenModule>Api`/`<TenModule>Api` vào bảng 6.3 (KTB-GT-04) — như KTB-GT-04.
6. Tên ba port KTB-GT-08 và abstraction outbox, phương thức đưa event vào outbox (`Gui` hiện chỉ cho thông điệp) (KTB-GT-08, KTB-OB-01) — port hậu tố `Provider`/`Service`; mở rộng `Gui` cho integration event.
7. Từ `Behavior` vào danh sách trắng (DT-TRON-06) (KTB-BB-01) — thêm vào "Hậu tố/tiền tố vai trò .NET".
8. Tên thành viên `IAggregateRoot`/`AggregateRoot` ghi nhận và lấy/xóa domain event (`Xoa` hiện là xóa mềm) (KTB-DE-02, KTB-DOM-04) — `TaoDomainEvent(...)`, `DanhSachDomainEvent`; mở rộng định nghĩa `Xoa`.
9. Regex DT-NET-01 không khớp ví dụ `BaseAuth.Modules.PhanQuyen.UnitTests` (KTB-TEST-03) — cho phép `Modules.<M>.(UnitTests)` không có tầng.
10. Thư mục trong project test (KTB-TEST-03, DT-NET-03 (c)) — cho phép `Modules/<TenModule>/` trong `*.IntegrationTests`; test Foundation theo tính năng của project được test (CH-51).
11. Khóa cấu hình cấp 1 cho Bff (OIDC client, Valkey) — DT-KHAC-06 (KTB-BFF-01) — khóa cấp 1 `Bff`.
12. Tên port kho idempotency, bốn phương thức, lớp cài đặt, endpoint filter, middleware đệm thân, cờ "đang trong idempotency", cột trạng thái bảng idempotency (KTB-IDEM-01, KTB-BB-01) — `IIdempotencyKeyStore`; `IdempotencyKeyFilter`; `IdempotencyKeyBufferingMiddleware` (cần `Buffering`) hoặc tên khác chỉ gồm token đã có.
13. Tên phương thức gắn metadata idempotency và "phản hồi chứa bí mật"; tiền tố `With` chưa có trong danh sách trắng/ngoại lệ (b) DT-TRON-03 (KTB-SLICE-05) — thêm `With` (trùng đề xuất `kien-truc-frontend.md` mục 14 dòng 3); `WithIdempotencyKey()`, `WithSecretResponse()`.
14. Đăng ký vào bảng 6.3: `AddFoundation`, `UseFoundation`, `MapApiVersionGroup` (`Version`, `Group` chưa có), `ToHttpResult` (tham số `tenEndpointLay`), `IModule`, `IAggregateRoot`, hằng `MaTacVu` trong `<Slice>Job` (KTB-HOST-01, KTB-SLICE-05, KTB-TV-01, KTB-BB-01) — thêm dòng bảng 6.3; `MapApiVersionGroup`: thêm `Version`, `Group` vào "Hậu tố/tiền tố vai trò .NET" hoặc đổi tên chỉ gồm token đã có.
15. Mẫu tên map endpoint giao thức ngoài `/api` (`MapDinhDanhOidcEndpoints`, `MapThongBaoHubEndpoints`) và thư mục `Endpoints/` trong `M.Infrastructure` (KTB-TANG-05, KTB-HOST-01) — thêm dòng "Endpoint giao thức" vào bảng 6.3.
16. Tên ba thành viên `IModule` (KTB-HOST-01) — `Ten`, `TenSchema`, `KieuQuyenHan` (`Kieu` cần cụm mới).
17. Tên cờ "xử lý hệ thống" của scope DI (KTB-GT-04) — thuộc tính bool `LaXuLyHeThong` của `IChuTheHienTai`.
18. Tên hai cookie tương tác Identity và hai cookie handler OIDC; sửa regex DT-KHAC-11 (đã chốt tập tên đóng); tên hai lớp hằng (route ẩn danh, cookie tương tác) ở DinhDanh và Bff (KTB-HOST-03, KTB-BFF-01, KTB-AT-43) — `__Host-<maduan>-identity`, `__Host-<maduan>-identity-mfa`.
19. Tên lớp và mã ba tác vụ dọn (KTB-TV-03) — `DonDepOutboxJob`, `DonDepInboxJob`, `DonDepIdempotencyKeyJob`; mã `<TenModule>.DonDepOutbox`, `<TenModule>.DonDepInbox`, `<TenModule>.DonDepIdempotencyKey`; sửa DT-KHAC-05 cho phép mã tác vụ của lớp Foundation đăng ký theo module.
20. **Đã quyết 2026-11-29 (QD-024):** KHÔNG tách role PostgreSQL theo module (một tiến trình duy nhất giữ mọi chuỗi kết nối nên lợi ích bảo mật thấp, chi phí vận hành cao: 8 pool, 8 bí mật/đơn vị triển khai). Giữ bốn role (CSDL-26); ranh giới module do tham chiếu project và test kiến trúc cưỡng chế; riêng `nhat_ky`: REVOKE + trigger (NK-14). Không còn việc từ điển.
21. Từ `Csrf` và mã `HeThong.Csrf.KhongHopLe` (API-06; KTB-BFF-01) — thêm cụm `Csrf` vào từ điển mục 5, mã qua từ điển.

## 17. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Đồng bộ `api.md` 1.1 (endpoint `static class`, `Map<Slice>Endpoint`, 412, KTB-LOI-03/04, KTB-AT-36) | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Sửa theo review đối kháng (route BFF đóng, KTB-DOM-04, KTB-IDEM-01, KTB-TV-03, KTB-TANG-05, KTB-HOST-02, outbox thuê lô, KTB-AT-38..44, mục 16 dòng 12–20) | Chờ chủ dự án duyệt |
| 1.4 | 2026-11-29 | Rút gọn: gộp bảng thành danh sách, bỏ cây thư mục và diễn giải; giữ nguyên luật, mã, ngưỡng, tiêu chí kiểm chứng | Chờ chủ dự án duyệt |
| 1.5 | 2026-12-01 | Đổi tên `BuildingBlocks` → `Foundation` (QD-034, ADR-0024; giữ mã `KTB-BB-*`); thêm KTB-CAU-03 (thư mục theo tính năng trong Foundation), KTB-AT-45; KTB-CAU-01 thêm ràng buộc `src/backend/Foundation/`; KTB-CAU-02 chỉ áp module, thêm `Utils`; `Masking` sang `Foundation.Application`; tác vụ dọn KTB-TV-01 theo thư mục tính năng | Chủ dự án (QD-034, qua agent quản lý) |
| 1.6 | 2026-12-01 | KTB-CAU-03: thêm `Foundation.Infrastructure/Export/` (CH-50), sửa điều kiện gốc (b) (port/khái niệm cắt ngang hoặc ≥ 2 thư mục), thêm quy tắc project test (CH-51) và host phẳng < 25 tệp (CH-52); mục 16 dòng 10 (QD-035) | Chủ dự án (ủy quyền agent quản lý) |
| 1.7 | 2026-12-01 | KTB-CAU-03: thêm `Foundation.Infrastructure/Encryption/`, `Authorization/`, `Foundation.Api/Authorization/`, `Logging/`; KTB-BB-01 `Foundation.Api` thêm gói `Serilog`; `ClaimNames` chuyển từ `Foundation.Api` sang `Foundation.Application/Authorization/` (`GD2-BB-05`) | Chờ agent quản lý duyệt |
| 1.8 | 2026-12-01 | KTB-CAU-03: thêm `Foundation.Domain/Security/`; KTB-BB-01 `Foundation.Domain` chứa `DuLieuCaNhanAttribute`, `QuyTacChe`, `BiMatAttribute` (chuyển từ `Foundation.Application` để entity module gắn được, CSDL-16; `GD2-BB-05`, CH-54, CH-55) | Chờ agent quản lý duyệt |
| 1.9 | 2026-12-01 | KTB-CAU-03: thêm `Foundation.Infrastructure/Caching/`, mở rộng `Foundation.Api/Logging/`; KTB-BB-01 `Foundation.Api` thêm gói `Serilog.AspNetCore`, `Serilog.Formatting.Compact`, `Serilog.Sinks.OpenTelemetry`; KTB-HOST-01 thêm `AddFoundationSerilog()` (`GD2-BB-06`) | Chờ agent quản lý duyệt |
