# ADR-0014: Thư viện giao diện frontend — Angular Material + `@angular/cdk` + Tailwind CSS v4 thay PrimeNG

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt (lệch quyết định đã chốt "PrimeNG + Tailwind CSS v4" vì xung đột với quyết định đã chốt "chỉ giấy phép mở"; NTLV-GP-03 mục 6) |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0007 (QĐ 6), ADR-0015, ADR-0016, ADR-0017; `dat-ten.md` mục 12 (DT-NG-02, DT-NG-03, DT-NG-07); `lo-trinh.md` GD2-FE-01 mục 3; quy tắc kiến trúc frontend; câu hỏi mở CH-18 |

## Bối cảnh

- Quyết định đã chốt: frontend Angular 22, standalone, zoneless, signals, OnPush; thư viện giao diện "PrimeNG + Tailwind CSS v4 + `@angular/cdk`"; **đồng thời** "CHỈ giấy phép mở miễn phí (MIT/Apache/BSD)".
- **Xung đột phát hiện ngày 2026-11-29** (chi tiết ở ADR-0007, mục Bối cảnh): gói `primeng` 22.1.6 (2026-11-27) và các dòng 19, 20, 21 trên npm khai báo "SEE LICENSE IN LICENSE.md"; tệp giấy phép là PrimeUI License — miễn phí chỉ cho tổ chức dưới 1 000 000 USD doanh thu, dưới 5 lập trình viên, dưới 10 nhân viên; bắt buộc khóa giấy phép (thiếu/hết hạn có thể hiển thị thông báo); cấm phân phối lại để bên thứ ba phát triển với nó nếu không có OEM License. base_auth là template phân phối cho mọi dự án sau (ADR-0017) và cho các đơn vị không đủ điều kiện Community. Không thể vừa dùng PrimeNG bản hỗ trợ Angular 22 vừa giữ "chỉ giấy phép mở".
- Nhu cầu giao diện của một hệ thống quản trị: bảng dữ liệu phân trang/sắp xếp phía máy chủ, cây (cây đơn vị), chọn trong cây, biểu mẫu với kiểm tra hợp lệ, chọn ngày giờ theo múi giờ Việt Nam, hộp thoại, thông báo nổi, menu điều hướng, đường dẫn điều hướng, tải tệp, tiếng Việt mặc định có tiếng Anh, khả năng tiếp cận (WCAG 2.1 AA).
- Tra cứu npm ngày 2026-11-29: `@angular/material` 22.3.0 và `@angular/cdk` 22.3.0 (2026-11-18, `MIT`); `ng-zorro-antd` 22.2.1 (2026-11-20, `MIT`, peer `@angular/core` ^22.0.0); `@taiga-ui/core` 5.34.1 (2026-11-28, `Apache-2.0`, peer `@angular/core` ≥ 19); `@spartan-ng/brain` 1.11.0 (2026-11-27, `MIT`); `tailwindcss` 4.3.5 (2026-11-25, `MIT`).

## Các phương án

### Phương án A — Giữ PrimeNG + Tailwind CSS v4 (đúng chữ quyết định đã chốt)
- Ưu: bộ thành phần quản trị đầy đủ nhất (bảng có lọc, cây chọn, tải tệp, lịch); có plugin Tailwind; nhiều mẫu giao diện.
- Nhược: giấy phép PrimeUI (thương mại, khóa giấy phép, giới hạn phân phối lại) — bị cấm bởi ADR-0007 QĐ 6; từ bản 22, thành phần biểu đồ và trình soạn thảo bị đánh dấu ngừng hỗ trợ để chuyển sang gói trả phí (theo bài viết công khai về PrimeNG 22, chưa đối chiếu nguồn chính thức).

### Phương án B — Angular Material + `@angular/cdk` + Tailwind CSS v4 (chọn)
- Ưu: `MIT`; do đội Angular của Google phát triển, phát hành cùng nhịp phiên bản Angular (22.3.0 trùng phiên bản scaffold); thiết kế cho zoneless và OnPush; khả năng tiếp cận được kiểm thử bởi đội Angular; `ng update` có schematic nâng cấp; bộ điều hợp ngày `@angular/material-date-fns-adapter` khớp `date-fns` đã chốt; `@angular/cdk` vốn đã trong quyết định.
- Nhược: ít thành phần quản trị hơn PrimeNG/ng-zorro — không có chọn-trong-cây, bảng không có lọc theo cột dựng sẵn; ngôn ngữ thiết kế Material 3 phải được điều chỉnh bằng token để có giao diện hành chính; phối hợp theme Material với Tailwind cần quy ước (biến CSS hệ thống của Material ánh xạ vào token Tailwind).

