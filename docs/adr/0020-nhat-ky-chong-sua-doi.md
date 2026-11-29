# ADR-0020: Nhật ký chống sửa đổi bằng quyền chỉ-thêm, trigger chặn sửa/xóa, số thứ tự liên tục, chuỗi băm SHA-256 và neo đầu chuỗi ra ngoài cơ sở dữ liệu

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0001, ADR-0004 (QĐ 5), ADR-0010, ADR-0011, ADR-0018, ADR-0021; `kien-truc-backend.md` KTB-DL-04, KTB-DL-06, KTB-GT-02, KTB-GT-08; `csdl.md` CSDL-03, CSDL-06, CSDL-19, CSDL-26, CSDL-28; `tu-dien-thuat-ngu.md` mục 3.5; `lo-trinh.md` GD3-NHATKY-01, GD3-NHATKY-02; quy tắc module NhatKy (`nhat-ky.md`); câu hỏi mở CH-05 |

## Bối cảnh

- Quyết định đã chốt: module `NhatKy` — nhật ký an ninh và kiểm toán, **chống sửa đổi**; đáp ứng cấp độ 3 phần ứng dụng.
- Yêu cầu nguồn: ghi nhật ký truy cập, đăng nhập quản trị, lỗi, thay đổi cấu hình (`CD3-UD-12`); lưu tối thiểu 03 tháng, quản lý tập trung (`CD3-UD-13`, `CD3-UD-14`); lưu trữ dữ liệu quan trọng kèm mã kiểm tra tính nguyên vẹn (`CD3-DL-01`); ASVS 5.0 V16 (Security Logging and Error Handling) yêu cầu nhật ký được bảo vệ khỏi sửa đổi trái phép.
- Hai bảng: `nhat_ky.nhat_ky_kiem_toan` (`NhatKyKiemToan`), `nhat_ky.nhat_ky_an_ninh` (`NhatKyAnNinh`); từ điển đã có `SoThuTu`, `BanGhiTruocHash`, `ChongSuaDoi`, `KiemTraToanVen`, `LoaiSuKien.KiemTraToanVenThatBai`; cột `Hash` theo CSDL-03.
- **Mô hình đe dọa** — ai có thể làm gì và biện pháp nào phát hiện/ngăn:

| Tác nhân | Khả năng | Phải đạt |
|---|---|---|
| Lỗi hoặc mã độc trong host Api (dùng tài khoản DB runtime) | `SELECT`, `INSERT` trên bảng nhật ký | Không sửa/xóa được bản ghi đã ghi |
| Người có role migration (thành viên role sở hữu, `csdl.md` CSDL-26) | DDL, tắt/xóa trigger, sửa dữ liệu | Mọi sửa/xóa bị phát hiện khi kiểm tra toàn vẹn |
| Quản trị viên DB có quyền superuser | Mọi thao tác, kể cả tính lại toàn bộ chuỗi băm sau khi sửa | Sửa đổi bị phát hiện khi so với điểm neo nằm ngoài DB |
| Người khôi phục DB từ bản sao lưu cũ | Làm mất phần đuôi nhật ký | Phát hiện khi so với điểm neo mới hơn |

- Ràng buộc: tài khoản runtime chỉ `SELECT`, `INSERT` trên hai bảng (KTB-DL-06, ADR-0004 QĐ 5); trigger tạo bằng `migrationBuilder.Sql` trong migration của NhatKy (KTB-DL-04); module khác không ghi trực tiếp vào schema `nhat_ky` (KTB-GT-02); có thể chạy nhiều bản sao Api (ADR-0018 QĐ 9).

## Các phương án

### Phương án A — Chỉ quyền chỉ-thêm và trigger chặn `UPDATE`/`DELETE`/`TRUNCATE`
- Ưu: đơn giản, không tốn chi phí ghi; chặn được tác nhân dùng tài khoản runtime.
- Nhược: không phát hiện được sửa đổi của người có quyền chủ sở hữu bảng hoặc superuser (tắt trigger, sửa, bật lại); không phát hiện mất bản ghi; không đáp ứng "mã kiểm tra tính nguyên vẹn" của `CD3-DL-01`.

