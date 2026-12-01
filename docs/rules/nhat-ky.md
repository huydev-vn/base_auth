# Quy tắc nhật ký

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-NHAT-KY |
| Phiên bản | 1.4 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Nhật ký an ninh, kiểm toán, ứng dụng (log, trace, metric) của host `Api`, `Bff`, mọi module và dự án tạo từ template base_auth |
| Dẫn chiếu | [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) 3.5; [`dat-ten.md`](./dat-ten.md) DT-DB-05, DT-KHAC-09, bảng 6.3 "Logging"; [`csdl.md`](./csdl.md) CSDL-03, 06, 09, 11, 16..19, 26, 27; [`api.md`](./api.md) API-12, 17, 18, 19; [`kien-truc-backend.md`](./kien-truc-backend.md) KTB-GT-02, KTB-GT-08, KTB-OB-01..04, KTB-HOST-02, KTB-BFF-03; ADR-0010, ADR-0020; [`../tuan-thu/ma-tran-cap-do-3.md`](../tuan-thu/ma-tran-cap-do-3.md) 5.1, 5.5, 5.7, `CD3-UD-12/13/14`, `CD3-QL-21/23`, `CD3-TK-11`, `CD3-DL-01`, `CD3-TC-25` |

## 0. Cách đọc

- Mã `NK-<SỐ>`; reviewer trích mã khi từ chối. **BẮT BUỘC**: vi phạm thì không merge.
- Mỗi luật có dòng *Kiểm chứng*; công cụ dựng ở giai đoạn 2–3 (mục 12); trước đó reviewer kiểm tra thủ công.
- Không lặp luật `dat-ten.md`, `csdl.md`, `kien-truc-backend.md` mục 8. Mâu thuẫn: tên → `dat-ten.md`; cấu trúc → ADR/`kien-truc-backend.md`; giá trị an ninh (thời gian lưu, ngưỡng) → ma trận cấp độ 3 mục 5; khác → báo agent quản lý.
- Khái niệm chưa có trong từ điển ghi "(tên chờ từ điển — mục 13 dòng N)"; gói việc cần khái niệm đó không viết mã tới khi từ điển bổ sung (từ điển mục 6).
- "Hai bảng" = `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`. "Thành phần ghi" = lớp duy nhất của `BaseAuth.Modules.NhatKy.Infrastructure` chèn dòng vào hai bảng (NK-10).

## 1. Ba loại nhật ký

**NK-01 (BẮT BUỘC) — Mỗi sự việc ghi đúng loại; ba loại không thay thế nhau.**

