# ADR-0011: Quartz.NET cho tác vụ nền, job store PostgreSQL chế độ cluster

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0004, ADR-0007, ADR-0008, ADR-0010; `kien-truc-backend.md` ADR-BE-08, mục 13 (KTB-TV-01, KTB-TV-02), KTB-DL-04; `dat-ten.md` DT-KHAC-05; `tu-dien-thuat-ngu.md` mục 3.9; `lo-trinh.md` GD3-TACVUNEN-01 |

## Bối cảnh

- Quyết định đã chốt: module `TacVuNen` (background jobs); đề xuất "Quartz.NET hoặc Hangfire". Chọn giữa hai là trường hợp NTLV-GP-03 mục 2.
- Nhu cầu của base: tác vụ định kỳ (dọn token hết hạn, kiểm tra toàn vẹn nhật ký hằng ngày, quét lại tệp `LoiQuet`, dọn tệp tạm, dọn outbox/inbox), tác vụ chạy ngay do quản trị viên kích hoạt, ghi `LanChay` cho mỗi lần thực thi, chạy đúng một lần khi có nhiều bản sao Api.
- Ràng buộc: không có tiến trình worker riêng (ADR-0002 QĐ 1); bảng chỉ trong schema `tac_vu_nen` (ADR-0004); giấy phép theo ADR-0007.
- Tra cứu 2026-11-29: `Quartz` 4.8.1 (2026-11-21), `Apache-2.0`. `Hangfire.Core` dùng `LGPL-3.0` (thuộc danh sách cấm của ADR-0007 QĐ 6).

## Các phương án

### Phương án A — Quartz.NET, ADO.NET job store trên PostgreSQL, chế độ cluster (chọn)
- Ưu: lập lịch cron đầy đủ, misfire policy, cluster trên DB dùng chung (một lần kích hoạt chạy trên một bản sao); listener để ghi `LanChay`; `Apache-2.0`; tích hợp `Microsoft.Extensions.Hosting`.
- Nhược: bảng `qrtz_*` do thư viện định nghĩa (tạo bằng SQL thủ công trong migration); không có dashboard sẵn — base tự làm API xem/chạy ngay; cấu hình nhiều tùy chọn.

### Phương án B — Hangfire
- Ưu: dashboard sẵn, mô hình "fire-and-forget" và định kỳ đơn giản, cộng đồng lớn.
- Nhược: `Hangfire.Core` là `LGPL-3.0`, bị cấm (ADR-0007); storage PostgreSQL là gói của bên thứ ba; dashboard là bề mặt quản trị thứ hai phải gia cố và phân quyền riêng.

### Phương án C — Tự viết: `BackgroundService` + `PeriodicTimer` + khóa tư vấn (advisory lock) PostgreSQL
- Ưu: không phụ thuộc; mã ít cho vài tác vụ định kỳ đơn giản.
- Nhược: phải tự viết phân tích cron, misfire, chạy ngay, tránh chạy trùng, ghi lịch sử — tái tạo phần lớn Quartz; dự án sau thêm tác vụ phức tạp sẽ vượt khả năng của cơ chế tự viết.

## Đánh giá

| Tiêu chí | A — Quartz.NET | B — Hangfire | C — Tự viết |
|---|---|---|---|
| 1. Đúng | Đạt: cron, misfire, cluster | Đạt | Đạt cho tác vụ đơn giản; cron và misfire phải tự viết |
| 2. An toàn | Tốt: không có UI riêng; API xem/chạy ngay qua permission của base | Trung bình: dashboard riêng cần phân quyền riêng | Tốt |
| 3. Nhất quán | Tốt: bảng trong `tac_vu_nen`; job gửi command qua Mediator (KTB-TV-01) | Trái ADR-0007 | Tốt |
| 4. Kiểm chứng được | Tốt: chạy job store trên Testcontainers | Tốt | Trung bình: tự kiểm cron/misfire |
| 5. Bảo trì được | Tốt: dự án sau thêm job theo mẫu | Không áp dụng (bị cấm) | Kém khi nhu cầu tăng |
| 6. Hiệu năng đủ dùng | Đủ | Đủ | Đủ |
| 7. Công sức | Trung bình | Thấp | Trung bình |
| Giấy phép (SPDX) | `Apache-2.0` | `LGPL-3.0` (lõi) | Không áp dụng |
| Bảo trì | 4.8.1, 2026-11-21 (tra 2026-11-29) | Không đánh giá (bị cấm) | Không áp dụng |
| Hỗ trợ .NET 10 | Có | Không đánh giá | Có |
| Lỗ hổng đã biết | Không có cảnh báo tại ngày tra cứu | Không đánh giá | Không áp dụng |

