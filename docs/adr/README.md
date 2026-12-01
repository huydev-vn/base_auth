# Nhật ký quyết định kiến trúc (ADR)

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | ADR-README |
| Phiên bản | 1.2 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi quyết định thuộc NTLV-GP-03 (`docs/rules/00-nguyen-tac-lam-viec.md`) của base_auth và mọi dự án tạo từ template |
| Đi kèm | [`00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md), [`dat-ten.md`](../rules/dat-ten.md), [`tu-dien-thuat-ngu.md`](../rules/tu-dien-thuat-ngu.md), [`kien-truc-backend.md`](../rules/kien-truc-backend.md) |

## 1. Vai trò ADR so với rules

- **ADR-01**: ADR ghi QUYẾT ĐỊNH và LÝ DO (phương án, quyết định, hệ quả, kiểm chứng). Rules (`docs/rules/*`) ghi CÁCH THỰC HIỆN bằng quy tắc có mã (`KTB-*`, `DT-*`, `NTLV-*`).
- **ADR-02**: ADR không lặp chi tiết của rules, chỉ trỏ mã quy tắc; rules không tự quyết định thuộc NTLV-GP-03, chỉ trỏ ADR.
- **ADR-03**: Thứ tự ưu tiên khi mâu thuẫn (NTLV mục 0): (1) quyết định đã chốt với chủ dự án; (2) ADR **đã duyệt**; (3) rules. ADR `Đề xuất` chưa ràng buộc; cấm viết mã phụ thuộc nó (NTLV-GP-03).

## 2. Quy ước

- **ADR-10**: Tên tệp `NNNN-<mo-ta-kebab-khong-dau>.md`; `NNNN` 4 chữ số tăng dần, cấm tái sử dụng số đã cấp, kể cả ADR bị thay thế.
- **ADR-11**: Tiêu đề `# ADR-NNNN: <Quyết định viết bằng một câu>`; một tệp một quyết định, cấm gộp hai quyết định độc lập.
- **ADR-12**: Trạng thái đúng một trong: `Đề xuất — chờ chủ dự án duyệt`; `Đã duyệt — <người duyệt>, <ngày>`; `Đã chấp nhận — <người quyết định theo ủy quyền của chủ dự án>, <ngày>` (hiệu lực như `Đã duyệt`); `Bị thay thế bởi ADR-NNNN — <ngày>`; `Bị bác — <người quyết định>, <ngày>, <lý do một câu>`.
- **ADR-13**: Cấm sửa nội dung quyết định của ADR đã duyệt. Muốn đổi: viết ADR mới, ghi `Thay thế ADR-NNNN` ở dòng "Liên quan", đổi trạng thái ADR cũ thành `Bị thay thế bởi ADR-<mới>`. Được sửa lỗi chính tả, liên kết hỏng mà không đổi nghĩa.
- **ADR-14**: Định danh trong ADR theo `dat-ten.md` và `tu-dien-thuat-ngu.md`; khái niệm chưa có trong từ điển chỉ mô tả bằng lời và ghi là câu hỏi mở, cấm tự đặt tên.
- **ADR-15**: Phiên bản thư viện ghi bản ổn định mới nhất và ngày tra cứu; người thêm gói ở GD2 tra lại và ghi vào mô tả PR.
- **ADR-16**: Cấm "tương tự", "để ngắn gọn", "v.v.", dấu ba chấm thay danh sách (NTLV-CAM-05); "dễ hơn", "nhanh hơn", "ít mã hơn", "cho đơn giản" chỉ dùng kèm lập luận NTLV-GP-02.

## 3. Mẫu ADR gọn

Đủ các phần sau, đúng thứ tự; phần không có nội dung ghi "Không có.".

```markdown
# ADR-NNNN: <Quyết định viết bằng một câu>
| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | YYYY-MM-DD |
| Liên quan | <ADR, mã quy tắc, gói việc lo-trinh.md, CH-xx> |
## Bối cảnh        (vấn đề, ràng buộc, quyết định đã chốt trích nguyên ý)
## Phương án đã xét (≥ 2 phương án, 1 dòng mỗi phương án: kết luận + lý do cốt lõi)
## Quyết định     (đánh số QĐ 1, 2, … để trích dẫn "ADR-NNNN QĐ n")
## Hệ quả         (tích cực, tiêu cực, rủi ro + giảm thiểu, việc phải làm thêm, dòng ma trận ảnh hưởng)
## Kiểm chứng     (test kiến trúc, test tích hợp, CI, review có tiêu chí đạt/không đạt)
```

- **ADR-20**: Tiêu chí review (đạt khi đủ 5): đủ phần theo thứ tự; ≥ 2 phương án, mỗi phương án bị loại có ít nhất một ưu điểm thật; phương án được chọn không thua phương án bị loại ở tiêu chí có thứ tự cao hơn (7 tiêu chí NTLV-GP-01, ưu tiên 1→7), trừ khi ADR ghi ràng buộc bên ngoài theo NTLV-GP-03 mục 7; định danh khớp từ điển; "Kiểm chứng" có ít nhất một cách tự động hoặc tiêu chí thủ công đạt/không đạt.
- **ADR-21**: Với thư viện, ghi giấy phép (SPDX), bản ổn định mới nhất + ngày cập nhật + ngày tra cứu, hỗ trợ .NET 10/Angular 22, lỗ hổng đã biết.
- **ADR-22**: Bảng đánh giá 7 tiêu chí đầy đủ chỉ bắt buộc cho ADR 0001–0014; ADR 0015–0021 dùng mẫu gọn.

## 4. Danh mục ADR

| Số | Quyết định | Trạng thái | Quy tắc thực hiện chính |
|---|---|---|---|
| [0001](./0001-pham-vi-tuan-thu-cap-do-3.md) | Phạm vi tuân thủ cấp độ 3, OWASP ASVS 5.0 L2 làm checklist kỹ thuật | Đề xuất | Ma trận cấp độ 3; ma trận ASVS (lập ở `GD6-ASVS-01`) |
| [0002](./0002-modular-monolith.md) | Modular Monolith, một host API | Đề xuất | `kien-truc-backend.md` mục 1–3, 6 |
| [0003](./0003-clean-architecture-va-vertical-slice.md) | Clean Architecture mỗi module, Vertical Slice trong Application | Đề xuất | `kien-truc-backend.md` mục 4, 5, 14 |
| [0004](./0004-postgresql-schema-moi-module.md) | PostgreSQL một DB, mỗi module một schema | Đề xuất | `kien-truc-backend.md` mục 7; `dat-ten.md` mục 7 |
| [0005](./0005-openiddict-tu-host.md) | OpenIddict tự host cùng ASP.NET Core Identity | Đề xuất | `bao-mat.md` BM-XT-*, BM-PH-*; GD3-DINHDANH-03 |
| [0006](./0006-bff-yarp-cookie.md) | BFF YARP, cookie HttpOnly/Secure/SameSite=Strict, token chỉ ở máy chủ | Đề xuất | KTB-BFF-01; DT-KHAC-11 |
| [0007](./0007-chi-dung-thu-vien-giay-phep-mo.md) | Chỉ dùng thư viện giấy phép mở và bảng thư viện được duyệt | Đề xuất | NTLV-CAM-12; KTB-PT-02 |
| [0008](./0008-mediator.md) | Mediator (martinothamar) cho command/query | Đề xuất | `kien-truc-backend.md` mục 4.2 |
| [0009](./0009-mapping.md) | Riok.Mapperly, projection EF viết tay | Đề xuất | `kien-truc-backend.md` mục 4 |
| [0010](./0010-outbox-va-messaging.md) | Outbox/Inbox tự viết, không message broker | Đề xuất | `kien-truc-backend.md` mục 6, 8, 9 |
| [0011](./0011-tac-vu-nen.md) | Quartz.NET, job store PostgreSQL cluster | Đề xuất | `kien-truc-backend.md` mục 13 |
| [0012](./0012-bam-mat-khau.md) | PasswordHasher của Identity (PBKDF2-HMAC-SHA512), số vòng nâng lên | Đề xuất | `bao-mat.md` BM-XT-*, BM-PH-*; GD3-DINHDANH-02 |
| [0013](./0013-luu-tru-tep-s3-clamav.md) | Lưu tệp qua S3 (SeaweedFS), quét ClamAV | Đã chấp nhận (2026-11-29, QD-025) | GD3-TEPTIN-01 |
| [0014](./0014-thu-vien-giao-dien-frontend.md) | Angular Material + CDK + Tailwind CSS v4 thay PrimeNG | Đã chấp nhận (2026-11-29, QD-026) | Quy tắc kiến trúc frontend |
| [0015](./0015-quan-ly-trang-thai-frontend.md) | Trạng thái frontend bằng signal và SignalStore `@ngrx/signals` | Đề xuất | DT-NG-03, DT-NG-05 |
| [0016](./0016-quy-uoc-dat-ten-tieng-viet.md) | Nghiệp vụ tiếng Việt không dấu, kỹ thuật tiếng Anh, từ điển kiểm tự động | Đề xuất | `dat-ten.md`; `tu-dien-thuat-ngu.md` |
| [0017](./0017-chien-luoc-tai-su-dung-base.md) | Lõi bằng package NuGet nội bộ, khung bằng template `dotnet new` | Đề xuất | ADR-BE-11; DT-NET-10 |
| [0018](./0018-trien-khai-docker-linux-single-tenant.md) | Docker Compose trên Linux, mỗi đơn vị một bản cài đặt | Đề xuất | `dat-ten.md` mục 13; KTB-BFF-04 |
| [0019](./0019-aspire-cho-moi-truong-dev.md) | .NET Aspire chỉ cho môi trường phát triển | Đề xuất | KTB-BFF-02, KTB-BFF-03 |
| [0020](./0020-nhat-ky-chong-sua-doi.md) | Nhật ký chống sửa đổi: quyền chỉ-thêm, trigger, số thứ tự, chuỗi băm, điểm neo | Đề xuất | GD3-NHATKY-01, GD3-NHATKY-02; KTB-DL-06 |
| [0021](./0021-dinh-danh-khoa-chinh.md) | Khóa chính UUID v7 ứng dụng sinh, Id kiểu mạnh | Đề xuất | DT-DB-04, bảng 6.2 |
| [0022](./0022-cong-cu-sinh-kieu-openapi.md) | Sinh kiểu TypeScript từ OpenAPI bằng openapi-typescript, ApiService viết tay | Đã chấp nhận (2026-11-30, QD-033) | ADR-FE-04, KTF-HTTP-03, DT-NG-04; `GD2-FE-01` |
| [0023](./0023-quan-ly-va-xoay-vong-khoa.md) | Quản lý, xoay vòng khóa: Data Protection lưu PostgreSQL bảo vệ bằng chứng thư ngoài DB, khóa dữ liệu AES-256-GCM có phiên bản, chứng thư token từ secret tệp | Đã chấp nhận (2026-11-30, QD-032 (e)) | `bao-mat.md` BM-MM-01, 04, 05, BM-BI-01 → 03; `GD2-BB-05` |
| [0024](./0024-ten-foundation-va-thu-muc-theo-tinh-nang.md) | Tầng nền dùng chung tên Foundation, chia thư mục con theo tính năng kỹ thuật | Đã duyệt (2026-12-01, chủ dự án, QD-034) | `kien-truc-backend.md` KTB-CAU-03, KTB-AT-45; `dat-ten.md` DT-NET-03 (b); `GD2-BB-07` |

## 5. Quy trình

1. Người viết tạo tệp theo mẫu, trạng thái `Đề xuất`, thêm dòng vào mục 4.
2. Review đối kháng bởi agent khác theo ADR-20.
3. Chủ dự án duyệt: đổi trạng thái thành `Đã duyệt — <người duyệt>, <ngày>`. Chỉ sau bước này gói việc phụ thuộc mới chuyển "Đang làm" (`lo-trinh.md` mục 0).
4. ADR đã duyệt mà rules còn mô tả khác: agent quản lý mở việc sửa rules cùng đợt; rules không được giữ nội dung trái ADR đã duyệt.

## 6. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Mẫu ADR, quy ước, danh mục ADR-0001 → 0021 | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Đủ tệp ADR-0001 → 0021; sửa ADR-0001 | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Rút gọn README và ADR-0015 → 0021; mẫu ADR gọn | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | ADR-0013, ADR-0014 chuyển `Đã chấp nhận` (QD-025, QD-026); ADR-12 thêm trạng thái `Đã chấp nhận` | Quản lý dự án theo ủy quyền của chủ dự án |
| 1.4 | 2026-12-01 | Thêm ADR-0024 (QD-034); đổi tên `BuildingBlocks` → `Foundation` trong ADR ở trạng thái `Đề xuất` (ADR-13 không áp vì chưa duyệt) | Chủ dự án (QD-034, qua agent quản lý) |