| | An ninh | Kiểm toán | Ứng dụng |
|---|---|---|---|
| Ghi gì | Sự kiện enum đóng `LoaiSuKien` (NK-04) | Thay đổi dữ liệu, thao tác quản trị (NK-07, 08) | Truy cập (1 dòng/request), lỗi, cảnh báo, trace, metric (NK-11, 12) |
| Nơi lưu | `nhat_ky.nhat_ky_an_ninh` + bản sao log (NK-19) | `nhat_ky.nhat_ky_kiem_toan` + bản sao log (NK-19) | stdout JSON + OTLP → SIEM; **không** lưu DB |
| Ai ghi | Thành phần ghi, qua outbox/port (NK-06) | Thành phần ghi, qua outbox (NK-10) | `ILogger<T>` + `LoggerMessage`, OpenTelemetry |
| Ai đọc | `NhatKy.NhatKyAnNinh.*`, mặc định chỉ `KiemToanVien` (NK-17) | `NhatKy.NhatKyKiemToan.*`, như trái | Không đọc trong ứng dụng |
| Lưu | `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (NK-18) | `NhatKy.NhatKyKiemToan.SoNgayGiuLai` (NK-18) | Đơn vị triển khai (mục 11) |
| Chống sửa | NK-14, 15, 16 | NK-14, 15, 16 | Kho tập trung (mục 11) |

- Sự kiện thuộc `LoaiSuKien` **phải** vào bảng an ninh; chỉ log là không đạt.
- Thay đổi dữ liệu **phải** vào bảng kiểm toán; chỉ log hoặc chỉ cột kiểm toán chuẩn là không đạt.
- Lỗi kỹ thuật, thời lượng, thông tin gỡ lỗi **không** ghi vào hai bảng.
- Một thao tác có thể sinh bản ghi ở cả ba loại, nối bằng `correlation_id` (API-17). Ví dụ `KhoaTaiKhoan`: 1 kiểm toán + 1 `KhoaTaiKhoan` + mỗi phiên thu hồi 1 `ThuHoiPhienDangNhap` + 1 log request.
- Ánh xạ năm nhóm nhật ký QĐ 742 vào ba loại: dòng `CD3-UD-12`.

*Kiểm chứng:* integration test `KhoaTaiKhoan` qua API: hai bảng + log (sink thử nghiệm) đủ bản ghi, cùng `correlation_id` = `X-Correlation-Id`; test tìm chuỗi — không mã nào ngoài thành phần ghi tham chiếu `DbSet` hai bảng để thêm dòng.

## 2. Cấu trúc hai bảng

**NK-02 (BẮT BUỘC) — Cột chung.** Đúng các cột sau (ngoài NK-03); không cột kiểm toán chuẩn, xóa mềm, `ConcurrencyToken` (CSDL-06, CSDL-08).

| Cột | Kiểu | `NULL` | Nguồn giá trị | Ràng buộc |
|---|---|---|---|---|
| `id` | `uuid` | không | UUID v7 sinh **tại module phát** (`Guid.CreateVersion7(thoiDiem)`, CSDL-04), đi theo bản ghi qua outbox; giao lại cùng `id` | `pk_<bang>` |
| `so_thu_tu` | `bigint` | không | Thành phần ghi tính dưới khóa tư vấn (NK-15 m.2), gửi trong `INSERT`; không default/identity/sequence | `>= 1`; unique `ix_<bang>_so_thu_tu` |
| Cột phiên bản định dạng (tên chờ từ điển — mục 13 dòng 10) | `smallint` | không | Thành phần ghi gán phiên bản hiện hành (NK-15 m.5); không default | `ck_<bang>_<tên cột>_hop_le` liệt kê phiên bản đã đặc tả (hiện `= 1`) |
| `thoi_diem_tao` | `timestamptz` | không | Thời điểm **sự việc xảy ra**, `TimeProvider` của module phát, tròn micro giây (CSDL-09); không phải thời điểm chèn | |
| `chu_the_id`, `loai_chu_the` | `uuid`, `text` enum `LoaiChuThe` | kiểm toán: không; an ninh: có khi chưa xác thực (cả hai `NULL`) | `IChuTheHienTai` của module phát; tác vụ nền, seed = `HeThong` (CSDL-06, KTB-TV-02). Kiểm toán ẩn danh (quên mật khẩu) ghi `HeThong`; an ninh chưa xác thực ghi `NULL` | `ck_<bang>_loai_chu_the_hop_le`; cặp cùng `NULL`/cùng có (CSDL-10); khác UUID toàn 0 |
| `correlation_id` | `uuid` | không | `X-Correlation-Id` (API-17); tác vụ nền: mã sinh mỗi lần chạy; handler integration event: `CorrelationId` của event | `ix_<bang>_correlation_id` |
| `dia_chi_ip` | `inet` | có (tác vụ nền, seed) | `RemoteIpAddress` **sau** `UseForwardedHeaders` chỉ tin proxy khai báo (KTB-HOST-02 bước 1); qua BFF = địa chỉ trình duyệt qua `X-Forwarded-For`; IPv4 ánh xạ IPv6 → IPv4, bỏ scope id | |
| `user_agent` (tên cột chờ từ điển — mục 13 dòng 1) | `varchar(512)` | có | `User-Agent` request gốc; bỏ U+0000–U+001F, U+007F; cắt 512 ký tự đầu, không từ chối (CSDL-11) | `<> ''` |
| `ban_ghi_truoc_hash` | `varchar(64)` | không | Thành phần ghi tính (NK-15 m.2) | `~ '^[0-9a-f]{64}$'` |
| `hash` | `varchar(64)` | không | Thành phần ghi tính từ dạng chuẩn hóa (NK-15 m.2, 3); DB không tính lại | `~ '^[0-9a-f]{64}$'` |

- Thời điểm, chủ thể, IP, user agent, `correlation_id` **chụp tại module phát lúc sự việc xảy ra**, đóng gói trong integration event; thành phần ghi không tự lấy từ ngữ cảnh.
- Không lưu tên, tên đăng nhập, email chủ thể (CSDL-06); giao diện đọc tên qua `IDinhDanhApi`/`IToChucApi` lúc hiển thị.
- Chỉ mục bắt buộc (CSDL-05, 12): `ix_<bang>_so_thu_tu` (unique), `ix_<bang>_thoi_diem_tao`, `ix_<bang>_chu_the_id_thoi_diem_tao`, `ix_<bang>_doi_tuong_id_thoi_diem_tao`, `ix_<bang>_correlation_id`; an ninh thêm `ix_nhat_ky_an_ninh_loai_su_kien_thoi_diem_tao`. Truy vấn danh sách luôn có khoảng thời gian (NK-17) để dùng được chỉ mục `thoi_diem_tao`.
- EF của `so_thu_tu`, `ban_ghi_truoc_hash`, `hash`, cột phiên bản: `ValueGeneratedNever()`, không `HasDefaultValue`/`HasDefaultValueSql`, không identity; entity sau `SaveChangesAsync` mang đúng giá trị đã lưu (dùng cho NK-19).

*Kiểm chứng:* test model EF — đúng tập cột, kiểu, `IsNullable`, không `tao_boi_id`, `da_xoa`, `xmin`; bốn cột trên `ValueGenerated.Never`; integration test đọc `pg_constraint`, `pg_index`: đủ check và chỉ mục; qua BFF `X-Forwarded-For` từ proxy tin cậy → `dia_chi_ip` là địa chỉ trình duyệt, nguồn không tin cậy → bỏ qua; `User-Agent` 600 ký tự chứa `\u0007` → 512 ký tự, không ký tự điều khiển.

**NK-03 (BẮT BUỘC) — Cột riêng.**

Bảng `nhat_ky_kiem_toan`:

| Cột | Kiểu | `NULL` | Ý nghĩa | Ràng buộc |
|---|---|---|---|---|
| `hanh_dong` | `varchar(64)` | không | Động từ chuẩn (từ điển 3.10 + từ điển dự án) theo NK-08 | `~ '^[A-Z][A-Za-z0-9]*$'` (không danh sách đóng) |
| `loai_doi_tuong` | `varchar(64)` | có | Định danh code khái niệm bị tác động (`VaiTro`) | cùng regex; cặp với `doi_tuong_id` (CSDL-10) |
| `doi_tuong_id` | `uuid` | có | Id bản ghi bị tác động | |
| `gia_tri_cu`, `gia_tri_moi` | `text` | có | JSON đối tượng (NK-08) | `IS JSON OBJECT` (CSDL-19) |
| `ket_qua` | `text` enum `KetQua` | không | `ThanhCong`/`ThatBai` (NK-09) | `ck_nhat_ky_kiem_toan_ket_qua_hop_le` |
| `loi` | `varchar(256)` | có | `MaLoi` (DT-KHAC-01) khi `ThatBai` | `ck_nhat_ky_kiem_toan_loi_hop_le`: `(ket_qua = 'ThatBai') = (loi IS NOT NULL)` |

Bảng `nhat_ky_an_ninh`:

| Cột | Kiểu | `NULL` | Ý nghĩa | Ràng buộc |
|---|---|---|---|---|
| `loai_su_kien` | `text` enum `LoaiSuKien` | không | Thành viên `LoaiSuKien` (NK-04) | `ck_nhat_ky_an_ninh_loai_su_kien_hop_le` liệt kê đúng enum trong mã (24 hiện có; thêm 4 khi NK-04b bổ sung) |
| `muc_do` | `text` enum `MucDo` | không | Theo NK-04 (NK-05) | `ck_nhat_ky_an_ninh_muc_do_hop_le` |
| `loai_doi_tuong`, `doi_tuong_id` | `varchar(64)`, `uuid` | có | Cột "Đối tượng" NK-04 | như kiểm toán |
| Cột chi tiết sự kiện (tên chờ từ điển — mục 13 dòng 2) | `text` | không | JSON đối tượng đúng khóa cột "Chi tiết" NK-04; `{}` khi không khóa | `IS JSON OBJECT` |

- Bảng an ninh không có `ket_qua`; bảng kiểm toán không có `muc_do`: "mức độ quan trọng" (QĐ 742 PL 3.2 c) của bản ghi kiểm toán **suy ra** từ `ket_qua` khi hiển thị/xuất (`ThanhCong` → `BinhThuong`, `ThatBai` → `CanhBao`), không lưu cột, không vào chuỗi băm (QD-029, CH-39; `GD3-NHATKY-02`).

*Kiểm chứng:* test model EF đúng tập cột, kiểu, check; SQL trực tiếp (role ứng dụng) chèn `ket_qua = 'ThatBai'` với `loi IS NULL` → từ chối; check `loai_su_kien` chứa đúng tên thành viên enum (DT-DB-09).

## 3. Nhật ký an ninh

**NK-04 (BẮT BUỘC) — Danh mục sự kiện an ninh.** Mỗi điều kiện "Phát sinh khi" sinh **đúng một** bản ghi (không thiếu, không trùng); không sự kiện ngoài 24 loại dưới đây và 4 loại NK-04b. Loại mới: bổ sung từ điển (3.5), ma trận cấp độ 3 và bảng này trong cùng PR trước khi viết mã. Enum `LoaiSuKien` và enum `MucDo` khai báo ở `BaseAuth.Foundation.Contracts` (CH-49 (A), 2026-11-30; `kien-truc-backend.md` KTB-BB-01), dùng chung cho port, integration event và NhatKy; `SuKienAnNinh.LoaiSuKien` kiểu enum.

Quy ước: "Chủ thể" = `chu_the_id`/`loai_chu_the`; "Đối tượng" = `loai_doi_tuong`/`doi_tuong_id`; "—" = `NULL`. Khóa chi tiết camelCase; "cách thức" = khóa chờ từ điển (mục 13 dòng 3), tập đóng {`MatKhau`, `Totp`, `Passkey`, `RecoveryCode`, `DangNhapNgoai`, `ApiKey`, `ClientSecret`}. Đường ghi (NK-06): **O** = outbox module phát cùng lần lưu; **P** = port ghi sự kiện an ninh (KTB-GT-08); **N** = NhatKy ghi trực tiếp.

| # | `LoaiSuKien` | Phát sinh khi | `MucDo` | Chủ thể | Đối tượng | Chi tiết (khóa bắt buộc) | Module, đường |
|---|---|---|---|---|---|---|---|
| 1 | `DangNhapThanhCong` | Hoàn tất mọi bước đăng nhập và `PhienDangNhap` được tạo (sau MFA nếu có); hoặc OpenIddict cấp token `client_credentials`. **Không** khi làm mới token, xác thực mỗi request bằng API key, mật khẩu đúng nhưng chờ MFA | `BinhThuong` | Tài khoản vừa đăng nhập; `client_credentials`: tài khoản dịch vụ gắn client (mục 13 dòng 9) | `TaiKhoan`/`TaiKhoanDichVu` / Id | cách thức (yếu tố cuối); `phienDangNhapId` (khi có); `thietBiId` (khi có); `clientId` | DinhDanh, O |
| 2 | `DangNhapThatBai` | Một lần thử đăng nhập thất bại ở bất kỳ bước nào: sai mật khẩu/TOTP, passkey không hợp lệ, recovery code sai/đã dùng, tài khoản `DaKhoa`/tạm khóa, bắt buộc MFA chưa đăng ký, mật khẩu hết hạn chưa đổi, tài khoản không tồn tại, API key không hợp lệ/hết hạn/thu hồi, client secret sai | `BinhThuong` | — | Tài khoản/tài khoản dịch vụ khi xác định được; `ApiKey` khi khớp tiền tố; — nếu không | cách thức; `maLoi` (mã nội bộ cụ thể, khác mã chung trả client — `api.md` mục 4); `soLanDangNhapSai` (sau khi tăng, khi đối tượng `TaiKhoan`); `clientId` | DinhDanh; O khi lần thử đổi dữ liệu (tăng `access_failed_count`), P nếu không |
| 3 | `DangXuat` | Người dùng chủ động đăng xuất phiên hiện tại (`/bff/logout`). **Không** khi phiên hết hạn tự nhiên | `BinhThuong` | Người dùng | `PhienDangNhap` / Id | — | DinhDanh, O |
| 4 | `TamKhoaTaiKhoan` | `SoLanDangNhapSai` đạt `SoLanDangNhapSaiToiDa` và `ThoiDiemHetTamKhoa` được đặt (lần thử đó sinh **cả** #2 và #4) | `CanhBao` | `HeThong` | `TaiKhoan` / Id | `thoiDiemHetTamKhoa` | DinhDanh, O |
| 5 | `KhoaTaiKhoan` | Quản trị viên khóa thủ công tài khoản/tài khoản dịch vụ (slice `Khoa…`) | `CanhBao` | Quản trị viên | `TaiKhoan`/`TaiKhoanDichVu` / Id | — | DinhDanh, O |
| 6 | `MoKhoaTaiKhoan` | Quản trị viên gỡ `DaKhoa` hoặc tạm khóa còn hiệu lực (slice `MoKhoa…`). **Không** khi tạm khóa tự hết hạn | `BinhThuong` | Quản trị viên | như #5 | — | DinhDanh, O |
| 7 | `DoiMatKhau` | Người dùng tự đổi mật khẩu thành công (kể cả đổi bắt buộc `YeuCauDoiMatKhau`). Thất bại → kiểm toán `ThatBai` (NK-09) | `BinhThuong` | Người dùng | `TaiKhoan` / Id của chính họ | — | DinhDanh, O |
| 8 | `DatLaiMatKhau` | Đặt lại mật khẩu thành công qua liên kết xác minh hoặc do quản trị viên khởi tạo. Gửi yêu cầu quên mật khẩu **không** sinh sự kiện | `BinhThuong` | Quản trị viên (khởi tạo bởi quản trị viên); — (qua liên kết, ẩn danh) | `TaiKhoan` / Id | — | DinhDanh, O |
| 9 | `DangKyMfa` | Đăng ký thành công một yếu tố MFA (TOTP/passkey). Bộ recovery code đầu tiên thuộc sự kiện này, không sinh #12 | `BinhThuong` | Người dùng | `TaiKhoan` / Id | cách thức (`Totp`/`Passkey`) | DinhDanh, O |
| 10 | `HuyDangKyMfa` | Người dùng gỡ thành công một yếu tố MFA của mình | `CanhBao` | Người dùng | `TaiKhoan` / Id | cách thức | DinhDanh, O |
| 11 | `DatLaiMfa` | Quản trị an ninh gỡ toàn bộ MFA và recovery code của một tài khoản | `CanhBao` | Quản trị viên | `TaiKhoan` / Id | — | DinhDanh, O |
| 12 | `TaoLaiRecoveryCode` | Người dùng sinh bộ recovery code mới (bộ cũ mất hiệu lực) | `BinhThuong` | Người dùng | `TaiKhoan` / Id | — | DinhDanh, O |
| 13 | `ThuHoiPhienDangNhap` | Một phiên còn hiệu lực bị thu hồi trước hạn (người dùng thu hồi phiên khác, quản trị an ninh, hoặc hệ thống kèm khóa tài khoản/đặt lại mật khẩu/đổi mật khẩu/đặt lại MFA). **Một sự kiện mỗi phiên.** Đăng xuất phiên hiện tại là #3 | `BinhThuong` | Người dùng/quản trị viên/chủ thể thao tác kéo theo | `PhienDangNhap` / Id | `taiKhoanId` | DinhDanh, O |
| 14 | `TaoApiKey` | Cấp thành công API key cho tài khoản dịch vụ | `BinhThuong` | Quản trị viên | `ApiKey` / Id | `tienTo`, `taiKhoanDichVuId`, `thoiDiemHetHan` | DinhDanh, O |
| 15 | `ThuHoiApiKey` | Thu hồi API key. Hết hạn tự nhiên **không** sinh | `BinhThuong` | Quản trị viên | `ApiKey` / Id | `tienTo`, `taiKhoanDichVuId` | DinhDanh, O |
| 16 | `ThayDoiVaiTro` | `Tao`, `CapNhat`, `Xoa`, `KhoiPhuc` vai trò; `Gan`/`HuyGan` quyền hạn — **một sự kiện mỗi cặp (vai trò, quyền hạn)** | `CanhBao` | Quản trị viên | `VaiTro` / Id | `hanhDong`; `maQuyenHan` (chỉ `Gan`/`HuyGan`) | PhanQuyen, O |
| 17 | `ThayDoiPhanCongVaiTro` | `Tao`, `CapNhat`, `Xoa` phân công vai trò; `CapNhat` gồm mọi đổi thuộc tính, kể cả `PhamViDuLieu`, đơn vị, khoảng hiệu lực | `CanhBao` | Quản trị viên | `PhanCongVaiTro` / Id | `hanhDong`; `vaiTroId` | PhanQuyen, O |
| 18 | `ThayDoiChinhSachMatKhau` | Cập nhật chính sách mật khẩu | `CanhBao` | Quản trị viên | `ChinhSachMatKhau` / Id | — | DinhDanh, O |
| 19 | `ThayDoiThamSoHeThong` | Cập nhật tham số hệ thống — **một sự kiện mỗi tham số** | `BinhThuong` | Quản trị viên | `ThamSoHeThong` / Id | `maThamSo` | CauHinh, O |
| 20 | `TuChoiTruyCap` | Request bị `403` (thiếu quyền hạn/ngoài phạm vi dữ liệu/ngoài địa chỉ mạng quản trị — BM-TQ-06) hoặc `404` vì đối tượng route tồn tại nhưng ngoài phạm vi (API-12, KTB-LOI-04). **Không** với `401`, `404` đối tượng không tồn tại, route `cua-toi` thao tác dữ liệu của chính mình | `CanhBao` | Chủ thể request | Đối tượng route khi có; — nếu không | `maLoi` (`HeThong.QuyenHan.TuChoiTruyCap` hoặc `HeThong.TaiNguyen.KhongTimThay`); `maQuyenHan` | Foundation (handler `QuyenHanRequirement`, bước phạm vi dữ liệu), P |
| 21 | `XemDayDuDuLieuCaNhan` | Mỗi response thành công trả dữ liệu cá nhân **không che** nhờ quyền `…XemDayDu` | `BinhThuong` | Chủ thể request | Đối tượng được xem | `maQuyenHan` | Module sở hữu endpoint, P |
| 22 | `XuatNhatKy` | Tệp xuất nhật ký tạo xong (đồng bộ hoặc nền) | `BinhThuong` | Chủ thể yêu cầu | `Tep` / Id | `loaiDoiTuong` (`NhatKyKiemToan`/`NhatKyAnNinh`); `soBanGhi`; `tuThoiDiem`, `denThoiDiem`; `soThuTu`, `hash` (dòng cuối tệp, NK-17 m.4; cả hai `null` khi tệp rỗng) | NhatKy, N |
| 23 | `KiemTraToanVenThatBai` | Một lần kiểm tra toàn vẹn (NK-16) phát hiện lỗi — **một sự kiện mỗi bảng lỗi mỗi lần kiểm tra**, ghi lỗi đầu tiên | `NghiemTrong` | Chủ thể gọi API; `HeThong` với tác vụ | `NhatKyKiemToan`/`NhatKyAnNinh` / Id bản ghi lỗi đầu; — khi lỗi không gắn bản ghi (trigger tắt, quyền sai, đuôi bị cắt) | `maLoi` (NK-16, kể cả `DiemNeoKhongHopLe`); `soThuTu` (lỗi đầu tiên) | NhatKy, N |
| 24 | `TepCoMalware` | Quét ra `TrangThaiQuet.CoMalware` và tệp đã cách ly | `NghiemTrong` | `HeThong` | `Tep` / Id | `taoBoiId`; `hash` (SHA-256 tệp) | TepTin, O |

- Không ghi tên đăng nhập đã nhập khi tài khoản không tồn tại (#2).
- Không ghi `lyDoKhoa`, họ tên, email, số điện thoại vào chi tiết; chi tiết chỉ Id, mã, số, thời điểm.
- Khóa chi tiết là tập đóng mỗi loại: thiếu khóa bắt buộc hoặc thừa khóa là lỗi. Định dạng JSON theo NK-08.

**NK-04b — Loại sự kiện bắt buộc bổ sung (tên đề xuất, chờ từ điển — mục 13 dòng 7).** Gói việc ở cột cuối không viết mã tới khi từ điển và `CD3-UD-12` bổ sung; khi đó chuyển lên bảng trên thành #25–28 trong cùng PR.

| # | Tên | Phát sinh khi | `MucDo` | Chủ thể | Đối tượng | Chi tiết | Module, đường; gói bị chặn |
|---|---|---|---|---|---|---|---|
| 25 | `ThayDoiTaiKhoan` | `TaoTaiKhoan`, `XoaTaiKhoan`, `KhoiPhucTaiKhoan` (GD3-DINHDANH-01 m.5, 7, 8; kể cả quản trị đầu tiên do seed); `TaoTaiKhoanDichVu`, `XoaTaiKhoanDichVu` (GD3-DINHDANH-08 m.3, 5); cặp `HuyKichHoat`/`KichHoat` tài khoản dịch vụ khi CH-14 chọn (chọn `Khoa`/`MoKhoa` thì dùng #5/#6). **Không** với `CapNhatTaiKhoan`, `CapNhatTaiKhoanDichVu` (đổi email/số điện thoại là #28), `Khoa`/`MoKhoa` | `BinhThuong` | Quản trị viên; `HeThong` với seed | `TaiKhoan`/`TaiKhoanDichVu` / Id | `hanhDong` | DinhDanh, O; `GD3-DINHDANH-01`, `-08` |
| 26 | `ThayDoiUngDungClient` | `Tao`, `CapNhat`, `Xoa`, `KichHoat`, `HuyKichHoat` client OIDC (GD3-DINHDANH-03 m.8–11), kể cả seed client BFF | `CanhBao` | Quản trị viên; `HeThong` với seed | `UngDungClient` / Id | `hanhDong`; `clientId` | DinhDanh, O; `GD3-DINHDANH-03` |
| 27 | `DungLaiToken` | OpenIddict từ chối ở `/connect/token` vì authorization code/refresh token đã đổi trước đó (ngoài dung sai dùng lại) và thu hồi chuỗi token (GD3-DINHDANH-03 m.1); nhận diện bằng handler sự kiện OpenIddict, có integration test ở `GD3-DINHDANH-03`. **Không** khi hết hạn, đã thu hồi bởi thao tác khác, sai chữ ký | `CanhBao` | — | `TaiKhoan` / Id chủ token khi có `sub`; — nếu không | `clientId`; loại token (khóa chờ từ điển, tập đóng {`AuthorizationCode`, `RefreshToken`}) | DinhDanh, P (OpenIddict tự lưu ngoài pipeline command); `GD3-DINHDANH-03` |
| 28 | `ThayDoiThongTinLienLac` | Email hoặc số điện thoại `TaiKhoan` được lưu giá trị khác trước, bởi slice bất kỳ (`CapNhatTaiKhoan` — GD3-DINHDANH-01 m.6; slice tự phục vụ nếu CH-07 thêm). **Một sự kiện mỗi trường đổi.** **Không** khi chỉ `XacNhan…` | `CanhBao` | Chủ thể thực hiện | `TaiKhoan` / Id | trường bị đổi (khóa chờ từ điển, tập đóng {`Email`, `SoDienThoai`}); **không** ghi giá trị cũ/mới | DinhDanh, O; `GD3-DINHDANH-01` |

**Sự việc không đưa vào `LoaiSuKien`** (reviewer trả lại PR thêm loại cho các sự việc này):
1. **Sự việc an ninh của BFF** (`X-CSRF-TOKEN` thiếu/sai, callback OIDC lỗi, làm mới token thất bại, route quản trị bị chặn do ngoài địa chỉ mạng quản trị — NK-06 m.5, BM-TQ-06): BFF không có DB (KTB-BFF-01), không mở endpoint Api nhận sự kiện từ mạng; đến SIEM bằng log `Warning` có `EventId` cố định (NK-19 m.5), `CD3-UD-13`.
2. **`429`** (rate limit route ẩn danh; NK-06 m.6): không ghi bảng an ninh (ghi tuần tự — NK-15 — sẽ biến rate limit thành điểm nghẽn); log `Warning` (NK-21); hậu quả lên tài khoản đã có #2, #4.
3. **Cập nhật thuộc tính không mang ý nghĩa an ninh** (`CapNhatTaiKhoan` không đổi email/số điện thoại, `CapNhatTaiKhoanDichVu`, hồ sơ, đơn vị): kiểm toán đủ; bản sao NK-19 mang `HanhDong`, `LoaiDoiTuong`.
4. **Đổi phạm vi dữ liệu của phân công vai trò:** thuộc #17 (`CapNhat`).

*Kiểm chứng:* test reflection — enum `LoaiSuKien` có đúng thành viên cột 2 NK-04 (và NK-04b sau bổ sung); test bảng đối chiếu (hằng trong test, cập nhật cùng PR tài liệu) so khớp mức độ và tập thuộc tính record chi tiết với cột "Chi tiết"; integration test **từng** dòng: "Phát sinh khi" → đúng 1 bản ghi đúng chủ thể, đối tượng, chi tiết; "Không phát sinh khi" → không bản ghi; #2 với tài khoản không tồn tại và tên đăng nhập canh gác → giá trị canh gác không xuất hiện trong hai bảng và log.

**NK-05 (BẮT BUỘC) — Mức độ cố định theo loại; `NghiemTrong` sinh cảnh báo.**
- Mức độ là hằng theo cột `MucDo` NK-04, ánh xạ `LoaiSuKien` → `MucDo` khai báo **một chỗ** trong NhatKy (`switch` đầy đủ trên `LoaiSuKien`, không nhánh mặc định); kiểu enum `MucDo` ở `Foundation.Contracts` (CH-49). Module phát không tự chọn mức. Tương quan nhiều sự kiện là việc của SIEM (mục 11).
- `CanhBao`: giảm mức bảo vệ (gỡ MFA), đổi đặc quyền (vai trò, phân công, chính sách mật khẩu), dấu hiệu tấn công (tạm khóa, từ chối truy cập). `NghiemTrong`: hệ thống bị xâm phạm (nhật ký bị sửa, malware). Còn lại `BinhThuong`.
- Mỗi bản ghi `NghiemTrong` làm NhatKy phát integration event (outbox NhatKy, cùng giao dịch chèn) để ThongBao gửi cảnh báo trong ứng dụng và email tới mọi chủ thể giữ `QuanTriAnNinh` (mẫu do `GD3-THONGBAO-01` seed). Riêng `KiemTraToanVenThatBai`: tới mọi chủ thể giữ `QuanTriAnNinh` **và** `KiemToanVien` (mỗi chủ thể một lần dù giữ cả hai vai trò). Nội dung chỉ gồm loại sự kiện, thời điểm, `correlation_id`, đối tượng; không chi tiết.

*Kiểm chứng:* test bảng đối chiếu NK-04 (mức độ); không lời gọi nào truyền `MucDo` từ module ngoài NhatKy; `TepCoMalware` → outbox NhatKy đúng 1 event cảnh báo, ThongBao tạo thông điệp cho mọi chủ thể `QuanTriAnNinh`, không cho chủ thể khác (kể cả `KiemToanVien`); `KiemTraToanVenThatBai` → đúng 1 thông điệp mỗi chủ thể có `QuanTriAnNinh` hoặc `KiemToanVien`, không ai khác.

**NK-06 (BẮT BUỘC) — Đường ghi sự kiện an ninh.**
1. **Outbox (O):** sự kiện trong luồng **có lưu thay đổi dữ liệu** vào outbox module phát trong **cùng** `SaveChangesAsync` (KTB-OB-01). Kiểu integration event dùng chung khai báo trong `BaseAuth.Foundation.Contracts` (tên chờ từ điển — mục 13 dòng 5).
2. **Port (P):** sự kiện khi **không có thay đổi dữ liệu nào được lưu** (từ chối truy cập, xem đầy đủ dữ liệu cá nhân, đăng nhập thất bại không tăng bộ đếm) đi qua port (KTB-GT-08). Port ghi **đồng bộ** trong giao dịch riêng của `NhatKyDbContext` trước khi trả response. Ghi thất bại → exception, request trả `500` (đóng khi lỗi) và log `Error` chứa toàn bộ trường sự kiện (NK-19).
3. **Trực tiếp (N):** sự kiện do chính NhatKy tạo, thành phần ghi chèn trực tiếp.
4. Không module nào ghi schema `nhat_ky` bằng cách khác (KTB-GT-02); không gọi thành phần ghi trực tiếp ngoài hai đường O, P.
5. **Host BFF** không có DB (KTB-BFF-01); ghi log `Warning` (NK-11, có `CorrelationId`, địa chỉ IP) cho đúng bốn sự việc: `X-CSRF-TOKEN` thiếu/không khớp; callback OIDC lỗi (state/nonce không hợp lệ, lỗi từ máy chủ ủy quyền); làm mới token thất bại dẫn tới hủy phiên BFF; route quản trị bị chặn do `DiaChiIp` ngoài địa chỉ mạng quản trị (BM-TQ-06, QD-028).
6. **Giới hạn `TuChoiTruyCap` theo chủ thể** (Foundation, cùng chỗ phát sinh #20):
   - Mỗi bản sao Api đếm `TuChoiTruyCap` đã ghi cho từng chủ thể (`loai_chu_the`, `chu_the_id`) trong cửa sổ cố định 60 giây. Đạt ngưỡng (mặc định 60; Options Foundation, khóa cấu hình theo DT-KHAC-06, validator chỉ nhận 10–600), **mọi** request tiếp theo của chủ thể đó tới hết cửa sổ — bất kể endpoint, bất kể đối tượng route có tồn tại — trả `429` `HeThong.RateLimit.ViPham` kèm `Retry-After` = số giây còn lại; kiểm ngay sau xác thực, trước phân quyền, handler, phạm vi dữ liệu (để `429` không phân biệt đối tượng tồn tại ngoài phạm vi với không tồn tại — API-12).
   - Request bị chặn không sinh `TuChoiTruyCap`; mỗi (chủ thể, cửa sổ) bị chặn ghi đúng một log `Warning` nêu `ChuTheId`, `LoaiChuThe`, số đếm.
   - Đếm trong bộ nhớ từng bản sao (tổng tối đa = số bản sao × ngưỡng/phút/chủ thể); rủi ro còn lại (≥ 100 chủ thể đã xác thực cùng tấn công mới làm nghẽn bảng an ninh một bản sao, với mục tiêu NK-15 m.7) được ghi nhận; phát hiện qua `Warning` trên SIEM.

*Kiểm chứng:* handler lỗi sau khi đưa #5 vào outbox, trước commit → không bản ghi `KhoaTaiKhoan`; port luôn ném exception → request bị từ chối quyền hạn trả `500`, log `Error` chứa `LoaiSuKien = TuChoiTruyCap`; KTB-AT-13 và test kiến trúc (tham chiếu project, KTB-GT-02) chặn module khác ghi `nhat_ky` — không phải DB, vì không tách role theo module (QD-024); CSDL-26 và NK-14 chặn sửa/xóa bản ghi đã ghi; `BaseAuth.Bff.IntegrationTests`: `POST /api/…` sai `X-CSRF-TOKEN` → đúng 1 log `Warning` có `CorrelationId`; m.6 (ngưỡng 10, `FakeTimeProvider`): 10 lần `403` → 10 sự kiện; request thứ 11 tới endpoint **có** quyền và tới đối tượng ngoài phạm vi đều `429` có `Retry-After`, không thêm sự kiện, đúng 1 log `Warning`; sau 60 giây request có quyền trả `200`; chủ thể khác không bị ảnh hưởng.

## 4. Nhật ký kiểm toán

**NK-07 (BẮT BUỘC) — Phạm vi ghi nhật ký kiểm toán.**
1. **Mọi thay đổi entity** của bảng của ta (CSDL mục 0) lưu qua `SaveChangesAsync`: thêm, cập nhật, xóa mềm, khôi phục, xóa vật lý — trừ bảng loại trừ và thay đổi chỉ gồm cột bỏ qua. Mọi nguồn: command endpoint, tác vụ nền, handler integration event, seed (CSDL-25).
2. **Mọi command thành công không đổi entity** (`ChayNgay`, `Xuat…`, `KiemTraToanVen…`, `GuiLai` chỉ đặt lịch) sinh đúng một bản ghi (NK-08 dòng "Command không đổi entity").
3. **Mọi command thất bại** theo NK-09.
4. **`ExecuteUpdate`/`ExecuteDelete`** chỉ dùng trong slice/tác vụ `DonDep…` (CSDL-07) và điền dữ liệu theo lô (CSDL-24); mỗi lần gọi kèm một bản ghi tổng hợp qua API Foundation trong cùng giao dịch: `hanh_dong` = `DonDep` (hoặc động từ tác vụ điền dữ liệu), `loai_doi_tuong`/`doi_tuong_id` = `NULL`, `gia_tri_moi` = `{"loaiDoiTuong":"<KhaiNiem>","soBanGhi":<số dòng>}`.
5. **Query, `GET`** không ghi kiểm toán (API mục 2); xem dữ liệu cá nhân đầy đủ là #21.

Bảng loại trừ (đóng; thêm bảng phải sửa tài liệu này trước):
- Outbox, inbox, idempotency mọi schema (CSDL-20).
- `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh`.
- Bảng Quartz.NET trong `tac_vu_nen`, `tac_vu_nen.lan_chay`.
- `data_protection_keys`.
- `dinh_danh.identity_user_token` (đã có #9–#12).
- `dinh_danh.openiddict_token`, `dinh_danh.openiddict_authorization` (đã có #1, #3, #13).
- `dinh_danh.phien_dang_nhap`, `dinh_danh.thiet_bi` (đã có #1, #3, #13).

Cột bỏ qua (thay đổi chỉ gồm các cột này không sinh bản ghi; khi có thay đổi khác, chúng cũng không xuất hiện trong giá trị cũ/mới): `thoi_diem_tao`, `tao_boi_id`, `thoi_diem_cap_nhat`, `cap_nhat_boi_id`, `thoi_diem_xoa`, `xoa_boi_id`; `xmin`; Identity `security_stamp`, `concurrency_stamp`, `access_failed_count`, `lockout_end` (đã có #2, #4, #6).

*Kiểm chứng:* integration test duyệt mọi entity type mọi `DbContext`: tập entity ngoài loại trừ = tập interceptor kiểm toán xử lý (cấu hình loại trừ là hằng đối chiếu bảng trên); mỗi module: tạo, cập nhật, xóa, khôi phục một aggregate root → mỗi thao tác có bản ghi; đăng nhập sai một lần → không bản ghi kiểm toán; test tìm chuỗi — mọi `ExecuteUpdate`/`ExecuteDelete` nằm trong slice `DonDep…` hoặc lớp điền dữ liệu và cùng phương thức có bản ghi tổng hợp.

**NK-08 (BẮT BUỘC) — Nội dung bản ghi kiểm toán.** Ai, khi nào, từ đâu: cột NK-02. Mỗi entity thay đổi trong một lần lưu sinh **một** bản ghi.

| Trường hợp | `hanh_dong` | `loai_doi_tuong` / `doi_tuong_id` | `gia_tri_cu` | `gia_tri_moi` |
|---|---|---|---|---|
| Thêm | Động từ command đang chạy | Tên kiểu entity (định danh code khái niệm: `VaiTro`, `VaiTroQuyenHan`) / Id | `NULL` | Mọi thuộc tính được kiểm toán |
| Cập nhật | như trên | như trên | Chỉ thuộc tính **đã đổi**, giá trị trước | Chỉ thuộc tính đã đổi, giá trị sau |
| Xóa mềm (`da_xoa` false → true) | như trên | như trên | Mọi thuộc tính được kiểm toán, trước | `{"daXoa":true}` |
| Khôi phục (true → false) | như trên | như trên | `{"daXoa":true}` | `{"daXoa":false}` |
| Xóa vật lý | như trên | như trên | Mọi thuộc tính được kiểm toán, trước | `NULL` |
| Command không đổi entity (NK-07 m.2) | Động từ command | Khái niệm slice / Id trong command nếu có thuộc tính Id của khái niệm đó, ngược lại `NULL`/`NULL` | `NULL` | Thuộc tính command (đã che, đã loại bí mật) |
| Thất bại (NK-09) | Động từ command | như dòng trên | `NULL` | như dòng trên |

- **Động từ:** từ tên kiểu command `<DongTu><KhaiNiem>Command` (`dat-ten.md` bảng 6.3), khớp **tiền tố dài nhất** với danh sách động từ chuẩn (từ điển 3.10 + từ điển dự án); `KhaiNiem` là phần còn lại. Ngoài command (handler integration event, seed): thêm → `Tao`, cập nhật → `CapNhat`, xóa mềm/vật lý → `Xoa`, khôi phục → `KhoiPhuc`.
- **Khóa JSON** = tên thuộc tính C# camelCase (`ten`, `laVaiTroHeThong`, `daXoa`); Id kiểu mạnh ghi `Guid`.
- **JSON chuẩn hóa** (cũng cho chi tiết sự kiện an ninh): một đối tượng; khóa sắp xếp ordinal theo byte tăng dần; không khoảng trắng thừa; UTF-8; `JavaScriptEncoder.UnsafeRelaxedJsonEscaping`; nội dung không bao giờ chèn vào HTML ngoài escape của Angular. Giá trị: chuỗi; số `CultureInfo.InvariantCulture`; `true`/`false`; `null`; `DateTimeOffset` `yyyy-MM-ddTHH:mm:ss.ffffffZ` (API-19); `DateOnly` `yyyy-MM-dd`; enum bằng tên; `Guid` chữ thường có gạch nối. Chuỗi JSON tạo **một lần ở module phát**, lưu nguyên byte (CSDL-19); không ai phân tích rồi tuần tự hóa lại.
- **Che dữ liệu cá nhân:** thuộc tính dữ liệu cá nhân (CSDL-16) ghi dạng đã che theo quy tắc `Masking`; quy tắc "không che" ghi đầy đủ. Thuộc tính `FieldEncryption` (CSDL-17) ghi bản rõ **đã che**, không bao giờ bản mã hay bản rõ đầy đủ. Che ở module phát **trước** khi vào outbox: outbox, inbox, hai bảng, log không chứa dữ liệu chưa che (KTB-GT-06).
- **Loại bí mật:** thuộc tính bí mật (CSDL-18: mật khẩu, băm mật khẩu, `Hash` API key, client secret, khóa TOTP, recovery code, token, khóa) **không xuất hiện** (bỏ hẳn khóa, không ghi ký tự che), kể cả là thuộc tính command. Nhận diện bằng attribute đánh dấu bí mật `BiMatAttribute` của `Foundation.Domain` (hoặc `UseBiMat` ở cấu hình model; `GD2-BB-05`, CH-55) và danh sách tên NK-13.
- Không cắt bớt giá trị (độ dài đã giới hạn bởi CSDL-11, API-18).
- ❌ `{"email":"an.nguyen@vidu.vn"}` (chưa che); ❌ `{"matKhau":"***"}` (phải bỏ khóa); ❌ ghi toàn entity khi chỉ một thuộc tính đổi.

*Kiểm chứng:* unit test bộ tạo bản ghi (Foundation) với entity thử (thuộc tính thường, từng quy tắc che, `FieldEncryption`, bí mật): đúng bảng trên, khóa ordinal, không khóa bí mật, dữ liệu cá nhân đã che; unit test tách động từ (`KhoiPhucVaiTroCommand` → `KhoiPhuc`/`VaiTro`; `TaoLaiRecoveryCodeCommand` → `TaoLai`/`RecoveryCode`, không phải `Tao`); integration test DoD dòng 10 của `00-nguyen-tac-lam-viec.md` cho mỗi command; integration test giá trị canh gác NK-13.

**NK-09 (BẮT BUỘC) — Command thất bại.**
- Command **đã qua** xác thực, quyền hạn, validator nhưng handler trả `Result` lỗi (`404`, `409`, `412`, `422` theo API-06) sinh bản ghi `ket_qua = 'ThatBai'`, `loi` = mã lỗi, nội dung theo NK-08 dòng "Thất bại".
- Không ghi cho: `400` validation, `401`, `403`/`404` do phạm vi dữ liệu (đã là #20), `429`, `500` (log `Error` có `correlation_id`).
- Cơ chế: pipeline behavior Foundation, sau khi handler trả lỗi và giao dịch handler kết thúc không lưu, tạo **scope DI mới** (change tracker sạch), đưa bản ghi vào outbox module sở hữu command và lưu (chỉ dòng outbox). Cùng cơ chế cho "Command không đổi entity" (NK-07 m.2).

*Kiểm chứng:* `TaoVaiTro` mã đã tồn tại → `409` + `ThatBai`, `loi = 'PhanQuyen.VaiTro.MaDaTonTai'`, DB không có vai trò mới; `PUT` với `If-Match` cũ → `412` + `ThatBai` mã `HeThong.ConcurrencyToken.XungDot`; thiếu trường bắt buộc → `400`, không bản ghi; endpoint ném exception → `500`, không bản ghi.

**NK-10 (BẮT BUỘC) — Cơ chế ghi: chụp ở module phát, giao qua outbox, chèn tuần tự ở NhatKy.**
1. Interceptor `SaveChanges` Foundation (KTB-BB-01), **sau** khi áp cột kiểm toán chuẩn và chuyển xóa mềm, duyệt change tracker, tạo bản ghi theo NK-07, 08 và đưa **một** integration event kiểm toán (danh sách bản ghi theo thứ tự duyệt; tên kiểu chờ từ điển — mục 13 dòng 5) vào outbox trong cùng lần lưu (ADR-0010).
2. Handler NhatKy (qua inbox, KTB-OB-04) giao toàn bộ bản ghi của event cho thành phần ghi thành **một** lô: một giao dịch `READ COMMITTED` trên `NhatKyDbContext` theo NK-15 m.2, lưu kèm dòng inbox, commit. Không làm việc gì khác (không gọi ngoài, không đọc module khác).
3. Thành phần ghi là **lớp duy nhất** gọi `Add` trên `DbSet` hai bảng và lấy khóa tư vấn `(2020, …)`; dùng bởi handler outbox, port (NK-06) và mã NhatKy (đường N). Chèn chỉ qua `Add` + `SaveChangesAsync`; cấm `COPY`, `INSERT … SELECT`, `ExecuteSql`/`ExecuteSqlRaw`, `ExecuteUpdate` vào hai bảng.
4. `so_thu_tu` là thứ tự **chèn** (chuỗi băm); `thoi_diem_tao` là thời điểm **sự việc**. Giao diện tra cứu sắp mặc định `thoi_diem_tao` giảm dần; kiểm tra toàn vẹn dùng `so_thu_tu`.
5. Độ trễ ghi = độ trễ giao outbox (`Foundation:Outbox:…`); bản ghi chưa giao an toàn trong outbox module phát.

*Kiểm chứng:* `GD3-NHATKY-01`: 1 000 bản ghi gửi đồng thời từ 4 luồng (outbox và port) → `so_thu_tu` liên tục 1..1 000, chuỗi băm hợp lệ theo NK-16; test thông lượng đạt NK-15 m.7 (in số đo ra kết quả CI); giao lại cùng event hai lần → số dòng không đổi; test kiến trúc — chỉ một kiểu trong `BaseAuth.Modules.NhatKy.Infrastructure` gọi `DbSet<NhatKyKiemToan>.Add`/`DbSet<NhatKyAnNinh>.Add`; test tìm chuỗi — không `COPY`, `INSERT INTO nhat_ky.` ngoài migration NhatKy.

## 5. Nhật ký ứng dụng

**NK-11 (BẮT BUỘC) — Serilog, JSON ra stdout.**
- Ghi log qua `ILogger<T>` bằng phương thức `LoggerMessage` (`dat-ten.md` bảng 6.3 "Logging": `Log<MoTaSuKien>`, placeholder PascalCase); cấm `Serilog.Log` tĩnh, `Console.Write*`, `Debug.Write*`, `Trace.Write*`. Ngoại lệ duy nhất: `Program.cs` của `Api`, `Bff` dùng `Serilog.Log` tạo bootstrap logger (`CreateBootstrapLogger`) cùng formatter JSON. Thông điệp tiếng Việt có dấu (DT-NEN-05); thu thập lọc theo **thuộc tính**, không theo văn bản.
- Serilog là provider duy nhất của `Api`, `Bff` (`AddSerilog`), section `Serilog` (DT-KHAC-06). Sink bắt buộc: Console `CompactJsonFormatter` (CLEF, `Apache-2.0`), mỗi bản ghi một dòng JSON, `@t` UTC ISO 8601 hậu tố `Z`. Sink OTLP (Serilog.Sinks.OpenTelemetry, `Apache-2.0`) bật khi `OpenTelemetry` có địa chỉ exporter. **Cấm** sink tệp trong container (`CD3-MC-03`) và sink ghi PostgreSQL.
- Enricher bắt buộc: `CorrelationId` (log scope `CorrelationIdMiddleware`, API-17), `TraceId`, `SpanId` (`Activity.Current`), `ChuTheId`, `LoaiChuThe` (Id, không tên — `GD2-BB-06`), tên ứng dụng (`Api`/`Bff`), môi trường, phiên bản ứng dụng (tag SemVer image).
- **Log request** (1 bản ghi/request, `UseSerilogRequestLogging`, KTB-HOST-02 bước 3) chứa đúng trường nhóm "truy cập phần mềm" (`CD3-UD-12`): thời điểm UTC, `CorrelationId`, `ChuTheId`/`LoaiChuThe` (điền khi hoàn tất request qua `EnrichDiagnosticContext`), `DiaChiIp`, phương thức HTTP, route template và đường dẫn **không query string**, mã trạng thái, thời lượng (ms). Không ghi thân request/response, query string, header (trừ `User-Agent` trong trường riêng). `/health/live`, `/health/ready` không ghi log request.
- **Đối chiếu `CD3-TC-25`** (TCVN 14423 5.8.2.1 — **CẦN XÁC MINH hiệu lực**, ma trận 3.2; căn cứ đã chốt TCVN 11930:2017 qua `CD3-UD-12`): nguồn = `DiaChiIp`; đích = tên ứng dụng + route template + đường dẫn (không ghi IP/cổng máy chủ, ADR-0018); tài khoản đích = `ChuTheId` + `LoaiChuThe` (chưa xác thực để trống; luồng đăng nhập: tài khoản bị nhắm ở đối tượng #1, #2, nối bằng `CorrelationId`); thời điểm = `@t`; hành vi = phương thức HTTP, route template, mã trạng thái.
- Exception ghi bằng tham số `Exception` của `LoggerMessage`; thông điệp không chứa giá trị dữ liệu nhờ CSDL-27 (`Include Error Detail=false`) và NK-13. `SelfLog` Serilog ghi stderr.

*Kiểm chứng:* BannedApiAnalyzers `RS0030` cấm `Serilog.Log` (`#pragma warning disable RS0030` chỉ trong `Program.cs` hai host, quanh bootstrap logger), `Console.Write*`, `Debug.Write*`, `Trace.Write*` (trừ project test); `CA2254`, `CA1848` mức lỗi; integration test chụp stdout: mỗi dòng JSON hợp lệ, `@t` khớp `^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$`, có `CorrelationId`, `TraceId`; `GET /api/v1/phan-quyen/vai-tro?q=bimat-canh-gac` → bản ghi request đủ năm trường `CD3-TC-25`, không chứa `bimat-canh-gac`; test đọc `appsettings*.json` — không sink `File`.

