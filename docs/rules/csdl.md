# Quy tắc cơ sở dữ liệu PostgreSQL

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-CSDL |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi `DbContext`, entity, cấu hình EF Core, migration, SQL viết tay, script DB trong `deploy/`, seed, sao lưu/khôi phục của base_auth và dự án tạo từ template |
| Dẫn chiếu | [`dat-ten.md`](./dat-ten.md) mục 7 (DT-DB-01..09); [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md); [`kien-truc-backend.md`](./kien-truc-backend.md) mục 7, 8 (KTB-DL, KTB-OB); [`api.md`](./api.md) (API-09, 11, 13, 14, 15, 18); [`nhat-ky.md`](./nhat-ky.md); ADR-0004, ADR-0020, ADR-0021 |

## 0. Cách đọc

- Mã `CSDL-<SỐ>`. **BẮT BUỘC**: vi phạm không được merge. **KHUYẾN NGHỊ**: ngoại lệ nếu PR ghi lý do.
- *Kiểm chứng* nêu tiêu chí đạt/không đạt; công cụ dựng ở giai đoạn 2, trước đó reviewer kiểm thủ công đúng tiêu chí.
- Không lặp `dat-ten.md` mục 7 và `kien-truc-backend.md` mục 7, 8. Mâu thuẫn tên: `dat-ten.md` thắng; cấu trúc: ADR/`kien-truc-backend.md` thắng; hành vi: báo agent quản lý.
- Khái niệm chưa có trong từ điển liệt kê ở mục 13; gói việc cần nó không bắt đầu trước khi từ điển bổ sung.
- "Bảng của ta" = bảng ánh xạ entity do dự án viết; "bảng thư viện" = DT-DB-07.
- Ví dụ dùng module `PhanQuyen`, khái niệm `VaiTro`. ✅ = đúng, ❌ = sai.

## 1. Máy chủ, schema, kiểu dữ liệu

**CSDL-01 (BẮT BUỘC) — Một cơ sở dữ liệu, mỗi module một schema, schema `public` bị khóa.**
- Một cơ sở dữ liệu PostgreSQL mỗi bản triển khai; major theo ADR-0004, ≥ 16. Dev (Aspire), test (Testcontainers), production cùng major (KTB-TEST-04).
- Bảng module chỉ nằm trong schema module (DT-DB-02, DT-DB-08, KTB-DL-01). `public` không chứa bảng, view, hàm, trigger của ứng dụng.
- Script khởi tạo (`deploy/postgres/`, chạy một lần bằng tài khoản quản trị): `REVOKE CREATE ON SCHEMA public FROM PUBLIC`; `REVOKE ALL ON DATABASE <csdl> FROM PUBLIC`; tạo role (CSDL-26); tạo schema module với chủ sở hữu là role sở hữu; tạo extension cho phép.
- Extension cho phép (đóng): `btree_gist` (exclusion constraint, `ex_phan_cong_vai_tro_trung_hieu_luc`, DT-DB-05). Extension do script khởi tạo tạo, không do migration (KTB-DL-04). Thêm extension khác: sửa quy tắc này qua PR được agent quản lý duyệt, kèm lý do đo được.

*Kiểm chứng:* integration test sau migration: `SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname = 'public' AND c.relkind IN ('r','v','m','p')` = 0; `pg_extension` chỉ có `plpgsql` và extension cho phép; role ứng dụng `CREATE TABLE public.x (id int)` bị từ chối; tag image PostgreSQL trong `BaseAuth.AppHost`, fixture Testcontainers, `deploy/compose.yaml` cùng major.

**CSDL-02 (BẮT BUỘC) — Tên đối tượng DB theo DT-DB-01..09**; bảng phải có trong từ điển (DT-DB-03). Không đặt mẫu tên nào ngoài tên hàm/trigger NhatKy ở `nhat-ky.md` NK-15. *Kiểm chứng:* test DT-DB-01..09 (`dat-ten.md` mục 15).

**CSDL-03 (BẮT BUỘC) — Bảng ánh xạ kiểu.** Cột của bảng của ta chỉ dùng kiểu dưới đây; kiểu khác bị cấm.

| Kiểu .NET / ý nghĩa | Kiểu PostgreSQL | Ghi chú |
|---|---|---|
| Id kiểu mạnh `<KhaiNiem>Id`, `Guid` | `uuid` | CSDL-04 |
| `string` | `varchar(n)` | `n` theo CSDL-11 |
| enum | `text` + check | DT-DB-09 |
| `bool` | `boolean` | |
| `int` / `long` | `integer` / `bigint` | thời lượng, kích thước theo DT-CHUYEN-07 |
| `decimal` | `numeric(p, s)` khai báo tường minh (`HasPrecision`) | |
| `DateTimeOffset` | `timestamptz` | CSDL-09 |
| `DateOnly` | `date` | |
| `DiaChiIp` | `inet` | |
| `Hash`, `BanGhiTruocHash` | `varchar(64)` hex thường, check `~ '^[0-9a-f]{64}$'` | |
| Giá trị mã hóa trường | `bytea` | CSDL-17; cột thư viện kiểu `text` là ngoại lệ |
| JSON có cấu trúc | `jsonb` hoặc `text` + check `IS JSON` | CSDL-19 |

Cấm: `timestamp without time zone`, `time`, `timetz`, `money`, `real`/`double precision` cho giá trị cần chính xác, `char(n)`, `json`, `serial`/`bigserial`/`identity` làm khóa chính bảng của ta, `DateTime` trong entity, `CREATE TYPE`/`CREATE DOMAIN`, mảng PostgreSQL thay cho bảng con.
*Kiểm chứng:* test duyệt `IModel` mọi `DbContext`: `GetColumnType()` thuộc tập trên; không thuộc tính `DateTime`/`DateTime?`; mọi `decimal` có `GetPrecision()` và `GetScale()` khác null; mọi khóa chính `ValueGenerated == Never`.

## 2. Khóa

**CSDL-04 (BẮT BUỘC) — Khóa chính là UUID v7 do ứng dụng sinh, bọc trong Id kiểu mạnh.**
- Mọi bảng của ta có khóa chính một cột `id uuid` (DT-DB-04), kể cả bảng nối (thêm unique index trên cặp khóa ngoại).
- UUID v7 (RFC 9562) sinh trong phương thức tạo của aggregate root/entity bằng `Guid.CreateVersion7(thoiDiem)`, `thoiDiem` truyền vào phương thức Domain (KTB-DOM-03, từ `TimeProvider`). EF `ValueGeneratedNever()`; cột `id` không có `DEFAULT`.
- Thuộc tính khóa trong mã là `<KhaiNiem>Id` (`readonly record struct`, `dat-ten.md` bảng 6.2) với value converter sang `Guid`.
- Id **không bao giờ** là bí mật/bằng chứng quyền truy cập (token, liên kết tải xuống, mã xác nhận là giá trị ngẫu nhiên riêng ≥ 128 bit); không dùng Id suy thứ tự tạo — dùng `thoi_diem_tao`.
- Bảng thư viện giữ khóa của thư viện: `identity_user_*`, `openiddict_*` dùng `Guid` do Npgsql EF Core sinh phía client; `data_protection_keys` dùng `integer` identity; bảng Quartz.NET dùng khóa ghép của Quartz.
- Đánh giá phương án: ADR-0021 (chọn UUID v7 sinh ở ứng dụng).

❌ `public Guid Id { get; set; } = Guid.NewGuid();`; ❌ `HasDefaultValueSql("gen_random_uuid()")`.
*Kiểm chứng:* test model EF — khóa chính là cột `id` `uuid`, `ValueGenerated == Never`, không `DefaultValueSql`, kiểu CLR là `readonly record struct` `<TênEntity>Id`; BannedApiAnalyzers (`RS0030`, `src/backend/BannedSymbols.txt`) cấm `Guid.NewGuid()` và `Guid.CreateVersion7()` không tham số trong mã nguồn (trừ project test); unit test Domain: nibble phiên bản = `7`, 48 bit đầu = mili giây Unix của `thoiDiem`.

