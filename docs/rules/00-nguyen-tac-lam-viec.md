# Nguyên tắc làm việc

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-NGUYEN-TAC |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi người và mọi AI agent tham gia base_auth (người viết, reviewer, agent quản lý), ở mọi giai đoạn (0–7), cho mọi loại thay đổi: mã nguồn, test, cấu hình, migration, script triển khai, workflow CI, tài liệu. Áp dụng nguyên văn cho mọi dự án tạo từ template base_auth. |
| Mục đích | Chống lười biếng (làm ít hơn yêu cầu, chọn cách dễ thay cách đúng, che giấu việc chưa làm) và chống làm ẩu (báo xong khi chưa kiểm chứng, nới kiểm tra để "xanh", hạ chuẩn bảo mật để chạy được). |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) (quy ước đặt tên), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) (từ điển thuật ngữ bắt buộc), [`kien-truc-backend.md`](./kien-truc-backend.md) (mã `KTB-*`), [`api.md`](./api.md), [`../ke-hoach/lo-trinh.md`](../ke-hoach/lo-trinh.md) (gói việc, cổng chất lượng `CL-*`, DoD-UC, DoD-MH, review đối kháng), [`../adr/0001-pham-vi-tuan-thu-cap-do-3.md`](../adr/0001-pham-vi-tuan-thu-cap-do-3.md) (phạm vi cấp độ 3, OWASP ASVS 5.0.0 Level 2), [`../adr/README.md`](../adr/README.md) (danh mục ADR, trong đó ADR-0007 sở hữu danh sách thư viện được duyệt), [`../ke-hoach/tien-do.md`](../ke-hoach/tien-do.md) (trạng thái gói việc, nhật ký quyết định mục 3, câu hỏi mở mục 4 — tệp do agent quản lý tạo trước khi chủ dự án duyệt bộ tài liệu giai đoạn 1), hai ma trận tuân thủ theo ADR-0001 mục 4 (đường dẫn xem mục 1, thuật ngữ "Ma trận tuân thủ") |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã dạng `NTLV-<NHÓM>-<SỐ>` để reviewer trích dẫn khi trả lại một thay đổi (ví dụ: "trả lại — vi phạm NTLV-CAM-07"). Các nhóm: `GP` (chọn giải pháp), `CAM` (danh sách cấm), `BC` (bằng chứng), `RV` (review), `DOD` (Definition of Done), `PV` (phạm vi, chống over-engineering), `KK` (khó khăn, không chắc chắn), `VP` (xử lý vi phạm), `NL` (ngoại lệ).
- **BẮT BUỘC**: vi phạm thì thay đổi bị trả lại, không được merge. **KHUYẾN NGHỊ**: reviewer được chấp nhận không làm theo nếu người viết ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách xác định đạt/không đạt: bằng công cụ tự động (dựng ở giai đoạn 2, tổng hợp ở mục 10) hoặc bằng review thủ công với tiêu chí nêu rõ. Trước khi công cụ có, reviewer kiểm tra thủ công theo đúng tiêu chí đó, dùng các lệnh tìm kiếm ở NTLV-RV-04.
- Ký hiệu trong ví dụ: ✅ = đúng, ❌ = sai. Mọi định danh trong ví dụ tuân `dat-ten.md` và `tu-dien-thuat-ngu.md`, kể cả trong ví dụ sai (trừ khi chính cái sai là tên).
- Thứ tự ưu tiên khi các nguồn mâu thuẫn: (1) quyết định đã chốt với chủ dự án; (2) ADR đã duyệt; (3) các tài liệu trong `docs/rules/`. Mâu thuẫn giữa các tài liệu phải được báo cho agent quản lý để sửa tài liệu, người viết không tự chọn bên nào để làm theo.
- Tài liệu này áp dụng như nhau cho người và AI agent. Không có quy tắc nào được nới vì "đây là AI viết" hay "đây là người viết có kinh nghiệm".
- Quan hệ với `lo-trinh.md`: cổng chất lượng từ `CL-01` đến `CL-12` (mục 1.2), DoD-UC (mục 1.5), DoD-MH (mục 1.6) và quy trình review (mục 1.3) của lộ trình là tiêu chí **cụ thể theo loại sản phẩm**; tài liệu này là tiêu chí **chung về cách làm việc**. Cả hai cùng áp dụng; một gói việc phải đạt cả hai. Tài liệu này không lặp lại nội dung của lộ trình mà dẫn chiếu theo mã.
- Mâu thuẫn đã phát hiện khi soạn phiên bản 1.1 và đã báo agent quản lý để sửa tài liệu bên kia. Cho đến khi bên kia được sửa, giá trị của tài liệu này áp dụng (rules có thứ tự ưu tiên cao hơn `lo-trinh.md`). Mâu thuẫn với ADR (thứ tự ưu tiên cao hơn rules) phải chờ chủ dự án quyết; trong lúc chờ, gói việc phụ thuộc giữ "Chưa bắt đầu".

| Tài liệu bên kia | Nội dung đang ghi | Nội dung đúng theo tài liệu này |
|---|---|---|
| `lo-trinh.md` CL-06 | `npm audit --omit=dev` không có lỗ hổng mới so với `main` | Ngưỡng duy nhất ở NTLV-CAM-03: mọi mức từ `low`, toàn bộ cây phụ thuộc, không so với `main` |
| `lo-trinh.md` `GD2-CI-01` phạm vi 2 | `npm audit --audit-level=high` | Gọi script npm kiểm tra lỗ hổng theo NTLV-CAM-03 (`--audit-level=low`) |
| `lo-trinh.md` `GD2-KHUNG-01` phạm vi 3 | `Directory.Build.props` không đặt `NuGetAuditLevel` | Thêm `NuGetAuditLevel=low` (NTLV-CAM-03) |
| `lo-trinh.md` `GD2-CI-01` phạm vi 4 | Bảo vệ nhánh chỉ cho `main` | Ruleset cấm force push cho mọi nhánh (NTLV-CAM-13) và mô hình danh tính NTLV-RV-09 |
| `lo-trinh.md` CL-07 | Chỉ 4 mã SPDX cho mọi package mới | Tập giấy phép theo tầng của ADR-0007 (NTLV-CAM-12) |
| `lo-trinh.md` mục 1.1 | Không force push lên nhánh đã có PR mở hoặc `main` | Cấm mọi dạng force push lên mọi nhánh trên remote (NTLV-CAM-13) |
| `lo-trinh.md` `GD2-KHUNG-01` phạm vi 5 | Bật rule Sonar `S108`, `S2486` | SonarAnalyzer.CSharp không có bản ghi được duyệt (NTLV-CAM-12, `CH-01`); kiểm tra tương đương ở mục 10 |
| `kien-truc-backend.md` KTB-PT-02 câu cuối | "Mọi gói có giấy phép MIT, Apache-2.0 hoặc BSD" | Tập giấy phép theo tầng của ADR-0007 (NTLV-CAM-12) |
| `tu-dien-thuat-ngu.md` định nghĩa `LoaiSuKien.TuChoiTruyCap` | "… ngoài phạm vi dữ liệu (HTTP 403)" | Sự kiện được ghi cho cả `403` và `404` do đối tượng trên route nằm ngoài phạm vi dữ liệu (`kien-truc-backend.md` KTB-LOI-04, `api.md`); sửa qua quy trình từ điển mục 6 |
| ADR-0007 QĐ 1 (mâu thuẫn với ADR, chờ chủ dự án) | Image Docker cơ sở (`FROM`) thuộc tập D gồm 4 mã SPDX | Image cơ sở là môi trường chạy gồm nhiều thành phần mang giấy phép khác nhau (ví dụ gói hệ điều hành GPL trong image nền Debian/Alpine), không có một mã SPDX; NTLV-CAM-12 xếp image cơ sở vào nhóm "dịch vụ và môi trường chạy dạng container" cùng QĐ 5 của ADR-0007 |

## 1. Thuật ngữ dùng trong tài liệu

| Thuật ngữ | Nghĩa trong tài liệu này |
|---|---|
| Gói việc | Một đơn vị công việc do agent quản lý giao, mã `GD<số giai đoạn>-<NHÓM>-<số thứ tự>` và các mục Mục tiêu, Phạm vi, Ngoài phạm vi, Phụ thuộc, Nghiệm thu riêng, Mức model theo `lo-trinh.md` mục 0. Một gói việc tương ứng một PR (hoặc một bộ commit cục bộ trước lần push đầu tiên); gói quá lớn được tách thành nhiều PR liên tiếp cùng mã gói theo `lo-trinh.md` mục 1.1. Gói việc tài liệu của giai đoạn 1 cũng là gói việc. |
| Người viết | Người hoặc agent thực hiện gói việc. |
| Reviewer | Người hoặc agent **khác** người viết, thực hiện review đối kháng (mục 5). |
| Agent quản lý | Agent điều phối: giao gói việc, phân xử tranh chấp, chuyển câu hỏi lên chủ dự án. |
| Chủ dự án | Người có quyền quyết định cuối cùng về phạm vi, kiến trúc, ngoại lệ bảo mật. |
| Bằng chứng | Kết quả có thể tái lập (lệnh đã chạy và đầu ra của nó, test, đường dẫn tệp, dòng ma trận) chứng minh một khẳng định trong báo cáo hoàn thành. |
| Building block | Thành phần dùng chung trong `BaseAuth.BuildingBlocks.*` (backend) hoặc `core`/`shared`/`layout` (frontend). |
| Danh sách thư viện được duyệt | **Một tệp máy đọc được duy nhất**: `docs/adr/thu-vien-duoc-duyet.json`, do ADR-0007 tạo và sở hữu. Không có danh sách nào khác có hiệu lực: văn xuôi trong quyết định đã chốt, ADR, rules và `lo-trinh.md` chỉ là **căn cứ** để thêm bản ghi vào tệp, không tự làm một gói trở thành "được duyệt". Nội dung và cách cập nhật tệp: NTLV-CAM-12. Khi quyết định đã chốt nêu hai phương án ("Quartz.NET hoặc Hangfire"), tệp chỉ có bản ghi của phương án được ADR chọn. |
| Ma trận tuân thủ | Hai tài liệu theo ADR-0001 quyết định 4, đối chiếu từng yêu cầu với phần base đáp ứng (mã, cấu hình, test làm bằng chứng) hoặc phần thuộc trách nhiệm đơn vị triển khai: (1) ma trận đáp ứng cấp độ 3 (Nghị định 85/2016, Thông tư 12/2022/TT-BTTTT, TCVN 11930:2017) — tệp [`docs/tuan-thu/ma-tran-cap-do-3.md`](../tuan-thu/ma-tran-cap-do-3.md), mã tài liệu `TT-MATRAN-CD3`, đã có dự thảo; (2) ma trận OWASP ASVS 5.0.0 Level 2 — **chưa có tệp**; do nhóm soạn ma trận của giai đoạn 1 tạo trong thư mục `docs/tuan-thu/`, và agent quản lý ghi đường dẫn vào dòng này cùng ADR-0001 quyết định 4 khi bàn giao. Trước khi tệp (2) tồn tại và đường dẫn được ghi, không gói việc giai đoạn 2 nào được chuyển sang "Đang làm" (cùng điều kiện "tài liệu giai đoạn 1 được duyệt" của `lo-trinh.md`). |
| `tien-do.md` | Tệp `docs/ke-hoach/tien-do.md`: trạng thái từng gói việc (mục 1, 2), nhật ký quyết định (mục 3), câu hỏi mở `CH-xx` (mục 4), theo cấu trúc mà `lo-trinh.md` dẫn chiếu. Agent quản lý tạo tệp trước khi chủ dự án duyệt bộ tài liệu giai đoạn 1 và là người duy nhất ghi trạng thái gói việc. |
| Dữ liệu tham chiếu hệ thống | Dữ liệu mà base bắt buộc phải có ở **mọi** môi trường, kể cả Production, để hệ thống hoạt động đúng thiết kế, và có giá trị giống nhau ở mọi bản cài đặt: mã của ba vai trò hệ thống `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien` (`LaVaiTroHeThong = true`); Id của chủ thể hệ thống (`LoaiChuThe.HeThong`); permission code (đồng bộ từ lớp `<TenModule>QuyenHan`); mã danh mục, mã mục danh mục, mã tham số hệ thống cùng giá trị mặc định, mã mẫu thông báo, mã tác vụ mà một quy tắc hoặc gói việc yêu cầu seed; đơn vị gốc duy nhất của cây đơn vị. **Không** thuộc nhóm này: tài khoản, mật khẩu, secret, khóa, email, số điện thoại, dữ liệu demo. Quy định riêng: NTLV-CAM-01. |
| Danh tính GitHub | Tài khoản hoặc GitHub App thực hiện thao tác trên repo (push, mở PR, đăng review, approve, merge). Quy định riêng: NTLV-RV-09. |
| Thay đổi vụn | Thay đổi chỉ gồm sửa chính tả, định dạng, liên kết hỏng, chú thích không đổi nghĩa; **không** đổi định danh, giá trị, logic, cấu hình, quy tắc, mức BẮT BUỘC/KHUYẾN NGHỊ hay tiêu chí kiểm chứng. Một thay đổi có bất kỳ dòng nào ngoài các loại trên thì không phải thay đổi vụn. |
| Khu vực nhạy cảm | Mã và cấu hình thuộc: xác thực, MFA, phiên đăng nhập, OpenIddict, BFF và cookie, phân quyền và phạm vi dữ liệu, nhật ký an ninh/kiểm toán và cơ chế chống sửa đổi, mật mã (`FieldEncryption`, `Hash`, quản lý khóa, Data Protection), `Masking`, tải lên tệp và quét malware, security headers/CSP/CSRF/CORS, rate limiting, workflow CI và Dockerfile. |

## 2. Chọn giải pháp phù hợp, không chọn giải pháp dễ

**NTLV-GP-01 (BẮT BUỘC) — Thứ tự tiêu chí chọn giải pháp.** Khi có nhiều cách làm, đánh giá theo thứ tự sau; tiêu chí đứng trước thắng tiêu chí đứng sau:

1. **Đúng**: đáp ứng đầy đủ yêu cầu chức năng của gói việc, kể cả ca biên và ca lỗi.
2. **An toàn**: đáp ứng yêu cầu cấp độ 3 và OWASP ASVS Level 2 liên quan; không mở rộng bề mặt tấn công.
3. **Nhất quán**: theo đúng kiến trúc đã chốt (Modular Monolith, Clean Architecture từng module, Vertical Slice trong Application, giao tiếp liên module chỉ qua contracts/integration event + Outbox, frontend feature-based standalone/zoneless/signals/OnPush), dùng building block sẵn có, theo quy ước đặt tên.
4. **Kiểm chứng được**: có thể viết test tự động chứng minh hành vi; không phụ thuộc thứ khó tái lập.
5. **Bảo trì được**: dự án tạo từ template đọc hiểu và mở rộng được mà không phải sửa lõi.
6. **Hiệu năng đủ dùng** cho một đơn vị triển khai single-tenant.
7. **Công sức thực hiện** — tiêu chí cuối cùng, chỉ dùng để chọn giữa các phương án **ngang nhau** ở tiêu chí 1–6.

*Kiểm chứng:* thủ công — với mọi lựa chọn có ADR, reviewer kiểm tra phần so sánh phương án đề cập đủ 7 tiêu chí (NTLV-GP-04) và phương án được chọn không thua phương án bị loại ở tiêu chí có thứ tự cao hơn. Không đạt nếu phương án bị loại tốt hơn ở tiêu chí 1–6 mà lý do chọn chỉ là tiêu chí 7.

**NTLV-GP-02 (BẮT BUỘC) — "Dễ hơn", "nhanh hơn", "ít mã hơn", "cho đơn giản", "cho nhanh", "tạm thời", "trước mắt", "sau này" không phải là lý do.** Các cụm này chỉ được xuất hiện trong ADR, mô tả PR, báo cáo, chú thích mã khi đi kèm lập luận rằng phương án được chọn ngang hoặc tốt hơn ở tiêu chí 1–6 của NTLV-GP-01.

❌ "Dùng `localStorage` lưu access token cho đơn giản, BFF làm sau." (vi phạm quyết định đã chốt: token không bao giờ nằm trong trình duyệt; tiêu chí 2 và 3 thua.)
❌ "Dùng EF Core InMemory cho integration test vì chạy nhanh hơn." (tiêu chí 1 và 4 thua: không kiểm được ràng buộc, chỉ mục, `xmin`, giao dịch của PostgreSQL.)
✅ "Chọn Testcontainers PostgreSQL. Chậm hơn InMemory khoảng vài giây mỗi lớp test nhưng là cách duy nhất kiểm được unique index `ix_vai_tro_ma` lọc `da_xoa = false` và concurrency token `xmin`."

*Kiểm chứng:* thủ công — reviewer chạy lệnh "GP-02" của khối lệnh NTLV-RV-04 (giới hạn vào tệp thay đổi) và đọc mô tả PR, báo cáo; mỗi kết quả phải có lập luận theo NTLV-GP-01 ngay tại chỗ hoặc trong ADR được dẫn chiếu. Cụm "tạm thời" dùng theo nghĩa nghiệp vụ (ví dụ "tệp tạm thời" của luồng tải lên) không phải lý do và được reviewer ghi nhận là hợp lệ.

**NTLV-GP-03 (BẮT BUỘC) — Khi nào bắt buộc viết ADR.** Phải có ADR được duyệt **trước khi** viết mã phụ thuộc vào quyết định, trong mọi trường hợp sau:

1. Chọn, thêm hoặc thay thế một thư viện, package NuGet/npm, `dotnet tool`, GitHub Action của bên thứ ba, image Docker cơ sở hoặc dịch vụ chạy dạng container **chưa có bản ghi** trong danh sách thư viện được duyệt (NTLV-CAM-12); nâng phiên bản chính (major) của một thành phần đã có bản ghi khi **không** đủ điều kiện dùng ADR rút gọn (dưới đây). Thêm một gói con thuộc một họ gói đã có bản ghi họ gói (NTLV-CAM-12) không cần ADR.
2. Chọn giữa các phương án mà quyết định đã chốt để ngỏ: Mediator (martinothamar) hay Wolverine; Wolverine, DotNetCore.CAP hay tự viết cho outbox; Quartz.NET hay Hangfire; Shouldly hay AwesomeAssertions; NetArchTest hay ArchUnitNET; ClosedXML hay MiniExcel; điều kiện giấy phép QuestPDF. Lựa chọn đã có ADR trong tài liệu rules (ADR-BE-03, ADR-BE-04, ADR-BE-08, KTB-TEST-01 của `kien-truc-backend.md`) có hiệu lực khi tài liệu chứa nó được chủ dự án duyệt; lựa chọn chưa có ADR (ví dụ ClosedXML hay MiniExcel, QuestPDF) phải có ADR trước khi gói việc dùng nó chuyển sang "Đang làm".
3. Thay đổi kiến trúc: thêm/bớt/tách/gộp module hoặc building block; thêm tầng; thêm kênh giao tiếp liên module; thay đổi cách tổ chức schema DB; thay đổi cấu trúc thư mục monorepo.
4. Thiết kế hoặc thay đổi cơ chế bảo mật: luồng xác thực, luồng MFA, vòng đời phiên đăng nhập và token, cookie BFF, mô hình phân quyền và phạm vi dữ liệu, tách nhiệm vụ, cơ chế chống sửa đổi nhật ký, thuật toán băm/mã hóa, quản lý và xoay vòng khóa, CSP, chính sách CORS, rate limiting.
5. Thay đổi phá vỡ hợp đồng công khai: API HTTP đã phát hành, project `*.Contracts`, integration event, định dạng mã lỗi/permission code, cấu trúc package nội bộ hoặc template `dotnet new`.
6. Mọi lệch khỏi một quy tắc BẮT BUỘC của `docs/rules/` hoặc khỏi quyết định đã chốt (ADR ghi đề xuất lệch; chỉ có hiệu lực khi chủ dự án duyệt).
7. Khi phương án được chọn **không** phải phương án tốt nhất theo NTLV-GP-01 vì một ràng buộc bên ngoài (giấy phép, nền tảng, thời gian của chủ dự án) — ADR ghi rõ ràng buộc và điều kiện để quay lại phương án tốt nhất.

