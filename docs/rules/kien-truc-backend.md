# Kiến trúc backend

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-KIEN-TRUC-BE |
| Phiên bản | 1.2 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Toàn bộ mã nguồn backend (`src/backend/`), cấu trúc monorepo, Dockerfile và cấu hình triển khai của base_auth và mọi dự án tạo từ template base_auth |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) (cách viết tên), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) (dùng từ nào), [`api.md`](./api.md) (hành vi HTTP: mã trạng thái, ProblemDetails, idempotency, concurrency token), [`kien-truc-frontend.md`](./kien-truc-frontend.md) (kiến trúc frontend), ADR trong [`docs/adr/`](../adr/README.md) |

## 0. Cách đọc tài liệu này

- Tài liệu gồm hai loại nội dung: **quyết định kiến trúc** (mục 1, dạng ADR rút gọn: bối cảnh, quyết định, phương án bị loại, hệ quả) và **quy tắc** có mã `KTB-<NHÓM>-<SỐ>` để reviewer trích dẫn khi từ chối một thay đổi (ví dụ: "vi phạm KTB-GT-03").
- **BẮT BUỘC**: vi phạm thì không được merge. **KHUYẾN NGHỊ**: reviewer được chấp nhận ngoại lệ khi tác giả ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách kiểm tra đạt/không đạt. Công cụ tự động dựng ở giai đoạn 2; trước khi công cụ có, reviewer kiểm tra thủ công theo đúng tiêu chí đó. Danh sách test kiến trúc tổng hợp ở mục 14.
- Phân công với `dat-ten.md`: tài liệu này quyết định **cấu trúc** (có những project, tầng, bảng, thành phần nào và đặt ở đâu); `dat-ten.md` quyết định **cách viết tên**. Mọi tên trong tài liệu này tuân theo `dat-ten.md` và từ điển. Các tên mà từ điển/`dat-ten.md` **chưa** có được liệt kê ở mục 16 ("Phụ thuộc vào bổ sung từ điển") và chỉ được dùng trong mã sau khi từ điển được cập nhật theo quy trình mục 6 của từ điển.
- Phân công với `api.md`: `api.md` quyết định **hành vi HTTP** (hình dạng lớp endpoint, mã trạng thái, ProblemDetails, phân trang, idempotency, `ETag`/`If-Match`, header); tài liệu này quyết định **thành phần nào đặt ở project/tầng nào** để thực hiện hành vi đó. Khi hai tài liệu mô tả cùng một hành vi, tài liệu này chỉ tham chiếu mã quy tắc `API-<SỐ>`.
- `<TenModule>` là một tên thuộc tập M (từ điển mục 9.1); `<module_snake>`/`<module-kebab>` là dạng snake/kebab của nó. `<TenDuAn>` như `dat-ten.md` DT-NET-10.

## 1. Quyết định kiến trúc

### ADR-BE-01 — Modular Monolith, một tiến trình API

- **Bối cảnh:** base_auth là bộ khung tái sử dụng, triển khai riêng cho từng đơn vị (single-tenant) bằng Docker trên Linux; đội phát triển của mỗi dự án nhỏ; yêu cầu an toàn cấp độ 3 đòi hỏi truy vết nhất quán và giao dịch tin cậy.
- **Quyết định:** toàn bộ 8 module hệ thống và module nghiệp vụ của dự án chạy trong **một** tiến trình host `BaseAuth.Api` (dự án mới: `<TenDuAn>.Api`), dùng **một** cơ sở dữ liệu PostgreSQL, mỗi module một schema. Ranh giới module được cưỡng chế bằng tham chiếu project (trình biên dịch) và test kiến trúc (mục 14: tham chiếu, phụ thuộc kiểu, model EF, khóa ngoại, chuỗi SQL), không bằng ranh giới mạng. Quyền DB **không** phải lớp cưỡng chế ranh giới giữa module: host Api dùng một role ứng dụng có quyền DML trên mọi schema module (KTB-DL-03, KTB-DL-06, `csdl.md` CSDL-26); quyền DB chỉ cưỡng chế "không DDL" và "nhật ký chỉ thêm". Host thứ hai `BaseAuth.Bff` chỉ làm BFF (ADR-BE-09).
- **Phương án bị loại:** (1) microservices — chi phí vận hành (nhiều DB, message broker, tracing phân tán) vượt khả năng đơn vị triển khai và không mang lại lợi ích khi mỗi dự án single-tenant; (2) monolith phân tầng không chia module — không tách được ranh giới khi dự án thêm module nghiệp vụ, không đóng gói được module hệ thống thành package.
- **Hệ quả:** giao tiếp liên module phải đi qua Contracts và integration event (mục 6) để giữ khả năng tách module ra dịch vụ riêng về sau mà không phải viết lại; mọi module chia sẻ cùng vòng đời triển khai.

### ADR-BE-02 — Bốn project cho mỗi module, endpoint nằm trong slice

- **Bối cảnh:** `dat-ten.md` DT-NET-01 giới hạn tầng trong 5 giá trị `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api` và để ADR chọn tầng nào được dùng. Bảng 6.3 của `dat-ten.md` yêu cầu `<Slice>Endpoint` nằm **cùng namespace** với `<Slice>Command`/`<Slice>Query`.
- **Quyết định:** mỗi module (hệ thống và nghiệp vụ) có **đúng 4 project**: `Domain`, `Application`, `Infrastructure`, `Contracts`. Tầng `Api` **không** dùng cho module. Endpoint HTTP (`<Slice>Endpoint`) nằm trong thư mục slice của project `Application` cùng command/query, handler, validator.
- **Lý do chọn 4 thay vì 5 (có `Api`):** vertical slice có giá trị chính là mọi thành phần của một use case nằm cạnh nhau; tách endpoint sang project `Api` làm một use case trải trên hai project và hai namespace, phá điều kiện "cùng namespace" của `dat-ten.md` bảng 6.3, đồng thời thêm 8 project chỉ chứa lớp mỏng. Rủi ro của việc `Application` thấy ASP.NET Core được khống chế bằng test kiến trúc: chỉ kiểu có hậu tố `Endpoint` và `Request` được phụ thuộc `Microsoft.AspNetCore.*` (KTB-TANG-04).
- **Lý do chọn 4 thay vì 1 project/module (chia tầng bằng thư mục):** ranh giới bằng tham chiếu project được trình biên dịch kiểm tra (Domain không thể vô tình dùng EF Core vì không có tham chiếu), còn ranh giới bằng thư mục chỉ được test phát hiện sau khi đã viết sai; `Contracts` phải là assembly riêng để module khác tham chiếu mà không thấy phần nội bộ.
- **Endpoint giao thức không nằm trong slice:** endpoint của giao thức do thư viện điều khiển (endpoint tương tác OIDC `/connect/authorize`, `/connect/logout` của DinhDanh; hub SignalR của ThongBao) bắt buộc làm việc với kiểu thư viện (`HttpContext`, `ClaimsPrincipal`, kiểu của OpenIddict, `Hub<T>`), mà DT-TRON-04, DT-TRON-07 và KTB-AT-29 cấm trong `Application`. Vì vậy chúng là adapter giao thức đặt trong thư mục `Endpoints/` của `M.Infrastructure` theo danh sách đóng ở KTB-TANG-05, và chỉ chuyển yêu cầu thành command/query của slice qua `ISender`.
- **Lý do giữ `Domain` tách khỏi `Application`:** Domain không tham chiếu gói nào ngoài `BaseAuth.BuildingBlocks.Domain` (trừ ngoại lệ Identity ở DT-TRON-04), nên quy tắc nghiệp vụ test được bằng unit test thuần, không cần mock hạ tầng.
- **Hệ quả:** 8 module × 4 = 32 project nguồn cho module hệ thống; mỗi module nghiệp vụ thêm 4 project.

### ADR-BE-03 — Mediator (martinothamar) cho command/query trong tiến trình

- **Quyết định:** dùng thư viện `Mediator` (martinothamar, MIT, sinh mã lúc biên dịch) cho command, query và pipeline behavior. Project nguồn chỉ tham chiếu `Mediator.Abstractions`; **chỉ** host `BaseAuth.Api` tham chiếu `Mediator.SourceGenerator` (bộ sinh mã quét mọi assembly được host tham chiếu).
- **Phương án bị loại:** MediatR (bản thương mại, bị cấm); Wolverine làm mediator — mạnh nhưng sinh mã lúc chạy theo quy ước tên phương thức, khó kiểm chứng tĩnh, và gộp mediator với messaging vào một thư viện duy nhất làm tăng rủi ro khi giấy phép/hướng phát triển thay đổi (bài học MediatR, AutoMapper, MassTransit).
- **Hệ quả:** handler thiếu hoặc trùng được phát hiện lúc biên dịch (chẩn đoán của bộ sinh mã nâng thành lỗi nhờ `TreatWarningsAsErrors`).

### ADR-BE-04 — Outbox/Inbox tự viết trong BuildingBlocks, bảng nằm trong schema của từng module

- **Bối cảnh:** integration event phải được ghi nguyên tử cùng thay đổi nghiệp vụ (outbox) và mỗi module nhận phải xử lý đúng một lần về mặt hiệu ứng (inbox). `dat-ten.md` DT-DB-08 yêu cầu bảng của module chỉ nằm trong schema của module đó.
- **Quyết định:** Outbox và Inbox do `BaseAuth.BuildingBlocks.Infrastructure` cài đặt. Mỗi module có bảng outbox và bảng inbox **trong schema của chính nó**, ánh xạ trong `<TenModule>DbContext`. Bộ phát (dispatcher) chạy nền trong host Api, nhận một lô bản ghi outbox bằng cơ chế thuê (lease) trong một giao dịch ngắn dùng `FOR UPDATE SKIP LOCKED` rồi commit ngay, sau đó giao event **ngoài** giao dịch đó (không giữ khóa DB trong lúc chạy handler), giao event trong tiến trình cho handler của module nhận; handler của module nhận ghi inbox và thay đổi nghiệp vụ trong **một** giao dịch của module nhận. Chi tiết ở mục 8.
- **Phương án bị loại:** (1) Wolverine outbox — bảng envelope mặc định dùng chung một schema cho cả ứng dụng, kéo theo toàn bộ mô hình handler của Wolverine (xem ADR-BE-03); (2) DotNetCore.CAP — cần một transport (RabbitMQ/Kafka/Redis) hoặc gói transport bộ nhớ của bên thứ ba cho kịch bản một tiến trình, bảng dùng chung một schema; (3) gọi trực tiếp handler của module khác trong cùng giao dịch — ghép giao dịch giữa các module, phá ranh giới.
- **Hệ quả:** base tự chịu trách nhiệm kiểm thử outbox/inbox (bắt buộc có integration test cho: ghi nguyên tử, thử lại, không giao trùng khi nhiều bản sao Api chạy song song, inbox chặn xử lý lặp). Tên bảng và cột outbox/inbox phải được bổ sung vào từ điển trước khi viết mã (mục 16).

### ADR-BE-05 — Result cho lỗi dự kiến, exception cho lỗi bất thường

- **Quyết định:** lỗi nghiệp vụ dự kiến (vi phạm quy tắc, không tìm thấy, trùng mã, xung đột trạng thái) được trả bằng `Result`/`Result<T>` mang `Error` có mã lỗi theo DT-KHAC-01 và **loại lỗi miền** (enum của Domain, không phải mã HTTP); việc chọn mã HTTP thuộc tầng HTTP (`ToHttpResult`, KTB-LOI-03), để Domain không chứa khái niệm của giao thức truyền tải. Exception chỉ dùng cho tình huống mã gọi không thể xử lý hợp lý (lỗi hạ tầng, vi phạm bất biến do lỗi lập trình, xung đột concurrency token do EF phát hiện). Chi tiết ở mục 10.
- **Phương án bị loại:** exception cho mọi lỗi nghiệp vụ — chi phí hiệu năng, luồng điều khiển ẩn, handler không cho biết qua chữ ký kiểu rằng nó có thể thất bại.

### ADR-BE-06 — Application dùng EF Core qua interface DbContext của module, không có repository chung

- **Quyết định:** mỗi module khai báo trong `Application` interface `I<TenModule>DbContext` (ví dụ `IPhanQuyenDbContext`) chỉ gồm các `DbSet<T>` của aggregate root/entity của module và `SaveChangesAsync`; `<TenModule>DbContext` trong `Infrastructure` triển khai interface đó. Handler dùng trực tiếp interface này cho cả đọc (projection `Select` sang DTO, `AsNoTracking`) và ghi (nạp aggregate, gọi phương thức miền, `SaveChangesAsync` một lần). `Application` được tham chiếu gói `Microsoft.EntityFrameworkCore` (lõi), **không** tham chiếu provider `Npgsql.*`.
- **Repository:** chỉ tạo `I<KhaiNiem>Repository` (interface trong `Application`, triển khai trong `Infrastructure/Persistence`) khi logic nạp một aggregate root (include nhiều cấp, truy vấn SQL riêng của PostgreSQL) được dùng lại ở ít nhất 2 slice. Không tạo repository chung (`IRepository<T>`).
- **Phương án bị loại:** repository cho mọi aggregate + read service cho mọi query — nhân đôi API của EF Core, mỗi query phải viết hai lớp, không thêm khả năng kiểm thử (integration test chạy trên PostgreSQL thật bằng Testcontainers); Application không biết gì về EF — buộc phải có tầng trừu tượng truy vấn tự chế.
- **Hệ quả:** truy vấn phụ thuộc EF Core được kiểm thử bằng integration test trên PostgreSQL thật, không bằng provider InMemory (cấm dùng `Microsoft.EntityFrameworkCore.InMemory` và `Sqlite` trong test, KTB-TEST-04).

### ADR-BE-07 — Đăng ký module tường minh trong host

- **Quyết định:** `Program.cs` của host gọi tường minh `Add<TenModule>Module(...)` và `Map<TenModule>Endpoints(...)` cho từng module. Không quét assembly để tự phát hiện module.
- **Lý do:** danh sách module là cấu hình an ninh (module nào lộ endpoint nào); đọc `Program.cs` phải thấy đủ. Thứ tự đăng ký xác định được.

### ADR-BE-08 — Quartz.NET cho tác vụ nền

- **Quyết định:** dùng Quartz.NET (Apache-2.0) với job store ADO.NET trên PostgreSQL ở chế độ cluster, bảng nằm trong schema `tac_vu_nen`.
- **Phương án bị loại:** Hangfire — gói lõi `Hangfire.Core` dùng giấy phép LGPL-3.0, không thuộc nhóm MIT/Apache/BSD được phép.
- **Hệ quả:** khi chạy nhiều bản sao Api, mỗi lần kích hoạt chỉ chạy trên một bản sao (cluster mode).

### ADR-BE-09 — BFF là host riêng dùng YARP

- **Quyết định:** project `BaseAuth.Bff` là host ASP.NET Core riêng, là **điểm vào duy nhất của trình duyệt**: phục vụ tệp tĩnh Angular (chèn CSP nonce vào `index.html`), thực hiện luồng OIDC authorization code + PKCE với máy chủ OpenIddict trong `BaseAuth.Api` như một confidential client, giữ token phía máy chủ, cấp cookie `__Host-<maduan>-bff` (HttpOnly, Secure, SameSite=Strict), chuyển tiếp `/api/**`, `/hubs/**` tới Api bằng YARP kèm access token, và chuyển tiếp hai endpoint tương tác của máy chủ ủy quyền `/connect/authorize`, `/connect/logout` cùng các route ẩn danh của luồng đăng nhập để trình duyệt chỉ làm việc với một origin (ADR-0006 QĐ 4). Endpoint back-channel `/connect/token`, `/connect/revoke`, `/connect/introspect` không bao giờ lộ qua origin của BFF. Chi tiết ở KTB-BFF-01.
- **Phương án bị loại:** Duende BFF (thương mại, bị cấm); SPA giữ token (vi phạm yêu cầu "token không bao giờ nằm trong trình duyệt").

### ADR-BE-10 — .NET Aspire chỉ cho môi trường dev

- **Quyết định:** `BaseAuth.AppHost` điều phối môi trường dev (PostgreSQL, Redis, MinIO, Mailpit, ClamAV, Api, Bff, dev server Angular). `BaseAuth.ServiceDefaults` chứa cấu hình dùng chung cho host (OpenTelemetry, health check, service discovery, resilience HTTP). Staging/production chạy bằng Docker Compose (`deploy/`), **không** dùng AppHost.

### ADR-BE-11 — Phân phối cho dự án sau

- **Quyết định:** `BaseAuth.BuildingBlocks.*` và 8 module hệ thống `BaseAuth.Modules.*` được đóng gói thành package NuGet nội bộ (GitHub Packages của repo); khung dự án (solution, host, AppHost, ServiceDefaults, cấu hình, `deploy/`, frontend) là template `dotnet new`. Cách phân phối cụ thể được hoàn thiện ở giai đoạn 7; kiến trúc phải giữ được cả hai cách (package hoặc mã nguồn) nhờ các quy tắc: không `InternalsVisibleTo` giữa các module, module chỉ lộ ra ngoài qua `Contracts` và lớp đăng ký `<TenModule>ModuleExtensions`.

## 2. Cấu trúc monorepo

**KTB-CAU-01 (BẮT BUỘC) — Cấu trúc thư mục gốc.** Repo **tối thiểu gồm** cây dưới đây; ngoài ra chỉ được thêm tệp/thư mục theo hai quy tắc đóng ở cuối quy tắc này. Thư mục `api/` và `client/` (scaffold mặc định) bị xóa ở giai đoạn 2 sau khi nội dung `client/` được chuyển sang `src/frontend/` và đổi tên theo `dat-ten.md` DT-NG-01. Tên tệp script trong `deploy/postgres/` và `deploy/sao-luu/` do gói `GD2-TK-01` và `GD5-SAOLUU-01` chốt; cây chỉ cố định thư mục.

```text
base_auth/
├── .github/
│   ├── workflows/
│   │   ├── ci-backend.yml
│   │   ├── ci-frontend.yml
│   │   └── release.yml
│   ├── dependabot.yml
│   └── pull_request_template.md         # mẫu báo cáo NTLV-BC-01
├── .husky/                               # hook git: pre-commit (lint-staged), commit-msg (commitlint)
├── deploy/
│   ├── compose.yaml                      # cấu hình chung: api, bff, postgres, redis, minio, clamav
│   ├── compose.staging.yaml
│   ├── compose.production.yaml
│   ├── api.dockerfile                    # build context = gốc repo
│   ├── bff.dockerfile                    # build backend Bff + build frontend, chép dist vào wwwroot
│   ├── postgres/                         # script tạo role, cấp quyền, default privileges (csdl.md CSDL-26, KTB-DL-06)
│   └── sao-luu/                          # script sao lưu và khôi phục sao lưu (csdl.md CSDL-28, GD5-SAOLUU-01)
├── docs/
│   ├── adr/                              # quyết định kiến trúc (README.md + NNNN-<mo-ta>.md)
│   ├── ke-hoach/                         # lộ trình, tiến độ
│   ├── rules/                            # tài liệu quy tắc (00-nguyen-tac-lam-viec.md, dat-ten.md, tu-dien-thuat-ngu.md, api.md, kien-truc-backend.md, kien-truc-frontend.md và các tài liệu quy tắc khác)
│   └── tuan-thu/                         # ma trận đối chiếu tuân thủ (ma-tran-cap-do-3.md)
├── src/
│   ├── backend/
│   │   ├── BaseAuth.slnx
│   │   ├── Directory.Build.props         # TreatWarningsAsErrors, EnforceCodeStyleInBuild, AnalysisLevel, Nullable, analyzer
│   │   ├── Directory.Packages.props      # Central Package Management, NuGetAudit
│   │   ├── BannedSymbols.txt             # Microsoft.CodeAnalysis.BannedApiAnalyzers (KTB-AT-30..32)
│   │   ├── .editorconfig
│   │   ├── BuildingBlocks/
│   │   │   ├── BaseAuth.BuildingBlocks.Domain/
│   │   │   ├── BaseAuth.BuildingBlocks.Contracts/
│   │   │   ├── BaseAuth.BuildingBlocks.Application/
│   │   │   ├── BaseAuth.BuildingBlocks.Infrastructure/
│   │   │   └── BaseAuth.BuildingBlocks.Api/
│   │   ├── Modules/
│   │   │   ├── DinhDanh/
│   │   │   │   ├── BaseAuth.Modules.DinhDanh.Domain/
│   │   │   │   ├── BaseAuth.Modules.DinhDanh.Contracts/
│   │   │   │   ├── BaseAuth.Modules.DinhDanh.Application/
│   │   │   │   └── BaseAuth.Modules.DinhDanh.Infrastructure/
│   │   │   ├── PhanQuyen/
│   │   │   │   ├── BaseAuth.Modules.PhanQuyen.Domain/
│   │   │   │   ├── BaseAuth.Modules.PhanQuyen.Contracts/
│   │   │   │   ├── BaseAuth.Modules.PhanQuyen.Application/
│   │   │   │   └── BaseAuth.Modules.PhanQuyen.Infrastructure/
│   │   │   ├── ToChuc/
│   │   │   │   ├── BaseAuth.Modules.ToChuc.Domain/
│   │   │   │   ├── BaseAuth.Modules.ToChuc.Contracts/
│   │   │   │   ├── BaseAuth.Modules.ToChuc.Application/
│   │   │   │   └── BaseAuth.Modules.ToChuc.Infrastructure/
│   │   │   ├── NhatKy/
│   │   │   │   ├── BaseAuth.Modules.NhatKy.Domain/
│   │   │   │   ├── BaseAuth.Modules.NhatKy.Contracts/
│   │   │   │   ├── BaseAuth.Modules.NhatKy.Application/
│   │   │   │   └── BaseAuth.Modules.NhatKy.Infrastructure/
│   │   │   ├── CauHinh/
│   │   │   │   ├── BaseAuth.Modules.CauHinh.Domain/
│   │   │   │   ├── BaseAuth.Modules.CauHinh.Contracts/
│   │   │   │   ├── BaseAuth.Modules.CauHinh.Application/
│   │   │   │   └── BaseAuth.Modules.CauHinh.Infrastructure/
│   │   │   ├── ThongBao/
│   │   │   │   ├── BaseAuth.Modules.ThongBao.Domain/
│   │   │   │   ├── BaseAuth.Modules.ThongBao.Contracts/
│   │   │   │   ├── BaseAuth.Modules.ThongBao.Application/
│   │   │   │   └── BaseAuth.Modules.ThongBao.Infrastructure/
│   │   │   ├── TepTin/
│   │   │   │   ├── BaseAuth.Modules.TepTin.Domain/
│   │   │   │   ├── BaseAuth.Modules.TepTin.Contracts/
│   │   │   │   ├── BaseAuth.Modules.TepTin.Application/
│   │   │   │   └── BaseAuth.Modules.TepTin.Infrastructure/
│   │   │   └── TacVuNen/
│   │   │       ├── BaseAuth.Modules.TacVuNen.Domain/
│   │   │       ├── BaseAuth.Modules.TacVuNen.Contracts/
│   │   │       ├── BaseAuth.Modules.TacVuNen.Application/
│   │   │       └── BaseAuth.Modules.TacVuNen.Infrastructure/
│   │   ├── Hosts/
│   │   │   ├── BaseAuth.Api/
│   │   │   ├── BaseAuth.Bff/
│   │   │   ├── BaseAuth.AppHost/
│   │   │   └── BaseAuth.ServiceDefaults/
│   │   └── tests/
│   │       ├── .editorconfig             # DT-NET-07
│   │       ├── BaseAuth.ArchitectureTests/
│   │       ├── BaseAuth.BuildingBlocks.Domain.UnitTests/
│   │       ├── BaseAuth.BuildingBlocks.Application.UnitTests/
│   │       ├── BaseAuth.BuildingBlocks.Infrastructure.UnitTests/
│   │       ├── BaseAuth.Modules.DinhDanh.UnitTests/
│   │       ├── BaseAuth.Modules.PhanQuyen.UnitTests/
│   │       ├── BaseAuth.Modules.ToChuc.UnitTests/
│   │       ├── BaseAuth.Modules.NhatKy.UnitTests/
│   │       ├── BaseAuth.Modules.CauHinh.UnitTests/
│   │       ├── BaseAuth.Modules.ThongBao.UnitTests/
│   │       ├── BaseAuth.Modules.TepTin.UnitTests/
│   │       ├── BaseAuth.Modules.TacVuNen.UnitTests/
│   │       ├── BaseAuth.AppHost.UnitTests/           # DistributedApplicationTestingBuilder (KTB-BFF-02)
│   │       ├── BaseAuth.Api.IntegrationTests/
│   │       └── BaseAuth.Bff.IntegrationTests/
│   └── frontend/                         # cấu trúc chi tiết (gồm e2e/ Playwright): kien-truc-frontend.md mục 2
├── .editorconfig
├── .gitattributes
├── .gitignore
├── commitlint.config.mjs                 # Conventional Commits
├── global.json                           # ghim SDK 10.0.401, rollForward latestPatch
├── nuget.config                          # nguồn nuget.org + GitHub Packages nội bộ, packageSourceMapping
├── package.json                          # chỉ công cụ git hook ở gốc repo: husky, lint-staged, commitlint (không chứa phụ thuộc ứng dụng)
├── package-lock.json
└── README.md
```

