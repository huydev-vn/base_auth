# ADR-0021: Khóa chính là UUID phiên bản 7 do ứng dụng sinh, bọc trong Id kiểu mạnh viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0003, ADR-0004, ADR-0007, ADR-0010, ADR-0017, ADR-0020; `csdl.md` CSDL-03, CSDL-04, CSDL-06; `dat-ten.md` DT-DB-04, bảng 6.2; `kien-truc-backend.md` KTB-DOM-03, KTB-SLICE-04; `api.md` (Id trong URL, `Location`); `00-nguyen-tac-lam-viec.md` (hằng UUID của seed); `lo-trinh.md` GD2-BB-01, GD2-BB-03 |

## Bối cảnh

- Vấn đề gồm hai quyết định gắn với nhau: (1) **giá trị** khóa chính của mọi bảng của ta là gì và sinh ở đâu; (2) **kiểu** của khóa trong mã C#.
- Yêu cầu từ các quyết định khác:
  - Handler chỉ gọi `SaveChangesAsync` một lần (KTB-SLICE-04), nhưng domain event, bản ghi outbox (ADR-0010) và header `Location` của `201` cần Id của đối tượng mới **trước** khi lưu.
  - Nhật ký kiểm toán và tệp tham chiếu đối tượng bằng cặp loại đối tượng + Id một cột (CSDL-04); không có khóa ngoại xuyên schema (ADR-0004 QĐ 3) — Id phải duy nhất toàn hệ thống để tham chiếu lỏng không nhầm.
  - Id xuất hiện trong URL (`/api/v1/phan-quyen/vai-tro/{vaiTroId}`): Id dễ đoán làm tăng rủi ro dò đối tượng (IDOR) khi có lỗi phân quyền; Id liên tiếp lộ số lượng bản ghi.
  - Bảng tăng trưởng lớn (`nhat_ky.*`, `thong_bao.thong_diep`, `tep_tin.tep` — CSDL-12): giá trị khóa ngẫu nhiên hoàn toàn làm chỉ mục B-tree phân mảnh.
  - Thời gian lấy từ `TimeProvider`, không đọc đồng hồ hệ thống trực tiếp (KTB-DOM-03, KTB-AT-30) — để test xác định được.
  - Có hàng chục loại Id (ví dụ `VaiTroId`, `DonViId`, `PhienDangNhapId`); truyền nhầm `DonViId` vào chỗ cần `VaiTroId` khi cả hai là `Guid` là lỗi phân quyền tiềm ẩn mà trình biên dịch không bắt.
- .NET 9 trở lên có `Guid.CreateVersion7(DateTimeOffset)` theo RFC 9562; PostgreSQL có kiểu `uuid` gốc 16 byte.

## Các phương án

### Phần 1 — Giá trị khóa

#### Phương án 1A — `bigint` identity do DB sinh
- Ưu: 8 byte, chỉ mục gọn, chèn tuần tự; dễ đọc khi gỡ lỗi.
- Nhược: Id chỉ có sau `INSERT` — trái KTB-SLICE-04 khi cần Id trong domain event/outbox; liên tiếp, đoán được, lộ số lượng; không duy nhất giữa các bảng nên tham chiếu lỏng (loại + Id) dễ nhầm khi sai loại.

#### Phương án 1B — UUID v4 (`Guid.NewGuid()`) do ứng dụng sinh
- Ưu: biết Id trước khi lưu; 122 bit ngẫu nhiên, không đoán được; duy nhất toàn hệ thống.
- Nhược: chèn rơi vào vị trí ngẫu nhiên của chỉ mục B-tree — tách trang, phình chỉ mục, cache kém trên bảng lớn; không sắp được theo thời gian tạo.

#### Phương án 1C — UUID v7 do hàm DB sinh (`uuidv7()` của PostgreSQL 18)
- Ưu: sắp theo thời gian, không cần mã ứng dụng.
- Nhược: Id chỉ có sau `INSERT` (cùng nhược điểm 1A về KTB-SLICE-04); phụ thuộc phiên bản PostgreSQL chính; không kiểm soát được thời điểm bằng `TimeProvider` trong test.

#### Phương án 1D — ULID
- Ưu: sắp theo thời gian, biểu diễn chuỗi ngắn hơn.
- Nhược: không phải chuẩn IETF; cần thư viện ngoài và chuyển đổi sang `uuid` khi lưu; UUID v7 có cùng tính chất và là chuẩn.

