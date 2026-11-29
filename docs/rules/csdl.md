# Quy tắc cơ sở dữ liệu PostgreSQL

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-CSDL |
| Phiên bản | 1.0 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi `DbContext`, entity, cấu hình EF Core, migration, SQL viết tay, script cơ sở dữ liệu trong `deploy/`, dữ liệu khởi tạo, sao lưu và khôi phục sao lưu của base_auth và của mọi dự án tạo từ template base_auth |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) mục 7 (DT-DB-01..09) — **cách viết tên** đối tượng DB; [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) — nguồn mọi tên bảng/cột; [`kien-truc-backend.md`](./kien-truc-backend.md) mục 7, 8 (KTB-DL-01..06, KTB-OB-01..05) — cấu trúc DbContext, outbox; [`api.md`](./api.md) — concurrency (API-14, API-15), idempotency (API-13), tìm kiếm (API-09); [`nhat-ky.md`](./nhat-ky.md) — cấu trúc và chống sửa đổi hai bảng nhật ký; ADR-0004 (PostgreSQL, mỗi module một schema), ADR-0020 (nhật ký chống sửa đổi), ADR-0021 (khóa chính UUID v7) |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã `CSDL-<SỐ>`. Reviewer trích dẫn mã khi từ chối thay đổi (ví dụ "vi phạm CSDL-23").
- **BẮT BUỘC**: vi phạm thì không được merge. **KHUYẾN NGHỊ**: reviewer được chấp nhận ngoại lệ nếu tác giả ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách kiểm tra đạt/không đạt. Công cụ tự động dựng ở giai đoạn 2 (tổng hợp ở mục 12); trước khi có công cụ, reviewer kiểm tra thủ công theo đúng tiêu chí đó.
- Tài liệu này **không lặp lại** quy tắc đặt tên của `dat-ten.md` mục 7 và quy tắc cấu trúc của `kien-truc-backend.md` mục 7, 8; chỉ tham chiếu mã quy tắc. Khi mâu thuẫn về tên: `dat-ten.md` thắng; mâu thuẫn về cấu trúc: ADR/`kien-truc-backend.md` thắng; mâu thuẫn về hành vi: báo agent quản lý, không tự chọn.
- Khái niệm chưa có trong từ điển chỉ được mô tả bằng lời trong tài liệu này và được liệt kê ở mục 13; gói việc cần khái niệm đó không bắt đầu viết mã cho tới khi từ điển được bổ sung (từ điển mục 6).
- "Bảng của ta" là bảng ánh xạ từ entity do dự án viết; "bảng thư viện" là bảng ở DT-DB-07 (Identity không kế thừa, OpenIddict, Data Protection, Quartz.NET).
- Ví dụ dùng module `PhanQuyen`, khái niệm `VaiTro` theo từ điển. ✅ = đúng, ❌ = sai.

## 1. Máy chủ, schema, kiểu dữ liệu

**CSDL-01 (BẮT BUỘC) — Một cơ sở dữ liệu, mỗi module một schema, schema `public` bị khóa.**
- Mỗi bản triển khai dùng **một** cơ sở dữ liệu PostgreSQL; phiên bản major do ADR-0004 chốt và phải ≥ 16 (vị từ `IS JSON` dùng ở CSDL-10 có từ bản 16). Môi trường dev (Aspire), test (Testcontainers) và production dùng **cùng** phiên bản major (KTB-TEST-04).
- Bảng của module chỉ nằm trong schema của module đó (DT-DB-02, DT-DB-08, KTB-DL-01). Schema `public` không chứa bảng, view, hàm, trigger nào của ứng dụng.
- Script khởi tạo cơ sở dữ liệu (thư mục `deploy/postgres/`, chạy một lần bằng tài khoản quản trị PostgreSQL khi dựng môi trường) thực hiện: `REVOKE CREATE ON SCHEMA public FROM PUBLIC`; `REVOKE ALL ON DATABASE <cơ sở dữ liệu> FROM PUBLIC`; tạo các role ở CSDL-26; tạo các schema module với chủ sở hữu là role sở hữu; tạo extension trong danh sách cho phép.
- Danh sách extension cho phép (đóng): `btree_gist` — cần cho exclusion constraint chứa cột `uuid` với toán tử `=` (`ex_phan_cong_vai_tro_trung_hieu_luc`, DT-DB-05). Extension được tạo bởi script khởi tạo (không bởi migration, vì migration chỉ được thay đổi schema của module mình — KTB-DL-04). Thêm extension khác phải sửa quy tắc này trong một PR được agent quản lý duyệt, kèm lý do đo được.

*Kiểm chứng:* integration test sau khi chạy toàn bộ migration trên Testcontainers: `SELECT count(*) FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace WHERE n.nspname = 'public' AND c.relkind IN ('r','v','m','p')` = 0; `pg_extension` chỉ chứa `plpgsql` và các extension trong danh sách; role ứng dụng thực thi `CREATE TABLE public.x (id int)` bị từ chối; test so sánh tag image PostgreSQL trong `BaseAuth.AppHost`, fixture Testcontainers và `deploy/compose.yaml` có cùng major.

**CSDL-02 (BẮT BUỘC) — Tên đối tượng DB theo `dat-ten.md` mục 7.** Schema, bảng, cột, khóa, chỉ mục, ràng buộc, view, hàm, trigger, sequence đặt tên theo DT-DB-01..09; bảng phải có trong từ điển (DT-DB-03). Tài liệu này không đặt thêm mẫu tên nào ngoài tên hàm và trigger của module NhatKy được chốt ở `nhat-ky.md` NK-15.
*Kiểm chứng:* các test của DT-DB-01..09 (`dat-ten.md` mục 15).

**CSDL-03 (BẮT BUỘC) — Bảng ánh xạ kiểu dữ liệu.** Mọi cột của bảng của ta dùng đúng kiểu ở bảng dưới; kiểu không có trong bảng bị cấm.

| Kiểu .NET / ý nghĩa | Kiểu PostgreSQL | Ghi chú |
|---|---|---|
| Id kiểu mạnh `<KhaiNiem>Id`, `Guid` | `uuid` | CSDL-04 |
| `string` có giới hạn | `varchar(n)` | `n` theo CSDL-11; không dùng `text` không giới hạn trừ các cột liệt kê ở CSDL-11 |
| enum | `text` + check constraint | DT-DB-09 |
| `bool` | `boolean` | |
| `int` / `long` | `integer` / `bigint` | thời lượng, kích thước theo DT-CHUYEN-07 |
| `decimal` | `numeric(p, s)` với `p`, `s` khai báo tường minh (`HasPrecision`) | không dùng `numeric` không có độ chính xác |
| `DateTimeOffset` (mốc thời gian) | `timestamptz` | CSDL-09 |
| `DateOnly` (ngày lịch) | `date` | |
| Địa chỉ IP (`DiaChiIp`) | `inet` | |
| Giá trị băm hiển thị/xuất được (`Hash`, `BanGhiTruocHash`) | `varchar(64)` chứa hex chữ thường, check `~ '^[0-9a-f]{64}$'` | |
| Giá trị đã mã hóa trường (`FieldEncryption`) | `bytea` | CSDL-17; ngoại lệ cột thư viện kiểu `text` |
| Tài liệu JSON có cấu trúc | `jsonb` (CSDL-19) hoặc `text` có check `IS JSON` (chỉ hai bảng nhật ký, CSDL-19) | |

Cấm: `timestamp without time zone`, `time`, `timetz`, `money`, `real`/`double precision` cho giá trị cần chính xác (tiền, số lượng), `char(n)`, `json` (không `b`), `serial`/`bigserial`/`identity` làm khóa chính của bảng của ta, kiểu `DateTime` trong entity, kiểu tự định nghĩa (`CREATE TYPE`, `CREATE DOMAIN`), mảng PostgreSQL (`uuid[]`, `text[]`) thay cho bảng con.
*Kiểm chứng:* test duyệt `IModel` của mọi `DbContext` (bảng của ta): kiểu cột (`GetColumnType()`) thuộc tập trên; không thuộc tính CLR nào kiểu `DateTime`/`DateTime?`; mọi thuộc tính `decimal` có `GetPrecision()` và `GetScale()` khác null; mọi khóa chính có `ValueGenerated == Never`.

## 2. Khóa

**CSDL-04 (BẮT BUỘC) — Khóa chính là UUID v7 do ứng dụng sinh, bọc trong Id kiểu mạnh.**
- Mọi bảng của ta có khóa chính một cột `id uuid` (DT-DB-04), kể cả bảng nối thuần túy (bảng nối có thêm unique index trên cặp khóa ngoại). Lý do bảng nối cũng có `id`: nhật ký kiểm toán và tệp tham chiếu bản ghi theo cặp `loai_doi_tuong` + `doi_tuong_id` một cột; khóa ghép không tham chiếu được theo cách đó.
- Giá trị là UUID phiên bản 7 (RFC 9562) sinh trong phương thức tạo của aggregate root/entity bằng `Guid.CreateVersion7(thoiDiem)`, với `thoiDiem` là thời điểm được truyền vào phương thức Domain (KTB-DOM-03) — tức lấy từ `TimeProvider`. EF cấu hình `ValueGeneratedNever()`; DB không có `DEFAULT` cho cột `id`.
- Thuộc tính khóa trong mã là Id kiểu mạnh `<KhaiNiem>Id` (`readonly record struct`, `dat-ten.md` bảng 6.2) với value converter sang `Guid`.
- Id **không bao giờ** được dùng làm bí mật hay bằng chứng quyền truy cập (token đặt lại mật khẩu, liên kết tải xuống, mã xác nhận là giá trị ngẫu nhiên riêng ≥ 128 bit, không phải Id). Id không được dùng để suy thứ tự tạo chính xác; thứ tự thời gian dùng `thoi_diem_tao`.
- Bảng thư viện giữ cơ chế khóa của thư viện: `identity_user_*` và `openiddict_*` dùng khóa `Guid` do provider Npgsql EF Core sinh phía client; `data_protection_keys` dùng `integer` identity của thư viện; bảng Quartz.NET dùng khóa ghép của Quartz.

Lý do chọn (đánh giá đầy đủ ở ADR-0021):

