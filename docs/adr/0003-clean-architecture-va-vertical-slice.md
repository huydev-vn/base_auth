# ADR-0003: Clean Architecture cho từng module, Vertical Slice trong tầng Application

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-28 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0008, ADR-0009; `kien-truc-backend.md` ADR-BE-02, ADR-BE-05, ADR-BE-06, mục 4, 5, 14; `dat-ten.md` DT-NET-01, DT-NET-03, bảng 6.3 |

## Bối cảnh

- Quyết định đã chốt: mỗi module theo Clean Architecture, Vertical Slice trong tầng Application, Building Blocks dùng chung.
- Cần trả lời cụ thể: một module có những project (tầng) nào; một use case được tổ chức thế nào; tầng nào được thấy EF Core, ASP.NET Core.
- `dat-ten.md` DT-NET-01 giới hạn tầng trong 5 giá trị `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`, và bảng 6.3 yêu cầu `<Slice>Endpoint` nằm cùng namespace với `<Slice>Command`/`<Slice>Query`.
- Quy tắc nghiệp vụ an ninh (khóa tài khoản, tách nhiệm vụ, phạm vi dữ liệu) phải unit test được mà không cần hạ tầng; truy vấn phải integration test trên PostgreSQL thật (NTLV-CAM-04).

## Các phương án

### Phương án A — Clean Architecture phân tầng theo kỹ thuật (Controllers/Services/Repositories)
- Mô tả: Application chia thư mục theo loại (`Commands/`, `Queries/`, `Validators/`, `Dtos/`), repository chung cho mọi aggregate, controller ở project Api.
- Ưu: quen thuộc với nhiều lập trình viên .NET; mỗi loại thành phần ở một chỗ.
- Nhược: một use case trải trên 4–6 thư mục và 2 project; repository chung nhân đôi API của EF Core; thay đổi một use case dễ chạm use case khác qua service dùng chung.

### Phương án B — Chỉ Vertical Slice, một project mỗi module
- Mô tả: mỗi module một project, slice chứa cả truy cập DB, endpoint, logic; không tách Domain.
- Ưu: ít project nhất; mỗi use case gói trọn trong một thư mục.
- Nhược: ranh giới tầng chỉ kiểm được bằng test sau khi đã viết sai, trình biên dịch không chặn; quy tắc nghiệp vụ dễ bị rải vào handler; `Contracts` không tách assembly nên module khác thấy phần nội bộ.

### Phương án C — Clean Architecture 4 project mỗi module, Vertical Slice trong Application (chọn)
- Mô tả: mỗi module có đúng 4 project `Domain`, `Application`, `Infrastructure`, `Contracts`; mỗi use case là thư mục `Features/<Slice>/` trong `Application` chứa command/query, handler, validator, endpoint, response; Application dùng EF Core qua `I<TenModule>DbContext`, không repository chung.
- Ưu: trình biên dịch cưỡng chế hướng phụ thuộc (Domain không có tham chiếu EF); use case nằm gọn một thư mục; `Contracts` là assembly riêng cho module khác.
- Nhược: 4 project mỗi module (32 project cho 8 module hệ thống); `Application` tham chiếu ASP.NET Core vì endpoint nằm trong slice, phải khống chế bằng test kiến trúc.

### Phương án D — Như C nhưng thêm project `Api` cho endpoint (5 project)
- Mô tả: endpoint nằm ở project `<Module>.Api`.
- Ưu: `Application` không tham chiếu ASP.NET Core.
- Nhược: một use case trải hai project và hai namespace, trái bảng 6.3 của `dat-ten.md`; thêm 8 project chỉ chứa lớp mỏng.

## Đánh giá

| Tiêu chí | A — Phân tầng kỹ thuật | B — Chỉ slice | C — 4 project + slice | D — 5 project + slice |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt | Đạt |
| 2. An toàn | Trung bình: kiểm tra quyền/phạm vi dữ liệu rải ở service dùng chung khó rà | Kém: logic an ninh lẫn với truy cập dữ liệu | Tốt: mỗi slice khai báo permission code tại endpoint cạnh handler, reviewer rà một thư mục | Tốt |
| 3. Nhất quán | Trái "Vertical Slice trong Application" | Trái "Clean Architecture từng module" | Đúng quyết định đã chốt và `dat-ten.md` bảng 6.3 | Trái bảng 6.3 (endpoint khác namespace) |
| 4. Kiểm chứng được | Trung bình | Kém: không unit test Domain thuần | Tốt: Domain unit test thuần; slice integration test trên PostgreSQL | Tốt |
| 5. Bảo trì được | Kém: thay đổi lan rộng | Trung bình | Tốt: thêm use case = thêm một thư mục | Trung bình: 40 project |
| 6. Hiệu năng đủ dùng | Đủ | Đủ | Đủ | Đủ |
| 7. Công sức | Trung bình | Thấp | Trung bình | Cao |

