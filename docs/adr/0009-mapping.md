# ADR-0009: Riok.Mapperly cho ánh xạ đối tượng trong bộ nhớ, projection EF viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0003, ADR-0007; `kien-truc-backend.md` ADR-BE-06, KTB-SLICE-02, KTB-SLICE-04, KTB-AT-08; `dat-ten.md` DT-TRON-05, bảng 6.3 (`<KhaiNiem>Mapper`, `ToDto`, `ToTomTatDto`) |

## Bối cảnh

- Quyết định đã chốt: cấm AutoMapper (bản thương mại); đề xuất Riok.Mapperly.
- Hai loại ánh xạ trong base: (1) **trong bộ nhớ** — entity/aggregate sang DTO trả về sau khi ghi, `TaiKhoan` (thành viên tên tiếng Anh của Identity) sang DTO tên tiếng Việt (DT-TRON-05), DTO nội bộ sang DTO của `Contracts`; (2) **projection truy vấn** — `IQueryable` EF Core sang DTO để PostgreSQL chỉ trả cột cần thiết.
- Ràng buộc dữ liệu cá nhân (Luật Bảo vệ dữ liệu cá nhân 2025, Nghị định 13/2023): chỉ đưa ra ngoài dữ liệu cần thiết; trường nhạy cảm phải che hoặc không trả. Ánh xạ tự động theo tên có rủi ro: thêm thuộc tính nhạy cảm vào entity và DTO trùng tên là dữ liệu tự lộ ra.
- Tra cứu 2026-11-29: `Riok.Mapperly` 4.3.1 (2025-12-22), `Apache-2.0`; `Mapster` 10.0.14 (2026-11-02), `MIT`.

## Các phương án

### Phương án A — Mapperly cho mọi ánh xạ, kể cả projection `IQueryable`
- Mô tả: lớp `<KhaiNiem>Mapper` đánh dấu `[Mapper]`, sinh mã lúc biên dịch; dùng cả phương thức projection `IQueryable<TNguon>` → `IQueryable<TDich>`.
- Ưu: một công cụ cho cả hai loại; ít mã viết tay nhất; không reflection.
- Nhược: projection sinh theo tên — cột được lấy từ DB không hiện ra khi đọc handler; khó review tối thiểu hóa dữ liệu; projection kèm điều kiện phạm vi dữ liệu, cột tính toán, che dữ liệu phải chuyển vào cấu hình mapper, tách khỏi handler.

### Phương án B — Mapperly cho ánh xạ trong bộ nhớ với chế độ bắt buộc ánh xạ hai chiều; projection EF viết tay bằng `Select` trong handler (chọn)
- Mô tả: như A nhưng không dùng projection `IQueryable` của Mapperly; handler query viết `Select(x => new <KhaiNiem>Dto { … })` tường minh.
- Ưu: cột rời DB hiện rõ trong handler, reviewer kiểm được tối thiểu hóa dữ liệu; Mapperly báo lỗi biên dịch khi thuộc tính nguồn/đích chưa được ánh xạ hoặc bỏ qua tường minh.
- Nhược: projection viết tay dài hơn; hai cách ánh xạ cùng tồn tại (phân biệt rõ theo loại).

### Phương án C — Mapster
- Mô tả: ánh xạ theo quy ước, biên dịch biểu thức lúc chạy; có công cụ sinh mã tùy chọn; hỗ trợ `ProjectToType`.
- Ưu: linh hoạt, cấu hình ít; phát hành thường xuyên.
- Nhược: mặc định dùng cấu hình lúc chạy, lỗi ánh xạ lộ lúc chạy; muốn có kiểm tra lúc biên dịch phải thêm công cụ sinh mã và bước build; cùng rủi ro "tự lộ theo tên" như A.

### Phương án D — Viết tay toàn bộ, không thư viện
- Ưu: không phụ thuộc; tường minh hoàn toàn.
- Nhược: ánh xạ trong bộ nhớ lặp lại nhiều; thêm thuộc tính vào DTO mà quên gán thì trình biên dịch không báo (thuộc tính `init` không `required`); quyết định đã chốt đề xuất Mapperly.

## Đánh giá

