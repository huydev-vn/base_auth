# ADR-0017: Lõi của base phân phối bằng package NuGet nội bộ có phiên bản, khung dự án phân phối bằng template `dotnet new`

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0003, ADR-0004, ADR-0007, ADR-0010, ADR-0016, ADR-0018; `kien-truc-backend.md` ADR-BE-07, ADR-BE-11; `dat-ten.md` DT-NET-01, DT-NET-10, DT-TK-02; `lo-trinh.md` GD7-GOI-01, GD7-TEMPLATE-01, GD7-MODULEMAU-01; câu hỏi mở CH-18 |

## Bối cảnh

- Quyết định đã chốt (trích nguyên ý): base_auth là bộ khung tái sử dụng cho mọi dự án sau; dự án mới chỉ cần thêm module nghiệp vụ; "lõi (building blocks, security, audit) đóng gói thành package nội bộ; khung dự án là template `dotnet new`"; repo `huydev-vn/base_auth`, CI GitHub Actions.
- Vấn đề: khi base sửa lỗi bảo mật hoặc thêm tính năng sau khi đã có N dự án chạy production, mỗi dự án phải nhận bản sửa **mà không phải sửa tay mã của base trong dự án**. Đồng thời dự án mới phải khởi tạo được bằng một lệnh và chạy ngay (`GD7-TEMPLATE-01`).
- Thành phần cần phân phối, chia theo cách thay đổi:
  - **Lõi dùng nguyên, nâng cấp theo base**: `BaseAuth.BuildingBlocks.*`; 8 module hệ thống `BaseAuth.Modules.<TenModule>.{Domain,Application,Infrastructure,Contracts}` kèm migration của chúng (ADR-0003, ADR-0004).
  - **Khung thuộc về dự án, dự án sửa tự do sau khi tạo**: solution, host `<TenDuAn>.Api`/`<TenDuAn>.Bff`, `<TenDuAn>.AppHost`, `<TenDuAn>.ServiceDefaults`, project test của dự án, `deploy/`, `.github/workflows/`, bản sao rules và tệp từ điển dự án (DT-NET-10, `GD7-TEMPLATE-01` phạm vi 1).
  - **Frontend dùng chung** (core, layout, shared, feature của 8 module): hình thức phân phối chưa chốt — CH-18; ADR này không quyết định phần đó.
- Ràng buộc: tên `BaseAuth`/`baseauth` của lõi giữ nguyên trong mọi dự án (DT-NET-10); giao tiếp liên module chỉ qua `Contracts` và integration event (ADR-0002, ADR-0010); đăng ký module tường minh trong `Program.cs` (ADR-BE-07); giấy phép theo ADR-0007.

## Các phương án

### Phương án A — Package NuGet có phiên bản cho lõi + template `dotnet new` cho khung (chọn)
- Mô tả: mỗi project lõi là một package; dự án tham chiếu package qua Central Package Management; template sinh phần khung đã tham chiếu đúng phiên bản package.
- Ưu: nâng cấp lõi = đổi một số phiên bản và chạy migration mới; ranh giới "mã của base" và "mã của dự án" là ranh giới assembly, trình biên dịch giữ; phiên bản SemVer cho biết mức độ thay đổi; package validation phát hiện thay đổi phá vỡ API trước khi phát hành.
- Nhược: phải quản lý API công khai như một thư viện (thay đổi phá vỡ chỉ ở phiên bản chính); dự án không sửa được mã lõi tại chỗ — chỉ qua điểm mở rộng; cần feed package có xác thực; gỡ lỗi vào mã lõi cần SourceLink.

### Phương án B — Chỉ template: sao chép toàn bộ mã nguồn lõi vào dự án mới
- Ưu: dự án sửa được mọi thứ; không cần feed package; gỡ lỗi trực tiếp.
- Nhược: **không có đường nâng cấp** — bản sửa bảo mật của base phải được áp tay vào từng dự án, xung đột với sửa đổi cục bộ; sau vài tháng mỗi dự án là một nhánh rẽ riêng; trái quyết định đã chốt.