## Quyết định

Chọn **phương án C**. C và D ngang nhau ở tiêu chí 1, 2, 4; C thắng D ở tiêu chí 3 và 5; C thắng A và B ở tiêu chí 2, 3, 4.

1. Mỗi module (hệ thống và nghiệp vụ) có đúng 4 project: `Domain`, `Application`, `Infrastructure`, `Contracts`. Tầng `Api` không dùng cho module.
2. Mỗi use case là một slice `Features/<Slice>/` trong `Application`; slice không phụ thuộc slice khác; handler không gọi mediator.
3. `Domain` chỉ tham chiếu `BaseAuth.BuildingBlocks.Domain` và BCL; ngoại lệ duy nhất là `BaseAuth.Modules.DinhDanh.Domain` tham chiếu `Microsoft.Extensions.Identity.Stores` để `TaiKhoan` kế thừa `IdentityUser<Guid>`.
4. `Application` dùng EF Core qua `I<TenModule>DbContext`; chỉ tạo `I<KhaiNiem>Repository` khi logic nạp aggregate được dùng lại ở ít nhất 2 slice; không có `IRepository<T>` chung.
5. Trong `Application`, chỉ kiểu hậu tố `Endpoint` và `Request` được phụ thuộc `Microsoft.AspNetCore.*`.
6. Lỗi nghiệp vụ dự kiến trả bằng `Result`/`Result<T>`; exception chỉ cho lỗi bất thường (ADR-BE-05).

## Hệ quả

### Tích cực
- Reviewer kiểm một use case bằng cách đọc một thư mục: endpoint (permission code), validator, handler (phạm vi dữ liệu, nhật ký).
- Quy tắc nghiệp vụ an ninh của Domain có unit test không cần mock hạ tầng.
- Module nghiệp vụ của dự án mới theo đúng mẫu, có hướng dẫn ở `kien-truc-backend.md` mục 15.

### Tiêu cực
- Số project lớn; thời gian build tăng.
- `Application` thấy ASP.NET Core; quy tắc 5 chỉ được giữ nhờ test kiến trúc.
- Một số logic đọc giống nhau giữa các slice phải đặt ở gốc `Application` hoặc Domain, không được gọi slice khác.

### Rủi ro còn lại và biện pháp giảm thiểu
- Handler phình to chứa quy tắc nghiệp vụ: KTB-DOM-01 buộc thay đổi trạng thái qua phương thức Domain; reviewer từ chối handler gán thuộc tính trực tiếp.
- Truy vấn EF trong handler bỏ quên phạm vi dữ liệu: abstraction phạm vi dữ liệu của Building Blocks (GD2-BB-05) và test ca âm bắt buộc (NTLV-BC-05).

### Việc phải làm thêm
- Test kiến trúc KTB-TANG-02, KTB-TANG-04, KTB-SLICE-02, KTB-SLICE-03 ở giai đoạn 2.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 chương V15 (Secure Coding and Architecture) và V8 (Authorization): kiểm soát truy cập tập trung, áp dụng nhất quán ở mọi điểm vào.

## Kiểm chứng

- Tự động: KTB-TEST-02 (ArchUnitNET) — Domain không phụ thuộc EF Core/ASP.NET Core; slice không phụ thuộc slice; handler không phụ thuộc `ISender`/`IMediator`/`IPublisher`; chỉ `*Endpoint`, `*Request` thấy `Microsoft.AspNetCore.*`.
- Tự động: test duyệt `.slnx`/`.csproj` — mỗi module có đúng 4 project với hậu tố `Domain`, `Application`, `Infrastructure`, `Contracts` (DT-NET-01).
- Thủ công: reviewer kiểm mỗi slice mới có đủ thành phần KTB-SLICE-01.

## Ranh giới với rules

ADR này quyết định **số tầng, vị trí endpoint và cách tổ chức use case**. Nội dung từng tầng, ma trận tham chiếu, thành phần slice, quy tắc Domain và Result nằm ở `kien-truc-backend.md` mục 4, 5, 10; cách đặt tên ở `dat-ten.md` mục 6.
