# Từ điển thuật ngữ

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-TU-DIEN |
| Phiên bản | 2.4 (2026-12-01: mục 3.1 thêm `BiMat` (attribute đánh dấu bí mật, NK-08, NK-13), `DuLieuCaNhanAttribute` ghi ở `Foundation.Domain` (CH-54, CH-55) — chờ agent quản lý duyệt, TD-54; 2.3: mục 3.1 thêm thuật ngữ `GD2-BB-05`, chuyển `DuLieuCaNhan`, `DuLieuCaNhanNhayCam` từ 3.4) |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Hiệu lực | **BẮT BUỘC**. Tên khái niệm nghiệp vụ (thực thể, bảng, enum nghiệp vụ, permission code, URL resource) lấy từ từ điển này. |
| Đi kèm | [`dat-ten.md`](./dat-ten.md) — cách viết tên; tài liệu này quy định dùng từ nào cho khái niệm nghiệp vụ |

## 1. Phạm vi và định dạng

- **TD-01**: Từ điển chỉ chứa khái niệm nghiệp vụ: thực thể, bảng, cột nghiệp vụ, enum nghiệp vụ, permission code, đoạn URL resource. Mỗi khái niệm đúng một tên.
- **TD-02**: Tên kỹ thuật/phụ trợ (`DangTai`, `BangDuLieu`, interceptor, cờ, hàm tiện ích, hậu tố `Handler`/`Dto`…) đặt tự do theo `dat-ten.md`, không đăng ký từ điển.
- **TD-03**: Bảng thuật ngữ mục 3 có 5 cột: `| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |`. Bảng động từ/giao diện (3.10, 3.11) có 4 cột, bỏ cột DB (cột cuối là Ghi chú).
- **TD-04**: Khái niệm: tiếng Việt có dấu, duy nhất. Định danh code: backtick, PascalCase ASCII, duy nhất (kể cả so với tên module); thành viên enum viết `TenEnum.ThanhVien`.
- **TD-05**: Bảng/cột DB: backtick, snake_case: `schema.bang` (đoạn `bang` = snake_case của định danh code, trừ `(thư viện)`), `bang.cot`, `cot` dùng chung; nhiều giá trị cách nhau `;`; `(thư viện)` = tên do thư viện quy định (`dat-ten.md` DT-DB-07); `—` = không có đối tượng DB riêng.
- **TD-06**: Đoạn URL: backtick, kebab-case của định danh code; `—` = không xuất hiện trong URL.
- **TD-07**: Module sở hữu của bảng thuật ngữ là module ở tiêu đề mục con; 3.1 thuộc `Foundation`; `HaTang` = hạ tầng do đơn vị triển khai vận hành. Trong ô không dùng ký tự `|`.

## 2. Tên chốt của 8 module hệ thống

- **TD-10**: Tên module (đoạn namespace `BaseAuth.Modules.<TenModule>`) không được trùng tên kiểu C# nào (CS0118, `dat-ten.md` DT-NET-09). Giữ tên module, đổi tên thực thể:

| Module | Thực thể cũ (bị loại) | Thực thể chính |
|---|---|---|
| `ThongBao` | `ThongBao` | `ThongDiep` |
| `TepTin` | `TepTin` | `Tep` |
| `TacVuNen` | `TacVuNen` | `TacVu` |

| Tên module | Định danh code | Schema DB | Đoạn URL | Thư mục FE | Tiền tố permission | Trách nhiệm |
|---|---|---|---|---|---|---|
| Định danh | `DinhDanh` | `dinh_danh` | `dinh-danh` | `features/dinh-danh` | `DinhDanh.` | Tài khoản, đăng nhập/đăng xuất, MFA (TOTP, passkey, recovery code), phiên đăng nhập, thiết bị, máy chủ OpenIddict, ứng dụng client OIDC, tài khoản dịch vụ, API key, chính sách và lịch sử mật khẩu, đăng nhập ngoài LDAP/AD (tùy chọn) |
| Phân quyền | `PhanQuyen` | `phan_quyen` | `phan-quyen` | `features/phan-quyen` | `PhanQuyen.` | Vai trò, quyền hạn, nhóm quyền hạn, phân công vai trò, phạm vi dữ liệu, tách nhiệm vụ, mục menu |
| Tổ chức | `ToChuc` | `to_chuc` | `to-chuc` | `features/to-chuc` | `ToChuc.` | Đơn vị và cây đơn vị, hồ sơ người dùng, dữ liệu cá nhân, sự đồng ý xử lý dữ liệu cá nhân |
| Nhật ký | `NhatKy` | `nhat_ky` | `nhat-ky` | `features/nhat-ky` | `NhatKy.` | Nhật ký kiểm toán, nhật ký an ninh, chống sửa đổi, kiểm tra toàn vẹn, xuất nhật ký |
| Cấu hình | `CauHinh` | `cau_hinh` | `cau-hinh` | `features/cau-hinh` | `CauHinh.` | Tham số hệ thống, danh mục dùng chung, mục danh mục |
| Thông báo | `ThongBao` | `thong_bao` | `thong-bao` | `features/thong-bao` | `ThongBao.` | Email (SMTP; Mailpit ở dev), SMS (qua interface), trong ứng dụng (SignalR); mẫu thông báo |
| Tệp tin | `TepTin` | `tep_tin` | `tep-tin` | `features/tep-tin` | `TepTin.` | Lưu trữ tệp (kho đối tượng S3; máy chủ tham chiếu SeaweedFS), quét malware (ClamAV), cách ly, tải lên/xuống, dọn tệp tạm |
| Tác vụ nền | `TacVuNen` | `tac_vu_nen` | `tac-vu-nen` | `features/tac-vu-nen` | `TacVuNen.` | Lập lịch, thực thi, lịch sử lần chạy, chạy ngay |

- **TD-11**: Thực thể trong module phân quyền là `QuyenHan`; nhật ký là `NhatKyKiemToan`/`NhatKyAnNinh`. Không dùng `XacThuc` thay `DinhDanh`; không dùng `File` (trùng `System.IO.File`). Cấu hình ứng dụng (appsettings) là `Options` (kỹ thuật), không phải `CauHinh`.
- **TD-12**: Thành phần kỹ thuật (tên Anh): `Foundation` (tầng nền dùng chung `BaseAuth.Foundation.*`; thay tên cũ `BuildingBlocks` từ 2026-12-01 theo QD-034, ADR-0024, không dùng lại tên cũ cho project, namespace, thư mục, khóa cấu hình, scope commit), `Bff`, `Api`, `AppHost`, `ServiceDefaults`. `HeThong` chỉ làm đoạn đầu mã lỗi (`dat-ten.md` DT-KHAC-01), không dùng cho permission code, mã tham số, mã tác vụ, feature flag, mã mẫu thông báo.

## 3. Thuật ngữ

