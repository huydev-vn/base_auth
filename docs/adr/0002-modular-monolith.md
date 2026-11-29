# ADR-0002: Kiến trúc Modular Monolith, một host API

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-28 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0003, ADR-0004, ADR-0006, ADR-0010, ADR-0017, ADR-0018; `kien-truc-backend.md` ADR-BE-01, ADR-BE-07, mục 2, 3, 6 |

## Bối cảnh

- base_auth là bộ khung cho mọi dự án sau: 8 module hệ thống (`DinhDanh`, `PhanQuyen`, `ToChuc`, `NhatKy`, `CauHinh`, `ThongBao`, `TepTin`, `TacVuNen`) có sẵn, dự án mới chỉ thêm module nghiệp vụ.
- Quyết định đã chốt: backend là Modular Monolith; mỗi đơn vị triển khai một bản riêng (single-tenant) bằng Docker trên Linux; giao tiếp liên module chỉ qua contracts/integration event + Outbox.
- Đơn vị triển khai thường là một cơ quan/doanh nghiệp có đội vận hành nhỏ; hạ tầng thường là một hoặc vài máy chủ Linux.
- Cấp độ 3 (ADR-0001) đòi hỏi truy vết nhất quán (nhật ký kiểm toán đi cùng thay đổi), sao lưu/khôi phục kiểm thử được, và cấu hình an toàn mặc định — mọi thành phần chạy thêm là thêm bề mặt phải gia cố và phải đưa vào ma trận.
- ADR này chính thức hóa ADR-BE-01 đã viết trong `kien-truc-backend.md`.

## Các phương án

### Phương án A — Microservices (mỗi module một dịch vụ, một CSDL)
- Mô tả: 8 dịch vụ triển khai độc lập, giao tiếp qua HTTP/gRPC và message broker.
- Ưu: mở rộng và triển khai từng module độc lập; cô lập lỗi theo tiến trình; ranh giới module được mạng cưỡng chế.
- Nhược: cần message broker, tracing phân tán, quản lý bí mật cho từng dịch vụ, nhiều CSDL phải sao lưu đồng bộ; giao dịch liên module thành giao dịch phân tán; bề mặt tấn công mạng nội bộ tăng; đội vận hành của đơn vị không đủ sức vận hành; lợi ích mở rộng độc lập không có giá trị khi tải của một đơn vị single-tenant nhỏ.

### Phương án B — Monolith phân tầng, không chia module
- Mô tả: một project Domain, một Application, một Infrastructure cho toàn hệ thống.
- Ưu: ít project; một `DbContext`; truy vấn chéo khái niệm thoải mái.
- Nhược: không có ranh giới giữa khái niệm hệ thống và khái niệm nghiệp vụ của dự án; không đóng gói 8 module hệ thống thành package (ADR-0017) được; theo thời gian mọi thứ phụ thuộc mọi thứ, nâng cấp base sẽ đụng mã dự án.

### Phương án C — Modular Monolith (chọn)
- Mô tả: một tiến trình `BaseAuth.Api` (dự án mới: `<TenDuAn>.Api`) nạp mọi module; một CSDL PostgreSQL, mỗi module một schema (ADR-0004); ranh giới module cưỡng chế bằng tham chiếu project, test kiến trúc và quyền DB; host thứ hai `BaseAuth.Bff` chỉ làm BFF (ADR-0006).
- Ưu: một đơn vị triển khai, một CSDL để sao lưu; giao dịch cục bộ trong module; ranh giới module rõ để đóng gói package; vẫn giữ đường tách module thành dịch vụ riêng về sau vì giao tiếp đã qua contracts và integration event.
- Nhược: mọi module chung vòng đời phát hành và chung tài nguyên tiến trình; ranh giới không được mạng cưỡng chế nên phải có test kiến trúc nghiêm ngặt; một module lỗi bộ nhớ ảnh hưởng toàn bộ.

## Đánh giá