**NK-12 (BẮT BUỘC) — OpenTelemetry.**
- `BaseAuth.ServiceDefaults` (KTB-BFF-03) cấu hình OpenTelemetry .NET SDK (`Apache-2.0`): trace và metric xuất OTLP khi có exporter; nguồn trace: ASP.NET Core, `HttpClient`, YARP chuyển tiếp Bff → Api (span Bff và Api cùng trace), Npgsql qua `AddSource("Npgsql")` (không thêm `Npgsql.OpenTelemetry` — giấy phép `PostgreSQL` ngoài tập D của ADR-0007), `ActivitySource` từng module (DT-KHAC-09); metric: ASP.NET Core, `HttpClient`, runtime .NET, `Meter` từng module. Chỉ gói phát hành ổn định (không `-beta`, `-rc`).
- W3C `traceparent` lan truyền BFF → Api và mọi `HttpClient` đi ra; `CorrelationId` là tag `Activity` (API-17 m.3).
- Tag span không chứa dữ liệu cá nhân (ngoài Id) và bí mật: `url.query` thay bằng rỗng, không ghi thân request, không ghi giá trị tham số SQL.
- Lấy mẫu `ParentBased(TraceIdRatioBased(tỷ lệ))`, tỷ lệ qua section `OpenTelemetry`, mặc định 1,0. Metric không lấy mẫu.
- Metric bắt buộc của NhatKy (DT-KHAC-09): counter `baseauth.nhat_ky.so_su_kien_an_ninh` (tag `loai_su_kien`, `muc_do`) tăng mỗi dòng bảng an ninh; counter `baseauth.nhat_ky.so_ban_ghi_kiem_toan` (tag `ket_qua`) tăng mỗi dòng bảng kiểm toán. Đơn vị triển khai cảnh báo khi `so_su_kien_an_ninh{muc_do="NghiemTrong"}` tăng.