**CSDL-05 (BẮT BUỘC) — Khóa ngoại và tham chiếu xuyên module.**
- Tham chiếu **cùng schema** có FK (`fk_…`, DT-DB-05) `ON DELETE RESTRICT`. `ON DELETE CASCADE` chỉ từ entity con tới root **cùng aggregate**, chỉ có tác dụng khi root bị xóa vật lý bởi tác vụ `DonDep` (CSDL-07).
- Tham chiếu **sang schema module khác** không có FK (DT-DB-04); handler kiểm tra hợp lệ qua `I<TenModule>Api` (KTB-GT-04); đối tượng bị xóa thì module sở hữu phát integration event (ví dụ `DonViDaXoaIntegrationEvent`), module tham chiếu xử lý (KTB-GT-05).
- Mọi cột khóa ngoại (kể cả xuyên module, `chu_the_id`, `doi_tuong_id`) có chỉ mục mà cột đó là cột đầu.
- Không tham chiếu bản ghi đã xóa mềm khi tạo/cập nhật: trả `404 HeThong.TaiNguyen.KhongTimThay` nếu Id chỉ tới bản ghi `da_xoa = true`.

*Kiểm chứng:* test model EF — mọi FK `DeleteBehavior.Restrict` trừ cặp con→root cùng aggregate (danh sách cặp liệt kê tường minh); không FK nào trỏ sang schema khác; integration test `pg_constraint` + `pg_index`: mọi cột FK và mọi cột tên kết thúc `_id` (trừ `id`) là cột đầu của ít nhất một chỉ mục.

## 3. Cột kiểm toán, xóa mềm, concurrency, thời gian

**CSDL-06 (BẮT BUỘC) — Cột kiểm toán chuẩn theo loại bảng.** Tên cột theo DT-DB-04; giá trị do interceptor `SaveChanges` của Building Blocks điền từ `TimeProvider` và `IChuTheHienTai` (KTB-DL-02), ghi đè mọi giá trị mã tự đặt.

| Loại bảng | `thoi_diem_tao`, `tao_boi_id` | `thoi_diem_cap_nhat`, `cap_nhat_boi_id` | `da_xoa`, `thoi_diem_xoa`, `xoa_boi_id` | `ConcurrencyToken` (`xmin`) |
|---|---|---|---|---|
| Aggregate root có slice `Xoa` | có | có | có (CSDL-07) | có |
| Aggregate root không có slice `Xoa` (ví dụ `phien_dang_nhap`, `thong_diep`, `lan_chay`) | có | có | không | có khi có slice `CapNhat` hoặc hành động dạng 4 |
| Entity con | có | có | không | không (dùng của root, CSDL-08) |
| Bảng nối thuần túy | có | không | không (`HuyGan` xóa vật lý) | không |
| Hai bảng nhật ký | chỉ `thoi_diem_tao`; chủ thể ở `chu_the_id` + `loai_chu_the` (NK-02, NK-08) | không | không | không |
| Bảng outbox, inbox, idempotency (CSDL-20) | chỉ `thoi_diem_tao` | không | không | không |
| Bảng thư viện | theo thư viện; riêng `dinh_danh.tai_khoan` có đủ cột dòng 1 | | | |

- Mọi cột kiểm toán `NOT NULL`. Khi tạo: `thoi_diem_cap_nhat` = `thoi_diem_tao`, `cap_nhat_boi_id` = `tao_boi_id`.
- Hành động do hệ thống (tác vụ nền, seed, luồng ẩn danh) ghi chủ thể `LoaiChuThe.HeThong` với một hằng UUID cố định khác toàn số 0, khai báo một lần trong `BaseAuth.BuildingBlocks.Domain` (tên: mục 13 dòng 1). Mọi cột `tao_boi_id`, `cap_nhat_boi_id`, `xoa_boi_id`, `chu_the_id` có check khác `00000000-0000-0000-0000-000000000000`.
- Các cột `*_boi_id` chỉ chứa Id; không lưu tên, tên đăng nhập, email chủ thể (KTB-GT-03).

*Kiểm chứng:* test model EF phân loại entity (root có/không slice `Xoa` xác định bằng reflection tìm `Xoa<KhaiNiem>Command`) và kiểm tra đúng tập cột theo bảng, cột kiểm toán không nullable; integration test: tạo với chủ thể A, cập nhật với B → `tao_boi_id` = A, `cap_nhat_boi_id` = B, `thoi_diem_*` = `FakeTimeProvider`; mã gán `ThoiDiemTao` tùy ý vẫn ra giá trị interceptor; `IChuTheHienTai` trả UUID toàn số 0 → DB từ chối.

**CSDL-07 (BẮT BUỘC) — Xóa mềm và unique index.**
1. **Phạm vi:** aggregate root có slice `Xoa` dùng xóa mềm (DoD-UC mục 10); bảng nối, entity con, bảng kỹ thuật xóa vật lý; hai bảng nhật ký không được xóa (NK-18).
2. **Cơ chế:** interceptor chuyển `Remove` thành cập nhật `da_xoa = true`, `thoi_diem_xoa`, `xoa_boi_id` (KTB-DL-02). Query filter toàn cục `DaXoa == false` cho mọi entity xóa mềm. Check `ck_<bang>_da_xoa_hop_le`: `(da_xoa = false AND thoi_diem_xoa IS NULL AND xoa_boi_id IS NULL) OR (da_xoa = true AND thoi_diem_xoa IS NOT NULL AND xoa_boi_id IS NOT NULL)`.
3. **Unique:** mọi ràng buộc duy nhất nghiệp vụ trên bảng có `da_xoa` là unique index có điều kiện `WHERE da_xoa = false` (DT-DB-06); cấm `UNIQUE` constraint không điều kiện trên bảng xóa mềm.
4. **Khôi phục:** slice `KhoiPhuc<KhaiNiem>` kiểm tra trước giá trị duy nhất có bị bản ghi còn hiệu lực dùng không; có thì `409 <Module>.<KhaiNiem>.MaDaTonTai` (hoặc mã trùng tương ứng). Vi phạm unique lúc lưu (đồng thời) được Building Blocks chuyển thành cùng lỗi (KTB-LOI-02).
5. **`IgnoreQueryFilters()`** chỉ trong: handler `KhoiPhuc…`; slice `LayDanhSach…` có tham số lọc `daXoa` được gói việc cho phép tường minh; tác vụ `DonDep…`. Mỗi lần dùng có chú thích nêu một trong ba lý do.
6. **Xóa vật lý bản ghi đã xóa mềm** chỉ do tác vụ `DonDep…` của module sở hữu khi gói việc nêu thời hạn giữ (ví dụ `GD3-TEPTIN-02`) hoặc theo quy trình yêu cầu của chủ thể dữ liệu (chờ CH-04). Không slice HTTP nào xóa vật lý bản ghi xóa mềm.

❌ `HasIndex(x => x.Ma).IsUnique()` trên `vai_tro` thiếu `HasFilter("da_xoa = false")`; ❌ `ExecuteDeleteAsync()` trên `phan_quyen.vai_tro`.
*Kiểm chứng:* test DT-DB-06; test model EF — mọi entity có `DaXoa` có query filter và check `ck_<bang>_da_xoa_hop_le`; test tìm chuỗi — `IgnoreQueryFilters` chỉ trong thư mục slice bắt đầu `KhoiPhuc`/`LayDanhSach`, hoặc `Job`/handler `DonDep…`, dòng trước có chú thích; `ExecuteDeleteAsync` trên `DbSet` có `DaXoa` chỉ trong slice `DonDep…`; integration test: xóa vai trò mã `A`, tạo mới mã `A` thành công, khôi phục vai trò cũ nhận `409 PhanQuyen.VaiTro.MaDaTonTai`.

**CSDL-08 (BẮT BUỘC) — Concurrency token là cột hệ thống `xmin`.**
- Root có `ConcurrencyToken` (CSDL-06) ánh xạ thuộc tính `ConcurrencyToken` kiểu `uint` vào `xmin` bằng `IsRowVersion()` của Npgsql (KTB-DL-02); không tạo cột phiên bản riêng. Giá trị là nội dung `ETag` (API-14).
- **Aggregate nhiều bảng:** khi entity con hoặc dòng bảng nối thay đổi (thêm, sửa, xóa), interceptor đánh dấu root `Modified` và cập nhật `thoi_diem_cap_nhat`, `cap_nhat_boi_id` của root trong cùng lần lưu (API-14).
- `xmin` quay vòng 32 bit (chấp nhận được trong khoảng `GET`–`PUT`); khôi phục `pg_dump` đổi mọi `xmin` → client giữ `ETag` cũ nhận `412` và tải lại (đúng ngữ nghĩa).
- So khớp token trong câu `UPDATE … WHERE id = @id AND xmin = @xmin` do EF sinh; không đọc rồi so sánh ở mã ứng dụng (API-15).
- Không có `ConcurrencyToken`: hai bảng nhật ký, bảng kỹ thuật, bảng nối, entity con.