### Phương án C — Git submodule hoặc git subtree chứa mã lõi trong repo dự án
- Ưu: có đường nâng cấp (kéo commit mới của base); thấy mã nguồn đầy đủ.
- Nhược: nâng cấp là thao tác git thủ công dễ sai (submodule trỏ commit lẻ, subtree gộp lịch sử); không có khái niệm "phiên bản tương thích" và không có kiểm tra thay đổi phá vỡ; dự án vẫn sửa được mã lõi tại chỗ và rẽ nhánh; CI của dự án phải build lại toàn bộ lõi.

### Phương án D — Một package gộp duy nhất cho toàn bộ lõi
- Ưu: một phiên bản, một tham chiếu.
- Nhược: phá ranh giới tầng (ADR-0003) — project `Domain` của module nghiệp vụ chỉ cần `BaseAuth.BuildingBlocks.Domain` nhưng sẽ thấy cả EF Core, ASP.NET Core; test kiến trúc dựa trên tham chiếu assembly không còn tác dụng; không phải một thư viện .NET bình thường (nhiều assembly trong một package khó khai báo phụ thuộc đúng).

## Đánh giá

| Tiêu chí | A — Package + template | B — Chỉ template | C — Submodule/subtree | D — Một package gộp |
|---|---|---|---|---|
| 1. Đúng | Đạt: tạo dự án một lệnh, nâng cấp bằng đổi phiên bản | Tạo dự án đạt; nâng cấp không đạt | Đạt một phần: nâng cấp thủ công | Đạt chức năng; ranh giới tầng sai |
| 2. An toàn | Tốt: bản sửa bảo mật tới mọi dự án bằng một lần nâng phiên bản; nguồn package được ánh xạ chặt (QĐ 6) | Kém: bản sửa bảo mật phải áp tay | Trung bình | Tốt |
| 3. Nhất quán | Đúng quyết định đã chốt; giữ ranh giới assembly của ADR-0003 | Trái quyết định đã chốt | Lệch quyết định đã chốt | Trái ADR-0003 |
| 4. Kiểm chứng được | Tốt: package validation, solution thử tham chiếu package (`GD7-GOI-01`) | Trung bình | Kém: không kiểm được tương thích | Trung bình |
| 5. Bảo trì được | Tốt: SemVer, ghi chú phát hành, một nguồn mã lõi | Kém: N bản sao rẽ nhánh | Kém | Trung bình |
| 6. Hiệu năng đủ dùng | Tốt: dự án không build lại lõi | Trung bình | Kém: build lại lõi | Tốt |
| 7. Công sức | Cao: quản lý API công khai, quy trình phát hành | Thấp | Trung bình | Trung bình |

## Quyết định

Chọn **phương án A**. A thắng B ở tiêu chí 1, 2, 3, 5; thắng C ở tiêu chí 2, 3, 4, 5; thắng D ở tiêu chí 3, 4. A thua B ở tiêu chí 7 — không phải lý do.

1. **Package lõi**: mỗi project `BaseAuth.BuildingBlocks.*` và mỗi project trong 4 project của 8 module hệ thống là **một package NuGet**, package id = tên project (DT-NET-01). Migration EF của module nằm trong package `Infrastructure` của module đó. Không đóng gói project host, AppHost, ServiceDefaults, project test.
2. **Phiên bản đồng bộ**: mọi package lõi và gói template phát hành **cùng một số phiên bản SemVer** từ cùng một commit có tag phiên bản; template tham chiếu đúng phiên bản đó qua `Directory.Packages.props` (Central Package Management). Image `api`/`bff` của chính repo base mang cùng phiên bản (DT-TK-02).
3. **Hợp đồng tương thích** (thay đổi phá vỡ chỉ ở phiên bản chính):
   - API công khai của package lõi được theo dõi bằng `Microsoft.CodeAnalysis.PublicApiAnalyzers` (tệp `PublicAPI.Shipped.txt`/`PublicAPI.Unshipped.txt` mỗi project) và package validation của .NET SDK (`EnablePackageValidation` với phiên bản cơ sở là bản đã phát hành gần nhất).
   - Integration event và kiểu trong `Contracts` chỉ được thêm thuộc tính tùy chọn trong phiên bản phụ; đổi tên/xóa/đổi kiểu là thay đổi phá vỡ.
   - Migration đã phát hành không bao giờ bị sửa hay xóa; thay đổi schema chỉ bằng migration mới. Permission code, mã lỗi, mã tham số, mã tác vụ đã phát hành không đổi tên trong phiên bản phụ.
   - Mỗi phiên bản có ghi chú phát hành gồm mục "Thay đổi phá vỡ" và "Hướng dẫn nâng cấp" (bắt buộc có, ghi "Không có." khi không có).
