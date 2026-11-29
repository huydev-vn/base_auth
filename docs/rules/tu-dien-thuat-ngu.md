# Từ điển thuật ngữ

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-TU-DIEN |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Hiệu lực | **BẮT BUỘC**. Mọi định danh nghiệp vụ trong mã nguồn, cơ sở dữ liệu, API, giao diện, khóa i18n, permission code phải lấy từ từ điển này. |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) — quy ước đặt tên (cách viết); từ điển này quy định **dùng từ nào** và là **nguồn sự thật duy nhất** cho danh sách cụm được phép của âm tiết hạn chế (mục 5) |

## 1. Quy ước định dạng (máy đọc được)

Từ điển được test tự động đọc (mục 9), vì vậy định dạng là quy tắc, không phải trình bày:

1. Mọi bảng thuật ngữ ở mục 3 có **đúng 8 cột, đúng thứ tự và đúng tiêu đề**:
   `| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |`
2. **Khái niệm**: tiếng Việt có dấu, chữ thường trừ tên riêng và từ viết tắt. Duy nhất trong toàn bộ các tệp từ điển.
3. **Định danh code**: đặt trong backtick, PascalCase ASCII. Thành viên enum viết `TenEnum.ThanhVien`. Duy nhất trong toàn bộ các tệp từ điển (kể cả so với tên module ở mục 2).
4. **Bảng/cột DB**: đặt trong backtick, snake_case ASCII. Ba dạng:
   - `schema.bang` — tên bảng; `schema` thuộc tập schema hợp lệ (mục 9.1 bước 3). Đoạn `bang` **phải bằng** dạng snake_case của định danh code, trừ khi có ghi chú `(thư viện)` ngay sau.
   - `bang.cot` — cột của một bảng cụ thể.
   - `cot` — cột dùng chung, xuất hiện ở nhiều bảng.
   - Nhiều giá trị phân tách bằng dấu `;`. Ghi chú `(thư viện)` nghĩa là tên do thư viện quy định (miễn so khớp với định danh code, xem `dat-ten.md` DT-DB-07). `—` nghĩa là khái niệm không có đối tượng DB riêng.
5. **Đoạn URL**: đặt trong backtick, kebab-case ASCII; **phải bằng** dạng kebab-case của định danh code. `—` nghĩa là không xuất hiện trong URL.
6. **Module sở hữu**: một trong: 8 tên module ở mục 2; tên module khai báo ở bảng "Module của dự án" trong `tu-dien-thuat-ngu-du-an.md` (mục 6 bước 7); `BuildingBlocks` (khái niệm lõi dùng chung — gồm building blocks backend và phần `core`/`shared`/`layout` của frontend); `Bff`; `HaTang` (khái niệm thuộc hạ tầng do đơn vị triển khai vận hành, base chỉ cung cấp script/tài liệu).
7. **Ngữ cảnh**: nơi định danh được phép xuất hiện **khi đứng như một đơn vị riêng** (không nằm trong một định danh dài hơn của từ điển, xem thuật toán mục 9.3 bước D). Giá trị máy đọc được, nhiều giá trị phân tách bằng `;`:

   | Giá trị | Ý nghĩa — định danh chỉ được đứng riêng ở |
   |---|---|
   | `TatCa` | Mọi nơi (không hạn chế). |
   | `PermissionCode` | Đoạn hành động (đoạn 3) của permission code; tên hằng trong lớp `<Module>QuyenHan`; đoạn tương ứng trong khóa i18n `quyenHan.*`. |
   | `Query` | Token đầu của tên slice query (slice `S` có kiểu `<S>Query`) và của mọi kiểu cùng slice (`<S>Handler`, `<S>Validator`, `<S>Endpoint`); token đầu của tên phương thức đọc dữ liệu (backend và frontend). |
   | `Migration` | Tên lớp migration EF Core (kiểu kế thừa `Microsoft.EntityFrameworkCore.Migrations.Migration`). |
   | `I18n` | Một đoạn của khóa i18n. |
   | `Frontend` | Định danh frontend do script `kiem-tra-tu-dien.mjs` quét (mục 9.3 bước F), kể cả khóa i18n. |
   | `KhongDungRieng` | Không được đứng riêng ở đâu cả; dòng này chỉ tồn tại để cung cấp token cho các định danh dài hơn chứa nó. |

8. Trong ô không dùng ký tự `|`.

## 2. Tên chốt của 8 module hệ thống

Giữ nguyên 8 tên trong bản tóm tắt quyết định. Đã kiểm tra từng tên theo 5 tiêu chí: (a) không trùng namespace .NET/thư viện phổ biến (`Identity`, `Authorization`, `Configuration`, `Logging` đều tránh được vì dùng tiếng Việt); (b) mọi âm tiết mơ hồ trong tên đều nằm trong cụm được phép ở mục 5; (c) không trùng tên khái niệm bên trong module khác; (d) chuyển đủ 4 dạng snake/kebab/camel/Pascal không xung đột; (e) **không trùng tên bất kỳ kiểu C# nào** — vì tên module là một đoạn namespace (`BaseAuth.Modules.<TenModule>`), một kiểu cùng tên làm trình biên dịch phân giải tên thành namespace và báo lỗi CS0118 (xem `dat-ten.md` DT-NET-09).

Tiêu chí (e) làm ba module ban đầu có thực thể chính trùng tên module. Cách xử lý: **giữ tên module, đổi tên thực thể** (tên module là quyết định đã chốt, thực thể là chi tiết bên trong):

| Module | Tên thực thể cũ (bị loại) | Tên thực thể mới | Lý do chọn tên mới |
|---|---|---|---|
| `ThongBao` | `ThongBao` | `ThongDiep` | Mỗi bản ghi là một thông điệp gửi tới một người nhận qua một kênh; "thông báo" là tên lĩnh vực (module). |
| `TepTin` | `TepTin` | `Tep` | Thực thể là một tệp; "tệp tin" là tên lĩnh vực. |
| `TacVuNen` | `TacVuNen` (khái niệm trong permission code/URL) | `TacVu` | Một tác vụ nền cụ thể được khai báo trong mã; "tác vụ nền" là tên lĩnh vực. |

| Tên module (có dấu) | Định danh code | Schema DB | Đoạn URL | Thư mục FE | Tiền tố permission | Trách nhiệm | Ghi chú về tên |
|---|---|---|---|---|---|---|---|
| Định danh | `DinhDanh` | `dinh_danh` | `dinh-danh` | `features/dinh-danh` | `DinhDanh.` | Tài khoản, đăng nhập/đăng xuất, MFA (TOTP, passkey, recovery code), phiên đăng nhập, thiết bị, máy chủ OpenIddict, ứng dụng client OIDC, tài khoản dịch vụ, API key, chính sách mật khẩu, lịch sử mật khẩu, đăng nhập ngoài LDAP/AD (tùy chọn) | "Định danh" (identity) bao trùm cả xác thực; không dùng "XacThuc" vì xác thực chỉ là một phần trách nhiệm |
| Phân quyền | `PhanQuyen` | `phan_quyen` | `phan-quyen` | `features/phan-quyen` | `PhanQuyen.` | Vai trò, quyền hạn, nhóm quyền hạn, phân công vai trò, phạm vi dữ liệu, tách nhiệm vụ, mục menu | Thực thể bên trong dùng `QuyenHan`, không trùng tên module |
| Tổ chức | `ToChuc` | `to_chuc` | `to-chuc` | `features/to-chuc` | `ToChuc.` | Đơn vị và cây đơn vị, hồ sơ người dùng, dữ liệu cá nhân và sự đồng ý xử lý dữ liệu cá nhân | "Tổ chức" chỉ dùng làm tên module, không dùng làm động từ |
| Nhật ký | `NhatKy` | `nhat_ky` | `nhat-ky` | `features/nhat-ky` | `NhatKy.` | Nhật ký kiểm toán, nhật ký an ninh, chống sửa đổi, kiểm tra toàn vẹn, xuất nhật ký | Thực thể là `NhatKyKiemToan`, `NhatKyAnNinh`, không trùng tên module |
| Cấu hình | `CauHinh` | `cau_hinh` | `cau-hinh` | `features/cau-hinh` | `CauHinh.` | Tham số hệ thống, danh mục dùng chung và mục danh mục | Không nhầm với cấu hình ứng dụng (appsettings) — cái đó là `Options` (kỹ thuật) |
| Thông báo | `ThongBao` | `thong_bao` | `thong-bao` | `features/thong-bao` | `ThongBao.` | Gửi thông điệp qua email (SMTP; Mailpit ở môi trường dev), SMS (qua interface), trong ứng dụng (SignalR); mẫu thông báo | Thực thể chính là `ThongDiep` (bảng `thong_bao.thong_diep`) |
| Tệp tin | `TepTin` | `tep_tin` | `tep-tin` | `features/tep-tin` | `TepTin.` | Lưu trữ tệp (MinIO/S3), quét malware (ClamAV), cách ly, tải lên, tải xuống, dọn tệp tạm | Thực thể chính là `Tep` (bảng `tep_tin.tep`); không dùng "File" (trùng `System.IO.File`) |
| Tác vụ nền | `TacVuNen` | `tac_vu_nen` | `tac-vu-nen` | `features/tac-vu-nen` | `TacVuNen.` | Lập lịch, thực thi, lịch sử lần chạy, chạy ngay tác vụ | Khái niệm một tác vụ là `TacVu`; "Nền" chỉ dùng trong cụm này (mục 5) |

Thành phần không phải module nghiệp vụ (tên tiếng Anh vì là vai trò kỹ thuật): `BuildingBlocks` (lõi dùng chung), `Bff` (host BFF), `Api` (host API), `AppHost`, `ServiceDefaults` (Aspire). Tiền tố mã lỗi xuyên suốt không thuộc module: `HeThong` — **chỉ** dùng làm đoạn đầu của mã lỗi (xem `dat-ten.md` DT-KHAC-01), không dùng cho permission code, mã tham số, mã tác vụ, feature flag, mã mẫu thông báo.

## 3. Thuật ngữ

### 3.1. Dùng chung (lõi)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| hệ thống | `HeThong` | — | — | System | BuildingBlocks | TatCa | Toàn bộ ứng dụng; dùng làm tiền tố mã lỗi xuyên suốt và làm loại chủ thể khi hệ thống tự thực hiện hành động. |
| từ điển thuật ngữ | `TuDienThuatNgu` | — | — | Glossary | BuildingBlocks | TatCa | Tài liệu này; tên dùng cho test kiểm tra từ điển (`TuDienThuatNguTests`) và script `kiem-tra-tu-dien.mjs`. |
| chủ thể | `ChuThe` | `chu_the_id` | — | Principal | BuildingBlocks | TatCa | Đối tượng đã xác thực đang thực hiện hành động hoặc được phân công vai trò: người dùng, tài khoản dịch vụ hoặc chính hệ thống. Khác "chủ thể dữ liệu". |
| loại chủ thể | `LoaiChuThe` | `loai_chu_the` | — | Principal type | BuildingBlocks | TatCa | Enum phân biệt chủ thể: `NguoiDung`, `TaiKhoanDichVu`, `HeThong`. Luôn đi cặp với `chu_the_id` khi một cột có thể trỏ tới nhiều loại chủ thể. |
| loại chủ thể: người dùng | `LoaiChuThe.NguoiDung` | — | — | User principal | BuildingBlocks | TatCa | Chủ thể là một người dùng đăng nhập. |
| loại chủ thể: tài khoản dịch vụ | `LoaiChuThe.TaiKhoanDichVu` | — | — | Service principal | BuildingBlocks | TatCa | Chủ thể là một tài khoản dịch vụ (máy-với-máy). |
| loại chủ thể: hệ thống | `LoaiChuThe.HeThong` | — | — | System principal | BuildingBlocks | TatCa | Hành động do hệ thống tự thực hiện (tác vụ nền, seed dữ liệu). |
| chủ thể hiện tại | `ChuTheHienTai` | — | — | Current principal | BuildingBlocks | TatCa | Abstraction `IChuTheHienTai` cung cấp chủ thể của request/tác vụ đang chạy; mã nghiệp vụ không đọc `ClaimsPrincipal` trực tiếp. |
| của tôi | `CuaToi` | — | `cua-toi` | Self-service (my …) | BuildingBlocks | TatCa | Đánh dấu thao tác tự phục vụ: chủ thể hiện tại (loại `NguoiDung`) thao tác trên dữ liệu của chính mình. Là đoạn URL ngay sau đoạn module và là hậu tố tên slice (xem `dat-ten.md` DT-API-10). Không cần permission code. |
| định danh kỹ thuật | `Id` | `id` | — | Identifier | BuildingBlocks | TatCa | Khóa chính kỹ thuật kiểu uuid, không mang nghĩa nghiệp vụ, không hiển thị cho người dùng cuối như một mã. |
| mã | `Ma` | `ma` | — | Code | BuildingBlocks | TatCa | **Chỉ một nghĩa**: mã nghiệp vụ dạng chuỗi, người đọc được, duy nhất trong phạm vi khái niệm (mã vai trò, mã danh mục, mã quyền hạn, mã lỗi, mã tác vụ, mã tham số). Không dùng cho khóa chính, bí mật, mật mã, phần mềm độc hại. |
| mã lỗi | `MaLoi` | — | — | Error code | BuildingBlocks | TatCa | Chuỗi định danh một loại lỗi dạng `<Module>.<KhaiNiem>.<MoTaLoi>` (`dat-ten.md` DT-KHAC-01); trả trong thuộc tính `code` của ProblemDetails và là cơ sở sinh khóa i18n `loi.*`. |
| tên | `Ten` | `ten` | — | Name | BuildingBlocks | TatCa | Tên hiển thị của một đối tượng. |
| mô tả | `MoTa` | `mo_ta` | — | Description | BuildingBlocks | TatCa | Văn bản mô tả tùy chọn. |
| ghi chú | `GhiChu` | `ghi_chu` | — | Note | BuildingBlocks | TatCa | Ghi chú nội bộ tùy chọn. |
| bản ghi | `BanGhi` | — | — | Record | BuildingBlocks | TatCa | Một dòng dữ liệu nghiệp vụ đã lưu. |
| thứ tự | `ThuTu` | `thu_tu` | — | Sort order | BuildingBlocks | TatCa | Số nguyên quyết định thứ tự hiển thị. |
| trạng thái | `TrangThai` | `trang_thai` | — | Status | BuildingBlocks | TatCa | Tiền tố cho enum trạng thái của một khái niệm (`TrangThaiGui`, `TrangThaiQuet`). |
| đã kích hoạt | `DaKichHoat` | `da_kich_hoat` | — | Enabled | BuildingBlocks | TatCa | Cờ bật/tắt sử dụng một đối tượng (ứng dụng client, API key, tài khoản dịch vụ, mẫu thông báo). |
| thời điểm tạo | `ThoiDiemTao` | `thoi_diem_tao` | — | Created at | BuildingBlocks | TatCa | Mốc thời gian UTC tạo bản ghi. |
| tạo bởi | `TaoBoiId` | `tao_boi_id` | — | Created by | BuildingBlocks | TatCa | Id chủ thể tạo bản ghi. |
| thời điểm cập nhật | `ThoiDiemCapNhat` | `thoi_diem_cap_nhat` | — | Updated at | BuildingBlocks | TatCa | Mốc thời gian UTC cập nhật gần nhất. |
| cập nhật bởi | `CapNhatBoiId` | `cap_nhat_boi_id` | — | Updated by | BuildingBlocks | TatCa | Id chủ thể cập nhật gần nhất. |
| đã xóa | `DaXoa` | `da_xoa` | — | Soft deleted | BuildingBlocks | TatCa | Cờ xóa mềm; bản ghi đã xóa bị lọc khỏi truy vấn mặc định. |
| thời điểm xóa | `ThoiDiemXoa` | `thoi_diem_xoa` | — | Deleted at | BuildingBlocks | TatCa | Mốc thời gian UTC xóa mềm. |
| xóa bởi | `XoaBoiId` | `xoa_boi_id` | — | Deleted by | BuildingBlocks | TatCa | Id chủ thể thực hiện xóa mềm. |
| hiệu lực từ | `HieuLucTu` | `hieu_luc_tu` | — | Valid from | BuildingBlocks | TatCa | Mốc bắt đầu có hiệu lực (bao gồm). |
| hiệu lực đến | `HieuLucDen` | `hieu_luc_den` | — | Valid to | BuildingBlocks | TatCa | Mốc hết hiệu lực (không bao gồm); rỗng nghĩa là vô thời hạn. |
| hết hạn | `HetHan` | — | — | Expired | BuildingBlocks | TatCa | Đã quá thời điểm hết hạn. |
| thời điểm hết hạn | `ThoiDiemHetHan` | `thoi_diem_het_han` | — | Expires at | BuildingBlocks | TatCa | Mốc thời gian UTC đối tượng hết giá trị sử dụng (phiên đăng nhập, API key). |
| thời điểm thu hồi | `ThoiDiemThuHoi` | `thoi_diem_thu_hoi` | — | Revoked at | BuildingBlocks | TatCa | Mốc thời gian UTC đối tượng bị thu hồi chủ động trước hạn. |
| thu hồi bởi | `ThuHoiBoiId` | `thu_hoi_boi_id` | — | Revoked by | BuildingBlocks | TatCa | Id chủ thể thực hiện thu hồi. |
| thời điểm bắt đầu | `ThoiDiemBatDau` | `thoi_diem_bat_dau` | — | Started at | BuildingBlocks | TatCa | Mốc thời gian UTC bắt đầu một tiến trình. |
| thời điểm kết thúc | `ThoiDiemKetThuc` | `thoi_diem_ket_thuc` | — | Finished at | BuildingBlocks | TatCa | Mốc thời gian UTC kết thúc một tiến trình. |
| phiên bản | `PhienBan` | `phien_ban` | — | Version | BuildingBlocks | TatCa | Số phiên bản nội dung nghiệp vụ (ví dụ phiên bản nội dung mục đích xử lý). Không dùng cho concurrency token. |
| địa chỉ IP | `DiaChiIp` | `dia_chi_ip` | — | IP address | BuildingBlocks | TatCa | Địa chỉ IP nguồn của request (sau khi xử lý proxy tin cậy). |
| ngôn ngữ | `NgonNgu` | `ngon_ngu` | — | Language | BuildingBlocks | TatCa | Mã ngôn ngữ BCP 47 (`vi` hoặc `en`) gắn với một đối tượng: ngôn ngữ giao diện người dùng chọn (`ho_so_nguoi_dung.ngon_ngu`), ngôn ngữ của mẫu thông báo (`mau_thong_bao.ngon_ngu`). |
| tài nguyên | `TaiNguyen` | — | — | Resource | BuildingBlocks | TatCa | Đối tượng được truy cập qua API; dùng trong mã lỗi xuyên suốt (`HeThong.TaiNguyen.KhongTimThay`). |
| danh sách | `DanhSach` | — | — | List | BuildingBlocks | TatCa | Tiền tố cho tập hợp (`DanhSachQuyenHan`) và loại giao diện danh sách. |
| loại đối tượng | `LoaiDoiTuong` | `loai_doi_tuong` | — | Entity type | BuildingBlocks | TatCa | Định danh code của khái niệm (ví dụ `VaiTro`) của bản ghi nghiệp vụ được tham chiếu theo kiểu đa hình: đối tượng bị tác động trong nhật ký; đối tượng sở hữu một tệp. |
| đối tượng | `DoiTuong` | `doi_tuong_id` | — | Entity | BuildingBlocks | TatCa | Bản ghi nghiệp vụ được tham chiếu theo kiểu đa hình; luôn đi cặp `loai_doi_tuong` + `doi_tuong_id`. |
| kết quả | `KetQua` | `ket_qua` | — | Outcome | BuildingBlocks | TatCa | Enum kết quả của một hành động: `ThanhCong`, `ThatBai`. |
| kết quả: thành công | `KetQua.ThanhCong` | — | — | Success | BuildingBlocks | TatCa | Hành động hoàn tất như mong đợi. |
| kết quả: thất bại | `KetQua.ThatBai` | — | — | Failure | BuildingBlocks | TatCa | Hành động không hoàn tất. |
| lỗi | `Loi` | `loi` | — | Error | BuildingBlocks | TatCa | Thông tin lỗi dạng văn bản (đã che dữ liệu nhạy cảm) gắn với một lần thực thi thất bại; tiền tố khóa i18n `loi`. |
| giá trị băm | `Hash` | `hash` | — | Hash | BuildingBlocks | TatCa | Kết quả băm mật mã (SHA-256 trở lên) của một nội dung; dùng cho tệp, bản ghi nhật ký, API key. |
| mã tương quan | `CorrelationId` | `correlation_id` | — | Correlation ID | BuildingBlocks | TatCa | Mã gắn với một request xuyên suốt log, nhật ký, outbox; truyền qua header `X-Correlation-Id`. |
| khóa idempotency | `IdempotencyKey` | `idempotency_key` | — | Idempotency key | BuildingBlocks | TatCa | Giá trị client gửi qua header `Idempotency-Key` để lệnh lặp lại không bị thực hiện hai lần. |
| concurrency token | `ConcurrencyToken` | `xmin` (thư viện) | — | Concurrency token | BuildingBlocks | TatCa | Giá trị chống ghi đè đồng thời, ánh xạ cột hệ thống `xmin` của PostgreSQL. |
| che dữ liệu | `Masking` | — | — | Data masking | BuildingBlocks | TatCa | Thay một phần giá trị dữ liệu cá nhân bằng ký tự che khi hiển thị, ghi log, xuất dữ liệu cho người không có quyền xem đầy đủ. |
| mã hóa trường | `FieldEncryption` | — | — | Field-level encryption | BuildingBlocks | TatCa | Mã hóa giá trị từng cột chứa dữ liệu cá nhân nhạy cảm trước khi lưu DB. |
| sao lưu | `SaoLuu` | — | — | Backup | HaTang | TatCa | Bản sao dữ liệu (DB, kho tệp) để khôi phục khi sự cố; base cung cấp script và hướng dẫn, đơn vị triển khai vận hành. |
| khôi phục sao lưu | `KhoiPhucSaoLuu` | — | — | Restore from backup | HaTang | TatCa | Đưa dữ liệu từ bản sao lưu trở lại hệ thống; phải được kiểm thử định kỳ. |
| lưu trữ | `LuuTru` | — | — | Archive | HaTang | TatCa | Chuyển dữ liệu (ví dụ nhật ký quá số ngày giữ lại trong DB) ra kho lưu trữ ngoài hệ thống trực tuyến, vẫn đọc lại được khi cần. Khác "sao lưu" (bản sao để khôi phục sự cố). |

