# ADR-0009: Riok.Mapperly cho ánh xạ trong bộ nhớ, projection EF viết tay

## Trạng thái
Đề xuất — chờ chủ dự án duyệt (2026-11-29). Liên quan: ADR-0003, 0007; `kien-truc-backend.md` ADR-BE-06, KTB-SLICE-02, KTB-SLICE-04, KTB-AT-08; `dat-ten.md` DT-TRON-05, bảng 6.3.

## Bối cảnh
- Cấm AutoMapper (thương mại); đề xuất Riok.Mapperly.
- Hai loại ánh xạ: (1) trong bộ nhớ (entity/aggregate → DTO, `TaiKhoan` → DTO tên tiếng Việt, DTO nội bộ → DTO `Contracts`); (2) projection `IQueryable` EF Core.
- Tối thiểu hóa dữ liệu (Luật BVDLCN 2025, NĐ 13/2023): ánh xạ theo tên có thể tự lộ thuộc tính nhạy cảm mới thêm.
- Tra 2026-11-29: `Riok.Mapperly` 4.3.1 (2025-12-22, `Apache-2.0`); `Mapster` 10.0.14 (2026-11-02, `MIT`).

## Phương án đã xét
- A — Mapperly cho mọi ánh xạ kể cả projection `IQueryable`: cột rời DB không hiện trong handler, khó review tối thiểu hóa.
- B — Mapperly trong bộ nhớ (bắt buộc ánh xạ hai chiều) + projection `Select` viết tay (chọn): cột rời DB hiện rõ; thiếu ánh xạ là lỗi biên dịch.
- C — Mapster: cấu hình lúc chạy, lỗi lộ lúc chạy, cùng rủi ro tự lộ theo tên.
- D — Viết tay toàn bộ: quên gán thuộc tính DTO không bị báo.
- Kết luận: B thắng A, C, D ở an toàn.

## Quyết định
1. Ánh xạ trong bộ nhớ dùng `Riok.Mapperly` trong `<KhaiNiem>Mapper` (`public static partial class`, `[Mapper]`) ở gốc project `Application` của module (KTB-SLICE-02); phương thức `ToDto`, `ToTomTatDto` (`dat-ten.md` bảng 6.3).
2. **Bắt buộc ánh xạ hai chiều**: mỗi assembly `Application` khai báo mặc định Mapperly bắt buộc ánh xạ cả thuộc tính nguồn lẫn đích; thuộc tính không ánh xạ phải bỏ qua tường minh; chẩn đoán thành lỗi qua `TreatWarningsAsErrors`.
3. Projection EF viết tay bằng `Select` sang DTO trong handler query (ADR-BE-06); **cấm** projection `IQueryable` của Mapperly.
4. Mapper không chứa logic nghiệp vụ, không truy cập DB, không gọi dịch vụ; che dữ liệu cá nhân (`Masking`) gọi tường minh trong handler hoặc phương thức ánh xạ tùy chỉnh có tên rõ.
5. `Domain` không tham chiếu `Riok.Mapperly` (KTB-AT-08).

## Hệ quả
- Tích cực: thêm thuộc tính nhạy cảm mà chưa quyết định trả ra thì build đỏ; reviewer thấy cột rời DB ở mỗi query.
- Tiêu cực: handler query dài hơn; nhiều khai báo bỏ qua.
- Rủi ro: projection quên trường mới → integration test so DTO với dữ liệu seed đủ trường; Mapperly ngừng phát hành → mã sinh là C# thường, ghim phiên bản (ADR-0007 QĐ 7).
- Việc thêm: Building Blocks cung cấp mẫu khai báo mặc định Mapperly (gói giai đoạn 2).
- Ma trận: ASVS 5.0 V14; NĐ 13/2023, Luật BVDLCN 2025 (tối thiểu hóa dữ liệu).

## Kiểm chứng
- Test đọc mã nguồn: mỗi `*.Application` có khai báo mặc định Mapperly bắt buộc hai chiều.
- Test kiến trúc: lớp `[Mapper]` không có tham số/kiểu trả về `IQueryable<>`; KTB-AT-08; KTB-AT-25 cấm `AutoMapper`.
- Reviewer: handler query có `Select` tường minh; không `ToListAsync()` entity rồi mới ánh xạ (trừ handler cần aggregate đầy đủ để kiểm quy tắc).

Ranh giới: ADR chốt thư viện và ranh giới in-memory/projection; vị trí mapper, cách viết handler ở `kien-truc-backend.md` mục 4 và `dat-ten.md` bảng 6.3.
