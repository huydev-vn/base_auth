# Lộ trình thực hiện

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | KH-LO-TRINH |
| Phiên bản | 1.3 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Phạm vi | Giai đoạn 2 → 7 của dự án base_auth |
| Tài liệu đi kèm | [`tien-do.md`](./tien-do.md) — trạng thái từng gói việc, nhật ký quyết định, câu hỏi mở; [`../rules/00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md) — quy trình, Definition of Done, review; [`../rules/kien-truc-backend.md`](../rules/kien-truc-backend.md) — kiến trúc backend và các quyết định ADR-BE-*; [`../rules/api.md`](../rules/api.md) — quy tắc API HTTP; [`../rules/dat-ten.md`](../rules/dat-ten.md) — quy ước đặt tên; [`../rules/tu-dien-thuat-ngu.md`](../rules/tu-dien-thuat-ngu.md) — từ điển thuật ngữ; [`../rules/bao-mat.md`](../rules/bao-mat.md) — quy tắc bảo mật (BM-*); [`../rules/csdl.md`](../rules/csdl.md) — quy tắc cơ sở dữ liệu (CSDL-*); [`../tuan-thu/ma-tran-cap-do-3.md`](../tuan-thu/ma-tran-cap-do-3.md) — ma trận đối chiếu cấp độ 3 (giá trị an ninh bắt buộc ở mục 5, câu hỏi mở CH-MT3-*); [`../adr/`](../adr/) — ADR |

## 0. Cách đọc tài liệu này

- Tài liệu chia công việc của giai đoạn 2 → 7 thành **gói việc**. Mỗi gói việc là một đơn vị giao cho một agent viết mã, được một agent khác review đối kháng, và được đánh dấu "Xong" khi qua toàn bộ cổng chất lượng ở mục 1.
- **Mã gói việc** có dạng `GD<số giai đoạn>-<NHÓM>-<số thứ tự 2 chữ số>`, ví dụ `GD3-DINHDANH-01`. `<NHÓM>` là một trong:

  | Nhóm | Ý nghĩa |
  |---|---|
  | `KHUNG` | Bộ khung solution, host, công cụ dev |
  | `BB` | Building Blocks backend |
  | `KT` | Test kiến trúc, test từ điển, kiểm tra đặt tên |
  | `FE` | Frontend Angular |
  | `CI` | GitHub Actions |
  | `TK` | Triển khai (Docker, compose) |
  | `KHOITAO` | Khởi tạo dữ liệu ban đầu của hệ thống |
  | `DINHDANH`, `PHANQUYEN`, `TOCHUC`, `NHATKY`, `CAUHINH`, `THONGBAO`, `TEPTIN`, `TACVUNEN` | 8 module hệ thống (tên module viết hoa, không dấu, theo từ điển mục 2) |
  | `BFF` | Host BFF |
  | `E2E` | Kiểm thử đầu-cuối bằng Playwright |
  | `TICHHOP` | Tích hợp toàn hệ thống |
  | `SAOLUU` | Sao lưu và kiểm thử khôi phục sao lưu |
  | `ASVS`, `QUET`, `PENTEST`, `CAPDO3`, `HARDENING` | Hardening bảo mật |
  | `GOI`, `TEMPLATE`, `MODULEMAU`, `TAILIEU` | Đóng gói và tài liệu |

- Mỗi gói việc có các mục cố định: **Mục tiêu**, **Phạm vi** (danh sách use case/sản phẩm cụ thể), **Ngoài phạm vi** (khi cần chặn mở rộng), **Phụ thuộc** (mã gói việc phải "Xong" trước khi bắt đầu, và ADR phải đã được duyệt), **Nghiệm thu riêng** (thêm vào cổng chất lượng chung), **Mức model**.
- Mọi định danh (permission code, URL, tên slice, mã tham số, mã tác vụ, mã mẫu thông báo, feature flag) trong tài liệu này lấy từ từ điển hoặc ghép theo `dat-ten.md`. Chỗ nào cần một thuật ngữ **chưa có trong từ điển**, tài liệu ghi rõ "cần thuật ngữ — xem CH-xx" và gói việc đó **không được tự đặt tên**; câu hỏi mở CH-xx nằm ở [`tien-do.md`](./tien-do.md) mục 4.
- Danh sách permission code trong từng gói là **danh sách đóng**: agent viết mã không thêm, không bớt; muốn thay đổi phải ghi vào nhật ký quyết định (`tien-do.md` mục 3) và được agent quản lý duyệt trước.
- Từ "ADR" trong tài liệu chỉ quyết định kiến trúc viết ở giai đoạn 1: tệp trong `docs/adr/` (ví dụ `ADR-0001`) và các quyết định `ADR-BE-*` ở mục 1 của `kien-truc-backend.md`. Gói việc dẫn chiếu ADR theo số khi ADR đã có trong danh mục [`../adr/README.md`](../adr/README.md) mục 4; chỗ ghi "ADR <chủ đề>" là ADR chưa có trong danh mục tại thời điểm viết lộ trình — danh sách và trạng thái mọi ADR và tài liệu mà gói việc phụ thuộc ở [`tien-do.md`](./tien-do.md) mục 1.3. Một gói việc phụ thuộc vào ADR chưa được chủ dự án duyệt thì giữ trạng thái "Chưa bắt đầu".
- Mọi thư viện, package, công cụ, GitHub Action bên thứ ba, image Docker cơ sở mà gói việc đưa vào (kể cả công cụ nêu tên trong mục Phạm vi như MailKit, Gitleaks, Trivy, OSV-Scanner, OWASP ZAP, CycloneDX) phải nằm trong bảng thư viện được duyệt của ADR-0007 hoặc có ADR riêng được duyệt **trước khi** gói chuyển sang "Đang làm" (NTLV-GP-03 mục 1, NTLV-CAM-12). Việc lộ trình nêu tên một công cụ không thay thế ADR đó.
- **Thứ tự ưu tiên khi mâu thuẫn** (theo `00-nguyen-tac-lam-viec.md` mục 0): quyết định đã chốt với chủ dự án → ADR đã duyệt → `docs/rules/` → tài liệu lộ trình này. Lộ trình chỉ chia việc và đặt tiêu chí nghiệm thu; nó **không** đặt lại quy tắc. Agent viết mã phát hiện mô tả gói việc trái một quy tắc thì làm theo quy tắc và báo agent quản lý để sửa lộ trình; mâu thuẫn giữa hai tài liệu quy tắc thì không tự chọn bên, chờ kết luận (câu hỏi mở ở `tien-do.md` mục 4).
- "Contract cho module khác" trong mục Phạm vi nghĩa là phương thức đọc của `I<TenModule>Api` trong `*.Contracts` (KTB-GT-04), integration event (KTB-GT-06) hoặc port của Building Blocks (KTB-GT-08) — không có kênh giao tiếp liên module nào khác (KTB-GT-01). Tên phương thức cụ thể đặt khi viết mã theo `dat-ten.md` và KTB-AT-18.
- Gói frontend tuân thêm `kien-truc-frontend.md` (tài liệu giai đoạn 1); gói chạm xác thực, phiên, BFF tuân thêm tài liệu quy tắc xác thực, `bao-mat.md` và ADR-0005 (xác thực), ADR-0006 (BFF); gói chạm nhật ký tuân thêm tài liệu quy tắc nhật ký; gói chạm DB tuân thêm `csdl.md`. Tài liệu nào chưa được duyệt thì gói phụ thuộc giữ "Chưa bắt đầu" (theo dõi ở `tien-do.md` mục 1.3).
- Giá trị mặc định và ngưỡng của mọi tham số an ninh (chính sách mật khẩu, tạm khóa, thời gian không hoạt động, thời gian tồn tại của phiên, số phiên đồng thời, thời gian giữ nhật ký) lấy từ `ma-tran-cap-do-3.md` mục 5; lộ trình không chép lại con số trừ khi cần cho tiêu chí nghiệm thu, và khi chép thì con số phải trùng ma trận. Câu hỏi mở của ma trận có mã `CH-MT3-<số hai chữ số>`; `tien-do.md` mục 4.3 theo dõi chúng cùng gói việc bị chặn.
- Thành phần hạ tầng gọi theo **vai trò**, không theo sản phẩm: "kho đối tượng" là máy chủ tương thích S3 tham chiếu theo ADR-0013 QĐ 3 (đề xuất SeaweedFS, thay MinIO); "máy chủ cho vai trò `redis`" là image theo ADR-0007 QĐ 5 (đề xuất Valkey). Tên tài nguyên Aspire/service compose của kho đối tượng chờ CH-24; image cho vai trò `redis` chờ CH-25. Lộ trình không dùng công cụ của MinIO (`mc`, console MinIO) ở bất kỳ gói nào.

## 1. Quy trình chung cho mọi gói việc

### 1.1. Vòng đời một gói việc

| Trạng thái | Điều kiện vào | Ai chuyển |
|---|---|---|
| Chưa bắt đầu | Mặc định | — |
| Đang làm | Mọi gói trong cột "Phụ thuộc" đã "Xong"; ADR liên quan đã duyệt; agent viết mã được giao và ghi tên vào `tien-do.md` | Agent quản lý |
| Review | Agent viết mã tự chạy đạt CL-01 → CL-08 (mục 1.2) trên nhánh của gói, mở PR có báo cáo hoàn thành theo NTLV-BC-01 | Agent viết mã |
| Đang làm (quay lại) | Review đối kháng có ít nhất một finding mức "Chặn" hoặc "Nghiêm trọng" chưa đóng (NTLV-RV-05) | Agent review |
| Xong | Review đối kháng có kết luận duyệt ở bước 4 của NTLV-RV-01; CI trên PR xanh; PR đã merge; `tien-do.md` cập nhật ngày xong và mã PR | Agent quản lý |

Gói việc bị chặn (chờ câu hỏi mở, chờ ADR, môi trường không cho kiểm chứng theo NTLV-KK-06) giữ trạng thái hiện tại và ghi lý do ở cột "Ghi chú" của `tien-do.md`; không có trạng thái riêng cho việc bị chặn.

Quy tắc nhánh và commit (theo bản tóm tắt quyết định): trước lần push đầu tiên lên `main` (sau khi chủ dự án duyệt rules) chỉ commit cục bộ; từ đó trở đi mỗi gói việc là một nhánh `gd<số>/<nhom-viet-thuong>-<số thứ tự>` (ví dụ `gd3/dinhdanh-01`) và một PR; không force push lên nhánh đã có PR mở hoặc lên `main`. Một gói việc quá lớn được tách thành nhiều PR liên tiếp trên cùng mã gói, PR cuối cùng mới chuyển gói sang "Xong".

### 1.2. Cổng chất lượng chung (áp dụng cho mọi gói việc từ giai đoạn 2)

Một gói việc chỉ "Xong" khi đạt **tất cả** các tiêu chí sau. Tiêu chí ghi "(khi có)" chỉ áp dụng khi gói việc có loại mã tương ứng.

| Mã | Tiêu chí | Cách kiểm chứng (đạt/không đạt) |
|---|---|---|
| CL-01 | Build backend sạch | `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` cho `0 Warning(s)`, `0 Error(s)` (NTLV-BC-02), với `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`; không có chỉ thị chặn cảnh báo mới thiếu dòng ở sổ ngoại lệ `00-nguyen-tac-lam-viec.md` mục 11 (ngoại lệ đặt tên: từ điển mục 7) |
| CL-02 | Test backend xanh | `dotnet test src/backend/BaseAuth.slnx -c Release` (unit, integration Testcontainers, kiến trúc, từ điển) cho số test thất bại = 0 và bỏ qua = 0 (NTLV-BC-02, NTLV-CAM-02) |
| CL-03 | Test kiến trúc và test từ điển xanh | Project `BaseAuth.ArchitectureTests` đạt toàn bộ (gồm `TuDienThuatNguTests`); từ giai đoạn 2 trở đi không được thêm loại trừ vào test kiến trúc |
| CL-04 | Định dạng mã backend | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` thoát mã 0 |
| CL-05 | Frontend build, lint, test xanh (khi có) | Trong `src/frontend`: `npm ci`, sau đó các script `build`, `lint` (angular-eslint, eslint-plugin-boundaries), `test` (Vitest, gồm `i18n.spec.ts`) — tên script chốt ở `GD2-FE-01` — và `node scripts/kiem-tra-tu-dien.mjs`, `npx prettier --check .`: lint 0 lỗi 0 cảnh báo, test thất bại = 0 và bỏ qua = 0, build không cảnh báo kể cả cảnh báo budget (NTLV-BC-02) |
| CL-06 | Không lỗ hổng phụ thuộc | (1) NuGet: `NuGetAudit=true`, `NuGetAuditMode=all` (gồm phụ thuộc gián tiếp), `NuGetAuditLevel=low`; build lỗi khi có bất kỳ cảnh báo lỗ hổng nào (vì `TreatWarningsAsErrors`). (2) npm, phụ thuộc chạy trong bundle: trong `src/frontend`, `npm audit --omit=dev --audit-level=low` thoát mã 0. (3) npm, toàn bộ cây kể cả `devDependencies` (công cụ build chạy trên runner CI và máy dev): `npm audit --audit-level=high` thoát mã 0. Hai lệnh (2), (3) và ngưỡng của chúng giống hệt bước tương ứng của `GD2-CI-01`. Ngoại lệ (lỗ hổng chưa có bản vá) chỉ hợp lệ khi có dòng quyết định ở `tien-do.md` mục 3 do chủ dự án duyệt, nêu mã GHSA/CVE, lý do không khai thác được và ngày hết hạn ngoại lệ; CI chỉ bỏ qua đúng các mã có trong quyết định còn hạn |
| CL-07 | Giấy phép phụ thuộc hợp lệ | Đúng ADR-0007 — lộ trình không chép lại danh sách: phụ thuộc trực tiếp (`PackageReference`/`GlobalPackageReference`, `dependencies`/`devDependencies`, `dotnet tool`, action trong `uses:`, image trong `FROM`) theo QĐ 1 và ngoại lệ có tên QĐ 3; phụ thuộc gián tiếp nằm trong sản phẩm phân phối (assembly trong image `api`/`bff`, mã trong bundle `wwwroot`) theo tập G của QĐ 2; công cụ chỉ chạy lúc build/test theo QĐ 4 kèm kiểm tra không lọt vào bundle; dịch vụ chạy tiến trình riêng (`image:` trong compose, tài nguyên container của AppHost, container của Testcontainers) theo bảng dịch vụ QĐ 5; không có gói nào thuộc danh sách cấm QĐ 6. Kiểm bằng job CI của `GD2-CI-01` (đạt khi job xanh) cộng review thủ công dòng `FROM`/`image:` theo mục "Kiểm chứng" của ADR-0007 |
| CL-08 | Độ phủ test | Độ phủ dòng (coverlet) của các project `*.Domain` và `*.Application` mà gói việc chạm tới ≥ 80%; mọi use case có đủ test theo DoD-UC (mục 1.5) |
| CL-09 | Review đối kháng đạt | Theo mục 1.3 và NTLV-RV-01 → NTLV-RV-07: không còn finding mức "Chặn" hoặc "Nghiêm trọng" chưa đóng (trạng thái cuối "Đã sửa" kèm SHA, "Đóng sau phản bác" hoặc "Đã phân xử" theo NTLV-RV-06); finding mức "Nhỏ" không sửa có lý do ghi trong PR |
| CL-10 | CI trên PR xanh | Mọi job của `ci-backend.yml`, `ci-frontend.yml` (khi có) đạt trên commit cuối của PR |
| CL-11 | Tài liệu cập nhật | `tien-do.md` cập nhật trạng thái; quyết định phát sinh ghi vào nhật ký quyết định; thuật ngữ mới (nếu được duyệt) nằm ở commit riêng đứng trước commit dùng nó (từ điển mục 6 bước 3) |
| CL-12 | Mã lỗi và khóa i18n đồng bộ (khi có) | Mọi mã lỗi, permission code, giá trị enum mới có khóa họ B ở cả `vi.json` và `en.json` (DT-I18N-03, DT-I18N-04) |
| CL-13 | Definition of Done chung | Mọi dòng áp dụng của bảng NTLV-DOD-01 đạt; dòng không áp dụng ghi "Không áp dụng" kèm lý do trong báo cáo NTLV-BC-01 |

CL-08 là ngưỡng do lộ trình đặt (rules chưa có ngưỡng độ phủ); cấu hình đo và chặn trong CI ở `GD2-CI-01`. Theo NTLV-CAM-14, ngưỡng này chỉ được hạ bằng quyết định ghi ở `tien-do.md` mục 3 có chủ dự án duyệt.

### 1.3. Review đối kháng

Quy trình review là NTLV-RV-01 → NTLV-RV-07 của `00-nguyen-tac-lam-viec.md` (bốn bước viết → review → sửa → kiểm chứng; reviewer là phiên agent khác; bảy bước review đối kháng; lệnh tìm kiếm tối thiểu; finding gồm mã quy tắc, vị trí, kịch bản lỗi, mức độ). Lộ trình bổ sung các bước sau, áp dụng thêm chứ không thay thế. Số thứ tự bước dưới đây được `00-nguyen-tac-lam-viec.md` dẫn chiếu (NTLV-RV-02 → bước 1, NTLV-RV-03 → bước 3, NTLV-RV-05 → bước 4); không đánh số lại khi sửa tài liệu.

1. **Chọn reviewer.** Agent review là phiên agent chưa từng viết mã cho gói việc đó, không có ngữ cảnh làm việc của người viết ngoài diff, báo cáo NTLV-BC-01 và tài liệu dự án; mức model theo mục 1.4. Agent quản lý ghi tên phiên viết và phiên review vào cột tương ứng của `tien-do.md` mục 2.
2. **Đọc và đối chiếu phạm vi.** Agent review đọc theo thứ tự: (a) mô tả gói việc trong tài liệu này; (b) thay đổi từ điển (nếu có); (c) mã nguồn và test; (d) kết quả CI. Sau đó đối chiếu **từng dòng** mục "Phạm vi" của gói với diff: mỗi dòng thiếu là finding mức Nghiêm trọng (NTLV-DOD-01 dòng 1, NTLV-RV-05 "thiếu use case"); mỗi thành phần không truy được về một dòng Phạm vi là finding mức Chặn (NTLV-PV-01, quy tắc BẮT BUỘC).
3. **Checklist an ninh** (bắt buộc với gói mức model "Mạnh" và với mọi thay đổi chạm khu vực nhạy cảm ở gói mức "Tiêu chuẩn"): kiểm soát truy cập ở server cho mọi endpoint; IDOR (đổi Id sang đối tượng ngoài phạm vi dữ liệu, sang đối tượng của chủ thể khác ở endpoint `cua-toi`); rò rỉ bí mật/dữ liệu cá nhân vào log, response, ProblemDetails, nhật ký; so sánh bí mật bằng thời gian hằng; xử lý lỗi không lộ chi tiết (stack trace, tên kiểu, câu SQL); race condition ở thao tác đổi trạng thái (khóa, thu hồi, dùng một lần); ghi số hiệu mục ASVS 5.0.0 đã đối chiếu (NTLV-BC-05, NTLV-RV-03 bước 6). Mỗi mục checklist có kết quả "Đạt" hoặc finding.
4. **Mức độ finding** theo NTLV-RV-05: **Chặn** (sai yêu cầu, lỗ hổng an ninh, vi phạm quy tắc BẮT BUỘC), **Nghiêm trọng** (thiếu use case, thiếu test bắt buộc, thiếu mục DoD, sai hành vi ở ca biên), **Nhỏ** (vi phạm KHUYẾN NGHỊ, cải thiện không bắt buộc). Chặn và Nghiêm trọng phải đóng trước khi merge (CL-09).
5. **Permission code.** Đối chiếu "Permission code (đóng)" của gói với hằng `<TenModule>QuyenHan` trong mã: thừa hoặc thiếu là finding mức Chặn (vi phạm danh sách đóng ở mục 0).
6. **DoD theo loại sản phẩm.** Đối chiếu từng use case backend với DoD-UC (mục 1.5) và từng màn hình với DoD-MH (mục 1.6); mỗi mục DoD không đạt là finding mức Nghiêm trọng, trừ mục là quy tắc BẮT BUỘC về an ninh (DoD-UC mục 3, 6, 7, 8, 9; DoD-MH mục 3, 6) là mức Chặn.
7. **Ghi quyết định.** Quyết định phân xử bất đồng (NTLV-RV-06) có ảnh hưởng thiết kế, phạm vi hoặc tài liệu được ghi vào nhật ký quyết định (`tien-do.md` mục 3).

### 1.4. Mức model

| Mức | Yêu cầu |
|---|---|
| **Mạnh** | Cả agent viết mã **và** agent review dùng model mạnh nhất hiện có; review bắt buộc chạy checklist an ninh ở mục 1.3 bước 3 |
| **Tiêu chuẩn** | Agent viết mã dùng model tiêu chuẩn; agent review dùng model tiêu chuẩn hoặc mạnh hơn |

Một gói là **Mạnh** khi phạm vi của nó có ít nhất một thành phần thuộc một tiêu chí dưới đây; ngược lại là **Tiêu chuẩn**. Bảng thứ hai là **danh sách đóng** kết quả áp tiêu chí: dòng "Mức model" của từng gói và cột "Mức model" ở `tien-do.md` mục 2 phải trùng bảng này; thêm gói hoặc đổi phạm vi gói thì áp lại tiêu chí và sửa bảng trong cùng commit.

| Mã | Tiêu chí (thành phần trong phạm vi gói) |
|---|---|
| MM-1 | Xác thực, phiên, token, MFA, BFF; kiểm soát an ninh phía trình duyệt (CSP, Trusted Types, CSRF, nơi giữ phiên) |
| MM-2 | Quyết định kiểm soát truy cập: policy permission code, phạm vi dữ liệu, cách ly dữ liệu theo chủ thể ở kênh khác endpoint `cua-toi` chuẩn (hub SignalR), giới hạn địa chỉ mạng quản trị, tách nhiệm vụ |
| MM-3 | Mật mã, khóa, bí mật: mã hóa trường, khóa Data Protection, chứng thư ký token, liên kết/token dùng một lần, mã hóa bản sao lưu |
| MM-4 | Nhật ký chống sửa đổi |
| MM-5 | Dữ liệu cá nhân: lưu, che, xem đầy đủ, sự đồng ý; thành phần giao diện quyết định hiển thị dạng che hay đầy đủ |
| MM-6 | Nội dung không tin cậy: tệp tải lên, nhập tệp, dựng nội dung HTML/văn bản gửi đi từ dữ liệu người dùng |
| MM-7 | Hạ tầng chạy trong tiến trình `api`/`bff` mà mọi module phụ thuộc (Building Blocks, tác vụ nền chạy với chủ thể `HeThong`, tham số hệ thống mang ngưỡng an ninh của ma trận cấp độ 3) và cổng chất lượng tự động mà mọi gói sau dựa vào |
| MM-8 | Chuỗi cung ứng và môi trường chạy: kiểm tra lỗ hổng/giấy phép phụ thuộc, quyền của token CI, ghim action, quyền tài khoản DB runtime, cấu hình container |
| MM-9 | Đánh giá an ninh và hardening (giai đoạn 6) |

| Mức | Gói việc (danh sách đóng) |
|---|---|
| Mạnh | `GD2-BB-01`, `GD2-BB-02`, `GD2-BB-03`, `GD2-BB-04`, `GD2-BB-06`, `GD2-KT-01` (MM-7); `GD2-BB-05` (MM-2, MM-3, MM-5, MM-7); `GD2-CI-01`, `GD2-TK-01` (MM-8); `GD3-CAUHINH-01`, `GD3-TACVUNEN-01` (MM-7); `GD3-CAUHINH-02` (MM-6); `GD3-TOCHUC-01` (MM-2); `GD3-TOCHUC-02`, `GD3-TOCHUC-03` (MM-5); `GD3-NHATKY-01`, `GD3-NHATKY-02` (MM-4); `GD3-THONGBAO-01` (MM-3, MM-6); `GD3-THONGBAO-02` (MM-2); `GD3-THONGBAO-03` (MM-5); `GD3-TEPTIN-01` (MM-6); `GD3-PHANQUYEN-01`, `GD3-PHANQUYEN-02`, `GD3-PHANQUYEN-03`, `GD3-PHANQUYEN-05` (MM-2); `GD3-DINHDANH-01` → `GD3-DINHDANH-09`, `GD3-KHOITAO-01` (MM-1, MM-3); `GD4-BFF-01`, `GD4-FE-01`, `GD4-FE-04` (MM-1); `GD4-FE-03`, `GD4-FE-05`, `GD4-FE-07` (MM-5); `GD5-E2E-01` (MM-1); `GD5-SAOLUU-01`, `GD5-SAOLUU-02` (MM-3); `GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`, `GD6-HARDENING-01`, `GD6-CAPDO3-01` (MM-9) |
| Tiêu chuẩn | `GD2-KHUNG-01`, `GD2-KHUNG-02`, `GD2-KT-02`, `GD2-FE-01`; `GD3-TEPTIN-02`, `GD3-PHANQUYEN-04`; `GD4-FE-02`, `GD4-FE-06`, `GD4-FE-08`, `GD4-FE-09`, `GD4-FE-10`; `GD5-TICHHOP-01`, `GD5-E2E-02`, `GD5-CI-01`; `GD7-GOI-01`, `GD7-TEMPLATE-01`, `GD7-MODULEMAU-01`, `GD7-TAILIEU-01` |

*Kiểm chứng:* hợp hai dòng của bảng thứ hai bằng đúng tập mã gói ở tiêu đề `####` của tài liệu này, không mã nào xuất hiện ở cả hai dòng; mọi gói "Mạnh" ghi mã tiêu chí. Thay đổi phân loại ghi ở `tien-do.md` mục 3 (QD-015).

### 1.5. Định nghĩa hoàn thành cho một use case backend (DoD-UC)

Mỗi use case liệt kê trong mục "Phạm vi" của gói backend phải đạt toàn bộ:

1. Có đủ thành phần slice theo `dat-ten.md` mục 6.3 với tên slice ghi trong gói việc (`<Slice>Command`/`<Slice>Query`, `<Slice>Handler`, `<Slice>Validator` khi có input, `<Slice>Endpoint`).
2. Endpoint đúng đường dẫn và HTTP method theo DT-API-01, DT-API-02; `operationId` = tên slice, tag = tên module (DT-API-09).
3. Endpoint yêu cầu **đúng một** permission code nêu trong gói (DT-QH-04); endpoint `cua-toi` chỉ yêu cầu chủ thể loại `NguoiDung` đã xác thực và lọc theo `IChuTheHienTai` (DT-API-10).
4. Validator kiểm tra mọi trường đầu vào (bắt buộc, độ dài tối đa, định dạng, giá trị enum hợp lệ); request không hợp lệ trả 400 ProblemDetails (RFC 9457) với `code` = `HeThong.Request.KhongHopLe` và `errors` theo trường.
5. Mọi lỗi nghiệp vụ là thành viên của `<KhaiNiem>Errors` với mã lỗi theo DT-KHAC-01 và có khóa i18n `loi.*` ở `vi.json`, `en.json`.
6. Command thay đổi dữ liệu nghiệp vụ tạo đúng một bản ghi `NhatKyKiemToan` cho mỗi đối tượng bị tác động (hành động, loại đối tượng, đối tượng, giá trị cũ/mới đã che dữ liệu nhạy cảm, kết quả, mã tương quan). Use case có ghi "Sự kiện an ninh" tạo thêm bản ghi `NhatKyAnNinh` với `LoaiSuKien` được nêu.
7. Concurrency token theo API-14, API-15 của `api.md`: `PUT` (`CapNhat`) và `DELETE` dạng 3 (`Xoa`) bắt buộc `If-Match`; hành động dạng 4 bằng `POST` trên một đối tượng theo bảng động từ của `dat-ten.md` (danh sách đóng: `Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `KhoiPhuc`, `DatLaiMatKhau`, `DatLaiMfa`, `Gui`, `GuiLai`, `DanhDauDaDoc`, `ChayNgay`, `RutLai`) kiểm tra `If-Match` khi có; `GET` theo Id trả `ETag`. Mã HTTP khi thiếu/không khớp lấy theo kết luận CH-20 (hiện `api.md` ghi `428`/`412`, `kien-truc-backend.md` KTB-LOI-03 ghi `409`); mã lỗi là `HeThong.ConcurrencyToken.KhongHopLe` (thiếu) và `HeThong.ConcurrencyToken.XungDot` (không khớp).
8. Mọi `POST` có động từ đầu tên slice thuộc tập của API-13 (`Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`) bắt buộc header `Idempotency-Key` và xử lý đúng đặc tả API-13 (gồm không lưu thân phản hồi chứa bí mật) bằng building block của `GD2-BB-04`.
9. Query và command trên khái niệm có gắn đơn vị áp dụng phạm vi dữ liệu (`PhamViDuLieu`) theo gói `GD3-PHANQUYEN-03`; đối tượng ngoài phạm vi trả 404 (không lộ sự tồn tại) với thao tác theo Id, và không xuất hiện trong danh sách.
10. `Xoa` là xóa mềm (`DaXoa`, `ThoiDiemXoa`, `XoaBoiId`); danh sách mặc định không trả bản ghi đã xóa.
11. Test bắt buộc:
    - Unit test handler: một ca thành công và một ca cho **mỗi** lỗi nghiệp vụ handler có thể trả.
    - Unit test validator: một ca hợp lệ và ít nhất một ca không hợp lệ cho mỗi quy tắc.
    - Integration test endpoint (Testcontainers PostgreSQL, Respawn) trong `BaseAuth.Api.IntegrationTests` (KTB-TEST-03): 401 khi chưa xác thực; 403 khi thiếu permission code và có bản ghi `NhatKyAnNinh` loại `TuChoiTruyCap`; 400 khi request không hợp lệ; mỗi lỗi nghiệp vụ trả đúng cặp (mã HTTP, `code`); ca thành công trả đúng mã HTTP và thân; bản ghi nhật ký kiểm toán được tạo (mục 6); thiếu/cũ `If-Match` (mục 7, khi áp dụng); lặp `Idempotency-Key` (mục 8, khi áp dụng); lọc phạm vi dữ liệu (mục 9, khi áp dụng); với `cua-toi`: chủ thể A không đọc/sửa được dữ liệu của chủ thể B, chủ thể loại `TaiKhoanDichVu` bị từ chối.
12. Phụ thuộc để kiểm chứng mục 6 và mục 11: bản ghi `NhatKyKiemToan`, `NhatKyAnNinh` (kể cả `TuChoiTruyCap`) chỉ có khi cài đặt thật của module NhatKy (`GD3-NHATKY-01`) chạy trong host test. Vì vậy mọi gói giai đoạn 3 có use case thuộc DoD-UC phải có `GD3-NHATKY-01` ở trạng thái "Xong" **trước khi sang "Review"** — trực tiếp ở cột "Phụ thuộc" hoặc bắc cầu qua một gói phụ thuộc đã "Xong" sau `GD3-NHATKY-01`. Không chấp nhận thay bằng kiểm bản ghi outbox hay cài đặt giả của port ghi sự kiện an ninh trong integration test của endpoint.

### 1.6. Định nghĩa hoàn thành cho một màn hình frontend (DoD-MH)

1. Component đặt tên và thư mục theo `dat-ten.md` mục 12; standalone, `ChangeDetectionStrategy.OnPush`, trạng thái bằng signals; không dùng `zone.js`.
2. Kiểu dữ liệu lấy từ `api.generated.ts` qua bí danh trong `*.model.ts` (DT-NG-04); không khai báo tay DTO.
3. Route có `data: { quyenHan: '<permission code>' }` và guard kiểm tra quyền hạn; mục menu tương ứng chỉ hiện khi có quyền hạn; nút hành động chỉ hiện khi có permission code của hành động đó.
4. Mọi văn bản hiển thị là khóa i18n có ở cả `vi.json` và `en.json`; lỗi từ backend hiển thị bằng khóa `loi.*` theo `code` của ProblemDetails, lỗi theo trường gắn vào ô nhập tương ứng.
5. Thời điểm hiển thị theo múi giờ `Asia/Ho_Chi_Minh` định dạng `dd/MM/yyyy HH:mm` (ngôn ngữ `vi`); gửi về backend dạng ISO 8601 UTC.
6. Dữ liệu cá nhân hiển thị dạng đã che do backend trả; nút "xem đầy đủ" chỉ có khi chủ thể có quyền hạn `XemDayDu` tương ứng.
7. Danh sách có phân trang, sắp xếp, lọc qua tham số `page`, `pageSize`, `sort`, `q` và tham số lọc của API; trạng thái lọc phản ánh trên query string của route.
8. Thao tác `Xoa`, `Khoa`, `ThuHoi`, `HuyKichHoat`, `DatLaiMfa`, `DatLaiMatKhau` có hộp thoại xác nhận.
9. Test Vitest + @testing-library/angular với API giả lập bằng MSW: hiển thị dữ liệu, ẩn/hiện nút theo quyền hạn, hiển thị lỗi trường từ ProblemDetails, gửi đúng request khi lưu.

## 2. Tổng quan giai đoạn và phụ thuộc

| Giai đoạn | Mục tiêu | Điều kiện bắt đầu | Kết quả bàn giao |
|---|---|---|---|
| 2 | Bộ khung monorepo, Building Blocks, công cụ kiểm tra tự động, CI | Chủ dự án duyệt toàn bộ tài liệu giai đoạn 1; lần push đầu lên `main` đã thực hiện | Solution build/test/lint xanh trên CI; mọi kiểm tra tự động ở `dat-ten.md` mục 15 chạy được |
| 3 | 8 module backend lõi và dữ liệu khởi tạo | Giai đoạn 2 "Xong" | API đầy đủ use case của 8 module, có test |
| 4 | BFF và frontend quản trị + tự phục vụ | `GD3-DINHDANH-03`, `GD3-DINHDANH-04`, `GD3-DINHDANH-07` "Xong" cho BFF (cột "Phụ thuộc" của `GD4-BFF-01`); gói backend ở cột "Phụ thuộc" của từng gói màn hình "Xong" cho màn hình đó | Ứng dụng chạy được qua BFF trên Aspire |
| 5 | Tích hợp toàn hệ thống, e2e, sao lưu/khôi phục | Giai đoạn 3 và 4 "Xong" | Bộ e2e Playwright xanh trên CI; kịch bản sao lưu/khôi phục kiểm thử được |
| 6 | Hardening theo OWASP ASVS Level 2, quét công cụ, đối chiếu cấp độ 3 | Giai đoạn 5 "Xong" | Báo cáo ASVS, báo cáo quét, ma trận cấp độ 3 có bằng chứng |
| 7 | Đóng gói package nội bộ, template `dotnet new`, module nghiệp vụ mẫu, tài liệu tạo dự án mới | Giai đoạn 6 "Xong" | Tạo được dự án mới từ template, build/test xanh |

Đường găng (chuỗi gói việc dài nhất theo cột "Phụ thuộc", quyết định thời gian):

`GD2-KHUNG-01` → `GD2-BB-01` → `GD2-BB-02` → `GD2-BB-03` → `GD2-BB-04` → `GD2-BB-05` → (giai đoạn 2 "Xong") → `GD3-PHANQUYEN-01` → `GD3-PHANQUYEN-02` → `GD3-PHANQUYEN-03` → `GD3-DINHDANH-01` → `GD3-DINHDANH-03` → `GD3-DINHDANH-04` → `GD3-DINHDANH-05` → `GD3-DINHDANH-06` → `GD3-DINHDANH-07` → `GD4-BFF-01` → `GD4-FE-01` → `GD4-FE-02` → `GD4-FE-04` → (giai đoạn 4 "Xong") → `GD5-TICHHOP-01` → `GD5-E2E-01` → `GD5-CI-01` → (giai đoạn 5 "Xong") → `GD6-QUET-01` → `GD6-PENTEST-01` → `GD6-CAPDO3-01` → (giai đoạn 6 "Xong") → `GD7-GOI-01` → `GD7-TEMPLATE-01` → `GD7-MODULEMAU-01` → `GD7-TAILIEU-01`.

Các nhánh có cùng độ dài, chậm một gói là đường găng dời sang nhánh đó: `GD3-DINHDANH-01` → `GD3-DINHDANH-02` → `GD3-DINHDANH-04` (song song với `GD3-DINHDANH-03`); `GD3-PHANQUYEN-03` → `GD3-TOCHUC-02` → `GD3-TOCHUC-03` → `GD3-DINHDANH-04`; `GD4-FE-01` → `GD4-FE-03` → `GD4-FE-04`; `GD5-TICHHOP-01` → `GD5-SAOLUU-01` → `GD5-SAOLUU-02` (song song với `GD5-E2E-01` → `GD5-CI-01`); `GD6-ASVS-01` → `GD6-HARDENING-01` → `GD6-CAPDO3-01`. `GD3-NHATKY-01` bắt đầu cùng lúc với `GD3-PHANQUYEN-01` và phải "Xong" trước khi `GD3-PHANQUYEN-01` sang "Review" (DoD-UC mục 12): nếu `GD3-NHATKY-01` chậm hơn phần viết mã của `GD3-PHANQUYEN-01` thì nó nằm trên đường găng. Từ phiên bản 1.3, `GD3-DINHDANH-06` nằm trên đường găng vì `GD3-DINHDANH-07` phụ thuộc nó (phiên đăng nhập phải được tạo cho cả đăng nhập bằng passkey — QD-017). `GD2-KT-01` không nằm trên đường găng nhưng phải "Xong" trước khi gói giai đoạn 3 đầu tiên sang "Review". Agent quản lý ưu tiên giao gói trên đường găng; gói ngoài đường găng chạy song song khi đủ phụ thuộc.

---

## 3. Giai đoạn 2 — Bộ khung, Building Blocks và CI

### 3.1. Mục tiêu giai đoạn

Dựng monorepo `src/backend`, `src/frontend`, `deploy/`, `docs/` thay cho scaffold `api/` và `client/`; viết các Building Blocks mà mọi module dùng chung; dựng toàn bộ kiểm tra tự động của `dat-ten.md` mục 15 và từ điển mục 9; dựng CI để từ đây mọi PR bị chặn khi vi phạm.

### 3.2. Gói việc

#### GD2-KHUNG-01 — Cấu trúc monorepo và cấu hình build

- **Mục tiêu:** Có solution rỗng build được với toàn bộ cấu hình chất lượng bật sẵn.
- **Phạm vi:**
  1. Cấu trúc thư mục gốc đúng KTB-CAU-01: tạo `src/backend/` với `BaseAuth.slnx` và các thư mục `BuildingBlocks/`, `Modules/`, `Hosts/`, `tests/`; `src/frontend/` (nội dung ở `GD2-FE-01`); `deploy/`; `.github/workflows/`; `README.md`. Thư mục `api/` bị xóa trong gói này; `client/` bị xóa ở `GD2-FE-01` sau khi nội dung được chuyển.
  2. `global.json` ghim SDK `10.0.401` với `rollForward: latestPatch` (KTB-CAU-01).
  3. `Directory.Build.props`: `TargetFramework=net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`, `NuGetAudit=true`, `NuGetAuditMode=all`, `Deterministic=true`, `ContinuousIntegrationBuild` bật khi chạy CI, `RestorePackagesWithLockFile=true`.
  4. `Directory.Packages.props` bật Central Package Management (`ManagePackageVersionsCentrally=true`, `CentralPackageTransitivePinningEnabled=true`); không `.csproj` nào ghi `Version=` hay `VersionOverride` (KTB-AT-25).
  5. Analyzer qua `GlobalPackageReference`: Meziantou.Analyzer, Roslynator.Analyzers, `Microsoft.CodeAnalysis.BannedApiAnalyzers` với `src/backend/BannedSymbols.txt` (KTB-AT-30 → 32). SonarAnalyzer.CSharp chỉ thêm khi CH-01 kết luận được phép; nếu không được phép, gói này ánh xạ các rule Sonar mà `00-nguyen-tac-lam-viec.md` mục 10 dùng (`S1135`, `S1134`, `S3717`, `S108`, `S2486`) sang rule tương đương của analyzer được phép theo kết luận CH-01.
  6. `src/backend/.editorconfig` và `src/backend/tests/.editorconfig` đúng các quy tắc nêu ở `dat-ten.md` mục 15 (naming rules, `IDE0130`, `IDE0161`, `IDE1006`, `CA1715`, `MA0048`, `RCS1161`, `CA1707`) và mức `error` cho các rule ở `00-nguyen-tac-lam-viec.md` mục 10.
  7. `.gitattributes` (chuẩn hóa xuống dòng LF cho mọi tệp văn bản trừ `*.cmd`, `*.bat`), `.gitignore` cho .NET và Node, `nuget.config` (nuget.org + GitHub Packages nội bộ, `packageSourceMapping`).
- **Phụ thuộc:** Tài liệu giai đoạn 1 được chủ dự án duyệt; CH-01 có kết luận.
- **Nghiệm thu riêng:** Một lớp vi phạm cố ý (đặt trong nhánh thử, không merge) làm build lỗi cho từng quy tắc `IDE0130`, `IDE0161`, `MA0048`, `CA1707`, `RCS1161` — ghi kết quả vào mô tả PR.
- **Mức model:** Tiêu chuẩn.

#### GD2-KHUNG-02 — Host và .NET Aspire cho môi trường dev

- **Mục tiêu:** Chạy được toàn bộ phụ thuộc hạ tầng dev bằng một lệnh.
- **Phạm vi:**
  1. Project `BaseAuth.AppHost` theo KTB-BFF-02: tài nguyên `postgres` (database `baseauth-db`), `redis` (image theo kết luận CH-25: Valkey nếu chủ dự án duyệt ADR-0007 QĐ 5, không dùng image Redis server ≥ 7.4), tài nguyên kho đối tượng (máy chủ S3 tham chiếu theo ADR-0013 QĐ 3, tên tài nguyên theo kết luận CH-24, phiên bản image ghim), `mailpit`, `clamav`, project `api`, project `bff`, dev server Angular (`src/frontend`); `bff` tham chiếu `api` và dev server; `api` tham chiếu `baseauth-db`, `redis`, kho đối tượng, `mailpit`, `clamav`. Mọi image thuộc bảng dịch vụ của ADR-0007 QĐ 5.
  2. Project `BaseAuth.ServiceDefaults` theo KTB-BFF-03: OpenTelemetry (trace, metric, log), health check `/health/live`, `/health/ready`, service discovery, resilience mặc định cho `HttpClient` bằng `Microsoft.Extensions.Http.Resilience`.
  3. Project `BaseAuth.Api` chỉ gồm ServiceDefaults (đăng ký module tường minh được thêm dần theo ADR-BE-07) và `BaseAuth.Bff` chỉ gồm ServiceDefaults.
  4. Tài liệu chạy dev trong `docs/` (một trang: yêu cầu Docker Desktop, lệnh chạy AppHost, URL dashboard Aspire, URL Mailpit, endpoint S3 của kho đối tượng dev và cách lấy thông tin đăng nhập dev từ dashboard Aspire).
- **Phụ thuộc:** `GD2-KHUNG-01`; ADR-0007, ADR-0013, ADR-0019 đã được duyệt; CH-24, CH-25 có kết luận.
- **Nghiệm thu riêng:** Unit test `DistributedApplicationTestingBuilder` liệt kê đúng tập tài nguyên và quan hệ tham chiếu (KTB-BFF-02); chạy AppHost trên Windows: mọi tài nguyên ở trạng thái "Running/Healthy" trên dashboard; `/health/ready` của `BaseAuth.Api` trả 200 khi PostgreSQL và máy chủ vai trò `redis` sẵn sàng, trả 503 khi dừng container PostgreSQL (ảnh chụp kết quả trong PR); test liệt kê image của mọi tài nguyên container và so với bảng dịch vụ ADR-0007 QĐ 5 (không có `minio/*`, không có image Redis server ≥ 7.4).
- **Mức model:** Tiêu chuẩn.

#### GD2-BB-01 — BuildingBlocks.Domain

- **Mục tiêu:** Các kiểu nền của tầng Domain mà mọi module kế thừa.
- **Phạm vi:**
  1. `BaseAuth.BuildingBlocks.Domain` theo KTB-BB-01: `Entity<TId>`, `AggregateRoot<TId>` (giữ danh sách domain event; tên thành viên theo kết luận mục 16 dòng 8 của `kien-truc-backend.md`), `ValueObject`, `DomainEvent`.
  2. `Result`, `Result<T>`, `Error` bất biến (KTB-LOI-01): mã lỗi theo DT-KHAC-01, loại lỗi quyết định mã HTTP theo KTB-LOI-03 (enum loại lỗi theo kết luận mục 16 dòng 3 của `kien-truc-backend.md`), danh sách lỗi theo trường.
  3. Giao diện đánh dấu cột kiểm toán chuẩn và xóa mềm (`ThoiDiemTao`, `TaoBoiId`, `ThoiDiemCapNhat`, `CapNhatBoiId`, `DaXoa`, `ThoiDiemXoa`, `XoaBoiId`, `ConcurrencyToken`).
  4. `BaseAuth.BuildingBlocks.Contracts` theo KTB-BB-01: lớp nền `IntegrationEvent` (Id, `ThoiDiemTao`, `CorrelationId`), `PagedResult<T>`, enum `LoaiChuThe`.
  5. Thời gian dùng `TimeProvider` của .NET (không tự tạo interface đồng hồ; KTB-AT-30 cấm `DateTime.UtcNow`…).
  6. Khung Id kiểu mạnh `<KhaiNiem>Id` (`readonly record struct`, `dat-ten.md` mục 6.2) với giá trị UUID v7 do ứng dụng sinh theo ADR-0021; value converter EF Core cho Id kiểu mạnh đặt ở `GD2-BB-03`.
- **Phụ thuộc:** `GD2-KHUNG-01`; bổ sung từ điển cho `kien-truc-backend.md` mục 16 dòng 3 và 8 đã được duyệt; ADR-0021 đã được duyệt.
- **Nghiệm thu riêng:** Hai project không có `PackageReference` nào (KTB-BB-01 cột "Gói được tham chiếu"); unit test `Result`/`Error`/`ValueObject` (so sánh bằng, bất biến).
- **Mức model:** Mạnh.

#### GD2-BB-02 — BuildingBlocks.Application và Contracts

- **Mục tiêu:** Khung CQRS/vertical slice và hợp đồng liên module.
- **Phạm vi:**
  1. `Mediator` (martinothamar) theo ADR-BE-03: project nguồn chỉ tham chiếu `Mediator.Abstractions`; chỉ host `BaseAuth.Api` tham chiếu `Mediator.SourceGenerator` (KTB-AT-24). Pipeline behavior ghi log và kiểm tra hợp lệ (FluentValidation) theo KTB-BB-01; tên lớp behavior theo kết luận mục 16 dòng 7 của `kien-truc-backend.md`.
  2. `IChuTheHienTai` (Id chủ thể, loại chủ thể, kiểm tra permission code) — chỉ khai báo abstraction; cài đặt từ claim ở `GD2-BB-05`.
  3. Interface handler integration event (KTB-OB-05), abstraction đưa integration event vào outbox (KTB-OB-01), ba port của KTB-GT-08 (tên theo kết luận mục 16 dòng 6), `IModule` (tên, schema), `CacheKey.Tao` (DT-KHAC-08).
  4. Kiểu tham số phân trang/sắp xếp/lọc dùng chung theo API-09, API-10 của `api.md`.
  5. Riok.Mapperly cấu hình dùng chung (cảnh báo thuộc tính không ánh xạ ở mức lỗi).
- **Phụ thuộc:** `GD2-BB-01`; bổ sung từ điển cho `kien-truc-backend.md` mục 16 dòng 6, 7 đã được duyệt.
- **Nghiệm thu riêng:** `BaseAuth.BuildingBlocks.Application` chỉ có các gói ở cột "Gói được tham chiếu" của KTB-BB-01; không kiểu nào phụ thuộc `ClaimsPrincipal`, `HttpContext`, `IHttpContextAccessor` (KTB-AT-29); unit test pipeline: request không hợp lệ không tới handler.
- **Mức model:** Mạnh.

#### GD2-BB-03 — BuildingBlocks.Infrastructure: lưu trữ, outbox, sự kiện

- **Mục tiêu:** Lớp lưu trữ PostgreSQL dùng chung, mỗi module một schema, giao tiếp liên module bằng integration event qua outbox.
- **Phạm vi:**
  1. Lớp nền `DbContext` cho module và phương thức mở rộng dùng chung (để `DinhDanhDbContext` kế thừa `IdentityUserContext` vẫn áp dụng được) theo KTB-DL-01, KTB-DL-02: schema riêng, `__ef_migrations_history` trong schema module, `UseSnakeCaseNamingConvention`, `ConcurrencyToken` → `xmin`, bộ lọc toàn cục `DaXoa == false`, converter enum → `text` kèm check constraint (DT-DB-09), `timestamptz` UTC.
  2. Interceptor `SaveChanges`: điền cột kiểm toán chuẩn từ `IChuTheHienTai` và `TimeProvider`; chuyển `Remove` của entity xóa mềm thành cập nhật; phát domain event đồng bộ tối đa 5 vòng (KTB-DE-02); ghi outbox trong cùng lần lưu.
  3. Thu thay đổi để tạo sự kiện nhật ký kiểm toán (giá trị cũ/mới theo thuộc tính, áp dụng `Masking` cho thuộc tính dữ liệu cá nhân, không ghi mật khẩu/token/secret) và đưa vào outbox trong **cùng giao dịch** với thay đổi nghiệp vụ.
  4. Outbox/Inbox tự viết theo ADR-BE-04 và KTB-OB-01 → KTB-OB-05: bảng outbox, inbox trong schema của từng module; dịch vụ phát nền dùng `FOR UPDATE SKIP LOCKED`, thử lại backoff lũy thừa có ngưỡng, `Options` `BuildingBlocks:Outbox:…`; lớp bọc handler integration event ghi inbox và thay đổi nghiệp vụ trong một giao dịch.
  5. Bảng idempotency trong schema của module sở hữu endpoint và kho lưu dùng cho filter của `GD2-BB-04` (API-13 bước 4; tên bảng theo kết luận mục 16 dòng 2 của `kien-truc-backend.md`).
  6. Áp dụng migration theo KTB-DL-05: tự áp dụng khi khởi động chỉ ở Development và test; staging/production dùng EF migration bundle cho mỗi `DbContext` (bundle sinh ở `release.yml`, gói `GD7-GOI-01`); tên migration theo `dat-ten.md` mục 6.3.
  7. Xuất danh sách mã lỗi, permission code, enum ra tệp `src/frontend/src/app/core/api/ma-loi-quyen-han-gia-tri.generated.json` ở bước build (DT-I18N-03).
- **Phụ thuộc:** `GD2-BB-02`; bổ sung từ điển cho `kien-truc-backend.md` mục 16 dòng 1, 2, 4 đã được duyệt; `csdl.md` đã được duyệt.
- **Nghiệm thu riêng:** Integration test (Testcontainers) với `DbContext` thử trong project test, đúng các dòng *Kiểm chứng* của KTB-DL-02, KTB-OB-01, KTB-OB-03, KTB-OB-04, KTB-DE-02: (a) thay đổi nghiệp vụ và bản ghi outbox cùng commit hoặc cùng rollback; (b) dừng tiến trình giữa chừng thì sự kiện vẫn được phát sau khi khởi động lại; (c) hai instance dịch vụ phát chạy song song: mỗi event được mỗi handler xử lý đúng một lần; (d) cùng một sự kiện giao hai lần chỉ được xử lý một lần (inbox); (e) handler thất bại 2 lần rồi thành công: số lần thử lại = 2; (f) xóa entity xóa mềm để lại bản ghi `da_xoa = true`; (g) `ASPNETCORE_ENVIRONMENT=Production` trên DB trống: host không tạo bảng nào.
- **Mức model:** Mạnh.

#### GD2-BB-04 — BuildingBlocks.Api: pipeline HTTP

- **Mục tiêu:** Mọi endpoint của mọi module có cùng hành vi HTTP.
- **Phạm vi:**
  1. Đăng ký module tường minh theo ADR-BE-07 và KTB-HOST-01: mỗi module có `<TenModule>ModuleExtensions` với `Add<TenModule>Module(this IHostApplicationBuilder)` và `Map<TenModule>Endpoints(this IEndpointRouteBuilder)`; `IEndpoint`; nhóm route `/api/v{version:apiVersion}`; `UseBuildingBlocks()` đúng thứ tự middleware KTB-HOST-02.
  2. Ánh xạ `Result` → HTTP (`ToHttpResult`) theo KTB-LOI-03 và bảng mã trạng thái của `api.md` mục 3; ProblemDetails RFC 9457 cho mọi lỗi: `type` = `urn:baseauth:loi:<MaLoi>`, `code`, `traceId`, `correlationId`, `errors`; `IExceptionHandler` toàn cục không lộ stack trace, tên kiểu exception, câu SQL.
  3. `CorrelationIdMiddleware`: đọc/sinh `X-Correlation-Id`, gắn vào log scope, `Activity`, nhật ký, outbox; trả lại trong response.
  4. Endpoint filter `Idempotency-Key` theo đúng đặc tả API-13 (định dạng UUID, phạm vi khóa theo chủ thể, dấu vân tay SHA-256, lưu trong PostgreSQL cùng giao dịch nghiệp vụ qua kho của `GD2-BB-03`, header phản hồi `Idempotency-Replayed` theo API-13 — vị trí khai báo tên header trong `HttpHeaderNames` theo kết luận CH-27, không lưu thân phản hồi chứa bí mật, giữ 24 giờ).
  5. Concurrency theo API-14, API-15: `ETag` mạnh từ `xmin`, kiểm tra `If-Match` trong câu lệnh `UPDATE`; mã HTTP theo kết luận CH-20.
  6. Asp.Versioning kiểu URL segment `/api/v{major}`; `Microsoft.AspNetCore.OpenApi` sinh `/openapi/v1.json` với `operationId` = tên slice, tag = tên module; OpenAPI và Scalar (`/scalar`) chỉ map ở Development (KTB-HOST-02, API-20).
  7. JSON: camelCase, enum dạng chuỗi, thời điểm ISO 8601 UTC có `Z` (DT-API-05, DT-API-08, API-11, API-19).
  8. Rate limiting built-in: chính sách mặc định theo địa chỉ IP (giá trị đã xử lý ở mục 11) và theo chủ thể; chính sách riêng có tên cho đăng nhập và quên mật khẩu (giá trị cấu hình qua Options); vượt giới hạn trả 429 dạng ProblemDetails.
  9. `SecurityHeadersMiddleware`: `Strict-Transport-Security` (qua `UseHsts` ngoài Development), `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer`, `X-Frame-Options: DENY`, `Content-Security-Policy` `default-src 'none'; frame-ancestors 'none'` cho API, `Cross-Origin-Opener-Policy`, `Cross-Origin-Resource-Policy`, `Permissions-Policy`.
  10. Lớp hằng `HttpHeaderNames`, `ClaimNames` (DT-API-06, DT-KHAC-10, API-16); giới hạn kích thước request theo API-18.
  11. Địa chỉ IP nguồn tin cậy theo KTB-HOST-02 bước 1 và BM-TQ-07: `UseForwardedHeaders` đứng đầu pipeline; danh sách proxy tin cậy (`KnownProxies`, `KnownNetworks`) và `ForwardLimit` cấu hình qua Options của Building Blocks, mặc định **rỗng** (không tin header chuyển tiếp nào cho tới khi cấu hình); ở môi trường triển khai, Api chỉ tin địa chỉ mạng của BFF (BFF là proxy duy nhất đứng trước Api đối với request của trình duyệt); xóa danh sách mặc định `KnownNetworks`/`KnownProxies` của ASP.NET Core (loopback) để cấu hình là nguồn duy nhất. Một thành phần dùng chung cung cấp địa chỉ IP đã xử lý cho rate limiting, nhật ký (an ninh, kiểm toán), `PhienDangNhap`, sự đồng ý xử lý dữ liệu, giới hạn địa chỉ mạng quản trị (`GD3-PHANQUYEN-05`); không thành phần nào đọc trực tiếp header `X-Forwarded-For`.
- **Phụ thuộc:** `GD2-BB-03`; CH-20, CH-27 có kết luận.
- **Nghiệm thu riêng:** Integration test cho từng mục 2 → 11 trên endpoint thử theo dòng *Kiểm chứng* của KTB-HOST-02, KTB-LOI-03, API-13, API-15, BM-TQ-07; `/scalar` và `/openapi/v1.json` trả 404 khi `ASPNETCORE_ENVIRONMENT=Production`; lỗi 500 có `X-Correlation-Id` và security header; mục 11: (a) request từ địa chỉ **không** thuộc danh sách proxy tin cậy kèm `X-Forwarded-For: 203.0.113.7` → địa chỉ IP ghi nhận là địa chỉ kết nối thật, không phải `203.0.113.7`; (b) request từ proxy tin cậy kèm `X-Forwarded-For` → địa chỉ ghi nhận là giá trị do proxy ghi; (c) qua proxy tin cậy, hai địa chỉ nguồn khác nhau có bộ đếm rate limit theo IP riêng (vượt giới hạn ở địa chỉ thứ nhất không làm địa chỉ thứ hai nhận 429); (d) cấu hình mặc định rỗng thì header `X-Forwarded-For` bị bỏ qua.
- **Mức model:** Mạnh.

#### GD2-BB-05 — BuildingBlocks an ninh lõi

- **Mục tiêu:** Khung phân quyền, phạm vi dữ liệu, mã hóa trường, che dữ liệu mà module dùng chung.
- **Phạm vi:**
  1. Cài đặt HTTP của `IChuTheHienTai` từ claim do BFF/OpenIddict phát hành (cài đặt nằm ở Infrastructure, Domain/Application chỉ thấy interface).
  2. `QuyenHanRequirement`, `QuyenHanPolicyProvider`: tên policy = permission code; quyền hạn của chủ thể lấy qua port "tra danh sách mã quyền hạn hiệu lực" (KTB-GT-08) mà module PhanQuyen cài đặt ở `GD3-PHANQUYEN-03` (giai đoạn này dùng cài đặt giả chỉ trong project test).
  3. Sử dụng port phạm vi dữ liệu (KTB-GT-08): handler nhận tập đơn vị được phép (hoặc "toàn hệ thống", hoặc "chỉ cá nhân") để lọc truy vấn; cài đặt thật ở `GD3-PHANQUYEN-03`.
  4. Ghi nhận từ chối truy cập (403) thành sự kiện an ninh `LoaiSuKien.TuChoiTruyCap` qua port "ghi một sự kiện an ninh" (KTB-GT-08); cài đặt thật ở `GD3-NHATKY-01`.
  5. `FieldEncryption`: value converter EF Core mã hóa trường bằng AES-GCM, khóa quản lý qua ASP.NET Core Data Protection (khóa lưu bảng `data_protection_keys`, bản thân khóa được bảo vệ bằng chứng thư/khóa cấu hình ngoài DB theo ADR); hỗ trợ xoay khóa (giải mã được dữ liệu mã hóa bằng khóa cũ).
  6. `Masking`: thuộc tính đánh dấu dữ liệu cá nhân và quy tắc che theo loại (email, số điện thoại, ngày sinh, họ tên); dùng chung cho DTO, log (Serilog destructuring), nhật ký kiểm toán.
  7. Cookie/claim dùng chung: `ClaimNames` gồm claim tùy biến `loai_chu_the`, `don_vi_id` (DT-KHAC-10).
- **Phụ thuộc:** `GD2-BB-04`; ADR quản lý và xoay vòng khóa đã được duyệt (`tien-do.md` mục 1.3).
- **Nghiệm thu riêng:** Unit test: mã hóa rồi giải mã sau khi xoay khóa; dữ liệu mã hóa trong DB không chứa bản rõ (integration test đọc trực tiếp cột); log Serilog của một DTO chứa email chỉ có giá trị đã che; endpoint thử có policy permission code trả 403 và tạo sự kiện an ninh khi thiếu quyền hạn.
- **Mức model:** Mạnh.

#### GD2-BB-06 — Quan sát, cache, tính năng

- **Mục tiêu:** Log, metric, trace, cache, feature flag và resilience dùng chung.
- **Phạm vi:**
  1. Serilog: log có cấu trúc JSON ra console (container), enrich mã tương quan, chủ thể (Id, không tên), môi trường; ghi log không chứa mật khẩu, token, API key, cookie, header `Authorization` (bộ lọc chặn theo tên thuộc tính).
  2. OpenTelemetry: `Meter`/`ActivitySource` theo DT-KHAC-09; exporter OTLP cấu hình qua `OpenTelemetry` section.
  3. HybridCache + Redis, `InstanceName` = `baseauth:`, khóa qua `CacheKey.Tao` (DT-KHAC-08), xóa theo tag.
  4. Microsoft.FeatureManagement đọc section `FeatureManagement`; lớp hằng `<TenModule>FeatureFlag`.
  5. Polly v8 qua `Microsoft.Extensions.Http.Resilience` cho mọi `HttpClient` gọi ra ngoài (SMTP không dùng HttpClient — xử lý ở `GD3-THONGBAO-01`).
- **Phụ thuộc:** `GD2-BB-04`.
- **Nghiệm thu riêng:** Integration test: log của một request có `CorrelationId` trùng header response; request gửi header `Authorization` không làm giá trị header xuất hiện trong log; `MeterListener` thấy instrument đúng tên.
- **Mức model:** Tiêu chuẩn.

#### GD2-KT-01 — Test kiến trúc và test từ điển backend

- **Mục tiêu:** Cài đặt mọi kiểm tra tự động backend của `dat-ten.md` mục 15 và từ điển mục 9.
- **Phạm vi:**
  1. `BaseAuth.ArchitectureTests/TuDienThuatNgu/TuDienThuatNguTests.cs`: bộ đọc từ điển (hai tệp), kiểm tra bản thân từ điển (mục 9.2), thuật toán kiểm tra định danh (mục 9.3), phạm vi quét backend (mục 9.4).
  2. Toàn bộ luật KTB-AT-01 → KTB-AT-35 của `kien-truc-backend.md` mục 14 bằng công cụ ở KTB-TEST-01 (ArchUnitNET, đọc `.slnx`/`.csproj` bằng `System.Xml.Linq`, reflection, Roslyn); `BannedSymbols.txt` cho KTB-AT-30 → 32; test quét chỉ thị chặn cảnh báo đối chiếu sổ ngoại lệ `00-nguyen-tac-lam-viec.md` mục 11 (NTLV-CAM-03).
  3. Test reflection cho DT-NET-01, 03, 04, 06, 07, 09, 10; DT-ANH-01, 02; DT-TRON-02 → 07; DT-QH-01 → 03; DT-KHAC-01 → 05, 07, 09, 10; DT-CHUYEN-07, 08.
  4. Test duyệt `IModel` của mọi `DbContext` (DT-DB-01 → 09) và test duyệt đường dẫn tệp được git theo dõi (DT-NEN-05).
  5. Một module thử chỉ tồn tại trong project test (không phân phối) để mọi test có dữ liệu chạy khi chưa có module thật; mỗi quy tắc có ít nhất một ca "vi phạm phải bị bắt" dùng kiểu thử.
- **Phụ thuộc:** `GD2-BB-02` (cần các lớp nền để test reflection); có thể chạy song song với `GD2-BB-03` → `GD2-BB-06`, nhưng phải "Xong" trước khi bất kỳ gói giai đoạn 3 nào sang "Review".
- **Nghiệm thu riêng:** Bảng trong mô tả PR liệt kê từng mã quy tắc của `dat-ten.md` mục 15 phần backend và từng mã KTB-AT-01 → KTB-AT-35 → tên test cài đặt; không quy tắc nào thiếu.
- **Mức model:** Mạnh (thuật toán từ điển phức tạp, sai sót làm hỏng cổng chất lượng của mọi gói sau).

#### GD2-KT-02 — Test đặt tên endpoint và OpenAPI

- **Mục tiêu:** Kiểm tra tự động DT-API-01 → 10, DT-QH-04, DT-KHAC-06, DT-KHAC-11 ở mức host.
- **Phạm vi:** Project `BaseAuth.Api.IntegrationTests` duyệt `EndpointDataSource` và `/openapi/v1.json` theo đúng mô tả "Kiểm chứng" của từng quy tắc; test đọc `appsettings*.json` (DT-KHAC-06); khung `BaseAuth.Bff.IntegrationTests` (test cookie DT-KHAC-11 được bật ở `GD4-BFF-01`).
- **Phụ thuộc:** `GD2-BB-04`, `GD2-KT-01`.
- **Nghiệm thu riêng:** Như `GD2-KT-01` bước nghiệm thu, cho phần quy tắc HTTP.
- **Mức model:** Tiêu chuẩn.

#### GD2-FE-01 — Bộ khung frontend

- **Mục tiêu:** Ứng dụng Angular 22 rỗng ở `src/frontend` đạt mọi quy tắc frontend.
- **Phạm vi:**
  1. Chuyển scaffold Angular 22.3 từ `client/` sang `src/frontend/`, đổi tên tệp theo bảng ở DT-NG-01; cấu hình `schematics` trong `angular.json` sinh tên có hậu tố.
  2. Zoneless (`provideZonelessChangeDetection`), standalone, cấu trúc `core/`, `shared/`, `layout/`, `features/`.
  3. Thư viện thành phần giao diện theo kết luận CH-21 (quyết định đã chốt là PrimeNG; ADR-0014 đề xuất Angular Material — chỉ thay khi chủ dự án duyệt ADR-0014), Tailwind CSS v4, `@angular/cdk`, `@ngrx/signals` (ADR-0015), `@jsverse/transloco` (ngôn ngữ mặc định `vi`, có `en`), `date-fns`.
  4. Lint: angular-eslint, `@typescript-eslint/naming-convention`, eslint-plugin-boundaries (luật: `features` không import lẫn nhau; `shared` không import `features`, `core` không import `features`/`layout`), Prettier.
  5. `scripts/kiem-tra-tu-dien.mjs` theo từ điển mục 9.5; `src/i18n.spec.ts` theo DT-I18N-01 → 04.
  6. Vitest + @testing-library/angular, MSW cho test; Playwright cài đặt sẵn thư mục `e2e/` (chưa có kịch bản).
  7. husky + lint-staged + commitlint (Conventional Commits) ở gốc repo.
  8. Script sinh `src/app/core/api/api.generated.ts` từ `/openapi/v1.json` bằng công cụ chọn ở ADR công cụ sinh mã client (giấy phép MIT/Apache/BSD; NTLV-GP-03 mục 1).
- **Phụ thuộc:** `GD2-KHUNG-01`; CH-21 có kết luận; ADR công cụ sinh mã client đã được duyệt (`tien-do.md` mục 1.3).
- **Nghiệm thu riêng:** CL-05 xanh; một import cố ý từ `features/a` sang `features/b` (nhánh thử) làm lint lỗi; một khóa i18n chỉ có ở `vi.json` làm `i18n.spec.ts` lỗi.
- **Mức model:** Tiêu chuẩn.

#### GD2-CI-01 — GitHub Actions

- **Mục tiêu:** Mọi PR chạy toàn bộ cổng chất lượng tự động.
- **Phạm vi:**
  1. `ci-backend.yml`: restore (khóa `packages.lock.json`), build Release, test (kèm Testcontainers trên runner Ubuntu), `dotnet format --verify-no-changes`, báo cáo độ phủ, kiểm tra giấy phép package NuGet.
  2. `ci-frontend.yml`: `npm ci`, build, lint, Prettier check, Vitest, `npm audit --audit-level=high`, kiểm tra giấy phép package npm.
  3. Job `actionlint`; script kiểm tra DT-TK-01 → 04.
  4. Cấu hình bảo vệ nhánh `main` (yêu cầu PR, yêu cầu job CI đạt, cấm force push) — ghi lệnh/thiết lập vào tài liệu vì thay đổi cài đặt repo do chủ dự án thực hiện.
  5. Dependabot cho NuGet, npm, GitHub Actions; action bên thứ ba ghim theo SHA commit.
  6. Quyền `GITHUB_TOKEN` mặc định `contents: read`; mỗi job chỉ cấp thêm quyền cần thiết.
- **Phụ thuộc:** `GD2-KHUNG-01`, `GD2-FE-01`.
- **Nghiệm thu riêng:** Một PR thử vi phạm từng nhóm (build, test, format, lint, từ điển, audit) cho thấy job tương ứng đỏ; PR sạch thì xanh.
- **Mức model:** Tiêu chuẩn.

#### GD2-TK-01 — Docker và compose

- **Mục tiêu:** Đóng gói `api`, `bff` thành image và mô tả triển khai một máy chủ Linux.
- **Phạm vi:**
  1. `deploy/api.dockerfile` và `deploy/bff.dockerfile` đa giai đoạn (build context = gốc repo) theo KTB-BFF-04: `bff.dockerfile` build frontend bằng Node 24 và chép kết quả vào `wwwroot` của Bff; image runtime ASP.NET Core 10 tối giản (chiseled), chạy user không phải root, hệ thống tệp chỉ đọc trừ thư mục tạm được khai báo, `HEALTHCHECK` gọi `/health/live`.
  2. `deploy/compose.yaml`, `deploy/compose.staging.yaml`, `deploy/compose.production.yaml` theo DT-TK-01, DT-TK-02, DT-TK-04: service `api`, `bff`, `postgres`, `redis`, `minio`, `clamav`; secret qua biến môi trường/tệp secret, không ghi cứng.
  3. Job CI build image và kiểm tra tên/tag; push lên GHCR chỉ ở workflow `release.yml` (dựng ở `GD7-GOI-01`).
  4. Script tạo tài khoản DB runtime và cấp quyền theo KTB-DL-06 (chỉ `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên bảng schema module, không DDL) và tài khoản DB riêng có quyền DDL cho migration bundle; script được bổ sung dần khi module thêm schema.
- **Phụ thuộc:** `GD2-KHUNG-02`, `GD2-FE-01`, `GD2-CI-01`.
- **Nghiệm thu riêng:** `docker compose -f deploy/compose.yaml -f deploy/compose.staging.yaml up` trên Linux (runner CI) khởi động được, `/health/ready` của `api` trả 200; `docker inspect` cho thấy `User` khác `root`/`0`; image `bff` chứa `wwwroot/index.html`.
- **Mức model:** Tiêu chuẩn.

### 3.3. Tiêu chí kết thúc giai đoạn 2

1. Mọi gói `GD2-*` "Xong".
2. Trên `main`: CI xanh; chạy AppHost dev trên Windows thành công; compose staging chạy trên Linux thành công.
3. Agent quản lý gửi báo cáo kết thúc giai đoạn cho chủ dự án: danh sách gói, quyết định phát sinh, câu hỏi mở còn lại.

---

## 4. Giai đoạn 3 — Module backend lõi

### 4.1. Mục tiêu giai đoạn

Hoàn thành 8 module hệ thống ở backend với đầy đủ use case dưới đây, theo Clean Architecture trong từng module, vertical slice trong tầng Application, mỗi module một schema, giao tiếp liên module chỉ qua `*.Contracts` và integration event qua outbox. Mỗi use case đạt DoD-UC (mục 1.5).

### 4.2. Thứ tự thực hiện

1. Song song ngay khi giai đoạn 2 xong: `GD3-CAUHINH-01`, `GD3-TACVUNEN-01`, `GD3-TOCHUC-01`, `GD3-NHATKY-01`.
2. Sau đó: `GD3-PHANQUYEN-01` → `GD3-PHANQUYEN-02` → `GD3-PHANQUYEN-03`; `GD3-THONGBAO-01`; `GD3-TEPTIN-01`; `GD3-CAUHINH-02`.
3. Sau `GD3-PHANQUYEN-03`: chuỗi `GD3-DINHDANH-*`, `GD3-TOCHUC-02`, `GD3-TOCHUC-03`, `GD3-PHANQUYEN-04`.
4. Cuối: `GD3-KHOITAO-01`, `GD3-NHATKY-02`, `GD3-THONGBAO-02`, `GD3-THONGBAO-03`, `GD3-TEPTIN-02`.

### 4.3. Module Cấu hình (`CauHinh`)

#### GD3-CAUHINH-01 — Tham số hệ thống

- **Mục tiêu:** Giá trị cấu hình nghiệp vụ thay đổi được lúc chạy, có kiểm tra kiểu, có nhật ký.
- **Phạm vi:**
  1. Module khai báo tham số trong mã bằng lớp `<TenModule>ThamSoHeThong` (DT-KHAC-02) kèm kiểu dữ liệu, giá trị mặc định, giới hạn hợp lệ; khi khởi động, tham số được đồng bộ vào `cau_hinh.tham_so_he_thong` (thêm tham số mới, không ghi đè giá trị đã cấu hình, đánh dấu tham số không còn khai báo).
  2. `LayDanhSachThamSoHeThong` — `GET /api/v1/cau-hinh/tham-so-he-thong` — `CauHinh.ThamSoHeThong.Xem`.
  3. `LayThamSoHeThong` — `GET /api/v1/cau-hinh/tham-so-he-thong/{id}` — `CauHinh.ThamSoHeThong.Xem`.
  4. `CapNhatThamSoHeThong` — `PUT /api/v1/cau-hinh/tham-so-he-thong/{id}` — `CauHinh.ThamSoHeThong.CapNhat`; kiểm tra giá trị theo `KieuDuLieu` và giới hạn khai báo; xóa cache. Sự kiện an ninh: `ThayDoiThamSoHeThong`.
  5. Contract đọc tham số cho module khác (đọc qua HybridCache, xóa cache khi cập nhật).
- **Permission code (đóng):** `CauHinh.ThamSoHeThong.Xem`, `CauHinh.ThamSoHeThong.CapNhat`.
- **Phụ thuộc:** Giai đoạn 2 "Xong".
- **Nghiệm thu riêng:** Integration test: cập nhật tham số thì module khác đọc giá trị mới ngay ở request kế tiếp (cache bị xóa); giá trị sai kiểu trả 400.
- **Mức model:** Tiêu chuẩn.

#### GD3-CAUHINH-02 — Danh mục và mục danh mục

- **Mục tiêu:** Danh sách giá trị dùng chung (ví dụ `LoaiDonVi`, `ChucVu`) quản trị được.
- **Phạm vi:**
  1. Danh mục khai báo trong mã/seed (mã có trong từ điển, DT-KHAC-03); seed `LoaiDonVi`, `ChucVu`.
  2. `LayDanhSachDanhMuc` — `GET /api/v1/cau-hinh/danh-muc` — `CauHinh.DanhMuc.Xem`.
  3. `LayDanhSachMucDanhMuc` — `GET /api/v1/cau-hinh/danh-muc/{danhMucId}/muc-danh-muc` — `CauHinh.MucDanhMuc.Xem`; lọc theo hiệu lực, cha.
  4. `LayMucDanhMuc` — `GET /api/v1/cau-hinh/muc-danh-muc/{id}` — `CauHinh.MucDanhMuc.Xem`.
  5. `TaoMucDanhMuc` — `POST /api/v1/cau-hinh/muc-danh-muc` — `CauHinh.MucDanhMuc.Tao`; mã duy nhất trong danh mục, regex DT-KHAC-03; cha phải cùng danh mục, không tạo chu trình.
  6. `CapNhatMucDanhMuc` — `PUT /api/v1/cau-hinh/muc-danh-muc/{id}` — `CauHinh.MucDanhMuc.CapNhat`; không đổi mã khi mục đang được tham chiếu (kiểm tra qua contract mà module dùng danh mục cài đặt).
  7. `XoaMucDanhMuc` — `DELETE /api/v1/cau-hinh/muc-danh-muc/{id}` — `CauHinh.MucDanhMuc.Xoa`; chặn khi còn mục con chưa xóa.
  8. `KhoiPhucMucDanhMuc` — `POST /api/v1/cau-hinh/muc-danh-muc/{id}/khoi-phuc` — `CauHinh.MucDanhMuc.KhoiPhuc`.
  9. `XuatMucDanhMuc` — `POST /api/v1/cau-hinh/muc-danh-muc/xuat` — `CauHinh.MucDanhMuc.Xuat`; tệp Xlsx bằng thư viện chọn ở ADR thư viện Xlsx (`tien-do.md` mục 1.3) (ClosedXML hoặc MiniExcel, NTLV-GP-03 mục 2).
  10. `NhapMucDanhMuc` — `POST /api/v1/cau-hinh/muc-danh-muc/nhap` — `CauHinh.MucDanhMuc.Nhap`; tệp Xlsx tối đa 5 MB và 10 000 dòng; kiểm tra toàn bộ trước, chỉ ghi khi không có dòng lỗi; trả danh sách lỗi theo số dòng.
  11. Contract cho module khác kiểm tra mã mục danh mục hợp lệ.
- **Permission code (đóng):** `CauHinh.DanhMuc.Xem`, `CauHinh.MucDanhMuc.Xem`, `CauHinh.MucDanhMuc.Tao`, `CauHinh.MucDanhMuc.CapNhat`, `CauHinh.MucDanhMuc.Xoa`, `CauHinh.MucDanhMuc.KhoiPhuc`, `CauHinh.MucDanhMuc.Xuat`, `CauHinh.MucDanhMuc.Nhap`.
- **Phụ thuộc:** `GD3-CAUHINH-01`.
- **Nghiệm thu riêng:** Test nhập: tệp có một dòng lỗi thì không dòng nào được ghi; tệp chứa công thức Excel (bắt đầu bằng `=`, `+`, `-`, `@`) khi xuất ra được thoát để chống CSV/formula injection.
- **Mức model:** Tiêu chuẩn.

### 4.4. Module Tác vụ nền (`TacVuNen`)

#### GD3-TACVUNEN-01 — Lập lịch, thực thi, lịch sử lần chạy

- **Mục tiêu:** Hạ tầng tác vụ nền mà mọi module dùng, có giám sát và chạy ngay.
- **Phạm vi:**
  1. Quartz.NET theo ADR-BE-08: job store ADO.NET trên PostgreSQL chế độ cluster, bảng Quartz tạo bằng `migrationBuilder.Sql` trong migration của module (KTB-DL-04), schema `tac_vu_nen`; chạy nhiều instance mà mỗi lần kích hoạt chỉ chạy một lần.
  2. Quy ước khai báo tác vụ theo KTB-TV-01: lớp `<Slice>Job` trong `M.Infrastructure/Jobs/` có hằng `MaTacVu` (DT-KHAC-05) và lịch chạy mặc định (cron), thân job chỉ gửi `<Slice>Command` qua `ISender`; lịch chạy ghi đè được qua Options `Modules:TacVuNen:...`.
  3. Mỗi lần chạy ghi một bản ghi `tac_vu_nen.lan_chay` qua listener Quartz (mã tác vụ, thời điểm bắt đầu/kết thúc, kết quả, lỗi đã che dữ liệu nhạy cảm, chủ thể kích hoạt); chủ thể của job theo KTB-TV-02: `LoaiChuThe.HeThong` khi chạy theo lịch, chủ thể đã gọi `ChayNgay` khi chạy ngay.
  4. `LayDanhSachTacVu` — `GET /api/v1/tac-vu-nen/tac-vu` — `TacVuNen.TacVu.Xem` (mã, lịch chạy, lần chạy gần nhất, lần chạy kế tiếp).
  5. `LayTacVu` — `GET /api/v1/tac-vu-nen/tac-vu/{ma}` — `TacVuNen.TacVu.Xem`.
  6. `ChayNgayTacVu` — `POST /api/v1/tac-vu-nen/tac-vu/{ma}/chay-ngay` — `TacVuNen.TacVu.ChayNgay`; từ chối khi tác vụ đang chạy.
  7. `LayDanhSachLanChay` — `GET /api/v1/tac-vu-nen/lan-chay` — `TacVuNen.LanChay.Xem`; lọc theo mã tác vụ, kết quả, `tuThoiDiem`/`denThoiDiem`.
  8. `LayLanChay` — `GET /api/v1/tac-vu-nen/lan-chay/{id}` — `TacVuNen.LanChay.Xem`.
- **Permission code (đóng):** `TacVuNen.TacVu.Xem`, `TacVuNen.TacVu.ChayNgay`, `TacVuNen.LanChay.Xem`.
- **Ngoài phạm vi:** Sửa lịch chạy qua giao diện; giao diện dashboard của thư viện lập lịch (không mở ra ngoài).
- **Phụ thuộc:** Giai đoạn 2 "Xong".
- **Nghiệm thu riêng:** Integration test hai instance cùng chạy: một lần kích hoạt chỉ tạo một bản ghi lần chạy; tác vụ ném exception thì lần chạy có kết quả `ThatBai` và lỗi không chứa chuỗi bí mật thử.
- **Mức model:** Tiêu chuẩn.

### 4.5. Module Tổ chức (`ToChuc`)

#### GD3-TOCHUC-01 — Đơn vị và cây đơn vị

- **Mục tiêu:** Cơ cấu tổ chức dạng cây làm gốc cho phạm vi dữ liệu.
- **Phạm vi:**
  1. Thực thể `DonVi` với `DonViChaId`, `LoaiDonVi` (mã mục danh mục), `DuongDanCay` (kiểu cột PostgreSQL theo ADR lưu cây đơn vị — `tien-do.md` mục 1.3); một gốc duy nhất được seed.
  2. `LayCayDonVi` — `GET /api/v1/to-chuc/cay-don-vi` — `ToChuc.DonVi.Xem`; chỉ trả nhánh trong phạm vi dữ liệu của chủ thể.
  3. `LayDanhSachDonVi` — `GET /api/v1/to-chuc/don-vi` — `ToChuc.DonVi.Xem`; lọc theo `donViChaId`, `loaiDonVi`, `q`.
  4. `LayDonVi` — `GET /api/v1/to-chuc/don-vi/{id}` — `ToChuc.DonVi.Xem`.
  5. `TaoDonVi` — `POST /api/v1/to-chuc/don-vi` — `ToChuc.DonVi.Tao`; mã duy nhất; đơn vị cha phải nằm trong phạm vi dữ liệu của chủ thể.
  6. `CapNhatDonVi` — `PUT /api/v1/to-chuc/don-vi/{id}` — `ToChuc.DonVi.CapNhat`; gồm chuyển đơn vị cha (cập nhật `DuongDanCay` của toàn bộ cấp dưới trong một giao dịch, chặn chu trình).
  7. `XoaDonVi` — `DELETE /api/v1/to-chuc/don-vi/{id}` — `ToChuc.DonVi.Xoa`; chặn khi còn đơn vị cấp dưới chưa xóa; không xóa được gốc. Phát `DonViDaXoaIntegrationEvent`. (Điều kiện chặn khi còn hồ sơ người dùng công tác tại đơn vị được thêm ở `GD3-TOCHUC-02`, vì `HoSoNguoiDung` ra đời ở gói đó.)
  8. `KhoiPhucDonVi` — `POST /api/v1/to-chuc/don-vi/{id}/khoi-phuc` — `ToChuc.DonVi.KhoiPhuc`; đơn vị cha phải chưa bị xóa.
  9. Contract cho module khác: lấy tập Id đơn vị cấp dưới của một đơn vị (có cache, xóa khi cây thay đổi); kiểm tra một đơn vị có thuộc cây con của đơn vị khác.
- **Permission code (đóng):** `ToChuc.DonVi.Xem`, `ToChuc.DonVi.Tao`, `ToChuc.DonVi.CapNhat`, `ToChuc.DonVi.Xoa`, `ToChuc.DonVi.KhoiPhuc`.
- **Phụ thuộc:** Giai đoạn 2 "Xong"; `GD3-CAUHINH-02` phải "Xong" trước khi gói này sang "Review" (kiểm tra mã `LoaiDonVi`).
- **Nghiệm thu riêng:** Test cây 5 cấp × 1 000 đơn vị: chuyển một nhánh 200 đơn vị cập nhật đúng `DuongDanCay`; truy vấn "đơn vị và cấp dưới" dùng chỉ mục (kiểm tra `EXPLAIN` không có quét tuần tự toàn bảng).
- **Mức model:** Tiêu chuẩn.

#### GD3-TOCHUC-02 — Hồ sơ người dùng

- **Mục tiêu:** Thông tin nhân thân và công tác của người dùng, có che và mã hóa dữ liệu cá nhân.
- **Phạm vi:**
  1. Thực thể `HoSoNguoiDung` (Id = `NguoiDungId`): `HoTen`, `ChucVu` (mã mục danh mục), `NgaySinh` (mã hóa trường), `DonViCongTacId`, `NgonNgu`.
  2. Tạo hồ sơ khi tạo người dùng — cơ chế phối hợp với `GD3-DINHDANH-01` theo kết luận của CH-02.
  3. `LayDanhSachHoSoNguoiDung` — `GET /api/v1/to-chuc/ho-so-nguoi-dung` — `ToChuc.HoSoNguoiDung.Xem`; lọc theo đơn vị (có/không gồm cấp dưới), `q`; áp dụng phạm vi dữ liệu; dữ liệu cá nhân trả dạng che.
  4. `LayHoSoNguoiDung` — `GET /api/v1/to-chuc/ho-so-nguoi-dung/{id}` — `ToChuc.HoSoNguoiDung.Xem`; dạng che.
  5. Xem đầy đủ dữ liệu cá nhân — `ToChuc.HoSoNguoiDung.XemDayDu`; Sự kiện an ninh: `XemDayDuDuLieuCaNhan` (ghi mỗi lần). Hình thức endpoint (endpoint riêng hay tham số trên endpoint xem) theo kết luận CH-03.
  6. `CapNhatHoSoNguoiDung` — `PUT /api/v1/to-chuc/ho-so-nguoi-dung/{id}` — `ToChuc.HoSoNguoiDung.CapNhat`; đổi đơn vị công tác chỉ sang đơn vị trong phạm vi dữ liệu của chủ thể; phát integration event khi đơn vị công tác thay đổi (PhanQuyen xóa cache quyền hạn).
  7. `LayHoSoNguoiDungCuaToi` — `GET /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung` — tự phục vụ; trả đầy đủ (dữ liệu của chính mình, không ghi sự kiện `XemDayDuDuLieuCaNhan`).
  8. `CapNhatHoSoNguoiDungCuaToi` — `PUT /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung` — tự phục vụ; chỉ được đổi `HoTen`, `NgaySinh`, `NgonNgu` (không đổi `DonViCongTacId`, `ChucVu`).
  9. Xử lý `TaiKhoanDaXoa...` từ DinhDanh: xóa mềm hồ sơ tương ứng (tên integration event theo `dat-ten.md` mục 6.3 khi viết mã); xử lý integration event khôi phục tài khoản (do `KhoiPhucTaiKhoan` của `GD3-DINHDANH-01` phát) bằng khôi phục hồ sơ tương ứng.
  10. Bổ sung vào `XoaDonVi` (`GD3-TOCHUC-01`) điều kiện chặn khi còn hồ sơ người dùng chưa xóa có `DonViCongTacId` là đơn vị này, kèm lỗi nghiệp vụ và test theo DoD-UC.
- **Permission code (đóng):** `ToChuc.HoSoNguoiDung.Xem`, `ToChuc.HoSoNguoiDung.XemDayDu`, `ToChuc.HoSoNguoiDung.CapNhat` (thêm `ToChuc.HoSoNguoiDung.Tao` chỉ khi CH-02 kết luận ToChuc tạo hồ sơ qua API).
- **Phụ thuộc:** `GD3-TOCHUC-01`, `GD3-PHANQUYEN-03`, `GD3-THONGBAO-01` (cho nghiệm thu riêng về ngôn ngữ thông điệp); CH-02, CH-03 đã có kết luận.
- **Nghiệm thu riêng:** Integration test đọc trực tiếp cột `ngay_sinh` trong DB không thấy bản rõ; response `Xem` không chứa ngày sinh đầy đủ; mỗi lần `XemDayDu` tạo đúng một sự kiện an ninh; ThongBao (cài đặt thật) dựng thông điệp theo `NgonNgu` đọc qua `IToChucApi`; `XoaDonVi` trên đơn vị còn hồ sơ người dùng trả lỗi nghiệp vụ.
- **Mức model:** Mạnh.

#### GD3-TOCHUC-03 — Mục đích xử lý và sự đồng ý xử lý dữ liệu cá nhân

- **Mục tiêu:** Đáp ứng yêu cầu ghi nhận sự đồng ý theo Luật Bảo vệ dữ liệu cá nhân 2025 và Nghị định 13/2023/NĐ-CP ở mức ứng dụng.
- **Phạm vi:**
  1. `MucDichXuLy` có mã, nội dung, `PhienBan`; cập nhật nội dung tạo phiên bản mới, phiên bản cũ giữ nguyên để tra lại.
  2. `LayDanhSachMucDichXuLy` — `GET /api/v1/to-chuc/muc-dich-xu-ly` — `ToChuc.MucDichXuLy.Xem`.
  3. `LayMucDichXuLy` — `GET /api/v1/to-chuc/muc-dich-xu-ly/{id}` — `ToChuc.MucDichXuLy.Xem`.
  4. `TaoMucDichXuLy` — `POST /api/v1/to-chuc/muc-dich-xu-ly` — `ToChuc.MucDichXuLy.Tao`.
  5. `CapNhatMucDichXuLy` — `PUT /api/v1/to-chuc/muc-dich-xu-ly/{id}` — `ToChuc.MucDichXuLy.CapNhat`; tăng `PhienBan`; người dùng đã đồng ý phiên bản cũ được yêu cầu đồng ý lại ở lần đăng nhập kế tiếp (cờ trả trong thông tin `cua-toi`).
  6. `LayDanhSachDongYXuLyDuLieu` — `GET /api/v1/to-chuc/dong-y-xu-ly-du-lieu` — `ToChuc.DongYXuLyDuLieu.Xem`; lọc theo người dùng, mục đích, đã rút lại hay chưa; áp dụng phạm vi dữ liệu theo đơn vị công tác.
  7. `LayDanhSachDongYXuLyDuLieuCuaToi` — `GET /api/v1/to-chuc/cua-toi/dong-y-xu-ly-du-lieu` — tự phục vụ; kèm danh sách mục đích đang chờ đồng ý.
  8. `TaoDongYXuLyDuLieuCuaToi` — `POST /api/v1/to-chuc/cua-toi/dong-y-xu-ly-du-lieu` — tự phục vụ; ghi mục đích, phiên bản, `ThoiDiemDongY`, địa chỉ IP.
  9. `RutLaiDongYXuLyDuLieuCuaToi` — `POST /api/v1/to-chuc/cua-toi/dong-y-xu-ly-du-lieu/{id}/rut-lai` — tự phục vụ; ghi `ThoiDiemRutLai`; phát integration event để module xử lý dữ liệu theo mục đích đó ngừng xử lý.
- **Permission code (đóng):** `ToChuc.MucDichXuLy.Xem`, `ToChuc.MucDichXuLy.Tao`, `ToChuc.MucDichXuLy.CapNhat`, `ToChuc.DongYXuLyDuLieu.Xem`.
- **Ngoài phạm vi:** Quy trình yêu cầu của chủ thể dữ liệu (xem, sửa, xóa, hạn chế xử lý dữ liệu theo yêu cầu) — chờ CH-04.
- **Phụ thuộc:** `GD3-TOCHUC-02`.
- **Nghiệm thu riêng:** Bản ghi đồng ý không sửa được nội dung sau khi tạo (chỉ thêm `ThoiDiemRutLai`); rút lại hai lần trả lỗi nghiệp vụ.
- **Mức model:** Mạnh.

### 4.6. Module Nhật ký (`NhatKy`)

#### GD3-NHATKY-01 — Ghi nhật ký kiểm toán và nhật ký an ninh chống sửa đổi

- **Mục tiêu:** Mọi thao tác thay đổi và sự kiện an ninh được ghi đầy đủ, không sửa/xóa được mà không bị phát hiện.
- **Phạm vi:**
  1. Bảng `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh` chỉ cho phép `INSERT`: trigger chặn `UPDATE`/`DELETE`/`TRUNCATE` (tạo bằng `migrationBuilder.Sql` trong migration của NhatKy, KTB-DL-04); tài khoản DB runtime chỉ có `SELECT`, `INSERT` trên hai bảng (script cấp quyền trong `deploy/` theo KTB-DL-06 và tài liệu triển khai).
  2. `SoThuTu` tăng liên tục không khoảng trống trong từng bảng; `BanGhiTruocHash` = SHA-256 của nội dung chuẩn hóa bản ghi trước; `Hash` của bản ghi hiện tại; ghi tuần tự để chuỗi không rẽ nhánh khi nhiều instance (khóa ở mức DB).
  3. Nhận sự kiện kiểm toán và sự kiện an ninh từ outbox của mọi module (Inbox chống trùng); mỗi bản ghi gồm chủ thể (Id, loại), địa chỉ IP, user agent, mã tương quan, thời điểm UTC, kết quả.
  4. Danh sách `LoaiSuKien` và `MucDo` đúng từ điển mục 3.5; ánh xạ mức độ mặc định cho từng loại (ví dụ `KiemTraToanVenThatBai`, `TepCoMalware` là `NghiemTrong`; `TamKhoaTaiKhoan`, `TuChoiTruyCap` là `CanhBao`).
  5. Sự kiện mức `NghiemTrong` phát integration event để ThongBao gửi cảnh báo cho chủ thể giữ vai trò `QuanTriAnNinh` (mẫu thông báo do `GD3-THONGBAO-01` seed).
  6. Cài đặt port "ghi một sự kiện an ninh" của KTB-GT-08 (dùng cho sự kiện không gắn giao dịch nghiệp vụ, ví dụ `TuChoiTruyCap`); sự kiện gắn giao dịch nghiệp vụ đi qua outbox của module phát — module khác không ghi trực tiếp vào schema `nhat_ky` (KTB-GT-02).
- **Phụ thuộc:** Giai đoạn 2 "Xong"; tài liệu quy tắc nhật ký (giai đoạn 1) đã được duyệt.
- **Nghiệm thu riêng:** Integration test: `UPDATE`/`DELETE` trực tiếp bằng role ứng dụng bị từ chối; 1 000 sự kiện gửi đồng thời từ 4 luồng tạo chuỗi `SoThuTu` liên tục và chuỗi băm hợp lệ; sự kiện bị giao lại không tạo bản ghi trùng.
- **Mức model:** Mạnh.

#### GD3-NHATKY-02 — Tra cứu, xuất, kiểm tra toàn vẹn

- **Mục tiêu:** Kiểm toán viên tra cứu, xuất và kiểm tra toàn vẹn nhật ký.
- **Phạm vi:**
  1. `LayDanhSachNhatKyKiemToan` — `GET /api/v1/nhat-ky/nhat-ky-kiem-toan` — `NhatKy.NhatKyKiemToan.Xem`; lọc theo chủ thể, loại đối tượng, đối tượng, hành động, kết quả, mã tương quan, `tuThoiDiem`/`denThoiDiem` (bắt buộc khoảng thời gian tối đa 93 ngày mỗi truy vấn).
  2. `LayNhatKyKiemToan` — `GET /api/v1/nhat-ky/nhat-ky-kiem-toan/{id}` — `NhatKy.NhatKyKiemToan.Xem`.
  3. `XuatNhatKyKiemToan` — `POST /api/v1/nhat-ky/nhat-ky-kiem-toan/xuat` — `NhatKy.NhatKyKiemToan.Xuat`; Csv hoặc Xlsx theo cùng bộ lọc; chạy nền khi vượt 10 000 bản ghi, kết quả lưu qua TepTin và thông báo trong ứng dụng khi xong. Sự kiện an ninh: `XuatNhatKy`.
  4. `KiemTraToanVenNhatKyKiemToan` — `POST /api/v1/nhat-ky/nhat-ky-kiem-toan/kiem-tra-toan-ven` — `NhatKy.NhatKyKiemToan.KiemTraToanVen`; kiểm tra số thứ tự liên tục và chuỗi băm trên khoảng chỉ định; kết quả trả về số bản ghi đã kiểm, vị trí lỗi đầu tiên. Thất bại → Sự kiện an ninh: `KiemTraToanVenThatBai`.
  5. Bốn use case tương ứng cho nhật ký an ninh: `LayDanhSachNhatKyAnNinh` (`GET /api/v1/nhat-ky/nhat-ky-an-ninh`, lọc thêm theo `loaiSuKien`, `mucDo`), `LayNhatKyAnNinh`, `XuatNhatKyAnNinh`, `KiemTraToanVenNhatKyAnNinh` với permission code `NhatKy.NhatKyAnNinh.Xem`, `NhatKy.NhatKyAnNinh.Xuat`, `NhatKy.NhatKyAnNinh.KiemTraToanVen`.
  6. Tác vụ `KiemTraToanVenNhatKyJob` (mã `NhatKy.KiemTraToanVenNhatKy`) chạy hằng ngày, kiểm tra phần nhật ký phát sinh kể từ lần kiểm tra đạt gần nhất của cả hai bảng.
  7. Tham số hệ thống `NhatKy.NhatKyKiemToan.SoNgayGiuLai` và `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (giá trị mặc định do ma trận cấp độ 3 quy định; không nhỏ hơn giá trị tối thiểu trong ma trận đó).
- **Permission code (đóng):** `NhatKy.NhatKyKiemToan.Xem`, `NhatKy.NhatKyKiemToan.Xuat`, `NhatKy.NhatKyKiemToan.KiemTraToanVen`, `NhatKy.NhatKyAnNinh.Xem`, `NhatKy.NhatKyAnNinh.Xuat`, `NhatKy.NhatKyAnNinh.KiemTraToanVen`.
- **Ngoài phạm vi:** Chuyển nhật ký quá hạn sang lưu trữ ngoài — chờ CH-05.
- **Phụ thuộc:** `GD3-NHATKY-01`, `GD3-TACVUNEN-01`, `GD3-TEPTIN-01`, `GD3-CAUHINH-01`.
- **Nghiệm thu riêng:** Integration test: sửa một bản ghi bằng superuser DB (bỏ qua trigger) thì `KiemTraToanVen` báo đúng vị trí; xóa một bản ghi thì báo khoảng trống `SoThuTu`; tệp Csv xuất ra thoát ký tự đầu `=`, `+`, `-`, `@`.
- **Mức model:** Mạnh.

### 4.7. Module Thông báo (`ThongBao`)

#### GD3-THONGBAO-01 — Mẫu thông báo, gửi email và SMS

- **Mục tiêu:** Module khác yêu cầu gửi thông điệp theo mẫu; ThongBao gửi tin cậy với thử lại.
- **Phạm vi:**
  1. Mẫu thông báo khai báo mã trong lớp `<TenModule>MauThongBao` (DT-KHAC-04) với tập `BienThayThe` hợp lệ; seed nội dung `vi` và `en` cho kênh `Email`, `Sms`, `TrongUngDung` của các mẫu: `DinhDanh.DatLaiMatKhau`, `DinhDanh.TaiKhoanDaBiKhoa`, `DinhDanh.XacNhanEmail`, `NhatKy.KiemTraToanVenThatBai`, `TepTin.TepCoMalware`.
  2. Handler integration event của ThongBao nhận sự việc đã xảy ra ở module khác (KTB-GT-06, ví dụ tài khoản bị khóa, tệp có malware) → dựng `ThongDiep` theo mẫu tương ứng, ngôn ngữ của người nhận (`HoSoNguoiDung.NgonNgu`, đọc qua `IToChucApi`), địa chỉ nhận đọc từ `TaiKhoan` qua `IDinhDanhApi` (không lưu bản sao, chỉ ghi `DiaChiNhan` lịch sử — KTB-GT-03). Cơ chế cho thông điệp chứa liên kết bí mật (đặt lại mật khẩu, xác nhận email) theo kết luận CH-22.
  3. Kênh `Email`: SMTP qua MailKit (giấy phép MIT), Mailpit ở dev; nội dung HTML được mã hóa giá trị biến thay thế (chống chèn HTML); có phần văn bản thuần.
  4. Kênh `Sms`: interface `ISmsSender`, cài đặt dev ghi vào log (che số điện thoại); chỉ gửi tới số đã xác nhận.
  5. Thử lại: tối đa `ThongBao.ThongDiep.SoLanThuLaiToiDa` lần với giãn cách tăng dần; vượt ngưỡng thì `TrangThaiGui.ThatBai`; tác vụ `GuiThongDiepChuaGuiJob` (mã `ThongBao.GuiThongDiepChuaGui`) quét thông điệp `ChuaGui` quá hạn.
  6. `LayDanhSachMauThongBao` — `GET /api/v1/thong-bao/mau-thong-bao` — `ThongBao.MauThongBao.Xem`.
  7. `LayMauThongBao` — `GET /api/v1/thong-bao/mau-thong-bao/{id}` — `ThongBao.MauThongBao.Xem`.
  8. `CapNhatMauThongBao` — `PUT /api/v1/thong-bao/mau-thong-bao/{id}` — `ThongBao.MauThongBao.CapNhat`; chỉ sửa tiêu đề, nội dung; từ chối biến thay thế không thuộc tập khai báo.
  9. `KichHoatMauThongBao` — `POST /api/v1/thong-bao/mau-thong-bao/{id}/kich-hoat` — `ThongBao.MauThongBao.KichHoat`.
  10. `HuyKichHoatMauThongBao` — `POST /api/v1/thong-bao/mau-thong-bao/{id}/huy-kich-hoat` — `ThongBao.MauThongBao.HuyKichHoat`; mẫu bắt buộc cho an ninh (`DinhDanh.DatLaiMatKhau`, `DinhDanh.XacNhanEmail`) không được hủy kích hoạt.
- **Permission code (đóng):** `ThongBao.MauThongBao.Xem`, `ThongBao.MauThongBao.CapNhat`, `ThongBao.MauThongBao.KichHoat`, `ThongBao.MauThongBao.HuyKichHoat`.
- **Phụ thuộc:** Giai đoạn 2 "Xong", `GD3-TACVUNEN-01`, `GD3-CAUHINH-01`; CH-22 có kết luận. `IDinhDanhApi` và `IToChucApi` chưa có cài đặt thật khi gói này làm: test của gói dùng cài đặt giả chỉ trong project test; test tích hợp với cài đặt thật thuộc nghiệm thu riêng của `GD3-DINHDANH-01` (địa chỉ nhận) và `GD3-TOCHUC-02` (ngôn ngữ) — tránh phụ thuộc vòng vì `GD3-DINHDANH-01` phụ thuộc gói này.
- **Nghiệm thu riêng:** Integration test với container Mailpit: email nhận được có biến thay thế đã thay, giá trị chứa `<script>` bị mã hóa; SMTP lỗi thì thông điệp được thử lại đúng số lần rồi `ThatBai`.
- **Mức model:** Tiêu chuẩn.

#### GD3-THONGBAO-02 — Thông điệp trong ứng dụng qua SignalR

- **Mục tiêu:** Người dùng nhận thông điệp tức thời trong giao diện và xem lại.
- **Phạm vi:**
  1. `ThongBaoHub` tại `/hubs/thong-bao`, `IThongBaoClient.NhanThongDiep`; chỉ chủ thể loại `NguoiDung` đã xác thực kết nối được; mỗi kết nối chỉ nhận thông điệp của chính người dùng; dùng Redis backplane khi nhiều instance.
  2. `LayDanhSachThongDiepCuaToi` — `GET /api/v1/thong-bao/cua-toi/thong-diep` — tự phục vụ; lọc `daDoc`.
  3. `DanhDauDaDocThongDiepCuaToi` — `POST /api/v1/thong-bao/cua-toi/thong-diep/{id}/danh-dau-da-doc` — tự phục vụ.
- **Phụ thuộc:** `GD3-THONGBAO-01`.
- **Nghiệm thu riêng:** Integration test SignalR: người dùng B không nhận thông điệp của A; kết nối không có xác thực bị từ chối.
- **Mức model:** Tiêu chuẩn.

#### GD3-THONGBAO-03 — Quản trị thông điệp

- **Mục tiêu:** Quản trị viên theo dõi trạng thái gửi và gửi lại thông điệp thất bại.
- **Phạm vi:**
  1. `LayDanhSachThongDiep` — `GET /api/v1/thong-bao/thong-diep` — `ThongBao.ThongDiep.Xem`; lọc kênh, trạng thái gửi, người nhận, `tuThoiDiem`/`denThoiDiem`; `DiaChiNhan` dạng che.
  2. `LayThongDiep` — `GET /api/v1/thong-bao/thong-diep/{id}` — `ThongBao.ThongDiep.Xem`; nội dung của mẫu `DinhDanh.DatLaiMatKhau`, `DinhDanh.XacNhanEmail` không hiển thị (chứa liên kết bí mật).
  3. `GuiLaiThongDiep` — `POST /api/v1/thong-bao/thong-diep/{id}/gui-lai` — `ThongBao.ThongDiep.GuiLai`; chỉ với `TrangThaiGui.ThatBai`; không cho gửi lại thông điệp chứa liên kết bí mật đã hết hạn.
- **Permission code (đóng):** `ThongBao.ThongDiep.Xem`, `ThongBao.ThongDiep.GuiLai`.
- **Phụ thuộc:** `GD3-THONGBAO-01`.
- **Mức model:** Tiêu chuẩn.

### 4.8. Module Tệp tin (`TepTin`)

#### GD3-TEPTIN-01 — Tải lên, quét malware, cách ly, tải xuống

- **Mục tiêu:** Lưu tệp an toàn trên MinIO/S3 với quét ClamAV bắt buộc trước khi cho tải xuống.
- **Phạm vi:**
  1. `TaiLenTep` — `POST /api/v1/tep-tin/tep/tai-len` — `TepTin.Tep.TaiLen`; multipart, giới hạn `TepTin.Tep.KichThuocToiDaByte`; xác minh `ContentType` bằng chữ ký nội dung (magic bytes), so với danh sách loại cho phép trong `TepOptions`; làm sạch `TenGoc`; `ObjectKey` do hệ thống sinh; tính `Hash` SHA-256; tệp mới có `TrangThaiQuet.ChuaQuet` và là tệp tạm cho tới khi gắn đối tượng sở hữu.
  2. Quét bất đồng bộ bằng ClamAV (giao thức clamd qua TCP); kết quả `AnToan`, `CoMalware`, `LoiQuet`. `CoMalware` → `CachLy`: chuyển sang bucket cách ly, Sự kiện an ninh: `TepCoMalware`, thông báo cho quản trị an ninh. `LoiQuet` → thử quét lại theo lịch, không cho tải xuống.
  3. `TaiXuongTep` — `GET /api/v1/tep-tin/tep/{id}/tai-xuong` — `TepTin.Tep.TaiXuong`; chỉ tệp `AnToan`; header `Content-Disposition: attachment` với tên đã mã hóa RFC 6266, `X-Content-Type-Options: nosniff`; kiểm tra quyền truy cập đối tượng sở hữu theo cơ chế của CH-06.
  4. `LayDanhSachTep` — `GET /api/v1/tep-tin/tep` — `TepTin.Tep.Xem`; lọc theo loại đối tượng, đối tượng, trạng thái quét.
  5. `LayTep` — `GET /api/v1/tep-tin/tep/{id}` — `TepTin.Tep.Xem`.
  6. `XoaTep` — `DELETE /api/v1/tep-tin/tep/{id}` — `TepTin.Tep.Xoa`; xóa mềm siêu dữ liệu, đối tượng trong kho bị xóa bởi tác vụ dọn dẹp sau thời hạn giữ lại.
  7. Contract cho module khác: gắn tệp tạm vào đối tượng sở hữu (`LoaiDoiTuong`, `DoiTuongId`) trong cùng luồng xử lý command của module đó.
- **Permission code (đóng):** `TepTin.Tep.TaiLen`, `TepTin.Tep.TaiXuong`, `TepTin.Tep.Xem`, `TepTin.Tep.Xoa`.
- **Phụ thuộc:** Giai đoạn 2 "Xong", `GD3-CAUHINH-01`, `GD3-NHATKY-01`; CH-06 có kết luận.
- **Nghiệm thu riêng:** Integration test với container ClamAV và MinIO: tệp EICAR bị cách ly và tải xuống trả 404; tệp `.exe` đổi đuôi `.pdf` bị từ chối; tệp vượt kích thước bị từ chối trước khi ghi toàn bộ vào bộ nhớ (đọc dạng stream); tên tệp `../../a.txt` được làm sạch.
- **Mức model:** Mạnh.

#### GD3-TEPTIN-02 — Dọn dẹp tệp tạm và tệp đã xóa

- **Mục tiêu:** Không để tệp mồ côi chiếm dung lượng.
- **Phạm vi:**
  1. Tác vụ `DonDepTepTamJob` (mã `TepTin.DonDepTepTam`): xóa tệp tạm quá `TepTin.TepTam.ThoiGianGiuLaiGio` (siêu dữ liệu và đối tượng trong kho).
  2. Tác vụ `DonDepTepDaXoaJob` (mã `TepTin.DonDepTepDaXoa`): xóa đối tượng trong kho của tệp đã xóa mềm quá thời hạn giữ lại cấu hình trong `TepOptions`.
- **Phụ thuộc:** `GD3-TEPTIN-01`, `GD3-TACVUNEN-01`.
- **Mức model:** Tiêu chuẩn.

### 4.9. Module Phân quyền (`PhanQuyen`)

#### GD3-PHANQUYEN-01 — Quyền hạn, nhóm quyền hạn, vai trò hệ thống

- **Mục tiêu:** Danh mục quyền hạn đồng bộ từ mã; ba vai trò quản trị tách biệt.
- **Phạm vi:**
  1. `DongBo` khi khởi động: đọc mọi lớp `<TenModule>QuyenHan` trong `*.Contracts`, đồng bộ vào `phan_quyen.quyen_han`, `phan_quyen.nhom_quyen_han` (thêm mới, cập nhật tên hiển thị, đánh dấu quyền hạn không còn trong mã và gỡ khỏi vai trò kèm sự kiện an ninh `ThayDoiVaiTro`).
  2. Seed ba vai trò hệ thống `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien` với `LaVaiTroHeThong = true`, `YeuCauMfa = true` và tập quyền hạn đúng theo ma trận phân tách vai trò (tài liệu giai đoạn 1); quy tắc tách nhiệm vụ mặc định: `KiemToanVien` xung đột với `QuanTriHeThong` và `QuanTriAnNinh`.
  3. `LayDanhSachQuyenHan` — `GET /api/v1/phan-quyen/quyen-han` — `PhanQuyen.QuyenHan.Xem`; nhóm theo nhóm quyền hạn, kèm tên hiển thị theo khóa i18n `quyenHan.*`.
- **Permission code (đóng):** `PhanQuyen.QuyenHan.Xem`.
- **Phụ thuộc:** Giai đoạn 2 "Xong".
- **Nghiệm thu riêng:** Test seed: tập quyền hạn của ba vai trò hệ thống trùng khớp ma trận phân tách vai trò (so sánh với danh sách trong test, test đỏ khi lệch); chạy đồng bộ hai lần không đổi dữ liệu.
- **Mức model:** Mạnh.

#### GD3-PHANQUYEN-02 — Vai trò và quyền hạn của vai trò

- **Mục tiêu:** Quản trị viên tạo vai trò tùy biến và gán quyền hạn.
- **Phạm vi:**
  1. `LayDanhSachVaiTro` — `GET /api/v1/phan-quyen/vai-tro` — `PhanQuyen.VaiTro.Xem`.
  2. `LayVaiTro` — `GET /api/v1/phan-quyen/vai-tro/{id}` — `PhanQuyen.VaiTro.Xem`.
  3. `TaoVaiTro` — `POST /api/v1/phan-quyen/vai-tro` — `PhanQuyen.VaiTro.Tao`; mã theo DT-QH-03, duy nhất. Sự kiện an ninh: `ThayDoiVaiTro`.
  4. `CapNhatVaiTro` — `PUT /api/v1/phan-quyen/vai-tro/{id}` — `PhanQuyen.VaiTro.CapNhat`; vai trò hệ thống không đổi mã, không tắt `YeuCauMfa`. Sự kiện an ninh: `ThayDoiVaiTro`.
  5. `XoaVaiTro` — `DELETE /api/v1/phan-quyen/vai-tro/{id}` — `PhanQuyen.VaiTro.Xoa`; không xóa vai trò hệ thống; chặn khi còn phân công vai trò đang hiệu lực. Sự kiện an ninh: `ThayDoiVaiTro`.
  6. `KhoiPhucVaiTro` — `POST /api/v1/phan-quyen/vai-tro/{id}/khoi-phuc` — `PhanQuyen.VaiTro.KhoiPhuc`. Sự kiện an ninh: `ThayDoiVaiTro`.
  7. `LayDanhSachVaiTroQuyenHan` — `GET /api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han` — `PhanQuyen.VaiTro.Xem`.
  8. `GanVaiTroQuyenHan` — `POST /api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han` — `PhanQuyen.VaiTroQuyenHan.Gan`; không gán cho vai trò hệ thống quyền hạn ngoài ma trận; chặn khi tạo vi phạm tách nhiệm vụ với phân công hiện có. Sự kiện an ninh: `ThayDoiVaiTro`.
  9. `HuyGanVaiTroQuyenHan` — `DELETE /api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}` — `PhanQuyen.VaiTroQuyenHan.HuyGan`. Sự kiện an ninh: `ThayDoiVaiTro`.
  10. Mọi thay đổi xóa cache quyền hạn của các chủ thể liên quan (theo tag).
- **Permission code (đóng):** `PhanQuyen.VaiTro.Xem`, `PhanQuyen.VaiTro.Tao`, `PhanQuyen.VaiTro.CapNhat`, `PhanQuyen.VaiTro.Xoa`, `PhanQuyen.VaiTro.KhoiPhuc`, `PhanQuyen.VaiTroQuyenHan.Gan`, `PhanQuyen.VaiTroQuyenHan.HuyGan`.
- **Phụ thuộc:** `GD3-PHANQUYEN-01`.
- **Mức model:** Mạnh.

#### GD3-PHANQUYEN-03 — Phân công vai trò, phạm vi dữ liệu, tách nhiệm vụ, đánh giá quyền

- **Mục tiêu:** Cài đặt thật cho khung phân quyền của `GD2-BB-05`.
- **Phạm vi:**
  1. `LayDanhSachPhanCongVaiTro` — `GET /api/v1/phan-quyen/phan-cong-vai-tro` — `PhanQuyen.PhanCongVaiTro.Xem`; lọc theo chủ thể, loại chủ thể, vai trò, đơn vị áp dụng, còn hiệu lực.
  2. `LayPhanCongVaiTro` — `GET /api/v1/phan-quyen/phan-cong-vai-tro/{id}` — `PhanQuyen.PhanCongVaiTro.Xem`.
  3. `TaoPhanCongVaiTro` — `POST /api/v1/phan-quyen/phan-cong-vai-tro` — `PhanQuyen.PhanCongVaiTro.Tao`; `LoaiChuThe` chỉ `NguoiDung` hoặc `TaiKhoanDichVu`; `DonViApDungId` bắt buộc với `DonVi`/`DonViVaCapDuoi`, rỗng với `CaNhan`/`ToanHeThong`; không trùng khoảng hiệu lực cho cùng chủ thể + vai trò + đơn vị (ràng buộc exclusion trong DB); chặn vi phạm tách nhiệm vụ (`PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu`); chủ thể thực hiện chỉ được phân công trong phạm vi dữ liệu của mình và không tự phân công cho chính mình. Sự kiện an ninh: `ThayDoiPhanCongVaiTro`.
  4. `CapNhatPhanCongVaiTro` — `PUT /api/v1/phan-quyen/phan-cong-vai-tro/{id}` — `PhanQuyen.PhanCongVaiTro.CapNhat`; cùng ràng buộc như tạo. Sự kiện an ninh: `ThayDoiPhanCongVaiTro`.
  5. `XoaPhanCongVaiTro` — `DELETE /api/v1/phan-quyen/phan-cong-vai-tro/{id}` — `PhanQuyen.PhanCongVaiTro.Xoa`; không xóa phân công `QuanTriAnNinh` cuối cùng còn hiệu lực (tránh mất khả năng quản trị). Sự kiện an ninh: `ThayDoiPhanCongVaiTro`.
  6. Bộ đánh giá quyền: tập permission code hiệu lực của chủ thể = hợp các vai trò có phân công trong khoảng hiệu lực; tập đơn vị được phép theo `PhamViDuLieu` (dùng contract cây đơn vị của ToChuc); cache theo chủ thể, xóa khi vai trò/phân công/cây đơn vị/đơn vị công tác thay đổi.
  7. Cài đặt contract cung cấp quyền hạn và phạm vi dữ liệu cho `QuyenHanPolicyProvider` và bộ lọc truy vấn của building block.
  8. `LayDanhSachQuyenHanCuaToi` — `GET /api/v1/phan-quyen/cua-toi/quyen-han` — tự phục vụ; trả permission code hiệu lực để frontend ẩn/hiện chức năng.
  9. Cung cấp cho DinhDanh contract "chủ thể có vai trò yêu cầu MFA hay không".
  10. Xử lý `DonViDaXoaIntegrationEvent` của ToChuc: xóa cache quyền hạn của mọi chủ thể có phân công vai trò áp dụng tại đơn vị đã xóa hoặc đơn vị cấp trên của nó; bộ đánh giá quyền không đưa đơn vị đã xóa vào tập đơn vị được phép (contract cây đơn vị của ToChuc chỉ trả đơn vị chưa xóa). Phân công vai trò không bị xóa tự động (khôi phục đơn vị thì phân công có hiệu lực trở lại).
- **Permission code (đóng):** `PhanQuyen.PhanCongVaiTro.Xem`, `PhanQuyen.PhanCongVaiTro.Tao`, `PhanQuyen.PhanCongVaiTro.CapNhat`, `PhanQuyen.PhanCongVaiTro.Xoa`.
- **Phụ thuộc:** `GD3-PHANQUYEN-02`, `GD3-TOCHUC-01`.
- **Nghiệm thu riêng:** Bộ test bảng cho bộ đánh giá: 4 giá trị `PhamViDuLieu` × (đơn vị áp dụng, cấp dưới, ngoài cây) × (trong hiệu lực, chưa đến hiệu lực, hết hiệu lực); thay đổi phân công có hiệu lực ở request kế tiếp (không chờ cache hết hạn).
- **Mức model:** Mạnh.

#### GD3-PHANQUYEN-04 — Mục menu

- **Mục tiêu:** Menu điều hướng lọc theo quyền hạn.
- **Phạm vi:**
  1. Mục menu của mỗi module seed theo khai báo trong mã (đường dẫn route, biểu tượng, thứ tự, mục menu cha, mã quyền hạn cần có).
  2. `LayDanhSachMucMenu` — `GET /api/v1/phan-quyen/muc-menu` — `PhanQuyen.MucMenu.Xem`.
  3. `CapNhatMucMenu` — `PUT /api/v1/phan-quyen/muc-menu/{id}` — `PhanQuyen.MucMenu.CapNhat`; chỉ đổi `Ten`, `ThuTu`, `BieuTuong`; không đổi đường dẫn và mã quyền hạn.
  4. `LayDanhSachMucMenuCuaToi` — `GET /api/v1/phan-quyen/cua-toi/muc-menu` — tự phục vụ; cây mục menu đã lọc theo quyền hạn hiệu lực, bỏ nhánh rỗng.
- **Permission code (đóng):** `PhanQuyen.MucMenu.Xem`, `PhanQuyen.MucMenu.CapNhat`.
- **Phụ thuộc:** `GD3-PHANQUYEN-03`.
- **Mức model:** Tiêu chuẩn.

### 4.10. Module Định danh (`DinhDanh`)

Mọi gói `GD3-DINHDANH-*` dùng ASP.NET Core Identity với `TaiKhoan : IdentityUser<Guid>` và OpenIddict, bảng thư viện trong schema `dinh_danh` (từ điển mục 7). Giao diện đăng nhập tương tác (trang đăng nhập, nhập mã MFA, quên mật khẩu) nằm ở đâu (Angular qua BFF hay trang của máy chủ định danh) theo ADR-0005; các gói dưới đây cung cấp phần backend cho cả hai cách.

#### GD3-DINHDANH-01 — Tài khoản và quản trị tài khoản

- **Mục tiêu:** Quản trị vòng đời tài khoản người dùng.
- **Phạm vi:**
  1. `TaiKhoan` với các trường thư viện và trường ta thêm (`DaKhoa`, `LyDoKhoa`, `ThoiDiemKhoa`, `KhoaBoiId`, `ThoiDiemDoiMatKhau`, `YeuCauDoiMatKhau`); mật khẩu băm bằng hasher của Identity (PBKDF2, số vòng lặp tối thiểu theo khuyến nghị hiện hành của OWASP, cấu hình được).
  2. `LayDanhSachTaiKhoan` — `GET /api/v1/dinh-danh/tai-khoan` — `DinhDanh.TaiKhoan.Xem`; lọc trạng thái (đã khóa, tạm khóa, đã bật MFA), `q`; áp dụng phạm vi dữ liệu theo đơn vị công tác (qua contract ToChuc); email, số điện thoại dạng che.
  3. `LayTaiKhoan` — `GET /api/v1/dinh-danh/tai-khoan/{id}` — `DinhDanh.TaiKhoan.Xem`.
  4. Xem đầy đủ email/số điện thoại — `DinhDanh.TaiKhoan.XemDayDu`; Sự kiện an ninh: `XemDayDuDuLieuCaNhan`; hình thức endpoint theo CH-03.
  5. `TaoTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan` — `DinhDanh.TaiKhoan.Tao`; tên đăng nhập, email duy nhất; không nhận mật khẩu từ quản trị viên: hệ thống gửi email chứa liên kết đặt mật khẩu lần đầu (mẫu `DinhDanh.DatLaiMatKhau`) có hạn dùng; phát `TaiKhoanDaTaoIntegrationEvent`. Phối hợp tạo hồ sơ theo CH-02.
  6. `CapNhatTaiKhoan` — `PUT /api/v1/dinh-danh/tai-khoan/{id}` — `DinhDanh.TaiKhoan.CapNhat`; đổi email/số điện thoại đặt lại cờ đã xác nhận tương ứng.
  7. `XoaTaiKhoan` — `DELETE /api/v1/dinh-danh/tai-khoan/{id}` — `DinhDanh.TaiKhoan.Xoa`; thu hồi mọi phiên đăng nhập và token; không xóa chính mình; không xóa tài khoản giữ phân công `QuanTriAnNinh` cuối cùng.
  8. `KhoiPhucTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan/{id}/khoi-phuc` — `DinhDanh.TaiKhoan.KhoiPhuc`; tài khoản khôi phục ở trạng thái `YeuCauDoiMatKhau = true`.
  9. `KhoaTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan/{id}/khoa` — `DinhDanh.TaiKhoan.Khoa`; bắt buộc `LyDoKhoa`; thu hồi mọi phiên đăng nhập và token; không khóa chính mình; gửi mẫu `DinhDanh.TaiKhoanDaBiKhoa`. Sự kiện an ninh: `KhoaTaiKhoan`.
  10. `MoKhoaTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan/{id}/mo-khoa` — `DinhDanh.TaiKhoan.MoKhoa`; gỡ cả `DaKhoa` và tạm khóa, đặt lại số lần đăng nhập sai. Sự kiện an ninh: `MoKhoaTaiKhoan`.
  11. `DatLaiMatKhauTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan/{id}/dat-lai-mat-khau` — `DinhDanh.TaiKhoan.DatLaiMatKhau`; gửi liên kết đặt lại mật khẩu tới email của tài khoản (quản trị viên không thấy, không đặt mật khẩu); thu hồi mọi phiên đăng nhập. Sự kiện an ninh: `DatLaiMatKhau`.
  12. Xác nhận email/số điện thoại tự phục vụ: `XacNhanEmailCuaToi` — `POST /api/v1/dinh-danh/cua-toi/email/xac-nhan`; `XacNhanSoDienThoaiCuaToi` — `POST /api/v1/dinh-danh/cua-toi/so-dien-thoai/xac-nhan` (mã gửi qua SMS, hạn dùng ngắn, giới hạn số lần thử). Bước yêu cầu gửi mã/liên kết xác nhận theo CH-07.
  13. Contract cho module khác: lấy email/số điện thoại đã xác nhận của người dùng (ThongBao); phát `TaiKhoanDaKhoaIntegrationEvent`, `TaiKhoanDaXoa…`, integration event khôi phục tài khoản (tên theo `dat-ten.md` 6.3).
  14. Thu hồi phiên và token ở các mục 7, 9, 11: gói này cập nhật security stamp của `TaiKhoan` và phát domain event tương ứng (tên theo `dat-ten.md` mục 6.3) trong cùng giao dịch; handler thu hồi refresh token và authorization OpenIddict cài ở `GD3-DINHDANH-03`, handler thu hồi `PhienDangNhap` cài ở `GD3-DINHDANH-07`. Ba gói chỉ được coi là đủ khi nghiệm thu riêng của `GD3-DINHDANH-03` và `GD3-DINHDANH-07` về thu hồi đạt.
- **Permission code (đóng):** `DinhDanh.TaiKhoan.Xem`, `DinhDanh.TaiKhoan.XemDayDu`, `DinhDanh.TaiKhoan.Tao`, `DinhDanh.TaiKhoan.CapNhat`, `DinhDanh.TaiKhoan.Xoa`, `DinhDanh.TaiKhoan.KhoiPhuc`, `DinhDanh.TaiKhoan.Khoa`, `DinhDanh.TaiKhoan.MoKhoa`, `DinhDanh.TaiKhoan.DatLaiMatKhau`.
- **Ngoài phạm vi:** Tự đăng ký tài khoản (base không có, từ điển `DangKy`).
- **Phụ thuộc:** `GD3-PHANQUYEN-03`, `GD3-TOCHUC-01`, `GD3-THONGBAO-01`; CH-02, CH-03, CH-07, CH-22 có kết luận.
- **Nghiệm thu riêng:** Integration test: sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan` security stamp đã đổi và domain event tương ứng đã phát (thu hồi token kiểm ở `GD3-DINHDANH-03`, thu hồi phiên ở `GD3-DINHDANH-07`); liên kết đặt mật khẩu dùng lần thứ hai bị từ chối; liên kết hết hạn bị từ chối; `TaoTaiKhoan` và `KhoaTaiKhoan` làm ThongBao (cài đặt thật, container Mailpit) gửi email tới đúng địa chỉ đọc qua `IDinhDanhApi`.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-02 — Chính sách mật khẩu, đổi mật khẩu, quên mật khẩu

- **Mục tiêu:** Quản lý mật khẩu đáp ứng yêu cầu cấp độ 3 và ASVS L2 chương xác thực.
- **Phạm vi:**
  1. `ChinhSachMatKhau` một bản ghi duy nhất: `DoDaiToiThieu` (không nhỏ hơn 8; mặc định theo ma trận cấp độ 3), độ phức tạp, `ChuKyDoiMatKhauNgay`, `SoMatKhauCuKhongDuocDungLai`, `SoLanDangNhapSaiToiDa`, `ThoiGianTamKhoaPhut`; validator Identity đọc chính sách này (không đọc cấu hình cứng); độ dài tối đa ít nhất 64 ký tự; chấp nhận mọi ký tự Unicode in được và khoảng trắng.
  2. Kiểm tra mật khẩu không thuộc danh sách mật khẩu phổ biến bị lộ (danh sách đóng gói kèm, không gọi dịch vụ ngoài) và không chứa tên đăng nhập.
  3. `LayChinhSachMatKhau` — `GET /api/v1/dinh-danh/chinh-sach-mat-khau` — `DinhDanh.ChinhSachMatKhau.Xem`.
  4. `CapNhatChinhSachMatKhau` — `PUT /api/v1/dinh-danh/chinh-sach-mat-khau` — `DinhDanh.ChinhSachMatKhau.CapNhat`; từ chối giá trị yếu hơn ngưỡng tối thiểu của ma trận cấp độ 3. Sự kiện an ninh: `ThayDoiChinhSachMatKhau`. (Đường dẫn không có `{id}` vì bản ghi duy nhất — xem CH-08.)
  5. `LichSuMatKhau`: lưu giá trị băm khi đổi/đặt lại; chặn dùng lại theo `SoMatKhauCuKhongDuocDungLai`.
  6. Hết hạn mật khẩu: khi đăng nhập mà `ThoiDiemDoiMatKhau` + `ChuKyDoiMatKhauNgay` đã qua thì bắt đổi mật khẩu trước khi cấp phiên.
  7. `DoiMatKhauCuaToi` — `POST /api/v1/dinh-danh/cua-toi/doi-mat-khau` — tự phục vụ; yêu cầu mật khẩu hiện tại; thu hồi mọi phiên đăng nhập khác của chính người dùng; cập nhật security stamp. Sự kiện an ninh: `DoiMatKhau`.
  8. Quên mật khẩu (ẩn danh): yêu cầu gửi liên kết đặt lại theo tên đăng nhập hoặc email — luôn trả cùng một phản hồi và thời gian xử lý tương đương dù tài khoản có tồn tại hay không; rate limit riêng theo IP và theo định danh nhập vào; liên kết dùng một lần, hạn dùng cấu hình (mặc định 30 phút); đặt mật khẩu mới qua liên kết. Sự kiện an ninh: `DatLaiMatKhau`. Đường dẫn và tên slice của hai bước ẩn danh theo CH-09.
- **Permission code (đóng):** `DinhDanh.ChinhSachMatKhau.Xem`, `DinhDanh.ChinhSachMatKhau.CapNhat`.
- **Phụ thuộc:** `GD3-DINHDANH-01`; CH-08, CH-09 có kết luận.
- **Nghiệm thu riêng:** Test: phản hồi quên mật khẩu cho tài khoản tồn tại và không tồn tại giống hệt nhau về mã HTTP và thân; mật khẩu thuộc danh sách lộ bị từ chối; dùng lại mật khẩu trong lịch sử bị từ chối.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-03 — Máy chủ OpenIddict và ứng dụng client OIDC

- **Mục tiêu:** Máy chủ ủy quyền OAuth 2.x/OIDC tự host phát hành token cho BFF và tài khoản dịch vụ.
- **Phạm vi:**
  1. OpenIddict server: authorization code + PKCE (bắt buộc, chỉ `S256`) cho BFF là confidential client; refresh token xoay vòng (dùng lại refresh token cũ thì thu hồi cả chuỗi); client credentials cho tài khoản dịch vụ theo CH-10; tắt implicit, password grant.
  2. Endpoint chuẩn theo DT-API-07: `/connect/authorize`, `/connect/token`, `/connect/userinfo`, `/connect/logout`, `/connect/revoke`, `/connect/introspect`, `/.well-known/openid-configuration`, `/.well-known/jwks`.
  3. Khóa ký và mã hóa token: chứng thư nạp từ cấu hình triển khai (không dùng khóa phát triển ngoài Development); hỗ trợ xoay khóa (công bố khóa cũ trong JWKS cho tới khi token cũ hết hạn).
  4. Thời hạn: access token ngắn (mặc định 5 phút), refresh token theo thời hạn phiên đăng nhập; claim gồm `sub`, `loai_chu_the`, `don_vi_id` (DT-KHAC-10), không đưa danh sách quyền hạn vào token (Api tự đánh giá qua PhanQuyen).
  5. Api xác thực access token do chính OpenIddict của nó phát hành bằng validation cục bộ (KTB-HOST-03); cách bảo đảm token của phiên đã bị thu hồi hết hiệu lực trong thời hạn access token theo ADR-0005. Mọi endpoint dưới `/api/` yêu cầu xác thực, trừ danh sách endpoint công khai do DinhDanh khai báo trong một lớp hằng (KTB-HOST-03).
  6. `LayDanhSachUngDungClient` — `GET /api/v1/dinh-danh/ung-dung-client` — `DinhDanh.UngDungClient.Xem`.
  7. `LayUngDungClient` — `GET /api/v1/dinh-danh/ung-dung-client/{id}` — `DinhDanh.UngDungClient.Xem`.
  8. `TaoUngDungClient` — `POST /api/v1/dinh-danh/ung-dung-client` — `DinhDanh.UngDungClient.Tao`; client secret sinh ngẫu nhiên, hiển thị một lần, chỉ lưu băm; redirect URI phải là `https` (trừ Development) và khớp chính xác.
  9. `CapNhatUngDungClient` — `PUT /api/v1/dinh-danh/ung-dung-client/{id}` — `DinhDanh.UngDungClient.CapNhat`.
  10. `XoaUngDungClient` — `DELETE /api/v1/dinh-danh/ung-dung-client/{id}` — `DinhDanh.UngDungClient.Xoa`; thu hồi mọi token của client; không xóa client của BFF.
  11. `KichHoatUngDungClient` / `HuyKichHoatUngDungClient` — `POST /api/v1/dinh-danh/ung-dung-client/{id}/kich-hoat`, `/huy-kich-hoat` — `DinhDanh.UngDungClient.KichHoat`, `DinhDanh.UngDungClient.HuyKichHoat`.
  12. Seed client BFF từ cấu hình triển khai (client id, secret, redirect URI).
  13. Tác vụ `DonDepTokenHetHanJob` (mã `DinhDanh.DonDepTokenHetHan`) dọn token và authorization hết hạn của OpenIddict.
  14. Handler domain event của `GD3-DINHDANH-01` (khóa, xóa, đặt lại mật khẩu tài khoản): thu hồi mọi refresh token và authorization OpenIddict của tài khoản trong cùng giao dịch.
- **Permission code (đóng):** `DinhDanh.UngDungClient.Xem`, `DinhDanh.UngDungClient.Tao`, `DinhDanh.UngDungClient.CapNhat`, `DinhDanh.UngDungClient.Xoa`, `DinhDanh.UngDungClient.KichHoat`, `DinhDanh.UngDungClient.HuyKichHoat`.
- **Phụ thuộc:** `GD3-DINHDANH-01`, `GD3-TACVUNEN-01`; ADR-0005 đã được duyệt; CH-10 có kết luận.
- **Nghiệm thu riêng:** Integration test: authorization code không có PKCE bị từ chối; code dùng hai lần bị từ chối và thu hồi token đã cấp; refresh token cũ dùng lại thì cả chuỗi bị thu hồi; redirect URI lệch một ký tự bị từ chối; sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan` refresh token đã cấp trước đó không đổi được access token mới.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-04 — Đăng nhập, đăng xuất, tạm khóa

- **Mục tiêu:** Luồng đăng nhập tương tác hoàn chỉnh gắn với phiên đăng nhập và nhật ký an ninh.
- **Phạm vi:**
  1. Đăng nhập bằng tên đăng nhập/email + mật khẩu: so sánh thời gian hằng, thông báo lỗi chung không phân biệt "sai tên" và "sai mật khẩu"; rate limit chính sách đăng nhập.
  2. Tạm khóa sau `SoLanDangNhapSaiToiDa` lần sai liên tiếp trong `ThoiGianTamKhoaPhut` phút. Sự kiện an ninh: `TamKhoaTaiKhoan`. Tài khoản `DaKhoa` không đăng nhập được.
  3. Sau mật khẩu đúng: bước MFA nếu `DaBatMfa`; nếu chủ thể có vai trò `YeuCauMfa` mà chưa bật MFA thì chuyển sang bước đăng ký MFA bắt buộc trước khi cấp phiên; nếu `YeuCauDoiMatKhau` hoặc mật khẩu hết hạn thì chuyển sang bước đổi mật khẩu; nếu có mục đích xử lý chờ đồng ý thì frontend hiển thị bước đồng ý.
  4. Cấp phiên: tạo `PhienDangNhap` và `ThietBi` (gói `GD3-DINHDANH-07`), hoàn tất `/connect/authorize`. Sự kiện an ninh: `DangNhapThanhCong` (ghi cách thức: mật khẩu + TOTP, passkey, recovery code, LDAP) hoặc `DangNhapThatBai` (ghi lý do nội bộ, không trả cho client).
  5. Đăng xuất: kết thúc phiên đăng nhập, thu hồi refresh token, `/connect/logout` với `post_logout_redirect_uri` đã đăng ký. Sự kiện an ninh: `DangXuat`.
  6. Chống session fixation: định danh phiên mới sau đăng nhập; cập nhật security stamp khi đổi mật khẩu, đặt lại MFA làm vô hiệu phiên cũ.
- **Permission code:** Không (luồng ẩn danh và giao thức). Đường dẫn và tên slice cho bước tương tác theo ADR-0005 và CH-09.
- **Phụ thuộc:** `GD3-DINHDANH-02`, `GD3-DINHDANH-03`, `GD3-PHANQUYEN-03`, `GD3-TOCHUC-03`, `GD3-NHATKY-01`.
- **Nghiệm thu riêng:** Integration test toàn luồng code flow với client thử: đúng thứ tự các bước bắt buộc; sai mật khẩu `SoLanDangNhapSaiToiDa` lần thì lần đúng kế tiếp vẫn bị từ chối cho tới khi hết tạm khóa (dùng `FakeTimeProvider`).
- **Mức model:** Mạnh.

#### GD3-DINHDANH-05 — MFA TOTP, recovery code, đặt lại MFA

- **Mục tiêu:** Yếu tố xác thực thứ hai bắt buộc cho tài khoản quản trị.
- **Phạm vi:**
  1. `DangKyTotpCuaToi` — `POST /api/v1/dinh-danh/cua-toi/totp/dang-ky` — tự phục vụ; hai bước: sinh khóa bí mật (trả URI `otpauth://` để hiển thị QR) rồi xác nhận bằng một mã đúng mới bật; khóa lưu qua token store của Identity (mã hóa bằng Data Protection). Sự kiện an ninh: `DangKyMfa`. Cách chia hai bước thành slice theo CH-11.
  2. Xác minh TOTP khi đăng nhập: cửa sổ lệch tối đa ±1 bước 30 giây; một mã chỉ dùng được một lần (lưu bước thời gian đã dùng gần nhất); giới hạn số lần nhập sai (tính chung vào tạm khóa).
  3. `HuyDangKyTotpCuaToi` — `POST /api/v1/dinh-danh/cua-toi/totp/huy-dang-ky` — tự phục vụ; yêu cầu xác thực lại (mật khẩu hoặc yếu tố MFA còn lại); bị từ chối nếu vai trò yêu cầu MFA và đây là yếu tố cuối cùng. Sự kiện an ninh: `HuyDangKyMfa`.
  4. `TaoLaiRecoveryCodeCuaToi` — `POST /api/v1/dinh-danh/cua-toi/recovery-code/tao-lai` — tự phục vụ; 10 mã, hiển thị một lần, bộ cũ mất hiệu lực; tự sinh lần đầu khi bật MFA. Sự kiện an ninh: `TaoLaiRecoveryCode`.
  5. Đăng nhập bằng recovery code: mỗi mã dùng một lần; thông báo trong ứng dụng khi còn ít hơn 3 mã.
  6. `DatLaiMfaTaiKhoan` — `POST /api/v1/dinh-danh/tai-khoan/{id}/dat-lai-mfa` — `DinhDanh.TaiKhoan.DatLaiMfa`; gỡ TOTP, passkey, recovery code; thu hồi mọi phiên; không thực hiện trên chính mình. Sự kiện an ninh: `DatLaiMfa`.
- **Permission code (đóng):** `DinhDanh.TaiKhoan.DatLaiMfa`.
- **Phụ thuộc:** `GD3-DINHDANH-04`; CH-11 có kết luận.
- **Nghiệm thu riêng:** Test: mã TOTP đúng dùng lần hai trong cùng cửa sổ bị từ chối; recovery code dùng lần hai bị từ chối; khóa TOTP trong DB không ở dạng bản rõ.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-06 — Passkey (WebAuthn)

- **Mục tiêu:** Passkey làm yếu tố MFA và đăng nhập không mật khẩu, dùng hỗ trợ passkey có sẵn trong Identity .NET 10.
- **Phạm vi:**
  1. Bật bằng feature flag `DinhDanh.Passkey` (mặc định bật).
  2. `DangKyPasskeyCuaToi` — `POST /api/v1/dinh-danh/cua-toi/passkey/dang-ky` — tự phục vụ; tạo options (challenge ngẫu nhiên, RP ID = tên miền triển khai, `userVerification: required`) và xác minh attestation; tên gợi nhớ do người dùng đặt. Sự kiện an ninh: `DangKyMfa`.
  3. `LayDanhSachPasskeyCuaToi` — `GET /api/v1/dinh-danh/cua-toi/passkey` — tự phục vụ.
  4. `HuyDangKyPasskeyCuaToi` — `POST /api/v1/dinh-danh/cua-toi/passkey/{id}/huy-dang-ky` — tự phục vụ; cùng ràng buộc yếu tố cuối như TOTP. Sự kiện an ninh: `HuyDangKyMfa`.
  5. Đăng nhập bằng passkey (không mật khẩu, tính là đã thỏa MFA) và dùng passkey làm bước MFA sau mật khẩu; kiểm tra sign count, origin, RP ID, challenge dùng một lần.
- **Permission code:** Không (chỉ tự phục vụ).
- **Phụ thuộc:** `GD3-DINHDANH-05`.
- **Nghiệm thu riêng:** Integration test với authenticator giả lập (thư viện test hoặc dữ liệu attestation cố định): origin sai bị từ chối; challenge dùng lại bị từ chối.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-07 — Phiên đăng nhập, thiết bị, giới hạn phiên

- **Mục tiêu:** Người dùng và quản trị an ninh nhìn thấy và thu hồi được phiên; hệ thống áp đặt thời gian không hoạt động và giới hạn phiên đồng thời.
- **Phạm vi:**
  1. `PhienDangNhap` gắn tài khoản, thiết bị, địa chỉ IP, thời điểm bắt đầu, `ThoiDiemHetHan`, `ThoiDiemThuHoi`, `ThuHoiBoiId`; liên kết với refresh token/authorization OpenIddict và phiên BFF để thu hồi một nơi là hết hiệu lực mọi nơi.
  2. `ThietBi` nhận diện qua user agent và cookie thiết bị (không dùng fingerprint xâm phạm riêng tư); đăng nhập từ thiết bị mới → thông điệp trong ứng dụng và email cho người dùng (mẫu thông báo cần thuật ngữ — CH-12).
  3. Thời gian không hoạt động tối đa: tham số `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`; quá hạn thì `PhienDangNhap` hết hiệu lực và refresh token bị thu hồi (phía BFF áp dụng ở `GD4-BFF-01` phạm vi 7).
  4. Thời gian tồn tại tối đa của phiên và giới hạn số phiên đồng thời trên một tài khoản (vượt giới hạn: thu hồi phiên cũ nhất) — tham số cần thuật ngữ — CH-13.
  5. `LayDanhSachPhienDangNhapCuaToi` — `GET /api/v1/dinh-danh/cua-toi/phien-dang-nhap` — tự phục vụ; đánh dấu phiên hiện tại.
  6. `ThuHoiPhienDangNhapCuaToi` — `POST /api/v1/dinh-danh/cua-toi/phien-dang-nhap/{id}/thu-hoi` — tự phục vụ. Sự kiện an ninh: `ThuHoiPhienDangNhap`.
  7. `LayDanhSachThietBiCuaToi` — `GET /api/v1/dinh-danh/cua-toi/thiet-bi` — tự phục vụ.
  8. `LayDanhSachPhienDangNhap` — `GET /api/v1/dinh-danh/phien-dang-nhap` — `DinhDanh.PhienDangNhap.Xem`; lọc theo tài khoản, còn hiệu lực, địa chỉ IP; áp dụng phạm vi dữ liệu.
  9. `ThuHoiPhienDangNhap` — `POST /api/v1/dinh-danh/phien-dang-nhap/{id}/thu-hoi` — `DinhDanh.PhienDangNhap.ThuHoi`. Sự kiện an ninh: `ThuHoiPhienDangNhap`.
  10. `LayDanhSachThietBi` — `GET /api/v1/dinh-danh/thiet-bi` — `DinhDanh.ThietBi.Xem`; lọc theo tài khoản.
  11. Tác vụ `DonDepPhienDangNhapHetHanJob` (mã `DinhDanh.DonDepPhienDangNhapHetHan`).
  12. Thu hồi toàn bộ `PhienDangNhap` còn hiệu lực của tài khoản khi nhận domain event khóa, xóa, đặt lại mật khẩu tài khoản (`GD3-DINHDANH-01`), đặt lại MFA (`GD3-DINHDANH-05`); thu hồi mọi phiên **khác** phiên hiện tại khi `DoiMatKhauCuaToi` (`GD3-DINHDANH-02`). Mỗi phiên bị thu hồi ghi `ThuHoiBoiId` và Sự kiện an ninh: `ThuHoiPhienDangNhap`.
- **Permission code (đóng):** `DinhDanh.PhienDangNhap.Xem`, `DinhDanh.PhienDangNhap.ThuHoi`, `DinhDanh.ThietBi.Xem`.
- **Phụ thuộc:** `GD3-DINHDANH-04`, `GD3-DINHDANH-05`, `GD3-TACVUNEN-01`, `GD3-THONGBAO-02`; CH-12, CH-13 có kết luận.
- **Nghiệm thu riêng:** Integration test: thu hồi phiên thì refresh token của phiên đó bị từ chối ngay ở request kế tiếp, access token đã cấp hết hiệu lực trong tối đa thời hạn access token (5 phút) theo cơ chế của ADR-0005; vượt giới hạn phiên đồng thời thì phiên cũ nhất bị thu hồi; sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan`, `DatLaiMfaTaiKhoan` không còn `PhienDangNhap` nào của tài khoản còn hiệu lực; sau `DoiMatKhauCuaToi` chỉ phiên hiện tại còn hiệu lực. (Phiên BFF hết hiệu lực ngay được kiểm ở `GD4-BFF-01`.)
- **Mức model:** Mạnh.

#### GD3-DINHDANH-08 — Tài khoản dịch vụ và API key

- **Mục tiêu:** Hệ thống bên ngoài gọi API bằng danh tính máy, được phân quyền như người dùng.
- **Phạm vi:**
  1. `LayDanhSachTaiKhoanDichVu` — `GET /api/v1/dinh-danh/tai-khoan-dich-vu` — `DinhDanh.TaiKhoanDichVu.Xem`.
  2. `LayTaiKhoanDichVu` — `GET /api/v1/dinh-danh/tai-khoan-dich-vu/{id}` — `DinhDanh.TaiKhoanDichVu.Xem`.
  3. `TaoTaiKhoanDichVu` — `POST /api/v1/dinh-danh/tai-khoan-dich-vu` — `DinhDanh.TaiKhoanDichVu.Tao`.
  4. `CapNhatTaiKhoanDichVu` — `PUT /api/v1/dinh-danh/tai-khoan-dich-vu/{id}` — `DinhDanh.TaiKhoanDichVu.CapNhat`.
  5. `XoaTaiKhoanDichVu` — `DELETE /api/v1/dinh-danh/tai-khoan-dich-vu/{id}` — `DinhDanh.TaiKhoanDichVu.Xoa`; thu hồi mọi API key.
  6. Ngừng/cho phép sử dụng tài khoản dịch vụ — cặp động từ theo kết luận CH-14 (`Khoa`/`MoKhoa` hoặc `KichHoat`/`HuyKichHoat`). Sự kiện an ninh khi khóa: `KhoaTaiKhoan`.
  7. `LayDanhSachApiKey` — `GET /api/v1/dinh-danh/tai-khoan-dich-vu/{taiKhoanDichVuId}/api-key` — `DinhDanh.ApiKey.Xem`; chỉ hiển thị `TienTo`, thời điểm tạo, `ThoiDiemHetHan`, `ThoiDiemThuHoi`.
  8. Tạo API key cho tài khoản dịch vụ — `DinhDanh.ApiKey.Tao`; giá trị ngẫu nhiên ≥ 256 bit, hiển thị một lần, lưu `Hash` (SHA-256) và `TienTo`; bắt buộc `ThoiDiemHetHan` (tối đa theo Options). Sự kiện an ninh: `TaoApiKey`. Dạng đường dẫn (tạo tài nguyên con) theo CH-15.
  9. `ThuHoiApiKey` — `POST /api/v1/dinh-danh/api-key/{id}/thu-hoi` — `DinhDanh.ApiKey.ThuHoi`. Sự kiện an ninh: `ThuHoiApiKey`.
  10. Xác thực bằng API key: scheme xác thực riêng, so khớp băm bằng so sánh thời gian hằng, chủ thể loại `TaiKhoanDichVu`; truyền khóa qua header theo kết luận CH-16; API key chỉ chấp nhận ở `BaseAuth.Api`, không qua BFF.
  11. Tài khoản dịch vụ không truy cập được endpoint `cua-toi` và hub SignalR.
- **Permission code (đóng):** `DinhDanh.TaiKhoanDichVu.Xem`, `DinhDanh.TaiKhoanDichVu.Tao`, `DinhDanh.TaiKhoanDichVu.CapNhat`, `DinhDanh.TaiKhoanDichVu.Xoa`, hai permission code ngừng/cho phép theo CH-14, `DinhDanh.ApiKey.Xem`, `DinhDanh.ApiKey.Tao`, `DinhDanh.ApiKey.ThuHoi`.
- **Phụ thuộc:** `GD3-DINHDANH-03`, `GD3-PHANQUYEN-03`; CH-14, CH-15, CH-16 có kết luận.
- **Nghiệm thu riêng:** Integration test: API key hết hạn, đã thu hồi, của tài khoản dịch vụ bị khóa đều trả 401; giá trị API key không xuất hiện trong log và nhật ký.
- **Mức model:** Mạnh.

#### GD3-DINHDANH-09 — Đăng nhập ngoài LDAP/AD (tùy chọn)

- **Mục tiêu:** Đơn vị triển khai có AD bật được đăng nhập bằng tài khoản AD.
- **Phạm vi:**
  1. Feature flag `DinhDanh.DangNhapLdap`, mặc định tắt; cấu hình máy chủ LDAP qua Options (LDAPS bắt buộc, kiểm tra chứng thư).
  2. Xác thực bind bằng thông tin người dùng; liên kết `DangNhapNgoai` với tài khoản có sẵn theo tên đăng nhập (không tự tạo tài khoản mới); tài khoản `DaKhoa` vẫn bị chặn; vẫn áp dụng MFA theo vai trò.
  3. Chống LDAP injection: thoát ký tự đặc biệt theo RFC 4515 trong filter.
  4. Quản trị viên xem liên kết đăng nhập ngoài trong chi tiết tài khoản; gỡ liên kết — `DinhDanh.DangNhapNgoai.Xoa`.
- **Permission code (đóng):** `DinhDanh.DangNhapNgoai.Xoa`.
- **Phụ thuộc:** `GD3-DINHDANH-05`; CH-23 có kết luận.
- **Nghiệm thu riêng:** Integration test với container máy chủ LDAP chọn theo kết luận CH-23 (OpenLDAP có giấy phép OpenLDAP Public License, không thuộc MIT/Apache/BSD của quyết định đã chốt, nên cần chủ dự án quyết): tên đăng nhập chứa `*)(uid=*` không đăng nhập được; flag tắt thì luồng LDAP không tồn tại.
- **Mức model:** Mạnh.

### 4.11. Khởi tạo hệ thống

#### GD3-KHOITAO-01 — Dữ liệu khởi tạo và tài khoản quản trị đầu tiên

- **Mục tiêu:** Hệ thống mới triển khai có thể đăng nhập lần đầu an toàn.
- **Phạm vi:**
  1. Lệnh khởi tạo chạy một lần (tham số dòng lệnh của host Api, không phải endpoint HTTP): chạy migration, seed đơn vị gốc, danh mục, tham số, quyền hạn, vai trò hệ thống, mẫu thông báo, mục menu, client BFF.
  2. Tạo tài khoản quản trị đầu tiên với vai trò `QuanTriAnNinh` và một tài khoản `QuanTriHeThong` (khác nhau, tuân thủ tách nhiệm vụ): mật khẩu tạm ngẫu nhiên in ra một lần trên console hoặc liên kết đặt mật khẩu gửi email; `YeuCauDoiMatKhau = true`; bắt buộc đăng ký MFA ở lần đăng nhập đầu.
  3. Lệnh chạy lại không tạo trùng và không ghi đè dữ liệu đã thay đổi; bị từ chối nếu đã có tài khoản giữ vai trò quản trị.
  4. Mọi thao tác ghi nhật ký với chủ thể `LoaiChuThe.HeThong`.
- **Phụ thuộc:** Mọi gói `GD3-*` khác "Xong" trừ `GD3-NHATKY-02`, `GD3-THONGBAO-03`, `GD3-TEPTIN-02`, `GD3-DINHDANH-09`.
- **Nghiệm thu riêng:** Trên DB trống: chạy lệnh → đăng nhập được, bị buộc đổi mật khẩu và đăng ký MFA; chạy lệnh lần hai → không thay đổi dữ liệu.
- **Mức model:** Mạnh.

### 4.12. Tiêu chí kết thúc giai đoạn 3

1. Mọi gói `GD3-*` "Xong"; mọi câu hỏi mở được gói giai đoạn 3 tham chiếu đã có kết luận.
2. OpenAPI `/openapi/v1.json` chứa đủ mọi endpoint liệt kê ở mục 4; test DT-API, DT-QH xanh trên toàn bộ.
3. Tập permission code thực tế trong mã bằng đúng hợp các danh sách "Permission code (đóng)" của giai đoạn 3 (test so sánh với danh sách trong tài liệu này, cập nhật cùng tài liệu khi danh sách đổi qua nhật ký quyết định).
4. Báo cáo kết thúc giai đoạn gửi chủ dự án.

---

## 5. Giai đoạn 4 — BFF và Frontend

### 5.1. Mục tiêu giai đoạn

Trình duyệt chỉ nói chuyện với BFF; token không bao giờ xuống trình duyệt; giao diện quản trị và tự phục vụ đầy đủ cho mọi use case giai đoạn 3; giao diện mặc định tiếng Việt, có tiếng Anh. Mỗi màn hình đạt DoD-MH (mục 1.6).

### 5.2. Gói việc

#### GD4-BFF-01 — Host BFF

- **Mục tiêu:** BFF tự viết bằng YARP với cookie HttpOnly/Secure/SameSite=Strict.
- **Phạm vi:**
  1. OIDC code flow + PKCE với OpenIddict (confidential client); `/bff/login`, `/bff/logout`, `/bff/session` (DT-API-07); `/bff/login` chỉ chấp nhận `returnUrl` cục bộ.
  2. Cookie `__Host-baseauth-bff` (`HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`), chỉ chứa định danh phiên; access/refresh token lưu phía server (Redis, mã hóa bằng Data Protection).
  3. YARP (route/cluster khai báo trong mã bằng `LoadFromMemory`, địa chỉ qua service discovery — KTB-BFF-01) chuyển `/api/{**}` tới `BaseAuth.Api` kèm `Authorization: Bearer`, xóa header `Cookie` trước khi chuyển; tự làm mới access token bằng refresh token trước khi hết hạn; request `/api/**` không có phiên hợp lệ hoặc refresh thất bại trả 401 (không redirect) và kết thúc phiên BFF.
  4. Chống CSRF: cookie `__Host-baseauth-csrf` + header `X-CSRF-TOKEN` bắt buộc cho mọi request không phải `GET`/`HEAD`/`OPTIONS` tới `/api/` và `/bff/logout`; kiểm tra `Origin`/`Sec-Fetch-Site`.
  5. Chuyển tiếp `/hubs/{**}` kể cả WebSocket (hub `/hubs/thong-bao`); môi trường dev: route dự phòng chuyển tới dev server Angular để trình duyệt chỉ làm việc với một origin.
  6. Phục vụ tệp tĩnh Angular: `index.html` sinh nonce CSP mỗi request; CSP `default-src 'self'; script-src 'nonce-…' 'strict-dynamic'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; require-trusted-types-for 'script'`; header bảo mật như `GD2-BB-04`.
  7. Đồng bộ thu hồi: phiên BFF hết hiệu lực khi `PhienDangNhap` bị thu hồi hoặc quá thời gian không hoạt động (kiểm tra theo sự kiện hoặc mỗi request theo ADR-0006).
  8. Thêm `X-Correlation-Id` nếu thiếu; rate limit tại BFF cho `/bff/login`.
- **Phụ thuộc:** `GD3-DINHDANH-03`, `GD3-DINHDANH-04`, `GD3-DINHDANH-07`; ADR-0006 đã được duyệt.
- **Nghiệm thu riêng:** `BaseAuth.Bff.IntegrationTests` theo dòng *Kiểm chứng* của KTB-BFF-01 và KTB-AT-27: test cookie DT-KHAC-11; response từ BFF không bao giờ chứa chuỗi access/refresh token (quét toàn bộ header và thân trong bộ test); `POST /api/...` thiếu/sai `X-CSRF-TOKEN` trả 403 và Api giả (WireMock.Net) không nhận request; request hợp lệ tới Api giả có `Authorization: Bearer` và không có `Cookie`; hai request `index.html` liên tiếp có nonce khác nhau và trùng nonce trong header CSP; `returnUrl` tuyệt đối tới miền khác bị từ chối; sau khi `PhienDangNhap` bị thu hồi (`ThuHoiPhienDangNhap`) hoặc quá thời gian không hoạt động, request `/api/...` kế tiếp với cookie của phiên đó trả 401 và Api giả không nhận request.
- **Mức model:** Mạnh.

#### GD4-FE-01 — Lõi frontend (core)

- **Mục tiêu:** Hạ tầng frontend dùng chung cho mọi feature.
- **Phạm vi:**
  1. Trạng thái xác thực từ `/bff/session` (signal store `@ngrx/signals`); quyền hạn từ `GET /api/v1/phan-quyen/cua-toi/quyen-han`; menu từ `GET /api/v1/phan-quyen/cua-toi/muc-menu`.
  2. `withXsrfConfiguration({ cookieName: '__Host-baseauth-csrf', headerName: 'X-CSRF-TOKEN' })` (DT-API-06); interceptor gắn `X-Correlation-Id`, `Idempotency-Key` cho `POST`; interceptor chuyển 401 về `/bff/login`.
  3. Xử lý ProblemDetails: ánh xạ `code` → khóa `loi.*`; `errors` → lỗi trường của biểu mẫu.
  4. Guard theo `data.quyenHan`; trang `/tu-choi-truy-cap`, `/khong-tim-thay`.
  5. Transloco: `vi` mặc định, `en`; lưu lựa chọn ngôn ngữ vào `HoSoNguoiDung.NgonNgu` qua `cua-toi`.
  6. Pipe định dạng thời điểm theo `Asia/Ho_Chi_Minh` (`date-fns`); `DinhDangThoiDiemPipe`.
  7. Trusted Types policy duy nhất (nếu cần), DOMPurify chỉ thêm khi có chỗ bắt buộc hiển thị HTML (cần ADR theo NTLV-GP-03 mục 1 trước khi thêm, và ghi nhật ký quyết định).
  8. Kết nối SignalR (`@microsoft/signalr`) tới `/hubs/thong-bao` qua BFF, tự kết nối lại.
- **Phụ thuộc:** `GD4-BFF-01`, `GD3-PHANQUYEN-04`.
- **Nghiệm thu riêng:** Ứng dụng chạy với CSP của BFF không có vi phạm CSP/Trusted Types trong console (kiểm bằng Playwright thu `securitypolicyviolation`).
- **Mức model:** Mạnh.

#### GD4-FE-02 — Khung giao diện (layout)

- **Mục tiêu:** Khung ứng dụng sau đăng nhập.
- **Phạm vi:** `KhungUngDungComponent`, `MenuDieuHuongComponent` (cây mục menu đã lọc), `DauTrangComponent` (tên hệ thống, chuyển ngôn ngữ, chuông thông điệp trong ứng dụng có số chưa đọc, menu tài khoản: hồ sơ, đổi mật khẩu, MFA, phiên đăng nhập, đăng xuất), `CuoiTrangComponent`, `DuongDanDieuHuongComponent`; giao diện đáp ứng màn hình từ 360 px.
- **Phụ thuộc:** `GD4-FE-01`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-03 — Thành phần dùng chung (shared)

- **Mục tiêu:** Thành phần tái sử dụng để màn hình module thống nhất.
- **Phạm vi:** bảng danh sách có phân trang/sắp xếp/lọc gắn query string; hộp thoại xác nhận; ô chọn đơn vị dạng cây (dùng `GET /api/v1/to-chuc/cay-don-vi`); ô chọn mục danh mục; thành phần tải lên tệp (hiển thị trạng thái quét); hiển thị dữ liệu đã che kèm nút xem đầy đủ theo quyền hạn; hộp thoại hiển thị bí mật một lần (API key, client secret, recovery code) có nút sao chép và cảnh báo không hiển thị lại.
- **Phụ thuộc:** `GD4-FE-01`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-04 — Màn hình xác thực và tự phục vụ tài khoản

- **Mục tiêu:** Người dùng tự quản lý tài khoản của mình.
- **Phạm vi:**
  1. Luồng đăng nhập theo ADR-0005: route công khai `/dang-nhap`, bước nhập mã TOTP, dùng passkey, dùng recovery code, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc, đồng ý mục đích xử lý; `/dang-xuat`.
  2. Quên mật khẩu và đặt mật khẩu qua liên kết (đặt lần đầu và đặt lại).
  3. `/dinh-danh/cua-toi/...`: đổi mật khẩu; TOTP (hiển thị QR, xác nhận, hủy đăng ký); passkey (đăng ký qua `navigator.credentials.create`, danh sách, hủy đăng ký); tạo lại recovery code; phiên đăng nhập (danh sách, thu hồi); thiết bị; xác nhận email/số điện thoại.
  4. `/to-chuc/cua-toi/...`: hồ sơ người dùng (xem, cập nhật trường được phép); sự đồng ý xử lý dữ liệu (danh sách, đồng ý, rút lại).
  5. `/thong-bao/cua-toi/thong-diep`: danh sách thông điệp, đánh dấu đã đọc; nhận thông điệp mới qua SignalR.
- **Phụ thuộc:** `GD4-FE-02`, `GD4-FE-03`, `GD3-DINHDANH-05`, `GD3-DINHDANH-06`, `GD3-DINHDANH-07`, `GD3-TOCHUC-03`, `GD3-THONGBAO-02`.
- **Mức model:** Mạnh.

#### GD4-FE-05 — Màn hình quản trị Định danh

- **Mục tiêu:** Quản trị viên và quản trị an ninh thực hiện mọi use case quản trị của module DinhDanh trên giao diện.
- **Phạm vi:** tài khoản (danh sách, chi tiết, tạo, cập nhật, xóa, khôi phục, khóa có lý do, mở khóa, đặt lại mật khẩu, đặt lại MFA, xem đầy đủ email/số điện thoại, gỡ liên kết đăng nhập ngoài khi flag bật); chính sách mật khẩu (xem, cập nhật); phiên đăng nhập (danh sách toàn hệ thống, thu hồi); thiết bị; tài khoản dịch vụ (danh sách, chi tiết, tạo, cập nhật, xóa, ngừng/cho phép); API key (danh sách, tạo — hiển thị một lần, thu hồi); ứng dụng client OIDC (danh sách, chi tiết, tạo — secret hiển thị một lần, cập nhật, xóa, kích hoạt, hủy kích hoạt).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-DINHDANH-01`, `GD3-DINHDANH-02`, `GD3-DINHDANH-03`, `GD3-DINHDANH-05`, `GD3-DINHDANH-07`, `GD3-DINHDANH-08`; phần gỡ liên kết đăng nhập ngoài thêm `GD3-DINHDANH-09` (nếu `GD3-DINHDANH-09` chưa "Xong" khi các phần khác xong, phần này tách thành PR sau trên cùng mã gói và gói chưa "Xong").
- **Mức model:** Mạnh.

#### GD4-FE-06 — Màn hình quản trị Phân quyền

- **Mục tiêu:** Quản trị viên quản lý vai trò, quyền hạn của vai trò, phân công vai trò và mục menu trên giao diện.
- **Phạm vi:** vai trò (danh sách, chi tiết, tạo, cập nhật, xóa, khôi phục); quyền hạn của vai trò (cây theo nhóm quyền hạn, gán, hủy gán); phân công vai trò (danh sách lọc theo chủ thể/vai trò/đơn vị, tạo, cập nhật, xóa; chọn phạm vi dữ liệu và đơn vị áp dụng; hiển thị lỗi vi phạm tách nhiệm vụ); danh sách quyền hạn; mục menu (danh sách cây, cập nhật tên/thứ tự/biểu tượng).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-PHANQUYEN-04`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-07 — Màn hình quản trị Tổ chức

- **Mục tiêu:** Quản trị viên quản lý cây đơn vị, hồ sơ người dùng, mục đích xử lý và tra cứu sự đồng ý xử lý dữ liệu trên giao diện.
- **Phạm vi:** cây đơn vị (xem dạng cây, tạo, cập nhật, chuyển đơn vị cha, xóa, khôi phục); hồ sơ người dùng (danh sách lọc theo đơn vị, chi tiết, cập nhật, xem đầy đủ); mục đích xử lý (danh sách, tạo, cập nhật tạo phiên bản mới); danh sách sự đồng ý xử lý dữ liệu. Màn hình "người dùng" gộp tài khoản và hồ sơ theo kết luận CH-02.
- **Phụ thuộc:** `GD4-FE-03`, `GD3-TOCHUC-03`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-08 — Màn hình Nhật ký

- **Mục tiêu:** Kiểm toán viên tra cứu, xuất và kiểm tra toàn vẹn nhật ký kiểm toán và nhật ký an ninh trên giao diện.
- **Phạm vi:** nhật ký kiểm toán và nhật ký an ninh (danh sách với bộ lọc đầy đủ của API, chi tiết hiển thị giá trị cũ/mới dạng so sánh, xuất, kiểm tra toàn vẹn và hiển thị kết quả); màn hình chỉ đọc, không có nút sửa/xóa.
- **Phụ thuộc:** `GD4-FE-03`, `GD3-NHATKY-02`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-09 — Màn hình Cấu hình

- **Mục tiêu:** Quản trị viên xem, cập nhật tham số hệ thống và quản lý mục danh mục trên giao diện.
- **Phạm vi:** tham số hệ thống (danh sách, cập nhật với ô nhập theo `KieuDuLieu`); danh mục và mục danh mục (danh sách, cây mục phân cấp, tạo, cập nhật, xóa, khôi phục, nhập Xlsx với báo cáo lỗi theo dòng, xuất).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-CAUHINH-02`.
- **Mức model:** Tiêu chuẩn.

#### GD4-FE-10 — Màn hình Thông báo, Tệp tin, Tác vụ nền

- **Mục tiêu:** Quản trị viên quản lý mẫu thông báo, theo dõi thông điệp, tệp và tác vụ nền trên giao diện.
- **Phạm vi:** mẫu thông báo (danh sách, cập nhật nội dung theo ngôn ngữ và kênh với danh sách biến thay thế hợp lệ, kích hoạt, hủy kích hoạt); thông điệp (danh sách, chi tiết, gửi lại); tệp (danh sách, chi tiết, tải xuống, xóa); tác vụ (danh sách, chạy ngay) và lần chạy (danh sách, chi tiết).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-THONGBAO-03`, `GD3-TEPTIN-01`, `GD3-TACVUNEN-01`.
- **Mức model:** Tiêu chuẩn.

### 5.3. Tiêu chí kết thúc giai đoạn 4

1. Mọi gói `GD4-*` "Xong".
2. Mọi endpoint giai đoạn 3 (trừ endpoint chỉ dành cho tài khoản dịch vụ) có ít nhất một màn hình sử dụng — bảng đối chiếu endpoint → component trong báo cáo kết thúc giai đoạn.
3. Chạy AppHost, đăng nhập bằng tài khoản quản trị khởi tạo, thực hiện được thao tác của từng màn hình (kiểm tra thủ công theo danh sách, ghi kết quả vào báo cáo).

---

## 6. Giai đoạn 5 — Tích hợp và kiểm thử đầu-cuối

### 6.1. Mục tiêu giai đoạn

Chứng minh toàn hệ thống hoạt động đúng khi chạy cùng nhau trên cấu hình gần với triển khai thật, và quy trình sao lưu/khôi phục sao lưu dùng được.

### 6.2. Gói việc

#### GD5-TICHHOP-01 — Môi trường tích hợp và hợp đồng liên module

- **Mục tiêu:** Kiểm tra mọi luồng liên module qua integration event.
- **Phạm vi:**
  1. Bộ test tích hợp chạy toàn bộ 8 module trong một host (Testcontainers cho PostgreSQL, Redis, MinIO, Mailpit, ClamAV) kiểm tra từng integration event có người nhận: phát → xử lý → trạng thái cuối đúng (ví dụ khóa tài khoản → phiên bị thu hồi, email gửi tới Mailpit, nhật ký an ninh có bản ghi).
  2. Test hợp đồng: schema JSON của mọi integration event được chụp lại (Verify); thay đổi schema làm test đỏ, buộc review tương thích ngược.
  3. Chạy compose staging trong CI: khởi động, chạy lệnh khởi tạo, gọi `/health/ready` của `api` và `bff`.
- **Phụ thuộc:** Giai đoạn 3 và 4 "Xong".
- **Mức model:** Tiêu chuẩn.

#### GD5-E2E-01 — Kịch bản Playwright cho luồng xác thực và an ninh

- **Mục tiêu:** Kiểm thử đầu-cuối luồng nhạy cảm qua BFF thật.
- **Phạm vi (mỗi mục là một tệp spec trong `e2e/<module-kebab>/`):**
  1. Đăng nhập mật khẩu + TOTP (sinh mã trong test); đăng xuất; cookie không đọc được bằng `document.cookie`; không có token trong `localStorage`/`sessionStorage`/response.
  2. Đăng ký và đăng nhập bằng passkey bằng virtual authenticator của Chromium.
  3. Đăng nhập bằng recovery code; tạo lại recovery code.
  4. Tạm khóa sau số lần sai; mở khóa bởi quản trị an ninh.
  5. Quên mật khẩu: lấy liên kết từ Mailpit API, đặt mật khẩu mới, dùng lại liên kết bị từ chối.
  6. Tài khoản quản trị chưa có MFA bị buộc đăng ký MFA.
  7. Mật khẩu hết hạn bị buộc đổi.
  8. Thu hồi phiên từ trình duyệt khác → trình duyệt kia bị đăng xuất.
  9. Quá thời gian không hoạt động → bị đăng xuất.
  10. Đặt lại MFA bởi quản trị an ninh → người dùng phải đăng ký lại.
- **Phụ thuộc:** `GD5-TICHHOP-01`.
- **Mức model:** Mạnh.

#### GD5-E2E-02 — Kịch bản Playwright cho quản trị và nghiệp vụ hệ thống

- **Mục tiêu:** Kiểm thử đầu-cuối các luồng quản trị, phân quyền theo phạm vi dữ liệu, dữ liệu cá nhân, tệp, nhật ký, cấu hình và i18n qua BFF thật.
- **Phạm vi (mỗi mục là một tệp spec):**
  1. Tạo vai trò, gán quyền hạn, phân công cho người dùng phạm vi `DonViVaCapDuoi` → người dùng thấy đúng menu và chỉ thấy dữ liệu trong cây đơn vị.
  2. Vi phạm tách nhiệm vụ bị chặn với thông báo đúng.
  3. Người dùng thiếu quyền hạn truy cập trực tiếp URL → trang `/tu-choi-truy-cap`; nhật ký an ninh có `TuChoiTruyCap`.
  4. Dữ liệu cá nhân hiển thị dạng che; người có `XemDayDu` xem được và nhật ký an ninh ghi nhận.
  5. Tải lên tệp hợp lệ → tải xuống được; tải lên tệp EICAR → bị cách ly, quản trị an ninh nhận thông điệp trong ứng dụng.
  6. Kiểm toán viên tra cứu, xuất nhật ký, kiểm tra toàn vẹn đạt; kiểm toán viên không thấy nút thay đổi dữ liệu ở bất kỳ màn hình nào.
  7. Cập nhật tham số hệ thống, nhập/xuất mục danh mục.
  8. Chạy ngay một tác vụ và xem lần chạy.
  9. Chuyển ngôn ngữ `vi` ↔ `en` trên toàn bộ màn hình chính: không còn khóa i18n thô hiển thị.
  10. Đồng ý và rút lại sự đồng ý xử lý dữ liệu cá nhân.
- **Phụ thuộc:** `GD5-TICHHOP-01`.
- **Mức model:** Tiêu chuẩn.

#### GD5-CI-01 — e2e trong CI

- **Mục tiêu:** Bộ e2e chạy tự động trên mọi PR và chặn merge khi đỏ.
- **Phạm vi:** Job `e2e` trong `ci-frontend.yml` dựng compose staging + Mailpit, chạy lệnh khởi tạo, chạy toàn bộ Playwright, lưu trace/video khi lỗi làm artifact; chạy trên mọi PR vào `main`.
- **Phụ thuộc:** `GD5-E2E-01`, `GD5-E2E-02`.
- **Nghiệm thu riêng:** Ba lần chạy liên tiếp trên cùng commit đều xanh (không test chập chờn).
- **Mức model:** Tiêu chuẩn.

#### GD5-SAOLUU-01 — Sao lưu và kiểm thử khôi phục sao lưu

- **Mục tiêu:** Base cung cấp script và quy trình; đơn vị triển khai vận hành.
- **Phạm vi:**
  1. Script trong `deploy/` sao lưu PostgreSQL (`pg_dump` định dạng custom, toàn bộ schema), kho tệp MinIO (`mc mirror`), khóa Data Protection và chứng thư ký token (nhắc rõ phải lưu nơi tách biệt); mã hóa bản sao lưu bằng công cụ được chọn có giấy phép mở.
  2. Script khôi phục sao lưu vào môi trường trống.
  3. Job CI định kỳ (hằng tuần) và thủ công: dựng hệ thống, tạo dữ liệu mẫu, sao lưu, xóa sạch, khôi phục, kiểm tra: đăng nhập được, số bản ghi từng bảng khớp, tải xuống tệp khớp `Hash`, `KiemTraToanVen` nhật ký đạt.
  4. Tài liệu vận hành: tần suất khuyến nghị, thời gian giữ bản sao lưu, mục tiêu RPO/RTO do đơn vị triển khai quyết định, kiểm thử khôi phục định kỳ.
- **Phụ thuộc:** `GD5-TICHHOP-01`.
- **Mức model:** Tiêu chuẩn.

### 6.3. Tiêu chí kết thúc giai đoạn 5

1. Mọi gói `GD5-*` "Xong"; job `e2e` là điều kiện bắt buộc của bảo vệ nhánh `main`.
2. Một lần chạy job sao lưu/khôi phục xanh được lưu làm bằng chứng cho ma trận cấp độ 3.

---

## 7. Giai đoạn 6 — Hardening bảo mật

### 7.1. Mục tiêu giai đoạn

Đánh giá có bằng chứng toàn bộ yêu cầu OWASP ASVS Level 2 thuộc phần ứng dụng, quét bằng công cụ, kiểm thử xâm nhập theo kịch bản, sửa toàn bộ phát hiện mức cao, và hoàn thiện tài liệu đối chiếu cấp độ 3 cho đơn vị triển khai.

### 7.2. Gói việc

#### GD6-ASVS-01 — Đánh giá theo OWASP ASVS Level 2

- **Mục tiêu:** Có kết luận kèm bằng chứng cho từng yêu cầu OWASP ASVS 5.0.0 Level 1 và Level 2 (ADR-0001) thuộc phần ứng dụng.
- **Phạm vi:**
  1. Với **mọi** yêu cầu Level 1 và Level 2 của OWASP ASVS 5.0.0 (ADR-0001 quyết định 1) trong ma trận ASVS: đánh giá lại trên mã hiện tại và ghi trạng thái theo tập của ADR-0001 quyết định 4 — Đáp ứng / Không áp dụng (kèm lý do) / Thuộc đơn vị triển khai; bằng chứng là đường dẫn tới test tự động, cấu hình, hoặc kết quả kiểm thử thủ công có bước tái hiện.
  2. Mỗi yêu cầu chưa đáp ứng sinh một phát hiện ghi vào `tien-do.md` mục 2.7 với mã `GD6-SUA-<số ba chữ số>` và được sửa trong giai đoạn này; dòng ma trận chỉ chuyển sang "Đáp ứng" khi phát hiện tương ứng "Xong".
- **Phụ thuộc:** Giai đoạn 5 "Xong"; ma trận ASVS (giai đoạn 1) đã được duyệt.
- **Nghiệm thu riêng:** Mọi dòng ma trận ASVS có trạng thái thuộc tập trên (không dòng rỗng, không dòng chưa đáp ứng); dòng "Đáp ứng" có ít nhất một bằng chứng truy được (ADR-0001 mục "Kiểm chứng tuân thủ"); mọi dòng "Không áp dụng" được agent quản lý duyệt lý do.
- **Mức model:** Mạnh.

#### GD6-QUET-01 — Quét bằng công cụ

- **Mục tiêu:** Phát hiện bí mật, lỗ hổng phụ thuộc, lỗi cấu hình container và lỗ hổng mã bằng công cụ tự động, chạy lặp lại được trong CI.
- **Phạm vi (mỗi công cụ một job CI hoặc lần chạy có báo cáo lưu làm artifact):**
  1. Bí mật trong mã và lịch sử git: Gitleaks.
  2. Lỗ hổng phụ thuộc: NuGetAudit, `npm audit`, OSV-Scanner.
  3. Image container và cấu hình compose/Dockerfile: Trivy.
  4. SAST: CodeQL cho C# và TypeScript nếu điều kiện giấy phép cho phép (CH-17); analyzer .NET đã bật ở giai đoạn 2.
  5. DAST: OWASP ZAP baseline scan trên BFF và API scan theo `/openapi/v1.json` của Api (môi trường staging, với phiên đăng nhập của tài khoản thử).
  6. SBOM CycloneDX cho backend và frontend, đính kèm mỗi bản phát hành.
- **Phụ thuộc:** Giai đoạn 5 "Xong".
- **Nghiệm thu riêng:** Không còn phát hiện mức High/Critical chưa xử lý; phát hiện được chấp nhận rủi ro có lý do và được chủ dự án duyệt (ghi nhật ký quyết định).
- **Mức model:** Mạnh.

#### GD6-PENTEST-01 — Kiểm thử xâm nhập theo kịch bản

- **Mục tiêu:** Tìm lỗ hổng mà test tự động và công cụ quét bỏ sót, bằng tấn công có chủ đích của một agent không tham gia viết mã.
- **Phạm vi:** Agent đối kháng (không tham gia viết mã giai đoạn 3–4) thực hiện và ghi kết quả từng kịch bản: IDOR trên mọi endpoint có `{id}` (đổi Id sang đối tượng ngoài phạm vi dữ liệu); leo thang quyền qua phân công vai trò; CSRF qua BFF; session fixation; dùng lại token/code/liên kết; brute force đăng nhập, TOTP, recovery code, quên mật khẩu; liệt kê tài khoản qua thông báo lỗi và thời gian phản hồi; tải lên tệp độc (polyglot, zip bomb, SVG có script, tên tệp path traversal); injection (SQL qua tham số `sort`/`q`, LDAP, header); XSS qua dữ liệu do người dùng nhập hiển thị ở màn hình quản trị và nội dung mẫu thông báo; open redirect qua `returnUrl`; rò rỉ thông tin qua ProblemDetails, log, OpenAPI ở production.
- **Phụ thuộc:** `GD6-QUET-01`.
- **Mức model:** Mạnh.

#### GD6-HARDENING-01 — Cấu hình triển khai an toàn

- **Mục tiêu:** Cấu hình mặc định của image và compose production an toàn theo nguyên tắc "mặc định an toàn" của ADR-0001.
- **Phạm vi:** Kestrel giới hạn kích thước request/header/thời gian; tắt Scalar, OpenAPI và trang lỗi chi tiết ở Production; HSTS (`max-age` ≥ 1 năm, `includeSubDomains`); role PostgreSQL tối thiểu quyền (role migration tách khỏi role ứng dụng, role ứng dụng không có `UPDATE`/`DELETE` trên bảng nhật ký); container chỉ đọc, không root, bỏ capability; secret chỉ qua biến môi trường/tệp secret; tài liệu chứng thư TLS và reverse proxy (đơn vị triển khai); xác minh lại header bảo mật và CSP trên compose production.
- **Phụ thuộc:** `GD6-ASVS-01`.
- **Mức model:** Mạnh.

#### GD6-CAPDO3-01 — Hoàn thiện ma trận đối chiếu cấp độ 3

- **Mục tiêu:** Đơn vị triển khai có tài liệu đối chiếu cấp độ 3 với bằng chứng thực tế cho phần base đáp ứng và hướng dẫn cụ thể cho các yêu cầu thuộc hạ tầng và quản lý do đơn vị triển khai thực hiện.
- **Phạm vi:** Cập nhật ma trận đối chiếu Nghị định 85/2016, Thông tư 12/2022/TT-BTTTT, TCVN 11930:2017 (tài liệu giai đoạn 1): mỗi yêu cầu thuộc phần ứng dụng có bằng chứng thực tế (test, cấu hình, ảnh chụp màn hình, báo cáo quét); mỗi yêu cầu thuộc hạ tầng/quản lý có hướng dẫn cụ thể cho đơn vị triển khai (việc cần làm, tài liệu base liên quan).
- **Phụ thuộc:** `GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`, `GD6-HARDENING-01`, `GD5-SAOLUU-01`.
- **Mức model:** Mạnh.

### 7.3. Tiêu chí kết thúc giai đoạn 6

1. Mọi gói `GD6-*` và mọi phát hiện `GD6-SUA-*` "Xong".
2. Báo cáo hardening gửi chủ dự án gồm: kết quả ASVS, báo cáo quét, kết quả pentest, ma trận cấp độ 3; chủ dự án duyệt trước khi sang giai đoạn 7.

---

## 8. Giai đoạn 7 — Đóng gói, template, module mẫu, tài liệu

### 8.1. Mục tiêu giai đoạn

Dự án mới tạo từ base chỉ cần thêm module nghiệp vụ; nâng cấp base không phải sửa mã của dự án.

### 8.2. Gói việc

#### GD7-GOI-01 — Package nội bộ

- **Mục tiêu:** Lõi (Building Blocks và 8 module hệ thống) được phát hành thành package có phiên bản để dự án sau tham chiếu và nâng cấp.
- **Phạm vi:**
  1. Đóng gói NuGet các project `BaseAuth.BuildingBlocks.*` và `BaseAuth.Modules.<8 module>.*` (giữ tên `BaseAuth`, DT-NET-10); SemVer; symbol package; SourceLink; phát hành lên GitHub Packages bằng `release.yml` khi tạo tag phiên bản.
  2. Phần frontend dùng chung (core, layout, shared, feature của 8 module) — hình thức phân phối theo CH-18.
  3. Ghi chú phát hành (thay đổi phá vỡ, hướng dẫn nâng cấp) cho mỗi phiên bản; quy tắc tương thích ngược của integration event và contract.
  4. Image `ghcr.io/huydev-vn/baseauth-api`, `ghcr.io/huydev-vn/baseauth-bff` gắn tag theo DT-TK-02 kèm SBOM.
- **Phụ thuộc:** Giai đoạn 6 "Xong".
- **Nghiệm thu riêng:** Một solution thử bên ngoài repo tham chiếu package đã phát hành, build và chạy được host với 8 module.
- **Mức model:** Tiêu chuẩn.

#### GD7-TEMPLATE-01 — Template `dotnet new`

- **Mục tiêu:** Tạo dự án mới chạy được ngay bằng một lệnh `dotnet new`.
- **Phạm vi:**
  1. Template sinh: `<TenDuAn>.slnx`, host `<TenDuAn>.Api`, `<TenDuAn>.Bff`, `<TenDuAn>.AppHost`, `<TenDuAn>.ServiceDefaults`, project test, frontend, `deploy/`, `.github/workflows/`, `docs/rules/` (bản sao `dat-ten.md`, `tu-dien-thuat-ngu.md` và tệp `tu-dien-thuat-ngu-du-an.md` khung có mục `## Tên dự án` điền sẵn).
  2. Tham số: `<TenDuAn>` (PascalCase, kiểm tra regex), các tùy chọn bật/tắt LDAP.
  3. Thay/giữ tên đúng DT-NET-10.
- **Phụ thuộc:** `GD7-GOI-01`.
- **Nghiệm thu riêng:** Job CI: `dotnet new` với `<TenDuAn>` = `DuAnThu` → build, test, lint, test kiến trúc, test từ điển, e2e đăng nhập đều xanh; kiểm tra thủ công danh sách thay/giữ của DT-NET-10.
- **Mức model:** Tiêu chuẩn.

#### GD7-MODULEMAU-01 — Module nghiệp vụ mẫu

- **Mục tiêu:** Ví dụ chuẩn cho dự án sau sao chép cách làm.
- **Phạm vi:** Một module nghiệp vụ (tên và thuật ngữ do chủ dự án chọn — CH-19) khai báo trong `tu-dien-thuat-ngu-du-an.md` của dự án thử, thể hiện đủ: CRUD đầy đủ động từ chuẩn; permission code và seed quyền hạn; phạm vi dữ liệu theo đơn vị; tệp đính kèm qua TepTin; gửi thông điệp qua ThongBao; một tác vụ nền; xuất Xlsx; nhật ký kiểm toán tự động; integration event tới một module hệ thống; màn hình danh sách/chi tiết/biểu mẫu; unit, integration, e2e test.
- **Phụ thuộc:** `GD7-TEMPLATE-01`; CH-19 có kết luận.
- **Mức model:** Tiêu chuẩn.

#### GD7-TAILIEU-01 — Tài liệu tạo dự án mới và vận hành

- **Mục tiêu:** Đội của dự án sau tạo dự án, thêm module, nâng cấp, triển khai và vận hành mà không cần hỏi đội base.
- **Phạm vi:** hướng dẫn tạo dự án từ template; thêm module nghiệp vụ (từng bước, theo module mẫu, gồm thêm thuật ngữ vào từ điển dự án); nâng cấp phiên bản base; cấu hình triển khai (biến môi trường, secret, chứng thư, LDAP); vận hành (khởi tạo, sao lưu, khôi phục sao lưu, xoay khóa, xử lý cảnh báo an ninh); tài liệu đối chiếu cấp độ 3 cho đơn vị triển khai (bản cuối của `GD6-CAPDO3-01`).
- **Phụ thuộc:** `GD7-MODULEMAU-01`.
- **Nghiệm thu riêng:** Một agent chưa từng tham gia dự án làm theo tài liệu tạo dự án mới và thêm một module CRUD đơn giản mà không cần hỏi thêm; mọi chỗ phải hỏi được bổ sung vào tài liệu.
- **Mức model:** Tiêu chuẩn.

### 8.3. Tiêu chí kết thúc giai đoạn 7

1. Mọi gói `GD7-*` "Xong".
2. Phát hành phiên bản `1.0.0` của package và image; chủ dự án duyệt bản phát hành.

## 9. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu: quy trình gói việc, cổng chất lượng, DoD-UC, DoD-MH, 65 gói việc giai đoạn 2 → 7 | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-28 | Đồng bộ với `00-nguyen-tac-lam-viec.md`, `kien-truc-backend.md`, `api.md`, ADR-0001 được viết sau bản 1.0: mức finding Chặn/Nên sửa/Góp ý; lệnh cổng chất lượng theo NTLV-BC-02; thêm CL-13 (NTLV-DOD-01); Mediator, outbox tự viết, Quartz.NET, ArchUnitNET đã chốt ở ADR-BE-03/04/08, KTB-TEST-01; idempotency lưu PostgreSQL (API-13); concurrency bằng `ETag`/`If-Match` (API-14, API-15) và mâu thuẫn mã HTTP ghi thành CH-20; migration production bằng bundle (KTB-DL-05); BFF theo KTB-BFF-01; ASVS 5.0.0 theo ADR-0001; bổ sung "Mục tiêu" cho mọi gói; thêm thứ tự ưu tiên nguồn khi mâu thuẫn | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Đồng bộ với `00-nguyen-tac-lam-viec.md` NTLV-RV-02, RV-03, RV-05: mức finding Chặn/Nghiêm trọng/Nhỏ (thay Chặn/Nên sửa/Góp ý), sắp lại bước mục 1.3 để bước 1/3/4 khớp chỗ rules dẫn chiếu; sửa đường găng (thiếu `GD2-BB-04`, `GD3-PHANQUYEN-01/02`, `GD3-DINHDANH-05/07`, `GD5-CI-01`, giai đoạn 7); sửa phụ thuộc ngược: kiểm tra hồ sơ người dùng của `XoaDonVi` chuyển sang `GD3-TOCHUC-02`, thu hồi token/phiên khi khóa/xóa/đặt lại mật khẩu tách thành handler ở `GD3-DINHDANH-03`, `GD3-DINHDANH-07`, nghiệm thu phía BFF chuyển sang `GD4-BFF-01`; thêm xử lý `DonViDaXoaIntegrationEvent` ở `GD3-PHANQUYEN-03`; thêm Id kiểu mạnh (ADR-0021) ở `GD2-BB-01`; thư viện giao diện theo CH-21 (ADR-0014 lệch quyết định đã chốt); dẫn chiếu ADR theo số (ADR-0005, ADR-0006); yêu cầu ADR cho mọi thư viện/công cụ mới (NTLV-GP-03); liệt kê tường minh phụ thuộc của `GD4-FE-05`; máy chủ LDAP cho test của `GD3-DINHDANH-09` chuyển thành CH-23 (giấy phép OpenLDAP không thuộc MIT/Apache/BSD) | Chờ chủ dự án duyệt |