### 3.2. Module Định danh (`DinhDanh`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| người dùng | `NguoiDung` | `nguoi_dung_id` | `nguoi-dung` | User | DinhDanh | TatCa | Con người sử dụng hệ thống. Id người dùng (`NguoiDungId`) chính là Id của tài khoản. Đoạn URL chỉ dùng cho route giao diện quản trị người dùng; API dùng `tai-khoan` và `ho-so-nguoi-dung`. |
| tài khoản | `TaiKhoan` | `dinh_danh.tai_khoan` | `tai-khoan` | User account | DinhDanh | TatCa | Thông tin đăng nhập và liên lạc xác thực của một người dùng (kế thừa `IdentityUser<Guid>`): tên đăng nhập, email, số điện thoại, mật khẩu băm, MFA, trạng thái khóa. |
| tên đăng nhập | `TenDangNhap` | `tai_khoan.user_name` (thư viện) | — | User name | DinhDanh | TatCa | Chuỗi duy nhất người dùng nhập khi đăng nhập; ánh xạ `IdentityUser.UserName`. |
| email | `Email` | `tai_khoan.email` (thư viện) | `email` | Email | DinhDanh | TatCa | Nguồn sự thật duy nhất cho địa chỉ email của người dùng: nhận thông báo, đặt lại mật khẩu; ánh xạ `IdentityUser.Email`. Không module nào lưu bản sao. |
| đã xác nhận email | `DaXacNhanEmail` | `tai_khoan.email_confirmed` (thư viện) | — | Email confirmed | DinhDanh | TatCa | Cờ người dùng đã chứng minh sở hữu email; ánh xạ `IdentityUser.EmailConfirmed`. |
| số điện thoại | `SoDienThoai` | `tai_khoan.phone_number` (thư viện) | `so-dien-thoai` | Phone number | DinhDanh | TatCa | Nguồn sự thật duy nhất cho số điện thoại của người dùng: liên hệ, nhận SMS/OTP; ánh xạ `IdentityUser.PhoneNumber`. Là dữ liệu cá nhân, hiển thị dạng che với người không có quyền xem đầy đủ. `HoSoNguoiDung` không lưu số điện thoại. |
| đã xác nhận số điện thoại | `DaXacNhanSoDienThoai` | `tai_khoan.phone_number_confirmed` (thư viện) | — | Phone number confirmed | DinhDanh | TatCa | Cờ người dùng đã chứng minh sở hữu số điện thoại; ánh xạ `IdentityUser.PhoneNumberConfirmed`. Chỉ số đã xác nhận mới được dùng để gửi OTP. |
| đăng nhập | `DangNhap` | — | `dang-nhap` | Sign in | DinhDanh | TatCa | Quá trình chứng minh danh tính để được cấp phiên đăng nhập. |
| đăng xuất | `DangXuat` | — | `dang-xuat` | Sign out | DinhDanh | TatCa | Kết thúc phiên đăng nhập hiện tại và thu hồi token liên quan. |
| mật khẩu | `MatKhau` | — | `mat-khau` | Password | DinhDanh | TatCa | Bí mật người dùng nhớ để đăng nhập; chỉ lưu giá trị băm. |
| giá trị băm mật khẩu | `MatKhauHash` | `tai_khoan.password_hash` (thư viện); `lich_su_mat_khau.mat_khau_hash` | — | Password hash | DinhDanh | TatCa | Kết quả băm mật khẩu bằng hasher của Identity; không bao giờ trả ra API hay ghi log. |
| chính sách mật khẩu | `ChinhSachMatKhau` | `dinh_danh.chinh_sach_mat_khau` | `chinh-sach-mat-khau` | Password policy | DinhDanh | TatCa | Bộ quy định độ dài, độ phức tạp, chu kỳ đổi, số mật khẩu cũ không được dùng lại, số lần đăng nhập sai tối đa, thời gian tạm khóa; do quản trị an ninh cấu hình. |
| độ dài tối thiểu | `DoDaiToiThieu` | `chinh_sach_mat_khau.do_dai_toi_thieu` | — | Minimum length | DinhDanh | TatCa | Số ký tự tối thiểu của mật khẩu. |
| chu kỳ đổi mật khẩu | `ChuKyDoiMatKhauNgay` | `chinh_sach_mat_khau.chu_ky_doi_mat_khau_ngay` | — | Password maximum age (days) | DinhDanh | TatCa | Số ngày tối đa một mật khẩu được dùng trước khi bắt buộc đổi. |
| số mật khẩu cũ không được dùng lại | `SoMatKhauCuKhongDuocDungLai` | `chinh_sach_mat_khau.so_mat_khau_cu_khong_duoc_dung_lai` | — | Password history count | DinhDanh | TatCa | Số mật khẩu gần nhất không được đặt lại. |
| số lần đăng nhập sai tối đa | `SoLanDangNhapSaiToiDa` | `chinh_sach_mat_khau.so_lan_dang_nhap_sai_toi_da` | — | Maximum failed sign-in attempts | DinhDanh | TatCa | Ngưỡng số lần đăng nhập sai liên tiếp; đạt ngưỡng thì tài khoản bị tạm khóa. |
| thời gian tạm khóa | `ThoiGianTamKhoaPhut` | `chinh_sach_mat_khau.thoi_gian_tam_khoa_phut` | — | Lockout duration (minutes) | DinhDanh | TatCa | Số phút tạm khóa sau khi đạt số lần đăng nhập sai tối đa. Lưu `integer` (`dat-ten.md` DT-CHUYEN-07). |
| lịch sử mật khẩu | `LichSuMatKhau` | `dinh_danh.lich_su_mat_khau` | — | Password history | DinhDanh | TatCa | Các giá trị băm mật khẩu cũ của tài khoản, dùng để chặn dùng lại. |
| thời điểm đổi mật khẩu | `ThoiDiemDoiMatKhau` | `tai_khoan.thoi_diem_doi_mat_khau` | — | Password changed at | DinhDanh | TatCa | Mốc thời gian UTC đổi mật khẩu gần nhất, dùng tính hết hạn mật khẩu. |
| yêu cầu đổi mật khẩu | `YeuCauDoiMatKhau` | `tai_khoan.yeu_cau_doi_mat_khau` | — | Must change password | DinhDanh | TatCa | Cờ buộc người dùng đổi mật khẩu ở lần đăng nhập tiếp theo. |
| đã khóa | `DaKhoa` | `tai_khoan.da_khoa` | — | Disabled by administrator | DinhDanh | TatCa | Tài khoản bị quản trị viên khóa thủ công; không đăng nhập được cho tới khi được mở khóa. |
| lý do khóa | `LyDoKhoa` | `tai_khoan.ly_do_khoa` | — | Lock reason | DinhDanh | TatCa | Lý do quản trị viên ghi khi khóa tài khoản. |
| thời điểm khóa | `ThoiDiemKhoa` | `tai_khoan.thoi_diem_khoa` | — | Locked at | DinhDanh | TatCa | Mốc thời gian UTC khóa thủ công. |
| khóa bởi | `KhoaBoiId` | `tai_khoan.khoa_boi_id` | — | Locked by | DinhDanh | TatCa | Id chủ thể khóa tài khoản. |
| tạm khóa | `TamKhoa` | — | — | Lockout | DinhDanh | TatCa | Khóa tự động có thời hạn khi số lần đăng nhập sai đạt số lần đăng nhập sai tối đa. Khác "đã khóa" (thủ công). |
| thời điểm hết tạm khóa | `ThoiDiemHetTamKhoa` | `tai_khoan.lockout_end` (thư viện) | — | Lockout end | DinhDanh | TatCa | Mốc thời gian UTC hết tạm khóa; ánh xạ `IdentityUser.LockoutEnd`. |
| số lần đăng nhập sai | `SoLanDangNhapSai` | `tai_khoan.access_failed_count` (thư viện) | — | Failed sign-in count | DinhDanh | TatCa | Số lần đăng nhập sai liên tiếp hiện tại; ánh xạ `IdentityUser.AccessFailedCount`. |
| phiên đăng nhập | `PhienDangNhap` | `dinh_danh.phien_dang_nhap` | `phien-dang-nhap` | Sign-in session | DinhDanh | TatCa | Bản ghi nghiệp vụ của một lần đăng nhập thành công: tài khoản, thiết bị, địa chỉ IP, thời điểm, hết hạn, thu hồi. Khác `Session` kỹ thuật (xem `dat-ten.md` DT-ANH-02). |
| thiết bị | `ThietBi` | `dinh_danh.thiet_bi` | `thiet-bi` | Device | DinhDanh | TatCa | Trình duyệt/thiết bị đã dùng để đăng nhập, nhận diện qua user agent và dấu hiệu kỹ thuật; người dùng (qua `cua-toi`) và quản trị an ninh xem được danh sách. |
| xác thực đa yếu tố | `Mfa` | — | `mfa` | Multi-factor authentication | DinhDanh | TatCa | Đăng nhập yêu cầu thêm ít nhất một yếu tố ngoài mật khẩu (TOTP hoặc passkey). Bắt buộc với tài khoản giữ vai trò có cờ yêu cầu MFA. |
| đã bật MFA | `DaBatMfa` | `tai_khoan.two_factor_enabled` (thư viện) | — | MFA enabled | DinhDanh | TatCa | Cờ tài khoản đã đăng ký ít nhất một yếu tố MFA; ánh xạ `IdentityUser.TwoFactorEnabled`. |
| TOTP | `Totp` | `dinh_danh.identity_user_token` (thư viện) | `totp` | Time-based one-time password | DinhDanh | TatCa | Mã một lần theo thời gian (RFC 6238) sinh bởi ứng dụng authenticator; khóa bí mật lưu trong bảng token của Identity. |
| passkey | `Passkey` | `dinh_danh.identity_user_passkey` (thư viện) | `passkey` | Passkey (WebAuthn credential) | DinhDanh | TatCa | Thông tin xác thực khóa công khai theo chuẩn WebAuthn, dùng làm yếu tố MFA hoặc đăng nhập không mật khẩu. |
| recovery code | `RecoveryCode` | `dinh_danh.identity_user_token` (thư viện) | `recovery-code` | Recovery code | DinhDanh | TatCa | Bí mật dùng một lần để đăng nhập khi mất thiết bị MFA; sinh theo bộ, mỗi lần tạo lại thì bộ cũ mất hiệu lực. Giữ thuật ngữ của Identity (`GenerateNewTwoFactorRecoveryCodesAsync`), không dịch để tránh nhầm với `Ma` (mã nghiệp vụ) và `KhoiPhuc` (khôi phục bản ghi). |
| tài khoản dịch vụ | `TaiKhoanDichVu` | `dinh_danh.tai_khoan_dich_vu` | `tai-khoan-dich-vu` | Service account | DinhDanh | TatCa | Danh tính không phải con người cho hệ thống bên ngoài gọi API (máy-với-máy); được phân công vai trò như người dùng (`loai_chu_the = 'TaiKhoanDichVu'`). |
| API key | `ApiKey` | `dinh_danh.api_key` | `api-key` | API key | DinhDanh | TatCa | Chuỗi bí mật cấp cho tài khoản dịch vụ để xác thực; chỉ hiển thị một lần khi tạo, DB chỉ lưu giá trị băm. |
| tiền tố | `TienTo` | `api_key.tien_to` | — | Prefix | DinhDanh | TatCa | Vài ký tự đầu không bí mật của API key, dùng để nhận diện khóa trong danh sách và nhật ký. |
| ứng dụng client OIDC | `UngDungClient` | `dinh_danh.openiddict_application` (thư viện) | `ung-dung-client` | OIDC client application | DinhDanh | TatCa | Ứng dụng được đăng ký với máy chủ OpenIddict (BFF, tài khoản dịch vụ, ứng dụng tích hợp) kèm client id, redirect URI, scope được phép. |
| scope | `Scope` | `dinh_danh.openiddict_scope` (thư viện) | `scope` | OAuth scope | DinhDanh | TatCa | Phạm vi truy cập theo OAuth 2.x được cấp cho client. Không nhầm với phạm vi dữ liệu. |
| token | `Token` | `dinh_danh.openiddict_token` (thư viện) | — | Token | DinhDanh | TatCa | Access token, refresh token, ID token, authorization code do OpenIddict phát hành. Không bao giờ được gửi xuống trình duyệt. |
| bản ghi ủy quyền OIDC | `OpenIddictAuthorization` | `dinh_danh.openiddict_authorization` (thư viện) | — | OIDC authorization | DinhDanh | TatCa | Bản ghi của OpenIddict về việc một client được cấp quyền cho một tài khoản; tên thư viện, chỉ dùng trong Infrastructure. |
| đăng nhập ngoài | `DangNhapNgoai` | `dinh_danh.identity_user_login` (thư viện) | `dang-nhap-ngoai` | External login | DinhDanh | TatCa | Liên kết tài khoản với nhà cung cấp danh tính bên ngoài (LDAP/AD); tùy chọn mở rộng, tắt mặc định. |

