# ADR-0007: Chỉ dùng thư viện giấy phép mở dễ dãi và bảng thư viện được duyệt

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (QĐ 3, 4 chi tiết hóa quyết định đã chốt, cần duyệt riêng) (2026-11-29). Điểm mở đã được quản lý dự án chốt theo ủy quyền của chủ dự án (2026-11-29): QĐ 5 Valkey và SeaweedFS (QD-025), QĐ 6 cấm `primeng` (QD-026), QĐ 9 image cơ sở (QD-027)
- Liên quan: ADR-0004, 0008 → 0015, 0013, 0014, 0017; `00-nguyen-tac-lam-viec.md` NTLV-CAM-12, NTLV-GP-03 mục 1; `kien-truc-backend.md` KTB-PT-02, KTB-AT-25; `lo-trinh.md` CL-07, GD2-CI-01; câu hỏi mở CH-01

## Bối cảnh

- Đã chốt: CHỈ thư viện giấy phép mở miễn phí (MIT/Apache/BSD). Cấm MediatR, AutoMapper, MassTransit v9, FluentAssertions v8, Duende.
- Dịch vụ hạ tầng đổi giấy phép: Redis server từ 7.4 sang RSALv2/SSPLv1 (từ 8.0 thêm AGPLv3); MinIO Community ngừng phát hành image (ADR-0013).
- Tra cứu 2026-11-29: `primeng` 22.1.6 khai báo `SEE LICENSE IN LICENSE.md` = "PrimeUI License": Community miễn phí chỉ cho tổ chức dưới 1 000 000 USD doanh thu, dưới 5 lập trình viên, dưới 10 nhân viên; **bắt buộc khóa giấy phép**; cấm phân phối lại như thư viện/công cụ phát triển (cần OEM License); các bản 19.1.4, 20.x, 21.x cùng giấy phép. Xung đột quyết định đã chốt và ADR-0017; xử lý ở ADR-0014.
- `client/package-lock.json` (Angular 22.3, 454 gói) ngoài MIT/Apache-2.0/BSD có: `ISC` (16 gói), `BlueOak-1.0.0` (`lru-cache`), `0BSD` (`tslib`, trong bundle), `CC-BY-4.0` (`caniuse-lite`, lúc build), `MPL-2.0` (`lightningcss` và 12 gói nhị phân, công cụ build Tailwind CSS v4). Phía .NET: `Npgsql` và `Npgsql.EntityFrameworkCore.PostgreSQL` giấy phép `PostgreSQL`.
- Cần quy tắc kiểm bằng máy cho phụ thuộc trực tiếp, gián tiếp, công cụ build, dịch vụ tiến trình riêng.

## Phương án đã xét

- A. Áp nguyên văn 4 mã cho mọi gói kể cả gián tiếp: loại, không build được Angular/Tailwind, không kết nối PostgreSQL.
- B. Phân tầng (trực tiếp 4 mã + ngoại lệ đặt tên, gián tiếp tập mở rộng, công cụ build và dịch vụ riêng có quy tắc riêng): chọn.
- C. Cho phép "miễn phí cho tổ chức nhỏ" hoặc copyleft yếu: loại, base là template, điều kiện giấy phép không kiểm bằng máy, khóa giấy phép đổi hành vi ở production.

## Quyết định

Chọn **B**.