Hai quy tắc đóng cho phần không vẽ trong cây:
1. **Thư mục cấp 1 của repo** thuộc đúng tập {`.github`, `.husky`, `deploy`, `docs`, `src`}; **thư mục cấp 1 của `src/`** thuộc đúng tập {`backend`, `frontend`}; **thư mục cấp 1 của `src/backend/`** thuộc đúng tập {`BuildingBlocks`, `Modules`, `Hosts`, `tests`}; **thư mục cấp 1 của `docs/`** thuộc đúng tập {`adr`, `ke-hoach`, `rules`, `tuan-thu`}; **thư mục cấp 1 của `deploy/`** thuộc đúng tập {`postgres`, `sao-luu`}. Thêm thư mục cấp 1 mới phải sửa quy tắc này bằng PR sửa tài liệu trước.
2. Module nghiệp vụ của dự án thêm thư mục `src/backend/Modules/<TenModule>/` với đúng 4 project (mục 15) và project `<TenDuAn>.Modules.<TenModule>.UnitTests` trong `tests/`.

*Kiểm chứng:* test `BaseAuth.ArchitectureTests` duyệt đường dẫn được git theo dõi (`git ls-files`) và khẳng định: (1) tồn tại từng đường dẫn sau: `.github/workflows/ci-backend.yml`, `.github/workflows/ci-frontend.yml`, `.github/workflows/release.yml`, `.github/dependabot.yml`, `.github/pull_request_template.md`, `deploy/compose.yaml`, `deploy/compose.staging.yaml`, `deploy/compose.production.yaml`, `deploy/api.dockerfile`, `deploy/bff.dockerfile`, ít nhất một tệp dưới `deploy/postgres/` và dưới `deploy/sao-luu/` (từ khi gói tạo ra chúng xong), `docs/adr/README.md`, `docs/tuan-thu/ma-tran-cap-do-3.md`, `src/backend/BaseAuth.slnx`, `src/backend/Directory.Build.props`, `src/backend/Directory.Packages.props`, `src/backend/BannedSymbols.txt`, `src/backend/.editorconfig`, `src/backend/tests/.editorconfig`, `.editorconfig`, `.gitattributes`, `.gitignore`, `commitlint.config.mjs`, `global.json`, `nuget.config`, `package.json`, `package-lock.json`, `README.md`, và thư mục của mọi project vẽ trong cây; (2) tập thư mục cấp 1 ở từng vị trí của quy tắc đóng 1 bằng đúng tập đã liệt kê; (3) không tồn tại `api/`, `client/` sau giai đoạn 2; (4) mọi project nguồn nằm dưới `BuildingBlocks/`, `Modules/<TenModule>/` hoặc `Hosts/`; mọi project test nằm dưới `tests/` (DT-TK-05).

**KTB-CAU-02 (BẮT BUỘC) — Cấu trúc bên trong một module.** Ví dụ module PhanQuyen; mọi module theo đúng mẫu này. Thư mục chỉ được là thư mục kỹ thuật trong danh sách trắng (DT-NET-03) hoặc thư mục slice ngay dưới `Features/`. Vị trí từng loại thành phần (đóng):

| Project | Thư mục | Chứa |
|---|---|---|
| `M.Domain`, `M.Contracts` | gốc project | mọi kiểu (không có thư mục con) |
| `M.Application` | gốc project | `I<TenModule>DbContext`, `<TenModule>Api`, DTO/mapper dùng chung, interface repository, port do `M.Infrastructure` cài đặt |
| `M.Application` | `Features/<Slice>/` | thành phần của slice (KTB-SLICE-01), handler domain event và integration event (KTB-OB-05) |
| `M.Infrastructure` | gốc project | `<TenModule>Module`, `<TenModule>ModuleExtensions`, cài đặt `<TenModule>Seeder` (`csdl.md` CSDL-25), **adapter thư viện** (lớp bọc Identity, OpenIddict, kho đối tượng S3, ClamAV, SMTP, SMS — đặt tên theo DT-TRON-06), cài đặt port của `M.Application` và của Building Blocks (KTB-GT-08) |
| `M.Infrastructure` | `Persistence/` | `<TenModule>DbContext`, cài đặt repository |
| `M.Infrastructure` | `Persistence/Configurations/` | `<KhaiNiem>Configuration` |
| `M.Infrastructure` | `Persistence/Migrations/` | migration EF Core |
| `M.Infrastructure` | `Jobs/` | `<Slice>Job` (KTB-TV-01) |
| `M.Infrastructure` | `Endpoints/` | **chỉ** endpoint giao thức thuộc danh sách đóng của KTB-TANG-05 |

Không có thư mục `Adapters`, `Services`, `Common`, `Helpers` hay thư mục mang tên khái niệm.

```text
Modules/PhanQuyen/
├── BaseAuth.Modules.PhanQuyen.Domain/
│   ├── VaiTro.cs                         # aggregate root
│   ├── VaiTroId.cs                       # Id kiểu mạnh
│   ├── MaVaiTro.cs                       # value object
│   ├── PhanCongVaiTro.cs
│   ├── PhamViDuLieu.cs                   # enum
│   ├── VaiTroDaTaoDomainEvent.cs
│   └── VaiTroErrors.cs
├── BaseAuth.Modules.PhanQuyen.Contracts/
│   ├── PhanQuyenQuyenHan.cs              # hằng permission code (DT-QH-02)
│   ├── IPhanQuyenApi.cs                  # API đọc trong tiến trình cho module khác (mục 6.2)
│   ├── VaiTroTomTatDto.cs                # DTO lộ cho module khác (chỉ khi IPhanQuyenApi trả về)
│   └── VaiTroDaXoaIntegrationEvent.cs
├── BaseAuth.Modules.PhanQuyen.Application/
│   ├── IPhanQuyenDbContext.cs
│   ├── PhanQuyenApi.cs                   # triển khai IPhanQuyenApi
│   ├── VaiTroDto.cs                      # DTO dùng chung cho nhiều slice của module
│   ├── VaiTroTomTatDto.cs                # (nếu không lộ qua Contracts)
│   ├── VaiTroMapper.cs                   # Mapperly
│   └── Features/
│       ├── TaoVaiTro/
│       │   ├── TaoVaiTroCommand.cs
│       │   ├── TaoVaiTroHandler.cs
│       │   ├── TaoVaiTroValidator.cs
│       │   ├── TaoVaiTroResponse.cs
│       │   └── TaoVaiTroEndpoint.cs
│       ├── CapNhatVaiTro/
│       │   ├── CapNhatVaiTroCommand.cs
│       │   ├── CapNhatVaiTroRequest.cs   # chỉ khi thân HTTP khác command (id trên route)
│       │   ├── CapNhatVaiTroHandler.cs
│       │   ├── CapNhatVaiTroValidator.cs
│       │   └── CapNhatVaiTroEndpoint.cs
│       └── LayDanhSachVaiTro/
│           ├── LayDanhSachVaiTroQuery.cs
│           ├── LayDanhSachVaiTroHandler.cs
│           ├── LayDanhSachVaiTroValidator.cs
│           └── LayDanhSachVaiTroEndpoint.cs
└── BaseAuth.Modules.PhanQuyen.Infrastructure/
    ├── PhanQuyenModule.cs                # IModule: tên, schema, kiểu lớp hằng quyền hạn (KTB-HOST-01)
    ├── PhanQuyenModuleExtensions.cs      # AddPhanQuyenModule, MapPhanQuyenEndpoints
    ├── PhanQuyenSeeder.cs                # csdl.md CSDL-25
    ├── Persistence/
    │   ├── PhanQuyenDbContext.cs
    │   ├── Configurations/
    │   │   ├── VaiTroConfiguration.cs
    │   │   └── PhanCongVaiTroConfiguration.cs
    │   └── Migrations/
    │       └── <timestamp>_KhoiTao.cs
    └── Jobs/
        └── DongBoQuyenHanJob.cs
```

*Kiểm chứng:* test reflection DT-NET-03 (đoạn namespace hợp lệ); test KTB-AT-01..04 (tham chiếu); test duyệt cây thư mục của mọi `Modules/<TenModule>/`: có đúng 4 thư mục project `<goc>.Modules.<TenModule>.{Domain,Contracts,Application,Infrastructure}`, không có thư mục khác; trong mỗi project, mọi thư mục con thuộc cột "Thư mục" của bảng trên cho đúng project đó (`M.Domain`, `M.Contracts` không có thư mục con; `M.Application` chỉ có `Features/<Slice>/`; `M.Infrastructure` chỉ có `Persistence/`, `Persistence/Configurations/`, `Persistence/Migrations/`, `Jobs/`, `Endpoints/`); thư mục `Endpoints/` chỉ được phép ở project có trong danh sách KTB-TANG-05 (KTB-AT-44).

## 3. Building Blocks

**KTB-BB-01 (BẮT BUỘC) — Danh sách và trách nhiệm.** Building Blocks gồm đúng 5 project, đặt tên theo DT-NET-01 (tầng ∈ 5 giá trị). Không tạo project building block nào khác; trách nhiệm mới phải thuộc một trong 5 project theo cột "Tiêu chí nhận" dưới đây.

| Project | Tiêu chí nhận | Thành phần chính (tên kiểu khi đã có trong từ điển/`dat-ten.md`) | Gói được tham chiếu |
|---|---|---|---|
| `BaseAuth.BuildingBlocks.Domain` | Khái niệm DDD thuần, không I/O, không thư viện | Giao diện `IAggregateRoot` (danh sách domain event: đọc, ghi nhận, xóa — tên thành viên chờ mục 16 dòng 8); lớp nền `Entity<TId>`, `AggregateRoot<TId>` (kế thừa `Entity<TId>`, triển khai `IAggregateRoot`), `ValueObject`, `DomainEvent`; `Result`, `Result<T>`, `Error`, enum loại lỗi miền (KTB-LOI-01, tên chờ mục 16 dòng 3); giao diện đánh dấu cột kiểm toán chuẩn và xóa mềm (thuộc tính `ThoiDiemTao`, `TaoBoiId`, `ThoiDiemCapNhat`, `CapNhatBoiId`, `DaXoa`, `ThoiDiemXoa`, `XoaBoiId`, `ConcurrencyToken`). Mọi thành phần hạ tầng nhận diện aggregate root, cột kiểm toán, xóa mềm **qua giao diện**, không qua lớp nền (để `TaiKhoan` không kế thừa được lớp nền vẫn được xử lý, KTB-DOM-04) | Không gói nào |
| `BaseAuth.BuildingBlocks.Contracts` | Kiểu được dùng trong `Contracts` của module (vì `Contracts` chỉ được tham chiếu project này) và integration event dùng chung mọi module | Lớp nền `IntegrationEvent` (Id, `ThoiDiemTao`, `CorrelationId`); `PagedResult<T>`; enum dùng chung xuyên module `LoaiChuThe`; **đúng hai** integration event dùng chung mà mọi module phát và chỉ NhatKy nhận: event bản ghi kiểm toán và event sự kiện an ninh qua outbox (`nhat-ky.md` NK-06 mục 1, NK-10; tên chờ `nhat-ky.md` mục 13 dòng 5, ngoại lệ có tên ở KTB-GT-06, KTB-OB-05) | Không gói nào |
| `BaseAuth.BuildingBlocks.Application` | Trừu tượng (port) và hành vi dùng chung của tầng Application, không phụ thuộc HTTP, EF Core hay provider DB | `IChuTheHienTai`; interface handler integration event (mục 8); abstraction đưa integration event vào outbox (KTB-OB-01); pipeline behavior kiểm tra hợp lệ (FluentValidation) và ghi log; port tra quyền hạn và phạm vi dữ liệu của chủ thể (triển khai bởi PhanQuyen, mục 6.4); port ghi nhật ký an ninh (triển khai bởi NhatKy, mục 6.4); port kho idempotency (KTB-IDEM-01, tên chờ mục 16 dòng 12); `CacheKey.Tao` (DT-KHAC-08); `IModule` (KTB-HOST-01); kiểu tham số phân trang/sắp xếp/lọc (`api.md` API-09, API-10) | `Mediator.Abstractions`, `FluentValidation`, `Microsoft.Extensions.Caching.Hybrid`. **Không** có `Microsoft.EntityFrameworkCore`: không thành phần nào ở cột bên trái cần EF Core; `M.Application` tự tham chiếu EF Core lõi (ADR-BE-06). Lý do bắt buộc: `BaseAuth.Bff` tham chiếu `BuildingBlocks.Api` → `BuildingBlocks.Application`, gói của project này đi bắc cầu vào image `bff` (KTB-BFF-01, KTB-AT-27) |
| `BaseAuth.BuildingBlocks.Infrastructure` | Cài đặt hạ tầng dùng chung | Lớp nền DbContext của module và phương thức mở rộng dùng chung (schema mặc định, `UseSnakeCaseNamingConvention`, ánh xạ `xmin` → `ConcurrencyToken`, bộ lọc xóa mềm toàn cục, converter enum → `text`, mở giao dịch muộn cho idempotency — KTB-IDEM-01); interceptor `SaveChanges` với đúng các trách nhiệm theo thứ tự: (1) cột kiểm toán chuẩn, (2) chuyển xóa mềm, (3) phát domain event tới khi hết (KTB-DE-02), (4) tạo bản ghi kiểm toán theo `nhat-ky.md` NK-07, NK-08 và đưa **một** event bản ghi kiểm toán dùng chung vào outbox (`nhat-ky.md` NK-10 mục 1), (5) ghi outbox mọi integration event đang chờ; Outbox/Inbox và dịch vụ nền phát outbox (mục 8); cài đặt port kho idempotency theo `DbContext` của từng module (KTB-IDEM-01); ba tác vụ dọn bảng kỹ thuật (KTB-TV-03); cài đặt `IChuTheHienTai` từ claim; `FieldEncryption`, `Masking`; cấu hình HybridCache + Redis; tích hợp Quartz.NET dùng chung; đăng ký health check PostgreSQL và Redis của host Api (KTB-BFF-03) | `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions`, `Microsoft.Extensions.Caching.StackExchangeRedis`, `Quartz.Extensions.Hosting`, gói health check PostgreSQL/Redis chọn ở `GD2-BB-03` theo ADR-0007, `Microsoft.AspNetCore.App` (framework reference, cho `IHttpContextAccessor`) |
| `BaseAuth.BuildingBlocks.Api` | Thành phần HTTP dùng chung cho endpoint của module và cho host | Phương thức mở rộng `ToHttpResult` chuyển `Result` → `TypedResults`/ProblemDetails (nơi **duy nhất** ánh xạ loại lỗi miền → mã HTTP, `api.md` API-06, KTB-LOI-03); `IExceptionHandler` toàn cục; `CorrelationIdMiddleware`, `SecurityHeadersMiddleware`; middleware đệm thân request và endpoint filter `Idempotency-Key` (KTB-IDEM-01, `api.md` API-13); kiểm tra `If-Match` (`api.md` API-15); `QuyenHanRequirement`, `QuyenHanPolicyProvider`; chính sách rate limiting (KTB-HOST-02); cấu hình Asp.Versioning, OpenAPI, System.Text.Json dùng chung (`api.md` API-11, API-19); lớp hằng `HttpHeaderNames`, `ClaimNames` | `Microsoft.AspNetCore.App` (framework reference), `Asp.Versioning.Http`, `Microsoft.AspNetCore.OpenApi` |

*Kiểm chứng:* test duyệt `.slnx`: project có tên bắt đầu `BaseAuth.BuildingBlocks.` thuộc đúng tập 5 tên trên (cộng project test); test KTB-AT-07, KTB-AT-08 kiểm tra cột "Gói được tham chiếu" (đọc `PackageReference`/`FrameworkReference` trong `.csproj`, so với danh sách cho phép của từng project); KTB-AT-42 (thành phần hạ tầng không phụ thuộc lớp nền `Entity<>`/`AggregateRoot<>`); KTB-AT-27 (không có EF Core, Npgsql trong đồ thị gói đã giải của `BaseAuth.Bff`).

**KTB-BB-02 (BẮT BUỘC) — Phụ thuộc giữa các building block.**

| Từ \ Được tham chiếu | Domain | Contracts | Application | Infrastructure | Api |
|---|---|---|---|---|---|
| `BuildingBlocks.Domain` | — | ✗ | ✗ | ✗ | ✗ |
| `BuildingBlocks.Contracts` | ✗ | — | ✗ | ✗ | ✗ |
| `BuildingBlocks.Application` | ✓ | ✓ | — | ✗ | ✗ |
| `BuildingBlocks.Infrastructure` | ✓ | ✓ | ✓ | — | ✗ |
| `BuildingBlocks.Api` | ✓ | ✓ | ✓ | ✗ | — |

Không building block nào tham chiếu project `BaseAuth.Modules.*` hay host.
*Kiểm chứng:* KTB-AT-07.

**KTB-BB-03 (BẮT BUỘC) — Tiêu chí đưa mã vào Building Blocks.** Một thành phần chỉ được đưa vào Building Blocks khi đồng thời: (1) không chứa khái niệm nghiệp vụ thuộc riêng một module (khái niệm có cột "Module sở hữu" ≠ `BuildingBlocks` trong từ điển); (2) được dùng bởi ít nhất 2 module **hoặc** là hạ tầng bắt buộc cho mọi module (DbContext nền, outbox, pipeline). Port do Building Blocks định nghĩa nhưng một module cài đặt (ví dụ tra quyền hạn) được phép mang khái niệm của module đó trong **tên** port, vì đây là hợp đồng hạ tầng mọi module cần.
*Kiểm chứng:* thủ công — reviewer kiểm tra mỗi kiểu mới trong `BaseAuth.BuildingBlocks.*`: đạt khi tên kiểu không chứa định danh của dòng từ điển có "Module sở hữu" là một module cụ thể, trừ port được liệt kê ở mục 6.4.

## 4. Cấu trúc module và vertical slice

### 4.1. Trách nhiệm của từng tầng

**KTB-TANG-01 (BẮT BUỘC) — Nội dung được phép của từng tầng.**

| Tầng | Chứa | Không được chứa |
|---|---|---|
| `Domain` | Aggregate root, entity, value object, Id kiểu mạnh, enum nghiệp vụ, domain event, lớp `<KhaiNiem>Errors`, domain service `<KhaiNiem>Service` thuần (không I/O) | I/O, EF Core, HTTP (kể cả mã trạng thái HTTP), DTO, logging, `System.TimeProvider` (thời điểm được truyền vào làm tham số, KTB-DOM-03) |
| `Contracts` | Hằng permission code `<TenModule>QuyenHan`, hằng mã tham số `<TenModule>ThamSoHeThong`, hằng mã mẫu `<TenModule>MauThongBao`, hằng feature flag `<TenModule>FeatureFlag`, integration event, interface `I<TenModule>Api` và DTO mà interface đó trả về | Kiểu của Domain, kiểu thư viện (DT-TRON-04), logic, phụ thuộc DI |
| `Application` | `I<TenModule>DbContext`, slice (`Features/<Slice>/`), DTO và Mapper dùng chung giữa các slice của module, cài đặt `<TenModule>Api`, handler domain event và integration event (mục 8, 9), interface repository (ADR-BE-06) | Cài đặt EF (`DbContext`, configuration, migration), truy cập `HttpContext`/`ClaimsPrincipal` (DT-TRON-07), gọi HTTP ra ngoài, SQL thô |
| `Infrastructure` | `<TenModule>DbContext`, `Configurations/`, `Migrations/`, cài đặt repository, adapter thư viện (Identity, OpenIddict, kho đối tượng S3, ClamAV, SMTP) ở gốc project, `Jobs/`, `<TenModule>Module`, `<TenModule>ModuleExtensions`, endpoint giao thức trong `Endpoints/` **chỉ** theo danh sách đóng KTB-TANG-05 | Endpoint nghiệp vụ dưới `/api/` (nằm trong slice của `Application`), quy tắc nghiệp vụ (phải nằm trong Domain hoặc handler) |

*Kiểm chứng:* test kiến trúc KTB-AT-01..06, KTB-AT-08 (Domain không phụ thuộc `System.TimeProvider`, `System.Net.HttpStatusCode`, `Microsoft.AspNetCore.*`), KTB-AT-11..14, KTB-AT-44; thủ công cho cột "Không được chứa" phần quy tắc nghiệp vụ: đạt khi lớp trong `Infrastructure` không có nhánh `if` dựa trên trạng thái nghiệp vụ của entity ngoài việc ánh xạ dữ liệu.

**KTB-TANG-02 (BẮT BUỘC) — Ma trận tham chiếu project trong một module và tới building block.** ✓ = được phép, ✗ = cấm.

| Từ \ Tới | M.Domain | M.Contracts | M.Application | M.Infrastructure | BB.Domain | BB.Contracts | BB.Application | BB.Infrastructure | BB.Api | N.Contracts (module khác) |
|---|---|---|---|---|---|---|---|---|---|---|
| `M.Domain` | — | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |
| `M.Contracts` | ✗ | — | ✗ | ✗ | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ |
| `M.Application` | ✓ | ✓ | — | ✗ | ✓ | ✓ | ✓ | ✗ | ✓ | ✓ |
| `M.Infrastructure` | ✓ | ✓ | ✓ | — | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