#### Phương án 1E — UUID v7 do ứng dụng sinh bằng `Guid.CreateVersion7(thoiDiem)` (chọn)
- Ưu: biết Id trước khi lưu; 48 bit đầu là mốc thời gian mili giây nên giá trị mới chèn gần cuối chỉ mục; 74 bit ngẫu nhiên, không đoán được; duy nhất toàn hệ thống; có sẵn trong .NET, không thêm gói; thời điểm lấy từ `TimeProvider` nên test xác định được phần thời gian.
- Nhược: 16 byte (gấp đôi `bigint`); Id lộ thời điểm tạo tới mili giây; nhiều bản sao Api sinh trong cùng mili giây không bảo đảm thứ tự tuyệt đối giữa chúng (chỉ gần tuần tự).

### Phần 2 — Kiểu khóa trong mã

#### Phương án 2A — Dùng trực tiếp `Guid`
- Ưu: không cần mã thêm, không cần converter.
- Nhược: truyền nhầm Id của khái niệm này cho khái niệm khác không bị trình biên dịch bắt; chữ ký phương thức `(Guid, Guid)` không tự mô tả.

#### Phương án 2B — Id kiểu mạnh viết tay `readonly record struct <KhaiNiem>Id(Guid Value)` với converter dùng chung trong Building Blocks (chọn)
- Ưu: trình biên dịch bắt nhầm loại Id; `struct` không cấp phát heap; không thêm gói; converter EF, JSON, ràng buộc tham số route viết một lần cho mọi Id theo quy ước.
- Nhược: mỗi khái niệm thêm một tệp nhỏ; converter dùng chung phải tự viết và kiểm thử; cần cấu hình OpenAPI để Id hiển thị là chuỗi `uuid`.

#### Phương án 2C — Id kiểu mạnh sinh bằng thư viện source generator (`Vogen` `Apache-2.0`, bản ổn định 8.0.7; `StronglyTypedId` `MIT`, bản ổn định 0.2.1, dòng 1.0 vẫn ở beta từ 2024-04 — tra nuget.org 2026-11-29)
- Ưu: sinh sẵn converter EF, JSON, `TypeConverter`; ít mã viết tay.
- Nhược: thêm phụ thuộc cho một lượng mã nhỏ; `StronglyTypedId` không có bản ổn định mới từ 2024 (rủi ro bảo trì); `Vogen` áp mô hình value object riêng (giá trị mặc định không hợp lệ, phương thức `From`) và tên thành viên sinh ra bằng tiếng Anh phải đối chiếu với từ điển; hành vi mã sinh thay đổi theo phiên bản thư viện.

## Đánh giá

| Tiêu chí | 1A — `bigint` | 1B — UUID v4 | 1C — UUID v7 DB | 1D — ULID | 1E — UUID v7 ứng dụng |
|---|---|---|---|---|---|
| 1. Đúng | Không đạt KTB-SLICE-04 | Đạt | Không đạt KTB-SLICE-04 | Đạt | Đạt |
| 2. An toàn | Kém: đoán được, lộ số lượng | Tốt | Tốt | Tốt | Tốt; lộ thời điểm tạo (không phải bí mật) |
| 3. Nhất quán | Trái tham chiếu loại + Id một cột | Tốt | Lệch `TimeProvider` | Lệch chuẩn `uuid` | Tốt: `TimeProvider`, kiểu `uuid` gốc |
| 4. Kiểm chứng được | Tốt | Trung bình: Id không xác định trong test | Kém | Trung bình | Tốt: phần thời gian xác định theo `FakeTimeProvider` |
| 5. Bảo trì được | Tốt | Tốt | Phụ thuộc phiên bản PostgreSQL | Thêm thư viện | Tốt: có sẵn trong .NET |
| 6. Hiệu năng đủ dùng | Tốt nhất | Kém trên bảng lớn | Tốt | Tốt | Tốt |
| 7. Công sức | Thấp | Thấp | Thấp | Trung bình | Thấp |