4. **Điểm mở rộng của dự án**, chỉ gồm: Options của module (cấu hình), feature flag, interface được khai báo là điểm mở rộng trong `Contracts`/`Application` của module và đăng ký thay thế bằng DI trong `Program.cs` của dự án, handler integration event trong module nghiệp vụ, tệp từ điển dự án (ADR-0016 QĐ 7). Dự án **không** sao chép mã nguồn module hệ thống vào repo của mình để sửa; nhu cầu sửa lõi được đưa về repo base thành thay đổi có phiên bản.
5. **Template**: một gói template `dotnet new` sinh phần khung theo `GD7-TEMPLATE-01`, với tham số `<TenDuAn>` và quy tắc giữ/thay tên DT-NET-10. Sau khi tạo, phần khung thuộc dự án; nâng cấp phần khung (ví dụ workflow CI mới) được hướng dẫn trong ghi chú phát hành, không tự động.
6. **Feed và chuỗi cung ứng**: package phát hành lên GitHub Packages của chủ repo `huydev-vn` bằng `release.yml`. `nuget.config` của base và của template khai báo `packageSourceMapping`: mẫu `BaseAuth.*` chỉ được lấy từ feed GitHub Packages, mọi gói khác chỉ từ nuget.org (chống nhầm lẫn nguồn — dependency confusion). Thông tin xác thực feed chỉ truyền qua biến môi trường/secret CI, không ghi vào tệp.
7. **Gỡ lỗi**: package nhúng PDB (`DebugType=embedded`) và SourceLink trỏ về commit của repo base; không phát hành gói symbol riêng.
8. **Trong repo base**, các project tham chiếu nhau bằng `ProjectReference`; đóng gói chỉ diễn ra trong `release.yml`. Mọi quy tắc giữ khả năng đóng gói áp dụng từ giai đoạn 2: không `InternalsVisibleTo` giữa các module, module chỉ lộ qua `Contracts` và lớp đăng ký `<TenModule>ModuleExtensions` (ADR-BE-11).
9. **Frontend dùng chung**: quyết định bằng ADR riêng sau khi CH-18 có kết luận; template vẫn sinh khung frontend của dự án.

## Hệ quả

### Tích cực
- Một bản sửa bảo mật của lõi tới mọi dự án bằng một lần nâng phiên bản và chạy migration mới.
- Ranh giới mã base/mã dự án do trình biên dịch giữ; dự án không thể vô tình rẽ nhánh lõi.
- Thay đổi phá vỡ API bị phát hiện trong CI trước khi phát hành.

### Tiêu cực
- Mỗi thay đổi lõi phải cân nhắc tương thích: cập nhật `PublicAPI.*.txt`, ghi chú phát hành, quy tắc migration chỉ thêm.
- Dự án cần quyền đọc feed GitHub Packages (token có quyền đọc package) trên máy dev và CI.
- Dự án có nhu cầu đặc thù ngoài điểm mở rộng phải chờ base phát hành phiên bản mới.