| Phương án | Bị loại/được chọn vì |
|---|---|
| `bigint identity` | Loại: giá trị liên tiếp đoán được, lộ số lượng bản ghi và giúp dò Id (IDOR); Id chỉ có sau khi `INSERT`, nên không đặt được Id vào domain event, outbox, header `Location` trước `SaveChangesAsync` (KTB-SLICE-04 chỉ cho lưu một lần). |
| UUID v4 (`Guid.NewGuid()`) | Loại: giá trị ngẫu nhiên hoàn toàn làm mỗi lần chèn rơi vào trang chỉ mục B-tree ngẫu nhiên, gây tách trang và phình chỉ mục khi bảng lớn (nhật ký, thông điệp). |
| UUID v7 sinh bằng hàm DB (`uuidv7()` từ PostgreSQL 18) | Loại: Id chỉ biết sau khi `INSERT` (cùng nhược điểm của `bigint identity`); phụ thuộc phiên bản PostgreSQL. |
| ULID | Loại: không phải chuẩn IETF, cần thư viện và kiểu lưu riêng; UUID v7 có cùng tính chất sắp xếp theo thời gian và là kiểu `uuid` gốc của PostgreSQL. |
| **UUID v7 sinh ở ứng dụng** | **Chọn**: biết Id trước khi lưu; 48 bit đầu là mốc thời gian nên giá trị mới luôn chèn vào cuối chỉ mục; 74 bit ngẫu nhiên không đoán được; có sẵn trong .NET (`Guid.CreateVersion7`). Nhược điểm chấp nhận: Id lộ thời điểm tạo tới mili giây — thời điểm tạo không phải bí mật trong hệ thống này. |

❌ `public Guid Id { get; set; } = Guid.NewGuid();`; ❌ `builder.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()")`; ❌ dùng Id phiên đăng nhập làm giá trị cookie bí mật.
*Kiểm chứng:* test model EF — khóa chính của bảng của ta là một cột `id` kiểu `uuid`, `ValueGenerated == Never`, không có `DefaultValueSql`; kiểu CLR của khóa chính là `readonly record struct` tên `<TênEntity>Id`; BannedApiAnalyzers (`RS0030`, `src/backend/BannedSymbols.txt`) cấm `System.Guid.NewGuid()` và `System.Guid.CreateVersion7()` (bản không tham số, đọc đồng hồ hệ thống) trong mã nguồn (không áp dụng cho project test); unit test Domain: Id sinh ra có nibble phiên bản = `7` và 48 bit đầu bằng mili giây Unix của `thoiDiem` truyền vào.

**CSDL-05 (BẮT BUỘC) — Khóa ngoại và tham chiếu xuyên module.**
- Tham chiếu **trong cùng schema** có FK constraint (`fk_…`, DT-DB-05) với `ON DELETE RESTRICT`. `ON DELETE CASCADE` chỉ được dùng từ entity con tới aggregate root của **cùng aggregate**, và chỉ có tác dụng khi root bị xóa vật lý bởi tác vụ `DonDep` (CSDL-07).
- Tham chiếu **sang schema module khác** không có FK constraint (DT-DB-04); tính hợp lệ được kiểm tra trong handler qua `I<TenModule>Api` của module kia lúc thực hiện command (KTB-GT-04); khi đối tượng bị tham chiếu bị xóa, module sở hữu phát integration event (ví dụ `DonViDaXoaIntegrationEvent`) và module tham chiếu xử lý trong handler của mình (KTB-GT-05).
- Mọi cột khóa ngoại (kể cả tham chiếu xuyên module, `chu_the_id`, `doi_tuong_id`) có chỉ mục mà cột đó là cột đầu tiên — PostgreSQL không tự tạo chỉ mục cho khóa ngoại.
- Không tham chiếu tới bản ghi đã xóa mềm khi tạo hoặc cập nhật: handler trả lỗi `404 HeThong.TaiNguyen.KhongTimThay` nếu Id tham chiếu chỉ tới bản ghi `da_xoa = true` (bộ lọc toàn cục đã loại bản ghi đó).

*Kiểm chứng:* test model EF — mọi FK có `DeleteBehavior.Restrict`, trừ FK từ entity con tới root đã khai báo owned/cascade trong cùng aggregate (danh sách cặp kiểu được test liệt kê tường minh); không FK nào trỏ sang bảng thuộc schema khác; integration test sau migration truy vấn `pg_constraint` + `pg_index`: mọi cột thuộc FK và mọi cột tên kết thúc `_id` (trừ `id`) là cột đầu của ít nhất một chỉ mục.

## 3. Cột kiểm toán, xóa mềm, concurrency, thời gian

**CSDL-06 (BẮT BUỘC) — Cột kiểm toán chuẩn theo loại bảng.** Tên cột theo DT-DB-04; giá trị do interceptor `SaveChanges` của Building Blocks điền từ `TimeProvider` và `IChuTheHienTai` (KTB-DL-02), ghi đè mọi giá trị mã nghiệp vụ tự đặt.

| Loại bảng | `thoi_diem_tao`, `tao_boi_id` | `thoi_diem_cap_nhat`, `cap_nhat_boi_id` | `da_xoa`, `thoi_diem_xoa`, `xoa_boi_id` | `ConcurrencyToken` (`xmin`) |
|---|---|---|---|---|
| Aggregate root có slice `Xoa` | có | có | có (CSDL-07) | có |
| Aggregate root không có slice `Xoa` (ví dụ `phien_dang_nhap`, `thong_diep`, `lan_chay`) | có | có | không | có khi có slice `CapNhat` hoặc hành động dạng 4 |
| Entity con của aggregate | có | có | không (vòng đời theo root) | không (dùng của root, CSDL-08) |
| Bảng nối thuần túy | có | không (không bao giờ cập nhật) | không (`HuyGan` xóa vật lý) | không |
| Hai bảng nhật ký (`nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`) | chỉ `thoi_diem_tao`; chủ thể ghi ở cặp `chu_the_id` + `loai_chu_the` (`nhat-ky.md` NK-02, NK-08) | không | không | không |
| Bảng kỹ thuật outbox, inbox, idempotency (CSDL-20) | chỉ `thoi_diem_tao` | không | không | không |
| Bảng thư viện | theo thư viện; riêng `dinh_danh.tai_khoan` (kế thừa `IdentityUser`) có đủ cột của dòng 1 | | | |

- Mọi cột kiểm toán là `NOT NULL`. Khi tạo, `thoi_diem_cap_nhat` = `thoi_diem_tao` và `cap_nhat_boi_id` = `tao_boi_id` (không để `NULL`, để sắp xếp "mới cập nhật" và so sánh không phải xử lý `NULL`).
- Hành động do hệ thống tự thực hiện (tác vụ nền theo lịch, seed, luồng ẩn danh như quên mật khẩu) ghi chủ thể là `LoaiChuThe.HeThong` với một hằng UUID cố định, khác `00000000-0000-0000-0000-000000000000`, khai báo một lần trong `BaseAuth.BuildingBlocks.Domain` (tên hằng chờ từ điển — mục 13 dòng 1). Mọi cột `tao_boi_id`, `cap_nhat_boi_id`, `xoa_boi_id`, `chu_the_id` có check constraint khác UUID toàn số 0 để bắt lỗi quên gán chủ thể.
- `tao_boi_id`, `cap_nhat_boi_id`, `xoa_boi_id` chỉ chứa Id; loại chủ thể suy ra được vì UUID v7 duy nhất toàn hệ thống. Không lưu tên, tên đăng nhập, email của chủ thể vào cột kiểm toán (dữ liệu cá nhân phải ở một nguồn — KTB-GT-03).

*Kiểm chứng:* test model EF phân loại entity (root có/không có slice `Xoa` xác định bằng reflection tìm `Xoa<KhaiNiem>Command`; entity con; bảng nối; danh sách tên bảng nhật ký và bảng kỹ thuật) và kiểm tra đúng tập cột theo bảng trên, mọi cột kiểm toán không nullable; integration test: tạo một entity với chủ thể giả A rồi cập nhật với chủ thể giả B → `tao_boi_id` = A, `cap_nhat_boi_id` = B, `thoi_diem_*` bằng giá trị của `FakeTimeProvider`; mã nghiệp vụ gán `ThoiDiemTao` tùy ý → giá trị trong DB vẫn là của interceptor; ghi entity khi `IChuTheHienTai` trả UUID toàn số 0 → DB từ chối (check constraint).

**CSDL-07 (BẮT BUỘC) — Xóa mềm và tương tác với unique index.**
1. **Phạm vi:** aggregate root có slice `Xoa` dùng xóa mềm (DoD-UC mục 10); bảng nối thuần túy, entity con, bảng kỹ thuật dùng xóa vật lý; hai bảng nhật ký không được xóa (`nhat-ky.md` NK-18).
2. **Cơ chế:** `Remove` trên entity xóa mềm được interceptor chuyển thành cập nhật `da_xoa = true`, `thoi_diem_xoa`, `xoa_boi_id` (KTB-DL-02). Bộ lọc truy vấn toàn cục `DaXoa == false` áp dụng cho mọi entity xóa mềm. Check constraint `ck_<bang>_da_xoa_hop_le`: `(da_xoa = false AND thoi_diem_xoa IS NULL AND xoa_boi_id IS NULL) OR (da_xoa = true AND thoi_diem_xoa IS NOT NULL AND xoa_boi_id IS NOT NULL)`.
3. **Unique index:** mọi ràng buộc duy nhất nghiệp vụ trên bảng có `da_xoa` là **unique index có điều kiện** `WHERE da_xoa = false` (DT-DB-06), để mã của bản ghi đã xóa dùng lại được cho bản ghi mới. Không dùng `UNIQUE` constraint (không có điều kiện) trên bảng xóa mềm.
4. **Khôi phục:** slice `KhoiPhuc<KhaiNiem>` kiểm tra trước giá trị duy nhất có đang bị bản ghi còn hiệu lực dùng không; nếu có trả `409` với mã lỗi `<Module>.<KhaiNiem>.MaDaTonTai` (hoặc mã trùng tương ứng của khái niệm). Vi phạm unique index lúc lưu (hai request đồng thời) được Building Blocks chuyển thành cùng lỗi đó (KTB-LOI-02).
5. **Bỏ bộ lọc toàn cục** (`IgnoreQueryFilters()`) chỉ được dùng trong: handler của slice `KhoiPhuc…`; slice `LayDanhSach…` có tham số lọc `daXoa` được gói việc cho phép tường minh; tác vụ `DonDep…`. Mỗi lần dùng có chú thích nêu một trong ba lý do trên.
6. **Xóa vật lý bản ghi đã xóa mềm** chỉ do tác vụ `DonDep…` của module sở hữu thực hiện khi gói việc nêu rõ thời hạn giữ (ví dụ `GD3-TEPTIN-02`), hoặc theo quy trình yêu cầu của chủ thể dữ liệu (chờ CH-04). Không slice HTTP nào xóa vật lý bản ghi xóa mềm.