Không cần ADR cho: lựa chọn trong phạm vi một slice mà quy tắc đã quy định cách làm; sửa lỗi không đổi hợp đồng; refactor không đổi hành vi trong một module; nâng phiên bản phụ (minor) hoặc bản vá (patch) của thành phần đã có bản ghi khi giấy phép không đổi.

**ADR rút gọn cho nâng phiên bản chính không đổi hành vi.** Nâng major của một thành phần đã có bản ghi trong danh sách thư viện được duyệt được ghi bằng **một mục trong nhật ký quyết định** (`tien-do.md` mục 3) thay cho ADR đủ 7 phần, khi thỏa **đồng thời** cả bốn điều kiện:
1. Giấy phép (mã SPDX) của phiên bản mới giống phiên bản cũ.
2. Người viết đã đọc release notes/ghi chú phá vỡ tương thích của mọi major bị vượt qua và liệt kê từng thay đổi phá vỡ kèm kết luận "không ảnh hưởng" hoặc "đã sửa mã tại <tệp>".
3. Không thay đổi phá vỡ nào làm đổi hành vi công khai (API HTTP, `*.Contracts`, integration event), cấu hình an ninh hoặc giá trị mặc định an ninh.
4. Thành phần **không** thuộc khu vực nhạy cảm (mục 1): nâng major của OpenIddict, ASP.NET Core Identity, YARP, thư viện mật mã/Data Protection, thư viện kiểm tra tệp, và GitHub Action chạy trong workflow có quyền ghi luôn cần ADR đầy đủ.

Mục nhật ký gồm: tên thành phần; phiên bản cũ → mới; SPDX; liên kết release notes; bảng thay đổi phá vỡ theo điều kiện 2; SHA commit và kết quả CI xanh. Người duyệt: agent quản lý. Cùng PR cập nhật cột phiên bản của bản ghi trong `docs/adr/thu-vien-duoc-duyet.json` và dẫn chiếu mục nhật ký. Thiếu một điều kiện thì phải viết ADR đầy đủ.

*Kiểm chứng:* thủ công — reviewer đối chiếu diff với 7 trường hợp: PR thay đổi `Directory.Packages.props`, `package.json`, `.github/workflows/*`, Dockerfile, tệp compose, `*.Contracts`, cấu hình xác thực/phân quyền/CSP mà không dẫn chiếu ADR đã duyệt (hoặc mục nhật ký quyết định của ADR rút gọn đủ bốn điều kiện) thì không đạt. Từ giai đoạn 2, CI kiểm tra mục 1 tự động (mục 10).

**NTLV-GP-04 (BẮT BUỘC) — Vị trí và nội dung tối thiểu của ADR.** ADR nằm ở một trong hai nơi: tệp riêng `docs/adr/<số 4 chữ số>-<ten-kebab-khong-dau>.md` (ví dụ `0001-pham-vi-tuan-thu-cap-do-3.md`), hoặc mục `ADR-<NHÓM>-<số>` trong một tài liệu rules khi quyết định chỉ thuộc phạm vi tài liệu đó (ví dụ ADR-BE-03 trong `kien-truc-backend.md`). Ở cả hai nơi, ADR có đủ các phần sau, không phần nào để trống (mục nhật ký của ADR rút gọn theo NTLV-GP-03 không phải ADR và theo nội dung nêu tại NTLV-GP-03):

| Phần | Yêu cầu |
|---|---|
| Trạng thái | `Đề xuất` / `Đã duyệt` / `Bị thay thế bởi ADR-<số>`; kèm người duyệt và ngày. ADR viết trong tài liệu rules mang trạng thái của tài liệu chứa nó. |
| Bối cảnh | Vấn đề cần quyết định, ràng buộc (cấp độ 3, ASVS L2, giấy phép, .NET 10, single-tenant, Docker Linux), yêu cầu liên quan. |
| Phương án | **Ít nhất 2 phương án thực sự khả thi.** Không được đưa "phương án rơm" (phương án rõ ràng không ai chọn, đưa vào chỉ để đủ số lượng) — mỗi phương án bị loại phải là phương án một kỹ sư có năng lực có thể chọn. Nếu phương án hiển nhiên duy nhất, ghi phương án thứ hai là "giữ nguyên hiện trạng/không làm" kèm hệ quả. |
| Đánh giá | Mỗi phương án có ưu điểm và nhược điểm, mỗi ý ghi rõ thuộc tiêu chí số mấy của NTLV-GP-01; tiêu chí mà mọi phương án ngang nhau được ghi một lần ("ngang nhau ở tiêu chí 5, 6"). Với thư viện: giấy phép (mã SPDX), tình trạng bảo trì (phiên bản và ngày phát hành gần nhất), hỗ trợ .NET 10/Angular 22/Node 24, lỗ hổng đã biết. |
| Quyết định | Phương án được chọn và lý do theo thứ tự tiêu chí. |
| Hệ quả | Điều trở nên dễ hơn, khó hơn; việc phải làm thêm; rủi ro còn lại và cách giảm thiểu; dòng ma trận tuân thủ bị ảnh hưởng. |
| Kiểm chứng | Cách kiểm chứng quyết định được thực hiện đúng (test kiến trúc, test tích hợp, kiểm tra CI). |

*Kiểm chứng:* thủ công — reviewer ADR kiểm tra đủ 7 phần, ≥ 2 phương án, mỗi phương án bị loại có ít nhất một ưu điểm thật được ghi nhận (dấu hiệu không phải phương án rơm), mọi tiêu chí 1–7 đều xuất hiện trong phần đánh giá (dưới dạng ưu/nhược điểm hoặc dòng "ngang nhau"), và phương án được chọn không thua phương án bị loại ở tiêu chí có thứ tự cao hơn mà không có lý do thuộc NTLV-GP-03 mục 7.

**NTLV-GP-05 (BẮT BUỘC) — Không tự đổi quyết định đã chốt.** Quyết định đã chốt với chủ dự án và ADR đã duyệt chỉ được thay bằng ADR mới được chủ dự án duyệt. Ví dụ không được tự làm: dùng Keycloak (dưới bất kỳ hình thức nào: package, image, dịch vụ ngoài) hoặc Duende thay OpenIddict; trả token về trình duyệt thay vì BFF; dùng MediatR/AutoMapper bản thương mại; chuyển sang multi-tenant; đặt tên tiếng Anh cho khái niệm nghiệp vụ; bỏ MFA bắt buộc cho tài khoản quản trị.
*Kiểm chứng:* thủ công — reviewer đối chiếu thay đổi với danh sách quyết định đã chốt và danh sách ADR đã duyệt; không đạt nếu có thay đổi trái quyết định mà không có ADR mới đã duyệt.

**NTLV-GP-06 (BẮT BUỘC) — Phương án phù hợp quá khó trong phạm vi gói việc thì báo, không thay bằng phương án dễ.** Người viết dừng phần đó và xử lý theo mục 8 (NTLV-KK-03). Không được làm phương án yếu hơn rồi báo hoàn thành.
*Kiểm chứng:* như NTLV-KK-03.

## 3. Danh sách cấm

Mỗi mục dưới đây là quy tắc **BẮT BUỘC**. Ngoại lệ chỉ hợp lệ khi có dòng trong sổ ngoại lệ (mục 11) và chỉ cho những mục mà mục 11 cho phép.

**NTLV-CAM-01 — Cấm mã giữ chỗ, stub, giá trị giả trong mã sản phẩm.** Cấm trong mọi tệp dưới `src/` (trừ project test và thư mục `testing`/`mocks` của frontend), `deploy/`, `.github/`:
- Chú thích `TODO`, `FIXME`, `HACK`, `XXX`, `TBD`, "làm sau", "tạm thời", "sẽ bổ sung".
- `throw new NotImplementedException()`; `throw new Error('not implemented')` hoặc tương đương.
- Thân phương thức rỗng hoặc trả giá trị cố định thay cho logic thật: `return Task.CompletedTask;` trong handler chưa làm gì, `return true;` trong hàm kiểm tra quyền, `return [];` trong service lấy danh sách, `return of(null)`.
- Giá trị giả/cứng thay cho dữ liệu thật hoặc cấu hình: mật khẩu, secret, connection string, khóa mã hóa, email/số điện thoại người nhận, Id của dữ liệu demo hoặc của bản ghi do người dùng tạo; Id cố định trong mã nguồn ngoài trường hợp dữ liệu tham chiếu hệ thống dưới đây; dữ liệu mẫu trả về từ endpoint thật.
- Endpoint, nút giao diện, mục menu, route trỏ tới chức năng chưa có.

```csharp
// ❌
public sealed class KhoaTaiKhoanHandler
{
    public Task<Result> Handle(KhoaTaiKhoanCommand command, CancellationToken cancellationToken)
    {
        // TODO: ghi nhật ký an ninh, thu hồi phiên đăng nhập
        throw new NotImplementedException();
    }
}
```

```typescript
// ❌ trả dữ liệu cứng để giao diện "chạy được"
layDanhSach(): Observable<VaiTroTomTatDto[]> {
  return of([{ id: '1', ma: 'QuanTriHeThong', ten: 'Quản trị hệ thống' }]);
}
```

✅ Handler làm đủ mọi bước gói việc yêu cầu (khóa tài khoản, thu hồi mọi `PhienDangNhap` còn hiệu lực, ghi `NhatKyAnNinh` loại `LoaiSuKien.KhoaTaiKhoan`, ghi `NhatKyKiemToan`), có test cho từng bước. Phần chưa làm được thì **không có trong mã** và được liệt kê trong báo cáo (NTLV-BC-04).
**Dữ liệu giả** (dữ liệu demo, tài khoản mẫu, dữ liệu trông như thật) chỉ được nằm trong: project test, builder/fixture (`VaiTroBuilder`), handler MSW, và seed dành riêng cho môi trường Development được nạp có điều kiện theo môi trường (không bao giờ chạy ở Production).

**Dữ liệu tham chiếu hệ thống** (định nghĩa ở mục 1) **không phải dữ liệu giả** và được phép có giá trị cố định trong mã, được seed ở mọi môi trường kể cả Production, khi thỏa đồng thời:
1. Giá trị (mã, Id cố định, giá trị mặc định) được khai báo **đúng một lần** dưới dạng hằng trong lớp hằng của module sở hữu: trong `*.Contracts` nếu module khác cần tham chiếu (ví dụ permission code trong `<TenModule>QuyenHan`), ngược lại trong `*.Domain` của module đó; Id của chủ thể hệ thống (`LoaiChuThe.HeThong`) khai báo trong `BaseAuth.BuildingBlocks.Domain`. Mọi nơi khác (seeder, migration, test) dùng hằng đó, không lặp lại giá trị literal.
2. Id cố định chỉ dùng khi bản ghi phải có cùng Id ở mọi bản cài đặt và không tham chiếu được bằng mã nghiệp vụ (chủ thể hệ thống; bản ghi mà migration hoặc ràng buộc khóa ngoại cần trỏ tới). Bản ghi có mã nghiệp vụ duy nhất (vai trò hệ thống, mục danh mục, tham số hệ thống) được tham chiếu bằng mã, Id sinh theo quy tắc khóa chính chung (ADR-0021).
3. Seed idempotent: chạy lặp lại trên cùng DB không tạo bản ghi trùng và không ghi đè giá trị quản trị viên đã đổi lúc chạy (giá trị mặc định chỉ đặt khi bản ghi chưa tồn tại).
4. Có test: (a) integration test chạy migration và seed trên DB trống rồi kiểm tra đủ mọi bản ghi tham chiếu bắt buộc; (b) chạy seed lần hai không đổi số bản ghi; (c) test quét mã nguồn: literal UUID (`Guid.Parse("…")`, `new Guid("…")`, chuỗi khớp mẫu UUID) trong project nguồn chỉ xuất hiện trong các lớp hằng ở điều kiện 1.
5. Không chứa mật khẩu, secret, khóa, email, số điện thoại hay dữ liệu cá nhân. Tài khoản quản trị đầu tiên **không** được seed với mật khẩu hoặc email cố định; nó được tạo theo gói khởi tạo dữ liệu ban đầu (nhóm `KHOITAO` của `lo-trinh.md`) bằng giá trị đơn vị triển khai cung cấp lúc triển khai.

*Kiểm chứng:* tự động (giai đoạn 2) — kiểm tra ở mục 10 và test của điều kiện 4 nêu trên; thủ công — chạy lệnh "CAM-01" của khối lệnh NTLV-RV-04: không có kết quả nào ngoài project test, thư mục `testing`/`mocks` của frontend, hoặc cụm "tạm thời" dùng theo nghĩa nghiệp vụ; reviewer đọc mọi phương thức mới có thân ≤ 2 dòng và xác nhận đó là logic thật; mọi giá trị cố định mới trong mã được reviewer đối chiếu với định nghĩa dữ liệu tham chiếu hệ thống và 5 điều kiện trên.

**NTLV-CAM-02 — Cấm tắt, bỏ qua, xóa hoặc nới test.** Cấm:
- `[Fact(Skip = "...")]`, `[Theory(Skip = "...")]`, `Assert.Skip(...)`, `Assert.SkipWhen(...)`, `Assert.SkipUnless(...)`, điều kiện thoát sớm khỏi test theo môi trường (`if (Environment.GetEnvironmentVariable("CI") is null) return;`).
- `it.skip`, `describe.skip`, `xit`, `xdescribe`, `it.todo`, `test.fixme`, `test.skip` (Playwright); `.only` ở bất kỳ đâu.
- Xóa test, xóa ca của `[Theory]`/`it.each`, xóa dòng assert, đổi assert cụ thể thành assert lỏng (`ShouldBe(PhanQuyenQuyenHan.VaiTro.Tao)` → `ShouldNotBeNull()`; `toEqual(...)` → `toBeTruthy()`).
- Đặt số lần chạy lại test khác 0 ở bất kỳ đâu: `retries` của Playwright (cả CI và cục bộ), `retry` của Vitest (cấu hình chung, `describe`/`it` options), cơ chế chạy lại của xUnit hoặc của bước CI (chạy lại job khi đỏ rồi lấy kết quả xanh). Giá trị gốc: **0**, không ngoại lệ.
- Tăng timeout so với giá trị gốc. Giá trị gốc được ghi tường minh trong tệp cấu hình test frontend do `GD2-FE-01` dựng (`playwright.config.ts` và cấu hình Vitest) và bằng giá trị mặc định của công cụ: Playwright `timeout: 30000` (ms, mỗi test), `expect.timeout: 5000`; Vitest `testTimeout: 5000`, `hookTimeout: 10000`. Backend: không dùng `Timeout` của `[Fact]`/`[Theory]` để nới; thời gian khởi động container của Testcontainers nằm trong fixture, không tính vào test. Cấm nâng các giá trị gốc ở cấu hình chung. Chỉ được nới cho **một test cụ thể** (`test.setTimeout(...)`, `test.slow()`, tham số `timeout` của một `it`) khi thời lượng dài là bản chất của luồng (ví dụ tải tệp lên rồi chờ quét ClamAV), kèm trong mô tả PR mục "Thay đổi timeout": tên test, thời lượng đo được ở ít nhất 3 lần chạy liên tiếp, nguyên nhân chậm, giá trị mới không quá 2 lần thời lượng đo lớn nhất. Nới timeout để che test chập chờn (flaky) là vi phạm.
- Bọc test trong `try/catch` để test không đỏ.
- Hạ ngưỡng coverage (`lo-trinh.md` CL-08: độ phủ dòng ≥ 80% cho `*.Domain`, `*.Application` mà gói việc chạm tới); loại tệp khỏi coverage để đạt ngưỡng; thêm loại trừ vào test kiến trúc (`lo-trinh.md` CL-03).
- Trong CI: `continue-on-error: true` cho bước build/test/lint/kiểm tra bảo mật; `|| true`, `; exit 0` sau lệnh kiểm tra; điều kiện `if:` bỏ qua job kiểm tra; đánh dấu check không bắt buộc.

✅ Test chập chờn được điều tra đến nguyên nhân (thứ tự chạy, dữ liệu dùng chung, thời gian thực thay vì `TimeProvider`, chờ bất đồng bộ sai) và sửa nguyên nhân. Test sai đặc tả được sửa theo NTLV-CAM-09.
Mục này **không có ngoại lệ** (mục 11 không nhận).
*Kiểm chứng:* tự động (giai đoạn 2) — CI đọc kết quả của xUnit (TRX), Vitest, Playwright và thất bại khi: số test bị bỏ qua (skipped) > 0 ở bất kỳ bộ nào; số test `todo` của Vitest > 0 (Vitest đếm `it.todo`/`test.todo` riêng, không tính là skipped); Playwright tính `test.fixme`/`test.skip` là skipped nên bị bắt ở điều kiện trước. Playwright cấu hình `forbidOnly: true` và `retries: 0`; Vitest cấu hình `allowOnly: false` và `retry: 0` — tường minh, không dựa vào giá trị mặc định theo biến `CI`. Lint không dùng làm kiểm tra chính cho mục này vì kiểm tra trên kết quả chạy đã bao phủ; plugin ESLint cho Vitest chỉ được thêm theo danh sách thư viện được duyệt (NTLV-CAM-12) và khi đã có thì bật thêm rule cấm test tập trung/bị tắt của plugin đó ở mức `error`. Thủ công — chạy lệnh "CAM-02" của khối lệnh NTLV-RV-04: mọi kết quả phải được giải thích (dòng thay đổi timeout phải có mục "Thay đổi timeout" đủ nội dung); reviewer so số test trước/sau (`dotnet test` và `vitest run` in tổng số) — số test giảm phải có lý do được duyệt trong PR.

**NTLV-CAM-03 — Cấm tắt hoặc hạ cấp analyzer, cảnh báo, lint không có lý do được duyệt.** Cấm khi không có dòng sổ ngoại lệ (mục 11) tương ứng:
- C#: `#pragma warning disable`, `[SuppressMessage]`, `[ExcludeFromCodeCoverage]`, `<NoWarn>`, `<WarningsNotAsErrors>`, `<TreatWarningsAsErrors>false</TreatWarningsAsErrors>`, `<EnforceCodeStyleInBuild>false`, `<Nullable>disable</Nullable>` hoặc `#nullable disable`, hạ `dotnet_diagnostic.<MÃ>.severity` trong `.editorconfig`/`.globalconfig` xuống `suggestion`/`silent`/`none`, `<NuGetAudit>false</NuGetAudit>`, đặt `<NuGetAuditLevel>` khác `low` hoặc `<NuGetAuditMode>` khác `all` (ngưỡng duy nhất ở mục "Ngưỡng lỗ hổng phụ thuộc" dưới đây), đặt lại hai thuộc tính này ở bất kỳ tệp nào ngoài `Directory.Build.props` gốc của `src/backend/`, `<NuGetAuditSuppress>`, toán tử `!` (null-forgiving) chỉ để tắt cảnh báo nullable mà không chứng minh giá trị khác null.
- TypeScript/Angular: `// eslint-disable-next-line`, `/* eslint-disable */`, `// @ts-ignore`, `// @ts-expect-error`, `// @ts-nocheck`, kiểu `any` hoặc ép `as unknown as X` để né lỗi kiểu, tắt `strict`/`strictTemplates`/`noImplicitAny` trong `tsconfig`, hạ mức rule trong `eslint.config.js`, `// prettier-ignore`.
- npm: chạy `npm audit` với `--audit-level` khác `low`, với `--omit=dev`/`--omit dev`/`--production`, hoặc chỉ trên một phần cây phụ thuộc; `overrides` trong `package.json` chỉ để né cảnh báo audit mà không có dòng sổ mục 11.
- Lệnh: `git commit --no-verify`, bỏ qua hook husky/lint-staged/commitlint.