## Quyết định

Chọn **phương án A**. A thắng B ở tiêu chí 2, 3 (và giấy phép); thắng C ở tiêu chí 1, 4, 5.

1. Dùng `Quartz` (dòng phiên bản chính 4.x tại ngày tra cứu) qua `Quartz.Extensions.Hosting`, scheduler chạy **trong host Api** (ADR-0002).
2. **Job store ADO.NET trên PostgreSQL, chế độ cluster**, bảng nằm trong schema `tac_vu_nen`, tạo bằng `migrationBuilder.Sql` trong migration của module TacVuNen (KTB-DL-04). Không dùng RAM job store ngoài unit test.
3. **Hình dạng job**: lớp `<Slice>Job` trong `M.Infrastructure/Jobs/`, thân chỉ tạo scope và gửi `<Slice>Command` qua `ISender`; logic ở handler slice (KTB-TV-01). Mã tác vụ theo DT-KHAC-05.
4. **Chủ thể**: job theo lịch chạy với chủ thể hệ thống; job chạy ngay mang chủ thể đã kích hoạt (KTB-TV-02), để nhật ký kiểm toán ghi đúng người.
5. **Lịch sử**: listener Quartz ghi `LanChay` (`tac_vu_nen.lan_chay`); API xem và chạy ngay do module TacVuNen cung cấp, có permission code. Không dùng dashboard của bên thứ ba.
6. Tác vụ không đồng bộ phát sinh từ command (ví dụ quét tệp sau tải lên) đi bằng integration event/outbox (ADR-0010) hoặc job lên lịch một lần; không dùng `Task.Run` trong request.

## Hệ quả

### Tích cực
- Nhiều bản sao Api không chạy trùng một lần kích hoạt.
- Mọi lần chạy có bản ghi `LanChay` truy vết được ai chạy, khi nào, kết quả.

### Tiêu cực
- Bảng `qrtz_*` do thư viện định nghĩa phải được miễn quy tắc tên của base (từ điển mục 7) và cập nhật khi nâng phiên bản Quartz.
- Base tự làm giao diện quản lý tác vụ.

### Rủi ro còn lại và biện pháp giảm thiểu
- Đồng hồ các bản sao lệch nhau làm cluster nhận định sai: yêu cầu đồng bộ thời gian (NTP) là trách nhiệm đơn vị triển khai, ghi trong ma trận cấp độ 3; giá trị `clusterCheckinInterval` cấu hình được.
- Job chạy dài chiếm luồng: giới hạn số luồng scheduler qua Options; tác vụ dài (xuất nhật ký) chia lô.

### Việc phải làm thêm
- Thêm dòng ngoại lệ cho bảng `qrtz_*` của schema `tac_vu_nen` vào từ điển mục 7 (câu hỏi mở của gói ADR).
- Script SQL tạo bảng Quartz cho PostgreSQL lấy từ kho mã nguồn Quartz.NET đúng phiên bản dùng.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V16 (Security Logging): lần chạy tác vụ có nhật ký.
- Ma trận cấp độ 3: tác vụ kiểm tra toàn vẹn nhật ký định kỳ, sao lưu/dọn dẹp theo lịch.

## Kiểm chứng

- Tự động: test reflection — mọi kiểu triển khai `Quartz.IJob` nằm trong `*.Infrastructure`, namespace kết thúc `.Jobs`, có hằng `MaTacVu` đúng DT-KHAC-05 (KTB-TV-01).
- Tự động: integration test hai scheduler cùng cluster trên Testcontainers, một trigger định kỳ — mỗi lần kích hoạt có đúng một bản ghi `lan_chay`.
- Tự động: integration test chạy ngay bởi người dùng A ghi chủ thể A (KTB-TV-02).
- Tự động: KTB-AT-25 cấm gói `Hangfire*`.

## Ranh giới với rules

ADR này quyết định **thư viện, loại job store, chế độ cluster và nơi chạy**. Hình dạng job, đăng ký, chủ thể, bảng `lan_chay` nằm ở `kien-truc-backend.md` mục 13 và từ điển mục 3.9; danh sách tác vụ cụ thể nằm ở các gói việc của `lo-trinh.md`.