| Tiêu chí | A — Mapperly mọi nơi | B — Mapperly + projection tay | C — Mapster | D — Viết tay |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt | Đạt |
| 2. An toàn | Trung bình: cột rời DB không hiện trong handler | Tốt: projection tường minh; mapper bắt buộc khai báo mọi thuộc tính | Trung bình: ánh xạ theo quy ước, lỗi lúc chạy | Trung bình: quên gán không bị phát hiện |
| 3. Nhất quán | Tốt | Tốt: đúng `<KhaiNiem>Mapper` của `dat-ten.md` bảng 6.3 và ADR-BE-06 (projection `Select`) | Lệch đề xuất đã chốt | Lệch đề xuất đã chốt |
| 4. Kiểm chứng được | Tốt: lỗi biên dịch | Tốt: lỗi biên dịch + review | Trung bình | Trung bình |
| 5. Bảo trì được | Tốt | Tốt | Trung bình | Trung bình: mã lặp |
| 6. Hiệu năng đủ dùng | Tốt | Tốt | Tốt sau khi biên dịch biểu thức | Tốt |
| 7. Công sức | Thấp | Trung bình | Thấp | Cao |
| Giấy phép (SPDX) | `Apache-2.0` | `Apache-2.0` | `MIT` | Không áp dụng |
| Bảo trì | 4.3.1, 2025-12-22 (tra 2026-11-29) | Như A | 10.0.14, 2026-11-02 | Không áp dụng |
| Hỗ trợ .NET 10 | Có (bộ sinh mã Roslyn) | Có | Có | Có |
| Lỗ hổng đã biết | Không có cảnh báo tại ngày tra cứu | Như A | Không có cảnh báo tại ngày tra cứu | Không áp dụng |

## Quyết định

Chọn **phương án B**. B thắng A, C, D ở tiêu chí 2; ngang A ở tiêu chí 1, 4, 5, 6; thua A ở tiêu chí 7 (không phải lý do).

1. **Ánh xạ trong bộ nhớ** dùng `Riok.Mapperly` trong lớp `<KhaiNiem>Mapper` (`public static partial class`, `[Mapper]`), đặt ở gốc project `Application` của module (KTB-SLICE-02); phương thức theo `dat-ten.md` bảng 6.3 (`ToDto`, `ToTomTatDto`).
2. **Bắt buộc ánh xạ hai chiều**: mỗi assembly `Application` khai báo mặc định Mapperly với chiến lược bắt buộc ánh xạ cả thuộc tính nguồn lẫn thuộc tính đích; thuộc tính không ánh xạ phải được bỏ qua tường minh bằng thuộc tính bỏ qua của Mapperly. Chẩn đoán "thuộc tính chưa ánh xạ" thành lỗi nhờ `TreatWarningsAsErrors`.
3. **Projection truy vấn EF** viết tay bằng `Select` sang DTO trong handler query (ADR-BE-06); **không** dùng projection `IQueryable` của Mapperly.
4. Mapper không chứa logic nghiệp vụ, không truy cập DB, không gọi dịch vụ; che dữ liệu cá nhân (`Masking`) được gọi tường minh trong handler hoặc trong phương thức ánh xạ tùy chỉnh có tên rõ, không ẩn trong cấu hình.
5. `Domain` không tham chiếu `Riok.Mapperly` (KTB-AT-08).

## Hệ quả

### Tích cực
- Thêm thuộc tính nhạy cảm vào entity mà quên quyết định có trả ra không thì build đỏ (QĐ 2).
- Reviewer thấy chính xác cột nào rời DB ở mỗi query (QĐ 3).

### Tiêu cực
- Handler query dài hơn; mỗi thuộc tính mới của DTO phải sửa projection.
- Mỗi thuộc tính không ánh xạ phải ghi thuộc tính bỏ qua, tăng mã khai báo.

### Rủi ro còn lại và biện pháp giảm thiểu
- Projection viết tay quên trường mới: integration test của slice so DTO trả về với dữ liệu seed đầy đủ trường.
- Mapperly ngừng phát hành: mã sinh ra là C# thường, có thể chuyển thành viết tay bằng cách sao chép mã sinh; ghim phiên bản (ADR-0007 QĐ 7).

### Việc phải làm thêm
- Building Blocks cung cấp mẫu khai báo mặc định Mapperly cho mỗi assembly `Application` (gói giai đoạn 2).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V14 (Data Protection): chỉ trả dữ liệu cần thiết, không lộ trường nhạy cảm.
- Ma trận dữ liệu cá nhân (NĐ 13/2023, Luật BVDLCN 2025): nguyên tắc tối thiểu hóa dữ liệu.

## Kiểm chứng

- Tự động: test đọc mã nguồn — mỗi assembly `*.Application` có khai báo mặc định Mapperly với chiến lược bắt buộc hai chiều.
- Tự động: test kiến trúc — không phương thức nào trong lớp `[Mapper]` có tham số hoặc kiểu trả về `IQueryable<>`; KTB-AT-08 (`Domain` không phụ thuộc `Riok.Mapperly`); KTB-AT-25 cấm `AutoMapper`.
- Thủ công: reviewer kiểm handler query có `Select` tường minh sang DTO; đạt khi không có `ToListAsync()` trên entity rồi mới ánh xạ (trừ handler cần aggregate đầy đủ để kiểm quy tắc).

## Ranh giới với rules

ADR này quyết định **thư viện và ranh giới giữa ánh xạ trong bộ nhớ với projection truy vấn**. Vị trí mapper, tên phương thức, cách viết handler query nằm ở `kien-truc-backend.md` mục 4 và `dat-ten.md` bảng 6.3; quy tắc che dữ liệu cá nhân nằm ở quy tắc dữ liệu cá nhân.