### 3.1. Dùng chung (`Foundation`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| hệ thống | `HeThong` | — | — | Toàn bộ ứng dụng; tiền tố mã lỗi; loại chủ thể khi hệ thống tự hành động. |
| từ điển thuật ngữ | `TuDienThuatNgu` | — | — | Tài liệu này; test `TuDienThuatNguTests`. |
| chủ thể | `ChuThe` | `chu_the_id` | — | Đối tượng đã xác thực hành động/được phân công vai trò. Khác `ChuTheDuLieu`. |
| loại chủ thể | `LoaiChuThe` | `loai_chu_the` | — | Enum: `NguoiDung`, `TaiKhoanDichVu`, `HeThong`; luôn đi cặp `chu_the_id`. |
| chủ thể hiện tại | `ChuTheHienTai` | — | — | Abstraction `IChuTheHienTai`; mã nghiệp vụ không đọc `ClaimsPrincipal` trực tiếp. |
| của tôi | `CuaToi` | — | `cua-toi` | Thao tác tự phục vụ trên dữ liệu của chính mình; đoạn URL sau module, hậu tố tên slice (`dat-ten.md` DT-API-10); không cần permission code. |
| định danh kỹ thuật | `Id` | `id` | — | Khóa chính uuid, không mang nghĩa nghiệp vụ. |
| mã | `Ma` | `ma` | — | Một nghĩa: mã nghiệp vụ chuỗi, người đọc được, duy nhất trong phạm vi khái niệm. Không dùng cho khóa chính, bí mật, mã hóa, malware. |
| mã lỗi | `MaLoi` | — | — | `<Module>.<KhaiNiem>.<MoTaLoi>` (`dat-ten.md` DT-KHAC-01); thuộc tính `code` của ProblemDetails; khóa i18n `loi.*`. |
| tên | `Ten` | `ten` | — | Tên hiển thị. |
| mô tả | `MoTa` | `mo_ta` | — | Mô tả tùy chọn. |
| ghi chú | `GhiChu` | `ghi_chu` | — | Ghi chú nội bộ tùy chọn. |
| bản ghi | `BanGhi` | — | — | Một dòng dữ liệu nghiệp vụ đã lưu. |
| thứ tự | `ThuTu` | `thu_tu` | — | Số nguyên thứ tự hiển thị. |
| trạng thái | `TrangThai` | `trang_thai` | — | Tiền tố enum trạng thái (`TrangThaiGui`, `TrangThaiQuet`). |
| đã kích hoạt | `DaKichHoat` | `da_kich_hoat` | — | Cờ bật/tắt sử dụng. |
| thời điểm tạo / cập nhật | `ThoiDiemTao`; `ThoiDiemCapNhat` | `thoi_diem_tao`; `thoi_diem_cap_nhat` | — | Mốc UTC. |
| tạo bởi / cập nhật bởi | `TaoBoiId`; `CapNhatBoiId` | `tao_boi_id`; `cap_nhat_boi_id` | — | Id chủ thể. |
| đã xóa | `DaXoa` | `da_xoa` | — | Cờ xóa mềm; lọc khỏi truy vấn mặc định. |
| thời điểm xóa / xóa bởi | `ThoiDiemXoa`; `XoaBoiId` | `thoi_diem_xoa`; `xoa_boi_id` | — | Mốc UTC và chủ thể xóa mềm. |
| hiệu lực từ / đến | `HieuLucTu`; `HieuLucDen` | `hieu_luc_tu`; `hieu_luc_den` | — | Bắt đầu (bao gồm) / hết (không bao gồm); `HieuLucDen` rỗng = vô thời hạn. |
| thời điểm hết hạn | `ThoiDiemHetHan` | `thoi_diem_het_han` | — | Mốc UTC hết giá trị sử dụng (phiên, API key). |
| thời điểm thu hồi / thu hồi bởi | `ThoiDiemThuHoi`; `ThuHoiBoiId` | `thoi_diem_thu_hoi`; `thu_hoi_boi_id` | — | Mốc UTC và chủ thể thu hồi trước hạn. |
| thời điểm bắt đầu / kết thúc | `ThoiDiemBatDau`; `ThoiDiemKetThuc` | `thoi_diem_bat_dau`; `thoi_diem_ket_thuc` | — | Mốc UTC tiến trình. |
| phiên bản | `PhienBan` | `phien_ban` | — | Số phiên bản nội dung nghiệp vụ; không dùng làm concurrency token. |
| địa chỉ IP | `DiaChiIp` | `dia_chi_ip` | — | IP nguồn của request (sau proxy tin cậy). |
| ngôn ngữ | `NgonNgu` | `ngon_ngu` | — | Mã BCP 47 (`vi`/`en`). |
| tài nguyên | `TaiNguyen` | — | — | Đối tượng truy cập qua API (`HeThong.TaiNguyen.KhongTimThay`). |
| danh sách | `DanhSach` | — | — | Tiền tố tập hợp (`DanhSachQuyenHan`), loại giao diện danh sách. |
| loại đối tượng / đối tượng | `LoaiDoiTuong`; `DoiTuong` | `loai_doi_tuong`; `doi_tuong_id` | — | Tham chiếu đa hình tới bản ghi; luôn đi cặp. |
| kết quả | `KetQua` | `ket_qua` | — | Enum: `ThanhCong`, `ThatBai`. |
| lỗi | `Loi` | `loi` | — | Văn bản lỗi (đã che dữ liệu nhạy cảm) của lần thực thi thất bại; tiền tố khóa i18n `loi`. |
| id kiểu mạnh | `IdKieuManh` | — | — | Interface đánh dấu `IIdKieuManh` của mọi `<KhaiNiem>Id` (`readonly record struct` bọc một `Guid`, UUID v7; ADR-0021 QĐ 3, 4); hạ tầng nhận biết Id qua interface này. |
| loại lỗi | `LoaiLoi` | — | — | Enum phân loại lỗi miền, 5 thành viên: `KhongTimThay`, `XungDot`, `ViPhamQuyTac`, `NgoaiPhamViDuLieu`, `KhongHopLe`; thuộc tính `Loai` của kiểu lỗi miền (`kien-truc-backend.md` mục 16 dòng 3). |
| quy tắc | `QuyTac` | — | — | Quy tắc nghiệp vụ; `ViPhamQuyTac` là loại lỗi vi phạm quy tắc nghiệp vụ. |
| ngoài | `Ngoai` | — | — | Tiền tố phủ định phạm vi (`NgoaiPhamViDuLieu` = ngoài phạm vi dữ liệu của chủ thể). |
| miền | `Mien` | — | — | Miền nghiệp vụ (domain) trong tên kiểu lỗi miền `LoiMien` (QD-030, đã duyệt 2026-11-30). |
| vị trí | `ViTri` | — | — | Nơi phát sinh lỗi theo trường (API-08): JSON Pointer hoặc tên tham số; `LoaiViTriLoi` phân loại (`ThanRequest`, `ThamSo`). |
| giới hạn | `GioiHan` | — | — | Cặp tên-giá trị số đi kèm lỗi theo trường (`doDaiToiDa`, `giaTriToiThieu`; API-08). |
| thành phần so sánh | `ThanhPhan`; `SoSanh` | — | — | Các giá trị tham gia so sánh bằng của value object (`LayThanhPhanSoSanh`). |
| giá trị băm | `Hash` | `hash` | — | Băm mật mã (SHA-256 trở lên); hậu tố ghép sau khái niệm (`MatKhauHash`). |
| mã tương quan | `CorrelationId` | `correlation_id` | — | Xuyên suốt log, nhật ký, outbox; header `X-Correlation-Id`. |
| khóa idempotency | `IdempotencyKey` | `idempotency_key` | — | Header `Idempotency-Key`. |
| concurrency token | `ConcurrencyToken` | `xmin` (thư viện) | — | Chống ghi đè đồng thời, ánh xạ `xmin` PostgreSQL. |
| che dữ liệu | `Masking` | — | — | Che một phần dữ liệu cá nhân khi hiển thị, ghi log, xuất cho người không có quyền xem đầy đủ. |
| mã hóa trường | `FieldEncryption` | — | — | Mã hóa từng cột dữ liệu cá nhân nhạy cảm trước khi lưu DB. |
| dữ liệu cá nhân | `DuLieuCaNhan` | — | — | Theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP. Thuộc `Foundation` vì attribute đánh dấu `DuLieuCaNhanAttribute` (`Foundation.Domain` để thuộc tính entity module gắn được, KTB-PT-01; CH-54; CSDL-16, BM-DL-02) dùng chung cho che, log, kiểm toán, mã hóa trường của mọi module (`csdl.md` mục 13 dòng 5; chuyển từ mục 3.4, `GD2-BB-05`). |
| dữ liệu cá nhân nhạy cảm | `DuLieuCaNhanNhayCam` | — | — | Bắt buộc mã hóa trường và che khi hiển thị; cờ `NhayCam` của `DuLieuCaNhanAttribute`. |
| bí mật | `BiMat` | — | — | Giá trị cấm ghi vào log, nhật ký kiểm toán, ProblemDetails (CSDL-18, NK-08, NK-13): mật khẩu và băm mật khẩu, `Hash` API key, client secret, khóa TOTP, recovery code, token, vật liệu khóa, chuỗi kết nối. Đánh dấu bằng `BiMatAttribute` (`Foundation.Domain`) trên thuộc tính entity/DTO/command hoặc `UseBiMat` ở cấu hình model; log ghi `***`, kiểm toán bỏ hẳn khóa. Rộng hơn `Secret` (client secret, mục 8). |
| khóa mã hóa trường | `FieldEncryptionKey` | `dinh_danh.field_encryption_key` | — | Khóa AES-256-GCM của `FieldEncryption` (ADR-0023 QĐ 4): `phien_ban` (`PhienBan`, số nguyên tăng dần, là `kid` trong bản mã), `trang_thai`, `key_da_bao_ve`, `thoi_diem_tao`, `thoi_diem_thu_hoi`. Foundation định nghĩa entity; bảng nằm trong schema của `DbContext` đăng ký (`dinh_danh`). |
| khóa đã bảo vệ | `KeyDaBaoVe` | `field_encryption_key.key_da_bao_ve` | — | Vật liệu khóa đã bọc bằng Data Protection (`bytea`); không bao giờ lưu khóa ở dạng bản rõ; rỗng khi `DaThuHoi`. |
| trạng thái khóa mã hóa trường | `TrangThaiFieldEncryptionKey` | `field_encryption_key.trang_thai` | — | Enum: `DangDung` (đúng một khóa, dùng để mã hóa), `NgungDung` (chỉ để giải mã dữ liệu cũ), `DaThuHoi` (đã xóa vật liệu khóa, giải mã báo lỗi). |
| chữ ký số | `Signature` | — | — | Chữ ký số trên dữ liệu/tệp qua port `ISignatureService` (QD-029, CH-40); base không có cài đặt mặc định. |
| sao lưu / khôi phục sao lưu | `SaoLuu`; `KhoiPhucSaoLuu` | — | — | Thuộc `HaTang`: base cung cấp script/tài liệu; khôi phục phải kiểm thử định kỳ. |
| lưu trữ | `LuuTru` | — | — | Chuyển dữ liệu quá số ngày giữ lại ra kho ngoài, vẫn đọc lại được. Khác `SaoLuu`. |