Host `Api` tham chiếu `Infrastructure` của mọi module (và qua đó các tầng còn lại). Không project nào ngoài host `Api` và project test tham chiếu `M.Infrastructure`. Không project nguồn nào tham chiếu `M.Domain`, `M.Application`, `M.Infrastructure` của module N ≠ M.
*Kiểm chứng:* KTB-AT-01..05 (đọc `ProjectReference` trong mọi `.csproj`).

**KTB-TANG-03 (BẮT BUỘC) — Domain không phụ thuộc thư viện.** `M.Domain` chỉ tham chiếu `BaseAuth.BuildingBlocks.Domain` và BCL. Ngoại lệ duy nhất: `BaseAuth.Modules.DinhDanh.Domain` tham chiếu `Microsoft.Extensions.Identity.Stores` để `TaiKhoan` kế thừa `IdentityUser<Guid>` (DT-TRON-04, DT-TRON-05); hệ quả của ngoại lệ này được xử lý đích danh ở KTB-DOM-04.
*Kiểm chứng:* KTB-AT-08.

**KTB-TANG-04 (BẮT BUỘC) — Chỉ endpoint và request được thấy HTTP trong Application.** Trong `M.Application`, chỉ kiểu có hậu tố `Endpoint` hoặc `Request` (và kiểu do trình biên dịch sinh lồng trong chúng, ví dụ closure của lambda) được phụ thuộc kiểu thuộc namespace `Microsoft.AspNetCore.*` hoặc `Asp.Versioning.*`. Handler, command, query, validator, response, DTO, mapper, `<TenModule>Api`, port không phụ thuộc các namespace đó. `M.Application` không chứa hub SignalR hay endpoint giao thức (KTB-TANG-05).
*Kiểm chứng:* KTB-AT-09.

**KTB-TANG-05 (BẮT BUỘC) — Endpoint giao thức: danh sách đóng trong `M.Infrastructure/Endpoints/`.** Endpoint ngoài nhóm `/api/v{n}` chỉ gồm đúng các mục dưới đây; thêm mục phải sửa bảng này bằng PR sửa tài liệu trước (và cập nhật bảng route của BFF ở KTB-BFF-01 nếu trình duyệt cần tới).

| Module | Endpoint | Thành phần trong `Endpoints/` | Phương thức map (gọi tường minh trong `Program.cs`) |
|---|---|---|---|
| DinhDanh | `GET /connect/authorize`, `GET /connect/logout` ở chế độ passthrough của OpenIddict (OpenIddict tự xử lý `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo`, `/.well-known/*`, không có mã của ta) | Lớp `static` có phương thức map, tên lớp và tên slice chốt theo quy tắc xác thực và CH-09 | `MapDinhDanhOidcEndpoints` (mục 16 dòng 15) |
| ThongBao | Hub SignalR `/hubs/thong-bao` | `ThongBaoHub : Hub<IThongBaoClient>`, interface client `IThongBaoClient` (DT-TRON-03 g) | `MapThongBaoHubEndpoints` (mục 16 dòng 15) |

Ràng buộc cho mọi thành phần trong `Endpoints/`:
1. Là adapter mỏng: đọc yêu cầu giao thức (`HttpContext`, `ClaimsPrincipal`, kiểu OpenIddict), gửi command/query của **chính module** qua `ISender`, rồi chuyển kết quả thành hành động giao thức (`SignIn`/`SignOut`/`Challenge` của OpenIddict, chuyển hướng). Không truy cập `DbContext`, không chứa quy tắc nghiệp vụ, không gọi `I<TenModuleKhac>Api`.
2. Hub không khai báo phương thức nhận lời gọi từ client (luồng chỉ máy chủ → trình duyệt); thông điệp được đẩy bằng cài đặt (trong `M.Infrastructure`, gốc project) của một port khai báo ở `ThongBao.Application`, dùng `IHubContext<ThongBaoHub, IThongBaoClient>`; handler chỉ thấy port (KTB-TANG-04). Hub yêu cầu chủ thể `LoaiChuThe.NguoiDung` (tài khoản dịch vụ không dùng hub, `bao-mat.md` BM-XT-16).
3. Endpoint `/connect/*` có `AllowAnonymous` (người dùng chưa có token), được rate limiting theo IP (KTB-HOST-02), và không nằm trong `EndpointDataSource` dưới `/api/`.

*Kiểm chứng:* KTB-AT-44 (thư mục `Endpoints/` chỉ ở `BaseAuth.Modules.DinhDanh.Infrastructure`, `BaseAuth.Modules.ThongBao.Infrastructure`; kiểu kế thừa `Microsoft.AspNetCore.SignalR.Hub` chỉ có `ThongBaoHub`; kiểu trong namespace `*.Infrastructure.Endpoints` không phụ thuộc kiểu kế thừa `DbContext` và không phụ thuộc `*.Contracts` của module khác); integration test duyệt `EndpointDataSource`: tập route template không bắt đầu bằng `/api/` bằng đúng tập {`/connect/authorize`, `/connect/logout`, `/hubs/thong-bao`, `/hubs/thong-bao/negotiate`, `/health/live`, `/health/ready`} cộng `/openapi/v1.json`, `/scalar` chỉ ở `Development` (endpoint back-channel của OpenIddict do middleware của thư viện xử lý, không nằm trong `EndpointDataSource`).

### 4.2. Vertical slice

**KTB-SLICE-01 (BẮT BUỘC) — Thành phần một slice.** Mỗi use case là một thư mục `Features/<Slice>/` trong `M.Application`, chứa đủ các thành phần sau (tên theo `dat-ten.md` bảng 6.3):

| Thành phần | Bắt buộc khi | Ghi chú |
|---|---|---|
| `<Slice>Command` **hoặc** `<Slice>Query` | luôn luôn | `sealed record`; command triển khai `ICommand<Result>` hoặc `ICommand<Result<T>>`, query triển khai `IQuery<Result<T>>` (Mediator) |
| `<Slice>Handler` | luôn luôn | `sealed class`, triển khai `ICommandHandler<,>`/`IQueryHandler<,>` |
| `<Slice>Validator` | command/query có ít nhất một thuộc tính đầu vào | FluentValidation; chạy trong pipeline behavior trước handler |
| `<Slice>Endpoint` | slice có giao diện HTTP | `static class` có đúng một phương thức mở rộng `Map<Slice>Endpoint(this IEndpointRouteBuilder app)` (`api.md` API-01); slice nội bộ (chỉ được job hoặc handler event kích hoạt, ví dụ `DongBoQuyenHan`) không có endpoint |
| `<Slice>Request` | thân HTTP khác command | Ví dụ id nằm trên route |
| `<Slice>Response` | command trả dữ liệu | Query trả DTO |

*Kiểm chứng:* test reflection — mỗi kiểu `<S>Command`/`<S>Query` có đúng một `<S>Handler` cùng namespace; mỗi command/query có thuộc tính public có đúng một `<S>Validator` cùng namespace; `TResponse` của command/query là `Result` hoặc `Result<T>` (KTB-AT-16).

**KTB-SLICE-02 (BẮT BUỘC) — Slice không phụ thuộc slice khác.** Kiểu trong namespace `…Application.Features.<S1>` không được phụ thuộc kiểu trong namespace `…Application.Features.<S2>` (S1 ≠ S2). Mã dùng chung giữa các slice của một module đặt ở thư mục gốc `M.Application` (DTO, mapper, `I<TenModule>DbContext`) hoặc trong `M.Domain` (quy tắc nghiệp vụ).
*Kiểm chứng:* KTB-AT-15.

**KTB-SLICE-03 (BẮT BUỘC) — Handler không gọi mediator.** Handler (command, query, domain event, integration event) không được phụ thuộc `IMediator`, `ISender`, `IPublisher`. Một use case cần kết quả của use case khác thì dùng chung quy tắc trong Domain hoặc service ở gốc `M.Application`; muốn kích hoạt hành động ở module khác thì phát integration event.
*Kiểm chứng:* KTB-AT-17.

**KTB-SLICE-04 (BẮT BUỘC) — Command ghi đúng một lần.** Handler command gọi `SaveChangesAsync` của `I<TenModule>DbContext` **tối đa một lần** và ở cuối luồng thành công; domain event, cột kiểm toán và outbox được xử lý trong lần lưu đó (mục 8, 9). Handler query không gọi `SaveChangesAsync` và dùng `AsNoTracking()` hoặc projection `Select`. Ngoại lệ có kiểm soát duy nhất, nằm **ngoài** handler: với endpoint thuộc tập `api.md` API-13, giao dịch do cơ chế idempotency mở bao lần lưu của handler và lần ghi bản ghi idempotency hoàn tất (KTB-IDEM-01); handler không biết và không thay đổi gì vì cơ chế đó.
*Kiểm chứng:* thủ công — đạt khi trong mỗi handler command có tối đa một lời gọi `SaveChangesAsync` không nằm trong vòng lặp, và mọi handler query không có lời gọi đó; integration test của slice kiểm tra trạng thái DB và outbox sau một request.

**KTB-SLICE-05 (BẮT BUỘC) — Endpoint mỏng.** `<Slice>Endpoint` là `static class` có đúng một phương thức `Map<Slice>Endpoint` (`api.md` API-01), chỉ: khai báo route tương đối trong nhóm route của module (theo DT-API-01, DT-API-02), gắn `.RequireAuthorization(<hằng permission code>)` (hoặc chỉ yêu cầu xác thực với slice `CuaToi`, DT-QH-04), `.WithName("<Slice>")`, metadata OpenAPI, metadata idempotency/`If-Match`/giới hạn kích thước khi `api.md` yêu cầu, chuyển `Request` → `Command` khi cần, gửi qua `ISender`, chuyển `Result` sang `TypedResults` bằng `ToHttpResult` của `BaseAuth.BuildingBlocks.Api`. Không có logic nghiệp vụ, không truy cập DB, không tự chọn mã lỗi HTTP.

```csharp
namespace BaseAuth.Modules.PhanQuyen.Application.Features.TaoVaiTro;

public static class TaoVaiTroEndpoint
{
    public static IEndpointRouteBuilder MapTaoVaiTroEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("vai-tro", async Task<Results<Created<TaoVaiTroResponse>, ProblemHttpResult>> (
                TaoVaiTroCommand command,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var ketQua = await sender.Send(command, cancellationToken);
                return ketQua.ToHttpResult(tenEndpointLay: "LayVaiTro", response => new { id = response.Id });
            })
            .WithName("TaoVaiTro")
            .WithIdempotencyKey()                                   // api.md API-13: Tao thuộc tập bắt buộc
            .RequireAuthorization(PhanQuyenQuyenHan.VaiTro.Tao);
        return app;
    }
}
```

- Đường dẫn trong endpoint là phần sau `/api/v{version}/<module-kebab>/`; nhóm route `/api/v{version:apiVersion}` do host tạo một lần, nhóm con `<module-kebab>` và tag OpenAPI `<TenModule>` do `Map<TenModule>Endpoints` tạo (KTB-HOST-01).
- Endpoint không viết đường dẫn tuyệt đối hay số phiên bản: `Location` của `201` do `ToHttpResult` dựng bằng `LinkGenerator` từ **tên endpoint** của slice `Lay<KhaiNiem>` (chuỗi literal, không tham chiếu kiểu của slice khác — KTB-SLICE-02) và giá trị route, cộng giá trị `version` của request hiện tại; vì vậy request `v2` nhận `Location` `v2`.
- Phương thức gắn metadata idempotency (`WithIdempotencyKey`, tên chờ mục 16 dòng 13) là bắt buộc trên mọi endpoint thuộc tập `api.md` API-13 và bị cấm trên endpoint khác; phương thức đánh dấu "phản hồi chứa bí mật" (`api.md` API-13 mục 6) đi cùng khi áp dụng.

*Kiểm chứng:* integration test duyệt `EndpointDataSource` (DT-API-01..10, DT-QH-04); test kiến trúc của `api.md` API-01 (hình dạng `static class`, đúng một phương thức `Map<Slice>Endpoint`, không phụ thuộc kiểu kế thừa `DbContext`); thủ công — đạt khi thân lambda của endpoint chỉ gồm tạo command/query, `sender.Send`, `ToHttpResult`; test tìm kiếm chuỗi — không literal `"/api/v` trong assembly `*.Application`; integration test duyệt `EndpointDataSource`: endpoint có metadata idempotency ⇔ phương thức `POST` và động từ đầu tên slice thuộc tập `api.md` API-13; integration test `TaoVaiTro` qua `/api/v1/...` nhận `Location` bắt đầu bằng `/api/v1/phan-quyen/vai-tro/`.

### 4.3. Domain

**KTB-DOM-01 (BẮT BUỘC) — Đóng gói trạng thái.** Thuộc tính của entity/aggregate root có setter `private`, `protected` hoặc `init`; mọi thay đổi trạng thái đi qua phương thức có tên là động từ chuẩn (`Tao`, `CapNhat`, `Xoa`, `Khoa`, `MoKhoa`…) trả `Result` khi có thể vi phạm quy tắc. Collection được lộ ra dạng `IReadOnlyCollection<T>`. Ngoại lệ có tên duy nhất: thuộc tính **kế thừa** từ `IdentityUser<Guid>` trên `TaiKhoan` (KTB-DOM-04); thuộc tính do `TaiKhoan` tự khai báo vẫn tuân quy tắc này.
*Kiểm chứng:* KTB-AT-12, KTB-AT-40.

**KTB-DOM-02 (BẮT BUỘC) — Aggregate root là đơn vị nhất quán.** Aggregate root là kiểu triển khai `IAggregateRoot` (thường qua lớp nền `AggregateRoot<TId>`). Chỉ aggregate root có `DbSet<T>` trong `I<TenModule>DbContext`; entity con chỉ được thay đổi qua phương thức của root. Aggregate tham chiếu aggregate khác (kể cả cùng module) bằng Id kiểu mạnh, không bằng navigation property. `TaiKhoan` đạt quy tắc này mà không cần ngoại lệ vì triển khai `IAggregateRoot` (KTB-DOM-04); ngoại lệ duy nhất là kiểu khóa của nó (`Guid`, do thư viện quy định).
*Kiểm chứng:* KTB-AT-34 (mọi `DbSet<T>` của `I<TenModule>DbContext` có `T` triển khai `IAggregateRoot`); test model EF — navigation chỉ tồn tại từ root tới entity con thuộc cùng aggregate (entity con không triển khai `IAggregateRoot`), trừ navigation do thư viện Identity/OpenIddict tự cấu hình giữa bảng thư viện (từ điển mục 7).

**KTB-DOM-03 (BẮT BUỘC) — Thời gian và chủ thể được truyền vào.** Phương thức Domain cần thời điểm hiện tại hoặc chủ thể thực hiện nhận chúng qua tham số (`DateTimeOffset thoiDiem`, `Guid chuTheId`); handler lấy từ `TimeProvider` và `IChuTheHienTai`. Id mới sinh trong Domain bằng `Guid.CreateVersion7(thoiDiem)` với `thoiDiem` được truyền vào (`csdl.md` CSDL-04).
*Kiểm chứng:* KTB-AT-30 (BannedApiAnalyzers cấm `DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow`, `Guid.NewGuid()`, `Guid.CreateVersion7()` không tham số trong mọi project nguồn); KTB-AT-08 (kiểu trong assembly `*.Domain` không phụ thuộc `System.TimeProvider` — `TimeProvider` thuộc BCL từ .NET 8 nên luật "không phụ thuộc `Microsoft.*`" không bắt được, phải có luật riêng cho kiểu này).

**KTB-DOM-04 (BẮT BUỘC) — Ngoại lệ có tên: `TaiKhoan : IdentityUser<Guid>`.** C# chỉ cho đơn kế thừa, nên `TaiKhoan` (DT-TRON-05) không kế thừa được `Entity<TId>`/`AggregateRoot<TId>`, và `IdentityUser<Guid>` có setter public cho mọi thuộc tính. Cách xử lý bắt buộc:
1. `TaiKhoan` kế thừa `IdentityUser<Guid>` và **triển khai trực tiếp** `IAggregateRoot` (tự giữ danh sách domain event riêng tư) cùng các giao diện đánh dấu cột kiểm toán chuẩn và xóa mềm của `BaseAuth.BuildingBlocks.Domain`. Vì interceptor, bộ lọc xóa mềm, ánh xạ `ConcurrencyToken` → `xmin` và dịch vụ phát domain event nhận diện theo giao diện (KTB-BB-01), `TaiKhoan` được ghi cột kiểm toán, xóa mềm, phát domain event (KTB-DE-01, KTB-DE-02) và có `ETag` như mọi aggregate root. `ConcurrencyStamp` của Identity giữ nguyên vai trò của thư viện (cột bỏ qua của nhật ký kiểm toán, `nhat-ky.md` NK-07).
2. Khóa là `Id` kiểu `Guid` kế thừa từ thư viện (không bọc được Id kiểu mạnh); giá trị được gán trong phương thức tạo của `TaiKhoan` bằng `Guid.CreateVersion7(thoiDiem)` (`csdl.md` CSDL-04), không để thư viện hay DB sinh. Module khác tham chiếu tài khoản bằng cột `nguoi_dung_id` (từ điển mục 3.2).
3. Thuộc tính kế thừa từ `IdentityUser<Guid>` (setter public do thư viện) **chỉ được gán** bởi: phương thức của chính `TaiKhoan`, và adapter Identity trong `BaseAuth.Modules.DinhDanh.Infrastructure` (`UserManager<TaiKhoan>`, store, validator). Handler, endpoint, kiểu khác không gán trực tiếp.
4. Store của Identity được cấu hình `AutoSaveChanges = false`: thao tác qua `UserManager` không tự lưu; handler gọi `SaveChangesAsync` đúng một lần (KTB-SLICE-04) để thay đổi tài khoản, domain event, bản ghi kiểm toán và outbox nằm trong một giao dịch.
5. `TaiKhoan` có `DbSet<TaiKhoan>` trong `IDinhDanhDbContext` (KTB-DOM-02 đạt nhờ `IAggregateRoot`); các bảng con của Identity (`identity_user_*`) là bảng thư viện (từ điển mục 7), không có `DbSet` trong `IDinhDanhDbContext`.

Không kiểu nào khác được áp dụng ngoại lệ này; thêm kiểu kế thừa lớp thư viện phải sửa quy tắc này bằng PR sửa tài liệu trước.
*Kiểm chứng:* KTB-AT-40 (trong mọi assembly `BaseAuth.*`/`<TenDuAn>.*` không phải test, tập kiểu kế thừa `Microsoft.AspNetCore.Identity.IdentityUser<>` bằng đúng {`BaseAuth.Modules.DinhDanh.Domain.TaiKhoan`}; `TaiKhoan` triển khai `IAggregateRoot` và đủ giao diện đánh dấu; thuộc tính do `TaiKhoan` tự khai báo không có setter public); KTB-AT-41 (lời gọi setter của thuộc tính khai báo bởi `IdentityUser<>` chỉ xuất phát từ `TaiKhoan` và từ kiểu thuộc `BaseAuth.Modules.DinhDanh.Infrastructure`); integration test: khóa một tài khoản → bản ghi kiểm toán, domain event và integration event `TaiKhoanDaKhoaIntegrationEvent` cùng commit trong một lần lưu; `cap_nhat_boi_id`, `thoi_diem_cap_nhat` của dòng `dinh_danh.tai_khoan` được điền; `Xoa` một tài khoản để lại dòng có `da_xoa = true`; Id tài khoản mới có nibble phiên bản `7`.

## 5. Luật phụ thuộc tổng hợp

**KTB-PT-01 (BẮT BUỘC) — Hướng phụ thuộc.** Phụ thuộc chỉ đi theo chiều: Host → `M.Infrastructure` → `M.Application` → `M.Domain` → `BuildingBlocks.Domain`; `M.Application`/`M.Infrastructure` → `N.Contracts` → `BuildingBlocks.Contracts`. Không có chu trình tham chiếu project (kể cả gián tiếp qua `Contracts`): `M.Contracts` không tham chiếu `N.Contracts`.

```text
                 ┌──────────────────────── Hosts/BaseAuth.Api ────────────────────────┐
                 │                                                                     │
        M.Infrastructure ─────────────► BB.Infrastructure                    N.Infrastructure
          │        │                         │                                       │
          │        ▼                         ▼                                       ▼
          │   M.Application ──► BB.Application, BB.Api            (đối xứng với module M)
          │     │      │   └──────────────► N.Contracts ──► BB.Contracts
          │     ▼      ▼
          │  M.Domain  M.Contracts ──► BB.Contracts
          │     │
          ▼     ▼
        BB.Domain
```

*Kiểm chứng:* KTB-AT-01..07; build thất bại nếu có chu trình (MSBuild báo lỗi).

