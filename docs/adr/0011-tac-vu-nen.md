# ADR-0011: Quartz.NET cho tác vụ nền, job store PostgreSQL chế độ cluster

## Trạng thái
Đề xuất — chờ chủ dự án duyệt (2026-11-29). Liên quan: ADR-0002, 0004, 0007, 0008, 0010; `kien-truc-backend.md` ADR-BE-08, KTB-TV-01, KTB-TV-02, KTB-DL-04; `dat-ten.md` DT-KHAC-05; `tu-dien-thuat-ngu.md` mục 3.9; `lo-trinh.md` GD3-TACVUNEN-01.

## Bối cảnh
- Module `TacVuNen`; chọn giữa Quartz.NET và Hangfire (NTLV-GP-03 mục 2).
- Nhu cầu: tác vụ định kỳ (dọn token hết hạn, kiểm tra toàn vẹn nhật ký hằng ngày, quét lại `LoiQuet`, dọn tệp tạm, dọn outbox/inbox), chạy ngay do quản trị viên, ghi `LanChay`, chạy đúng một lần khi nhiều bản sao Api.
- Ràng buộc: không có worker riêng (ADR-0002 QĐ 1); bảng chỉ trong schema `tac_vu_nen` (ADR-0004).
- Tra 2026-11-29: `Quartz` 4.8.1 (2026-11-21, `Apache-2.0`); `Hangfire.Core` `LGPL-3.0` (cấm theo ADR-0007 QĐ 6).

## Phương án đã xét
- A — Quartz.NET, ADO.NET job store PostgreSQL, cluster (chọn): cron, misfire, cluster; nhược: bảng `qrtz_*` do thư viện định nghĩa, tự làm API xem/chạy ngay.
- B — Hangfire: `LGPL-3.0` bị cấm; dashboard là bề mặt quản trị thứ hai.
- C — Tự viết `BackgroundService` + `PeriodicTimer` + advisory lock: phải tái tạo cron, misfire, lịch sử.
- Kết luận: A thắng B ở nhất quán, an toàn; thắng C ở đúng, kiểm chứng, bảo trì.

## Quyết định
1. Dùng `Quartz` 4.x qua `Quartz.Extensions.Hosting`, scheduler chạy **trong host Api** (ADR-0002).
2. **Job store ADO.NET PostgreSQL, chế độ cluster**, bảng trong schema `tac_vu_nen`, tạo bằng `migrationBuilder.Sql` trong migration TacVuNen (KTB-DL-04). Cấm RAM job store ngoài unit test.
3. Job là `<Slice>Job` trong `M.Infrastructure/Jobs/`; thân chỉ tạo scope và gửi `<Slice>Command` qua `ISender`; logic ở handler slice (KTB-TV-01). Mã tác vụ theo DT-KHAC-05.
4. Chủ thể: job theo lịch chạy với chủ thể hệ thống; job chạy ngay mang chủ thể đã kích hoạt (KTB-TV-02).
5. Listener Quartz ghi `LanChay` (`tac_vu_nen.lan_chay`); API xem và chạy ngay do TacVuNen cung cấp, có permission code. Cấm dashboard bên thứ ba.
6. Tác vụ không đồng bộ phát sinh từ command (ví dụ quét tệp sau tải lên) đi bằng integration event/outbox (ADR-0010) hoặc job một lần; cấm `Task.Run` trong request.

## Hệ quả
- Tích cực: nhiều bản sao không chạy trùng; mọi lần chạy có `LanChay` truy vết.
- Tiêu cực: bảng `qrtz_*` phải được miễn quy tắc tên (từ điển mục 7) và cập nhật khi nâng Quartz; base tự làm giao diện quản lý.
- Rủi ro: đồng hồ lệch → NTP là trách nhiệm đơn vị triển khai (ghi ma trận cấp độ 3), `clusterCheckinInterval` cấu hình được; job dài chiếm luồng → giới hạn luồng scheduler qua Options, tác vụ dài chia lô.
- Việc thêm: dòng ngoại lệ `qrtz_*` ở từ điển mục 7; script SQL Quartz PostgreSQL lấy đúng phiên bản từ kho Quartz.NET.
- Ma trận: ASVS 5.0 V16; cấp độ 3 (kiểm tra toàn vẹn nhật ký định kỳ, sao lưu/dọn theo lịch).

## Kiểm chứng
- Test reflection: mọi kiểu triển khai `Quartz.IJob` ở `*.Infrastructure`, namespace kết thúc `.Jobs`, có hằng `MaTacVu` đúng DT-KHAC-05 (KTB-TV-01).
- Integration test hai scheduler cùng cluster (Testcontainers), một trigger định kỳ: mỗi lần kích hoạt đúng một bản ghi `lan_chay`.
- Integration test chạy ngay bởi người dùng A ghi chủ thể A (KTB-TV-02).
- KTB-AT-25 cấm gói `Hangfire*`.

Ranh giới: ADR chốt thư viện, job store, cluster, nơi chạy; hình dạng job, đăng ký, `lan_chay` ở `kien-truc-backend.md` mục 13 và từ điển mục 3.9; danh sách tác vụ ở `lo-trinh.md`.