| Tiêu chí | 2A — `Guid` trực tiếp | 2B — Id kiểu mạnh viết tay | 2C — Thư viện sinh mã |
|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt |
| 2. An toàn | Trung bình: nhầm loại Id không bị bắt (ví dụ kiểm quyền trên đơn vị nhưng truyền Id vai trò) | Tốt: trình biên dịch bắt | Tốt |
| 3. Nhất quán | Trái `dat-ten.md` bảng 6.2 (Id có kiểu mạnh) | Đúng bảng 6.2 và CSDL-04 | Đúng bảng 6.2; tên sinh ra cần đối chiếu từ điển |
| 4. Kiểm chứng được | Tốt | Tốt: test reflection hình dạng kiểu, test vòng tròn converter | Tốt |
| 5. Bảo trì được | Tốt | Tốt: mã nhỏ, không phụ thuộc | Trung bình: phụ thuộc nhịp thư viện |
| 6. Hiệu năng đủ dùng | Tốt | Tốt (`struct`) | Tốt |
| 7. Công sức | Thấp | Trung bình | Thấp |
| Giấy phép (SPDX) | Không áp dụng | Không áp dụng | `Apache-2.0` / `MIT` |
| Bảo trì (tra 2026-11-29) | Không áp dụng | Không áp dụng | `Vogen` 8.0.7 ổn định, 9.0.0 beta; `StronglyTypedId` 0.2.1, 1.0 beta từ 2024 |
| Hỗ trợ .NET 10 | Có | Có | Không đối chiếu đủ |
| Lỗ hổng đã biết | Không áp dụng | Không áp dụng | Không đánh giá sâu (bị loại) |

## Quyết định

Chọn **1E + 2B**. 1E thắng 1A ở tiêu chí 1, 2, 3; thắng 1B ở tiêu chí 4, 6; thắng 1C ở tiêu chí 1, 3, 4; thắng 1D ở tiêu chí 3, 5. 2B thắng 2A ở tiêu chí 2, 3; thắng 2C ở tiêu chí 5 và không thêm phụ thuộc; 2C chỉ hơn 2B ở tiêu chí 7 — không phải lý do.

1. **Mọi bảng của ta có khóa chính một cột `id uuid`** (DT-DB-04), kể cả bảng nối (CSDL-04). DB không có `DEFAULT` cho `id`; EF cấu hình `ValueGeneratedNever()`.
2. **Giá trị là UUID v7** sinh trong phương thức tạo của aggregate root/entity bằng `Guid.CreateVersion7(thoiDiem)`, với `thoiDiem` là tham số truyền vào phương thức Domain (lấy từ `TimeProvider` ở handler — KTB-DOM-03). Cấm `Guid.NewGuid()` và `Guid.CreateVersion7()` không tham số trong mã nguồn (không áp dụng cho project test).
3. **Kiểu trong mã là Id kiểu mạnh** `<KhaiNiem>Id`: `readonly record struct` có đúng một thuộc tính `Guid`, khai báo trong `Domain` của module sở hữu khái niệm (`dat-ten.md` bảng 6.2). Module khác tham chiếu Id của module này qua `Contracts` dưới dạng `Guid` (ADR-0004 QĐ 3, không chia sẻ kiểu Domain giữa module).
4. **Chuyển đổi viết một lần trong Building Blocks** theo quy ước áp dụng cho mọi Id kiểu mạnh: value converter EF Core ↔ `uuid` (`GD2-BB-03`); converter JSON ↔ chuỗi UUID 36 ký tự chữ thường; ràng buộc tham số route và query bằng `IParsable<T>`; schema OpenAPI là `string` định dạng `uuid`. Các converter nhận biết Id kiểu mạnh qua một interface đánh dấu trong `BaseAuth.BuildingBlocks.Domain` (tên chờ từ điển — câu hỏi mở của gói ADR).
5. **Id không phải bí mật**: không dùng Id làm token, liên kết tải xuống, mã xác nhận hay bằng chứng quyền truy cập; các giá trị đó là giá trị ngẫu nhiên riêng ≥ 128 bit (CSDL-04). Mọi truy cập theo Id vẫn kiểm quyền và phạm vi dữ liệu.
6. **Không dùng Id để suy thứ tự tạo**; thứ tự thời gian dùng `thoi_diem_tao`, thứ tự nhật ký dùng `SoThuTu` (ADR-0020).
7. **Bảng của thư viện giữ cơ chế khóa của thư viện**: `identity_user_*`, `openiddict_*`, `data_protection_keys`, bảng Quartz.NET theo CSDL-04 mục cuối. Thực thể `TaiKhoan` (bảng `dinh_danh.tai_khoan`, kế thừa `IdentityUser<Guid>` theo DT-DB-07 với `IdentityUserContext<TaiKhoan, Guid, …>`) là **ngoại lệ duy nhất của QĐ 3**: khóa có kiểu `Guid` vì tham số khóa của Identity được chốt là `Guid`; giá trị vẫn do mã của ta gán bằng UUID v7 khi tạo tài khoản theo QĐ 2 (không để provider sinh). Test của CSDL-04 phải liệt kê ngoại lệ này đích danh.
8. **Hằng UUID** (chủ thể hệ thống, dữ liệu tham chiếu seed) khai báo một lần trong lớp hằng theo `00-nguyen-tac-lam-viec.md`; không phải UUID toàn số 0 (CSDL-06).

## Hệ quả