1. **Phụ thuộc trực tiếp** (mọi `PackageReference`/`GlobalPackageReference`, gói trong `dependencies`/`devDependencies` của `package.json`, `dotnet tool`, GitHub Action bên thứ ba trong `uses:`; image Docker cơ sở trong `FROM` xem QĐ 9): giấy phép SPDX thuộc tập **D** = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`}. Biểu thức `OR` chấp nhận khi ít nhất một vế thuộc D; `AND` khi mọi vế thuộc tập áp dụng.
2. **Phụ thuộc gián tiếp trong sản phẩm phân phối** (assembly trong image `api`/`bff`, JavaScript trong bundle `wwwroot`): tập **G** = D ∪ {`ISC`, `0BSD`, `BlueOak-1.0.0`, `PostgreSQL`, `CC0-1.0`, `Unlicense`}.
3. **Ngoại lệ đặt tên cho phụ thuộc trực tiếp** (ngoài D, cần chủ dự án duyệt): `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` (`PostgreSQL`).
4. **Công cụ chỉ chạy lúc build/test, không nằm trong sản phẩm phân phối**: thêm được `MPL-2.0` và `CC-BY-4.0` cho phụ thuộc gián tiếp (hiện `lightningcss`, `caniuse-lite`), dùng nguyên bản không sửa đổi; CI kiểm chúng không lọt vào bundle.
5. **Dịch vụ chạy tiến trình riêng** (container, giao tiếp qua mạng, không liên kết vào mã): giấy phép nguồn mở được OSI công nhận, dùng nguyên bản, không cần khóa giấy phép. Bảng dịch vụ: PostgreSQL (`PostgreSQL`); vai trò `valkey`: **Valkey** (`BSD-3-Clause`) thay Redis server (Redis 8 không còn giấy phép BSD), chốt 2026-11-29 (QD-025); ClamAV (`GPL-2.0-only`, chạy riêng qua clamd, ADR-0013); kho đối tượng `kho-doi-tuong`: SeaweedFS (`Apache-2.0`, ADR-0013); Mailpit (`MIT`, chỉ dev). Thư viện client theo QĐ 1: `StackExchange.Redis` (`MIT`) và HybridCache giữ nguyên, `AWSSDK.S3` (`Apache-2.0`).
6. **Cấm tuyệt đối** ở mọi tầng sản phẩm phân phối: giấy phép thương mại, source-available, miễn phí có điều kiện doanh thu/số người, cần khóa giấy phép, copyleft (`GPL-*`, `LGPL-*`, `AGPL-*`, `SSPL-*`, `MPL-2.0`, `EUPL-*`). Danh sách cấm có tên: `MediatR`, `AutoMapper`, `MassTransit` ≥ 9, `FluentAssertions` ≥ 8, `Duende.*`, `Hangfire*` (`Hangfire.Core` `LGPL-3.0`), `primeng` và `@primeuix/*`/`@primeng/*` (PrimeUI License), `QuestPDF` (chỉ dùng khi có ADR riêng được duyệt), MinIO (`AGPL-3.0`; mọi hình thức: image, SDK `Minio`, công cụ `mc`), Redis server ≥ 7.4 (mọi hình thức), `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` (lý do kiểm thử, KTB-PT-02).
7. **Ghim phiên bản chính xác** (Central Package Management, `package-lock.json` được commit): thư viện đổi giấy phép chỉ vào repo qua PR, nơi kiểm tra giấy phép chạy lại.
8. **Đã kết luận**: không dùng `SonarAnalyzer.CSharp` (CH-01 (B), 2026-11-30; giấy phép source-available). Rule Sonar `S3717` → `T:System.NotImplementedException` trong `BannedSymbols.txt`; `S1135`/`S1134` → test quét mã nguồn mở rộng cho `src/`; `S108`/`S2486` → rule Roslynator/Meziantou tương đương hoặc test Roslyn ở `BaseAuth.ArchitectureTests`.
9. **Image cơ sở Docker** (`FROM` trong Dockerfile; tầng giấy phép riêng, **không** theo tập D, G; không xét giấy phép từng gói hệ điều hành trong image): chỉ cho phép image chính thức của Microsoft (`mcr.microsoft.com/dotnet/*`, biến thể chiseled, ví dụ `aspnet:10.0-noble-chiseled-extra`, KTB-BFF-04), image Node và nginx chính thức, hoặc distroless/chiseled từ nhà phân phối uy tín; ghim digest; quét Trivy `image` bắt buộc ở mọi PR và trước phát hành (`git-ci.md` GCI-CI-05). Image ngoài danh mục này cần ADR do chủ dự án duyệt. Image dịch vụ (PostgreSQL, Valkey, SeaweedFS, ClamAV, Mailpit) theo QĐ 5.

## Hệ quả

- Loại PrimeNG (chọn thư viện giao diện khác, ADR-0014); dùng Valkey thay Redis (đổi image, không đổi mã; client `StackExchange.Redis` giữ nguyên); loại MinIO (SeaweedFS, ADR-0013); phải duy trì công cụ kiểm giấy phép và bảng phân loại trong CI.
- Gói khai báo sai giấy phép: gói có `SEE LICENSE IN …` hoặc thiếu trường giấy phép bị coi là không đạt tới khi reviewer đọc tệp giấy phép và thêm dòng phân loại thủ công có lý do.
- Gói đổi giấy phép ở bản vá: QĐ 7 buộc qua PR; Dependabot/Renovate không được tự merge.
- Việc thêm: `GD2-CI-01` chọn công cụ liệt kê giấy phép NuGet và npm (cũng theo QĐ 1), cấu hình D, G, ngoại lệ QĐ 3, công cụ build QĐ 4, kiểm bundle `wwwroot` không chứa mã gói thuộc QĐ 4; cập nhật KTB-PT-02 và NTLV-CAM-12 khi duyệt (thêm `primeng`, `@primeuix/*`, `QuestPDF`, tập G, ngoại lệ `PostgreSQL`); đổi tên service `redis` → `valkey` và `minio` → `kho-doi-tuong` ở DT-KHAC-06, DT-TK-01, KTB-BFF-02 (đã cập nhật, QD-025); thêm dòng TV-QT-02 cho tầng image cơ sở.
- Ma trận: ASVS 5.0 V15 (SBOM, nguồn gốc phụ thuộc); cấp độ 3 quản lý phần mềm bên thứ ba.

## Kiểm chứng

- Tự động: job CI kiểm giấy phép — phụ thuộc trực tiếp thuộc D hoặc ngoại lệ QĐ 3; gián tiếp trong sản phẩm thuộc G; gói build-time thuộc G ∪ {`MPL-2.0`, `CC-BY-4.0`}; gói thuộc danh sách cấm QĐ 6 làm job đỏ.
- Tự động: KTB-AT-25 — gói cấm không xuất hiện trong `Directory.Packages.props`/`.csproj`; `PackageReference` không ghi `Version`.
- Tự động: script kiểm `package.json` không chứa `primeng`, `@primeuix/`, `@primeng/`.
- Thủ công: reviewer đối chiếu `image:` trong compose, AppHost, Testcontainers với bảng dịch vụ QĐ 5 và `FROM` của Dockerfile với QĐ 9 — đạt khi mọi image thuộc đúng tầng; job CI `trivy-image` xanh.

## Ranh giới với rules

ADR quyết định tập giấy phép theo tầng, ngoại lệ có tên, danh sách cấm; cơ chế thêm gói, cổng CI ở `00-nguyen-tac-lam-viec.md` NTLV-CAM-12 và `lo-trinh.md` CL-07; test kiến trúc ở `kien-truc-backend.md` KTB-PT-02, KTB-AT-25.