❌ `HasIndex(x => x.Ma).IsUnique()` trên `vai_tro` không có `HasFilter("da_xoa = false")`; ❌ `dbContext.VaiTro.IgnoreQueryFilters()` trong `LayVaiTroHandler`; ❌ `ExecuteDeleteAsync()` trên `phan_quyen.vai_tro`.
*Kiểm chứng:* test DT-DB-06 (mọi unique index trên bảng có `da_xoa` có filter); test model EF — mọi entity có `DaXoa` có query filter và check constraint `ck_<bang>_da_xoa_hop_le`; test tìm kiếm chuỗi — `IgnoreQueryFilters` chỉ xuất hiện trong thư mục slice tên bắt đầu `KhoiPhuc`, `LayDanhSach`, hoặc lớp hậu tố `Job`/handler của slice `DonDep…`, và dòng trước có chú thích; `ExecuteDeleteAsync` trên `DbSet` của entity có `DaXoa` chỉ xuất hiện trong slice `DonDep…`; integration test: xóa vai trò mã `A`, tạo vai trò mới mã `A` thành công, khôi phục vai trò cũ nhận `409 PhanQuyen.VaiTro.MaDaTonTai`.

**CSDL-08 (BẮT BUỘC) — Concurrency token là cột hệ thống `xmin`.**
- Aggregate root có `ConcurrencyToken` (bảng CSDL-06) ánh xạ thuộc tính `ConcurrencyToken` kiểu `uint` vào cột hệ thống `xmin` bằng `IsRowVersion()` của Npgsql (KTB-DL-02); không tạo cột phiên bản riêng. Giá trị này là nội dung `ETag` (API-14).
- **Lý do chọn `xmin` thay cho cột riêng:** PostgreSQL tự đổi `xmin` ở **mọi** lần `UPDATE` dòng (kể cả `UPDATE` viết tay, migration dữ liệu, thay đổi do module khác qua SQL), nên không có đường cập nhật nào quên tăng phiên bản — điều mà cột `bigint` do ứng dụng/trigger tăng không bảo đảm; không tốn cột, không cần trigger. Nhược điểm và cách xử lý: (a) `xmin` là mã giao dịch 32 bit, quay vòng sau khoảng 4 tỷ giao dịch — xác suất hai giá trị trùng trong khoảng giữa `GET` và `PUT` của một người dùng không đáng kể; (b) sao lưu/khôi phục bằng `pg_dump` làm mọi `xmin` đổi — client giữ `ETag` cũ nhận `412` và tải lại, đúng ngữ nghĩa; (c) `xmin` chỉ đổi khi chính dòng đó đổi — xử lý bằng quy tắc aggregate dưới đây.
- **Aggregate nhiều bảng:** khi entity con hoặc dòng bảng nối của aggregate thay đổi (thêm, sửa, xóa), interceptor đánh dấu aggregate root là `Modified` và cập nhật `thoi_diem_cap_nhat`, `cap_nhat_boi_id` của root trong cùng lần lưu, để `xmin` của dòng root đổi (API-14).
- So khớp concurrency token diễn ra trong câu `UPDATE … WHERE id = @id AND xmin = @xmin` do EF sinh; không đọc rồi so sánh ở mã ứng dụng (API-15).
- Bảng không có `ConcurrencyToken`: hai bảng nhật ký, bảng kỹ thuật, bảng nối thuần túy, entity con.

*Kiểm chứng:* test model EF — mọi root thuộc dòng 1, 2 của bảng CSDL-06 có thuộc tính `ConcurrencyToken` ánh xạ cột `xmin`, `IsConcurrencyToken == true`, `ValueGenerated == OnAddOrUpdate`; không có cột nào tên chứa `version`, `phien_ban` dùng làm concurrency (`phien_ban` chỉ là phiên bản nội dung nghiệp vụ theo từ điển); integration test: `Gan` một quyền hạn cho vai trò làm `xmin` của dòng `vai_tro` đổi; `UPDATE` trực tiếp bằng SQL một dòng làm `PUT` với `ETag` cũ nhận `412`.

**CSDL-09 (BẮT BUỘC) — Thời điểm lưu `timestamptz` ở UTC, độ chính xác micro giây.**
- Mọi mốc thời gian là `DateTimeOffset` trong mã và `timestamptz` trong DB (DT-DB-04); giá trị ghi xuống luôn có `Offset = 0` (Npgsql từ chối ghi offset khác 0 vào `timestamptz` — đây là hành vi mong muốn, không tắt). Không đặt cờ tương thích `Npgsql.EnableLegacyTimestampBehavior`.
- Building Blocks làm tròn mọi `DateTimeOffset` xuống **micro giây** trước khi ghi (`timestamptz` lưu micro giây, .NET lưu 100 nano giây): nếu không, giá trị đọc lại khác giá trị đã ghi, làm sai so sánh bằng, chuỗi băm nhật ký (`nhat-ky.md` NK-15) và định dạng 6 chữ số của API-19.
- Tham số máy chủ `timezone = 'UTC'` (đặt trong script khởi tạo bằng `ALTER DATABASE <cơ sở dữ liệu> SET timezone TO 'UTC'`) và chuỗi kết nối có `Timezone=UTC`, để hàm SQL phụ thuộc múi giờ (`date_trunc`, ép `timestamptz` sang `date`) cho kết quả theo UTC ở mọi môi trường.
- Giá trị thời điểm nghiệp vụ luôn đến từ `TimeProvider` của ứng dụng; không dùng `DEFAULT now()`, `now()`, `clock_timestamp()`, `CURRENT_TIMESTAMP` để đặt giá trị cột của bảng của ta (đồng hồ ứng dụng và đồng hồ DB có thể lệch; test dùng `FakeTimeProvider` phải điều khiển được mọi thời điểm). Ngoại lệ: không có.
- Ngày lịch không có giờ (`ngay_sinh`) dùng `date` (DT-DB-04), không dùng `timestamptz` lúc 00:00.

*Kiểm chứng:* test model EF — mọi cột `timestamptz` ánh xạ thuộc tính `DateTimeOffset`/`DateTimeOffset?`, không cột nào có `DefaultValueSql`; integration test: lưu `DateTimeOffset` có tick lẻ 100 ns rồi đọc lại bằng `DbContext` mới → bằng giá trị đã làm tròn micro giây; `SHOW timezone` qua kết nối ứng dụng trả `UTC`; test tìm kiếm chuỗi trong mã nguồn và migration — không có `now()`, `clock_timestamp()`, `CURRENT_TIMESTAMP`, `EnableLegacyTimestampBehavior` (trừ thân hàm kiểm tra lệch đồng hồ ở `nhat-ky.md` NK-20).

## 4. Ràng buộc, độ dài, chỉ mục

**CSDL-10 (BẮT BUỘC) — Bất biến được lặp lại bằng ràng buộc DB.** Validator và Domain là nơi kiểm tra chính; DB là lớp bảo vệ thứ hai, chặn dữ liệu sai đi vào bằng đường không qua Domain (SQL viết tay, migration dữ liệu, lỗi lập trình).
- Cột `NOT NULL` trừ khi giá trị rỗng có nghĩa nghiệp vụ được từ điển hoặc gói việc nêu (ví dụ `hieu_luc_den` rỗng = vô thời hạn, `don_vi_cha_id` rỗng = gốc).
- Check constraint bắt buộc: giá trị enum (DT-DB-09); `ck_<bang>_da_xoa_hop_le` (CSDL-07); cột chủ thể khác UUID toàn số 0 (CSDL-06); cột số đếm, kích thước, thời lượng `>= 0`; cặp hiệu lực `hieu_luc_den IS NULL OR hieu_luc_den > hieu_luc_tu`; cặp `chu_the_id`/`loai_chu_the` và `loai_doi_tuong`/`doi_tuong_id` cùng `NULL` hoặc cùng có giá trị; cột chuỗi tùy chọn không chứa chuỗi rỗng (`<> ''` — rỗng biểu diễn bằng `NULL`); cột `Hash` đúng regex ở CSDL-03; cột JSON lưu dạng `text` có `IS JSON OBJECT`.
- Chồng lấn khoảng hiệu lực bị chặn bằng exclusion constraint (`ex_…`, cần `btree_gist`) khi gói việc yêu cầu không chồng lấn.
- Không dùng `DEFAULT` cho cột nghiệp vụ (giá trị do Domain quyết định); không dùng trigger để thực hiện logic nghiệp vụ. Trigger chỉ được dùng cho cơ chế chống sửa đổi nhật ký (`nhat-ky.md` NK-14, NK-15).
- Vi phạm ràng buộc DB mà Domain đáng lẽ chặn trước là lỗi lập trình: để exception lan ra thành `500` (KTB-LOI-02), trừ vi phạm unique index đã biết (`409`).

*Kiểm chứng:* test model EF — mọi thuộc tính non-nullable trong CLR có cột `NOT NULL`; mọi cột enum có check `ck_<bang>_<cot>_hop_le`; mọi bảng có cặp `hieu_luc_tu`/`hieu_luc_den` có check tương ứng; integration test đọc `pg_trigger` sau migration — trigger chỉ tồn tại trên hai bảng nhật ký; integration test chèn bằng SQL trực tiếp (role ứng dụng) một dòng vi phạm từng loại check → bị từ chối.

**CSDL-11 (BẮT BUỘC) — Mọi cột chuỗi có độ dài tối đa, bằng đúng giới hạn của validator.**
- Mọi thuộc tính `string` của bảng của ta có `HasMaxLength(n)` (cột `varchar(n)`); validator của command/request ghi cùng thuộc tính có `MaximumLength(n)` với **cùng** `n` (API-11). Giá trị `n` khai báo một lần làm hằng (`static readonly`/`const`) trong Domain và được cả cấu hình EF lẫn validator tham chiếu.
- Độ dài chuẩn (dùng khi gói việc không nêu khác):

| Loại cột | `n` |
|---|---|
| `ma` (mã nghiệp vụ) | 64 |
| `ten`, `tieu_de`, `ten_goc` | 256 |
| `mo_ta`, `ghi_chu`, `ly_do_khoa` | 2 000 |
| `duong_dan`, `duong_dan_cay` | 2 048 |
| `user_agent` (`nhat-ky.md` NK-02) | 512 (cắt bớt khi ghi, không từ chối) |
| Cột thư viện Identity (`user_name`, `email`, `normalized_*`) | 256 (giá trị mặc định của Identity) |
| `gia_tri` (tham số hệ thống, mục danh mục) | 4 000 |

- Cột `text` không giới hạn chỉ được dùng cho (danh sách đóng): `thong_bao.mau_thong_bao.noi_dung`, `thong_bao.thong_diep.noi_dung`, cột nội dung JSON của outbox/inbox/idempotency (CSDL-20), `nhat_ky.nhat_ky_kiem_toan.gia_tri_cu`, `gia_tri_moi`, cột chi tiết sự kiện của `nhat_ky.nhat_ky_an_ninh`, cột `loi` của `tac_vu_nen.lan_chay` và của outbox. Kể cả với các cột này, request HTTP vẫn bị giới hạn kích thước theo API-18 và validator đặt độ dài tối đa.

