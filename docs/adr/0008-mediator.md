# ADR-0008: Thư viện Mediator (martinothamar) cho command/query trong tiến trình

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0003, ADR-0007, ADR-0010; `kien-truc-backend.md` ADR-BE-03, mục 4.2 (KTB-SLICE-01 → KTB-SLICE-04), KTB-BB-01, KTB-TV-01; `dat-ten.md` bảng 6.3 |

## Bối cảnh

- Quyết định đã chốt: cấm MediatR (bản thương mại); đề xuất "Mediator (martinothamar) hoặc Wolverine". Chọn giữa hai phương án này là trường hợp NTLV-GP-03 mục 2.
- Mỗi slice (ADR-0003) có command/query và handler; cần pipeline dùng chung chạy quanh mọi handler: kiểm tra hợp lệ (FluentValidation), ghi log, đo thời gian. Endpoint, job Quartz (KTB-TV-01) và handler integration event phải gọi handler theo cùng một cách.
- Kiến trúc cấm handler gọi mediator (KTB-SLICE-03) — mediator chỉ là điểm vào từ endpoint/job, không phải kênh giao tiếp liên slice hay liên module.
- Tra cứu 2026-11-29 trên nuget.org: `Mediator.Abstractions` và `Mediator.SourceGenerator` 3.0.2 (2026-03-22), giấy phép `MIT` (tệp `LICENSE` trong gói, đã đọc); `WolverineFx` 6.66.0 (2026-11-27), `MIT`.

## Các phương án

### Phương án A — Mediator (martinothamar), sinh mã lúc biên dịch (chọn)
- Mô tả: interface `ICommand<T>`, `IQuery<T>`, `ICommandHandler<,>`, `IQueryHandler<,>`, `IPipelineBehavior<,>`; bộ sinh mã tạo bảng điều phối lúc biên dịch.
- Ưu: không dùng reflection lúc chạy; handler thiếu/trùng thành chẩn đoán lúc biên dịch; tách riêng `Mediator.Abstractions` để project nguồn chỉ thấy interface; API gần MediatR nên quen thuộc.
- Nhược: một người duy trì chính; bộ sinh mã quét assembly được host tham chiếu nên phải đặt `Mediator.SourceGenerator` đúng chỗ (chỉ host); phát hành không thường xuyên (bản ổn định gần nhất cách ngày tra cứu 8 tháng).

### Phương án B — Wolverine làm mediator
- Mô tả: `IMessageBus.InvokeAsync`, handler tìm theo quy ước tên phương thức, middleware sinh mã lúc chạy hoặc trước.
- Ưu: mạnh, hoạt động phát hành dày; cùng thư viện có outbox, messaging, lập lịch; cộng đồng lớn.
- Nhược: handler phát hiện theo quy ước tên (không interface), sai quy ước chỉ lộ lúc chạy; gộp mediator + messaging + outbox vào một thư viện làm tăng phạm vi ảnh hưởng nếu giấy phép hoặc hướng phát triển đổi; outbox của Wolverine dùng bảng chung một schema, trái ADR-0010; mô hình handler riêng làm test kiến trúc KTB-SLICE-03 khó viết.

### Phương án C — Tự viết điều phối: endpoint gọi thẳng handler qua DI, pipeline bằng decorator
- Mô tả: không thư viện; mỗi endpoint inject `<Slice>Handler`; hành vi chung bằng decorator đăng ký tay.
- Ưu: không phụ thuộc bên thứ ba; tường minh tuyệt đối.
- Nhược: decorator cho mọi handler cần đăng ký tay hoặc thư viện quét assembly (thêm phụ thuộc); dễ quên bọc một handler, làm mất kiểm tra hợp lệ; job và handler integration event phải tự lặp lại pipeline; base phải tự duy trì mã mà thư viện đã có.

## Đánh giá