**KTB-PT-02 (BẮT BUỘC) — Giấy phép và gói bị cấm theo ADR-0007.** ADR-0007 là nguồn **duy nhất** của tập giấy phép, ngoại lệ và danh sách cấm; quy tắc này chỉ áp dụng nó cho backend:
1. **Phụ thuộc trực tiếp** (mọi `PackageReference`/`GlobalPackageReference`, `dotnet tool`): giấy phép SPDX thuộc tập D = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`} của ADR-0007 QĐ 1, **hoặc** là ngoại lệ có tên của ADR-0007 QĐ 3: `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` (giấy phép `PostgreSQL`).
2. **Phụ thuộc gián tiếp** nằm trong image `api`/`bff`: giấy phép thuộc tập G của ADR-0007 QĐ 2.
3. **Cấm** ở mọi project (danh sách có tên của ADR-0007 QĐ 6, phần .NET): `MediatR`, `AutoMapper`, `MassTransit` (phiên bản ≥ 9), `FluentAssertions` (phiên bản ≥ 8), mọi gói `Duende.*`, mọi gói `Hangfire*`, `QuestPDF` (chỉ dùng được khi có ADR riêng được duyệt), `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`. Khi ADR-0007 thêm/bớt tên, danh sách này và hằng của KTB-AT-25 được sửa trong cùng PR.
4. Gói `SonarAnalyzer.CSharp` chưa được thêm cho tới khi CH-01 có kết luận (ADR-0007 QĐ 8).

*Kiểm chứng:* KTB-AT-25 (đọc `Directory.Packages.props` và mọi `.csproj`: không gói thuộc mục 3); job kiểm giấy phép của `GD2-CI-01` (mục 1, 2 — tự động theo metadata gói, gói `Npgsql*` được chấp nhận nhờ ngoại lệ có tên); thủ công — reviewer đối chiếu dòng giấy phép trong mô tả PR thêm gói.

## 6. Giao tiếp giữa module

### 6.1. Nguyên tắc

**KTB-GT-01 (BẮT BUỘC) — Ba kênh duy nhất.** Module M chỉ được tương tác với module N qua:
1. **Đọc đồng bộ** qua interface `I<TenModuleN>Api` khai báo trong `N.Contracts` (mục 6.2);
2. **Thông báo sự việc bất đồng bộ** qua integration event khai báo trong `N.Contracts`, phát qua outbox của N, nhận qua inbox của M (mục 8);
3. **Port của Building Blocks** do N cài đặt (mục 6.4).

Không có kênh nào khác: không gọi HTTP nội bộ giữa module, không dùng chung bảng, không dùng chung `DbContext`, không đọc cache key của module khác.
*Kiểm chứng:* KTB-AT-03..06 (tham chiếu), KTB-AT-11 (DbContext), KTB-AT-13 (DB); thủ công — đạt khi PR không có `HttpClient` gọi tới chính host Api và không có lời gọi `CacheKey.Tao` với đoạn module khác module chứa lời gọi.

**KTB-GT-02 (BẮT BUỘC) — Không truy cập dữ liệu của module khác.** `<TenModule>DbContext` chỉ ánh xạ bảng trong schema của module đó; không entity nào của module M có kiểu CLR thuộc assembly của module N; không truy vấn SQL thô nào nhắc tới schema của module khác; không có khóa ngoại xuyên schema. Tham chiếu sang module khác lưu bằng cột Id không có ràng buộc FK (DT-DB-04 dòng "Tham chiếu sang module khác").
Ranh giới này **không** được PostgreSQL cưỡng chế khi chạy: role ứng dụng duy nhất có quyền DML trên mọi schema module (KTB-DL-03, KTB-DL-06, `csdl.md` CSDL-26). Lớp bảo vệ là các luật tự động dưới đây và review SQL; không reviewer nào được coi quyền DB là lớp chặn truy cập xuyên module.
*Kiểm chứng:* KTB-AT-11 (model EF), KTB-AT-13 (khóa ngoại xuyên schema); KTB-AT-37 (Roslyn: chuỗi SQL trong assembly của module M — đối số của `FromSql`, `SqlQuery`, `ExecuteSql`, `ExecuteSqlAsync`, `migrationBuilder.Sql` — không chứa tên schema của module khác dạng `<schema>.` hoặc `"<schema>".`); thủ công — reviewer đọc mọi chuỗi SQL mới trong PR.

**KTB-GT-03 (BẮT BUỘC) — Không sao chép nguồn sự thật.** Module không lưu bản sao dữ liệu mà từ điển ghi nguồn sự thật ở module khác (ví dụ email, số điện thoại chỉ ở `dinh_danh.tai_khoan`). Khi cần hiển thị, đọc qua `I<TenModule>Api` tại thời điểm cần. Ngoại lệ: dữ liệu mang tính lịch sử (ví dụ `thong_diep.dia_chi_nhan` là địa chỉ đã gửi tới tại thời điểm gửi) được từ điển định nghĩa rõ là bản ghi lịch sử.
*Kiểm chứng:* test model EF của DT-TRON-05 (không cột `email`, `so_dien_thoai` ngoài `dinh_danh.tai_khoan`); thủ công — reviewer đối chiếu cột mới với định nghĩa từ điển.

### 6.2. Đọc đồng bộ qua `I<TenModule>Api`

**KTB-GT-04 (BẮT BUỘC) — Hình dạng của `I<TenModule>Api`.**
- Mỗi module có tối đa một interface `I<TenModule>Api` trong `<goc>.Modules.<TenModule>.Contracts`, cài đặt bởi lớp `<TenModule>Api` trong `<goc>.Modules.<TenModule>.Application` (DT-TRON-06), đăng ký DI scoped.
- Chỉ chứa phương thức **đọc**: tên bắt đầu bằng `Lay`, `LayDanhSach`, hoặc tiền tố câu hỏi `Co`, `La`, `Da` (DT-TRON-03 f); trả `Task<T>`/`ValueTask<T>` với `T` là kiểu thuộc `Contracts` của module đó, `BuildingBlocks.Contracts` hoặc BCL; tham số cuối là `CancellationToken cancellationToken`.
- Không trả entity, không trả `IQueryable`, không nhận biểu thức lambda.
- Cài đặt đọc qua `I<TenModule>DbContext` với `AsNoTracking`, không đi qua mediator, không kiểm tra permission code (quyền đã được kiểm ở endpoint của module gọi), nhưng **phải** áp phạm vi dữ liệu khi phương thức trả dữ liệu gắn đơn vị hoặc dữ liệu cá nhân, và trả dữ liệu cá nhân ở dạng đã che trừ phương thức có tên kết thúc bằng `DayDu`.
- **Phạm vi dữ liệu theo ngữ cảnh thực thi.** Phạm vi luôn lấy qua port phạm vi dữ liệu (KTB-GT-08) cho chủ thể của scope DI hiện tại, với ba ngữ cảnh đóng:

  | Ngữ cảnh (scope DI do ai tạo) | Chủ thể ghi nhận (`IChuTheHienTai`, cột kiểm toán, nhật ký) | Phạm vi dữ liệu áp dụng | Phương thức `…DayDu` |
  |---|---|---|---|
  | Request HTTP (pipeline của host Api) | Chủ thể đã xác thực của request | Phạm vi của chủ thể đó cho permission code của endpoint đang chạy | Chỉ được gọi khi endpoint đang chạy có permission code `…XemDayDu` của khái niệm tương ứng; mỗi lần dùng ghi `LoaiSuKien.XemDayDuDuLieuCaNhan` |
  | Tác vụ nền (KTB-TV-02) | `LoaiChuThe.HeThong`, hoặc chủ thể đã gọi `ChayNgay` | Toàn hệ thống: tác vụ xử lý dữ liệu của hệ thống, không phải dữ liệu chủ thể được xem; chủ thể gọi `ChayNgay` đã được kiểm quyền ở endpoint `ChayNgay` | Được gọi; kết quả không được trả qua HTTP |
  | Handler integration event, dịch vụ phát outbox, seeder | `LoaiChuThe.HeThong` | Toàn hệ thống | Được gọi (ví dụ ThongBao đọc địa chỉ email để gửi thư); kết quả không được trả qua HTTP |

  Scope của tác vụ nền, dịch vụ phát outbox và seeder do Building Blocks tạo và đánh dấu là "xử lý hệ thống" (tên cờ chờ mục 16 dòng 17); cài đặt port phạm vi dữ liệu trả "toàn hệ thống" cho scope có cờ này bất kể chủ thể ghi nhận, và trả phạm vi thật của chủ thể cho scope request. Mã nghiệp vụ không tự đặt cờ.

```csharp
namespace BaseAuth.Modules.ToChuc.Contracts;

public interface IToChucApi
{
    Task<IReadOnlyCollection<Guid>> LayDanhSachDonViCapDuoiAsync(Guid donViId, CancellationToken cancellationToken);
    Task<bool> CoDonViAsync(Guid donViId, CancellationToken cancellationToken);
}
```

*Kiểm chứng:* KTB-AT-18 (reflection trên mọi interface `I*Api` trong `*.Contracts`: tiền tố tên phương thức, kiểu trả về, tham số cuối); KTB-AT-19 (cài đặt nằm trong `Application` của cùng module); integration test ba ngữ cảnh trên `IToChucApi.LayDanhSachDonViCapDuoiAsync` và một phương thức trả dữ liệu cá nhân của ToChuc: (a) request của chủ thể phạm vi `DonVi` → chỉ đơn vị trong phạm vi, dữ liệu cá nhân đã che; (b) `ChayNgay` một tác vụ mẫu bởi chính chủ thể đó → tác vụ xử lý cả đơn vị ngoài phạm vi, `tac_vu_nen.lan_chay` ghi chủ thể đó; (c) handler integration event mẫu → nhận toàn bộ đơn vị; test reflection — scope do mã của module (không phải Building Blocks) tạo không đặt cờ "xử lý hệ thống" (tìm kiếm chuỗi: tên cờ chỉ xuất hiện trong `BaseAuth.BuildingBlocks.*`); thủ công — mọi lời gọi phương thức `…DayDu` trong handler có endpoint nằm trong slice có permission code `…XemDayDu`.

**KTB-GT-05 (BẮT BUỘC) — Ghi xuyên module chỉ qua integration event.** Một use case của M cần thay đổi dữ liệu thuộc N thì M phát integration event; N quyết định có thay đổi hay không trong handler của nó. Không có phương thức ghi trong `I<TenModule>Api` (đã cưỡng chế ở KTB-GT-04).
*Kiểm chứng:* KTB-AT-18.

### 6.3. Integration event

**KTB-GT-06 (BẮT BUỘC) — Hình dạng integration event.** `sealed record` trong `M.Contracts`, kế thừa `IntegrationEvent` của `BaseAuth.BuildingBlocks.Contracts`, tên `<KhaiNiem><DongTuQuaKhu>IntegrationEvent` (DT-ANH-01, bảng 6.3). Thuộc tính chỉ là kiểu BCL nguyên thủy (`Guid`, `string`, số, `bool`, `DateTimeOffset`, `DateOnly`), enum thuộc `Contracts`, hoặc collection/record của các kiểu đó; tất cả `init`. Event mô tả **sự việc đã xảy ra**, chứa đủ dữ liệu để module nhận không phải gọi ngược lại module phát trong trường hợp thông thường, và **không** chứa dữ liệu cá nhân nhạy cảm (`DuLieuCaNhanNhayCam`) hay bí mật (mật khẩu, token, API key).
**Ngoại lệ có tên:** đúng hai event dùng chung khai báo trong `BaseAuth.BuildingBlocks.Contracts` (KTB-BB-01): event bản ghi kiểm toán và event sự kiện an ninh qua outbox (`nhat-ky.md` NK-06 mục 1, NK-10; tên chờ `nhat-ky.md` mục 13 dòng 5). Chúng không nằm trong `M.Contracts`, không theo mẫu tên `<KhaiNiem><DongTuQuaKhu>IntegrationEvent` của một module, được **mọi** module phát (interceptor của Building Blocks đưa vào outbox của module đang lưu) và chỉ NhatKy nhận. Mọi quy tắc khác của KTB-GT-06 vẫn áp dụng; giá trị cũ/mới mang dạng chuỗi JSON đã che và đã loại bí mật (`nhat-ky.md` NK-08).
*Kiểm chứng:* KTB-AT-14 (reflection trên mọi kiểu kế thừa `IntegrationEvent`: `sealed`, nằm trong assembly `*.Contracts` của một module hoặc là một trong đúng hai kiểu được miễn trong `BaseAuth.BuildingBlocks.Contracts` — tập kiểu kế thừa `IntegrationEvent` trong assembly này có đúng 2 phần tử; thuộc tính `init`-only và thuộc tập kiểu cho phép); thủ công — reviewer kiểm tra không có trường nhạy cảm.

**KTB-GT-07 (BẮT BUỘC) — Tiến hóa event.** Integration event đã phát hành chỉ được **thêm** thuộc tính có giá trị mặc định; đổi tên, xóa, đổi kiểu thuộc tính là thay đổi phá vỡ, phải tạo event mới và giữ event cũ tới khi không còn bản ghi outbox/inbox nào mang event cũ.
*Kiểm chứng:* test snapshot (Verify) trên lược đồ JSON của mọi integration event: thay đổi snapshot phải được reviewer duyệt; đạt khi diff chỉ thêm thuộc tính.

### 6.4. Port của Building Blocks do module cài đặt

**KTB-GT-08 (BẮT BUỘC) — Danh sách port.** Building Blocks cần thông tin của một số module để thực hiện chức năng xuyên suốt; khi đó `BaseAuth.BuildingBlocks.Application` khai báo interface (port) và đúng một module cài đặt. Danh sách đóng:

| Port (trách nhiệm) | Khai báo tại | Module cài đặt | Dùng bởi |
|---|---|---|---|
| Tra danh sách mã quyền hạn hiệu lực của một chủ thể | `BaseAuth.BuildingBlocks.Application` | PhanQuyen (`Infrastructure`) | `QuyenHanPolicyProvider`/handler của `QuyenHanRequirement` (`BuildingBlocks.Api`), `IChuTheHienTai.CoQuyenHan` |
| Tra tập Id đơn vị chủ thể được thao tác cho một permission code (phạm vi dữ liệu) | `BaseAuth.BuildingBlocks.Application` | PhanQuyen (`Infrastructure`, dùng `IToChucApi` để mở rộng cây đơn vị) | Handler query/command của mọi module có dữ liệu gắn đơn vị |
| Ghi một sự kiện an ninh (`LoaiSuKien`) không gắn với giao dịch nghiệp vụ (ví dụ `TuChoiTruyCap`) | `BaseAuth.BuildingBlocks.Application` | NhatKy (`Infrastructure`) | Handler của `QuyenHanRequirement`, middleware/handler xác thực |

Kết quả tra quyền hạn và phạm vi dữ liệu được cache bằng HybridCache với khóa từ `CacheKey.Tao` của module PhanQuyen; PhanQuyen xóa tag cache tương ứng khi phân công vai trò, vai trò hoặc quyền hạn của vai trò thay đổi. Tên interface của từng port phải có trong từ điển trước khi viết mã (mục 16).
*Kiểm chứng:* test DI trong `BaseAuth.Api.IntegrationTests`: mỗi port có đúng một đăng ký và kiểu cài đặt thuộc assembly của module ghi ở cột "Module cài đặt"; thủ công — port mới phải được thêm vào bảng này bằng PR sửa tài liệu trước.

## 7. Dữ liệu và PostgreSQL

### 7.1. Schema và DbContext

**KTB-DL-01 (BẮT BUỘC) — Một schema, một DbContext cho mỗi module.** Mỗi module có đúng một lớp `<TenModule>DbContext` kế thừa lớp nền của `BaseAuth.BuildingBlocks.Infrastructure`, đặt `HasDefaultSchema("<module_snake>")` và `MigrationsHistoryTable("__ef_migrations_history", "<module_snake>")` (DT-DB-02). Ngoại lệ về lớp cha: `DinhDanhDbContext` kế thừa `IdentityUserContext<TaiKhoan, Guid, …>` (DT-DB-07) và tự áp dụng cùng các quy ước của lớp nền qua phương thức mở rộng dùng chung của Building Blocks.
*Kiểm chứng:* KTB-AT-10 (mỗi assembly `*.Modules.<M>.Infrastructure` có đúng một kiểu kế thừa `DbContext`, tên `<M>DbContext`); test model EF DT-DB-02, DT-DB-08.

**KTB-DL-02 (BẮT BUỘC) — Quy ước áp dụng tự động cho mọi DbContext.** Lớp nền/phương thức mở rộng của Building Blocks áp dụng: `UseSnakeCaseNamingConvention()`; ánh xạ `ConcurrencyToken` → `xmin` (`IsRowVersion`); bộ lọc truy vấn toàn cục `DaXoa == false` cho entity có xóa mềm; converter enum → `text` kèm check constraint `ck_<bang>_<cot>_hop_le` (DT-DB-09); mọi `DateTimeOffset` lưu `timestamptz` ở UTC; interceptor điền cột kiểm toán chuẩn từ `TimeProvider` và `IChuTheHienTai`, chuyển `Remove` của entity xóa mềm thành cập nhật `da_xoa = true`.
*Kiểm chứng:* test model EF trong `BaseAuth.ArchitectureTests` (DT-DB-01..09); integration test: tạo rồi xóa một entity xóa mềm, kiểm tra bản ghi còn trong DB với `da_xoa = true`, `thoi_diem_xoa`, `xoa_boi_id` đúng; hai lần `PUT` cùng `If-Match`, lần sau nhận HTTP 412 với mã `HeThong.ConcurrencyToken.XungDot` (`api.md` API-15).

**KTB-DL-03 (BẮT BUỘC) — Một cơ sở dữ liệu, một chuỗi kết nối.** Mọi `DbContext` dùng chung chuỗi kết nối `ConnectionStrings:<maduan>-db` (DT-KHAC-06). Không giao dịch nào trải trên hai `DbContext`; không dùng `TransactionScope` hay chia sẻ `DbConnection` giữa các `DbContext`. Giao dịch tường minh chỉ được mở bởi Building Blocks ở ba chỗ, mỗi chỗ trên đúng một `<M>DbContext`: idempotency (KTB-IDEM-01), lớp bọc inbox (KTB-OB-04), thuê/cập nhật lô outbox (KTB-OB-03); cộng port ghi sự kiện an ninh trên `NhatKyDbContext` (`nhat-ky.md` NK-06 mục 2) và seeder (`csdl.md` CSDL-25). Hệ quả của việc dùng một chuỗi kết nối với một role: PostgreSQL không phân biệt module nào đang truy cập (xem KTB-GT-02).
*Kiểm chứng:* BannedApiAnalyzers cấm `System.Transactions.TransactionScope` (KTB-AT-31); thủ công — đạt khi không có lời gọi `Database.UseTransaction`/`SetDbConnection` trong mã nguồn.

### 7.2. Migration

**KTB-DL-04 (BẮT BUỘC) — Migration theo module.** Migration của module nằm trong `M.Infrastructure/Persistence/Migrations/`, chỉ tạo/thay đổi đối tượng trong schema của module đó. Bảng/hàm/trigger cần SQL thủ công (ví dụ trigger chống sửa đổi của NhatKy, bảng Quartz của TacVuNen) được tạo bằng `migrationBuilder.Sql(...)` trong migration của module sở hữu.
*Kiểm chứng:* integration test sau khi chạy toàn bộ migration trên Testcontainers: mọi bảng/hàm/trigger trong schema `x` thuộc module `x` (DT-DB-08); test đọc mã nguồn migration: chuỗi SQL trong `migrationBuilder.Sql` không chứa tên schema của module khác.

**KTB-DL-05 (BẮT BUỘC) — Cách áp dụng migration.** Môi trường dev (Aspire) và test (Testcontainers): host Api áp dụng migration lúc khởi động. Staging/production: host Api **không** tự áp dụng migration; migration chạy bằng EF migration bundle (một bundle cho mỗi `DbContext`, sinh trong job `release.yml`) với tài khoản DB có quyền DDL, trước khi khởi động phiên bản Api mới.
*Kiểm chứng:* integration test với `ASPNETCORE_ENVIRONMENT=Production` và DB trống: host không tạo bảng nào; job `release.yml` có bước tạo bundle cho đủ các `DbContext` (kiểm bằng script đếm số bundle = số module).

### 7.3. Quyền truy cập DB

**KTB-DL-06 (BẮT BUỘC) — Tài khoản DB runtime không có quyền DDL.** Tài khoản DB mà host Api dùng khi chạy chỉ có quyền `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên bảng của các schema module, `USAGE` trên schema và sequence; không có quyền `CREATE`, `ALTER`, `DROP`, `TRUNCATE`. Trên bảng nhật ký của module NhatKy, tài khoản runtime chỉ có `SELECT`, `INSERT` (phần còn lại của cơ chế chống sửa đổi do tài liệu của module NhatKy quy định). Script tạo tài khoản và cấp quyền nằm trong `deploy/postgres/` (`csdl.md` CSDL-26) và được tài liệu triển khai mô tả. Quyền này cưỡng chế "không DDL" và "nhật ký chỉ thêm", **không** cưỡng chế ranh giới giữa module (một role cho mọi schema — KTB-GT-02); tách role theo module là quyết định mở của chủ dự án (mục 16 dòng 20).
*Kiểm chứng:* integration test chạy host bằng tài khoản runtime trên Testcontainers: `ALTER TABLE` bất kỳ thất bại; `UPDATE`/`DELETE` trên bảng nhật ký thất bại.

### 7.4. Idempotency

**KTB-IDEM-01 (BẮT BUỘC) — Thành phần và giao dịch của cơ chế `Idempotency-Key`.** Hành vi HTTP là `api.md` API-13; quy tắc này quy định thành phần nào làm gì để hành vi đó đúng. Tên các thành phần chờ mục 16 dòng 12, 13.

| Thành phần | Project | Trách nhiệm |
|---|---|---|
| Port kho idempotency | `BaseAuth.BuildingBlocks.Application` | Bốn thao tác: (a) **giữ chỗ** — chèn bản ghi trạng thái đang xử lý trong giao dịch riêng, commit ngay, trả "đã chèn" hoặc bản ghi đang có; (b) **thay giữ chỗ bỏ dở** — chiếm bản ghi đang xử lý đã quá hạn (mục 5 dưới đây) bằng một câu `UPDATE` có điều kiện; (c) **hoàn tất** — cập nhật bản ghi thành hoàn tất kèm mã trạng thái, `Location`, `ETag`, thân (rỗng khi phản hồi chứa bí mật) trên `DbContext` của scope request, **trong** giao dịch đang mở rồi commit; (d) **xóa giữ chỗ** — xóa bản ghi đang xử lý trong giao dịch riêng |
| Cài đặt port | `BaseAuth.BuildingBlocks.Infrastructure` | Một cài đặt generic theo kiểu `DbContext`; mỗi `Add<TenModule>Module` đăng ký một thể hiện **keyed** theo tên module (`IModule.Ten`) gắn với `<TenModule>DbContext`. Thao tác (a), (b), (d) dùng một thể hiện `<TenModule>DbContext` riêng tạo bằng factory (không dùng chung change tracker với handler); thao tác (c) dùng thể hiện của scope request |
| Mở giao dịch muộn | Lớp nền DbContext (và phương thức dùng chung mà `DinhDanhDbContext` gọi), `BaseAuth.BuildingBlocks.Infrastructure` | Khi scope request được đánh dấu "đang trong idempotency" và `DbContext` chưa có giao dịch, `SaveChangesAsync` mở giao dịch trên chính `DbContext` đó **trước khi** lưu và **không** commit; giao dịch được giữ tới khi filter gọi (c). Giao dịch chỉ bắt đầu ở lần lưu cuối của handler, nên mọi I/O ngoài mà handler làm trước đó (ví dụ đẩy tệp lên kho đối tượng của `TaiLen`) nằm ngoài giao dịch (`csdl.md` CSDL-27) |
| Middleware đệm thân request | `BaseAuth.BuildingBlocks.Api` | Với endpoint có metadata idempotency: bật đệm thân request (`EnableBuffering`, phần vượt ngưỡng bộ nhớ ghi ra tệp tạm của ASP.NET Core) **trước** model binding, để filter tính dấu vân tay trên đúng byte của thân mà không phá binding |
| Endpoint filter | `BaseAuth.BuildingBlocks.Api` | Thực hiện luồng dưới đây; xác định module sở hữu endpoint bằng metadata tên module mà `Map<TenModule>Endpoints` gắn lên nhóm route của module (KTB-HOST-01), rồi lấy port keyed theo tên đó |