*Kiểm chứng:* test model EF — mọi thuộc tính `string` của bảng của ta có `GetMaxLength()` khác null, trừ cột thuộc danh sách đóng trên (so khớp `schema.bang.cot`); test reflection — với mỗi cặp (thuộc tính command/request, thuộc tính entity cùng tên trong cùng module), `MaximumLength` của validator (đọc qua `IValidatorDescriptor`) bằng `GetMaxLength()` của cột.

**CSDL-12 (BẮT BUỘC) — Chỉ mục.**
- Bắt buộc có chỉ mục cho: khóa ngoại và cột tham chiếu (CSDL-05); mỗi ràng buộc duy nhất nghiệp vụ (unique index, có điều kiện khi bảng xóa mềm — CSDL-07); mỗi tổ hợp lọc/sắp xếp mà slice `LayDanhSach…` cho phép trên bảng thuộc danh sách "bảng tăng trưởng" dưới đây.
- Bảng tăng trưởng (số dòng tăng theo thời gian sử dụng, không bị giới hạn bởi số người dùng/đơn vị): `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`, `thong_bao.thong_diep`, `tep_tin.tep`, `dinh_danh.phien_dang_nhap`, `dinh_danh.thiet_bi`, `tac_vu_nen.lan_chay`, mọi bảng outbox/inbox/idempotency, bảng `openiddict_token`, `openiddict_authorization`. Module nghiệp vụ của dự án khai báo bảng tăng trưởng của mình trong mô tả gói việc.
- Chỉ mục cho cột sắp xếp phụ `id` (API-09) không cần riêng: chỉ mục `(cột lọc, cột sắp xếp, id)` khi tổ hợp đó là truy vấn chính của màn hình.
- Không tạo chỉ mục không có truy vấn dùng: mỗi chỉ mục ngoài loại bắt buộc ở trên có chú thích trong lớp `<KhaiNiem>Configuration` nêu slice dùng nó.
- Tìm kiếm `q` dùng `ILIKE '%…%'` (CSDL-15) không dùng được chỉ mục B-tree; chấp nhận quét tuần tự trên bảng không thuộc danh sách tăng trưởng. Bảng tăng trưởng không được có tham số `q` trừ khi gói việc chứng minh bằng `EXPLAIN` trên 1 000 000 dòng thử rằng truy vấn kết thúc dưới 1 giây nhờ điều kiện lọc bắt buộc khác (ví dụ khoảng thời gian tối đa 93 ngày của nhật ký).
- Tạo chỉ mục trên bảng tăng trưởng đã có dữ liệu dùng `CREATE INDEX CONCURRENTLY` (CSDL-24).

*Kiểm chứng:* integration test sau migration truy vấn `pg_catalog`: cột FK có chỉ mục (CSDL-05); integration test hiệu năng cho mỗi slice `LayDanhSach…` trên bảng tăng trưởng: nạp 100 000 dòng bằng Bogus, chạy `EXPLAIN (FORMAT JSON)` cho truy vấn EF sinh ra với tổ hợp lọc/sắp xếp mặc định → kế hoạch không có nút `Seq Scan` trên bảng đó; review thủ công: mọi chỉ mục không thuộc loại bắt buộc có chú thích tên slice.

## 5. Truy cập dữ liệu an toàn

**CSDL-13 (BẮT BUỘC) — Không nối chuỗi SQL; SQL viết tay chỉ qua tham số.**
- Truy vấn mặc định là LINQ của EF Core (KTB ADR-BE-06).
- SQL viết tay chỉ được viết bằng API **chuỗi nội suy có tham số hóa** của EF Core: `FromSql($"…")`, `SqlQuery<T>($"…")`, `ExecuteSql($"…")`/`ExecuteSqlAsync($"…")`. Mỗi `{bien}` trong chuỗi nội suy được EF chuyển thành tham số `@p0`, không phải ghép văn bản.
- Cấm: `FromSqlRaw`, `SqlQueryRaw`, `ExecuteSqlRaw`, `ExecuteSqlRawAsync`; `NpgsqlCommand`/`DbCommand` có `CommandText` ghép từ biến; `string.Format`, `+`, `StringBuilder`, chuỗi nội suy `$"…"` được gán vào biến `string` rồi truyền cho các API SQL (mất tham số hóa); `FormattableStringFactory.Create` với văn bản động.
- `migrationBuilder.Sql(…)` chỉ nhận chuỗi hằng (literal hoặc `const`) — migration không có dữ liệu người dùng.
- Ngoại lệ duy nhất: thành phần dùng chung của Building Blocks cần **tên định danh** (schema, bảng) không tham số hóa được — dịch vụ phát outbox (`FOR UPDATE SKIP LOCKED`, KTB-OB-03) và kho idempotency (CSDL-20) — được dùng `FromSqlRaw`/`ExecuteSqlRaw` với điều kiện: định danh lấy từ metadata của model EF (`IEntityType.GetSchema()`, `GetTableName()`) **không** từ đầu vào; được đặt trong dấu ngoặc kép bằng hàm quote định danh của Npgsql; mọi **giá trị** vẫn là tham số; chỉ thị `#pragma warning disable RS0030` mang mã ngoại lệ `NTLV-NL-<số>` đăng ký ở sổ ngoại lệ của `00-nguyen-tac-lam-viec.md` mục 11, phạm vi một dòng.

```csharp
// ✅ tham số hóa: {thoiDiem} trở thành @p0
var soBanGhi = await dbContext.Database
    .SqlQuery<long>($"SELECT count(*) AS \"Value\" FROM phan_quyen.vai_tro WHERE thoi_diem_tao >= {thoiDiem}")
    .SingleAsync(cancellationToken);

// ❌ chuỗi nội suy gán vào string trước: mất tham số hóa, SQL injection
var sql = $"SELECT * FROM phan_quyen.vai_tro WHERE ma = '{ma}'";
var danhSach = await dbContext.VaiTro.FromSqlRaw(sql).ToListAsync(cancellationToken);
```

*Kiểm chứng:* BannedApiAnalyzers (`RS0030`) cấm `RelationalQueryableExtensions.FromSqlRaw`, `RelationalDatabaseFacadeExtensions.SqlQueryRaw`, `ExecuteSqlRaw`, `ExecuteSqlRawAsync`, `FormattableStringFactory.Create` trong mã nguồn; test kiến trúc — `NpgsqlCommand`/`DbCommand.CommandText` chỉ được gán trong Building Blocks Infrastructure ở lớp đã đăng ký ngoại lệ; test đọc mã nguồn migration (Roslyn): đối số đầu của `migrationBuilder.Sql` là literal hoặc tham chiếu hằng; mọi `#pragma warning disable RS0030` có mã `NTLV-NL-` tồn tại trong sổ; kiểm thử xâm nhập giai đoạn 6 (injection qua `sort`, `q`, tham số lọc).

**CSDL-14 (BẮT BUỘC) — Định danh động không bao giờ đến từ đầu vào.** Tên cột sắp xếp, tên cột lọc, tên bảng, tên schema, hướng sắp xếp do client gửi (`sort`, tham số lọc — API-09) được ánh xạ qua bảng tra **khai báo trong slice** từ tên thuộc tính camelCase sang biểu thức LINQ (`Expression<Func<T, object>>`); giá trị không có trong bảng tra → `400 HeThong.Request.GiaTriKhongHopLe`. Không dùng `EF.Property<T>(x, tenTuClient)`, thư viện LINQ động (`System.Linq.Dynamic.Core`), hay ghép tên cột vào SQL.
*Kiểm chứng:* test tìm kiếm chuỗi — `EF.Property<` chỉ xuất hiện với đối số là literal hoặc `nameof(…)`; KTB-PT-02 bổ sung cấm gói `System.Linq.Dynamic.Core`; test tích hợp API-09 (`sort=ten;DROP TABLE` → `400`).