*Kiểm chứng:* exporter trong bộ nhớ: request qua BFF tới Api tạo một trace có span Bff, Api, Npgsql cùng `TraceId`; span HTTP `?q=bimat-canh-gac` không chứa giá trị đó; `MeterListener` thấy hai counter tăng đúng; test đọc `src/backend/Directory.Packages.props`: mọi `PackageVersion` có `Include` bắt đầu `OpenTelemetry` hoặc `Serilog.Sinks.OpenTelemetry` có `Version` không chứa `-`.

**NK-13 (BẮT BUỘC) — Trường cấm ghi.** Áp dụng cho log ứng dụng, tag trace, hai bảng, chi tiết sự kiện, giá trị cũ/mới, outbox/inbox, thông điệp exception tự tạo, ProblemDetails.

| Nhóm | Cấm ghi | Được ghi thay thế |
|---|---|---|
| Thông tin xác thực | Mật khẩu (kể cả sai), băm mật khẩu, mã TOTP, khóa TOTP, recovery code, OTP SMS/email, assertion/attestation WebAuthn, client secret | Cách thức xác thực, kết quả |
| Token và phiên | Access/refresh/ID token, authorization code, token đặt lại mật khẩu/xác nhận email và liên kết chứa chúng, cookie (`__Host-<maduan>-bff`, `__Host-<maduan>-csrf`), `X-CSRF-TOKEN`, ticket phiên BFF | `phienDangNhapId`, `clientId` |
| API key | Giá trị đầy đủ, `Hash` | `tienTo` |
| Header | `Authorization`, `Cookie`, `Set-Cookie`, `Proxy-Authorization`; mọi header khác trừ `User-Agent` (trường riêng), `X-Correlation-Id` hợp lệ (→ `CorrelationId`), `X-Forwarded-For` (chỉ tính `DiaChiIp`, không nguyên văn) | `UserAgent`, `CorrelationId`, `DiaChiIp` |
| Khóa và cấu hình bí mật | Khóa Data Protection, khóa `FieldEncryption`, chứng thư/khóa ký token, chuỗi kết nối, mật khẩu SMTP, khóa SMS, mọi giá trị biến môi trường/tệp secret (DT-TK-04) | Tên khóa cấu hình |
| Nội dung request/response | Thân, query string, tệp tải lên | Route template, mã trạng thái, kích thước |
| Dữ liệu cá nhân | Giá trị chưa che của thuộc tính dữ liệu cá nhân (CSDL-16); mọi `DuLieuCaNhanNhayCam`; tên đăng nhập nhập vào khi đăng nhập thất bại với tài khoản không tồn tại | Id; giá trị đã che trong kiểm toán (NK-08); `DiaChiIp`, user agent đầy đủ (CSDL-16 cho phép) |
| Dữ liệu SQL | Giá trị tham số SQL, nội dung dòng trong lỗi Npgsql | Câu lệnh có placeholder (chỉ trong trace) |

Cơ chế bắt buộc (đủ cả ba):
1. **Không đưa vào từ đầu:** log request không thân/query/header (NK-11); kiểm toán bỏ khóa bí mật (NK-08); chi tiết sự kiện là tập khóa đóng (NK-04).
2. **Destructuring Serilog** (Foundation, `GD2-BB-05`, `GD2-BB-06`): đối tượng ghi bằng `{@…}` có thuộc tính đánh dấu dữ liệu cá nhân → che; đánh dấu bí mật (`BiMatAttribute`) hoặc thuộc tính `DuLieuCaNhanNhayCam` hoặc tên (không phân biệt hoa thường) chứa `password`, `matkhau`, `secret`, `token`, `apikey`, `authorization`, `cookie`, `recoverycode`, `otp`, `totp`, `csrf` → giá trị `***`. Chỉ là lưới an toàn; quy tắc vẫn là chỉ ghi Id, không ghi cả DTO.
3. **Chống chèn log:** giá trị người dùng chỉ vào log dạng thuộc tính của template hằng (CA2254), không nối vào thông điệp; formatter JSON thoát xuống dòng và ký tự điều khiển. `X-Correlation-Id` không hợp lệ không ghi (API-17 m.2).