Luồng của filter (mỗi bước có đúng một kết quả):
1. Thiếu hoặc sai định dạng header → `400` `HeThong.IdempotencyKey.KhongHopLe`, không chạm DB.
2. Tính dấu vân tay SHA-256 theo `api.md` API-13 mục 3 từ thân đã đệm (tua về đầu sau khi đọc).
3. (a) giữ chỗ. Bản ghi đã có: hoàn tất + cùng dấu vân tay → phát lại nguyên văn kèm `Idempotency-Replayed: true` (hoặc `409` khi phản hồi chứa bí mật); hoàn tất + khác dấu vân tay → `422` `HeThong.IdempotencyKey.ViPham`; đang xử lý chưa quá hạn → `409` `HeThong.IdempotencyKey.XungDot`; đang xử lý đã quá hạn → (b) rồi tiếp bước 4.
4. Đánh dấu scope "đang trong idempotency", gọi endpoint (gửi command qua `ISender`, `ToHttpResult`).
5. Endpoint trả kết quả (thành công hoặc `4xx` từ `Result`): đọc mã trạng thái, `Location`, `ETag`, thân từ kết quả **mà không thực thi nó** (các kiểu kết quả do `ToHttpResult` trả lộ ba giá trị này); thân tuần tự hóa bằng tùy chọn JSON dùng chung vượt 65 536 byte → ném exception (lỗi lập trình, `api.md` API-13 mục 7) và đi nhánh 6; ngược lại (c) hoàn tất: nếu handler đã lưu thì cập nhật trong giao dịch đang mở rồi commit, nếu handler không lưu (nhánh lỗi `4xx`) thì port tự mở giao dịch cho riêng lần cập nhật này; sau commit mới trả kết quả để ASP.NET Core ghi ra response.
6. Exception ở bất kỳ bước nào sau 3 → rollback giao dịch đang mở (nếu có), (d) xóa giữ chỗ, ném lại exception (`IExceptionHandler` trả `500`).
7. **Giữ chỗ bỏ dở** (tiến trình dừng giữa bước 3 và 6, hoặc (d) thất bại): bản ghi đang xử lý có `thoi_diem_tao` cũ hơn thời gian xử lý tối đa của endpoint (`api.md` API-18: 30 giây hoặc 300 giây) cộng 60 giây được coi là bỏ dở và được request kế tiếp cùng khóa chiếm bằng (b). Lý do: request gốc chắc chắn đã bị hủy (request timeout) nên không thể chạy song song với request chiếm; nếu không có bước này, client giữ nguyên khóa khi gặp lỗi mạng (`kien-truc-frontend.md` KTF-HTTP-05) sẽ nhận `409` suốt 24 giờ.

Thành phần khác (domain event, cột kiểm toán, bản ghi kiểm toán, outbox) chạy trong lần `SaveChangesAsync` của handler như bình thường, nên chúng và bản ghi idempotency hoàn tất cùng commit hoặc cùng rollback. Bảng idempotency thuộc danh sách loại trừ của nhật ký kiểm toán (`nhat-ky.md` NK-07). Dọn bản ghi quá 24 giờ: KTB-TV-03.

*Kiểm chứng:* integration test (theory trên mọi endpoint có metadata idempotency) đúng dòng *Kiểm chứng* của `api.md` API-13; thêm: (1) handler ném exception sau `SaveChangesAsync` (bản giả trong test) → bảng nghiệp vụ, outbox và idempotency của module đều không có bản ghi mới, request lặp lại cùng khóa được thực thi; (2) gây lỗi khi commit bước 5 → không có thay đổi nghiệp vụ nào được lưu; (3) chèn tay bản ghi đang xử lý có `thoi_diem_tao` cũ hơn ngưỡng → request cùng khóa được thực thi và trả `201`; bản ghi chưa quá ngưỡng → `409`; (4) `TaiLen` với `FakeTimeProvider` và kho đối tượng giả có độ trễ: không giao dịch DB nào ở trạng thái mở trong lúc đẩy tệp (đọc `pg_stat_activity` của kết nối ứng dụng từ test: không có `idle in transaction` trong khoảng đẩy tệp); (5) endpoint của PhanQuyen ghi bản ghi idempotency vào `phan_quyen`, của TepTin vào `tep_tin`; (6) unit test của filter: thân phản hồi 65 537 byte → exception và giữ chỗ bị xóa.

## 8. Outbox và Inbox

**KTB-OB-01 (BẮT BUỘC) — Phát integration event.** Mã của module M (handler command, handler domain event) không gọi trực tiếp handler của module khác. Nó đưa integration event vào outbox của M qua abstraction của `BaseAuth.BuildingBlocks.Application`; abstraction chỉ đưa event vào change tracker của `<M>DbContext`, bản ghi outbox được ghi trong **cùng** lần `SaveChangesAsync` với thay đổi nghiệp vụ. Nếu giao dịch rollback, event không tồn tại.
*Kiểm chứng:* integration test: handler phát event rồi gây lỗi trước commit → bảng outbox của M không có bản ghi; handler thành công → có đúng một bản ghi.

**KTB-OB-02 (BẮT BUỘC) — Bảng outbox.** Mỗi schema module có một bảng outbox gồm tối thiểu: Id event (khóa chính, bằng `IntegrationEvent.Id`), tên kiểu event (tên đầy đủ, ổn định), nội dung JSON, `thoi_diem_tao`, thời điểm xử lý xong (rỗng khi chưa xong), số lần thử lại, **thời điểm được thử lại tiếp theo** (bằng `thoi_diem_tao` khi chèn; cập nhật theo backoff sau mỗi lần thất bại), **thời điểm hết hạn thuê** (rỗng khi không bản sao nào đang giữ), **mã lần thuê** (giá trị ngẫu nhiên do bản sao thuê sinh, rỗng khi không thuê), lỗi lần cuối (đã che dữ liệu nhạy cảm), `correlation_id`. Chỉ mục một phần trên (thời điểm được thử lại tiếp theo, `thoi_diem_tao`) với điều kiện chưa xử lý xong, phục vụ truy vấn lấy lô. Tên bảng và cột chốt trong từ điển trước khi viết mã (mục 16 dòng 1).
*Kiểm chứng:* test model EF: mỗi `<M>DbContext` có đúng một entity outbox ánh xạ vào schema của M, có đủ các cột trên và chỉ mục một phần.

**KTB-OB-03 (BẮT BUỘC) — Dịch vụ phát outbox: thuê lô, xử lý ngoài giao dịch.** Một dịch vụ nền (`BackgroundService`) trong host Api, cho mỗi module đã đăng ký, lặp theo chu kỳ:
1. **Thuê lô** — một giao dịch ngắn trên `<M>DbContext`: chọn tối đa N bản ghi có thời điểm xử lý xong rỗng, số lần thử lại < ngưỡng, thời điểm được thử lại tiếp theo ≤ hiện tại, và (thời điểm hết hạn thuê rỗng hoặc < hiện tại), theo `thoi_diem_tao` tăng dần, bằng `FOR UPDATE SKIP LOCKED`; đặt thời điểm hết hạn thuê = hiện tại + thời hạn thuê T và mã lần thuê mới; **commit ngay**. "Hiện tại" lấy từ `TimeProvider` của ứng dụng (truyền làm tham số), không từ `now()` của DB.
2. **Xử lý ngoài giao dịch** — với mỗi bản ghi đã thuê: giải tuần tự hóa event, gọi lần lượt mọi handler integration event đã đăng ký cho kiểu đó, mỗi handler trong scope DI riêng với giao dịch riêng của module nhận (KTB-OB-04). Không có giao dịch hay khóa nào của module phát được giữ trong bước này, nên thời gian chạy handler không bị giới hạn bởi `idle_in_transaction_session_timeout` (60 giây) hay `statement_timeout` (30 giây) của role ứng dụng (`csdl.md` CSDL-26).
3. **Ghi kết quả** — sau mỗi bản ghi, một câu `UPDATE` có điều kiện "mã lần thuê bằng mã của bản sao này" (bản sao đã mất thuê thì không ghi đè): mọi handler thành công → đặt thời điểm xử lý xong, xóa thuê; có handler thất bại → tăng số lần thử lại, ghi lỗi, đặt thời điểm được thử lại tiếp theo = hiện tại + backoff lũy thừa (cơ số và trần trong `Options`), xóa thuê; số lần thử lại đạt ngưỡng → không còn được chọn ở bước 1, ghi log mức `Error` kèm `correlation_id` (bản ghi giữ lại để vận hành xử lý, không bị dọn tự động — KTB-TV-03).
4. Thời hạn thuê T phải lớn hơn thời gian xử lý tối đa một lô; bản sao dừng giữa chừng thì lô của nó được bản sao khác lấy lại sau T (giao lặp được inbox chặn hiệu ứng).
5. N, T, chu kỳ quét, ngưỡng thử lại, cơ số và trần backoff là `Options` của Building Blocks (`BuildingBlocks:Outbox:…`, DT-KHAC-06); giá trị mặc định chốt ở `GD2-BB-03`, với ràng buộc kiểm lúc khởi động: T ≥ 60 giây.

Event được giao **ít nhất một lần**; tính "đúng một lần về hiệu ứng" do inbox của module nhận bảo đảm (KTB-OB-04). Thứ tự giao giữa các event không được bảo đảm; handler không được giả định thứ tự.
*Kiểm chứng:* integration test chạy hai instance dịch vụ phát song song trên cùng DB: mỗi event được mỗi handler xử lý đúng một lần (đếm qua inbox); test thử lại với `FakeTimeProvider`: handler ném exception 2 lần rồi thành công → bản ghi xử lý xong, số lần thử lại = 2, và trước khi đồng hồ giả vượt thời điểm được thử lại tiếp theo thì bản ghi không được chọn; test handler chạy lâu hơn 60 giây (đồng hồ thật, handler chờ) → bản ghi vẫn được đánh dấu xử lý xong, không có lỗi kết nối; test thuê hết hạn: bản sao A thuê rồi bị dừng, sau T bản sao B xử lý; A tỉnh lại ghi kết quả → câu `UPDATE` của A không tác động dòng nào.

**KTB-OB-04 (BẮT BUỘC) — Inbox ở module nhận.** Handler integration event của module N được bọc bởi Building Blocks như sau: mở giao dịch trên `<N>DbContext`; nếu inbox của N đã có cặp (Id event, tên handler) thì bỏ qua; ngược lại chạy handler và ghi bản ghi inbox, `SaveChangesAsync` một lần. Handler integration event tuân KTB-SLICE-03 (không gọi mediator) và KTB-SLICE-04 (lưu một lần, do lớp bọc thực hiện).
*Kiểm chứng:* integration test giao cùng một event hai lần cho một handler: thay đổi nghiệp vụ chỉ xảy ra một lần, inbox có một bản ghi.

**KTB-OB-05 (BẮT BUỘC) — Vị trí handler integration event.** Handler integration event của module N nằm trong `N.Application`, triển khai interface handler integration event của `BaseAuth.BuildingBlocks.Application`, đặt trong thư mục slice `Features/<Slice>/` của slice command mà nó thực hiện (handler chuyển event thành thay đổi qua cùng logic Domain của slice đó). Tên lớp theo mẫu được chốt ở `dat-ten.md` (mục 16, mục "Tên handler event").
Ngoại lệ có tên: handler của hai event dùng chung trong `BaseAuth.BuildingBlocks.Contracts` (KTB-GT-06) nằm trong `NhatKy.Application`; vì mọi module (kể cả NhatKy) phát hai event này, handler của NhatKy được nhận chúng từ outbox của chính `nhat_ky`.
*Kiểm chứng:* test reflection — mọi kiểu triển khai interface handler integration event nằm trong assembly `*.Application` và namespace `…Features.<S>` có `<S>Command`; với kiểu event thuộc `*.Modules.<X>.Contracts`, module của kiểu event ≠ module của handler (module không tự nhận event của chính nó); với kiểu event thuộc `BaseAuth.BuildingBlocks.Contracts`, handler thuộc `BaseAuth.Modules.NhatKy.Application`.

## 9. Domain event

**KTB-DE-01 (BẮT BUỘC) — Phạm vi domain event.** Domain event (`<KhaiNiem><DongTuQuaKhu>DomainEvent`, kế thừa `DomainEvent`) chỉ có hiệu lực **bên trong module** phát ra: được aggregate root ghi nhận khi trạng thái thay đổi, được xử lý **đồng bộ, trong cùng giao dịch**, bởi handler domain event của cùng module. Domain event không bao giờ rời module; muốn module khác biết, handler domain event (hoặc handler command) phát integration event qua outbox.
*Kiểm chứng:* KTB-AT-20 (kiểu kế thừa `DomainEvent` chỉ nằm trong `*.Domain`; handler domain event nằm trong `*.Application` của cùng module với kiểu event).

**KTB-DE-02 (BẮT BUỘC) — Thời điểm phát.** Interceptor `SaveChanges` của Building Blocks, trước khi ghi DB: lấy domain event từ mọi entity đang được theo dõi **triển khai `IAggregateRoot`** (nhận diện theo giao diện, không theo lớp nền, để `TaiKhoan` được xử lý — KTB-DOM-04), xóa danh sách trên aggregate, gọi handler domain event tương ứng (trong cùng scope DI, cùng `DbContext`); lặp lại tới khi không còn domain event mới, tối đa 5 vòng (vượt thì ném exception — dấu hiệu chu trình event do lỗi lập trình); sau đó ghi outbox và lưu toàn bộ trong một giao dịch.
*Kiểm chứng:* integration test: handler domain event ném exception → không có thay đổi nào của command được lưu; unit test của interceptor cho trường hợp event sinh event và trường hợp vượt 5 vòng.

**KTB-DE-03 (BẮT BUỘC) — Handler domain event chỉ chạm module của mình.** Handler domain event chỉ dùng `I<TenModule>DbContext` của cùng module, `I<TenModuleKhac>Api` để đọc, và abstraction outbox; không gọi I/O ngoài DB (email, S3, HTTP) — tác vụ I/O ngoài được thực hiện bằng integration event cho module chuyên trách (ví dụ ThongBao) hoặc bởi job.
*Kiểm chứng:* KTB-AT-21 (handler domain event không phụ thuộc `HttpClient`, `System.Net.*`, kiểu của `Infrastructure`).

## 10. Result, lỗi và ProblemDetails

**KTB-LOI-01 (BẮT BUỘC) — Kiểu Result.** `Result` và `Result<T>` của `BaseAuth.BuildingBlocks.Domain` là kiểu bất biến: thành công (có giá trị với `Result<T>`) hoặc thất bại với một `Error`. `Error` gồm mã lỗi (`MaLoi`, định dạng DT-KHAC-01), `title` cố định theo mã lỗi (`api.md` API-07), **loại lỗi miền** và, với lỗi kiểm tra hợp lệ, danh sách lỗi theo trường (`api.md` API-08). Loại lỗi miền là một enum của `BaseAuth.BuildingBlocks.Domain` (tên enum và tên thành viên chờ mục 16 dòng 3) với đúng các thành viên mô tả **bản chất** lỗi theo bảng sau; Domain không chứa mã HTTP, không tham chiếu `StatusCodes` hay `HttpStatusCode`.

| Loại lỗi miền (nghĩa) | Dùng khi (theo `api.md` API-06) | Mã HTTP do `ToHttpResult` chọn |
|---|---|---|
| Không tìm thấy | Đối tượng không tồn tại, đã xóa mềm, hoặc ngoài phạm vi dữ liệu khi chỉ định trên route (KTB-LOI-04) | `404` |
| Xung đột trạng thái | Trùng giá trị duy nhất, hành động không áp dụng được ở trạng thái hiện tại | `409` |
| Vi phạm quy tắc nghiệp vụ | Request đúng hình thức nhưng trái quy tắc dựa trên dữ liệu đã lưu | `422` |
| Ngoài phạm vi dữ liệu | Thân/query tham chiếu đơn vị/đối tượng ngoài phạm vi | `403` (`HeThong.PhamViDuLieu.TuChoiTruyCap`) |
| Request không hợp lệ | Validator thất bại (do pipeline behavior tạo, kèm danh sách lỗi theo trường) | `400` (`HeThong.Request.KhongHopLe`) |

Lỗi miền của module (`<KhaiNiem>Errors`) chỉ dùng ba loại đầu (tương ứng tập {404, 409, 422} của `api.md` API-06); hai loại sau chỉ do Building Blocks tạo. Lỗi miền khai báo là thành viên `static readonly` của lớp `<KhaiNiem>Errors` (DT-KHAC-01); không tạo `Error` bằng chuỗi literal trong handler.
*Kiểm chứng:* test reflection DT-KHAC-01 trên mọi lớp `*Errors`; test reflection — mọi thành viên của lớp `*Errors` trong assembly module có loại lỗi thuộc ba loại đầu; KTB-AT-22 (không gọi constructor/factory của `Error` ngoài lớp `*Errors` và Building Blocks); KTB-AT-39 (Domain không có mã HTTP); unit test `ToHttpResult`: mỗi loại lỗi ánh xạ đúng mã HTTP ở bảng trên.

**KTB-LOI-02 (BẮT BUỘC) — Khi nào dùng exception.** Exception chỉ được ném khi: (1) đối số vi phạm hợp đồng do lỗi lập trình (`ArgumentException` và lớp con); (2) bất biến của aggregate bị phá do lỗi lập trình (exception `<MoTa>Exception` của Domain); (3) lỗi hạ tầng (DB, Redis, S3, SMTP không truy cập được) — để nguyên exception của thư viện. Không bắt exception để chuyển thành `Result` ngoài hai trường hợp: `DbUpdateConcurrencyException` (thành lỗi `HeThong.ConcurrencyToken.XungDot`, HTTP 412, `api.md` API-15) và vi phạm unique index đã biết trước (thành lỗi miền tương ứng, ví dụ `PhanQuyen.VaiTro.MaDaTonTai`) — việc chuyển đổi đặt trong `IExceptionHandler` của Building Blocks và cài đặt repository, không rải trong handler.
*Kiểm chứng:* thủ công — đạt khi handler không có khối `try/catch` (KTB-AT-23 phát hiện `catch` trong kiểu `*Handler` bằng kiểm tra cú pháp Roslyn trong test kiến trúc).

**KTB-LOI-03 (BẮT BUỘC) — Ánh xạ sang HTTP ở đúng một chỗ.** Bảng tình huống → mã HTTP → mã lỗi là bảng `api.md` API-06; hình dạng thân lỗi là `api.md` API-07, API-08; mã thành công là `api.md` API-05. Về vị trí thành phần, tài liệu này quy định:

| Nguồn lỗi | Thành phần chuyển thành ProblemDetails | Project |
|---|---|---|
| `Result` thất bại trả từ handler (loại lỗi miền → 404/409/422, ngoài phạm vi dữ liệu → 403, theo bảng KTB-LOI-01) | `ToHttpResult` (nơi duy nhất biết bảng loại lỗi → mã HTTP) | `BaseAuth.BuildingBlocks.Api` |
| Validator thất bại (400 `HeThong.Request.KhongHopLe` kèm `errors`) | Pipeline behavior kiểm tra hợp lệ trả `Result` thất bại → `ToHttpResult` | `BaseAuth.BuildingBlocks.Application` (behavior), `BaseAuth.BuildingBlocks.Api` (ánh xạ) |
| Lỗi bind/deserialize JSON, routing 404/405, 413, 415 | `IExceptionHandler` + `UseStatusCodePages` | `BaseAuth.BuildingBlocks.Api` |
| Thiếu/sai permission code (403 `HeThong.QuyenHan.TuChoiTruyCap`), thiếu token (401) | Handler của `QuyenHanRequirement`, `IAuthorizationMiddlewareResultHandler` | `BaseAuth.BuildingBlocks.Api` |
| `Idempotency-Key` (400/409/422), `If-Match` (412/428) | Endpoint filter idempotency (KTB-IDEM-01), kiểm tra `If-Match`, `IExceptionHandler` cho `DbUpdateConcurrencyException` | `BaseAuth.BuildingBlocks.Api` |
| Rate limit (429) | Callback `OnRejected` của rate limiter (`RejectionStatusCode = 429`, `Retry-After`) | `BaseAuth.BuildingBlocks.Api` |
| Exception không xử lý (500 `HeThong.Loi.KhongXacDinh`) | `IExceptionHandler` | `BaseAuth.BuildingBlocks.Api` |

Endpoint, handler và module không tự tạo ProblemDetails, không gọi `TypedResults.Problem`/`Results.Problem`/`TypedResults.StatusCode`. `title` là câu tiếng Việt cố định theo mã lỗi, khai báo cùng chỗ với mã lỗi (`api.md` API-07); frontend không hiển thị `title`/`detail` mà dựng thông điệp từ khóa `loi.*` sinh từ `code` (DT-I18N-03).
*Kiểm chứng:* test tích hợp dùng chung của `api.md` API-06 (theory gây từng tình huống trên endpoint mẫu, kiểm tra cặp mã HTTP và `code`, có `traceId`, `correlationId`); test ở môi trường `Production` của `api.md` API-07 (thân 500 không chứa tên kiểu exception, stack trace); test kiến trúc: kiểu hậu tố `Endpoint`, `Handler` không gọi `TypedResults.Problem`, `Results.Problem`, `TypedResults.StatusCode` (ArchUnitNET, luật lời gọi).

**KTB-LOI-04 (BẮT BUỘC) — Không tiết lộ tồn tại qua lỗi.** Khi đối tượng được chỉ định bằng tham số route (`{id}`, `{<khaiNiem>Id}`, `{ma}`) nằm ngoài phạm vi dữ liệu của chủ thể, ở **mọi** phương thức HTTP, trả 404 `HeThong.TaiNguyen.KhongTimThay` như không tồn tại (không trả 403), để không tiết lộ sự tồn tại của bản ghi; nhật ký an ninh vẫn ghi đúng sự thật (`LoaiSuKien.TuChoiTruyCap`). 403 `HeThong.PhamViDuLieu.TuChoiTruyCap` chỉ dùng khi thân hoặc query **tham chiếu** đơn vị/đối tượng ngoài phạm vi (`api.md` API-06).
*Kiểm chứng:* integration test: chủ thể có phạm vi `DonVi` gọi `GET`, `PUT`, `DELETE` và một hành động `POST …/{id}/<hanh-dong>` trên bản ghi của đơn vị khác → mỗi lời gọi nhận 404 với mã `HeThong.TaiNguyen.KhongTimThay`, nhật ký an ninh có bản ghi `TuChoiTruyCap` tương ứng.

## 11. Host API và pipeline request

**KTB-HOST-01 (BẮT BUỘC) — Đăng ký module vào host.** Mỗi module cung cấp trong `M.Infrastructure` lớp `<TenModule>ModuleExtensions` với đúng hai phương thức mở rộng bắt buộc và phương thức map endpoint giao thức khi module có mục trong KTB-TANG-05:
- `Add<TenModule>Module(this IHostApplicationBuilder builder)`: đăng ký `<TenModule>DbContext` (qua phương thức dùng chung của Building Blocks, gắn interceptor), `I<TenModule>DbContext`, `I<TenModule>Api`, validator, handler event, cài đặt port (nếu có), cài đặt port kho idempotency keyed theo tên module (KTB-IDEM-01), ba tác vụ dọn bảng kỹ thuật (KTB-TV-03), `Options` (section `Modules:<TenModule>:…`), job, health check của phụ thuộc riêng (kho đối tượng S3, ClamAV, SMTP) và một singleton `IModule` (`<TenModule>Module`);
- `Map<TenModule>Endpoints(this IEndpointRouteBuilder endpoints)`: trên nhóm route đã có tiền tố `/api/v{version:apiVersion}`, tạo nhóm con `<module-kebab>` gắn tag OpenAPI `<TenModule>`, tập phiên bản và **metadata tên module** (`IModule.Ten`, dùng bởi filter idempotency để chọn `DbContext`), rồi gọi **tường minh** lần lượt `Map<Slice>Endpoint` của mọi slice có endpoint trong `M.Application` (`api.md` API-01). Không quét assembly bằng reflection, cùng lý do với ADR-BE-07: danh sách endpoint là cấu hình an ninh, đọc mã phải thấy đủ;
- `MapDinhDanhOidcEndpoints`, `MapThongBaoHubEndpoints` (chỉ hai module này, KTB-TANG-05): gọi trên `app` (không nằm dưới nhóm `/api`).

