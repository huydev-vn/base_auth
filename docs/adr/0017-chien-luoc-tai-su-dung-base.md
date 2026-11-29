# ADR-0017: Lõi base phân phối bằng package NuGet nội bộ có phiên bản, khung dự án bằng template `dotnet new`

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0002, 0003, 0004, 0007, 0010, 0016, 0018; `kien-truc-backend.md` ADR-BE-07, ADR-BE-11; `dat-ten.md` DT-NET-01, DT-NET-10, DT-TK-02; `lo-trinh.md` GD7-GOI-01, GD7-TEMPLATE-01, GD7-MODULEMAU-01; CH-18 |

## Bối cảnh

- Đã chốt: base_auth là bộ khung tái sử dụng; dự án mới chỉ thêm module nghiệp vụ; lõi (building blocks, security, audit) đóng gói package nội bộ; khung dự án là template `dotnet new`; repo `huydev-vn/base_auth`, CI GitHub Actions.
- Yêu cầu: bản sửa của base tới N dự án đang chạy mà không sửa tay mã base; dự án mới khởi tạo bằng một lệnh và chạy ngay (GD7-TEMPLATE-01).
- Phân loại: **lõi dùng nguyên** = `BaseAuth.BuildingBlocks.*` và 8 module hệ thống `BaseAuth.Modules.<TenModule>.{Domain,Application,Infrastructure,Contracts}` kèm migration; **khung của dự án** = solution, `<TenDuAn>.Api`/`.Bff`/`.AppHost`/`.ServiceDefaults`, test, `deploy/`, `.github/workflows/`, bản sao rules và từ điển dự án (DT-NET-10); **frontend dùng chung**: chưa chốt (CH-18), ADR này không quyết định.
- Ràng buộc: tên `BaseAuth`/`baseauth` giữ nguyên trong mọi dự án (DT-NET-10); liên module chỉ qua `Contracts` và integration event (ADR-0002, 0010); đăng ký module tường minh (ADR-BE-07); giấy phép theo ADR-0007.

## Phương án đã xét

- A. Package NuGet có phiên bản cho lõi + template cho khung — **chọn** (nâng cấp = đổi phiên bản; ranh giới base/dự án là ranh giới assembly; package validation bắt thay đổi phá vỡ).
- B. Chỉ template, sao chép mã lõi: không có đường nâng cấp, mỗi dự án thành nhánh rẽ — loại.
- C. Git submodule/subtree: nâng cấp thủ công dễ sai, không kiểm tương thích, dự án vẫn sửa được lõi — loại.
- D. Một package gộp: phá ranh giới tầng ADR-0003, test kiến trúc mất tác dụng — loại.

## Quyết định

Chọn **A**.