*Kiểm chứng:* integration test "giá trị canh gác" (chung CSDL-18): chạy đăng nhập (đúng, sai mật khẩu, tài khoản không tồn tại với tên canh gác), đăng ký TOTP, tạo lại recovery code, tạo API key, quên/đặt lại mật khẩu, đổi email, gọi API với `Authorization`, cookie, `X-CSRF-TOKEN` mang giá trị canh gác; tìm trong stdout Api và Bff, span/log exporter trong bộ nhớ, mọi dòng hai bảng, mọi dòng outbox/inbox → không có; unit test destructuring với `MatKhauMoi`, `ClientSecret`, `Email` → hai giá trị đầu `***`, email đã che.

## 6. Chống sửa đổi

Cơ chế quyết ở ADR-0020 (phương án B, QĐ 1–12): quyền chỉ thêm + `so_thu_tu` liên tục + chuỗi băm SHA-256 + điểm neo ngoài DB + kiểm tra toàn vẹn định kỳ. Không HMAC, không hệ thống ngoài làm nguồn chính. Ký số: base cung cấp port ký số ở Foundation (`GD2-BB-05`), không cài đặt mặc định; dùng ký tệp xuất nhật ký khi dự án cài đặt (QD-029, CH-40); dấu thời gian RFC 3161 cho điểm neo không thuộc base (bổ sung được không đổi cấu trúc bảng).

**Điểm neo** (tên chờ từ điển — mục 13 dòng 11; ADR-0020 QĐ 8) = bộ ba (khái niệm bảng `NhatKyKiemToan`/`NhatKyAnNinh`; `so_thu_tu` một dòng; `hash` dòng đó) kèm thời điểm lấy, lưu nơi người có quyền DB không sửa được. Base tạo điểm neo ở ba chỗ: log điểm neo sau mỗi lần kiểm tra đạt (NK-16 m.4), dòng cuối mỗi tệp xuất (NK-17 m.4), bản sao từng dòng ra SIEM (NK-19). Dùng ở NK-16 m.2 bước 5, m.5.

**NK-14 (BẮT BUỘC) — Chỉ cho phép thêm: quyền DB và ba trigger mỗi bảng (ADR-0020 QĐ 2, 3, 7).**
1. **Quyền:** role ứng dụng chỉ `SELECT`, `INSERT` hai bảng (CSDL-26); migration NhatKy chạy `REVOKE UPDATE, DELETE, TRUNCATE ON nhat_ky.nhat_ky_kiem_toan, nhat_ky.nhat_ky_an_ninh FROM <role ứng dụng>` ngay sau tạo bảng (ghi đè default privileges CSDL-26); không cấp `TRIGGER`, `REFERENCES`.
2. **Trigger chặn sửa/xóa:** mỗi bảng hai trigger cùng gọi `nhat_ky.fn_chong_sua_doi_nhat_ky()`: `trg_<bang>_chong_sua_doi` (mức hàng, `BEFORE UPDATE OR DELETE`); `trg_<bang>_chong_truncate` (mức câu lệnh, `BEFORE TRUNCATE`). Hàm `RAISE EXCEPTION` `ERRCODE = 'insufficient_privilege'` (`42501`), thông điệp nêu `TG_TABLE_NAME`, `TG_OP`. Áp dụng mọi tài khoản kể cả chủ sở hữu. `UPDATE`/`DELETE` không khớp dòng nào không kích hoạt trigger mức hàng (chấp nhận: không dữ liệu nào bị đổi).
3. **Trigger kiểm liên kết khi chèn:** `trg_<bang>_kiem_tra_so_thu_tu` (mức hàng, `BEFORE INSERT`) gọi `nhat_ky.fn_kiem_tra_so_thu_tu_<bang>()` (NK-15 m.4); chỉ **kiểm** và từ chối, không gán/sửa giá trị.
4. Mỗi bảng có **đúng ba** trigger do ta tạo (tên ở NK-15 m.1). Không đường sửa/xóa trong ứng dụng (NK-18).
5. Lớp này **ngăn** role ứng dụng và lỗi lập trình; role sở hữu (`ALTER TABLE … DISABLE TRIGGER`) và superuser vượt được — **phát hiện** bởi NK-15, NK-16 (kể cả kiểm trigger còn bật) và điểm neo ngoài DB.

*Kiểm chứng:* Testcontainers, script `deploy/postgres/`, migration bằng role migration: role ứng dụng `UPDATE`/`DELETE`/`TRUNCATE` mỗi bảng → `42501`; role migration `UPDATE <bảng> SET user_agent = 'x' WHERE so_thu_tu = 1`, `DELETE … WHERE so_thu_tu = 1`, `TRUNCATE <bảng>` → `42501` có tên bảng (từ trigger, không từ quyền); `has_table_privilege(<role ứng dụng>, '<bảng>', 'UPDATE'|'DELETE'|'TRUNCATE')` đều `false`; `pg_trigger` (bỏ `tgisinternal`) có **đúng ba** trigger mỗi bảng, đúng tên NK-15 m.1, `tgenabled = 'O'`, `tgtype` khớp: `…_chong_sua_doi` hàng/`BEFORE`/`UPDATE`+`DELETE`; `…_chong_truncate` câu lệnh/`BEFORE`/`TRUNCATE`; `…_kiem_tra_so_thu_tu` hàng/`BEFORE`/`INSERT`.

**NK-15 (BẮT BUỘC) — Số thứ tự liên tục và chuỗi băm: thành phần ghi tính dưới khóa tư vấn, trigger chỉ kiểm (ADR-0020 QĐ 4–7).**

1. **Đối tượng DB** (migration NhatKy bằng `migrationBuilder.Sql` — KTB-DL-04, CSDL-21; tên theo DT-DB-05; là toàn bộ tên hàm/trigger NhatKy mà CSDL-02 dẫn):
   - `nhat_ky.fn_chong_sua_doi_nhat_ky()`.
   - `trg_nhat_ky_kiem_toan_chong_sua_doi` / `trg_nhat_ky_an_ninh_chong_sua_doi`; `trg_nhat_ky_kiem_toan_chong_truncate` / `trg_nhat_ky_an_ninh_chong_truncate`.
   - `nhat_ky.fn_kiem_tra_so_thu_tu_nhat_ky_kiem_toan()` / `nhat_ky.fn_kiem_tra_so_thu_tu_nhat_ky_an_ninh()`; `trg_nhat_ky_kiem_toan_kiem_tra_so_thu_tu` / `trg_nhat_ky_an_ninh_kiem_tra_so_thu_tu`.
   - Hàm đọc đồng hồ DB (NK-20): `nhat_ky.fn_lay_thoi_diem_hien_tai()`.

2. **Thuật toán ghi** (ADR-0020 QĐ 6) — thành phần ghi (NK-10) làm cho **mỗi giao dịch ghi** (một lô: bản ghi của một integration event — O; hoặc một bản ghi của port — P, hay NhatKy — N):
   1. Mở giao dịch `NhatKyDbContext` với `IsolationLevel.ReadCommitted` tường minh.
   2. Khóa tư vấn mức giao dịch: `SELECT pg_advisory_xact_lock(2020, 1)` trước khi ghi bảng kiểm toán, `(2020, 2)` trước bảng an ninh; lô ghi cả hai lấy `(2020, 1)` rồi `(2020, 2)` (tránh deadlock). Khóa giữ tới hết giao dịch, tuần tự hóa mọi lần ghi cùng bảng trên mọi bản sao Api, tự nhả khi commit/rollback. Dạng hai khóa `int4` với khóa thứ nhất `2020` **dành riêng** NhatKy; thành phần khác không dùng dạng đó (dạng một khóa `bigint` của seeder — CSDL-25 — không giao).
   3. Đọc dòng cuối từng bảng: `SELECT so_thu_tu, hash FROM <bảng> ORDER BY so_thu_tu DESC LIMIT 1` (qua `ix_<bang>_so_thu_tu`), **sau** khi có khóa.
   4. Mỗi bản ghi theo thứ tự trong lô: `SoThuTu` = dòng cuối + 1 (rỗng: `1`); `BanGhiTruocHash` = `hash` dòng cuối (rỗng: 64 ký tự `0`); cột phiên bản = phiên bản hiện hành (base 1.x: `1`); `Hash` = SHA-256 của chuỗi chuẩn hóa (m.3) UTF-8, hex chữ thường (CSDL-03). Bản ghi vừa tính thành "dòng cuối" cho bản kế tiếp cùng bảng.
   5. `Add`, `SaveChangesAsync` (O kèm dòng inbox), commit. Lỗi bất kỳ → rollback cả lô (O: inbox giao lại; P: `500` theo NK-06 m.2).

   Bốn cột `so_thu_tu`, `ban_ghi_truoc_hash`, `hash`, phiên bản là giá trị ứng dụng gửi (`ValueGeneratedNever()`, NK-02); trigger không sửa `NEW`; entity sau commit **bằng** DB, dùng cho NK-19.

3. **Dạng chuẩn hóa phiên bản 1** (ADR-0020 QĐ 5) = nối các trường theo thứ tự bảng dưới; mỗi trường mã hóa `<n>:<v>,` với `<v>` là văn bản trường theo kiểu giá trị, `<n>` là số byte UTF-8 của `<v>` (thập phân); `NULL` → `-1:,`.

| Thứ tự | Bảng kiểm toán | Bảng an ninh |
|---|---|---|
| 0 | hằng `nhat_ky_kiem_toan` | hằng `nhat_ky_an_ninh` |
| 1–4 | cột phiên bản, `id`, `so_thu_tu`, `thoi_diem_tao` | như kiểm toán |
| 5 | `chu_the_id` | `loai_su_kien` |
| 6 | `loai_chu_the` | `muc_do` |
| 7 | `hanh_dong` | `chu_the_id` |
| 8 | `loai_doi_tuong` | `loai_chu_the` |
| 9 | `doi_tuong_id` | `loai_doi_tuong` |
| 10 | `gia_tri_cu` | `doi_tuong_id` |
| 11 | `gia_tri_moi` | cột chi tiết sự kiện |
| 12 | `ket_qua` | `correlation_id` |
| 13 | `loi` | `dia_chi_ip` |
| 14 | `correlation_id` | `user_agent` |
| 15 | `dia_chi_ip` | `ban_ghi_truoc_hash` |
| 16 | `user_agent` | — |
| 17 | `ban_ghi_truoc_hash` | — |

   Kiểu giá trị → văn bản `<v>`:
   - `Guid`: `ToString("D")` (36 ký tự, chữ thường, gạch nối).
   - `long`, `short` (`so_thu_tu`, phiên bản): `ToString(CultureInfo.InvariantCulture)`.
   - `DateTimeOffset` (`thoi_diem_tao`): UTC, `yyyy-MM-ddTHH:mm:ss.ffffffZ`, `InvariantCulture`; phải là bội 1 micro giây (CSDL-09); gặp giá trị không tròn thì ném exception, không tự làm tròn.
   - `IPAddress` (`dia_chi_ip`): `ToString()` của địa chỉ đã chuẩn hóa NK-02 (IPv4 ánh xạ IPv6 → IPv4, không scope id); IPv6 dạng rút gọn RFC 5952 của `IPAddress.ToString()`.
   - `string` (văn bản, JSON, enum lưu bằng tên): nguyên văn, không chuẩn hóa Unicode, không cắt khoảng trắng; JSON là chuỗi tạo một lần ở module phát (NK-08).

   Dạng chuẩn hóa cài **một lần**, hàm thuần (không I/O) trong NhatKy, dùng chung bởi thành phần ghi, bộ kiểm tra (NK-16), bộ xuất (NK-17). Bộ kiểm tra đọc qua Npgsql vào đúng kiểu .NET ở bảng trên (`inet` → `IPAddress`, `timestamptz` → UTC) rồi gọi cùng hàm. `<v>` cũng là văn bản ô tệp xuất (NK-17 m.4). Mục này là **chuẩn**: bộ kiểm tra độc lập theo đặc tả phải cho cùng kết quả với vector m.6; mã lệch đặc tả là lỗi của mã.

4. **Trigger kiểm liên kết** (ADR-0020 QĐ 7; hàm `VOLATILE`, `SECURITY INVOKER`, `SET search_path = pg_catalog, nhat_ky`):
   1. `current_setting('transaction_isolation') <> 'read committed'` → `RAISE EXCEPTION`.
   2. Đọc dòng cuối bằng câu lệnh m.2 bước 3 (thấy cả dòng chính giao dịch này đã chèn trước, kể cả trong cùng lô).
   3. `NEW.so_thu_tu` khác dòng cuối + 1 (rỗng: khác `1`) → `RAISE EXCEPTION` `ERRCODE = 'check_violation'` (`23514`), thông điệp nêu tên bảng và hai giá trị; `NEW.ban_ghi_truoc_hash` khác `hash` dòng cuối (rỗng: khác 64 ký tự `0`) → `23514` tương tự.
   4. `RETURN NEW` không đổi. Trigger **không** tính lại `hash` và **không** lấy khóa tư vấn (hai lần chèn đồng thời không qua khóa → unique index `ix_<bang>_so_thu_tu` từ chối lần commit sau). Dòng chèn SQL tay (role ứng dụng) có liên kết đúng nhưng `hash` sai lọt trigger và bị NK-16 báo `HashKhongHopLe`.

5. **Phiên bản định dạng** (ADR-0020 QĐ 5):
   - Mỗi dòng lưu số phiên bản trong cột riêng (NK-02), nằm trong chuỗi chuẩn hóa (trường 1).
   - Phiên bản 1 là m.3 và **không bao giờ thay đổi**. Thêm cột vào hai bảng (NK-18 m.2) đi kèm phiên bản mới, đặc tả thành mục con mới của NK-15 (bảng trường, bảng kiểu giá trị nếu có kiểu mới, vector riêng) cùng PR với migration. Thành phần ghi chuyển hẳn sang phiên bản mới; dòng cũ giữ phiên bản cũ, không viết lại.
   - Bộ kiểm tra (NK-16) và bộ kiểm tra trên tệp giữ thuật toán của **mọi** phiên bản đã phát hành, chọn theo cột phiên bản **từng dòng**. Phiên bản không biết → `HashKhongHopLe` tại dòng đó.
   - Check `ck_<bang>_<tên cột phiên bản>_hop_le` liệt kê đúng phiên bản đã đặc tả (hiện `= 1`); migration thêm phiên bản sửa check trong cùng migration.

