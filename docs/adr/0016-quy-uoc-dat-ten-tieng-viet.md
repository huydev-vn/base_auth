# ADR-0016: Khái niệm nghiệp vụ đặt tên bằng tiếng Việt không dấu, vai trò kỹ thuật bằng tiếng Anh, có từ điển thuật ngữ kiểm tra tự động

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0003, ADR-0004, ADR-0015, ADR-0017; `dat-ten.md` (toàn bộ, đặc biệt mục 1, 2, 15, 16); `tu-dien-thuat-ngu.md` (mục 2, 4, 5, 6, 7, 8, 9); `00-nguyen-tac-lam-viec.md`; `lo-trinh.md` GD2-KT-01, GD2-FE-01 |

## Bối cảnh

- Quyết định đã chốt (trích nguyên ý): khái niệm nghiệp vụ dùng tiếng Việt **không dấu** dạng PascalCase/camelCase (`NguoiDung`, `VaiTro`, `QuyenHan`, `DonVi`); hậu tố kỹ thuật và thuật ngữ chuẩn giữ tiếng Anh (`NguoiDungService`, `VaiTroController`, `TaoNguoiDungHandler`, `Token`, `Session`, `Middleware`); DB snake_case không dấu theo schema module (`dinh_danh.nguoi_dung`); URL kebab-case (`/api/v1/nguoi-dung`); thư mục frontend kebab-case; **có từ điển thuật ngữ bắt buộc, có test kiểm tra**; không trộn `UserService` với `NguoiDungService`; tài liệu tiếng Việt có dấu; giao diện mặc định tiếng Việt, có tiếng Anh.
- Lý do của quyết định từ phía nghiệp vụ: base phục vụ hệ thống của cơ quan, đơn vị Việt Nam; người đặt yêu cầu, người nghiệm thu và tài liệu pháp lý (Nghị định 85/2016, Thông tư 12/2022, Nghị định 13/2023) dùng thuật ngữ tiếng Việt. Một khái niệm có tên giống nhau từ văn bản yêu cầu tới bảng DB giảm lỗi dịch nghĩa (ví dụ "đơn vị" dịch thành `Unit`, `Department`, `Organization` ở ba chỗ khác nhau).
- Vấn đề phải giải quyết khi bỏ dấu: nhiều âm tiết trùng nhau khi bỏ dấu (`Ky` là "ký" hoặc "kỳ"; `Toan` là "toàn" hoặc "toán"; `Ma` là "mã" hoặc "ma"); nhiều cách viết cho một khái niệm (`NguoiDung`/`NguoiSuDung`); nhiều AI agent cùng viết mã sẽ tự đặt tên khác nhau nếu không có nguồn sự thật máy đọc được.
- ADR này ghi lại quyết định và lý do để quyết định đã chốt có đánh giá phương án theo NTLV-GP-01; **quy tắc thực hiện đã có đầy đủ** ở `dat-ten.md` và `tu-dien-thuat-ngu.md`, ADR không lặp lại.

## Các phương án

### Phương án A — Toàn bộ định danh bằng tiếng Anh, tài liệu tiếng Việt
- Ưu: thống nhất với tên của thư viện và framework; công cụ (analyzer, lint, gợi ý mã) hiểu từ tiếng Anh; dev nước ngoài đọc được.
- Nhược: mỗi khái niệm nghiệp vụ phải dịch, và cùng một khái niệm có nhiều bản dịch giữa người viết (ví dụ "phạm vi dữ liệu", "đơn vị", "phân công vai trò"); khoảng cách giữa văn bản yêu cầu/nghiệm thu tiếng Việt và mã; trái quyết định đã chốt.

### Phương án B — Nghiệp vụ tiếng Việt không dấu, kỹ thuật tiếng Anh, từ điển máy đọc được và test tự động (chọn)
- Ưu: đúng quyết định đã chốt; tên trong mã trùng tên trong yêu cầu; phép thử năm bước (`dat-ten.md` mục 2.1) quyết định một từ thuộc tiếng Việt hay tiếng Anh một cách kiểm chứng được; từ điển máy đọc được cho phép test bắt token lạ, từ cấm, âm tiết mơ hồ ngoài cụm được phép.
- Nhược: chi phí dựng và duy trì từ điển, test từ điển ở cả backend và frontend; mọi khái niệm mới phải qua quy trình bổ sung từ điển trước khi viết mã; tên dài hơn tiếng Anh.