### Tích cực
- Handler tạo đối tượng có Id trước khi lưu: domain event, outbox, `Location` dùng ngay, một lần `SaveChangesAsync`.
- Id không đoán được và không lộ số lượng bản ghi.
- Chèn vào bảng lớn gần tuần tự, chỉ mục ít phân mảnh hơn UUID v4.
- Trình biên dịch bắt lỗi truyền nhầm loại Id.

### Tiêu cực
- Khóa 16 byte làm chỉ mục và khóa ngoại lớn hơn `bigint`.
- Mỗi khái niệm có thêm một tệp Id; converter dùng chung phải được kiểm thử kỹ.
- Id lộ thời điểm tạo tới mili giây.

### Rủi ro còn lại và biện pháp giảm thiểu
- Lộ thời điểm tạo của một đối tượng nhạy cảm theo thời gian: thời điểm tạo không được coi là bí mật trong base; khái niệm nào của dự án sau coi thời điểm tạo là bí mật phải có ADR riêng.
- Agent dùng `Guid.NewGuid()` theo thói quen: BannedApiAnalyzers chặn ở build.
- Đồng hồ các bản sao lệch nhau làm Id không đơn điệu giữa bản sao: không ảnh hưởng tính duy nhất (74 bit ngẫu nhiên); thứ tự đã quy định không dựa vào Id (QĐ 6).
- Converter JSON/route sai làm Id không tuần tự hóa đúng: test vòng tròn cho mọi Id kiểu mạnh tìm bằng reflection (mục Kiểm chứng).

### Việc phải làm thêm
- `GD2-BB-01`: khung Id kiểu mạnh, interface đánh dấu; `GD2-BB-03`: converter EF; `GD2-BB-04`: converter JSON, ràng buộc route, schema OpenAPI.
- Thêm `System.Guid.NewGuid()` và `System.Guid.CreateVersion7()` vào `src/backend/BannedSymbols.txt`.
- Bổ sung từ điển tên interface đánh dấu Id kiểu mạnh (câu hỏi mở của gói ADR).
- Sửa `csdl.md` CSDL-04 phần Kiểm chứng: ghi ngoại lệ `TaiKhoan` (khóa `Guid`, giá trị UUID v7) theo QĐ 7.

### Dòng ma trận tuân thủ bị ảnh hưởng
- `CD3-UD-10` (phân quyền truy cập tài nguyên): Id không đoán được là lớp phòng thủ bổ sung cho kiểm quyền theo đối tượng; không thay thế kiểm quyền.
- ASVS 5.0 V8 (Authorization): chống dò đối tượng bằng Id liên tiếp.

## Kiểm chứng

- Tự động: test model EF — khóa chính mọi bảng của ta là một cột `id` kiểu `uuid`, `ValueGenerated == Never`, không có `DefaultValueSql`; kiểu CLR của khóa là `readonly record struct` tên `<TenEntity>Id` có đúng một thuộc tính `Guid` (CSDL-04), trừ ngoại lệ `TaiKhoan` của QĐ 7.
- Tự động: BannedApiAnalyzers (`RS0030`) cấm `Guid.NewGuid()` và `Guid.CreateVersion7()` không tham số trong project nguồn.
- Tự động: unit test Domain — Id sinh ra có nibble phiên bản `7`, biến thể RFC 9562 và 48 bit đầu bằng mili giây Unix của `thoiDiem` truyền vào (`FakeTimeProvider`).
- Tự động: test reflection tìm mọi Id kiểu mạnh trong assembly `BaseAuth.*`/`<TenDuAn>.*` và chạy vòng tròn: JSON → Id → JSON, chuỗi route → Id, lưu → đọc qua EF trên PostgreSQL (Testcontainers); tài liệu OpenAPI mô tả mọi tham số/thuộc tính Id là `string` `format: uuid`.
- Tự động: test kiến trúc — kiểu Id kiểu mạnh không xuất hiện trong assembly `Contracts` của module khác module sở hữu.
- Tự động: integration test tạo `TaiKhoan` — `id` có nibble phiên bản `7`.

## Ranh giới với rules

ADR này quyết định **loại giá trị khóa, nơi sinh, kiểu trong mã, nguyên tắc Id không phải bí mật và ngoại lệ cho bảng thư viện**. Kiểu cột, check constraint, cột kiểm toán ở `csdl.md` CSDL-03, CSDL-04, CSDL-06; cách đặt tên Id ở `dat-ten.md` DT-DB-04 và bảng 6.2; vị trí converter ở `lo-trinh.md` GD2-BB-01, GD2-BB-03, GD2-BB-04.