### 3.3. Module Phân quyền (`PhanQuyen`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| vai trò | `VaiTro` | `phan_quyen.vai_tro` | `vai-tro` | Role | PhanQuyen | TatCa | Tập quyền hạn được đặt tên, gán cho chủ thể (người dùng hoặc tài khoản dịch vụ) qua phân công vai trò. |
| là vai trò hệ thống | `LaVaiTroHeThong` | `vai_tro.la_vai_tro_he_thong` | — | Built-in role flag | PhanQuyen | TatCa | Cờ đánh dấu vai trò do base tạo sẵn; không xóa, không đổi mã. |
| quản trị hệ thống | `QuanTriHeThong` | — | — | System administrator | PhanQuyen | TatCa | Mã vai trò hệ thống quản trị vận hành: tài khoản, đơn vị, tham số, danh mục. Phạm vi chi tiết theo ma trận phân tách vai trò. |
| quản trị an ninh | `QuanTriAnNinh` | — | — | Security administrator | PhanQuyen | TatCa | Mã vai trò hệ thống quản trị an ninh: chính sách mật khẩu, MFA (kể cả đặt lại MFA), phân quyền, phiên đăng nhập, khóa/mở khóa tài khoản. Phạm vi chi tiết theo ma trận phân tách vai trò. |
| kiểm toán viên | `KiemToanVien` | — | — | Auditor | PhanQuyen | TatCa | Mã vai trò hệ thống chỉ đọc và xuất nhật ký kiểm toán, nhật ký an ninh; không được thay đổi dữ liệu. |
| yêu cầu MFA | `YeuCauMfa` | `vai_tro.yeu_cau_mfa` | — | MFA required | PhanQuyen | TatCa | Cờ trên vai trò: chủ thể được phân công vai trò này phải bật MFA mới đăng nhập được. Bật sẵn cho ba vai trò quản trị. |
| quyền hạn | `QuyenHan` | `phan_quyen.quyen_han` | `quyen-han` | Permission | PhanQuyen | TatCa | Quyền thực hiện một hành động trên một khái niệm, khai báo trong mã dạng `<Module>.<KhaiNiem>.<HanhDong>` và đồng bộ vào DB khi khởi động. |
| mã quyền hạn | `MaQuyenHan` | `quyen_han.ma` | — | Permission code | PhanQuyen | TatCa | Chuỗi định danh quyền hạn, ví dụ `PhanQuyen.VaiTro.Tao`. |
| nhóm quyền hạn | `NhomQuyenHan` | `phan_quyen.nhom_quyen_han` | `nhom-quyen-han` | Permission group | PhanQuyen | TatCa | Nhóm hiển thị các quyền hạn theo module và khái niệm trên màn hình phân quyền; khai báo trong mã cùng quyền hạn. |
| quyền hạn của vai trò | `VaiTroQuyenHan` | `phan_quyen.vai_tro_quyen_han` | — | Role permission | PhanQuyen | TatCa | Bảng nối thuần túy giữa vai trò và quyền hạn; thao tác qua động từ `Gan`/`HuyGan` trên tài nguyên con `vai-tro/{vaiTroId}/quyen-han`. |
| phân công vai trò | `PhanCongVaiTro` | `phan_quyen.phan_cong_vai_tro` | `phan-cong-vai-tro` | Role assignment | PhanQuyen | TatCa | Việc gán một vai trò cho một chủ thể (cặp cột `chu_the_id` + `loai_chu_the`, chỉ nhận `NguoiDung` hoặc `TaiKhoanDichVu`), kèm phạm vi dữ liệu, đơn vị áp dụng và khoảng hiệu lực. Là tài nguyên riêng (thao tác `Tao`/`CapNhat`/`Xoa`). |
| đơn vị áp dụng | `DonViApDungId` | `phan_cong_vai_tro.don_vi_ap_dung_id` | — | Scoped unit | PhanQuyen | TatCa | Đơn vị làm gốc khi tính phạm vi dữ liệu `DonVi`/`DonViVaCapDuoi` của một phân công vai trò; rỗng khi phạm vi là `CaNhan` hoặc `ToanHeThong`. |
| phạm vi dữ liệu | `PhamViDuLieu` | `phan_cong_vai_tro.pham_vi_du_lieu` | — | Data scope | PhanQuyen | TatCa | Giới hạn tập bản ghi chủ thể được thao tác theo đơn vị. Enum: `CaNhan`, `DonVi`, `DonViVaCapDuoi`, `ToanHeThong`. |
| phạm vi dữ liệu: cá nhân | `PhamViDuLieu.CaNhan` | — | — | Own records | PhanQuyen | TatCa | Chỉ bản ghi do chính chủ thể tạo hoặc gắn với chính chủ thể. |
| phạm vi dữ liệu: đơn vị | `PhamViDuLieu.DonVi` | — | — | Unit | PhanQuyen | TatCa | Bản ghi thuộc đúng đơn vị áp dụng của phân công. |
| phạm vi dữ liệu: đơn vị và cấp dưới | `PhamViDuLieu.DonViVaCapDuoi` | — | — | Unit and descendants | PhanQuyen | TatCa | Bản ghi thuộc đơn vị áp dụng và mọi đơn vị cấp dưới trong cây đơn vị. |
| phạm vi dữ liệu: toàn hệ thống | `PhamViDuLieu.ToanHeThong` | — | — | Whole system | PhanQuyen | TatCa | Mọi bản ghi, không giới hạn theo đơn vị. |
| tách nhiệm vụ | `TachNhiemVu` | — | — | Separation of duties | PhanQuyen | TatCa | Quy tắc chặn một chủ thể giữ đồng thời các vai trò xung đột (ví dụ quản trị hệ thống và kiểm toán viên). |
| mục menu | `MucMenu` | `phan_quyen.muc_menu` | `muc-menu` | Menu item | PhanQuyen | TatCa | Một mục trong menu điều hướng giao diện, gắn mã quyền hạn cần có để hiển thị; tổ chức dạng cây. |
| mục menu cha | `MucMenuChaId` | `muc_menu.muc_menu_cha_id` | — | Parent menu item | PhanQuyen | TatCa | Tham chiếu tới mục menu cấp trên; rỗng nếu là gốc. |
| đường dẫn | `DuongDan` | `muc_menu.duong_dan` | — | Route path | PhanQuyen | TatCa | Đường dẫn route giao diện mà mục menu trỏ tới. |
| biểu tượng | `BieuTuong` | `muc_menu.bieu_tuong` | — | Icon | PhanQuyen | TatCa | Tên biểu tượng hiển thị cạnh mục menu. |

### 3.4. Module Tổ chức (`ToChuc`) — gồm dữ liệu cá nhân

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| đơn vị | `DonVi` | `to_chuc.don_vi` | `don-vi` | Organization unit | ToChuc | TatCa | Một nút trong cơ cấu tổ chức (cơ quan, phòng ban, chi nhánh…); loại cụ thể do loại đơn vị quy định. |
| loại đơn vị | `LoaiDonVi` | `don_vi.loai_don_vi` | — | Unit type | ToChuc | TatCa | Mã mục của danh mục `LoaiDonVi` (ví dụ cơ quan, phòng ban); là dữ liệu, không phải enum trong mã. |
| đơn vị cha | `DonViChaId` | `don_vi.don_vi_cha_id` | — | Parent unit | ToChuc | TatCa | Tham chiếu đơn vị cấp trên trực tiếp; rỗng với đơn vị gốc. |
| cây đơn vị | `CayDonVi` | — | `cay-don-vi` | Organization tree | ToChuc | TatCa | Cấu trúc phân cấp của toàn bộ đơn vị. |
| đường dẫn cây | `DuongDanCay` | `don_vi.duong_dan_cay` | — | Tree path | ToChuc | TatCa | Chuỗi tổ tiên của đơn vị, dùng truy vấn nhanh "đơn vị và cấp dưới". Tên cột và thuộc tính cố định là `duong_dan_cay`/`DuongDanCay` bất kể kiểu cột PostgreSQL được chọn. |
| cấp dưới | `CapDuoi` | — | — | Descendants | ToChuc | TatCa | Mọi đơn vị nằm dưới một đơn vị trong cây, ở mọi độ sâu. |
| hồ sơ người dùng | `HoSoNguoiDung` | `to_chuc.ho_so_nguoi_dung` | `ho-so-nguoi-dung` | User profile | ToChuc | TatCa | Thông tin nhân thân và công tác của người dùng (họ tên, chức vụ, ngày sinh, đơn vị công tác, ngôn ngữ); Id bằng `NguoiDungId`. Không chứa email và số điện thoại (nguồn ở `TaiKhoan`). |
| họ và tên | `HoTen` | `ho_so_nguoi_dung.ho_ten` | — | Full name | ToChuc | TatCa | Họ và tên đầy đủ có dấu. |
| chức vụ | `ChucVu` | `ho_so_nguoi_dung.chuc_vu` | — | Position | ToChuc | TatCa | Mã mục của danh mục `ChucVu`. |
| ngày sinh | `NgaySinh` | `ho_so_nguoi_dung.ngay_sinh` | — | Date of birth | ToChuc | TatCa | Ngày sinh; dữ liệu cá nhân. |
| đơn vị công tác | `DonViCongTacId` | `ho_so_nguoi_dung.don_vi_cong_tac_id` | — | Primary unit | ToChuc | TatCa | Đơn vị chính mà người dùng thuộc về; dùng xác định phạm vi dữ liệu `CaNhan`/`DonVi` mặc định. |
| dữ liệu cá nhân | `DuLieuCaNhan` | — | — | Personal data | ToChuc | TatCa | Thông tin gắn với hoặc giúp xác định một con người cụ thể theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP. |
| dữ liệu cá nhân nhạy cảm | `DuLieuCaNhanNhayCam` | — | — | Sensitive personal data | ToChuc | TatCa | Dữ liệu cá nhân thuộc danh mục nhạy cảm theo pháp luật; bắt buộc mã hóa trường và che khi hiển thị. |
| chủ thể dữ liệu | `ChuTheDuLieu` | — | — | Data subject | ToChuc | TatCa | Người mà dữ liệu cá nhân phản ánh. Khác "chủ thể" (principal). |
| sự đồng ý xử lý dữ liệu cá nhân | `DongYXuLyDuLieu` | `to_chuc.dong_y_xu_ly_du_lieu` | `dong-y-xu-ly-du-lieu` | Consent | ToChuc | TatCa | Bản ghi chủ thể dữ liệu đồng ý cho một mục đích xử lý ở một phiên bản nội dung, kèm thời điểm đồng ý và thời điểm rút lại. Dùng thuật ngữ "đồng ý" theo văn bản luật. |
| mục đích xử lý | `MucDichXuLy` | `to_chuc.muc_dich_xu_ly` | `muc-dich-xu-ly` | Processing purpose | ToChuc | TatCa | Mục đích được công bố khi thu thập/xử lý dữ liệu cá nhân, có mã, nội dung và phiên bản. |
| thời điểm đồng ý | `ThoiDiemDongY` | `dong_y_xu_ly_du_lieu.thoi_diem_dong_y` | — | Consented at | ToChuc | TatCa | Mốc thời gian UTC chủ thể dữ liệu đồng ý. |
| thời điểm rút lại | `ThoiDiemRutLai` | `dong_y_xu_ly_du_lieu.thoi_diem_rut_lai` | — | Withdrawn at | ToChuc | TatCa | Mốc thời gian UTC chủ thể dữ liệu rút lại sự đồng ý. |

### 3.5. Module Nhật ký (`NhatKy`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| nhật ký kiểm toán | `NhatKyKiemToan` | `nhat_ky.nhat_ky_kiem_toan` | `nhat-ky-kiem-toan` | Audit log | NhatKy | TatCa | Mỗi bản ghi ghi một thao tác thay đổi dữ liệu hoặc thao tác quản trị: chủ thể, thời điểm, hành động, loại đối tượng, đối tượng, giá trị cũ/mới, kết quả, mã tương quan. Chỉ được thêm, không được sửa/xóa. |
| nhật ký an ninh | `NhatKyAnNinh` | `nhat_ky.nhat_ky_an_ninh` | `nhat-ky-an-ninh` | Security log | NhatKy | TatCa | Mỗi bản ghi ghi một sự kiện an ninh thuộc enum `LoaiSuKien`. Chỉ được thêm, không được sửa/xóa. |
| loại sự kiện | `LoaiSuKien` | `nhat_ky_an_ninh.loai_su_kien` | — | Security event type | NhatKy | TatCa | Enum phân loại sự kiện an ninh; danh sách thành viên đóng ở các dòng `LoaiSuKien.*` dưới đây. Thêm thành viên phải cập nhật từ điển và ma trận đáp ứng cấp độ 3. |
| loại sự kiện: đăng nhập thành công | `LoaiSuKien.DangNhapThanhCong` | — | — | Sign-in succeeded | NhatKy | TatCa | Đăng nhập thành công (bằng mật khẩu, MFA, passkey, recovery code hoặc đăng nhập ngoài; cách thức ghi trong chi tiết sự kiện). |
| loại sự kiện: đăng nhập thất bại | `LoaiSuKien.DangNhapThatBai` | — | — | Sign-in failed | NhatKy | TatCa | Đăng nhập không thành công vì bất kỳ lý do nào. |
| loại sự kiện: đăng xuất | `LoaiSuKien.DangXuat` | — | — | Signed out | NhatKy | TatCa | Người dùng đăng xuất. |
| loại sự kiện: tạm khóa tài khoản | `LoaiSuKien.TamKhoaTaiKhoan` | — | — | Account locked out | NhatKy | TatCa | Tài khoản bị tạm khóa tự động do đạt số lần đăng nhập sai tối đa. |
| loại sự kiện: khóa tài khoản | `LoaiSuKien.KhoaTaiKhoan` | — | — | Account disabled | NhatKy | TatCa | Quản trị viên khóa thủ công một tài khoản hoặc tài khoản dịch vụ. |
| loại sự kiện: mở khóa tài khoản | `LoaiSuKien.MoKhoaTaiKhoan` | — | — | Account unlocked | NhatKy | TatCa | Gỡ trạng thái khóa hoặc tạm khóa. |
| loại sự kiện: đổi mật khẩu | `LoaiSuKien.DoiMatKhau` | — | — | Password changed | NhatKy | TatCa | Người dùng tự đổi mật khẩu. |
| loại sự kiện: đặt lại mật khẩu | `LoaiSuKien.DatLaiMatKhau` | — | — | Password reset | NhatKy | TatCa | Mật khẩu được đặt lại qua quy trình xác minh hoặc do quản trị viên khởi tạo. |
| loại sự kiện: đăng ký MFA | `LoaiSuKien.DangKyMfa` | — | — | MFA factor registered | NhatKy | TatCa | Đăng ký thêm một yếu tố MFA (TOTP hoặc passkey). |
| loại sự kiện: hủy đăng ký MFA | `LoaiSuKien.HuyDangKyMfa` | — | — | MFA factor removed | NhatKy | TatCa | Người dùng gỡ một yếu tố MFA của chính mình. |
| loại sự kiện: đặt lại MFA | `LoaiSuKien.DatLaiMfa` | — | — | MFA reset by administrator | NhatKy | TatCa | Quản trị an ninh gỡ toàn bộ yếu tố MFA và recovery code của một tài khoản. |
| loại sự kiện: tạo lại recovery code | `LoaiSuKien.TaoLaiRecoveryCode` | — | — | Recovery codes regenerated | NhatKy | TatCa | Sinh bộ recovery code mới, bộ cũ mất hiệu lực. |
| loại sự kiện: thu hồi phiên đăng nhập | `LoaiSuKien.ThuHoiPhienDangNhap` | — | — | Session revoked | NhatKy | TatCa | Một phiên đăng nhập bị thu hồi trước hạn (bởi chính người dùng hoặc quản trị an ninh). |
| loại sự kiện: tạo API key | `LoaiSuKien.TaoApiKey` | — | — | API key created | NhatKy | TatCa | Cấp API key mới cho tài khoản dịch vụ. |
| loại sự kiện: thu hồi API key | `LoaiSuKien.ThuHoiApiKey` | — | — | API key revoked | NhatKy | TatCa | Thu hồi API key. |
| loại sự kiện: thay đổi vai trò | `LoaiSuKien.ThayDoiVaiTro` | — | — | Role changed | NhatKy | TatCa | Tạo, cập nhật, xóa, khôi phục vai trò hoặc gán/hủy gán quyền hạn của vai trò. |
| loại sự kiện: thay đổi phân công vai trò | `LoaiSuKien.ThayDoiPhanCongVaiTro` | — | — | Role assignment changed | NhatKy | TatCa | Tạo, cập nhật, xóa phân công vai trò. |
| loại sự kiện: thay đổi chính sách mật khẩu | `LoaiSuKien.ThayDoiChinhSachMatKhau` | — | — | Password policy changed | NhatKy | TatCa | Cập nhật chính sách mật khẩu. |
| loại sự kiện: thay đổi tham số hệ thống | `LoaiSuKien.ThayDoiThamSoHeThong` | — | — | System parameter changed | NhatKy | TatCa | Cập nhật một tham số hệ thống. |
| loại sự kiện: từ chối truy cập | `LoaiSuKien.TuChoiTruyCap` | — | — | Access denied | NhatKy | TatCa | Request bị từ chối vì thiếu quyền hạn hoặc ngoài phạm vi dữ liệu (HTTP 403). |
| loại sự kiện: xem đầy đủ dữ liệu cá nhân | `LoaiSuKien.XemDayDuDuLieuCaNhan` | — | — | Unmasked personal data viewed | NhatKy | TatCa | Chủ thể dùng quyền hạn `XemDayDu` để xem dữ liệu cá nhân không che. |
| loại sự kiện: xuất nhật ký | `LoaiSuKien.XuatNhatKy` | — | — | Log exported | NhatKy | TatCa | Xuất nhật ký kiểm toán hoặc nhật ký an ninh ra tệp. |
| loại sự kiện: kiểm tra toàn vẹn thất bại | `LoaiSuKien.KiemTraToanVenThatBai` | — | — | Integrity check failed | NhatKy | TatCa | Kiểm tra toàn vẹn phát hiện chuỗi băm hoặc số thứ tự nhật ký bị phá vỡ. |
| loại sự kiện: tệp có malware | `LoaiSuKien.TepCoMalware` | — | — | Malware detected | NhatKy | TatCa | Trình quét phát hiện malware trong tệp tải lên; tệp đã bị cách ly. |
| mức độ | `MucDo` | `nhat_ky_an_ninh.muc_do` | — | Severity | NhatKy | TatCa | Enum mức nghiêm trọng của sự kiện an ninh: `BinhThuong`, `CanhBao`, `NghiemTrong`. |
| mức độ: bình thường | `MucDo.BinhThuong` | — | — | Information | NhatKy | TatCa | Sự kiện bình thường cần lưu vết. |
| mức độ: cảnh báo | `MucDo.CanhBao` | — | — | Warning | NhatKy | TatCa | Sự kiện bất thường cần chú ý (ví dụ nhiều lần đăng nhập sai). |
| mức độ: nghiêm trọng | `MucDo.NghiemTrong` | — | — | Critical | NhatKy | TatCa | Sự kiện cần xử lý ngay (ví dụ kiểm tra toàn vẹn thất bại, tệp có malware). |
| hành động | `HanhDong` | `hanh_dong` | — | Action | NhatKy | TatCa | Động từ chuẩn (mục 3.10) mô tả thao tác được ghi nhật ký kiểm toán (`Tao`, `CapNhat`, `Xoa`…); cũng là nhóm khóa i18n `hanhDong`. |
| giá trị cũ | `GiaTriCu` | `nhat_ky_kiem_toan.gia_tri_cu` | — | Old values | NhatKy | TatCa | Giá trị các trường trước thay đổi (đã che dữ liệu nhạy cảm). |
| giá trị mới | `GiaTriMoi` | `nhat_ky_kiem_toan.gia_tri_moi` | — | New values | NhatKy | TatCa | Giá trị các trường sau thay đổi (đã che dữ liệu nhạy cảm). |
| số thứ tự | `SoThuTu` | `so_thu_tu` | — | Sequence number | NhatKy | TatCa | Số tăng liên tục trong một bảng nhật ký, dùng phát hiện bản ghi bị xóa. |
| giá trị băm bản ghi trước | `BanGhiTruocHash` | `ban_ghi_truoc_hash` | — | Previous record hash | NhatKy | TatCa | Giá trị băm của bản ghi liền trước, tạo chuỗi băm chống sửa đổi. Ghép theo mẫu "khái niệm tiếng Việt + hậu tố `Hash`" như `MatKhauHash`. |
| chống sửa đổi | `ChongSuaDoi` | — | — | Tamper protection | NhatKy | TatCa | Tập biện pháp đảm bảo nhật ký không bị sửa/xóa mà không bị phát hiện: chỉ cho phép thêm, chuỗi băm, số thứ tự liên tục, trigger chặn sửa/xóa. |
| số ngày giữ lại | `SoNgayGiuLai` | — | — | Retention days | NhatKy | TatCa | Số ngày nhật ký phải được giữ trong DB trước khi được phép chuyển sang lưu trữ (`LuuTru`) theo chính sách. Là mã tham số hệ thống `NhatKy.NhatKyKiemToan.SoNgayGiuLai`. |