### Phương án C — Như B nhưng định danh tiếng Việt **có dấu** (C# và TypeScript cho phép ký tự Unicode trong định danh)
- Ưu: không mơ hồ khi bỏ dấu (`Ký` khác `Kỳ`); đọc tự nhiên.
- Nhược: PostgreSQL yêu cầu trích dẫn định danh không ASCII trong nhiều công cụ, URL phải mã hóa phần trăm; dạng chuẩn hóa Unicode (NFC/NFD) khác nhau giữa hệ điều hành và trình soạn thảo làm hai định danh trông giống nhau nhưng khác nhau; bàn phím và công cụ dòng lệnh trên Windows/Linux xử lý không đồng nhất; trái quyết định đã chốt ("không dấu").

### Phương án D — Như B nhưng chỉ kiểm bằng review thủ công, không có test từ điển
- Ưu: không tốn công dựng test; linh hoạt khi đặt tên.
- Nhược: nhiều agent viết song song, review thủ công không bắt được token lạ một cách tin cậy; trái quyết định đã chốt ("có test kiểm tra").

## Đánh giá

| Tiêu chí | A — Toàn tiếng Anh | B — Việt không dấu + từ điển + test | C — Việt có dấu | D — B không test |
|---|---|---|---|---|
| 1. Đúng | Đạt về kỹ thuật; khái niệm có nhiều bản dịch | Đạt: một khái niệm một tên (DT-NEN-01) | Đạt; rủi ro chuẩn hóa Unicode | Đạt khi review không sót |
| 2. An toàn | Trung bình: dịch sai khái niệm an ninh (ví dụ "tạm khóa" và "khóa") dẫn tới cài đặt sai | Tốt: khái niệm an ninh có định nghĩa trong từ điển | Kém: định danh trông giống nhau nhưng khác mã điểm (homoglyph) | Trung bình |
| 3. Nhất quán | Trái quyết định đã chốt | Đúng quyết định đã chốt | Trái quyết định đã chốt | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Trung bình: không có nguồn bản dịch chuẩn | Tốt: test từ điển, analyzer, lint (`dat-ten.md` mục 15) | Trung bình | Kém |
| 5. Bảo trì được | Trung bình | Tốt: dự án sau thêm thuật ngữ vào tệp từ điển dự án | Kém: công cụ và DB | Kém: tên trôi dần |
| 6. Hiệu năng đủ dùng | Không áp dụng | Không áp dụng (test chạy trong CI) | Không áp dụng | Không áp dụng |
| 7. Công sức | Thấp | Cao: dựng test, duy trì từ điển | Trung bình | Thấp |

## Quyết định

Chọn **phương án B**. B thắng A ở tiêu chí 2, 3, 5; thắng C ở tiêu chí 2, 3, 5; thắng D ở tiêu chí 3, 4, 5. B thua A và D ở tiêu chí 7 — không phải lý do.

1. **Ranh giới ngôn ngữ** xác định bằng phép thử năm bước của `dat-ten.md` mục 2.1; từ tiếng Anh chỉ được dùng khi thuộc danh sách trắng của từ điển mục 4 hoặc là tên do thư viện đặt mà ta kế thừa/gọi.
2. **Nguồn sự thật duy nhất** cho tên khái niệm nghiệp vụ là `docs/rules/tu-dien-thuat-ngu.md` (của base) và `docs/rules/tu-dien-thuat-ngu-du-an.md` (của dự án tạo từ template); hai tệp có định dạng bảng máy đọc được (từ điển mục 1).
3. **Bỏ dấu theo một thuật toán duy nhất** (`dat-ten.md` mục 3) và **âm tiết mơ hồ chỉ được dùng trong cụm đã khai báo** (từ điển mục 5) — đây là biện pháp bù cho nhược điểm chính của "không dấu".
4. **Kiểm tra tự động là bắt buộc và chặn merge**: test từ điển backend (`TuDienThuatNguTests`) và script frontend (`kiem-tra-tu-dien.mjs`) dùng chung một đặc tả (từ điển mục 9); cùng với naming rule `.editorconfig`, analyzer và angular-eslint theo `dat-ten.md` mục 15.
5. **Thuật ngữ mới vào từ điển trước khi dùng**, theo quy trình từ điển mục 6; agent viết mã không tự thêm thuật ngữ trong cùng commit dùng nó (DT-NEN-02).
6. **Ngoại lệ chỉ qua bảng ngoại lệ đã duyệt** của từ điển mục 7; không có ngoại lệ tạm thời (`dat-ten.md` mục 16).
7. **Áp dụng cho dự án sau**: template sao chép `dat-ten.md`, `tu-dien-thuat-ngu.md` và tệp từ điển dự án khung (ADR-0017); test từ điển đọc cả hai tệp. Tên giữ `BaseAuth`/thay `<TenDuAn>` theo DT-NET-10.
8. **Chuỗi hiển thị** (giao diện, thông điệp lỗi, log, tài liệu) viết tiếng Việt có dấu; giao diện mặc định `vi`, có `en` qua khóa i18n (`dat-ten.md` mục 11). Định danh không bao giờ chứa ký tự ngoài ASCII (DT-NEN-05).

