# ADR-0003: Clean Architecture cho từng module, Vertical Slice trong tầng Application

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-28)
- Liên quan: ADR-0002, 0008, 0009; `kien-truc-backend.md` ADR-BE-02, ADR-BE-05, ADR-BE-06, mục 4, 5, 10, 14; `dat-ten.md` DT-NET-01, DT-NET-03, bảng 6.3

## Bối cảnh

- Đã chốt: mỗi module theo Clean Architecture, Vertical Slice trong Application, Building Blocks dùng chung.
- DT-NET-01 giới hạn tầng trong `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`; bảng 6.3 yêu cầu `<Slice>Endpoint` cùng namespace với `<Slice>Command`/`<Slice>Query`.
- Quy tắc nghiệp vụ an ninh phải unit test được không cần hạ tầng; truy vấn phải integration test trên PostgreSQL thật (NTLV-CAM-04).

## Phương án đã xét

- A. Phân tầng kỹ thuật (Controllers/Services/Repositories): loại, use case trải 4–6 thư mục, repository chung nhân đôi API EF Core.
- B. Chỉ Vertical Slice, một project/module: loại, trình biên dịch không chặn ranh giới tầng, `Contracts` không tách assembly.
- C. 4 project/module + slice trong Application: chọn.
- D. Như C thêm project `Api` (5 project): loại, trái bảng 6.3 (endpoint khác namespace), thêm 8 project mỏng.

## Quyết định

Chọn **C**.

1. Mỗi module (hệ thống và nghiệp vụ) có đúng 4 project: `Domain`, `Application`, `Infrastructure`, `Contracts`. Tầng `Api` không dùng cho module.
2. Mỗi use case là slice `Features/<Slice>/` trong `Application`; slice không phụ thuộc slice khác; handler không gọi mediator.
3. `Domain` chỉ tham chiếu `BaseAuth.BuildingBlocks.Domain` và BCL; ngoại lệ duy nhất: `BaseAuth.Modules.DinhDanh.Domain` tham chiếu `Microsoft.Extensions.Identity.Stores` để `TaiKhoan` kế thừa `IdentityUser<Guid>`.
4. `Application` dùng EF Core qua `I<TenModule>DbContext`; chỉ tạo `I<KhaiNiem>Repository` khi logic nạp aggregate dùng lại ở ít nhất 2 slice; không có `IRepository<T>` chung.
5. Trong `Application`, chỉ kiểu hậu tố `Endpoint` và `Request` được phụ thuộc `Microsoft.AspNetCore.*`.
6. Lỗi nghiệp vụ dự kiến trả bằng `Result`/`Result<T>`; exception chỉ cho lỗi bất thường (ADR-BE-05).

## Hệ quả

- Reviewer kiểm một use case bằng một thư mục: endpoint (permission code), validator, handler (phạm vi dữ liệu, nhật ký).
- 4 project/module (32 cho 8 module hệ thống), build chậm hơn; quy tắc 5 chỉ giữ nhờ test kiến trúc.
- Logic đọc dùng chung giữa slice đặt ở gốc `Application` hoặc Domain, không gọi slice khác.
- Handler phình to: KTB-DOM-01 buộc đổi trạng thái qua phương thức Domain; reviewer từ chối handler gán thuộc tính trực tiếp.
- Truy vấn bỏ quên phạm vi dữ liệu: abstraction phạm vi dữ liệu của Building Blocks (GD2-BB-05) và test ca âm bắt buộc (NTLV-BC-05).
- Việc thêm: test kiến trúc KTB-TANG-02, KTB-TANG-04, KTB-SLICE-02, KTB-SLICE-03 ở giai đoạn 2.
- Ma trận: ASVS 5.0 V15, V8 (kiểm soát truy cập tập trung).

## Kiểm chứng

- Tự động: KTB-TEST-02 (ArchUnitNET) — Domain không phụ thuộc EF Core/ASP.NET Core; slice không phụ thuộc slice; handler không phụ thuộc `ISender`/`IMediator`/`IPublisher`; chỉ `*Endpoint`, `*Request` thấy `Microsoft.AspNetCore.*`.
- Tự động: test duyệt `.slnx`/`.csproj` — mỗi module đúng 4 project hậu tố `Domain`, `Application`, `Infrastructure`, `Contracts` (DT-NET-01).
- Thủ công: reviewer kiểm mỗi slice mới đủ thành phần KTB-SLICE-01.

## Ranh giới với rules

ADR quyết định số tầng, vị trí endpoint, cách tổ chức use case; chi tiết ở `kien-truc-backend.md` mục 4, 5, 10 và `dat-ten.md` mục 6.