1. **Package lõi**: mỗi project `BaseAuth.BuildingBlocks.*` và mỗi project trong 4 project của 8 module hệ thống là **một package NuGet**, id = tên project (DT-NET-01). Migration EF nằm trong package `Infrastructure` của module. Cấm đóng gói host, AppHost, ServiceDefaults, project test.
2. **Phiên bản đồng bộ**: mọi package lõi và gói template cùng **một số SemVer** từ cùng commit có tag; template tham chiếu qua `Directory.Packages.props` (Central Package Management). Image `api`/`bff` của repo base mang cùng phiên bản (DT-TK-02).
3. **Hợp đồng tương thích** (thay đổi phá vỡ chỉ ở phiên bản chính):
   - API công khai theo dõi bằng `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`PublicAPI.Shipped.txt`/`PublicAPI.Unshipped.txt` mỗi project) và package validation .NET SDK (`EnablePackageValidation`, phiên bản cơ sở = bản phát hành gần nhất).
   - Integration event và kiểu trong `Contracts` chỉ được thêm thuộc tính tùy chọn ở phiên bản phụ; đổi tên/xóa/đổi kiểu là thay đổi phá vỡ.
   - Cấm sửa hay xóa migration đã phát hành; thay đổi schema chỉ bằng migration mới. Permission code, mã lỗi, mã tham số, mã tác vụ đã phát hành không đổi tên ở phiên bản phụ.
   - Mỗi phiên bản bắt buộc có ghi chú phát hành với mục "Thay đổi phá vỡ" và "Hướng dẫn nâng cấp" (ghi "Không có." khi không có).
4. **Điểm mở rộng của dự án** chỉ gồm: Options của module, feature flag, interface khai báo là điểm mở rộng trong `Contracts`/`Application` và thay thế bằng DI trong `Program.cs` của dự án, handler integration event trong module nghiệp vụ, tệp từ điển dự án (ADR-0016 QĐ 7). Cấm sao chép mã module hệ thống vào repo dự án để sửa; nhu cầu sửa lõi đưa về repo base thành thay đổi có phiên bản.
5. **Template**: một gói `dotnet new` sinh khung theo GD7-TEMPLATE-01, tham số `<TenDuAn>`, giữ/thay tên theo DT-NET-10. Sau khi tạo, khung thuộc dự án; nâng cấp khung hướng dẫn trong ghi chú phát hành, không tự động.
6. **Feed và chuỗi cung ứng**: phát hành lên GitHub Packages của `huydev-vn` bằng `release.yml`. `nuget.config` của base và template khai báo `packageSourceMapping`: `BaseAuth.*` chỉ từ GitHub Packages, mọi gói khác chỉ từ nuget.org. Thông tin xác thực feed chỉ qua biến môi trường/secret CI, cấm ghi vào tệp.
7. **Gỡ lỗi**: package nhúng PDB (`DebugType=embedded`) và SourceLink về commit repo base; không phát hành gói symbol riêng.
8. **Trong repo base** dùng `ProjectReference`; đóng gói chỉ trong `release.yml`. Từ GD2: cấm `InternalsVisibleTo` giữa các module; module chỉ lộ qua `Contracts` và `<TenModule>ModuleExtensions` (ADR-BE-11).
9. **Frontend dùng chung**: quyết định bằng ADR riêng sau khi CH-18 có kết luận (trước GD2-FE-01); template vẫn sinh khung frontend của dự án.

## Hệ quả

- Tích cực: bản sửa bảo mật tới mọi dự án bằng một lần nâng phiên bản + migration mới; trình biên dịch giữ ranh giới base/dự án; thay đổi phá vỡ bị phát hiện trong CI.
- Tiêu cực: mỗi thay đổi lõi phải cân nhắc tương thích (`PublicAPI.*.txt`, ghi chú phát hành, migration chỉ thêm); dự án cần token đọc feed trên máy dev và CI; nhu cầu ngoài điểm mở rộng phải chờ base.
- Rủi ro: điểm mở rộng thiếu — rà ở GD7-MODULEMAU-01, nhu cầu chưa đáp ứng ghi thành việc của base. Migration xung đột dữ liệu dự án — dự án cấm thêm bảng/cột vào schema module hệ thống (ADR-0004, KTB-DL-04), test của template kiểm. Mất quyền feed — tài liệu vận hành nêu cách sao chép package vào feed nội bộ; `packageSourceMapping` cho đổi URL feed mà giữ mẫu `BaseAuth.*`.
- Việc thêm: GD7-GOI-01 (đóng gói, package validation, `release.yml`, ghi chú phát hành); GD2-KHUNG-01 thêm `Microsoft.CodeAnalysis.PublicApiAnalyzers` (`MIT`, dòng 5.x, tra 2026-11-29) vào CPM và bảng ADR-0007; bổ sung từ điển cho tên gói template; ADR frontend dùng chung.
- Ma trận: `CD3-QL-22` (bản vá), `CD3-QL-12` (mã nguồn).

## Kiểm chứng

- `release.yml` chạy package validation; API công khai không khai báo trong `PublicAPI.Unshipped.txt` làm build lỗi (`RS0016`, `RS0017` mức `error`).
- CI tạo solution thử ngoài repo, tham chiếu package vừa đóng gói (feed cục bộ), build và integration test khởi động host với 8 module (nghiệm thu GD7-GOI-01).
- CI `dotnet new` với `<TenDuAn>` = `DuAnThu`: build, test, lint, test kiến trúc, test từ điển, e2e đăng nhập xanh (nghiệm thu GD7-TEMPLATE-01).
- Test kiến trúc: không assembly `BaseAuth.Modules.*` có `InternalsVisibleTo` tới module khác; `nuget.config` có `packageSourceMapping` với `BaseAuth.*` chỉ tới GitHub Packages.
- Test thư mục `Migrations`: tệp migration tạo trước tag gần nhất không bị sửa (so băm với danh sách tệp của tag).
- Reviewer kiểm ghi chú phát hành đủ hai mục bắt buộc; `Contracts` ở phiên bản phụ chỉ thêm thuộc tính tùy chọn.