**Ngưỡng lỗ hổng phụ thuộc (một ngưỡng duy nhất cho toàn dự án).** Mọi lỗ hổng đã công bố, **mọi mức** từ `Low` trở lên, trong **mọi** phụ thuộc (trực tiếp và bắc cầu; npm gồm cả `devDependencies` vì công cụ build và test chạy trong CI có quyền truy cập mã và secret của CI) đều làm kiểm tra thất bại. Giá trị được ghi ở đúng hai nơi và chỉ ở đó:
- Backend: `src/backend/Directory.Build.props` đặt `NuGetAudit=true`, `NuGetAuditMode=all`, `NuGetAuditLevel=low`; cùng `TreatWarningsAsErrors=true`, mọi cảnh báo `NU1901`–`NU1904` thành lỗi build.
- Frontend: script npm kiểm tra lỗ hổng trong `src/frontend/package.json` (tên script chốt ở `GD2-FE-01`) chạy đúng `npm audit --audit-level=low`; CI và người viết gọi script đó, không gõ lệnh khác.

`lo-trinh.md` CL-06, `GD2-CI-01` và NTLV-BC-02 dẫn chiếu ngưỡng này; mọi nơi ghi ngưỡng khác là mâu thuẫn phải báo agent quản lý sửa (mục 0). Lỗ hổng chưa có bản vá: không được tắt kiểm tra; người viết ghi vào "Điểm không chắc chắn" kèm mã advisory, đường phụ thuộc, đánh giá khả năng khai thác trong cách base sử dụng, và đề xuất (thay gói, ghim phiên bản bắc cầu đã vá bằng CPM/`overrides`, hoặc miễn trừ). Ghim phiên bản bắc cầu đã vá (`overrides` của npm, `PackageVersion` của CPM) không phải miễn trừ nhưng vẫn cần dòng sổ mục 11 để được xóa khi gói cha tự nâng. Miễn trừ một advisory **chưa có bản vá**: backend dùng `<NuGetAuditSuppress>` với đúng URL advisory, chỉ hợp lệ với dòng sổ mục 11 do chủ dự án duyệt, ghi mã advisory, lý do không khai thác được, và được xóa trong PR đầu tiên có phiên bản vá; frontend: `npm audit` không có cơ chế miễn trừ từng advisory, nên lựa chọn là thay gói, hoặc ADR do chủ dự án duyệt thêm công cụ audit có danh sách miễn trừ (qua danh sách thư viện được duyệt) — không được đổi tham số của lệnh audit.

```csharp
// ❌ không có dòng sổ, không có restore, áp dụng cho cả phần còn lại của tệp
#pragma warning disable CA1031 // Do not catch general exception types
```

```csharp
// ✅ — chỉ tại vị trí ghi trong dòng NTLV-NL-002 của sổ mục 11, phạm vi một mệnh đề catch, có restore.
#pragma warning disable CA1031 // NTLV-NL-002: lỗi của một vòng quét không được làm dừng dịch vụ phát outbox (KTB-OB-03)
catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
#pragma warning restore CA1031
{
    // ghi log mức Error qua LoggerMessage (kèm CorrelationId trong scope log), chờ chu kỳ quét kế tiếp; không đánh dấu bản ghi nào là đã xử lý
}
```

Cấu hình hạ mức cảnh báo mà **chính một quy tắc BẮT BUỘC trong `docs/rules/` quy định** (ví dụ `dat-ten.md` DT-NET-07 yêu cầu `dotnet_diagnostic.CA1707.severity = none` trong `src/backend/tests/.editorconfig`) vẫn phải có dòng trong sổ mục 11, dẫn chiếu mã quy tắc đó, và mang chú thích mã `NTLV-NL-<số>` tại dòng cấu hình. Không dòng sổ nào được tạo chỉ vì "quy tắc khác cho phép" khi quy tắc đó không nêu đúng mã cảnh báo và đúng tệp.
Ngoại lệ đặt tên (quy tắc `DT-*`) không đi qua sổ này mà đi qua bảng "Ngoại lệ đã duyệt" của `tu-dien-thuat-ngu.md` mục 7. Chỉ thị chặn cảnh báo analyzer/lint (`#pragma`, `SuppressMessage`, `NoWarn`, `eslint`) **không** ghi vào từ điển mục 7 mà ghi vào sổ mục 11 của tài liệu này.
*Kiểm chứng:* tự động (giai đoạn 2) — test quét mã nguồn (mục 10): mọi `#pragma warning disable`, `SuppressMessage`, `NoWarn`, `WarningsNotAsErrors`, `@ts-expect-error` phải chứa mã `NTLV-NL-<số>` có trong mục 11 và đúng vị trí ghi ở đó; ESLint cấu hình `linterOptions.noInlineConfig: true` và `reportUnusedDisableDirectives` mức `error` (chú thích `eslint-disable` trong mã không có tác dụng và bị báo lỗi; ngoại lệ ESLint chỉ khai báo trong `eslint.config.js` kèm chú thích mã `NTLV-NL-<số>`); test đọc `Directory.Build.props` xác nhận đúng ngưỡng lỗ hổng và không tệp `.csproj`/`.props` nào khác đặt `NuGetAudit*`; thủ công — chạy lệnh "CAM-03" của khối lệnh NTLV-RV-04 và đối chiếu từng kết quả với mục 11.

**NTLV-CAM-04 — Cấm dùng mock thay cho test tích hợp với PostgreSQL thật.** Hành vi phụ thuộc cơ sở dữ liệu phải có test tích hợp chạy trên PostgreSQL thật trong Testcontainers (cùng phiên bản chính với môi trường triển khai), với Respawn để làm sạch dữ liệu giữa các test. Hành vi phụ thuộc cơ sở dữ liệu gồm: truy vấn LINQ/SQL (lọc, sắp xếp, phân trang, phạm vi dữ liệu theo cây đơn vị), ràng buộc và chỉ mục (unique, khóa ngoại, check), global query filter xóa mềm, concurrency token `xmin`, giao dịch và outbox, migration, ánh xạ enum sang chuỗi, mã hóa trường khi lưu/đọc, cơ chế chống sửa đổi nhật ký (trigger/quyền/chuỗi băm).
Cấm: `UseInMemoryDatabase`, `UseSqlite` để thay PostgreSQL; mock `I<TenModule>DbContext`, `DbContext`, `DbSet<T>` (ví dụ `Substitute.For<IPhanQuyenDbContext>()`); mock `I<KhaiNiem>Repository` (nếu có theo `kien-truc-backend.md` ADR-BE-06) trong test **nhằm kiểm tra** một trong các hành vi trên.
Được dùng NSubstitute/fake trong unit test (`BaseAuth.Modules.<TenModule>.UnitTests`) cho: logic domain (entity, value object), validator, handler có phụ thuộc thuần không chạm DB (`kien-truc-backend.md` KTB-TEST-03), `TimeProvider`. Dịch vụ bên ngoài dùng phương án gần thật nhất: WireMock.Net cho HTTP, Mailpit cho SMTP, MinIO và ClamAV chạy bằng container cho kho tệp và quét malware.

❌ Kiểm tra "mã vai trò không được trùng" bằng `Substitute.For<IPhanQuyenDbContext>()` cấu hình `DbSet<VaiTro>` giả chứa sẵn một vai trò cùng mã — test này không chứng minh unique index `ix_vai_tro_ma` tồn tại, không chứng minh chỉ mục lọc `da_xoa = false`, và không chứng minh vi phạm unique index được chuyển thành lỗi miền (`kien-truc-backend.md` KTB-LOI-02).
✅ Unit test `TaoVaiTroValidatorTests` kiểm tra mọi quy tắc của validator; integration test trong `BaseAuth.Api.IntegrationTests` (dùng `PostgreSqlFixture`, Respawn) gọi `POST /api/v1/phan-quyen/vai-tro` hai lần cùng mã, lần hai nhận ProblemDetails có `code` = `PhanQuyen.VaiTro.MaDaTonTai`; xóa mềm vai trò rồi tạo lại cùng mã thì thành công.
*Kiểm chứng:* tự động (giai đoạn 2) — `kien-truc-backend.md` KTB-AT-25 (gói `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` không xuất hiện); thủ công — với mỗi slice mới có truy vấn/ghi DB, reviewer tìm được ít nhất một integration test trong `BaseAuth.Api.IntegrationTests` chạy trên `PostgreSqlFixture` đi qua đường ghi/đọc đó; không đạt nếu chỉ có unit test với mock; lệnh "CAM-04" của khối lệnh NTLV-RV-04 không có kết quả.

**NTLV-CAM-05 — Cấm "tương tự cho phần còn lại".** Cấm trong mã, test, tài liệu, báo cáo, mô tả PR, câu trả lời của agent: "tương tự…", "làm tương tự cho các module khác", "để ngắn gọn…", "v.v.", "...", "…", "phần còn lại giữ nguyên", "các trường hợp khác tương tự", liệt kê một ví dụ thay cho danh sách đầy đủ được yêu cầu. Khi gói việc yêu cầu N mục (8 module, mọi endpoint, mọi khóa i18n `vi`/`en`, mọi dòng ma trận liên quan), kết quả phải có đủ N mục viết ra tường minh. Dấu "…"/"..." chỉ được dùng: để biểu thị biến trong mẫu (`<Slice>`, `Chua…` khi mô tả một họ từ trong tài liệu quy tắc); trong ví dụ mã của tài liệu quy tắc để chỉ "đối số bất kỳ" (`Assert.Skip(...)`); hoặc trong đoạn mã được trích ngắn có ghi rõ "trích". Ký hiệu khoảng mã quy tắc `DT-QH-01..04` nghĩa là liệt kê đủ mọi mã từ 01 đến 04, không phải bỏ lửng.

❌ Báo cáo: "Đã thêm permission code cho module PhanQuyen; các module khác tương tự."
❌ Tệp `en.json` chỉ có khóa của màn hình danh sách, "các màn hình khác dịch sau".
✅ Báo cáo liệt kê đủ từng lớp `<TenModule>QuyenHan` đã thêm và từng hằng; hoặc ghi tường minh các module **chưa** làm trong mục "Việc chưa làm".
*Kiểm chứng:* thủ công — reviewer chạy lệnh "CAM-05" của khối lệnh NTLV-RV-04, đọc mô tả PR và báo cáo; mỗi kết quả không thuộc trường hợp được phép là không đạt; reviewer đếm số mục thực có so với số mục gói việc yêu cầu.

**NTLV-CAM-06 — Cấm làm một phần rồi báo hoàn thành.** Gói việc chỉ được báo "hoàn thành" khi mọi mục trong phạm vi và mọi mục Definition of Done (mục 6) đều đạt. Nếu có mục chưa đạt, trạng thái báo cáo phải là "hoàn thành một phần" và liệt kê đủ mục chưa đạt (NTLV-BC-04). Không được đổi phạm vi gói việc cho khớp với phần đã làm.
❌ Gói việc "slice `KhoaTaiKhoan` gồm thu hồi phiên đăng nhập và ghi nhật ký an ninh"; PR chỉ đổi trạng thái tài khoản, báo "xong slice `KhoaTaiKhoan`".
*Kiểm chứng:* thủ công — reviewer lập bảng đối chiếu từng mục phạm vi của gói việc với tệp/test chứng minh; mục nào không có bằng chứng mà báo cáo ghi "hoàn thành" là không đạt (và là vi phạm trung thực theo NTLV-VP-02).

**NTLV-CAM-07 — Cấm nuốt exception và lỗi.** Cấm:
- `catch { }`, `catch (Exception) { }`, `catch (Exception) { return null; }`, `catch (Exception ex) { _logger.LogError(ex, ...); }` rồi tiếp tục như thành công.
- Bắt `Exception` chung (`catch (Exception)`, `catch (Exception ex)`, `catch` không kiểu) ở bất kỳ đâu ngoài **danh sách đóng các vị trí biên** dưới đây. Ngoài các vị trí đó chỉ được bắt kiểu exception cụ thể mà mã biết cách xử lý, ở đúng nơi kiến trúc quy định: handler không chứa khối `catch` (`kien-truc-backend.md` KTB-AT-23); việc chuyển `DbUpdateConcurrencyException` thành lỗi `HeThong.ConcurrencyToken.XungDot` và vi phạm unique index đã biết thành lỗi miền nằm trong `IExceptionHandler` của Building Blocks và cài đặt repository (KTB-LOI-02).
- Gọi bất đồng bộ không chờ (`_ = GuiAsync(...)`, `async void` ngoài event handler của framework) làm mất exception.
- Frontend: `.subscribe({ error: () => {} })`, `catchError(() => of([]))` hoặc `catchError(() => EMPTY)` che lỗi khỏi người dùng, `.catch(() => {})`, `try { ... } catch { }`.
- Trả thông báo lỗi chung chung ("Có lỗi xảy ra") mà không có mã lỗi và không ghi log có correlation ID.

**Danh sách đóng các vị trí biên được bắt `Exception` chung.** Chỉ hai vị trí sau, cả hai nằm trong lớp cài đặt dịch vụ phát outbox của `BaseAuth.BuildingBlocks.Infrastructure` (`kien-truc-backend.md` ADR-BE-04, KTB-OB-03), mỗi vị trí có dòng sổ mục 11 (NTLV-NL-002) cho `CA1031`:
1. Quanh lời gọi **một** handler integration event cho **một** bản ghi outbox: lỗi của handler này không được chặn các handler và bản ghi khác (KTB-OB-03 bước 3).
2. Quanh **một vòng quét** trong vòng lặp của `BackgroundService`: lỗi tạm thời (mất kết nối DB) không được làm dừng host. Từ .NET 8, exception không bắt trong `BackgroundService` làm dừng host theo mặc định.

Điều kiện bắt buộc tại cả hai vị trí: (a) mệnh đề `when` loại trừ trường hợp đang dừng (`OperationCanceledException` khi `stoppingToken` đã hủy phải lan ra); (b) ghi log có cấu trúc qua `LoggerMessage`, mức `Error`, kèm `CorrelationId` của bản ghi (khi có) và Id bản ghi, không kèm nội dung event chưa che; (c) với vị trí 1: tăng số lần thử lại, lưu thông tin lỗi vào bản ghi outbox, **không** đánh dấu đã xử lý (KTB-OB-03 bước 3); với vị trí 2: không đánh dấu bản ghi nào là đã xử lý, chờ chu kỳ quét kế tiếp; (d) có integration test chứng minh: handler ném exception thì bản ghi không được đánh dấu xử lý xong và số lần thử lại tăng; mất kết nối DB trong một vòng quét thì dịch vụ vẫn chạy ở vòng kế tiếp.

Các thành phần sau **không** thuộc danh sách và không được bắt `Exception` chung, vì framework đã bắt ở biên của nó:
- Job Quartz.NET (KTB-TV-01): exception không bắt trong `IJob.Execute` được Quartz.NET bọc thành `JobExecutionException` và chuyển cho listener; listener của TacVuNen ghi `LanChay` với `KetQua.ThatBai`. Thân job không có khối `catch` chung.
- Hub SignalR: exception trong phương thức hub được SignalR bắt và trả lỗi chung cho client; hub không có khối `catch` chung.
- Middleware và endpoint: exception lan tới `IExceptionHandler` toàn cục của `BaseAuth.BuildingBlocks.Api` (đăng ký bằng `UseExceptionHandler`), nơi duy nhất chuyển exception chưa xử lý thành ProblemDetails `500` mã `HeThong.Loi.KhongXacDinh` (`api.md`); middleware tự viết không bọc `next` trong `catch` chung.

Thêm một vị trí vào danh sách đóng là sửa quy tắc này (NTLV-CAM-14) kèm dòng sổ mục 11 mới do chủ dự án duyệt.

```csharp
// ❌
try
{
    await _smtpClient.SendAsync(mimeMessage, cancellationToken);
}
catch (Exception)
{
    // bỏ qua, gửi lại sau
}
```

✅ Exception không xử lý được thì để lan tới bộ xử lý lỗi toàn cục của building block, trả ProblemDetails (RFC 9457) có `code`, `traceId`, `correlationId`, không lộ chi tiết nội bộ (`api.md`, mục "Không lộ chi tiết nội bộ"). Lỗi nghiệp vụ dự đoán được trả qua `Result`/`Error` với mã lỗi theo `dat-ten.md` DT-KHAC-01 (`kien-truc-backend.md` ADR-BE-05, KTB-LOI-01). Lỗi của tác vụ gửi thông điệp được ghi trạng thái thất bại vào `ThongDiep`, có retry theo chính sách Polly đã cấu hình, và ghi log có cấu trúc. Frontend để interceptor lỗi dùng chung hiển thị thông báo theo khóa `loi.*`; component chỉ bắt lỗi khi có xử lý cụ thể cho mã lỗi đó (ví dụ hiển thị lỗi tại trường `ma` khi nhận `PhanQuyen.VaiTro.MaDaTonTai`).
*Kiểm chứng:* tự động (giai đoạn 2) — kiểm tra mức `error` ở mục 10 (bắt `Exception` chung, khối `catch` rỗng, exception bị bỏ qua, `async void`, task không chờ) và KTB-AT-23; `CA1031` chỉ được chặn tại hai vị trí của NTLV-NL-002; thủ công — chạy lệnh "CAM-07" của khối lệnh NTLV-RV-04; reviewer đọc mọi khối `catch`/`catchError` mới: đạt khi mỗi khối bắt kiểu cụ thể và (a) ném lại, (b) chuyển thành `Result`/ProblemDetails có mã lỗi, hoặc (c) ghi trạng thái thất bại có thể truy vết; không đạt nếu khối kết thúc mà người gọi không biết đã có lỗi.

**NTLV-CAM-08 — Cấm báo hoàn thành khi chưa build, chưa chạy test, chưa chạy lint.** Báo cáo hoàn thành phải kèm bằng chứng theo mục 4 cho chính commit cuối cùng của gói việc. "Đã build trên máy tôi" không kèm đầu ra là không có bằng chứng. Kết quả của commit cũ hơn không có giá trị cho commit mới hơn. Nếu không chạy được một lệnh (thiếu Docker, thiếu mạng), báo cáo ghi "chưa kiểm chứng" cho phần đó kèm nguyên nhân (NTLV-KK-06), không được ghi "đạt".
*Kiểm chứng:* thủ công — reviewer chạy lại các lệnh trong báo cáo trên commit được báo cáo; không đạt nếu báo cáo thiếu lệnh bắt buộc của NTLV-BC-02 hoặc kết quả chạy lại khác kết quả báo cáo. Từ giai đoạn 2, CI xanh trên commit cuối là điều kiện cần.