### 3.6. Module Cấu hình (`CauHinh`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| tham số hệ thống | `ThamSoHeThong` | `cau_hinh.tham_so_he_thong` | `tham-so-he-thong` | System parameter | CauHinh | TatCa | Giá trị cấu hình nghiệp vụ thay đổi được lúc chạy bởi quản trị viên, có mã dạng `<Module>.<KhaiNiem>.<TenThamSo>`. |
| mã tham số | `MaThamSo` | `tham_so_he_thong.ma` | — | Parameter code | CauHinh | TatCa | Mã duy nhất của tham số hệ thống. |
| giá trị | `GiaTri` | `gia_tri` | — | Value | CauHinh | TatCa | Giá trị hiện hành của tham số hoặc mục danh mục; cũng là tiền tố khóa i18n `giaTri`. |
| giá trị mặc định | `GiaTriMacDinh` | `tham_so_he_thong.gia_tri_mac_dinh` | — | Default value | CauHinh | TatCa | Giá trị dùng khi chưa được cấu hình. |
| kiểu dữ liệu | `KieuDuLieu` | `tham_so_he_thong.kieu_du_lieu` | — | Data type | CauHinh | TatCa | Enum kiểu giá trị của tham số để kiểm tra hợp lệ và hiển thị ô nhập phù hợp: `VanBan`, `SoNguyen`, `SoThapPhan`, `BatTat`. |
| kiểu dữ liệu: văn bản | `KieuDuLieu.VanBan` | — | — | Text | CauHinh | TatCa | Chuỗi ký tự. |
| kiểu dữ liệu: số nguyên | `KieuDuLieu.SoNguyen` | — | — | Integer | CauHinh | TatCa | Số nguyên 64 bit; tham số thời lượng/kích thước dùng kiểu này kèm hậu tố đơn vị trong mã tham số. |
| kiểu dữ liệu: số thập phân | `KieuDuLieu.SoThapPhan` | — | — | Decimal | CauHinh | TatCa | Số thập phân (`numeric`). |
| kiểu dữ liệu: bật tắt | `KieuDuLieu.BatTat` | — | — | Boolean | CauHinh | TatCa | Giá trị đúng/sai, hiển thị dạng công tắc. |
| danh mục | `DanhMuc` | `cau_hinh.danh_muc` | `danh-muc` | Lookup list | CauHinh | TatCa | Một danh sách giá trị dùng chung có mã (ví dụ `LoaiDonVi`, `ChucVu`). |
| mã danh mục | `MaDanhMuc` | `danh_muc.ma` | — | Lookup list code | CauHinh | TatCa | Mã duy nhất của danh mục. |
| mục danh mục | `MucDanhMuc` | `cau_hinh.muc_danh_muc` | `muc-danh-muc` | Lookup item | CauHinh | TatCa | Một giá trị trong danh mục, có mã, tên, thứ tự, hiệu lực; có thể phân cấp. |
| mục danh mục cha | `MucDanhMucChaId` | `muc_danh_muc.muc_danh_muc_cha_id` | — | Parent lookup item | CauHinh | TatCa | Tham chiếu mục cấp trên trong danh mục phân cấp. |

### 3.7. Module Thông báo (`ThongBao`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| thông điệp | `ThongDiep` | `thong_bao.thong_diep` | `thong-diep` | Notification message | ThongBao | TatCa | Một nội dung cụ thể gửi tới một người nhận qua một kênh, kèm trạng thái gửi. Là thực thể chính của module ThongBao. |
| mẫu thông báo | `MauThongBao` | `thong_bao.mau_thong_bao` | `mau-thong-bao` | Notification template | ThongBao | TatCa | Tiêu đề và nội dung có biến thay thế cho một sự kiện, theo kênh và ngôn ngữ; có mã dạng `<Module>.<SuKien>` (`dat-ten.md` DT-KHAC-04). |
| biến thay thế | `BienThayThe` | — | — | Template placeholder | ThongBao | TatCa | Chỗ giữ giá trị trong tiêu đề/nội dung mẫu thông báo, viết `{{tenBien}}` với `tenBien` camelCase không dấu theo từ điển; tập biến hợp lệ của mỗi mã mẫu được khai báo trong mã. |
| kênh thông báo | `KenhThongBao` | `kenh_thong_bao` | — | Channel | ThongBao | TatCa | Enum phương tiện gửi: `Email`, `Sms`, `TrongUngDung`. |
| kênh: email | `KenhThongBao.Email` | — | — | Email | ThongBao | TatCa | Gửi qua SMTP (Mailpit ở môi trường dev) tới `TaiKhoan.Email`. |
| kênh: SMS | `KenhThongBao.Sms` | — | — | SMS | ThongBao | TatCa | Gửi qua nhà cung cấp SMS triển khai interface `ISmsSender` tới `TaiKhoan.PhoneNumber` đã xác nhận. |
| kênh: trong ứng dụng | `KenhThongBao.TrongUngDung` | — | — | In-app | ThongBao | TatCa | Đẩy tới giao diện qua SignalR và lưu để xem lại. |
| người nhận | `NguoiNhan` | `nguoi_nhan_id` | — | Recipient | ThongBao | TatCa | Người dùng nhận thông điệp. |
| địa chỉ nhận | `DiaChiNhan` | `thong_diep.dia_chi_nhan` | — | Destination address | ThongBao | TatCa | Email hoặc số điện thoại thực tế đã gửi tới tại thời điểm gửi (đã che khi hiển thị); là bản ghi lịch sử, không phải nguồn liên lạc. |
| tiêu đề | `TieuDe` | `tieu_de` | — | Subject | ThongBao | TatCa | Tiêu đề thông điệp hoặc mẫu; cũng là nhóm khóa i18n `tieuDe`. |
| nội dung | `NoiDung` | `noi_dung` | — | Body | ThongBao | TatCa | Nội dung thông điệp hoặc mẫu. |
| trạng thái gửi | `TrangThaiGui` | `thong_diep.trang_thai_gui` | — | Delivery status | ThongBao | TatCa | Enum: `ChuaGui`, `DaGui`, `ThatBai`. |
| trạng thái gửi: chưa gửi | `TrangThaiGui.ChuaGui` | — | — | Pending | ThongBao | TatCa | Đã tạo, đang chờ gửi hoặc chờ thử lại. |
| trạng thái gửi: đã gửi | `TrangThaiGui.DaGui` | — | — | Sent | ThongBao | TatCa | Kênh đã chấp nhận thông điệp. |
| trạng thái gửi: thất bại | `TrangThaiGui.ThatBai` | — | — | Failed | ThongBao | TatCa | Gửi không thành công sau số lần thử lại tối đa. |
| số lần thử lại | `SoLanThuLai` | `thong_diep.so_lan_thu_lai` | — | Retry count | ThongBao | TatCa | Số lần đã thử gửi lại. |
| thời điểm gửi | `ThoiDiemGui` | `thong_diep.thoi_diem_gui` | — | Sent at | ThongBao | TatCa | Mốc thời gian UTC gửi thành công. |
| đã đọc | `DaDoc` | `thong_diep.da_doc` | — | Read | ThongBao | TatCa | Cờ người nhận đã xem thông điệp trong ứng dụng. |
| thời điểm đọc | `ThoiDiemDoc` | `thong_diep.thoi_diem_doc` | — | Read at | ThongBao | TatCa | Mốc thời gian UTC người nhận đánh dấu đã đọc. |

### 3.8. Module Tệp tin (`TepTin`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| tệp | `Tep` | `tep_tin.tep` | `tep` | File | TepTin | TatCa | Siêu dữ liệu của một tệp đã tải lên; nội dung nằm trong kho đối tượng (MinIO/S3). Gắn với bản ghi nghiệp vụ sở hữu qua cặp `loai_doi_tuong` + `doi_tuong_id`. Là thực thể chính của module TepTin. |
| tệp tạm | `TepTam` | — | — | Temporary file | TepTin | TatCa | Tệp đã tải lên nhưng chưa gắn đối tượng sở hữu (`doi_tuong_id` rỗng); bị tác vụ `DonDep` xóa khi quá thời hạn cấu hình. Là trạng thái suy ra, không có cột riêng. |
| tên gốc | `TenGoc` | `tep.ten_goc` | — | Original file name | TepTin | TatCa | Tên tệp người dùng tải lên (đã làm sạch ký tự nguy hiểm); không dùng làm khóa lưu trữ. |
| loại nội dung | `ContentType` | `tep.content_type` | — | Content type | TepTin | TatCa | Kiểu MIME đã xác minh từ nội dung tệp, không tin giá trị client gửi. |
| kích thước tệp | `KichThuocByte` | `tep.kich_thuoc_byte` | — | Size in bytes | TepTin | TatCa | Kích thước tệp tính bằng byte. |
| khóa đối tượng | `ObjectKey` | `tep.object_key` | — | Object key | TepTin | TatCa | Khóa của tệp trong kho đối tượng S3, do hệ thống sinh. |
| bucket | `Bucket` | `tep.bucket` | — | Bucket | TepTin | TatCa | Tên bucket chứa tệp trong kho đối tượng; tệp có malware được chuyển sang bucket cách ly. |
| malware | `Malware` | — | — | Malware | TepTin | TatCa | Phần mềm độc hại do trình quét ClamAV phát hiện. Dùng thuật ngữ tiếng Anh theo `dat-ten.md` DT-MOHO-03 (tránh âm tiết mơ hồ `Ma`, `Doc`). |
| trạng thái quét | `TrangThaiQuet` | `tep.trang_thai_quet` | — | Scan status | TepTin | TatCa | Enum kết quả quét ClamAV: `ChuaQuet`, `AnToan`, `CoMalware`, `LoiQuet`. Chỉ tệp `AnToan` được tải xuống. |
| trạng thái quét: chưa quét | `TrangThaiQuet.ChuaQuet` | — | — | Pending scan | TepTin | TatCa | Tệp vừa tải lên, chưa có kết quả quét. |
| trạng thái quét: an toàn | `TrangThaiQuet.AnToan` | — | — | Clean | TepTin | TatCa | Quét xong, không phát hiện malware. |
| trạng thái quét: có malware | `TrangThaiQuet.CoMalware` | — | — | Infected | TepTin | TatCa | Phát hiện malware; tệp bị cách ly, không cho tải xuống. |
| trạng thái quét: lỗi quét | `TrangThaiQuet.LoiQuet` | — | — | Scan error | TepTin | TatCa | Không quét được; xử lý như chưa an toàn. |

### 3.9. Module Tác vụ nền (`TacVuNen`)

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| tác vụ | `TacVu` | — | `tac-vu` | Background job | TacVuNen | TatCa | Một tác vụ nền cụ thể chạy ngoài luồng request theo lịch hoặc theo yêu cầu, khai báo trong mã (lớp có hậu tố `Job`), định danh bằng mã tác vụ. Bảng lập lịch thuộc thư viện, nằm trong schema `tac_vu_nen`. |
| mã tác vụ | `MaTacVu` | `lan_chay.ma_tac_vu` | — | Job key | TacVuNen | TatCa | Mã duy nhất của tác vụ dạng `<Module>.<TenJob bỏ hậu tố Job>` (`dat-ten.md` DT-KHAC-05). |
| lịch chạy | `LichChay` | `lich_chay` | — | Schedule | TacVuNen | TatCa | Biểu thức cron quy định thời điểm chạy định kỳ của tác vụ. |
| lần chạy | `LanChay` | `tac_vu_nen.lan_chay` | `lan-chay` | Job run | TacVuNen | TatCa | Bản ghi một lần thực thi tác vụ: mã tác vụ, thời điểm bắt đầu/kết thúc, kết quả, lỗi, chủ thể kích hoạt. |

### 3.10. Động từ chuẩn (hành động)

