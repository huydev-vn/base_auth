# ADR-0020: Nhật ký chống sửa đổi bằng quyền chỉ-thêm, trigger chặn, số thứ tự liên tục, chuỗi băm SHA-256 và neo đầu chuỗi ngoài DB

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0001, 0004 (QĐ 5), 0010, 0011, 0018, 0021; `kien-truc-backend.md` KTB-DL-04, KTB-DL-06, KTB-GT-02, KTB-GT-08; `csdl.md` CSDL-03, 06, 19, 26, 28; `tu-dien-thuat-ngu.md` mục 3.5; `lo-trinh.md` GD3-NHATKY-01, GD3-NHATKY-02; `nhat-ky.md`; CH-05 |

## Bối cảnh

- Đã chốt: module `NhatKy` — nhật ký an ninh và kiểm toán, **chống sửa đổi**. Yêu cầu: `CD3-UD-12`, `CD3-UD-13`, `CD3-UD-14` (lưu tối thiểu 03 tháng), `CD3-DL-01` (mã kiểm tra nguyên vẹn); ASVS 5.0 V16.
- Hai bảng `nhat_ky.nhat_ky_kiem_toan` (`NhatKyKiemToan`), `nhat_ky.nhat_ky_an_ninh` (`NhatKyAnNinh`); từ điển đã có `SoThuTu`, `BanGhiTruocHash`, `ChongSuaDoi`, `KiemTraToanVen`, `LoaiSuKien.KiemTraToanVenThatBai`; cột `Hash` theo CSDL-03.
- Mô hình đe dọa (tác nhân → phải đạt):
  - Lỗi/mã độc trong host Api (tài khoản runtime, `SELECT`/`INSERT`) → không sửa/xóa được bản ghi đã ghi.
  - Role migration/role sở hữu (DDL, tắt trigger — CSDL-26) → mọi sửa/xóa bị phát hiện khi kiểm tra toàn vẹn.
  - Superuser DB (tính lại cả chuỗi băm) → bị phát hiện khi so với điểm neo ngoài DB.
  - Khôi phục DB từ bản sao lưu cũ (mất đuôi) → phát hiện khi so với điểm neo mới hơn.
- Ràng buộc: runtime chỉ `SELECT`, `INSERT` (KTB-DL-06, ADR-0004 QĐ 5); trigger tạo bằng `migrationBuilder.Sql` trong migration NhatKy (KTB-DL-04); module khác không ghi trực tiếp schema `nhat_ky` (KTB-GT-02); nhiều bản sao Api (ADR-0018 QĐ 9).

## Phương án đã xét

- A. Chỉ quyền chỉ-thêm + trigger chặn: không phát hiện sửa bởi chủ sở hữu/superuser, không đạt `CD3-DL-01` — loại.
- B. A + `SoThuTu` liên tục + chuỗi SHA-256 + neo ngoài DB + kiểm tra định kỳ — **chọn** (kiểm được bằng SHA-256 công khai, không cần khóa).
- C. Chuỗi HMAC-SHA256: người có quyền host vẫn tính lại được, thêm vòng đời khóa chưa có ADR, kiểm toán viên không tự kiểm — loại.
- D. Hệ thống ngoài chỉ-ghi làm nguồn chính: thêm dịch vụ mỗi bản cài đặt, lệch ADR-0010, có thể mất sự kiện — loại.

## Quyết định

Chọn **B** (rủi ro không có điểm neo ngoài DB xử lý ở QĐ 8 và ghi ma trận).

1. **Mỗi bảng một chuỗi**: `NhatKyKiemToan` và `NhatKyAnNinh` có chuỗi `SoThuTu` và chuỗi băm riêng.
2. **Chỉ-thêm ở mức quyền**: role ứng dụng chỉ `SELECT`, `INSERT` trên hai bảng (KTB-DL-06, CSDL-26); chủ sở hữu bảng là role sở hữu `NOLOGIN`, role migration là thành viên.
3. **Trigger chặn**: `BEFORE UPDATE OR DELETE` mức hàng và `BEFORE TRUNCATE` mức câu lệnh luôn ném lỗi, áp dụng mọi tài khoản kể cả chủ sở hữu; tạo trong migration NhatKy (KTB-DL-04).
4. **`SoThuTu` liên tục không khoảng trống**: `bigint`, bản ghi đầu = `1`, mỗi bản ghi mới = `SoThuTu` cuối + 1; unique index. Cấm sequence/identity của PostgreSQL (giao dịch hủy để lại khoảng trống).
5. **Chuỗi băm**: `Hash` = SHA-256 (hex chữ thường, CSDL-03) của dạng chuẩn hóa gồm mọi cột nội dung, `SoThuTu`, `BanGhiTruocHash`. `BanGhiTruocHash` = `Hash` bản ghi liền trước; bản ghi `SoThuTu = 1` dùng 64 chữ số `0`. Dạng chuẩn hóa (thứ tự trường, giá trị rỗng, thời điểm, JSON) đặc tả trong `nhat-ky.md` và **có số phiên bản định dạng lưu trong từng bản ghi** (tên cột chờ từ điển).
6. **Ghi tuần tự, theo lô**: chỉ `BaseAuth.Modules.NhatKy.Infrastructure` ghi hai bảng. Mỗi giao dịch ghi lấy `pg_advisory_xact_lock` với hằng riêng từng bảng, đọc bản ghi cuối, tính `SoThuTu`/`BanGhiTruocHash`/`Hash` cho cả lô theo thứ tự, chèn và commit.
7. **DB tự kiểm liên kết**: trigger `BEFORE INSERT` từ chối bản ghi có `SoThuTu` khác cuối + 1 hoặc `BanGhiTruocHash` khác `Hash` của bản ghi cuối. Trigger không tính lại `Hash`.
8. **Neo đầu chuỗi ngoài DB**:
   - `KiemTraToanVenNhatKyJob` (GD3-NHATKY-02 phạm vi 6) sau mỗi lần kiểm tra đạt ghi **điểm neo** từng bảng (tên bảng, `SoThuTu` và `Hash` bản ghi cuối đã kiểm, thời điểm) thành sự kiện log có cấu trúc tới hệ thống quản lý nhật ký tập trung của đơn vị (`CD3-UD-13`).
   - Mỗi tệp xuất (`XuatNhatKyKiemToan`, `XuatNhatKyAnNinh`) chứa điểm neo của bản ghi cuối trong tệp.
   - Thao tác kiểm tra nhận tùy chọn điểm neo do kiểm toán viên cung cấp; báo lỗi khi bản ghi có `SoThuTu` đó không trùng `Hash` hoặc không còn tồn tại.