**NTLV-CAM-09 — Cấm sửa test cho khớp với mã sai.** Khi một test thất bại, người viết xác định bên nào sai **theo đặc tả** (gói việc, ADR, quy tắc, từ điển, yêu cầu tuân thủ), không theo việc bên nào dễ sửa hơn. Cấm:
- Đổi giá trị mong đợi trong assert thành giá trị mà mã đang trả về mà không chứng minh giá trị mới đúng đặc tả.
- Chấp nhận snapshot Verify (`*.received.*` → `*.verified.*`) hoặc cập nhật snapshot Vitest (`vitest -u`) mà không đọc từng thay đổi.
- Đổi đầu vào test để tránh ca làm mã lỗi.

❌ Test `DangNhap_KhiSaiMatKhau5Lan_TamKhoaTaiKhoan` đỏ vì mã tạm khóa ở lần thứ 6; người viết đổi tên và dữ liệu test thành 6 lần.
✅ Đối chiếu `ChinhSachMatKhau.SoLanDangNhapSaiToiDa` và đặc tả: tạm khóa khi đạt số lần sai tối đa → sửa mã. Nếu đặc tả thật sự là 6, PR ghi rõ nguồn đặc tả và lý do test cũ sai.
*Kiểm chứng:* thủ công — với mọi thay đổi giá trị mong đợi/snapshot trong test đã có, mô tả PR phải có mục "Test đã sửa" ghi: test nào, giá trị cũ, giá trị mới, nguồn đặc tả chứng minh giá trị mới đúng. Không đạt nếu thiếu, hoặc nếu reviewer thấy giá trị mới trái đặc tả.

**NTLV-CAM-10 — Cấm hạ chuẩn bảo mật để "chạy được".** Cấm (danh sách không đầy đủ — mọi thay đổi làm yếu kiểm soát an ninh đều thuộc mục này):
- Xác thực/phân quyền: `[AllowAnonymous]`/`AllowAnonymous()` cho endpoint nghiệp vụ; endpoint thiếu permission code (trái `dat-ten.md` DT-QH-04); bỏ áp dụng phạm vi dữ liệu trong truy vấn; tắt MFA bắt buộc cho vai trò quản trị trong seed hoặc cấu hình; nới chính sách mật khẩu, khóa tài khoản, thời gian sống của phiên/token so với **giá trị đã chốt**. Giá trị đã chốt là giá trị ghi trong: ADR-0005 (thời gian sống access token, refresh token, mã ủy quyền; luồng OIDC), ADR-0006 (thời gian sống phiên BFF và cookie), ADR-0012 (thuật toán và số vòng băm mật khẩu), và tài liệu quy tắc xác thực (giá trị mặc định và giới hạn tối thiểu của các trường `ChinhSachMatKhau`, trong đó có `SoLanDangNhapSaiToiDa`). Cấu hình mặc định trong `appsettings.json` hoặc seed lỏng hơn giá trị đó, hoặc validator cho phép quản trị viên đặt giá trị lỏng hơn giới hạn tối thiểu, là vi phạm; quản trị viên đổi tham số lúc chạy **trong** giới hạn đã chốt không phải vi phạm. Khi tài liệu chứa giá trị chưa được duyệt, gói việc phụ thuộc giữ "Chưa bắt đầu" (`lo-trinh.md` mục 0), không tự chọn giá trị.
- BFF/trình duyệt: lưu token trong `localStorage`/`sessionStorage`/bộ nhớ JavaScript; cookie thiếu `HttpOnly`, `Secure`, hoặc `SameSite` khác `Strict`; `DisableAntiforgery()`; CORS `AllowAnyOrigin`/`AllowCredentials` với origin rộng; tắt Trusted Types (`require-trusted-types-for 'script'`).
- CSP, tách theo chỉ thị:
  - `script-src` (và `default-src` khi đóng vai trò `script-src`): cấm `'unsafe-inline'`, `'unsafe-eval'`, `'unsafe-hashes'`, `*`, `data:`, `http:`, `https:` (nguồn rộng). Script được nạp bằng nonce mỗi request do BFF sinh, kèm `'strict-dynamic'` (`lo-trinh.md` gói BFF phục vụ tệp tĩnh). Không có ngoại lệ: không ADR nào do agent đề xuất được nới chỉ thị này; chỉ chủ dự án đổi được bằng cách sửa chính quy tắc này.
  - `style-src`: mục tiêu là nonce (BFF chèn cùng nonce cho thẻ `<style>` mà Angular sinh, qua cơ chế nonce CSP của Angular). `'unsafe-inline'` trong `style-src` bị cấm, **trừ khi** có ADR CSP (NTLV-GP-03 mục 4) được chủ dự án duyệt, dựa trên spike chứng minh thư viện giao diện đã chọn không hoạt động được với nonce, và ADR ghi rõ chỉ thị CSP chính xác được phép cùng điều kiện quay lại nonce. Thuộc tính `style` gán qua binding của Angular dùng CSSOM nên không cần `'unsafe-inline'`; nhu cầu `'unsafe-inline'` chỉ phát sinh từ thuộc tính `style="..."` trong HTML tĩnh hoặc thẻ `<style>` không mang nonce.
- HTML không tin cậy: cấm gọi `bypassSecurityTrustHtml`, `bypassSecurityTrustStyle`, `bypassSecurityTrustScript`, `bypassSecurityTrustUrl`, `bypassSecurityTrustResourceUrl`; cấm gán `innerHTML`/`outerHTML`/`insertAdjacentHTML` trực tiếp. Ngoại lệ duy nhất: một vị trí hiển thị HTML đã được ADR cho phép đích danh (theo `lo-trinh.md`, gói frontend về Trusted Types/DOMPurify), và tại vị trí đó HTML **bắt buộc** đi qua DOMPurify bên trong Trusted Types policy duy nhất của ứng dụng trước khi gán. Gán HTML ở vị trí không có ADR, hoặc ở vị trí có ADR mà không qua DOMPurify, đều là vi phạm.
- Truyền tải/mật mã: `DangerousAcceptAnyServerCertificateValidator`, `ServerCertificateCustomValidationCallback = (...) => true`, `RequireHttpsMetadata = false` ngoài cấu hình Development, thuật toán băm/mã hóa yếu hơn ADR quy định, khóa/secret ghi cứng hoặc commit vào repo.
- Kết nối PostgreSQL (Npgsql): connection string có `Trust Server Certificate=true` (mọi cách viết: có/không dấu cách, hoa/thường); `SSL Mode` khác `VerifyFull` trong cấu hình của môi trường khác Development (cấm `Disable`, `Allow`, `Prefer`, `Require`, `VerifyCA`: theo tài liệu bảo mật của Npgsql, `Require` mã hóa nhưng không chống giả mạo máy chủ, `VerifyCA` không kiểm tra tên máy chủ). Connection string do Testcontainers sinh trong project test không thuộc mục này.
- Dữ liệu và nhập liệu: dùng `FromSqlRaw`/`ExecuteSqlRaw*` (cấm hoàn toàn, chỉ dùng `FromSql`/`ExecuteSql` với chuỗi nội suy được tham số hóa — `kien-truc-backend.md` KTB-AT-32), nối chuỗi vào câu SQL bằng bất kỳ cách nào khác, bỏ validator phía server vì "client đã kiểm tra", tắt quét malware hoặc cho tải xuống tệp chưa quét, ghi mật khẩu/token/secret/dữ liệu cá nhân chưa che vào log hoặc nhật ký.
- Vận hành: bật Scalar/OpenAPI UI ở Production; trả stack trace, thông điệp exception, câu SQL hoặc tên bảng/ràng buộc trong ProblemDetails ở môi trường khác `Development` (`api.md`); tắt rate limiting cho endpoint xác thực; tắt security headers; bỏ qua cảnh báo lỗ hổng NuGetAudit/`npm audit`.
- Container chạy bằng `root`. Quy định đóng: (a) image do base build (`api`, `bff` theo `dat-ten.md` DT-TK-02) có chỉ thị `USER` với người dùng không phải root ở giai đoạn cuối của Dockerfile, không ngoại lệ; (b) dịch vụ bên thứ ba trong `deploy/compose*.yaml` có tiến trình chính chạy với UID khác 0 sau khi khởi động xong — đặt `user:` không phải root khi image hỗ trợ, hoặc dùng image mà entrypoint chính thức tự hạ quyền sau bước khởi tạo; (c) dịch vụ nào mà tiến trình chính vẫn chạy với UID 0 chỉ được phép khi có tên trong danh sách ngoại lệ của ADR-0018 kèm lý do và biện pháp bù (ví dụ `read_only`, `cap_drop: [ALL]`). Không có trong danh sách đó là vi phạm.
- Dùng `#if DEBUG` hoặc kiểm tra tên môi trường để bỏ qua một kiểm soát an ninh.

Khác biệt hợp lệ giữa Development và Production (Mailpit thay SMTP thật, chứng chỉ `dotnet dev-certs`, Aspire dashboard) chỉ được khai báo trong cấu hình theo môi trường (`appsettings.Development.json`, AppHost), không được làm thay đổi logic kiểm soát an ninh trong mã, và phải được liệt kê trong tài liệu triển khai.
Mục này **không có ngoại lệ** qua sổ mục 11; mọi đề xuất lệch phải qua ADR được chủ dự án duyệt (NTLV-GP-03 mục 4 và 6).
*Kiểm chứng:* tự động (giai đoạn 2) — test tích hợp DT-QH-04 (mọi endpoint có đúng một permission code), test cookie DT-KHAC-11, test security headers và CSP, test ProblemDetails ở môi trường `Production` của `api.md`, BannedApiAnalyzers KTB-AT-30..32 và test kiến trúc cấm tham chiếu API nguy hiểm (mục 10); test cấu hình đọc mọi `appsettings.*.json` khác Development và tệp compose: không có `Trust Server Certificate`, `SSL Mode` bằng `VerifyFull`; job CI kiểm tra UID của tiến trình chính trong mọi container sau khi compose `healthy` (`docker compose top`): UID ≠ 0 hoặc dịch vụ có tên trong danh sách ngoại lệ của ADR-0018; thủ công — chạy lệnh "CAM-10" của khối lệnh NTLV-RV-04; mỗi kết quả phải được reviewer xác nhận là hợp lệ (ví dụ `AllowAnonymous` trên endpoint đăng nhập theo ADR xác thực; `localStorage` trong tệp được ADR cho phép), ghi xác nhận vào nhận xét review.

**NTLV-CAM-11 — Cấm copy-paste thay cho dùng building block.** Logic xuyên suốt phải dùng building block, không chép lại trong module: xử lý lỗi và ProblemDetails, correlation ID, lấy chủ thể hiện tại (`IChuTheHienTai`, không đọc `ClaimsPrincipal` — `dat-ten.md` DT-TRON-07), tạo khóa cache (`CacheKey.Tao`), phân trang (`PagedResult<T>`), ghi nhật ký kiểm toán/an ninh, áp dụng phạm vi dữ liệu, `Masking`, `FieldEncryption`, idempotency, outbox, kiểm tra quyền, interceptor lỗi/CSRF và các thành phần `shared` phía frontend.
Khi building block chưa đáp ứng nhu cầu: mở rộng building block (kèm test của building block) trong cùng gói việc hoặc báo agent quản lý để có gói việc riêng — không chép rồi sửa trong module. Khi cùng một logic xuyên suốt xuất hiện ở module thứ hai, phải đưa vào building block thay vì chép lần thứ hai.
❌ Module ToChuc tự viết bộ chuyển `DbUpdateConcurrencyException` → ProblemDetails giống hệt `IExceptionHandler` của Building Blocks.
❌ Component frontend tự gọi `HttpClient` và tự dịch mã lỗi thay vì dùng interceptor lỗi trong `core`.
*Kiểm chứng:* tự động một phần — test kiến trúc DT-TRON-07 và DT-KHAC-08 của `dat-ten.md`; thủ công — reviewer tìm trong building block và các module khác logic tương đương với mọi khối logic mới từ 10 dòng trở lên; không đạt khi tìm thấy khối tương đương về nghĩa mà diff không dùng lại.

**NTLV-CAM-12 — Cấm thêm phụ thuộc ngoài danh sách được duyệt.** Mọi phụ thuộc trực tiếp mới (NuGet, npm kể cả `devDependencies`, `dotnet tool`, GitHub Action của bên thứ ba, image Docker cơ sở, dịch vụ chạy dạng container trong `deploy/` hoặc AppHost) phải có bản ghi trong `docs/adr/thu-vien-duoc-duyet.json` **trước** khi thêm; nếu chưa có, viết ADR (NTLV-GP-03 mục 1).

**Tệp danh sách `docs/adr/thu-vien-duoc-duyet.json`.** Định dạng JSON, một mảng bản ghi; tên khóa và giá trị liệt kê do ADR-0007 chốt theo `dat-ten.md`. Mỗi bản ghi có đủ các trường mang nghĩa sau:

| Trường | Nội dung |
|---|---|
| Loại | Một trong: gói NuGet; gói npm; `dotnet tool`; GitHub Action; image Docker cơ sở (dòng `FROM`); dịch vụ chạy dạng container |
| Tên | Tên chính xác (`Riok.Mapperly`), hoặc tiền tố họ gói kết thúc bằng dấu chấm (`OpenIddict.`) — xem "Họ gói" dưới đây; với Action: `<chủ>/<tên>`; với image: tên image không kèm tag |
| Phiên bản | Khoảng phiên bản được duyệt (ví dụ major được duyệt); với Action và image: phiên bản tương ứng với SHA/digest được ghim |
| Giấy phép | Mã SPDX (với dịch vụ container: SPDX hoặc tên giấy phép nguyên văn khi không có mã SPDX) |
| Căn cứ | Mã ADR (`ADR-NNNN`, `ADR-BE-<số>`), mã quy tắc, hoặc mục nhật ký quyết định của ADR rút gọn |
| Ghi chú | Điều kiện dùng (ví dụ "chỉ trong project test", "chỉ Development"), nghĩa vụ giấy phép phải tuân |

Cập nhật tệp: chỉ qua PR có căn cứ đã duyệt (ADR đã duyệt, hoặc mục nhật ký của ADR rút gọn); PR sửa tệp này tuân NTLV-CAM-14 (không gộp với mã cần thay đổi đó để đạt, trừ khi căn cứ đã được duyệt trước). Người duyệt bản ghi: chủ dự án (qua ADR) cho bản ghi mới; agent quản lý cho cập nhật phiên bản theo ADR rút gọn. ADR-0007 tạo tệp với bản ghi ban đầu cho mọi thành phần mà quyết định đã chốt và các ADR đã duyệt chọn; `GD2-CI-01` dựng job CI đọc tệp này.

**Họ gói.** Một bản ghi họ gói (tên là tiền tố có ít nhất hai đoạn, ví dụ `Microsoft.Extensions.`, `Microsoft.AspNetCore.`, `Microsoft.EntityFrameworkCore.`, `OpenIddict.`, `Testcontainers.`) bao phủ mọi gói có tên bắt đầu bằng tiền tố đó, khi đồng thời: gói cùng chủ sở hữu đã xác minh trên nuget.org/npm (cùng scope npm) với gói được nêu trong căn cứ; giấy phép của gói con thuộc tập D của nhóm 1 dưới đây (gói con ngoài tập D cần bản ghi riêng) (kiểm bằng công cụ liệt kê giấy phép); gói con không nằm trong danh sách cấm. Cấm bản ghi họ gói chỉ một đoạn (`Microsoft.`, `System.`). Danh sách cấm luôn thắng họ gói: `Microsoft.EntityFrameworkCore.InMemory` vẫn bị cấm dù họ `Microsoft.EntityFrameworkCore.` được duyệt. Gói bắt buộc của nền tảng không được quyết định đã chốt nêu tên (Npgsql, provider EF Core cho PostgreSQL, gói đặt tên snake_case cho EF Core, `Testcontainers.PostgreSql`, `dotnet-ef`, actionlint) phải có bản ghi riêng hoặc thuộc một họ gói trong tệp; ADR-0007 tạo các bản ghi này ngay từ đầu.