Dùng cho: tên slice (`<DongTu><KhaiNiem>`), đoạn `<HanhDong>` của permission code, tên phương thức, đoạn URL hành động, tên migration. Không dùng động từ ngoài bảng này.

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| xem | `Xem` | — | — | Read | BuildingBlocks | PermissionCode | Quyền hạn đọc danh sách và chi tiết (dữ liệu cá nhân hiển thị dạng che). |
| xem đầy đủ | `XemDayDu` | — | — | Read unmasked | BuildingBlocks | PermissionCode | Quyền hạn xem dữ liệu cá nhân không che; mọi lần dùng được ghi nhật ký an ninh (`LoaiSuKien.XemDayDuDuLieuCaNhan`). |
| lấy | `Lay` | — | — | Get | BuildingBlocks | Query | Query đọc một đối tượng theo Id (`LayVaiTroQuery`), phương thức đọc (`LayTheoIdAsync`). |
| lấy danh sách | `LayDanhSach` | — | — | List | BuildingBlocks | Query | Query đọc danh sách có lọc, sắp xếp, phân trang (`LayDanhSachVaiTroQuery`). |
| tạo | `Tao` | — | — | Create | BuildingBlocks | TatCa | Tạo đối tượng mới. Trong tên migration: tạo bảng/cột. |
| tạo lại | `TaoLai` | — | `tao-lai` | Regenerate | BuildingBlocks | TatCa | Hủy bộ giá trị bí mật hiện có và sinh bộ mới (recovery code). |
| cập nhật | `CapNhat` | — | — | Update | BuildingBlocks | TatCa | Thay đổi thuộc tính đối tượng đã có. |
| xóa | `Xoa` | — | — | Delete | BuildingBlocks | TatCa | Xóa mềm đối tượng. **Ngoại lệ duy nhất:** trong tên lớp migration, `Xoa` nghĩa là xóa vật lý bảng/cột (`DROP`). |
| khôi phục | `KhoiPhuc` | — | `khoi-phuc` | Restore | BuildingBlocks | TatCa | Đưa đối tượng đã xóa mềm trở lại sử dụng. |
| xuất | `Xuat` | — | `xuat` | Export | BuildingBlocks | TatCa | Xuất dữ liệu ra tệp (Excel, CSV, PDF). |
| nhập | `Nhap` | — | `nhap` | Import | BuildingBlocks | TatCa | Nhập dữ liệu từ tệp. |
| khóa | `Khoa` | — | `khoa` | Lock | BuildingBlocks | TatCa | Khóa thủ công một tài khoản/tài khoản dịch vụ để ngừng sử dụng. |
| mở khóa | `MoKhoa` | — | `mo-khoa` | Unlock | BuildingBlocks | TatCa | Gỡ trạng thái khóa hoặc tạm khóa. |
| thu hồi | `ThuHoi` | — | `thu-hoi` | Revoke | BuildingBlocks | TatCa | Chấm dứt hiệu lực trước hạn (phiên đăng nhập, API key, token). |
| gán | `Gan` | — | — | Assign | BuildingBlocks | TatCa | Thêm liên kết vào bảng nối thuần túy (gán quyền hạn cho vai trò). Biểu diễn HTTP bằng `POST` lên tài nguyên con, không có đoạn URL `gan` (`dat-ten.md` DT-API-02). |
| hủy gán | `HuyGan` | — | — | Unassign | BuildingBlocks | TatCa | Gỡ liên kết khỏi bảng nối thuần túy. Biểu diễn HTTP bằng `DELETE` trên tài nguyên con, không có đoạn URL `huy-gan`. |
| kích hoạt | `KichHoat` | — | `kich-hoat` | Enable | BuildingBlocks | TatCa | Bật sử dụng đối tượng. |
| hủy kích hoạt | `HuyKichHoat` | — | `huy-kich-hoat` | Disable | BuildingBlocks | TatCa | Tắt sử dụng đối tượng mà không xóa. |
| đặt lại mật khẩu | `DatLaiMatKhau` | — | `dat-lai-mat-khau` | Reset password | BuildingBlocks | TatCa | Đặt mật khẩu mới qua quy trình xác minh hoặc do quản trị viên khởi tạo. |
| đặt lại MFA | `DatLaiMfa` | — | `dat-lai-mfa` | Reset MFA | BuildingBlocks | TatCa | Quản trị an ninh gỡ toàn bộ yếu tố MFA (TOTP, passkey) và recovery code của một tài khoản khi người dùng mất thiết bị; người dùng phải đăng ký lại ở lần đăng nhập tiếp theo nếu vai trò yêu cầu MFA. |
| đổi mật khẩu | `DoiMatKhau` | — | `doi-mat-khau` | Change password | BuildingBlocks | TatCa | Người dùng tự đổi mật khẩu khi biết mật khẩu hiện tại (luôn là thao tác `CuaToi`). |
| đăng ký | `DangKy` | — | `dang-ky` | Register (enroll) | BuildingBlocks | TatCa | Đăng ký một yếu tố xác thực (TOTP, passkey) cho tài khoản của chính chủ thể. Không dùng cho "đăng ký tài khoản" (base không có tự đăng ký tài khoản). |
| hủy đăng ký | `HuyDangKy` | — | `huy-dang-ky` | Unenroll | BuildingBlocks | TatCa | Gỡ một yếu tố xác thực đã đăng ký của chính chủ thể. |
| gửi | `Gui` | — | `gui` | Send | BuildingBlocks | TatCa | Gửi thông điệp. |
| gửi lại | `GuiLai` | — | `gui-lai` | Resend | BuildingBlocks | TatCa | Gửi lại thông điệp thất bại. |
| đánh dấu đã đọc | `DanhDauDaDoc` | — | `danh-dau-da-doc` | Mark as read | BuildingBlocks | TatCa | Đánh dấu thông điệp trong ứng dụng là đã đọc. |
| tải lên | `TaiLen` | — | `tai-len` | Upload | BuildingBlocks | TatCa | Đưa tệp từ máy người dùng lên hệ thống. |
| tải xuống | `TaiXuong` | — | `tai-xuong` | Download | BuildingBlocks | TatCa | Lấy nội dung tệp về máy người dùng. |
| cách ly | `CachLy` | — | — | Quarantine | BuildingBlocks | TatCa | Hệ thống chuyển tệp có malware sang bucket cách ly và chặn mọi truy cập; không có endpoint. |
| chạy ngay | `ChayNgay` | — | `chay-ngay` | Trigger now | BuildingBlocks | TatCa | Kích hoạt một tác vụ ngoài lịch. |
| kiểm tra toàn vẹn | `KiemTraToanVen` | — | `kiem-tra-toan-ven` | Verify integrity | BuildingBlocks | TatCa | Kiểm tra chuỗi băm và số thứ tự của nhật ký để phát hiện sửa đổi. |
| đồng bộ | `DongBo` | — | `dong-bo` | Synchronize | BuildingBlocks | TatCa | Đưa dữ liệu khai báo trong mã (quyền hạn, nhóm quyền hạn) vào DB. |
| rút lại | `RutLai` | — | `rut-lai` | Withdraw | BuildingBlocks | TatCa | Chủ thể dữ liệu rút lại sự đồng ý. |
| dọn dẹp | `DonDep` | — | — | Clean up | BuildingBlocks | TatCa | Tác vụ xóa dữ liệu hết hạn (phiên đăng nhập, token, tệp tạm). |
| khởi tạo | `KhoiTao` | — | — | Initialize | BuildingBlocks | TatCa | Tên migration đầu tiên của module và bước seed dữ liệu ban đầu. |
| xác nhận | `XacNhan` | — | `xac-nhan` | Confirm | BuildingBlocks | TatCa | Người dùng khẳng định một thao tác (hộp thoại xác nhận) hoặc chứng minh sở hữu email/số điện thoại của chính mình (`POST /api/v1/dinh-danh/cua-toi/email/xac-nhan`). |
| đổi tên | `DoiTen` | — | — | Rename | BuildingBlocks | Migration | Đổi tên bảng/cột trong migration (`DoiTenCotMaTrongVaiTro`). |
| thay đổi kiểu | `ThayDoiKieu` | — | — | Alter column type | BuildingBlocks | Migration | Đổi kiểu dữ liệu cột trong migration. |

### 3.11. Từ giao diện (frontend)

Loại giao diện đứng đầu tên component (`<LoaiGiaoDien><KhaiNiem>Component`) chỉ gồm 6 giá trị: `DanhSach` (định danh ở 3.1), `ChiTiet`, `BieuMau`, `HopThoai`, `Trang`, `BoLoc`. Component khung trong thư mục `layout/` dùng đúng một trong 5 tên khung dưới đây (không thêm loại giao diện).

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| chi tiết | `ChiTiet` | — | — | Detail view | BuildingBlocks | TatCa | Loại giao diện: component xem chi tiết một đối tượng. |
| biểu mẫu | `BieuMau` | — | — | Form | BuildingBlocks | TatCa | Loại giao diện: component nhập liệu tạo/cập nhật; cũng là tên biến `FormGroup` chính của component (`bieuMau`). |
| hộp thoại | `HopThoai` | — | — | Dialog | BuildingBlocks | TatCa | Loại giao diện: component hiển thị dạng hộp thoại. |
| trang | `Trang` | — | — | Page | BuildingBlocks | Frontend | Loại giao diện: component cấp route ghép nhiều component con. |
| bộ lọc | `BoLoc` | — | — | Filter panel | BuildingBlocks | TatCa | Loại giao diện: component chứa điều kiện lọc của một danh sách (`BoLocVaiTroComponent`). |
| khung ứng dụng | `KhungUngDung` | — | — | Application shell | BuildingBlocks | Frontend | Component khung chính sau đăng nhập, chứa đầu trang, menu điều hướng, đường dẫn điều hướng, cuối trang và vùng route. |
| menu điều hướng | `MenuDieuHuong` | — | — | Navigation sidebar | BuildingBlocks | Frontend | Component hiển thị cây mục menu đã lọc theo quyền hạn. |
| đầu trang | `DauTrang` | — | — | Header | BuildingBlocks | Frontend | Component thanh trên cùng của khung (tên hệ thống, ngôn ngữ, thông điệp, tài khoản). |
| cuối trang | `CuoiTrang` | — | — | Footer | BuildingBlocks | Frontend | Component dải dưới cùng của khung. |
| đường dẫn điều hướng | `DuongDanDieuHuong` | — | — | Breadcrumb | BuildingBlocks | Frontend | Component hiển thị chuỗi trang cha của trang hiện tại. Khác `DuongDan` (route path của mục menu). |
| công cụ | `CongCu` | — | — | Toolbar | BuildingBlocks | Frontend | Vùng nút thao tác của một màn hình (lớp CSS `__cong-cu`). |
| từ chối truy cập | `TuChoiTruyCap` | — | `tu-choi-truy-cap` | Access denied | BuildingBlocks | TatCa | Trang hiển thị khi chủ thể không có quyền hạn (route `/tu-choi-truy-cap`); cũng là mã sự kiện an ninh. |
| chung | `Chung` | — | — | Common | BuildingBlocks | I18n | Scope i18n dùng chung toàn ứng dụng (`chung.hanhDong.luu`). |
| trường | `Truong` | — | — | Field | BuildingBlocks | I18n | Nhóm khóa i18n `truong`: nhãn trường dữ liệu. |
| gợi ý | `GoiY` | — | — | Hint | BuildingBlocks | I18n | Nhóm khóa i18n `goiY`: văn bản hướng dẫn nhập liệu. |
| cột | `Cot` | — | — | Column | BuildingBlocks | I18n;Migration | Nhóm khóa i18n `cot`: tiêu đề cột bảng giao diện; trong tên migration: cột DB. |
| bảng | `Bang` | — | — | Table | BuildingBlocks | Migration | Bảng DB trong tên migration (`TaoBangPhanCongVaiTro`). |
| lưu | `Luu` | — | — | Save | BuildingBlocks | Frontend | Nút lưu trên giao diện (`chung.hanhDong.luu`). Backend dùng `Tao`/`CapNhat`. |
| hủy | `Huy` | — | — | Cancel | BuildingBlocks | Frontend | Nút hủy thao tác trên giao diện (`chung.hanhDong.huy`). Các động từ `HuyGan`, `HuyKichHoat`, `HuyDangKy` là dòng riêng ở 3.10. |

### 3.12. Từ bổ trợ

Các từ không phải khái niệm độc lập nhưng được phép dùng để ghép tên (trạng từ, tính từ, giới từ, từ chỉ đơn vị). Chỉ được dùng ghép với khái niệm hoặc động từ chuẩn, không đứng một mình làm tên kiểu.

| Khái niệm | Định danh code | Bảng/cột DB | Đoạn URL | Tiếng Anh tương đương | Module sở hữu | Ngữ cảnh | Định nghĩa ngắn |
|---|---|---|---|---|---|---|---|
| đã | `Da` | — | — | Already (past) | BuildingBlocks | TatCa | Tiền tố thì quá khứ/trạng thái hoàn tất (`DaXoa`, `VaiTroDaTaoDomainEvent`). |
| bị | `Bi` | — | — | Passive (adverse) | BuildingBlocks | TatCa | Thể bị động mang nghĩa bất lợi (`DaBiKhoa`). |
| được | `Duoc` | — | — | Passive / allowed | BuildingBlocks | TatCa | Thể bị động hoặc được phép (`KhongDuocDungLai`). |
| được phép | `DuocPhep` | — | — | Allowed | BuildingBlocks | TatCa | Tiền tố bool chỉ sự cho phép (`DuocPhepXoa`). |
| là | `La` | — | — | Is | BuildingBlocks | TatCa | Tiền tố bool chỉ bản chất (`LaVaiTroHeThong`). |
| có | `Co` | — | — | Has | BuildingBlocks | TatCa | Tiền tố bool chỉ sở hữu/thỏa mãn (`CoQuyenHan`, `CoMalware`). |
| không | `Khong` | — | — | Not | BuildingBlocks | TatCa | Phủ định (`KhongHopLe`, `KhongTimThay`). |
| chưa | `Chua` | — | — | Not yet | BuildingBlocks | TatCa | Chưa xảy ra (`ChuaGui`, `ChuaQuet`). |
| khi | `Khi` | — | — | When | BuildingBlocks | TatCa | Dùng trong tên phương thức test (`_KhiMaDaTonTai_`). |
| theo | `Theo` | — | — | By | BuildingBlocks | TatCa | Tiêu chí (`LayTheoIdAsync`, `QuyenHanTheoMa`). |
| và | `Va` | — | — | And | BuildingBlocks | TatCa | Liên từ khi bỏ đi gây đổi nghĩa (`DonViVaCapDuoi`). |
| bởi | `Boi` | — | — | By (agent) | BuildingBlocks | TatCa | Chủ thể thực hiện (`TaoBoiId`). |
| từ | `Tu` | — | — | From | BuildingBlocks | TatCa | Mốc bắt đầu (`HieuLucTu`, tham số lọc `tuThoiDiem`). |
| đến | `Den` | — | — | To / until | BuildingBlocks | TatCa | Mốc kết thúc (`HieuLucDen`, tham số lọc `denThoiDiem`). |
| trong | `Trong` | — | — | In / inside | BuildingBlocks | TatCa | Vị trí (`TrongUngDung`, migration `…Trong<KhaiNiem>`). |
| trước | `Truoc` | — | — | Previous | BuildingBlocks | TatCa | Liền trước (`BanGhiTruocHash`). |
| cũ | `Cu` | — | — | Old | BuildingBlocks | TatCa | Trước thay đổi (`GiaTriCu`). |
| mới | `Moi` | — | — | New | BuildingBlocks | TatCa | Sau thay đổi (`GiaTriMoi`). |
| gốc | `Goc` | — | — | Original | BuildingBlocks | TatCa | Ban đầu (`TenGoc`). |
| cha | `Cha` | — | — | Parent | BuildingBlocks | TatCa | Cấp trên trực tiếp trong cây (`DonViChaId`). |
| hiện tại | `HienTai` | — | — | Current | BuildingBlocks | TatCa | Đang áp dụng (`ChuTheHienTai`). |
| mặc định | `MacDinh` | — | — | Default | BuildingBlocks | TatCa | Giá trị khi không cấu hình (`GiaTriMacDinh`). |
| tối đa | `ToiDa` | — | — | Maximum | BuildingBlocks | TatCa | Giới hạn trên (`KichThuocToiDaByte`). |
| tối thiểu | `ToiThieu` | — | — | Minimum | BuildingBlocks | TatCa | Giới hạn dưới (`DoDaiToiThieu`). |
| tồn tại | `TonTai` | — | — | Exists | BuildingBlocks | TatCa | Đã có (`MaDaTonTai`). |
| hợp lệ | `HopLe` | — | — | Valid | BuildingBlocks | TatCa | Thỏa điều kiện (`KhongHopLe`, `ck_<bang>_<cot>_hop_le`). |
| tìm thấy | `TimThay` | — | — | Found | BuildingBlocks | TatCa | Tìm được (`KhongTimThay`). |
| xung đột | `XungDot` | — | — | Conflict | BuildingBlocks | TatCa | Mâu thuẫn dữ liệu đồng thời (`HeThong.ConcurrencyToken.XungDot`). |
| vi phạm | `ViPham` | — | — | Violation | BuildingBlocks | TatCa | Trái quy tắc (`ViPhamTachNhiemVu`). |
| trùng | `Trung` | — | — | Duplicate / overlap | BuildingBlocks | TatCa | Trùng lặp hoặc chồng thời gian (`ex_phan_cong_vai_tro_trung_hieu_luc`). |
| giữ lại | `GiuLai` | — | — | Retain | BuildingBlocks | TatCa | Lưu giữ (`SoNgayGiuLai`). |
| thử lại | `ThuLai` | — | — | Retry | BuildingBlocks | TatCa | Lặp lại thao tác thất bại (`SoLanThuLai`). |
| trả về | `TraVe` | — | — | Returns | BuildingBlocks | TatCa | Dùng trong tên phương thức test (`_TraVeLoi…`). |
| sai | `Sai` | — | — | Wrong | BuildingBlocks | TatCa | Không đúng (`SoLanDangNhapSai`). |
| số | `So` | — | — | Number / count | BuildingBlocks | TatCa | Tiền tố số đếm (`SoLan…`, `SoNgay…`, `soVaiTro`). |
| lần | `Lan` | — | — | Times / occurrence | BuildingBlocks | TatCa | Lần xảy ra (`SoLanThuLai`, `LanChay`). |
| thay đổi | `ThayDoi` | — | — | Change | BuildingBlocks | KhongDungRieng | Chỉ nằm trong thành viên `LoaiSuKien.ThayDoi…` và động từ migration `ThayDoiKieu`; không dùng làm động từ slice (dùng `CapNhat`). |
| hoạt động | `HoatDong` | — | — | Activity / active | BuildingBlocks | TatCa | Có tương tác (`ThoiGianKhongHoatDongToiDaPhut`). |
| thời gian | `ThoiGian` | — | — | Duration | BuildingBlocks | TatCa | Tiền tố thời lượng; khi là số nguyên phải có hậu tố đơn vị. |
| thời điểm | `ThoiDiem` | — | — | Point in time | BuildingBlocks | TatCa | Tiền tố mốc thời gian UTC. |
| ngày | `Ngay` | — | — | Day / date | BuildingBlocks | TatCa | Đơn vị ngày hoặc tiền tố ngày lịch. |
| giờ | `Gio` | — | — | Hour | BuildingBlocks | TatCa | Đơn vị giờ. |
| phút | `Phut` | — | — | Minute | BuildingBlocks | TatCa | Đơn vị phút. |
| giây | `Giay` | — | — | Second | BuildingBlocks | TatCa | Đơn vị giây. |
| độ dài | `DoDai` | — | — | Length | BuildingBlocks | TatCa | Số ký tự. |
| kích thước | `KichThuoc` | — | — | Size | BuildingBlocks | TatCa | Tiền tố kích thước, luôn kèm `Byte`. |
| định dạng | `DinhDang` | — | — | Format | BuildingBlocks | TatCa | Biến đổi cách hiển thị (`DinhDangThoiDiemPipe`). |
| nhận | `Nhan` | — | — | Receive | BuildingBlocks | TatCa | Phía nhận (`NguoiNhan`, `IThongBaoClient.NhanThongDiep`). |
| tóm tắt | `TomTat` | — | — | Summary | BuildingBlocks | TatCa | Hậu tố DTO dòng danh sách (`VaiTroTomTatDto`). |

## 4. Danh sách trắng tiếng Anh

Chỉ các từ dưới đây (và tên do thư viện đặt mà ta kế thừa/gọi) được xuất hiện bằng tiếng Anh trong định danh do ta đặt. Cách so khớp: xem mục 9.3 bước A.