### Phương án C — ng-zorro-antd + Tailwind CSS v4
- Ưu: `MIT`; bộ thành phần quản trị phong phú (bảng có lọc, chọn trong cây, tải tệp, mô tả); có sẵn gói ngôn ngữ tiếng Việt; phát hành theo phiên bản Angular (22.2.1).
- Nhược: theme dựa trên hệ thống thiết kế Ant Design, tùy biến sâu tốn công; chồng chéo CSS nền với Tailwind; do cộng đồng duy trì, mức độ hỗ trợ zoneless/OnPush trên toàn bộ thành phần chưa được đối chiếu với tài liệu chính thức tại ngày tra cứu.

### Phương án D — Taiga UI + Tailwind CSS v4
- Ưu: `Apache-2.0`; thành phần phong phú, chú trọng khả năng tiếp cận; phát hành rất đều.
- Nhược: hệ thống style riêng mạnh, chồng chéo với Tailwind; cộng đồng nhỏ hơn ở Việt Nam; peer dependency `@angular/core >= 19` không cam kết tường minh cho Angular 22.

### Phương án E — spartan/ui (brain + helm) trên Tailwind CSS v4
- Ưu: `MIT`; thiết kế cho Tailwind từ đầu; thành phần giao diện được sao chép vào repo nên toàn quyền sửa.
- Nhược: mã thành phần trở thành mã của base phải tự bảo trì và tự vá; thiếu bảng dữ liệu và cây hoàn chỉnh; dự án trẻ hơn.

## Đánh giá

| Tiêu chí | A — PrimeNG | B — Material + CDK | C — ng-zorro-antd | D — Taiga UI | E — spartan/ui |
|---|---|---|---|---|---|
| 1. Đúng | Đạt đầy đủ | Đạt; chọn-trong-cây và lọc theo cột dựng bằng CDK trong `shared/` | Đạt đầy đủ | Đạt | Đạt một phần; bảng/cây phải tự làm |
| 2. An toàn | Trung bình: khóa giấy phép có hành vi ngoài kiểm soát | Tốt: không dùng `innerHTML` không kiểm soát, tương thích CSP nonce/Trusted Types của Angular | Tốt | Tốt | Tốt |
| 3. Nhất quán | Trái ADR-0007/quyết định "chỉ giấy phép mở" | Đúng zoneless/signals/OnPush, dùng `@angular/cdk` đã chốt; lệch chữ "PrimeNG" | Lệch chữ "PrimeNG"; zoneless chưa đối chiếu | Lệch chữ "PrimeNG" | Lệch chữ "PrimeNG" |
| 4. Kiểm chứng được | Tốt | Tốt: có component harness cho test (Vitest, Testing Library) | Tốt | Tốt | Trung bình |
| 5. Bảo trì được | Kém: phụ thuộc giấy phép thương mại | Tốt: cùng nhịp Angular, schematic nâng cấp | Trung bình | Trung bình | Kém: base giữ mã thành phần |
| 6. Hiệu năng đủ dùng | Đủ | Đủ | Đủ | Đủ | Tốt |
| 7. Công sức | Thấp | Trung bình | Thấp | Trung bình | Cao |
| Giấy phép (SPDX) | PrimeUI License (không phải SPDX mở) | `MIT` | `MIT` | `Apache-2.0` | `MIT` |
| Bảo trì (tra 2026-11-29) | 22.1.6, 2026-11-27 | 22.3.0, 2026-11-18 | 22.2.1, 2026-11-20 | 5.34.1, 2026-11-28 | 1.11.0, 2026-11-27 |
| Hỗ trợ Angular 22 | Có | Có (cùng phiên bản) | Có (peer ^22.0.0) | Không cam kết tường minh | Không đối chiếu |
| Lỗ hổng đã biết | Không đánh giá (bị loại) | Không có cảnh báo `npm audit` tại ngày tra cứu; kiểm lại ở GD2 | Không đánh giá sâu | Không đánh giá sâu | Không đánh giá sâu |

## Quyết định