9. **Kiểm tra toàn vẹn**: đọc theo `SoThuTu` theo lô (cấm nạp toàn bảng vào bộ nhớ), tính lại `Hash`, kiểm liên tục `SoThuTu` và `BanGhiTruocHash`, trả số bản ghi đã kiểm và vị trí lỗi đầu tiên; thất bại ghi sự kiện an ninh `KiemTraToanVenThatBai` mức `NghiemTrong` và cảnh báo vai trò quản trị an ninh (GD3-NHATKY-01 phạm vi 5).
10. **Đường vào**: sự kiện gắn giao dịch nghiệp vụ đi qua outbox module phát và inbox NhatKy (ADR-0010); sự kiện không gắn giao dịch (ví dụ `TuChoiTruyCap`) đi qua port ghi sự kiện an ninh (KTB-GT-08).
11. **Tối thiểu hóa nội dung**: chỉ Id chủ thể (không tên, email — CSDL-06), `GiaTriCu`/`GiaTriMoi` đã che dữ liệu nhạy cảm; cấm ghi mật khẩu, token, secret, API key. Kiểm soát ở đầu vào vì dữ liệu đã ghi không xóa được.
12. **Hết hạn giữ lại**: base không xóa nhật ký; xử lý bản ghi quá `SoNgayGiuLai` theo CH-05; mọi phương án phải giữ khả năng kiểm phần còn lại bằng điểm neo QĐ 8.

## Hệ quả

- Tích cực: phát hiện sửa/xóa/chèn/cắt đuôi kể cả bởi quyền cao nhất khi điểm neo ngoài DB; kiểm toán viên tự kiểm bằng SHA-256; không mất sự kiện nhờ outbox/inbox.
- Tiêu cực: ghi mỗi bảng bị tuần tự hóa; dạng chuẩn hóa phải ổn định qua các phiên bản base; cần thêm thuật ngữ (số phiên bản định dạng, điểm neo).
- Rủi ro: đơn vị không có hệ thống nhật ký tập trung — ma trận ghi `CD3-UD-13` là trách nhiệm đơn vị, tài liệu vận hành yêu cầu xuất nhật ký định kỳ và lưu tệp (có điểm neo) ngoài máy chủ. Thông lượng không đủ — ghi theo lô, nghiệm thu GD3-NHATKY-01 đo 1 000 sự kiện từ 4 luồng; không đạt mục tiêu của `nhat-ky.md` thì cần ADR mới. Khôi phục mất đuôi — quy trình GD5-SAOLUU-01 chạy kiểm tra với điểm neo mới nhất và ghi khoảng mất. Đồng hồ sai — thứ tự tin cậy là `SoThuTu`, đồng bộ thời gian là trách nhiệm đơn vị.
- Việc thêm: `nhat-ky.md` (dạng chuẩn hóa, số phiên bản, hằng khóa tư vấn, định dạng điểm neo); `lo-trinh.md` GD3-NHATKY-02 (điểm neo trong tệp xuất, tham số điểm neo) và GD3-NHATKY-01 (trigger `BEFORE INSERT`); bổ sung từ điển.
- Ma trận: `CD3-UD-12`, `CD3-UD-13`, `CD3-UD-14` (QĐ 12), `CD3-DL-01` (QĐ 5, 9); ASVS 5.0 V16.

## Kiểm chứng

- Integration test (Testcontainers): `UPDATE`, `DELETE`, `TRUNCATE` bằng role ứng dụng và role migration đều bị từ chối.
- 1 000 sự kiện từ 4 luồng: `SoThuTu` 1..1 000 không khoảng trống, chuỗi băm hợp lệ (nghiệm thu GD3-NHATKY-01).
- Chèn trực tiếp `SoThuTu` hoặc `BanGhiTruocHash` sai: trigger `BEFORE INSERT` từ chối.
- Superuser tắt trigger: sửa nội dung → báo đúng `SoThuTu`; xóa bản ghi → báo khoảng trống; sửa rồi tính lại chuỗi phía sau → kiểm với điểm neo cũ báo lỗi; xóa đuôi → báo bản ghi neo không tồn tại.
- Test model EF: `so_thu_tu` `bigint` không default/identity, unique index, cột `hash`, `ban_ghi_truoc_hash` theo CSDL-03; test `pg_catalog` sau migration: đủ ba trigger mỗi bảng.
- Test kiến trúc: chỉ `BaseAuth.Modules.NhatKy.Infrastructure` có kiểu ánh xạ tới schema `nhat_ky`.
- Unit test dạng chuẩn hóa: vector cố định (bản ghi mẫu → `Hash`) cho từng số phiên bản định dạng, không đổi qua các phiên bản base.
- Reviewer kiểm sự kiện log điểm neo đủ tên bảng, `SoThuTu`, `Hash`, thời điểm, không chứa dữ liệu cá nhân.