*Kiểm chứng:* test model EF — mọi root thuộc dòng 1, 2 bảng CSDL-06 có `ConcurrencyToken` ánh xạ `xmin`, `IsConcurrencyToken == true`, `ValueGenerated == OnAddOrUpdate`; không cột nào chứa `version`/`phien_ban` dùng làm concurrency; integration test: `Gan` quyền hạn cho vai trò làm `xmin` dòng `vai_tro` đổi; `UPDATE` SQL trực tiếp làm `PUT` với `ETag` cũ nhận `412`.

**CSDL-09 (BẮT BUỘC) — `timestamptz` ở UTC, độ chính xác micro giây.**
- Mốc thời gian là `DateTimeOffset` trong mã, `timestamptz` trong DB (DT-DB-04); ghi xuống luôn `Offset = 0` (Npgsql từ chối offset khác 0, không tắt). Cấm cờ `Npgsql.EnableLegacyTimestampBehavior`.
- Building Blocks làm tròn xuống **micro giây** mọi `DateTimeOffset` trước khi ghi (cho so sánh bằng, chuỗi băm NK-15, định dạng 6 chữ số API-19).
- `ALTER DATABASE <csdl> SET timezone TO 'UTC'` trong script khởi tạo và chuỗi kết nối có `Timezone=UTC`.
- Thời điểm nghiệp vụ luôn từ `TimeProvider`; cấm `DEFAULT now()`, `now()`, `clock_timestamp()`, `CURRENT_TIMESTAMP` đặt giá trị cột bảng của ta. Ngoại lệ: không có.
- Ngày lịch không giờ (`ngay_sinh`) dùng `date`, không dùng `timestamptz` 00:00.

*Kiểm chứng:* test model EF — mọi cột `timestamptz` ánh xạ `DateTimeOffset`/`DateTimeOffset?`, không `DefaultValueSql`; integration test: lưu `DateTimeOffset` có tick lẻ 100 ns, đọc lại bằng `DbContext` mới = giá trị làm tròn micro giây; `SHOW timezone` qua kết nối ứng dụng = `UTC`; test tìm chuỗi trong mã nguồn và migration — không có `now()`, `clock_timestamp()`, `CURRENT_TIMESTAMP`, `EnableLegacyTimestampBehavior` (trừ hàm kiểm tra lệch đồng hồ NK-20).

## 4. Ràng buộc, độ dài, chỉ mục

**CSDL-10 (BẮT BUỘC) — Bất biến lặp lại bằng ràng buộc DB** (lớp bảo vệ thứ hai sau Validator/Domain).
- Cột `NOT NULL` trừ khi rỗng có nghĩa nghiệp vụ do từ điển/gói việc nêu (ví dụ `hieu_luc_den` rỗng = vô thời hạn, `don_vi_cha_id` rỗng = gốc).
- Check bắt buộc: giá trị enum (DT-DB-09); `ck_<bang>_da_xoa_hop_le` (CSDL-07); chủ thể khác UUID toàn số 0 (CSDL-06); số đếm, kích thước, thời lượng `>= 0`; `hieu_luc_den IS NULL OR hieu_luc_den > hieu_luc_tu`; cặp `chu_the_id`/`loai_chu_the` và `loai_doi_tuong`/`doi_tuong_id` cùng `NULL` hoặc cùng có giá trị; cột chuỗi tùy chọn không chứa `''` (rỗng = `NULL`); cột `Hash` đúng regex CSDL-03; cột JSON dạng `text` có `IS JSON OBJECT`.
- Chồng lấn khoảng hiệu lực bị chặn bằng exclusion constraint (`ex_…`, `btree_gist`) khi gói việc yêu cầu không chồng lấn.
- Cấm `DEFAULT` cho cột nghiệp vụ; cấm trigger chứa logic nghiệp vụ. Trigger chỉ cho chống sửa đổi nhật ký (NK-14, NK-15).
- Vi phạm ràng buộc DB mà Domain đáng lẽ chặn là lỗi lập trình: để thành `500` (KTB-LOI-02), trừ unique index đã biết (`409`).

*Kiểm chứng:* test model EF — thuộc tính non-nullable có cột `NOT NULL`; mọi cột enum có `ck_<bang>_<cot>_hop_le`; mọi bảng có cặp `hieu_luc_tu`/`hieu_luc_den` có check; `pg_trigger` chỉ có trigger trên hai bảng nhật ký; integration test chèn SQL trực tiếp (role ứng dụng) dòng vi phạm từng loại check → bị từ chối.

**CSDL-11 (BẮT BUỘC) — Mọi cột chuỗi có độ dài tối đa, bằng đúng giới hạn validator.**
- Mọi thuộc tính `string` bảng của ta có `HasMaxLength(n)`; validator ghi cùng thuộc tính có `MaximumLength(n)` **cùng** `n` (API-11). `n` khai báo một lần làm hằng trong Domain, EF và validator cùng tham chiếu.
- Độ dài chuẩn (khi gói việc không nêu khác):

| Loại cột | `n` |
|---|---|
| `ma` | 64 |
| `ten`, `tieu_de`, `ten_goc` | 256 |
| `mo_ta`, `ghi_chu`, `ly_do_khoa` | 2 000 |
| `duong_dan`, `duong_dan_cay` | 2 048 |
| `user_agent` (NK-02) | 512 (cắt khi ghi, không từ chối) |
| Cột Identity (`user_name`, `email`, `normalized_*`) | 256 |
| `gia_tri` (tham số hệ thống, mục danh mục) | 4 000 |

- `text` không giới hạn chỉ cho (đóng): `thong_bao.mau_thong_bao.noi_dung`, `thong_bao.thong_diep.noi_dung`, cột nội dung JSON outbox/inbox/idempotency (CSDL-20), `nhat_ky.nhat_ky_kiem_toan.gia_tri_cu`, `gia_tri_moi`, cột chi tiết sự kiện `nhat_ky.nhat_ky_an_ninh`, cột `loi` của `tac_vu_nen.lan_chay` và outbox. Request HTTP vẫn bị giới hạn theo API-18.

*Kiểm chứng:* test model EF — mọi `string` có `GetMaxLength()` khác null trừ danh sách đóng (so khớp `schema.bang.cot`); test reflection — mỗi cặp (thuộc tính command/request, thuộc tính entity cùng tên trong module), `MaximumLength` validator (qua `IValidatorDescriptor`) = `GetMaxLength()`.

**CSDL-12 (BẮT BUỘC) — Chỉ mục.**
- Bắt buộc: khóa ngoại và cột tham chiếu (CSDL-05); mỗi ràng buộc duy nhất nghiệp vụ (có điều kiện khi xóa mềm, CSDL-07); mỗi tổ hợp lọc/sắp xếp mà slice `LayDanhSach…` cho phép trên bảng tăng trưởng.
- Bảng tăng trưởng: `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`, `thong_bao.thong_diep`, `tep_tin.tep`, `dinh_danh.phien_dang_nhap`, `dinh_danh.thiet_bi`, `tac_vu_nen.lan_chay`, mọi bảng outbox/inbox/idempotency, `openiddict_token`, `openiddict_authorization`. Module dự án khai báo bảng tăng trưởng của mình trong gói việc.
- Cột sắp xếp phụ `id` (API-09) không cần chỉ mục riêng: dùng `(cột lọc, cột sắp xếp, id)` khi là truy vấn chính của màn hình.
- Cấm chỉ mục không có truy vấn dùng: mỗi chỉ mục ngoài loại bắt buộc có chú thích trong `<KhaiNiem>Configuration` nêu slice dùng.
- `q` dùng `ILIKE '%…%'` (CSDL-15) không dùng được B-tree; chấp nhận quét tuần tự trên bảng không tăng trưởng. Bảng tăng trưởng không có tham số `q` trừ khi gói việc chứng minh bằng `EXPLAIN` trên 1 000 000 dòng thử rằng truy vấn < 1 giây nhờ điều kiện lọc bắt buộc khác (ví dụ khoảng thời gian tối đa 93 ngày của nhật ký).
- Tạo chỉ mục trên bảng tăng trưởng đã có dữ liệu dùng `CREATE INDEX CONCURRENTLY` (CSDL-24).

