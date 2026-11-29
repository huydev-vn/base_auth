# ADR-0007: Chỉ dùng thư viện giấy phép mở dễ dãi và bảng thư viện được duyệt

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt (QĐ 3, QĐ 4, QĐ 5 có điểm chi tiết hóa quyết định đã chốt, cần duyệt riêng) |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0004, ADR-0008 → ADR-0015, ADR-0013, ADR-0014, ADR-0017; `00-nguyen-tac-lam-viec.md` NTLV-CAM-12, NTLV-GP-03 mục 1; `kien-truc-backend.md` KTB-PT-02, KTB-AT-25; `lo-trinh.md` CL-07, GD2-CI-01; câu hỏi mở CH-01 |

## Bối cảnh

- Quyết định đã chốt: CHỈ dùng thư viện giấy phép mở miễn phí (MIT/Apache/BSD). Cấm MediatR (bản thương mại), AutoMapper (bản thương mại), MassTransit v9, FluentAssertions v8, Duende.
- Bài học thực tế: nhiều thư viện .NET/JavaScript phổ biến đã chuyển sang giấy phép thương mại ở phiên bản mới (MediatR, AutoMapper, MassTransit, FluentAssertions). Dịch vụ hạ tầng cũng đổi: Redis server từ 7.4 chuyển sang RSALv2/SSPLv1 (từ 8.0 thêm lựa chọn AGPLv3); MinIO Community ngừng phát hành image và được đưa vào chế độ bảo trì/lưu trữ (ADR-0013).
- **Phát hiện khi tra cứu ngày 2026-11-29:** gói npm `primeng` (bản mới nhất 22.1.6, phát hành 2026-11-27) khai báo `"license": "SEE LICENSE IN LICENSE.md"`; tệp `LICENSE.md` trong gói là "PrimeUI License" của PrimeTek: bản Community miễn phí chỉ cho tổ chức dưới 1 000 000 USD doanh thu, dưới 5 lập trình viên, dưới 10 nhân viên; còn lại phải mua; **bắt buộc khóa giấy phép**; cấm phân phối lại như một thư viện/công cụ phát triển (cần OEM License). Các bản `primeng` 19.1.4, 20.x, 21.x trên npm cũng khai báo cùng giấy phép. Điều này xung đột trực tiếp với quyết định "chỉ giấy phép mở" và với việc phân phối base thành template cho dự án khác (ADR-0017). Xử lý ở ADR-0014.
- Thực tế chuỗi phụ thuộc: tra `client/package-lock.json` (scaffold Angular 22.3 hiện có) ngày 2026-11-29 — 454 gói; ngoài MIT/Apache-2.0/BSD có: `ISC` (16 gói, ví dụ `semver`), `BlueOak-1.0.0` (`lru-cache`), `0BSD` (`tslib`, gói chạy trong bundle), `CC-BY-4.0` (`caniuse-lite`, dữ liệu dùng lúc build), `MPL-2.0` (`lightningcss` và 12 gói nhị phân theo nền tảng, công cụ build của Tailwind CSS v4). Phía .NET: `Npgsql` và `Npgsql.EntityFrameworkCore.PostgreSQL` dùng giấy phép `PostgreSQL`. Nếu áp nguyên văn "chỉ 4 mã SPDX" cho cả chuỗi phụ thuộc thì không build được Angular, Tailwind, cũng không kết nối được PostgreSQL.
- Cần quy tắc kiểm được bằng máy cho: phụ thuộc trực tiếp, phụ thuộc gián tiếp, công cụ chỉ chạy lúc build, dịch vụ chạy tiến trình riêng (container).

## Các phương án

### Phương án A — Áp nguyên văn "chỉ MIT/Apache-2.0/BSD" cho mọi gói kể cả gián tiếp
- Ưu: quy tắc ngắn nhất, không cần phân loại.
- Nhược: không khả thi — chặn `tslib`, `semver`, `caniuse-lite`, `lightningcss`, `Npgsql` ngay ở scaffold; buộc thay PostgreSQL, Angular CLI, Tailwind, tức là phá các quyết định đã chốt khác.

### Phương án B — Phân tầng: phụ thuộc trực tiếp chỉ 4 mã SPDX (có ngoại lệ đặt tên), gián tiếp theo tập dễ dãi mở rộng, công cụ build và dịch vụ tiến trình riêng có quy tắc riêng (chọn)
- Ưu: giữ đúng tinh thần quyết định (không copyleft trong mã được phân phối, không thương mại, không khóa giấy phép); kiểm được tự động; mỗi ngoại lệ có tên và lý do.
- Nhược: cần công cụ kiểm giấy phép trong CI và bảng phân loại; chủ dự án phải duyệt tập mở rộng.

