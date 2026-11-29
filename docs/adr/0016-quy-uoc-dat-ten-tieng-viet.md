# ADR-0016: Khái niệm nghiệp vụ đặt tên tiếng Việt không dấu, vai trò kỹ thuật tiếng Anh, từ điển thuật ngữ kiểm tra tự động

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0003, ADR-0004, ADR-0015, ADR-0017; `dat-ten.md` (mục 1, 2, 15, 16); `tu-dien-thuat-ngu.md` (mục 2, 4–9); `lo-trinh.md` GD2-KT-01, GD2-FE-01 |

## Bối cảnh

- Đã chốt: khái niệm nghiệp vụ tiếng Việt **không dấu** PascalCase/camelCase (`TaiKhoan`, `VaiTro`, `QuyenHan`, `DonVi`); hậu tố kỹ thuật và thuật ngữ chuẩn giữ tiếng Anh (`TaiKhoanService`, `TaoTaiKhoanHandler`, `Token`); DB snake_case theo schema module (`dinh_danh.tai_khoan`); URL kebab-case có đoạn module (`/api/v1/dinh-danh/tai-khoan`); thư mục frontend kebab-case; từ điển bắt buộc, có test; tài liệu tiếng Việt có dấu; giao diện mặc định tiếng Việt, có tiếng Anh.
- Vấn đề khi bỏ dấu: âm tiết trùng (`Ky` = ký/kỳ; `Toan` = toàn/toán; `Ma` = mã/ma); nhiều cách viết một khái niệm; nhiều agent tự đặt tên khác nhau nếu thiếu nguồn sự thật máy đọc được.
- Quy tắc thực hiện nằm ở `dat-ten.md` và `tu-dien-thuat-ngu.md`; ADR không lặp lại.

## Phương án đã xét

- A. Toàn bộ định danh tiếng Anh: một khái niệm nhiều bản dịch, lệch văn bản yêu cầu — loại.
- B. Nghiệp vụ Việt không dấu, kỹ thuật Anh, từ điển máy đọc được + test tự động — **chọn**.
- C. Tiếng Việt có dấu trong định danh: DB/URL phải trích dẫn/mã hóa, rủi ro chuẩn hóa Unicode NFC/NFD và homoglyph — loại.
- D. Như B nhưng chỉ review thủ công: không bắt được token lạ khi nhiều agent viết song song — loại.

## Quyết định

Chọn **B**.

1. **Ranh giới ngôn ngữ** theo phép thử năm bước `dat-ten.md` mục 2.1; từ tiếng Anh chỉ dùng khi thuộc danh sách trắng của từ điển mục 4 hoặc là tên do thư viện đặt.
2. **Nguồn sự thật duy nhất** cho tên khái niệm: `docs/rules/tu-dien-thuat-ngu.md` (base) và `docs/rules/tu-dien-thuat-ngu-du-an.md` (dự án); định dạng bảng máy đọc được (từ điển mục 1).
3. **Bỏ dấu theo một thuật toán duy nhất** (`dat-ten.md` mục 3); **âm tiết mơ hồ chỉ dùng trong cụm đã khai báo** (từ điển mục 5).
4. **Kiểm tra tự động bắt buộc và chặn merge**: `TuDienThuatNguTests` (backend) và `kiem-tra-tu-dien.mjs` (frontend) dùng chung một đặc tả (từ điển mục 9); cùng naming rule `.editorconfig`, analyzer, angular-eslint (`dat-ten.md` mục 15).
5. **Thuật ngữ mới vào từ điển trước khi dùng** (quy trình từ điển mục 6); agent không tự thêm thuật ngữ trong cùng commit dùng nó (DT-NEN-02).
6. **Ngoại lệ chỉ qua bảng ngoại lệ đã duyệt** (từ điển mục 7); cấm ngoại lệ tạm thời (`dat-ten.md` mục 16).
7. **Dự án sau**: template sao chép `dat-ten.md`, `tu-dien-thuat-ngu.md` và tệp từ điển dự án khung (ADR-0017); test đọc cả hai tệp. Thay `<TenDuAn>` theo DT-NET-10.
8. **Chuỗi hiển thị** (giao diện, lỗi, log, tài liệu) tiếng Việt có dấu; giao diện mặc định `vi`, có `en` qua khóa i18n (`dat-ten.md` mục 11). Định danh chỉ chứa ASCII (DT-NEN-05).

## Hệ quả

- Tích cực: tên trùng nhau từ yêu cầu tới DB; agent không đưa được tên tự đặt vào `main`; dự án sau mở rộng qua từ điển dự án.
- Tiêu cực: công dựng và duy trì test hai phía; thêm khái niệm chậm hơn; dev không biết tiếng Việt khó đọc mã.
- Rủi ro: từ đồng nghĩa ghép từ token hợp lệ (`NguoiDungTaiKhoan` thay `TaiKhoan`) — review thủ công theo DT-NEN-01 trong checklist PR. Hai bộ test hiểu đặc tả khác nhau — bộ ca kiểm thử dùng chung chạy trên cả hai, kết quả phải trùng. Từ điển mâu thuẫn — test từ điển (mục 9.2) chạy trong CI.
- Việc thêm: GD2-KT-01, GD2-FE-01 dựng test hai phía, bộ ca dùng chung, `.editorconfig`, ESLint (`dat-ten.md` mục 15); GD7 template sinh `tu-dien-thuat-ngu-du-an.md` khung.
- Ma trận (gián tiếp): `CD3-QL-10`, `CD3-QL-12`.

## Kiểm chứng

- `TuDienThuatNguTests` và `kiem-tra-tu-dien.mjs` chạy mỗi PR, thất bại chặn merge.
- Bộ ca kiểm thử dùng chung: mỗi định danh mẫu có kết quả mong đợi (đạt hoặc bước A–E thất bại); hai bộ cài đặt trùng kết quả.
- Test bản thân từ điển (mục 9.2) trên tệp base và tệp dự án.
- Naming rule `.editorconfig` mức `error`, angular-eslint, `@typescript-eslint/naming-convention` (`dat-ten.md` mục 15).
- Checklist PR: reviewer kiểm tên kiểu, bảng, cột, đoạn URL mới theo DT-NEN-01 và DT-NEN-06.
