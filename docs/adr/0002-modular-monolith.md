# ADR-0002: Kiến trúc Modular Monolith, một host API

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-28)
- Liên quan: ADR-0003, 0004, 0006, 0010, 0017, 0018; `kien-truc-backend.md` ADR-BE-01, ADR-BE-07, mục 2, 3, 5, 6, 11

## Bối cảnh

- 8 module hệ thống (`DinhDanh`, `PhanQuyen`, `ToChuc`, `NhatKy`, `CauHinh`, `ThongBao`, `TepTin`, `TacVuNen`) có sẵn; dự án mới chỉ thêm module nghiệp vụ.
- Đã chốt: Modular Monolith, single-tenant, Docker Linux; liên module chỉ qua contracts/integration event + Outbox.
- Đội vận hành nhỏ; cấp độ 3 (ADR-0001) đòi truy vết nhất quán, sao lưu/khôi phục kiểm thử được; mỗi thành phần thêm là bề mặt phải gia cố.

## Phương án đã xét

- A. Microservices: loại, cần broker, tracing phân tán, giao dịch phân tán, bề mặt mạng tăng, đội nhỏ không vận hành nổi.
- B. Monolith phân tầng không chia module: loại, không có ranh giới, không đóng gói package được (ADR-0017).
- C. Modular Monolith: chọn.

## Quyết định

Chọn **C**.

1. Một tiến trình host API chứa mọi module; một tiến trình host BFF (ADR-0006). Không có worker riêng: tác vụ nền chạy trong host API (ADR-0011).
2. Một CSDL PostgreSQL, mỗi module một schema (ADR-0004).
3. Ranh giới module cưỡng chế bằng hai lớp: tham chiếu project (chỉ thấy `Contracts` của module khác) và test kiến trúc. Quyền DB **không** cưỡng chế ranh giới module: không tách role PostgreSQL theo module vì một tiến trình duy nhất giữ mọi chuỗi kết nối nên lợi ích bảo mật thấp, chi phí vận hành cao (QD-024). Riêng schema `nhat_ky`, quyền DB và trigger là lớp chống sửa đổi thật (ADR-0020, NK-14).
4. Liên module chỉ qua ba kênh của KTB-GT-01 (đọc đồng bộ qua `I<TenModule>Api`, integration event qua outbox, port của Building Blocks).
5. Danh sách module đăng ký tường minh trong `Program.cs` của host (không quét assembly).
6. Tách module thành dịch vụ riêng phải có ADR mới thay thế một phần ADR này.

## Hệ quả

- Đơn vị triển khai vận hành 2 image ứng dụng (`api`, `bff`) cùng PostgreSQL, Valkey, kho đối tượng, ClamAV; sao lưu là một CSDL và một kho đối tượng.
- Mọi module phát hành cùng nhau; scale theo tiến trình, không theo module.
- Rủi ro xói mòn ranh giới: test kiến trúc mỗi PR (KTB-TEST-02), cấm `InternalsVisibleTo` giữa module (ADR-BE-11).
- Tác vụ nặng: chạy qua Quartz (ADR-0011) với giới hạn số luồng; rate limiting ở pipeline.
- Việc thêm: test kiến trúc ranh giới module (`GD2-KT-01`).
- Ma trận: ASVS 5.0 V15 (phân tách thành phần, giảm bề mặt); cấp độ 3 nhóm thiết kế và phân tách chức năng.

## Kiểm chứng

- Tự động: test duyệt `.slnx` — chỉ có đúng hai host chạy được (`<TenDuAn>.Api`, `<TenDuAn>.Bff`) ngoài `AppHost` dev; ArchUnitNET và test duyệt `.csproj` theo KTB-TEST-02 (module không tham chiếu `Domain`/`Application`/`Infrastructure` của module khác).
- Tự động: test đọc `deploy/compose.yaml` — service ứng dụng chỉ gồm `api`, `bff` (DT-TK-01).
- Thủ công: reviewer từ chối PR thêm host thứ ba hoặc kênh liên module ngoài KTB-GT-01 mà không có ADR.

## Ranh giới với rules

ADR quyết định kiểu kiến trúc và số tiến trình; cấu trúc thư mục, luật phụ thuộc, kênh giao tiếp, đăng ký module nằm ở `kien-truc-backend.md`.