### Phương án C — Cho phép thư viện "miễn phí cho tổ chức nhỏ" hoặc copyleft yếu (LGPL, MPL) ở mọi tầng
- Ưu: mở rộng lựa chọn (PrimeNG Community, QuestPDF Community, Hangfire `LGPL-3.0`); bản thân base_auth (dự án cá nhân) có thể đủ điều kiện Community.
- Nhược: base là template cho mọi dự án sau — đơn vị dùng base có thể không đủ điều kiện; khóa giấy phép và điều khoản cấm phân phối lại mâu thuẫn với template; LGPL/MPL trong mã được phân phối kéo theo nghĩa vụ công bố/thay thế; trái quyết định đã chốt.

## Đánh giá

| Tiêu chí | A — Nguyên văn | B — Phân tầng | C — Nới lỏng |
|---|---|---|---|
| 1. Đúng | Không đạt: không build được | Đạt | Đạt |
| 2. An toàn | Tốt: không có gói cần khóa giấy phép | Tốt: không có gói cần khóa giấy phép | Trung bình: gói cần khóa giấy phép có thể hiển thị thông báo hoặc đổi hành vi khi khóa hết hạn, là hành vi không kiểm soát được trong môi trường production |
| 3. Nhất quán | Mâu thuẫn với PostgreSQL, Angular, Tailwind đã chốt | Đúng tinh thần quyết định; ngoại lệ được ghi tên | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Kiểm được nhưng luôn đỏ | Kiểm được tự động theo bảng | Kiểm được nhưng điều kiện doanh thu/số người không kiểm bằng máy được |
| 5. Bảo trì được | Không áp dụng | Tốt: dự án sau dùng lại được không vướng điều kiện | Kém: mỗi đơn vị phải tự đánh giá điều kiện giấy phép |
| 6. Hiệu năng đủ dùng | Ngang nhau: giấy phép không ảnh hưởng hiệu năng | Ngang nhau | Ngang nhau |
| 7. Công sức | Thấp | Trung bình | Thấp |

## Quyết định

Chọn **phương án B**. B thắng A ở tiêu chí 1 và 3, thắng C ở tiêu chí 3, 4, 5.