### Phương án B — A + `SoThuTu` liên tục + chuỗi băm SHA-256 + neo đầu chuỗi ra ngoài DB + kiểm tra toàn vẹn định kỳ (chọn)
- Ưu: phát hiện sửa nội dung (băm không khớp), xóa (khoảng trống `SoThuTu`), chèn giữa (liên kết `BanGhiTruocHash` gãy), cắt đuôi và tính lại toàn bộ chuỗi (so với điểm neo); ai có bản xuất nhật ký và điểm neo đều tự kiểm được bằng SHA-256 công khai, không cần khóa bí mật.
- Nhược: ghi nhật ký phải tuần tự hóa trong từng bảng (giới hạn thông lượng ghi); điểm neo chỉ có giá trị khi được lưu ở nơi người sửa DB không sửa được — phụ thuộc hệ thống quản lý nhật ký tập trung của đơn vị hoặc kiểm toán viên giữ bản xuất.

### Phương án C — Như B nhưng dùng HMAC-SHA256 với khóa bí mật nằm ngoài DB thay cho SHA-256
- Ưu: người chỉ có quyền DB không tính lại được chuỗi, kể cả khi không có điểm neo.
- Nhược: người có quyền host Api (đọc được khóa) vẫn tính lại được; cần quản lý và xoay vòng thêm một khóa (ADR quản lý khóa chưa có — `tien-do.md` mục 1.3.4); xoay khóa đòi lưu mã khóa theo bản ghi; kiểm toán viên không tự kiểm được bản xuất nếu không được trao khóa; mất khóa là mất khả năng kiểm toàn bộ lịch sử.

### Phương án D — Ghi nhật ký vào hệ thống ngoài chuyên dụng chỉ-ghi làm nguồn chính (cơ sở dữ liệu sổ cái bất biến, kho đối tượng có khóa đối tượng chế độ tuân thủ, SIEM)
- Ưu: bất biến được bảo đảm bởi hệ thống chuyên dụng, tách hẳn quyền với DB ứng dụng.
- Nhược: thêm một dịch vụ vào mọi bản cài đặt (ADR-0018) hoặc phụ thuộc hạ tầng của đơn vị; tra cứu, lọc, xuất nhật ký trong ứng dụng (`GD3-NHATKY-02`) phải làm trên hệ thống ngoài; ghi nhật ký không còn nằm trong giao dịch/outbox của ứng dụng (ADR-0010) nên có thể mất sự kiện khi hệ thống ngoài không sẵn sàng.

## Đánh giá

| Tiêu chí | A — Chỉ quyền + trigger | B — Chuỗi SHA-256 + neo | C — Chuỗi HMAC | D — Hệ thống ngoài |
|---|---|---|---|---|
| 1. Đúng | Không đạt `CD3-DL-01` | Đạt | Đạt | Đạt |
| 2. An toàn | Kém trước chủ sở hữu bảng/superuser | Tốt: phát hiện mọi loại sửa đổi khi điểm neo nằm ngoài DB | Tốt trước người chỉ có quyền DB; như B trước người có quyền host | Tốt về bất biến; trung bình về mất sự kiện |
| 3. Nhất quán | Tốt | Tốt: dùng đúng thuật ngữ từ điển mục 3.5, outbox ADR-0010 | Cần thuật ngữ mới (mã khóa), phụ thuộc ADR chưa có | Lệch ADR-0010, ADR-0018 (thêm dịch vụ) |
| 4. Kiểm chứng được | Tốt | Tốt: integration test sửa bằng superuser, xóa, chèn, cắt đuôi | Tốt | Trung bình: cần hệ thống ngoài trong test |
| 5. Bảo trì được | Tốt | Tốt: thuật toán công khai, không khóa | Trung bình: vòng đời khóa | Kém: thêm dịch vụ cho mọi đơn vị |
| 6. Hiệu năng đủ dùng | Tốt | Đủ: ghi tuần tự theo lô | Đủ | Phụ thuộc hệ thống ngoài |
| 7. Công sức | Thấp | Trung bình | Cao | Cao |

## Quyết định