### 3.2. Module Định danh (`DinhDanh`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| người dùng | `NguoiDung` | `nguoi_dung_id` | `nguoi-dung` | Con người dùng hệ thống; `NguoiDungId` = Id tài khoản. Đoạn URL chỉ cho route giao diện quản trị; API dùng `tai-khoan`, `ho-so-nguoi-dung`. |
| tài khoản | `TaiKhoan` | `dinh_danh.tai_khoan` | `tai-khoan` | Thông tin đăng nhập/liên lạc (kế thừa `IdentityUser<Guid>`). |
| tên đăng nhập | `TenDangNhap` | `tai_khoan.user_name` (thư viện) | — | Duy nhất; ánh xạ `UserName`. |
| email | `Email` | `tai_khoan.email` (thư viện) | `email` | Nguồn duy nhất của email; không module nào lưu bản sao. |
| đã xác nhận email | `DaXacNhanEmail` | `tai_khoan.email_confirmed` (thư viện) | — | Ánh xạ `EmailConfirmed`. |
| số điện thoại | `SoDienThoai` | `tai_khoan.phone_number` (thư viện) | `so-dien-thoai` | Nguồn duy nhất; dữ liệu cá nhân, hiển thị che; `HoSoNguoiDung` không lưu. |
| đã xác nhận số điện thoại | `DaXacNhanSoDienThoai` | `tai_khoan.phone_number_confirmed` (thư viện) | — | Chỉ số đã xác nhận mới gửi OTP. |
| đăng nhập / đăng xuất | `DangNhap`; `DangXuat` | — | `dang-nhap`; `dang-xuat` | Cấp phiên / kết thúc phiên và thu hồi token liên quan. |
| mật khẩu | `MatKhau` | — | `mat-khau` | Chỉ lưu giá trị băm. |
| giá trị băm mật khẩu | `MatKhauHash` | `tai_khoan.password_hash` (thư viện); `lich_su_mat_khau.mat_khau_hash` | — | Hasher Identity; không trả ra API, không ghi log. |
| chính sách mật khẩu | `ChinhSachMatKhau` | `dinh_danh.chinh_sach_mat_khau` | `chinh-sach-mat-khau` | Do quản trị an ninh cấu hình. Cột: `do_dai_toi_thieu` (`DoDaiToiThieu`), `chu_ky_doi_mat_khau_ngay` (`ChuKyDoiMatKhauNgay`), `so_mat_khau_cu_khong_duoc_dung_lai` (`SoMatKhauCuKhongDuocDungLai`), `so_lan_dang_nhap_sai_toi_da` (`SoLanDangNhapSaiToiDa`), `thoi_gian_tam_khoa_phut` (`ThoiGianTamKhoaPhut`, `integer`, `dat-ten.md` DT-CHUYEN-07). |
| lịch sử mật khẩu | `LichSuMatKhau` | `dinh_danh.lich_su_mat_khau` | — | Băm mật khẩu cũ, chặn dùng lại. |
| thời điểm đổi mật khẩu | `ThoiDiemDoiMatKhau` | `tai_khoan.thoi_diem_doi_mat_khau` | — | Mốc UTC, tính hết hạn mật khẩu. |
| yêu cầu đổi mật khẩu | `YeuCauDoiMatKhau` | `tai_khoan.yeu_cau_doi_mat_khau` | — | Buộc đổi ở lần đăng nhập tiếp theo. |
| đã khóa | `DaKhoa` | `tai_khoan.da_khoa` | — | Quản trị viên khóa thủ công. Kèm `ly_do_khoa` (`LyDoKhoa`), `thoi_diem_khoa` (`ThoiDiemKhoa`), `khoa_boi_id` (`KhoaBoiId`). |
| tạm khóa | `TamKhoa` | — | — | Khóa tự động có thời hạn khi đạt `SoLanDangNhapSaiToiDa`. Khác `DaKhoa`. |
| thời điểm hết tạm khóa | `ThoiDiemHetTamKhoa` | `tai_khoan.lockout_end` (thư viện) | — | Ánh xạ `LockoutEnd`. |
| số lần đăng nhập sai | `SoLanDangNhapSai` | `tai_khoan.access_failed_count` (thư viện) | — | Ánh xạ `AccessFailedCount`. |
| phiên đăng nhập | `PhienDangNhap` | `dinh_danh.phien_dang_nhap` | `phien-dang-nhap` | Một lần đăng nhập thành công: tài khoản, thiết bị, IP, thời điểm, hết hạn, thu hồi. Khác `Session` kỹ thuật (`dat-ten.md` DT-ANH-02). |
| thiết bị | `ThietBi` | `dinh_danh.thiet_bi` | `thiet-bi` | Trình duyệt/thiết bị đã đăng nhập; người dùng (qua `cua-toi`) và quản trị an ninh xem được. |
| xác thực đa yếu tố | `Mfa` | — | `mfa` | Thêm ít nhất một yếu tố ngoài mật khẩu (TOTP/passkey); bắt buộc với vai trò có `YeuCauMfa`. |
| đã bật MFA | `DaBatMfa` | `tai_khoan.two_factor_enabled` (thư viện) | — | Ánh xạ `TwoFactorEnabled`. |
| TOTP | `Totp` | `dinh_danh.identity_user_token` (thư viện) | `totp` | RFC 6238; khóa bí mật trong bảng token Identity. |
| passkey | `Passkey` | `dinh_danh.identity_user_passkey` (thư viện) | `passkey` | Khóa công khai WebAuthn; yếu tố MFA hoặc đăng nhập không mật khẩu. |
| recovery code | `RecoveryCode` | bảng riêng của `dinh_danh` (tên bảng/cột chờ mục 6) | `recovery-code` | Bí mật dùng một lần khi mất thiết bị MFA, lưu băm SHA-256 (BM-XT-13); tạo lại thì bộ cũ mất hiệu lực. |
| tài khoản dịch vụ | `TaiKhoanDichVu` | `dinh_danh.tai_khoan_dich_vu` | `tai-khoan-dich-vu` | Danh tính máy-với-máy; được phân công vai trò như người dùng. |
| API key | `ApiKey` | `dinh_danh.api_key` | `api-key` | Bí mật của tài khoản dịch vụ; hiển thị một lần, DB chỉ lưu băm. |
| tiền tố | `TienTo` | `api_key.tien_to` | — | Vài ký tự đầu không bí mật để nhận diện API key. |
| ứng dụng client OIDC | `UngDungClient` | `dinh_danh.openiddict_application` (thư viện) | `ung-dung-client` | Ứng dụng đăng ký với OpenIddict: client id, redirect URI, scope. |
| scope | `Scope` | `dinh_danh.openiddict_scope` (thư viện) | `scope` | Phạm vi OAuth cấp cho client. Không nhầm với `PhamViDuLieu`. |
| token | `Token` | `dinh_danh.openiddict_token` (thư viện) | — | Access/refresh/ID token, authorization code do OpenIddict phát hành; không bao giờ gửi xuống trình duyệt. |
| bản ghi ủy quyền OIDC | `OpenIddictAuthorization` | `dinh_danh.openiddict_authorization` (thư viện) | — | Chỉ dùng trong Infrastructure. |
| đăng nhập ngoài | `DangNhapNgoai` | `dinh_danh.identity_user_login` (thư viện) | `dang-nhap-ngoai` | Liên kết nhà cung cấp danh tính ngoài (LDAP/AD); tùy chọn, tắt mặc định. |