1. **Phụ thuộc trực tiếp** (mọi `PackageReference`/`GlobalPackageReference`, mọi gói trong `dependencies`/`devDependencies` của `package.json`, `dotnet tool`, GitHub Action bên thứ ba trong `uses:`, image Docker cơ sở trong `FROM`): giấy phép SPDX thuộc tập **D** = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`}. Gói khai báo biểu thức `OR` được chấp nhận khi ít nhất một vế thuộc D; biểu thức `AND` khi mọi vế thuộc tập áp dụng.
2. **Phụ thuộc gián tiếp nằm trong sản phẩm được phân phối** (assembly trong image `api`/`bff`, mã JavaScript trong bundle `wwwroot`): giấy phép thuộc tập **G** = D ∪ {`ISC`, `0BSD`, `BlueOak-1.0.0`, `PostgreSQL`, `CC0-1.0`, `Unlicense`}. Các giấy phép thêm vào đều dễ dãi, không copyleft, không giới hạn mục đích sử dụng.
3. **Ngoại lệ đặt tên cho phụ thuộc trực tiếp** (ngoài D, cần chủ dự án duyệt): `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` — giấy phép `PostgreSQL`; bắt buộc vì quyết định đã chốt chọn PostgreSQL và không có provider EF Core thay thế được duy trì.
4. **Công cụ chỉ chạy lúc build/test, không nằm trong sản phẩm được phân phối**: thêm được `MPL-2.0` và `CC-BY-4.0` cho phụ thuộc gián tiếp (hiện có `lightningcss` của Tailwind CSS v4, `caniuse-lite` của browserslist), với điều kiện dùng nguyên bản không sửa đổi. Việc chúng không lọt vào bundle được CI kiểm.
5. **Dịch vụ chạy tiến trình riêng** (container trong AppHost/compose, giao tiếp qua mạng, không liên kết vào mã của ta): giấy phép là giấy phép mã nguồn mở được OSI công nhận, dùng nguyên bản không sửa đổi, không cần khóa giấy phép. Bảng dịch vụ hiện tại: PostgreSQL (`PostgreSQL`); máy chủ cho vai trò `redis` — đề xuất **Valkey** (`BSD-3-Clause`, tương thích giao thức Redis) thay cho Redis server ≥ 7.4 (RSALv2/SSPLv1/AGPLv3); ClamAV (`GPL-2.0-only`, chạy riêng qua giao thức clamd, ADR-0013); kho đối tượng theo ADR-0013; Mailpit (`MIT`, chỉ dev). Thư viện client vẫn theo QĐ 1 (`StackExchange.Redis` `MIT`).
6. **Cấm tuyệt đối** ở mọi tầng của sản phẩm được phân phối: giấy phép thương mại, "source-available", miễn phí có điều kiện doanh thu/số người, cần khóa giấy phép, copyleft mạnh/yếu (`GPL-*`, `LGPL-*`, `AGPL-*`, `SSPL-*`, `MPL-2.0`, `EUPL-*`). Danh sách cấm có tên hiện tại: `MediatR`, `AutoMapper`, `MassTransit` ≥ 9, `FluentAssertions` ≥ 8, `Duende.*`, `Hangfire*` (`Hangfire.Core` là `LGPL-3.0`), `primeng` và các gói `@primeuix/*`/`@primeng/*` mang PrimeUI License, `QuestPDF` (giấy phép Community có điều kiện doanh thu; chỉ dùng được khi có ADR riêng được duyệt), `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` (cấm vì lý do kiểm thử, KTB-PT-02).
7. **Ghim phiên bản chính xác** (Central Package Management, `package-lock.json` được commit): một thư viện đổi giấy phép ở phiên bản mới chỉ có thể vào repo qua PR, nơi kiểm tra giấy phép chạy lại.
8. **Thư viện đang chờ kết luận**: `SonarAnalyzer.CSharp` theo CH-01; không thêm trước khi có kết luận.

## Hệ quả

### Tích cực
- Mọi dự án tạo từ base dùng được ngay, không phải đánh giá điều kiện giấy phép riêng.
- Quy tắc kiểm bằng máy; ngoại lệ có tên, có lý do.

### Tiêu cực
- Loại PrimeNG (đã nằm trong quyết định đã chốt) — phải chọn thư viện giao diện khác (ADR-0014).
- Loại Redis server bản mới; dùng Valkey (đổi image, không đổi mã).
- Phải duy trì công cụ kiểm giấy phép và bảng phân loại trong CI.

### Rủi ro còn lại và biện pháp giảm thiểu
- Gói khai báo sai giấy phép trong metadata: công cụ CI đọc metadata; gói có `SEE LICENSE IN …` hoặc không có trường giấy phép bị coi là không đạt cho tới khi reviewer đọc tệp giấy phép và thêm dòng phân loại thủ công có lý do.
- Gói đổi giấy phép ở phiên bản vá: QĐ 7 buộc qua PR; Dependabot/Renovate (nếu dùng) không được tự merge.

### Việc phải làm thêm
- Gói `GD2-CI-01`: chọn công cụ liệt kê giấy phép cho NuGet và npm (chính công cụ cũng theo QĐ 1), cấu hình tập D, G, ngoại lệ QĐ 3, công cụ build QĐ 4; kiểm bundle `wwwroot` không chứa mã của gói thuộc QĐ 4.
- Cập nhật KTB-PT-02 và NTLV-CAM-12 khi ADR này được duyệt (thêm `primeng`, `@primeuix/*`, `QuestPDF`, tập G, ngoại lệ `PostgreSQL`).
- Cập nhật DT-TK-01, KTB-BFF-02 nếu chủ dự án duyệt Valkey (tên service `redis` giữ nguyên vì là tên vai trò hạ tầng).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V15 (Secure Coding and Architecture): kiểm kê thành phần bên thứ ba (SBOM) và nguồn gốc phụ thuộc.
- Ma trận cấp độ 3: yêu cầu quản lý mã nguồn/phần mềm bên thứ ba trong phát triển phần mềm.

## Kiểm chứng

- Tự động: job CI kiểm giấy phép — mọi phụ thuộc trực tiếp thuộc D hoặc ngoại lệ QĐ 3; mọi phụ thuộc gián tiếp trong sản phẩm thuộc G; gói build-time thuộc G ∪ {`MPL-2.0`, `CC-BY-4.0`}; gói thuộc danh sách cấm QĐ 6 làm job đỏ.
- Tự động: KTB-AT-25 — gói cấm không xuất hiện trong `Directory.Packages.props`/`.csproj`; `PackageReference` không ghi `Version`.
- Tự động: script kiểm `package.json` không chứa `primeng`, `@primeuix/`, `@primeng/`.
- Thủ công: reviewer đối chiếu dòng `FROM` của Dockerfile và `image:` trong compose với bảng dịch vụ QĐ 5 — đạt khi mọi image thuộc bảng.

## Ranh giới với rules

ADR này quyết định **tập giấy phép được phép theo tầng, ngoại lệ có tên và danh sách cấm**. Cơ chế thêm gói, mô tả PR, cổng CI nằm ở `00-nguyen-tac-lam-viec.md` NTLV-CAM-12 và `lo-trinh.md` CL-07; test kiến trúc ở `kien-truc-backend.md` KTB-PT-02, KTB-AT-25.
