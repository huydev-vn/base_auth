# ADR-0010: Outbox/Inbox tự viết, giao event trong tiến trình, không message broker

## Trạng thái
Đề xuất — chờ chủ dự án duyệt (2026-11-29). Liên quan: ADR-0002, 0004, 0007, 0008, 0020; `kien-truc-backend.md` ADR-BE-04, KTB-OB-01→05, KTB-DE-01→03, mục 16 dòng 1, 4, 6; `dat-ten.md` DT-DB-08.

## Bối cảnh
- Giao tiếp liên module chỉ qua contracts/integration events + Outbox; chọn giữa Wolverine, CAP, tự viết (NTLV-GP-03 mục 2).
- Yêu cầu: (1) event ghi nguyên tử cùng thay đổi nghiệp vụ; (2) nhận xử lý đúng một lần về hiệu ứng; (3) nhiều bản sao Api không giao trùng; (4) bảng chỉ trong schema module (DT-DB-08, ADR-0004); (5) nhật ký kiểm toán không được mất (ADR-0020).
- Mọi module chạy một tiến trình (ADR-0002).
- Tra 2026-11-29: `WolverineFx` 6.66.0 (`MIT`); `DotNetCore.CAP` 10.0.2 (2026-08-01, `MIT`).

## Phương án đã xét
- A — Outbox Wolverine: bảng envelope chung một schema (trái DT-DB-08), kéo mô hình handler thứ hai song song Mediator.
- B — DotNetCore.CAP: cần transport/broker, bảng chung schema.
- C — Tự viết trong `BaseAuth.BuildingBlocks.Infrastructure`, bảng theo schema module, dispatcher trong tiến trình (chọn): `FOR UPDATE SKIP LOCKED`, không thêm hạ tầng; nhược: base tự chịu đúng đắn, không dashboard.
- D — Gọi trực tiếp handler sau khi lưu: mất event khi chết giữa chừng (mất nhật ký kiểm toán), hoặc ghép giao dịch liên module.
- Kết luận: C thắng A, B ở nhất quán; thắng D ở đúng, an toàn.

## Quyết định
1. **Không message broker.** Integration event giao trong tiến trình cho handler module nhận.
2. **Outbox ở module phát**: abstraction của `BuildingBlocks.Application` đưa event vào change tracker `<M>DbContext`; bản ghi outbox ghi cùng `SaveChangesAsync` (KTB-OB-01); mỗi schema module có bảng outbox riêng (KTB-OB-02).
3. **Dispatcher** là `BackgroundService` trong host Api, quét từng module theo lô bằng `SELECT … FOR UPDATE SKIP LOCKED`; giao **ít nhất một lần**; thử lại backoff lũy thừa, vượt ngưỡng thì dừng và log mức Error (KTB-OB-03).
4. **Inbox ở module nhận**: cặp (Id event, tên handler) chỉ xử lý một lần; ghi inbox và thay đổi nghiệp vụ trong một giao dịch của module nhận (KTB-OB-04).
5. **Domain event** chỉ trong module, đồng bộ cùng giao dịch, không qua outbox (KTB-DE-01, KTB-DE-02).
6. Không bảo đảm thứ tự toàn cục; handler phải chịu event không theo thứ tự (dựa trạng thái hiện tại). NhatKy dùng thứ tự ghi bảng nhật ký (ADR-0020).
7. Nối broker về sau (tách dịch vụ) là ADR mới; nội dung event là JSON có tên kiểu ổn định trong `Contracts`.

## Hệ quả
- Tích cực: không mất event khi chết; nhật ký đi cùng giao dịch; không thêm hạ tầng; nhiều bản sao an toàn nhờ `SKIP LOCKED`.
- Tiêu cực: base duy trì mã + test outbox/inbox; độ trễ bằng chu kỳ quét (`BuildingBlocks:Outbox:…`); không dashboard (xem log và bảng outbox).
- Rủi ro: lỗi đồng thời dispatcher → test hai dispatcher song song, inbox chặn hiệu ứng trùng; event độc → giới hạn số lần thử, bản ghi vượt ngưỡng không chặn bản ghi khác; bảng phình → tác vụ dọn bản ghi quá hạn (TacVuNen, ADR-0011).
- Việc thêm: chốt tên bảng/cột outbox, inbox, abstraction, handler event trong từ điển (mục 16 dòng 1, 4, 6); tác vụ dọn outbox/inbox (mã theo DT-KHAC-05).
- Ma trận: ASVS 5.0 V16; cấp độ 3 (nhật ký đầy đủ, toàn vẹn).

## Kiểm chứng
- Integration test: KTB-OB-01 (rollback thì không có outbox); KTB-OB-03 (hai dispatcher song song, mỗi handler đúng một lần; thử lại 2 lần rồi thành công); KTB-OB-04 (giao một event hai lần chỉ một hiệu ứng).
- Test model EF: mỗi `<M>DbContext` có đúng một entity outbox và một inbox trong schema M (KTB-OB-02).
- KTB-AT-25 cấm `MassTransit` ≥ 9; test đọc `.csproj` không có `WolverineFx*`, `DotNetCore.CAP*`.

Ranh giới: ADR chốt cơ chế và bảo đảm giao nhận; cấu trúc bảng, thuật toán dispatcher, lớp bọc inbox ở `kien-truc-backend.md` mục 8, 9.