### Rủi ro còn lại và biện pháp giảm thiểu
- Điểm mở rộng thiếu làm dự án tìm cách vượt (sao chép mã lõi): danh sách điểm mở rộng được rà ở `GD7-MODULEMAU-01` bằng module mẫu; mọi nhu cầu không đáp ứng được ghi thành việc của base.
- Migration của base xung đột với dữ liệu dự án đã thêm: dự án không được thêm bảng/cột vào schema của module hệ thống (ADR-0004, KTB-DL-04); kiểm bằng test của template.
- Quyết định CH-18 đến muộn làm cấu trúc `src/frontend` phải đổi: CH-18 cần kết luận trước `GD2-FE-01` (đã ghi ở CH-18).
- Mất quyền truy cập feed (đổi chủ repo, token hết hạn) làm dự án không restore được: ghi chú phát hành và tài liệu vận hành nêu cách sao chép package vào feed nội bộ của đơn vị; `packageSourceMapping` cho phép đổi URL feed mà không đổi mẫu `BaseAuth.*`.

### Việc phải làm thêm
- `GD7-GOI-01`: cấu hình đóng gói, package validation, `release.yml`, ghi chú phát hành.
- `GD2-KHUNG-01`: thêm `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`MIT`, dòng 5.x tại ngày tra cứu 2026-11-29) vào Central Package Management cho project lõi — áp dụng từ giai đoạn 2 để `PublicAPI.Shipped.txt` có sẵn khi phát hành lần đầu; ghi vào bảng thư viện của ADR-0007.
- Tên gói template chứa từ chưa có trong danh sách trắng của từ điển — cần bổ sung từ điển (câu hỏi mở của gói ADR).
- ADR phân phối frontend dùng chung sau khi CH-18 có kết luận.

### Dòng ma trận tuân thủ bị ảnh hưởng
- `CD3-QL-22` (quản lý điểm yếu — cập nhật bản vá): bản sửa lõi phân phối bằng phiên bản package.
- `CD3-QL-12` (cung cấp mã nguồn): mã nguồn lõi ở repo base, liên kết bằng SourceLink.

## Kiểm chứng

- Tự động: job `release.yml` chạy package validation với phiên bản cơ sở; thay đổi API công khai không khai báo trong `PublicAPI.Unshipped.txt` làm build lỗi (`RS0016`, `RS0017` mức `error`).
- Tự động: job CI tạo solution thử ngoài repo tham chiếu package vừa đóng gói (feed cục bộ), build và chạy integration test khởi động host với 8 module (`GD7-GOI-01` nghiệm thu).
- Tự động: job CI `dotnet new` với `<TenDuAn>` = `DuAnThu` → build, test, lint, test kiến trúc, test từ điển, e2e đăng nhập xanh (`GD7-TEMPLATE-01` nghiệm thu).
- Tự động: test kiến trúc — không assembly `BaseAuth.Modules.*` nào có `InternalsVisibleTo` tới assembly của module khác; test đọc `nuget.config` — có `packageSourceMapping` với mẫu `BaseAuth.*` chỉ ánh xạ tới feed GitHub Packages.
- Tự động: test đọc thư mục `Migrations` của mọi module — tệp migration có ngày tạo trước tag phiên bản gần nhất không bị sửa (so sánh băm với danh sách tệp của tag).
- Thủ công: reviewer kiểm ghi chú phát hành có đủ hai mục bắt buộc; thay đổi `Contracts` trong phiên bản phụ chỉ là thêm thuộc tính tùy chọn.

## Ranh giới với rules

ADR này quyết định **hình thức phân phối, đơn vị đóng gói, chính sách phiên bản và tương thích, điểm mở rộng, nguồn feed**. Cấu hình đóng gói, nội dung template, quy trình phát hành ở `lo-trinh.md` GD7-GOI-01, GD7-TEMPLATE-01 và quy tắc CI/phát hành; tên giữ/thay ở `dat-ten.md` DT-NET-10; ranh giới module ở `kien-truc-backend.md` ADR-BE-11 và mục 6.