**CSDL-15 (BẮT BUỘC) — Mẫu `LIKE`/`ILIKE` được thoát ký tự đặc biệt.** Tìm kiếm chứa chuỗi (`q`, API-09) dùng `EF.Functions.ILike(cot, mau, "\\")` với `mau = "%" + Thoat(q) + "%"`, trong đó hàm dùng chung của Building Blocks `Thoat` thêm `\` trước mỗi ký tự `\`, `%`, `_` của giá trị người dùng (tên hàm theo từ điển ở giai đoạn 2). Không dùng `Contains`/`StartsWith` của LINQ trên chuỗi do người dùng nhập khi cần không phân biệt hoa thường (Npgsql dịch thành `LIKE` phân biệt hoa thường hoặc `strpos` tùy phiên bản, hành vi không thống nhất), không dùng `ILike` với mẫu chưa thoát. Danh sách cột được tìm khai báo tường minh trong handler; không tìm trên cột mã hóa trường (CSDL-17).
❌ `EF.Functions.ILike(x.Ten, $"%{q}%")` (`q = "%"` trả toàn bộ bảng, `q = "_"` khớp mọi tên một ký tự trở lên).
*Kiểm chứng:* unit test hàm thoát (`a%b_c\d` → `a\%b\_c\\d`); test tìm kiếm chuỗi — mọi lời gọi `EF.Functions.ILike`/`EF.Functions.Like` có đối số thứ ba là ký tự thoát và đối số mẫu đi qua hàm thoát; test tích hợp API-09 (`q=%` không trả toàn bộ bảng).

## 6. Dữ liệu cá nhân, mã hóa trường, bí mật

**CSDL-16 (BẮT BUỘC) — Mọi cột chứa dữ liệu cá nhân được đánh dấu.**
- Thuộc tính entity chứa dữ liệu cá nhân (`DuLieuCaNhan`, theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP) mang thuộc tính (attribute) đánh dấu của Building Blocks (`GD2-BB-05`) nêu: loại (dữ liệu cá nhân cơ bản / `DuLieuCaNhanNhayCam`) và quy tắc che (`Masking`: email, số điện thoại, ngày sinh, họ tên, địa chỉ IP, không che). Thuộc tính đánh dấu là nguồn duy nhất để: che trong DTO danh sách (API-10), che trong log (`nhat-ky.md` NK-13), che giá trị cũ/mới của nhật ký kiểm toán (`nhat-ky.md` NK-08), quyết định mã hóa trường (CSDL-17), lập danh mục dữ liệu cá nhân cho ma trận cấp độ 3.
- Danh mục dữ liệu cá nhân của base (đóng; module nghiệp vụ của dự án bổ sung danh mục của mình trong mô tả gói việc):

| Cột | Loại | Che khi hiển thị/ghi | Mã hóa trường |
|---|---|---|---|
| `dinh_danh.tai_khoan.user_name` | cơ bản | không che (định danh đăng nhập, cần cho quản trị) | không |
| `dinh_danh.tai_khoan.email`, `normalized_email` | cơ bản | email | không (cần unique, tra cứu) |
| `dinh_danh.tai_khoan.phone_number` | cơ bản | số điện thoại | không (cần tra cứu khi gửi OTP) |
| `dinh_danh.phien_dang_nhap.dia_chi_ip` | cơ bản | địa chỉ IP (trong DTO danh sách); đầy đủ trong nhật ký an ninh | không |
| Cột user agent của `dinh_danh.thiet_bi` | cơ bản | không che | không |
| `dinh_danh.identity_user_login.provider_key` | cơ bản | không che | không |
| `to_chuc.ho_so_nguoi_dung.ho_ten` | cơ bản | họ tên | không (cần tìm kiếm, sắp xếp) |
| `to_chuc.ho_so_nguoi_dung.ngay_sinh` | cơ bản | ngày sinh | **có** (CSDL-17) |
| `thong_bao.thong_diep.dia_chi_nhan` | cơ bản | email hoặc số điện thoại theo kênh | không |
| `nhat_ky.nhat_ky_kiem_toan.dia_chi_ip`, `nhat_ky.nhat_ky_an_ninh.dia_chi_ip` | cơ bản | không che (mục đích an ninh, chỉ kiểm toán viên xem) | không |
| Cột user agent của hai bảng nhật ký | cơ bản | không che | không |

*Kiểm chứng:* test reflection — tập (bảng, cột) có thuộc tính đánh dấu trong model EF bằng đúng danh mục trên cộng danh mục của module dự án (danh mục được test khai báo thành hằng, cập nhật cùng PR với tài liệu); review thủ công: mọi cột mới chứa thông tin gắn với một con người cụ thể có thuộc tính đánh dấu.

**CSDL-17 (BẮT BUỘC) — Cột được mã hóa trường.**
- Bắt buộc mã hóa trường (`FieldEncryption`, AES-GCM, khóa quản lý theo `GD2-BB-05` và ADR về quản lý khóa) cho: (a) **mọi** cột loại `DuLieuCaNhanNhayCam`; (b) cột dữ liệu cá nhân cơ bản trong danh mục CSDL-16 có cột "Mã hóa trường" = có; (c) cột chứa bí mật phải giải mã lại được (CSDL-18): `dinh_danh.identity_user_token.value` (khóa TOTP, recovery code của Identity).
- Base không có cột `DuLieuCaNhanNhayCam`; module nghiệp vụ của dự án có cột loại này (ví dụ thông tin sức khỏe, tài chính) phải mã hóa trường và không được xin ngoại lệ.
- Lý do mã hóa `ngay_sinh` mà không mã hóa `email`, `phone_number`, `ho_ten`: `ngay_sinh` không được dùng để tìm kiếm, sắp xếp, lọc hay ràng buộc duy nhất, và cùng họ tên là dữ liệu dùng mạo danh; ba cột còn lại cần chỉ mục/tìm kiếm mà mã hóa ngẫu nhiên (AES-GCM với nonce ngẫu nhiên) làm mất khả năng đó — chúng được bảo vệ bằng phân quyền, che dữ liệu và mã hóa đĩa của đơn vị triển khai (mục 11).
- Cột mã hóa trường của bảng của ta có kiểu `bytea` (CSDL-03); cột thư viện kiểu `text` lưu dạng base64. Giá trị mã hóa mang định danh khóa để giải mã được sau khi xoay khóa (định dạng do `GD2-BB-05` chốt).
- Cột mã hóa trường **không** được: có chỉ mục, nằm trong unique constraint, được dùng trong `WHERE`, `ORDER BY`, `GROUP BY`, `ILIKE`, tham số `sort`/`q`/lọc của API, hay trong biểu thức của view/hàm SQL.

*Kiểm chứng:* test model EF — tập cột có value converter `FieldEncryption` bằng đúng tập (a) ∪ (b) ∪ (c); không cột nào trong tập đó có chỉ mục; integration test đọc trực tiếp cột bằng SQL sau khi lưu: không chứa bản rõ (`ngay_sinh` dạng `yyyy-MM-dd`, khóa TOTP base32); test reflection — bảng tra `sort` và danh sách cột tìm kiếm của mọi slice không chứa thuộc tính có converter mã hóa.

**CSDL-18 (BẮT BUỘC) — Bí mật không bao giờ lưu dạng rõ, ở bất kỳ bảng nào.**

| Bí mật | Cách lưu |
|---|---|
| Mật khẩu | Giá trị băm của `PasswordHasher` Identity (ADR-0012) trong `tai_khoan.password_hash`, `lich_su_mat_khau.mat_khau_hash` |
| API key | `Hash` SHA-256 + `TienTo` (không bí mật) trong `dinh_danh.api_key` |
| Client secret OIDC | Giá trị băm do OpenIddict tạo |
| Khóa TOTP, recovery code | Mã hóa trường cột `identity_user_token.value` (CSDL-17) |
| Token OpenIddict (reference token, authorization code) | Theo cơ chế mã hóa/băm của OpenIddict; cấu hình không lưu payload dạng rõ |
| Khóa Data Protection | Bảng `data_protection_keys`, bản thân khóa được bảo vệ bằng chứng thư/khóa ngoài DB (ADR quản lý khóa) |
| Token đặt lại mật khẩu, xác nhận email | Token tự chứa của Data Protection, không lưu DB |
| Bí mật cần chuyển giữa module hoặc giữ tạm để gửi lại (liên kết đặt lại mật khẩu trong thông điệp, mã OTP gửi SMS) | Không đưa vào integration event/outbox/`thong_diep.noi_dung` dạng rõ: giá trị được mã hóa trường trước khi rời module tạo ra nó và xóa (đặt `NULL`) ngay khi không còn cần để gửi lại; nội dung thông điệp lưu để xem lại có bí mật đã được thay bằng ký tự che |

- Bí mật cấu hình (mật khẩu SMTP, khóa nhà cung cấp SMS, chuỗi kết nối) chỉ nằm trong biến môi trường/tệp secret (DT-TK-04), **không** lưu trong `cau_hinh.tham_so_he_thong`.
- Bảng idempotency không lưu thân phản hồi chứa bí mật (API-13 mục 6); bảng outbox/inbox không chứa bí mật dạng rõ; nhật ký không chứa bí mật (`nhat-ky.md` NK-13).

*Kiểm chứng:* integration test "giá trị canh gác": chạy luồng tạo API key, đăng ký TOTP, tạo lại recovery code, quên mật khẩu, đổi mật khẩu với giá trị bí mật biết trước; sau đó quét **mọi** cột kiểu chuỗi/`bytea`/`jsonb` của **mọi** bảng trong mọi schema (`information_schema.columns`) bằng `position(<giá trị> in <cột>::text)` → không có kết quả; test reflection — kiểu tham số hệ thống không có mã chứa token `MatKhau`, `Secret`, `Key`.

## 7. JSON và bảng kỹ thuật dùng chung

**CSDL-19 (BẮT BUỘC) — Dùng JSON có giới hạn.**
- Dữ liệu nghiệp vụ có cấu trúc lưu bằng cột và bảng quan hệ; không lưu thuộc tính nghiệp vụ trong cột JSON để tránh thêm cột.
- `jsonb` chỉ được dùng cho (danh sách đóng): nội dung event trong bảng outbox/inbox (KTB-OB-02); thân phản hồi đã lưu và header của bảng idempotency (CSDL-20).
- Hai bảng nhật ký lưu giá trị cũ/mới và chi tiết sự kiện dạng `text` chứa JSON chuẩn hóa do ứng dụng tạo (check `IS JSON OBJECT`), **không** dùng `jsonb`. Lý do: `jsonb` sắp xếp lại khóa, bỏ khóa trùng, chuẩn hóa số và khoảng trắng; chuỗi băm chống sửa đổi tính trên văn bản lưu trữ (`nhat-ky.md` NK-15) phải tính lại được y nguyên sau nâng cấp PostgreSQL và từ tệp xuất, nên văn bản phải được lưu đúng từng byte ứng dụng đã tạo.

*Kiểm chứng:* test model EF — cột `jsonb` chỉ tồn tại ở bảng outbox, inbox, idempotency; cột giá trị cũ/mới và chi tiết sự kiện là `text` có check `IS JSON OBJECT`.

**CSDL-20 (BẮT BUỘC) — Bảng outbox, inbox, idempotency nằm trong schema của từng module.**
- Mỗi schema module có bảng outbox và inbox (KTB-OB-02, KTB-OB-04) và bảng lưu `Idempotency-Key` (API-13 bước 4) của các endpoint thuộc module đó. Tên bảng và cột chờ bổ sung từ điển (`kien-truc-backend.md` mục 16 dòng 1, 2); gói `GD2-BB-03` không bắt đầu trước khi có tên.
- Bảng idempotency có tối thiểu: khóa chính `id`; cặp `chu_the_id` + `loai_chu_the`; `idempotency_key`; dấu vân tay SHA-256 của request; trạng thái (đang xử lý / hoàn tất); mã trạng thái HTTP, header `Location`/`ETag`, thân phản hồi `jsonb` (rỗng khi phản hồi chứa bí mật); `thoi_diem_tao`. Unique index trên (`chu_the_id`, `loai_chu_the`, `idempotency_key`).
- Bản ghi idempotency hoàn tất được ghi trong **cùng giao dịch** với thay đổi nghiệp vụ; bản ghi giữ chỗ được ghi và commit trong giao dịch riêng trước đó (API-13 bước 5).
- Thời hạn giữ: idempotency 24 giờ (API-13 bước 7); outbox đã xử lý xong 7 ngày; inbox 7 ngày — sau đó tác vụ `DonDep…` của module xóa vật lý. Outbox vượt ngưỡng thử lại không bị xóa tự động (KTB-OB-03 bước 3). Lý do 7 ngày: đủ để điều tra sự cố giao event trong một tuần làm việc; inbox phải giữ lâu hơn thời gian tối đa một event có thể bị giao lại (giới hạn bởi ngưỡng thử lại của dịch vụ phát, tính bằng phút).

*Kiểm chứng:* test model EF — mỗi `<TenModule>DbContext` có đúng một entity outbox, một entity inbox, một entity idempotency ánh xạ vào schema của module; integration test của `GD2-BB-03`, `GD2-BB-04` theo dòng *Kiểm chứng* của KTB-OB-01..04 và API-13; integration test tác vụ dọn dẹp với `FakeTimeProvider`: bản ghi idempotency 24 giờ 1 giây bị xóa, 23 giờ 59 phút còn.

## 8. Migration

**CSDL-21 (BẮT BUỘC) — Tạo migration bằng EF Core, mỗi `DbContext` một chuỗi migration.**
- Migration của module tạo bằng `dotnet ef migrations add <Ten> --context <TenModule>DbContext --output-dir Persistence/Migrations` trong project `M.Infrastructure` (KTB-DL-04); tên theo `dat-ten.md` bảng 6.3 (`KhoiTao`, `Tao…`, `Xoa…`, `DoiTen…`, `ThayDoiKieu…`).
- Mọi thay đổi model EF trong một PR có migration tương ứng trong cùng PR.
- Một migration chứa một thay đổi logic (một bảng mới, một cột mới, một bước expand hoặc contract). Không gộp thay đổi của hai gói việc vào một migration.
- **Không sửa, không xóa, không đổi tên migration đã merge vào `main`**; sửa sai bằng migration mới. Khi xung đột model snapshot lúc rebase: xóa migration **chưa merge** của nhánh mình, rebase, tạo lại.
- SQL thủ công (trigger, hàm của NhatKy, bảng Quartz.NET) đặt trong `migrationBuilder.Sql(…)` của migration thuộc module sở hữu (KTB-DL-04), chuỗi hằng (CSDL-13).
- Phương thức `Down` được giữ như EF sinh ra (dùng ở môi trường dev) nhưng **không** dùng để quay lui ở staging/production; quay lui ở môi trường thật bằng triển khai lại phiên bản ứng dụng trước (an toàn nhờ CSDL-23) hoặc khôi phục sao lưu (CSDL-28).
- Không dùng `HasData` (seed trong model EF): dữ liệu khởi tạo theo CSDL-25.
- Mỗi PR có thay đổi thư mục `Migrations/` có tệp SQL do CI sinh bằng `dotnet ef migrations script --idempotent` (lưu thành artifact của job CI) để reviewer đọc câu lệnh thật và đối chiếu CSDL-23, CSDL-24.

*Kiểm chứng:* job CI chạy `dotnet ef migrations has-pending-model-changes` cho từng `DbContext` → phải trả "không có thay đổi"; script CI so sánh danh sách tệp migration của nhánh với `main`: tệp migration đã có trên `main` không bị sửa/xóa/đổi tên; test model EF — `GetSeedData()` của mọi entity type rỗng; test DT bảng 6.3 cho tên migration; job CI xuất artifact SQL khi thư mục `Migrations/` thay đổi.

**CSDL-22 (BẮT BUỘC) — Migration chỉ chạy qua pipeline bằng bundle, không tự chạy khi khởi động ở staging/production.**
- Development (Aspire) và test (Testcontainers): host Api áp dụng migration lúc khởi động (KTB-DL-05). Staging/production: **không bao giờ** gọi `Database.Migrate`/`MigrateAsync`/`EnsureCreated`.
- Staging/production: job `release.yml` sinh **một EF migration bundle cho mỗi `DbContext`** (`dotnet ef migrations bundle --self-contained`) đóng gói thành artifact phát hành. Quy trình triển khai (script trong `deploy/`) chạy các bundle **trước** khi khởi động phiên bản Api mới, bằng role migration (CSDL-26), theo thứ tự đăng ký module trong `Program.cs`. Bundle thất bại → dừng triển khai; phiên bản Api đang chạy tiếp tục chạy (an toàn nhờ CSDL-23).
- Host Api khi khởi động ở staging/production kiểm tra không còn migration chờ áp dụng (`GetPendingMigrationsAsync` trên từng `DbContext`); nếu còn: ghi log `Fatal` nêu `DbContext` và tên migration, `/health/ready` trả `503`, không nhận request nghiệp vụ. Role ứng dụng có quyền `SELECT` trên `__ef_migrations_history` của mọi schema cho kiểm tra này.
- Role ứng dụng không có quyền DDL (KTB-DL-06), nên kể cả khi mã vô tình gọi `Migrate()`, câu lệnh bị PostgreSQL từ chối.

*Kiểm chứng:* integration test với `ASPNETCORE_ENVIRONMENT=Production` trên DB trống: host không tạo bảng nào và `/health/ready` trả `503` (KTB-DL-05); test tìm kiếm chuỗi — `Migrate(`, `MigrateAsync(`, `EnsureCreated` chỉ xuất hiện trong nhánh mã có điều kiện môi trường `Development` hoặc trong project test; script CI đếm số bundle trong artifact `release.yml` = số `DbContext`; integration test chạy bundle bằng role migration trên Testcontainers rồi khởi động host bằng role ứng dụng → `/health/ready` trả `200`.

**CSDL-23 (BẮT BUỘC) — Migration không phá vỡ: mở rộng rồi thu hẹp (expand/contract).**
Định nghĩa: migration của phiên bản N là **không phá vỡ** khi phiên bản ứng dụng N-1 chạy đúng trên schema sau khi migration N đã áp dụng. Bắt buộc vì migration chạy trước khi Api N khởi động (CSDL-22), trong lúc Api N-1 vẫn phục vụ, và vì quay lui ứng dụng không quay lui schema.

| Thay đổi | Cách làm bắt buộc |
|---|---|
| Thêm bảng, thêm chỉ mục, thêm cột cho phép `NULL`, thêm cột `NOT NULL` có `DEFAULT` hằng | Một bước (không phá vỡ). Cột `NOT NULL` có `DEFAULT` hằng không ghi lại bảng từ PostgreSQL 11. |
| Thêm cột `NOT NULL` không có giá trị mặc định hợp lý | Phiên bản N: thêm cột cho phép `NULL`, mã mới ghi cột. Điền dữ liệu cũ (CSDL-24). Phiên bản N+1: `SET NOT NULL` (sau khi thêm check `NOT VALID` rồi `VALIDATE`, CSDL-24). |
| Đổi tên cột/bảng | Cấm `RenameColumn`/`RenameTable` trực tiếp. N: thêm cột/bảng mới, mã ghi cả hai, đọc cột cũ. Điền dữ liệu. N+1: mã đọc/ghi cột mới. N+2: xóa cột/bảng cũ. |
| Xóa cột/bảng | N: mã ngừng đọc/ghi (bỏ khỏi model EF; xóa thao tác `DropColumn`/`DropTable` khỏi migration EF vừa sinh, đổi cột thành cho phép `NULL` nếu đang `NOT NULL`). N+1: migration xóa cột/bảng. |
| Đổi kiểu cột | Chỉ một bước khi là nới rộng không ghi lại bảng: tăng `n` của `varchar(n)`, `varchar(n)` → `text` ở cột được phép (CSDL-11). Mọi đổi kiểu khác (thu hẹp, đổi loại) làm như đổi tên: cột mới, ghi kép, điền dữ liệu, chuyển đọc, xóa cột cũ. |
| Siết ràng buộc (thêm check, FK, `NOT NULL`, unique) trên bảng có dữ liệu | Theo CSDL-24 (`NOT VALID` + `VALIDATE`, `CONCURRENTLY`). Mã N-1 không được ghi giá trị vi phạm ràng buộc mới. |
| Đổi tên thành viên enum (lưu `text`, DT-NET-05) | N: check constraint chấp nhận cả tên cũ và mới, mã ghi tên mới, đọc cả hai. Điền dữ liệu. N+1: check chỉ còn tên mới. |

- "Phiên bản" là một bản phát hành triển khai lên production (tag SemVer, DT-TK-02); hai bước của một cặp expand/contract không được nằm trong cùng bản phát hành.
- Migration của bước thu hẹp (xóa, đổi tên, thu hẹp kiểu, `SET NOT NULL`) ghi trong mô tả PR bản phát hành đã chứa bước mở rộng tương ứng.

❌ Một migration vừa `RenameColumn("ten", "vai_tro", newName: "ten_hien_thi")` vừa sửa mã đọc `TenHienThi`; ❌ `DropColumn` trong cùng PR với việc bỏ thuộc tính khỏi entity.
*Kiểm chứng:* test kiến trúc đọc `UpOperations` của mọi migration (qua `IMigrationsAssembly`): migration chứa `RenameColumnOperation`, `RenameTableOperation`, `DropColumnOperation`, `DropTableOperation`, `AlterColumnOperation` làm cột từ `NULL` sang `NOT NULL` hoặc đổi `ColumnType` (trừ tăng `n` của `varchar`), `AddColumnOperation` có `IsNullable == false` mà không có `DefaultValue`/`DefaultValueSql` trên bảng đã tồn tại trong migration trước → test đỏ, trừ khi tên migration nằm trong danh sách "migration thu hẹp đã duyệt" khai báo thành hằng trong test (mỗi dòng ghi bản phát hành chứa bước mở rộng); job CI "tương thích ngược" (chạy khi PR có migration mới): áp dụng migration của PR lên DB, rồi chạy bộ integration test của commit `main` hiện tại trên DB đó → phải xanh.

**CSDL-24 (BẮT BUỘC) — Migration an toàn khi chạy trên dữ liệu thật.**
- Bundle chạy với chuỗi kết nối có `Options=-c lock_timeout=5000`: câu lệnh DDL chờ khóa quá 5 giây thì thất bại (thay vì chặn toàn bộ request đang đọc/ghi bảng đó); quy trình triển khai chạy lại bundle tối đa 3 lần rồi dừng.
- Tạo chỉ mục trên bảng tăng trưởng (CSDL-12) đã có dữ liệu: `CREATE INDEX CONCURRENTLY` qua `migrationBuilder.Sql(…, suppressTransaction: true)`, mỗi chỉ mục một migration riêng (một migration có `suppressTransaction` không chứa thao tác khác).
- Thêm FK hoặc check trên bảng có dữ liệu: migration 1 `ADD CONSTRAINT … NOT VALID`; migration 2 `VALIDATE CONSTRAINT` (không khóa ghi). `SET NOT NULL` trên bảng có dữ liệu: thêm check `<cot> IS NOT NULL` `NOT VALID`, `VALIDATE`, rồi `SET NOT NULL` (PostgreSQL dùng check đã xác thực để bỏ quét bảng), rồi xóa check.
- Điền dữ liệu (backfill) trong migration chỉ được khi bảng không thuộc danh sách tăng trưởng hoặc số dòng cập nhật ≤ 10 000; lớn hơn thì điền bằng tác vụ nền của module chạy theo lô 1 000 dòng/giao dịch, và bước thu hẹp tương ứng chỉ triển khai sau khi tác vụ báo xong.
- Migration không `UPDATE`/`DELETE` dữ liệu của hai bảng nhật ký và không thay đổi cấu trúc của chúng ngoài cách ADR-0020 cho phép (`nhat-ky.md` NK-18).

*Kiểm chứng:* test kiến trúc đọc `UpOperations`: `CreateIndexOperation` trên bảng tăng trưởng mà bảng đó được tạo ở migration trước → test đỏ (phải dùng `Sql` với `CONCURRENTLY`); `SqlOperation` có `SuppressTransaction == true` là thao tác duy nhất của migration; `AddForeignKeyOperation`/`AddCheckConstraintOperation` trên bảng đã tồn tại → test đỏ (phải dùng `NOT VALID`); script triển khai trong `deploy/` có `lock_timeout` trong chuỗi kết nối của bundle (test tìm kiếm chuỗi); review thủ công tệp SQL artifact (CSDL-21): đạt khi không có `UPDATE` không giới hạn trên bảng tăng trưởng.

## 9. Dữ liệu khởi tạo

**CSDL-25 (BẮT BUỘC) — Seed dữ liệu theo bốn loại, chạy lặp lại an toàn.**

| Loại | Ví dụ | Thời điểm, cơ chế | Quy tắc ghi |
|---|---|---|---|
| 1. Dữ liệu khai báo trong mã | Quyền hạn, nhóm quyền hạn (`DongBo`), mục menu khai báo trong mã, tác vụ và lịch chạy mặc định | Mỗi lần host Api khởi động, sau kiểm tra migration (CSDL-22) | Đưa DB về đúng trạng thái khai báo: thêm dòng thiếu, cập nhật thuộc tính do mã quy định; xử lý dòng mã đã bỏ theo gói việc của module sở hữu (`GD3-PHANQUYEN-01`) |
| 2. Dữ liệu khởi tạo mặc định | Vai trò hệ thống `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien`; chính sách mật khẩu mặc định; tham số hệ thống với giá trị mặc định; danh mục `LoaiDonVi`, `ChucVu`; mẫu thông báo `vi`/`en`; ứng dụng client BFF từ cấu hình triển khai | Mỗi lần host Api khởi động | **Chỉ thêm khi chưa có** (tra theo mã); không bao giờ ghi đè giá trị quản trị viên đã sửa; không khôi phục bản ghi quản trị viên đã xóa mềm |
| 3. Tài khoản quản trị đầu tiên | Tài khoản đầu tiên giữ vai trò quản trị | Theo `GD3-KHOITAO-01` | Không có mật khẩu cố định trong mã, cấu hình mặc định, migration hay seed; không có tài khoản mặc định dạng `admin`/`admin` |
| 4. Dữ liệu mẫu cho phát triển | Đơn vị, người dùng giả lập (Bogus) | Chỉ khi môi trường là `Development` | Không chạy ở môi trường khác; không dùng dữ liệu thật |

- Seeder là lớp `<TenModule>Seeder` trong `M.Infrastructure` (hậu tố `Seeder` thuộc danh sách trắng), dùng `DbContext` của module, chạy với chủ thể `LoaiChuThe.HeThong` để cột kiểm toán và nhật ký kiểm toán ghi đúng (thay đổi do seed tạo ra **có** bản ghi nhật ký kiểm toán như mọi thay đổi khác).
- Nhiều bản sao Api khởi động đồng thời: mỗi seeder chạy trong giao dịch giữ `pg_advisory_xact_lock` với khóa cố định riêng của seeder, nên chỉ một bản sao seed tại một thời điểm; bản sao sau thấy dữ liệu đã có và không làm gì.
- Seeder dùng role ứng dụng (chỉ DML), không cần quyền DDL. Seeder thất bại → host ghi log `Fatal` và dừng (không chạy với dữ liệu khởi tạo thiếu).
- Không seed trong migration (`HasData`, `INSERT` trong `migrationBuilder.Sql`), trừ dữ liệu kỹ thuật bắt buộc để chính migration đúng (không có trường hợp nào trong base).

*Kiểm chứng:* integration test: khởi động host hai lần liên tiếp trên cùng DB → số dòng các bảng seed không đổi ở lần hai; sửa giá trị một tham số hệ thống rồi khởi động lại → giá trị đã sửa được giữ; khởi động 3 host song song trên DB trống → không lỗi unique, mỗi bản ghi seed có đúng một dòng; với `ASPNETCORE_ENVIRONMENT=Production` không có dữ liệu loại 4; test tìm kiếm chuỗi — không có mật khẩu literal trong lớp `*Seeder`, `appsettings*.json`, `deploy/`.

## 10. Tài khoản DB, kết nối, giao dịch

**CSDL-26 (BẮT BUỘC) — Bốn role tối thiểu quyền.** Tên role chờ bổ sung từ điển (mục 13 dòng 2); tài liệu gọi theo chức năng.

| Role | Đăng nhập | Quyền | Dùng bởi |
|---|---|---|---|
| Role sở hữu | `NOLOGIN` | Sở hữu mọi schema module và mọi đối tượng trong đó | Không ai đăng nhập trực tiếp; role migration là thành viên để tạo đối tượng mang chủ sở hữu này |
| Role migration | `LOGIN` | Thành viên role sở hữu (`CREATE`, `ALTER`, `DROP` trên schema module); không `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `BYPASSRLS`, `REPLICATION` | Chỉ EF migration bundle trong quy trình triển khai (CSDL-22); mật khẩu chỉ có trong secret của pipeline/triển khai, không có trong cấu hình host Api |
| Role ứng dụng | `LOGIN` | `USAGE` trên schema module; `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên bảng của schema module; `USAGE`, `SELECT` trên sequence; riêng `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`: **chỉ** `SELECT`, `INSERT`; `SELECT` trên `__ef_migrations_history`; `EXECUTE` trên hàm của NhatKy; không `TRUNCATE`, `REFERENCES`, `TRIGGER`, không quyền DDL; không `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `BYPASSRLS`, `REPLICATION` | Host Api (chuỗi `ConnectionStrings__<maduan>-db`) |
| Role sao lưu | `LOGIN` | Thành viên `pg_read_all_data` (chỉ đọc) | Script sao lưu (CSDL-28) |

- Quyền của role ứng dụng trên bảng tạo sau này được cấp tự động bằng `ALTER DEFAULT PRIVILEGES FOR ROLE <role sở hữu> IN SCHEMA <schema> GRANT …` trong script khởi tạo, cho từng schema module; migration của NhatKy thu hồi `UPDATE`, `DELETE` của role ứng dụng trên hai bảng nhật ký ngay sau khi tạo chúng.
- Tham số theo role ứng dụng (đặt bằng `ALTER ROLE … SET`): `statement_timeout = '30s'` (khớp thời gian xử lý tối đa của API-18; tác vụ nền cần lâu hơn đặt `SET LOCAL statement_timeout` trong giao dịch của chính nó), `idle_in_transaction_session_timeout = '60s'`, `lock_timeout = '10s'`.
- Xác thực bằng `scram-sha-256`; mật khẩu role ngẫu nhiên ≥ 32 ký tự do đơn vị triển khai tạo, truyền qua secret (DT-TK-04). Host Api và BFF không bao giờ dùng role `postgres` hay role có `SUPERUSER`. BFF không có chuỗi kết nối DB.
- Script tạo role và cấp quyền nằm trong `deploy/postgres/`, chạy lại được không lỗi (kiểm tra tồn tại trước khi tạo).

*Kiểm chứng:* integration test (Testcontainers) chạy script trong `deploy/postgres/`, migration bằng role migration, host bằng role ứng dụng: `ALTER TABLE` bất kỳ thất bại; `UPDATE`, `DELETE`, `TRUNCATE` trên hai bảng nhật ký thất bại; `CREATE TABLE` trong mọi schema thất bại; tạo bảng mới bằng role migration rồi `INSERT` bằng role ứng dụng thành công (default privileges); `SHOW statement_timeout` qua kết nối ứng dụng = `30s`; truy vấn `pg_roles` — role ứng dụng và role migration có `rolsuper`, `rolcreatedb`, `rolcreaterole`, `rolbypassrls`, `rolreplication` đều `false`; role sao lưu `INSERT` bất kỳ thất bại.

**CSDL-27 (BẮT BUỘC) — Kết nối và giao dịch.**
- Chuỗi kết nối chỉ đến từ biến môi trường/secret (`ConnectionStrings__<maduan>-db`); không nằm trong `appsettings.json` được commit (trừ `appsettings.Development.json` trỏ tới tài nguyên Aspire không có mật khẩu thật).
- Ngoài `Development`: `Include Error Detail=false` (Npgsql đưa giá trị dòng dữ liệu vào thông điệp exception khi bật), không gọi `EnableSensitiveDataLogging()`, `EnableDetailedErrors()`; Npgsql không ghi giá trị tham số vào log (`parameterLoggingEnabled = false`).
- TLS tới PostgreSQL: chuỗi kết nối production mặc định `SSL Mode=VerifyFull` với chứng thư do đơn vị triển khai cấp; chỉ được hạ khi PostgreSQL chạy cùng máy chủ với Api trên mạng Docker nội bộ không định tuyến ra ngoài — quyết định này do đơn vị triển khai ghi vào ma trận cấp độ 3 (ADR-0001 QĐ 5).
- `Command Timeout=30` (giây) khớp `statement_timeout`; pool kết nối giới hạn bằng `Maximum Pool Size` cấu hình theo số bản sao Api sao cho tổng ≤ `max_connections` của máy chủ trừ 10 kết nối dự phòng cho quản trị.
- Mức cô lập mặc định `READ COMMITTED`. Mức khác chỉ dùng khi gói việc nêu lý do. Giao dịch chèn vào hai bảng nhật ký phải là `READ COMMITTED` (`nhat-ky.md` NK-15 dựa vào ảnh chụp mới cho mỗi câu lệnh).
- Không gọi I/O ra ngoài (HTTP, SMTP, S3, ClamAV, Redis) khi đang mở giao dịch DB; kết quả gọi ngoài được đưa vào DB ở giao dịch sau, hoặc việc gọi ngoài được giao cho handler integration event/tác vụ nền.
- Không bật `EnableRetryOnFailure` của EF: mỗi command lưu một lần (KTB-SLICE-04) với giao dịch tường minh ở idempotency/outbox, cơ chế thử lại tự động của EF xung đột với giao dịch do người dùng mở; lỗi kết nối tạm thời trả `500` và client thử lại an toàn nhờ `Idempotency-Key` (API-13).

*Kiểm chứng:* test đọc `appsettings*.json` của mọi host: không khóa `ConnectionStrings` nào có `Password=` khác rỗng trừ `appsettings.Development.json`; integration test ở môi trường `Production`: gây vi phạm unique index, log đã chụp không chứa giá trị cột đã chèn; test tìm kiếm chuỗi — `EnableSensitiveDataLogging`, `EnableDetailedErrors`, `EnableRetryOnFailure` chỉ xuất hiện trong nhánh `Development` hoặc project test; test cấu hình compose `deploy/compose.production.yaml`: chuỗi kết nối mẫu có `SSL Mode=VerifyFull`; review thủ công: không handler/dịch vụ nào gọi `HttpClient`, `ISmsSender`, SMTP, S3 giữa `BeginTransactionAsync` và `CommitAsync`.

## 11. Sao lưu, khôi phục và môi trường khác production

**CSDL-28 (BẮT BUỘC) — Sao lưu và kiểm thử khôi phục sao lưu.** Base cung cấp script, job CI kiểm thử và tài liệu (`GD5-SAOLUU-01`); đơn vị triển khai vận hành (`SaoLuu`, `KhoiPhucSaoLuu` thuộc `HaTang`).
1. **Nội dung một bộ sao lưu** (đủ cả năm, thiếu một là bộ sao lưu không hợp lệ): (a) cơ sở dữ liệu: `pg_dump --format=custom` toàn bộ cơ sở dữ liệu bằng role sao lưu; (b) định nghĩa role: `pg_dumpall --globals-only --no-role-passwords`; (c) kho đối tượng MinIO/S3 (`mc mirror`); (d) khóa và chứng thư nằm ngoài DB: chứng thư bảo vệ khóa Data Protection, khóa của `FieldEncryption` nếu nằm ngoài DB, chứng thư ký/mã hóa token OpenIddict; (e) cấu hình triển khai không chứa bí mật (tệp compose, biến môi trường không bí mật).
2. **Thứ tự:** sao lưu cơ sở dữ liệu trước, kho đối tượng sau (đối tượng mới hơn bản sao DB không gây lỗi; đối tượng thiếu thì có). Tác vụ dọn tệp (`GD3-TEPTIN-02`) chỉ xóa đối tượng S3 sau khi dòng `tep` tương ứng đã bị xóa vật lý ít nhất 24 giờ, để một lần sao lưu đang chạy không mất đối tượng mà bản sao DB còn tham chiếu.
3. **Bảo vệ:** bản sao lưu chứa dữ liệu cá nhân nên được mã hóa ngay khi tạo bằng công cụ giấy phép mở (công cụ chọn ở `GD5-SAOLUU-01`), khóa mã hóa bản sao lưu lưu tách khỏi nơi chứa bản sao lưu; mục (d) lưu ở nơi tách biệt với mục (a) — có bản sao DB mà không có khóa thì không đọc được cột mã hóa trường, có cả hai cùng chỗ thì mất ý nghĩa mã hóa trường.
4. **Kiểm thử khôi phục tự động:** job CI hằng tuần và chạy thủ công được: dựng hệ thống, tạo dữ liệu mẫu, sao lưu, xóa sạch, khôi phục vào môi trường trống, rồi kiểm tra: đăng nhập được; số dòng từng bảng của mọi schema khớp trước sao lưu; mọi dòng `tep` có `trang_thai_quet = 'AnToan'` tải xuống được và `Hash` khớp; giải mã được mọi cột mã hóa trường; `KiemTraToanVen` hai bảng nhật ký đạt (`nhat-ky.md` NK-16); `/health/ready` trả `200` khi host chạy bằng role ứng dụng trên DB đã khôi phục (quyền được khôi phục đúng). Kết quả một lần chạy xanh được lưu làm bằng chứng cho ma trận cấp độ 3.
5. **Phần đơn vị triển khai quyết định và ghi vào ma trận cấp độ 3:** tần suất sao lưu, mục tiêu RPO/RTO, thời gian giữ bản sao lưu, nơi lưu ngoài máy chủ, sao lưu liên tục WAL để khôi phục tới thời điểm (khuyến nghị cho production), kiểm thử khôi phục định kỳ trên dữ liệu thật trong môi trường cô lập (tối thiểu mỗi quý — khuyến nghị của base).

*Kiểm chứng:* job CI sao lưu/khôi phục (`GD5-SAOLUU-01`) xanh với đủ các kiểm tra ở mục 4; script sao lưu từ chối chạy khi thiếu khóa mã hóa bản sao lưu (test script); review thủ công tài liệu vận hành: có đủ năm mục của mục 1 và các mục do đơn vị triển khai quyết định ở mục 5.

**CSDL-29 (BẮT BUỘC) — Không dùng dữ liệu production ở môi trường khác.** Dữ liệu ở Development, test, CI, staging là dữ liệu giả lập (Bogus) hoặc dữ liệu do người kiểm thử nhập; không sao chép cơ sở dữ liệu, bản sao lưu hay tệp của production sang môi trường khác. Ngoại lệ duy nhất: kiểm thử khôi phục sao lưu của đơn vị triển khai trên môi trường cô lập có cùng mức bảo vệ production (CSDL-28 mục 5), xóa ngay sau khi kiểm thử.
*Kiểm chứng:* review thủ công tài liệu vận hành và script trong `deploy/`: không có script nào khôi phục bản sao lưu production vào cấu hình `staging`/`Development`; test dữ liệu mẫu chỉ dùng Bogus với seed cố định.

### Phần thuộc đơn vị triển khai (đối chiếu ma trận cấp độ 3)

Base không thực hiện, nhưng tài liệu vận hành của base nêu yêu cầu: mã hóa đĩa của máy chủ PostgreSQL và kho đối tượng; vá lỗi PostgreSQL; cách ly mạng (cổng 5432 không mở ra ngoài mạng nội bộ); cấu hình `pg_hba.conf` chỉ cho phép `scram-sha-256` từ địa chỉ của Api, script sao lưu và máy quản trị; ghi log máy chủ PostgreSQL (`log_connections`, `log_disconnections`, `log_statement = 'ddl'`) đẩy ra hệ thống thu thập log; giám sát dung lượng và sao lưu; chứng thư TLS cho PostgreSQL (CSDL-27).

## 12. Kiểm chứng tự động (dựng ở giai đoạn 2)

| Quy tắc | Công cụ | Vị trí |
|---|---|---|
| Schema, `public`, extension, phiên bản (CSDL-01) | Integration test đọc `pg_catalog` sau migration; test so sánh tag image | `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| Tên, kiểu dữ liệu, khóa chính, FK, cột kiểm toán, xóa mềm, concurrency, thời điểm, ràng buộc, độ dài (CSDL-02..11) | Test duyệt `IModel` của mọi `DbContext`; BannedApiAnalyzers `RS0030` (`Guid.NewGuid`, `Guid.CreateVersion7()`); integration test hành vi | `BaseAuth.ArchitectureTests`, `src/backend/BannedSymbols.txt`, `BaseAuth.Api.IntegrationTests` |
| Chỉ mục (CSDL-12) | Integration test `pg_catalog`; test `EXPLAIN` trên bảng tăng trưởng | `BaseAuth.Api.IntegrationTests` |
| SQL tham số hóa, định danh động, `ILIKE` (CSDL-13..15) | BannedApiAnalyzers `RS0030`; test Roslyn trên migration; test tìm kiếm chuỗi; unit test hàm thoát | `src/backend/BannedSymbols.txt`, `BaseAuth.ArchitectureTests`, `BaseAuth.BuildingBlocks.Application.UnitTests` |
| Dữ liệu cá nhân, mã hóa trường, bí mật (CSDL-16..18) | Test reflection danh mục; integration test đọc cột trực tiếp; test giá trị canh gác quét mọi bảng | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| JSON, bảng kỹ thuật (CSDL-19, 20) | Test model EF; integration test outbox/idempotency | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| Migration (CSDL-21..24) | `dotnet ef migrations has-pending-model-changes`; test đọc `UpOperations`; job CI tương thích ngược; script so sánh migration với `main`; artifact SQL | `.github/workflows/ci-backend.yml`, `BaseAuth.ArchitectureTests` |
| Seed (CSDL-25) | Integration test khởi động lặp và song song | `BaseAuth.Api.IntegrationTests` |
| Role, kết nối, giao dịch (CSDL-26, 27) | Integration test chạy script `deploy/postgres/` trên Testcontainers; test đọc cấu hình; test tìm kiếm chuỗi | `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| Sao lưu, khôi phục (CSDL-28, 29) | Job CI sao lưu/khôi phục hằng tuần | `.github/workflows/` (tên tệp chốt ở `GD5-SAOLUU-01`) |

Các tiêu chí thủ công (CSDL-12 chú thích slice của chỉ mục, CSDL-16 cột mới chứa dữ liệu cá nhân, CSDL-23 bản phát hành của bước mở rộng, CSDL-24 đọc artifact SQL, CSDL-27 I/O trong giao dịch, CSDL-28 tài liệu vận hành, CSDL-29) nằm trong checklist review của PR có thay đổi thư mục `Persistence/`, `Migrations/` hoặc `deploy/postgres/`.

## 13. Phụ thuộc vào bổ sung từ điển

Tài liệu này không tự đặt các tên dưới đây. Agent quản lý chuyển cho chủ từ điển xử lý theo từ điển mục 6 trước khi gói việc tương ứng bắt đầu.

| # | Cần bổ sung | Dùng ở | Gói việc bị chặn |
|---|---|---|---|
| 1 | Tên hằng UUID cố định của chủ thể `LoaiChuThe.HeThong` trong `BaseAuth.BuildingBlocks.Domain` | CSDL-06, CSDL-25 | `GD2-BB-01` |
| 2 | Tên bốn role PostgreSQL (sở hữu, migration, ứng dụng, sao lưu). Đề xuất: `<maduan>_so_huu`, `<maduan>_migration`, `<maduan>_ung_dung`, `<maduan>_sao_luu` — cần dòng từ điển cho "sở hữu" và cụm `UngDung` đứng riêng hiện bị cấm (từ điển mục 8) nên phải chọn từ khác hoặc thêm ngoại lệ | CSDL-26 | `GD2-TK-01` |
| 3 | Tên bảng và cột outbox, inbox, idempotency (trùng `kien-truc-backend.md` mục 16 dòng 1, 2) | CSDL-20 | `GD2-BB-03` |
| 4 | Dòng từ điển cho cột user agent (`user_agent`) của `dinh_danh.thiet_bi` và hai bảng nhật ký (`UserAgent` hiện chỉ có trong danh sách trắng, chưa có dòng khái niệm/cột) | CSDL-11, CSDL-16 | `GD3-DINHDANH-07`, `GD3-NHATKY-01` |
| 5 | Tên hàm thoát ký tự `LIKE` dùng chung và tên thuộc tính đánh dấu dữ liệu cá nhân của Building Blocks (khái niệm `DuLieuCaNhan` thuộc module `ToChuc` theo từ điển, trong khi KTB-BB-03 cấm kiểu Building Blocks mang khái niệm của module) | CSDL-15, CSDL-16 | `GD2-BB-04`, `GD2-BB-05` |

## 14. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: schema, kiểu dữ liệu, khóa chính UUID v7, cột kiểm toán, xóa mềm, `xmin`, `timestamptz`, ràng buộc, chỉ mục, SQL tham số hóa, dữ liệu cá nhân và mã hóa trường, bảng kỹ thuật, migration expand/contract chạy bằng bundle, seed, role tối thiểu quyền, kết nối, sao lưu và kiểm thử khôi phục | Chờ chủ dự án duyệt |