`IModule` (khai báo ở `BaseAuth.BuildingBlocks.Application`, tên thành viên chờ mục 16 dòng 16) có đúng ba thành viên: tên module (thuộc tập M), tên schema, và kiểu lớp hằng permission code `<TenModule>QuyenHan` của `M.Contracts` (`System.Type`). PhanQuyen đồng bộ quyền hạn (mục 15 bước 9) bằng cách duyệt mọi `IModule` trong DI và đọc hằng từ kiểu thứ ba, không quét assembly.

`Program.cs` của host Api có dạng:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddBuildingBlocks();          // BuildingBlocks.Infrastructure + BuildingBlocks.Api
builder.Services.AddMediator();       // Mediator.SourceGenerator chỉ có trong host

builder.AddDinhDanhModule();
builder.AddPhanQuyenModule();
builder.AddToChucModule();
builder.AddNhatKyModule();
builder.AddCauHinhModule();
builder.AddThongBaoModule();
builder.AddTepTinModule();
builder.AddTacVuNenModule();
// Module nghiệp vụ của dự án đăng ký sau 8 module hệ thống.

var app = builder.Build();

app.UseBuildingBlocks();              // thứ tự middleware KTB-HOST-02

var api = app.MapApiVersionGroup();   // nhóm /api/v{version:apiVersion} (tên chờ mục 16 dòng 14)
api.MapDinhDanhEndpoints();
api.MapPhanQuyenEndpoints();
api.MapToChucEndpoints();
api.MapNhatKyEndpoints();
api.MapCauHinhEndpoints();
api.MapThongBaoEndpoints();
api.MapTepTinEndpoints();
api.MapTacVuNenEndpoints();
// Module nghiệp vụ của dự án map sau 8 module hệ thống.

app.MapDinhDanhOidcEndpoints();       // /connect/authorize, /connect/logout (KTB-TANG-05)
app.MapThongBaoHubEndpoints();        // /hubs/thong-bao (KTB-TANG-05)