**Điều kiện giấy phép — hai nhóm.** Tập giấy phép cụ thể do ADR-0007 quyết định (ADR-0007 mục "Ranh giới với rules"); quy tắc này chỉ phân nhóm và quy định cơ chế. Khi câu chữ dưới đây khác ADR-0007 đã duyệt, ADR-0007 thắng (mục 0) và agent quản lý sửa quy tắc này.
1. **Thành phần liên kết vào mã hoặc chạy trong quy trình build/test/CI** (gói NuGet, gói npm, `dotnet tool`, GitHub Action), theo tầng của ADR-0007:
   - Phụ thuộc trực tiếp: tập D = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`} (ADR-0007 QĐ 1), cộng ngoại lệ có tên do chủ dự án duyệt: `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` mang giấy phép `PostgreSQL` (ADR-0007 QĐ 3). Ngoại lệ có tên được ghi trong cột "Ghi chú" của bản ghi kèm căn cứ.
   - Phụ thuộc bắc cầu nằm trong sản phẩm được phân phối (assembly trong image `api`/`bff`, JavaScript trong bundle): tập G = D ∪ {`ISC`, `0BSD`, `BlueOak-1.0.0`, `PostgreSQL`, `CC0-1.0`, `Unlicense`} (ADR-0007 QĐ 2).
   - Phụ thuộc bắc cầu chỉ chạy lúc build/test, không nằm trong sản phẩm: G ∪ {`MPL-2.0`, `CC-BY-4.0`}, dùng nguyên bản không sửa đổi (ADR-0007 QĐ 4).
   - Giấy phép khác — kể cả "source-available", miễn phí có điều kiện doanh thu, copyleft — cần ADR do chủ dự án duyệt nêu điều kiện (ví dụ QuestPDF, ADR-0007 QĐ 6).
2. **Dịch vụ và môi trường chạy dạng container** (PostgreSQL, máy chủ cho vai trò `redis`, kho đối tượng, ClamAV, Mailpit; image cơ sở trong dòng `FROM` của Dockerfile như image runtime .NET, Node, hệ điều hành): không liên kết vào mã của base, chỉ giao tiếp qua giao thức mạng hoặc là môi trường chạy. Giấy phép được phép là giấy phép nguồn mở được OSI công nhận, kể cả copyleft như `GPL-2.0-only` của ClamAV, với điều kiện dùng nguyên bản, không sửa, không phân phối lại bản sửa đổi, không liên kết mã của dịch vụ vào mã của base (ADR-0007 QĐ 5). Image cơ sở gồm nhiều thành phần với giấy phép khác nhau nên không xét theo một mã SPDX; bản ghi của image cơ sở ghi giấy phép của thành phần chính (ví dụ runtime .NET `MIT`) và nguồn công bố giấy phép của bản phân phối hệ điều hành. Bản ghi nhóm này ghi giấy phép theo **đúng phiên bản image được ghim** và nghĩa vụ phải tuân; ADR của dịch vụ (ADR-0013 cho kho tệp và quét malware, ADR-0018 cho triển khai) và tài liệu triển khai ghi lại các thông tin đó. Giấy phép không phải nguồn mở theo OSI (SSPL, RSAL, BSL, source-available) cần ADR do chủ dự án duyệt và ADR phải so sánh với phương án nguồn mở; Redis server từ 7.4 rơi vào trường hợp này nên ADR-0007 QĐ 5 đề xuất Valkey (`BSD-3-Clause`) cho vai trò `redis`.

Điều kiện khác của mọi bản ghi: còn được bảo trì; hỗ trợ .NET 10 hoặc Angular 22/Node 24 (khi áp dụng); không có lỗ hổng chưa vá theo ngưỡng của NTLV-CAM-03. Mô tả PR thêm phụ thuộc ghi giấy phép (mã SPDX) của từng gói (KTB-PT-02).

**SonarAnalyzer.CSharp.** Kho mã `SonarSource/sonar-dotnet` (tệp `LICENSE.txt`, tra ngày 2026-11-29) dùng "SONAR Source-Available License v1.0" (bản cập nhật 2024-11-13), không thuộc tập nào của nhóm 1. Vì vậy SonarAnalyzer.CSharp **không** có bản ghi trong danh sách thư viện được duyệt và không được thêm, cho đến khi chủ dự án quyết định qua câu hỏi mở `CH-01` (`tien-do.md` mục 4) và ADR tương ứng. Tài liệu này không phụ thuộc vào SonarAnalyzer: mọi kiểm tra ở mục 10 dùng công cụ thuộc nhóm 1.

**Gói bị cấm — hai cấp.**

| Cấp | Gói | Căn cứ | Ai được đổi |
|---|---|---|---|
| (a) Cấm theo quyết định của chủ dự án | `MediatR` phiên bản ≥ 13.0.0 (bản thương mại); `AutoMapper` phiên bản ≥ 15.0.0 (bản thương mại); `MassTransit` phiên bản ≥ 9.0.0; `FluentAssertions` phiên bản ≥ 8.0.0; mọi gói `Duende.*` | Quyết định đã chốt | Chỉ chủ dự án, bằng quyết định mới. Agent không được viết ADR đề xuất gỡ cấm. |
| (b) Cấm do ADR hoặc quy tắc | `MediatR` phiên bản < 13.0.0 và `AutoMapper` phiên bản < 15.0.0 (ADR-0008, ADR-0009 chọn phương án khác; `kien-truc-backend.md` KTB-PT-02 cấm theo tên gói); mọi gói `Hangfire*` (ADR-BE-08, ADR-0011 chọn Quartz.NET); Wolverine làm outbox (ADR-BE-04, ADR-0010); `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` (`kien-truc-backend.md` KTB-PT-02, KTB-TEST-04); `primeng`, mọi gói `@primeuix/*` và `@primeng/*` (ADR-0007 QĐ 6, ADR-0014); `QuestPDF` khi chưa có ADR riêng được duyệt (ADR-0007 QĐ 6) | ADR hoặc quy tắc nêu ở cột trước | ADR mới thay thế ADR/quy tắc đó, được chủ dự án duyệt (NTLV-GP-05) |

Keycloak và Duende IdentityServer dưới mọi hình thức (package, image, dịch vụ ngoài) bị cấm theo quyết định đã chốt về xác thực (NTLV-GP-05); CI kiểm tra cả tên image trong tệp compose.

Cách thêm: NuGet qua Central Package Management (`Directory.Packages.props`), cấm `VersionOverride` và cấm `Version` trong `.csproj`; npm ghi phiên bản trong `package.json` và commit `package-lock.json`; GitHub Action ghim theo commit SHA đầy đủ; image ghim theo digest.
*Kiểm chứng:* tự động (giai đoạn 2) — job CI đọc `docs/adr/thu-vien-duoc-duyet.json` và so với: gói trong `Directory.Packages.props`, `package.json` (dependencies và devDependencies), `dotnet-tools.json`, `uses:` trong `.github/workflows/`, `FROM` trong Dockerfile, `image:` trong tệp compose; mọi phụ thuộc không có bản ghi (theo tên chính xác hoặc họ gói) hoặc nằm trong danh sách cấm làm job thất bại; công cụ liệt kê giấy phép quét cả cây phụ thuộc NuGet và npm theo các tập của nhóm 1 (trực tiếp: D và ngoại lệ có tên; bắc cầu trong sản phẩm: G; bắc cầu chỉ build/test: G ∪ {`MPL-2.0`, `CC-BY-4.0`}) và kiểm bundle không chứa mã của gói chỉ build/test; NuGetAudit và `npm audit` theo ngưỡng của NTLV-CAM-03; thủ công — chạy lệnh "CAM-12" của khối lệnh NTLV-RV-04 và đối chiếu mọi dòng thêm với tệp danh sách và căn cứ của bản ghi.

**NTLV-CAM-13 — Cấm thao tác git phá vỡ quy trình.** Theo quyết định đã chốt "không force push":
- Cấm **mọi** dạng force push — `git push --force`, `git push -f`, `git push --force-with-lease`, `git push --force-if-includes`, refspec có tiền tố `+` (`git push origin +<nhanh>`) — lên **mọi** nhánh trên remote, kể cả nhánh gói việc chỉ một người dùng, kể cả nhánh chưa có PR. Không có ngoại lệ.
- Cấm xóa rồi tạo lại một nhánh đã push để thay lịch sử của nó.
- Sai sót trong commit đã push được sửa bằng **commit mới** (kể cả `git revert`). `git rebase`, `git commit --amend`, squash cục bộ chỉ được dùng cho commit **chưa từng push**. Muốn cập nhật nhánh gói việc theo `main` thì merge `main` vào nhánh, không rebase nhánh đã push. Gộp commit khi merge PR do GitHub thực hiện (squash merge) không phải force push và được phép.
- Cấm push trực tiếp lên `main` sau lần push đầu tiên (lần đầu chỉ sau khi chủ dự án duyệt rules).
- Cấm commit tệp bí mật (`.env`, khóa, chứng chỉ, `appsettings.*.json` chứa secret thật); cấm `--no-verify`.

Commit cục bộ được phép bất kỳ lúc nào. Sau lần push đầu tiên, mỗi gói việc làm trên nhánh `gd<số>/<nhom-viet-thuong>-<số thứ tự>` và một PR (`lo-trinh.md` mục 1.1). `lo-trinh.md` mục 1.1 hiện ghi phạm vi hẹp hơn ("nhánh đã có PR mở hoặc `main`"); theo mục 0, quy tắc này áp dụng và agent quản lý sửa lộ trình cho khớp.
*Kiểm chứng:* tự động (giai đoạn 2) — ruleset của repo GitHub áp dụng cho **mọi** nhánh (`~ALL`) bật "Block force pushes", và ruleset của `main` bật thêm "Restrict deletions" (cấu hình ở `GD2-CI-01`); branch protection của `main` theo NTLV-RV-09; quét secret trong CI; thủ công — reviewer kiểm tra PR đi từ nhánh riêng, sự kiện "force-pushed" không xuất hiện trong dòng thời gian của PR, và lịch sử nhánh `main` không bị viết lại.

**NTLV-CAM-14 — Cấm sửa quy tắc, từ điển, ngưỡng để hợp thức hóa vi phạm.** Cấm sửa `docs/rules/*`, `tu-dien-thuat-ngu.md`, `.editorconfig`, `Directory.Build.props`, `eslint.config.js`, cấu hình test kiến trúc, ngưỡng coverage, danh sách thư viện **trong cùng PR** với mã cần thay đổi đó để đạt, trừ khi thay đổi quy tắc đã được duyệt trước theo đúng quy trình của tài liệu đó (ví dụ quy trình thêm thuật ngữ, từ điển mục 6). Agent viết mã không tự sửa từ điển: đề xuất thuật ngữ mới được báo cho agent quản lý.
*Kiểm chứng:* thủ công — PR chứa đồng thời thay đổi ở các tệp trên và mã nguồn thì reviewer kiểm tra thay đổi quy tắc có phê duyệt riêng (ADR, dòng lịch sử thay đổi có người duyệt, hoặc commit từ điển đứng trước theo từ điển mục 6); không có thì không đạt.

## 4. Bằng chứng bắt buộc khi báo hoàn thành

**NTLV-BC-01 (BẮT BUỘC) — Báo cáo hoàn thành theo mẫu.** Mọi báo cáo hoàn thành gói việc (mô tả PR, hoặc báo cáo của agent gửi agent quản lý) có đủ các phần sau, theo đúng thứ tự, không bỏ phần nào:

```markdown
## Gói việc
Mã gói (GD<số>-<NHÓM>-<số>) | Mức model (Mạnh / Tiêu chuẩn) | Phiên/người viết

## Trạng thái
Hoàn thành | Hoàn thành một phần | Bị chặn

## Phạm vi
| Mục trong gói việc | Trạng thái (Đạt / Chưa làm / Không áp dụng) | Bằng chứng (tệp, test, lệnh) |

## Lệnh đã chạy và kết quả
Commit: <SHA đầy đủ của commit được kiểm chứng>
| Lệnh | Thư mục | Kết quả (trích nguyên văn dòng tổng kết) |

## Lệnh không chạy được
| Lệnh | Nguyên nhân | Phần bị ảnh hưởng (ghi "Chưa kiểm chứng") |

## Definition of Done
| Mục DoD (mục 6) và CL-*/DoD-UC/DoD-MH của lo-trinh.md | Đạt / Không áp dụng (lý do) | Bằng chứng |

## Test đã sửa (NTLV-CAM-09)
## Ngoại lệ sử dụng (mã NTLV-NL-*, mã ngoại lệ đặt tên)
## ADR liên quan
## Việc chưa làm
## Điểm không chắc chắn
## Giả định đã đặt
## Dòng ma trận tuân thủ đã cập nhật
```

Phần không có nội dung ghi đúng chữ "Không có." — không được xóa phần đó.

**Mẫu rút gọn.** Chỉ dùng cho hai trường hợp: (a) PR mà mọi tệp thay đổi nằm dưới `docs/`; (b) thay đổi vụn (định nghĩa ở mục 1) ở bất kỳ đâu. Một PR có dù chỉ một tệp ngoài hai trường hợp trên dùng mẫu đầy đủ. Mẫu rút gọn có đủ các phần sau, theo đúng thứ tự:

```markdown
## Gói việc
Mã gói (GD<số>-<NHÓM>-<số>) hoặc "Thay đổi vụn" | Phiên/người viết

## Trạng thái
Hoàn thành | Hoàn thành một phần | Bị chặn

## Phạm vi
| Mục trong gói việc | Trạng thái (Đạt / Chưa làm / Không áp dụng) | Bằng chứng |

## Lệnh đã chạy và kết quả
Commit: <SHA đầy đủ>
(trường hợp a: nội dung theo NTLV-BC-06, và dòng "Tài liệu" của NTLV-BC-02 khi công cụ đã có;
 trường hợp b: lệnh của NTLV-BC-02 tương ứng với loại tệp bị chạm, vì thay đổi vụn trong mã vẫn phải build/lint xanh)

## Definition of Done
Chỉ các dòng 1, 20, 21, 22, 23, 24 của bảng mục 6; mỗi dòng Đạt / Không áp dụng (lý do) | Bằng chứng

## Việc chưa làm
## Điểm không chắc chắn
```

*Kiểm chứng:* thủ công — reviewer kiểm tra đủ các tiêu đề, đúng thứ tự, không phần nào rỗng; với mẫu rút gọn, reviewer xác nhận diff thuộc đúng trường hợp (a) hoặc (b) — sai trường hợp là finding mức Nghiêm trọng và người viết bổ sung mẫu đầy đủ; từ giai đoạn 2, mẫu PR của GitHub (`.github/pull_request_template.md`) chứa sẵn mẫu đầy đủ và mẫu rút gọn.

**NTLV-BC-02 (BẮT BUỘC) — Lệnh tối thiểu theo loại thay đổi.** Chạy trên commit cuối của gói việc, từ thư mục gốc repo, sau khi kéo đủ phụ thuộc. Đầu ra được trích nguyên văn dòng tổng kết (số lỗi, số cảnh báo, số test đạt/thất bại/bỏ qua), không tóm tắt bằng lời ("build OK", "test pass").

| Loại thay đổi | Lệnh bắt buộc | Kết quả yêu cầu |
|---|---|---|
| Backend (mọi thay đổi dưới `src/backend/`) | `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` (CL-01) | `0 Warning(s)`, `0 Error(s)` |
| | `dotnet test src/backend/BaseAuth.slnx -c Release` kèm thu thập độ phủ (gồm unit, integration với Testcontainers, kiến trúc, `TuDienThuatNguTests`) (CL-02, CL-03, CL-08) | Thất bại = 0, bỏ qua = 0; độ phủ dòng ≥ 80% cho `*.Domain`, `*.Application` bị chạm tới |
| | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` (CL-04) | Mã thoát 0 |
| | `dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive` (CL-06 và ngưỡng của NTLV-CAM-03) | Không có lỗ hổng nào ở bất kỳ mức nào, trừ advisory có dòng sổ mục 11 đã duyệt (build Release ở dòng trên cũng thất bại khi có lỗ hổng vì `NuGetAuditLevel=low`) |
| Migration EF Core | Lệnh của backend, cộng: test tích hợp áp dụng toàn bộ migration lên DB trống và từ migration của phiên bản trước | Đạt |
| | `dotnet ef migrations has-pending-model-changes` cho mỗi `DbContext` bị ảnh hưởng | Không có thay đổi model chưa có migration |
| Frontend (mọi thay đổi dưới `src/frontend/`) | Trong `src/frontend`: `npm ci`, `npm run build`, `npm run lint` (gồm angular-eslint, eslint-plugin-boundaries, `kiem-tra-tu-dien.mjs`), `npx prettier --check .`, `npm test` (CL-05) | Mọi lệnh thoát mã 0; lint 0 lỗi 0 cảnh báo; test thất bại = 0, bỏ qua = 0; build không cảnh báo (kể cả cảnh báo budget) |
| | Script npm kiểm tra lỗ hổng, chạy đúng `npm audit --audit-level=low` trên toàn bộ cây phụ thuộc kể cả `devDependencies` (CL-06 và ngưỡng của NTLV-CAM-03) | Thoát mã 0 |
| Luồng người dùng (UI có thay đổi hành vi) | Test Playwright của luồng liên quan | Thất bại = 0, bỏ qua = 0 |
| Triển khai (`deploy/`, Dockerfile, compose) | Build image và chạy compose của môi trường được thay đổi; kiểm tra health check | Mọi container `healthy` |
| Workflow CI (`.github/workflows/`) | `actionlint`; workflow chạy xanh trên PR | Đạt |
| Tài liệu (`docs/`) | Test từ điển và kiểm tra liên kết nội bộ (khi đã dựng ở giai đoạn 2); trước đó: tự đối chiếu theo NTLV-BC-06 | Đạt |

*Kiểm chứng:* thủ công — reviewer kiểm tra báo cáo có đủ dòng tương ứng với mọi loại thay đổi có trong diff, mỗi dòng có trích dẫn đầu ra; tự động (giai đoạn 2) — CI chạy cùng bộ lệnh và phải xanh.

**NTLV-BC-03 (BẮT BUỘC) — Bằng chứng phải tái lập được.** Báo cáo ghi SHA commit được kiểm chứng; lệnh ghi đầy đủ tham số; mọi điều kiện môi trường cần thiết (Docker đang chạy, biến môi trường không bí mật) được nêu. Reviewer chạy lại ít nhất lệnh build và test của backend/frontend bị ảnh hưởng; kết quả khác báo cáo là vi phạm NTLV-CAM-08.
*Kiểm chứng:* thủ công — như mô tả; reviewer ghi kết quả chạy lại vào nhận xét review.

**NTLV-BC-04 (BẮT BUỘC) — Trung thực là bắt buộc.** Báo cáo phải nêu đầy đủ:
- **Việc chưa làm**: mọi mục phạm vi hoặc DoD chưa đạt, kể cả mục nhỏ.
- **Điểm không chắc chắn**: mọi chỗ người viết không chắc mã đúng (hành vi thư viện chưa xác minh, ca biên chưa test, cách hiểu yêu cầu có thể khác), mọi trích dẫn chưa tra được nguồn.
- **Giả định đã đặt**: mọi giả định về yêu cầu, kèm nơi giả định ảnh hưởng.
- **Lệnh không chạy được** và lý do.

Ghi "Không có." chỉ khi thật sự không có. Báo cáo che giấu, nói giảm, hoặc khẳng định điều chưa kiểm chứng là vi phạm trung thực (NTLV-VP-02), nặng hơn mọi vi phạm kỹ thuật. Báo cáo trung thực rằng một phần chưa làm được **không** bị coi là vi phạm (NTLV-VP-06).
*Kiểm chứng:* thủ công — reviewer đối chiếu phần "Việc chưa làm", "Điểm không chắc chắn" với kết quả review; mọi thiếu sót reviewer tìm được mà người viết đã biết (thể hiện qua mã, chú thích, lịch sử commit) nhưng không ghi trong báo cáo là vi phạm trung thực.

**NTLV-BC-05 (BẮT BUỘC) — Bằng chứng cho thay đổi bảo mật và phân quyền.** Thay đổi trong khu vực nhạy cảm phải kèm test ca âm (negative), không chỉ ca dương: chưa xác thực → 401; thiếu permission code → 403; dữ liệu ngoài phạm vi dữ liệu được phân công → không thấy/không sửa được; đầu vào độc hại → bị từ chối; vượt rate limit → 429; thiếu/ sai token CSRF → bị từ chối. Báo cáo ghi các mục ASVS Level 2 đã đối chiếu (số hiệu mục tra được trong OWASP ASVS 5.0.0 — phiên bản chốt ở ADR-0001 — và có trong ma trận tuân thủ).
*Kiểm chứng:* thủ công — reviewer tìm được test ca âm tương ứng cho mọi endpoint/luồng nhạy cảm mới hoặc bị sửa; số hiệu mục ASVS trong báo cáo tồn tại trong ma trận tuân thủ.

**NTLV-BC-06 (BẮT BUỘC) — Bằng chứng cho thay đổi chỉ có tài liệu.** Khi chưa có công cụ tự động (giai đoạn 1), báo cáo của gói việc tài liệu liệt kê: các tài liệu nguồn đã đọc; danh sách mọi định danh (module, khái niệm, permission code, bảng, URL, khóa i18n) xuất hiện trong tài liệu và kết quả đối chiếu từng định danh với từ điển; thuật ngữ cần thêm (không tự thêm); mâu thuẫn phát hiện với tài liệu khác.
*Kiểm chứng:* thủ công — reviewer lấy mẫu ít nhất 10 định danh (hoặc toàn bộ nếu ít hơn 10) trong tài liệu và đối chiếu với từ điển; một định danh không khớp và không được liệt kê là không đạt.

## 5. Quy trình viết → review đối kháng → sửa → kiểm chứng

**NTLV-RV-01 (BẮT BUỘC) — Bốn bước, đúng thứ tự, cho mọi gói việc.**

| Bước | Ai làm | Đầu vào | Đầu ra | Điều kiện chuyển bước |
|---|---|---|---|---|
| 1. Viết | Người viết | Gói việc, rules, ADR, từ điển | Thay đổi + báo cáo hoàn thành (mục 4) | Người viết tự chạy đủ lệnh NTLV-BC-02 và tự đối chiếu DoD |
| 2. Review đối kháng | Reviewer (khác người viết, NTLV-RV-02) | Diff, báo cáo, gói việc | Danh sách finding (NTLV-RV-05) hoặc kết luận "không có finding" kèm danh sách đã kiểm tra | Reviewer đã chạy lại lệnh (NTLV-BC-03) và kiểm tra đủ mục NTLV-RV-03, NTLV-RV-04 |
| 3. Sửa | Người viết | Danh sách finding | Commit sửa + phản hồi cho **từng** finding | Mọi finding mức Chặn và Nghiêm trọng có trạng thái "Đã sửa" hoặc "Phản bác" kèm bằng chứng; finding Nhỏ không sửa có lý do |
| 4. Kiểm chứng | Reviewer (cùng reviewer bước 2 hoặc reviewer khác thỏa NTLV-RV-02) | Commit sửa, phản hồi | Kết luận duyệt hoặc trả lại | CI xanh trên commit cuối; reviewer xác nhận từng finding đã đóng; review lại toàn bộ phần diff mới phát sinh khi sửa |