| Tiêu chí | A — Mediator | B — Wolverine | C — Tự viết |
|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Đạt |
| 2. An toàn | Tốt: pipeline kiểm tra hợp lệ áp cho mọi handler do bộ sinh mã liệt kê | Tốt | Trung bình: handler quên bọc decorator bỏ qua kiểm tra hợp lệ |
| 3. Nhất quán | Tốt: interface tường minh, hợp `<Slice>Command`/`<Slice>Handler` của `dat-ten.md` bảng 6.3 | Trung bình: handler theo quy ước tên; outbox chung schema trái ADR-0010 | Tốt |
| 4. Kiểm chứng được | Tốt: lỗi lúc biên dịch, test kiến trúc theo interface | Trung bình: lỗi quy ước lộ lúc chạy | Trung bình: cần test riêng để chắc mọi handler được bọc |
| 5. Bảo trì được | Tốt: phụ thuộc chỉ ở interface, thay được | Trung bình: phụ thuộc rộng | Trung bình: base giữ mã điều phối |
| 6. Hiệu năng đủ dùng | Tốt nhất (không reflection) | Tốt | Tốt |
| 7. Công sức | Thấp | Trung bình | Trung bình |
| Giấy phép (SPDX) | `MIT` | `MIT` | Không áp dụng |
| Bảo trì | 3.0.2, 2026-03-22 (tra 2026-11-29) | 6.66.0, 2026-11-27 | Không áp dụng |
| Hỗ trợ .NET 10 | Có (netstandard2.0 cho Abstractions, bộ sinh mã Roslyn) | Có | Có |
| Lỗ hổng đã biết | Không có cảnh báo trên nuget.org tại ngày tra cứu | Không có cảnh báo tại ngày tra cứu | Không áp dụng |

## Quyết định

Chọn **phương án A**. A thắng C ở tiêu chí 2, 4; thắng B ở tiêu chí 3, 4, 5. Nhược điểm bảo trì (một người duy trì) được giảm bằng QĐ 2.

1. Dùng `Mediator.Abstractions` trong mọi project nguồn cần interface; **chỉ** host `BaseAuth.Api` tham chiếu `Mediator.SourceGenerator` (ADR-BE-03).
2. Mã của ta chỉ phụ thuộc interface `ICommand`, `IQuery`, handler, `IPipelineBehavior` và `ISender`; không dùng tính năng riêng khác (notification, stream) trừ khi có ADR bổ sung — để thay thế bằng phương án C khi thư viện ngừng bảo trì mà không đổi mã slice.
3. Chỉ endpoint, job (KTB-TV-01) và lớp bọc handler integration event được dùng `ISender`; handler không dùng `ISender`/`IMediator`/`IPublisher` (KTB-SLICE-03).
4. Pipeline behavior của Building Blocks theo thứ tự: ghi log + đo thời gian → kiểm tra hợp lệ FluentValidation. Tên lớp hậu tố `Behavior` chờ bổ sung danh sách trắng (`kien-truc-backend.md` mục 16 dòng 7).
5. Domain event và integration event **không** đi qua mediator; chúng do interceptor và dispatcher outbox của Building Blocks điều phối (ADR-0010).
6. Chẩn đoán của bộ sinh mã được nâng thành lỗi nhờ `TreatWarningsAsErrors`.

## Hệ quả

### Tích cực
- Handler thiếu hoặc trùng làm build đỏ.
- Kiểm tra hợp lệ áp đồng đều cho mọi điểm vào (HTTP, job, integration event).

### Tiêu cực
- Phụ thuộc thư viện của một cá nhân; phải theo dõi tình trạng bảo trì.
- Bộ sinh mã tăng thời gian build của host.

### Rủi ro còn lại và biện pháp giảm thiểu
- Thư viện đổi giấy phép hoặc ngừng bảo trì: ghim phiên bản (ADR-0007 QĐ 7); QĐ 2 giữ bề mặt phụ thuộc nhỏ để thay bằng điều phối tự viết trong Building Blocks qua một ADR mới.
- Đặt nhầm `Mediator.SourceGenerator` vào project module gây sinh trùng: test kiến trúc đọc `.csproj`.

### Việc phải làm thêm
- Bổ sung `Behavior` vào danh sách trắng từ điển (`kien-truc-backend.md` mục 16 dòng 7).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V2 (Validation and Business Logic): kiểm tra đầu vào áp dụng nhất quán ở phía máy chủ.

## Kiểm chứng

- Tự động: test đọc `.csproj` — chỉ `BaseAuth.Api` (và `<TenDuAn>.Api`) có `PackageReference` `Mediator.SourceGenerator`; KTB-AT-25 cấm `MediatR`.
- Tự động: test kiến trúc KTB-SLICE-03 — kiểu hậu tố `Handler` không phụ thuộc `ISender`, `IMediator`, `IPublisher`.
- Tự động: unit test pipeline — command không hợp lệ không tới handler và trả lỗi `HeThong.Request.KhongHopLe`.
- Thủ công: reviewer từ chối mã dùng `INotification`/`IStreamRequest` của Mediator khi chưa có ADR bổ sung.

## Ranh giới với rules

ADR này quyết định **thư viện, vị trí bộ sinh mã và bề mặt API được phép dùng**. Thành phần slice, thứ tự pipeline chi tiết, quy tắc handler nằm ở `kien-truc-backend.md` mục 4.2 và KTB-BB-01; tên lớp ở `dat-ten.md` bảng 6.3.
