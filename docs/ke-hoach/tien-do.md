# Theo dõi tiến độ

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | KH-TIEN-DO |
| Phiên bản | 1.0 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt cùng [`lo-trinh.md`](./lo-trinh.md) |
| Phạm vi | Trạng thái mọi gói việc giai đoạn 2 → 7, trạng thái tài liệu và ADR mà gói việc phụ thuộc, nhật ký quyết định phát sinh, câu hỏi mở |
| Người cập nhật | Agent quản lý (mọi cột trạng thái); agent viết mã chỉ được đề nghị cập nhật qua báo cáo NTLV-BC-01 |
| Tài liệu đi kèm | [`lo-trinh.md`](./lo-trinh.md) — định nghĩa gói việc, cổng chất lượng, vòng đời trạng thái; [`../rules/00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md) — quy trình review, Definition of Done; [`../adr/README.md`](../adr/README.md) — danh mục ADR |

## 0. Cách dùng tài liệu này

### 0.1. Mục đích

Tài liệu này là **nguồn sự thật duy nhất về trạng thái** của dự án. Công việc kéo dài nhiều phiên agent; khi một phiên bị dừng giữa chừng, phiên kế tiếp phải dựng lại được toàn bộ trạng thái chỉ từ tài liệu này, `lo-trinh.md` và lịch sử git — không dựa vào trí nhớ của phiên trước.

### 0.2. Quy tắc cập nhật

| Mã | Quy tắc | Kiểm chứng (đạt/không đạt) |
|---|---|---|
| TD-01 | Trạng thái gói việc chỉ nhận một trong bốn giá trị: `Chưa bắt đầu`, `Đang làm`, `Review`, `Xong`. Chuyển trạng thái theo đúng điều kiện ở `lo-trinh.md` mục 1.1; quay lại từ `Review` về `Đang làm` khi còn finding mức Chặn hoặc Nghiêm trọng chưa đóng. Không có trạng thái "Bị chặn": gói bị chặn giữ trạng thái hiện tại và ghi lý do ở cột "Ghi chú". | Mọi ô "Trạng thái" ở mục 2 thuộc tập bốn giá trị |
| TD-02 | Mỗi lần chuyển trạng thái gói việc ghi **một dòng** vào nhật ký chuyển trạng thái (mục 2.8) **trong cùng commit** với thay đổi ở bảng mục 2. | Số dòng mục 2.8 của một gói = số lần trạng thái của gói đó thay đổi; `git log -p` của tệp cho thấy hai thay đổi đi cùng commit |
| TD-03 | Gói chuyển sang `Đang làm` chỉ khi: mọi mã ở cột "Phụ thuộc gói việc" đã `Xong`; mọi mục ở cột "Điều kiện chặn khác" đã thỏa (CH có kết luận ở mục 4, ADR và tài liệu ở mục 1.3 có trạng thái "Đã duyệt"); cột "Phiên viết" đã điền. | Agent review đối chiếu khi review gói đầu tiên của mỗi đợt |
| TD-04 | Gói chuyển sang `Xong` chỉ khi cột "Nhánh / PR", "Phiên review", "Xong" (ngày) đã điền và PR đã merge (CL-09, CL-10, CL-11 của `lo-trinh.md`). Phiên viết và phiên review là hai phiên khác nhau (NTLV-RV-02). | Ô "Phiên viết" ≠ ô "Phiên review" ở mọi dòng `Xong` |
| TD-05 | Ngày ghi theo ISO 8601 `yyyy-MM-dd`, giờ Việt Nam. | Không ô ngày nào có định dạng khác |
| TD-06 | Mọi quyết định phát sinh khi làm gói việc (phân xử NTLV-RV-06, đổi danh sách permission code đóng, hạ/đổi tiêu chí, chọn giữa phương án mà rules để ngỏ, chấp nhận rủi ro phát hiện quét) ghi vào mục 3 **trước khi** mã dùng quyết định được merge. | Reviewer từ chối PR dựa trên quyết định chưa có dòng ở mục 3 |
| TD-07 | Câu hỏi mới phát sinh ghi vào mục 4 với mã `CH-<số hai chữ số>` tiếp theo, đủ các trường của NTLV-KK-04. Mã đã cấp không tái sử dụng, kể cả khi câu hỏi bị hủy. Khi có kết luận: điền ô "Kết luận", đổi trạng thái thành `Đã kết luận`, ghi một dòng ở mục 3 nếu kết luận làm đổi tài liệu, và sửa tài liệu liên quan trong cùng đợt. | Mọi CH `Đã kết luận` có ô "Kết luận" khác rỗng |
| TD-08 | Không xóa dòng nào ở mục 2.8, 3, 4. Quyết định bị thay thế đổi trạng thái thành `Bị thay thế bởi QD-<số>`. | `git diff` của tệp không có dòng bị xóa ở ba mục này (trừ sửa lỗi chính tả có ghi lý do trong commit) |
| TD-09 | Khi `lo-trinh.md` thêm, bớt hoặc đổi tên gói việc, bảng mục 2 được sửa trong cùng commit; số gói ở mục 1.2 khớp số dòng ở mục 2. | Số mã `GD<n>-…` ở `lo-trinh.md` (tiêu đề `####`) = số dòng gói việc ở mục 2.1 → 2.6 |

### 0.3. Quy trình tiếp nối khi một phiên bị gián đoạn

Phiên agent quản lý mới (hoặc phiên tiếp nối) thực hiện đúng thứ tự:

1. Đọc mục 1.1 để biết giai đoạn hiện tại; đọc mục 1.3 để biết tài liệu/ADR nào đã duyệt.
2. Lọc mục 2 các gói ở trạng thái `Đang làm` và `Review`. Với mỗi gói: mở nhánh/PR ghi ở cột "Nhánh / PR"; đọc báo cáo NTLV-BC-01 mới nhất và nhận xét review trên PR; xác định bước hiện tại của NTLV-RV-01 (viết, review, sửa, kiểm chứng).
3. So khớp bảng mục 2 với thực tế git (`git branch -a`, danh sách PR): gói có PR đã merge nhưng bảng chưa `Xong` thì kiểm tra CL-09 → CL-11 rồi cập nhật kèm dòng mục 2.8; nhánh tồn tại mà bảng ghi `Chưa bắt đầu` thì ghi vào "Ghi chú" và hỏi người giao trước khi tiếp tục trên nhánh đó.
4. Đọc mục 4 các CH `Mở` để biết việc nào còn bị chặn; đọc mục 3 các dòng gần nhất để biết quyết định mới.
5. Chỉ sau bốn bước trên mới giao gói việc mới, ưu tiên gói trên đường găng (`lo-trinh.md` mục 2).

## 1. Tổng quan

### 1.1. Trạng thái giai đoạn

| Giai đoạn | Nội dung | Trạng thái | Bắt đầu | Kết thúc | Báo cáo kết thúc giai đoạn |
|---|---|---|---|---|---|
| 0 | Chuẩn bị (scaffold `api/`, `client/`, chốt quyết định với chủ dự án) | Xong | — | — | Bản tóm tắt quyết định đã chốt |
| 1 | Tài liệu rules, ADR, ma trận, lộ trình | Đang làm | 2026-11-28 | — | — |
| 2 | Bộ khung, Building Blocks, CI | Chưa bắt đầu | — | — | — |
| 3 | Module backend lõi | Chưa bắt đầu | — | — | — |
| 4 | BFF và frontend | Chưa bắt đầu | — | — | — |
| 5 | Tích hợp và e2e | Chưa bắt đầu | — | — | — |
| 6 | Hardening bảo mật | Chưa bắt đầu | — | — | — |
| 7 | Đóng gói, template, module mẫu, tài liệu | Chưa bắt đầu | — | — | — |

Điều kiện bắt đầu/kết thúc từng giai đoạn: `lo-trinh.md` mục 2 và mục "Tiêu chí kết thúc giai đoạn" của từng giai đoạn. Giai đoạn chỉ chuyển `Xong` khi báo cáo kết thúc giai đoạn đã gửi chủ dự án (ghi đường dẫn hoặc mã PR của báo cáo vào cột cuối).

### 1.2. Số gói việc theo trạng thái

| Giai đoạn | Tổng | Chưa bắt đầu | Đang làm | Review | Xong |
|---|---|---|---|---|---|
| 2 | 13 | 13 | 0 | 0 | 0 |
| 3 | 27 | 27 | 0 | 0 | 0 |
| 4 | 11 | 11 | 0 | 0 | 0 |
| 5 | 5 | 5 | 0 | 0 | 0 |
| 6 | 5 | 5 | 0 | 0 | 0 |
| 7 | 4 | 4 | 0 | 0 | 0 |
| **Cộng** | **65** | **65** | **0** | **0** | **0** |
| Phát hiện `GD6-SUA-*` (mục 2.7) | 0 | 0 | 0 | 0 | 0 |

Bảng này cập nhật cùng commit với mọi thay đổi trạng thái ở mục 2 (TD-02).

### 1.3. Tài liệu và ADR mà gói việc phụ thuộc

Gói việc liệt kê ở cột cuối giữ `Chưa bắt đầu` cho tới khi dòng tương ứng có trạng thái **Đã duyệt** (`lo-trinh.md` mục 0, `../adr/README.md` mục 5 bước 3). Trạng thái ghi theo thực tế tại ngày cập nhật cuối của tài liệu này (2026-11-29); "Chưa có tệp" nghĩa là tại ngày đó tệp chưa tồn tại trong `docs/`.

#### 1.3.1. Tài liệu giai đoạn 1

| Tài liệu | Tệp | Trạng thái | Gói việc bị chặn khi chưa duyệt |
|---|---|---|---|
| Nguyên tắc làm việc | `docs/rules/00-nguyen-tac-lam-viec.md` | Dự thảo — chờ duyệt | Mọi gói |
| Quy ước đặt tên | `docs/rules/dat-ten.md` | Dự thảo — chờ duyệt | Mọi gói |
| Từ điển thuật ngữ | `docs/rules/tu-dien-thuat-ngu.md` | Dự thảo — chờ duyệt | Mọi gói |
| Kiến trúc backend | `docs/rules/kien-truc-backend.md` | Dự thảo — chờ duyệt | Mọi gói backend (`GD2-KHUNG-*`, `GD2-BB-*`, `GD2-KT-*`, `GD2-TK-01`, `GD3-*`, `GD4-BFF-01`) |
| Quy tắc API HTTP | `docs/rules/api.md` | Dự thảo — chờ duyệt | `GD2-BB-04`, `GD2-KT-02`, mọi gói `GD3-*` |
| Kiến trúc frontend | `docs/rules/kien-truc-frontend.md` | Chưa có tệp | `GD2-FE-01`, mọi gói `GD4-FE-*` |
| Quy tắc cơ sở dữ liệu | `docs/rules/csdl.md` | Chưa có tệp | `GD2-BB-03` và mọi gói phụ thuộc nó |
| Quy tắc nhật ký | `docs/rules/nhat-ky.md` | Chưa có tệp | `GD3-NHATKY-01`, `GD3-NHATKY-02` |
| Quy tắc xác thực (tên tệp do nhóm viết tài liệu xác thực chốt) | Chưa có tệp | Chưa có tệp | `GD3-DINHDANH-01` → `GD3-DINHDANH-09`, `GD4-BFF-01`, `GD4-FE-04` |
| Quy tắc bảo mật (ADR-0001 mục "Ranh giới với rules"; tên tệp do nhóm viết chốt) | Chưa có tệp | Chưa có tệp | `GD2-BB-05`, mọi gói mức model "Mạnh" |
| Ma trận đối chiếu cấp độ 3 (ADR-0001 quyết định 4) | Chưa có tệp | Chưa có tệp | `GD3-DINHDANH-02` (ngưỡng chính sách mật khẩu), `GD3-NHATKY-02` (số ngày giữ lại nhật ký), `GD6-CAPDO3-01` |
| Ma trận OWASP ASVS 5.0.0 Level 2 (ADR-0001 quyết định 4) | Chưa có tệp | Chưa có tệp | `GD6-ASVS-01` |
| Ma trận phân tách vai trò `QuanTriHeThong` / `QuanTriAnNinh` / `KiemToanVien` | Chưa có tệp | Chưa có tệp | `GD3-PHANQUYEN-01` |
| Lộ trình | `docs/ke-hoach/lo-trinh.md` | Dự thảo — chờ duyệt (phiên bản 1.2) | Mọi gói |
| Theo dõi tiến độ (tài liệu này) | `docs/ke-hoach/tien-do.md` | Dự thảo — chờ duyệt | Mọi gói |

#### 1.3.2. Bổ sung từ điển và `dat-ten.md` cần có trước khi viết mã

Nguồn: `kien-truc-backend.md` mục 16. Xử lý theo quy trình từ điển mục 6; tài liệu này chỉ theo dõi trạng thái, không đặt tên.

| Dòng mục 16 | Nội dung cần bổ sung | Trạng thái | Gói việc bị chặn |
|---|---|---|---|
| 1 | Tên bảng, cột outbox/inbox mỗi schema module | Chưa xử lý | `GD2-BB-03` |
| 2 | Bảng lưu `Idempotency-Key` mỗi schema module | Chưa xử lý | `GD2-BB-03`, `GD2-BB-04` |
| 3 | Enum loại lỗi, mã lỗi cho HTTP 500 và 403 | Chưa xử lý | `GD2-BB-01` |
| 4 | Mẫu tên handler domain event và integration event | Chưa xử lý | `GD2-BB-03` |
| 5 | Mẫu `I<TenModule>Api`/`<TenModule>Api` vào bảng 6.3 của `dat-ten.md` | Chưa xử lý | `GD2-BB-02`, `GD2-KT-01` |
| 6 | Tên ba port KTB-GT-08, abstraction outbox, mở rộng định nghĩa `Gui` | Chưa xử lý | `GD2-BB-02` |
| 7 | `Behavior` vào danh sách trắng | Chưa xử lý | `GD2-BB-02` |
| 8 | Tên thành viên `AggregateRoot` cho danh sách domain event | Chưa xử lý | `GD2-BB-01` |
| 9 | Sửa regex DT-NET-01 cho project test của module | Chưa xử lý | `GD2-KT-01` |
| 10 | Thư mục `Modules/<TenModule>/` trong project `*.IntegrationTests` | Chưa xử lý | `GD2-KT-01` |
| 11 | Khóa cấu hình cấp 1 `Bff` (DT-KHAC-06) | Chưa xử lý | `GD2-KT-02`, `GD4-BFF-01` |

#### 1.3.3. ADR đã có trong danh mục `docs/adr/README.md`

| ADR | Quyết định | Tệp | Trạng thái | Gói việc bị chặn khi chưa duyệt |
|---|---|---|---|---|
| ADR-0001 | Phạm vi tuân thủ cấp độ 3, OWASP ASVS 5.0 Level 2 | Có | Đề xuất | `GD6-ASVS-01`, `GD6-CAPDO3-01`; gián tiếp mọi gói mức "Mạnh" |
| ADR-0002 | Modular Monolith, một host API | Có | Đề xuất | `GD2-KHUNG-01` và mọi gói sau |
| ADR-0003 | Clean Architecture từng module, Vertical Slice trong Application | Có | Đề xuất | `GD2-KHUNG-01`, `GD2-BB-02`, `GD2-KT-01` |
| ADR-0004 | PostgreSQL, mỗi module một schema | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-BB-03` |
| ADR-0005 | OpenIddict tự host cùng ASP.NET Core Identity | Chưa có tệp | Đề xuất (trong danh mục) | `GD3-DINHDANH-03`, `GD3-DINHDANH-04`, `GD3-DINHDANH-07`, `GD4-FE-04` |
| ADR-0006 | BFF YARP, cookie HttpOnly/Secure/SameSite=Strict | Chưa có tệp | Đề xuất (trong danh mục) | `GD4-BFF-01` |
| ADR-0007 | Chỉ thư viện giấy phép mở dễ dãi, bảng thư viện được duyệt | Chưa có tệp | Đề xuất (trong danh mục) | Mọi gói thêm package (NTLV-CAM-12) |
| ADR-0008 | Mediator (martinothamar) | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-BB-02` |
| ADR-0009 | Riok.Mapperly | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-BB-02` |
| ADR-0010 | Outbox/Inbox tự viết, không message broker | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-BB-03` |
| ADR-0011 | Quartz.NET, job store PostgreSQL cluster | Chưa có tệp | Đề xuất (trong danh mục) | `GD3-TACVUNEN-01` |
| ADR-0012 | Băm mật khẩu PBKDF2-HMAC-SHA512 của Identity, số vòng nâng lên | Chưa có tệp | Đề xuất (trong danh mục) | `GD3-DINHDANH-01`, `GD3-DINHDANH-02` |
| ADR-0013 | Lưu trữ tệp qua giao diện S3, quét ClamAV | Chưa có tệp | Đề xuất (có điểm lệch cần duyệt — theo danh mục) | `GD2-KHUNG-02` (tài nguyên `minio`), `GD2-TK-01`, `GD3-TEPTIN-01` |
| ADR-0014 | Angular Material + CDK + Tailwind CSS v4 thay PrimeNG | Chưa có tệp | Đề xuất (lệch quyết định đã chốt — theo danh mục) | `GD2-FE-01` (qua CH-21) |
| ADR-0015 | Signal và SignalStore của @ngrx/signals | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-FE-01`, `GD4-FE-01` |
| ADR-0016 | Quy ước đặt tên tiếng Việt không dấu, từ điển kiểm tra tự động | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-KT-01`, `GD2-FE-01` |
| ADR-0017 | Lõi bằng package NuGet nội bộ, khung bằng template `dotnet new` | Chưa có tệp | Đề xuất (trong danh mục) | `GD7-GOI-01`, `GD7-TEMPLATE-01` |
| ADR-0018 | Docker Compose trên Linux, single-tenant | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-TK-01` |
| ADR-0019 | .NET Aspire chỉ cho môi trường dev | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-KHUNG-02` |
| ADR-0020 | Nhật ký chống sửa đổi: chỉ-thêm, trigger, số thứ tự liên tục, chuỗi băm | Chưa có tệp | Đề xuất (trong danh mục) | `GD3-NHATKY-01`, `GD3-NHATKY-02` |
| ADR-0021 | Khóa chính UUID v7 do ứng dụng sinh, Id kiểu mạnh | Chưa có tệp | Đề xuất (trong danh mục) | `GD2-BB-01` |

#### 1.3.4. ADR cần viết (chưa có trong danh mục)

Mỗi dòng là một quyết định mà `lo-trinh.md` hoặc NTLV-GP-03 yêu cầu ADR nhưng danh mục ADR chưa có. Agent quản lý giao viết ADR trước khi gói việc bị chặn được giao.

| Chủ đề ADR | Căn cứ yêu cầu ADR | Phương án tối thiểu phải so sánh | Gói việc bị chặn |
|---|---|---|---|
| Quản lý và xoay vòng khóa (Data Protection, khóa `FieldEncryption`, chứng thư ký/mã hóa token) | NTLV-GP-03 mục 4; `lo-trinh.md` `GD2-BB-05` | Khóa Data Protection lưu DB bảo vệ bằng chứng thư X.509 nạp từ tệp secret; lưu hệ thống tệp được mount; dịch vụ quản lý khóa ngoài (Vault…) qua interface | `GD2-BB-05`, `GD3-DINHDANH-03`, `GD4-BFF-01` |
| Cách lưu cây đơn vị (`DuongDanCay`) | NTLV-GP-03 mục 3 (tổ chức dữ liệu); `lo-trinh.md` `GD3-TOCHUC-01` | Extension `ltree`; materialized path dạng `text` + chỉ mục `text_pattern_ops`; bảng closure; truy vấn đệ quy `WITH RECURSIVE` | `GD3-TOCHUC-01` |
| Thư viện Xlsx | NTLV-GP-03 mục 2 (ClosedXML hay MiniExcel) | ClosedXML; MiniExcel (so sánh: bộ nhớ khi 10 000 dòng, đọc dạng stream, giấy phép) | `GD3-CAUHINH-02`, `GD3-NHATKY-02` |
| Công cụ sinh mã client TypeScript từ OpenAPI | NTLV-GP-03 mục 1; `lo-trinh.md` `GD2-FE-01` phạm vi 8 | Ít nhất hai công cụ giấy phép MIT/Apache/BSD, so sánh: chỉ sinh kiểu hay sinh cả client, tương thích `HttpClient`/`httpResource` của Angular | `GD2-FE-01` |
| Công cụ kiểm tra giấy phép package NuGet và npm trong CI | NTLV-GP-03 mục 1; `lo-trinh.md` CL-07, `GD2-CI-01` | Ít nhất hai công cụ cho mỗi hệ sinh thái; hoặc script tự viết đọc metadata giấy phép | `GD2-CI-01` |
| Thư viện gửi email SMTP | NTLV-GP-03 mục 1 — chỉ cần nếu bảng thư viện của ADR-0007 không chứa MailKit | MailKit; `System.Net.Mail.SmtpClient` (Microsoft khuyến nghị không dùng cho mã mới) | `GD3-THONGBAO-01` |
| Kiểm thử passkey ở integration test | NTLV-GP-03 mục 1 — chỉ cần nếu dùng thư viện test ngoài | Dữ liệu attestation cố định sinh một lần; thư viện authenticator giả lập (giấy phép MIT/Apache/BSD) | `GD3-DINHDANH-06` |
| Công cụ mã hóa bản sao lưu | NTLV-GP-03 mục 1, mục 4 (thuật toán mã hóa); `lo-trinh.md` `GD5-SAOLUU-01` | Ít nhất hai công cụ giấy phép mở, so sánh quản lý khóa và khả năng khôi phục khi mất một khóa | `GD5-SAOLUU-01` |
| Bộ công cụ quét bảo mật (Gitleaks, OSV-Scanner, Trivy, OWASP ZAP, CycloneDX, CodeQL) | NTLV-GP-03 mục 1 (GitHub Action/công cụ bên thứ ba); `lo-trinh.md` `GD6-QUET-01` | Với mỗi loại quét: công cụ nêu trong lộ trình và ít nhất một phương án thay thế; giấy phép; cách ghim phiên bản | `GD6-QUET-01` |
| Hình thức phân phối phần frontend dùng chung | NTLV-GP-03 mục 3, mục 5; CH-18 | Theo CH-18 | `GD7-GOI-01`, `GD7-TEMPLATE-01` |

## 2. Trạng thái gói việc

Cột "Phụ thuộc gói việc" chép từ `lo-trinh.md`; cột "Điều kiện chặn khác" gom CH (mục 4), ADR và tài liệu (mục 1.3) mà gói cần trước khi `Đang làm` (hoặc trước `Review` khi có ghi chú). Khi `lo-trinh.md` và bảng này lệch nhau, `lo-trinh.md` đúng và bảng được sửa ngay (TD-09).

### 2.1. Giai đoạn 2 — Bộ khung, Building Blocks và CI

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD2-KHUNG-01 | Cấu trúc monorepo và cấu hình build | Tiêu chuẩn | — (tài liệu giai đoạn 1 được duyệt, lần push đầu lên `main` đã thực hiện) | CH-01; ADR-0002, ADR-0003, ADR-0007, ADR-0016 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-KHUNG-02 | Host và .NET Aspire cho môi trường dev | Tiêu chuẩn | GD2-KHUNG-01 | ADR-0013, ADR-0019 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-01 | BuildingBlocks.Domain | Mạnh | GD2-KHUNG-01 | Mục 1.3.2 dòng 3, 8; ADR-0021 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-02 | BuildingBlocks.Application và Contracts | Mạnh | GD2-BB-01 | Mục 1.3.2 dòng 5, 6, 7; ADR-0008, ADR-0009 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-03 | BuildingBlocks.Infrastructure: lưu trữ, outbox, sự kiện | Mạnh | GD2-BB-02 | Mục 1.3.2 dòng 1, 2, 4; `csdl.md`; ADR-0004, ADR-0010 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-04 | BuildingBlocks.Api: pipeline HTTP | Mạnh | GD2-BB-03 | CH-20; `api.md` | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-05 | BuildingBlocks an ninh lõi | Mạnh | GD2-BB-04 | ADR quản lý và xoay vòng khóa (mục 1.3.4); quy tắc bảo mật | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-BB-06 | Quan sát, cache, tính năng | Tiêu chuẩn | GD2-BB-04 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-KT-01 | Test kiến trúc và test từ điển backend | Mạnh | GD2-BB-02 | Mục 1.3.2 dòng 9, 10; ADR-0016 | Chưa bắt đầu | — | — | — | — | — | Phải `Xong` trước khi bất kỳ gói `GD3-*` nào sang `Review` |
| GD2-KT-02 | Test đặt tên endpoint và OpenAPI | Tiêu chuẩn | GD2-BB-04, GD2-KT-01 | Mục 1.3.2 dòng 11 | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-FE-01 | Bộ khung frontend | Tiêu chuẩn | GD2-KHUNG-01 | CH-21; `kien-truc-frontend.md`; ADR-0015, ADR-0016; ADR công cụ sinh mã client (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD2-CI-01 | GitHub Actions | Tiêu chuẩn | GD2-KHUNG-01, GD2-FE-01 | ADR công cụ kiểm tra giấy phép package (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | Cấu hình bảo vệ nhánh do chủ dự án thực hiện |
| GD2-TK-01 | Docker và compose | Tiêu chuẩn | GD2-KHUNG-02, GD2-FE-01, GD2-CI-01 | ADR-0013, ADR-0018 | Chưa bắt đầu | — | — | — | — | — | — |

### 2.2. Giai đoạn 3 — Module backend lõi

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD3-CAUHINH-01 | Tham số hệ thống | Tiêu chuẩn | Giai đoạn 2 `Xong` | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-CAUHINH-02 | Danh mục và mục danh mục | Tiêu chuẩn | GD3-CAUHINH-01 | ADR thư viện Xlsx (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TACVUNEN-01 | Lập lịch, thực thi, lịch sử lần chạy | Tiêu chuẩn | Giai đoạn 2 `Xong` | ADR-0011 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TOCHUC-01 | Đơn vị và cây đơn vị | Tiêu chuẩn | Giai đoạn 2 `Xong`; GD3-CAUHINH-02 trước khi sang `Review` | ADR lưu cây đơn vị (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TOCHUC-02 | Hồ sơ người dùng | Mạnh | GD3-TOCHUC-01, GD3-PHANQUYEN-03, GD3-THONGBAO-01 | CH-02, CH-03 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TOCHUC-03 | Mục đích xử lý và sự đồng ý xử lý dữ liệu cá nhân | Mạnh | GD3-TOCHUC-02 | — (CH-04 là phần ngoài phạm vi, không chặn) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-NHATKY-01 | Ghi nhật ký kiểm toán và nhật ký an ninh chống sửa đổi | Mạnh | Giai đoạn 2 `Xong` | `nhat-ky.md`; ADR-0020 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-NHATKY-02 | Tra cứu, xuất, kiểm tra toàn vẹn | Mạnh | GD3-NHATKY-01, GD3-TACVUNEN-01, GD3-TEPTIN-01, GD3-CAUHINH-01 | ADR thư viện Xlsx (mục 1.3.4); ma trận cấp độ 3 (số ngày giữ lại) | Chưa bắt đầu | — | — | — | — | — | CH-05 là phần ngoài phạm vi, không chặn |
| GD3-THONGBAO-01 | Mẫu thông báo, gửi email và SMS | Tiêu chuẩn | Giai đoạn 2 `Xong`, GD3-TACVUNEN-01, GD3-CAUHINH-01 | CH-22; ADR-0007 có MailKit hoặc ADR thư viện SMTP (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-THONGBAO-02 | Thông điệp trong ứng dụng qua SignalR | Tiêu chuẩn | GD3-THONGBAO-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-THONGBAO-03 | Quản trị thông điệp | Tiêu chuẩn | GD3-THONGBAO-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TEPTIN-01 | Tải lên, quét malware, cách ly, tải xuống | Mạnh | Giai đoạn 2 `Xong`, GD3-CAUHINH-01, GD3-NHATKY-01 | CH-06; ADR-0013 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-TEPTIN-02 | Dọn dẹp tệp tạm và tệp đã xóa | Tiêu chuẩn | GD3-TEPTIN-01, GD3-TACVUNEN-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-PHANQUYEN-01 | Quyền hạn, nhóm quyền hạn, vai trò hệ thống | Mạnh | Giai đoạn 2 `Xong` | Ma trận phân tách vai trò | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-PHANQUYEN-02 | Vai trò và quyền hạn của vai trò | Mạnh | GD3-PHANQUYEN-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-PHANQUYEN-03 | Phân công vai trò, phạm vi dữ liệu, tách nhiệm vụ, đánh giá quyền | Mạnh | GD3-PHANQUYEN-02, GD3-TOCHUC-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-PHANQUYEN-04 | Mục menu | Tiêu chuẩn | GD3-PHANQUYEN-03 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-01 | Tài khoản và quản trị tài khoản | Mạnh | GD3-PHANQUYEN-03, GD3-TOCHUC-01, GD3-THONGBAO-01 | CH-02, CH-03, CH-07, CH-22; ADR-0012; quy tắc xác thực | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-02 | Chính sách mật khẩu, đổi mật khẩu, quên mật khẩu | Mạnh | GD3-DINHDANH-01 | CH-08, CH-09; ADR-0012; ma trận cấp độ 3 (ngưỡng mật khẩu) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-03 | Máy chủ OpenIddict và ứng dụng client OIDC | Mạnh | GD3-DINHDANH-01, GD3-TACVUNEN-01 | CH-10; ADR-0005; ADR quản lý và xoay vòng khóa (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-04 | Đăng nhập, đăng xuất, tạm khóa | Mạnh | GD3-DINHDANH-02, GD3-DINHDANH-03, GD3-PHANQUYEN-03, GD3-TOCHUC-03, GD3-NHATKY-01 | CH-09; ADR-0005 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-05 | MFA TOTP, recovery code, đặt lại MFA | Mạnh | GD3-DINHDANH-04 | CH-11 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-06 | Passkey (WebAuthn) | Mạnh | GD3-DINHDANH-05 | ADR kiểm thử passkey nếu dùng thư viện test ngoài (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-07 | Phiên đăng nhập, thiết bị, giới hạn phiên | Mạnh | GD3-DINHDANH-04, GD3-DINHDANH-05, GD3-TACVUNEN-01, GD3-THONGBAO-02 | CH-12, CH-13; ADR-0005 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-08 | Tài khoản dịch vụ và API key | Mạnh | GD3-DINHDANH-03, GD3-PHANQUYEN-03 | CH-14, CH-15, CH-16 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-DINHDANH-09 | Đăng nhập ngoài LDAP/AD (tùy chọn) | Mạnh | GD3-DINHDANH-05 | CH-23 | Chưa bắt đầu | — | — | — | — | — | — |
| GD3-KHOITAO-01 | Dữ liệu khởi tạo và tài khoản quản trị đầu tiên | Mạnh | Mọi gói `GD3-*` khác trừ GD3-NHATKY-02, GD3-THONGBAO-03, GD3-TEPTIN-02, GD3-DINHDANH-09 | — | Chưa bắt đầu | — | — | — | — | — | — |

### 2.3. Giai đoạn 4 — BFF và Frontend

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD4-BFF-01 | Host BFF | Mạnh | GD3-DINHDANH-03, GD3-DINHDANH-04, GD3-DINHDANH-07 | ADR-0006; mục 1.3.2 dòng 11; ADR quản lý và xoay vòng khóa | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-01 | Lõi frontend (core) | Mạnh | GD4-BFF-01, GD3-PHANQUYEN-04 | `kien-truc-frontend.md`; ADR-0015 | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-02 | Khung giao diện (layout) | Tiêu chuẩn | GD4-FE-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-03 | Thành phần dùng chung (shared) | Tiêu chuẩn | GD4-FE-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-04 | Màn hình xác thực và tự phục vụ tài khoản | Mạnh | GD4-FE-02, GD4-FE-03, GD3-DINHDANH-05, GD3-DINHDANH-06, GD3-DINHDANH-07, GD3-TOCHUC-03, GD3-THONGBAO-02 | ADR-0005; quy tắc xác thực | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-05 | Màn hình quản trị Định danh | Mạnh | GD4-FE-03, GD3-DINHDANH-01, GD3-DINHDANH-02, GD3-DINHDANH-03, GD3-DINHDANH-05, GD3-DINHDANH-07, GD3-DINHDANH-08; GD3-DINHDANH-09 cho phần gỡ liên kết đăng nhập ngoài | — | Chưa bắt đầu | — | — | — | — | — | Phần đăng nhập ngoài có thể là PR sau trên cùng mã gói |
| GD4-FE-06 | Màn hình quản trị Phân quyền | Tiêu chuẩn | GD4-FE-03, GD3-PHANQUYEN-04 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-07 | Màn hình quản trị Tổ chức | Tiêu chuẩn | GD4-FE-03, GD3-TOCHUC-03 | CH-02 (màn hình "người dùng" gộp) | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-08 | Màn hình Nhật ký | Tiêu chuẩn | GD4-FE-03, GD3-NHATKY-02 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-09 | Màn hình Cấu hình | Tiêu chuẩn | GD4-FE-03, GD3-CAUHINH-02 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD4-FE-10 | Màn hình Thông báo, Tệp tin, Tác vụ nền | Tiêu chuẩn | GD4-FE-03, GD3-THONGBAO-03, GD3-TEPTIN-01, GD3-TACVUNEN-01 | — | Chưa bắt đầu | — | — | — | — | — | — |

### 2.4. Giai đoạn 5 — Tích hợp và kiểm thử đầu-cuối

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD5-TICHHOP-01 | Môi trường tích hợp và hợp đồng liên module | Tiêu chuẩn | Giai đoạn 3 và 4 `Xong` | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD5-E2E-01 | Kịch bản Playwright cho luồng xác thực và an ninh | Mạnh | GD5-TICHHOP-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD5-E2E-02 | Kịch bản Playwright cho quản trị và nghiệp vụ hệ thống | Tiêu chuẩn | GD5-TICHHOP-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD5-CI-01 | e2e trong CI | Tiêu chuẩn | GD5-E2E-01, GD5-E2E-02 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD5-SAOLUU-01 | Sao lưu và kiểm thử khôi phục sao lưu | Tiêu chuẩn | GD5-TICHHOP-01 | ADR công cụ mã hóa bản sao lưu (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |

### 2.5. Giai đoạn 6 — Hardening bảo mật

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD6-ASVS-01 | Đánh giá theo OWASP ASVS Level 2 | Mạnh | Giai đoạn 5 `Xong` | Ma trận ASVS; ADR-0001 | Chưa bắt đầu | — | — | — | — | — | — |
| GD6-QUET-01 | Quét bằng công cụ | Mạnh | Giai đoạn 5 `Xong` | CH-17; ADR bộ công cụ quét bảo mật (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD6-PENTEST-01 | Kiểm thử xâm nhập theo kịch bản | Mạnh | GD6-QUET-01 | Phiên agent thực hiện chưa từng viết mã giai đoạn 3–4 | Chưa bắt đầu | — | — | — | — | — | — |
| GD6-HARDENING-01 | Cấu hình triển khai an toàn | Mạnh | GD6-ASVS-01 | — | Chưa bắt đầu | — | — | — | — | — | — |
| GD6-CAPDO3-01 | Hoàn thiện ma trận đối chiếu cấp độ 3 | Mạnh | GD6-ASVS-01, GD6-QUET-01, GD6-PENTEST-01, GD6-HARDENING-01, GD5-SAOLUU-01 | Ma trận cấp độ 3; ADR-0001 | Chưa bắt đầu | — | — | — | — | — | — |

### 2.6. Giai đoạn 7 — Đóng gói, template, module mẫu, tài liệu

| Mã | Tên gói việc | Mức model | Phụ thuộc gói việc | Điều kiện chặn khác | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|
| GD7-GOI-01 | Package nội bộ | Tiêu chuẩn | Giai đoạn 6 `Xong` | CH-18; ADR-0017; ADR phân phối frontend (mục 1.3.4) | Chưa bắt đầu | — | — | — | — | — | — |
| GD7-TEMPLATE-01 | Template `dotnet new` | Tiêu chuẩn | GD7-GOI-01 | ADR-0017 | Chưa bắt đầu | — | — | — | — | — | — |
| GD7-MODULEMAU-01 | Module nghiệp vụ mẫu | Tiêu chuẩn | GD7-TEMPLATE-01 | CH-19 | Chưa bắt đầu | — | — | — | — | — | — |
| GD7-TAILIEU-01 | Tài liệu tạo dự án mới và vận hành | Tiêu chuẩn | GD7-MODULEMAU-01 | Phiên agent kiểm tra tài liệu chưa từng tham gia dự án (nghiệm thu riêng) | Chưa bắt đầu | — | — | — | — | — | — |

### 2.7. Phát hiện cần sửa của giai đoạn 6 (`GD6-SUA-*`)

Mỗi yêu cầu ASVS chưa đáp ứng (`GD6-ASVS-01`), phát hiện quét mức High/Critical (`GD6-QUET-01`) và lỗ hổng pentest (`GD6-PENTEST-01`) được ghi một dòng với mã `GD6-SUA-<số ba chữ số>` tăng dần, không tái sử dụng. Mỗi phát hiện là một gói việc: cùng vòng đời (`lo-trinh.md` mục 1.1), cùng cổng chất lượng (mục 1.2), mức model "Mạnh", nhánh `gd6/sua-<số ba chữ số>`. Phát hiện được chấp nhận rủi ro thay vì sửa phải có dòng ở mục 3 do chủ dự án duyệt và giữ trạng thái `Xong` với ghi chú "Chấp nhận rủi ro — QD-<số>".

| Mã | Nguồn (gói và mục: số hiệu ASVS, mã luật công cụ, kịch bản pentest) | Mô tả phát hiện (kịch bản lỗi) | Mức (Chặn / Nghiêm trọng / Nhỏ) | Gói việc gây ra (nếu xác định được) | Trạng thái | Phiên viết | Phiên review | Nhánh / PR | Bắt đầu | Xong | Ghi chú |
|---|---|---|---|---|---|---|---|---|---|---|---|

Chưa có phát hiện (giai đoạn 6 chưa bắt đầu).

### 2.8. Nhật ký chuyển trạng thái

Một dòng cho mỗi lần một gói việc (kể cả `GD6-SUA-*`) đổi trạng thái (TD-02). Cột "Bằng chứng" ghi: mã PR, SHA commit cuối, đường dẫn nhận xét review (bước 2 hoặc 4 của NTLV-RV-01) hoặc lý do quay lại.

| Ngày | Mã gói | Từ | Sang | Người chuyển (phiên agent) | Bằng chứng |
|---|---|---|---|---|---|

Chưa có lần chuyển trạng thái nào (mọi gói đang `Chưa bắt đầu`).

## 3. Nhật ký quyết định phát sinh

Mỗi quyết định có mã `QD-<số ba chữ số>` tăng dần. "Người quyết định" là chủ dự án hoặc agent quản lý theo thẩm quyền ở NTLV-RV-06 và `00-nguyen-tac-lam-viec.md` mục 8 (quyết định thuộc phạm vi, quyết định đã chốt, ngoại lệ bảo mật, ưu tiên → chủ dự án). Quyết định chỉ có hiệu lực khi trạng thái là `Đã duyệt`. Các dòng QD-001 → QD-014 là quyết định đặt ra khi viết lộ trình ở giai đoạn 1, có hiệu lực khi chủ dự án duyệt `lo-trinh.md`.

| Mã | Ngày | Nguồn (gói việc, tài liệu, CH) | Quyết định | Lý do | Ảnh hưởng (tài liệu, gói việc phải sửa) | Người quyết định | Trạng thái |
|---|---|---|---|---|---|---|---|
| QD-001 | 2026-11-28 | `lo-trinh.md` mục 0, 2 | Chia giai đoạn 2 → 7 thành 65 gói việc mã `GD<n>-<NHÓM>-<số>`; mỗi gói một nhánh `gd<n>/<nhom>-<số>` và một hoặc nhiều PR liên tiếp | Gói đủ nhỏ để một agent viết và một agent khác review đối kháng trong một vòng; mã gói dùng làm khóa liên kết giữa lộ trình, tiến độ, nhánh, PR | `lo-trinh.md`, tài liệu này | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-002 | 2026-11-28 | `lo-trinh.md` CL-08 | Ngưỡng độ phủ dòng ≥ 80% cho project `*.Domain`, `*.Application` mà gói chạm tới; chỉ hạ được bằng quyết định chủ dự án duyệt (NTLV-CAM-14) | Rules chưa có ngưỡng; 80% đủ buộc test các nhánh lỗi nghiệp vụ mà không ép test mã tầm thường | `GD2-CI-01` cấu hình chặn trong CI | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-003 | 2026-11-28 | `lo-trinh.md` mục 1.4 | Hai mức model: "Mạnh" cho gói chạm xác thực, phiên, token, MFA, mật mã, phân quyền, nhật ký chống sửa đổi, dữ liệu cá nhân, tệp tải lên, BFF, hạ tầng dùng chung, hardening; "Tiêu chuẩn" cho các gói không thuộc nhóm trên | Sai sót ở khu vực nhạy cảm hoặc ở building block dùng chung lan ra mọi module và khó phát hiện bằng test | Cột "Mức model" ở mục 2 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-004 | 2026-11-29 | Đối chiếu `lo-trinh.md` 1.1 với `00-nguyen-tac-lam-viec.md` NTLV-RV-05 | Mức finding dùng thống nhất Chặn / Nghiêm trọng / Nhỏ theo NTLV-RV-05 (bỏ Chặn / Nên sửa / Góp ý của lộ trình 1.1); bước mục 1.3 của lộ trình đánh số cố định để khớp chỗ rules dẫn chiếu | `docs/rules/` có thứ tự ưu tiên cao hơn lộ trình (`lo-trinh.md` mục 0) | `lo-trinh.md` 1.2 (mục 1.1, 1.3, CL-09) | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-005 | 2026-11-29 | `lo-trinh.md` `GD3-DINHDANH-01`, `-03`, `-07` | Thu hồi token và phiên khi khóa, xóa, đặt lại mật khẩu tài khoản, đặt lại MFA: `GD3-DINHDANH-01` đổi security stamp và phát domain event; handler thu hồi refresh token/authorization ở `GD3-DINHDANH-03`; handler thu hồi `PhienDangNhap` ở `GD3-DINHDANH-07`; nghiệm thu phía BFF ở `GD4-BFF-01` | Bản 1.1 đặt nghiệm thu thu hồi token vào gói chạy trước khi OpenIddict và phiên tồn tại — không kiểm chứng được | `lo-trinh.md` 1.2; phụ thuộc `GD3-DINHDANH-07` thêm `GD3-DINHDANH-05` | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-006 | 2026-11-29 | `lo-trinh.md` `GD3-TOCHUC-01`, `-02` | Điều kiện "chặn `XoaDonVi` khi còn hồ sơ người dùng công tác tại đơn vị" chuyển từ `GD3-TOCHUC-01` sang `GD3-TOCHUC-02` | `HoSoNguoiDung` chỉ có từ `GD3-TOCHUC-02` | `lo-trinh.md` 1.2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-007 | 2026-11-29 | `lo-trinh.md` `GD3-PHANQUYEN-03` | Khi đơn vị bị xóa: phân công vai trò áp dụng tại đơn vị **không** bị xóa tự động; bộ đánh giá quyền loại đơn vị đã xóa khỏi tập đơn vị được phép; cache quyền hạn liên quan bị xóa; khôi phục đơn vị thì phân công có hiệu lực trở lại | Giữ được lịch sử phân công và khôi phục được nguyên trạng; không để quyền "treo" trên đơn vị đã xóa | `lo-trinh.md` 1.2 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-008 | 2026-11-28 | `lo-trinh.md` `GD3-DINHDANH-01` | Base không có tự đăng ký tài khoản; quản trị viên không đặt và không thấy mật khẩu của người khác — tạo tài khoản và đặt lại mật khẩu đều gửi liên kết dùng một lần tới email | Hệ thống cấp độ 3 cấp tài khoản theo quy trình quản lý; mật khẩu chỉ người dùng biết | `GD3-DINHDANH-01`, `GD3-KHOITAO-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-009 | 2026-11-28 | `lo-trinh.md` `GD3-DINHDANH-03` | Access token mặc định 5 phút; không đưa danh sách quyền hạn vào token, Api tự đánh giá qua PhanQuyen mỗi request (có cache, xóa khi thay đổi) | Thay đổi quyền và thu hồi có hiệu lực ngay, token nhỏ; thời hạn ngắn giới hạn cửa sổ dùng token đã bị thu hồi | `GD3-DINHDANH-03`, `GD3-PHANQUYEN-03`, `GD4-BFF-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình và ADR-0005 |
| QD-010 | 2026-11-28 | `lo-trinh.md` `GD3-CAUHINH-02`, `GD3-NHATKY-02` | Giới hạn nhập Xlsx 5 MB và 10 000 dòng, ghi toàn bộ hoặc không ghi dòng nào; xuất nhật ký chạy nền khi vượt 10 000 bản ghi; truy vấn nhật ký tối đa 93 ngày mỗi lần | Chặn từ chối dịch vụ do tệp/truy vấn lớn; 93 ngày phủ một quý | `GD3-CAUHINH-02`, `GD3-NHATKY-02` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-011 | 2026-11-28 | `lo-trinh.md` `GD3-DINHDANH-06`, `GD3-DINHDANH-09` | Feature flag `DinhDanh.Passkey` mặc định bật; `DinhDanh.DangNhapLdap` mặc định tắt | Nguyên tắc "mặc định an toàn" của ADR-0001 quyết định 5: passkey tăng an ninh nên bật; LDAP mở thêm bề mặt tấn công nên chỉ bật khi đơn vị triển khai cấu hình | `GD3-DINHDANH-06`, `GD3-DINHDANH-09`, ma trận cấp độ 3 | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-012 | 2026-11-28 | `lo-trinh.md` `GD3-KHOITAO-01` | Khởi tạo hệ thống bằng lệnh dòng lệnh của host Api (không có endpoint HTTP); tạo hai tài khoản khác nhau giữ `QuanTriAnNinh` và `QuanTriHeThong`; bắt buộc đổi mật khẩu và đăng ký MFA ở lần đăng nhập đầu; lệnh bị từ chối khi đã có tài khoản quản trị | Không để lộ endpoint khởi tạo trên mạng; tuân thủ tách nhiệm vụ ngay từ đầu | `GD3-KHOITAO-01`, `GD7-TAILIEU-01` | Agent quản lý (đề xuất) | Đề xuất — chờ chủ dự án duyệt cùng lộ trình |
| QD-013 | 2026-11-29 | `lo-trinh.md` mục 0 | Mọi thư viện, công cụ, GitHub Action, image cơ sở nêu tên trong lộ trình vẫn cần nằm trong bảng thư viện được duyệt của ADR-0007 hoặc có ADR riêng trước khi gói chuyển `Đang làm`; công cụ sinh mã client của `GD2-FE-01` chọn bằng ADR thay vì chọn trong gói | NTLV-GP-03 mục 1 bắt buộc ADR trước khi viết mã phụ thuộc thư viện; bản 1.1 cho phép chọn trong gói, trái rules | `lo-trinh.md` 1.2; mục 1.3.4 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |
| QD-014 | 2026-11-29 | `lo-trinh.md` mục 2 | Đường găng tính lại theo cột "Phụ thuộc": thêm `GD2-BB-04`, `GD3-PHANQUYEN-01`, `GD3-PHANQUYEN-02`, `GD3-DINHDANH-05`, `GD3-DINHDANH-07`, `GD4-FE-02`, `GD5-CI-01`, nhánh giai đoạn 6 và toàn bộ giai đoạn 7 | Bản 1.1 bỏ sót các gói này nên ưu tiên giao việc sai | `lo-trinh.md` 1.2 mục 2 | Agent quản lý | Đã áp dụng vào dự thảo — chờ chủ dự án duyệt cùng lộ trình |

## 4. Câu hỏi mở

Mỗi câu hỏi theo NTLV-KK-04: bối cảnh, câu hỏi một ý, đã tìm hiểu, phương án, đề xuất, ảnh hưởng. "Người quyết" là chủ dự án với câu hỏi thuộc quyết định đã chốt, phạm vi, ngoại lệ bảo mật, thuật ngữ từ điển; là agent quản lý với câu hỏi kỹ thuật thuần trong phạm vi rules. Câu hỏi đòi thuật ngữ mới đi theo quy trình từ điển mục 6 sau khi có kết luận.

### 4.1. Bảng tổng hợp

| Mã | Chủ đề | Người quyết | Trạng thái | Gói việc bị chặn |
|---|---|---|---|---|
| CH-01 | Giấy phép SonarAnalyzer.CSharp | Chủ dự án | Mở | GD2-KHUNG-01 |
| CH-02 | Cách tạo hồ sơ người dùng khi tạo tài khoản | Chủ dự án | Mở | GD3-TOCHUC-02, GD3-DINHDANH-01, GD4-FE-07 |
| CH-03 | Hình thức endpoint xem đầy đủ dữ liệu cá nhân | Agent quản lý (tên mới: chủ dự án) | Mở | GD3-TOCHUC-02, GD3-DINHDANH-01 |
| CH-04 | Quy trình yêu cầu của chủ thể dữ liệu cá nhân | Chủ dự án | Mở | Không chặn (ngoài phạm vi `GD3-TOCHUC-03`) |
| CH-05 | Lưu trữ nhật ký quá thời hạn giữ lại | Chủ dự án | Mở | Không chặn (ngoài phạm vi `GD3-NHATKY-02`) |
| CH-06 | Kiểm tra quyền tải xuống tệp gắn đối tượng sở hữu | Chủ dự án (thay đổi kiến trúc) | Mở | GD3-TEPTIN-01 |
| CH-07 | Bước yêu cầu gửi mã/liên kết xác nhận email, số điện thoại | Chủ dự án (thuật ngữ) | Mở | GD3-DINHDANH-01 |
| CH-08 | Đường dẫn tài nguyên chỉ có một bản ghi | Chủ dự án (quy tắc API) | Mở | GD3-DINHDANH-02 |
| CH-09 | Đường dẫn và tên slice cho luồng ẩn danh và bước đăng nhập tương tác | Chủ dự án (thuật ngữ, quy tắc API) | Mở | GD3-DINHDANH-02, GD3-DINHDANH-04, GD4-FE-04 |
| CH-10 | Tài khoản dịch vụ: API key, client credentials hay cả hai | Chủ dự án | Mở | GD3-DINHDANH-03 |
| CH-11 | Chia hai bước đăng ký TOTP thành slice | Chủ dự án (thuật ngữ) | Mở | GD3-DINHDANH-05 |
| CH-12 | Thông báo đăng nhập từ thiết bị mới | Chủ dự án (thuật ngữ) | Mở | GD3-DINHDANH-07 |
| CH-13 | Tham số thời gian tồn tại tối đa của phiên và số phiên đồng thời | Chủ dự án (thuật ngữ, giá trị mặc định) | Mở | GD3-DINHDANH-07 |
| CH-14 | Cặp động từ ngừng/cho phép tài khoản dịch vụ | Chủ dự án (thuật ngữ) | Mở | GD3-DINHDANH-08 |
| CH-15 | Đường dẫn tạo API key | Agent quản lý | Mở | GD3-DINHDANH-08 |
| CH-16 | Header truyền API key | Chủ dự án (quy tắc API) | Mở | GD3-DINHDANH-08 |
| CH-17 | Điều kiện dùng CodeQL | Chủ dự án | Mở | GD6-QUET-01 |
| CH-18 | Hình thức phân phối frontend dùng chung | Chủ dự án | Mở | GD7-GOI-01, GD7-TEMPLATE-01 |
| CH-19 | Module nghiệp vụ mẫu | Chủ dự án | Mở | GD7-MODULEMAU-01 |
| CH-20 | Mã HTTP khi thiếu/không khớp `If-Match` | Chủ dự án (mâu thuẫn hai tài liệu rules) | Mở | GD2-BB-04 và mọi gói sau |
| CH-21 | Thư viện thành phần giao diện: PrimeNG hay Angular Material | Chủ dự án (lệch quyết định đã chốt) | Mở | GD2-FE-01 |
| CH-22 | Thông điệp chứa liên kết bí mật | Chủ dự án (cơ chế bảo mật) | Mở | GD3-THONGBAO-01, GD3-DINHDANH-01 |
| CH-23 | Máy chủ LDAP dùng trong integration test | Chủ dự án (giấy phép) | Mở | GD3-DINHDANH-09 |

### 4.2. Chi tiết

#### CH-01 — Giấy phép SonarAnalyzer.CSharp

- **Bối cảnh:** Bản tóm tắt quyết định đề xuất SonarAnalyzer.CSharp nhưng đồng thời chốt "chỉ giấy phép MIT/Apache/BSD". `00-nguyen-tac-lam-viec.md` mục 10 dùng rule Sonar `S1135`, `S1134`, `S3717` (NTLV-CAM-01) và `lo-trinh.md` `GD2-KHUNG-01` phạm vi 5 nhắc thêm `S108`, `S2486`.
- **Câu hỏi:** Có được dùng SonarAnalyzer.CSharp không?
- **Đã tìm hiểu:** Giấy phép SonarAnalyzer.CSharp không thuộc MIT/Apache/BSD (các bản cũ LGPL-3.0; các bản mới công bố theo giấy phép source-available của Sonar). Giấy phép của phiên bản cụ thể phải được xác minh trên trang package ở nuget.org khi trả lời (NTLV-KK-02).
- **Phương án:** (A) Ngoại lệ có duyệt: analyzer chỉ chạy lúc build, không phân phối trong sản phẩm, ghi trong ADR-0007. (B) Không dùng: `S3717` thay bằng `T:System.NotImplementedException` trong `BannedSymbols.txt`; `S1135`/`S1134` thay bằng test quét mã nguồn (đã có trong `00-nguyen-tac-lam-viec.md` mục 10 cho `deploy/`, `.github/`) mở rộng cho `src/`; `S108`, `S2486` (khối rỗng, catch nuốt lỗi) thay bằng rule tương đương của Roslynator/Meziantou nếu tồn tại (xác minh mã rule ở phiên bản dùng) hoặc test Roslyn trong `BaseAuth.ArchitectureTests`.
- **Đề xuất:** (B) — giữ đúng ràng buộc giấy phép đã chốt; chi phí là vài test Roslyn tự viết, không giảm mức kiểm tra.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD2-KHUNG-01` không chốt được tập analyzer, toàn bộ giai đoạn 2 chờ.
- **Kết luận:** —

#### CH-02 — Cách tạo hồ sơ người dùng khi tạo tài khoản

- **Bối cảnh:** `TaiKhoan` thuộc DinhDanh, `HoSoNguoiDung` (họ tên, đơn vị công tác) thuộc ToChuc; phạm vi dữ liệu của `LayDanhSachTaiKhoan` dựa trên đơn vị công tác (`GD3-DINHDANH-01` phạm vi 2). Giao tiếp liên module chỉ qua contract và integration event (KTB-GT-01).
- **Câu hỏi:** Hồ sơ người dùng được tạo bằng cơ chế nào khi quản trị viên tạo tài khoản?
- **Đã tìm hiểu:** KTB-GT-01 → KTB-GT-08 không cho giao dịch phân tán; DT-TRON-05 cấm lưu trùng dữ liệu giữa hai module.
- **Phương án:** (A) `TaoTaiKhoan` nhận thêm `HoTen`, `DonViCongTacId` (kiểm tra đơn vị trong phạm vi dữ liệu qua `IToChucApi`), phát `TaiKhoanDaTaoIntegrationEvent` mang hai giá trị này; ToChuc tạo hồ sơ khi xử lý sự kiện (nhất quán sau, qua outbox). (B) Frontend gọi tuần tự `TaoTaiKhoan` rồi `TaoHoSoNguoiDung` (thêm permission code `ToChuc.HoSoNguoiDung.Tao`); lỗi ở bước hai để lại tài khoản không có hồ sơ. (C) ToChuc là nơi tạo "người dùng", DinhDanh tạo tài khoản khi nhận sự kiện.
- **Đề xuất:** (A) — một thao tác của quản trị viên, không có trạng thái lỗi giữa chừng mà người dùng phải dọn, đúng kênh giao tiếp đã chốt; khoảng trễ nhất quán chỉ là thời gian phát outbox.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-TOCHUC-02`, `GD3-DINHDANH-01`, `GD4-FE-07` không bắt đầu được.
- **Kết luận:** —

#### CH-03 — Hình thức endpoint xem đầy đủ dữ liệu cá nhân

- **Bối cảnh:** `ToChuc.HoSoNguoiDung.XemDayDu`, `DinhDanh.TaiKhoan.XemDayDu` ghi sự kiện an ninh `XemDayDuDuLieuCaNhan` mỗi lần dùng. Từ điển mục 3.10: `XemDayDu` không có đoạn URL. DT-QH-04: mỗi endpoint yêu cầu đúng một permission code.
- **Câu hỏi:** Xem đầy đủ là endpoint riêng hay tham số trên endpoint xem?
- **Phương án:** (A) Endpoint riêng (một endpoint — một permission code, đúng DT-QH-04); cần đoạn URL và tên slice mới cho từ điển. (B) Tham số truy vấn trên `GET .../{id}` — một endpoint đòi hai permission code tùy tham số, trái DT-QH-04.
- **Đề xuất:** (A); đoạn URL và tên slice do chủ từ điển đặt theo từ điển mục 6.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-TOCHUC-02`, `GD3-DINHDANH-01` thiếu một use case.
- **Kết luận:** —

#### CH-04 — Quy trình yêu cầu của chủ thể dữ liệu cá nhân

- **Bối cảnh:** `GD3-TOCHUC-03` chỉ có mục đích xử lý và sự đồng ý; quyền của chủ thể dữ liệu theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP (yêu cầu cung cấp, chỉnh sửa, xóa, hạn chế xử lý dữ liệu) để ngoài phạm vi.
- **Câu hỏi:** Base có cung cấp quy trình tiếp nhận và xử lý yêu cầu của chủ thể dữ liệu không?
- **Đã tìm hiểu:** Điều khoản cụ thể và thời hạn phản hồi phải được tra từ văn bản gốc trước khi thiết kế (NTLV-KK-02); chưa tra trong giai đoạn 1.
- **Phương án:** (A) Thêm gói `GD3-TOCHUC-04` (tiếp nhận yêu cầu tự phục vụ, hàng đợi xử lý cho quản trị viên, hạn xử lý, nhật ký) — cần thuật ngữ mới. (B) Base không cung cấp; ma trận cấp độ 3 ghi là trách nhiệm đơn vị triển khai/dự án.
- **Đề xuất:** (A) — mọi dự án dùng base đều xử lý dữ liệu cá nhân của người dùng hệ thống; làm một lần ở base đúng mục tiêu tái sử dụng. Cần chủ dự án xác nhận vì mở rộng phạm vi.
- **Ảnh hưởng nếu chưa có câu trả lời:** Không chặn gói nào; nếu chọn (A) phải thêm gói vào lộ trình và mục 2.2.
- **Kết luận:** —

#### CH-05 — Lưu trữ nhật ký quá thời hạn giữ lại

- **Bối cảnh:** Bảng nhật ký chỉ cho `INSERT` (`GD3-NHATKY-01`); tham số số ngày giữ lại có ở `GD3-NHATKY-02`.
- **Câu hỏi:** Khi bản ghi nhật ký vượt thời hạn giữ lại, base làm gì?
- **Phương án:** (A) Không bao giờ xóa trong base; tài liệu vận hành hướng dẫn phân vùng bảng theo tháng và lưu trữ ngoài do đơn vị triển khai thực hiện. (B) Tác vụ nền xuất phân đoạn quá hạn ra tệp có chữ ký/băm lưu qua TepTin, ghi "mốc neo" băm cuối để chuỗi băm phần còn lại vẫn kiểm được, rồi xóa bằng role riêng. (C) Phân vùng bảng theo tháng trong base, tách phân vùng quá hạn bằng role migration.
- **Đề xuất:** (A) nếu ma trận cấp độ 3 chỉ quy định thời hạn tối thiểu; (B) nếu ma trận yêu cầu chủ động lưu trữ/hủy — quyết định sau khi ma trận cấp độ 3 có tệp.
- **Ảnh hưởng nếu chưa có câu trả lời:** Không chặn; nếu chọn (B) hoặc (C) thêm gói vào giai đoạn 3.
- **Kết luận:** —

#### CH-06 — Kiểm tra quyền tải xuống tệp gắn đối tượng sở hữu

- **Bối cảnh:** `TaiXuongTep` chỉ đòi `TepTin.Tep.TaiXuong`; nếu không kiểm tra quyền trên đối tượng sở hữu (`LoaiDoiTuong`, `DoiTuongId`), chủ thể có quyền hạn này tải được tệp của đối tượng ngoài phạm vi dữ liệu (IDOR).
- **Câu hỏi:** Cơ chế nào kiểm tra chủ thể được xem đối tượng sở hữu tệp?
- **Phương án:** (A) Port mới trong Building Blocks: module sở hữu đăng ký bộ kiểm tra quyền theo `LoaiDoiTuong`; TepTin gọi trước khi trả tệp (thay đổi kiến trúc → ADR theo NTLV-GP-03 mục 3). (B) Tải xuống chỉ qua endpoint của module sở hữu (tài nguyên con của đối tượng), module đó kiểm quyền rồi gọi contract TepTin lấy luồng nội dung; endpoint `TaiXuongTep` của TepTin chỉ cho tệp không gắn đối tượng (tệp tạm của chính chủ thể). (C) URL ký trước thời hạn ngắn do module sở hữu cấp.
- **Đề xuất:** (B) — quyền trên đối tượng nằm đúng module sở hữu, không thêm kênh giao tiếp liên module mới, không để TepTin biết quy tắc của module khác. Cần chủ dự án duyệt vì đổi hình dạng API của `GD3-TEPTIN-01`.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-TEPTIN-01` không bắt đầu được.
- **Kết luận:** —

#### CH-07 — Bước yêu cầu gửi mã/liên kết xác nhận email, số điện thoại

- **Bối cảnh:** `GD3-DINHDANH-01` phạm vi 12 có `XacNhanEmailCuaToi`, `XacNhanSoDienThoaiCuaToi` (bước nộp mã/liên kết). Bước yêu cầu hệ thống gửi mã/liên kết chưa có tên: động từ `Gui` của từ điển chỉ định nghĩa cho thông điệp; khái niệm "mã xác nhận" chưa có.
- **Câu hỏi:** Tên slice, đoạn URL và thuật ngữ cho bước yêu cầu gửi mã/liên kết xác nhận là gì?
- **Phương án:** (A) Thêm khái niệm mã xác nhận và slice dạng `Gui<KhaiNiem>CuaToi` dưới `cua-toi/email`, `cua-toi/so-dien-thoai`. (B) Gộp: `XacNhan…` nhận tham số bước (gửi/nộp) — một slice hai hành vi, khó kiểm tra quyền và rate limit riêng.
- **Đề xuất:** (A); tên cụ thể do chủ từ điển đặt theo từ điển mục 6.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-01` thiếu use case xác nhận.
- **Kết luận:** —

#### CH-08 — Đường dẫn tài nguyên chỉ có một bản ghi

- **Bối cảnh:** `ChinhSachMatKhau` có đúng một bản ghi; `GD3-DINHDANH-02` dùng `GET`/`PUT /api/v1/dinh-danh/chinh-sach-mat-khau` không có `{id}`. `dat-ten.md` DT-API-01/02 và `api.md` chưa có quy tắc cho tài nguyên đơn.
- **Câu hỏi:** Có thêm quy tắc "tài nguyên đơn" (không `{id}`, `PUT` vẫn bắt buộc `If-Match`, không `POST`/`DELETE`) vào `dat-ten.md`/`api.md` không?
- **Phương án:** (A) Thêm quy tắc tài nguyên đơn kèm test DT-API tương ứng. (B) Giữ `{id}` cố định do seed sinh, client phải lấy Id trước.
- **Đề xuất:** (A) — đúng ngữ nghĩa, client không phụ thuộc Id ngẫu nhiên giữa các bản cài đặt.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-02` không bắt đầu được.
- **Kết luận:** —

#### CH-09 — Đường dẫn và tên slice cho luồng ẩn danh và bước đăng nhập tương tác

- **Bối cảnh:** Quên mật khẩu (yêu cầu liên kết; đặt mật khẩu qua liên kết), đặt mật khẩu lần đầu và các bước đăng nhập (mật khẩu, MFA, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc) là luồng chưa xác thực hoặc xác thực một phần. DT-API-10 chỉ định nghĩa `cua-toi` cho chủ thể đã xác thực; KTB-HOST-03 yêu cầu danh sách endpoint công khai.
- **Câu hỏi:** Đường dẫn, tên slice và cách đánh dấu endpoint công khai cho các bước trên là gì?
- **Phương án:** (A) Endpoint API JSON dưới `/api/v1/dinh-danh/…` cho Angular gọi qua BFF, danh sách công khai trong lớp hằng của DinhDanh. (B) Trang do máy chủ định danh render (không qua Angular), endpoint theo DT-API-07.
- **Đề xuất:** Theo ADR-0005 (nơi đặt giao diện đăng nhập); sau khi ADR-0005 chốt, tên slice và đoạn URL đưa vào từ điển.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-02`, `GD3-DINHDANH-04`, `GD4-FE-04` không bắt đầu được.
- **Kết luận:** —

#### CH-10 — Tài khoản dịch vụ: API key, client credentials hay cả hai

- **Bối cảnh:** Bản tóm tắt quyết định ghi "tài khoản dịch vụ/API key"; `GD3-DINHDANH-03` có client credentials "theo CH-10"; `GD3-DINHDANH-08` cài API key.
- **Câu hỏi:** Tài khoản dịch vụ xác thực bằng API key, bằng OAuth client credentials, hay cả hai?
- **Phương án:** (A) Chỉ API key (theo quyết định đã chốt); tắt grant client credentials. (B) Chỉ client credentials (token ngắn hạn, theo chuẩn OAuth). (C) Cả hai, đơn vị triển khai chọn.
- **Đề xuất:** (A) — đúng quyết định đã chốt, một đường xác thực máy để kiểm thử và hardening; API key có hạn dùng bắt buộc và lưu băm. Chuyển sang (B) chỉ qua ADR.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-03` không chốt được cấu hình grant.
- **Kết luận:** —

#### CH-11 — Chia hai bước đăng ký TOTP thành slice

- **Bối cảnh:** `DangKyTotpCuaToi` gồm sinh khóa bí mật và xác nhận bằng mã đúng.
- **Câu hỏi:** Một slice hai bước hay hai slice; tên slice và đoạn URL của bước xác nhận?
- **Phương án:** (A) Hai slice: `DangKyTotpCuaToi` (sinh khóa, trạng thái chờ xác nhận) và slice xác nhận dùng động từ `XacNhan` (cần mở rộng định nghĩa `XacNhan` trong từ điển cho yếu tố xác thực). (B) Một slice nhận tham số bước.
- **Đề xuất:** (A) — mỗi slice một hành vi, rate limit và test riêng.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-05` không bắt đầu được.
- **Kết luận:** —

#### CH-12 — Thông báo đăng nhập từ thiết bị mới

- **Bối cảnh:** `GD3-DINHDANH-07` phạm vi 2 gửi thông điệp khi đăng nhập từ thiết bị mới; từ điển chưa có mã mẫu thông báo và khái niệm này.
- **Câu hỏi:** Mã mẫu thông báo (DT-KHAC-04) và thuật ngữ cho "đăng nhập từ thiết bị mới"; có thêm `LoaiSuKien` riêng không?
- **Phương án:** (A) Thêm mã mẫu thông báo của DinhDanh và thuật ngữ; không thêm `LoaiSuKien` (đã có `DangNhapThanhCong`, ghi thêm cờ thiết bị mới). (B) Thêm cả `LoaiSuKien` riêng để lọc nhật ký an ninh.
- **Đề xuất:** (A); tên do chủ từ điển đặt.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-07` thiếu một phần phạm vi; `GD3-THONGBAO-01` thiếu một mẫu seed (thêm khi có kết luận).
- **Kết luận:** —

#### CH-13 — Tham số thời gian tồn tại tối đa của phiên và số phiên đồng thời

- **Bối cảnh:** `GD3-DINHDANH-07` phạm vi 4; từ điển chưa có hai mã tham số hệ thống.
- **Câu hỏi:** Mã tham số (DT-KHAC-02) và giá trị mặc định của thời gian tồn tại tối đa phiên và số phiên đồng thời tối đa trên một tài khoản?
- **Phương án:** Tên theo mẫu của `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`; giá trị mặc định lấy từ ma trận cấp độ 3 (khi có tệp) hoặc do chủ dự án đặt.
- **Đề xuất:** Đặt tên theo mẫu trên; giá trị mặc định theo ma trận cấp độ 3.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-07` không bắt đầu được.
- **Kết luận:** —

#### CH-14 — Cặp động từ ngừng/cho phép tài khoản dịch vụ

- **Bối cảnh:** Từ điển mục 3.10 định nghĩa `Khoa` là "khóa thủ công một tài khoản/tài khoản dịch vụ để ngừng sử dụng", `MoKhoa` là "gỡ trạng thái khóa hoặc tạm khóa"; `KichHoat`/`HuyKichHoat` là "bật/tắt sử dụng đối tượng".
- **Câu hỏi:** Dùng `Khoa`/`MoKhoa` hay `KichHoat`/`HuyKichHoat` cho tài khoản dịch vụ?
- **Đề xuất:** `Khoa`/`MoKhoa` — khớp định nghĩa hiện có của từ điển và thống nhất với tài khoản người dùng; permission code `DinhDanh.TaiKhoanDichVu.Khoa`, `DinhDanh.TaiKhoanDichVu.MoKhoa`.
- **Ảnh hưởng nếu chưa có câu trả lời:** Danh sách permission code đóng của `GD3-DINHDANH-08` chưa chốt.
- **Kết luận:** —

#### CH-15 — Đường dẫn tạo API key

- **Bối cảnh:** `GD3-DINHDANH-08` phạm vi 8; `LayDanhSachApiKey` dùng tài nguyên con `/tai-khoan-dich-vu/{taiKhoanDichVuId}/api-key`, `ThuHoiApiKey` dùng `/api-key/{id}/thu-hoi`.
- **Câu hỏi:** Tạo API key là `POST /api/v1/dinh-danh/tai-khoan-dich-vu/{taiKhoanDichVuId}/api-key` hay `POST /api/v1/dinh-danh/api-key` với `taiKhoanDichVuId` trong thân?
- **Đề xuất:** Tài nguyên con (cùng dạng với `LayDanhSachApiKey`), tên slice `TaoApiKey`; phải đúng DT-API-01/02 hiện hành.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-08` thiếu một use case.
- **Kết luận:** —

#### CH-16 — Header truyền API key

- **Bối cảnh:** API key chỉ chấp nhận ở `BaseAuth.Api`; tên header là hằng của `HttpHeaderNames` (DT-API-06, API-16).
- **Câu hỏi:** `Authorization` với scheme riêng hay header riêng?
- **Phương án:** (A) `Authorization: ApiKey <giá trị>` — đi qua cơ chế lọc log header `Authorization` đã có ở `GD2-BB-06`. (B) Header riêng (ví dụ `X-Api-Key`) — phải thêm vào bộ lọc log và CORS.
- **Đề xuất:** (A) — tái dùng chặn log có sẵn, không thêm header bí mật mới cần nhớ che.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-08` không cài được scheme xác thực.
- **Kết luận:** —

#### CH-17 — Điều kiện dùng CodeQL

- **Bối cảnh:** `GD6-QUET-01` phạm vi 4. Điều khoản sử dụng CodeQL của GitHub phân biệt repo công khai và repo riêng tư (repo riêng tư cần GitHub Advanced Security trả phí) — phải xác minh điều khoản hiện hành khi trả lời.
- **Câu hỏi:** Repo `huydev-vn/base_auth` công khai hay riêng tư, và có dùng CodeQL không?
- **Phương án:** (A) Repo công khai, dùng CodeQL. (B) Repo riêng tư có GitHub Advanced Security. (C) Không dùng CodeQL; SAST chỉ bằng analyzer .NET và ESLint đã bật, cộng một công cụ SAST giấy phép mở chọn qua ADR bộ công cụ quét.
- **Đề xuất:** Chủ dự án chọn theo tình trạng repo; nếu không đủ điều kiện (A) hoặc (B) thì (C).
- **Ảnh hưởng nếu chưa có câu trả lời:** Phần SAST của `GD6-QUET-01`.
- **Kết luận:** —

#### CH-18 — Hình thức phân phối frontend dùng chung

- **Bối cảnh:** `GD7-GOI-01` phạm vi 2; ADR-0017 chỉ quyết định cho phần .NET.
- **Câu hỏi:** Core, layout, shared và feature của 8 module hệ thống được phân phối cho dự án sau bằng cách nào?
- **Phương án:** (A) Thư viện Angular đóng gói npm (ng-packagr) phát hành lên GitHub Packages, có phiên bản, nâng cấp bằng `npm update`. (B) Template sao chép mã nguồn vào dự án mới — không có đường nâng cấp. (C) Git subtree/submodule.
- **Đề xuất:** (A) — đối xứng với package NuGet, nâng cấp base không sửa mã dự án (mục tiêu giai đoạn 7). Cần ADR.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD7-GOI-01`, `GD7-TEMPLATE-01`; nếu chọn (A), cấu trúc `src/frontend` ở `GD2-FE-01` nên tách thư viện ngay từ đầu — câu hỏi nên được trả lời trước giai đoạn 2.
- **Kết luận:** —

#### CH-19 — Module nghiệp vụ mẫu

- **Bối cảnh:** `GD7-MODULEMAU-01` cần một module nghiệp vụ minh họa đủ tính năng base.
- **Câu hỏi:** Module mẫu là nghiệp vụ gì, và tên module cùng thuật ngữ (ghi trong `tu-dien-thuat-ngu-du-an.md` của dự án thử)?
- **Đề xuất:** Một nghiệp vụ hành chính đơn giản có đơn vị sở hữu, tệp đính kèm và trạng thái (ví dụ quản lý văn bản đến); chủ dự án chọn.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD7-MODULEMAU-01`, `GD7-TAILIEU-01`.
- **Kết luận:** —

#### CH-20 — Mã HTTP khi thiếu/không khớp `If-Match`

- **Bối cảnh:** `api.md` API-15: thiếu `If-Match` → `428`, không khớp → `412`. `kien-truc-backend.md` KTB-LOI-03 ghi `409`. Hai tài liệu rules mâu thuẫn; người viết không được tự chọn (`00-nguyen-tac-lam-viec.md` mục 0).
- **Câu hỏi:** Dùng `428`/`412` hay `409`?
- **Đã tìm hiểu:** RFC 9110 mục 13.1.1 định nghĩa `412 Precondition Failed` cho điều kiện `If-Match` sai; RFC 6585 định nghĩa `428 Precondition Required`. `409 Conflict` dành cho xung đột trạng thái tài nguyên nói chung.
- **Đề xuất:** `428`/`412` theo `api.md`; sửa KTB-LOI-03 để loại lỗi concurrency ánh xạ `412`/`428`, `409` giữ cho xung đột nghiệp vụ (trùng mã…).
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD2-BB-04` không bắt đầu được, kéo theo toàn bộ giai đoạn 2 → 7.
- **Kết luận:** —

#### CH-21 — Thư viện thành phần giao diện: PrimeNG hay Angular Material

- **Bối cảnh:** Quyết định đã chốt chọn PrimeNG; danh mục ADR có ADR-0014 đề xuất Angular Material + CDK + Tailwind CSS v4 thay PrimeNG, trạng thái "Đề xuất (lệch quyết định đã chốt)". Theo NTLV-GP-03 mục 6, lệch quyết định đã chốt chỉ có hiệu lực khi chủ dự án duyệt.
- **Câu hỏi:** Chủ dự án giữ PrimeNG hay duyệt ADR-0014?
- **Đã tìm hiểu:** Lập luận của ADR-0014 nằm trong tệp ADR đó (chưa có tệp tại ngày cập nhật tài liệu này); chủ dự án đọc ADR-0014 khi có tệp.
- **Phương án:** (A) Giữ PrimeNG. (B) Duyệt ADR-0014.
- **Đề xuất:** Quyết định dựa trên bảng đánh giá 7 tiêu chí của ADR-0014; agent quản lý không tự chọn.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD2-FE-01` không bắt đầu được, kéo theo `GD2-CI-01`, `GD2-TK-01` và giai đoạn 4.
- **Kết luận:** —

#### CH-22 — Thông điệp chứa liên kết bí mật

- **Bối cảnh:** Liên kết đặt lại mật khẩu, đặt mật khẩu lần đầu, xác nhận email chứa token dùng một lần. ThongBao lưu `ThongDiep` để thử lại và để quản trị (`GD3-THONGBAO-03`); integration event đi qua outbox lưu trong DB.
- **Câu hỏi:** Token trong liên kết đi từ DinhDanh tới email bằng đường nào mà không nằm dạng bản rõ trong outbox, bảng `ThongDiep` hay log?
- **Phương án:** (A) Integration event mang token; ThongBao lưu nội dung đã mã hóa bằng `FieldEncryption`, xóa nội dung sau khi gửi xong hoặc hết hạn — token vẫn ở bản rõ trong outbox. (B) Integration event không mang token; khi gửi, ThongBao gọi contract của DinhDanh để phát hành token cho (tài khoản, mục đích) — DinhDanh chỉ lưu băm token; ThongBao dựng nội dung, gửi, lưu bản đã che liên kết; gửi lại thì phát hành token mới và token cũ mất hiệu lực. (C) DinhDanh tự gửi email chứa liên kết, không qua ThongBao — trùng lặp kênh gửi, trái phân chia module.
- **Đề xuất:** (B) — token không bao giờ lưu bản rõ ở bất kỳ đâu, thử lại an toàn, giữ một kênh gửi.
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-THONGBAO-01`, `GD3-DINHDANH-01` không bắt đầu được.
- **Kết luận:** —

#### CH-23 — Máy chủ LDAP dùng trong integration test

- **Bối cảnh:** `GD3-DINHDANH-09` cần một máy chủ LDAP chạy bằng Testcontainers. OpenLDAP dùng giấy phép OpenLDAP Public License, không thuộc MIT/Apache/BSD của quyết định đã chốt (dù chỉ dùng trong test, không phân phối).
- **Câu hỏi:** Chấp nhận ngoại lệ giấy phép cho image chỉ dùng trong test, hay dùng máy chủ LDAP giấy phép MIT/Apache/BSD?
- **Phương án:** (A) Ngoại lệ có duyệt, ghi trong ADR-0007: image OpenLDAP chỉ dùng trong test, không nằm trong image phát hành. (B) Máy chủ LDAP giấy phép dễ dãi (ứng viên cần xác minh giấy phép và hỗ trợ LDAPS, bind, filter theo RFC 4515 trước khi chọn).
- **Đề xuất:** (B) nếu có ứng viên đạt cả ba tiêu chí sau khi xác minh; nếu không, (A).
- **Ảnh hưởng nếu chưa có câu trả lời:** `GD3-DINHDANH-09` không bắt đầu được (gói tùy chọn, không nằm trên đường găng).
- **Kết luận:** —

## 5. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: quy tắc cập nhật TD-01 → TD-09, quy trình tiếp nối; trạng thái giai đoạn; trạng thái tài liệu, bổ sung từ điển, ADR có và ADR cần viết; bảng 65 gói việc giai đoạn 2 → 7; bảng phát hiện `GD6-SUA-*`; nhật ký chuyển trạng thái; nhật ký quyết định QD-001 → QD-014; câu hỏi mở CH-01 → CH-23 | Chờ chủ dự án duyệt |