### 3.3. Module Phân quyền (`PhanQuyen`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| vai trò | `VaiTro` | `phan_quyen.vai_tro` | `vai-tro` | Tập quyền hạn được đặt tên, gán cho chủ thể qua `PhanCongVaiTro`. |
| là vai trò hệ thống | `LaVaiTroHeThong` | `vai_tro.la_vai_tro_he_thong` | — | Vai trò base tạo sẵn; không xóa, không đổi mã. |
| quản trị hệ thống | `QuanTriHeThong` | — | — | Mã vai trò hệ thống: tài khoản, đơn vị, tham số, danh mục (theo ma trận phân tách vai trò). |
| quản trị an ninh | `QuanTriAnNinh` | — | — | Mã vai trò hệ thống: chính sách mật khẩu, MFA (kể cả đặt lại), phân quyền, phiên, khóa/mở khóa tài khoản. |
| kiểm toán viên | `KiemToanVien` | — | — | Mã vai trò hệ thống chỉ đọc và xuất nhật ký. |
| yêu cầu MFA | `YeuCauMfa` | `vai_tro.yeu_cau_mfa` | — | Chủ thể giữ vai trò phải bật MFA mới đăng nhập được; bật sẵn cho ba vai trò quản trị. |
| quyền hạn | `QuyenHan` | `phan_quyen.quyen_han` | `quyen-han` | Quyền thực hiện một hành động trên một khái niệm; khai báo trong mã `<Module>.<KhaiNiem>.<HanhDong>`, đồng bộ vào DB khi khởi động. |
| mã quyền hạn | `MaQuyenHan` | `quyen_han.ma` | — | Ví dụ `PhanQuyen.VaiTro.Tao`. |
| nhóm quyền hạn | `NhomQuyenHan` | `phan_quyen.nhom_quyen_han` | `nhom-quyen-han` | Nhóm hiển thị ở màn hình phân quyền; khai báo trong mã. |
| địa chỉ mạng quản trị | `DanhSachDiaChiQuanTri` | `danh_sach_dia_chi_quan_tri` | — | Danh sách dải IP/CIDR được phép truy cập chức năng quản trị (permission thuộc nhóm quản trị, ma trận cấp độ 3 mục 5.5); lưu ở tham số hệ thống `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` (kiểu `VanBan`, mặc định rỗng = tắt, cảnh báo ở production khi trống); BM-TQ-06, QD-028. |
| quyền hạn của vai trò | `VaiTroQuyenHan` | `phan_quyen.vai_tro_quyen_han` | — | Bảng nối thuần túy; `Gan`/`HuyGan` trên `vai-tro/{vaiTroId}/quyen-han`. |
| phân công vai trò | `PhanCongVaiTro` | `phan_quyen.phan_cong_vai_tro` | `phan-cong-vai-tro` | Gán vai trò cho chủ thể (`chu_the_id` + `loai_chu_the`, chỉ `NguoiDung`/`TaiKhoanDichVu`) kèm phạm vi dữ liệu, đơn vị áp dụng, khoảng hiệu lực; tài nguyên riêng (`Tao`/`CapNhat`/`Xoa`). |
| đơn vị áp dụng | `DonViApDungId` | `phan_cong_vai_tro.don_vi_ap_dung_id` | — | Đơn vị gốc cho phạm vi `DonVi`/`DonViVaCapDuoi`; rỗng khi `CaNhan`/`ToanHeThong`. |
| phạm vi dữ liệu | `PhamViDuLieu` | `phan_cong_vai_tro.pham_vi_du_lieu` | — | Enum: `CaNhan` (bản ghi của chính chủ thể), `DonVi` (đúng đơn vị áp dụng), `DonViVaCapDuoi` (đơn vị và mọi cấp dưới), `ToanHeThong`. |
| tách nhiệm vụ | `TachNhiemVu` | — | — | Chặn một chủ thể giữ đồng thời vai trò xung đột (quản trị hệ thống và kiểm toán viên). |
| mục menu | `MucMenu` | `phan_quyen.muc_menu` | `muc-menu` | Menu điều hướng dạng cây, gắn mã quyền hạn cần có. Cột: `muc_menu_cha_id` (`MucMenuChaId`), `duong_dan` (`DuongDan`, route giao diện), `bieu_tuong` (`BieuTuong`). |

### 3.4. Module Tổ chức (`ToChuc`) — gồm dữ liệu cá nhân

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| đơn vị | `DonVi` | `to_chuc.don_vi` | `don-vi` | Nút cơ cấu tổ chức; loại do `LoaiDonVi` (mã mục danh mục, cột `don_vi.loai_don_vi`, là dữ liệu, không phải enum). Cột `don_vi_cha_id` (`DonViChaId`, rỗng với gốc). |
| cây đơn vị | `CayDonVi` | — | `cay-don-vi` | Cấu trúc phân cấp toàn bộ đơn vị. |
| đường dẫn cây | `DuongDanCay` | `don_vi.duong_dan_cay` | — | Chuỗi tổ tiên để truy vấn "đơn vị và cấp dưới"; tên cột cố định bất kể kiểu PostgreSQL. |
| cấp dưới | `CapDuoi` | — | — | Mọi đơn vị dưới một đơn vị, mọi độ sâu. |
| hồ sơ người dùng | `HoSoNguoiDung` | `to_chuc.ho_so_nguoi_dung` | `ho-so-nguoi-dung` | Nhân thân và công tác (Id = `NguoiDungId`); không chứa email, số điện thoại. Cột: `ho_ten` (`HoTen`), `chuc_vu` (`ChucVu`, mã mục danh mục), `ngay_sinh` (`NgaySinh`), `don_vi_cong_tac_id` (`DonViCongTacId`, đơn vị chính, phạm vi mặc định), `ngon_ngu`. |
| chủ thể dữ liệu | `ChuTheDuLieu` | — | — | Người mà dữ liệu cá nhân phản ánh. Khác `ChuThe`. |
| sự đồng ý xử lý dữ liệu cá nhân | `DongYXuLyDuLieu` | `to_chuc.dong_y_xu_ly_du_lieu` | `dong-y-xu-ly-du-lieu` | Chủ thể dữ liệu đồng ý một mục đích ở một phiên bản nội dung. Cột: `thoi_diem_dong_y` (`ThoiDiemDongY`), `thoi_diem_rut_lai` (`ThoiDiemRutLai`). |
| mục đích xử lý | `MucDichXuLy` | `to_chuc.muc_dich_xu_ly` | `muc-dich-xu-ly` | Mục đích công bố khi xử lý dữ liệu cá nhân: mã, nội dung, phiên bản. |