## Hệ quả

### Tích cực
- Tên trong yêu cầu, giao diện, API, mã, DB trùng nhau; nghiệm thu đối chiếu trực tiếp.
- Agent viết mã không thể đưa tên tự đặt vào `main` mà test không phát hiện (token lạ, từ cấm, âm tiết mơ hồ).
- Dự án sau mở rộng từ vựng qua tệp từ điển dự án mà không sửa từ điển base.

### Tiêu cực
- Công dựng test từ điển hai phía (backend, frontend) ở giai đoạn 2 và duy trì đặc tả chung.
- Mỗi khái niệm mới phải qua một bước bổ sung từ điển có review trước khi viết mã — chậm hơn khi khám phá.
- Dev không biết tiếng Việt khó đọc mã.

### Rủi ro còn lại và biện pháp giảm thiểu
- Từ đồng nghĩa ghép hoàn toàn từ token hợp lệ (ví dụ `NguoiDungTaiKhoan` thay `TaiKhoan`) không bị test bắt: review thủ công bắt buộc theo DT-NEN-01 trong checklist PR.
- Hai bộ cài đặt test (C# và JavaScript) hiểu đặc tả khác nhau: bộ ca kiểm thử dùng chung (tệp dữ liệu định danh mẫu đạt/không đạt) chạy trên cả hai; kết quả phải trùng nhau.
- Từ điển phình to và mâu thuẫn: test kiểm bản thân từ điển (từ điển mục 9.2) chạy trong CI.

### Việc phải làm thêm
- Giai đoạn 2 (`GD2-KT-01`, `GD2-FE-01`): dựng test từ điển hai phía, bộ ca kiểm thử dùng chung, cấu hình `.editorconfig` và ESLint theo `dat-ten.md` mục 15.
- Giai đoạn 7: template sinh tệp `tu-dien-thuat-ngu-du-an.md` khung.

### Dòng ma trận tuân thủ bị ảnh hưởng
- Không có dòng yêu cầu trực tiếp. Gián tiếp: `CD3-QL-10` (tài liệu thiết kế hệ thống — thuật ngữ thống nhất giữa tài liệu và mã), `CD3-QL-12` (mã nguồn bàn giao đọc được theo thuật ngữ nghiệp vụ).

## Kiểm chứng

- Tự động: `TuDienThuatNguTests` và `kiem-tra-tu-dien.mjs` chạy trong CI mỗi PR, thất bại chặn merge (từ điển mục 9).
- Tự động: bộ ca kiểm thử dùng chung — mỗi định danh mẫu có kết quả mong đợi (đạt hoặc bước A–E thất bại); cả hai bộ cài đặt cho kết quả trùng nhau.
- Tự động: test bản thân từ điển (từ điển mục 9.2) trên cả tệp base và tệp dự án.
- Tự động: naming rule `.editorconfig` mức `error`, angular-eslint, `@typescript-eslint/naming-convention` theo `dat-ten.md` mục 15.
- Thủ công: checklist PR — reviewer kiểm mọi tên kiểu, bảng, cột, đoạn URL mới theo DT-NEN-01 (không tìm được định danh từ điển cùng nghĩa) và DT-NEN-06 (thứ tự từ).

## Ranh giới với rules

ADR này quyết định **ngôn ngữ của định danh, việc có từ điển máy đọc được và việc kiểm tra tự động chặn merge**. Cách viết từng loại tên ở `dat-ten.md`; danh sách thuật ngữ, danh sách trắng, âm tiết hạn chế, từ cấm, quy trình bổ sung và đặc tả thuật toán kiểm tra ở `tu-dien-thuat-ngu.md`.