6. **Vector kiểm thử cố định, phiên bản 1** (bắt buộc trong test; không đổi qua các phiên bản base — ADR-0020 "Kiểm chứng"):

| Bản ghi | Chuỗi chuẩn hóa | `hash` |
|---|---|---|
| Kiểm toán, `so_thu_tu = 1` | `17:nhat_ky_kiem_toan,1:1,36:0193a8f0-6b2e-7c4d-8e9f-0a1b2c3d4e5f,1:1,27:2026-11-29T03:15:42.123456Z,36:0193a8ef-1111-7aaa-8bbb-ccccdddd0001,9:NguoiDung,3:Tao,6:VaiTro,36:0193a8f0-6b2e-7c4d-8e9f-0a1b2c3d4e60,-1:,50:{"ma":"KeToanTruong","ten":"Kế toán trưởng"},9:ThanhCong,-1:,36:0d6c3a2e-6f1b-4f60-9d55-2a1f1f0b6a51,12:203.0.113.10,41:Mozilla/5.0 (Windows NT 10.0; Win64; x64),64:0000000000000000000000000000000000000000000000000000000000000000,` | `bfcb58121b53391a383936ce60f458809457144c26c30a1386b154b9f3a1c7d7` |
| Kiểm toán, `so_thu_tu = 2` (nối tiếp) | `17:nhat_ky_kiem_toan,1:1,36:0193a8f0-7001-7c4d-8e9f-0a1b2c3d4e61,1:2,27:2026-11-29T03:16:00.000001Z,36:0193a8ef-1111-7aaa-8bbb-ccccdddd0001,9:NguoiDung,7:CapNhat,6:VaiTro,36:0193a8f0-6b2e-7c4d-8e9f-0a1b2c3d4e60,30:{"ten":"Kế toán trưởng"},41:{"ten":"Kế toán trưởng đơn vị"},9:ThanhCong,-1:,36:0d6c3a2e-6f1b-4f60-9d55-2a1f1f0b6a51,12:203.0.113.10,41:Mozilla/5.0 (Windows NT 10.0; Win64; x64),64:bfcb58121b53391a383936ce60f458809457144c26c30a1386b154b9f3a1c7d7,` | `2aca3f0bcbc437a67a4bc4ade316ec7f85afc6feccc577db178cbaf608cff876` |
| An ninh, `so_thu_tu = 1` (`TuChoiTruyCap`, chi tiết `maLoi`, `maQuyenHan` sắp ordinal) | `15:nhat_ky_an_ninh,1:1,36:0193a8f1-0000-7abc-8def-000000000001,1:1,27:2026-11-29T03:20:00.500000Z,13:TuChoiTruyCap,7:CanhBao,36:0193a8ef-1111-7aaa-8bbb-ccccdddd0001,9:NguoiDung,-1:,-1:,78:{"maLoi":"HeThong.QuyenHan.TuChoiTruyCap","maQuyenHan":"PhanQuyen.VaiTro.Tao"},36:7a1f0c55-2b9e-4d61-a0c3-5e8f9b2d4c17,11:2001:db8::1,10:curl/8.5.0,64:0000000000000000000000000000000000000000000000000000000000000000,` | `ead438061734fb92fc0c8f1fcaf820fd761ea63dee4e62ba57289adc376e36d1` |

7. **Mục tiêu thông lượng** (ADR-0020 "Rủi ro"; nghiệm thu `GD3-NHATKY-01`, runner CI `ubuntu-latest` GitHub, PostgreSQL Testcontainers): 1 000 lần ghi qua port (đường P, mỗi lần một giao dịch một dòng) từ 4 luồng vào bảng an ninh hoàn tất **≤ 10 giây** (≥ 100 lần chèn/giây/bảng) và p95 một lần ghi qua port **≤ 200 ms**. Hai bảng dùng hai khóa nên không chặn nhau. Không đạt → không nới mục tiêu trong test; phải có ADR mới (ví dụ chia chuỗi theo phân đoạn). Cấm thay khóa tư vấn bằng `SELECT … FOR UPDATE`, `LOCK TABLE` (đòi quyền `UPDATE`/`DELETE`/`TRUNCATE` — NK-14), sequence/identity, giao dịch `SERIALIZABLE` (ADR-0020 QĐ 4, 6).
8. **Ràng buộc thêm:** DB mã hóa máy chủ `UTF8` (script `deploy/postgres/`); làm tròn micro giây trước khi ghi (CSDL-09); khôi phục `pg_restore` đầy đủ không bị trigger kiểm liên kết chặn (`pg_dump` tạo trigger ở post-data).

*Kiểm chứng:* unit test (`BaseAuth.Modules.NhatKy.UnitTests`): ba vector đúng từng ký tự chuỗi chuẩn hóa và `hash` m.6; `DateTimeOffset` dưới micro giây → exception; IPv6 `2001:0db8:0000:0000:0000:0000:0000:0001` → `2001:db8::1`; integration test: ghi ba vector qua thành phần ghi vào DB trống → bốn cột trong DB đúng từng ký tự; role ứng dụng chèn SQL trực tiếp: `so_thu_tu` = dòng cuối + 2 → `23514`; `ban_ghi_truoc_hash` khác `hash` dòng cuối → `23514`; liên kết đúng nhưng `hash` sai → chèn được, NK-16 báo `HashKhongHopLe` tại dòng đó; giao dịch `REPEATABLE READ` rồi ghi → lỗi; test model EF (`ValueGenerated.Never`, không default/identity); test đồng thời và thông lượng NK-10; `pg_proc`: ba hàm `fn_chong_sua_doi_nhat_ky`, `fn_kiem_tra_so_thu_tu_nhat_ky_kiem_toan`, `fn_kiem_tra_so_thu_tu_nhat_ky_an_ninh` trong schema `nhat_ky`, `provolatile = 'v'`, `prosecdef = false`; test tìm chuỗi — `pg_advisory_xact_lock(2020` chỉ trong lớp thành phần ghi; `SHOW server_encoding` = `UTF8`; review thủ công: lô ghi hai bảng lấy khóa `(2020, 1)` rồi `(2020, 2)`.

**NK-16 (BẮT BUỘC) — Kiểm tra toàn vẹn (`KiemTraToanVen`) và đối chiếu điểm neo (ADR-0020 QĐ 8, 9).**
1. **Bộ kiểm tra** viết bằng .NET trong NhatKy: đọc dòng qua Npgsql theo lô, mỗi dòng gọi dạng chuẩn hóa của **phiên bản ghi trong dòng** (NK-15 m.3, 5), SHA-256 bằng `System.Security.Cryptography.SHA256`. Không dùng giá trị nào do DB tính; tắt/thay trigger không ảnh hưởng kết quả.
2. **Thuật toán cho `[a, b]` theo `so_thu_tu`** (lô 10 000 dòng, keyset trên `so_thu_tu`, `READ COMMITTED`; không nạp toàn bảng vào bộ nhớ):
   1. `a` mặc định `1`. `b` mặc định: `so_thu_tu` của điểm neo nếu có, ngược lại `so_thu_tu` lớn nhất lúc bắt đầu.
   2. Kỳ vọng ban đầu: `so_thu_tu` = `a`; `ban_ghi_truoc_hash` = `hash` lưu của dòng `a − 1` (`a = 1`: 64 ký tự `0`); với `a > 1`, dòng `a − 1` cũng được tính lại `hash`.
   3. Mỗi dòng tăng dần tới `b` hoặc dòng cuối hiện có (nhỏ hơn): `so_thu_tu` khác kỳ vọng → `NhatKy.<KhaiNiem>.SoThuTuKhongHopLe` (khoảng trống: dòng bị xóa); `ban_ghi_truoc_hash` khác `hash` lưu dòng trước → `NhatKy.<KhaiNiem>.BanGhiTruocHashKhongHopLe`; `hash` tính lại khác `hash` lưu (kể cả phiên bản không biết) → `NhatKy.<KhaiNiem>.HashKhongHopLe`. `<KhaiNiem>` = `NhatKyKiemToan`/`NhatKyAnNinh` (DT-KHAC-01). Dừng ở lỗi đầu tiên.
   4. Kiểm cơ chế ngăn chặn: ba trigger bảng (NK-14) tồn tại, `tgenabled = 'O'`; role ứng dụng không có `UPDATE`, `DELETE`, `TRUNCATE`. Sai → `NhatKy.<KhaiNiem>.ChongSuaDoiKhongHopLe`.
   5. **Đối chiếu điểm neo** `(s, h)`: không có dòng `so_thu_tu = s` (đuôi bị cắt, kể cả khôi phục bản sao cũ) → lỗi điểm neo `so_thu_tu = s`, `id` rỗng; có dòng nhưng `hash` lưu khác `h` → lỗi điểm neo tại `s`. Mã `NhatKy.<KhaiNiem>.DiemNeoKhongHopLe` (chờ từ điển — mục 13 dòng 11). Chạy kể cả khi bước 3 không lỗi; bước 3 đã lỗi thì trả lỗi bước 3.
   6. Phạm vi kết luận: `ThanhCong` có điểm neo với `a = 1` chứng minh `[1, s]` giống hệt lúc lấy điểm neo; `a > 1` chỉ chứng minh `[a, b]` nhất quán nội bộ và dòng `s` chưa bị tính lại. Kết quả ghi rõ `a`, `b`.
3. **Kết quả** gồm: khái niệm bảng, `[a, b]`, số bản ghi đã kiểm, điểm neo đã đối chiếu (nếu có), `KetQua`; thất bại: mã lỗi, `so_thu_tu` và `id` dòng lỗi đầu (`id` rỗng khi dòng không tồn tại). Thất bại → sự kiện #23 (chèn bảng an ninh kể cả khi chính nó lỗi) và log `Critical`.
4. **Tác vụ `KiemTraToanVenNhatKyJob`** (mã `NhatKy.KiemTraToanVenNhatKy`, `lo-trinh.md` GD3-NHATKY-02 m.6), hằng ngày, lịch mặc định `0 0 19 * * ?` UTC (02:00 giờ Việt Nam), cả hai bảng:
   - Ngày 1 mỗi tháng (giờ Việt Nam): kiểm tra **toàn bộ** `[1, b]`.
   - Ngày khác: `a` = `so_thu_tu` của điểm kiểm tra đạt gần nhất, `b` = `so_thu_tu` lớn nhất lúc bắt đầu, dùng điểm kiểm tra đó làm điểm neo (m.2 bước 5); `so_thu_tu` lớn nhất nhỏ hơn `a` → `DiemNeoKhongHopLe`.
   - "Điểm kiểm tra đạt" = bản ghi ghi nhận kiểm tra thành công (khái niệm bảng, `so_thu_tu` cuối, `hash` cuối), lưu bằng thành viên `LoaiSuKien` mới (chờ từ điển — mục 13 dòng 4), làm điểm bắt đầu lần sau và bằng chứng cho `CD3-UD-14`. Tới khi có thành viên này, tác vụ kiểm tra **toàn bộ** chuỗi mọi lần chạy.
   - Điểm kiểm tra trong DB chỉ là tiện ích kiểm tra tăng dần, **không** là bằng chứng chống cắt đuôi. Bằng chứng là điểm neo **ngoài** DB (log điểm neo, dòng cuối tệp xuất, bản sao NK-19) do kiểm toán viên đưa vào API m.5 hoặc SIEM đối chiếu.
   - **Log điểm neo:** sau mỗi lần kiểm tra đạt một bảng, tác vụ (và API m.5) ghi log `Information` bằng một phương thức `LoggerMessage` cố định của NhatKy (tên chờ từ điển — mục 13 dòng 11), thuộc tính đúng gồm `LoaiDoiTuong`, `SoThuTu`, `Hash` dòng cuối đã kiểm; thời điểm là `@t`; ngoài enricher chung (NK-11) không thuộc tính nào khác, không dữ liệu cá nhân; có trong danh mục log (NK-19 m.5).
5. **API** `KiemTraToanVenNhatKyKiemToan`, `KiemTraToanVenNhatKyAnNinh` (`lo-trinh.md` GD3-NHATKY-02):
   - Tham số `tuSoThuTu`, `denSoThuTu` (mặc định như m.2 bước 1).
   - Điểm neo tùy chọn gồm số thứ tự (số nguyên ≥ 1) và hash (`^[0-9a-f]{64}$`) (tên tham số chờ từ điển — mục 13 dòng 11). Chỉ truyền một trong hai, hash sai định dạng, hoặc `denSoThuTu` nhỏ hơn số thứ tự điểm neo → `400 HeThong.Request.GiaTriKhongHopLe`.
   - Khoảng vượt 500 000 dòng → `400 HeThong.Request.GiaTriKhongHopLe` (giữ trong giới hạn 30 giây API-18; chuỗi lớn hơn do tác vụ ngày 1 hằng tháng). Kết quả như m.3.
6. **Sau khôi phục sao lưu:** kiểm tra toàn chuỗi hai bảng với điểm neo mới nhất từ hệ thống quản lý nhật ký tập trung hoặc tệp xuất là bước bắt buộc của kiểm thử khôi phục (CSDL-28 m.4, `GD5-SAOLUU-01`); `DiemNeoKhongHopLe` do mất đuôi ghi nhận là khoảng nhật ký bị mất (ADR-0020 "Rủi ro").
7. **Kiểm tra trên tệp xuất** (bên thứ ba và test NK-17): đọc tệp, bỏ đúng một `'` đầu theo NK-17 m.4, ô rỗng là `NULL`; tính lại `hash` từng dòng theo phiên bản trong dòng; kiểm `ban_ghi_truoc_hash` giữa mọi cặp dòng `so_thu_tu` liên tiếp trong tệp. Khoảng trống `so_thu_tu` do bộ lọc khi xuất không phải lỗi; chỉ kiểm trên DB (m.2) phát hiện dòng bị xóa.