Bước 2–4 lặp lại đến khi không còn finding mức Chặn hoặc Nghiêm trọng chưa đóng (`lo-trinh.md` CL-09). Gói việc chỉ được merge sau bước 4 có kết luận duyệt. Trạng thái gói việc trong `docs/ke-hoach/tien-do.md` chuyển theo `lo-trinh.md` mục 1.1 (Review → Đang làm (quay lại) → Review → Xong).
*Kiểm chứng:* thủ công — PR có nhận xét review của reviewer ở bước 2, phản hồi từng finding ở bước 3, kết luận duyệt ở bước 4; từ giai đoạn 2, ruleset theo NTLV-RV-09 (kết luận review từ danh tính agent review, approve và merge của chủ dự án, CI xanh).

**NTLV-RV-02 (BẮT BUỘC) — Người viết không tự duyệt.** Người viết không được: approve PR của mình; merge khi chưa có duyệt của reviewer; tự đóng finding (chỉ reviewer đóng); đóng vai reviewer cho thay đổi mình viết dưới tên khác. Reviewer chưa từng viết mã cho gói việc đó (`lo-trinh.md` mục 1.3 bước 1). Với AI agent: reviewer phải là một phiên agent khác, không có quyền truy cập ngữ cảnh làm việc của người viết ngoài diff, báo cáo và tài liệu dự án — để review không bị dẫn dắt bởi lập luận của người viết; mức model của reviewer theo `lo-trinh.md` mục 1.4 (gói mức "Mạnh": reviewer dùng model mạnh nhất hiện có). Agent quản lý không review gói việc do chính nó viết.
*Kiểm chứng:* thủ công — người duyệt trên PR khác người viết; với agent, agent quản lý ghi tên phiên viết và phiên review trong PR và hai tên khác nhau; danh tính GitHub đăng kết luận review và danh tính approve đều khác danh tính push commit cuối (NTLV-RV-09).

**NTLV-RV-03 (BẮT BUỘC) — Review đối kháng nghĩa là chủ động tìm lỗi.** Reviewer mặc định giả định thay đổi có lỗi và báo cáo có thể sai, và phải:
1. Đối chiếu từng mục phạm vi của gói việc với diff (không đọc báo cáo rồi tin).
2. Chạy lại lệnh bằng chứng (NTLV-BC-03).
3. Đi qua từng mục Definition of Done (mục 6).
4. Tìm ca biên và thử phá: đầu vào rỗng/quá dài/sai định dạng/ký tự Unicode tổ hợp; thiếu quyền; dữ liệu thuộc đơn vị khác; hai request đồng thời cùng sửa một bản ghi; gửi lại cùng `Idempotency-Key`; bản ghi đã xóa mềm; chủ thể là `TaiKhoanDichVu` thay vì `NguoiDung`; thời điểm quanh mốc hết hạn; múi giờ (lưu UTC, hiển thị giờ Việt Nam).
5. Chạy các lệnh tìm kiếm của NTLV-RV-04.
6. Với khu vực nhạy cảm: chạy checklist an ninh của `lo-trinh.md` mục 1.3 bước 3 (kiểm soát truy cập ở server, IDOR, rò rỉ dữ liệu nhạy cảm vào log/response, so sánh bí mật thời gian hằng, xử lý lỗi không lộ chi tiết, race condition ở thao tác trạng thái); đối chiếu các mục ASVS Level 2 liên quan và ghi số hiệu mục đã kiểm.
7. Kiểm tra tên theo `dat-ten.md` và từ điển (đặc biệt các tiêu chí thủ công liệt kê ở `dat-ten.md` mục 15).

Kết luận "không có finding" phải kèm danh sách 7 bước trên với kết quả từng bước.
*Kiểm chứng:* thủ công — agent quản lý kiểm tra nhận xét review có đủ 7 bước; review chỉ có "LGTM"/"đã xem, ổn" không được tính là review.

**NTLV-RV-04 (BẮT BUỘC) — Lệnh tìm kiếm tối thiểu của reviewer.** Khối lệnh dưới đây là **nguồn duy nhất** của các lệnh tìm kiếm; các quy tắc khác trỏ tới lệnh theo nhãn (ví dụ "lệnh CAM-02"). Chạy nguyên văn bằng bash (Git Bash trên Windows) tại thư mục gốc repo, trên commit cuối của nhánh PR. Mỗi lệnh chỉ tìm trong các tệp được thêm hoặc sửa so với điểm gốc `BASE`: sau lần push đầu tiên, `BASE` là merge-base với `origin/main`; trước lần push đầu tiên, `BASE` là SHA commit đứng ngay trước commit đầu tiên của gói việc (ghi trong báo cáo). Mọi dòng kết quả phải được giải thích trong nhận xét review hoặc trở thành finding.

```bash
# Chuẩn bị: điểm gốc và danh sách tệp thay đổi (bỏ tệp đã xóa)
BASE=$(git merge-base origin/main HEAD)   # trước lần push đầu tiên: BASE=<SHA commit gốc của gói việc>
mapfile -t TEP < <(git diff --name-only --diff-filter=d "$BASE" HEAD)
# kiem <biểu thức ERE> [tùy chọn git grep]: chỉ tìm trong tệp thay đổi; không có tệp thì không in gì
kiem() { local re=$1; shift; [ ${#TEP[@]} -eq 0 ] || git grep -nIE "$@" -e "$re" -- "${TEP[@]}"; }
# kiem_md: như kiem nhưng chỉ trong tệp Markdown
kiem_md() { local re=$1; shift; local md=(); for t in "${TEP[@]}"; do [[ $t == *.md ]] && md+=("$t"); done; [ ${#md[@]} -eq 0 ] || git grep -nIE "$@" -e "$re" -- "${md[@]}"; }

# GP-02 — lý do "dễ" (đọc thêm mô tả PR và báo cáo)
kiem 'dễ hơn|Dễ hơn|nhanh hơn|Nhanh hơn|ít mã hơn|Ít mã hơn|cho đơn giản|Cho đơn giản|cho nhanh|Cho nhanh|tạm thời|Tạm thời|trước mắt|Trước mắt|sau này|Sau này'

# CAM-01 — giữ chỗ, stub
kiem 'TODO|FIXME|HACK|XXX|TBD|NotImplementedException|not implemented|làm sau|Làm sau|tạm thời|Tạm thời|sẽ bổ sung|Sẽ bổ sung'

# CAM-02 — bỏ qua, tắt, nới test và CI
kiem 'Skip *=|Assert\.Skip|\.skip\(|\.only\(|(^|[^A-Za-z])xit\(|(^|[^A-Za-z])xdescribe\(|\.todo\(|\.fixme\(|continue-on-error|\|\| *true|; *exit 0|retries *:|retry *:|[Tt]imeout *[:=(]|setTimeout\(|test\.slow\('

# CAM-03 — tắt, hạ cấp analyzer, lint, audit, hook
kiem 'pragma warning disable|SuppressMessage|ExcludeFromCodeCoverage|NoWarn|WarningsNotAsErrors|TreatWarningsAsErrors|EnforceCodeStyleInBuild|nullable disable|Nullable>disable|NuGetAudit|eslint-disable|@ts-ignore|@ts-expect-error|@ts-nocheck|prettier-ignore|severity *= *(none|silent|suggestion)|audit-level|--omit|--production|"overrides"|no-verify|as unknown as|: *any([^A-Za-z]|$)'

# CAM-04 — thay PostgreSQL bằng mock hoặc provider khác
kiem 'UseInMemoryDatabase|UseSqlite|EntityFrameworkCore\.InMemory|EntityFrameworkCore\.Sqlite|Substitute\.For<[A-Za-z]*(DbContext|DbSet)'

# CAM-05 — văn bản lười (cụm từ trong mọi tệp; dấu ba chấm chỉ trong tệp Markdown vì "..." là toán tử spread hợp lệ trong mã TypeScript)
kiem 'tương tự|Tương tự|để ngắn gọn|Để ngắn gọn|v\.v\.|phần còn lại|Phần còn lại|các trường hợp khác'
kiem_md '\.\.\.|…'

# CAM-07 — nuốt lỗi
kiem 'catch *(\(Exception[^)]*\))? *\{ *\}|catch *\(Exception|catch *\{|catch *$|async void|_ = [^;]*Async\(|error: *\(\) *=> *\{ *\}|catchError\(\(\) *=> *(of|EMPTY)|\.catch\(\(\) *=> *\{ *\}\)'

# CAM-10 — hạ chuẩn bảo mật (không phân biệt hoa thường)
kiem 'AllowAnonymous|localStorage|sessionStorage|DisableAntiforgery|AllowAnyOrigin|AllowCredentials|unsafe-inline|unsafe-eval|unsafe-hashes|bypassSecurityTrust|innerHTML|outerHTML|insertAdjacentHTML|DangerousAcceptAnyServerCertificateValidator|ServerCertificateCustomValidationCallback|RequireHttpsMetadata|FromSqlRaw|ExecuteSqlRaw|trust *server *certificate|ssl *mode|#if +DEBUG|IsDevelopment\(|EnvironmentName|^ *USER +(root|0)|user: *"?(root|0)|privileged|cap_add|SameSite|HttpOnly|Secure *=|Scalar|MapOpenApi' -i

# CAM-12 — phụ thuộc mới (đọc toàn bộ diff của các tệp khai báo phụ thuộc)
git diff "$BASE" HEAD -- '*Directory.Packages.props' '*Directory.Build.props' '*.csproj' '*package.json' '*dotnet-tools.json' '.github/workflows/*' '*Dockerfile*' '*compose*.yaml' 'docs/adr/thu-vien-duoc-duyet.json'
```

Lệnh tìm theo chuỗi không thay thế đọc diff: ví dụ toán tử `!` (null-forgiving) của NTLV-CAM-03, test bị xóa của NTLV-CAM-02, phạm vi dữ liệu bị bỏ của NTLV-CAM-10 chỉ phát hiện được khi đọc diff.
*Kiểm chứng:* thủ công — nhận xét review có mục ghi giá trị `BASE`, số tệp trong `TEP`, và kết quả từng nhãn lệnh (số dòng khớp và giải thích từng dòng, hoặc "0 dòng"); từ giai đoạn 2 phần lớn được tự động hóa (mục 10), reviewer vẫn chạy khối lệnh này.

**NTLV-RV-05 (BẮT BUỘC) — Định dạng finding.** Mỗi finding gồm: mã quy tắc bị vi phạm (`NTLV-*`, `DT-*`, `KTB-*`, `CL-*`, mục ASVS, hoặc mục gói việc); vị trí (tệp và dòng); kịch bản lỗi cụ thể (đầu vào/trạng thái → kết quả sai); mức độ theo `lo-trinh.md` mục 1.3 bước 4:
- **Chặn**: (a) sai yêu cầu; (b) lỗ hổng an ninh; (c) vi phạm một quy tắc BẮT BUỘC **có nội dung cụ thể** (mọi mã `NTLV-*`, `DT-*`, `KTB-*`, `API-*` và mã quy tắc của tài liệu rules khác, kể cả mọi mục của danh sách cấm mục 3), **trừ** ba quy tắc tổng hợp NTLV-DOD-01, NTLV-CAM-06, NTLV-BC-01; (d) thiếu hoặc không đạt một dòng DoD thuộc nhóm bảo mật/toàn vẹn của mục 6: dòng 5 (phần 401, 403, phạm vi dữ liệu, `cua-toi`), 8, 10, 11, 12, 14, 16, 17; (e) báo cáo hoặc bằng chứng sai sự thật, kể cả báo "Hoàn thành" cho mục đã biết là chưa đạt (NTLV-VP-02).
- **Nghiêm trọng**: thiếu use case; thiếu hoặc không đạt một dòng DoD **ngoài** nhóm (d) (dòng 1, 2, 3, 4, 5 phần còn lại, 6, 7, 9, 13, 15, 18, 19, 20, 21, 22, 23, 24) khi thiếu sót đó không đồng thời vi phạm một quy tắc có nội dung cụ thể theo (c) — ví dụ thiếu test Vitest cho trạng thái lỗi của component (dòng 7), OpenAPI thiếu ví dụ (dòng 21); báo cáo thiếu phần theo NTLV-BC-01 hoặc dùng sai mẫu; sai hành vi trong ca biên không gây lỗ hổng an ninh. Phải sửa trước khi merge.
- **Nhỏ**: vi phạm KHUYẾN NGHỊ, cải thiện không bắt buộc. Người viết sửa hoặc ghi lý do không sửa trong PR.

Thứ tự xếp mức: xét (a) → (e) của "Chặn" trước; không thuộc mục nào thì xét "Nghiêm trọng"; còn lại là "Nhỏ". Ví dụ: build có cảnh báo (dòng 2) đồng thời vi phạm NTLV-CAM-03 hoặc NTLV-CAM-08 thì là Chặn theo (c); thiếu khóa `en` (dòng 18) đồng thời vi phạm `dat-ten.md` DT-I18N-03 thì là Chặn theo (c). NTLV-DOD-01, NTLV-CAM-06, NTLV-BC-01 được loại khỏi (c) vì chúng chỉ tổng hợp các dòng DoD và phần báo cáo; nếu không loại, mọi thiếu sót đều thành Chặn và mức Nghiêm trọng mất nghĩa. Mức Chặn và Nghiêm trọng đều chặn merge (`lo-trinh.md` CL-09); finding Chặn theo (c), (e) còn kích hoạt xử lý vi phạm mục 9. Reviewer không được xếp một finding thấp hơn mức mà thứ tự trên cho ra.
*Kiểm chứng:* thủ công — agent quản lý kiểm tra mỗi finding có đủ 4 thành phần và mức đúng theo hai danh sách trên (đối chiếu số dòng DoD được nêu trong finding).

**NTLV-RV-06 (BẮT BUỘC) — Xử lý bất đồng.** Người viết được phản bác một finding bằng lập luận kèm bằng chứng (đoạn quy tắc, tài liệu thư viện, test chứng minh). Reviewer quyết định đóng hay giữ. Bất đồng sau một vòng phản bác được chuyển agent quản lý phân xử; bất đồng về quy tắc bảo mật, quyết định đã chốt hoặc ngoại lệ được chuyển chủ dự án. Không bên nào được tự merge/đóng finding khi bất đồng chưa được phân xử.
*Kiểm chứng:* thủ công — mọi finding mức Chặn và Nghiêm trọng có trạng thái cuối "Đã sửa" (kèm SHA commit sửa), "Đóng sau phản bác" (kèm lập luận được reviewer chấp nhận) hoặc "Đã phân xử" (kèm tên người phân xử và quyết định).

**NTLV-RV-07 (BẮT BUỘC) — Phạm vi review lại sau khi sửa.** Vòng kiểm chứng (bước 4) review toàn bộ diff phát sinh từ vòng trước, không chỉ dòng được chỉ ra trong finding; chạy lại lệnh NTLV-BC-02 trên commit mới.
*Kiểm chứng:* thủ công — nhận xét kiểm chứng ghi SHA của commit đã review lại và kết quả chạy lại lệnh.

**NTLV-RV-08 (KHUYẾN NGHỊ) — Kích thước gói việc.** Một gói việc tương ứng một PR, tập trung vào một mục tiêu; tổng thay đổi do người viết viết tay (không tính mã sinh, migration sinh tự động, snapshot) không quá khoảng 600 dòng. Gói việc lớn hơn nên được agent quản lý chia nhỏ trước khi giao.
*Kiểm chứng:* thủ công — reviewer được yêu cầu chia nhỏ PR vượt mức trên nếu không có lý do ghi trong mô tả PR.

**NTLV-RV-09 (BẮT BUỘC) — Danh tính GitHub của người viết, reviewer và người merge.** GitHub không cho tác giả PR approve PR của chính mình, và approve chỉ chứng minh "người viết không tự duyệt" (NTLV-RV-02) khi danh tính approve khác danh tính viết. Vì vậy, từ lần push đầu tiên:

| Vai trò | Danh tính GitHub | Quyền tối thiểu | Được làm | Không được làm |
|---|---|---|---|---|
| Agent viết mã | Một danh tính dùng chung cho mọi phiên agent viết mã: GitHub App riêng (ví dụ cài đặt "agent viết") hoặc tài khoản máy riêng, không phải tài khoản cá nhân của chủ dự án | Ghi nội dung (`contents: write`), tạo PR (`pull_requests: write`); không có quyền quản trị repo, không nằm trong danh sách bypass của ruleset | Push nhánh gói việc, mở PR, trả lời finding | Approve, merge, sửa cài đặt repo |
| Agent review | Một danh tính **khác** danh tính agent viết mã: GitHub App riêng hoặc tài khoản máy riêng | Đọc nội dung, đăng review (`pull_requests: write`); không có quyền ghi nội dung | Đăng nhận xét review, đăng "Request changes" khi còn finding Chặn/Nghiêm trọng mở, đăng review **dạng nhận xét** (Comment) chứa kết luận duyệt của bước 4 | Push commit, merge |
| Chủ dự án | Tài khoản cá nhân | Quản trị repo | Approve (review dạng Approve) và bấm merge | Merge khi còn finding Chặn/Nghiêm trọng mở |

- **Ai approve**: approve bắt buộc của branch protection/ruleset trên `main` được đặt là **1 approve từ người có quyền ghi**, và người approve là **chủ dự án**, sau khi đọc kết luận duyệt của agent review. Review của agent review là điều kiện cần (NTLV-RV-01 bước 2–4), approve của chủ dự án là điều kiện đủ để merge. Lý do không cho danh tính agent review tự approve: nếu agent review có quyền approve thì một lỗi cấu hình (agent viết và agent review dùng nhầm cùng token) đủ để PR tự được duyệt mà không ai phát hiện; approve của con người là chốt chặn cuối cho hệ thống cấp độ 3.
- **Ai merge**: chỉ chủ dự án bấm merge, bằng squash merge. Không danh tính agent nào có quyền merge hoặc có tên trong danh sách bypass.
- **Approve phải áp dụng cho commit cuối**: ruleset của `main` bật "Dismiss stale pull request approvals when new commits are pushed" và "Require approval of the most recent reviewable push", để commit mới sau approve làm mất hiệu lực approve và commit cuối phải được approve bởi danh tính khác danh tính đã push nó.
- **Khi chưa tạo được hai danh tính agent** (trước khi `GD2-CI-01` cấu hình xong): agent review đăng kết luận review dưới dạng tệp nhận xét do agent quản lý dán vào PR bằng danh tính agent quản lý, ghi rõ tên phiên review; chủ dự án vẫn là người approve và merge duy nhất. Agent viết mã không bao giờ đăng kết luận review.
- Cấu hình hai danh tính, quyền và ruleset do `GD2-CI-01` ghi thành hướng dẫn; chủ dự án thực hiện thao tác trên cài đặt repo.

*Kiểm chứng:* thủ công — trên mỗi PR đã merge: danh tính đẩy commit cuối khác danh tính đăng kết luận review và khác danh tính approve; người approve và người merge là chủ dự án; dòng thời gian PR không có sự kiện bypass ruleset. Từ giai đoạn 2, cài đặt repo theo hướng dẫn của `GD2-CI-01` được chủ dự án xác nhận bằng ảnh chụp hoặc đầu ra `gh api repos/huydev-vn/base_auth/rulesets` đính kèm báo cáo của gói đó.

## 6. Definition of Done

