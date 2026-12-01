# Theo dõi tiến độ

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | KH-TIEN-DO |
| Phiên bản | 1.7 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt cùng [`lo-trinh.md`](./lo-trinh.md) |
| Phạm vi | Trạng thái gói việc giai đoạn 2 → 7, tài liệu/ADR mà gói phụ thuộc, quyết định phát sinh QD-*, câu hỏi mở CH-*; quy tắc đặt mã `TDO-*` |
| Người cập nhật | Agent quản lý (mọi cột trạng thái); agent viết mã chỉ đề nghị qua báo cáo NTLV-BC-01 |
| Đi kèm | [`lo-trinh.md`](./lo-trinh.md) (định nghĩa gói, cổng chất lượng, vòng đời); [`../rules/00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md); [`../adr/README.md`](../adr/README.md) |

## 0. Cách dùng

Tài liệu này là nguồn sự thật duy nhất về trạng thái; phiên sau dựng lại trạng thái chỉ từ tài liệu này, `lo-trinh.md` và lịch sử git.

| Mã | Quy tắc | Kiểm chứng |
|---|---|---|
| TDO-01 | Trạng thái gói chỉ nhận: `Chưa bắt đầu`, `Đang làm`, `Review`, `Xong`. Chuyển theo `lo-trinh.md` mục 1.1; `Review` → `Đang làm` khi còn finding Chặn/Nghiêm trọng chưa đóng. Không có trạng thái "Bị chặn": gói bị chặn giữ trạng thái và ghi lý do ở "Ghi chú". | Mọi ô "Trạng thái" mục 2 thuộc bốn giá trị |
| TDO-02 | Mỗi lần đổi trạng thái ghi **một dòng** vào mục 2.8 **trong cùng commit** với thay đổi bảng mục 2 và bảng 1.2. | Số dòng 2.8 của gói = số lần đổi; cùng commit. Quy ước QD-032 (a): trạng thái gói chỉ ghi ở bảng `2.<n>.1` (các cột bổ sung theo TDO-03, TDO-04), bảng `2.<n>` giữ bốn cột; "bảng mục 2" trong TDO-02 gồm bảng `2.<n>.1` |
| TDO-03 | Gói sang `Đang làm` chỉ khi: mọi gói ở `lo-trinh.md` cột phụ thuộc đã `Xong`; mọi mục cột "Chặn khác" đã thỏa (CH có kết luận, ADR/tài liệu mục 1.3 `Đã duyệt`); "Phiên viết" đã điền. | Agent review đối chiếu ở gói đầu mỗi đợt |
| TDO-04 | Gói sang `Xong` chỉ khi "Nhánh / PR", "Phiên review", "Xong" đã điền và PR đã merge (CL-09, CL-10, CL-11). Phiên viết ≠ phiên review (NTLV-RV-02). | Mọi dòng `Xong` có viết ≠ review |
| TDO-05 | Ngày theo ISO 8601 `yyyy-MM-dd`, giờ Việt Nam. | Không ô ngày nào khác định dạng |
| TDO-06 | Quyết định phát sinh (phân xử NTLV-RV-06, đổi permission code đóng, hạ/đổi tiêu chí, chọn phương án rules để ngỏ, chấp nhận rủi ro) ghi vào mục 3 **trước khi** mã dùng nó được merge. | Reviewer từ chối PR dựa trên quyết định chưa có dòng |
| TDO-07 | Câu hỏi mới ghi vào mục 4 với mã `CH-<hai chữ số>` tiếp theo, đủ trường NTLV-KK-04; mã không tái sử dụng. Khi có kết luận: điền "Kết luận", đổi `Đã kết luận`, ghi mục 3 nếu đổi tài liệu, sửa tài liệu liên quan trong cùng đợt. | CH `Đã kết luận` có "Kết luận" khác rỗng |
| TDO-08 | Không xóa dòng ở mục 2.8, 3, 4. Quyết định bị thay thế đổi trạng thái thành `Bị thay thế bởi QD-<số>`. | `git diff` không có dòng bị xóa ở ba mục (trừ sửa chính tả có ghi lý do) |
| TDO-09 | `lo-trinh.md` thêm/bớt/đổi tên gói thì sửa bảng mục 2 trong cùng commit; số gói ở 1.2 khớp số dòng mục 2. Lệch nhau thì `lo-trinh.md` đúng. | Số tiêu đề `GD<n>-…` ở `lo-trinh.md` = số dòng mục 2.1 → 2.6 |

### 0.3. Tiếp nối khi phiên gián đoạn

1. Đọc 1.1 (giai đoạn hiện tại) và 1.3 (tài liệu/ADR đã duyệt).
2. Với gói `Đang làm`/`Review`: mở nhánh/PR, đọc báo cáo NTLV-BC-01 và nhận xét review mới nhất, xác định bước hiện tại của NTLV-RV-01.
3. Đối chiếu mục 2 với git (`git branch -a`, danh sách PR): PR đã merge mà chưa `Xong` thì kiểm tra CL-09 → CL-11 rồi cập nhật kèm dòng 2.8; nhánh tồn tại mà bảng ghi `Chưa bắt đầu` thì ghi "Ghi chú" và hỏi người giao trước khi tiếp tục.
4. Đọc CH `Mở` (mục 4) và các QD gần nhất (mục 3).
5. Chỉ sau bốn bước trên mới giao gói mới, ưu tiên gói trên đường găng (`lo-trinh.md` mục 2).

## 1. Tổng quan

### 1.1. Giai đoạn

Giai đoạn chỉ `Xong` khi báo cáo kết thúc giai đoạn đã gửi chủ dự án (ghi đường dẫn/mã PR vào cột cuối). Điều kiện: `lo-trinh.md` mục 2.

| GĐ | Nội dung | Trạng thái | Bắt đầu | Kết thúc | Báo cáo kết thúc |
|---|---|---|---|---|---|
| 0 | Chuẩn bị (scaffold `api/`, `client/`, chốt quyết định) | Xong | — | — | Bản tóm tắt quyết định đã chốt |
| 1 | Tài liệu rules, ADR, ma trận, lộ trình | Đang làm | 2026-11-28 | — | — |
| 2 | Bộ khung, Foundation, CI | Chưa bắt đầu | — | — | — |
| 3 | Module backend lõi | Chưa bắt đầu | — | — | — |
| 4 | BFF và frontend | Chưa bắt đầu | — | — | — |
| 5 | Tích hợp và e2e | Chưa bắt đầu | — | — | — |
| 6 | Hardening bảo mật | Chưa bắt đầu | — | — | — |
| 7 | Đóng gói, template, module mẫu, tài liệu | Chưa bắt đầu | — | — | — |

### 1.2. Số gói theo trạng thái (cập nhật cùng TDO-02)

| GĐ | Tổng | Chưa bắt đầu | Đang làm | Review | Xong |
|---|---|---|---|---|---|
| 2 | 14 | 0 | 5 | 9 | 0 |
| 3 | 27 | 27 | 0 | 0 | 0 |
| 4 | 11 | 11 | 0 | 0 | 0 |
| 5 | 5 | 5 | 0 | 0 | 0 |
| 6 | 5 | 5 | 0 | 0 | 0 |
| 7 | 4 | 4 | 0 | 0 | 0 |
| **Cộng** | **66** | **52** | **5** | **9** | **0** |
| `GD6-SUA-*` (2.7) | 0 | 0 | 0 | 0 | 0 |

### 1.3. Tài liệu và ADR mà gói phụ thuộc

Gói bị chặn giữ `Chưa bắt đầu` đến khi dòng tương ứng `Đã duyệt` (`lo-trinh.md` mục 0, `../adr/README.md` mục 5 bước 3). Trạng thái tại 2026-11-29; "Chưa có tệp" = chưa tồn tại trong `docs/`.

#### 1.3.1. Tài liệu giai đoạn 1

| Tài liệu (`docs/…`) | Trạng thái | Gói bị chặn |
|---|---|---|
| `rules/00-nguyen-tac-lam-viec.md`, `rules/dat-ten.md`, `rules/tu-dien-thuat-ngu.md` | Dự thảo — chờ duyệt | Mọi gói |
| `rules/kien-truc-backend.md` | Dự thảo — chờ duyệt | `GD2-KHUNG-*`, `GD2-BB-*`, `GD2-KT-*`, `GD2-TK-01`, `GD3-*`, `GD4-BFF-01` |
| `rules/api.md` | Dự thảo — chờ duyệt | `GD2-BB-04`, `GD2-KT-02`, `GD3-*` |
| `rules/kien-truc-frontend.md` | Dự thảo — chờ duyệt | `GD2-FE-01`, `GD4-FE-*` |
| `rules/csdl.md` | Dự thảo — chờ duyệt | `GD2-BB-03` và gói phụ thuộc nó |
| `rules/nhat-ky.md` | Dự thảo — chờ duyệt | `GD3-NHATKY-01`, `-02` |
| `rules/bao-mat.md` (gồm xác thực BM-XT-*, phiên BM-PH-*; ADR-0001 "Ranh giới với rules") | Dự thảo — chờ duyệt | `GD2-BB-05`, `GD3-DINHDANH-01` → `-09`, `GD4-BFF-01`, `GD4-FE-04`, mọi gói mức Mạnh |
| `rules/thu-vien.md` | Dự thảo — chờ duyệt | Mọi gói thêm package (NTLV-CAM-12) |
| `rules/git-ci.md` | Dự thảo — chờ duyệt | `GD2-CI-01`, `GD2-TK-01`, `GD5-CI-01`, `GD6-QUET-01` |
| `rules/kiem-thu.md` | Dự thảo — chờ duyệt | `GD2-KT-01`, `GD2-KT-02`, `GD2-FE-01`, `GD5-*` |
| `tuan-thu/ma-tran-cap-do-3.md` (gồm ma trận phân tách vai trò ở mục 5.5; ADR-0001 QĐ 4) | Dự thảo — chờ duyệt | `GD3-PHANQUYEN-01`, `GD3-DINHDANH-02` (ngưỡng mật khẩu), `GD3-NHATKY-02` (số ngày giữ), `GD6-CAPDO3-01` |
| `tuan-thu/ma-tran-asvs-l2.md` (ADR-0001 QĐ 4) | Chưa có tệp — `GD6-ASVS-01` tạo (QD-021) | — |
| `ke-hoach/lo-trinh.md` (1.2), `ke-hoach/tien-do.md` | Dự thảo — chờ duyệt | Mọi gói |

#### 1.3.2. Bổ sung từ điển/`dat-ten.md` trước khi viết mã

Nguồn `kien-truc-backend.md` mục 16 (21 dòng); xử lý theo từ điển mục 6. Mọi dòng `Chưa xử lý` trừ dòng 20 (đã quyết, QD-024); "#" = số dòng mục 16.

| # | Nội dung | Gói bị chặn |
|---|---|---|
| 1 | Tên bảng/cột outbox/inbox mỗi schema | `GD2-BB-03` |
| 2 | Bảng `Idempotency-Key` mỗi schema | `GD2-BB-03`, `-04` |
| 3 | Enum `LoaiLoi` (5 thành viên), thuộc tính `LoiMien.Loai` | `GD2-BB-01` |
| 4 | Mẫu tên handler domain event/integration event | `GD2-BB-03` |
| 5 | Mẫu `I<TenModule>Api`/`<TenModule>Api` vào bảng 6.3 `dat-ten.md` | `GD2-BB-02`, `GD2-KT-01` |
| 6 | Tên ba port KTB-GT-08, abstraction outbox, mở rộng `Gui` | `GD2-BB-02` |
| 7 | `Behavior` vào danh sách trắng | `GD2-BB-02` |
| 8 | Tên thành viên `AggregateRoot` cho danh sách domain event | `GD2-BB-01` |
| 9 | Sửa regex DT-NET-01 cho project test module | `GD2-KT-01` |
| 10 | Thư mục `Modules/<TenModule>/` trong `*.IntegrationTests` | `GD2-KT-01` |
| 11 | Khóa cấu hình cấp 1 `Bff` (DT-KHAC-06) | `GD2-KT-02`, `GD4-BFF-01` |
| 12 | Tên port kho idempotency, bốn phương thức, filter, middleware đệm thân, cột trạng thái | `GD2-BB-03`, `-04` |
| 13 | Tiền tố `With` và tên phương thức metadata idempotency | `GD2-BB-04` |
| 14 | Đăng ký bảng 6.3: `AddFoundation`, `UseFoundation`, `MapApiVersionGroup`, `ToHttpResult`, `IModule`, `IAggregateRoot`, `MaTacVu` | `GD2-BB-02`, `-04`, `GD2-KT-01`, `GD3-TACVUNEN-01` |
| 15 | Mẫu tên map endpoint giao thức ngoài `/api`, thư mục `Endpoints/` | `GD2-KT-01`, `GD3-DINHDANH-03`, `GD3-THONGBAO-02` |
| 16 | Tên ba thành viên `IModule` | `GD2-BB-02` |
| 17 | Tên cờ `LaXuLyHeThong` của `IChuTheHienTai` | `GD2-BB-05` |
| 18 | Tên hai cookie tương tác Identity, hai cookie handler OIDC, hai lớp hằng; sửa regex DT-KHAC-11 | `GD3-DINHDANH-03`, `GD4-BFF-01` |
| 19 | Tên lớp và mã ba tác vụ dọn (outbox, inbox, idempotency); sửa DT-KHAC-05 | `GD2-BB-03`, `GD3-TACVUNEN-01` |
| 20 | ~~Quyết định chủ dự án: tách role PostgreSQL theo module~~ Đã quyết 2026-11-29 (QD-024): không tách; giữ bốn role CSDL-26 | — (không còn chặn) |
| 21 | Từ `Csrf` và mã `HeThong.Csrf.KhongHopLe` | `GD2-BB-04`, `GD4-BFF-01` |

#### 1.3.3. ADR trong danh mục `docs/adr/README.md`

ADR-0001 → 0021 đã có tệp. ADR trạng thái "Đề xuất" trừ ADR-0013, ADR-0014 (`Đã chấp nhận` 2026-11-29 theo QD-025, QD-026).

| ADR | Quyết định | Gói bị chặn |
|---|---|---|
| 0001 | Cấp độ 3, ASVS 5.0 L2 | `GD6-ASVS-01`, `GD6-CAPDO3-01`; gián tiếp gói mức Mạnh |
| 0002 | Modular Monolith, một host API | `GD2-KHUNG-01` và mọi gói sau |
| 0003 | Clean Architecture/module, Vertical Slice | `GD2-KHUNG-01`, `GD2-BB-02`, `GD2-KT-01` |
| 0004 | PostgreSQL, schema/module | `GD2-BB-03` |
| 0005 | OpenIddict tự host + Identity | `GD3-DINHDANH-03`, `-04`, `-07`, `GD4-FE-04` |
| 0006 | BFF YARP, cookie HttpOnly/Secure/SameSite=Strict | `GD4-BFF-01` |
| 0007 | Thư viện giấy phép mở, bảng thư viện được duyệt | Mọi gói thêm package (NTLV-CAM-12) |
| 0008 | Mediator (martinothamar) | `GD2-BB-02` |
| 0009 | Riok.Mapperly | `GD2-BB-02` |
| 0010 | Outbox/Inbox tự viết, không broker | `GD2-BB-03` |
| 0011 | Quartz.NET, job store PostgreSQL cluster | `GD3-TACVUNEN-01` |
| 0012 | Băm mật khẩu PBKDF2-HMAC-SHA512, nâng số vòng | `GD3-DINHDANH-01`, `-02` |
| 0013 | Lưu tệp qua S3 (SeaweedFS), quét ClamAV — Đã chấp nhận | — (không còn chặn) |
| 0014 | Angular Material + CDK + Tailwind v4 thay PrimeNG — Đã chấp nhận | — (không còn chặn) |
| 0015 | Signal và SignalStore `@ngrx/signals` | `GD2-FE-01`, `GD4-FE-01` |
| 0016 | Đặt tên tiếng Việt không dấu, từ điển kiểm tra tự động | `GD2-KT-01`, `GD2-FE-01` |
| 0017 | Lõi = package NuGet nội bộ, khung = template `dotnet new` | `GD7-GOI-01`, `GD7-TEMPLATE-01` |
| 0018 | Docker Compose Linux, single-tenant | `GD2-TK-01` |
| 0019 | .NET Aspire chỉ cho dev | `GD2-KHUNG-02` |
| 0020 | Nhật ký chống sửa đổi: chỉ-thêm, trigger, số thứ tự liên tục, chuỗi băm | `GD3-NHATKY-01`, `-02` |
| 0021 | Khóa chính UUID v7 do ứng dụng sinh, Id kiểu mạnh | `GD2-BB-01` |
| 0024 | Tầng nền tên `Foundation`, thư mục con theo tính năng kỹ thuật — Đã duyệt (2026-12-01, QD-034) | — (không còn chặn; thực hiện ở `GD2-BB-07`) |

#### 1.3.4. ADR cần viết (chưa có trong danh mục)

Agent quản lý giao viết trước khi gói bị chặn được giao. Phương án tối thiểu phải so sánh ghi ở cột 2.

| Chủ đề (căn cứ) | Phương án phải so sánh | Gói bị chặn |
|---|---|---|
| Quản lý/xoay vòng khóa: Data Protection, `FieldEncryption`, chứng thư ký/mã hóa token (NTLV-GP-03 mục 4) | Khóa DB bảo vệ bằng chứng thư X.509 từ secret; hệ thống tệp mount; dịch vụ khóa ngoài (Vault…) qua interface | `GD2-BB-05`, `GD3-DINHDANH-03`, `GD4-BFF-01` |
| Lưu cây đơn vị `DuongDanCay` | `ltree`; materialized path `text` + `text_pattern_ops`; closure; `WITH RECURSIVE` | `GD3-TOCHUC-01` |
| Thư viện Xlsx | ClosedXML; MiniExcel (bộ nhớ ở 10 000 dòng, stream, giấy phép) | `GD3-CAUHINH-02`, `GD3-NHATKY-02` |
| Công cụ sinh client TypeScript từ OpenAPI (QD-013) | ≥ 2 công cụ MIT/Apache/BSD; chỉ kiểu hay cả client; tương thích `HttpClient`/`httpResource` (ADR-0022 `Đã chấp nhận` 2026-11-30; cài ở `GD4-FE-01`) | `GD4-FE-01` (trước đây `GD2-FE-01`) |
| Kiểm tra giấy phép NuGet/npm trong CI (CL-07) | ≥ 2 công cụ mỗi hệ sinh thái, hoặc script đọc metadata | `GD2-CI-01` |
| Thư viện SMTP (chỉ nếu ADR-0007 không có MailKit) | MailKit; `System.Net.Mail.SmtpClient` | `GD3-THONGBAO-01` |
| Kiểm thử passkey (chỉ nếu dùng thư viện test ngoài) | Attestation cố định; thư viện authenticator giả lập MIT/Apache/BSD | `GD3-DINHDANH-06` |
| Công cụ mã hóa bản sao lưu | ≥ 2 công cụ mở; quản lý khóa, khôi phục khi mất một khóa | `GD5-SAOLUU-01` |
| Bộ quét bảo mật (Gitleaks, OSV-Scanner, Trivy, OWASP ZAP, CycloneDX, CodeQL) | Mỗi loại: công cụ trong lộ trình + ≥ 1 thay thế; giấy phép; ghim phiên bản | `GD6-QUET-01` |
| Phân phối frontend dùng chung (CH-18) | Theo CH-18 | `GD7-GOI-01`, `GD7-TEMPLATE-01` |

## 2. Trạng thái gói việc

Tên gói và cột phụ thuộc: xem `lo-trinh.md` (cùng mã). "Mức": M = Mạnh, T = Tiêu chuẩn. "Chặn khác" = CH (mục 4), ADR/tài liệu (1.3), "1.3.2#n" = dòng n của 1.3.2, "1.3.4:x" = ADR cần viết x. Cột cuối mỗi bảng: Trạng thái, Phiên viết, Phiên review, Nhánh/PR, Bắt đầu, Xong, Ghi chú; mọi gói hiện `Chưa bắt đầu`, các ô còn lại `—` trừ "Ghi chú" nêu bên dưới.

### 2.1. GĐ 2 — Bộ khung, Foundation, CI

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD2-KHUNG-01 | T | CH-01; ADR-0002, 0003, 0007, 0016 | — |
| GD2-KHUNG-02 | T | ADR-0019 (ADR-0013 đã chấp nhận) | Đang làm: xem bảng 2.1.1 |
| GD2-BB-01 | M | 1.3.2#3, #8; ADR-0021 | — |
| GD2-BB-02 | M | 1.3.2#5, #6, #7, #14, #16; ADR-0008, 0009 | — |
| GD2-BB-03 | M | 1.3.2#1, #2, #4, #12, #19; `csdl.md`; ADR-0004, 0010 | — |
| GD2-BB-04 | M | CH-27; 1.3.2#2, #12, #13, #14, #21; `api.md` | — |
| GD2-BB-05 | M | 1.3.2#17; 1.3.4: khóa; `bao-mat.md` | — |
| GD2-BB-06 | T | — | — |
| GD2-BB-07 | M | ADR-0024; QD-034; CH-50, CH-51 (chỉ chặn phần tệp/thư mục liên quan) | Đổi tên `BuildingBlocks` → `Foundation` và chia thư mục theo KTB-CAU-03; làm trước khi tiếp `GD2-BB-04` → `-06` trên cấu trúc mới |
| GD2-KT-01 | M | 1.3.2#5, #9, #10, #14, #15; `kiem-thu.md`; ADR-0016 | Phải `Xong` trước khi bất kỳ `GD3-*` nào sang `Review` |
| GD2-KT-02 | T | 1.3.2#11 | — |
| GD2-FE-01 | T | `kien-truc-frontend.md`; `kiem-thu.md`; ADR-0015, 0016; 1.3.4: client TS | — |
| GD2-CI-01 | T | `git-ci.md`; 1.3.4: giấy phép package | Bảo vệ nhánh và bật báo cáo lỗ hổng riêng tư do chủ dự án thực hiện |
| GD2-TK-01 | T | `git-ci.md`; ADR-0018 (ADR-0013 đã chấp nhận) | — |

### 2.1.1. Gói GĐ 2 đã rời `Chưa bắt đầu`

Cột bổ sung theo TDO-03, TDO-04 (giữ bảng 2.1 đúng bốn cột).

| Mã | Trạng thái | Phiên viết | Phiên review | Nhánh/PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|
| GD2-KHUNG-02 | Review | agent viết GD2-KHUNG-02 (2026-11-29) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-29 | — | 2026-11-30: `Review` (đã qua review đối kháng, sửa và cổng build/test; chờ PR gộp lô A+B, chưa có CI); finding nghiệm thu `/health/ready` 503 đã đóng bằng QD-032 (d): check PostgreSQL/Valkey chuyển vào `GD2-BB-03`. Lịch sử: quay lại `Đang làm` (TDO-01) vì finding Nghiêm trọng: nghiệm thu "Api `/health/ready` 503 khi dừng PostgreSQL" CHƯA ĐẠT, Api chưa có check PostgreSQL/Valkey (thuộc `GD2-BB-03`); không chuyển `Review` cho đến khi có check hoặc có quyết định chủ dự án về phạm vi. Đã kiểm chứng 2026-11-30: AppHost chạy thật trên Windows, container và Api/Bff/frontend lên, `/health/ready` Api và Bff 200, frontend 200; test `WebApplicationFactory` trên `Program.cs` thật của Api và Bff. Chưa kiểm chứng: ảnh chụp dashboard cho PR; test so image với `deploy/compose.yaml` và Testcontainers (chưa có, thuộc `GD2-TK-01`, `GD2-BB-03`); health check cho `clamav` (không có kiểm tra TCP/clamd sẵn trong Aspire) |
| GD2-BB-01 | Review | agent viết GD2-BB-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | 2026-11-30: `Review` (đã qua review đối kháng, sửa và cổng build/test; chờ PR gộp lô A+B, chưa có CI); QD-030 đã duyệt (giữ `LoiMien`) nên finding Nghiêm trọng đã đóng, nghiệm thu "unit test `Error`" đọc là `LoiMien`. Lịch sử: quay lại `Đang làm` (TDO-01): còn finding Nghiêm trọng chưa đóng là QD-030 (kiểu lỗi miền tạm tên `LoiMien` thay `Error` của lộ trình vì CA1716 chặn build; chờ chủ dự án chọn A/B); nghiệm thu 'unit test `Error`' chỉ đạt có điều kiện cho đến khi QD-030 duyệt. Đã sửa theo review: thêm từ điển (commit `b59de87`), thêm Id kiểu mạnh (`IIdKieuManh`, `IIdKieuManh<TId>`, `IdKieuManh.TaoMoi`; `Entity<TId>`/`AggregateRoot<TId>` ràng buộc `struct, IIdKieuManh`), `Result`/`Result<T>` có so sánh bằng, `Entity.Id` chỉ đọc, test cấu trúc theo KTB-AT-08/39. Giới hạn đã ghi: `Entity` so sánh theo `GetType()` không dùng với proxy lazy-loading. Ngoài phạm vi gói: hai integration event dùng chung của KTB-BB-01; value converter EF/JSON/route/OpenAPI của Id ở `GD2-BB-03`, `GD2-BB-04`; test ArchitectureTests đầy đủ ở gói sau |
| GD2-BB-02 | Review | agent viết GD2-BB-02 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | 2026-11-30: giữ `Review` (đã qua review đối kháng, sửa và cổng build/test; chờ PR gộp lô A+B, chưa có CI); QD-030, QD-031 đã duyệt, CH-49 (A) kết luận nên tên mới đã được chấp nhận, `LoaiSuKien` chuyển sang `Foundation.Contracts` ở `GD2-BB-03`. Đã làm: project `BaseAuth.Foundation.Application` (Mediator.Abstractions, FluentValidation, Caching.Hybrid), `IChuTheHienTai`, `IIntegrationEventConsumer`, `IOutboxService`, ba port KTB-GT-08, `IModule`, `CacheKey`, `ThamSoLayDanhSach` + validator + `ThamSoSapXep` + khoảng lọc, `LoggingBehavior`, `ValidationBehavior`, cấu hình Mapperly chung (`Directory.Build.targets` + `.editorconfig`), host Api tham chiếu `Mediator.SourceGenerator` + `AddMediator`. Chưa làm / gói sau: `IIdempotencyKeyStore` (KTB-BB-01 xếp ở Application nhưng lộ trình giao `GD2-BB-03`, `-04`), hai integration event dùng chung (CH-49), cài đặt các port (`GD2-BB-03`, `-05`), đăng ký validator trong `Add<TenModule>Module`, kiểm Mapperly trên module thật (chưa có module; đã kiểm bằng project mẫu `Fixture.Modules.Mau.Application` build thật: `RMG012`/`RMG020` làm build lỗi, ánh xạ đủ hai chiều build được, test `MapperlyBuildTests`); `IMediator` do bộ sinh mã tạo được kiểm bằng ứng dụng mẫu dùng nguyên khối `AddMediator` của `Program.cs` Api (test `MediatorPipelineThatTests`: request không hợp lệ không tới handler, logging bọc validation). Còn chờ duyệt: `GD2-BB-01` còn `Đang làm` (QD-030 chưa duyệt) nên phụ thuộc chưa thỏa; các tên mới trong QD-031 (đã cài vào mã công khai) và mục 6 (giữ `Microsoft.Extensions.Caching.Hybrid` dù chưa dùng `HybridCache`) chưa được duyệt, nếu bị đổi thì sửa mã và từ điển mục 16 dòng 6, 7, 16, 17 cùng lúc. Xem QD-031, CH-49 |
| GD2-KHUNG-01 | Review | agent viết GD2-KHUNG-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Chuyển `Review` 2026-11-30 (đã qua review đối kháng, sửa và cổng build/test; chờ PR gộp lô A+B, chưa có CI). CH-01 đã kết luận (B): không dùng SonarAnalyzer (ADR-0007 QĐ 8); NTLV-NL-001 `Đã duyệt` 2026-11-30. |
| GD2-BB-03 | Review | agent viết GD2-BB-03 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. Phạm vi thêm: health check PostgreSQL/Valkey cho `/health/ready` (QD-032 (d)); enum `LoaiSuKien`/`MucDo` ở `Foundation.Contracts` (CH-49 (A)). 2026-12-01: `Review` (đã review đối kháng và cổng; 511 test xanh ở HEAD `7c97839`; chờ PR gộp, chưa có CI). |
| GD2-BB-04 | Đang làm | agent viết GD2-BB-04 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. CH-27 (A): `Idempotency-Replayed` trong `HttpHeaderNames`. |
| GD2-BB-05 | Đang làm | agent viết GD2-BB-05 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. Cần ADR-0023 quản lý/xoay vòng khóa (QD-032 (e); đang viết song song). |
| GD2-BB-06 | Đang làm | agent viết GD2-BB-06 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. |
| GD2-KT-01 | Đang làm | agent viết GD2-KT-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. |
| GD2-KT-02 | Đang làm | agent viết GD2-KT-02 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. `test:tz` chạy toàn bộ test ba múi giờ là tạm chấp nhận (QD-032 (b)). |
| GD2-FE-01 | Review | agent viết GD2-FE-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Chuyển `Review` 2026-11-30 (đã qua review đối kháng, sửa và cổng build/test; chờ PR gộp lô A+B, chưa có CI). ADR-0022 `Đã chấp nhận` (QD-033): cài lại `openapi-typescript` và script sinh kiểu chuyển sang `GD4-FE-01` mục 9; gói này không có `openapi-typescript` trong `package.json`. |
| GD2-CI-01 | Review | agent viết GD2-CI-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. 2026-12-01: `Review` (đã review đối kháng và cổng). Chưa kiểm chứng chạy CI trên GitHub: máy thiếu `gh` CLI và chưa push được. |
| GD2-TK-01 | Review | agent viết GD2-TK-01 (2026-11-30) | — | gd2/khung-building-blocks (chưa có PR) | 2026-11-30 | — | Lô B workflow (2026-11-30): `Đang làm`; đã chấp nhận phụ thuộc chưa `Xong` (TDO-03) vì cùng nhánh/PR với lô A, chưa `Xong` cho đến khi PR gộp và có phiên review. 2026-12-01: `Review` (cổng trượt trước đó chỉ vì WIP lúc đó; HEAD `7c97839` build image OK). |
| GD2-BB-07 | Review | agent viết GD2-BB-07 (2026-12-01) | — | gd2/khung-building-blocks (chưa có PR) | 2026-12-01 | — | 2026-12-01: `Review` (đã review đối kháng và cổng; 511 test xanh ở HEAD `7c97839`; chờ PR gộp, chưa có CI). CH-50 → CH-53 đã kết luận (QD-035). Còn tồn: `MaLoiQuyenHanGiaTriExporter.cs` chưa chuyển vào `Infrastructure/Export/`. |

### 2.2. GĐ 3 — Module backend lõi

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD3-CAUHINH-01 | T | CH-36 | — |
| GD3-CAUHINH-02 | T | 1.3.4: Xlsx | — |
| GD3-TACVUNEN-01 | T | 1.3.2#14, #19; ADR-0011 | — |
| GD3-TOCHUC-01 | T | 1.3.4: cây đơn vị | GD3-CAUHINH-02 phải xong trước `Review` |
| GD3-TOCHUC-02 | M | CH-02, CH-03 | — |
| GD3-TOCHUC-03 | M | — (CH-04 ngoài phạm vi, không chặn) | — |
| GD3-NHATKY-01 | M | CH-39; `nhat-ky.md`; ADR-0020 | — |
| GD3-NHATKY-02 | M | 1.3.4: Xlsx; `ma-tran-cap-do-3.md` mục 5.1 (số ngày giữ) | CH-05 không chặn |
| GD3-THONGBAO-01 | T | CH-22; ADR-0007 có MailKit hoặc 1.3.4: SMTP | — |
| GD3-THONGBAO-02 | T | 1.3.2#15 | — |
| GD3-THONGBAO-03 | T | — | — |
| GD3-TEPTIN-01 | M | CH-06; ADR-0013 | — |
| GD3-TEPTIN-02 | T | — | — |
| GD3-PHANQUYEN-01 | M | `ma-tran-cap-do-3.md` mục 5.5 (phân tách vai trò) | — |
| GD3-PHANQUYEN-02 | M | — | — |
| GD3-PHANQUYEN-03 | M | CH-37 | — |
| GD3-PHANQUYEN-04 | T | — | — |
| GD3-DINHDANH-01 | M | CH-02, 03, 07, 22; ADR-0012; `bao-mat.md` | — |
| GD3-DINHDANH-02 | M | CH-08, 09, 31; ADR-0012; `ma-tran-cap-do-3.md` mục 5.2 (ngưỡng mật khẩu) | CH-32 không chặn |
| GD3-DINHDANH-03 | M | CH-10; 1.3.2#15, #18; ADR-0005; 1.3.4: khóa | — |
| GD3-DINHDANH-04 | M | CH-09, 34; ADR-0005 | — |
| GD3-DINHDANH-05 | M | CH-11 | — |
| GD3-DINHDANH-06 | M | 1.3.4: passkey (nếu dùng thư viện test ngoài) | — |
| GD3-DINHDANH-07 | M | CH-12, 13, 35; ADR-0005 | — |
| GD3-DINHDANH-08 | M | CH-14, 15, 16 | — |
| GD3-DINHDANH-09 | M | CH-23 | Tùy chọn |
| GD3-KHOITAO-01 | M | — | Phụ thuộc mọi `GD3-*` trừ NHATKY-02, THONGBAO-03, TEPTIN-02, DINHDANH-09 |

### 2.3. GĐ 4 — BFF và Frontend

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD4-BFF-01 | M | ADR-0006; 1.3.2#11, #18, #21; 1.3.4: khóa | — |
| GD4-FE-01 | M | `kien-truc-frontend.md`; ADR-0015 | — |
| GD4-FE-02 | T | — | — |
| GD4-FE-03 | T | — | — |
| GD4-FE-04 | M | ADR-0005; `bao-mat.md` | CH-09 chặn gián tiếp |
| GD4-FE-05 | M | — | Phần đăng nhập ngoài (cần GD3-DINHDANH-09) có thể là PR sau cùng mã gói |
| GD4-FE-06 | T | — | — |
| GD4-FE-07 | T | CH-02 (màn hình "người dùng" gộp) | — |
| GD4-FE-08 | T | — | — |
| GD4-FE-09 | T | — | — |
| GD4-FE-10 | T | — | — |

### 2.4. GĐ 5 — Tích hợp và e2e

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD5-TICHHOP-01 | T | — | — |
| GD5-E2E-01 | M | — | — |
| GD5-E2E-02 | T | — | — |
| GD5-CI-01 | T | — | — |
| GD5-SAOLUU-01 | T | 1.3.4: mã hóa sao lưu | — |

### 2.5. GĐ 6 — Hardening

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD6-ASVS-01 | M | ADR-0001 | Tạo `ma-tran-asvs-l2.md` |
| GD6-QUET-01 | M | CH-17; 1.3.4: bộ quét | — |
| GD6-PENTEST-01 | M | Phiên thực hiện chưa từng viết mã GĐ 3–4 | — |
| GD6-HARDENING-01 | M | — | — |
| GD6-CAPDO3-01 | M | `ma-tran-cap-do-3.md`; ADR-0001 | — |

### 2.6. GĐ 7 — Đóng gói, template, module mẫu, tài liệu

| Mã | Mức | Chặn khác | Ghi chú |
|---|---|---|---|
| GD7-GOI-01 | T | CH-18; ADR-0017; 1.3.4: phân phối frontend | — |
| GD7-TEMPLATE-01 | T | ADR-0017 | — |
| GD7-MODULEMAU-01 | T | CH-19 | — |
| GD7-TAILIEU-01 | T | Phiên kiểm tra tài liệu chưa từng tham gia dự án (nghiệm thu riêng) | — |

Khi một gói rời `Chưa bắt đầu`, thêm một dòng của gói vào bảng `2.<n>.1` tương ứng (hiện có `2.1.1` cho GĐ 2) với các cột Trạng thái, Phiên viết, Phiên review, Nhánh/PR, Bắt đầu, Xong, Ghi chú; không thêm cột vào bảng `2.<n>` (quy ước QD-032 (a), 2026-11-30; TDO-03, TDO-04, TDO-05).

### 2.7. Phát hiện cần sửa GĐ 6 (`GD6-SUA-*`)

Mỗi yêu cầu ASVS chưa đáp ứng, phát hiện quét High/Critical, lỗ hổng pentest ghi một dòng mã `GD6-SUA-<ba chữ số>` tăng dần, không tái sử dụng. Mỗi phát hiện là một gói: cùng vòng đời (`lo-trinh.md` 1.1) và cổng chất lượng (1.2), mức M, nhánh `gd6/sua-<ba chữ số>`. Chấp nhận rủi ro thay vì sửa: phải có dòng mục 3 do chủ dự án duyệt, gói giữ `Xong` với ghi chú "Chấp nhận rủi ro — QD-<số>".

| Mã | Nguồn (gói, số hiệu ASVS/mã luật/kịch bản) | Mô tả | Mức (Chặn/Nghiêm trọng/Nhỏ) | Gói gây ra | Trạng thái | Phiên viết | Phiên review | Nhánh/PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|

Chưa có phát hiện.

### 2.8. Nhật ký chuyển trạng thái

Một dòng mỗi lần gói (kể cả `GD6-SUA-*`) đổi trạng thái (TDO-02). "Bằng chứng": mã PR, SHA commit cuối, đường dẫn nhận xét review (bước 2/4 NTLV-RV-01) hoặc lý do quay lại.

| Ngày | Mã gói | Từ | Sang | Người chuyển (phiên agent) | Bằng chứng |
|---|---|---|---|---|---|
| 2026-11-29 | GD2-KHUNG-02 | Chưa bắt đầu | Review | agent viết GD2-KHUNG-02 | Commit cục bộ trên nhánh `gd2/khung-building-blocks` (SHA `2e39982`); chưa có PR, chưa có phiên review; chuyển thẳng từ `Chưa bắt đầu` do điều phối giao việc |
| 2026-11-30 | GD2-KHUNG-02 | Review | Đang làm | agent sửa GD2-KHUNG-02 | Finding review sau `2e39982`: 503 của `/health/ready` chưa đạt (cần `GD2-BB-03`); sửa test host thật, bảng tiến độ, tài liệu chạy dev; commit sửa là commit chứa dòng này |
| 2026-11-30 | GD2-BB-01 | Chưa bắt đầu | Review | agent viết GD2-BB-01 | Commit cục bộ trên nhánh `gd2/khung-building-blocks` (SHA ghi ở báo cáo BC-01); chưa có PR, chưa có phiên review; chuyển thẳng từ `Chưa bắt đầu` do điều phối giao việc |
| 2026-11-30 | GD2-BB-01 | Review | Đang làm | agent sửa GD2-BB-01 | Finding review sau commit `e70e76f`: QD-030 chưa duyệt (Nghiêm trọng, giữ `LoiMien`, chờ chủ dự án); đã đóng: thiếu từ điển (`b59de87`), thiếu Id kiểu mạnh, finding Nhỏ. Dòng 2.8 trước ghi 'SHA ghi ở báo cáo BC-01': SHA thật là `e70e76f`; Co-Authored-By theo cấu hình agent của phiên (`Claude Opus 5.5`) |
| 2026-11-30 | GD2-BB-02 | Chưa bắt đầu | Review | agent viết GD2-BB-02 | Commit cục bộ trên nhánh `gd2/khung-building-blocks` (SHA ghi ở báo cáo BC-01); chưa có PR, chưa có phiên review; chuyển thẳng từ `Chưa bắt đầu` do điều phối giao việc, dù `GD2-BB-01` còn `Đang làm` (TDO-03 chưa thỏa) |
| 2026-11-30 | GD2-KHUNG-02 | Đang làm | Review | agent quản lý (áp quyết định) | QD-032 (d) đóng finding `/health/ready`; đã qua review đối kháng, sửa, cổng build/test; chờ PR gộp lô A+B, chưa có CI |
| 2026-11-30 | GD2-BB-01 | Đang làm | Review | agent quản lý (áp quyết định) | QD-030 `Đã duyệt` đóng finding Nghiêm trọng; đã qua review đối kháng, sửa, cổng build/test; chờ PR gộp lô A+B, chưa có CI |
| 2026-11-30 | GD2-KHUNG-01 | Chưa bắt đầu | Review | agent quản lý (áp quyết định) | Commit cục bộ trên nhánh `gd2/khung-building-blocks`; đã qua review đối kháng, sửa, cổng build/test; chờ PR gộp lô A+B, chưa có CI; chuyển thẳng do điều phối giao việc |
| 2026-11-30 | GD2-FE-01 | Chưa bắt đầu | Review | agent quản lý (áp quyết định) | Commit cục bộ trên nhánh `gd2/khung-building-blocks`; đã qua review đối kháng, sửa, cổng build/test; chờ PR gộp lô A+B, chưa có CI; chuyển thẳng do điều phối giao việc |
| 2026-11-30 | GD2-BB-03 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-BB-04 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-BB-05 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-BB-06 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-KT-01 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-KT-02 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-CI-01 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-TK-01 | Chưa bắt đầu | Đang làm | agent quản lý (áp quyết định) | Lô B workflow; chấp nhận phụ thuộc chưa `Xong` (cùng nhánh/PR với lô A), TDO-03 chưa thỏa cho đến khi PR gộp |
| 2026-11-30 | GD2-KHUNG-01 | — | — | agent quản lý (áp quyết định) | CH-01 kết luận (B): không dùng SonarAnalyzer.CSharp; ADR-0007 QĐ 8, `thu-vien.md`, `kien-truc-backend.md`, NTLV cập nhật |
| 2026-11-30 | GD2-KHUNG-01 | — | — | agent quản lý (áp quyết định) | NTLV-NL-001 (CA1707=none chỉ cho tests) `Đã duyệt` 2026-11-30 (chủ dự án ủy quyền agent quản lý) |
| 2026-11-30 | GD2-BB-01 | — | — | agent quản lý (áp quyết định) | QD-030 `Đã duyệt`: giữ `LoiMien`, sửa tham chiếu `Error` trong `rules/` và `lo-trinh.md`; lớp `<KhaiNiem>Errors` giữ nguyên (mã thực tế: `RequestErrors`) |
| 2026-11-30 | GD2-BB-02 | — | — | agent quản lý (áp quyết định) | QD-031 `Đã duyệt` cả 6 điểm |
| 2026-11-30 | GD2-BB-03 | — | — | agent quản lý (áp quyết định) | CH-49 kết luận (A): `LoaiSuKien` và `MucDo` ở `Foundation.Contracts`; sửa KTB-BB-01 và NK-04; mã làm ở `GD2-BB-03` |
| 2026-11-30 | GD2-BB-04 | — | — | agent quản lý (áp quyết định) | CH-27 kết luận (A): `Idempotency-Replayed` trong `HttpHeaderNames` |
| 2026-11-30 | GD2-FE-01 | — | — | agent quản lý (áp quyết định) | ADR-0022 `Đã chấp nhận` (QD-033); cài lại công cụ chuyển `GD4-FE-01` mục 9 |
| 2026-11-30 | GD2-BB-03 | — | — | agent quản lý (áp quyết định) | QD-032 ghi: (a) quy ước bảng 2.1.1, (b) `test:tz` tạm, (c) `Microsoft.AspNetCore.Mvc.Testing`, (d) health check chuyển `GD2-BB-03`, (e) ADR-0023 cho `GD2-BB-05` |
| 2026-12-01 | GD2-BB-07 | Chưa bắt đầu | Review | agent quản lý (áp quyết định) | QD-035; đã review đối kháng và cổng, 511 test xanh ở HEAD `7c97839`; chờ PR gộp, chưa có CI; chuyển thẳng do điều phối giao việc (cùng nhánh/PR với lô A+B, TDO-03) |
| 2026-12-01 | GD2-BB-03 | Đang làm | Review | agent quản lý (áp quyết định) | Đã review đối kháng và cổng; chờ PR gộp, chưa có CI |
| 2026-12-01 | GD2-CI-01 | Đang làm | Review | agent quản lý (áp quyết định) | Đã review đối kháng và cổng; chưa kiểm chứng chạy CI trên GitHub (máy thiếu `gh` CLI, chưa push được) |
| 2026-12-01 | GD2-TK-01 | Đang làm | Review | agent quản lý (áp quyết định) | Cổng trượt trước đó chỉ vì WIP lúc đó; HEAD `7c97839` build image OK |
| 2026-12-01 | GD2-BB-07 | — | — | agent quản lý (áp quyết định) | CH-50 (A): thêm `Export/` vào KTB-CAU-03 và DT-NET-03 (b); test KTB-AT-45 cập nhật (108 test `ArchitectureTests` xanh); tệp `MaLoiQuyenHanGiaTriExporter.cs` chưa chuyển (còn tồn) |
| 2026-12-01 | GD2-BB-07 | — | — | agent quản lý (áp quyết định) | Điều kiện gốc (b) KTB-CAU-03 sửa thành "port/khái niệm cắt ngang không thuộc một tính năng, hoặc được ≥ 2 thư mục tính năng dùng"; ADR-0024 QĐ 2 làm rõ (QD-035) |
| 2026-12-01 | GD2-BB-07 | — | — | agent quản lý (áp quyết định) | CH-51 kết luận: project test Foundation chia thư mục theo tính năng của project được test, không danh sách đóng, chưa chuyển tệp khi < 15 tệp/project (DT-NET-03 (c)) |
| 2026-12-01 | GD2-BB-07 | — | — | agent quản lý (áp quyết định) | CH-52 kết luận: host `Api`/`Bff` để phẳng khi < 25 tệp `.cs`, vượt thì sửa luật trước (`GD4-BFF-01` không còn bị CH-52 chặn) |
| 2026-12-01 | GD2-BB-06 | — | — | agent quản lý (áp quyết định) | CH-53 kết luận: instrument Foundation `baseauth.foundation.<ten_snake>` (DT-KHAC-09) |
| 2026-12-01 | GD2-BB-07 | — | — | agent quản lý (áp quyết định) | Mẫu tìm nghiệm thu sửa ở `lo-trinh.md` và ADR-0024: `git grep -n -i -E "building[- ]?blocks?"` cộng mẫu `Bb` |
| 2026-12-01 | GD2-BB-04 | Đang làm | Đang làm | agent quản lý (áp quyết định) | `GD2-BB-04`, `-05`, `-06`, `GD2-KT-01`, `-02` giữ `Đang làm` (không đổi trạng thái); QD-035 tổng hợp |

## 3. Nhật ký quyết định phát sinh

Mã `QD-<ba chữ số>` tăng dần. Thẩm quyền theo NTLV-RV-06 và `00-nguyen-tac-lam-viec.md` mục 8 (phạm vi, quyết định đã chốt, ngoại lệ bảo mật, ưu tiên → chủ dự án). Chỉ có hiệu lực khi `Đã duyệt`. QD-001 → QD-017 đặt ra khi viết lộ trình (QD-016 không cấp), có hiệu lực khi chủ dự án duyệt `lo-trinh.md`; QD-018 → QD-022 đặt ra khi rà chéo tài liệu, có hiệu lực khi chủ dự án duyệt tài liệu liên quan; QD-023 → QD-029 do quản lý dự án chốt theo ủy quyền của chủ dự án (2026-11-29), có hiệu lực ngay; QD-030 → QD-033 do agent quản lý chốt theo ủy quyền của chủ dự án (2026-11-30), có hiệu lực ngay. Lý do của từng QD: ADR hoặc `lo-trinh.md`. Cột "Trạng thái" chỉ nhận `Đề xuất`, `Đã duyệt`, `Bị thay thế bởi QD-<số>` kèm ghi chú nếu cần.

| Mã | Ngày | Nguồn | Quyết định | Ảnh hưởng | Người quyết định | Trạng thái |
|---|---|---|---|---|---|---|
| QD-001 | 2026-11-28 | `lo-trinh.md` mục 0, 2 | 65 gói mã `GD<n>-<NHÓM>-<số>`; mỗi gói một nhánh `gd<n>/<nhom>-<số>` và một hoặc nhiều PR liên tiếp | `lo-trinh.md`, tài liệu này | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-002 | 2026-11-28 | `lo-trinh.md` CL-08 | Độ phủ dòng ≥ 80% cho `*.Domain`, `*.Application` gói chạm tới; chỉ hạ bằng quyết định chủ dự án duyệt (NTLV-CAM-14) | `GD2-CI-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-003 | 2026-11-28 | `lo-trinh.md` 1.4 | Mức "Mạnh" cho gói chạm xác thực, phiên, token, MFA, mật mã, phân quyền, nhật ký chống sửa đổi, dữ liệu cá nhân, tệp tải lên, BFF, hạ tầng dùng chung, hardening; còn lại "Tiêu chuẩn" | Cột "Mức" mục 2 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-004 | 2026-11-29 | `lo-trinh.md` 1.1 vs NTLV-RV-05 | Mức finding thống nhất Chặn / Nghiêm trọng / Nhỏ (bỏ Chặn / Nên sửa / Góp ý); bước mục 1.3 lộ trình đánh số cố định | `lo-trinh.md` 1.2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-005 | 2026-11-29 | `GD3-DINHDANH-01`, `-03`, `-07` | Thu hồi token/phiên khi khóa, xóa, đặt lại mật khẩu, đặt lại MFA: `-01` đổi security stamp và phát domain event; handler thu hồi refresh token/authorization ở `-03`; thu hồi `PhienDangNhap` ở `-07`; nghiệm thu phía BFF ở `GD4-BFF-01` | `lo-trinh.md` 1.2; `-07` thêm phụ thuộc `-05` | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-006 | 2026-11-29 | `GD3-TOCHUC-01`, `-02` | Điều kiện chặn `XoaDonVi` khi còn hồ sơ người dùng chuyển từ `-01` sang `-02` | `lo-trinh.md` 1.2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-007 | 2026-11-29 | `GD3-PHANQUYEN-03` | Đơn vị bị xóa: phân công vai trò tại đơn vị **không** bị xóa tự động; bộ đánh giá quyền loại đơn vị đã xóa khỏi tập được phép; xóa cache quyền liên quan; khôi phục đơn vị thì phân công có hiệu lực lại | `lo-trinh.md` 1.2 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-008 | 2026-11-28 | `GD3-DINHDANH-01` | Không tự đăng ký tài khoản; quản trị viên không đặt và không thấy mật khẩu người khác — tạo tài khoản và đặt lại mật khẩu đều gửi liên kết dùng một lần tới email | `GD3-DINHDANH-01`, `GD3-KHOITAO-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-009 | 2026-11-28 | `GD3-DINHDANH-03` | Access token mặc định 5 phút; không đưa danh sách quyền vào token, Api đánh giá qua PhanQuyen mỗi request (có cache, xóa khi thay đổi) | `GD3-DINHDANH-03`, `GD3-PHANQUYEN-03`, `GD4-BFF-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình và ADR-0005 |
| QD-010 | 2026-11-28 | `GD3-CAUHINH-02`, `GD3-NHATKY-02` | Nhập Xlsx tối đa 5 MB và 10 000 dòng, ghi toàn bộ hoặc không dòng nào; xuất nhật ký chạy nền khi > 10 000 bản ghi; truy vấn nhật ký tối đa 93 ngày/lần | `GD3-CAUHINH-02`, `GD3-NHATKY-02` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-011 | 2026-11-28 | `GD3-DINHDANH-06`, `-09` | Feature flag `DinhDanh.Passkey` mặc định bật; `DinhDanh.DangNhapLdap` mặc định tắt | `GD3-DINHDANH-06`, `-09`, ma trận cấp độ 3 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-012 | 2026-11-28 | `GD3-KHOITAO-01` | Khởi tạo bằng lệnh dòng lệnh của host Api (không endpoint HTTP); tạo hai tài khoản khác nhau giữ `QuanTriAnNinh` và `QuanTriHeThong`; bắt buộc đổi mật khẩu và đăng ký MFA ở lần đăng nhập đầu; từ chối khi đã có tài khoản quản trị | `GD3-KHOITAO-01`, `GD7-TAILIEU-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-013 | 2026-11-29 | `lo-trinh.md` mục 0 | Mọi thư viện, công cụ, GitHub Action, image cơ sở nêu trong lộ trình phải có trong bảng ADR-0007 hoặc ADR riêng trước khi gói `Đang làm`; công cụ sinh client của `GD2-FE-01` chọn bằng ADR | `lo-trinh.md` 1.2; 1.3.4 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-014 | 2026-11-29 | `lo-trinh.md` mục 2 | Đường găng tính lại theo cột phụ thuộc: thêm `GD2-BB-04`, `GD3-PHANQUYEN-01`, `-02`, `GD3-DINHDANH-05`, `-07`, `GD4-FE-02`, `GD5-CI-01`, nhánh GĐ 6 và toàn bộ GĐ 7 | `lo-trinh.md` 1.2 mục 2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-015 | 2026-11-29 | `lo-trinh.md` 1.4 | Phân loại mức là danh sách đóng khớp tiêu đề `####`: bỏ `GD3-PHANQUYEN-05`, `GD5-SAOLUU-02` (không có gói); đổi phân loại về sau ghi ở mục này | `lo-trinh.md` 1.4 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-016 | — | — | Mã không cấp (không tái sử dụng, TDO-07) | — | — | — |
| QD-017 | 2026-11-29 | `lo-trinh.md` LO-17 | `GD3-DINHDANH-06` nằm trên đường găng vì `GD3-DINHDANH-07` phụ thuộc nó | `lo-trinh.md` mục 2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-018 | 2026-11-29 | CH-20 | Mã HTTP khi thiếu/không khớp `If-Match`: `api.md` API-15 (428/412) mâu thuẫn KTB-LOI-03 cũ (409). Đề xuất `428`/`412` (RFC 6585, RFC 9110 mục 13.1.1) | Chủ dự án (mâu thuẫn rules) | — | Đã kết luận | 428/412, đã áp dụng KTB-LOI-03 (QD-018) |
| QD-019 | 2026-11-29 | `bao-mat.md` BM-PH-02, BM-PH-09 | Bỏ cookie thiết bị; nhận diện `ThietBi` phía máy chủ qua user agent đã chuẩn hóa; tập cookie đóng gồm `bff`, `csrf`, `identity`, `identity-mfa`, `oidc-tuong-quan`, `oidc-nonce` (DT-KHAC-11) | `bao-mat.md`, `dat-ten.md`, `kien-truc-backend.md`, `GD3-DINHDANH-07` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt |
| QD-020 | 2026-11-29 | `bao-mat.md` BM-HDR-01 | Không đặt `X-Frame-Options`; chống nhúng bằng CSP `frame-ancestors`; mọi header bảo mật do `SecurityHeadersMiddleware` (không `UseHsts`) | `bao-mat.md`, `api.md` API-16, `GD2-BB-04` | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt tài liệu |
| QD-021 | 2026-11-29 | ADR-0001 QĐ 4 | Ma trận ASVS L2 lập ở `GD6-ASVS-01` (`docs/tuan-thu/ma-tran-asvs-l2.md`), không phải điều kiện bắt đầu GĐ 2 | ADR-0001, `lo-trinh.md` `GD6-ASVS-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt |
| QD-022 | 2026-11-29 | `api.md` API-06 | `403` CSRF tại BFF: `HeThong.Csrf.KhongHopLe`; `401` tại BFF: `HeThong.Token.KhongHopLe` | `api.md`, `kien-truc-backend.md` KTB-BFF-01, mục 16 dòng 21 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt tài liệu |
| QD-023 | 2026-11-29 | NTLV-CAM-03; `lo-trinh.md` CL-06, `GD2-CI-01` | Ngưỡng audit: chặn mọi mức lỗ hổng (từ `low`) cho toàn cây phụ thuộc kể cả `devDependencies` (`NuGetAuditLevel=low`, `NuGetAuditMode=all`; `npm audit --audit-level=low`, không `--omit=dev`); ngoại lệ chỉ ghi ở sổ NTLV mục 11 (`NTLV-NL-*`), kèm `NuGetAuditSuppress` khi cần; `CL-06`, `GD2-CI-01` chỉ dẫn chiếu NTLV-CAM-03, không lặp lệnh | NTLV-CAM-03, mục 11; `lo-trinh.md` CL-06, `GD2-KHUNG-01`, `GD2-CI-01`; ma trận `CD3-QL-22` | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-024 | 2026-11-29 | `kien-truc-backend.md` mục 16 dòng 20; ADR-0002 QĐ 3; ADR-0004 QĐ 5 | Quyền DB: KHÔNG tách role PostgreSQL theo module (một tiến trình giữ mọi chuỗi kết nối nên lợi ích bảo mật thấp, chi phí vận hành cao); giữ bốn role (sở hữu, migration, ứng dụng, sao lưu — CSDL-26); ranh giới module cưỡng chế bằng tham chiếu project và test kiến trúc, không bằng DB; riêng schema `nhat_ky`: role ứng dụng bị `REVOKE UPDATE, DELETE, TRUNCATE` trên các bảng nhật ký cộng trigger (NK-14) là lớp chống sửa đổi thật; bỏ mọi khẳng định "DB chặn ghi xuyên module" | ADR-0002, ADR-0004, `kien-truc-backend.md` (ADR-BE-01, KTB-GT-02, KTB-DL-06, mục 16), `csdl.md` CSDL-26, `nhat-ky.md` NK-06; 1.3.2 dòng 20 | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-025 | 2026-11-29 | CH-24, CH-25; ADR-0013, ADR-0007 QĐ 5 | Kho đối tượng: SeaweedFS (`Apache-2.0`) qua API S3, mã chỉ dùng client S3 chuẩn `AWSSDK.S3` để ĐVTK thay được bằng kho S3 khác; cấm MinIO (`AGPL-3.0`, ngừng phát hành bản cộng đồng); sao lưu kho đối tượng bằng công cụ tương thích S3 (ví dụ `rclone`, `MIT`) thay `mc mirror`; tên service/tài nguyên `kho-doi-tuong`; Testcontainers dùng image SeaweedFS. Cache: Valkey (`BSD-3-Clause`) thay Redis server (Redis 8 không còn giấy phép BSD); client `StackExchange.Redis` + HybridCache giữ nguyên; tên service `valkey`. ADR-0013 chuyển `Đã chấp nhận` | ADR-0007, 0013, 0018, 0019; `thu-vien.md`; `dat-ten.md` DT-KHAC-06, DT-TK-01; `kien-truc-backend.md`; `csdl.md` CSDL-28; `lo-trinh.md` LO-13, `GD2-KHUNG-02`, `GD2-TK-01`, `GD5-SAOLUU-01` | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-026 | 2026-11-29 | CH-21; ADR-0014 | Thư viện giao diện: Angular Material + `@angular/cdk` + Tailwind CSS v4; cấm `primeng`, `@primeuix/*`, `@primeng/*` (npm `primeng` 19–22 license `SEE LICENSE IN LICENSE.md` = PrimeUI License, không phải MIT; đã xác minh). ADR-0014 chuyển `Đã chấp nhận` | ADR-0014, ADR-0007 QĐ 6, `kien-truc-frontend.md`, `thu-vien.md` 4.2/6.1, `lo-trinh.md` `GD2-FE-01` | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-027 | 2026-11-29 | NTLV mục 0 dòng 19; ADR-0007 QĐ 1 | Image cơ sở Docker là tầng giấy phép riêng (không theo tập D): chỉ image chính thức của Microsoft (`mcr.microsoft.com/dotnet/*` chiseled), image Node/nginx chính thức hoặc distroless/chiseled từ nhà phân phối uy tín; quét Trivy bắt buộc; không xét giấy phép từng gói hệ điều hành | ADR-0007 (QĐ 1, thêm QĐ 9), NTLV mục 0 và CAM-12 (nhóm 3), `thu-vien.md` TV-QT-02, `lo-trinh.md` CL-07, `GD2-TK-01` | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-028 | 2026-11-29 | CH-29; ma trận `CD3-UD-09`, `CD3-PM-10` | Giới hạn địa chỉ mạng quản trị: BASE LÀM. Tham số danh sách dải IP/CIDR được phép truy cập chức năng quản trị (`PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri`; mặc định trống = tắt; cảnh báo khi production để trống); kiểm ở Api theo permission nhóm quản trị và ở BFF; ghi nhật ký an ninh khi chặn; thuật ngữ `DanhSachDiaChiQuanTri` / `danh_sach_dia_chi_quan_tri` ("địa chỉ mạng quản trị") | `bao-mat.md` BM-TQ-06, từ điển 3.3, `nhat-ky.md`, ma trận 5.5/5.7, `lo-trinh.md` `GD3-PHANQUYEN-03`, `GD4-BFF-01`, `GD4-FE-09`, `GD5-E2E-02` | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-029 | 2026-11-29 | CH-30, 38 → 46, 48; ma trận mục 2.5 | Nguyên tắc: yêu cầu nào cưỡng chế được trong ứng dụng thì BASE LÀM; yêu cầu hạ tầng/quản lý thì ĐVTK làm, base cung cấp tài liệu hướng dẫn. Áp dụng: CH-41 (khóa tài khoản không hoạt động 45 ngày, tham số hóa) → `GD3-DINHDANH-01/-04/-07`; CH-42 (xuất danh sách rà soát tài khoản + quyền) → `GD3-PHANQUYEN-03`, `GD4-FE-06`; CH-30 (sao lưu: script + tài liệu + màn hình chỉ-xem nếu khả thi; quy trình do ĐVTK) → `GD5-SAOLUU-01`; CH-39 (`MucDo` kiểm toán suy ra từ `ket_qua`, không thêm cột) → `GD3-NHATKY-02`; CH-40 (port ký số) → `GD2-BB-05`; CH-45 (lệnh khẩn cấp) → `GD3-KHOITAO-01`; CH-46 (tham số bắt buộc MFA) → `GD3-DINHDANH-04`; CH-48 (`SECURITY.md`) → `GD2-CI-01`; CH-38, 43, 44 → ĐVTK làm, tài liệu ở `GD7-TAILIEU-01`. Còn mở: CH-28, 31 → 37, 47 (không thuộc phạm vi ủy quyền này) | Ma trận cấp độ 3 (mục 2.5, các dòng `CD3-TC-21`, `-19`, `-18`, `-22`, `-53`, `-43`, `CD3-UD-12/13/17`, `CD3-PM-13/21/22/23`), `lo-trinh.md` LO-16 và các gói nêu trên | Quản lý dự án theo ủy quyền của chủ dự án | Đã duyệt |
| QD-030 | 2026-11-30 | `GD2-BB-01`; `kien-truc-backend.md` KTB-LOI-01, mục 16 dòng 3; `00-nguyen-tac-lam-viec.md` CAM-03, mục 11 | Kiểu lỗi miền của `Foundation.Domain` đặt tên `LoiMien` thay `Error` vì analyzer CA1716 (mức lỗi, không có dòng sổ ngoại lệ NTLV-NL) chặn tên `Error` ở kiểu public. Đã chọn (A): giữ `LoiMien` (không thêm ngoại lệ CA1716, không nới analyzer), sửa mọi tham chiếu kiểu lỗi `Error` trong `rules/` + `lo-trinh.md` thành `LoiMien`; lớp tĩnh tập lỗi `<KhaiNiem>Errors` giữ nguyên (CA1716 không chặn; mã thực tế `RequestErrors`); từ điển `Mien` bỏ chữ "tạm". Phương án (B) không chọn | `GD2-BB-02`, `GD2-BB-04`, mọi `<KhaiNiem>Errors`, KTB-AT-39 | Agent quản lý theo ủy quyền của chủ dự án (2026-11-30) | Đã duyệt |
| QD-031 | 2026-11-30 | `GD2-BB-02`; `kien-truc-backend.md` KTB-BB-01, KTB-GT-08, KTB-OB-05, mục 16 dòng 6, 7, 16, 17; ADR-0008, ADR-0009 | Quyết định kỹ thuật khi cài `Foundation.Application`: (1) interface handler integration event tên `IIntegrationEventConsumer<in TEvent>` (phương thức `Handle`) vì CA1711 (mức lỗi) chặn hậu tố `EventHandler`; lớp triển khai vẫn `<TenEvent>Handler` (mục 16 dòng 4); (2) ba port: `IQuyenHanProvider.LayDanhSachMaQuyenHanAsync(chuTheId, loaiChuThe)`, `IPhamViDuLieuProvider.LayPhamViDonViAsync(maQuyenHan)` trả `PhamViDonVi` (chủ thể lấy từ `IChuTheHienTai` của scope để cờ `LaXuLyHeThong` áp dụng đúng KTB-GT-04), `ISuKienAnNinhService.TaoAsync(SuKienAnNinh)` với `LoaiSuKien` là chuỗi tên thành viên (xem CH-49); abstraction outbox `IOutboxService.Gui<TEvent>`; `IModule`: `Ten`, `TenSchema`, `KieuQuyenHan`; `IChuTheHienTai`: `ChuTheId`, `LoaiChuThe`, `NguoiDungId`, `LaXuLyHeThong`, `CoQuyenHan`; (3) bộ sinh mã Mediator đọc `PipelineBehaviors` lúc biên dịch nên thứ tự (ghi log ngoài cùng, validation bên trong) là mảng literal ở `Program.cs` của Api, có test kiến trúc đọc nguồn; (4) validation → `HeThong.Request.KhongHopLe`: mã lỗi trường lấy nguyên `ErrorCode`, vị trí `pointer` mặc định, `parameter` khi validator gắn `WithState(LoaiViTriLoi.ThamSo)`; (5) khai báo mặc định Mapperly (ADR-0009 QĐ 2) thêm tự động vào mọi project `*.Modules.*.Application` qua `Directory.Build.targets`, `RMG012`/`RMG020` = error trong `.editorconfig`; (6) `Microsoft.Extensions.Caching.Hybrid` giữ làm gói được phép (cung cấp ILogger/DI abstractions bắc cầu), chưa dùng `HybridCache` trực tiếp ở gói này | `GD2-BB-03`, `-04`, `-05`, `GD3-*` | Agent viết GD2-BB-02 (đề xuất); duyệt cả 6 điểm: agent quản lý theo ủy quyền của chủ dự án (2026-11-30) | Đã duyệt |
| QD-032 | 2026-11-30 | Lô A `GD2-*`; `tien-do.md` TDO, 2.1.1; `kien-truc-frontend.md` KTF-I18N-05; `thu-vien.md`; `lo-trinh.md` `GD2-BB-03`, `GD2-BB-05` | Quyết định quản lý: (a) bảng `2.1.1` tách cột trạng thái được chấp nhận làm quy ước, sửa TDO-02 và câu hướng dẫn mục 2; (b) `test:tz` chạy toàn bộ test ba múi giờ tạm chấp nhận đến khi có `core/thoi-diem` (`GD4-FE-01`), khi đó làm đúng KTF-I18N-05; (c) `Microsoft.AspNetCore.Mvc.Testing` được dùng (danh sách duyệt mục test), cột xác minh ở `thu-vien.md` cập nhật theo nuspec 10.0.13 đã tra; (d) health check PostgreSQL/Valkey cho `/health/ready` chuyển vào `GD2-BB-03` (thêm vào phạm vi); (e) `GD2-BB-05` cần ADR-0023 quản lý/xoay vòng khóa (đang viết song song) | `tien-do.md`, `kien-truc-frontend.md`, `thu-vien.md`, `lo-trinh.md` `GD2-BB-03`, `GD2-BB-05`, `GD2-KT-02`, `GD4-FE-01` | Agent quản lý theo ủy quyền của chủ dự án (2026-11-30) | Đã duyệt |
| QD-033 | 2026-11-30 | ADR-0022; `GD2-FE-01` | ADR-0022 (`openapi-typescript`, chỉ sinh kiểu, `ApiService` viết tay) `Đã chấp nhận`; việc cài lại công cụ và script sinh `api.generated.ts` chuyển sang gói frontend đầu tiên của GĐ 4 (`GD4-FE-01` mục 9), `GD2-FE-01` không còn mục này | ADR-0022, `adr/README.md`, `thu-vien.md`, `lo-trinh.md` `GD2-FE-01`, `GD4-FE-01` | Agent quản lý theo ủy quyền của chủ dự án (2026-11-30) | Đã duyệt |
| QD-034 | 2026-12-01 | Chủ dự án (truyền qua agent quản lý); ADR-0024; `GD2-BB-07` | (1) Đổi tên tầng nền dùng chung `BaseAuth.BuildingBlocks.<Tang>` → `BaseAuth.Foundation.<Tang>`, thư mục `src/backend/Foundation/`, khóa cấu hình `Foundation:`, scope commit `foundation`, `AddFoundation`/`UseFoundation`; giữ mã `KTB-BB-*`, `GD2-BB-*`. Lý do: tên cũ dễ hiểu sai ("block" gợi chặn/cản), không nói vai trò nền. (2) Mỗi project Foundation (trừ `Contracts`) chia thư mục con theo tính năng kỹ thuật, một cấp, danh sách đóng từng project (KTB-CAU-03, DT-NET-03 (b)); module giữ KTB-CAU-02. Lý do: DT-NET-03 viết cho module có slice, áp vào Foundation tạo thư mục phẳng 41–62 tệp. (3) `MapperlyMacDinh.cs` vào `Foundation.Application/Mapping/`; `Masking` ghi ở `Foundation.Application` (khớp mã hiện có). (4) Sửa luật đi kèm khi rà "đúng cho module, sai cho Foundation/host": DT-NET-06 kiểm chứng chỉ áp `*.Modules.*.Application`; đường dẫn CODEOWNERS trong `git-ci.md`; thêm NTLV-RV-10. Điểm chưa chắc: CH-50 → CH-53. (5) Thêm gói `GD2-BB-07` (mức Mạnh, MM-7) | `kien-truc-backend.md` 1.5, `dat-ten.md` 2.2, `tu-dien-thuat-ngu.md` 2.2, `00-nguyen-tac-lam-viec.md` 1.5, `git-ci.md` 1.2, mọi tệp `docs/` nhắc tên cũ, `CLAUDE.md`, `lo-trinh.md`; mã nguồn, CI, commitlint, CODEOWNERS ở `GD2-BB-07` | Chủ dự án | Đã duyệt |
| QD-035 | 2026-12-01 | Chủ dự án (ủy quyền agent quản lý); CH-50 → CH-53; `GD2-BB-07`; ADR-0024 | (1) CH-50 (A): thêm `Export/` vào KTB-CAU-03 và DT-NET-03 (b) cho `MaLoiQuyenHanGiaTriExporter`. (2) Điều kiện gốc (b) KTB-CAU-03 mâu thuẫn ví dụ `IModule`, `CacheKey`, `INguCanhYeuCau`, `LenhDangChay`, `HanhDongChuan` (mỗi kiểu có thể chỉ một thư mục dùng): sửa thành "kiểu là port/khái niệm cắt ngang không thuộc một tính năng, hoặc được ≥ 2 thư mục tính năng dùng"; ADR-0024 QĐ 2 làm rõ tương ứng. (3) CH-51: test Foundation chia thư mục theo tính năng của project được test, không danh sách đóng, cấm `Common`/`Helpers`/`Utils`/`Services`, chưa chuyển tệp hiện có khi < 15 tệp/project (DT-NET-03 (c)). (4) CH-52: host để phẳng khi < 25 tệp `.cs`, vượt thì sửa luật trước. (5) CH-53: instrument Foundation theo DT-KHAC-09 với module = `foundation`. (6) Mẫu tìm nghiệm thu `GD2-BB-07` và ADR-0024: `git grep -n -i -E "building[- ]?blocks?"` cộng mẫu `Bb` (`git grep -n -E "Bb[A-Z_]"`; không dùng `BB` hoa vì cột BB của GCI-CI-02 là từ hợp lệ). (7) `GD2-BB-07` → `Review`; `GD2-BB-03`, `GD2-CI-01`, `GD2-TK-01` → `Review`; `GD2-BB-04`, `-05`, `-06`, `GD2-KT-01`, `-02` giữ `Đang làm`. (8) Còn tồn: `MaLoiQuyenHanGiaTriExporter.cs` vẫn ở gốc `Foundation.Infrastructure`, chưa chuyển vào `Export/` (cần đổi namespace, `using` ở `Program.cs` host Api và test; ngoài phạm vi commit tài liệu) | `kien-truc-backend.md` 1.6 (KTB-CAU-03, mục 16 dòng 10), `dat-ten.md` 2.3 (DT-NET-03 (b)(c), DT-KHAC-09), ADR-0024, `lo-trinh.md` 1.7, `CauTrucFoundationTests` (KTB-AT-45) | Chủ dự án (ủy quyền) | Đã duyệt |

## 4. Câu hỏi mở

Mỗi câu theo NTLV-KK-04. "Người quyết" = chủ dự án với quyết định đã chốt, phạm vi, ngoại lệ bảo mật, thuật ngữ từ điển; agent quản lý với câu hỏi kỹ thuật thuần trong phạm vi rules. Thuật ngữ mới đi theo từ điển mục 6 sau khi có kết luận. `Đã kết luận`: CH-20, CH-21, CH-24, CH-25, CH-29, CH-30, CH-38 → CH-46, CH-48 (ngày 2026-11-29, QD-025 → QD-029); CH-50 → CH-53 (2026-12-01, QD-035); CH-26 không cấp; còn lại hiện `Mở`, "Kết luận" `—` (CH-01 → 19, 22, 23, 27, 28, 31 → 37, 47, 54 → 62). CH-28 → CH-48 là câu hỏi của `tuan-thu/ma-tran-cap-do-3.md` (mã cũ CH-MT3-01 → 21). Câu hỏi nêu đề xuất; tra cứu văn bản gốc/giấy phép phải làm khi trả lời (NTLV-KK-02).

| Mã | Câu hỏi; phương án; đề xuất | Người quyết | Gói bị chặn | Trạng thái | Kết luận |
|---|---|---|---|---|---|
| CH-01 | Có dùng SonarAnalyzer.CSharp (giấy phép ngoài MIT/Apache/BSD; xác minh bản cụ thể trên nuget.org) không? (A) ngoại lệ build-only ghi ADR-0007; (B) không dùng: `S3717` → `T:System.NotImplementedException` trong `BannedSymbols.txt`, `S1135`/`S1134` → test quét mã nguồn mở rộng cho `src/`, `S108`/`S2486` → rule Roslynator/Meziantou tương đương hoặc test Roslyn ở `BaseAuth.ArchitectureTests`. Đề xuất (B) | Chủ dự án | `GD2-KHUNG-01` | Đã kết luận | (B) không dùng SonarAnalyzer.CSharp; ba rule Sonar thay bằng `BannedSymbols.txt`, test quét mã nguồn, Roslynator/Meziantou hoặc test Roslyn (ADR-0007 QĐ 8). Chủ dự án ủy quyền agent quản lý, 2026-11-30 |
| CH-02 | Hồ sơ người dùng tạo bằng cơ chế nào khi quản trị viên tạo tài khoản (KTB-GT-01 → 08, DT-TRON-05)? (A) `TaoTaiKhoan` nhận `HoTen`, `DonViCongTacId` (kiểm tra qua `IToChucApi`), phát `TaiKhoanDaTaoIntegrationEvent`, ToChuc tạo hồ sơ qua outbox; (B) frontend gọi tuần tự hai API (thêm permission `ToChuc.HoSoNguoiDung.Tao`); (C) ToChuc tạo "người dùng", DinhDanh tạo tài khoản khi nhận sự kiện. Đề xuất (A) | Chủ dự án | `GD3-TOCHUC-02`, `GD3-DINHDANH-01`, `GD4-FE-07` | Mở | — |
| CH-03 | Xem đầy đủ dữ liệu cá nhân (`ToChuc.HoSoNguoiDung.XemDayDu`, `DinhDanh.TaiKhoan.XemDayDu`, ghi sự kiện `XemDayDuDuLieuCaNhan`) là endpoint riêng hay tham số? (A) endpoint riêng (đúng DT-QH-04), cần đoạn URL và tên slice mới; (B) tham số trên `GET .../{id}` — trái DT-QH-04. Đề xuất (A) | Agent quản lý (tên mới: chủ dự án) | `GD3-TOCHUC-02`, `GD3-DINHDANH-01` | Mở | — |
| CH-04 | Base có cung cấp quy trình yêu cầu của chủ thể dữ liệu cá nhân (Luật BVDLCN 2025, NĐ 13/2023/NĐ-CP) không? (A) thêm gói `GD3-TOCHUC-04` (tự phục vụ, hàng đợi, hạn xử lý, nhật ký); (B) không, ma trận cấp độ 3 ghi là trách nhiệm đơn vị triển khai. Đề xuất (A), cần chủ dự án xác nhận mở rộng phạm vi; chọn (A) thì thêm gói vào lộ trình và mục 2.2 | Chủ dự án | Không chặn | Mở | — |
| CH-05 | Nhật ký quá thời hạn giữ lại xử lý thế nào? (A) không xóa, tài liệu vận hành hướng dẫn phân vùng theo tháng và lưu trữ ngoài; (B) tác vụ nền xuất phân đoạn ra tệp ký/băm qua TepTin, ghi mốc neo băm, xóa bằng role riêng; (C) phân vùng theo tháng, tách phân vùng bằng role migration. Đề xuất (A) nếu ma trận cấp độ 3 chỉ quy định tối thiểu, (B) nếu yêu cầu chủ động lưu trữ/hủy, quyết định sau khi ma trận cấp độ 3 có tệp; chọn (B)/(C) thì thêm gói vào GĐ 3 | Chủ dự án | Không chặn | Mở | — |
| CH-06 | Cơ chế kiểm quyền tải tệp theo đối tượng sở hữu (chống IDOR)? (A) port mới ở Foundation, module sở hữu đăng ký bộ kiểm theo `LoaiDoiTuong` (cần ADR); (B) tải xuống qua endpoint module sở hữu, `TaiXuongTep` của TepTin chỉ cho tệp không gắn đối tượng; (C) URL ký trước thời hạn ngắn. Đề xuất (B), đổi hình dạng API `GD3-TEPTIN-01` | Chủ dự án (đổi kiến trúc) | `GD3-TEPTIN-01` | Mở | — |
| CH-07 | Tên slice, đoạn URL, thuật ngữ cho bước yêu cầu gửi mã/liên kết xác nhận email/số điện thoại? (A) khái niệm mã xác nhận + slice `Gui<KhaiNiem>CuaToi` dưới `cua-toi/email`, `cua-toi/so-dien-thoai`; (B) gộp vào `XacNhan…` có tham số bước. Đề xuất (A) | Chủ dự án (thuật ngữ) | `GD3-DINHDANH-01` | Mở | — |
| CH-08 | Thêm quy tắc "tài nguyên đơn" (không `{id}`, `PUT` vẫn bắt buộc `If-Match`, không `POST`/`DELETE`) vào `dat-ten.md`/`api.md` cho `ChinhSachMatKhau` (`/api/v1/dinh-danh/chinh-sach-mat-khau`)? (A) thêm kèm test DT-API; (B) giữ `{id}` cố định do seed. Đề xuất (A) | Chủ dự án (quy tắc API) | `GD3-DINHDANH-02` | Mở | — |
| CH-09 | Đường dẫn, tên slice, cách đánh dấu endpoint công khai (KTB-HOST-03) cho luồng ẩn danh/một phần (quên mật khẩu, đặt mật khẩu lần đầu, đăng nhập mật khẩu/MFA, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc; DT-API-10 chỉ định nghĩa `cua-toi` cho chủ thể đã xác thực)? (A) API JSON dưới `/api/v1/dinh-danh/…` qua BFF, danh sách công khai ở lớp hằng DinhDanh; (B) trang do máy chủ định danh render, endpoint theo DT-API-07. Đề xuất theo ADR-0005, sau đó đưa tên vào từ điển | Chủ dự án (thuật ngữ, API) | `GD3-DINHDANH-02`, `-04`, `GD4-FE-04` | Mở | — |
| CH-10 | Tài khoản dịch vụ xác thực bằng API key, client credentials, hay cả hai? (A) chỉ API key, tắt grant client credentials; (B) chỉ client credentials; (C) cả hai. Đề xuất (A): API key có hạn dùng bắt buộc, lưu băm; chuyển (B) chỉ qua ADR | Chủ dự án | `GD3-DINHDANH-03` | Mở | — |
| CH-11 | Đăng ký TOTP: một slice hay hai? (A) hai slice `DangKyTotpCuaToi` (sinh khóa, chờ xác nhận) và slice `XacNhan` (mở rộng định nghĩa `XacNhan` cho yếu tố xác thực); (B) một slice tham số bước. Đề xuất (A) | Chủ dự án (thuật ngữ) | `GD3-DINHDANH-05` | Mở | — |
| CH-12 | Mã mẫu thông báo (DT-KHAC-04) và thuật ngữ "đăng nhập từ thiết bị mới"; có thêm `LoaiSuKien` riêng? (A) thêm mã mẫu và thuật ngữ, không thêm `LoaiSuKien` (ghi cờ thiết bị mới vào `DangNhapThanhCong`); (B) thêm `LoaiSuKien` riêng. Đề xuất (A). `GD3-THONGBAO-01` thêm một mẫu seed khi có kết luận | Chủ dự án (thuật ngữ) | `GD3-DINHDANH-07` | Mở | — |
| CH-13 | Mã tham số (DT-KHAC-02) và mặc định cho thời gian tồn tại tối đa của phiên, số phiên đồng thời tối đa/tài khoản? Đề xuất: tên theo mẫu `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`; mặc định theo ma trận cấp độ 3 hoặc chủ dự án đặt | Chủ dự án (thuật ngữ, mặc định) | `GD3-DINHDANH-07` | Mở | — |
| CH-14 | Tài khoản dịch vụ dùng `Khoa`/`MoKhoa` hay `KichHoat`/`HuyKichHoat`? Đề xuất `Khoa`/`MoKhoa` (permission `DinhDanh.TaiKhoanDichVu.Khoa`, `DinhDanh.TaiKhoanDichVu.MoKhoa`) | Chủ dự án (thuật ngữ) | `GD3-DINHDANH-08` | Mở | — |
| CH-15 | Tạo API key: `POST /api/v1/dinh-danh/tai-khoan-dich-vu/{taiKhoanDichVuId}/api-key` hay `POST /api/v1/dinh-danh/api-key` kèm `taiKhoanDichVuId` trong thân? Đề xuất tài nguyên con, slice `TaoApiKey`, đúng DT-API-01/02 | Agent quản lý | `GD3-DINHDANH-08` | Mở | — |
| CH-16 | Header truyền API key (DT-API-06, API-16): (A) `Authorization: ApiKey <giá trị>` — dùng sẵn bộ lọc log của `GD2-BB-06`; (B) header riêng (`X-Api-Key`) — phải thêm vào lọc log và CORS. Đề xuất (A) | Chủ dự án (quy tắc API) | `GD3-DINHDANH-08` | Mở | — |
| CH-17 | Repo `huydev-vn/base_auth` công khai hay riêng tư, có dùng CodeQL không (xác minh điều khoản hiện hành; repo riêng tư cần GitHub Advanced Security trả phí)? (A) công khai + CodeQL; (B) riêng tư + GHAS; (C) không CodeQL, SAST bằng analyzer .NET + ESLint + một công cụ SAST mở chọn qua ADR bộ quét. Đề xuất: chọn theo tình trạng repo, không đủ (A)/(B) thì (C) | Chủ dự án | `GD6-QUET-01` (phần SAST) | Mở | — |
| CH-18 | Phân phối core/layout/shared/feature frontend của 8 module hệ thống cho dự án sau? (A) thư viện Angular npm (ng-packagr) phát hành GitHub Packages, có phiên bản; (B) template sao chép mã, không đường nâng cấp; (C) git subtree/submodule. Đề xuất (A), cần ADR; nếu (A), `GD2-FE-01` tách thư viện từ đầu nên cần trả lời trước GĐ 2 | Chủ dự án | `GD7-GOI-01`, `GD7-TEMPLATE-01` | Mở | — |
| CH-19 | Module nghiệp vụ mẫu là nghiệp vụ gì (tên module, thuật ngữ ghi ở `tu-dien-thuat-ngu-du-an.md` của dự án thử)? Đề xuất nghiệp vụ hành chính có đơn vị sở hữu, tệp đính kèm, trạng thái (ví dụ quản lý văn bản đến) | Chủ dự án | `GD7-MODULEMAU-01`, `GD7-TAILIEU-01` | Mở | — |
| CH-20 | Mã HTTP khi thiếu/không khớp `If-Match`: `api.md` API-15 (428/412) mâu thuẫn `kien-truc-backend.md` KTB-LOI-03 (409). Đề xuất `428`/`412` (RFC 6585, RFC 9110 mục 13.1.1), sửa KTB-LOI-03: lỗi concurrency ánh xạ `412`/`428`, `409` giữ cho xung đột nghiệp vụ | Chủ dự án (mâu thuẫn rules) | `GD2-BB-04` và mọi gói sau | Mở | — |
| CH-21 | Giữ PrimeNG (quyết định đã chốt) hay duyệt ADR-0014 (Angular Material + CDK + Tailwind v4)? Quyết định theo bảng 7 tiêu chí của ADR-0014; agent quản lý không tự chọn (NTLV-GP-03 mục 6) | Chủ dự án | — (không còn chặn) | Đã kết luận | Duyệt ADR-0014 (Angular Material + `@angular/cdk` + Tailwind CSS v4); cấm `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui` (npm `primeng` 19–22 khai báo `SEE LICENSE IN LICENSE.md` = PrimeUI License, đã xác minh). QD-026, 2026-11-29 |
| CH-22 | Token trong liên kết bí mật (đặt lại/đặt lần đầu mật khẩu, xác nhận email) đi từ DinhDanh tới email thế nào để không ở bản rõ trong outbox, `ThongDiep`, log? (A) event mang token, ThongBao mã hóa bằng `FieldEncryption` — token vẫn rõ trong outbox; (B) event không mang token, ThongBao gọi contract DinhDanh phát hành token khi gửi (DinhDanh chỉ lưu băm), lưu bản đã che liên kết, gửi lại thì phát token mới và token cũ mất hiệu lực; (C) DinhDanh tự gửi email — trùng kênh. Đề xuất (B) | Chủ dự án (cơ chế bảo mật) | `GD3-THONGBAO-01`, `GD3-DINHDANH-01` | Mở | — |
| CH-23 | Máy chủ LDAP cho integration test (Testcontainers): (A) ngoại lệ giấy phép OpenLDAP Public License, chỉ trong test, ghi ADR-0007; (B) máy chủ giấy phép MIT/Apache/BSD hỗ trợ LDAPS, bind, filter RFC 4515 (xác minh trước). Đề xuất (B) nếu có ứng viên đạt cả ba, không thì (A) | Chủ dự án (giấy phép) | `GD3-DINHDANH-09` (tùy chọn) | Mở | — |
| CH-24 | Tên tài nguyên kho đối tượng S3 (AppHost, service compose, bucket) khi bỏ `minio` theo ADR-0013 QĐ 3 (đề xuất SeaweedFS)? (A) tên theo khái niệm `kho-doi-tuong` (đúng LO-13), thêm vào DT-KHAC-06; (B) tên sản phẩm (`seaweedfs`). Đề xuất (A) | Chủ dự án (thuật ngữ) | — (không còn chặn) | Đã kết luận | (A) tên `kho-doi-tuong` cho service compose và tài nguyên Aspire; thêm vào DT-KHAC-06, DT-TK-01; cấm tên chứa `minio`, `seaweedfs`. QD-025, 2026-11-29 |
| CH-25 | Máy chủ vai trò `redis` (ADR-0007 QĐ 5): (A) Valkey; (B) Redis có giấy phép đạt (xác minh phiên bản trên nguồn gốc); (C) khác qua ADR. Đề xuất (A), xác minh giấy phép và tương thích client `StackExchange.Redis` khi trả lời | Chủ dự án (giấy phép) | — (không còn chặn) | Đã kết luận | (A) Valkey (`BSD-3-Clause`), service `valkey`; client `StackExchange.Redis` + HybridCache giữ nguyên; cấm Redis server. QD-025, 2026-11-29 |
| CH-26 | Không cấp (mã bỏ trống, không tái sử dụng, TDO-07) | — | — | Không cấp | — |
| CH-27 | Vị trí tên header `Idempotency-Replayed`: (A) thêm vào `HttpHeaderNames` và test DT-API-06 (đúng API-16); (B) hằng riêng trong `Foundation.Api`. Đề xuất (A) | Agent quản lý (tên mới: chủ dự án) | `GD2-BB-04` | Đã kết luận | (A) `Idempotency-Replayed` khai trong `HttpHeaderNames` (API-16), kèm test DT-API-06; mã ở `GD2-BB-04`. Agent quản lý, 2026-11-30 |
| CH-28 | Căn cứ pháp lý chính thức. Đã chốt NĐ 85/2016 + TT12 + TCVN 11930; NĐ 331/2026, TCVN 14423:2026 (thay thế TCVN 11930 theo nguồn không chính thức) chưa xác minh (N9, N13; mục 3.2). PA: (A) giữ bộ đã chốt, ma trận C tham khảo; (B) chuyển sang NĐ 331/2026 + TCVN 14423:2026, ma trận A tham khảo cho hệ thống chuyển tiếp; (C) giữ cả hai, base đạt đồng thời A và C. ĐX: (C) tới khi xác minh (chi phí thêm ở CH-41, 15, 17, 19, 21), rồi về (A) hoặc (B). CTL: dòng `CD3-TC-*` chưa có gói việc chưa lập kế hoạch; không chặn GD2. | Chủ dự án | Không chặn | Mở | — |
| CH-29 | Giới hạn địa chỉ mạng quản trị. (`CD3-UD-09`; 11930 7.2.3.2 c, QĐ742 PL 2.2; chưa có gói việc, chưa có thuật ngữ). Phạm vi: (A) theo chủ thể — mọi request (kể cả đăng nhập) của chủ thể có phân công `LaVaiTroHeThong = true` còn hiệu lực chỉ chấp nhận khi `DiaChiIp` thuộc danh sách; (B) theo quyền hạn — chỉ permission code đánh dấu "quản trị". Lưu trữ: (1) tham số hệ thống `VanBan` chứa CIDR; (2) thực thể riêng (mỗi dải một bản ghi có mô tả, hiệu lực). ĐX: (A) + (2), quản lý thuộc `QuanTriAnNinh`; tên, permission code, gói việc (GD3, DinhDanh) do chủ từ điển đặt. CTL: `CD3-UD-09`, `CD3-PM-10`, `DV-02` không đáp ứng — thiếu yêu cầu bắt buộc cấp độ 3. | Chủ dự án | Không chặn | Đã kết luận | Base làm: tham số `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` (danh sách CIDR; mặc định rỗng = tắt, cảnh báo ở production khi trống), kiểm ở Api theo permission nhóm quản trị và ở BFF, ghi nhật ký an ninh khi chặn; gói `GD3-PHANQUYEN-03`, `GD4-BFF-01`, `GD4-FE-09`; thuật ngữ `DanhSachDiaChiQuanTri`. QD-028, 2026-11-29 |
| CH-30 | Giao diện chính sách sao lưu trong ứng dụng. (`CD3-PM-23`; QĐ742 PL 6.1). PA: (A) Api sao lưu bằng tác vụ nền (phải gọi `pg_dump`, trái cấm tạo tiến trình ở `CD3-UD-20`; giữ credential sao lưu, mở rộng bề mặt tấn công); (B) không giao diện, chính sách ở cấu hình triển khai, ghi điểm chưa đáp ứng, ĐVTK chứng minh bằng phần mềm sao lưu; (C) giao diện chính sách (lịch cron, loại dữ liệu theo năm thành phần CSDL-28, số bản giữ, đích) lưu DB; container sao lưu riêng (không phải Api, role chỉ đọc) đọc chính sách, chạy script `GD5-SAOLUU-01`, ghi kết quả từng lần; đổi chính sách ghi nhật ký kiểm toán. ĐX: (C); cần thuật ngữ, permission code, màn hình, mở rộng `GD5-SAOLUU-01` hoặc thêm gói GD5. CTL: `CD3-PM-23` không đáp ứng. | Chủ dự án | Không chặn | Đã kết luận | Base cung cấp script + tài liệu + màn hình chỉ-xem trạng thái/cấu hình sao lưu nếu khả thi (`GD5-SAOLUU-01` mục 5); chính sách, lịch, quy trình do ĐVTK; không có giao diện sửa chính sách trong ứng dụng, Api không chạy `pg_dump`. QD-029, 2026-11-29 |
| CH-31 | Thuật ngữ quy tắc loại ký tự mật khẩu. Từ điển chỉ có "độ phức tạp" chung. PA: (A) một cờ "bắt buộc đủ bốn loại"; (B) bốn cờ. ĐX: (A) (nguồn chỉ yêu cầu "quy tắc về loại ký tự"); tên do chủ từ điển đặt. CTL: `GD3-DINHDANH-02` thiếu thuộc tính bắt buộc. | Chủ dự án | `GD3-DINHDANH-02` | Mở | — |
| CH-32 | Chu kỳ đổi mật khẩu cho quản trị; hai tham số thời hạn. Một bản ghi chính sách, mặc định 60 theo mức quản trị nên người dùng thường cũng đổi mỗi 60 ngày; "thời gian yêu cầu đổi" và "thời gian hợp lệ" hiểu là một (**CẦN XÁC MINH**). PA: (A) một chu kỳ, 60; (B) thêm chu kỳ riêng cho quản trị (60, ngưỡng 1–60), chu kỳ chung ngưỡng tới 365 (mặc định 90); (C) (B) + tham số nhắc đổi trước hạn (ThongBao). ĐX: (C) nếu tổ chức đánh giá yêu cầu hai tham số, ngược lại (B). CTL: không chặn; `GD3-DINHDANH-02` dùng (A). | Chủ dự án | Không chặn | Mở | — |
| CH-33 | Tạm khóa tối thiểu 12 giờ. 14423 5.5.2.2 a (nhóm thiết bị di động); base 30 phút, ngưỡng 15–1 440. PA: (A) giữ (giảm rủi ro khóa tài khoản người khác); (B) ngưỡng dưới 720 phút. ĐX: (A) tới khi xác minh; nếu áp dụng thì (B) kèm rate limit theo IP. Không chặn. | Chủ dự án | Không chặn | Mở | — |
| CH-34 | Mẫu thông báo tạm khóa. (QĐ742 PL 1.4 b). Từ điển có `DinhDanh.TaiKhoanDaBiKhoa` (khóa thủ công). PA: (A) mẫu riêng (thời điểm hết tạm khóa, hướng dẫn đặt lại mật khẩu nếu không phải chính mình); (B) dùng chung. ĐX: (A), mã theo DT-KHAC-04. CTL: `GD3-DINHDANH-04` thiếu mẫu seed. | Chủ dự án | `GD3-DINHDANH-04` | Mở | — |
| CH-35 | Thời gian không hoạt động tối đa của phiên quản trị. Mặc định 5, ngưỡng 1–5 (mục 5.4); chưa có mã tham số. Điều kiện: (A) có phân công `YeuCauMfa = true` còn hiệu lực; (B) có phân công `LaVaiTroHeThong = true`. ĐX: (B) (vai trò dự án bật `YeuCauMfa` vì truy cập từ Internet — `DV-07` — không phải quản trị); tên theo mẫu `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`; chọn (B) thì sửa mục 5.4 dòng hai. CTL: `GD3-DINHDANH-07` áp tạm (A). | Chủ dự án | `GD3-DINHDANH-07` | Mở | — |
| CH-36 | Quyền cập nhật tham số an ninh. `CauHinh.ThamSoHeThong.CapNhat` thuộc `QuanTriHeThong`; tham số an ninh (`DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`, `NhatKy.*.SoNgayGiuLai`) bị nới trái tách nhiệm vụ. PA: (A) giữ, dựa ngưỡng mục 5; (B) cờ "tham số an ninh", cập nhật cần permission code riêng cho `QuanTriAnNinh`. ĐX: (B) (đổi `GD3-CAUHINH-01`; thuật ngữ do chủ từ điển đặt). Không chặn. | Chủ dự án | `GD3-CAUHINH-01` | Mở | — |
| CH-37 | Xung đột `QuanTriHeThong` ↔ `QuanTriAnNinh`. (14423 5.14.2.1). PA: (A) thêm (đơn vị nhỏ cần ≥ ba người); (B) không, ĐVTK kiểm soát bằng quy chế. ĐX: (A) (`GD3-KHOITAO-01` đã tạo hai tài khoản khác nhau). CTL: `GD3-PHANQUYEN-03` seed theo quy tắc hiện tại. | Chủ dự án | `GD3-PHANQUYEN-03` | Mở | — |
| CH-38 | Nhật ký truy cập, nhật ký lỗi ngoài DB ứng dụng. (`CD3-UD-12`; QĐ742 PL 3.2 b). PA: (A) giữ ngoài DB, thời gian lưu cấu hình ở hệ thống tập trung; (B) lưu thêm DB với `SoNgayGiuLai` riêng và tác vụ dọn (tăng mạnh dung lượng, tải ghi). ĐX: (A), xin ý kiến tổ chức đánh giá; không được chấp nhận thì (B) chỉ cho nhóm lỗi. Không chặn. | Chủ dự án | Không chặn | Đã kết luận | (A) nhật ký truy cập/lỗi ngoài DB ứng dụng; ĐVTK lưu ≥ 92 ngày ở hệ thống tập trung theo hướng dẫn của base (`GD7-TAILIEU-01`). QD-029, 2026-11-29 |
| CH-39 | Mức độ quan trọng của nhật ký kiểm toán. (QĐ742 PL 3.2 c; từ điển chỉ có `nhat_ky_an_ninh.muc_do`). PA: (A) thêm cột `MucDo` cho `nhat_ky.nhat_ky_kiem_toan`, module ghi khai báo theo hành động (ví dụ `Xoa` đối tượng an ninh là `CanhBao`); (B) cố định `BinhThuong`, nêu trong danh mục log. ĐX: (A) (cập nhật từ điển `MucDo`). CTL: `GD3-NHATKY-01` chưa chốt cột. | Chủ dự án | `GD3-NHATKY-01` | Đã kết luận | Base làm: `MucDo` của nhật ký kiểm toán suy ra từ `ket_qua` khi hiển thị/xuất (`ThanhCong` → `BinhThuong`, `ThatBai` → `CanhBao`), không thêm cột để giữ nguyên chuỗi băm (NK-15, NK-16); `GD3-NHATKY-02`. QD-029, 2026-11-29 |
| CH-40 | Chữ ký số. (`CD3-UD-17`, `CD3-PM-22`, `CD3-TC-16`). PA: (A) không, dự án tự tích hợp; (B) interface ký số trong Foundation (cài đặt do dự án cấp theo chứng thư số cơ quan có thẩm quyền), dùng ký tệp xuất nhật ký. ĐX: (B) chỉ interface và ký tệp xuất nhật ký. Không chặn. | Chủ dự án | Không chặn | Đã kết luận | (B) chỉ interface: port ký số ở Foundation (`GD2-BB-05`), không cài đặt mặc định; ký tệp xuất nhật ký khi dự án cài đặt (`GD3-NHATKY-02`). QD-029, 2026-11-29 |
| CH-41 | Vô hiệu hóa tài khoản không hoạt động sau 45 ngày. (`CD3-TC-21`; chưa lưu thời điểm đăng nhập gần nhất). PA: (A) tác vụ nền hằng ngày đặt `DaKhoa` với `LyDoKhoa` hệ thống cho `NguoiDung` không đăng nhập quá N ngày (mặc định 45, ngưỡng 1–45), tương tự `TaiKhoanDichVu`; sự kiện `KhoaTaiKhoan` chủ thể `LoaiChuThe.HeThong`; thông báo trước 7 ngày; (B) chỉ báo cáo, ĐVTK khóa thủ công. ĐX: (A); cần thuật ngữ, thêm vào `GD3-DINHDANH-01`/`-07`. CTL: `CD3-TC-21` đáp ứng bằng quy trình thủ công của ĐVTK. | Chủ dự án | Không chặn | Đã kết luận | (A) base làm: cột thời điểm đăng nhập gần nhất (`GD3-DINHDANH-01`, `-04`), tác vụ khóa hằng ngày, tham số mặc định 45 (ngưỡng 1–45), thông báo trước 7 ngày, nhật ký an ninh (`GD3-DINHDANH-07`). QD-029, 2026-11-29 |
| CH-42 | Hỗ trợ rà soát tài khoản, phân quyền định kỳ. (14423 5.4.2.1 d, 5.6.2.1). PA: (A) use case xuất (CSV/Xlsx qua TepTin, permission code riêng, nhật ký kiểm toán) danh sách tài khoản kèm vai trò hiệu lực và phân công; người quản lý = người đứng đầu đơn vị công tác (khái niệm mới ở ToChuc); (B) chỉ xuất, "người quản lý" do ĐVTK bổ sung; (C) không. ĐX: (B). CTL: `CD3-TC-09`, `CD3-TC-19` đáp ứng thủ công. | Chủ dự án | Không chặn | Đã kết luận | (B) base làm xuất danh sách rà soát: `XuatPhanCongVaiTro`, permission `PhanQuyen.PhanCongVaiTro.Xuat` (`GD3-PHANQUYEN-03`, `GD4-FE-06`); cột "người quản lý" do ĐVTK bổ sung. QD-029, 2026-11-29 |
| CH-43 | "Giao diện cấu hình hệ thống" cho bí mật. (`CD3-PM-21`; QĐ742 PL 4.4). PA: (A) giữ cấu hình triển khai, xin xác nhận tổ chức đánh giá; (B) màn hình nhập bí mật chỉ-ghi, mã hóa Data Protection, chỉ `QuanTriAnNinh` cập nhật, cho bí mật dịch vụ ngoài (SMTP, SMS, LDAP); bí mật hạ tầng (DB, khóa ký) vẫn ở cấu hình triển khai. ĐX: (A); không được chấp nhận thì (B). Không chặn. | Chủ dự án | Không chặn | Đã kết luận | (A) giữ cấu hình triển khai (biến môi trường/tệp secret); không có màn hình nhập bí mật hạ tầng; hướng dẫn ở `GD7-TAILIEU-01`; xin xác nhận tổ chức đánh giá là việc của ĐVTK. QD-029, 2026-11-29 |
| CH-44 | Tách cổng quản trị với cổng dịch vụ. (`CD3-TC-43`, `CD3-PM-13`; giao diện quản trị và tự phục vụ cùng một Bff, một tên miền). PA: (A) cấu hình tùy chọn: Bff nghe thêm cổng quản trị; route giao diện/API mang permission code vai trò hệ thống chỉ chấp nhận qua cổng đó khi bật; reverse proxy chỉ mở cho vùng quản trị/VPN; (B) không hỗ trợ, dựa giới hạn địa chỉ mạng quản trị (CH-29). ĐX: (B) nếu CH-28 giữ (A); (A) nếu chuyển TCVN 14423 (ảnh hưởng `GD4-BFF-01`, cookie `__Host-` gắn origin, cần ADR). Không chặn GD2–3. | Chủ dự án | Không chặn | Đã kết luận | (B) không có cổng quản trị riêng; dựa giới hạn địa chỉ mạng quản trị (CH-29) và hướng dẫn tách vùng quản trị ở reverse proxy (`GD7-TAILIEU-01`). QD-029, 2026-11-29 |
| CH-45 | Mở khóa khẩn cấp khi không còn quản trị an ninh đăng nhập được. (14423 5.5.2.2 b; `GD3-KHOITAO-01` từ chối chạy khi đã có tài khoản quản trị). PA: (A) lệnh dòng lệnh của host Api (không endpoint HTTP): mở khóa, đặt lại MFA cho một tài khoản giữ `QuanTriAnNinh`, gửi liên kết đặt lại mật khẩu; ghi `MoKhoaTaiKhoan`, `DatLaiMfa` mức `NghiemTrong` chủ thể `LoaiChuThe.HeThong`; thông báo mọi `QuanTriAnNinh`, `KiemToanVien`; (B) không có; hướng dẫn SQL trực tiếp (trái chống sửa đổi, không nhật ký). ĐX: (A), thêm vào `GD3-KHOITAO-01`. CTL: rủi ro mất quản trị an ninh; `CD3-TC-18` b chưa đáp ứng. | Chủ dự án | Không chặn | Đã kết luận | (A) base làm: lệnh khẩn cấp ở host Api, thêm vào `GD3-KHOITAO-01`. QD-029, 2026-11-29 |
| CH-46 | Bắt buộc MFA cho mọi người dùng. (14423 5.6.2.4; `CD3-TC-22`). PA: (A) tham số bật/tắt (mặc định tắt), bật thì áp như `YeuCauMfa` cho mọi người dùng; (B) không, ĐVTK bật theo vai trò (`DV-07`). ĐX: (A). Không chặn. | Chủ dự án | Không chặn | Đã kết luận | (A) base làm: tham số bắt buộc MFA cho mọi người dùng, mặc định tắt (`GD3-DINHDANH-04`). QD-029, 2026-11-29 |
| CH-47 | "Tự động vô hiệu hóa tài khoản" khi đăng nhập sai. (QĐ742 PL 1.4 đ; `CD3-PM-06`; base dùng tạm khóa có thời hạn — **CẦN XÁC MINH**). PA: (A) leo thang: sau K lần tạm khóa liên tiếp trong một khoảng thì đặt `DaKhoa` (mặc định tắt); (B) không, giải trình tạm khóa là vô hiệu hóa tạm thời. ĐX: (B) trước, xin ý kiến tổ chức đánh giá (leo thang tăng rủi ro từ chối dịch vụ với quản trị). Không chặn. | Chủ dự án | Không chặn | Mở | — |
| CH-48 | Kênh tiếp nhận báo cáo lỗ hổng của base. (14423 5.7.2.1, 5.17.2.2). PA: (A) `SECURITY.md` ở gốc repo (phiên bản hỗ trợ, báo cáo qua báo cáo lỗ hổng riêng tư của GitHub, thời hạn phản hồi), bật tính năng, thêm vào `GD2-CI-01`; (B) email riêng. ĐX: (A), thời hạn phản hồi do chủ dự án đặt. CTL: `CD3-TC-53` không đáp ứng. | Chủ dự án | Không chặn | Đã kết luận | (A) base làm: `SECURITY.md` + báo cáo lỗ hổng riêng tư của GitHub (`GD2-CI-01` mục 7). QD-029, 2026-11-29 |
| CH-49 | Enum `LoaiSuKien` (NK-04) thuộc project nào, khi `Foundation.Application` (port `ISuKienAnNinhService`) và hai integration event dùng chung của `Foundation.Contracts` (NK-06 mục 1) đều cần nó mà Foundation không được tham chiếu module (KTB-BB-02)? PA: (A) enum `LoaiSuKien` và mức độ khai báo ở `Foundation.Contracts` (sửa KTB-BB-01 mục `Foundation.Contracts` và NK-04), `SuKienAnNinh.LoaiSuKien` đổi từ chuỗi sang enum; (B) giữ chuỗi tên thành viên ở port/event, `NhatKy` kiểm với enum nội bộ, test reflection so khớp. ĐX: (A) (kiểu mạnh, một nguồn sự thật). Hiện `SuKienAnNinh.LoaiSuKien` là chuỗi (QD-031). | Agent quản lý | `GD2-BB-03`, `GD2-BB-05`, `GD3-NHATKY-01` | Đã kết luận | (A) enum `LoaiSuKien` và `MucDo` ở `Foundation.Contracts`; KTB-BB-01 mục `Foundation.Contracts` và NK-04 đã sửa; `SuKienAnNinh.LoaiSuKien` đổi sang enum ở `GD2-BB-03`. Agent quản lý, 2026-11-30 |
| CH-50 | Vị trí tệp `Foundation.Infrastructure` chưa khớp danh sách KTB-CAU-03: `MaLoiQuyenHanGiaTriExporter` (xuất mã lỗi, permission code, enum ra frontend; không thuộc tính năng nào trong danh sách, không đạt điều kiện gốc (b)). PA: (A) thêm thư mục `Export/` vào danh sách `Foundation.Infrastructure`; (B) ngoại lệ có tên ở gốc project; (C) chuyển sang project khác (host Api). ĐX (A). Thư mục cho tính năng chưa có mã (tích hợp Quartz, HybridCache + Valkey, `FieldEncryption`, `IChuTheHienTai` từ claim ở `GD2-BB-05`, `-06`) thêm vào KTB-CAU-03 bằng PR tài liệu trong chính gói tạo mã | Agent quản lý (đổi cấu trúc: chủ dự án) | `GD2-BB-07` (riêng tệp này) | Đã kết luận | (A) thêm `Export/` vào danh sách `Foundation.Infrastructure` (KTB-CAU-03, DT-NET-03 (b)) cho `MaLoiQuyenHanGiaTriExporter`; test KTB-AT-45 cập nhật. Điều kiện gốc (b) sửa thành "port/khái niệm cắt ngang không thuộc một tính năng, hoặc được ≥ 2 thư mục tính năng dùng" (mâu thuẫn với ví dụ `IModule`, `CacheKey`, `INguCanhYeuCau`, `LenhDangChay`, `HanhDongChuan`). Chủ dự án ủy quyền, 2026-12-01, QD-035 |
| CH-51 | Thư mục trong project test: DT-NET-03 chưa nói project test (`kien-truc-backend.md` mục 16 dòng 10 mới nêu `Modules/<TenModule>/` cho `*.IntegrationTests`). `BaseAuth.Foundation.<Tang>.UnitTests` và `BaseAuth.Api.IntegrationTests` (đã có nhiều tệp hỗ trợ thử của `GD2-BB-04`) chia thư mục thế nào? PA: (A) project test Foundation dùng đúng danh sách thư mục của project được test (soi gương), `BaseAuth.Api.IntegrationTests` có `Foundation/<ThuMuc>/` và `Modules/<TenModule>/`; (B) project test phẳng. ĐX (A) | Agent quản lý (đổi cấu trúc: chủ dự án) | `GD2-BB-07` (phần test) | Đã kết luận | (A) project test `Foundation.*.UnitTests`/`IntegrationTests` chia thư mục theo tính năng tương ứng thư mục của project được test, không danh sách đóng, cấm `Common`/`Helpers`/`Utils`/`Services`; chưa cần chuyển tệp test hiện có khi project < 15 tệp (DT-NET-03 (c), KTB-CAU-03). Chủ dự án ủy quyền, 2026-12-01, QD-035 |
| CH-52 | Host `BaseAuth.Bff` (OIDC, YARP, phiên, CSRF, tệp tĩnh — `GD4-BFF-*`) và `BaseAuth.Api` chỉ được thư mục DT-NET-03 (a), không có slice: có áp thư mục theo tính năng, danh sách đóng như KTB-CAU-03 không? PA: (A) có, danh sách đóng cho từng host chốt trước `GD4-BFF-01`; (B) giữ DT-NET-03 (a), host phẳng. ĐX (A) | Chủ dự án | `GD4-BFF-01` | Đã kết luận | (B) có điều kiện: host `BaseAuth.Api`/`BaseAuth.Bff` để phẳng khi < 25 tệp `.cs`; vượt thì sửa luật bằng PR tài liệu trước khi chia thư mục (DT-NET-03 (c)). Chủ dự án ủy quyền, 2026-12-01, QD-035 |
| CH-53 | Tên `Meter`/`ActivitySource`/instrument của Foundation: DT-KHAC-09 viết theo module (`<maduan>.<module_snake>.<ten_snake>`), Foundation không là module. PA: (A) `Meter`/`ActivitySource` = namespace gốc assembly Foundation, đoạn module của instrument là `foundation` (`baseauth.foundation.outbox_that_bai`), module phát gắn bằng tag; (B) instrument mang tên module phát (`baseauth.<module_snake>.outbox_that_bai`). ĐX (A) | Agent quản lý | `GD2-BB-06` | Đã kết luận | (A) `Meter`/`ActivitySource` = namespace gốc assembly Foundation; đoạn module của instrument = `foundation` (`baseauth.foundation.<ten_snake>`), module phát gắn bằng tag; ghi vào DT-KHAC-09 (`dat-ten.md`). Chủ dự án ủy quyền, 2026-12-01, QD-035 |
| CH-54 | Vị trí `DuLieuCaNhanAttribute`, `QuyTacChe` (CL-G, review `GD2-BB-05` finding Chặn): CSDL-16/BM-DL-02 bắt attribute nằm trên thuộc tính entity, nhưng KTB-BB-01 đặt ở `Foundation.Application` mà `M.Domain` chỉ tham chiếu `Foundation.Domain` (KTB-PT-01) nên entity module không gắn được. PA: (A) chuyển attribute + enum xuống `Foundation.Domain/Security/` (chỉ khai báo), `Masking` giữ ở `Application`; (B) bỏ yêu cầu attribute trên entity, đánh dấu bằng cấu hình model ở `M.Infrastructure` (`UseMasking`/`UseFieldEncryption`), sửa CSDL-16. ĐX (A), **đã áp dụng** trong commit `docs(rules)` (KTB-CAU-03, KTB-BB-01 bản 1.8) và mã `GD2-BB-05` (test `DanhDauThuocTinhTests` mô phỏng entity của `M.Domain`); chọn (B) thì hoàn tác | Agent quản lý (đổi cấu trúc: chủ dự án) | `GD2-BB-05` | Mở | — |
| CH-55 | Attribute đánh dấu bí mật mà NK-08, NK-13 chờ tên từ `GD2-BB-05` nhưng phạm vi `GD2-BB-05` (`lo-trinh.md`) không ghi. Đề xuất: (1) thêm vào phạm vi `GD2-BB-05`; (2) tên `BiMatAttribute` (`Foundation.Domain/Security/`, từ điển 3.1 `BiMat` bản 2.4, rộng hơn `Secret` của mục 8); (3) destructuring Serilog ghi `***` cho thuộc tính `BiMatAttribute` và `DuLieuCaNhanNhayCam` (không theo quy tắc che), cấm `NhayCam` + `KhongChe` ở constructor attribute; response DTO bỏ hẳn thuộc tính `BiMatAttribute`; (4) ràng buộc vận hành key ring nhiều bản sao: xoay → chờ ≥ `ChuKyNapLai` (1 phút) mới mã hóa lại → thu hồi sau ≥ `ThoiGianChoThuHoi` (5 phút, mã chặn), ghi vào quy trình vận hành ADR-0023 QĐ 7. Đã áp dụng (NK-08, NK-13 bản 1.4) | Agent quản lý (thuật ngữ: chủ dự án) | `GD2-BB-05` | Mở | — |
| CH-56 | Loại sự kiện an ninh cho tạo/xoay/thu hồi/bọc lại khóa mã hóa trường (ADR-0023 QĐ 7, mục Hệ quả): `LoaiSuKien` là enum đóng, thêm thành viên phải sửa từ điển 3.5, bảng NK-04 (chi tiết, mức độ, đối tượng), ma trận cấp độ 3 và check constraint `nhat_ky_an_ninh` **trước** khi viết mã. Đề xuất tên `TaoFieldEncryptionKey`, `XoayFieldEncryptionKey`, `ThuHoiFieldEncryptionKey`, `BocLaiFieldEncryptionKey` (hoặc một loại `ThayDoiKhoaMaHoa` có khóa chi tiết `hanhDong`, `phienBan`), ghi qua `ISuKienAnNinhService` fail-closed trong `FieldEncryptionKeyRing`. Hiện `GD2-BB-05` chỉ ghi log `Warning` (EventId 3001, 3003 → 3005) ở mỗi thao tác, chưa ghi sự kiện an ninh. PA: (A) làm trong `GD2-BB-05` sau khi tên được duyệt; (B) dời sang gói lệnh vận hành khóa (cùng tác vụ nền mã hóa lại, CH-62) | Chủ dự án (thuật ngữ) / agent quản lý | `GD2-BB-05` | Mở | — |
| CH-57 | Che DTO tra ve theo `DuLieuCaNhanAttribute` (CSDL-16, API-10) đã làm bằng modifier `System.Text.Json` (`Foundation.Api/Serialization/CheDuLieuCaNhanJson`) áp **mọi** response; bản đầy đủ qua permission `XemDayDu` (BM-TQ-04 (3)) chưa có cơ chế bỏ che vì phụ thuộc CH-03 (endpoint riêng hay tham số). Đề xuất: khi CH-03 kết luận (A), endpoint `XemDayDu` trả DTO riêng không mang attribute che (vẫn ghi `XemDayDuDuLieuCaNhan`), làm ở `GD3-TOCHUC-02`, `GD3-DINHDANH-01` | Agent quản lý | `GD3-TOCHUC-02`, `GD3-DINHDANH-01` | Mở | — |
| CH-58 | Tên `GD2-BB-05` còn chờ duyệt (review finding Nhỏ, DN-1/DN-2): `KeyDaBaoVe` trộn `Key` (Anh) + `DaBaoVe`, `TrangThaiFieldEncryptionKey`. PA: (A) thêm `Key` vào TD-31 (mục 8 đã chốt `KhoaBiMat` → `Secret`, `KhoaApi` → `ApiKey` nên khóa mật mã dùng `Key`); (B) đổi `KeyDaBaoVe` → `KhoaDaBaoVe` (TD-55: đổi mã + migration). `Signature` giữ: TD-72 đã liệt kê `Signature` là tên Anh của thao tác mật mã, cấm `ChuKySo` (phản bác phần đề xuất `ChuKySo` của finding). ĐX (A). Mã chưa đổi tên khi chưa chốt | Chủ dự án (thuật ngữ) | `GD2-BB-05` | Mở | — |
| CH-59 | Duyệt các thay đổi luật của `GD2-BB-05` (đều ghi "Chờ agent quản lý duyệt" ở lịch sử tài liệu, mã và `CauTrucFoundationTests` đã dựa vào): (1) KTB-CAU-03 thêm `Foundation.Infrastructure/Encryption/`, `Authorization/`, `Foundation.Api/Authorization/`, `Logging/` (kien-truc-backend 1.7); (2) KTB-BB-01 `Foundation.Api` thêm gói `Serilog` (lõi, Apache-2.0); (3) `ClaimNames` chuyển sang `Foundation.Application/Authorization/` (KTB-BB-02); (4) `Foundation.Domain/Security/` (kien-truc-backend 1.8, CH-54); (5) NK-08, NK-13 bản 1.4 (CH-55); (6) từ điển 2.3, 2.4 (mục 3.1). ĐX duyệt cả sáu | Agent quản lý | `GD2-BB-05` | Mở | — |
| CH-60 | `IChuTheHienTai.CoQuyenHan` đồng bộ (DT-TRON-07) nên `ChuTheHienTaiHttp` chờ đồng bộ port `IQuyenHanProvider` khi cache PhanQuyen trượt (nguy cơ cạn thread pool); `QuyenHanHandler` gọi port riêng (cùng nguồn dữ liệu, cache theo scope khác). PA: (A) thêm `ValueTask<bool> CoQuyenHanAsync` vào `IChuTheHienTai` (sửa DT-TRON-07, KTB-GT-08), giữ `CoQuyenHan` chỉ đọc tập đã nạp; (B) `QuyenHanHandler` nạp tập quyền một lần vào kiểu scoped dùng chung ở `Foundation.Application` (cần tên mới), `ChuTheHienTaiHttp` đọc lại. ĐX (A). Chưa sửa vì đổi hình dạng port đã chốt (QD-031 (2)) | Agent quản lý | `GD3-PHANQUYEN-03` | Mở | — |
| CH-61 | Token đã xác thực nhưng claim `loai_chu_the`/`sub` sai (ví dụ tự xưng `HeThong`) hiện ném `InvalidOperationException` → `500` (test `EndpointCoPolicy_KhiClaimLoaiChuTheKhongHopLe_KhongCapQuyen` chốt), không ghi sự kiện an ninh. PA: (A) `401` `HeThong.Token.KhongHopLe` + sự kiện an ninh (cần loại sự kiện hoặc dùng `TuChoiTruyCap` với `maLoi` riêng, NK-04); (B) `403` + `TuChoiTruyCap`; (C) giữ `500` (lỗi phát hành token là lỗi hệ thống). ĐX (A) | Agent quản lý | `GD2-BB-05` | Mở | — |
| CH-62 | Phần ADR-0023/BM-MM-04 chưa có trong `GD2-BB-05` (review finding Nhỏ): (1) chỉ mục băm có khóa (HMAC) cho cột mã hóa cần tìm — đề xuất gói module đầu tiên có cột cần tìm (`GD3-TOCHUC-*`/`GD3-DINHDANH-*`); (2) health check `Degraded` khi chứng thư bảo vệ key ring còn ≤ 30 ngày — đề xuất `GD2-BB-06` (health/quan sát); (3) tác vụ nền mã hóa lại dữ liệu cũ và bọc lại khóa — phụ thuộc `TacVuNen`, đề xuất `GD3-TACVUNEN-*`. Đã làm trong `GD2-BB-05`: test kiến trúc `PhamViDataProtectorTests` (chỉ `Foundation.Infrastructure/Encryption/` dùng `IDataProtector`/`CreateProtector`) | Agent quản lý | — | Mở | — |
| CH-63 | `GD2-BB-06` yêu cầu `Microsoft.FeatureManagement` (section `FeatureManagement`, hằng `<TenModule>FeatureFlag`) nhưng gói không có bản ghi trong `thu-vien-duoc-duyet.json` (họ `Microsoft.Extensions.` không bao phủ tiền tố `Microsoft.FeatureManagement`) và `thu-vien.md`, nên NTLV-CAM-12 / GP-03 mục 1 cấm thêm trước khi có ADR. PA: (A) ADR thêm `Microsoft.FeatureManagement.AspNetCore` (`MIT`, cùng chủ sở hữu Microsoft; cần xác minh SPDX và hỗ trợ .NET 10) vào danh sách duyệt rồi gói làm phần feature flag; (B) tự viết đọc cờ từ `IConfiguration` (không gói) — tạo lớp song song với gói đã nêu trong phạm vi gói, trái NTLV-CAM-11/PV-01 nếu sau này chuyển gói. ĐX (A). Phần feature flag của `GD2-BB-06` chưa làm cho tới khi có kết luận | Agent quản lý | `GD2-BB-06` (phần feature flag), `GD3-DINHDANH-06`, `-09` | Mở | — |
| CH-64 | Làm rõ luật `GD2-BB-06` từ review: (a) NK-11 nói `UseSerilogRequestLogging` + `EnrichDiagnosticContext` nhưng mã dùng `RequestLoggingMiddleware` tự viết — chốt giữ middleware hay đổi; (b) NK-13 khớp tên bí mật theo chuỗi con nên che thừa `CancellationToken`, `Hashtag`, `FootPrint` (đã có test đặc tả hiện trạng) — chốt khớp theo token PascalCase hay giữ; (c) hành vi cache khi thiếu `ConnectionStrings:valkey` (đã làm: ngoài Development thì dừng host lúc khởi động, theo BM-CHUNG-03/04) — xác nhận và ghi vào `csdl.md`/`kien-truc-backend.md`; (d) bootstrap logger (`CreateBootstrapLogger`) NK-11 chưa làm ở Api; host Bff chưa nối `AddFoundationSerilog` (host Bff mới là khung rỗng, thuộc `GD4-BFF-01`); `BannedSymbols.txt` cấm `Serilog.Log` thuộc `GD2-KT-01`. ĐX: (a) giữ middleware tự viết và sửa NK-11; (b) token PascalCase; (c) như đã làm; (d) làm bootstrap logger cùng `GD4-BFF-01` | Agent quản lý | `GD2-BB-06`, `GD2-KT-01`, `GD4-BFF-01` | Mở | — |

## 5. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: TDO-01 → TDO-09, bảng 65 gói, QD-001 → 014, CH-01 → 23 | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Rút gọn: bảng gói còn mã/mức/chặn khác/ghi chú, CH một dòng, bỏ cột lý do QD | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Đồng bộ rà chéo: 1.3.1 đủ tệp hiện có, 1.3.2 theo 21 dòng KTB mục 16, ADR 0001 → 0021 đã có tệp; thêm CH-24 → CH-48 (kể cả CH-MT3 đổi mã), QD-015 → QD-022; CH-20 đã kết luận; đổi tiền tố quy tắc `TD-` thành `TDO-` | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | Áp quyết định của quản lý dự án theo ủy quyền của chủ dự án: QD-023 → QD-029; đóng CH-21, 24, 25, 29, 30, 38 → 46, 48; ADR-0013, ADR-0014 `Đã chấp nhận`; chuyển CH-24 → CH-48 từ bảng 2.2 về bảng mục 4 (đặt nhầm chỗ) | Quản lý dự án theo ủy quyền của chủ dự án |
| 1.4 | 2026-11-30 | Chốt quyết định quản lý sau lô A `GD2`: CH-01, CH-27, CH-49 kết luận; QD-030, QD-031 `Đã duyệt`; thêm QD-032, QD-033; ADR-0022 `Đã chấp nhận`; NTLV-NL-001 `Đã duyệt`; `GD2-KHUNG-01`, `-02`, `GD2-BB-01`, `-02`, `GD2-FE-01` → `Review`, `GD2-BB-03` → `-06`, `GD2-KT-01`, `-02`, `GD2-CI-01`, `GD2-TK-01` → `Đang làm`; bảng 1.2 | Agent quản lý theo ủy quyền của chủ dự án |
| 1.5 | 2026-12-01 | QD-034 (đổi tên `BuildingBlocks` → `Foundation`, thư mục theo tính năng); thêm gói `GD2-BB-07` (bảng 2.1, 1.2: GĐ 2 = 14 gói, tổng 66); ADR-0024 vào 1.3.3; thêm CH-50 → CH-53; đổi tên trong toàn tài liệu (giữ tên nhánh `gd2/khung-building-blocks`) | Chủ dự án (QD-034, qua agent quản lý) |
| 1.6 | 2026-12-01 | QD-035: đóng CH-50 → CH-53; `GD2-BB-07`, `GD2-BB-03`, `GD2-CI-01`, `GD2-TK-01` → `Review`; thêm dòng `GD2-BB-07` ở 2.1.1; bảng 1.2 (GĐ 2: 0/5/9/0) | Chủ dự án (ủy quyền agent quản lý) |
| 1.7 | 2026-12-01 | Thêm CH-54 → CH-62 (sửa findings review `GD2-BB-05`: vị trí attribute dữ liệu cá nhân, attribute bí mật, sự kiện an ninh xoay khóa, bỏ che `XemDayDu`, tên thuật ngữ, duyệt luật đã đổi, `CoQuyenHanAsync`, claim sai, phần ADR-0023 còn lại); không đổi cột trạng thái gói | Chờ agent quản lý duyệt |