*Kiểm chứng:* `GD3-NHATKY-02`, 1 000 dòng mỗi bảng: (a) superuser `DISABLE TRIGGER`, `UPDATE gia_tri_moi` dòng 500, bật lại → `HashKhongHopLe` tại 500; (b) xóa dòng 300 → `SoThuTuKhongHopLe` tại 301; (c) sửa `ban_ghi_truoc_hash` dòng 200 và tính lại `hash` dòng 200 theo NK-15 → `BanGhiTruocHashKhongHopLe` tại 200; (d) tắt trigger, để nguyên → `ChongSuaDoiKhongHopLe`; (e) lấy điểm neo `(1000, hash dòng 1000)` từ log điểm neo đã chụp sau một lần kiểm tra đạt, xóa dòng 991–1000, gọi API với điểm neo đó → `DiemNeoKhongHopLe`, `so_thu_tu = 1000`, `id` rỗng (không phụ thuộc mục 13 dòng 4); (f) sửa dòng 500 và tính lại `hash` dòng 500–1000 → không điểm neo cho `ThanhCong` (giới hạn đã biết), với điểm neo `(1000, hash cũ)` → `DiemNeoKhongHopLe` tại 1000; (g) đặt phiên bản dòng 700 thành `99` (sau gỡ check) → `HashKhongHopLe` tại 700; mỗi ca thất bại sinh đúng một `KiemTraToanVenThatBai` mức `NghiemTrong` và cảnh báo NK-05; kiểm tra đạt sinh đúng một log điểm neo mỗi bảng với đúng ba thuộc tính; API chỉ truyền số thứ tự điểm neo → `400`; tác vụ với `FakeTimeProvider` ngày 1 và ngày 2 của tháng → khoảng kiểm đúng m.4.

## 7. Truy cập, xuất, xóa và lưu giữ