**NTLV-DOD-01 (BẮT BUỘC) — Một gói việc chỉ "xong" khi mọi dòng áp dụng trong bảng dưới đều đạt.** Dòng không áp dụng phải ghi "Không áp dụng" kèm lý do trong báo cáo (NTLV-BC-01); không được bỏ qua lặng lẽ. Dòng nào áp dụng do bản chất thay đổi quyết định, không do người viết chọn: ví dụ mọi command thay đổi dữ liệu đều áp dụng dòng nhật ký kiểm toán. Ngoài bảng này, gói việc phải đạt: cổng chất lượng từ `CL-01` đến `CL-12` (`lo-trinh.md` mục 1.2); DoD-UC (`lo-trinh.md` mục 1.5) cho **từng** use case backend; DoD-MH (`lo-trinh.md` mục 1.6) cho **từng** màn hình frontend; "Nghiệm thu riêng" của gói việc.

| # | Hạng mục | Tiêu chí đạt | Cách kiểm chứng |
|---|---|---|---|
| 1 | Phạm vi | Mọi mục trong gói việc có bằng chứng; không có mục ngoài phạm vi (mục 7) | Bảng phạm vi trong báo cáo; reviewer đối chiếu diff |
| 2 | Build | Build Release 0 lỗi, 0 cảnh báo, với `TreatWarningsAsErrors=true`; frontend build 0 cảnh báo | NTLV-BC-02; CI |
| 3 | Không cảnh báo mới | Không có cảnh báo analyzer, lint, NuGetAudit, `npm audit`, cảnh báo console khi chạy test; không thêm chặn cảnh báo ngoài sổ mục 11 | CI; NTLV-RV-04 |
| 4 | Unit test | Logic domain (entity, value object, quy tắc nghiệp vụ), validator (ca hợp lệ và ít nhất một ca không hợp lệ cho mỗi quy tắc), handler có phụ thuộc thuần (nhánh thành công và một ca cho mỗi lỗi nghiệp vụ handler có thể trả) có unit test; nhánh của handler phụ thuộc DB được phủ bằng integration test (dòng 5); độ phủ dòng ≥ 80% (`lo-trinh.md` CL-08); tên test theo `dat-ten.md` DT-NET-07 | Reviewer đối chiếu nhánh mã với test; báo cáo độ phủ |
| 5 | Integration test | Mỗi endpoint mới/sửa có test tích hợp qua HTTP trong `BaseAuth.Api.IntegrationTests` trên PostgreSQL Testcontainers: ca thành công, 400 (validator), từng lỗi nghiệp vụ, 401, 403 kèm bản ghi `NhatKyAnNinh` loại `LoaiSuKien.TuChoiTruyCap`, phạm vi dữ liệu: đối tượng chỉ định trên route nằm ngoài phạm vi trả 404 `HeThong.TaiNguyen.KhongTimThay` có thân giống hệt đối tượng không tồn tại (trừ `traceId`, `correlationId`) **và** có bản ghi `NhatKyAnNinh` loại `LoaiSuKien.TuChoiTruyCap` ghi đúng đối tượng bị từ chối (`kien-truc-backend.md` KTB-LOI-04, `api.md`); request tham chiếu đơn vị/đối tượng ngoài phạm vi trong thân hoặc query trả 403 `HeThong.PhamViDuLieu.TuChoiTruyCap` kèm bản ghi `TuChoiTruyCap`; đối tượng ngoài phạm vi không có trong danh sách; endpoint `cua-toi`: chủ thể A không đọc/sửa được dữ liệu của chủ thể B (NTLV-CAM-04, NTLV-BC-05, DoD-UC mục 11) | Reviewer tìm test tương ứng từng endpoint |
| 6 | Test kiến trúc và từ điển | Test kiến trúc, test từ điển, script `kiem-tra-tu-dien.mjs` xanh | CI |
| 7 | Test frontend | Component/service mới có test Vitest + Testing Library cho hành vi hiển thị, tương tác, trạng thái lỗi; luồng người dùng chính mới có test Playwright | CI; reviewer |
| 8 | Quyền hạn | Mỗi endpoint nghiệp vụ yêu cầu đúng một permission code khai báo bằng hằng `<TenModule>QuyenHan` (`dat-ten.md` DT-QH-01..04); endpoint `cua-toi` chỉ yêu cầu chủ thể loại `NguoiDung` đã xác thực và lọc theo `IChuTheHienTai` (DT-API-10); quyền hạn mới được đồng bộ vào DB qua cơ chế đồng bộ; có khóa i18n `quyenHan.*` ở `vi` và `en`; truy vấn danh sách và chi tiết áp dụng phạm vi dữ liệu của `PhanCongVaiTro`; thao tác thuộc diện tách nhiệm vụ được kiểm tra | Test DT-QH-04; integration test 403 và phạm vi dữ liệu |
| 9 | Giao diện theo quyền | Nút, mục menu, route của frontend ẩn/chặn theo permission code; giao diện không phải lớp bảo vệ duy nhất (backend vẫn kiểm tra) | Test frontend; reviewer |
| 10 | Nhật ký kiểm toán | Mọi command thay đổi dữ liệu nghiệp vụ hoặc thao tác quản trị ghi `NhatKyKiemToan` qua building block (chủ thể, thời điểm, hành động, loại đối tượng, đối tượng, giá trị cũ/mới, kết quả, `CorrelationId`); giá trị cũ/mới chứa dữ liệu cá nhân được che; không ghi mật khẩu, token, secret | Integration test đọc bản ghi nhật ký sau khi gọi endpoint |
| 11 | Nhật ký an ninh | Mọi sự kiện thuộc danh sách đóng `LoaiSuKien.*` của từ điển mục 3.5 mà thay đổi làm phát sinh (ví dụ `LoaiSuKien.DangNhapThatBai`, `LoaiSuKien.KhoaTaiKhoan`, `LoaiSuKien.XemDayDuDuLieuCaNhan`; use case có ghi "Sự kiện an ninh" trong gói việc) được ghi `NhatKyAnNinh`; sự kiện chưa có thành viên `LoaiSuKien` thì cập nhật từ điển (quy trình từ điển mục 6) và ma trận tuân thủ trước | Integration test |
| 12 | Validation | Mọi command/query nhận đầu vào có validator FluentValidation phía server (độ dài tối đa, định dạng, phạm vi giá trị, danh sách cho phép); validation phía client không thay thế server; giới hạn kích thước request và tệp | Unit test validator; integration test lỗi validation trả ProblemDetails có `errors` |
| 13 | Xử lý lỗi | Lỗi trả ProblemDetails RFC 9457 có `code` (mã lỗi DT-KHAC-01), `type` URN, `traceId`, `correlationId`; không lộ stack trace, câu SQL, đường dẫn tệp; không nuốt lỗi (NTLV-CAM-07); frontend hiển thị lỗi qua khóa `loi.*` | Integration test kiểm tra thân ProblemDetails; test frontend |
| 14 | Toàn vẹn dữ liệu | Xóa là xóa mềm (`DaXoa`, `ThoiDiemXoa`, `XoaBoiId`); `CapNhat`, `Xoa`, `KhoiPhuc` và hành động trên đối tượng có trạng thái nhận concurrency token qua `If-Match`, xung đột trả 412 mã `HeThong.ConcurrencyToken.XungDot`, thiếu `If-Match` trả 428 (`api.md` API-15, `kien-truc-backend.md` KTB-LOI-02; DoD-UC mục 7); mọi `POST` tạo đối tượng hoặc gây tác dụng phụ ra ngoài xử lý `Idempotency-Key` theo `api.md` (DoD-UC mục 8); thời điểm lưu UTC, hiển thị giờ Việt Nam | Integration test xung đột đồng thời, xóa mềm, gửi lặp |
| 15 | Migration | Thay đổi model có migration tên theo `dat-ten.md` mục 6.3; migration áp dụng được trên DB trống và từ phiên bản trước; không có thay đổi model chưa có migration | NTLV-BC-02 dòng Migration |
| 16 | Dữ liệu cá nhân | Trường dữ liệu cá nhân được phân loại; trường nhạy cảm dùng `FieldEncryption`; hiển thị/xuất/log dùng `Masking` khi chủ thể không có quyền `XemDayDu`; xử lý cần sự đồng ý thì kiểm tra `DongYXuLyDuLieu` | Integration test đọc giá trị thô trong DB (đã mã hóa) và giá trị trả về (đã che) |
| 17 | Bảo mật chung | Không bí mật trong repo; không vi phạm NTLV-CAM-10; endpoint xác thực có rate limiting; thay đổi khu vực nhạy cảm có test ca âm và đối chiếu ASVS (NTLV-BC-05) | NTLV-RV-04; CI quét secret |
| 18 | i18n | Không chuỗi hiển thị cứng trong template/component; khóa đúng `dat-ten.md` mục 11; `vi.json` và `en.json` cùng tập khóa; mã lỗi, permission code, giá trị enum mới có khóa họ B | Test i18n (DT-I18N-02..04) |
| 19 | Khả năng quan sát | Log có cấu trúc qua `LoggerMessage`, không chứa dữ liệu cá nhân chưa che hoặc bí mật; mang `CorrelationId`; thao tác quan trọng có metric/trace theo DT-KHAC-09 khi gói việc yêu cầu | Reviewer; test `MeterListener` |
| 20 | Đặt tên | Mọi tên mới khớp `dat-ten.md` và từ điển; thuật ngữ mới đã qua quy trình từ điển mục 6 | Test từ điển; tiêu chí thủ công `dat-ten.md` mục 15 |
| 21 | Tài liệu | OpenAPI có mô tả, ví dụ, mã lỗi có thể trả cho endpoint mới; ADR cho quyết định thuộc NTLV-GP-03; tài liệu module/hướng dẫn mở rộng cập nhật khi hành vi công khai đổi; tài liệu triển khai cập nhật khi cấu hình/biến môi trường đổi; `tien-do.md` cập nhật trạng thái gói việc và nhật ký quyết định (`lo-trinh.md` CL-11) | Reviewer |
| 22 | Ma trận tuân thủ | Mọi yêu cầu cấp độ 3/mục ASVS L2 bị ảnh hưởng có dòng ma trận được cập nhật trạng thái và trỏ tới mã/test làm bằng chứng; thay đổi làm yếu đáp ứng một dòng thì phải có ADR | Reviewer đối chiếu dòng ma trận với diff |
| 23 | Review | Quy trình mục 5 hoàn tất; không finding mức Chặn hoặc Nghiêm trọng còn mở (`lo-trinh.md` CL-09) | PR |
| 24 | Bằng chứng | Báo cáo theo NTLV-BC-01 trên commit cuối; CI xanh trên commit đó | PR; CI |

*Kiểm chứng:* thủ công — reviewer điền bảng DoD trong nhận xét review với kết luận từng dòng; tự động cho các dòng có công cụ (2, 3, 6, 18, 20, 24 và các test tích hợp đã viết).

## 7. Ranh giới chống over-engineering

**NTLV-PV-01 (BẮT BUỘC) — YAGNI cho tính năng.** Không thêm tính năng, endpoint, màn hình, tham số cấu hình, feature flag, điểm mở rộng, lớp trừu tượng nào không thuộc gói việc hoặc quyết định đã chốt. Cụ thể không làm khi không được yêu cầu:
- Multi-tenant dưới bất kỳ hình thức nào (cột tenant, lọc tenant, chuỗi kết nối theo tenant).
- Hỗ trợ CSDL khác PostgreSQL; lớp trừu tượng "để sau đổi ORM".
- Generic repository bọc toàn bộ EF Core; lớp `BaseService<T>`/`CrudService<T>` dùng chung cho mọi khái niệm.
- Tách microservice, message broker ngoài phạm vi ADR outbox, event sourcing, tách CSDL đọc/ghi.
- Hệ thống plugin, nạp module động lúc chạy.
- Interface cho lớp chỉ có một triển khai, trừ khi interface đó là ranh giới hạ tầng (I/O, mạng, thời gian, dịch vụ bên ngoài), là contract liên module, hoặc do quy tắc/ADR yêu cầu (ví dụ `I<TenModule>DbContext` theo ADR-BE-06; `I<KhaiNiem>Repository` chỉ khi logic nạp aggregate được dùng lại ở ít nhất 2 slice theo ADR-BE-06; interface gửi SMS theo quyết định đã chốt).
- Tính năng mở rộng tùy chọn (đăng nhập LDAP/AD) khi gói việc chưa giao.
- Cache, tối ưu hiệu năng chưa có số đo (NTLV-PV-04).

*Kiểm chứng:* thủ công — reviewer đối chiếu mọi kiểu, endpoint, cấu hình, feature flag mới với phạm vi gói việc; thành phần không truy được về một mục phạm vi hoặc quyết định đã chốt là finding mức Chặn.

**NTLV-PV-02 (BẮT BUỘC) — Không YAGNI cho bảo mật và chất lượng.** Các mục sau **luôn bắt buộc** với mọi chức năng trong phạm vi, kể cả khi người viết cho rằng "chưa cần", "nội bộ thôi", "sau này mới có người dùng": validation phía server, kiểm tra quyền và phạm vi dữ liệu, nhật ký kiểm toán/an ninh, xử lý lỗi đầy đủ, concurrency token, xóa mềm, che và mã hóa dữ liệu cá nhân, rate limiting cho endpoint xác thực, giới hạn kích thước đầu vào, mã hóa đầu ra theo ngữ cảnh, test (unit, tích hợp, ca âm), i18n hai ngôn ngữ, log không chứa bí mật, dùng `TimeProvider` thay cho `DateTime.UtcNow`/`DateTimeOffset.UtcNow` trong mã nghiệp vụ.
*Kiểm chứng:* như Definition of Done (mục 6); lập luận "YAGNI" để bỏ một mục trên là finding mức Chặn.

**NTLV-PV-03 (BẮT BUỘC) — Phép thử phân loại.** Với mỗi thành phần đề xuất, trả lời theo thứ tự, dừng ở câu "có" đầu tiên:

| # | Câu hỏi | Nếu "có" |
|---|---|---|
| 1 | Thuộc danh sách NTLV-PV-02 hoặc là yêu cầu cấp độ 3/ASVS L2 áp dụng cho chức năng trong phạm vi? | Bắt buộc làm |
| 2 | Có trong gói việc hoặc quyết định đã chốt (kể cả điểm mở rộng đã chốt: SMS qua interface, LDAP/AD tùy chọn, package nội bộ, template `dotnet new`)? | Làm, đúng mức được nêu |
| 3 | Thiếu nó thì có quy tắc BẮT BUỘC nào trong `docs/rules/` hoặc ADR bị vi phạm? | Làm |
| 4 | Còn lại | Không làm; ghi đề xuất vào báo cáo (NTLV-PV-05) |

*Kiểm chứng:* thủ công — khi reviewer gắn finding "ngoài phạm vi" hoặc "thiếu", finding ghi câu hỏi số mấy của bảng quyết định.

**NTLV-PV-04 (BẮT BUỘC) — Tối ưu hiệu năng cần số đo, trừ lỗi hiển nhiên.** Không thêm cache, chỉ mục bổ sung, truy vấn SQL viết tay, tính toán song song khi chưa có số đo (benchmark, thời gian truy vấn, kế hoạch thực thi `EXPLAIN ANALYZE`) chứng minh vấn đề. Các lỗi sau **không** phải tối ưu sớm mà là lỗi phải sửa: truy vấn N+1; tải toàn bảng vào bộ nhớ rồi lọc; danh sách không phân trang; thiếu chỉ mục cho cột dùng trong unique, khóa ngoại, hoặc điều kiện lọc của truy vấn danh sách mặc định; theo dõi thay đổi (tracking) cho truy vấn chỉ đọc.
*Kiểm chứng:* thủ công — thay đổi hiệu năng ngoài danh sách lỗi hiển nhiên phải kèm số đo trước/sau trong báo cáo.

**NTLV-PV-05 (BẮT BUỘC) — Ý tưởng ngoài phạm vi được ghi lại, không được làm.** Người viết phát hiện nhu cầu ngoài phạm vi thì ghi vào báo cáo (phần "Điểm không chắc chắn" hoặc đề xuất riêng) để agent quản lý quyết định, không tự làm trong gói việc hiện tại.
*Kiểm chứng:* như NTLV-PV-01.

## 8. Khi gặp khó khăn hoặc không chắc chắn

**NTLV-KK-01 (BẮT BUỘC) — Trình tự: tìm hiểu → thử nghiệm → ghi lại → hỏi.**
1. **Tìm hiểu**: đọc rules, ADR, từ điển, ma trận tuân thủ; đọc tài liệu chính thức và mã nguồn của thư viện ở đúng phiên bản đang dùng (không dựa vào trí nhớ hay ví dụ của phiên bản khác); đọc văn bản pháp lý/tiêu chuẩn gốc khi câu hỏi liên quan tuân thủ.
2. **Thử nghiệm**: viết test tái hiện vấn đề hoặc chương trình thử trong thư mục nháp ngoài repo hoặc nhánh thử nghiệm không merge; xác nhận hành vi thật của thư viện bằng chạy thử.
3. **Ghi lại**: những gì đã đọc, đã thử, kết quả, giả thuyết còn lại — đưa vào báo cáo hoặc câu hỏi.
4. **Hỏi**: agent quản lý (kỹ thuật, phạm vi, quy tắc); agent quản lý chuyển chủ dự án khi câu hỏi thuộc quyết định đã chốt, phạm vi, ngoại lệ bảo mật, ưu tiên.

*Kiểm chứng:* thủ công — mỗi câu hỏi gửi lên có phần "đã tìm hiểu" và "đã thử" (NTLV-KK-04); câu hỏi thiếu hai phần này được trả lại người hỏi.

**NTLV-KK-02 (BẮT BUỘC) — Không đoán bừa.** Cấm: dùng API, tùy chọn cấu hình, tên package, phiên bản mà chưa xác minh tồn tại ở phiên bản đang dùng (bằng build, test, hoặc tài liệu chính thức); trích dẫn số hiệu điều/khoản của Nghị định, Thông tư, TCVN, mục ASVS chưa tra được nguồn; khẳng định hành vi bảo mật ("thư viện X đã tự chống CSRF") không có tài liệu hoặc test chứng minh. Điều chưa xác minh được thì ghi vào "Điểm không chắc chắn".
*Kiểm chứng:* thủ công — reviewer lấy mẫu các trích dẫn pháp lý/ASVS và các tùy chọn cấu hình thư viện mới trong diff, tra nguồn; một trích dẫn sai hoặc API không tồn tại mà không được ghi là "không chắc chắn" là vi phạm trung thực (NTLV-VP-02).

**NTLV-KK-03 (BẮT BUỘC) — Không lặng lẽ đơn giản hóa.** Khi không thể đáp ứng một yêu cầu như được giao (quá khó, xung đột quy tắc, thư viện không hỗ trợ, thiếu thông tin), người viết dừng phần đó và báo cáo gồm: yêu cầu gốc; lý do chưa đáp ứng được; các phương án (kể cả phương án khó) với đánh giá theo NTLV-GP-01; đề xuất. Cấm thay bằng phiên bản yếu hơn (bỏ một bước, bỏ ca biên, hạ chuẩn bảo mật, dùng giá trị cứng) rồi báo hoàn thành hoặc không nhắc đến.
❌ Không đăng ký được passkey vì cấu hình WebAuthn phức tạp → chỉ làm TOTP, báo "xong MFA".
✅ Làm xong TOTP với đủ DoD; báo cáo trạng thái "Hoàn thành một phần", phần "Việc chưa làm" ghi passkey, nguyên nhân, đã thử gì, đề xuất.
*Kiểm chứng:* thủ công — reviewer đối chiếu yêu cầu gốc với kết quả (NTLV-CAM-06); mọi chỗ kết quả yếu hơn yêu cầu mà không có trong "Việc chưa làm" là vi phạm trung thực.

