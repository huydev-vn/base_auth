# ADR-0004: PostgreSQL, một cơ sở dữ liệu, mỗi module một schema

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0010, ADR-0020, ADR-0021; `kien-truc-backend.md` ADR-BE-01, ADR-BE-06, mục 7 (KTB-DL-01 → KTB-DL-06), KTB-TEST-04; `dat-ten.md` DT-DB-01 → DT-DB-09; `tu-dien-thuat-ngu.md` mục 2, mục 9.1 |

## Bối cảnh

- Quyết định đã chốt: cơ sở dữ liệu PostgreSQL; mỗi module một schema PostgreSQL; giao tiếp liên module chỉ qua contracts/integration event + Outbox; single-tenant.
- Cần trả lời cụ thể: (1) một hay nhiều database; (2) ranh giới dữ liệu giữa module được cưỡng chế ra sao; (3) có khóa ngoại xuyên schema không; (4) giao dịch trải nhiều module có được phép không; (5) tài khoản DB nào làm gì.
- Ràng buộc cấp độ 3 (ADR-0001): nhật ký kiểm toán phải được ghi cùng thay đổi (không mất bản ghi), sao lưu/khôi phục phải kiểm thử được, tài khoản chạy ứng dụng theo nguyên tắc đặc quyền tối thiểu.
- Ràng buộc giấy phép (ADR-0007): driver `Npgsql` và provider `Npgsql.EntityFrameworkCore.PostgreSQL` dùng giấy phép `PostgreSQL` (SPDX), là giấy phép dễ dãi kiểu BSD nhưng **không** nằm trong 4 mã MIT/Apache-2.0/BSD-2-Clause/BSD-3-Clause; ADR-0007 QĐ 3 xử lý ngoại lệ này.
- Sau khi tách module, module nghiệp vụ của dự án mới chỉ thêm schema của mình, không được chạm schema của module hệ thống (lõi được phân phối dạng package, ADR-0017).

## Các phương án

### Phương án A — Một database, mỗi module một schema (chọn)
- Mô tả: một database `<maduan>-db`; mỗi module một schema `<module_snake>` (`dinh_danh`, `phan_quyen`, `to_chuc`, `nhat_ky`, `cau_hinh`, `thong_bao`, `tep_tin`, `tac_vu_nen` và schema module nghiệp vụ); mỗi module một `DbContext` với bảng lịch sử migration riêng trong schema của nó.
- Ưu: một đối tượng sao lưu/khôi phục nhất quán tại một thời điểm (`pg_dump` một database); một chuỗi kết nối; outbox của từng module nằm trong giao dịch cục bộ của module; migration theo module độc lập; tách schema sang database khác về sau chỉ là thao tác vận hành vì đã không có khóa ngoại/giao dịch xuyên schema.
- Nhược: ranh giới chỉ là logic (cùng một database), cưỡng chế bằng quy tắc, test và quyền; một tài khoản runtime chung có quyền DML trên mọi schema.

### Phương án B — Mỗi module một database riêng
- Mô tả: 8 database hệ thống và một database cho mỗi module nghiệp vụ, mỗi database một chuỗi kết nối.
- Ưu: cô lập vật lý mạnh nhất; có thể cấp tài khoản riêng từng module; một module truy cập nhầm bảng của module khác là bất khả thi ở mức kết nối.
- Nhược: sao lưu 9+ database không cùng thời điểm, khôi phục có thể cho trạng thái lệch giữa module (event đã giao ở module nhận nhưng outbox của module phát chưa có); số kết nối và cấu hình tăng theo số module; đơn vị triển khai phải quản lý nhiều bí mật; lợi ích cô lập không tương xứng khi mọi module chạy trong một tiến trình (ADR-0002).

### Phương án C — Một database, một schema `public`, bảng có tiền tố module
- Mô tả: mọi bảng trong `public`, tên dạng `<module>_<bang>`.
- Ưu: một `DbContext` có thể ánh xạ mọi bảng; truy vấn nối giữa khái niệm của các module viết thẳng bằng LINQ.
- Nhược: không có ranh giới để cấp quyền theo nhóm bảng; dễ sinh khóa ngoại và join xuyên module, phá ranh giới; trái DT-DB-02; không tách được module ra database khác về sau; trái quyết định đã chốt.