*Kiểm chứng:* integration test `pg_catalog`: cột FK có chỉ mục; integration test hiệu năng mỗi slice `LayDanhSach…` trên bảng tăng trưởng: nạp 100 000 dòng (Bogus), `EXPLAIN (FORMAT JSON)` truy vấn EF với lọc/sắp xếp mặc định → không có `Seq Scan` trên bảng đó; review thủ công: chỉ mục ngoài loại bắt buộc có chú thích slice.

## 5. Truy cập dữ liệu an toàn

**CSDL-13 (BẮT BUỘC) — Không nối chuỗi SQL; SQL viết tay chỉ qua tham số.**
- Mặc định dùng LINQ EF Core (KTB ADR-BE-06).
- SQL viết tay chỉ bằng API chuỗi nội suy tham số hóa: `FromSql($"…")`, `SqlQuery<T>($"…")`, `ExecuteSql($"…")`/`ExecuteSqlAsync($"…")`.
- Cấm: `FromSqlRaw`, `SqlQueryRaw`, `ExecuteSqlRaw`, `ExecuteSqlRawAsync`; `NpgsqlCommand`/`DbCommand` có `CommandText` ghép từ biến; `string.Format`, `+`, `StringBuilder`, chuỗi nội suy gán vào biến `string` rồi truyền cho API SQL; `FormattableStringFactory.Create` với văn bản động.
- `migrationBuilder.Sql(…)` chỉ nhận chuỗi hằng (literal hoặc `const`).
- Ngoại lệ duy nhất: thành phần dùng chung Building Blocks cần **tên định danh** (schema, bảng) — dịch vụ phát outbox (`FOR UPDATE SKIP LOCKED`, KTB-OB-03) và kho idempotency (CSDL-20) — được dùng `FromSqlRaw`/`ExecuteSqlRaw` khi: định danh lấy từ metadata EF (`IEntityType.GetSchema()`, `GetTableName()`), không từ đầu vào; đặt trong ngoặc kép bằng hàm quote định danh của Npgsql; mọi **giá trị** vẫn là tham số; `#pragma warning disable RS0030` mang mã `NTLV-NL-<số>` đăng ký ở sổ ngoại lệ `00-nguyen-tac-lam-viec.md` mục 11, phạm vi một dòng.

```csharp
// ✅ {thoiDiem} thành @p0
var n = await dbContext.Database
    .SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM phan_quyen.vai_tro WHERE thoi_diem_tao >= {thoiDiem}")
    .SingleAsync(cancellationToken);
// ❌ chuỗi nội suy gán vào string: mất tham số hóa
var sql = $"SELECT * FROM phan_quyen.vai_tro WHERE ma = '{ma}'";
```

*Kiểm chứng:* `RS0030` cấm `FromSqlRaw`, `SqlQueryRaw`, `ExecuteSqlRaw`, `ExecuteSqlRawAsync`, `FormattableStringFactory.Create`; test kiến trúc — `CommandText` chỉ gán trong Building Blocks Infrastructure ở lớp đã đăng ký ngoại lệ; test Roslyn migration: đối số đầu `migrationBuilder.Sql` là literal/hằng; mọi `#pragma warning disable RS0030` có mã `NTLV-NL-` trong sổ; kiểm thử xâm nhập giai đoạn 6 (injection qua `sort`, `q`, tham số lọc).

**CSDL-14 (BẮT BUỘC) — Định danh động không bao giờ đến từ đầu vào.** Tên cột sắp xếp/lọc, tên bảng, schema, hướng sắp xếp từ client (`sort`, tham số lọc — API-09) được ánh xạ qua bảng tra **khai báo trong slice** từ tên camelCase sang `Expression<Func<T, object>>`; giá trị ngoài bảng → `400 HeThong.Request.GiaTriKhongHopLe`. Cấm `EF.Property<T>(x, tenTuClient)`, `System.Linq.Dynamic.Core` (KTB-PT-02), ghép tên cột vào SQL.
*Kiểm chứng:* test tìm chuỗi — `EF.Property<` chỉ với đối số literal hoặc `nameof(…)`; test tích hợp API-09 (`sort=ten;DROP TABLE` → `400`).

