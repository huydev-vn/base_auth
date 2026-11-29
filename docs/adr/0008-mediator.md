# ADR-0008: Mediator (martinothamar) cho command/query trong tiến trình

## Trạng thái
Đề xuất — chờ chủ dự án duyệt (2026-11-29). Liên quan: ADR-0003, 0007, 0010; `kien-truc-backend.md` ADR-BE-03, KTB-SLICE-01→04, KTB-BB-01, KTB-TV-01; `dat-ten.md` bảng 6.3.

## Bối cảnh
- Cấm MediatR (thương mại); chọn giữa Mediator và Wolverine (NTLV-GP-03 mục 2).
- Cần pipeline chung quanh mọi handler (kiểm tra hợp lệ, log, đo thời gian); endpoint, job Quartz, handler integration event gọi handler cùng một cách. Handler không gọi mediator (KTB-SLICE-03).
- Tra 2026-11-29: `Mediator.Abstractions`/`Mediator.SourceGenerator` 3.0.2 (2026-03-22, `MIT`); `WolverineFx` 6.66.0 (2026-11-27, `MIT`).

## Phương án đã xét
- A — Mediator, sinh mã lúc biên dịch (chọn): không reflection, handler thiếu/trùng lỗi lúc biên dịch; nhược: một người duy trì, bộ sinh mã chỉ đặt ở host.
- B — Wolverine: handler theo quy ước tên (lỗi lộ lúc chạy), gộp mediator+messaging+outbox, outbox chung schema trái ADR-0010.
- C — Tự viết decorator: dễ quên bọc handler làm mất kiểm tra hợp lệ; job/event phải lặp pipeline.
- Kết luận: A thắng C ở an toàn, kiểm chứng; thắng B ở nhất quán, kiểm chứng, bảo trì.

## Quyết định
1. Dùng `Mediator.Abstractions` ở mọi project nguồn cần interface; **chỉ** host `BaseAuth.Api` tham chiếu `Mediator.SourceGenerator` (ADR-BE-03).
2. Chỉ phụ thuộc `ICommand`, `IQuery`, handler, `IPipelineBehavior`, `ISender`; không dùng notification/stream khi chưa có ADR bổ sung.
3. Chỉ endpoint, job (KTB-TV-01) và lớp bọc handler integration event được dùng `ISender`; handler không dùng `ISender`/`IMediator`/`IPublisher` (KTB-SLICE-03).
4. Pipeline behavior của Building Blocks theo thứ tự: log + đo thời gian → kiểm tra hợp lệ FluentValidation. Hậu tố `Behavior` phải thêm vào danh sách trắng (`kien-truc-backend.md` mục 16 dòng 7).
5. Domain event và integration event **không** đi qua mediator; do interceptor và dispatcher outbox điều phối (ADR-0010).
6. Chẩn đoán của bộ sinh mã thành lỗi qua `TreatWarningsAsErrors`.

## Hệ quả
- Tích cực: handler thiếu/trùng làm build đỏ; kiểm tra hợp lệ đồng đều cho HTTP, job, integration event.
- Tiêu cực: phụ thuộc thư viện cá nhân; build host chậm hơn.
- Rủi ro: đổi giấy phép/ngừng bảo trì → ghim phiên bản (ADR-0007 QĐ 7), QĐ 2 giữ bề mặt nhỏ để thay bằng điều phối tự viết qua ADR mới; đặt nhầm `SourceGenerator` vào module → test đọc `.csproj`.
- Ma trận: ASVS 5.0 V2 (kiểm tra đầu vào nhất quán phía máy chủ).

## Kiểm chứng
- Test đọc `.csproj`: chỉ `BaseAuth.Api` (và `<TenDuAn>.Api`) có `Mediator.SourceGenerator`; KTB-AT-25 cấm `MediatR`.
- Test kiến trúc KTB-SLICE-03: kiểu hậu tố `Handler` không phụ thuộc `ISender`, `IMediator`, `IPublisher`.
- Unit test pipeline: command không hợp lệ không tới handler, trả `HeThong.Request.KhongHopLe`.
- Reviewer từ chối `INotification`/`IStreamRequest` khi chưa có ADR bổ sung.

Ranh giới: ADR chốt thư viện, vị trí bộ sinh mã, bề mặt API; slice/pipeline chi tiết ở `kien-truc-backend.md` mục 4.2, KTB-BB-01.