### Phương án D — Hệ quản trị khác (SQL Server) với schema theo module
- Mô tả: như A nhưng trên SQL Server.
- Ưu: EF Core hỗ trợ hạng nhất; có temporal table và Always Encrypted sẵn.
- Nhược: bản không mất phí (Express) giới hạn dung lượng database 10 GB và tài nguyên; bản Standard/Enterprise cần giấy phép thương mại cho mỗi đơn vị triển khai, trái tinh thần ADR-0007; trái quyết định đã chốt (PostgreSQL).

## Đánh giá

| Tiêu chí | A — 1 DB, schema/module | B — DB/module | C — 1 schema, tiền tố | D — SQL Server |
|---|---|---|---|---|
| 1. Đúng | Đạt; outbox nguyên tử trong module, khôi phục nhất quán một thời điểm | Đạt chức năng; khôi phục có thể lệch giữa module | Đạt chức năng | Đạt |
| 2. An toàn | Tốt: tài khoản runtime chỉ DML, NhatKy chỉ `SELECT`/`INSERT` (KTB-DL-06); ít bí mật | Tốt nhất về cô lập; kém về số bí mật phải quản lý | Kém: không có đơn vị cấp quyền theo module | Tốt |
| 3. Nhất quán | Đúng quyết định đã chốt và DT-DB-02 | Lệch "một DB" của ADR-BE-01 | Trái quyết định đã chốt | Trái quyết định đã chốt |
| 4. Kiểm chứng được | Tốt: một container Testcontainers chạy mọi migration; test model EF kiểm schema từng bảng | Trung bình: phải dựng nhiều database trong test | Kém: ranh giới không kiểm được bằng schema | Tốt |
| 5. Bảo trì được | Tốt: migration theo module; tách schema thành DB riêng khi cần | Trung bình: nhiều chuỗi kết nối, nhiều bundle, nhiều bản sao lưu | Kém | Phụ thuộc giấy phép bên thứ ba |
| 6. Hiệu năng đủ dùng | Đủ cho single-tenant; một pool kết nối | Nhiều pool, tổng kết nối lớn hơn | Đủ | Đủ |
| 7. Công sức | Trung bình | Cao | Thấp | Trung bình |

## Quyết định

Chọn **phương án A**. A thắng C ở tiêu chí 2, 3, 4, 5; A thắng B ở tiêu chí 1 (khôi phục nhất quán) và 3; B chỉ hơn A ở mức cô lập vật lý, nhưng trong một tiến trình duy nhất mức cô lập đó không ngăn được mã sai (mã có thể đọc chuỗi kết nối khác), nên không bù được thua thiệt ở tiêu chí 1. D bị loại ở tiêu chí 3 và điều kiện giấy phép.

1. **Một database** `<maduan>-db` (DT-KHAC-06) cho toàn bộ module của một bản cài đặt; một chuỗi kết nối `ConnectionStrings:<maduan>-db` (KTB-DL-03).
2. **Mỗi module một schema**, tên = snake_case của tên module trong từ điển mục 2 (DT-DB-02); không bảng ứng dụng nào nằm trong `public`; mỗi module đúng một `<TenModule>DbContext` với bảng lịch sử migration `<schema>.__ef_migrations_history` (KTB-DL-01).
3. **Không có khóa ngoại xuyên schema.** Tham chiếu sang module khác là cột `<khai_niem>_id` không ràng buộc (DT-DB-04); tính đúng đắn tham chiếu được giữ bằng integration event (ví dụ module nhận xử lý `…DaXoaIntegrationEvent`).
4. **Không có giao dịch trải nhiều `DbContext`** (KTB-DL-03); thay đổi cần phối hợp nhiều module đi qua outbox (ADR-0010).
5. **Hai loại tài khoản DB**: tài khoản migration (DDL, chỉ dùng khi chạy migration bundle ở staging/production, KTB-DL-05) và tài khoản runtime (chỉ DML; riêng bảng nhật ký chỉ `SELECT`, `INSERT`) (KTB-DL-06). Host Api không tự chạy migration ở staging/production.
6. **Phiên bản PostgreSQL**: một phiên bản chính (major) duy nhất, là phiên bản chính ổn định mới nhất được `Npgsql.EntityFrameworkCore.PostgreSQL` dòng 10.x hỗ trợ chính thức tại thời điểm làm gói `GD2-*` đầu tiên; ghim cùng phiên bản chính ở AppHost dev, Testcontainers và `deploy/compose.yaml` (KTB-TEST-04). Nâng phiên bản chính phải qua ADR (NTLV-GP-03 mục 1).
7. **Gói EF/Npgsql** ghim dòng 10.x khớp runtime .NET 10 LTS (tại ngày tra cứu 2026-11-29 nuget.org đã có dòng 11.0.0 dành cho .NET 11; không dùng dòng này).
8. Thời điểm lưu `timestamptz` ở UTC; concurrency token dùng cột hệ thống `xmin` (DT-DB-04, KTB-DL-02).