| Nhóm | Từ được phép |
|---|---|
| Cấu trúc dự án | `Program`, `BaseAuth`, `BuildingBlocks`, `Modules`, `Domain`, `Application`, `Infrastructure`, `Contracts`, `Features`, `Persistence`, `Configurations`, `Migrations`, `Endpoints`, `Jobs`, `Api`, `Bff`, `AppHost`, `ServiceDefaults`, `UnitTests`, `IntegrationTests`, `ArchitectureTests`, `Tests` |
| Hậu tố/tiền tố vai trò .NET | `Names` (lớp hằng chứa tên chuẩn: `HttpHeaderNames`, `ClaimNames`, theo mẫu `HeaderNames` của ASP.NET Core), `Service`, `Repository`, `Handler`, `Command`, `Query`, `Validator`, `Endpoint`, `Request`, `Response`, `Dto`, `Mapper`, `Configuration`, `Options`, `Extensions`, `Module`, `DbContext`, `Middleware`, `Filter`, `Policy`, `Provider`, `Requirement`, `Hub`, `Client`, `Sender`, `Job`, `Exception`, `Errors`, `Error`, `Result`, `PagedResult`, `Entity`, `AggregateRoot`, `ValueObject`, `DomainEvent`, `IntegrationEvent`, `Accessor`, `Store`, `Ticket`, `Factory`, `Seeder`, `Fixture`, `Builder`, `Fake`, `Stub`, `Mock`, `Add`, `Use`, `Map`, `To`, `Log`, `Async`, `Handle`, `I` (tiền tố interface), `T` (tiền tố tham số generic) |
| Hậu tố vai trò và cấu trúc Angular, kiểm thử FE | `Component`, `Directive`, `Pipe`, `Guard`, `Interceptor`, `Resolver`, `Routes`, `Model`, `Core`, `Shared`, `Layout`, `Components`, `App` (chỉ là prefix selector `app-`/`app` và các tệp gốc ở mục 7), `Spec`, `Generated`, `Handlers` (tệp handler MSW), `PageObject` (page object Playwright), `E2e` |
| OAuth/OIDC/xác thực | `OAuth`, `Oidc`, `OpenIddict`, `Token`, `AccessToken`, `RefreshToken`, `IdToken`, `ClientId`, `ClientSecret`, `Scope`, `Claim`, `GrantType`, `AuthorizationCode`, `Pkce`, `RedirectUri`, `Introspection`, `Revocation`, `Consent`, `Mfa`, `Totp`, `Otp`, `Passkey`, `WebAuthn`, `Authenticator`, `RecoveryCode`, `Ldap`, `Sso`, `Cookie`, `Session`, `Csrf`, `Antiforgery`, `Jwt` |
| HTTP/Web | `Http`, `Url`, `Uri`, `Header`, `ContentType`, `ProblemDetails`, `ETag`, `Cors`, `Csp`, `Nonce`, `SecurityHeaders`, `CorrelationId`, `IdempotencyKey`, `RateLimit`, `UserAgent`, `Json`, `OpenApi`, `Scalar`, `SignalR` |
| Mật mã, an ninh, dữ liệu cá nhân | `Hash`, `Salt`, `Encrypt`, `Decrypt`, `Signature`, `Sign`, `Key`, `Secret`, `Certificate`, `Sha256`, `FieldEncryption`, `Masking`, `Mask`, `Malware` |
| Hạ tầng/dữ liệu kỹ thuật | `Migration`, `Seed`, `Outbox`, `Inbox`, `Cache`, `Queue`, `Retry`, `Bucket`, `ObjectKey`, `S3`, `ClamAv`, `Smtp`, `Redis`, `PostgreSql`, `HealthCheck`, `FeatureFlag`, `ConcurrencyToken`, `Page`, `PageSize`, `Sort`, `Schema`, `Byte`, `Host`, `Port` |
| Từ mượn nghiệp vụ (đã nhập vào từ điển) | `Email`, `Sms`, `Menu`, `Id`, `ApiKey` |
| Định dạng tệp, khác | `Pdf`, `Csv`, `Xlsx`, `Utc`, `Ip`, `Ui` |

`Session` chỉ được dùng theo `dat-ten.md` DT-ANH-02. `Consent` chỉ được dùng cho màn hình consent của OIDC; sự đồng ý xử lý dữ liệu cá nhân là `DongYXuLyDuLieu`. `Client` chỉ dùng theo nghĩa OAuth client hoặc SignalR client. `Page` chỉ dùng theo nghĩa phân trang; page object của Playwright là `PageObject`.

## 5. Âm tiết hạn chế và cụm được phép

**Đây là nguồn sự thật duy nhất** cho danh sách cụm được phép; `dat-ten.md` mục 4 chỉ giải thích nghĩa và tham chiếu về đây.

### 5.1. Tiêu chí đưa một âm tiết vào bảng

Một âm tiết (dạng không dấu, PascalCase) **phải** có trong bảng 5.2 khi thỏa ít nhất một điều kiện:

1. Trong các định danh code của từ điển (base và dự án), âm tiết đó xuất hiện với **từ hai dạng có dấu trở lên** (ví dụ `Doc` = "đọc" trong `DaDoc` và từng là "độc" trong "mã độc").
2. Âm tiết đó có một dạng có dấu khác, **chưa dùng trong từ điển** nhưng là từ thông dụng dễ bị dùng nhầm trong nghiệp vụ quản trị (ví dụ `Khoa` = "khoa" phòng ban, `Mau` = "màu"), hoặc cùng dạng có dấu nhưng mang hai nghĩa đã gây nhầm (`Phien`: phiên đăng nhập/phiên bản; `Han`: hết hạn/quyền hạn). Danh sách theo điều kiện này do agent quản lý duyệt.
3. Âm tiết là hư từ bị bỏ theo `dat-ten.md` DT-CHUYEN-04 ("của", "về", "cho", "các", "những") nhưng có mặt trong tập token vì nằm trong một cụm cố định (`Cua` trong `CuaToi`, `Ve` trong `TraVe`). Đưa vào bảng để hư từ không bị dùng tự do (`DanhSachVaiTroCuaNguoiDung` không đạt).

Âm tiết chỉ có một dạng có dấu và một nghĩa (ví dụ `Chay` luôn là "chạy", `Luu` luôn là "lưu") **không** vào bảng. Bảng đã được rà toàn bộ âm tiết của mọi định danh code (kể cả tên module) trong phiên bản 1.1 bằng cách đối chiếu từng token với từ có dấu tương ứng ở cột "Khái niệm".

### 5.2. Bảng âm tiết hạn chế

Cột "Cụm được phép" là danh sách **đóng** các dãy token (từ hai token trở lên); mỗi cụm đặt trong backtick, chú thích nghĩa trong ngoặc đơn sau cụm không dùng backtick. Một lần xuất hiện của âm tiết hợp lệ khi nó nằm bên trong một lần xuất hiện của một cụm trong danh sách (thuật toán mục 9.3 bước C) — vì vậy `DangNhap` trong danh sách cũng làm hợp lệ `DangNhapThatBai`, `DangNhapLdap`, `SoLanDangNhapSai`. Cột "Đứng một mình" liệt kê ngữ cảnh (giá trị máy đọc được) mà âm tiết được đứng riêng không cần cụm:

| Giá trị "Đứng một mình" | Ý nghĩa |
|---|---|
| `Khong` | Không bao giờ được đứng riêng. |
| `ThuocTinh` | Toàn bộ định danh chỉ gồm đúng âm tiết đó và là tên thuộc tính C#/TS, tên cột DB hoặc tên thuộc tính JSON (`VaiTro.Ma`, cột `ma`, `"ma"`). |
| `DoanMa` | Âm tiết chiếm trọn một đoạn của mã có dấu chấm (permission code, khóa i18n) hoặc trọn một đoạn URL (`DinhDanh.TaiKhoan.Khoa`, `/khoa`, `loi.`). |
| `LoaiGiaoDien` | Âm tiết là token đầu của tên component frontend (ký hiệu `…Component`, tệp `*.component.*`, selector, thư mục component). |
| `DauPhuongThuc` | Âm tiết là token đầu của tên phương thức C#/TypeScript (dùng cho `To` trong `ToDto`, `ToTomTatDto`, `dat-ten.md` DT-TRON-03 e). |
| `NghiaChinh` | Âm tiết là tiền tố/hậu tố dùng để sinh tên (danh sách cụm không đóng được, ví dụ `Da` trong mọi `Da<DongTu>`). Âm tiết được đứng riêng ở mọi nơi và **khi đứng ngoài các cụm ở cột 4 thì luôn mang "nghĩa được dùng" ở cột 3**; các nghĩa khác chỉ được xuất hiện trong cụm ở cột 4. Test không chặn; reviewer kiểm tra nghĩa theo mục 6 bước 4. |

| Âm tiết | Các nghĩa có thể đọc ra | Nghĩa được dùng | Cụm được phép (đóng) | Đứng một mình |
|---|---|---|---|---|
| `Bang` | bảng, bằng | bảng DB, chỉ trong tên migration | `TaoBang`, `XoaBang`, `DoiTenBang` | `Khong` |
| `Bat` | bắt (bắt đầu), bật (bật/tắt) | cả hai, phân biệt bằng cụm | `BatDau` (bắt), `DaBatMfa` (bật), `BatTat` (bật) | `Khong` |
| `Cau` | cầu (yêu cầu), cấu (cấu hình) | cả hai, phân biệt bằng cụm | `YeuCau` (cầu), `CauHinh` (cấu) | `Khong` |
| `Cap` | cập (cập nhật, truy cập), cấp (cấp dưới, cấp độ) | cả hai, phân biệt bằng cụm | `CapNhat` (cập), `TruyCap` (cập), `CapDuoi` (cấp) | `Khong` |
| `Chi` | chi (chi tiết), chỉ (địa chỉ), chị | cả hai, phân biệt bằng cụm | `ChiTiet` (chi), `DiaChi` (chỉ) | `Khong` |
| `Cho` | chờ, cho, chó | không dùng; "chờ" → `Chua` | (không có) | `Khong` |
| `Chu` | chủ (chủ thể), chu (chu kỳ), chú (ghi chú), chữ (chữ ký) | chủ, chu, chú | `ChuThe` (chủ), `ChuKyDoiMatKhau` (chu), `GhiChu` (chú) | `Khong` |
| `Cu` | cũ (giá trị cũ, mật khẩu cũ), cụ (công cụ), củ | cả hai, phân biệt bằng cụm | `GiaTriCu` (cũ), `MatKhauCu` (cũ), `CongCu` (cụ) | `Khong` |
| `Cua` | của (hư từ) | chỉ trong cụm tự phục vụ | `CuaToi` | `Khong` |
| `Da` | đã, đa (tối đa), da | "đã" | `ToiDa` (đa) | `NghiaChinh` |
| `Danh` | danh (danh sách, danh mục, định danh), đánh (đánh dấu) | cả hai, phân biệt bằng cụm | `DanhSach` (danh), `DanhMuc` (danh), `DinhDanh` (danh), `DanhDau` (đánh) | `Khong` |
| `Don` | đơn (đơn vị), dọn (dọn dẹp) | cả hai, phân biệt bằng cụm | `DonVi` (đơn), `DonDep` (dọn) | `Khong` |
| `Du` | dữ (dữ liệu), đủ (đầy đủ), du | cả hai, phân biệt bằng cụm | `DuLieu` (dữ), `DayDu` (đủ) | `Khong` |
| `Doc` | đọc, độc | chỉ "đọc"; "mã độc" → `Malware` | `DaDoc`, `ThoiDiemDoc`, `DanhDauDaDoc` | `Khong` |
| `Do` | độ (mức độ, độ dài), do (lý do), đỏ | cả hai, phân biệt bằng cụm | `MucDo` (độ), `DoDai` (độ), `LyDo` (do) | `Khong` |
| `Doi` | đổi (đổi mật khẩu, đổi tên, thay đổi), đối (đối tượng), đời, đợi | cả hai, phân biệt bằng cụm | `DoiMatKhau` (đổi), `DoiTen` (đổi), `ThayDoi` (đổi), `SuaDoi` (đổi), `DoiTuong` (đối) | `Khong` |
| `Dong` | đồng (đồng ý, đồng bộ), động (hoạt động, hành động), đóng, dòng | đồng, động | `DongY` (đồng), `DongBo` (đồng), `HoatDong` (động), `HanhDong` (động) | `Khong` |
| `Dang` | đăng (đăng nhập, đăng ký), dạng (định dạng), đang, đẳng | đăng, dạng; "đang …" → enum `TrangThai…` | `DangNhap`, `DangXuat`, `DangKy`, `DinhDang` | `Khong` |
| `Dau` | đầu (bắt đầu, đầu trang), dấu (đánh dấu), dầu | cả hai, phân biệt bằng cụm | `BatDau` (đầu), `DauTrang` (đầu), `DanhDau` (dấu) | `Khong` |
| `Dien` | điển (từ điển), điện (điện thoại) | cả hai, phân biệt bằng cụm | `TuDien` (điển), `DienThoai` (điện) | `Khong` |
| `Dich` | dịch (dịch vụ), đích (mục đích) | cả hai, phân biệt bằng cụm | `DichVu` (dịch), `MucDich` (đích) | `Khong` |
| `Dung` | dùng (người dùng, dùng lại), dụng (áp dụng, ứng dụng), dung (nội dung), đúng, dũng | dùng, dụng, dung | `NguoiDung` (dùng), `DungLai` (dùng), `NoiDung` (dung), `ApDung` (dụng), `TrongUngDung` (dụng), `UngDungClient` (dụng), `KhungUngDung` (dụng) | `Khong` |
| `Han` | hạn (hết hạn), hạn (quyền hạn), hàn | hạn | `QuyenHan`, `HetHan` | `Khong` |
| `Ho` | hồ (hồ sơ), họ (họ tên), hộ, hố | cả hai, phân biệt bằng cụm | `HoSo` (hồ), `HoTen` (họ) | `Khong` |
| `Hoa` | hóa (mã hóa, vô hiệu hóa), hoa | không dùng; "mã hóa" → `Encrypt`, "vô hiệu hóa" → `HuyKichHoat` | (không có) | `Khong` |
| `Hop` | hợp (hợp lệ), hộp (hộp thoại), họp | cả hai, phân biệt bằng cụm | `HopLe` (hợp), `HopThoai` (hộp) | `Khong` |
| `Khoa` | khóa (khóa tài khoản), khóa (chìa khóa/key), khoa (khoa phòng), khóa (khóa học) | chỉ "khóa tài khoản/đối tượng" (hành động hoặc trạng thái); khóa mật mã → `Key`, khóa API → `ApiKey`, khóa S3 → `ObjectKey` | `KhoaTaiKhoan`, `DaKhoa`, `DaBiKhoa`, `LyDoKhoa`, `ThoiDiemKhoa`, `KhoaBoiId`, `TamKhoa`, `MoKhoa` | `DoanMa` |
| `Khoi` | khôi (khôi phục), khởi (khởi tạo), khói | cả hai, phân biệt bằng cụm | `KhoiPhuc` (khôi), `KhoiTao` (khởi) | `Khong` |
| `Ky` | ký (đăng ký, nhật ký), kỳ (chu kỳ), kỹ | ký, kỳ | `NhatKy` (ký), `DangKy` (ký), `ChuKyDoiMatKhau` (kỳ) | `Khong` |
| `Loi` | lỗi, lời, lợi | chỉ "lỗi"; "lời nhắn" → `NoiDung` | `MaLoi`, `LoiQuet`, `CotLoi` (cột loi trong tên migration) | `ThuocTinh`; `DoanMa` |
| `Ly` | lý (lý do, xử lý), ly (cách ly), lỵ | cả hai, phân biệt bằng cụm | `LyDo` (lý), `XuLy` (lý), `CachLy` (ly) | `Khong` |
| `Ma` | mã (code), ma, má, mà, mạ | chỉ "mã nghiệp vụ dạng chuỗi" (định nghĩa dòng `Ma`) | `MaLoi`, `MaQuyenHan`, `MaThamSo`, `MaDanhMuc`, `MaVaiTro`, `MaTacVu`, `MaDaTonTai`, `MaMauThongBao`, `TheoMa` (tra theo mã: `LayTheoMaAsync`, `QuyenHanTheoMa`), `CotMa` (cột ma trong tên migration) | `ThuocTinh` |
| `Mau` | mẫu (template, biểu mẫu), màu (color), máu | chỉ "mẫu" (mẫu thông báo, biểu mẫu); màu sắc không có trong base | `MauThongBao`, `BieuMau` | `Khong` |
| `Mo` | mở (mở khóa), mô (mô tả), mờ | cả hai, phân biệt bằng cụm | `MoKhoa` (mở), `MoTa` (mô) | `Khong` |
| `Muc` | mục (mục menu, mục danh mục, mục đích), mức (mức độ) | cả hai, phân biệt bằng cụm | `MucMenu` (mục), `MucDanhMuc` (mục), `DanhMuc` (mục), `MucDich` (mục), `MucDo` (mức) | `Khong` |
| `Ngay` | ngày, ngay (chạy ngay) | "ngày" (đơn vị và tiền tố ngày lịch) | `ChayNgay` (ngay) | `NghiaChinh` |
| `Nhan` | nhận (người nhận, xác nhận), nhân (cá nhân) | "nhận" | `CaNhan` (nhân) | `NghiaChinh` |
| `Nen` | nền (tác vụ nền), nén, nên | chỉ "nền"; nén dữ liệu → `Compress` (chưa dùng) | `TacVuNen` | `Khong` |
| `Nhiem` | nhiệm (nhiệm vụ), nhiễm | chỉ "nhiệm"; "nhiễm malware" → `CoMalware` | `NhiemVu` | `Khong` |
| `Phien` | phiên (phiên đăng nhập), phiên (phiên bản) | cả hai, phân biệt bằng cụm | `PhienDangNhap`, `PhienBan` | `Khong` |
| `Quyen` | quyền, quyển | chỉ "quyền", luôn trong `QuyenHan` hoặc tên module `PhanQuyen` | `QuyenHan`, `PhanQuyen` | `Khong` |
| `Sach` | sạch, sách | chỉ "sách"; "sạch" (kết quả quét) → `AnToan` | `DanhSach`, `ChinhSach` | `Khong` |
| `So` | số, sơ (hồ sơ), sở | "số" (tiền tố số đếm) | `HoSo` (sơ) | `NghiaChinh` |
| `Su` | sử (lịch sử), sự (sự kiện), sư, sữa | cả hai, phân biệt bằng cụm | `LichSu` (sử), `SuKien` (sự) | `Khong` |
| `Tai` | tài (tài khoản, tài nguyên), tải (tải lên/xuống), tại (tồn tại, hiện tại) | cả ba, phân biệt bằng cụm | `TaiKhoan` (tài), `TaiNguyen` (tài), `TaiLen` (tải), `TaiXuong` (tải), `TonTai` (tại), `HienTai` (tại) | `Khong` |
| `Thanh` | thành (thành công), thanh (thanh công cụ) | chỉ "thành"; thanh công cụ → `CongCu` | `ThanhCong` | `Khong` |
| `Thay` | thay (thay thế, thay đổi), thấy (tìm thấy) | cả hai, phân biệt bằng cụm | `ThayThe` (thay), `ThayDoi` (thay), `TimThay` (thấy) | `Khong` |
| `The` | thể (chủ thể), thế (thay thế) | cả hai, phân biệt bằng cụm | `ChuThe` (thể), `ThayThe` (thế) | `Khong` |
| `Thong` | thông (thông báo, thông điệp), thống (hệ thống) | cả hai, phân biệt bằng cụm | `ThongBao` (thông), `ThongDiep` (thông), `HeThong` (thống) | `Khong` |
| `Thu` | thu (thu hồi), thứ (thứ tự), thử (thử lại), thư | thu, thứ, thử; "thư điện tử" → `Email` | `ThuHoi`, `ThuTu`, `ThuLai` | `Khong` |
| `To` | tổ (tổ chức), tố (tiền tố), tô, tờ; trùng từ tiếng Anh `To` (danh sách trắng) | tổ, tố trong cụm; `To` tiếng Anh chỉ làm tiền tố phương thức chuyển đổi | `ToChuc` (tổ), `TienTo` (tố) | `DauPhuongThuc` |
| `Toan` | toàn (toàn vẹn, toàn hệ thống, an toàn), toán (kiểm toán) | cả hai, phân biệt bằng cụm | `ToanVen` (toàn), `ToanHeThong` (toàn), `AnToan` (toàn), `KiemToan` (toán) | `Khong` |
| `Toi` | tối (tối đa, tối thiểu), tôi (của tôi), tới | cả hai, phân biệt bằng cụm | `ToiDa` (tối), `ToiThieu` (tối), `CuaToi` (tôi) | `Khong` |
| `Tra` | tra (kiểm tra), trả (trả về), trà | cả hai, phân biệt bằng cụm | `KiemTra` (tra), `TraVe` (trả) | `Khong` |
| `Trang` | trang (trang giao diện, đầu/cuối trang), trạng (trạng thái), tráng | cả hai, phân biệt bằng cụm | `TrangThai` (trạng), `DauTrang` (trang), `CuoiTrang` (trang) | `LoaiGiaoDien` |
| `Trong` | trong, trọng (nghiêm trọng) | "trong" | `NghiemTrong` (trọng) | `NghiaChinh` |
| `Truong` | trường (trường dữ liệu), trưởng | chỉ "trường dữ liệu" (nhóm khóa i18n) | (không có) | `DoanMa` |
| `Tu` | từ (từ điển, từ chối, hiệu lực từ), tự (thứ tự), tử | "từ" | `ThuTu` (tự) | `NghiaChinh` |
| `Ve` | về (hư từ, trả về), vẻ, vé | chỉ trong cụm | `TraVe` | `Khong` |
| `Vi` | vị (đơn vị), vi (phạm vi, vi phạm) | cả hai, phân biệt bằng cụm | `DonVi` (vị), `PhamViDuLieu` (vi), `ViPham` (vi) | `Khong` |