Chọn **phương án B**. B thắng A ở tiêu chí 1, 2; thắng C ở tiêu chí 3, 5 (C chỉ hơn B khi không có điểm neo ngoài DB — rủi ro này được xử lý ở QĐ 8 và ghi vào ma trận); thắng D ở tiêu chí 3, 4, 5.

1. **Mỗi bảng một chuỗi**: `NhatKyKiemToan` và `NhatKyAnNinh` mỗi bảng có chuỗi `SoThuTu` và chuỗi băm riêng.
2. **Chỉ-thêm ở mức quyền**: role ứng dụng (tài khoản runtime) chỉ có `SELECT`, `INSERT` trên hai bảng (KTB-DL-06, `csdl.md` CSDL-26); chủ sở hữu bảng là role sở hữu `NOLOGIN`, role migration là thành viên của nó.
3. **Trigger chặn**: trigger mức hàng `BEFORE UPDATE OR DELETE` và trigger mức câu lệnh `BEFORE TRUNCATE` trên hai bảng luôn ném lỗi, áp dụng cho mọi tài khoản kể cả chủ sở hữu. Trigger được tạo trong migration của NhatKy (KTB-DL-04).
4. **`SoThuTu` liên tục không khoảng trống**: kiểu `bigint`, bản ghi đầu tiên là `1`, mỗi bản ghi mới bằng `SoThuTu` của bản ghi cuối cộng 1; có unique index. **Không** dùng sequence/identity của PostgreSQL, vì giao dịch bị hủy để lại khoảng trống trong sequence, làm mất ý nghĩa "khoảng trống = bản ghi bị xóa".
5. **Chuỗi băm**: `Hash` = SHA-256 (hex chữ thường, CSDL-03) của dạng chuẩn hóa bản ghi gồm mọi cột nội dung, `SoThuTu` và `BanGhiTruocHash`. `BanGhiTruocHash` = `Hash` của bản ghi có `SoThuTu` liền trước; bản ghi `SoThuTu = 1` có `BanGhiTruocHash` là 64 chữ số `0`. Dạng chuẩn hóa (thứ tự trường, cách mã hóa giá trị rỗng, thời điểm, JSON) được đặc tả trong quy tắc module NhatKy và **có số phiên bản định dạng lưu trong từng bản ghi**, để thêm cột vào bảng nhật ký ở phiên bản base sau không làm bản ghi cũ mất khả năng kiểm (tên cột chờ từ điển — câu hỏi mở của gói ADR).
6. **Ghi tuần tự, theo lô**: chỉ `BaseAuth.Modules.NhatKy.Infrastructure` ghi hai bảng. Mỗi giao dịch ghi lấy khóa tư vấn mức giao dịch (`pg_advisory_xact_lock`) với hằng số riêng của từng bảng, đọc bản ghi cuối, tính `SoThuTu`/`BanGhiTruocHash`/`Hash` cho cả lô theo thứ tự, chèn và commit (khóa nhả khi commit). Nhiều bản sao Api ghi đồng thời không làm chuỗi rẽ nhánh.
7. **DB tự kiểm liên kết khi chèn**: trigger `BEFORE INSERT` từ chối bản ghi có `SoThuTu` khác bản ghi cuối cộng 1 hoặc `BanGhiTruocHash` khác `Hash` của bản ghi cuối. Trigger không tính lại `Hash` (dạng chuẩn hóa thuộc mã ứng dụng); nó bảo đảm mã ghi sai hoặc một đường ghi bỏ qua QĐ 6 không thể làm gãy chuỗi.
8. **Neo đầu chuỗi ra ngoài DB**:
   - Tác vụ `KiemTraToanVenNhatKyJob` (`GD3-NHATKY-02` phạm vi 6) sau mỗi lần kiểm tra đạt ghi **điểm neo** của từng bảng (tên bảng, `SoThuTu` và `Hash` của bản ghi cuối đã kiểm, thời điểm) thành một sự kiện log có cấu trúc của ứng dụng, đi tới hệ thống quản lý nhật ký tập trung của đơn vị (`CD3-UD-13`).
   - Mỗi tệp xuất nhật ký (`XuatNhatKyKiemToan`, `XuatNhatKyAnNinh`) chứa điểm neo của bản ghi cuối trong tệp để kiểm toán viên lưu giữ.
   - Thao tác kiểm tra toàn vẹn nhận tùy chọn một điểm neo do kiểm toán viên cung cấp và báo lỗi khi bản ghi có `SoThuTu` đó không có `Hash` trùng điểm neo, hoặc không còn tồn tại.
