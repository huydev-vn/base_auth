# ADR-0021: Khóa chính là UUID phiên bản 7 do ứng dụng sinh, bọc trong Id kiểu mạnh viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0003, 0004, 0007, 0010, 0017, 0020; `csdl.md` CSDL-03, 04, 06; `dat-ten.md` DT-DB-04, bảng 6.2; `kien-truc-backend.md` KTB-DOM-03, KTB-SLICE-04; `00-nguyen-tac-lam-viec.md` (hằng UUID seed); `lo-trinh.md` GD2-BB-01, GD2-BB-03 |

## Bối cảnh

- Hai quyết định gắn nhau: (1) giá trị khóa chính và nơi sinh; (2) kiểu khóa trong C#.
- Ràng buộc:
  - Handler chỉ gọi `SaveChangesAsync` một lần (KTB-SLICE-04) nhưng domain event, outbox (ADR-0010), `Location` của `201` cần Id **trước** khi lưu.
  - Tham chiếu lỏng loại + Id một cột (CSDL-04), không khóa ngoại xuyên schema (ADR-0004 QĐ 3) — Id phải duy nhất toàn hệ thống.
  - Id trong URL: Id đoán được tăng rủi ro IDOR, Id liên tiếp lộ số lượng.
  - Bảng lớn (`nhat_ky.*`, `thong_bao.thong_diep`, `tep_tin.tep` — CSDL-12): khóa ngẫu nhiên hoàn toàn làm phân mảnh B-tree.
  - Thời gian từ `TimeProvider` (KTB-DOM-03, KTB-AT-30).
  - Hàng chục loại Id cùng là `Guid` — truyền nhầm loại không bị biên dịch bắt.
- .NET có `Guid.CreateVersion7(DateTimeOffset)` (RFC 9562); PostgreSQL có `uuid` gốc 16 byte.

## Phương án đã xét

Phần 1 — giá trị khóa:
- 1A. `bigint` identity DB: Id chỉ có sau `INSERT` (trái KTB-SLICE-04), đoán được — loại.
- 1B. UUID v4 ứng dụng: chèn ngẫu nhiên, phình chỉ mục bảng lớn — loại.
- 1C. UUID v7 do DB (`uuidv7()` PostgreSQL 18): Id chỉ có sau `INSERT`, phụ thuộc phiên bản PostgreSQL — loại.
- 1D. ULID: không phải chuẩn IETF, cần thư viện và chuyển đổi — loại.
- 1E. UUID v7 ứng dụng `Guid.CreateVersion7(thoiDiem)` — **chọn**.

Phần 2 — kiểu trong mã:
- 2A. `Guid` trực tiếp: nhầm loại Id không bị bắt, trái `dat-ten.md` bảng 6.2 — loại.
- 2B. `readonly record struct <KhaiNiem>Id(Guid Value)` viết tay + converter dùng chung — **chọn**.
- 2C. Thư viện sinh mã (`Vogen` `Apache-2.0` 8.0.7; `StronglyTypedId` `MIT` 0.2.1, 1.0 beta từ 2024-04; tra 2026-11-29): thêm phụ thuộc, rủi ro bảo trì, tên sinh ra phải đối chiếu từ điển — loại.

## Quyết định

Chọn **1E + 2B**.