app.MapDefaultEndpoints();            // /health/live, /health/ready ở MỌI môi trường (KTB-BFF-03)
app.Run();
```

*Kiểm chứng:* integration test: tập `IModule.Ten` đăng ký trong DI bằng tập module có assembly `*.Modules.*.Infrastructure` được host tham chiếu; với mỗi `IModule`, kiểu lớp hằng quyền hạn thuộc assembly `*.Modules.<Ten>.Contracts` và có tên `<Ten>QuyenHan`; mọi endpoint dưới `/api/v{n}/<m-kebab>/` có metadata tên module bằng `<M>`; mỗi assembly `*.Modules.<M>.Application` có ít nhất một route được map dưới `/api/v{n}/<m-kebab>/` (trừ module không có endpoint — không có trong base); KTB-AT-26 (mọi lớp `<S>Endpoint` của assembly Application có route tên `<S>` trong `EndpointDataSource`, tức là không slice nào bị quên gọi `Map<S>Endpoint`).

**KTB-HOST-02 (BẮT BUỘC) — Thứ tự middleware của host Api.** `UseBuildingBlocks()` áp dụng đúng thứ tự (định tuyến tự động của `WebApplication` chạy trước bước 1, nên mọi middleware dưới đây đọc được metadata của endpoint):
1. `UseForwardedHeaders` (chỉ tin proxy được khai báo trong `Options`, `bao-mat.md` BM-TQ-07, để `DiaChiIp` đúng cho rate limiting và nhật ký);
2. `CorrelationIdMiddleware` (đọc/tạo `X-Correlation-Id`, đưa vào log scope, `Activity`; header phản hồi đặt qua `Response.OnStarting`);
3. `SecurityHeadersMiddleware` — đặt **mọi** security header (kể cả `Strict-Transport-Security` khi không phải Development; không dùng `UseHsts`) qua `Response.OnStarting`. Đứng **trước** `UseExceptionHandler` và dùng `OnStarting` vì `ExceptionHandlerMiddleware` gọi `Response.Clear()` (xóa header đã đặt trực tiếp) trước khi ghi phản hồi lỗi, còn callback `OnStarting` vẫn chạy khi phản hồi lỗi bắt đầu được gửi;
4. Ghi log request (Serilog request logging, không ghi thân request/response);
5. `UseExceptionHandler` + `UseStatusCodePages` (ProblemDetails cho mọi lỗi);
6. `UseRequestTimeouts` (`api.md` API-18);
7. `UseAuthentication`;
8. `UseRateLimiter` — **sau** xác thực để chính sách theo chủ thể đọc được `HttpContext.User`, **trước** phân quyền để request bị từ chối quyền vẫn bị tính và chặn khi dồn dập;
9. `UseAuthorization`;
10. Middleware đệm thân request cho endpoint có metadata idempotency (KTB-IDEM-01);
11. Endpoint (filter `Idempotency-Key` theo KTB-IDEM-01; kiểm tra `If-Match` theo `api.md` API-15).

Khóa phân vùng (partition) của chính sách rate limiting (giá trị giới hạn là `Options`, đặt ở `GD2-BB-04`; tên chính sách chờ từ điển cùng `api.md` API-12):

| Chính sách | Gắn vào | Khóa phân vùng |
|---|---|---|
| Mặc định cho route đã xác thực | Mọi endpoint dưới `/api/` không có `AllowAnonymous` | Chủ thể đã xác thực: `NguoiDung` → `nguoi_dung_id`; `TaiKhoanDichVu` xác thực bằng client credentials → `client_id`; `TaiKhoanDichVu` xác thực bằng API key → `TienTo` của API key (`bao-mat.md` BM-XT-01). Request chưa xác thực tới route này (sẽ nhận `401`) → `DiaChiIp` |
| Route ẩn danh của luồng tương tác đăng nhập/quên mật khẩu (`api.md` API-12) | Từng route trong lớp hằng route ẩn danh của DinhDanh | Hai giới hạn đồng thời: theo `DiaChiIp` **và** theo định danh người dùng nhập vào (tên đăng nhập/email đã chuẩn hóa, băm SHA-256 trước khi làm khóa để khóa phân vùng không chứa dữ liệu cá nhân dạng rõ) |
| Endpoint giao thức `/connect/*` (KTB-TANG-05) | `MapDinhDanhOidcEndpoints` | `DiaChiIp` |
| Hub `/hubs/thong-bao` | `MapThongBaoHubEndpoints` (áp cho request bắt tay) | `nguoi_dung_id` |

`/health/*` không bị rate limiting (giám sát không được bị chặn). OpenAPI (`/openapi/v1.json`) và Scalar (`/scalar`) chỉ được map theo `api.md` API-20 (DT-API-07).
*Kiểm chứng:* integration test quan sát hành vi theo thứ tự (không kiểm danh sách đăng ký middleware): (1) endpoint thử nghiệm chỉ có trong test ném exception → phản hồi `500` ProblemDetails có `X-Correlation-Id`, `Strict-Transport-Security` (môi trường `Production`), `X-Content-Type-Options`, `Content-Security-Policy`; (2) request từ địa chỉ proxy tin cậy kèm `X-Forwarded-For` khác nhau rơi vào hai phân vùng IP khác nhau (bước 1 trước bước 8); (3) hai chủ thể đã xác thực cùng IP: chủ thể A vượt giới hạn nhận `429` có `Retry-After`, chủ thể B vẫn nhận `200` (bước 7 trước bước 8); (4) chủ thể không có permission code gửi dồn dập → sau ngưỡng nhận `429` thay vì `403` (bước 8 trước bước 9); (5) route ẩn danh đăng nhập: cùng IP đổi tên đăng nhập vẫn bị chặn theo IP, cùng tên đăng nhập đổi IP vẫn bị chặn theo tên; (6) `/scalar` trả `404` khi `ASPNETCORE_ENVIRONMENT=Production`; (7) `/health/ready` gọi vượt ngưỡng mặc định không nhận `429`.

**KTB-HOST-03 (BẮT BUỘC) — Xác thực tại Api.** Host Api chấp nhận: (1) access token do OpenIddict của chính nó phát hành (validation cục bộ), từ BFF hoặc từ client máy-với-máy; (2) API key của tài khoản dịch vụ (scheme riêng do DinhDanh cài đặt). Cookie duy nhất Api được đặt là **tập đóng cookie tương tác của Identity** dùng trong luồng đăng nhập: cookie phiên đăng nhập của Identity (để `/connect/authorize` nhận ra người dùng đã qua bước đăng nhập) và cookie trung gian của bước MFA; tên theo DT-KHAC-11 (tiền tố `__Host-`, chờ mục 16 dòng 18), thuộc tính `Secure`, `HttpOnly`, `SameSite=Strict`, `Path=/`, không `Domain`; cookie "ghi nhớ trình duyệt cho MFA" của Identity bị tắt. Tập tên này khai báo trong một lớp hằng của DinhDanh và được BFF dùng để lọc cookie (KTB-BFF-01). Cookie này chỉ được đặt bởi route ẩn danh của luồng tương tác dưới `/api/` và bởi `/connect/authorize`, `/connect/logout`; Api **không** chấp nhận cookie làm bằng chứng xác thực ở bất kỳ endpoint nào khác (scheme mặc định của mọi endpoint dưới `/api/` là bearer token/API key). Mọi endpoint dưới `/api/` yêu cầu xác thực, trừ danh sách endpoint công khai do module DinhDanh khai báo tường minh bằng `AllowAnonymous` trong **một** lớp hằng route ẩn danh (bước tương tác đăng nhập, đặt lại mật khẩu qua quy trình xác minh; đường dẫn chốt theo CH-09, `api.md` API-12).
*Kiểm chứng:* integration test duyệt `EndpointDataSource`: mọi route dưới `/api/` có metadata yêu cầu xác thực, trừ route trong danh sách công khai được khai báo ở lớp hằng của DinhDanh và được so khớp nguyên văn; integration test: gọi một endpoint có permission code chỉ kèm cookie Identity hợp lệ (không bearer) → `401`; mọi phản hồi của Api có `Set-Cookie` thì tên cookie thuộc tập đóng và route thuộc route ẩn danh của luồng tương tác hoặc `/connect/authorize`, `/connect/logout` (test duyệt toàn bộ phản hồi thu được trong bộ integration test).

**KTB-HOST-04 (BẮT BUỘC) — Phân quyền luôn ở backend.** Mọi kiểm tra quyền hạn ở frontend (guard, directive, menu) chỉ phục vụ trải nghiệm; backend luôn kiểm tra lại bằng policy permission code ở endpoint (DT-QH-04) và phạm vi dữ liệu trong handler. Không endpoint nào dựa vào việc frontend ẩn nút.
*Kiểm chứng:* integration test cho mỗi endpoint có permission code: gọi trực tiếp API bằng chủ thể không có quyền hạn → 403; e2e ở giai đoạn 5 gọi API trực tiếp (không qua giao diện) với tài khoản thiếu quyền.

## 12. BFF, AppHost, ServiceDefaults

**KTB-BFF-01 (BẮT BUỘC) — Phạm vi của `BaseAuth.Bff`.** Host BFF:
- Tham chiếu `BaseAuth.ServiceDefaults` và `BaseAuth.BuildingBlocks.Api` (middleware correlation id, security header, hằng `HttpHeaderNames`, `ClaimNames`); **không** tham chiếu project `BaseAuth.Modules.*`, `BaseAuth.BuildingBlocks.Infrastructure`; đồ thị gói đã giải (kể cả gói bắc cầu) không chứa `Microsoft.EntityFrameworkCore*`, `Npgsql*`, `OpenIddict*`, `Quartz*`, `Duende*`; không truy cập PostgreSQL, không có chuỗi kết nối DB. Lý do không tách thành phần HTTP dùng chung sang project riêng: Building Blocks có đúng 5 project (KTB-BB-01, `dat-ten.md` DT-NET-01); thay vào đó `BuildingBlocks.Application` không mang EF Core (KTB-BB-01) và KTB-AT-27 kiểm đồ thị gói.
- Gói: `Yarp.ReverseProxy`, `Microsoft.AspNetCore.Authentication.OpenIdConnect`, `Microsoft.Extensions.Caching.StackExchangeRedis` (kho ticket phía máy chủ trong Redis), Data Protection lưu khóa trong Redis.
- Cấu hình route/cluster YARP khai báo **trong mã** (`LoadFromMemory`), địa chỉ cluster lấy qua service discovery (`https+http://api`), không dùng section `ReverseProxy` trong appsettings (DT-KHAC-06 không có khóa cấp 1 này).

**Bảng route của origin BFF (danh sách đóng).** Mọi đường dẫn không khớp một dòng dưới đây trả `404` do chính BFF sinh, không chuyển tới Api.

| # | Đường dẫn và phương thức | Xử lý | Yêu cầu phiên BFF | Cookie được chuyển tới Api | Header BFF gắn | `Set-Cookie` từ Api được chuyển về trình duyệt | CSRF |
|---|---|---|---|---|---|---|---|
| A | `/bff/login` (`GET`), `/bff/logout` (`POST`), `/bff/session` (`GET`), đường dẫn callback của handler OpenID Connect (DT-API-07) | Do BFF xử lý | `/bff/logout`, `/bff/session`: có (không phiên → `/bff/session` trả trạng thái chưa xác thực, `/bff/logout` trả `401`); `/bff/login`: không | Không chuyển | — | — | `X-CSRF-TOKEN` cho `/bff/logout` |
| B | Route ẩn danh của luồng tương tác đăng nhập dưới `/api/v{n}/dinh-danh/…` — đúng tập route của lớp hằng route ẩn danh của DinhDanh (KTB-HOST-03), mọi phương thức Api khai báo | YARP → cluster `api` | Không | **Chỉ** cookie thuộc tập đóng cookie tương tác của Identity (KTB-HOST-03) | Không gắn `Authorization` (kể cả khi có phiên BFF) | Chỉ cookie thuộc tập đóng; `Set-Cookie` tên khác bị xóa | `X-CSRF-TOKEN` cho phương thức không phải `GET`/`HEAD`/`OPTIONS` (chống CSRF đăng nhập) |
| C | `/connect/authorize` (`GET`), `/connect/logout` (`GET`) | YARP → cluster `api` | Không | **Chỉ** cookie thuộc tập đóng cookie tương tác của Identity | Không gắn `Authorization` | Chỉ cookie thuộc tập đóng | Không (điều hướng `GET`; `SameSite=Strict` của cookie Identity chặn gửi cookie từ site khác) |
| D | `/api/{**}` trừ dòng B | YARP → cluster `api` | Có; không phiên hợp lệ → `401` ProblemDetails (không redirect; điều hướng tới `/bff/login` do frontend thực hiện) | **Không** — xóa toàn bộ header `Cookie` | `Authorization: Bearer <access token>` lấy từ ticket phía máy chủ, làm mới token khi gần hết hạn | Không — mọi `Set-Cookie` bị xóa | `X-CSRF-TOKEN` cho phương thức không phải `GET`/`HEAD`/`OPTIONS` |
| E | `/hubs/{**}` (kể cả WebSocket) | YARP → cluster `api` | Có; không phiên → `401` | Không — xóa toàn bộ header `Cookie` | `Authorization: Bearer`; kiểm `Origin` bằng origin của BFF cho request bắt tay | Không | `SameSite=Strict` và kiểm `Origin` (`kien-truc-frontend.md` KTF-AN-08) |
| F | `/health/live`, `/health/ready` (`GET`) | Health check của chính BFF (KTB-BFF-03) | Không | Không chuyển | — | — | — |
| G | Mọi đường dẫn khác, **chỉ** `GET`/`HEAD`, **không** bắt đầu bằng `/api/`, `/hubs/`, `/bff/`, `/connect/`, `/.well-known/`, `/health/` | Tệp tĩnh Angular; không khớp tệp → fallback `index.html` (chèn CSP nonce mỗi request) | Không | — | — | — | — |

- **Endpoint back-channel không bao giờ lộ qua origin BFF:** `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo` và `/.well-known/*` không khớp dòng nào nên trả `404` từ BFF. Handler OpenID Connect của BFF gọi các endpoint đó **trực tiếp** tới cluster `api` qua mạng nội bộ (service discovery): cấu hình của handler đọc tài liệu discovery từ địa chỉ nội bộ và ghi đè địa chỉ endpoint token, thu hồi, userinfo bằng địa chỉ nội bộ; chỉ địa chỉ `authorization_endpoint`, `end_session_endpoint` dùng origin công khai của BFF.
- **Origin công khai:** issuer của OpenIddict và RP ID của passkey (`bao-mat.md` BM-XT-14) là origin công khai của BFF, lấy từ `Options` của DinhDanh (section `Modules:DinhDanh`), không suy ra từ request; Api đứng sau BFF nên không dùng `Host` của request để dựng URL.
- **Danh sách route của dòng B** được BFF giữ trong lớp hằng của chính nó (BFF không tham chiếu module) và test KTB-AT-43 so khớp nguyên văn với lớp hằng route ẩn danh của DinhDanh; tập tên cookie tương tác của Identity cũng được so khớp cùng cách.
- **Cookie CSRF** `__Host-<maduan>-csrf`: BFF đặt khi phục vụ `index.html` cho request chưa có cookie này (để dòng B có token trước khi có phiên), thay giá trị mới khi phiên BFF được tạo (`bao-mat.md` BM-PH-03) và xóa khi đăng xuất.
- **Tập cookie trình duyệt giữ** cho origin BFF (cơ sở cho e2e `kien-truc-frontend.md` KTF-AN-01): trong lúc đăng nhập — cookie CSRF, cookie tạm của handler OpenID Connect (tương quan, nonce; tiền tố `__Host-`), cookie tương tác của Identity; sau khi đăng nhập xong — `__Host-<maduan>-bff`, `__Host-<maduan>-csrf`, cookie phiên đăng nhập của Identity (giữ tới đăng xuất hoặc hết hạn, để máy chủ ủy quyền nhận ra phiên khi BFF chuyển hướng lại `/connect/authorize`); sau khi đăng xuất (`/bff/logout` rồi `/connect/logout`) — không còn `__Host-<maduan>-bff` và cookie của Identity.
- Môi trường dev: dòng G chuyển tới dev server Angular thay cho tệp tĩnh, để trình duyệt chỉ làm việc với một origin.
- BFF ghi đè (không nối thêm) `X-Forwarded-For`, `X-Forwarded-Proto` trước khi chuyển tới Api (`bao-mat.md` BM-TQ-07) và chuyển tiếp nguyên văn `X-Correlation-Id` (`api.md` API-17).

Luồng OIDC chi tiết (đăng nhập, MFA, làm mới, thu hồi phiên, liên kết với `PhienDangNhap`, thời hạn cookie Identity) do tài liệu quy tắc xác thực quy định trong khuôn bảng route trên.
*Kiểm chứng:* KTB-AT-27 (tham chiếu và đồ thị gói của `BaseAuth.Bff`); KTB-AT-43 (lớp hằng route dòng B và tên cookie khớp DinhDanh); `BaseAuth.Bff.IntegrationTests` (WireMock.Net làm Api giả, Redis Testcontainers), mỗi ý một test:
1. `GET /api/v1/phan-quyen/vai-tro` không phiên → `401`, Api giả không nhận request.
2. `POST /api/…` (dòng D) thiếu/sai `X-CSRF-TOKEN` → `403`, Api giả không nhận request.
3. Request dòng D có phiên, trình duyệt gửi kèm cookie BFF, cookie Identity, cookie lạ → Api giả nhận `Authorization: Bearer` và **không** có header `Cookie`; Api giả trả `Set-Cookie` → phản hồi tới trình duyệt không có `Set-Cookie` đó.
4. Request dòng B với cùng ba cookie → Api giả nhận header `Cookie` chỉ chứa cookie Identity, không có `Authorization`; `Set-Cookie` tên thuộc tập đóng được chuyển về, tên khác bị xóa; thiếu `X-CSRF-TOKEN` ở `POST` → `403`.
5. `GET /connect/authorize?…` và `GET /connect/logout?…` với cùng ba cookie → Api giả nhận đúng như ý 4; `POST /connect/authorize` → `404`, Api giả không nhận.
6. `GET`, `POST` tới `/connect/token`, `/connect/revoke`, `/connect/introspect`, `/connect/userinfo`, `/.well-known/openid-configuration` → `404` do BFF sinh (thân không phải `index.html`), Api giả không nhận request.
7. `POST /khong-ton-tai` và `GET /api/v1/khong-ton-tai` không phiên → không trả `index.html` (lần lượt `404`, `401`).
8. `/hubs/thong-bao` bắt tay WebSocket có `Origin` khác origin BFF → từ chối; đúng origin, có phiên → Api giả nhận `Authorization: Bearer`, không có `Cookie`.
9. `index.html` trả về có nonce khác nhau ở hai request liên tiếp và trùng nonce trong header `Content-Security-Policy`; request đầu tiên không có cookie CSRF nhận `Set-Cookie` `__Host-<maduan>-csrf`.
10. Cookie do BFF đặt theo DT-KHAC-11 và `bao-mat.md` BM-PH-02; quét mọi phản hồi của BFF trong bộ test không chứa chuỗi access token/refresh token đã cấp (ADR-0006 mục Kiểm chứng).

**KTB-BFF-02 (BẮT BUỘC) — `BaseAuth.AppHost`.** Khai báo tài nguyên dev: `postgres` với database `<maduan>-db`, `redis`, `minio`, `mailpit`, `clamav`, project `api`, project `bff`, ứng dụng JavaScript dev server Angular (`src/frontend`); `bff` tham chiếu `api` và dev server; `api` tham chiếu `<maduan>-db`, `redis`, `minio`, `mailpit`, `clamav`. Tên tài nguyên theo DT-KHAC-06. AppHost không được tham chiếu bởi project nào.
*Kiểm chứng:* unit test trong project `BaseAuth.AppHost.UnitTests` (KTB-TEST-03) dùng `DistributedApplicationTestingBuilder` (Aspire.Hosting.Testing) dựng mô hình tài nguyên (không khởi động container) và liệt kê tài nguyên: đúng tập tên trên và đúng quan hệ tham chiếu.

**KTB-BFF-03 (BẮT BUỘC) — `BaseAuth.ServiceDefaults` và health check.** ServiceDefaults chứa: OpenTelemetry (log, trace, metric; exporter OTLP cấu hình qua biến môi trường), **hạ tầng** health check, service discovery, resilience mặc định cho `HttpClient` (`Microsoft.Extensions.Http.Resilience`). Được tham chiếu bởi host `Api` và `Bff`; không chứa mã nghiệp vụ và **không** chứa kiểm tra phụ thuộc cụ thể nào (không gói Npgsql, không gói health check DB/Redis), vì mọi gói của ServiceDefaults đi vào cả image `bff`.
- Hạ tầng health check của ServiceDefaults: đăng ký `AddHealthChecks()` với một kiểm tra "tiến trình còn sống" gắn thẻ `live`; `MapDefaultEndpoints` map `/health/live` (chỉ kiểm tra thẻ `live`) và `/health/ready` (mọi kiểm tra gắn thẻ `ready`) ở **mọi môi trường** (khác template Aspire mặc định chỉ map ở Development), `AllowAnonymous`, không rate limiting, thân phản hồi chỉ là chuỗi trạng thái (`Healthy`/`Degraded`/`Unhealthy`), không có chi tiết từng kiểm tra.
- Kiểm tra thẻ `ready` do host đăng ký: host Api — PostgreSQL và Redis (phương thức đăng ký trong `BaseAuth.BuildingBlocks.Infrastructure`, gọi từ `AddBuildingBlocks`), migration chờ áp dụng (`csdl.md` CSDL-22), phụ thuộc riêng của module (kho đối tượng S3, ClamAV, SMTP — trong `Add<TenModule>Module`); host Bff — Redis (kho ticket, khóa Data Protection), đăng ký trong `Program.cs` của Bff bằng gói không kéo theo `Npgsql*`/`Microsoft.EntityFrameworkCore*` (KTB-AT-27).
*Kiểm chứng:* integration test của Api ở `ASPNETCORE_ENVIRONMENT=Production`: `/health/live` và `/health/ready` trả `200`; dừng container PostgreSQL → `/health/ready` trả `503`, `/health/live` vẫn `200`; thân phản hồi không chứa tên kiểm tra hay thông điệp exception; integration test của Bff ở `Production`: `/health/ready` trả `503` khi dừng Redis; KTB-AT-28 (ServiceDefaults không tham chiếu `BaseAuth.Modules.*`, `BaseAuth.BuildingBlocks.*`, không có `PackageReference` tên chứa `Npgsql`, `EntityFrameworkCore`, `HealthChecks.NpgSql`, `HealthChecks.Redis`).

**KTB-BFF-04 (BẮT BUỘC) — Triển khai.** Hai image `api` và `bff` (DT-TK-02). `deploy/bff.dockerfile` build frontend (Node 24) và host Bff, chép kết quả build Angular vào `wwwroot` của Bff. Không có image riêng cho frontend.
- Image runtime của cả hai là `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` (ghim thêm digest `@sha256:…` trong Dockerfile). Chọn biến thể `-extra` (có ICU và tzdata) thay vì `10.0-noble-chiseled`: thư thông báo và tệp xuất hiển thị thời điểm theo giờ `Asia/Ho_Chi_Minh` và định dạng văn hóa `vi`, cần tzdata và ICU; biến thể không `-extra` chạy ở chế độ globalization bất biến và không có tzdata.
- Image chạy bằng người dùng không phải root (người dùng `app` có sẵn của image chiseled).
- Image chiseled không có shell, `curl`, `wget`: Dockerfile **không** khai báo `HEALTHCHECK`; giám sát sức khỏe đi qua HTTP tới `/health/live`, `/health/ready` từ bên ngoài container (proxy hoặc hệ thống giám sát của đơn vị triển khai; bước kiểm tra của job CI chạy compose). Lý do không thêm công cụ thăm dò vào image: Docker Compose không tự khởi động lại container `unhealthy`, nên `HEALTHCHECK` không thêm khả năng phục hồi nào, trong khi thêm tệp thực thi làm tăng bề mặt tấn công và phải đánh giá giấy phép theo ADR-0007.
*Kiểm chứng:* job CI build image: dòng `FROM` của giai đoạn runtime trong `deploy/api.dockerfile`, `deploy/bff.dockerfile` khớp regex `^FROM mcr\.microsoft\.com/dotnet/aspnet:10\.0-noble-chiseled-extra@sha256:[0-9a-f]{64}( AS .+)?$`; không có dòng `HEALTHCHECK`; `docker inspect` cho thấy `User` khác `root`/`0`; image `bff` chứa `wwwroot/index.html`; trong image `bff` không có tệp `Microsoft.EntityFrameworkCore*.dll`, `Npgsql*.dll` (KTB-AT-27).

## 13. Tác vụ nền

**KTB-TV-01 (BẮT BUỘC) — Vị trí và hình dạng job.** Job của module M là lớp `<Slice>Job` (DT-KHAC-05) trong `M.Infrastructure/Jobs/`, triển khai `IJob` của Quartz.NET, khai báo hằng `MaTacVu` và lịch chạy mặc định. Thân job chỉ: tạo scope, gửi `<Slice>Command` của M qua `ISender`, ghi log kết quả. Logic nằm trong handler của slice. Job được đăng ký trong `Add<TenModule>Module` qua phương thức dùng chung của Building Blocks; module TacVuNen cấu hình scheduler Quartz (job store PostgreSQL schema `tac_vu_nen`, cluster), ghi `LanChay` qua listener Quartz và cung cấp API xem/chạy ngay.
Ngoại lệ có tên: ba tác vụ dọn bảng kỹ thuật của KTB-TV-03 nằm trong `BaseAuth.BuildingBlocks.Infrastructure/Jobs/`, không có hằng `MaTacVu` (một lớp được đăng ký một lần cho mỗi module với mã khác nhau) và thao tác trực tiếp trên `DbContext` của module thay vì gửi command (không có slice nghiệp vụ nào sở hữu bảng kỹ thuật).
*Kiểm chứng:* test reflection — mọi kiểu triển khai `Quartz.IJob` nằm trong `*.Infrastructure`, namespace kết thúc bằng `.Jobs`; kiểu thuộc `*.Modules.*` có hằng `MaTacVu` đúng DT-KHAC-05; tập kiểu `IJob` trong `BaseAuth.BuildingBlocks.Infrastructure` bằng đúng ba kiểu của KTB-TV-03; integration test `ChayNgay` một job mẫu tạo bản ghi `tac_vu_nen.lan_chay` với kết quả `ThanhCong`.

**KTB-TV-02 (BẮT BUỘC) — Chủ thể của job.** Job chạy với chủ thể `LoaiChuThe.HeThong` (khi chạy theo lịch) hoặc chủ thể đã gọi `ChayNgay`; `IChuTheHienTai` trong scope của job trả đúng chủ thể đó để cột kiểm toán và nhật ký ghi đúng người thực hiện.
Phạm vi dữ liệu trong scope của job là toàn hệ thống bất kể chủ thể ghi nhận (KTB-GT-04).
*Kiểm chứng:* integration test: job chạy theo lịch ghi `tao_boi_id`/`loai_chu_the` của hệ thống; `ChayNgay` bởi người dùng A ghi chủ thể A trong `lan_chay`.

**KTB-TV-03 (BẮT BUỘC) — Tác vụ dọn bảng kỹ thuật của mọi module.** Mỗi module đã đăng ký (8 module hệ thống và mọi module nghiệp vụ) có đúng ba tác vụ dưới đây, do `Add<TenModule>Module` đăng ký qua phương thức dùng chung của Building Blocks; thời hạn giữ theo `csdl.md` CSDL-20 và `api.md` API-13 mục 7. Tên lớp và mã tác vụ chờ mục 16 dòng 19 (đề xuất: lớp `DonDepOutboxJob`, `DonDepInboxJob`, `DonDepIdempotencyKeyJob`; mã `<TenModule>.DonDepOutbox`, `<TenModule>.DonDepInbox`, `<TenModule>.DonDepIdempotencyKey` theo DT-KHAC-05).

| Tác vụ | Xóa vật lý | Không bao giờ xóa |
|---|---|---|
| Dọn outbox | Bản ghi outbox đã xử lý xong quá 7 ngày | Bản ghi chưa xử lý xong, kể cả bản ghi đã vượt ngưỡng thử lại (KTB-OB-03 bước 3) |
| Dọn inbox | Bản ghi inbox quá 7 ngày | — |
| Dọn idempotency | Bản ghi idempotency (mọi trạng thái) có `thoi_diem_tao` quá 24 giờ | — |

- Chạy theo lịch mặc định mỗi giờ (lịch chạy là dữ liệu của TacVuNen, đổi được lúc chạy); xóa theo lô tối đa 1 000 dòng một giao dịch (`csdl.md` CSDL-24) bằng `ExecuteDelete`, kèm bản ghi kiểm toán tổng hợp trong cùng giao dịch theo `nhat-ky.md` NK-07 mục 4.
- Chủ thể `LoaiChuThe.HeThong` (KTB-TV-02); mốc thời gian lấy từ `TimeProvider`.
*Kiểm chứng:* integration test với `FakeTimeProvider` cho từng tác vụ trên một module mẫu: bản ghi outbox xử lý xong 7 ngày 1 giây bị xóa, 6 ngày 23 giờ 59 phút còn, bản ghi vượt ngưỡng thử lại 30 ngày còn; inbox tương tự; idempotency 24 giờ 1 giây bị xóa, 23 giờ 59 phút còn (`csdl.md` CSDL-20); integration test khởi động host: Quartz có đúng 3 × (số `IModule`) tác vụ dọn bảng kỹ thuật với mã đúng mẫu.

## 14. Test kiến trúc

**KTB-TEST-01 (BẮT BUỘC) — Công cụ và vị trí.** Test kiến trúc nằm trong `src/backend/tests/BaseAuth.ArchitectureTests/`, dùng: ArchUnitNET (Apache-2.0) cho luật phụ thuộc giữa kiểu và lời gọi phương thức; đọc `.slnx`/`.csproj` bằng `System.Xml.Linq` cho luật tham chiếu project và gói; reflection cho luật hình dạng kiểu; Roslyn (`Microsoft.CodeAnalysis.CSharp`) cho luật cú pháp (KTB-AT-23). Luật cấm API dùng `Microsoft.CodeAnalysis.BannedApiAnalyzers` (MIT) với `src/backend/BannedSymbols.txt`. Chọn ArchUnitNET thay NetArchTest vì cần luật về lời gọi phương thức và luật "slice không phụ thuộc slice" theo mẫu namespace.
*Kiểm chứng:* CI chạy `dotnet test` cho `BaseAuth.ArchitectureTests` ở mỗi PR; thất bại chặn merge.

**KTB-TEST-02 (BẮT BUỘC) — Danh sách luật kiến trúc.** Trong bảng, M, N là hai module khác nhau bất kỳ; "phụ thuộc" là phụ thuộc kiểu (kế thừa, trường, tham số, kiểu trả về, biến cục bộ, attribute, lời gọi).

| Mã | Luật | Cách kiểm |
|---|---|---|
| KTB-AT-01 | `M.Domain` chỉ có `ProjectReference` tới `BaseAuth.BuildingBlocks.Domain` | Đọc `.csproj` |
| KTB-AT-02 | `M.Contracts` chỉ có `ProjectReference` tới `BaseAuth.BuildingBlocks.Contracts` | Đọc `.csproj` |
| KTB-AT-03 | `M.Application` chỉ có `ProjectReference` tới `M.Domain`, `M.Contracts`, `BaseAuth.BuildingBlocks.{Domain,Contracts,Application,Api}`, `N.Contracts` | Đọc `.csproj` |
| KTB-AT-04 | `M.Infrastructure` chỉ có `ProjectReference` tới `M.Domain`, `M.Contracts`, `M.Application`, `BaseAuth.BuildingBlocks.*`, `N.Contracts` | Đọc `.csproj` |
| KTB-AT-05 | Chỉ host `BaseAuth.Api` (`<TenDuAn>.Api`) và project test được tham chiếu `*.Infrastructure` của module; không project nguồn nào tham chiếu `N.Domain`, `N.Application`, `N.Infrastructure` từ module M | Đọc `.csproj` |
| KTB-AT-06 | Không kiểu nào trong assembly của module M phụ thuộc kiểu trong namespace `*.Modules.N.Domain`, `*.Modules.N.Application`, `*.Modules.N.Infrastructure` | ArchUnitNET |
| KTB-AT-07 | `BaseAuth.BuildingBlocks.*` tuân ma trận KTB-BB-02 và không phụ thuộc namespace `*.Modules.*` | Đọc `.csproj` + ArchUnitNET |
| KTB-AT-08 | Assembly `*.Domain` (trừ ngoại lệ DinhDanh/Identity ở KTB-TANG-03) không phụ thuộc namespace `Microsoft.*`, `Mediator`, `FluentValidation`, `Npgsql`, `OpenIddict`, `Quartz`, `Riok.Mapperly`, và không phụ thuộc kiểu BCL `System.TimeProvider` (KTB-DOM-03 — kiểu này thuộc `System.*` nên phải liệt kê đích danh); không có `PackageReference` ngoài ngoại lệ; gói của từng building block thuộc cột "Gói được tham chiếu" ở KTB-BB-01 (`BaseAuth.BuildingBlocks.Application` không có `Microsoft.EntityFrameworkCore*`) | ArchUnitNET + đọc `.csproj` |
| KTB-AT-09 | Trong `*.Application`, chỉ kiểu có tên kết thúc `Endpoint` hoặc `Request`, và kiểu mang `[CompilerGenerated]` lồng (trực tiếp hoặc gián tiếp) trong một kiểu như vậy (closure `<>c`, `<>c__DisplayClass…` của lambda endpoint), được phụ thuộc namespace `Microsoft.AspNetCore` và `Asp.Versioning`; kiểu `[CompilerGenerated]` lồng trong kiểu khác không được miễn | ArchUnitNET |
| KTB-AT-10 | Mỗi assembly `*.Modules.<M>.Infrastructure` có đúng một kiểu kế thừa `Microsoft.EntityFrameworkCore.DbContext`, tên `<M>DbContext`, triển khai `I<M>DbContext` khai báo trong `*.Modules.<M>.Application`; không assembly nào khác (trừ test) có kiểu kế thừa `DbContext` | Reflection |
| KTB-AT-11 | Mọi entity type trong model của `<M>DbContext` có kiểu CLR thuộc assembly của module M, của `BaseAuth.BuildingBlocks.Infrastructure` (outbox, inbox, idempotency) hoặc của thư viện được miễn ở từ điển mục 7 | Duyệt `IModel` |
| KTB-AT-12 | Thuộc tính public của kiểu kế thừa `Entity<>` hoặc triển khai `IAggregateRoot` không có setter `public` (chỉ `private`, `protected`, `init`); thuộc tính kiểu collection có kiểu khai báo `IReadOnlyCollection<T>` hoặc `IReadOnlyList<T>`. Miễn đúng một tập: thuộc tính có `DeclaringType` là `Microsoft.AspNetCore.Identity.IdentityUser<>` trên kiểu `TaiKhoan` (KTB-DOM-04); tính duy nhất của ngoại lệ do KTB-AT-40 kiểm | Reflection |
| KTB-AT-13 | Sau khi chạy mọi migration trên Testcontainers: không khóa ngoại nào (`pg_constraint`, `contype = 'f'`) có bảng nguồn và bảng đích khác schema; không bảng nào của ứng dụng trong schema `public` | Integration test đọc `pg_catalog` |
| KTB-AT-14 | Kiểu kế thừa `IntegrationEvent`: nằm trong assembly `*.Contracts`, `sealed`, là record, mọi thuộc tính `init`-only, kiểu thuộc tính thuộc tập cho phép ở KTB-GT-06 | Reflection |
| KTB-AT-15 | Kiểu trong namespace `*.Application.Features.<S1>` không phụ thuộc kiểu trong namespace `*.Application.Features.<S2>`, S1 ≠ S2 | ArchUnitNET (slice rule theo mẫu namespace) |
| KTB-AT-16 | Mỗi `<S>Command`/`<S>Query` có đúng một `<S>Handler` cùng namespace; `TResponse` là `Result` hoặc `Result<T>`; command/query có thuộc tính public thì có đúng một `<S>Validator` cùng namespace; mọi kiểu `*Handler`, `*Command`, `*Query`, `*Validator` là `sealed`; mọi kiểu `<S>Endpoint` là `static class` có đúng một phương thức public tên `Map<S>Endpoint` (`api.md` API-01) | Reflection |
| KTB-AT-17 | Kiểu triển khai handler (command, query, domain event, integration event) không phụ thuộc `Mediator.IMediator`, `Mediator.ISender`, `Mediator.IPublisher` | ArchUnitNET |
| KTB-AT-18 | Mọi interface tên `I<M>Api` trong `*.Contracts`: phương thức có tên bắt đầu bằng `Lay`, `LayDanhSach`, `Co`, `La`, `Da`; trả `Task<T>`/`ValueTask<T>`; `T` và mọi kiểu tham số thuộc `*.Contracts` của cùng module, `BaseAuth.BuildingBlocks.Contracts` hoặc `System.*`; không trả `IQueryable<>`, không nhận `Expression<>`; tham số cuối là `CancellationToken` | Reflection |
| KTB-AT-19 | Kiểu cài đặt `I<M>Api` tên `<M>Api`, nằm trong `*.Modules.<M>.Application` | Reflection |
| KTB-AT-20 | Kiểu kế thừa `DomainEvent` chỉ nằm trong assembly `*.Domain`; kiểu triển khai handler domain event nằm trong `*.Application` của cùng module với kiểu event mà nó xử lý | Reflection |
| KTB-AT-21 | Handler domain event không phụ thuộc `System.Net.Http.HttpClient`, namespace `System.Net`, kiểu trong assembly `*.Infrastructure` | ArchUnitNET |
| KTB-AT-22 | Constructor/phương thức tạo của `Error` chỉ được gọi từ kiểu có tên kết thúc `Errors` và từ `BaseAuth.BuildingBlocks.*` | ArchUnitNET (luật lời gọi) |
| KTB-AT-23 | Kiểu có tên kết thúc `Handler` không chứa khối `catch` | Roslyn duyệt cây cú pháp |
| KTB-AT-24 | Chỉ `BaseAuth.Api` (`<TenDuAn>.Api`) có `PackageReference` tới `Mediator.SourceGenerator` | Đọc `.csproj` |
| KTB-AT-25 | Không gói nào trong danh sách cấm KTB-PT-02 mục 3 (`MediatR`, `AutoMapper`, `MassTransit` ≥ 9, `FluentAssertions` ≥ 8, `Duende.*`, `Hangfire*`, `QuestPDF`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite`) xuất hiện trong `Directory.Packages.props` hay `.csproj`; mọi `PackageReference` không ghi `Version` (CPM) | Đọc tệp |
| KTB-AT-26 | Mọi lớp `<S>Endpoint` trong assembly `*.Application` có route tương ứng trong `EndpointDataSource` của host (tên endpoint = `<S>`) | Integration test |
| KTB-AT-27 | `BaseAuth.Bff` chỉ có `ProjectReference` tới `BaseAuth.ServiceDefaults`, `BaseAuth.BuildingBlocks.Api` (và qua đó `BuildingBlocks.Application`, `Domain`, `Contracts`); đồ thị gói **đã giải** — mục `targets` của `obj/project.assets.json` sau `dotnet restore` của `BaseAuth.Bff`, gồm cả gói bắc cầu — không chứa gói có tên bắt đầu bằng `Microsoft.EntityFrameworkCore`, `Npgsql`, `OpenIddict`, `Quartz`, `Duende`; thư mục publish của Bff (job CI build image) không chứa tệp `Microsoft.EntityFrameworkCore*.dll`, `Npgsql*.dll` | Đọc `.csproj` + đọc `project.assets.json` + bước CI kiểm thư mục publish |
| KTB-AT-28 | `BaseAuth.ServiceDefaults` không có `ProjectReference` và không có `PackageReference` tên chứa `Npgsql`, `EntityFrameworkCore`, `HealthChecks.NpgSql`, `HealthChecks.Redis`; `BaseAuth.AppHost` không được project nào tham chiếu ngoài `BaseAuth.AppHost.UnitTests` | Đọc `.csproj` |
| KTB-AT-29 | Assembly `*.Domain`, `*.Application` không phụ thuộc `System.Security.Claims.ClaimsPrincipal`, `Microsoft.AspNetCore.Http.HttpContext`, `Microsoft.AspNetCore.Http.IHttpContextAccessor` (DT-TRON-07) | ArchUnitNET |
| KTB-AT-30 | Cấm `DateTime.Now`, `DateTime.UtcNow`, `DateTime.Today`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow` (dùng `TimeProvider`), `System.Guid.NewGuid()` và `System.Guid.CreateVersion7()` bản không tham số (dùng `Guid.CreateVersion7(thoiDiem)`, `csdl.md` CSDL-04, ADR-0021 QĐ 2) trong mọi project nguồn; không áp dụng cho project test | BannedApiAnalyzers |
| KTB-AT-31 | Cấm `System.Transactions.TransactionScope`, `System.Console.Write`, `System.Console.WriteLine`, `System.Diagnostics.Debug.WriteLine`, `Newtonsoft.Json.*` trong mọi project nguồn | BannedApiAnalyzers |
| KTB-AT-32 | Cấm `Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.ExecuteSqlRaw*` và `FromSqlRaw` (chỉ cho phép `ExecuteSql`/`FromSql` với chuỗi nội suy được tham số hóa) | BannedApiAnalyzers |
| KTB-AT-33 | Kiểu triển khai `Quartz.IJob` chỉ nằm trong assembly `*.Infrastructure`, namespace kết thúc `.Jobs` | Reflection |
| KTB-AT-34 | Mọi `DbSet<T>` trong `I<M>DbContext` có `T` triển khai `IAggregateRoot` (`TaiKhoan` đạt nhờ KTB-DOM-04, không cần miễn) | Reflection |
| KTB-AT-35 | Không kiểu nào trong mã nguồn có `[assembly: InternalsVisibleTo]` trỏ tới assembly không phải test của cùng project | Reflection trên attribute assembly |
| KTB-AT-36 | Kiểu có tên kết thúc `Endpoint` hoặc `Handler` không gọi `TypedResults.Problem`, `Results.Problem`, `TypedResults.StatusCode`, `TypedResults.ValidationProblem` (mọi lỗi đi qua `ToHttpResult`, KTB-LOI-03) | ArchUnitNET (luật lời gọi) |
| KTB-AT-37 | Trong mã nguồn của project `*.Modules.<M>.*`, đối số chuỗi (literal, chuỗi nội suy, hằng) của `FromSql`, `FromSqlInterpolated`, `SqlQuery`, `ExecuteSql`, `ExecuteSqlAsync`, `ExecuteSqlInterpolated*`, `MigrationBuilder.Sql` không chứa tên schema của module N ≠ M ở dạng `<schema_n>.` hoặc `"<schema_n>".` (không phân biệt hoa thường); tập schema lấy từ tập M (từ điển mục 9.1) (KTB-GT-02) | Roslyn duyệt cây cú pháp |
| KTB-AT-38 | `PackageReference` của `*.Modules.<M>.Application` chỉ thuộc {`Microsoft.EntityFrameworkCore`, `Riok.Mapperly`}; gói `Npgsql*`, `OpenIddict*`, `Quartz*`, `Microsoft.AspNetCore.Identity*`, `Yarp*` không xuất hiện trong `.csproj` của bất kỳ `*.Application` nào; trong `*.Modules.<M>.Infrastructure`, `OpenIddict*` và `Microsoft.AspNetCore.Identity*` chỉ ở DinhDanh, `Quartz*` chỉ ở TacVuNen (ngoài `BaseAuth.BuildingBlocks.Infrastructure`) (ADR-BE-06, DT-TRON-04) | Đọc `.csproj` |
| KTB-AT-39 | Assembly `*.Domain` không phụ thuộc `Microsoft.AspNetCore.Http.StatusCodes`, `System.Net.HttpStatusCode`; `Error` và enum loại lỗi miền không có thành viên kiểu số mang mã HTTP (không thuộc tính/trường tên chứa token `Http` hay `Status`) (KTB-LOI-01) | ArchUnitNET + reflection |
| KTB-AT-40 | Tập kiểu kế thừa `Microsoft.AspNetCore.Identity.IdentityUser<>` trong mọi assembly không phải test bằng đúng {`BaseAuth.Modules.DinhDanh.Domain.TaiKhoan`}; `TaiKhoan` triển khai `IAggregateRoot` và mọi giao diện đánh dấu cột kiểm toán, xóa mềm; thuộc tính do `TaiKhoan` tự khai báo không có setter public (KTB-DOM-04) | Reflection |
| KTB-AT-41 | Lời gọi setter của thuộc tính có `DeclaringType` là `IdentityUser<>` chỉ xuất phát từ `TaiKhoan` hoặc từ kiểu thuộc assembly `BaseAuth.Modules.DinhDanh.Infrastructure` (KTB-DOM-04) | ArchUnitNET (luật lời gọi) |
| KTB-AT-42 | Kiểu trong `BaseAuth.BuildingBlocks.Infrastructure`, `BaseAuth.BuildingBlocks.Application`, `BaseAuth.BuildingBlocks.Api` không phụ thuộc lớp nền `Entity<>`, `AggregateRoot<>` (nhận diện qua `IAggregateRoot` và giao diện đánh dấu, KTB-BB-01) | ArchUnitNET |
| KTB-AT-43 | Lớp hằng route ẩn danh của luồng tương tác và lớp hằng tên cookie tương tác của Identity trong `BaseAuth.Bff` có tập giá trị bằng nguyên văn tập giá trị của hai lớp hằng tương ứng của DinhDanh (KTB-BFF-01, KTB-HOST-03); project test tham chiếu cả hai assembly | Reflection |
| KTB-AT-44 | Thư mục/namespace `Endpoints` chỉ có trong `BaseAuth.Modules.DinhDanh.Infrastructure` và `BaseAuth.Modules.ThongBao.Infrastructure`; tập kiểu kế thừa `Microsoft.AspNetCore.SignalR.Hub`/`Hub<>` bằng đúng {`ThongBaoHub`}; kiểu trong namespace `*.Infrastructure.Endpoints` không phụ thuộc kiểu kế thừa `DbContext`, không phụ thuộc `*.Contracts` của module khác (KTB-TANG-05) | Duyệt thư mục + reflection + ArchUnitNET |

*Kiểm chứng:* mỗi dòng là một test riêng tên `<MaLuat bỏ dấu gạch>`-tương ứng theo DT-NET-07 (ví dụ lớp `ThamChieuProjectTests`, phương thức `Domain_KhiThamChieuProjectKhac_ThatBai`), thông báo lỗi nêu mã luật, kiểu/project vi phạm và phụ thuộc gây lỗi.

**KTB-TEST-03 (BẮT BUỘC) — Phân loại test.**

| Loại | Project | Phạm vi | Công cụ |
|---|---|---|---|
| Unit | `BaseAuth.Modules.<M>.UnitTests`, `BaseAuth.BuildingBlocks.<Tang>.UnitTests` | Domain, validator, handler có phụ thuộc thuần (không DB) | xUnit v3, NSubstitute, Shouldly, Bogus |
| Kiến trúc | `BaseAuth.ArchitectureTests` | Mục 14, `dat-ten.md` mục 15, test từ điển | xUnit v3, ArchUnitNET, Roslyn |
| Integration | `BaseAuth.Api.IntegrationTests` | Toàn bộ host Api qua HTTP (`WebApplicationFactory`), PostgreSQL/Redis/MinIO thật bằng Testcontainers, dọn dữ liệu bằng Respawn, dịch vụ ngoài giả bằng WireMock.Net; snapshot bằng Verify | xUnit v3, Testcontainers, Respawn, WireMock.Net, Verify |
| Integration BFF | `BaseAuth.Bff.IntegrationTests` | Host Bff với Api giả (WireMock.Net) và Redis Testcontainers | như trên |
| Mô hình tài nguyên AppHost | `BaseAuth.AppHost.UnitTests` | Tập tài nguyên và quan hệ tham chiếu của AppHost (KTB-BFF-02), không khởi động container | xUnit v3, `Aspire.Hosting.Testing` |

Test của từng module ở mức integration đặt trong `BaseAuth.Api.IntegrationTests` (đi qua toàn bộ pipeline: xác thực, phân quyền, validator, ProblemDetails, outbox), không tạo project `IntegrationTests` riêng cho module.
*Kiểm chứng:* test duyệt `.slnx`: mọi project test thuộc một trong các mẫu tên ở cột "Project".

**KTB-TEST-04 (BẮT BUỘC) — DB trong test.** Test cần DB dùng PostgreSQL thật (Testcontainers, cùng phiên bản chính với production); cấm provider InMemory và SQLite của EF Core (KTB-PT-02).
*Kiểm chứng:* KTB-AT-25.

## 15. Thêm module nghiệp vụ mới cho dự án

Áp dụng cho dự án tạo từ template (`<TenDuAn>`), ví dụ module `HoSoVuViec` của dự án `QuanLyHoSo` (tên minh họa, phải có trong từ điển dự án). Mỗi bước có tiêu chí hoàn thành; bước sau chỉ bắt đầu khi bước trước đạt.

1. **Đăng ký thuật ngữ.** Thêm module vào bảng `## Module của dự án` và các khái niệm, động từ cần dùng vào `## Thuật ngữ` của `docs/rules/tu-dien-thuat-ngu-du-an.md` (từ điển mục 6 bước 7), trong commit riêng đứng trước. *Hoàn thành khi:* test từ điển xanh.
2. **Tạo 4 project** dưới `src/backend/Modules/<TenModule>/`: `<TenDuAn>.Modules.<TenModule>.Domain`, `.Contracts`, `.Application`, `.Infrastructure`; thêm vào `<TenDuAn>.slnx`; đặt `ProjectReference` đúng ma trận KTB-TANG-02 (Application → Domain, Contracts, `BaseAuth.BuildingBlocks.{Domain,Contracts,Application,Api}`; Infrastructure → Application, `BaseAuth.BuildingBlocks.Infrastructure`). Không thêm `Version` vào `PackageReference`. *Hoàn thành khi:* `dotnet build` xanh và `BaseAuth.ArchitectureTests` (bản của dự án) xanh.
3. **Contracts.** Tạo `<TenModule>QuyenHan` với permission code của module (DT-QH-02); nếu module khác cần đọc dữ liệu, tạo `I<TenModule>Api` (KTB-GT-04); integration event nếu có (KTB-GT-06).
4. **Domain.** Tạo aggregate root, entity, value object, Id kiểu mạnh, enum, domain event, `<KhaiNiem>Errors` ở thư mục gốc project. Viết unit test cho mọi phương thức thay đổi trạng thái trong `<TenDuAn>.Modules.<TenModule>.UnitTests`.
5. **Application.** Tạo `I<TenModule>DbContext` (chỉ `DbSet` của aggregate root); tạo từng slice trong `Features/<Slice>/` đủ thành phần KTB-SLICE-01; DTO và `<KhaiNiem>Mapper` dùng chung ở gốc project; cài đặt `<TenModule>Api` nếu có.
6. **Infrastructure.** Tạo `Persistence/<TenModule>DbContext.cs` kế thừa lớp nền (schema `<module_snake>`), `Persistence/Configurations/<KhaiNiem>Configuration.cs` cho từng entity; tạo migration đầu tiên tên `KhoiTao` (`dotnet ef migrations add KhoiTao --project <Infrastructure> --startup-project <Host Api> --output-dir Persistence/Migrations`); tạo `<TenModule>Module` (IModule) và `<TenModule>ModuleExtensions` với `Add<TenModule>Module`, `Map<TenModule>Endpoints` (gọi tường minh `Map<Slice>Endpoint` của từng slice, KTB-HOST-01); job (nếu có) trong `Jobs/`. *Hoàn thành khi:* `dotnet ef migrations script` của migration `KhoiTao` chỉ chứa đối tượng trong schema `<module_snake>`.
7. **Đăng ký vào host.** Thêm `ProjectReference` từ `<TenDuAn>.Api` tới `.Infrastructure` của module; thêm `builder.Add<TenModule>Module();` sau 8 module hệ thống và `api.Map<TenModule>Endpoints();` trong `Program.cs`; thêm section `Modules:<TenModule>` vào `appsettings.json` nếu module có `Options`.
8. **Quyền DB và triển khai.** Bổ sung schema mới vào script cấp quyền tài khoản runtime trong `deploy/postgres/` (KTB-DL-06, `csdl.md` CSDL-26); bổ sung bundle migration của `DbContext` mới vào `release.yml` (KTB-DL-05).
9. **Seed quyền hạn và menu.** Permission code được đồng bộ tự động khi khởi động (PhanQuyen duyệt mọi `IModule` trong DI và đọc hằng từ kiểu lớp hằng quyền hạn mà `IModule` trả về — KTB-HOST-01; vì vậy `<TenModule>Module` của module mới phải trả đúng kiểu `<TenModule>QuyenHan`); thêm mục menu của module vào seed của PhanQuyen theo hướng dẫn của module PhanQuyen; thêm khóa i18n `quyenHan.*` (sinh tự động) và các khóa họ A1 của module.
10. **Test.** Integration test trong `<TenDuAn>.Api.IntegrationTests` cho mỗi endpoint theo DoD-UC (`lo-trinh.md` mục 1.5): thành công, 401, 400 (validator), 403 (thiếu quyền), 404/409/422 theo lỗi miền của slice, 412/428 với `PUT`/`DELETE` (`api.md` API-15), lặp `Idempotency-Key` với slice thuộc `api.md` API-13, phạm vi dữ liệu (nếu dữ liệu gắn đơn vị).
11. **Frontend.** Thêm feature theo `kien-truc-frontend.md` mục 13.
12. **Kiểm chứng cuối.** CI xanh toàn bộ: build, test kiến trúc, test từ điển, unit, integration, lint frontend, e2e của module.

## 16. Phụ thuộc vào bổ sung từ điển và `dat-ten.md`

Các mục dưới đây là điều kiện để viết mã ở giai đoạn 2–3. Tài liệu này **không** tự đặt các tên đó; agent quản lý chuyển cho chủ từ điển/`dat-ten.md` xử lý theo từ điển mục 6 trước khi gói việc tương ứng bắt đầu.

| # | Cần bổ sung | Dùng ở | Đề xuất |
|---|---|---|---|
| 1 | Tên bảng và cột outbox, inbox (mỗi schema module), gồm các cột mới của KTB-OB-02: thời điểm được thử lại tiếp theo, thời điểm hết hạn thuê, mã lần thuê (âm tiết `Thue` chưa có trong từ điển; "thuê" ở đây là thuật ngữ kỹ thuật lease — cân nhắc thêm `Lease` vào danh sách trắng nhóm "Hạ tầng/dữ liệu kỹ thuật") | KTB-OB-02, KTB-OB-03, KTB-OB-04 | Dòng từ điển "Module sở hữu" = `BuildingBlocks`, bảng `<schema>.outbox`, `<schema>.inbox`; ngoại lệ mục 7 cho phép cùng tên bảng ở mọi schema module |
| 2 | Bảng lưu `Idempotency-Key` và phản hồi đã trả (mỗi schema module, ghi cùng giao dịch command; hành vi ở `api.md` API-13, cấu trúc bảng ở `csdl.md` CSDL-20) | KTB-BB-01, KTB-HOST-02 bước 10 | Dòng từ điển cho bảng `<schema>.idempotency_key`; ngoại lệ mục 7 cho phép cùng tên bảng ở mọi schema module |
| 3 | Tên enum **loại lỗi miền** trong `BaseAuth.BuildingBlocks.Domain` và năm thành viên của nó (không tìm thấy, xung đột trạng thái, vi phạm quy tắc nghiệp vụ, ngoài phạm vi dữ liệu, request không hợp lệ), tên thuộc tính tương ứng của `Error`. Không khai báo mã HTTP trong Domain (KTB-LOI-01, KTB-AT-39) | KTB-LOI-01, KTB-LOI-03 | Enum `LoaiLoi` (âm tiết `Loi` cần cụm mới ở từ điển mục 5) với thành viên `KhongTimThay`, `XungDot`, `ViPhamQuyTac`, `NgoaiPhamViDuLieu`, `KhongHopLe` (các token `Khong`, `TimThay`, `XungDot`, `ViPham`, `HopLe` đã có ở mục 3.12; `QuyTac`, `Ngoai` cần dòng mới); thuộc tính `Error.Loai` |
| 4 | Mẫu tên handler domain event và handler integration event (bảng 6.3 của `dat-ten.md` chỉ cho phép `<Slice>Handler` cùng namespace với command/query) | KTB-OB-05, KTB-DE-01 | `<TenEvent>Handler` đặt trong `Features/<Slice>/`, test bảng 6.3 miễn kiểu triển khai interface handler event |
| 5 | Mẫu `I<TenModule>Api`/`<TenModule>Api` vào bảng 6.3 của `dat-ten.md` | KTB-GT-04 | Như KTB-GT-04 |
| 6 | Tên ba port ở KTB-GT-08 và tên abstraction outbox, phương thức đưa event vào outbox (động từ: `Gui` hiện chỉ định nghĩa cho thông điệp) | KTB-GT-08, KTB-OB-01 | Port hậu tố `Provider`/`Service`; mở rộng định nghĩa `Gui` cho integration event |
| 7 | Từ `Behavior` vào danh sách trắng (lớp triển khai `IPipelineBehavior<,>` phải kết thúc bằng `Behavior` theo DT-TRON-06) | KTB-BB-01 | Thêm `Behavior` vào nhóm "Hậu tố/tiền tố vai trò .NET" |
| 8 | Tên thành viên của giao diện `IAggregateRoot` (và lớp nền `AggregateRoot` triển khai nó) để ghi nhận và lấy/xóa danh sách domain event (`Xoa` hiện định nghĩa là xóa mềm) | KTB-DE-02, KTB-DOM-04 | `TaoDomainEvent(...)`, `DanhSachDomainEvent`, mở rộng định nghĩa `Xoa` cho danh sách trong bộ nhớ |
| 9 | Regex DT-NET-01 không khớp ví dụ `BaseAuth.Modules.PhanQuyen.UnitTests` của chính bảng DT-NET-01 | KTB-TEST-03 | Sửa regex cho phép `Modules.<M>.(UnitTests)` không có tầng |
| 10 | Tổ chức thư mục trong project test (DT-NET-03 chỉ cho thư mục kỹ thuật và slice) | KTB-TEST-03 | Cho phép thư mục `Modules/<TenModule>/` trong `*.IntegrationTests` |
| 11 | Khóa cấu hình cấp 1 cho host Bff (OIDC client, Redis instance) — DT-KHAC-06 chỉ cho `Modules`, `BuildingBlocks`… | KTB-BFF-01 | Thêm khóa cấp 1 `Bff` |
| 12 | Tên port kho idempotency, bốn phương thức của nó (giữ chỗ, thay giữ chỗ bỏ dở, hoàn tất, xóa giữ chỗ), lớp cài đặt, endpoint filter, middleware đệm thân request, tên cờ "đang trong idempotency" của scope; tên các cột trạng thái của bảng idempotency | KTB-IDEM-01, KTB-BB-01 | Port `IIdempotencyKeyStore` (mọi token đã có trong danh sách trắng); filter `IdempotencyKeyFilter`; middleware `IdempotencyKeyBufferingMiddleware` (cần `Buffering`) hoặc tên khác chỉ gồm token đã có |
| 13 | Tên phương thức mở rộng gắn metadata idempotency và metadata "phản hồi chứa bí mật" lên endpoint; tiền tố `With` (quy ước `IEndpointConventionBuilder` của ASP.NET Core) chưa có trong danh sách trắng và chưa là ngoại lệ (b) của DT-TRON-03 | KTB-SLICE-05 | Thêm `With` vào danh sách trắng và ngoại lệ DT-TRON-03 (b) (trùng đề xuất `kien-truc-frontend.md` mục 14 dòng 3); `WithIdempotencyKey()`, `WithSecretResponse()` hoặc tên khác |
| 14 | Đăng ký vào `dat-ten.md` bảng 6.3 các tên dùng chung của host chưa có dòng: `AddBuildingBlocks`, `UseBuildingBlocks`, `MapApiVersionGroup` (token `Version`, `Group` không có trong danh sách trắng), `ToHttpResult` (và tham số `tenEndpointLay`), `IModule`, `IAggregateRoot`, hằng `MaTacVu` trong lớp `<Slice>Job` | KTB-HOST-01, KTB-SLICE-05, KTB-TV-01, KTB-BB-01 | Thêm dòng bảng 6.3; với `MapApiVersionGroup`: thêm `Version`, `Group` vào danh sách trắng nhóm "Hậu tố/tiền tố vai trò .NET", hoặc đổi thành tên chỉ gồm token đã có |
| 15 | Mẫu tên phương thức map endpoint giao thức ngoài nhóm `/api` (`MapDinhDanhOidcEndpoints`, `MapThongBaoHubEndpoints` — mọi token đã có trong danh sách trắng) và thư mục `Endpoints/` trong `M.Infrastructure` (DT-NET-03 đã có `Endpoints` nhưng bảng 6.3 ghi endpoint thuộc slice) | KTB-TANG-05, KTB-HOST-01 | Thêm dòng "Endpoint giao thức" vào bảng 6.3 |
| 16 | Tên ba thành viên của `IModule`: tên module, tên schema, kiểu lớp hằng quyền hạn | KTB-HOST-01 | `Ten`, `TenSchema` (cần `Schema` — đã có trong danh sách trắng), `KieuQuyenHan` (âm tiết `Kieu` hiện chỉ có trong `KieuDuLieu`, cần cụm mới) |
| 17 | Tên cờ "xử lý hệ thống" của scope DI (scope do tác vụ nền, dịch vụ phát outbox, seeder tạo) | KTB-GT-04 | Thuộc tính bool `LaXuLyHeThong` của `IChuTheHienTai` (cần khái niệm "xử lý hệ thống") |
| 18 | Tên hai cookie tương tác của Identity (phiên đăng nhập, bước MFA trung gian) theo DT-KHAC-11; tên hai lớp hằng (route ẩn danh của luồng tương tác, tên cookie tương tác) ở DinhDanh và ở Bff | KTB-HOST-03, KTB-BFF-01, KTB-AT-43 | `__Host-<maduan>-identity`, `__Host-<maduan>-identity-mfa` (phần sau tiền tố là kebab tiếng Anh theo DT-KHAC-11) |
| 19 | Tên lớp và mã ba tác vụ dọn bảng kỹ thuật | KTB-TV-03 | `DonDepOutboxJob`, `DonDepInboxJob`, `DonDepIdempotencyKeyJob`; mã `<TenModule>.DonDepOutbox`, `<TenModule>.DonDepInbox`, `<TenModule>.DonDepIdempotencyKey` (mọi token đã có) — cần sửa DT-KHAC-05 để cho phép mã tác vụ của lớp Building Blocks đăng ký theo module |
| 20 | **Quyết định của chủ dự án (không phải tên):** có tách role PostgreSQL theo module để DB cưỡng chế ranh giới module hay không. Hiện tại: không tách (một role ứng dụng, KTB-GT-02 ghi rõ DB không chặn truy cập xuyên module). Nếu tách: mỗi module một role đăng nhập riêng và một chuỗi kết nối riêng (8 pool kết nối, 8 bí mật phải quản lý ở mỗi đơn vị triển khai; `SET ROLE` trên một role đăng nhập chung không đủ vì mã bị chiếm quyền có thể `RESET ROLE`), sửa KTB-DL-03, KTB-DL-06, `csdl.md` CSDL-26, CSDL-27 | KTB-GT-02, KTB-DL-03, KTB-DL-06 | Giữ một role; xem lại ở giai đoạn 6 (hardening) nếu đánh giá rủi ro yêu cầu |

## 17. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Đồng bộ với `api.md` 1.1: endpoint là `static class` với `Map<Slice>Endpoint`, `Map<TenModule>Endpoints` gọi tường minh (bỏ `IEndpoint` và quét reflection); xung đột concurrency token trả 412; KTB-LOI-03 chỉ quy định vị trí thành phần ánh xạ lỗi, bảng mã lỗi theo API-06; KTB-LOI-04 áp dụng cho mọi phương thức; bổ sung KTB-AT-36; bổ sung `docs/adr`, `docs/ke-hoach`, công cụ git hook gốc repo vào cây thư mục | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Sửa theo review đối kháng: KTB-BFF-01 có bảng route đóng (`/connect/authorize`, `/connect/logout`, route ẩn danh đăng nhập, cookie được chuyển theo route, back-channel `/connect/*` trả `404`) khớp ADR-0006 QĐ 4; bỏ khẳng định sai "quyền DB cưỡng chế ranh giới module" (ADR-BE-01, KTB-GT-02), thêm KTB-AT-37; KTB-DOM-04 cho `TaiKhoan : IdentityUser<Guid>` với `IAggregateRoot`; KTB-IDEM-01 (port, giao dịch muộn, giữ chỗ bỏ dở); KTB-TV-03 dọn bảng kỹ thuật; `BuildingBlocks.Application` bỏ EF Core, KTB-AT-27 đọc đồ thị gói; health check: hạ tầng ở ServiceDefaults, kiểm tra ở host, map mọi môi trường; KTB-PT-02 theo ADR-0007 (ngoại lệ `Npgsql*`, cấm `QuestPDF`); KTB-TANG-05 endpoint giao thức (OIDC, hub) trong `Infrastructure/Endpoints/`, bảng vị trí adapter ở KTB-CAU-02; KTB-HOST-02: rate limiter sau xác thực, khóa phân vùng, security header qua `OnStarting` trước exception handler, kiểm chứng bằng hành vi; outbox dùng thuê lô, cột thử lại tiếp theo; event kiểm toán/an ninh dùng chung; `Error` mang loại lỗi miền thay mã HTTP; KTB-CAU-01 đầy đủ (8 module, 8 UnitTests, `BaseAuth.AppHost.UnitTests`, `deploy/postgres/`, `deploy/sao-luu/`, `docs/tuan-thu/`); KTB-AT-08 (`TimeProvider`), KTB-AT-30 (`Guid`), KTB-AT-38..44; `IModule` trỏ kiểu lớp hằng quyền hạn; phạm vi dữ liệu theo ngữ cảnh (KTB-GT-04); image `aspnet:10.0-noble-chiseled-extra`, không `HEALTHCHECK`; mục 16 dòng 12–20 | Chờ chủ dự án duyệt |