9. **Kiểm tra toàn vẹn**: đọc theo thứ tự `SoThuTu` theo lô (không nạp toàn bảng vào bộ nhớ), tính lại `Hash`, kiểm liên tục `SoThuTu` và liên kết `BanGhiTruocHash`, trả số bản ghi đã kiểm và vị trí lỗi đầu tiên; thất bại ghi sự kiện an ninh `KiemTraToanVenThatBai` mức `NghiemTrong` và phát cảnh báo cho vai trò quản trị an ninh (`GD3-NHATKY-01` phạm vi 5).
10. **Đường vào nhật ký**: sự kiện gắn giao dịch nghiệp vụ đi qua outbox của module phát và inbox của NhatKy (ADR-0010) — không mất khi Api dừng giữa chừng, không ghi trùng khi giao lại; sự kiện không gắn giao dịch (ví dụ `TuChoiTruyCap`) đi qua port ghi sự kiện an ninh (KTB-GT-08).
11. **Nội dung tối thiểu hóa**: bản ghi chỉ chứa Id chủ thể (không tên, email — CSDL-06), `GiaTriCu`/`GiaTriMoi` đã che dữ liệu nhạy cảm; không bao giờ chứa mật khẩu, token, secret, API key. Do nhật ký không sửa được, dữ liệu cá nhân lọt vào nhật ký không xóa được — kiểm soát ở đầu vào, không ở sau.
12. **Hết hạn giữ lại**: base không xóa nhật ký. Cách xử lý bản ghi quá `SoNgayGiuLai` theo kết luận CH-05; mọi phương án được chọn phải giữ khả năng kiểm phần còn lại bằng điểm neo của QĐ 8.

## Hệ quả

### Tích cực
- Phát hiện được sửa, xóa, chèn, cắt đuôi, kể cả bởi người có quyền cao nhất trên DB, khi điểm neo được lưu ngoài DB.
- Kiểm toán viên tự kiểm được tệp xuất bằng SHA-256 mà không cần khóa của hệ thống.
- Ghi nhật ký nằm trong cơ chế outbox/inbox sẵn có — không mất sự kiện.

### Tiêu cực
- Ghi vào mỗi bảng nhật ký bị tuần tự hóa; thông lượng ghi giới hạn bởi một giao dịch tại một thời điểm cho mỗi bảng.
- Dạng chuẩn hóa phải được giữ ổn định qua các phiên bản base (có số phiên bản định dạng).
- Cần thêm thuật ngữ cho số phiên bản định dạng và điểm neo trong từ điển.

### Rủi ro còn lại và biện pháp giảm thiểu
- Đơn vị không có hệ thống quản lý nhật ký tập trung → điểm neo log không được lưu ngoài DB: ma trận cấp độ 3 ghi `CD3-UD-13` là trách nhiệm đơn vị; tài liệu vận hành yêu cầu kiểm toán viên xuất nhật ký định kỳ và lưu tệp xuất (có điểm neo) ngoài máy chủ ứng dụng.
- Thông lượng ghi không đủ khi dự án sau có lượng thao tác lớn: ghi theo lô từ inbox; nghiệm thu `GD3-NHATKY-01` đo 1 000 sự kiện từ 4 luồng; nếu không đạt mục tiêu thông lượng do quy tắc module NhatKy đặt thì phải có ADR mới (ví dụ chia chuỗi theo phân đoạn thời gian).
- Khôi phục DB từ bản sao lưu làm mất phần đuôi nhật ký: quy trình khôi phục (`GD5-SAOLUU-01`) yêu cầu chạy kiểm tra toàn vẹn với điểm neo mới nhất sau khi khôi phục và ghi nhận khoảng bị mất.
- Đồng hồ không chính xác làm thời điểm trong nhật ký sai: thứ tự tin cậy là `SoThuTu`, không phải thời điểm; đồng bộ thời gian là trách nhiệm đơn vị.