1. **Mọi bảng của ta có khóa chính một cột `id uuid`** (DT-DB-04), kể cả bảng nối (CSDL-04). DB không có `DEFAULT` cho `id`; EF cấu hình `ValueGeneratedNever()`.
2. **UUID v7** sinh trong phương thức tạo của aggregate root/entity bằng `Guid.CreateVersion7(thoiDiem)`, `thoiDiem` là tham số phương thức Domain (lấy từ `TimeProvider` ở handler — KTB-DOM-03). Cấm `Guid.NewGuid()` và `Guid.CreateVersion7()` không tham số trong mã nguồn (trừ project test).
3. **Kiểu trong mã là Id kiểu mạnh** `<KhaiNiem>Id`: `readonly record struct` có đúng một thuộc tính `Guid`, khai báo trong `Domain` của module sở hữu (`dat-ten.md` bảng 6.2). Module khác tham chiếu qua `Contracts` dưới dạng `Guid` (ADR-0004 QĐ 3), cấm chia sẻ kiểu Domain giữa module.
4. **Chuyển đổi viết một lần trong Building Blocks**: value converter EF Core ↔ `uuid` (GD2-BB-03); converter JSON ↔ chuỗi UUID 36 ký tự chữ thường; ràng buộc route/query bằng `IParsable<T>`; OpenAPI là `string` `format: uuid`. Converter nhận biết Id qua interface đánh dấu trong `BaseAuth.BuildingBlocks.Domain` (tên chờ từ điển).
5. **Id không phải bí mật**: cấm dùng Id làm token, liên kết tải xuống, mã xác nhận, bằng chứng quyền; các giá trị đó là giá trị ngẫu nhiên riêng ≥ 128 bit (CSDL-04). Mọi truy cập theo Id vẫn kiểm quyền và phạm vi dữ liệu.
6. **Cấm suy thứ tự tạo từ Id**; dùng `thoi_diem_tao`, thứ tự nhật ký dùng `SoThuTu` (ADR-0020).
7. **Bảng thư viện giữ cơ chế khóa của thư viện**: `identity_user_*`, `openiddict_*`, `data_protection_keys`, bảng Quartz.NET (CSDL-04 mục cuối). `TaiKhoan` (`dinh_danh.tai_khoan`, kế thừa `IdentityUser<Guid>` theo DT-DB-07, `IdentityUserContext<TaiKhoan, Guid, …>`) là **ngoại lệ duy nhất của QĐ 3**: khóa kiểu `Guid`, giá trị vẫn do mã ta gán UUID v7 (QĐ 2), cấm provider sinh. Test CSDL-04 liệt kê ngoại lệ này đích danh.
8. **Hằng UUID** (chủ thể hệ thống, seed) khai báo một lần trong lớp hằng theo `00-nguyen-tac-lam-viec.md`; cấm UUID toàn số 0 (CSDL-06).

## Hệ quả

- Tích cực: Id có trước khi lưu (domain event, outbox, `Location`, một `SaveChangesAsync`); không đoán được, không lộ số lượng; chèn gần tuần tự; biên dịch bắt nhầm loại Id.
- Tiêu cực: khóa 16 byte; thêm một tệp Id mỗi khái niệm, converter dùng chung phải kiểm thử kỹ; Id lộ thời điểm tạo tới mili giây.
- Rủi ro: thời điểm tạo không coi là bí mật trong base — khái niệm dự án sau coi là bí mật cần ADR riêng. `Guid.NewGuid()` theo thói quen — BannedApiAnalyzers chặn ở build. Đồng hồ các bản sao lệch — không ảnh hưởng tính duy nhất (74 bit ngẫu nhiên), thứ tự không dựa vào Id (QĐ 6). Converter sai — test vòng tròn bằng reflection.
- Việc thêm: GD2-BB-01 (khung Id, interface đánh dấu), GD2-BB-03 (converter EF), GD2-BB-04 (converter JSON, route, OpenAPI); thêm `System.Guid.NewGuid()`, `System.Guid.CreateVersion7()` vào `src/backend/BannedSymbols.txt`; từ điển bổ sung tên interface đánh dấu; sửa `csdl.md` CSDL-04 Kiểm chứng ghi ngoại lệ `TaiKhoan`.
- Ma trận: `CD3-UD-10` (lớp phòng thủ bổ sung, không thay kiểm quyền); ASVS 5.0 V8.

## Kiểm chứng

- Test model EF: khóa chính mọi bảng của ta là một cột `id` `uuid`, `ValueGenerated == Never`, không `DefaultValueSql`; kiểu CLR là `readonly record struct <TenEntity>Id` có đúng một thuộc tính `Guid` (CSDL-04), trừ ngoại lệ `TaiKhoan`.
- BannedApiAnalyzers (`RS0030`) cấm `Guid.NewGuid()` và `Guid.CreateVersion7()` không tham số trong project nguồn.
- Unit test Domain: Id có nibble phiên bản `7`, biến thể RFC 9562, 48 bit đầu bằng mili giây Unix của `thoiDiem` (`FakeTimeProvider`).
- Test reflection mọi Id kiểu mạnh trong `BaseAuth.*`/`<TenDuAn>.*`: JSON → Id → JSON, chuỗi route → Id, lưu → đọc qua EF trên PostgreSQL (Testcontainers); OpenAPI mô tả mọi Id là `string` `format: uuid`.
- Test kiến trúc: kiểu Id kiểu mạnh không xuất hiện trong `Contracts` của module khác module sở hữu.
- Integration test tạo `TaiKhoan`: `id` có nibble phiên bản `7`.