**CSDL-15 (BẮT BUỘC) — Mẫu `LIKE`/`ILIKE` được thoát ký tự đặc biệt.** Tìm chuỗi (`q`, API-09) dùng `EF.Functions.ILike(cot, mau, "\\")` với `mau = "%" + Thoat(q) + "%"`; hàm dùng chung Building Blocks `Thoat` thêm `\` trước mỗi `\`, `%`, `_` (tên hàm: mục 13 dòng 5). Cấm `Contains`/`StartsWith` LINQ trên chuỗi người dùng khi cần không phân biệt hoa thường; cấm `ILike` với mẫu chưa thoát. Danh sách cột tìm khai báo tường minh trong handler; không tìm trên cột mã hóa trường (CSDL-17).
❌ `EF.Functions.ILike(x.Ten, $"%{q}%")`.
*Kiểm chứng:* unit test hàm thoát (`a%b_c\d` → `a\%b\_c\\d`); test tìm chuỗi — mọi `EF.Functions.ILike`/`Like` có đối số thứ ba là ký tự thoát và mẫu đi qua hàm thoát; test tích hợp API-09 (`q=%` không trả toàn bộ bảng).

## 6. Dữ liệu cá nhân, mã hóa trường, bí mật

**CSDL-16 (BẮT BUỘC) — Mọi cột chứa dữ liệu cá nhân được đánh dấu.**
- Thuộc tính entity chứa dữ liệu cá nhân (`DuLieuCaNhan`, Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP) mang attribute đánh dấu của Building Blocks (`GD2-BB-05`) nêu: loại (cơ bản / `DuLieuCaNhanNhayCam`) và quy tắc che (`Masking`: email, số điện thoại, ngày sinh, họ tên, địa chỉ IP, không che). Attribute là nguồn duy nhất để: che trong DTO danh sách (API-10), che trong log (NK-13), che giá trị cũ/mới nhật ký kiểm toán (NK-08), quyết định mã hóa trường (CSDL-17), lập danh mục cho ma trận cấp độ 3.
- Danh mục của base (đóng; module dự án bổ sung trong gói việc):

| Cột | Loại | Che | Mã hóa trường |
|---|---|---|---|
| `dinh_danh.tai_khoan.user_name` | cơ bản | không | không |
| `dinh_danh.tai_khoan.email`, `normalized_email` | cơ bản | email | không |
| `dinh_danh.tai_khoan.phone_number` | cơ bản | số điện thoại | không |
| `dinh_danh.phien_dang_nhap.dia_chi_ip` | cơ bản | địa chỉ IP (DTO danh sách); đầy đủ trong nhật ký an ninh | không |
| Cột user agent của `dinh_danh.thiet_bi` | cơ bản | không | không |
| `dinh_danh.identity_user_login.provider_key` | cơ bản | không | không |
| `to_chuc.ho_so_nguoi_dung.ho_ten` | cơ bản | họ tên | không |
| `to_chuc.ho_so_nguoi_dung.ngay_sinh` | cơ bản | ngày sinh | **có** |
| `thong_bao.thong_diep.dia_chi_nhan` | cơ bản | email/số điện thoại theo kênh | không |
| `nhat_ky.nhat_ky_kiem_toan.dia_chi_ip`, `nhat_ky.nhat_ky_an_ninh.dia_chi_ip` | cơ bản | không (chỉ kiểm toán viên xem) | không |
| Cột user agent của hai bảng nhật ký | cơ bản | không | không |

*Kiểm chứng:* test reflection — tập (bảng, cột) có attribute trong model EF = danh mục trên + danh mục module dự án (khai báo hằng trong test, cập nhật cùng PR); review thủ công: cột mới gắn với một con người cụ thể có attribute.

**CSDL-17 (BẮT BUỘC) — Cột được mã hóa trường.**
- Bắt buộc mã hóa (`FieldEncryption`, AES-GCM, khóa theo `GD2-BB-05` và ADR quản lý khóa) cho: (a) **mọi** cột `DuLieuCaNhanNhayCam`; (b) cột có "Mã hóa trường" = có ở CSDL-16; (c) bí mật phải giải mã lại được (CSDL-18): `dinh_danh.identity_user_token.value`.
- Base không có cột `DuLieuCaNhanNhayCam`; module dự án có cột loại này (ví dụ sức khỏe, tài chính) phải mã hóa trường, không được xin ngoại lệ.
- `email`, `phone_number`, `ho_ten` không mã hóa trường (cần chỉ mục/tìm kiếm); bảo vệ bằng phân quyền, che dữ liệu, mã hóa đĩa của đơn vị triển khai (mục 11).
- Cột mã hóa trường bảng của ta là `bytea` (CSDL-03); cột thư viện `text` lưu base64. Giá trị mang định danh khóa để giải mã sau xoay khóa (định dạng theo `GD2-BB-05`).
- Cột mã hóa trường **cấm**: chỉ mục, unique constraint, dùng trong `WHERE`, `ORDER BY`, `GROUP BY`, `ILIKE`, tham số `sort`/`q`/lọc API, biểu thức view/hàm SQL.

*Kiểm chứng:* test model EF — tập cột có converter `FieldEncryption` = (a) ∪ (b) ∪ (c); không cột nào trong tập có chỉ mục; integration test đọc cột bằng SQL sau khi lưu: không chứa bản rõ (`ngay_sinh` dạng `yyyy-MM-dd`, khóa TOTP base32); test reflection — bảng tra `sort` và danh sách cột tìm của mọi slice không chứa thuộc tính có converter mã hóa.

**CSDL-18 (BẮT BUỘC) — Bí mật không bao giờ lưu dạng rõ, ở bất kỳ bảng nào.**

| Bí mật | Cách lưu |
|---|---|
| Mật khẩu | Băm `PasswordHasher` Identity (ADR-0012) trong `tai_khoan.password_hash`, `lich_su_mat_khau.mat_khau_hash` |
| API key | `Hash` SHA-256 + `TienTo` (không bí mật) trong `dinh_danh.api_key` |
| Client secret OIDC | Băm do OpenIddict tạo |
| Khóa TOTP | Mã hóa trường `identity_user_token.value` (CSDL-17) |
| Recovery code | Băm SHA-256 (BM-XT-13), bảng riêng của DinhDanh; không lưu ở `identity_user_token` |
| Token OpenIddict | Theo cơ chế mã hóa/băm của OpenIddict; cấu hình không lưu payload dạng rõ |
| Khóa Data Protection | `data_protection_keys`; khóa được bảo vệ bằng chứng thư/khóa ngoài DB (ADR quản lý khóa) |
| Token đặt lại mật khẩu, xác nhận email | Token tự chứa của Data Protection, không lưu DB |
| Bí mật chuyển giữa module/giữ tạm để gửi lại (liên kết đặt lại mật khẩu, OTP SMS) | Cấm đưa dạng rõ vào integration event/outbox/`thong_diep.noi_dung`: mã hóa trường trước khi rời module tạo ra, đặt `NULL` ngay khi hết cần gửi lại; nội dung lưu để xem lại thay bí mật bằng ký tự che |

- Bí mật cấu hình (SMTP, khóa SMS, chuỗi kết nối) chỉ ở biến môi trường/tệp secret (DT-TK-04), **không** trong `cau_hinh.tham_so_he_thong`.
- Idempotency không lưu thân phản hồi chứa bí mật (API-13 mục 6); outbox/inbox không chứa bí mật dạng rõ; nhật ký không chứa bí mật (NK-13).

*Kiểm chứng:* integration test "giá trị canh gác": chạy luồng tạo API key, đăng ký TOTP, tạo lại recovery code, quên mật khẩu, đổi mật khẩu với giá trị biết trước; quét **mọi** cột chuỗi/`bytea`/`jsonb` của **mọi** bảng mọi schema (`information_schema.columns`) bằng `position(<giá trị> in <cột>::text)` → không kết quả; test reflection — mã tham số hệ thống không chứa token `MatKhau`, `Secret`, `Key`.

## 7. JSON và bảng kỹ thuật dùng chung

**CSDL-19 (BẮT BUỘC) — Dùng JSON có giới hạn.**
- Dữ liệu nghiệp vụ có cấu trúc lưu bằng cột/bảng quan hệ, không lưu trong JSON.
- `jsonb` chỉ cho (đóng): nội dung event bảng outbox/inbox (KTB-OB-02); thân phản hồi đã lưu và header của bảng idempotency (CSDL-20).
- Hai bảng nhật ký lưu giá trị cũ/mới và chi tiết sự kiện dạng `text` chứa JSON chuẩn hóa do ứng dụng tạo (check `IS JSON OBJECT`), **không** `jsonb` (chuỗi băm NK-15 phải tính lại được từ văn bản đúng từng byte).

*Kiểm chứng:* test model EF — `jsonb` chỉ ở outbox, inbox, idempotency; cột giá trị cũ/mới và chi tiết sự kiện là `text` có check `IS JSON OBJECT`.

**CSDL-20 (BẮT BUỘC) — Outbox, inbox, idempotency nằm trong schema từng module.**
- Mỗi schema module có bảng outbox, inbox (KTB-OB-02, KTB-OB-04) và bảng `Idempotency-Key` (API-13 bước 4). Tên bảng/cột: mục 13 dòng 3; `GD2-BB-03` không bắt đầu trước khi có tên.
- Bảng idempotency tối thiểu: `id`; `chu_the_id` + `loai_chu_the`; `idempotency_key`; dấu vân tay SHA-256 của request; trạng thái (đang xử lý / hoàn tất); mã trạng thái HTTP, header `Location`/`ETag`, thân phản hồi `jsonb` (rỗng khi chứa bí mật); `thoi_diem_tao`. Unique index (`chu_the_id`, `loai_chu_the`, `idempotency_key`).
- Bản ghi hoàn tất ghi trong **cùng giao dịch** với thay đổi nghiệp vụ; bản giữ chỗ ghi và commit trong giao dịch riêng trước đó (API-13 bước 5).
- Thời hạn giữ: idempotency 24 giờ (API-13 bước 7); outbox đã xử lý 7 ngày; inbox 7 ngày — sau đó tác vụ `DonDep…` của module xóa vật lý. Outbox vượt ngưỡng thử lại không bị xóa tự động (KTB-OB-03 bước 3).

*Kiểm chứng:* test model EF — mỗi `<TenModule>DbContext` có đúng một entity outbox, inbox, idempotency trong schema module; integration test `GD2-BB-03`, `GD2-BB-04` theo *Kiểm chứng* KTB-OB-01..04 và API-13; test dọn dẹp với `FakeTimeProvider`: idempotency 24 giờ 1 giây bị xóa, 23 giờ 59 phút còn.

## 8. Migration

**CSDL-21 (BẮT BUỘC) — Migration tạo bằng EF Core, mỗi `DbContext` một chuỗi.**
- Tạo bằng `dotnet ef migrations add <Ten> --context <TenModule>DbContext --output-dir Persistence/Migrations` trong `M.Infrastructure` (KTB-DL-04); tên theo `dat-ten.md` bảng 6.3 (`KhoiTao`, `Tao…`, `Xoa…`, `DoiTen…`, `ThayDoiKieu…`).
- Mọi thay đổi model EF có migration trong cùng PR.
- Một migration một thay đổi logic (một bảng, một cột, một bước expand hoặc contract); cấm gộp thay đổi của hai gói việc.
- **Cấm sửa, xóa, đổi tên migration đã merge vào `main`**; sửa sai bằng migration mới. Xung đột snapshot khi rebase: xóa migration **chưa merge** của nhánh mình, rebase, tạo lại.
- SQL thủ công (trigger, hàm NhatKy, bảng Quartz.NET) trong `migrationBuilder.Sql(…)` của migration module sở hữu (KTB-DL-04), chuỗi hằng (CSDL-13).
- `Down` giữ như EF sinh (chỉ dùng ở dev); **không** dùng quay lui ở staging/production — quay lui bằng triển khai lại phiên bản ứng dụng trước (an toàn nhờ CSDL-23) hoặc khôi phục sao lưu (CSDL-28).
- Cấm `HasData`; seed theo CSDL-25.
- PR có thay đổi `Migrations/` có tệp SQL do CI sinh bằng `dotnet ef migrations script --idempotent` (artifact CI) để reviewer đối chiếu CSDL-23, CSDL-24.

*Kiểm chứng:* CI `dotnet ef migrations has-pending-model-changes` mỗi `DbContext` → không có thay đổi; script CI so sánh tệp migration nhánh với `main`: tệp đã có trên `main` không bị sửa/xóa/đổi tên; test model EF — `GetSeedData()` rỗng; test DT bảng 6.3; CI xuất artifact SQL khi `Migrations/` đổi.

**CSDL-22 (BẮT BUỘC) — Migration chỉ chạy qua pipeline bằng bundle ở staging/production.**
- Development (Aspire) và test (Testcontainers): host Api áp dụng migration khi khởi động (KTB-DL-05). Staging/production: **không bao giờ** gọi `Database.Migrate`/`MigrateAsync`/`EnsureCreated`.
- `release.yml` sinh **một EF migration bundle mỗi `DbContext`** (`dotnet ef migrations bundle --self-contained`) làm artifact phát hành. Script triển khai (`deploy/`) chạy các bundle **trước** khi khởi động Api mới, bằng role migration (CSDL-26), theo thứ tự đăng ký module trong `Program.cs`. Bundle thất bại → dừng triển khai; Api đang chạy tiếp tục (an toàn nhờ CSDL-23).
- Host Api staging/production khi khởi động kiểm tra không còn migration chờ (`GetPendingMigrationsAsync` mỗi `DbContext`); còn thì log `Fatal` nêu `DbContext` và tên migration, `/health/ready` trả `503`, không nhận request nghiệp vụ. Role ứng dụng có `SELECT` trên `__ef_migrations_history` mọi schema.
- Role ứng dụng không có DDL (KTB-DL-06): `Migrate()` vô tình bị PostgreSQL từ chối.

*Kiểm chứng:* integration test `ASPNETCORE_ENVIRONMENT=Production` trên DB trống: host không tạo bảng, `/health/ready` = `503` (KTB-DL-05); test tìm chuỗi — `Migrate(`, `MigrateAsync(`, `EnsureCreated` chỉ trong nhánh `Development` hoặc project test; CI đếm bundle trong artifact `release.yml` = số `DbContext`; integration test chạy bundle bằng role migration rồi host bằng role ứng dụng → `/health/ready` = `200`.

**CSDL-23 (BẮT BUỘC) — Migration không phá vỡ: expand/contract.**
Migration phiên bản N **không phá vỡ** khi ứng dụng N-1 chạy đúng trên schema sau migration N.

| Thay đổi | Cách làm bắt buộc |
|---|---|
| Thêm bảng, chỉ mục, cột `NULL`, cột `NOT NULL` có `DEFAULT` hằng | Một bước |
| Thêm cột `NOT NULL` không có mặc định hợp lý | N: thêm cột `NULL`, mã mới ghi cột; điền dữ liệu cũ (CSDL-24). N+1: `SET NOT NULL` (qua check `NOT VALID` rồi `VALIDATE`, CSDL-24) |
| Đổi tên cột/bảng | Cấm `RenameColumn`/`RenameTable`. N: thêm cột/bảng mới, mã ghi cả hai, đọc cũ; điền dữ liệu. N+1: đọc/ghi mới. N+2: xóa cũ |
| Xóa cột/bảng | N: mã ngừng đọc/ghi (bỏ khỏi model; xóa `DropColumn`/`DropTable` khỏi migration vừa sinh; cột `NOT NULL` đổi thành `NULL`). N+1: migration xóa |
| Đổi kiểu cột | Một bước chỉ khi nới rộng không ghi lại bảng: tăng `n` `varchar(n)`, `varchar(n)` → `text` ở cột được phép (CSDL-11). Đổi khác làm như đổi tên |
| Siết ràng buộc (check, FK, `NOT NULL`, unique) trên bảng có dữ liệu | Theo CSDL-24; mã N-1 không được ghi giá trị vi phạm ràng buộc mới |
| Đổi tên thành viên enum (`text`, DT-NET-05) | N: check chấp nhận cả tên cũ và mới, ghi mới, đọc cả hai; điền dữ liệu. N+1: check chỉ còn tên mới |

- "Phiên bản" = bản phát hành triển khai lên production (tag SemVer, DT-TK-02); hai bước của một cặp expand/contract không nằm trong cùng bản phát hành.
- Migration bước thu hẹp (xóa, đổi tên, thu hẹp kiểu, `SET NOT NULL`) ghi trong mô tả PR bản phát hành đã chứa bước mở rộng tương ứng.

❌ Một migration vừa `RenameColumn` vừa sửa mã đọc; ❌ `DropColumn` cùng PR với việc bỏ thuộc tính khỏi entity.
*Kiểm chứng:* test kiến trúc đọc `UpOperations` (qua `IMigrationsAssembly`): `RenameColumnOperation`, `RenameTableOperation`, `DropColumnOperation`, `DropTableOperation`, `AlterColumnOperation` làm `NULL` → `NOT NULL` hoặc đổi `ColumnType` (trừ tăng `n` `varchar`), `AddColumnOperation` `IsNullable == false` không có `DefaultValue`/`DefaultValueSql` trên bảng đã có → đỏ, trừ migration trong danh sách "migration thu hẹp đã duyệt" (hằng trong test, mỗi dòng ghi bản phát hành chứa bước mở rộng); job CI "tương thích ngược" (khi PR có migration mới): áp migration PR lên DB rồi chạy integration test của commit `main` hiện tại → xanh.

**CSDL-24 (BẮT BUỘC) — Migration an toàn trên dữ liệu thật.**
- Bundle chạy với chuỗi kết nối `Options=-c lock_timeout=5000`; DDL chờ khóa > 5 giây thì thất bại; script triển khai chạy lại bundle tối đa 3 lần rồi dừng.
- Chỉ mục trên bảng tăng trưởng (CSDL-12) đã có dữ liệu: `CREATE INDEX CONCURRENTLY` qua `migrationBuilder.Sql(…, suppressTransaction: true)`, mỗi chỉ mục một migration riêng; migration có `suppressTransaction` không chứa thao tác khác.
- FK/check trên bảng có dữ liệu: migration 1 `ADD CONSTRAINT … NOT VALID`; migration 2 `VALIDATE CONSTRAINT`. `SET NOT NULL`: thêm check `<cot> IS NOT NULL` `NOT VALID`, `VALIDATE`, `SET NOT NULL`, xóa check.
- Backfill trong migration chỉ khi bảng không tăng trưởng hoặc số dòng cập nhật ≤ 10 000; lớn hơn thì tác vụ nền của module điền theo lô 1 000 dòng/giao dịch, bước thu hẹp chỉ triển khai sau khi tác vụ báo xong.
- Migration không `UPDATE`/`DELETE` dữ liệu hai bảng nhật ký, không đổi cấu trúc ngoài cách ADR-0020 cho phép (NK-18).

*Kiểm chứng:* test kiến trúc đọc `UpOperations`: `CreateIndexOperation` trên bảng tăng trưởng tạo ở migration trước → đỏ (phải `Sql` + `CONCURRENTLY`); `SqlOperation` `SuppressTransaction == true` là thao tác duy nhất của migration; `AddForeignKeyOperation`/`AddCheckConstraintOperation` trên bảng đã có → đỏ (phải `NOT VALID`); script `deploy/` có `lock_timeout` trong chuỗi kết nối bundle (test tìm chuỗi); review artifact SQL: không có `UPDATE` không giới hạn trên bảng tăng trưởng.

## 9. Dữ liệu khởi tạo

**CSDL-25 (BẮT BUỘC) — Seed bốn loại, chạy lặp lại an toàn.**

| Loại | Ví dụ | Thời điểm | Quy tắc |
|---|---|---|---|
| 1. Khai báo trong mã | Quyền hạn, nhóm quyền hạn (`DongBo`), mục menu khai báo trong mã, tác vụ và lịch mặc định | Mỗi lần host Api khởi động, sau kiểm tra migration (CSDL-22) | Đưa DB về đúng trạng thái khai báo: thêm dòng thiếu, cập nhật thuộc tính do mã quy định; dòng mã đã bỏ xử lý theo gói việc module sở hữu (`GD3-PHANQUYEN-01`) |
| 2. Khởi tạo mặc định | Vai trò `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien`; chính sách mật khẩu; tham số hệ thống mặc định; danh mục `LoaiDonVi`, `ChucVu`; mẫu thông báo `vi`/`en`; client BFF từ cấu hình triển khai | Mỗi lần host Api khởi động | **Chỉ thêm khi chưa có** (tra theo mã); không ghi đè giá trị quản trị viên đã sửa; không khôi phục bản ghi đã xóa mềm |
| 3. Tài khoản quản trị đầu tiên | Tài khoản đầu tiên giữ vai trò quản trị | Theo `GD3-KHOITAO-01` | Không mật khẩu cố định trong mã, cấu hình mặc định, migration hay seed; không tài khoản mặc định `admin`/`admin` |
| 4. Dữ liệu mẫu phát triển | Đơn vị, người dùng giả lập (Bogus) | Chỉ khi môi trường `Development` | Không chạy ở môi trường khác; không dùng dữ liệu thật |

- Seeder là `<TenModule>Seeder` trong `M.Infrastructure` (hậu tố `Seeder` thuộc danh sách trắng), dùng `DbContext` module, chạy với chủ thể `LoaiChuThe.HeThong`; thay đổi do seed **có** bản ghi nhật ký kiểm toán.
- Nhiều bản sao Api khởi động đồng thời: mỗi seeder chạy trong giao dịch giữ `pg_advisory_xact_lock` với khóa cố định riêng của seeder.
- Seeder dùng role ứng dụng (DML). Seeder thất bại → log `Fatal` và dừng.
- Cấm seed trong migration (`HasData`, `INSERT` trong `migrationBuilder.Sql`).

*Kiểm chứng:* integration test: khởi động host hai lần liên tiếp → số dòng bảng seed không đổi ở lần hai; sửa một tham số hệ thống rồi khởi động lại → giá trị đã sửa được giữ; 3 host song song trên DB trống → không lỗi unique, mỗi bản ghi seed đúng một dòng; `Production` không có dữ liệu loại 4; test tìm chuỗi — không mật khẩu literal trong `*Seeder`, `appsettings*.json`, `deploy/`.

## 10. Tài khoản DB, kết nối, giao dịch

**CSDL-26 (BẮT BUỘC) — Bốn role tối thiểu quyền.** Tên role: mục 13 dòng 2; tài liệu gọi theo chức năng.

| Role | Đăng nhập | Quyền | Dùng bởi |
|---|---|---|---|
| Role sở hữu | `NOLOGIN` | Sở hữu mọi schema module và đối tượng trong đó | Không ai đăng nhập; role migration là thành viên |
| Role migration | `LOGIN` | Thành viên role sở hữu; không `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `BYPASSRLS`, `REPLICATION` | Chỉ EF migration bundle (CSDL-22); mật khẩu chỉ trong secret pipeline/triển khai, không trong cấu hình host Api |
| Role ứng dụng | `LOGIN` | `USAGE` schema module; `SELECT`, `INSERT`, `UPDATE`, `DELETE` bảng schema module; `USAGE`, `SELECT` sequence; riêng `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`: **chỉ** `SELECT`, `INSERT`; `SELECT` trên `__ef_migrations_history`; `EXECUTE` hàm NhatKy; không `TRUNCATE`, `REFERENCES`, `TRIGGER`, DDL; không `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `BYPASSRLS`, `REPLICATION` | Host Api (`ConnectionStrings__<maduan>-db`) |
| Role sao lưu | `LOGIN` | Thành viên `pg_read_all_data` | Script sao lưu (CSDL-28) |

- Quyền role ứng dụng trên bảng tạo sau cấp bằng `ALTER DEFAULT PRIVILEGES FOR ROLE <role sở hữu> IN SCHEMA <schema> GRANT …` trong script khởi tạo, mỗi schema module; migration NhatKy thu hồi `UPDATE`, `DELETE` của role ứng dụng trên hai bảng nhật ký ngay sau khi tạo.
- **Không tách role theo module** (QD-024): bốn role là đủ; DB không cưỡng chế ranh giới module (do tham chiếu project và test kiến trúc, KTB-GT-02). **Riêng schema `nhat_ky`:** role ứng dụng bị `REVOKE UPDATE, DELETE, TRUNCATE` trên hai bảng nhật ký, cộng trigger chặn sửa/xóa (NK-14) — lớp chống sửa đổi thật.
- Tham số role ứng dụng (`ALTER ROLE … SET`): `statement_timeout = '30s'` (khớp API-18; tác vụ nền cần lâu hơn dùng `SET LOCAL statement_timeout` trong giao dịch của nó), `idle_in_transaction_session_timeout = '60s'`, `lock_timeout = '10s'`.
- Xác thực `scram-sha-256`; mật khẩu role ngẫu nhiên ≥ 32 ký tự do đơn vị triển khai tạo, truyền qua secret (DT-TK-04). Api và BFF không bao giờ dùng `postgres` hay role `SUPERUSER`. BFF không có chuỗi kết nối DB.
- Script tạo role/cấp quyền trong `deploy/postgres/`, chạy lại được không lỗi.

*Kiểm chứng:* integration test (Testcontainers) chạy script `deploy/postgres/`, migration bằng role migration, host bằng role ứng dụng: `ALTER TABLE` bất kỳ thất bại; `UPDATE`, `DELETE`, `TRUNCATE` trên hai bảng nhật ký thất bại; `CREATE TABLE` trong mọi schema thất bại; bảng mới tạo bằng role migration `INSERT` được bằng role ứng dụng; `SHOW statement_timeout` = `30s`; `pg_roles`: role ứng dụng và migration có `rolsuper`, `rolcreatedb`, `rolcreaterole`, `rolbypassrls`, `rolreplication` đều `false`; role sao lưu `INSERT` thất bại.

**CSDL-27 (BẮT BUỘC) — Kết nối và giao dịch.**
- Chuỗi kết nối chỉ từ biến môi trường/secret (`ConnectionStrings__<maduan>-db`); không trong `appsettings.json` commit (trừ `appsettings.Development.json` trỏ tài nguyên Aspire không mật khẩu thật).
- Ngoài `Development`: `Include Error Detail=false`; cấm `EnableSensitiveDataLogging()`, `EnableDetailedErrors()`; Npgsql `parameterLoggingEnabled = false`.
- TLS: chuỗi kết nối production mặc định `SSL Mode=VerifyFull` với chứng thư do đơn vị triển khai cấp; chỉ hạ khi PostgreSQL cùng máy chủ với Api trên mạng Docker nội bộ không định tuyến ra ngoài, quyết định ghi vào ma trận cấp độ 3 (ADR-0001 QĐ 5).
- `Command Timeout=30` giây khớp `statement_timeout`; `Maximum Pool Size` theo số bản sao Api sao cho tổng ≤ `max_connections` trừ 10 kết nối dự phòng quản trị.
- Cô lập mặc định `READ COMMITTED`; mức khác chỉ khi gói việc nêu lý do. Giao dịch chèn hai bảng nhật ký phải `READ COMMITTED` (NK-15).
- Cấm I/O ngoài (HTTP, SMTP, S3, ClamAV, Valkey) khi đang mở giao dịch DB; đưa kết quả vào DB ở giao dịch sau hoặc giao cho handler integration event/tác vụ nền.
- Cấm `EnableRetryOnFailure` của EF (mỗi command lưu một lần, KTB-SLICE-04); lỗi kết nối tạm thời trả `500`, client thử lại an toàn nhờ `Idempotency-Key` (API-13).

*Kiểm chứng:* test đọc `appsettings*.json` mọi host: không `ConnectionStrings` có `Password=` khác rỗng trừ `appsettings.Development.json`; integration test `Production`: gây vi phạm unique, log đã chụp không chứa giá trị cột; test tìm chuỗi — `EnableSensitiveDataLogging`, `EnableDetailedErrors`, `EnableRetryOnFailure` chỉ trong nhánh `Development` hoặc project test; test `deploy/compose.production.yaml`: chuỗi kết nối mẫu có `SSL Mode=VerifyFull`; review thủ công: không handler/dịch vụ nào gọi `HttpClient`, `ISmsSender`, SMTP, S3 giữa `BeginTransactionAsync` và `CommitAsync`.

## 11. Sao lưu, khôi phục và môi trường khác production

**CSDL-28 (BẮT BUỘC) — Sao lưu và kiểm thử khôi phục.** Base cung cấp script, job CI và tài liệu (`GD5-SAOLUU-01`); đơn vị triển khai vận hành (`SaoLuu`, `KhoiPhucSaoLuu` thuộc `HaTang`).
1. **Một bộ sao lưu** gồm đủ năm mục (thiếu một là không hợp lệ): (a) `pg_dump --format=custom` toàn bộ CSDL bằng role sao lưu; (b) `pg_dumpall --globals-only --no-role-passwords`; (c) kho đối tượng S3 (bucket chính và bucket cách ly) bằng công cụ sao chép tương thích S3 giấy phép thuộc ADR-0007 (ví dụ `rclone`, `MIT`; ADR-0013; cấm công cụ MinIO); (d) khóa và chứng thư ngoài DB: chứng thư bảo vệ khóa Data Protection, khóa `FieldEncryption` nếu ngoài DB, chứng thư ký/mã hóa token OpenIddict; (e) cấu hình triển khai không bí mật.
2. **Thứ tự:** CSDL trước, kho đối tượng sau. Tác vụ dọn tệp (`GD3-TEPTIN-02`) chỉ xóa đối tượng S3 khi dòng `tep` tương ứng đã xóa vật lý ≥ 24 giờ.
3. **Bảo vệ:** bản sao lưu mã hóa ngay khi tạo bằng công cụ giấy phép mở (chọn ở `GD5-SAOLUU-01`); khóa mã hóa bản sao lưu lưu tách nơi chứa bản sao lưu; mục (d) lưu tách khỏi mục (a).
4. **Kiểm thử khôi phục tự động:** job CI hằng tuần và chạy thủ công được: dựng hệ thống, tạo dữ liệu mẫu, sao lưu, xóa sạch, khôi phục vào môi trường trống, kiểm tra: đăng nhập được; số dòng từng bảng mọi schema khớp trước sao lưu; mọi dòng `tep` có `trang_thai_quet = 'AnToan'` tải xuống được và `Hash` khớp; giải mã được mọi cột mã hóa trường; `KiemTraToanVen` hai bảng nhật ký đạt (NK-16); `/health/ready` = `200` khi host chạy bằng role ứng dụng trên DB đã khôi phục. Một lần chạy xanh lưu làm bằng chứng cho ma trận cấp độ 3.
5. **Đơn vị triển khai quyết định và ghi vào ma trận cấp độ 3:** tần suất sao lưu, RPO/RTO, thời gian giữ, nơi lưu ngoài máy chủ, WAL liên tục (khuyến nghị production), kiểm thử khôi phục định kỳ trên dữ liệu thật ở môi trường cô lập (tối thiểu mỗi quý — khuyến nghị).

*Kiểm chứng:* job CI `GD5-SAOLUU-01` xanh với đủ kiểm tra mục 4; script sao lưu từ chối chạy khi thiếu khóa mã hóa bản sao lưu (test script); review thủ công tài liệu vận hành: đủ năm mục của mục 1 và các mục quyết định ở mục 5.

**CSDL-29 (BẮT BUỘC) — Không dùng dữ liệu production ở môi trường khác.** Development, test, CI, staging dùng dữ liệu giả lập (Bogus) hoặc do người kiểm thử nhập; cấm sao chép CSDL, bản sao lưu, tệp của production sang môi trường khác. Ngoại lệ duy nhất: kiểm thử khôi phục của đơn vị triển khai trên môi trường cô lập cùng mức bảo vệ production (CSDL-28 mục 5), xóa ngay sau khi kiểm thử.
*Kiểm chứng:* review thủ công tài liệu vận hành và `deploy/`: không script nào khôi phục sao lưu production vào `staging`/`Development`; test dữ liệu mẫu chỉ dùng Bogus với seed cố định.

### Phần thuộc đơn vị triển khai (đối chiếu ma trận cấp độ 3)

Tài liệu vận hành của base nêu yêu cầu: mã hóa đĩa máy chủ PostgreSQL và kho đối tượng; vá lỗi PostgreSQL; cổng 5432 không mở ra ngoài mạng nội bộ; `pg_hba.conf` chỉ cho `scram-sha-256` từ địa chỉ Api, script sao lưu, máy quản trị; log PostgreSQL (`log_connections`, `log_disconnections`, `log_statement = 'ddl'`) đẩy ra hệ thống thu thập log; giám sát dung lượng và sao lưu; chứng thư TLS cho PostgreSQL (CSDL-27).

## 12. Kiểm chứng tự động

- Công cụ: integration test `pg_catalog` và hành vi (`BaseAuth.Api.IntegrationTests`); test duyệt `IModel`, test Roslyn/`UpOperations`/tìm chuỗi (`BaseAuth.ArchitectureTests`); BannedApiAnalyzers `RS0030` (`src/backend/BannedSymbols.txt`); unit test hàm thoát (`BaseAuth.BuildingBlocks.Application.UnitTests`); CI `.github/workflows/ci-backend.yml` (migration), job sao lưu/khôi phục hằng tuần (`GD5-SAOLUU-01` chốt tên tệp).
- Tiêu chí thủ công (CSDL-12 chú thích slice, CSDL-16 cột mới có dữ liệu cá nhân, CSDL-23 bản phát hành bước mở rộng, CSDL-24 artifact SQL, CSDL-27 I/O trong giao dịch, CSDL-28 tài liệu vận hành, CSDL-29) nằm trong checklist review PR có thay đổi `Persistence/`, `Migrations/` hoặc `deploy/postgres/`.

## 13. Phụ thuộc vào bổ sung từ điển

Tài liệu không tự đặt các tên dưới đây; agent quản lý chuyển chủ từ điển xử lý (từ điển mục 6) trước khi gói việc bắt đầu.

| # | Cần bổ sung | Dùng ở | Gói việc bị chặn |
|---|---|---|---|
| 1 | Tên hằng UUID cố định của chủ thể `LoaiChuThe.HeThong` trong `BaseAuth.BuildingBlocks.Domain` | CSDL-06, CSDL-25 | `GD2-BB-01` |
| 2 | Tên bốn role PostgreSQL (sở hữu, migration, ứng dụng, sao lưu). Đề xuất `<maduan>_so_huu`, `<maduan>_migration`, `<maduan>_ung_dung`, `<maduan>_sao_luu` — cần dòng từ điển cho "sở hữu"; cụm `UngDung` đứng riêng bị cấm (từ điển mục 8) nên chọn từ khác hoặc thêm ngoại lệ | CSDL-26 | `GD2-TK-01` |
| 3 | Tên bảng và cột outbox, inbox, idempotency (trùng `kien-truc-backend.md` mục 16 dòng 1, 2) | CSDL-20 | `GD2-BB-03` |
| 4 | Dòng từ điển cho cột `user_agent` của `dinh_danh.thiet_bi` và hai bảng nhật ký | CSDL-11, CSDL-16 | `GD3-DINHDANH-07`, `GD3-NHATKY-01` |
| 5 | Tên hàm thoát `LIKE` dùng chung và tên attribute đánh dấu dữ liệu cá nhân của Building Blocks (khái niệm `DuLieuCaNhan` thuộc module `ToChuc`, KTB-BB-03 cấm kiểu Building Blocks mang khái niệm module) | CSDL-15, CSDL-16 | `GD2-BB-04`, `GD2-BB-05` |

## 14. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Rút gọn: bỏ văn xuôi lý do và bảng đánh giá phương án (dẫn ADR), gộp mục 12 | Chờ chủ dự án duyệt |