**NK-17 (BẮT BUỘC) — Chỉ kiểm toán viên được xem, xuất, kiểm tra nhật ký.**
1. Quyền hạn (đóng, GD3-NHATKY-02): `NhatKy.NhatKyKiemToan.Xem`, `.Xuat`, `.KiemTraToanVen`; `NhatKy.NhatKyAnNinh.Xem`, `.Xuat`, `.KiemTraToanVen`. Seed chỉ gán sáu quyền này cho `KiemToanVien` (ma trận 5.5); `QuanTriHeThong`, `QuanTriAnNinh` không có. Tách nhiệm vụ mặc định chặn chủ thể giữ đồng thời `KiemToanVien` với `QuanTriHeThong` hoặc `QuanTriAnNinh` (PhanQuyen, ma trận 5.5). Dự án gán sáu quyền cho vai trò khác chỉ khi ghi lý do vào ma trận dự án.
2. Không route `cua-toi` đọc hai bảng; lịch sử đăng nhập của mình xem qua phiên đăng nhập và thiết bị (DinhDanh).
3. **Tra cứu** (`LayDanhSach…`): bắt buộc `tuThoiDiem`, `denThoiDiem` (API-09), khoảng tối đa 93 ngày (ma trận 5.7) — thiếu hoặc vượt → `400 HeThong.Request.GiaTriKhongHopLe`; lọc theo trường ở GD3-NHATKY-02 m.1, 5; không tham số `q` (CSDL-12); sắp mặc định `thoi_diem_tao` giảm dần, phụ `id`. DTO gồm mọi cột kể cả `so_thu_tu`, `ban_ghi_truoc_hash`, `hash`; `dia_chi_ip` đầy đủ (CSDL-16); giá trị cũ/mới và chi tiết trả **nguyên văn** chuỗi đã lưu. Giao diện giờ Việt Nam (API-19), API trả UTC.
4. **Xuất** (`Xuat…`): `Csv` hoặc `Xlsx`, cùng bộ lọc và giới hạn 93 ngày như tra cứu; mỗi dòng đủ mọi cột (kể cả phiên bản định dạng) với văn bản **đúng bằng** `<v>` của NK-15 m.3, sắp `so_thu_tu` tăng dần, để bên nhận tự kiểm chuỗi băm theo NK-16 m.7.
   - **Điểm neo của tệp** (ADR-0020 QĐ 8) = dòng cuối tệp: khái niệm bảng (trong tên tệp, bắt đầu bằng đoạn URL `nhat-ky-kiem-toan`/`nhat-ky-an-ninh`), `so_thu_tu`, `hash` dòng đó; thời điểm = thời điểm sự kiện `XuatNhatKy`, sự kiện này mang `soThuTu`, `hash` dòng cuối (#22). Không thêm dòng/trang tính riêng cho điểm neo; `Csv` đúng một dòng tiêu đề cột và các dòng dữ liệu. Kiểm toán viên lưu tệp (hoặc ba giá trị điểm neo) ngoài máy chủ ứng dụng và đưa vào API kiểm tra toàn vẹn (NK-16 m.5).
   - Ô rỗng = `NULL` (CSDL-10). Chống chèn công thức `Csv` bằng phép biến đổi **đảo ngược được**: giá trị bắt đầu bằng `=`, `+`, `-`, `@`, tab, CR, hoặc `'` được thêm một `'` ở đầu; bên kiểm tra bỏ đúng một `'` đầu của mọi giá trị bắt đầu bằng `'`. `Xlsx` ghi mọi ô kiểu chuỗi (không ô công thức).
   - Vượt 10 000 bản ghi → chạy nền, tệp lưu qua TepTin với chủ sở hữu là chủ thể yêu cầu, thông báo trong ứng dụng khi xong (GD3-NHATKY-02 m.3). Tạo xong → sự kiện `XuatNhatKy`.
5. Không ghi sự kiện an ninh cho mỗi lần xem danh sách/chi tiết (API mục 2); lấy hàng loạt ghi qua `XuatNhatKy`.

*Kiểm chứng:* DT-QH-04 (mọi endpoint NhatKy có một trong sáu permission code); `QuanTriHeThong`, `QuanTriAnNinh` gọi mọi endpoint NhatKy → `403` + `TuChoiTruyCap`; `KiemToanVien` thiếu `tuThoiDiem` hoặc khoảng 94 ngày → `400`; `Csv` 100 dòng có một `user_agent` bắt đầu `=` và một bắt đầu `'`: sau khi bỏ `'` đầu, bộ kiểm tra trên tệp (đọc tệp, không DB) → `ThanhCong`; `Csv` và `Xlsx` cùng bộ lọc: dòng cuối có `so_thu_tu`, `hash` bằng cột DB cùng `id`, `XuatNhatKy` có `soThuTu`, `hash` bằng dòng cuối, và `KiemTraToanVen…` với điểm neo đó (khoảng từ 1) → `ThanhCong`; seed — chỉ `KiemToanVien` có sáu quyền; phân công `KiemToanVien` cho chủ thể giữ `QuanTriHeThong` bị từ chối.

**NK-18 (BẮT BUỘC) — Không ai, kể cả quản trị viên, được sửa hoặc xóa nhật ký; thời gian lưu giữ.**
1. **Trong ứng dụng:** NhatKy không có slice `CapNhat…`, `Xoa…`, `KhoiPhuc…`, `DonDep…` cho `NhatKyKiemToan`, `NhatKyAnNinh`; không route `PUT`, `PATCH`, `DELETE` dưới `/api/v1/nhat-ky/`; không permission code cho hai khái niệm ngoài sáu mã NK-17. Không tác vụ `DonDep…` nào nhắm hai bảng. Không cấu hình, tham số hay feature flag nào tắt được ghi nhật ký an ninh hoặc kiểm toán.
2. **Trong DB:** NK-14. Migration không `UPDATE`/`DELETE`/`TRUNCATE` dữ liệu hai bảng (CSDL-24). Thay đổi cấu trúc chỉ được:
   - Thêm chỉ mục (`CREATE INDEX CONCURRENTLY`, CSDL-24).
   - Thêm cột **kèm phiên bản định dạng mới** (ADR-0020 QĐ 5, NK-15 m.5), không cần ADR mới: cột mới `NULL` hoặc default hằng; trong cùng PR: đặc tả phiên bản mới thành mục con NK-15 kèm vector, thành phần ghi chuyển sang phiên bản mới, bộ kiểm tra và bộ kiểm tra trên tệp thêm thuật toán mới giữ thuật toán cũ, sửa check cột phiên bản, cập nhật NK-02/NK-03 và từ điển. Giá trị cột mới trên dòng cũ không được bảo vệ, không có ý nghĩa nghiệp vụ.

   Mọi thay đổi khác — xóa, đổi tên, đổi kiểu cột đã có; đổi/bỏ trigger; sửa đặc tả phiên bản đã phát hành — cần ADR mới thay ADR-0020 trước khi viết migration.
3. **Thời gian lưu:** theo `docs/tuan-thu/ma-tran-cap-do-3.md` mục 5.1. Tham số `NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (ngưỡng và mặc định lấy đúng ma trận 5.1; validator từ chối ngoài ngưỡng) là số ngày tối thiểu bản ghi nằm trong DB trước khi **được phép** chuyển `LuuTru`. Chức năng chuyển lưu trữ chờ `tien-do.md` CH-05; khi chưa có, mọi bản ghi nằm nguyên trong DB vô thời hạn (không bao giờ xóa). Khi thiết kế phải giữ kiểm tra được chuỗi băm phần còn lại (ADR mới).
4. Nhật ký ứng dụng không lưu DB; thời gian lưu ở kho tập trung theo ma trận 5.1 (mục 11).
5. Yêu cầu chủ thể dữ liệu (xem, sửa, xóa — chờ CH-04) **không** làm đổi hai bảng; dữ liệu cá nhân trong nhật ký đã tối thiểu (Id, IP, user agent, giá trị đã che — NK-08, NK-13). Căn cứ pháp lý chờ chủ dự án xác nhận (mục 13 dòng 8).

*Kiểm chứng:* test `EndpointDataSource`: không route dưới `/api/v1/nhat-ky/` có `PUT`, `PATCH`, `DELETE`; reflection — assembly NhatKy không có kiểu `CapNhatNhatKy…Command`, `XoaNhatKy…Command`, `KhoiPhucNhatKy…Command`, `DonDepNhatKy…Command`; test kiến trúc đọc `UpOperations` mọi migration NhatKy sau migration tạo bảng: chỉ `SqlOperation` chứa `CREATE INDEX CONCURRENTLY`, hoặc `AddColumnOperation` trên hai bảng với cột `NULL`/default hằng kèm sửa check cột phiên bản, hoặc migration trong danh sách "migration đã duyệt" (hằng trong test, mỗi dòng ghi số phiên bản định dạng hoặc số ADR); unit test chuẩn hóa có vector cho mọi phiên bản trong check; cập nhật `SoNgayGiuLai` dưới ngưỡng ma trận → từ chối; test tìm chuỗi — không cấu hình/feature flag tên chứa `NhatKy` kiểu `bool` dưới `Modules:NhatKy`.

## 8. Đẩy ra SIEM

**NK-19 (BẮT BUỘC) — Mọi bản ghi an ninh và kiểm toán sao ra log ứng dụng cho SIEM.**
1. Base **không** tích hợp trực tiếp SIEM cụ thể. Kênh: (a) stdout JSON CLEF (NK-11) — chính, luôn bật; (b) OTLP (NK-11, 12) khi cấu hình. SIEM nhận dữ liệu kể cả khi DB không khả dụng (log `Error` NK-06 m.2).
2. **Ngay sau khi giao dịch chèn commit thành công**, thành phần ghi ghi một log cho **mỗi** dòng đã chèn bằng hai phương thức `LoggerMessage` cố định của NhatKy (tên phương thức = `EventId.Name`): một cho bảng an ninh, một cho bảng kiểm toán. Mức: an ninh theo `MucDo` (`BinhThuong` → `Information`, `CanhBao` → `Warning`, `NghiemTrong` → `Critical`); kiểm toán `Information` (`ThatBai` → `Warning`).
3. Thuộc tính (PascalCase): mọi cột của dòng — `Id`, `SoThuTu`, phiên bản định dạng (tên theo cột chờ từ điển — mục 13 dòng 10), `ThoiDiemTao`, `ChuTheId`, `LoaiChuThe`, `CorrelationId`, `DiaChiIp`, `UserAgent`, `BanGhiTruocHash`, `Hash`; an ninh thêm `LoaiSuKien`, `MucDo`, `LoaiDoiTuong`, `DoiTuongId`, chi tiết (tên theo cột chờ từ điển — mục 13 dòng 2); kiểm toán thêm `HanhDong`, `LoaiDoiTuong`, `DoiTuongId`, `GiaTriCu`, `GiaTriMoi`, `KetQua`, `Loi`. Giá trị lấy từ entity đã lưu nên trùng từng ký tự cột DB; nội dung đã che từ lúc tạo (NK-08) nên không chứa dữ liệu cấm (NK-13).
4. Bản sao chứa `SoThuTu` + `Hash` **từng** dòng nên SIEM giữ bản độc lập của chuỗi. Quy tắc phát hiện khuyến nghị (ghi trong tài liệu danh mục log `GD7`): cảnh báo khi cùng (bảng, `SoThuTu`) có hai `Hash` khác nhau; khi `SoThuTu` một bảng không tăng liên tục theo thời gian nhận; khi có bản ghi `Critical`.
5. Danh mục log (`EventId`, mức, thuộc tính) của mọi phương thức `LoggerMessage` mức `Warning` trở lên và hai phương thức trên được liệt kê trong tài liệu danh mục log (`CD3-QL-21`, `GD7`).

*Kiểm chứng:* (`CD3-TK-11`) đăng nhập sai một lần → có dòng `DangNhapThatBai` trong DB **và** một bản ghi JSON stdout cùng `CorrelationId`, `SoThuTu`, `Hash`; với mọi dòng sinh trong test đồng thời 1 000 bản ghi NK-10, log cùng `Id` mang `SoThuTu`, `BanGhiTruocHash`, `Hash` đúng cột DB; `CapNhatVaiTro` → log kiểm toán có `GiaTriCu`, `GiaTriMoi` bằng nguyên văn cột DB; giao dịch chèn rollback → không log sao; reflection — mọi phương thức `LoggerMessage` `Warning`/`Error`/`Critical` của `BaseAuth.*` có trong tài liệu danh mục log (test đọc bảng trong tài liệu, tạo ở `GD7`).

## 9. Đồng bộ thời gian

**NK-20 (BẮT BUỘC) — Một nguồn thời gian, lưu UTC, giám sát lệch đồng hồ.**
1. Mọi mốc thời gian của ba loại nhật ký lấy từ `TimeProvider`; cấm `DateTime.Now`/`UtcNow`, `DateTimeOffset.Now`/`UtcNow` (API-19, BannedApiAnalyzers), cấm hàm thời gian DB đặt giá trị cột (CSDL-09). Lưu UTC, micro giây; giao diện giờ Việt Nam.
2. Đồng bộ đồng hồ máy chủ (NTP/chrony) là trách nhiệm đơn vị triển khai (mục 11); container dùng đồng hồ nhân máy chủ, image không cài dịch vụ đồng bộ thời gian.
3. **Lệch đồng hồ ứng dụng–DB:** NhatKy đăng ký health check gắn `/health/ready`, mỗi lần: `t0` từ `TimeProvider`, `SELECT nhat_ky.fn_lay_thoi_diem_hien_tai()` (trả `clock_timestamp()` — ngoại lệ duy nhất của CSDL-09), `t1`; nếu `t1 − t0 > 100 ms` bỏ qua lần đo và trả `Healthy`; ngược lại lệch = |thời điểm DB − (`t0` + `t1`)/2|. Lệch > 1 giây → `Degraded` (vẫn HTTP `200`, không loại bản sao khỏi cân bằng tải) và log `Warning` (tối đa một lần/10 phút/bản sao) nêu độ lệch mili giây.
4. Chỉ phát hiện lệch **giữa** máy ứng dụng và máy DB; lệch đồng thời cả hai do đơn vị triển khai giám sát NTP ở hạ tầng.

*Kiểm chứng:* `FakeTimeProvider` lệch 2 giây so với PostgreSQL container → `/health/ready` `200` với `Degraded` cho check này, log có một `Warning`; lệch 0 → `Healthy`; test tìm chuỗi — `clock_timestamp()` chỉ trong thân `fn_lay_thoi_diem_hien_tai` (CSDL-09).

## 10. Mức log

**NK-21 (BẮT BUỘC) — Mức log đúng ngữ nghĩa; mức tối thiểu theo môi trường.**

| Mức | Dùng khi | Ví dụ |
|---|---|---|
| `Critical`/`Fatal` | Ứng dụng không thể phục vụ đúng, hoặc hệ thống bị xâm phạm | Còn migration chờ (CSDL-22); seeder thất bại (CSDL-25); thiếu khóa mã hóa khi khởi động; bản sao sự kiện `NghiemTrong` (NK-19); kiểm tra toàn vẹn thất bại (NK-16) |
| `Error` | Thao tác thất bại do lỗi không dự kiến, cần người vận hành | Exception không xử lý (`500`); outbox vượt ngưỡng thử lại (KTB-OB-03); ghi qua port thất bại (NK-06); gọi SMTP/S3/ClamAV thất bại sau hết retry |
| `Warning` | Bất thường đã xử lý, hoặc dấu hiệu an ninh | Bản sao `CanhBao`, kiểm toán `ThatBai` (NK-19); sự việc an ninh BFF (NK-06 m.5); giới hạn `TuChoiTruyCap` (NK-06 m.6); lệch đồng hồ (NK-20); một lần retry gọi ngoài; `429` |
| `Information` | Sự việc bình thường cần lưu vết vận hành | Log request (NK-11); bản sao `BinhThuong` và kiểm toán `ThanhCong`; tác vụ bắt đầu/kết thúc; host khởi động/dừng; log điểm neo (NK-16 m.4) |
| `Debug` | Chẩn đoán cho người phát triển | Quyết định nhánh handler, số bản ghi outbox mỗi lần quét |
| `Trace`/`Verbose` | Chỉ bật cục bộ khi gỡ lỗi | — |

- Mã `4xx` do client (`400`, `404`, `409`, `412`, `422`) **không** ghi `Warning`/`Error` từ mã xử lý request (chỉ log request `Information`). **Ngoại lệ:** bản sao NK-19 — `403`, hoặc `404` vì đối tượng tồn tại ngoài phạm vi, sinh `TuChoiTruyCap` `CanhBao` nên có đúng một `Warning` là bản sao đó; và `Warning` giới hạn NK-06 m.6.
- Mức tối thiểu (`Serilog:MinimumLevel`) trong `appsettings.json` (Staging/Production): `Default` = `Information`; ghi đè `Microsoft.AspNetCore`, `Microsoft.EntityFrameworkCore`, `System.Net.Http.HttpClient`, `Yarp`, `Quartz`, `OpenIddict` = `Warning`. `appsettings.Development.json` hạ `Default` xuống `Debug`. Không `appsettings*.json` nào commit mức `Debug`/`Verbose` ngoài `appsettings.Development.json`.
- Log của thành phần ghi (NK-19) và `BaseAuth.*` mức `Warning` trở lên không bị lọc: cấm ghi đè namespace `BaseAuth` cao hơn `Information`.
- Cấm đổi mức log lúc chạy qua API ứng dụng; đổi bằng biến môi trường `Serilog__MinimumLevel__…` khi triển khai lại.

*Kiểm chứng:* test đọc `appsettings.json` `Api`, `Bff`: đúng giá trị trên, không ghi đè `BaseAuth` cao hơn `Information`; mọi `appsettings*.json` khác `Development` không `Debug`/`Verbose`; request `409` → không `Warning`/`Error` ngoài log request; `404` đối tượng không tồn tại → không `Warning`; `404` ngoài phạm vi → đúng một `Warning` là bản sao NK-19 của `TuChoiTruyCap` (cùng `CorrelationId`); request gây exception → đúng một `Error` kèm `CorrelationId`; review thủ công: mức mỗi `LoggerMessage` mới khớp cột "Dùng khi".

## 11. Phần thuộc đơn vị triển khai

Base không thực hiện; tài liệu vận hành (`GD7`) nêu yêu cầu và cách cấu hình:
- SIEM/quản lý nhật ký tập trung thu stdout container `api`, `bff` (và log PostgreSQL theo `csdl.md` mục 11), lưu chống sửa đổi, thời gian lưu theo ma trận 5.1 (`CD3-UD-14`, `CD3-MC-03`), đủ dung lượng, logging driver Docker không mất log khi xoay vòng.
- Quy tắc tương quan và cảnh báo trên SIEM, gồm so sánh chuỗi băm NK-19 m.4 và lưu log điểm neo (NK-16 m.4); quy trình xử lý cảnh báo (`CD3-QL-23`); rà soát nhật ký an ninh tối thiểu 06 tháng/lần (ma trận 5.1, TCVN 14423 5.8.2.1 — **CẦN XÁC MINH hiệu lực**, ma trận 3.2; căn cứ đã chốt TCVN 11930:2017).
- Kiểm toán viên xuất nhật ký định kỳ và lưu tệp (có điểm neo — NK-17 m.4) ngoài máy chủ ứng dụng, nhất là khi chưa có hệ thống tập trung (ADR-0020 "Rủi ro").
- Đồng bộ NTP mọi máy chủ (`CD3-QL-21` điểm g, `CD3-MC-03` điểm b).
- Kiểm soát và ghi log truy cập trực tiếp PostgreSQL bằng tài khoản quản trị/superuser (cơ chế duy nhất vượt NK-14).
- Giám sát dung lượng DB (hai bảng chỉ tăng — NK-18).

## 12. Kiểm chứng tự động (giai đoạn 2–3)

| Quy tắc | Công cụ | Vị trí |
|---|---|---|
| NK-01..03 | Integration test; test model EF; test kiến trúc (một lớp chèn) | `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| NK-04..06 | Test reflection enum + bảng đối chiếu; integration test từng loại; test giới hạn theo chủ thể | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests` |
| NK-07..10 | Unit test bộ tạo bản ghi; integration test mọi module; tìm chuỗi `ExecuteUpdate`/`ExecuteDelete`; test đồng thời 1 000 bản ghi | `BaseAuth.Foundation.Infrastructure.UnitTests`, `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| NK-11, 12 | `RS0030`; `CA2254`, `CA1848` mức lỗi; chụp stdout, exporter trong bộ nhớ; `MeterListener` | `src/backend/BannedSymbols.txt`, `src/backend/.editorconfig`, `BaseAuth.Api.IntegrationTests` |
| NK-13 | Giá trị canh gác (chung CSDL-18); unit test destructuring | `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests`, `BaseAuth.Foundation.Infrastructure.UnitTests` |
| NK-14..16 | Testcontainers với role ứng dụng/migration/superuser; vector cố định mọi phiên bản; `pg_trigger`, `pg_proc`; `ValueGenerated.Never`; thông lượng `GD3-NHATKY-01` | `BaseAuth.Api.IntegrationTests`, `BaseAuth.Modules.NhatKy.UnitTests` |
| NK-17, 18 | `EndpointDataSource`; reflection slice; `UpOperations`; xuất và kiểm tra từ tệp | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| NK-19 | DB + stdout cùng `CorrelationId`; test danh mục log | `BaseAuth.Api.IntegrationTests` |
| NK-20 | Health check `FakeTimeProvider`; tìm chuỗi | `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| NK-21 | Đọc `appsettings*.json`; mức theo mã trạng thái | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |

Tiêu chí thủ công (NK-01 phân loại sự việc mới, NK-04 loại mới cần cập nhật từ điển và ma trận, NK-13 "chỉ ghi Id", NK-21 mức của log mới) nằm trong checklist review PR khu vực nhạy cảm "nhật ký an ninh/kiểm toán" (`00-nguyen-tac-lam-viec.md`).

## 13. Phụ thuộc vào bổ sung từ điển và quyết định

Tài liệu không tự đặt các tên dưới đây; agent quản lý chuyển chủ từ điển/chủ dự án xử lý theo từ điển mục 6 trước khi gói việc bắt đầu.

| # | Cần bổ sung/quyết định | Dùng ở | Gói bị chặn |
|---|---|---|---|
| 1 | Dòng từ điển cho cột `user_agent` (trùng `csdl.md` mục 13 dòng 4) | NK-02, 15, 19 | `GD3-NHATKY-01` |
| 2 | Khái niệm/cột "chi tiết sự kiện" của `nhat_ky_an_ninh`; đề xuất `ChiTietSuKien` / `chi_tiet_su_kien` (không dùng `ChiTiet` riêng — đã là loại giao diện, từ điển 3.11) | NK-03, 04, 15, 19 | `GD3-NHATKY-01` |
| 3 | Khóa chi tiết "cách thức xác thực" và tập {`MatKhau`, `Totp`, `Passkey`, `RecoveryCode`, `DangNhapNgoai`, `ApiKey`, `ClientSecret`}; đề xuất enum `CachThucXacThuc`, khóa `cachThucXacThuc` | NK-04 #1, 2, 9, 10 | `GD3-DINHDANH-02`, `-05` |
| 4 | Thành viên `LoaiSuKien` ghi nhận kiểm tra toàn vẹn đạt; đề xuất `KiemTraToanVenThanhCong`, `BinhThuong`, chi tiết `loaiDoiTuong`, `soThuTu`, `hash`; cập nhật ma trận cùng PR | NK-16 m.4 | `GD3-NHATKY-02` (không chặn: chưa có thì kiểm toàn chuỗi) |
| 5 | Tên hai kiểu integration event dùng chung trong `BaseAuth.Foundation.Contracts` (bản ghi kiểm toán, sự kiện an ninh qua outbox); ngoại lệ cho KTB-GT-06 và KTB-BB-03; tên thuộc tính đánh dấu bí mật (NK-08) | NK-06, 08, 10 | `GD2-BB-03`, `GD2-BB-05`, `GD3-NHATKY-01` |
| 6 | "Mức độ quan trọng" nhật ký kiểm toán theo QĐ 742 — **đã quyết 2026-11-29 (QD-029, CH-39)**: suy từ `ket_qua` (`ThanhCong` → `BinhThuong`, `ThatBai` → `CanhBao`) khi hiển thị/xuất, không thêm cột | NK-03 | `GD3-NHATKY-02` |
| 7 | Bốn thành viên NK-04b `ThayDoiTaiKhoan`, `ThayDoiUngDungClient`, `DungLaiToken`, `ThayDoiThongTinLienLac`; hai khóa chi tiết: `loaiToken` {`AuthorizationCode`, `RefreshToken`}, `truongThayDoi` {`Email`, `SoDienThoai`}; cùng PR cập nhật `CD3-UD-12` (nhóm "quản lý tài khoản" QĐ 742) và chuyển bốn dòng lên bảng NK-04 | NK-03, 04, 04b | **Chặn** `GD3-DINHDANH-01` (#25 `TaiKhoan`, #28), `GD3-DINHDANH-03` (#26, #27), `GD3-DINHDANH-08` (#25 `TaiKhoanDichVu`) |
| 8 | Căn cứ pháp lý giữ nhật ký khi chủ thể dữ liệu yêu cầu xóa (Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP), liên quan CH-04 | NK-18 m.5 | Gói yêu cầu chủ thể dữ liệu (chờ CH-04) |
| 9 | Ánh xạ client OIDC grant `client_credentials` ↔ `TaiKhoanDichVu` (chủ thể #1, #2); thuộc `bao-mat.md` BM-XT-*, BM-PH-* | NK-04 #1, 2 | `GD3-DINHDANH-08` |
| 10 | Dòng từ điển cho cột phiên bản định dạng (ADR-0020 QĐ 5); đề xuất `PhienBanDinhDang` / `phien_ban_dinh_dang` (không dùng `PhienBan` riêng — là phiên bản nội dung nghiệp vụ) | NK-02, 15, 16, 17, 18, 19 | `GD3-NHATKY-01` |
| 11 | Khái niệm "điểm neo" (ADR-0020 QĐ 8), đề xuất `DiemNeo`; mã lỗi `NhatKy.NhatKyKiemToan.DiemNeoKhongHopLe`, `NhatKy.NhatKyAnNinh.DiemNeoKhongHopLe`; tham số API `diemNeoSoThuTu`, `diemNeoHash`; phương thức `LoggerMessage` log điểm neo `LogDiemNeoNhatKy` | Mục 6, NK-16 m.2, 4, 5 | `GD3-NHATKY-02` |

## 14. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: ba loại nhật ký; hai bảng; 24 sự kiện an ninh; kiểm toán; Serilog, OpenTelemetry; trường cấm ghi; chống sửa đổi; kiểm tra toàn vẹn; truy cập; SIEM; đồng hồ; mức log | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Sửa theo review đối kháng, đồng bộ ADR-0020: chuỗi dưới khóa tư vấn, trigger chỉ kiểm; cột phiên bản; vector; ba trigger; điểm neo; NK-04b; giới hạn `TuChoiTruyCap`; thông lượng | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Rút gọn: bỏ văn xuôi lý do, bảng đánh giá phương án (dẫn ADR-0020) | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | Rút gọn lần 2: bỏ ví dụ trùng, diễn đạt gọn; giữ nguyên mã luật, ngưỡng, tiêu chí kiểm chứng | Chờ chủ dự án duyệt |
| 1.4 | 2026-12-01 | NK-08, NK-13 cơ chế 2: tên attribute đánh dấu bí mật `BiMatAttribute` (`Foundation.Domain`); destructuring ghi `***` cho thuộc tính `DuLieuCaNhanNhayCam` (khớp dòng "Dữ liệu cá nhân" bảng NK-13) (`GD2-BB-05`, CH-55) | Chờ agent quản lý duyệt |
