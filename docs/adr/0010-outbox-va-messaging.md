# ADR-0010: Outbox/Inbox tự viết trong Building Blocks, giao event trong tiến trình, không dùng message broker

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0004, ADR-0007, ADR-0008, ADR-0020; `kien-truc-backend.md` ADR-BE-04, mục 6, 8 (KTB-OB-01 → KTB-OB-05), 9 (KTB-DE-01 → KTB-DE-03), mục 16 dòng 1, 4, 6; `dat-ten.md` DT-DB-08 |

## Bối cảnh

- Quyết định đã chốt: giao tiếp liên module chỉ qua contracts/integration events + Outbox; đề xuất "Wolverine hoặc DotNetCore.CAP cho outbox". Chọn giữa các phương án là trường hợp NTLV-GP-03 mục 2.
- Yêu cầu: (1) integration event được ghi **nguyên tử** cùng thay đổi nghiệp vụ trong giao dịch của module phát; (2) module nhận xử lý **đúng một lần về hiệu ứng**; (3) nhiều bản sao Api chạy song song không giao trùng; (4) bảng của module chỉ nằm trong schema của module đó (DT-DB-08, ADR-0004); (5) nhật ký kiểm toán đi qua outbox, không được mất (ADR-0020).
- Mọi module chạy trong một tiến trình (ADR-0002); không có nhu cầu giao event ra ngoài tiến trình ở base.
- Tra cứu 2026-11-29: `WolverineFx` 6.66.0 (2026-11-27, `MIT`); `DotNetCore.CAP` 10.0.2 (2026-08-01, `MIT`).

## Các phương án

### Phương án A — Outbox của Wolverine
- Ưu: outbox/inbox trưởng thành, có thử lại, dead letter, giao nhiều bản sao; có thể nối broker về sau.
- Nhược: bảng envelope mặc định dùng chung một schema cho cả ứng dụng, trái DT-DB-08; kéo theo mô hình handler của Wolverine song song với Mediator (ADR-0008); bề mặt phụ thuộc lớn.

### Phương án B — DotNetCore.CAP
- Ưu: outbox phổ biến, có dashboard, hỗ trợ PostgreSQL.
- Nhược: cần một transport (RabbitMQ/Kafka/Redis Streams) hoặc gói transport bộ nhớ của bên thứ ba cho kịch bản một tiến trình; bảng chung một schema; thêm hạ tầng phải vận hành nếu dùng broker.

### Phương án C — Outbox/Inbox tự viết trong `BaseAuth.BuildingBlocks.Infrastructure`, bảng trong schema từng module, dispatcher trong tiến trình (chọn)
- Ưu: bảng nằm đúng schema module; ghi outbox cùng `SaveChangesAsync` của `DbContext` module; dùng `FOR UPDATE SKIP LOCKED` của PostgreSQL cho nhiều bản sao; không thêm hạ tầng; hành vi nằm trọn trong mã có test của base.
- Nhược: base tự viết và tự chịu trách nhiệm đúng đắn (thử lại, backoff, đồng thời); không có dashboard sẵn; nếu sau này cần broker phải viết thêm bộ chuyển tiếp.

### Phương án D — Không outbox: gọi trực tiếp handler của module khác sau khi lưu
- Ưu: ít mã nhất, không bảng phụ.
- Nhược: tiến trình chết giữa "lưu" và "gọi" làm mất event (mất bản ghi nhật ký kiểm toán — vi phạm cấp độ 3); gọi trong cùng giao dịch thì ghép giao dịch giữa module, phá ranh giới; trái quyết định đã chốt.

## Đánh giá

| Tiêu chí | A — Wolverine | B — CAP | C — Tự viết | D — Gọi trực tiếp |
|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt (cần transport) | Đạt khi có bộ test KTB-OB-* | Không đạt: mất event |
| 2. An toàn | Tốt | Trung bình: thêm broker là thêm bề mặt | Tốt: không thêm dịch vụ; lỗi cuối đã che dữ liệu nhạy cảm (KTB-OB-02) | Kém: mất nhật ký |
| 3. Nhất quán | Trái DT-DB-08 (schema chung), mô hình handler thứ hai | Trái DT-DB-08 | Đúng ADR-BE-04, DT-DB-08 | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt | Trung bình: cần container broker | Tốt: integration test trên PostgreSQL | Tốt |
| 5. Bảo trì được | Trung bình: phụ thuộc rộng | Trung bình | Trung bình: base giữ mã | Không áp dụng |
| 6. Hiệu năng đủ dùng | Tốt | Tốt | Đủ cho single-tenant (quét theo lô) | Tốt |
| 7. Công sức | Thấp | Trung bình | Cao | Thấp |
| Giấy phép (SPDX) | `MIT` | `MIT` | Không áp dụng | Không áp dụng |
| Bảo trì | 6.66.0, 2026-11-27 (tra 2026-11-29) | 10.0.2, 2026-08-01 | Không áp dụng | Không áp dụng |
| Hỗ trợ .NET 10 | Có | Có | Có | Có |
| Lỗ hổng đã biết | Không có cảnh báo tại ngày tra cứu | Không có cảnh báo tại ngày tra cứu | Không áp dụng | Không áp dụng |