`PhamVi` chỉ hợp lệ trong `PhamViDuLieu` (OAuth scope là `Scope`), vì vậy `PhamVi`, `PhamViNguoiDung` đều không đạt bước C. `ChuKy` chỉ được dùng trong `ChuKyDoiMatKhau…`, vì vậy `ChuKySo` (chữ ký số) không đạt; chữ ký số là `Signature`.

## 6. Quy trình thêm thuật ngữ mới

**Nguyên tắc: thuật ngữ phải có trong từ điển TRƯỚC khi xuất hiện trong mã.** Áp dụng cho cả agent và lập trình viên.

1. **Tra cứu**: tìm khái niệm trong từ điển (cả cột "Khái niệm", "Tiếng Anh tương đương" và mục 8 "Từ cấm"). Nếu đã có khái niệm cùng nghĩa → dùng định danh đã có, **không** tạo từ đồng nghĩa, kể cả từ đồng nghĩa ghép từ các token hợp lệ (ví dụ không tạo `ThongTinNguoiDung` khi đã có `HoSoNguoiDung`).
2. **Soạn dòng mới** đủ 8 cột theo mục 1:
   - Chuyển tên theo `dat-ten.md` mục 3 (thuật toán bỏ dấu, ghép âm tiết, từ viết tắt).
   - **Đối chiếu từng âm tiết** của định danh mới và ghi vào mô tả PR một bảng `âm tiết | dạng có dấu trong dòng mới | dạng có dấu đã dùng trong từ điển`:
     - Âm tiết chưa có trong tập token → ghi "mới".
     - Âm tiết đã có và đã nằm trong mục 5 → bổ sung cụm mới vào cột "Cụm được phép" nếu cần.
     - Âm tiết đã có, chưa nằm trong mục 5 và dạng có dấu **khác** dạng đã dùng → bắt buộc thêm âm tiết vào mục 5 (kèm cụm cho mọi nghĩa đã dùng) trong cùng PR, hoặc chọn từ khác.
   - Phép thử ở `dat-ten.md` 2.1: khái niệm kỹ thuật thêm vào mục 4 (danh sách trắng). Ngoại lệ: một từ tiếng Anh kỹ thuật **được** có dòng riêng ở mục 3 khi nó có thuộc tính/cột DB/đoạn URL riêng trong mô hình nghiệp vụ (`Hash`, `CorrelationId`, `IdempotencyKey`, `ConcurrencyToken`, `Totp`, `Passkey`, `RecoveryCode`, `Scope`, `Token`, `ContentType`, `ObjectKey`, `Bucket`, `Malware`, `OpenIddictAuthorization`) hoặc là khái niệm nghiệp vụ dữ liệu cá nhân có tên kỹ thuật (`Masking`, `FieldEncryption`); khi đó từ vẫn phải có trong mục 4.
   - Chọn cột "Ngữ cảnh" hẹp nhất đủ dùng.
   - Tên bảng `schema.bang` đặt trong schema của module sở hữu, dài không quá 63 byte.
   - Định nghĩa ngắn phải phân biệt được với mọi khái niệm gần nghĩa đã có.
3. **Cam kết trước**: trong PR, thay đổi từ điển nằm ở **commit riêng đứng trước** commit dùng thuật ngữ đó. Mô tả PR có mục "Thuật ngữ mới" liệt kê các dòng thêm và bảng đối chiếu âm tiết ở bước 2.
4. **Duyệt**: reviewer (agent review đối kháng hoặc người review) kiểm tra dòng mới và bảng đối chiếu âm tiết trước khi xem mã; đạt khi mọi âm tiết "đã có" được xác nhận cùng dạng có dấu, hoặc âm tiết đã nằm trong mục 5 với cụm phù hợp. Thuật ngữ thuộc 8 module hệ thống hoặc mục 4/5 phải được agent quản lý duyệt; thay đổi tên module (mục 2) phải được chủ dự án duyệt.
5. **Test xanh**: test từ điển (mục 9) phải đạt.
6. **Đổi tên thuật ngữ đã dùng**: là thay đổi phá vỡ. Phải có trong cùng PR: cập nhật từ điển, đổi toàn bộ mã, migration đổi tên bảng/cột (`DoiTen…`), migration dữ liệu cho giá trị enum lưu dạng text, cập nhật khóa i18n, cập nhật permission code kèm migration dữ liệu phân công. Tên cũ được thêm vào mục 8 với cột "Dùng thay bằng" để chặn dùng lại.
7. **Dự án tạo từ template**: không sửa tệp này (để nâng cấp base không xung đột). Thuật ngữ của dự án ghi vào `docs/rules/tu-dien-thuat-ngu-du-an.md`. Tệp đó chỉ được có các mục với **đúng các tiêu đề cấp 2** sau (test đọc theo tiêu đề; mục nào không cần thì bỏ):
   - `## Tên dự án` — một bảng `| Tên dự án (có dấu) | Định danh code | Mã dự án |`, đúng một dòng: định danh code là `<TenDuAn>` PascalCase (tham số `dotnet new`), mã dự án là `<maduan>` chữ thường không phân tách (`dat-ten.md` DT-NET-10).
   - `## Module của dự án` — một bảng cùng 8 cột và cùng quy tắc với bảng module ở mục 2 của tệp này.
   - `## Thuật ngữ` — các bảng 8 cột cùng định dạng mục 3.
   - `## Danh sách trắng bổ sung` — bảng `| Nhóm | Từ được phép |` cùng định dạng mục 4.
   - `## Âm tiết hạn chế bổ sung` — bảng cùng 5 cột mục 5.2; một âm tiết đã có ở mục 5.2 của base được liệt kê lại để **thêm** cụm (không bớt được cụm của base).
   - `## Ngoại lệ đã duyệt` — bảng cùng 6 cột mục 7.
   - `## Từ cấm bổ sung` — bảng cùng 3 cột mục 8.

   Test đọc đúng hai tệp: `docs/rules/tu-dien-thuat-ngu.md` (bắt buộc) và `docs/rules/tu-dien-thuat-ngu-du-an.md` (nếu có), hợp nhất từng mục, và yêu cầu không trùng định danh code, khái niệm, tên module, schema giữa hai tệp.

## 7. Ngoại lệ đã duyệt

Định danh vi phạm quy tắc chỉ được miễn kiểm tra khi được ghi ở đây. Test đọc bảng này làm danh sách miễn trừ; cột "Định danh/mẫu" liệt kê đầy đủ tên, không dùng dấu "…".