## Hệ quả

### Tích cực
- Sao lưu và khôi phục là một lệnh `pg_dump`/`pg_restore` cho toàn bộ dữ liệu ứng dụng, thời điểm nhất quán; kiểm thử khôi phục (giai đoạn 6) đơn giản hóa thành một kịch bản.
- Module nghiệp vụ của dự án mới thêm schema riêng, không đụng migration của lõi.
- Tách một module sang database riêng về sau không cần sửa mã nghiệp vụ, chỉ đổi chuỗi kết nối của `DbContext` đó (vì đã không có FK/giao dịch xuyên schema).

### Tiêu cực
- Truy vấn báo cáo cần dữ liệu nhiều module không được join SQL xuyên schema trong mã ứng dụng; phải ghép qua `I<TenModule>Api` hoặc giữ bản sao đọc qua integration event.
- Một tài khoản runtime chung có DML trên mọi schema; ranh giới giữa module ở mức DB không được quyền DB cưỡng chế (chỉ bảng nhật ký được bảo vệ riêng).

### Rủi ro còn lại và biện pháp giảm thiểu
- Mã của module M đọc bảng của module N qua SQL thô: cấm SQL thô trong `Application` (bảng 4.1 của `kien-truc-backend.md`); test đọc mã nguồn migration (KTB-DL-04); reviewer từ chối `FromSql*` nhắc tới schema khác.
- Mất tham chiếu khi bản ghi ở module khác bị xóa: xóa mềm là mặc định (DT-DB-04 cột xóa mềm) và module phát integration event khi xóa.
- Tài khoản runtime bị lộ: không có DDL, không sửa được nhật ký; đơn vị triển khai giới hạn kết nối DB theo mạng (ma trận cấp độ 3, phần đơn vị triển khai).

### Việc phải làm thêm
- Script tạo hai tài khoản DB và cấp quyền trong `deploy/` (gói giai đoạn 2, KTB-DL-06).
- Bổ sung phiên bản PostgreSQL được ghim vào ma trận cấp độ 3 và tài liệu triển khai khi chốt ở giai đoạn 2.

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V13 (Configuration): tài khoản dịch vụ với đặc quyền tối thiểu cho kết nối CSDL.
- ASVS 5.0 V15 (Secure Coding and Architecture): phân tách thành phần.
- Ma trận cấp độ 3: nhóm yêu cầu bảo đảm an toàn dữ liệu (phân quyền truy cập CSDL, sao lưu dự phòng).

## Kiểm chứng

- Tự động: test model EF trong `BaseAuth.ArchitectureTests` — mọi bảng có schema thuộc tập S của từ điển mục 9.1 và bằng snake_case của module chứa `DbContext` (DT-DB-02); không có khóa ngoại nào trỏ sang bảng thuộc schema khác.
- Tự động: KTB-AT-10 (mỗi assembly `*.Modules.<M>.Infrastructure` có đúng một `DbContext` tên `<M>DbContext`).
- Tự động: integration test chạy host bằng tài khoản runtime trên Testcontainers — `ALTER TABLE` thất bại; `UPDATE`/`DELETE` trên bảng nhật ký thất bại (KTB-DL-06).
- Tự động: integration test với `ASPNETCORE_ENVIRONMENT=Production` và DB trống — host không tạo bảng nào (KTB-DL-05).
- Tự động: BannedApiAnalyzers cấm `System.Transactions.TransactionScope` (KTB-AT-31).
- Thủ công: reviewer kiểm tra phiên bản image PostgreSQL trong AppHost, cấu hình Testcontainers và `deploy/compose.yaml` cùng phiên bản chính — đạt khi ba chỗ trùng nhau.

## Ranh giới với rules

ADR này quyết định **hệ quản trị, số database, nguyên tắc schema/FK/giao dịch, hai loại tài khoản DB và cách ghim phiên bản**. Quy ước tên bảng/cột/chỉ mục nằm ở `dat-ten.md` mục 7; cấu trúc `DbContext`, migration, quyền DB nằm ở `kien-truc-backend.md` mục 7; script cấp quyền nằm trong `deploy/` và tài liệu triển khai.