Chọn **phương án B**. A bị loại ở tiêu chí 3 (trái quyết định "chỉ giấy phép mở" và ADR-0007) và 5. B ngang C ở tiêu chí 1, 2, 4, 6; B thắng C ở tiêu chí 3 (zoneless/OnPush được bảo đảm bởi chính đội Angular, dùng `@angular/cdk` đã chốt) và 5 (cùng nhịp phát hành Angular); C chỉ hơn B ở tiêu chí 7 — không phải lý do. B thắng D ở tiêu chí 3, 5; thắng E ở tiêu chí 1, 5.

1. Thư viện thành phần: `@angular/material` và `@angular/cdk`, cùng phiên bản với `@angular/core`; bộ điều hợp ngày `@angular/material-date-fns-adapter` với locale `vi` của `date-fns`.
2. Tailwind CSS v4 dùng cho bố cục và tiện ích; theme Material cấu hình bằng token (biến CSS hệ thống của Material) và token Tailwind được định nghĩa từ cùng một bộ giá trị màu/khoảng cách — một nguồn sự thật cho màu sắc. Quy ước cụ thể thuộc quy tắc kiến trúc frontend.
3. Thành phần còn thiếu (chọn-trong-cây cho đơn vị, bộ lọc theo cột của bảng, ô tải tệp có tiến trình) được dựng một lần trong `src/app/shared/` từ `@angular/cdk` và thành phần Material; tên theo DT-NG-03 (`BoLoc…`, loại giao diện của từ điển mục 3.11).
4. Không thêm thư viện thành phần giao diện thứ hai; muốn thêm phải có ADR.
5. Cấm gói `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui` (ADR-0007 QĐ 6).
6. **Điều kiện quay lại PrimeNG**: chủ dự án quyết định chấp nhận giấy phép thương mại cho base và mọi dự án sau (bằng ADR mới thay thế ADR-0007 QĐ 6 và ADR này), hoặc PrimeTek phát hành lại PrimeNG dưới giấy phép thuộc ADR-0007 QĐ 1.

## Hệ quả

### Tích cực
- Mọi dự án tạo từ base dùng giao diện không vướng giấy phép.
- Nâng Angular và thư viện thành phần cùng một lệnh `ng update`.

### Tiêu cực
- Lệch chữ quyết định đã chốt; phải sửa `lo-trinh.md` GD2-FE-01 mục 3 và quy tắc kiến trúc frontend sau khi duyệt.
- Phải dựng thêm thành phần `shared/` (QĐ 3) — tăng khối lượng giai đoạn 4.
- Giao diện mặc định mang phong cách Material 3; cần thiết kế token cho phong cách hành chính.

### Rủi ro còn lại và biện pháp giảm thiểu
- Xung đột CSS nền (preflight) của Tailwind với Material: sắp thứ tự cascade layer; kiểm thử ảnh chụp giao diện (Playwright) cho các thành phần chính ở giai đoạn 4.
- Thành phần `shared/` tự dựng có lỗi khả năng tiếp cận: test bằng Testing Library theo vai trò ARIA và kiểm tra tự động khả năng tiếp cận trong e2e.

### Việc phải làm thêm
- Chủ dự án duyệt lệch quyết định.
- Cập nhật quy tắc kiến trúc frontend và `lo-trinh.md` GD2-FE-01 theo ADR này.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V3 (Web Frontend Security): thư viện thành phần không phá CSP nonce/Trusted Types.
- Ma trận cấp độ 3: không có dòng trực tiếp; gián tiếp qua quản lý phần mềm bên thứ ba (ADR-0007).

## Kiểm chứng

- Tự động: script kiểm `src/frontend/package.json` — không có `primeng`, `@primeuix/`, `@primeng/`, `tailwindcss-primeui`; phiên bản `@angular/material` và `@angular/cdk` trùng phiên bản `@angular/core`.
- Tự động: job kiểm giấy phép npm (ADR-0007).
- Tự động: e2e chạy với CSP nghiêm ngặt và Trusted Types bật — không có vi phạm CSP trong console ở mọi màn hình của bộ e2e.
- Thủ công: reviewer từ chối PR thêm thư viện thành phần giao diện thứ hai không có ADR.

## Ranh giới với rules

ADR này quyết định **thư viện thành phần giao diện và cách phối hợp với Tailwind ở mức nguyên tắc**. Cấu trúc thư mục, quy ước component, token theme, CSP/Trusted Types nằm ở quy tắc kiến trúc frontend; tên tệp, lớp, CSS ở `dat-ten.md` mục 12.