| Định danh/mẫu | Vị trí | Quy tắc được miễn | Lý do | Người duyệt | Ngày |
|---|---|---|---|---|---|
| Thành viên kế thừa từ `IdentityUser<Guid>`: `Id`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount` | Lớp `TaiKhoan` (`BaseAuth.Modules.DinhDanh.Domain`) | DT-TRON-01; mục 9.3 bước A–D | Tên do thư viện đặt, không đổi được (`dat-ten.md` DT-TRON-05) | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Cột của bảng `dinh_danh.tai_khoan` sinh từ các thành viên trên: `user_name`, `normalized_user_name`, `email`, `normalized_email`, `email_confirmed`, `password_hash`, `security_stamp`, `concurrency_stamp`, `phone_number`, `phone_number_confirmed`, `two_factor_enabled`, `lockout_end`, `lockout_enabled`, `access_failed_count` | Schema `dinh_danh`, bảng `tai_khoan` | DT-TRON-01; mục 9.3 bước A–D | Snake_case của tên thư viện (`dat-ten.md` DT-DB-04) | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Chỉ mục Identity trên `dinh_danh.tai_khoan`: `ix_tai_khoan_normalized_user_name`, `ix_tai_khoan_normalized_email` | Schema `dinh_danh` | DT-TRON-01; mục 9.3 bước A–D | Thư viện tạo chỉ mục tên `UserNameIndex`/`EmailIndex`; cấu hình EF đổi về mẫu `ix_<bang>_<cot>` nhưng tên cột vẫn là tên thư viện | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Bảng thư viện `dinh_danh.identity_user_claim`, `dinh_danh.identity_user_login`, `dinh_danh.identity_user_token`, `dinh_danh.identity_user_passkey`, `dinh_danh.openiddict_application`, `dinh_danh.openiddict_authorization`, `dinh_danh.openiddict_scope`, `dinh_danh.openiddict_token` cùng **toàn bộ** cột, khóa, chỉ mục, ràng buộc của chúng | Schema `dinh_danh` | DT-DB-03; DT-TRON-01; mục 9.3 bước A–D | Tên do thư viện quy định (`dat-ten.md` DT-DB-07) | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Bảng `data_protection_keys` (cùng cột `id`, `friendly_name`, `xml`) | Schema `dinh_danh` | DT-DB-03; mục 9.3 bước A–D | Bảng của ASP.NET Core Data Protection khi lưu khóa bằng `PersistKeysToDbContext` | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Bảng có tiền tố `wolverine_` (chỉ khi ADR chọn Wolverine làm outbox) cùng toàn bộ cột của chúng | Schema của module sở hữu outbox | DT-DB-03; mục 9.3 bước A–D | Bảng envelope do Wolverine ánh xạ vào `DbContext` | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Bảng `__ef_migrations_history` | Mọi schema module | DT-DB-01 (ký tự `_` đầu); DT-DB-03 | Bảng lịch sử migration của EF Core | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Cột hệ thống `xmin` | Mọi bảng có `ConcurrencyToken` | DT-DB-03; mục 9.3 bước A | Cột hệ thống của PostgreSQL | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |
| Tệp gốc Angular `main.ts`, `index.html`, `styles.css`, `app.config.ts`, `app.routes.ts`, `app.component.ts`, `app.component.html`, `app.component.css`, `app.component.spec.ts`; ký hiệu `AppComponent`, `appConfig`, `routes`; selector `app-root` | `src/frontend/src/` và `src/frontend/src/app/` | DT-TRON-01 (từ `config`); DT-NG-03; mục 9.3 bước A–D | Tên chuẩn của Angular CLI, công cụ build và `index.html` tìm theo tên | Chủ dự án (khi duyệt tài liệu này) | Theo ngày duyệt |

Bảng do thư viện tự tạo bằng công cụ riêng, **không** nằm trong model EF của `DbContext` do ta viết (bảng của Quartz.NET hoặc Hangfire, bảng của DotNetCore.CAP), không thuộc phạm vi test model EF nên không cần dòng ngoại lệ; tên schema của chúng vẫn phải là schema module sở hữu (`dat-ten.md` DT-DB-07).

## 8. Từ cấm

Mục có ghi chú trong ngoặc (ví dụ "(đứng một mình)", "(theo nghĩa …)", "(làm hậu tố)") chỉ cấm trong hoàn cảnh đó và được kiểm tra bằng review thủ công, trừ "(đứng một mình)" được test kiểm tra (định danh hoặc đoạn bằng đúng từ đó). Mục không có ghi chú được test kiểm tra: định danh không được chứa từ đó dưới dạng dãy token liên tiếp (so khớp không phân biệt hoa thường).

| Từ cấm (mọi dạng viết hoa/thường, mọi ngôn ngữ ghép) | Dùng thay bằng | Lý do |
|---|---|---|
| `User`, `Users`, `AppUser`, `ApplicationUser` | `NguoiDung` (con người), `TaiKhoan` (thông tin đăng nhập) | Tiếng Anh nghiệp vụ; trộn với `NguoiDung` |
| `NguoiSuDung`, `ThanhVien` (theo nghĩa người dùng), `TaiKhoanNguoiDung` | `NguoiDung` / `TaiKhoan` | Từ đồng nghĩa |
| `Account` | `TaiKhoan` | Tiếng Anh nghiệp vụ |
| `Role`, `Roles` | `VaiTro` | Tiếng Anh nghiệp vụ |
| `Permission`, `Right`, `Privilege`, `Quyen` (đứng một mình), `ChucNang` (theo nghĩa quyền) | `QuyenHan` | Từ đồng nghĩa/tiếng Anh |
| `PermissionGroup`, `NhomQuyen` | `NhomQuyenHan` | Từ đồng nghĩa |
| `UserRole`, `RoleAssignment`, `GanVaiTro` (làm tên thực thể) | `PhanCongVaiTro` | Thực thể có tên riêng; `Gan` chỉ là động từ |
| `DataScope`, `PhamVi` (đứng một mình) | `PhamViDuLieu` | Tiếng Anh/mơ hồ với OAuth scope |
| `Organization`, `Org`, `Department`, `Unit`, `PhongBan`, `CoQuan`, `ChiNhanh` (làm tên thực thể) | `DonVi` (loại cụ thể là dữ liệu `LoaiDonVi`) | Một thực thể duy nhất cho mọi nút tổ chức |
| `Tenant`, `ToChucThue` | (không dùng) | Hệ thống single-tenant |
| `Profile`, `UserProfile`, `ThongTinCaNhan`, `ThongTin` | `HoSoNguoiDung`; với mức độ sự kiện dùng `MucDo.BinhThuong` | Tiếng Anh/đồng nghĩa; "thông tin" quá chung, dễ tạo từ đồng nghĩa ghép |
| `Device` | `ThietBi` | Tiếng Anh nghiệp vụ |
| `UserSession`, `LoginSession`, `Session` (làm thực thể nghiệp vụ), `PhienLamViec` | `PhienDangNhap` | Xem `dat-ten.md` DT-ANH-02 |
| `TwoFactor`, `XacThucHaiBuoc`, `XacThucHaiYeuTo` | `Mfa` | Đồng nghĩa |
| `MaKhoiPhuc`, `MaDuPhong` | `RecoveryCode` | Thống nhất với thuật ngữ Identity; `Ma` chỉ là mã nghiệp vụ |
| `MaDoc`, `PhanMemDocHai`, `Virus` | `Malware` | `Ma`, `Doc` mơ hồ; thống nhất thuật ngữ an ninh |
| `NhiemMaDoc`, `Infected` | `TrangThaiQuet.CoMalware` | Đồng nghĩa; `Nhiem` mơ hồ |
| `KhoaApi`, `KhoaBiMat` | `ApiKey`, `Secret` | Mơ hồ với `Khoa` |
| `ServiceAccount`, `TaiKhoanHeThong`, `TaiKhoanMay` | `TaiKhoanDichVu` | Đồng nghĩa |
| `Application`/`App` (theo nghĩa OIDC client), `UngDung` (đứng một mình) | `UngDungClient` | Đồng nghĩa; `Application` dành cho tầng kiến trúc |
| `Lockout` (do ta đặt), `KhoaTam`, `TamKhoaDen` | `TamKhoa`, `ThoiDiemHetTamKhoa` | Đồng nghĩa; mốc thời gian phải có tiền tố `ThoiDiem` (tên thư viện `LockoutEnd` vẫn giữ khi kế thừa) |
| `VoHieuHoa`, `Disable`, `Enable` | `HuyKichHoat`, `KichHoat` | Đồng nghĩa |
| `Notification`, `Message` | `ThongDiep` (bản ghi gửi), `ThongBao` (tên module) | Tiếng Anh nghiệp vụ |
| `Template`, `MauTin`, `Mau` (đứng một mình) | `MauThongBao` | Tiếng Anh/mơ hồ |
| `Placeholder`, `ThamSoMau`, `ThamSoMauThongBao` | `BienThayThe` | Đồng nghĩa; `ThamSo` dành cho tham số hệ thống |
| `Setting`, `Settings`, `Config`, `Parameter`, `CaiDat`, `ThamSo` (đứng một mình) | `ThamSoHeThong` (nghiệp vụ); `Options` (cấu hình ứng dụng) | Đồng nghĩa |
| `Category`, `Catalog`, `Lookup`, `DanhMucChung` | `DanhMuc` | Đồng nghĩa |
| `CategoryItem`, `LookupItem`, `PhanTuDanhMuc`, `GiaTriDanhMuc` | `MucDanhMuc` | Đồng nghĩa |
| `AuditLog`, `AuditTrail`, `LichSuThaoTac`, `NhatKyHeThong` | `NhatKyKiemToan` | Đồng nghĩa |
| `SecurityLog`, `SecurityEvent` | `NhatKyAnNinh` | Tiếng Anh nghiệp vụ |
| `File` (thực thể nghiệp vụ), `Attachment`, `TaiLieu` (theo nghĩa tệp), `TepDinhKem` | `Tep` | Đồng nghĩa; trùng `System.IO.File` |
| `TempFile`, `TepTamThoi` | `TepTam` | Đồng nghĩa |
| `Quarantine` | `CachLy` | Tiếng Anh nghiệp vụ |
| `Archive`, `LuuTruNgoai` | `LuuTru` | Đồng nghĩa |
| `BackgroundTask`, `CongViecNen`, `CongViec` | `TacVu` (khái niệm); hậu tố `Job` (lớp) | Đồng nghĩa |
| `KhoaJob`, `MaJob` | `MaTacVu` | Mơ hồ với `Khoa`; thống nhất với khái niệm `TacVu` |
| `Consent` (theo nghĩa dữ liệu cá nhân), `ChapThuan` | `DongYXuLyDuLieu` | Thống nhất với thuật ngữ "đồng ý" của văn bản luật |
| `Them` (động từ tạo), `Sua` | `Tao`, `CapNhat` | Động từ chuẩn duy nhất |
| `ThayDoi` (làm động từ slice) | `CapNhat` | Động từ chuẩn duy nhất |
| `Get`, `Create`, `Update`, `Delete`, `Remove`, `Find`, `Fetch`, `Load`, `Search`, `TimKiem` (làm tên query) | `Lay`, `LayDanhSach`, `Tao`, `CapNhat`, `Xoa` | Động từ chuẩn (ngoại lệ ở `dat-ten.md` DT-TRON-03) |
| `Enroll`, `Register` (do ta đặt) | `DangKy` | Động từ chuẩn |
| `Regenerate`, `SinhLai` | `TaoLai` | Động từ chuẩn |
| `QuanLy` (làm hành động quyền hạn) | Từng động từ cụ thể | Quyền gộp phá vỡ nguyên tắc đặc quyền tối thiểu |
| `MaHoa`, `GiaiMa`, `Bam`, `ChuKySo` | `Encrypt`, `Decrypt`, `Hash`, `Signature` | Thao tác mật mã là kỹ thuật |
| `MatMa` (theo nghĩa mật khẩu), `Password` (do ta đặt) | `MatKhau` | Đồng nghĩa |
| `ThuDienTu`, `Mail`, `EMail` | `Email` | Thống nhất từ mượn |
| `Phone`, `DienThoai` (đứng một mình) | `SoDienThoai` | Thống nhất |
| `TrinhDon`, `MenuItem` | `MucMenu` | Thống nhất |
| `Header`, `Footer`, `Sidebar`, `Breadcrumb`, `Shell` (làm tên component) | `DauTrang`, `CuoiTrang`, `MenuDieuHuong`, `DuongDanDieuHuong`, `KhungUngDung` | Thống nhất tên khung giao diện |
| `KhongCoQuyen`, `Forbidden` (làm tên route/trang) | `TuChoiTruyCap` | `Quyen` đứng một mình; thống nhất |
| `Manager`, `Helper`, `Util`, `Utils`, `Common`, `Misc`, `Info`, `Data` (làm hậu tố), `ViewModel`, `ListItem` | Tên theo trách nhiệm cụ thể; `Dto`, `TomTatDto` | Tên không nói lên trách nhiệm |
| `CreatedAt`, `UpdatedAt`, `IsDeleted`, `NgayTao`, `NgayCapNhat`, `ThoiGianTao` | `ThoiDiemTao`, `ThoiDiemCapNhat`, `DaXoa` | Thống nhất tiền tố thời điểm |
| `Sach` (kết quả quét), `Cho` (chờ) | `AnToan`, `Chua…` | Mơ hồ khi bỏ dấu |
| `ICurrentUser`, `IUserContext`, `CurrentUser` | `IChuTheHienTai` | `dat-ten.md` DT-TRON-07 |
| Hậu tố số nhiều tiếng Anh trên từ tiếng Việt (`VaiTros`, `nguoi_dungs`) | `DanhSach…` hoặc số ít | `dat-ten.md` DT-NEN-07 |

## 9. Kiểm tra tự động

Từ giai đoạn 2, CI chạy các kiểm tra sau trên mỗi PR; thất bại chặn merge. Vị trí cài đặt: `src/backend/tests/BaseAuth.ArchitectureTests/TuDienThuatNgu/TuDienThuatNguTests.cs` (backend) và `src/frontend/scripts/kiem-tra-tu-dien.mjs` (frontend, chạy trong lint-staged và CI). Hai bên dùng chung một bộ đọc từ điển cùng đặc tả dưới đây; mọi so khớp token là **không phân biệt hoa thường**.

### 9.1. Ký hiệu

- **M** (tập module) = 8 tên module ở mục 2 ∪ tên module ở bảng "Module của dự án" trong `tu-dien-thuat-ngu-du-an.md` (nếu có).
- **S** (tập schema) = 8 schema ở mục 2 ∪ schema ở bảng "Module của dự án".
- **R** (tập dòng) = mọi dòng của các bảng mục 3 trong hai tệp. Mỗi dòng có **dãy token** = token của định danh code; với dòng thành viên enum `E.M` dãy token là token của `E` nối token của `M` (`MucDo.BinhThuong` → `Muc Do Binh Thuong`).
- **W** (danh sách trắng) = mục 4 ∪ mục "Danh sách trắng bổ sung".
- **T** (tập token hợp lệ) = mọi token của mọi dòng trong R ∪ token của tên module trong M ∪ token của `<TenDuAn>` ∪ các mục của W (mỗi mục W là một token, kể cả mục nhiều chữ hoa như `OAuth`) ∪ token chỉ gồm chữ số.

### 9.2. Kiểm tra bản thân từ điển (đọc hai tệp ở mục 6 bước 7)

1. Mọi bảng mục 3 có đúng 8 cột với đúng tiêu đề ở mục 1; bảng module (mục 2 và "Module của dự án") có đúng 8 cột như mục 2.
2. Cột "Định danh code" khớp `^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*)?$`; không trùng giữa các dòng của R và với tên trong M; cột "Khái niệm" không trùng.
3. Cột "Bảng/cột DB": mỗi giá trị khớp `^[a-z_][a-z0-9_]*(\.[a-z][a-z0-9_]*)?$` (sau khi bỏ ghi chú `(thư viện)`) và ≤ 63 byte mỗi đoạn; giá trị dạng `schema.bang` có `schema` ∈ S và `bang` bằng snake_case của định danh code (trừ khi có `(thư viện)`); không có hai dòng khai báo cùng một bảng, trừ bảng có ghi chú `(thư viện)`.
4. Cột "Đoạn URL": khớp `^[a-z][a-z0-9-]*$` và bằng kebab-case của định danh code.
5. Cột "Module sở hữu" ∈ M ∪ {`BuildingBlocks`, `Bff`, `HaTang`}.
6. Cột "Ngữ cảnh": mỗi giá trị (tách theo `;`) thuộc tập 7 giá trị ở mục 1 bước 7; `TatCa` và `KhongDungRieng` không đi kèm giá trị khác.
7. Mục 5.2: mỗi cụm có ít nhất 2 token, chứa đúng âm tiết của dòng, mọi token thuộc T; cột "Đứng một mình" thuộc tập 6 giá trị ở mục 5.2.
8. Mọi định danh code của R đạt bước B và C của mục 9.3 (từ điển không tự vi phạm từ cấm và âm tiết hạn chế), trừ dòng có định danh code chỉ gồm đúng một âm tiết của mục 5.2 (dòng định nghĩa chính âm tiết đó, ví dụ `Ma`, `Khoa`, `Bang`, `Cu`); cách dùng của các âm tiết này trong mã vẫn bị bước C kiểm tra.
9. Mục 7: mỗi tên liệt kê là chuỗi cụ thể hoặc mẫu có tiền tố cố định (`wolverine_`); không có "…".

Bước **không tự động hóa được**: xác nhận một âm tiết đã có trong T được dùng với cùng nghĩa (cùng dạng có dấu). Bước này là review thủ công bắt buộc theo mục 6 bước 2 và 4.

### 9.3. Thuật toán kiểm tra một định danh

Với mỗi định danh `X` cần kiểm tra (danh sách nguồn ở 9.4, 9.5):

**Bước A — Tách token.**
1. Áp dụng quy tắc tách theo loại định danh (9.5 cho frontend; backend: tên C# tách theo ranh giới chữ hoa/chữ số; tên DB tách theo `_` sau khi bỏ tiền tố `pk_`, `fk_`, `ix_`, `ck_`, `ex_`, `v_`, `fn_`, `trg_` và hậu tố `_seq`; đoạn URL tách theo `-`; mã có dấu chấm tách theo `.` rồi theo chữ hoa).
2. Trước khi tách theo chữ hoa, so khớp nguyên cụm các mục của W có nhiều chữ hoa liên tiếp hoặc chữ số (`OAuth`, `WebAuthn`, `OpenIddict`, `SignalR`, `PostgreSql`, `ETag`, `IdToken`, `Sha256`, `S3`, `E2e`), ưu tiên cụm dài nhất.
   Với định danh tách theo ký tự phân cách (`_`, `-`, `.`): sau khi tách, gộp các token liền nhau khi chuỗi ghép của chúng bằng một mục W nhiều từ (không phân biệt hoa thường, ưu tiên cụm dài nhất) — ví dụ `page-object` → `PageObject`, `correlation_id` → `CorrelationId`, `paged-result` → `PagedResult`.
3. Mọi token phải thuộc T. Token không thuộc T → lỗi "token lạ".

**Bước B — Từ cấm.** Với mỗi mục mục 8 không có ghi chú: nếu dãy token của từ cấm xuất hiện liên tiếp trong dãy token của `X` → lỗi. Với mục "(đứng một mình)": nếu `X` hoặc một đoạn (theo `.`/`-`/`_`) của `X` bằng đúng từ cấm → lỗi.

**Bước C — Âm tiết hạn chế.** Gọi `t[0..n-1]` là dãy token của `X`. Với mỗi vị trí `i` mà `t[i]` là âm tiết ở mục 5.2:
- `i` được **phủ** nếu tồn tại cụm `P = p[0..m-1]` (m ≥ 2) trong danh sách cụm của âm tiết đó và vị trí `s` với `s ≤ i < s + m`, `t[s..s+m-1] = P` và `p[i-s] = t[i]`.
- Nếu không được phủ, `i` hợp lệ khi điều kiện ở cột "Đứng một mình" thỏa (`NghiaChinh`: luôn thỏa; `DauPhuongThuc`: `i = 0` và `X` là tên phương thức; `ThuocTinh`: `n = 1` và `X` là tên thuộc tính/cột/thuộc tính JSON; `DoanMa`: đoạn chứa `t[i]` chỉ gồm đúng `t[i]`; `LoaiGiaoDien`: `i = 0` và `X` là định danh component).
- Ngược lại → lỗi "âm tiết hạn chế `<t[i]>` không nằm trong cụm được phép".

**Bước D — Ngữ cảnh.** Gọi một **lần xuất hiện** của dòng `r ∈ R` trong `X` là một vị trí `s` mà `t[s..s+k-1]` bằng dãy token của `r` (độ dài `k`). Một lần xuất hiện của `r` **bị bao** nếu có lần xuất hiện của dòng `r'` khác với độ dài lớn hơn, chứa trọn nó, và ngữ cảnh của `r'` cho phép tại vị trí này. Với mỗi lần xuất hiện không bị bao của một dòng có ngữ cảnh khác `TatCa`, kiểm tra ngữ cảnh theo bảng ở mục 1 bước 7; không đạt → lỗi "`<định danh dòng>` chỉ được dùng trong ngữ cảnh `<ngữ cảnh>`". Ví dụ: `Luu` trong tên lớp backend → lỗi; `Luu` trong `SaoLuu` → bị bao bởi dòng `SaoLuu` (`TatCa`) → hợp lệ; `ThayDoi` trong `LoaiSuKien.ThayDoiVaiTro` → bị bao → hợp lệ; `ThayDoiVaiTroHandler` → `ThayDoi` không bị bao, ngữ cảnh `KhongDungRieng` → lỗi.

**Bước E — Đoạn đầu và đoạn hành động của mã.**
1. Permission code: đoạn 1 ∈ M; đoạn 3 là định danh code của một dòng mục 3.10 (hoặc mục tương ứng của tệp dự án).
2. Mã lỗi: đoạn 1 ∈ M ∪ {`HeThong`}.
3. Mã tham số hệ thống, mã tác vụ, feature flag, mã mẫu thông báo: đoạn 1 ∈ M.
4. Mỗi đoạn còn lại đạt bước A–D.

### 9.4. Phạm vi quét backend

Reflection trên mọi assembly `BaseAuth.*` và `<TenDuAn>.*` không phải test, cùng `IModel` của mọi `DbContext` và `EndpointDataSource` của host:
1. Tên namespace (từng đoạn), kiểu, thành viên public/internal (trừ thành viên kế thừa/ghi đè từ kiểu thư viện và tên được miễn ở mục 7). Thành viên enum được kiểm tra ở dạng `<TenEnum><TenThanhVien>`.
2. Tên schema, bảng, cột, khóa, chỉ mục, ràng buộc, sequence trong model EF. Mọi bảng phải có trong cột "Bảng/cột DB" dạng `schema.bang` hoặc được miễn ở mục 7; schema ∈ S.
3. Đoạn route dưới `/api/v{n}/`: đoạn 3 ∈ M (dạng kebab); các đoạn sau là đoạn URL ở cột "Đoạn URL", tham số route, hoặc `cua-toi`.
4. Giá trị hằng permission code, mã lỗi, mã tham số, mã tác vụ, feature flag, mã mẫu thông báo, tên claim tùy biến (thu thập bằng reflection theo `dat-ten.md` mục 15).
5. Không áp dụng cho: chuỗi hiển thị, chú thích, tên phương thức test (chỉ áp dụng cho tên lớp test), mã sinh tự động (`*.Designer.cs`, `*ModelSnapshot.cs`, `*.g.cs`).

### 9.5. Phạm vi quét và quy tắc tách token frontend

`kiem-tra-tu-dien.mjs` quét (dùng TypeScript compiler API cho mã TS):

| Loại định danh | Nguồn | Cách tách token |
|---|---|---|
| Tên thư mục, tên tệp | Mọi thư mục/tệp dưới `src/frontend/src/app/`, `src/frontend/e2e/`, `src/frontend/public/i18n/` | Bỏ phần mở rộng cuối (`.ts`, `.html`, `.css`, `.json`, `.mjs`); tách theo `.` và `-`. |
| Ký hiệu export cấp cao nhất và thành viên public của lớp được export | Tệp `.ts` | Bỏ một ký tự `$` ở cuối (Observable); nếu khớp `^[A-Z][A-Z0-9_]*$` (UPPER_SNAKE_CASE) thì tách theo `_`; ngược lại tách theo chữ hoa/chữ số như backend. |
| Selector component/directive, tên pipe | Decorator `@Component`, `@Directive`, `@Pipe` | Bỏ `[` `]`; selector phần tử: bỏ tiền tố `app-` rồi tách theo `-`; selector thuộc tính: bỏ tiền tố `app` rồi tách theo chữ hoa; tên pipe: tách theo chữ hoa. |
| Lớp CSS tự viết | Tệp `.css` của component | Bỏ `.` đầu; tách theo `__`, `--`, rồi `-`. Lớp tiện ích Tailwind không được quét (không nằm trong tệp CSS của component). |
| Khóa i18n | Mọi khóa (kể cả khóa lồng, ghép bằng `.`) trong `public/i18n/**/*.json`, có tiền tố alias scope với tệp scope | Tách theo `.`, rồi mỗi đoạn tách theo chữ hoa. |
| Đoạn route | Thuộc tính `path` trong mảng `Routes` | Tách theo `/` rồi `-`; bỏ tham số `:<ten>`. |

Sau khi tách, áp dụng bước A (mục 3) đến E của 9.3. Không quét: biến cục bộ, tham số hàm, chuỗi hiển thị, chú thích, mã sinh tự động `*.generated.ts`, tệp miễn ở mục 7.

Thông báo lỗi của test phải nêu định danh vi phạm, vị trí, bước thất bại (A–E), token hoặc dòng gây lỗi và chỉ dẫn "thêm thuật ngữ vào docs/rules/tu-dien-thuat-ngu.md theo mục 6 hoặc dùng từ đã có".

## 10. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu: chốt 8 tên module, thuật ngữ của 8 module và lõi, động từ chuẩn, danh sách trắng tiếng Anh, âm tiết mơ hồ, từ cấm, quy trình, kiểm tra tự động | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-28 | Sửa theo review đối kháng: đổi tên thực thể trùng tên module (`ThongDiep`, `Tep`, `TacVu`); thêm cột "Ngữ cảnh"; rà toàn bộ âm tiết hạn chế và đặc tả thuật toán phủ cụm; hỗ trợ tệp từ điển dự án; email/số điện thoại một nguồn ở `TaiKhoan`; phân công vai trò theo chủ thể; thêm từ vựng MFA, tự phục vụ (`CuaToi`), thành viên `LoaiSuKien`/`KieuDuLieu`, `BienThayThe`, `CachLy`, `TepTam`, `LuuTru`, `MaLoi`; `RecoveryCode`, `Malware`, `BanGhiTruocHash`, `ThoiGianTamKhoaPhut`, `ThoiDiemHetTamKhoa`; đặc tả tách token frontend | Chờ chủ dự án duyệt |