### 3.5. Module Nhật ký (`NhatKy`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| nhật ký kiểm toán | `NhatKyKiemToan` | `nhat_ky.nhat_ky_kiem_toan` | `nhat-ky-kiem-toan` | Ghi thao tác thay đổi dữ liệu/quản trị: chủ thể, thời điểm, hành động, loại đối tượng, đối tượng, `gia_tri_cu`/`gia_tri_moi` (`GiaTriCu`/`GiaTriMoi`, đã che dữ liệu nhạy cảm), kết quả, mã tương quan. Chỉ thêm, không sửa/xóa. |
| nhật ký an ninh | `NhatKyAnNinh` | `nhat_ky.nhat_ky_an_ninh` | `nhat-ky-an-ninh` | Ghi sự kiện an ninh thuộc `LoaiSuKien`. Chỉ thêm, không sửa/xóa. |
| loại sự kiện | `LoaiSuKien` | `nhat_ky_an_ninh.loai_su_kien` | — | Enum đóng; thêm thành viên phải cập nhật từ điển và `docs/tuan-thu/ma-tran-cap-do-3.md`. Thành viên: `DangNhapThanhCong`, `DangNhapThatBai`, `DangXuat`, `TamKhoaTaiKhoan`, `KhoaTaiKhoan`, `MoKhoaTaiKhoan`, `DoiMatKhau`, `DatLaiMatKhau`, `DangKyMfa`, `HuyDangKyMfa`, `DatLaiMfa`, `TaoLaiRecoveryCode`, `ThuHoiPhienDangNhap`, `TaoApiKey`, `ThuHoiApiKey`, `ThayDoiVaiTro` (tạo/sửa/xóa/khôi phục vai trò, gán/hủy gán quyền hạn), `ThayDoiPhanCongVaiTro`, `ThayDoiChinhSachMatKhau`, `ThayDoiThamSoHeThong`, `TuChoiTruyCap` (`403`, và `404` ngoài phạm vi dữ liệu — NK-04 #20), `XemDayDuDuLieuCaNhan`, `XuatNhatKy`, `KiemTraToanVenThatBai`, `TepCoMalware`. |
| mức độ | `MucDo` | `nhat_ky_an_ninh.muc_do` | — | Enum: `BinhThuong`, `CanhBao`, `NghiemTrong`. |
| hành động | `HanhDong` | `hanh_dong` | — | Động từ chuẩn (3.10) của thao tác được ghi; nhóm khóa i18n `hanhDong`. |
| số thứ tự | `SoThuTu` | `so_thu_tu` | — | Số tăng liên tục trong bảng nhật ký, phát hiện bản ghi bị xóa. |
| giá trị băm bản ghi trước | `BanGhiTruocHash` | `ban_ghi_truoc_hash` | — | Băm bản ghi liền trước, tạo chuỗi băm. |
| chống sửa đổi | `ChongSuaDoi` | — | — | Chỉ thêm, chuỗi băm, số thứ tự liên tục, trigger chặn sửa/xóa. |
| số ngày giữ lại | `SoNgayGiuLai` | — | — | Số ngày giữ nhật ký trong DB trước khi `LuuTru`; mã tham số `NhatKy.NhatKyKiemToan.SoNgayGiuLai`. |

### 3.6. Module Cấu hình (`CauHinh`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| tham số hệ thống | `ThamSoHeThong` | `cau_hinh.tham_so_he_thong` | `tham-so-he-thong` | Giá trị nghiệp vụ đổi được lúc chạy, mã `<Module>.<KhaiNiem>.<TenThamSo>` (`tham_so_he_thong.ma`, `MaThamSo`). Cột: `gia_tri_mac_dinh` (`GiaTriMacDinh`), `kieu_du_lieu`. |
| giá trị | `GiaTri` | `gia_tri` | — | Giá trị hiện hành của tham số/mục danh mục; tiền tố khóa i18n `giaTri`. |
| kiểu dữ liệu | `KieuDuLieu` | `tham_so_he_thong.kieu_du_lieu` | — | Enum: `VanBan`, `SoNguyen` (64 bit; thời lượng/kích thước kèm hậu tố đơn vị trong mã), `SoThapPhan` (`numeric`), `BatTat`. |
| danh mục | `DanhMuc` | `cau_hinh.danh_muc` | `danh-muc` | Danh sách giá trị dùng chung có mã (`danh_muc.ma`, `MaDanhMuc`; ví dụ `LoaiDonVi`, `ChucVu`). |
| mục danh mục | `MucDanhMuc` | `cau_hinh.muc_danh_muc` | `muc-danh-muc` | Giá trị trong danh mục: mã, tên, thứ tự, hiệu lực; phân cấp qua `muc_danh_muc_cha_id` (`MucDanhMucChaId`). |

### 3.7. Module Thông báo (`ThongBao`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| thông điệp | `ThongDiep` | `thong_bao.thong_diep` | `thong-diep` | Nội dung gửi một người nhận qua một kênh, kèm trạng thái gửi. Cột: `dia_chi_nhan` (`DiaChiNhan`, địa chỉ thực đã gửi, che khi hiển thị), `so_lan_thu_lai` (`SoLanThuLai`), `thoi_diem_gui` (`ThoiDiemGui`), `da_doc` (`DaDoc`), `thoi_diem_doc` (`ThoiDiemDoc`). |
| mẫu thông báo | `MauThongBao` | `thong_bao.mau_thong_bao` | `mau-thong-bao` | Tiêu đề/nội dung có biến, theo kênh và ngôn ngữ; mã `<Module>.<SuKien>` (`dat-ten.md` DT-KHAC-04). |
| biến thay thế | `BienThayThe` | — | — | `{{tenBien}}` camelCase không dấu; tập biến hợp lệ của mỗi mã mẫu khai báo trong mã. |
| kênh thông báo | `KenhThongBao` | `kenh_thong_bao` | — | Enum: `Email` (SMTP tới `TaiKhoan.Email`), `Sms` (`ISmsSender`, số đã xác nhận), `TrongUngDung` (SignalR, lưu để xem lại). |
| người nhận | `NguoiNhan` | `nguoi_nhan_id` | — | Người dùng nhận thông điệp. |
| tiêu đề / nội dung | `TieuDe`; `NoiDung` | `tieu_de`; `noi_dung` | — | Của thông điệp hoặc mẫu; `tieuDe` là nhóm khóa i18n. |
| trạng thái gửi | `TrangThaiGui` | `thong_diep.trang_thai_gui` | — | Enum: `ChuaGui` (chờ gửi/thử lại), `DaGui` (kênh đã chấp nhận), `ThatBai` (hết số lần thử lại tối đa). |

### 3.8. Module Tệp tin (`TepTin`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| tệp | `Tep` | `tep_tin.tep` | `tep` | Siêu dữ liệu tệp đã tải lên; nội dung ở kho đối tượng; chủ sở hữu qua `loai_doi_tuong` + `doi_tuong_id`. |
| tệp tạm | `TepTam` | — | — | Tệp chưa gắn đối tượng (`doi_tuong_id` rỗng); tác vụ `DonDep` xóa khi quá hạn; trạng thái suy ra, không có cột. |
| tên gốc | `TenGoc` | `tep.ten_goc` | — | Tên người dùng tải lên (đã làm sạch); không làm khóa lưu trữ. |
| loại nội dung | `ContentType` | `tep.content_type` | — | MIME xác minh từ nội dung, không tin giá trị client. |
| kích thước tệp | `KichThuocByte` | `tep.kich_thuoc_byte` | — | Byte. |
| khóa đối tượng | `ObjectKey` | `tep.object_key` | — | Khóa S3 do hệ thống sinh. |
| bucket | `Bucket` | `tep.bucket` | — | Bucket chứa tệp; tệp có malware chuyển sang bucket cách ly. |
| malware | `Malware` | — | — | Phần mềm độc hại do ClamAV phát hiện; trạng thái ở `TrangThaiQuet.CoMalware`. |
| trạng thái quét | `TrangThaiQuet` | `tep.trang_thai_quet` | — | Enum: `ChuaQuet`, `AnToan`, `CoMalware` (cách ly, không cho tải), `LoiQuet` (xử lý như chưa an toàn). Chỉ `AnToan` được tải xuống. |

### 3.9. Module Tác vụ nền (`TacVuNen`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Định nghĩa ngắn |
|---|---|---|---|---|
| tác vụ | `TacVu` | — | `tac-vu` | Tác vụ nền khai báo trong mã (lớp hậu tố `Job`), định danh bằng `MaTacVu` (`lan_chay.ma_tac_vu`, `<Module>.<TenJob bỏ hậu tố Job>`, `dat-ten.md` DT-KHAC-05). Bảng lập lịch của thư viện nằm trong schema `tac_vu_nen`. |
| lịch chạy | `LichChay` | `lich_chay` | — | Biểu thức cron. |
| lần chạy | `LanChay` | `tac_vu_nen.lan_chay` | `lan-chay` | Một lần thực thi: mã tác vụ, bắt đầu/kết thúc, kết quả, lỗi, chủ thể kích hoạt. |

### 3.10. Động từ chuẩn (hành động)

- **TD-20**: Động từ dùng cho tên slice (`<DongTu><KhaiNiem>`), đoạn `<HanhDong>` của permission code, tên phương thức, đoạn URL hành động, tên migration. Không dùng động từ ngoài bảng này.
- **TD-21**: Ngữ cảnh đặc biệt: `Xem`, `XemDayDu` chỉ ở đoạn hành động permission code; `Lay`, `LayDanhSach` chỉ làm token đầu tên slice query/phương thức đọc; `DoiTen`, `ThayDoiKieu` chỉ trong tên migration; `Luu`, `Huy` (3.11) chỉ ở frontend.
- **TD-22**: `Xoa` là xóa mềm; ngoại lệ duy nhất: trong tên lớp migration nghĩa là xóa vật lý (`DROP`).

| Khái niệm | Định danh code | Đoạn URL | Ghi chú |
|---|---|---|---|
| xem | `Xem` | — | Đọc danh sách/chi tiết (dữ liệu cá nhân che). |
| xem đầy đủ | `XemDayDu` | — | Xem không che; mọi lần dùng ghi `LoaiSuKien.XemDayDuDuLieuCaNhan`. |
| lấy / lấy danh sách | `Lay`; `LayDanhSach` | — | Query một đối tượng theo Id / danh sách có lọc, sắp xếp, phân trang. |
| tạo / tạo lại | `Tao`; `TaoLai` | —; `tao-lai` | `Tao`: trong tên migration là tạo bảng/cột. `TaoLai`: hủy bộ bí mật hiện có, sinh bộ mới (recovery code). |
| cập nhật | `CapNhat` | — | Đổi thuộc tính. |
| xóa / khôi phục | `Xoa`; `KhoiPhuc` | —; `khoi-phuc` | Xóa mềm / đưa lại sử dụng. |
| xuất / nhập | `Xuat`; `Nhap` | `xuat`; `nhap` | Ra/vào tệp (Excel, CSV, PDF). |
| khóa / mở khóa | `Khoa`; `MoKhoa` | `khoa`; `mo-khoa` | Khóa thủ công tài khoản/tài khoản dịch vụ; gỡ khóa hoặc tạm khóa. |
| thu hồi | `ThuHoi` | `thu-hoi` | Chấm dứt hiệu lực trước hạn (phiên, API key, token). |
| gán / hủy gán | `Gan`; `HuyGan` | — | Thêm/gỡ liên kết bảng nối thuần túy; HTTP `POST`/`DELETE` trên tài nguyên con, không có đoạn URL (`dat-ten.md` DT-API-02). |
| kích hoạt / hủy kích hoạt | `KichHoat`; `HuyKichHoat` | `kich-hoat`; `huy-kich-hoat` | Bật/tắt sử dụng mà không xóa. |
| đặt lại mật khẩu | `DatLaiMatKhau` | `dat-lai-mat-khau` | Qua quy trình xác minh hoặc quản trị viên khởi tạo. |
| đặt lại MFA | `DatLaiMfa` | `dat-lai-mfa` | Quản trị an ninh gỡ mọi yếu tố MFA và recovery code; đăng ký lại ở lần đăng nhập sau nếu vai trò yêu cầu. |
| đổi mật khẩu | `DoiMatKhau` | `doi-mat-khau` | Người dùng tự đổi (luôn `CuaToi`). |
| đăng ký / hủy đăng ký | `DangKy`; `HuyDangKy` | `dang-ky`; `huy-dang-ky` | Chỉ cho yếu tố xác thực (TOTP, passkey) của chính chủ thể; base không có tự đăng ký tài khoản. |
| gửi / gửi lại | `Gui`; `GuiLai` | `gui`; `gui-lai` | Thông điệp / thông điệp thất bại. |
| đánh dấu đã đọc | `DanhDauDaDoc` | `danh-dau-da-doc` | Thông điệp trong ứng dụng. |
| tải lên / tải xuống | `TaiLen`; `TaiXuong` | `tai-len`; `tai-xuong` | Tệp. |
| cách ly | `CachLy` | — | Hệ thống chuyển tệp có malware sang bucket cách ly, chặn truy cập; không có endpoint. |
| chạy ngay | `ChayNgay` | `chay-ngay` | Kích hoạt tác vụ ngoài lịch. |
| kiểm tra toàn vẹn | `KiemTraToanVen` | `kiem-tra-toan-ven` | Kiểm tra chuỗi băm và số thứ tự nhật ký. |
| đồng bộ | `DongBo` | `dong-bo` | Đưa dữ liệu khai báo trong mã (quyền hạn, nhóm quyền hạn) vào DB. |
| rút lại | `RutLai` | `rut-lai` | Rút lại sự đồng ý. |
| dọn dẹp | `DonDep` | — | Tác vụ xóa dữ liệu hết hạn (phiên, token, tệp tạm). |
| khởi tạo | `KhoiTao` | — | Tên migration đầu tiên của module và bước seed. |
| xác nhận | `XacNhan` | `xac-nhan` | Khẳng định thao tác hoặc chứng minh sở hữu email/số điện thoại (`POST /api/v1/dinh-danh/cua-toi/email/xac-nhan`). |
| đổi tên / thay đổi kiểu | `DoiTen`; `ThayDoiKieu` | — | Chỉ trong tên migration (`DoiTenCotMaTrongVaiTro`). |

### 3.11. Từ giao diện (frontend)

- **TD-23**: Loại giao diện đứng đầu tên component (`<LoaiGiaoDien><KhaiNiem>Component`) chỉ gồm 6 giá trị: `DanhSach` (3.1), `ChiTiet`, `BieuMau`, `HopThoai`, `Trang`, `BoLoc`. Component khung trong `layout/` dùng đúng một trong 5 tên khung dưới đây.

| Khái niệm | Định danh code | Đoạn URL | Ghi chú |
|---|---|---|---|
| chi tiết | `ChiTiet` | — | Xem chi tiết một đối tượng. |
| biểu mẫu | `BieuMau` | — | Nhập liệu; tên biến `FormGroup` chính (`bieuMau`). |
| hộp thoại | `HopThoai` | — | Dạng hộp thoại. |
| trang | `Trang` | — | Cấp route ghép nhiều component con. |
| bộ lọc | `BoLoc` | — | Điều kiện lọc danh sách (`BoLocVaiTroComponent`). |
| khung ứng dụng | `KhungUngDung` | — | Khung chính sau đăng nhập. |
| menu điều hướng | `MenuDieuHuong` | — | Cây mục menu đã lọc theo quyền hạn. |
| đầu trang / cuối trang | `DauTrang`; `CuoiTrang` | — | Thanh trên cùng / dải dưới cùng của khung. |
| đường dẫn điều hướng | `DuongDanDieuHuong` | — | Khác `DuongDan` (route path của mục menu). |
| công cụ | `CongCu` | — | Vùng nút thao tác (lớp CSS `__cong-cu`). |
| từ chối truy cập | `TuChoiTruyCap` | `tu-choi-truy-cap` | Trang khi thiếu quyền (route `/tu-choi-truy-cap`); cũng là `LoaiSuKien.TuChoiTruyCap`. |
| chung | `Chung` | — | Scope i18n dùng chung (`chung.hanhDong.luu`). |
| trường / gợi ý / cột | `Truong`; `GoiY`; `Cot` | — | Nhóm khóa i18n `truong` (nhãn), `goiY` (hướng dẫn nhập), `cot` (tiêu đề cột); `Cot` trong tên migration là cột DB. |
| bảng | `Bang` | — | Bảng DB trong tên migration (`TaoBangPhanCongVaiTro`). |
| lưu / hủy | `Luu`; `Huy` | — | Nút giao diện (`chung.hanhDong.luu`/`huy`); backend dùng `Tao`/`CapNhat`. |

## 4. Tên kỹ thuật và phụ trợ

- **TD-30**: Tên kỹ thuật/phụ trợ (hậu tố vai trò .NET/Angular, tên thư viện, hạ tầng, hàm, cờ, biến, DTO…) đặt theo `dat-ten.md`; không cần dòng từ điển, không bị test từ điển kiểm tra.
- **TD-31**: Từ Anh kỹ thuật chỉ có dòng ở mục 3 khi là thuộc tính/cột DB/đoạn URL/permission/enum trong mô hình nghiệp vụ (`Hash`, `CorrelationId`, `Totp`, `Passkey`, `RecoveryCode`, `Scope`, `Token`, `ContentType`, `ObjectKey`, `Bucket`, `Malware`, `Masking`, `FieldEncryption`…).
- **TD-32**: Tên kỹ thuật không được là tên Anh song song của khái niệm đã có tên Việt (mục 8). `Session` theo `dat-ten.md` DT-ANH-02; `Consent` chỉ cho màn hình consent OIDC (đồng ý xử lý dữ liệu cá nhân là `DongYXuLyDuLieu`).

## 5. Một khái niệm một tên

- **TD-40**: Mỗi khái niệm nghiệp vụ đúng một tên; không tạo từ đồng nghĩa, kể cả ghép từ (không `ThongTinNguoiDung` khi đã có `HoSoNguoiDung`).
- **TD-41**: Khái niệm đã có Id/cột dùng chung thì dùng lại, không thêm cột trùng nghĩa (email, số điện thoại một nguồn ở `TaiKhoan`).

## 6. Quy trình thêm thuật ngữ mới

- **TD-50**: Khái niệm nghiệp vụ phải có trong từ điển trước khi xuất hiện trong mã (áp dụng cho agent và lập trình viên).
- **TD-51**: Tra từ điển và mục 8 trước; đã có khái niệm cùng nghĩa thì dùng tên đã có.
- **TD-52**: Soạn dòng đủ cột theo mục 1; tên bảng trong schema module sở hữu, ≤ 63 byte; định nghĩa phân biệt được với khái niệm gần nghĩa.
- **TD-53**: Thay đổi từ điển ở commit riêng đứng trước commit dùng thuật ngữ; mô tả PR có mục "Thuật ngữ mới".
- **TD-54**: Reviewer kiểm tra dòng mới trước khi xem mã. Thuật ngữ thuộc 8 module hệ thống hoặc mục 8 phải được agent quản lý duyệt; đổi tên module (mục 2) phải được chủ dự án duyệt.
- **TD-55**: Đổi tên thuật ngữ đã dùng là thay đổi phá vỡ; cùng PR phải: cập nhật từ điển, đổi toàn bộ mã, migration đổi tên bảng/cột, migration dữ liệu cho enum lưu text, cập nhật khóa i18n, cập nhật permission code kèm migration dữ liệu phân công; thêm tên cũ vào mục 8.
- **TD-56**: Dự án tạo từ template không sửa tệp này; thuật ngữ dự án ghi vào `docs/rules/tu-dien-thuat-ngu-du-an.md` với các tiêu đề cấp 2 (mục không cần thì bỏ):
  - `## Tên dự án` — bảng `| Tên dự án (có dấu) | Định danh code | Mã dự án |`, đúng một dòng: `<TenDuAn>` PascalCase (tham số `dotnet new`), `<maduan>` chữ thường không phân tách (`dat-ten.md` DT-NET-10).
  - `## Module của dự án` — cột như bảng module mục 2.
  - `## Thuật ngữ` — bảng 5 cột như mục 3.
  - `## Cặp cấm bổ sung` — cột như mục 8.
  - `## Ngoại lệ đã duyệt` — cột như mục 7.
- **TD-57**: Test đọc đúng hai tệp (`tu-dien-thuat-ngu.md` bắt buộc, `tu-dien-thuat-ngu-du-an.md` nếu có), hợp nhất theo mục, yêu cầu không trùng định danh code, khái niệm, tên module, schema giữa hai tệp.
- **TD-58**: Test từ điển (mục 9) phải xanh trước khi merge.

## 7. Ngoại lệ đã duyệt

- **TD-60**: Tên do thư viện/công cụ đặt chỉ được miễn kiểm tra khi ghi ở đây. Người duyệt: chủ dự án (khi duyệt tài liệu này). Test đọc bảng làm danh sách miễn trừ: liệt kê đầy đủ tên hoặc mẫu tiền tố cố định (`wolverine_`), không dùng "…".

| Định danh/mẫu | Vị trí | Lý do |
|---|---|---|
| Thành viên kế thừa `IdentityUser<Guid>` (`Id`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) và cột snake_case tương ứng của `dinh_danh.tai_khoan` | Lớp `TaiKhoan`; bảng `tai_khoan` | Tên thư viện (`dat-ten.md` DT-DB-04, DT-TRON-05) |
| Chỉ mục `ix_tai_khoan_normalized_user_name`, `ix_tai_khoan_normalized_email` | Schema `dinh_danh` | Mẫu `ix_<bang>_<cot>` trên tên cột thư viện |
| Bảng `dinh_danh.identity_user_claim`, `identity_user_login`, `identity_user_token`, `identity_user_passkey`, `openiddict_application`, `openiddict_authorization`, `openiddict_scope`, `openiddict_token` cùng mọi cột, khóa, chỉ mục, ràng buộc | Schema `dinh_danh` | Tên thư viện (`dat-ten.md` DT-DB-07) |
| Bảng `data_protection_keys` (cột `id`, `friendly_name`, `xml`) | Schema `dinh_danh` | ASP.NET Core Data Protection |
| Bảng tiền tố `wolverine_` (chỉ khi ADR chọn Wolverine làm outbox) cùng cột | Schema module sở hữu outbox | Bảng envelope của Wolverine |
| Bảng `__ef_migrations_history` | Mọi schema module | Lịch sử migration EF Core |
| Cột hệ thống `xmin` | Bảng có `ConcurrencyToken` | Cột hệ thống PostgreSQL |
| Tệp gốc Angular `main.ts`, `index.html`, `styles.css`, `app.config.ts`, `app.routes.ts`, `app.component.*`; ký hiệu `AppComponent`, `appConfig`, `routes`; selector `app-root` | `src/frontend/src/`, `src/frontend/src/app/` | Tên chuẩn của Angular CLI |

- **TD-61**: Bảng do công cụ riêng của thư viện tạo, không nằm trong model EF (Quartz.NET, Hangfire, DotNetCore.CAP) không cần dòng ngoại lệ; schema vẫn phải là schema module sở hữu (`dat-ten.md` DT-DB-07).

## 8. Cặp tên cấm (tên Anh song song / đồng nghĩa)

- **TD-70**: Không tồn tại định danh nghiệp vụ dùng tên ở cột "Cấm" cho khái niệm ở cột "Dùng". Danh sách ngắn, đóng; thêm cặp theo TD-55.

| Cấm | Dùng |
|---|---|
| `User`, `Users`, `AppUser`, `ApplicationUser`, `NguoiSuDung`, `TaiKhoanNguoiDung` | `NguoiDung` / `TaiKhoan` |
| `Account` | `TaiKhoan` |
| `Role`, `Roles` | `VaiTro` |
| `Permission`, `Right`, `Privilege`, `ChucNang` (nghĩa quyền) | `QuyenHan` |
| `PermissionGroup`, `NhomQuyen` | `NhomQuyenHan` |
| `UserRole`, `RoleAssignment` | `PhanCongVaiTro` |
| `DataScope` | `PhamViDuLieu` |
| `Organization`, `Org`, `Department`, `PhongBan`, `CoQuan`, `ChiNhanh` | `DonVi` (loại cụ thể là dữ liệu `LoaiDonVi`) |
| `Tenant`, `ToChucThue` | không dùng (single-tenant) |
| `Profile`, `UserProfile`, `ThongTinCaNhan`, `ThongTin` | `HoSoNguoiDung` |
| `Device` | `ThietBi` |
| `UserSession`, `LoginSession`, `PhienLamViec` | `PhienDangNhap` |
| `TwoFactor`, `XacThucHaiBuoc`, `XacThucHaiYeuTo` | `Mfa` |
| `MaKhoiPhuc`, `MaDuPhong` | `RecoveryCode` |
| `Virus`, `MaDoc`, `PhanMemDocHai` | `Malware` |
| `NhiemMaDoc`, `Infected` | `TrangThaiQuet.CoMalware` |
| `KhoaApi`, `KhoaBiMat` | `ApiKey`, `Secret` |
| `ServiceAccount`, `TaiKhoanHeThong`, `TaiKhoanMay` | `TaiKhoanDichVu` |
| `Lockout` (do ta đặt), `KhoaTam`, `TamKhoaDen` | `TamKhoa`, `ThoiDiemHetTamKhoa` |
| `VoHieuHoa`, `Disable`, `Enable` | `HuyKichHoat`, `KichHoat` |
| `Notification`, `Message` | `ThongDiep` |
| `Template`, `MauTin` | `MauThongBao` |
| `Placeholder`, `ThamSoMau`, `ThamSoMauThongBao` | `BienThayThe` |
| `Setting`, `Settings`, `Config`, `Parameter`, `CaiDat` | `ThamSoHeThong` (nghiệp vụ); `Options` (cấu hình ứng dụng) |
| `Category`, `Catalog`, `Lookup`, `DanhMucChung` | `DanhMuc` |
| `CategoryItem`, `LookupItem`, `PhanTuDanhMuc`, `GiaTriDanhMuc` | `MucDanhMuc` |
| `AuditLog`, `AuditTrail`, `LichSuThaoTac`, `NhatKyHeThong` | `NhatKyKiemToan` |
| `SecurityLog`, `SecurityEvent` | `NhatKyAnNinh` |
| `Attachment`, `TepDinhKem` | `Tep` |
| `TempFile`, `TepTamThoi` | `TepTam` |
| `Quarantine` | `CachLy` |
| `Archive`, `LuuTruNgoai` | `LuuTru` |
| `BackgroundTask`, `CongViecNen`, `CongViec` | `TacVu` (khái niệm); hậu tố `Job` (lớp) |
| `KhoaJob`, `MaJob` | `MaTacVu` |
| `Consent` (nghĩa dữ liệu cá nhân), `ChapThuan` | `DongYXuLyDuLieu` |
| `Password` (do ta đặt), `MatMa` (nghĩa mật khẩu) | `MatKhau` |
| `Mail`, `EMail`, `ThuDienTu` | `Email` |
| `Phone` | `SoDienThoai` |
| `MenuItem`, `TrinhDon` | `MucMenu` |
| `Header`, `Footer`, `Sidebar`, `Breadcrumb`, `Shell` (tên component) | `DauTrang`, `CuoiTrang`, `MenuDieuHuong`, `DuongDanDieuHuong`, `KhungUngDung` |
| `Forbidden`, `KhongCoQuyen` (tên route/trang) | `TuChoiTruyCap` |
| `ICurrentUser`, `IUserContext`, `CurrentUser` | `IChuTheHienTai` |

- **TD-71**: Động từ nghiệp vụ (slice, phương thức, permission) chỉ dùng động từ chuẩn 3.10; không dùng `Get`/`Create`/`Update`/`Delete`/`Remove`/`Find`/`Fetch`/`Load`/`Search`/`TimKiem` làm tên query (ngoại lệ `dat-ten.md` DT-TRON-03), `Them`, `Sua`, `ThayDoi` (làm động từ slice), `Enroll`/`Register`, `Regenerate`/`SinhLai`, `Enable`/`Disable`/`VoHieuHoa`. `QuanLy` không làm hành động quyền hạn (mỗi động từ một quyền).
- **TD-72**: Đặt tên theo trách nhiệm cụ thể, không dùng `Manager`, `Helper`, `Util(s)`, `Common`, `Misc`, `Info`, `ViewModel`, `ListItem`; mốc thời gian có tiền tố `ThoiDiem` (không `CreatedAt`, `NgayTao`, `ThoiGianTao`); cờ xóa là `DaXoa` (không `IsDeleted`). Thao tác mật mã (`Encrypt`, `Decrypt`, `Hash`, `Signature`) dùng tên Anh, không `MaHoa`, `GiaiMa`, `Bam`, `ChuKySo`.
- **TD-73**: Không hậu tố số nhiều tiếng Anh trên từ tiếng Việt (`VaiTros`, `nguoi_dungs`; `dat-ten.md` DT-NEN-07).
- **TD-74** (chỉ review thủ công, test không chặn): `ThanhVien` (nghĩa người dùng), `TaiLieu` (nghĩa tệp), `GanVaiTro` (tên thực thể → `PhanCongVaiTro`), `Application`/`App`/`UngDung` (nghĩa OIDC client → `UngDungClient`), `Session` (thực thể nghiệp vụ → `PhienDangNhap`), `Unit`, `Data` (hậu tố), `Quyen`/`PhamVi`/`Mau`/`ThamSo`/`DienThoai` đứng một mình.

## 9. Kiểm tra tự động

CI chạy từ giai đoạn 2 trên mỗi PR; thất bại chặn merge. Vị trí: `src/backend/tests/BaseAuth.ArchitectureTests/TuDienThuatNgu/TuDienThuatNguTests.cs` (backend); `src/frontend/scripts/kiem-tra-tu-dien.mjs` (frontend, chạy trong lint-staged và CI). So khớp không phân biệt hoa thường.

- **TD-80** (bản thân từ điển): mỗi bảng mục 3 đủ cột theo TD-03; định danh code khớp `^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*)?$`, duy nhất; khái niệm duy nhất; cột DB khớp `^[a-z_][a-z0-9_]*(\.[a-z][a-z0-9_]*)?$` (bỏ `(thư viện)`), mỗi đoạn ≤ 63 byte, `schema` thuộc tập schema module, `bang` = snake_case của định danh code (trừ `(thư viện)`), không hai dòng cùng một bảng; đoạn URL khớp `^[a-z][a-z0-9-]*$` và bằng kebab-case của định danh code.
- **TD-81** (tên phải có trong từ điển): mọi tên entity (kiểu kế thừa `Entity`/`AggregateRoot`), `DbSet`, bảng `schema.bang` trong model EF (trừ mục 7), permission code (đoạn 1 module, đoạn 2 khái niệm trong từ điển, đoạn 3 động từ chuẩn 3.10), đoạn route dưới `/api/v{n}/` (đoạn 3 module kebab; resource là đoạn URL của từ điển, tham số route hoặc `cua-toi`), route resource frontend.
- **TD-82** (đoạn đầu mã): mã lỗi đoạn 1 ∈ module ∪ {`HeThong`}; mã tham số hệ thống, mã tác vụ, feature flag, mã mẫu thông báo đoạn 1 ∈ module.
- **TD-83** (cặp cấm): không tồn tại kiểu, thành viên, bảng, cột, route hoặc khóa i18n do ta đặt trùng một dãy token ở cột "Cấm" mục 8 (token liên tiếp, không phân biệt hoa thường); tên do thư viện đặt và mục 7 được miễn.
- **TD-84** (không kiểm tra): tên kỹ thuật/phụ trợ, biến cục bộ, tham số hàm, chuỗi hiển thị, chú thích, tên phương thức test, mã sinh tự động (`*.Designer.cs`, `*ModelSnapshot.cs`, `*.g.cs`, `*.generated.ts`). Không có kiểm tra theo âm tiết hay token ngoài TD-83.
- **TD-85**: Thông báo lỗi nêu định danh vi phạm, vị trí, mã luật TD-8x và chỉ dẫn "thêm thuật ngữ vào docs/rules/tu-dien-thuat-ngu.md theo mục 6 hoặc dùng tên đã có".