| Tiêu chí | A — Microservices | B — Monolith không module | C — Modular Monolith |
|---|---|---|---|
| 1. Đúng | Đạt chức năng, nhưng nhất quán giữa module chỉ đạt được bằng saga/bù trừ | Đạt chức năng | Đạt; nhất quán trong module bằng giao dịch cục bộ, liên module bằng outbox |
| 2. An toàn | Kém: nhiều điểm cuối mạng nội bộ, nhiều bí mật, nhiều CSDL phải gia cố | Trung bình: không cô lập dữ liệu giữa khái niệm | Tốt: một điểm vào API, quyền DB tách theo schema (KTB-DL-06), bề mặt mạng nhỏ |
| 3. Nhất quán | Trái quyết định đã chốt | Trái quyết định đã chốt | Đúng quyết định đã chốt |
| 4. Kiểm chứng được | Khó: test tích hợp cần dựng nhiều dịch vụ | Dễ chạy test nhưng không test được ranh giới | Tốt: ranh giới kiểm bằng ArchUnitNET và duyệt `.csproj` (KTB-TEST-02), test tích hợp một host |
| 5. Bảo trì được | Kém cho đội nhỏ | Kém khi dự án lớn dần; không đóng gói được | Tốt: module thêm/bớt bằng đăng ký tường minh (ADR-BE-07) |
| 6. Hiệu năng đủ dùng | Thừa; độ trễ mạng giữa dịch vụ | Đủ | Đủ cho single-tenant; scale ngang bằng nhiều bản sao Api |
| 7. Công sức | Cao nhất | Thấp nhất | Trung bình |

## Quyết định

Chọn **phương án C**. Lý do: thắng A ở tiêu chí 2, 3, 4, 5; thắng B ở tiêu chí 2, 3, 5; công sức (tiêu chí 7) không được dùng làm lý do.

1. Một tiến trình host API chứa toàn bộ module hệ thống và module nghiệp vụ; một tiến trình host BFF (ADR-0006). Không có tiến trình worker riêng: tác vụ nền chạy trong host API (ADR-0011).
2. Ranh giới module được cưỡng chế bằng ba lớp: tham chiếu project (module chỉ thấy `Contracts` của module khác), test kiến trúc, quyền DB theo schema.
3. Module tương tác với nhau chỉ qua ba kênh của KTB-GT-01 (đọc đồng bộ qua `I<TenModule>Api`, integration event qua outbox, port của Building Blocks).
4. Danh sách module được đăng ký tường minh trong `Program.cs` của host (không quét assembly) vì danh sách module là cấu hình an ninh.
5. Muốn tách một module thành dịch vụ riêng phải có ADR mới thay thế một phần ADR này.

## Hệ quả

### Tích cực
- Đơn vị triển khai chỉ vận hành 2 image ứng dụng (`api`, `bff`) cùng PostgreSQL, Redis, kho đối tượng, ClamAV.
- Sao lưu/khôi phục là một CSDL và một kho đối tượng.
- Nhật ký kiểm toán đi qua outbox trong cùng giao dịch với thay đổi nghiệp vụ, không mất bản ghi khi lỗi mạng.

### Tiêu cực
- Mọi module phát hành cùng nhau; lỗi ở một module có thể chặn phát hành của cả base.
- Scale theo tiến trình, không theo module; module nặng (xuất nhật ký) dùng chung CPU với module đăng nhập.

### Rủi ro còn lại và biện pháp giảm thiểu
- Ranh giới bị xói mòn dần do lời gọi tắt: test kiến trúc chạy ở mỗi PR (KTB-TEST-02), cấm `InternalsVisibleTo` giữa module (ADR-BE-11).
- Tác vụ nặng làm chậm request: tác vụ dài chạy qua Quartz (ADR-0011) với giới hạn số luồng; rate limiting ở pipeline.

### Việc phải làm thêm
- Test kiến trúc cho ranh giới module ở giai đoạn 2 (`GD2-KT-01`).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 chương V15 (Secure Coding and Architecture): phân tách thành phần, giảm bề mặt tấn công.
- Ma trận cấp độ 3: nhóm yêu cầu bảo đảm an toàn ứng dụng về thiết kế và phân tách chức năng.

## Kiểm chứng

- Tự động: test duyệt `.slnx` — chỉ có đúng hai host chạy được (`<TenDuAn>.Api`, `<TenDuAn>.Bff`) ngoài `AppHost` dev; test ArchUnitNET và test duyệt `.csproj` theo KTB-TEST-02 (module không tham chiếu `Domain`/`Application`/`Infrastructure` của module khác).
- Tự động: test đọc `deploy/compose.yaml` — service ứng dụng chỉ gồm `api`, `bff` (DT-TK-01).
- Thủ công: reviewer từ chối PR thêm project host thứ ba hoặc thêm kênh giao tiếp liên module ngoài KTB-GT-01 mà không có ADR.

## Ranh giới với rules

ADR này quyết định **kiểu kiến trúc và số tiến trình**. Cấu trúc thư mục, danh sách project, luật phụ thuộc, kênh giao tiếp và cách đăng ký module nằm ở `kien-truc-backend.md` mục 2, 3, 5, 6, 11.
