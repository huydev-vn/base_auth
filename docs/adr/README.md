# Nhật ký quyết định kiến trúc (ADR)

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | ADR-README |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi quyết định thuộc NTLV-GP-03 (`docs/rules/00-nguyen-tac-lam-viec.md`) của base_auth và của mọi dự án tạo từ template base_auth |
| Tài liệu đi kèm | [`00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md) (NTLV-GP-01 → 05), [`dat-ten.md`](../rules/dat-ten.md), [`tu-dien-thuat-ngu.md`](../rules/tu-dien-thuat-ngu.md), [`kien-truc-backend.md`](../rules/kien-truc-backend.md) |

## 1. Vai trò của ADR so với rules

- **ADR ghi QUYẾT ĐỊNH và LÝ DO**: vấn đề, các phương án thật sự khả thi, đánh giá theo 7 tiêu chí của NTLV-GP-01, phương án được chọn, hệ quả, cách kiểm chứng quyết định được tôn trọng.
- **Rules (`docs/rules/*`) ghi CÁCH THỰC HIỆN**: quy tắc có mã (`KTB-*`, `DT-*`, `NTLV-*`) mà reviewer trích dẫn khi trả lại PR.
- Một ADR không lặp lại chi tiết đã có trong rules; nó trỏ tới mã quy tắc. Một quy tắc không tự đưa ra quyết định thuộc NTLV-GP-03; nó trỏ tới ADR.
- Thứ tự ưu tiên khi mâu thuẫn (NTLV mục 0): (1) quyết định đã chốt với chủ dự án; (2) ADR **đã duyệt**; (3) rules. ADR ở trạng thái `Đề xuất` chưa có hiệu lực ràng buộc; mã phụ thuộc vào nó chưa được viết (NTLV-GP-03).

## 2. Quy ước

| Mục | Quy ước |
|---|---|
| Tên tệp | `NNNN-<mo-ta-kebab-khong-dau>.md`, `NNNN` là số 4 chữ số tăng dần, không tái sử dụng số đã cấp, kể cả khi ADR bị thay thế |
| Tiêu đề | `# ADR-NNNN: <Quyết định viết bằng một câu>` |
| Một tệp một quyết định | Không gộp hai quyết định độc lập vào một ADR |
| Trạng thái | Đúng một trong: `Đề xuất — chờ chủ dự án duyệt`; `Đã duyệt — <người duyệt>, <ngày>`; `Bị thay thế bởi ADR-NNNN — <ngày>`; `Bị bác — <người quyết định>, <ngày>, <lý do một câu>` |
| Sửa ADR đã duyệt | Không sửa nội dung quyết định. Muốn đổi thì viết ADR mới, ghi `Thay thế ADR-NNNN` ở dòng "Liên quan", và đổi trạng thái ADR cũ thành `Bị thay thế bởi ADR-<mới>`. Được sửa lỗi chính tả, liên kết hỏng mà không đổi nghĩa |
| Định danh trong ADR | Theo `dat-ten.md` và `tu-dien-thuat-ngu.md`; khái niệm chưa có trong từ điển chỉ được mô tả bằng lời và ghi là câu hỏi mở, không tự đặt tên |
| Phiên bản thư viện | Ghi phiên bản ổn định mới nhất và ngày tra cứu; khi thêm gói ở giai đoạn 2 người thêm tra lại và ghi vào mô tả PR |
| Câu cấm | Không dùng "tương tự", "để ngắn gọn", "v.v.", dấu ba chấm thay cho danh sách (NTLV-CAM-05); "dễ hơn", "nhanh hơn", "ít mã hơn", "cho đơn giản" chỉ được dùng kèm lập luận theo NTLV-GP-02 |

## 3. Mẫu ADR (MADR rút gọn, mở rộng theo NTLV-GP-04)

Mỗi ADR có đủ các phần dưới đây, đúng thứ tự, không phần nào để trống. Phần nào thật sự không có nội dung thì ghi "Không có." và lý do.

````markdown
# ADR-NNNN: <Quyết định viết bằng một câu>

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | YYYY-MM-DD |
| Người đề xuất | <người/agent> |
| Người duyệt | <Chủ dự án> (chưa duyệt) |
| Liên quan | <ADR khác, mã quy tắc, gói việc trong lo-trinh.md, câu hỏi mở CH-xx> |

## Bối cảnh
- Vấn đề cần quyết định.
- Ràng buộc: cấp độ 3 (ADR-0001), OWASP ASVS 5.0 L2, giấy phép (ADR-0007), .NET 10 LTS / Angular 22 / Node 24, single-tenant, Docker trên Linux.
- Quyết định đã chốt với chủ dự án liên quan (trích nguyên ý).

## Các phương án
Ít nhất 2 phương án thực sự khả thi. Mỗi phương án bị loại phải có ít nhất một ưu điểm thật.
### Phương án A — <tên>
- Mô tả:
- Ưu:
- Nhược:
### Phương án B — <tên>
- Mô tả:
- Ưu:
- Nhược:

## Đánh giá
Bảng 7 tiêu chí NTLV-GP-01, đủ mọi phương án. Với thư viện, thêm 4 dòng: giấy phép (SPDX),
bảo trì (phiên bản ổn định mới nhất, ngày cập nhật, ngày tra cứu), hỗ trợ .NET 10 / Angular 22, lỗ hổng đã biết.

| Tiêu chí | Phương án A | Phương án B |
|---|---|---|
| 1. Đúng | | |
| 2. An toàn | | |
| 3. Nhất quán | | |
| 4. Kiểm chứng được | | |
| 5. Bảo trì được | | |
| 6. Hiệu năng đủ dùng | | |
| 7. Công sức | | |

## Quyết định
Phương án được chọn, lý do theo thứ tự tiêu chí; các điểm cụ thể đánh số để trích dẫn được (ví dụ "ADR-0005 QĐ 3").

## Hệ quả
### Tích cực
### Tiêu cực
### Rủi ro còn lại và biện pháp giảm thiểu
### Việc phải làm thêm
### Dòng ma trận tuân thủ bị ảnh hưởng

## Kiểm chứng
Cách xác định quyết định được thực hiện đúng: test kiến trúc, test tích hợp, kiểm tra CI, review thủ công có tiêu chí đạt/không đạt.

## Ranh giới với rules
Phần nào thuộc ADR này, phần nào thuộc quy tắc nào.
````

Tiêu chí review một ADR (đạt khi đủ cả 6): (1) đủ các phần trên theo đúng thứ tự; (2) ≥ 2 phương án, mỗi phương án bị loại có ít nhất một ưu điểm thật; (3) bảng đánh giá đủ 7 tiêu chí cho mọi phương án; (4) phương án được chọn không thua phương án bị loại ở tiêu chí có thứ tự cao hơn, trừ khi ADR ghi ràng buộc bên ngoài theo NTLV-GP-03 mục 7; (5) mọi định danh khớp từ điển; (6) phần "Kiểm chứng" có ít nhất một cách kiểm chứng tự động hoặc tiêu chí thủ công đạt/không đạt.

## 4. Danh mục ADR

| Số | Quyết định | Trạng thái | Quy tắc thực hiện chính |
|---|---|---|---|
| [0001](./0001-pham-vi-tuan-thu-cap-do-3.md) | Phạm vi tuân thủ cấp độ 3 và chọn OWASP ASVS 5.0 Level 2 làm checklist kỹ thuật | Đề xuất | Ma trận cấp độ 3, ma trận ASVS |
| [0002](./0002-modular-monolith.md) | Kiến trúc Modular Monolith, một host API | Đề xuất | `kien-truc-backend.md` mục 1–3, 6 |
| [0003](./0003-clean-architecture-va-vertical-slice.md) | Clean Architecture cho từng module, Vertical Slice trong tầng Application | Đề xuất | `kien-truc-backend.md` mục 4, 5, 14 |
| [0004](./0004-postgresql-schema-moi-module.md) | PostgreSQL, một cơ sở dữ liệu, mỗi module một schema | Đề xuất | `kien-truc-backend.md` mục 7; `dat-ten.md` mục 7 |
| [0005](./0005-openiddict-tu-host.md) | Máy chủ ủy quyền OpenIddict tự host cùng ASP.NET Core Identity | Đề xuất | Quy tắc xác thực; `lo-trinh.md` GD3-DINHDANH-03 |
| [0006](./0006-bff-yarp-cookie.md) | BFF tự viết bằng YARP, cookie HttpOnly/Secure/SameSite=Strict, token chỉ ở máy chủ | Đề xuất | `kien-truc-backend.md` KTB-BFF-01; `dat-ten.md` DT-KHAC-11 |
| [0007](./0007-chi-dung-thu-vien-giay-phep-mo.md) | Chỉ dùng thư viện giấy phép mở dễ dãi và bảng thư viện được duyệt | Đề xuất | NTLV-CAM-12; `kien-truc-backend.md` KTB-PT-02 |
| [0008](./0008-mediator.md) | Thư viện Mediator (martinothamar) cho command/query trong tiến trình | Đề xuất | `kien-truc-backend.md` mục 4.2 |
| [0009](./0009-mapping.md) | Riok.Mapperly cho ánh xạ đối tượng, projection EF viết tay | Đề xuất | `kien-truc-backend.md` mục 4 |
| [0010](./0010-outbox-va-messaging.md) | Outbox/Inbox tự viết trong Building Blocks, không message broker | Đề xuất | `kien-truc-backend.md` mục 6, 8, 9 |
| [0011](./0011-tac-vu-nen.md) | Quartz.NET cho tác vụ nền, job store PostgreSQL chế độ cluster | Đề xuất | `kien-truc-backend.md` mục 13 |
| [0012](./0012-bam-mat-khau.md) | Băm mật khẩu bằng PasswordHasher của Identity (PBKDF2-HMAC-SHA512) với số vòng nâng lên | Đề xuất | Quy tắc xác thực; `lo-trinh.md` GD3-DINHDANH-02 |
| [0013](./0013-luu-tru-tep-s3-clamav.md) | Lưu trữ tệp qua giao diện S3 và quét malware bằng ClamAV | Đề xuất (có điểm lệch cần duyệt) | `lo-trinh.md` GD3-TEPTIN-01 |
| [0014](./0014-thu-vien-giao-dien-frontend.md) | Thư viện giao diện frontend: Angular Material + CDK + Tailwind CSS v4 thay PrimeNG | Đề xuất (lệch quyết định đã chốt) | Quy tắc kiến trúc frontend |
| [0015](./0015-quan-ly-trang-thai-frontend.md) | Quản lý trạng thái frontend bằng signal và SignalStore của @ngrx/signals | Đề xuất | `dat-ten.md` DT-NG-03, DT-NG-05 |
| [0016](./0016-quy-uoc-dat-ten-tieng-viet.md) | Khái niệm nghiệp vụ đặt tên tiếng Việt không dấu, hậu tố kỹ thuật tiếng Anh, có từ điển kiểm tra tự động | Đề xuất | `dat-ten.md`; `tu-dien-thuat-ngu.md` |
| [0017](./0017-chien-luoc-tai-su-dung-base.md) | Lõi phân phối bằng package NuGet nội bộ, khung dự án bằng template `dotnet new` | Đề xuất | `kien-truc-backend.md` ADR-BE-11; `dat-ten.md` DT-NET-10 |
| [0018](./0018-trien-khai-docker-linux-single-tenant.md) | Triển khai Docker Compose trên Linux, mỗi đơn vị một bản cài đặt riêng | Đề xuất | `dat-ten.md` mục 13; `kien-truc-backend.md` KTB-BFF-04 |
| [0019](./0019-aspire-cho-moi-truong-dev.md) | .NET Aspire chỉ dùng cho môi trường phát triển | Đề xuất | `kien-truc-backend.md` KTB-BFF-02, KTB-BFF-03 |
| [0020](./0020-nhat-ky-chong-sua-doi.md) | Nhật ký chống sửa đổi bằng quyền chỉ-thêm, trigger, số thứ tự liên tục và chuỗi băm | Đề xuất | `lo-trinh.md` GD3-NHATKY-01, GD3-NHATKY-02; KTB-DL-06 |
| [0021](./0021-dinh-danh-khoa-chinh.md) | Khóa chính UUID v7 do ứng dụng sinh, bọc trong Id kiểu mạnh | Đề xuất | `dat-ten.md` DT-DB-04, bảng 6.2 |

## 5. Quy trình

1. Người viết ADR tạo tệp theo mẫu, trạng thái `Đề xuất`, thêm dòng vào danh mục mục 4.
2. Review đối kháng bởi agent khác theo tiêu chí mục 3.
3. Chủ dự án duyệt: đổi trạng thái thành `Đã duyệt — <người duyệt>, <ngày>`. Chỉ sau bước này, gói việc phụ thuộc mới được chuyển sang "Đang làm" (`lo-trinh.md` mục 0).
4. Khi ADR được duyệt mà rules còn mô tả khác, agent quản lý mở việc sửa rules trong cùng đợt; rules không được giữ nội dung trái ADR đã duyệt.

## 6. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu: mẫu ADR, quy ước, danh mục ADR-0001 → ADR-0021 | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Đủ tệp ADR-0001 → ADR-0021; ADR-0001 bổ sung phần "Đánh giá", các mục con của "Hệ quả", đổi tên phần "Kiểm chứng" theo mẫu và sửa dòng "Liên quan" trỏ tới số ADR không tồn tại | Chờ chủ dự án duyệt |