## Quyết định

Chọn **phương án C**. C thắng A và B ở tiêu chí 3; thắng B ở tiêu chí 2, 4; thắng D ở tiêu chí 1, 2, 3. C thua A ở tiêu chí 7 (không phải lý do).

1. **Không có message broker** trong base. Integration event được giao **trong tiến trình** cho handler của module nhận.
2. **Outbox ở module phát**: abstraction của `BaseAuth.BuildingBlocks.Application` chỉ đưa event vào change tracker của `<M>DbContext`; bản ghi outbox được ghi trong cùng `SaveChangesAsync` với thay đổi nghiệp vụ (KTB-OB-01). Mỗi schema module có bảng outbox riêng (KTB-OB-02).
3. **Dispatcher** là `BackgroundService` trong host Api, quét outbox từng module theo lô bằng `SELECT … FOR UPDATE SKIP LOCKED`; event được giao **ít nhất một lần**; thử lại theo backoff lũy thừa, vượt ngưỡng thì dừng và ghi log mức Error (KTB-OB-03).
4. **Inbox ở module nhận**: lớp bọc của Building Blocks bảo đảm cặp (Id event, tên handler) chỉ được xử lý một lần, ghi inbox và thay đổi nghiệp vụ trong một giao dịch của module nhận (KTB-OB-04).
5. **Domain event** chỉ trong module, xử lý đồng bộ trong cùng giao dịch, không qua outbox (KTB-DE-01, KTB-DE-02).
6. **Thứ tự**: không bảo đảm thứ tự toàn cục giữa các event; handler phải chịu được event đến không theo thứ tự (dựa trên trạng thái hiện tại, không dựa trên giả định thứ tự). Riêng NhatKy dùng thứ tự ghi vào bảng nhật ký (ADR-0020), không dùng thứ tự event.
7. **Nối broker về sau** (khi tách module thành dịch vụ) là ADR mới; kiến trúc giữ được khả năng này vì nội dung event là JSON có tên kiểu ổn định trong `Contracts`.

## Hệ quả

### Tích cực
- Không mất event khi tiến trình chết; nhật ký kiểm toán đi cùng giao dịch nghiệp vụ.
- Không thêm hạ tầng; sao lưu DB là sao lưu luôn event chưa giao.
- Nhiều bản sao Api an toàn nhờ `SKIP LOCKED`.

### Tiêu cực
- Base duy trì mã outbox/inbox và bộ test của nó.
- Độ trễ giao event bằng chu kỳ quét (cấu hình `BuildingBlocks:Outbox:…`).
- Không có dashboard; vận hành xem event lỗi qua log và truy vấn bảng outbox.

### Rủi ro còn lại và biện pháp giảm thiểu
- Lỗi đồng thời trong dispatcher (giao trùng, kẹt bản ghi): integration test hai dispatcher song song (KTB-OB-03 kiểm chứng); inbox chặn hiệu ứng trùng.
- Event "độc" làm tắc: giới hạn số lần thử, bản ghi vượt ngưỡng không chặn bản ghi khác (lấy theo lô, bỏ qua bản ghi vượt ngưỡng).
- Bảng outbox/inbox phình to: tác vụ dọn bản ghi đã xử lý quá hạn giữ lại (TacVuNen, ADR-0011).

### Việc phải làm thêm
- Chốt tên bảng/cột outbox, inbox, tên abstraction và tên handler event trong từ điển (`kien-truc-backend.md` mục 16 dòng 1, 4, 6).
- Tác vụ dọn outbox/inbox đã xử lý (gói giai đoạn 2 hoặc 3, mã tác vụ chốt theo DT-KHAC-05).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V16 (Security Logging and Error Handling): sự kiện an ninh không bị mất.
- Ma trận cấp độ 3: nhật ký hệ thống đầy đủ, toàn vẹn.

## Kiểm chứng

- Tự động: integration test KTB-OB-01 (rollback thì không có outbox), KTB-OB-03 (hai dispatcher song song, mỗi handler xử lý đúng một lần; thử lại 2 lần rồi thành công), KTB-OB-04 (giao một event hai lần chỉ có một hiệu ứng).
- Tự động: test model EF — mỗi `<M>DbContext` có đúng một entity outbox và một entity inbox trong schema của M (KTB-OB-02).
- Tự động: KTB-AT-25 cấm `MassTransit` ≥ 9; test đọc `.csproj` — không có `WolverineFx*`, `DotNetCore.CAP*` khi ADR này còn hiệu lực.

## Ranh giới với rules

ADR này quyết định **cơ chế (tự viết, trong tiến trình, không broker) và các bảo đảm giao nhận**. Cấu trúc bảng, thuật toán dispatcher, lớp bọc inbox, vị trí handler nằm ở `kien-truc-backend.md` mục 8, 9; tên ở từ điển sau khi bổ sung.
