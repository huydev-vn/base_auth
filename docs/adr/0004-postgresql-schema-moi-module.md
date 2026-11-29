# ADR-0004: PostgreSQL, một cơ sở dữ liệu, mỗi module một schema

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-29)
- Liên quan: ADR-0002, 0010, 0020, 0021; `kien-truc-backend.md` ADR-BE-01, ADR-BE-06, mục 7 (KTB-DL-01 → 06), KTB-TEST-04; `dat-ten.md` DT-DB-01 → 09; `tu-dien-thuat-ngu.md` mục 2, 9.1

## Bối cảnh

- Đã chốt: PostgreSQL; mỗi module một schema; liên module qua contracts/integration event + Outbox; single-tenant.
- Cấp độ 3 (ADR-0001): nhật ký kiểm toán ghi cùng thay đổi, sao lưu/khôi phục kiểm thử được, tài khoản runtime đặc quyền tối thiểu.
- `Npgsql` và `Npgsql.EntityFrameworkCore.PostgreSQL` dùng giấy phép `PostgreSQL` (ngoài 4 mã của ADR-0007); ngoại lệ xử lý ở ADR-0007 QĐ 3.
- Module nghiệp vụ dự án mới chỉ thêm schema của mình (lõi là package, ADR-0017).

## Phương án đã xét

- A. Một database, mỗi module một schema: chọn.
- B. Mỗi module một database: loại, sao lưu không cùng thời điểm nên khôi phục lệch giữa module, nhiều bí mật, cô lập thừa khi cùng một tiến trình.
- C. Một schema `public`, tiền tố bảng: loại, không có đơn vị cấp quyền, dễ FK/join xuyên module, trái DT-DB-02.
- D. SQL Server: loại, giấy phép thương mại/giới hạn 10 GB bản Express, trái ADR-0007 và quyết định đã chốt.

## Quyết định

Chọn **A**.

1. **Một database** `<maduan>-db` (DT-KHAC-06); một chuỗi kết nối `ConnectionStrings:<maduan>-db` (KTB-DL-03).
2. **Mỗi module một schema** = snake_case tên module trong từ điển mục 2 (DT-DB-02): `dinh_danh`, `phan_quyen`, `to_chuc`, `nhat_ky`, `cau_hinh`, `thong_bao`, `tep_tin`, `tac_vu_nen` và schema module nghiệp vụ. Không bảng ứng dụng nào trong `public`; mỗi module đúng một `<TenModule>DbContext` với bảng lịch sử migration `<schema>.__ef_migrations_history` (KTB-DL-01).
3. **Không có khóa ngoại xuyên schema.** Tham chiếu module khác là cột `<khai_niem>_id` không ràng buộc (DT-DB-04); tính đúng tham chiếu giữ bằng integration event.
4. **Không có giao dịch trải nhiều `DbContext`** (KTB-DL-03); phối hợp nhiều module qua outbox (ADR-0010).
5. **Bốn role PostgreSQL** (CSDL-26): sở hữu (`NOLOGIN`), migration (DDL, chỉ dùng khi chạy migration bundle ở staging/production, KTB-DL-05), ứng dụng (runtime, chỉ DML, không DDL, KTB-DL-06), sao lưu (đọc). **Không** tách role theo module (QD-024): một tiến trình duy nhất giữ mọi chuỗi kết nối nên lợi ích bảo mật thấp, chi phí vận hành cao; ranh giới module do tham chiếu project và test kiến trúc cưỡng chế, không do DB. **Riêng schema `nhat_ky`**: role ứng dụng bị `REVOKE UPDATE, DELETE, TRUNCATE` trên các bảng nhật ký, cộng trigger chặn sửa/xóa (NK-14) — lớp chống sửa đổi thật. Host Api không tự chạy migration ở staging/production.
6. **Phiên bản PostgreSQL**: một major duy nhất, là major ổn định mới nhất được `Npgsql.EntityFrameworkCore.PostgreSQL` 10.x hỗ trợ chính thức tại thời điểm làm gói `GD2-*` đầu tiên; ghim cùng major ở AppHost dev, Testcontainers và `deploy/compose.yaml` (KTB-TEST-04). Nâng major phải qua ADR (NTLV-GP-03 mục 1).
7. **Gói EF/Npgsql** ghim dòng 10.x khớp .NET 10 LTS; không dùng dòng 11.x (dành cho .NET 11, tra cứu 2026-11-29).
8. Thời điểm lưu `timestamptz` ở UTC; concurrency token dùng cột hệ thống `xmin` (DT-DB-04, KTB-DL-02).

## Hệ quả

- Sao lưu/khôi phục là một lệnh `pg_dump`/`pg_restore`, thời điểm nhất quán; tách module sang database riêng về sau chỉ đổi chuỗi kết nối của `DbContext` đó.
- Báo cáo nhiều module không join SQL xuyên schema; ghép qua `I<TenModule>Api` hoặc bản sao đọc qua integration event.
- Role ứng dụng chung có DML trên mọi schema; DB không chặn module này ghi bảng module khác — chỉ bảng nhật ký được bảo vệ riêng (REVOKE + trigger).
- Rủi ro đọc bảng module khác bằng SQL thô: cấm SQL thô trong `Application` (bảng 4.1 `kien-truc-backend.md`); test đọc mã migration (KTB-DL-04); reviewer từ chối `FromSql*` nhắc schema khác.
- Mất tham chiếu khi xóa: xóa mềm là mặc định (DT-DB-04) và module phát integration event khi xóa.
- Tài khoản runtime bị lộ: không có DDL, không sửa được nhật ký; đơn vị triển khai giới hạn kết nối DB theo mạng.
- Việc thêm: script tạo bốn role DB và cấp quyền trong `deploy/` (giai đoạn 2, KTB-DL-06); ghi phiên bản PostgreSQL ghim vào ma trận cấp độ 3 và tài liệu triển khai.
- Ma trận: ASVS 5.0 V13 (tài khoản dịch vụ đặc quyền tối thiểu), V15; cấp độ 3 nhóm an toàn dữ liệu (phân quyền CSDL, sao lưu).

## Kiểm chứng

- Tự động: test model EF trong `BaseAuth.ArchitectureTests` — mọi bảng có schema thuộc tập S của từ điển mục 9.1 và bằng snake_case của module chứa `DbContext` (DT-DB-02); không có FK trỏ sang schema khác.
- Tự động: KTB-AT-10 (mỗi assembly `*.Modules.<M>.Infrastructure` đúng một `DbContext` tên `<M>DbContext`).
- Tự động: integration test chạy host bằng tài khoản runtime trên Testcontainers — `ALTER TABLE` thất bại; `UPDATE`/`DELETE` trên bảng nhật ký thất bại (KTB-DL-06).
- Tự động: integration test `ASPNETCORE_ENVIRONMENT=Production` với DB trống — host không tạo bảng nào (KTB-DL-05).
- Tự động: BannedApiAnalyzers cấm `System.Transactions.TransactionScope` (KTB-AT-31).
- Thủ công: phiên bản image PostgreSQL trong AppHost, Testcontainers và `deploy/compose.yaml` cùng major.

## Ranh giới với rules

ADR quyết định hệ quản trị, số database, nguyên tắc schema/FK/giao dịch, bốn role DB (không tách theo module), ghim phiên bản; quy ước tên ở `dat-ten.md` mục 7, `DbContext`/migration/quyền DB ở `kien-truc-backend.md` mục 7, script cấp quyền trong `deploy/`.