### Việc phải làm thêm
- Quy tắc module NhatKy (`nhat-ky.md`): đặc tả dạng chuẩn hóa và số phiên bản định dạng, hằng khóa tư vấn, định dạng sự kiện log điểm neo.
- Sửa `lo-trinh.md` GD3-NHATKY-02: thêm điểm neo vào tệp xuất và tham số điểm neo của thao tác kiểm tra toàn vẹn (QĐ 8); GD3-NHATKY-01: thêm trigger `BEFORE INSERT` kiểm liên kết (QĐ 7).
- Bổ sung từ điển: số phiên bản định dạng chuẩn hóa, điểm neo (câu hỏi mở của gói ADR).

### Dòng ma trận tuân thủ bị ảnh hưởng
- `CD3-UD-12` (nội dung nhật ký), `CD3-UD-13` (quản lý tập trung — điểm neo đi tới hệ thống của đơn vị), `CD3-UD-14` (thời gian lưu — QĐ 12), `CD3-DL-01` (mã kiểm tra tính nguyên vẹn — QĐ 5, 9).
- ASVS 5.0 V16 (Security Logging and Error Handling): bảo vệ nhật ký khỏi sửa đổi, không ghi dữ liệu nhạy cảm vào nhật ký.

## Kiểm chứng

- Tự động (integration test, Testcontainers): `UPDATE`, `DELETE`, `TRUNCATE` bằng role ứng dụng và bằng role migration đều bị từ chối.
- Tự động: 1 000 sự kiện ghi đồng thời từ 4 luồng (mô phỏng nhiều bản sao) → `SoThuTu` từ 1 đến 1 000 không khoảng trống, chuỗi băm hợp lệ (`GD3-NHATKY-01` nghiệm thu).
- Tự động: chèn trực tiếp bản ghi có `SoThuTu` hoặc `BanGhiTruocHash` sai → trigger `BEFORE INSERT` từ chối.
- Tự động: dùng superuser tắt trigger, sửa nội dung một bản ghi → kiểm tra toàn vẹn báo đúng `SoThuTu` đó; xóa một bản ghi → báo khoảng trống; sửa một bản ghi rồi tính lại toàn bộ chuỗi phía sau → kiểm tra với điểm neo cũ báo lỗi; xóa phần đuôi → kiểm tra với điểm neo cũ báo bản ghi neo không tồn tại.
- Tự động: test model EF — hai bảng nhật ký có cột `so_thu_tu` `bigint` không có default/identity, unique index trên `so_thu_tu`, cột `hash` và `ban_ghi_truoc_hash` theo CSDL-03; test đọc `pg_catalog` sau migration — đủ ba trigger trên mỗi bảng.
- Tự động: test kiến trúc — chỉ `BaseAuth.Modules.NhatKy.Infrastructure` có kiểu ánh xạ tới schema `nhat_ky`.
- Tự động: unit test dạng chuẩn hóa — vector kiểm thử cố định (bản ghi mẫu → `Hash` mong đợi) cho từng số phiên bản định dạng; vector không đổi qua các phiên bản base.
- Thủ công: reviewer kiểm sự kiện log điểm neo có đủ tên bảng, `SoThuTu`, `Hash`, thời điểm và không chứa dữ liệu cá nhân.

## Ranh giới với rules

ADR này quyết định **các lớp bảo vệ (quyền, trigger, số thứ tự, chuỗi băm, điểm neo), thuật toán băm, cách tuần tự hóa ghi và nguyên tắc nội dung**. Cấu trúc cột, dạng chuẩn hóa, định dạng điểm neo, endpoint tra cứu/xuất/kiểm tra nằm ở quy tắc module NhatKy, `csdl.md` và `lo-trinh.md` GD3-NHATKY-01, GD3-NHATKY-02; quyền DB ở `kien-truc-backend.md` KTB-DL-06; thời hạn lưu ở ma trận cấp độ 3 mục 5.1.