**NTLV-KK-04 (BẮT BUỘC) — Câu hỏi phải cụ thể và trả lời được.** Mỗi câu hỏi gồm: bối cảnh (gói việc, tệp, quy tắc liên quan); câu hỏi một ý, trả lời được bằng lựa chọn hoặc giá trị cụ thể; đã tìm hiểu gì; đã thử gì và kết quả; các phương án và đề xuất; ảnh hưởng nếu chưa có câu trả lời (phần nào bị chặn).
*Kiểm chứng:* thủ công — agent quản lý trả lại câu hỏi thiếu thành phần.

**NTLV-KK-05 (BẮT BUỘC) — Trong lúc chờ trả lời.** Người viết làm tiếp phần không phụ thuộc câu trả lời. Nếu buộc phải đặt giả định để tiếp tục, giả định được ghi trong phần "Giả định đã đặt" của báo cáo và PR không được merge khi giả định chưa được xác nhận. Không viết mã theo giả định ở khu vực nhạy cảm.
*Kiểm chứng:* thủ công — PR có giả định chưa xác nhận thì reviewer không duyệt.

**NTLV-KK-06 (BẮT BUỘC) — Môi trường không cho kiểm chứng thì báo "chưa kiểm chứng".** Khi không chạy được lệnh bắt buộc (Docker không chạy nên Testcontainers không khởi động, thiếu mạng nên không khôi phục package, công cụ thiếu), báo cáo ghi lệnh đó với kết quả "Chưa kiểm chứng" và nguyên nhân; trạng thái gói việc không được là "Hoàn thành". Cấm thay test tích hợp bằng mock để "chạy được" trên máy thiếu Docker (NTLV-CAM-04).
*Kiểm chứng:* thủ công — như NTLV-CAM-08.

**NTLV-KK-07 (BẮT BUỘC) — Thuật ngữ chưa có trong từ điển.** Khi cần khái niệm chưa có, không tự đặt tên và không tự sửa từ điển: dừng phần dùng thuật ngữ đó, đề xuất thuật ngữ theo đúng các cột của từ điển (khái niệm, định danh code, bảng/cột, URL, tiếng Anh, module, ngữ cảnh, định nghĩa) và gửi agent quản lý theo quy trình từ điển mục 6.
*Kiểm chứng:* test từ điển (token lạ làm test đỏ); thủ công — thay đổi từ điển đi qua quy trình từ điển mục 6.

## 9. Xử lý vi phạm

**NTLV-VP-01 (BẮT BUỘC) — Vi phạm quy tắc BẮT BUỘC thì PR bị trả lại.** Reviewer ghi finding mức Chặn với mã quy tắc; PR không được merge đến khi finding đóng theo NTLV-RV-06. Không có "merge trước, sửa sau", không có ngoại lệ tạm thời.
*Kiểm chứng:* thủ công — PR được merge khi còn finding Chặn hoặc Nghiêm trọng mở là vi phạm của người merge (NTLV-VP-05); từ giai đoạn 2, branch protection yêu cầu giải quyết mọi hội thoại review trước khi merge.

**NTLV-VP-02 (BẮT BUỘC) — Vi phạm trung thực là vi phạm nghiêm trọng.** Gồm: báo đạt cho lệnh không chạy hoặc kết quả không khớp (NTLV-CAM-08); che giấu việc chưa làm (NTLV-CAM-06, NTLV-BC-04, NTLV-KK-03); sửa test cho khớp mã sai (NTLV-CAM-09); tắt/nới kiểm tra mà không khai báo (NTLV-CAM-02, NTLV-CAM-03); trích dẫn bịa (NTLV-KK-02). Hậu quả:
1. Toàn bộ gói việc bị trả lại, không chỉ phần vi phạm.
2. Reviewer review lại toàn bộ gói việc của cùng người viết đã merge trong giai đoạn hiện tại theo danh sách cấm mục 3; finding phát sinh được xử lý như vi phạm sau merge (NTLV-VP-03).
3. Với AI agent: agent quản lý giao lại gói việc cho một phiên agent khác, kèm mô tả vi phạm để tránh lặp lại.
4. Agent quản lý ghi vi phạm vào báo cáo giai đoạn gửi chủ dự án.

*Kiểm chứng:* thủ công — báo cáo giai đoạn của agent quản lý có mục vi phạm trung thực (ghi "Không có." nếu không có).

**NTLV-VP-03 (BẮT BUỘC) — Vi phạm phát hiện sau khi merge.** Agent quản lý tạo gói việc sửa, ưu tiên trước mọi gói việc mới của cùng module. Vi phạm bảo mật (NTLV-CAM-10) hoặc dữ liệu: revert PR gây vi phạm bằng PR revert (không sửa lịch sử) nếu bản sửa không hoàn thành được trong gói việc kế tiếp; cập nhật ma trận tuân thủ nếu dòng nào từng được ghi là đáp ứng dựa trên mã vi phạm.
*Kiểm chứng:* thủ công — mỗi vi phạm sau merge có gói việc sửa hoặc PR revert được dẫn chiếu.

**NTLV-VP-04 (BẮT BUỘC) — Vi phạm lặp lại thì tự động hóa kiểm tra.** Cùng một mã quy tắc bị vi phạm từ lần thứ hai trở đi (tính trên toàn dự án) mà quy tắc đó có thể kiểm tra tự động: agent quản lý tạo gói việc bổ sung kiểm tra tự động vào CI (analyzer, test kiến trúc, lint, script). Không tự động hóa được: bổ sung mục cụ thể vào checklist review.
*Kiểm chứng:* thủ công — báo cáo giai đoạn liệt kê mã quy tắc bị vi phạm ≥ 2 lần và gói việc tự động hóa tương ứng.

**NTLV-VP-05 (BẮT BUỘC) — Reviewer và người merge cũng chịu quy tắc.** Reviewer duyệt PR chứa vi phạm có thể phát hiện bằng lệnh của NTLV-RV-04 hoặc bằng bảng DoD, hoặc người merge PR còn finding Chặn hoặc Nghiêm trọng mở, là vi phạm quy trình: PR sửa được tạo theo NTLV-VP-03 và reviewer đó không review khu vực tương ứng cho đến khi agent quản lý xác nhận đã rà lại các review gần nhất của reviewer đó.
*Kiểm chứng:* thủ công — agent quản lý ghi nhận trong báo cáo giai đoạn.

**NTLV-VP-06 (BẮT BUỘC) — Không phạt sự trung thực.** Báo cáo "Hoàn thành một phần" hoặc "Bị chặn" kèm nội dung trung thực theo NTLV-BC-04, câu hỏi theo NTLV-KK-04, thừa nhận lỗi của chính mình trong review đều **không** là vi phạm và không bị xử lý theo mục này. Chỉ báo sai, che giấu, hoặc làm trái quy tắc mới là vi phạm.
*Kiểm chứng:* thủ công — agent quản lý không ghi vi phạm cho gói việc có báo cáo trung thực về phần chưa làm.

## 10. Kiểm tra tự động (dựng ở giai đoạn 2)

Mọi công cụ dưới đây phải có bản ghi trong danh sách thư viện được duyệt (NTLV-CAM-12); bảng không dùng SonarAnalyzer.CSharp (xem NTLV-CAM-12, `CH-01`). Nếu chủ dự án duyệt SonarAnalyzer.CSharp qua `CH-01`, rule Sonar chỉ được thêm **bổ sung**, không thay kiểm tra nào trong bảng. Mã quy tắc của analyzer dưới đây được xác minh với phiên bản analyzer đang dùng khi dựng ở giai đoạn 2; nếu mã đổi, cập nhật bảng này qua agent quản lý, giữ nguyên ý nghĩa kiểm tra. Mọi kiểm tra chạy trong CI ở mỗi PR; thất bại chặn merge.

| Quy tắc | Công cụ | Cấu hình |
|---|---|---|
| NTLV-CAM-01 (TODO/FIXME, `NotImplementedException`) | BannedApiAnalyzers cấm `T:System.NotImplementedException` trong mọi project nguồn; test quét mã nguồn trong `BaseAuth.ArchitectureTests` tìm `TODO`, `FIXME`, `HACK`, `XXX`, `TBD`, "làm sau", "tạm thời", "sẽ bổ sung" trong chú thích của mọi tệp dưới `src/backend/` (trừ project test), `deploy/`, `.github/`; ESLint rule lõi `no-warning-comments` (từ khóa `todo`, `fixme`, `hack`, `xxx`, `tbd`) mức `error`; test literal UUID của điều kiện 4(c) dữ liệu tham chiếu hệ thống | `src/backend/BannedSymbols.txt`, `BaseAuth.ArchitectureTests`, `src/frontend/eslint.config.js` |
| NTLV-CAM-02 (bỏ qua test) | CI đọc kết quả xUnit (TRX), Vitest, Playwright: số test bị bỏ qua = 0 ở mọi bộ, số test `todo` của Vitest = 0; Playwright `forbidOnly: true`, `retries: 0`; Vitest `allowOnly: false`, `retry: 0`; giá trị timeout gốc ghi tường minh theo NTLV-CAM-02 | `.github/workflows/`, `playwright.config.ts`, cấu hình Vitest |
| NTLV-CAM-03 (tắt cảnh báo) | Test quét mã nguồn: mọi chỉ thị chặn cảnh báo có mã `NTLV-NL-<số>` tồn tại trong mục 11 và đúng vị trí; `Directory.Build.props` đặt `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`, `Nullable=enable`, `NuGetAudit`; ESLint `linterOptions.noInlineConfig: true`, `reportUnusedDisableDirectives: "error"`; `@typescript-eslint/ban-ts-comment`, `@typescript-eslint/no-explicit-any` mức `error`; `tsconfig` `strict: true`, `strictTemplates: true` | `BaseAuth.ArchitectureTests`, `Directory.Build.props`, `eslint.config.js`, `tsconfig.json` |
| NTLV-CAM-04 (thay PostgreSQL) | `kien-truc-backend.md` KTB-AT-25 (gói `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` không xuất hiện); test Roslyn quét project test: không có `Substitute.For<` với kiểu `DbSet<>` hoặc kiểu kết thúc bằng `DbContext` | `BaseAuth.ArchitectureTests` |
| NTLV-CAM-07 (nuốt lỗi) | Mức `error`: `CA1031` (bắt `Exception` chung; chỉ được chặn tại hai vị trí của NTLV-NL-002), `RCS1075` của Roslynator (catch rỗng bắt `Exception`), `CS4014` (lời gọi bất đồng bộ không `await`, nâng thành lỗi bởi `TreatWarningsAsErrors`), `CA2012` (`ValueTask` dùng sai); test Roslyn trong `BaseAuth.ArchitectureTests` cho project nguồn: không có khối `catch` rỗng ở bất kỳ kiểu exception nào; không có phương thức `async void` ngoài phương thức có chữ ký event handler (`(object sender, <T> e)`); không có câu lệnh gán bỏ (`_ =`) kết quả kiểu `Task`/`ValueTask`; KTB-AT-23 (handler không có `catch`). ESLint `@typescript-eslint/no-floating-promises`, `@typescript-eslint/no-empty-function`, `no-empty` mức `error` | `src/backend/.editorconfig`, `BaseAuth.ArchitectureTests`, `eslint.config.js` |
| NTLV-CAM-10 (bảo mật) | Test tích hợp DT-QH-04, DT-KHAC-11; test security headers/CSP/CORS/rate limiting; test ProblemDetails ở môi trường `Production` (`api.md`); BannedApiAnalyzers (`src/backend/BannedSymbols.txt`) cấm `DangerousAcceptAnyServerCertificateValidator` và KTB-AT-30..32 (gồm `FromSqlRaw`, `ExecuteSqlRaw*`); ESLint `no-restricted-syntax` cấm `bypassSecurityTrust*`, gán `innerHTML`, truy cập `localStorage`/`sessionStorage` ngoài tệp được ADR cho phép; quét secret | `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests`, `src/backend/BannedSymbols.txt`, `eslint.config.js`, `.github/workflows/` |
| NTLV-CAM-12 (package) | Job CI đọc `docs/adr/thu-vien-duoc-duyet.json` và so với `Directory.Packages.props`, `package.json`, `dotnet-tools.json`, `uses:` của workflow, `FROM` của Dockerfile, `image:` của tệp compose; KTB-AT-25 (gói cấm, `PackageReference` không ghi `Version`); cấm `VersionOverride`; công cụ liệt kê giấy phép theo các tập của NTLV-CAM-12 nhóm 1 (gói `GD2-CI-01`); NuGetAudit (`NuGetAuditLevel=low`) và script npm kiểm tra lỗ hổng chạy `npm audit --audit-level=low` (ngưỡng duy nhất của NTLV-CAM-03) | `.github/workflows/`, `BaseAuth.ArchitectureTests`, `src/backend/Directory.Build.props`, `src/frontend/package.json` |
| NTLV-CAM-13, NTLV-RV-09 (git, danh tính) | Ruleset áp dụng mọi nhánh (`~ALL`): cấm force push. Ruleset `main`: cấm xóa nhánh, bắt buộc PR, 1 approve, bỏ approve cũ khi có commit mới, yêu cầu approve cho lần push gần nhất, CI xanh, giải quyết mọi hội thoại, không danh tính agent nào trong danh sách bypass, chỉ cho squash merge | Cài đặt repo GitHub (hướng dẫn do `GD2-CI-01` viết) |
| NTLV-BC-01 (mẫu báo cáo) | Mẫu PR | `.github/pull_request_template.md` |

Kiểm tra không có trong bảng (CAM-05, CAM-06, CAM-09, CAM-11, CAM-14, toàn bộ mục 4–9) là kiểm tra thủ công theo dòng *Kiểm chứng* của từng quy tắc.

## 11. Sổ ngoại lệ đã duyệt

Chỉ thị chặn cảnh báo/lint (NTLV-CAM-03) chỉ hợp lệ khi có dòng ở bảng dưới. Quy tắc:
- **Không nhận** ngoại lệ cho: NTLV-CAM-02 (bỏ qua test), NTLV-CAM-10 (hạ chuẩn bảo mật), tắt `TreatWarningsAsErrors`/`Nullable`/`NuGetAudit` ở phạm vi toàn solution hoặc toàn project, hạ mức một rule ở phạm vi toàn cục.
- Mỗi ngoại lệ có phạm vi hẹp nhất có thể (một dòng hoặc một thành viên; với `#pragma` phải có `restore` ngay sau), ghi mã `NTLV-NL-<số ba chữ số>` tại chỗ. Ngoại lệ ở mức tệp cấu hình (`.editorconfig` của một thư mục, khối `files` trong `eslint.config.js`) chỉ được nhận khi một quy tắc BẮT BUỘC của `docs/rules/` nêu đúng mã cảnh báo và đúng tệp (NTLV-CAM-03); dòng cấu hình mang chú thích mã `NTLV-NL-<số>`.
- Người duyệt: agent quản lý cho ngoại lệ chất lượng mã; chủ dự án cho ngoại lệ trong khu vực nhạy cảm.
- Không có ngoại lệ "tạm thời"; ngoại lệ không còn cần thì xóa cả chỉ thị lẫn dòng sổ trong cùng PR.
- Ngoại lệ đặt tên không ghi ở đây mà ở `tu-dien-thuat-ngu.md` mục 7.

| Mã | Quy tắc/cảnh báo được miễn | Vị trí (tệp và thành viên) | Lý do (vì sao không sửa được mã để hết cảnh báo) | Người duyệt | Trạng thái | Ngày duyệt |
|---|---|---|---|---|---|---|
| NTLV-NL-001 | `CA1707` (cấm `_` trong tên thành viên), `dotnet_diagnostic.CA1707.severity = none` | `src/backend/tests/.editorconfig` (chỉ project test); `src/backend/.editorconfig` của mã nguồn giữ `CA1707` mức `error` | `dat-ten.md` DT-NET-07 bắt buộc tên phương thức test dạng `<HanhVi>_<DieuKien>_<KetQuaMongDoi>`; tên này luôn chứa `_`, không thể vừa đạt DT-NET-07 vừa hết `CA1707` | Chủ dự án | Chờ duyệt | — |
| NTLV-NL-002 | `CA1031` (bắt `Exception` chung), chặn bằng `#pragma warning disable CA1031` / `restore` bao đúng một mệnh đề `catch` | Lớp dịch vụ phát outbox (`kien-truc-backend.md` KTB-OB-03) trong `BaseAuth.BuildingBlocks.Infrastructure`, đúng hai mệnh đề `catch` tại vị trí 1 và 2 của danh sách đóng NTLV-CAM-07; tên tệp và thành viên được gói việc tạo lớp đó điền vào cột này trong cùng PR | Exception của một handler integration event hoặc của một vòng quét không có kiểu xác định trước (handler do module khác cung cấp; lỗi hạ tầng có nhiều kiểu); bắt kiểu cụ thể sẽ để lọt kiểu khác làm dừng host (`BackgroundService`) hoặc chặn các bản ghi còn lại; điều kiện (a)–(d) của NTLV-CAM-07 bảo đảm lỗi không bị nuốt | Chủ dự án (khu vực nhạy cảm: hạ tầng dùng chung) | Chờ duyệt | — |

Cột "Trạng thái" là `Chờ duyệt` hoặc `Đã duyệt`; cột "Ngày duyệt" là ngày dạng `YYYY-MM-DD` khi `Đã duyệt`, là `—` khi `Chờ duyệt`. Dòng `Chờ duyệt` **không** có hiệu lực: chỉ thị mang mã của dòng đó chưa được phép xuất hiện trong mã. Hai dòng trên chuyển `Đã duyệt` khi chủ dự án duyệt tài liệu này (dòng NTLV-NL-001 cùng với `dat-ten.md`); agent quản lý điền ngày. Ngoài hai dòng trên, hiện chưa có ngoại lệ nào.

*Kiểm chứng:* test quét mã nguồn ở mục 10 đọc bảng này làm danh sách miễn trừ, chỉ tính dòng `Đã duyệt`; thủ công — reviewer kiểm tra mọi dòng mới có đủ 7 cột, lý do giải thích vì sao không sửa được mã, người duyệt đúng thẩm quyền, ngày duyệt là ngày thật khi trạng thái `Đã duyệt`.

## 12. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Sửa theo review đối kháng: CAM-12 có tệp danh sách máy đọc được `docs/adr/thu-vien-duoc-duyet.json`, họ gói, hai nhóm giấy phép theo ADR-0007 (thư viện theo tầng; dịch vụ và image cơ sở dạng container theo OSI), SonarAnalyzer.CSharp không có bản ghi (`CH-01`), gói cấm hai cấp có phiên bản; CAM-01 tách dữ liệu tham chiếu hệ thống khỏi dữ liệu giả; CAM-02 giá trị gốc retries/timeout, `it.todo`/`test.fixme`; CAM-03 một ngưỡng lỗ hổng `low`; CAM-07 danh sách đóng vị trí biên được bắt `Exception` chung (NTLV-NL-002); CAM-10 giá trị đã chốt, Npgsql `Trust Server Certificate`/`SSL Mode`, tách `script-src`/`style-src`, điều kiện DOMPurify, container không chạy root; CAM-13 cấm mọi force push; GP-03 ADR rút gọn; BC-01 mẫu rút gọn; RV-04 khối lệnh chạy được nguyên văn, giới hạn theo tệp thay đổi; RV-05 phân mức DoD Chặn/Nghiêm trọng; thêm RV-09 danh tính GitHub; DoD dòng 5 (404 ngoài phạm vi có nhật ký an ninh), dòng 14 (412/428); mục 10 bỏ rule Sonar; sổ mục 11 thêm cột trạng thái và NTLV-NL-002; mục 0 bảng mâu thuẫn đã báo | Chờ chủ dự án duyệt |
