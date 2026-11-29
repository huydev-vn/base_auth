# ADR-0014: Thư viện giao diện frontend — Angular Material + `@angular/cdk` + Tailwind CSS v4 thay PrimeNG

## Trạng thái
Đã chấp nhận — quản lý dự án theo ủy quyền của chủ dự án, 2026-11-29 (QD-026). Thay quyết định đã chốt ban đầu "PrimeNG + Tailwind CSS v4" do xung đột "chỉ giấy phép mở" (NTLV-GP-03 mục 6). Liên quan: ADR-0007 (QĐ 6), 0015, 0016, 0017; DT-NG-02, DT-NG-03, DT-NG-07; `lo-trinh.md` GD2-FE-01 mục 3; CH-18.

## Bối cảnh
- Frontend Angular 22, standalone, zoneless, signals, OnPush; chỉ giấy phép mở miễn phí.
- `primeng` 22.1.6 (2026-11-27) và dòng 19–21 dùng PrimeUI License: miễn phí chỉ cho tổ chức < 1 000 000 USD doanh thu, < 5 lập trình viên, < 10 nhân viên; bắt buộc khóa giấy phép; cấm phân phối lại không có OEM License (ADR-0007). base_auth là template phân phối (ADR-0017).
- Đã xác minh 2026-11-29: npm `primeng` 19–22 khai báo license `SEE LICENSE IN LICENSE.md` (PrimeUI License), không phải MIT; cấm `primeng`, `@primeuix/*`, `@primeng/*`.
- Nhu cầu: bảng phân trang/sắp xếp phía máy chủ, cây đơn vị, chọn-trong-cây, biểu mẫu, chọn ngày giờ múi giờ VN, hộp thoại, thông báo nổi, menu, breadcrumb, tải tệp, tiếng Việt + tiếng Anh, WCAG 2.1 AA.
- Tra npm 2026-11-29: `@angular/material`, `@angular/cdk` 22.3.0 (`MIT`); `ng-zorro-antd` 22.2.1 (`MIT`); `@taiga-ui/core` 5.34.1 (`Apache-2.0`); `@spartan-ng/brain` 1.11.0 (`MIT`); `tailwindcss` 4.3.5 (`MIT`).

## Phương án đã xét
- A — PrimeNG + Tailwind: giấy phép PrimeUI bị cấm (ADR-0007 QĐ 6).
- B — Angular Material + CDK + Tailwind (chọn): `MIT`, cùng nhịp phiên bản Angular, `ng update`; thiếu chọn-trong-cây, lọc theo cột.
- C — ng-zorro-antd: theme Ant tốn công, chồng CSS với Tailwind. D — Taiga UI: style riêng, peer Angular cho 22 chưa rõ. E — spartan/ui: mã thành phần thành mã của base; thiếu bảng, cây.
- Kết luận: B thắng ở nhất quán, bảo trì.

## Quyết định
1. Thư viện thành phần: `@angular/material` và `@angular/cdk`, cùng phiên bản `@angular/core`; adapter ngày `@angular/material-date-fns-adapter` với locale `vi` của `date-fns`.
2. Tailwind CSS v4 cho bố cục và tiện ích; theme Material cấu hình bằng token, token Tailwind lấy từ cùng bộ giá trị màu/khoảng cách — một nguồn sự thật. Quy ước ở quy tắc kiến trúc frontend.
3. Thành phần thiếu (chọn-trong-cây đơn vị, bộ lọc theo cột, ô tải tệp có tiến trình) dựng một lần trong `src/app/shared/` từ `@angular/cdk` và Material; tên theo DT-NG-03 (`BoLoc…`, từ điển mục 3.11).
4. Cấm thêm thư viện thành phần giao diện thứ hai khi chưa có ADR.
5. Cấm gói `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui` (ADR-0007 QĐ 6).
6. **Điều kiện quay lại PrimeNG**: chủ dự án chấp nhận giấy phép thương mại cho base và mọi dự án sau (ADR mới thay ADR-0007 QĐ 6 và ADR này), hoặc PrimeTek phát hành lại dưới giấy phép thuộc ADR-0007 QĐ 1.

## Hệ quả
- Tích cực: dự án từ base không vướng giấy phép; Angular và thư viện thành phần nâng cùng `ng update`.
- Tiêu cực: đã sửa `lo-trinh.md` GD2-FE-01 mục 3, `kien-truc-frontend.md`, `thu-vien.md` 4.2/6.1; dựng thêm thành phần `shared/` (tăng khối lượng giai đoạn 4); mặc định Material 3, cần token cho phong cách hành chính.
- Rủi ro: xung đột preflight Tailwind với Material → sắp cascade layer, kiểm thử ảnh chụp (Playwright) giai đoạn 4; thành phần `shared/` lỗi tiếp cận → Testing Library theo vai trò ARIA + kiểm tra tự động trong e2e.
- Ma trận: ASVS 5.0 V3 (không phá CSP nonce/Trusted Types); cấp độ 3 gián tiếp qua quản lý phần mềm bên thứ ba (ADR-0007).

## Kiểm chứng
- Script kiểm `src/frontend/package.json`: không có `primeng`, `@primeuix/`, `@primeng/`, `tailwindcss-primeui`; `@angular/material`, `@angular/cdk` trùng phiên bản `@angular/core`.
- Job kiểm giấy phép npm (ADR-0007).
- e2e với CSP nghiêm ngặt và Trusted Types bật: không vi phạm CSP trong console ở mọi màn hình.
- Reviewer từ chối PR thêm thư viện thành phần thứ hai không có ADR.

Ranh giới: thư mục, quy ước component, token theme, CSP/Trusted Types ở quy tắc kiến trúc frontend; tên tệp/lớp/CSS ở `dat-ten.md` mục 12.
