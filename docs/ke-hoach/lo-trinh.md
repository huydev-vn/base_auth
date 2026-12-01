# Lộ trình thực hiện

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | KH-LO-TRINH |
| Phiên bản | 1.7 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Phạm vi | Giai đoạn 2 → 7 |
| Đi kèm | [`tien-do.md`](./tien-do.md) (trạng thái gói, nhật ký quyết định mục 3, CH-* mục 4, ADR phụ thuộc mục 1.3); [`../rules/00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md) (NTLV-*); [`../rules/kien-truc-backend.md`](../rules/kien-truc-backend.md) (KTB-*, ADR-BE-*); [`../rules/api.md`](../rules/api.md); [`../rules/dat-ten.md`](../rules/dat-ten.md); [`../rules/tu-dien-thuat-ngu.md`](../rules/tu-dien-thuat-ngu.md); [`../rules/bao-mat.md`](../rules/bao-mat.md) (BM-*); [`../rules/csdl.md`](../rules/csdl.md) (CSDL-*); [`../tuan-thu/ma-tran-cap-do-3.md`](../tuan-thu/ma-tran-cap-do-3.md); [`../adr/`](../adr/) |

## 0. Quy ước đọc

- **LO-01** Công việc GĐ 2 → 7 chia thành **gói việc**: một agent viết mã, một agent khác review đối kháng; "Xong" khi qua mọi cổng mục 1.
- **LO-02** Mã gói `GD<giai đoạn>-<NHÓM>-<2 chữ số>`. Nhóm: `KHUNG`, `BB`, `KT`, `FE`, `CI`, `TK`, `KHOITAO`, 8 module `DINHDANH`/`PHANQUYEN`/`TOCHUC`/`NHATKY`/`CAUHINH`/`THONGBAO`/`TEPTIN`/`TACVUNEN`, `BFF`, `E2E`, `TICHHOP`, `SAOLUU`, `ASVS`/`QUET`/`PENTEST`/`CAPDO3`/`HARDENING`, `GOI`/`TEMPLATE`/`MODULEMAU`/`TAILIEU`.
- **LO-03** Mỗi gói có: **Phạm vi**, **Ngoài phạm vi** (khi cần), **Phụ thuộc** (gói "Xong" + ADR đã duyệt trước khi "Đang làm"), **Nghiệm thu riêng** (cộng vào cổng chung). Mức model: mục 1.4.
- **LO-04** Slice = `<ĐộngTừ><KháiNiệm>`; đường dẫn/HTTP method suy từ DT-API-01, DT-API-02 và bảng động từ `dat-ten.md` (`/api/v1/<module-kebab>/<khái-niệm>[/{id}[/<động-từ>]]`, `cua-toi` theo DT-API-10); chỉ ghi đường dẫn khi là ngoại lệ. `Khái niệm: A, B` = slice `AKháiNiệm`, `BKháiNiệm`. `A.B.{X,Y}` = permission code `A.B.X`, `A.B.Y`. **SKAN** = ghi `NhatKyAnNinh` với `LoaiSuKien` nêu.
- **LO-05** Mọi định danh lấy từ từ điển hoặc ghép theo `dat-ten.md`; thuật ngữ chưa có ghi "cần thuật ngữ — CH-xx"; gói **không được tự đặt tên**.
- **LO-06** "Permission code (đóng)" là danh sách đóng; đổi phải ghi nhật ký quyết định (`tien-do.md` mục 3) và được agent quản lý duyệt trước.
- **LO-07** "ADR" = tệp `docs/adr/` và `ADR-BE-*`. Gói dẫn ADR theo số khi có trong `../adr/README.md` mục 4; "ADR <chủ đề>" là ADR chưa có (theo dõi `tien-do.md` mục 1.3). Gói phụ thuộc ADR/tài liệu chưa duyệt giữ "Chưa bắt đầu".
- **LO-08** Mọi thư viện, package, công cụ, GitHub Action, image cơ sở (kể cả MailKit, Gitleaks, Trivy, OSV-Scanner, OWASP ZAP, CycloneDX) phải nằm trong bảng ADR-0007 hoặc có ADR riêng được duyệt **trước khi** gói "Đang làm" (NTLV-GP-03 mục 1, NTLV-CAM-12); lộ trình nêu tên không thay ADR.
- **LO-09** Ưu tiên khi mâu thuẫn (NTLV mục 0): quyết định đã chốt với chủ dự án → ADR đã duyệt → `docs/rules/` → lộ trình. Mô tả gói trái quy tắc thì theo quy tắc và báo agent quản lý; hai tài liệu quy tắc mâu thuẫn thì chờ kết luận (`tien-do.md` mục 4).
- **LO-10** "Contract cho module khác" = phương thức đọc `I<TenModule>Api` trong `*.Contracts` (KTB-GT-04), integration event (KTB-GT-06) hoặc port Foundation (KTB-GT-08); không kênh khác (KTB-GT-01). Tên phương thức theo `dat-ten.md`, KTB-AT-18.
- **LO-11** Gói frontend tuân thêm `kien-truc-frontend.md`; gói chạm xác thực/phiên/BFF tuân thêm `bao-mat.md` BM-XT-*, BM-PH-*, ADR-0005, ADR-0006; gói chạm nhật ký tuân tài liệu quy tắc nhật ký; gói chạm DB tuân `csdl.md`.
- **LO-12** Giá trị mặc định/ngưỡng an ninh (mật khẩu, tạm khóa, không hoạt động, thời gian phiên, phiên đồng thời, giữ nhật ký) lấy từ `ma-tran-cap-do-3.md` mục 5; chỉ chép con số khi cần nghiệm thu và phải trùng ma trận. Câu hỏi mở của ma trận: CH-28 → CH-48 ở `tien-do.md` mục 4.
- **LO-13** "Kho đối tượng" = máy chủ S3 SeaweedFS theo ADR-0013 QĐ 3, tên service/tài nguyên `kho-doi-tuong` (QD-025); mã chỉ dùng client S3 chuẩn `AWSSDK.S3`. "Cache" = Valkey theo ADR-0007 QĐ 5, tên service `valkey` (QD-025). Không dùng MinIO (image, SDK, `mc`, console) và Redis server ở gói nào; sao lưu kho đối tượng bằng công cụ tương thích S3 (`rclone`).

## 1. Quy trình chung

### 1.1. Vòng đời gói việc

| Trạng thái | Điều kiện vào | Ai chuyển |
|---|---|---|
| Chưa bắt đầu | Mặc định | — |
| Đang làm | Mọi gói "Phụ thuộc" "Xong"; ADR liên quan đã duyệt; agent viết mã được giao, tên ghi vào `tien-do.md` | Agent quản lý |
| Review | Agent viết mã tự đạt CL-01 → CL-08 trên nhánh gói, mở PR kèm báo cáo NTLV-BC-01 | Agent viết mã |
| Đang làm (quay lại) | Review có finding "Chặn"/"Nghiêm trọng" chưa đóng (NTLV-RV-05) | Agent review |
| Xong | Review duyệt ở bước 4 NTLV-RV-01; CI PR xanh; PR đã merge; `tien-do.md` cập nhật ngày xong + mã PR | Agent quản lý |

- **LO-14** Gói bị chặn (chờ CH, ADR, môi trường không kiểm chứng được theo NTLV-KK-06) giữ trạng thái hiện tại, ghi lý do ở cột "Ghi chú" `tien-do.md`; không có trạng thái "bị chặn".
- **LO-16** Nguyên tắc phân chia (QD-029, ma trận cấp độ 3 mục 2.5): yêu cầu nào cưỡng chế được trong ứng dụng thì base làm và có gói ở lộ trình; yêu cầu hạ tầng/quản lý thì đơn vị triển khai làm, base cung cấp tài liệu hướng dẫn (`GD5-SAOLUU-01`, `GD6-HARDENING-01`, `GD7-TAILIEU-01`).
- **LO-15** Trước lần push đầu lên `main` (sau khi chủ dự án duyệt rules) chỉ commit cục bộ; sau đó mỗi gói một nhánh `gd<số>/<nhom-viet-thuong>-<số thứ tự>` (vd `gd3/dinhdanh-01`) và một PR; cấm force push lên nhánh có PR mở và `main`. Gói lớn tách nhiều PR cùng mã gói; PR cuối mới chuyển "Xong".

### 1.2. Cổng chất lượng chung

Gói "Xong" khi đạt **tất cả**; "(khi có)" chỉ áp dụng khi gói có loại mã tương ứng.

| Mã | Tiêu chí | Kiểm chứng |
|---|---|---|
| CL-01 | Build backend sạch | `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` cho `0 Warning(s)`, `0 Error(s)` (NTLV-BC-02), `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`; không thêm chỉ thị chặn cảnh báo thiếu dòng ở sổ ngoại lệ NTLV mục 11 (ngoại lệ đặt tên: từ điển mục 7) |
| CL-02 | Test backend xanh | `dotnet test src/backend/BaseAuth.slnx -c Release` (unit, integration Testcontainers, kiến trúc, từ điển): thất bại = 0, bỏ qua = 0 (NTLV-BC-02, NTLV-CAM-02) |
| CL-03 | Test kiến trúc + từ điển xanh | `BaseAuth.ArchitectureTests` đạt toàn bộ (gồm `TuDienThuatNguTests`); từ GĐ 2 không thêm loại trừ |
| CL-04 | Định dạng backend | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` thoát 0 |
| CL-05 | Frontend build/lint/test (khi có) | Trong `src/frontend`: `npm ci`, script `build`, `lint` (angular-eslint, eslint-plugin-boundaries), `test` (Vitest, gồm `i18n.spec.ts`) — tên script chốt ở `GD2-FE-01` — cùng `node scripts/kiem-tra-tu-dien.mjs`, `npx prettier --check .`: lint 0 lỗi 0 cảnh báo, test thất bại = 0 bỏ qua = 0, build không cảnh báo (kể cả budget) |
| CL-06 | Không lỗ hổng phụ thuộc | Đúng ngưỡng và ngoại lệ ở NTLV-CAM-03 (mọi mức từ `low`, toàn cây kể cả `devDependencies`; ngoại lệ chỉ ở sổ NTLV mục 11, `NTLV-NL-*`); lệnh kiểm do `GD2-CI-01` dựng và NTLV-BC-02 liệt kê, không lặp ở đây (QD-023) |
| CL-07 | Giấy phép hợp lệ | Đúng ADR-0007: phụ thuộc trực tiếp (`PackageReference`/`GlobalPackageReference`, `dependencies`/`devDependencies`, `dotnet tool`, `uses:`, `FROM`) theo QĐ 1 + ngoại lệ có tên QĐ 3; gián tiếp trong sản phẩm phân phối theo tập G QĐ 2; công cụ build/test theo QĐ 4 kèm kiểm tra không lọt bundle; dịch vụ tiến trình riêng (`image:`, AppHost, Testcontainers) theo bảng QĐ 5; image cơ sở `FROM` theo tầng riêng QĐ 9 (không theo tập D); không gói thuộc danh sách cấm QĐ 6. Kiểm: job `GD2-CI-01` xanh + review thủ công `FROM`/`image:` |
| CL-08 | Độ phủ test | Độ phủ dòng (coverlet) `*.Domain`, `*.Application` gói chạm tới ≥ 80%; mọi use case đủ test theo DoD-UC. Đo/chặn ở `GD2-CI-01`; chỉ hạ bằng quyết định `tien-do.md` mục 3 có chủ dự án duyệt (NTLV-CAM-14) |
| CL-09 | Review đối kháng đạt | Mục 1.3, NTLV-RV-01 → 07: không còn finding "Chặn"/"Nghiêm trọng" chưa đóng (trạng thái cuối "Đã sửa" kèm SHA, "Đóng sau phản bác", "Đã phân xử" theo NTLV-RV-06); finding "Nhỏ" không sửa có lý do trong PR |
| CL-10 | CI PR xanh | Mọi job `ci-backend.yml`, `ci-frontend.yml` (khi có) đạt trên commit cuối |
| CL-11 | Tài liệu cập nhật | `tien-do.md` cập nhật; quyết định phát sinh ghi nhật ký; thuật ngữ mới (được duyệt) ở commit riêng đứng trước commit dùng nó (từ điển mục 6 bước 3) |
| CL-12 | Mã lỗi + khóa i18n đồng bộ (khi có) | Mọi mã lỗi, permission code, enum mới có khóa họ B ở `vi.json` và `en.json` (DT-I18N-03, 04) |
| CL-13 | DoD chung | Mọi dòng áp dụng của NTLV-DOD-01 đạt; dòng không áp dụng ghi "Không áp dụng" + lý do trong báo cáo NTLV-BC-01 |

### 1.3. Review đối kháng

Theo NTLV-RV-01 → 07; bổ sung (không thay thế) các bước sau. Số bước được NTLV dẫn (RV-02 → bước 1, RV-03 → bước 3, RV-05 → bước 4); **không đánh số lại**.

1. **Chọn reviewer:** phiên agent chưa viết mã cho gói, chỉ có diff, báo cáo NTLV-BC-01 và tài liệu dự án; mức model theo 1.4. Agent quản lý ghi tên phiên viết/review vào `tien-do.md` mục 2.
2. **Đối chiếu phạm vi:** đọc theo thứ tự mô tả gói → thay đổi từ điển → mã và test → CI; đối chiếu **từng dòng** Phạm vi với diff: dòng thiếu = Nghiêm trọng (NTLV-DOD-01 dòng 1, NTLV-RV-05); thành phần không truy được về Phạm vi = Chặn (NTLV-PV-01).
3. **Checklist an ninh** (bắt buộc với gói "Mạnh" và thay đổi chạm khu vực nhạy cảm ở gói "Tiêu chuẩn"): kiểm soát truy cập server cho mọi endpoint; IDOR (đổi Id sang đối tượng ngoài phạm vi, sang chủ thể khác ở `cua-toi`); rò bí mật/dữ liệu cá nhân vào log, response, ProblemDetails, nhật ký; so sánh bí mật thời gian hằng; lỗi không lộ stack trace, tên kiểu, SQL; race condition ở đổi trạng thái (khóa, thu hồi, dùng một lần); ghi số hiệu mục ASVS 5.0.0 đã đối chiếu (NTLV-BC-05, NTLV-RV-03 bước 6). Mỗi mục "Đạt" hoặc finding.
4. **Mức finding** (NTLV-RV-05): **Chặn** (sai yêu cầu, lỗ hổng, vi phạm quy tắc BẮT BUỘC), **Nghiêm trọng** (thiếu use case, thiếu test bắt buộc, thiếu mục DoD, sai ca biên), **Nhỏ** (vi phạm KHUYẾN NGHỊ). Chặn và Nghiêm trọng đóng trước merge (CL-09).
5. **Permission code:** đối chiếu "Permission code (đóng)" với hằng `<TenModule>QuyenHan`: thừa/thiếu = Chặn (LO-06).
6. **DoD theo loại:** use case với DoD-UC (1.5), màn hình với DoD-MH (1.6); mục không đạt = Nghiêm trọng, trừ mục an ninh BẮT BUỘC (DoD-UC 3, 6, 7, 8, 9; DoD-MH 3, 6) = Chặn.
7. **Ghi quyết định:** phân xử bất đồng (NTLV-RV-06) ảnh hưởng thiết kế/phạm vi/tài liệu ghi vào `tien-do.md` mục 3.

### 1.4. Mức model

- **Mạnh:** agent viết mã **và** review dùng model mạnh nhất hiện có; review bắt buộc chạy checklist 1.3 bước 3.
- **Tiêu chuẩn:** viết mã model tiêu chuẩn; review tiêu chuẩn hoặc mạnh hơn.
- Gói là **Mạnh** khi phạm vi có ít nhất một thành phần thuộc tiêu chí MM. Bảng thứ hai là **danh sách đóng**; cột "Mức model" ở `tien-do.md` mục 2 phải trùng nó; thêm gói/đổi phạm vi thì áp lại tiêu chí và sửa bảng cùng commit.

| Mã | Tiêu chí |
|---|---|
| MM-1 | Xác thực, phiên, token, MFA, BFF; kiểm soát an ninh phía trình duyệt (CSP, Trusted Types, CSRF, nơi giữ phiên) |
| MM-2 | Quyết định kiểm soát truy cập: policy permission code, phạm vi dữ liệu, cách ly theo chủ thể ở kênh khác `cua-toi` chuẩn (hub SignalR), giới hạn địa chỉ mạng quản trị, tách nhiệm vụ |
| MM-3 | Mật mã, khóa, bí mật: mã hóa trường, khóa Data Protection, chứng thư ký token, liên kết/token dùng một lần, mã hóa bản sao lưu |
| MM-4 | Nhật ký chống sửa đổi |
| MM-5 | Dữ liệu cá nhân: lưu, che, xem đầy đủ, đồng ý; thành phần giao diện quyết định hiển thị che/đầy đủ |
| MM-6 | Nội dung không tin cậy: tệp tải lên, nhập tệp, dựng HTML/văn bản gửi đi từ dữ liệu người dùng |
| MM-7 | Hạ tầng trong tiến trình `api`/`bff` mà mọi module phụ thuộc (Foundation, tác vụ nền chủ thể `HeThong`, tham số mang ngưỡng ma trận cấp độ 3) và cổng chất lượng tự động |
| MM-8 | Chuỗi cung ứng/môi trường chạy: lỗ hổng/giấy phép phụ thuộc, quyền token CI, ghim action, quyền tài khoản DB runtime, cấu hình container |
| MM-9 | Đánh giá an ninh và hardening (GĐ 6) |

| Mức | Gói (danh sách đóng) |
|---|---|
| Mạnh | `GD2-BB-01`, `GD2-BB-02`, `GD2-BB-03`, `GD2-BB-04`, `GD2-BB-06`, `GD2-BB-07`, `GD2-KT-01` (MM-7); `GD2-BB-05` (MM-2, MM-3, MM-5, MM-7); `GD2-CI-01`, `GD2-TK-01` (MM-8); `GD3-CAUHINH-01`, `GD3-TACVUNEN-01` (MM-7); `GD3-CAUHINH-02` (MM-6); `GD3-TOCHUC-01` (MM-2); `GD3-TOCHUC-02`, `GD3-TOCHUC-03` (MM-5); `GD3-NHATKY-01`, `GD3-NHATKY-02` (MM-4); `GD3-THONGBAO-01` (MM-3, MM-6); `GD3-THONGBAO-02` (MM-2); `GD3-THONGBAO-03` (MM-5); `GD3-TEPTIN-01` (MM-6); `GD3-PHANQUYEN-01`, `GD3-PHANQUYEN-02`, `GD3-PHANQUYEN-03` (MM-2); `GD3-DINHDANH-01` → `GD3-DINHDANH-09`, `GD3-KHOITAO-01` (MM-1, MM-3); `GD4-BFF-01`, `GD4-FE-01`, `GD4-FE-04` (MM-1); `GD4-FE-03`, `GD4-FE-05`, `GD4-FE-07` (MM-5); `GD5-E2E-01` (MM-1); `GD5-SAOLUU-01` (MM-3); `GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`, `GD6-HARDENING-01`, `GD6-CAPDO3-01` (MM-9) |
| Tiêu chuẩn | `GD2-KHUNG-01`, `GD2-KHUNG-02`, `GD2-KT-02`, `GD2-FE-01`; `GD3-TEPTIN-02`, `GD3-PHANQUYEN-04`; `GD4-FE-02`, `GD4-FE-06`, `GD4-FE-08`, `GD4-FE-09`, `GD4-FE-10`; `GD5-TICHHOP-01`, `GD5-E2E-02`, `GD5-CI-01`; `GD7-GOI-01`, `GD7-TEMPLATE-01`, `GD7-MODULEMAU-01`, `GD7-TAILIEU-01` |

*Kiểm chứng:* hợp hai dòng bảng thứ hai bằng đúng tập mã gói ở tiêu đề `####`, không mã nào ở cả hai dòng; mọi gói "Mạnh" ghi mã tiêu chí. Đổi phân loại ghi ở `tien-do.md` mục 3 (QD-015).

### 1.5. DoD use case backend (DoD-UC)

Mỗi use case ở "Phạm vi" của gói backend phải đạt toàn bộ:

1. Đủ thành phần slice theo `dat-ten.md` mục 6.3 (`Command`/`Query`, `Handler`, `Validator` khi có input, `Endpoint`).
2. Đường dẫn/HTTP method theo DT-API-01, 02; `operationId` = tên slice, tag = tên module (DT-API-09).
3. Endpoint yêu cầu **đúng một** permission code của gói (DT-QH-04); endpoint `cua-toi` chỉ yêu cầu chủ thể `NguoiDung` đã xác thực và lọc theo `IChuTheHienTai` (DT-API-10).
4. Validator kiểm mọi trường (bắt buộc, độ dài tối đa, định dạng, enum); không hợp lệ trả 400 ProblemDetails (RFC 9457) `code` = `HeThong.Request.KhongHopLe`, `errors` theo trường.
5. Mọi lỗi nghiệp vụ thuộc `<KhaiNiem>Errors`, mã theo DT-KHAC-01, có khóa i18n `loi.*` ở `vi.json`, `en.json`.
6. Command đổi dữ liệu nghiệp vụ tạo đúng một `NhatKyKiemToan` cho mỗi đối tượng bị tác động (hành động, loại đối tượng, đối tượng, giá trị cũ/mới đã che, kết quả, mã tương quan); use case SKAN tạo thêm `NhatKyAnNinh` với `LoaiSuKien` nêu.
7. Concurrency theo API-14, API-15: `PUT` (`CapNhat`) và `DELETE` dạng 3 (`Xoa`) bắt buộc `If-Match`; hành động dạng 4 `POST` trên một đối tượng (động từ đóng: `Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `KhoiPhuc`, `DatLaiMatKhau`, `DatLaiMfa`, `Gui`, `GuiLai`, `DanhDauDaDoc`, `ChayNgay`, `RutLai`) kiểm `If-Match` khi có; `GET` theo Id trả `ETag`. Mã HTTP thiếu/không khớp `428`/`412` (API-15, KTB-LOI-03); mã lỗi `HeThong.ConcurrencyToken.KhongHopLe` (thiếu), `HeThong.ConcurrencyToken.XungDot` (không khớp).
8. `POST` có động từ đầu slice thuộc API-13 (`Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`) bắt buộc `Idempotency-Key` đúng API-13 (gồm không lưu thân phản hồi chứa bí mật) bằng `GD2-BB-04`.
9. Query/command trên khái niệm có đơn vị áp dụng `PhamViDuLieu` theo `GD3-PHANQUYEN-03`; đối tượng ngoài phạm vi trả 404 với thao tác theo Id và không xuất hiện trong danh sách.
10. `Xoa` là xóa mềm (`DaXoa`, `ThoiDiemXoa`, `XoaBoiId`); danh sách mặc định không trả bản ghi đã xóa.
11. Test bắt buộc:
    - Unit handler: một ca thành công + một ca cho **mỗi** lỗi nghiệp vụ handler có thể trả.
    - Unit validator: một ca hợp lệ + ít nhất một ca không hợp lệ mỗi quy tắc.
    - Integration endpoint (Testcontainers PostgreSQL, Respawn, `BaseAuth.Api.IntegrationTests`, KTB-TEST-03): 401 chưa xác thực; 403 thiếu permission code + có `NhatKyAnNinh` `TuChoiTruyCap`; 400 không hợp lệ; mỗi lỗi nghiệp vụ đúng cặp (mã HTTP, `code`); thành công đúng mã và thân; bản ghi kiểm toán (mục 6); thiếu/cũ `If-Match` (mục 7); lặp `Idempotency-Key` (mục 8); lọc phạm vi (mục 9); `cua-toi`: chủ thể A không đọc/sửa dữ liệu B, `TaiKhoanDichVu` bị từ chối.
12. Kiểm chứng mục 6, 11 cần cài đặt thật module NhatKy: mọi gói GĐ 3 có use case DoD-UC phải có `GD3-NHATKY-01` "Xong" **trước khi sang "Review"** (trực tiếp hoặc bắc cầu). Không chấp nhận kiểm outbox hay cài giả port ghi sự kiện an ninh thay thế.

### 1.6. DoD màn hình frontend (DoD-MH)

1. Component đặt tên/thư mục theo `dat-ten.md` mục 12; standalone, `OnPush`, signals; không `zone.js`.
2. Kiểu dữ liệu từ `api.generated.ts` qua bí danh trong `*.model.ts` (DT-NG-04); không khai báo tay DTO.
3. Route có `data: { quyenHan: '<permission code>' }` + guard; menu chỉ hiện khi có quyền; nút hành động chỉ hiện khi có permission code của hành động.
4. Văn bản hiển thị là khóa i18n có ở `vi.json` và `en.json`; lỗi backend hiển thị bằng `loi.*` theo `code` ProblemDetails, lỗi theo trường gắn vào ô nhập.
5. Thời điểm hiển thị múi giờ `Asia/Ho_Chi_Minh` dạng `dd/MM/yyyy HH:mm` (`vi`); gửi backend ISO 8601 UTC.
6. Dữ liệu cá nhân hiển thị dạng đã che do backend trả; nút "xem đầy đủ" chỉ khi có quyền `XemDayDu` tương ứng.
7. Danh sách phân trang/sắp xếp/lọc qua `page`, `pageSize`, `sort`, `q` và tham số lọc API; trạng thái lọc phản ánh trên query string.
8. `Xoa`, `Khoa`, `ThuHoi`, `HuyKichHoat`, `DatLaiMfa`, `DatLaiMatKhau` có hộp thoại xác nhận.
9. Test Vitest + @testing-library/angular, API giả bằng MSW: hiển thị dữ liệu, ẩn/hiện nút theo quyền, lỗi trường từ ProblemDetails, gửi đúng request khi lưu.

## 2. Giai đoạn và phụ thuộc

| GĐ | Mục tiêu | Điều kiện bắt đầu | Bàn giao |
|---|---|---|---|
| 2 | Khung monorepo, Foundation, kiểm tra tự động, CI | Chủ dự án duyệt toàn bộ tài liệu GĐ 1; đã push đầu lên `main` | Solution build/test/lint xanh trên CI; mọi kiểm tra `dat-ten.md` mục 15 chạy được |
| 3 | 8 module backend lõi + dữ liệu khởi tạo | GĐ 2 "Xong" | API đủ use case 8 module, có test |
| 4 | BFF + frontend quản trị/tự phục vụ | `GD3-DINHDANH-03`, `-04`, `-07` "Xong" cho BFF; gói backend ở "Phụ thuộc" từng gói màn hình "Xong" | Ứng dụng chạy qua BFF trên Aspire |
| 5 | Tích hợp, e2e, sao lưu/khôi phục | GĐ 3, 4 "Xong" | e2e Playwright xanh trên CI; sao lưu/khôi phục kiểm thử được |
| 6 | Hardening ASVS L2, quét, đối chiếu cấp độ 3 | GĐ 5 "Xong" | Báo cáo ASVS, quét, ma trận cấp độ 3 có bằng chứng |
| 7 | Package nội bộ, template `dotnet new`, module mẫu, tài liệu | GĐ 6 "Xong" | Tạo dự án mới từ template, build/test xanh |

Đường găng: `GD2-KHUNG-01` → `GD2-BB-01` → `-02` → `-03` → `-07` → `-04` → `-05` → (GĐ 2 xong) → `GD3-PHANQUYEN-01` → `-02` → `-03` → `GD3-DINHDANH-01` → `-03` → `-04` → `-05` → `-06` → `-07` → `GD4-BFF-01` → `GD4-FE-01` → `-02` → `-04` → (GĐ 4 xong) → `GD5-TICHHOP-01` → `GD5-E2E-01` → `GD5-CI-01` → (GĐ 5 xong) → `GD6-QUET-01` → `GD6-PENTEST-01` → `GD6-CAPDO3-01` → (GĐ 6 xong) → `GD7-GOI-01` → `-TEMPLATE-01` → `-MODULEMAU-01` → `-TAILIEU-01`.

- **LO-16** Nhánh cùng độ dài (chậm một gói thì đường găng dời sang): `GD3-DINHDANH-01` → `-02` → `-04`; `GD3-PHANQUYEN-03` → `GD3-TOCHUC-02` → `-03` → `GD3-DINHDANH-04`; `GD4-FE-01` → `-03` → `-04`; `GD5-TICHHOP-01` → `GD5-SAOLUU-01` → `-02`; `GD6-ASVS-01` → `GD6-HARDENING-01` → `GD6-CAPDO3-01`.
- **LO-17** `GD3-NHATKY-01` bắt đầu cùng `GD3-PHANQUYEN-01` và phải "Xong" trước khi `GD3-PHANQUYEN-01` sang "Review" (DoD-UC 12). `GD3-DINHDANH-06` trên đường găng vì `GD3-DINHDANH-07` phụ thuộc nó (QD-017). `GD2-KT-01` ngoài đường găng nhưng phải "Xong" trước khi gói GĐ 3 đầu tiên sang "Review". Agent quản lý ưu tiên gói đường găng; gói khác chạy song song khi đủ phụ thuộc.

---

## 3. GĐ 2 — Khung, Foundation, CI

Dựng `src/backend`, `src/frontend`, `deploy/`, `docs/` thay scaffold `api/`, `client/`; Foundation; mọi kiểm tra tự động `dat-ten.md` mục 15 và từ điển mục 9; CI chặn PR vi phạm.

#### GD2-KHUNG-01 — Cấu trúc monorepo và cấu hình build

- **Phạm vi:** cấu trúc KTB-CAU-01 (`src/backend/{BaseAuth.slnx,Foundation,Modules,Hosts,tests}`, `src/frontend/`, `deploy/`, `.github/workflows/`, `README.md`; xóa `api/` ở gói này, `client/` ở `GD2-FE-01`); `global.json` SDK `10.0.401`, `rollForward: latestPatch`; `Directory.Build.props`: `net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`, `NuGetAudit=true`, `NuGetAuditMode=all`, `NuGetAuditLevel=low` (NTLV-CAM-03), `Deterministic=true`, `ContinuousIntegrationBuild` ở CI, `RestorePackagesWithLockFile=true`; `Directory.Packages.props`: `ManagePackageVersionsCentrally=true`, `CentralPackageTransitivePinningEnabled=true`, không `.csproj` nào ghi `Version=`/`VersionOverride` (KTB-AT-25); analyzer qua `GlobalPackageReference`: Meziantou.Analyzer, Roslynator.Analyzers, `Microsoft.CodeAnalysis.BannedApiAnalyzers` + `src/backend/BannedSymbols.txt` (KTB-AT-30 → 32), không dùng SonarAnalyzer.CSharp (CH-01 (B), 2026-11-30: ánh xạ rule Sonar NTLV mục 10 `S1135`, `S1134`, `S3717`, `S108`, `S2486` sang rule tương đương được phép); `.editorconfig` (`src/backend`, `src/backend/tests`) đúng `dat-ten.md` mục 15 (`IDE0130`, `IDE0161`, `IDE1006`, `CA1715`, `MA0048`, `RCS1161`, `CA1707`) + mức `error` cho rule NTLV mục 10; `.gitattributes` (LF trừ `*.cmd`, `*.bat`), `.gitignore` .NET + Node, `nuget.config` (nuget.org + GitHub Packages nội bộ, `packageSourceMapping`).
- **Phụ thuộc:** tài liệu GĐ 1 được duyệt; CH-01 (đã kết luận (B), 2026-11-30).
- **Nghiệm thu riêng:** lớp vi phạm cố ý (nhánh thử, không merge) làm build lỗi từng `IDE0130`, `IDE0161`, `MA0048`, `CA1707`, `RCS1161`; kết quả ghi vào PR.

#### GD2-KHUNG-02 — Host và .NET Aspire dev

- **Phạm vi:**
  1. `BaseAuth.AppHost` (KTB-BFF-02): `postgres` (db `baseauth-db`), `valkey` (Valkey, ADR-0007 QĐ 5; không image Redis server), `kho-doi-tuong` (SeaweedFS, S3, ADR-0013 QĐ 3, ghim phiên bản image; không image MinIO), `mailpit`, `clamav`, project `api`, `bff`, dev server Angular; `bff` tham chiếu `api` + dev server; `api` tham chiếu `baseauth-db`, `valkey`, `kho-doi-tuong`, `mailpit`, `clamav`; mọi image thuộc bảng ADR-0007 QĐ 5.
  2. `BaseAuth.ServiceDefaults` (KTB-BFF-03): OpenTelemetry (trace, metric, log), health `/health/live`, `/health/ready`, service discovery, resilience mặc định `HttpClient` (`Microsoft.Extensions.Http.Resilience`).
  3. `Api`, `Bff` chỉ gồm ServiceDefaults (đăng ký module tường minh thêm dần, ADR-BE-07).
  4. Tài liệu chạy dev trong `docs/` (một trang): Docker Desktop, lệnh AppHost, URL dashboard Aspire, Mailpit, endpoint S3 dev, lấy thông tin đăng nhập dev.
- **Phụ thuộc:** `GD2-KHUNG-01`; ADR-0007, ADR-0013, ADR-0019.
- **Nghiệm thu riêng:** unit test `DistributedApplicationTestingBuilder` liệt kê đúng tài nguyên + quan hệ tham chiếu; AppHost trên Windows: mọi tài nguyên "Running/Healthy"; `/health/ready` của Api 200 khi PostgreSQL và `valkey` sẵn sàng, 503 khi dừng PostgreSQL (ảnh chụp trong PR); test liệt kê image so bảng ADR-0007 QĐ 5 (không `minio/*`, không Redis server).

#### GD2-BB-01 — Foundation.Domain

- **Phạm vi:** `BaseAuth.Foundation.Domain` (KTB-BB-01): `Entity<TId>`, `AggregateRoot<TId>` (giữ domain event; tên thành viên theo `kien-truc-backend.md` mục 16 dòng 8), `ValueObject`, `DomainEvent`; `Result`, `Result<T>`, `LoiMien` bất biến (KTB-LOI-01; mã lỗi DT-KHAC-01; loại lỗi → mã HTTP theo KTB-LOI-03, enum theo mục 16 dòng 3; lỗi theo trường); interface cột kiểm toán + xóa mềm (`ThoiDiemTao`, `TaoBoiId`, `ThoiDiemCapNhat`, `CapNhatBoiId`, `DaXoa`, `ThoiDiemXoa`, `XoaBoiId`, `ConcurrencyToken`); `BaseAuth.Foundation.Contracts`: `IntegrationEvent` (Id, `ThoiDiemTao`, `CorrelationId`), `PagedResult<T>`, enum `LoaiChuThe`; thời gian dùng `TimeProvider` (KTB-AT-30 cấm `DateTime.UtcNow`…); Id kiểu mạnh `<KhaiNiem>Id` (`readonly record struct`, `dat-ten.md` mục 6.2), UUID v7 do ứng dụng sinh (ADR-0021), value converter ở `GD2-BB-03`.
- **Phụ thuộc:** `GD2-KHUNG-01`; bổ sung từ điển cho `kien-truc-backend.md` mục 16 dòng 3, 8 đã duyệt; ADR-0021.
- **Nghiệm thu riêng:** hai project không có `PackageReference` (KTB-BB-01); unit test `Result`/`LoiMien`/`ValueObject` (so sánh bằng, bất biến).

#### GD2-BB-02 — Foundation.Application và Contracts

- **Phạm vi:** `Mediator` (martinothamar, ADR-BE-03): project nguồn chỉ tham chiếu `Mediator.Abstractions`, chỉ host `BaseAuth.Api` tham chiếu `Mediator.SourceGenerator` (KTB-AT-24); pipeline behavior ghi log + FluentValidation (tên lớp theo mục 16 dòng 7); `IChuTheHienTai` (Id, loại chủ thể, kiểm permission code; chỉ abstraction, cài ở `GD2-BB-05`); interface handler integration event (KTB-OB-05), abstraction đưa event vào outbox (KTB-OB-01), ba port KTB-GT-08 (tên theo mục 16 dòng 6), `IModule` (tên, schema), `CacheKey.Tao` (DT-KHAC-08); kiểu phân trang/sắp xếp/lọc theo API-09, 10; Riok.Mapperly cấu hình chung (thuộc tính không ánh xạ là lỗi).
- **Phụ thuộc:** `GD2-BB-01`; bổ sung từ điển mục 16 dòng 6, 7 đã duyệt.
- **Nghiệm thu riêng:** Application chỉ có gói ở cột "Gói được tham chiếu" KTB-BB-01; không kiểu nào phụ thuộc `ClaimsPrincipal`, `HttpContext`, `IHttpContextAccessor` (KTB-AT-29); unit test pipeline: request không hợp lệ không tới handler.

#### GD2-BB-03 — Foundation.Infrastructure: lưu trữ, outbox, sự kiện

- **Phạm vi:**
  1. Lớp nền `DbContext` module + extension dùng chung (để `DinhDanhDbContext` kế thừa `IdentityUserContext`; KTB-DL-01, 02): schema riêng, `__ef_migrations_history` trong schema module, `UseSnakeCaseNamingConvention`, `ConcurrencyToken` → `xmin`, filter toàn cục `DaXoa == false`, enum → `text` + check constraint (DT-DB-09), `timestamptz` UTC.
  2. Interceptor `SaveChanges`: điền cột kiểm toán từ `IChuTheHienTai` + `TimeProvider`; `Remove` entity xóa mềm → cập nhật; phát domain event đồng bộ tối đa 5 vòng (KTB-DE-02); ghi outbox cùng lần lưu; thu thay đổi tạo sự kiện kiểm toán (cũ/mới theo thuộc tính, `Masking` cho dữ liệu cá nhân, không ghi mật khẩu/token/secret) vào outbox **cùng giao dịch** với thay đổi nghiệp vụ.
  3. Outbox/Inbox tự viết (ADR-BE-04, KTB-OB-01 → 05): bảng trong schema từng module; dịch vụ phát nền `FOR UPDATE SKIP LOCKED`, thử lại backoff lũy thừa có ngưỡng, Options `Foundation:Outbox:…`; wrapper handler ghi inbox + thay đổi nghiệp vụ một giao dịch. Bảng idempotency trong schema module sở hữu endpoint + kho cho filter `GD2-BB-04` (API-13 bước 4; tên bảng theo mục 16 dòng 2).
  4. Migration (KTB-DL-05): tự áp dụng khi khởi động chỉ ở Development và test; staging/production dùng EF migration bundle mỗi `DbContext` (sinh ở `release.yml`, `GD7-GOI-01`); tên migration theo `dat-ten.md` mục 6.3.
  5. Xuất mã lỗi, permission code, enum ra `src/frontend/src/app/core/api/ma-loi-quyen-han-gia-tri.generated.json` ở bước build (DT-I18N-03).
  6. Health check PostgreSQL và Valkey đăng ký vào `/health/ready` của host Api (KTB-BFF-03; chuyển từ `GD2-KHUNG-02` theo QD-032 (d)); Valkey chỉ kiểm khi cấu hình bật.
- **Phụ thuộc:** `GD2-BB-02`; bổ sung từ điển mục 16 dòng 1, 2, 4 đã duyệt; `csdl.md` đã duyệt.
- **Nghiệm thu riêng:** integration test Testcontainers với `DbContext` thử, đúng *Kiểm chứng* KTB-DL-02, KTB-OB-01, 03, 04, KTB-DE-02: (a) nghiệp vụ + outbox cùng commit/rollback; (b) dừng tiến trình giữa chừng vẫn phát sau khởi động lại; (c) hai instance phát song song: mỗi event mỗi handler đúng một lần; (d) giao hai lần chỉ xử lý một lần (inbox); (e) handler thất bại 2 lần rồi thành công: thử lại = 2; (f) xóa entity xóa mềm để lại `da_xoa = true`; (g) `ASPNETCORE_ENVIRONMENT=Production` trên DB trống: host không tạo bảng; (h) host Api: dừng container PostgreSQL → `/health/ready` trả 503, chạy lại → 200 (nghiệm thu còn thiếu của `GD2-KHUNG-02`).

#### GD2-BB-04 — Foundation.Api: pipeline HTTP

- **Phạm vi:**
  1. Đăng ký module tường minh (ADR-BE-07, KTB-HOST-01): `<TenModule>ModuleExtensions` với `Add<TenModule>Module(this IHostApplicationBuilder)`, `Map<TenModule>Endpoints(this IEndpointRouteBuilder)`; `IEndpoint`; nhóm `/api/v{version:apiVersion}`; `UseFoundation()` đúng thứ tự KTB-HOST-02.
  2. `Result` → HTTP (`ToHttpResult`) theo KTB-LOI-03 + `api.md` mục 3; ProblemDetails RFC 9457: `type` = `urn:baseauth:loi:<MaLoi>`, `code`, `traceId`, `correlationId`, `errors`; `IExceptionHandler` toàn cục không lộ stack trace, tên kiểu, SQL.
  3. `CorrelationIdMiddleware`: đọc/sinh `X-Correlation-Id`, gắn log scope, `Activity`, nhật ký, outbox; trả trong response.
  4. Endpoint filter `Idempotency-Key` đúng API-13 (UUID, khóa theo chủ thể, dấu vân tay SHA-256, lưu PostgreSQL cùng giao dịch qua kho `GD2-BB-03`, header `Idempotency-Replayed` — tên khai báo trong `HttpHeaderNames`, CH-27 (A) kết luận 2026-11-30, không lưu thân phản hồi chứa bí mật, giữ 24 giờ).
  5. Concurrency API-14, 15: `ETag` mạnh từ `xmin`, kiểm `If-Match` trong `UPDATE`; mã HTTP `428`/`412` theo API-15, KTB-LOI-03.
  6. Asp.Versioning URL segment `/api/v{major}`; `Microsoft.AspNetCore.OpenApi` sinh `/openapi/v1.json` (`operationId` = tên slice, tag = module); OpenAPI và Scalar (`/scalar`) chỉ map ở Development (KTB-HOST-02, API-20).
  7. JSON camelCase, enum chuỗi, ISO 8601 UTC có `Z` (DT-API-05, 08, API-11, 19).
  8. Rate limiting built-in: chính sách mặc định theo IP (mục 11) và theo chủ thể; chính sách riêng có tên cho đăng nhập và quên mật khẩu (giá trị qua Options); vượt giới hạn trả 429 ProblemDetails.
  9. `SecurityHeadersMiddleware`: mọi header bảo mật theo BM-HDR-01, đặt qua `OnStarting` theo KTB-HOST-02 bước 3.
  10. Hằng `HttpHeaderNames`, `ClaimNames` (DT-API-06, DT-KHAC-10, API-16); giới hạn kích thước request theo API-18.
  11. IP nguồn tin cậy (KTB-HOST-02 bước 1, BM-TQ-07): `UseForwardedHeaders` đứng đầu pipeline; `KnownProxies`, `KnownNetworks`, `ForwardLimit` qua Options Foundation, mặc định **rỗng**; ở triển khai Api chỉ tin địa chỉ mạng của BFF; xóa danh sách mặc định (loopback). Một thành phần dùng chung cấp IP đã xử lý cho rate limiting, nhật ký, `PhienDangNhap`, đồng ý xử lý dữ liệu, giới hạn mạng quản trị (BM-TQ-06, QD-028); không thành phần nào đọc trực tiếp `X-Forwarded-For`.
- **Phụ thuộc:** `GD2-BB-03`; `GD2-BB-07` (cấu trúc Foundation mới, QD-034); CH-27 (đã kết luận (A), 2026-11-30).
- **Nghiệm thu riêng:** integration test từng mục 2 → 11 trên endpoint thử theo *Kiểm chứng* KTB-HOST-02, KTB-LOI-03, API-13, API-15, BM-TQ-07; `/scalar`, `/openapi/v1.json` 404 khi `Production`; lỗi 500 có `X-Correlation-Id` + security header; mục 11: (a) nguồn ngoài danh sách proxy tin cậy kèm `X-Forwarded-For: 203.0.113.7` → IP ghi nhận là IP kết nối thật; (b) từ proxy tin cậy → IP là giá trị proxy ghi; (c) qua proxy tin cậy, hai IP nguồn khác nhau có bộ đếm rate limit riêng; (d) cấu hình mặc định rỗng thì `X-Forwarded-For` bị bỏ qua.

#### GD2-BB-05 — Foundation an ninh lõi

- **Phạm vi:** cài HTTP `IChuTheHienTai` từ claim BFF/OpenIddict (Infrastructure); `ClaimNames` gồm `loai_chu_the`, `don_vi_id` (DT-KHAC-10); `QuyenHanRequirement`, `QuyenHanPolicyProvider` (tên policy = permission code; quyền chủ thể qua port "tra mã quyền hạn hiệu lực" KTB-GT-08, PhanQuyen cài ở `GD3-PHANQUYEN-03`, GĐ này dùng cài giả chỉ trong project test); port phạm vi dữ liệu (KTB-GT-08: handler nhận tập đơn vị được phép, hoặc "toàn hệ thống", "chỉ cá nhân", để lọc truy vấn; cài thật ở `GD3-PHANQUYEN-03`); 403 ghi `LoaiSuKien.TuChoiTruyCap` qua port "ghi một sự kiện an ninh" (KTB-GT-08; cài thật ở `GD3-NHATKY-01`); `FieldEncryption`: value converter EF Core AES-GCM, khóa qua Data Protection (bảng `data_protection_keys`; khóa bảo vệ bằng chứng thư/khóa ngoài DB theo ADR), hỗ trợ xoay khóa (giải mã được dữ liệu khóa cũ); `Masking`: thuộc tính đánh dấu dữ liệu cá nhân + quy tắc che theo loại (email, số điện thoại, ngày sinh, họ tên) cho DTO, log (Serilog destructuring), nhật ký kiểm toán; port ký số (QD-029, CH-40; tên cần thuật ngữ — từ điển mục 6) ở `Foundation.Application`: ký và xác minh dữ liệu/tệp, **không** có cài đặt mặc định (dự án cài theo chứng thư số do cơ quan có thẩm quyền cấp).
- **Phụ thuộc:** `GD2-BB-04`; ADR-0023 quản lý/xoay vòng khóa đã duyệt (QD-032 (e); đang viết).
- **Nghiệm thu riêng:** unit test mã hóa → xoay khóa → giải mã; integration test đọc trực tiếp cột không thấy bản rõ; log Serilog của DTO chứa email chỉ có giá trị che; endpoint thử có policy trả 403 và tạo sự kiện an ninh khi thiếu quyền; port ký số: test dùng bản cài thử trong project test (ký rồi xác minh đúng, sửa 1 byte thì sai), host không đăng ký cài đặt thì lời gọi ký thất bại rõ ràng (không ký giả).

#### GD2-BB-06 — Quan sát, cache, tính năng

- **Phạm vi:** Serilog JSON ra console, enrich mã tương quan, chủ thể (Id, không tên), môi trường; log không chứa mật khẩu, token, API key, cookie, `Authorization` (bộ lọc theo tên thuộc tính); OpenTelemetry (`Meter`/`ActivitySource` theo DT-KHAC-09; OTLP qua section `OpenTelemetry`); HybridCache + Valkey (client `StackExchange.Redis`), `InstanceName` = `baseauth:`, khóa qua `CacheKey.Tao`, xóa theo tag; Microsoft.FeatureManagement (section `FeatureManagement`, hằng `<TenModule>FeatureFlag`); Polly v8 qua `Microsoft.Extensions.Http.Resilience` cho mọi `HttpClient` gọi ra ngoài (SMTP ở `GD3-THONGBAO-01`).
- **Phụ thuộc:** `GD2-BB-04`.
- **Nghiệm thu riêng:** log request có `CorrelationId` trùng header response; `Authorization` gửi lên không xuất hiện trong log; `MeterListener` thấy instrument đúng tên.

#### GD2-BB-07 — Chia thư mục Foundation + đổi tên

- **Phạm vi:** thực hiện ADR-0024, QD-034 trên mã nguồn (tài liệu đã sửa ở commit `docs(rules)` cùng ngày):
  1. Đổi tên `BaseAuth.BuildingBlocks.<Tang>` → `BaseAuth.Foundation.<Tang>` (project, assembly, namespace, thư mục `src/backend/Foundation/`, `BaseAuth.slnx`, `ProjectReference`, `packages.lock.json`); project test `BaseAuth.Foundation.<Tang>.UnitTests`; lớp/phương thức `BuildingBlocks*Extensions`, `AddBuildingBlocks`, `UseBuildingBlocks` → `Foundation*Extensions`, `AddFoundation`, `UseFoundation`; hằng khóa cấu hình `BuildingBlocks:` → `Foundation:` và `appsettings*.json` (DT-KHAC-06).
  2. Chia thư mục con theo KTB-CAU-03 cho `Domain`, `Application`, `Infrastructure`, `Api` (namespace theo DT-NET-02); `Contracts` giữ phẳng; gốc chỉ chứa tệp đạt điều kiện (a), (b) của KTB-CAU-03; tệp chưa khớp danh sách theo kết luận CH-50 (A: thư mục `Export/` cho `MaLoiQuyenHanGiaTriExporter`); project test theo CH-51, host theo CH-52.
  3. `src/backend/BuildingBlocks/Mapperly/MapperlyMacDinh.cs` → `BaseAuth.Foundation.Application/Mapping/`, `Compile Remove` trong project đó, sửa `Compile Include … Link` ở `src/backend/Directory.Build.targets`.
  4. Tệp chưa commit của `GD2-BB-04` (project `Foundation.Api`, tệp mới ở `Application`/`Infrastructure`, tệp thử ở `BaseAuth.Api.IntegrationTests`) chuyển theo cấu trúc mới, chỉ đưa vào trạng thái build được; **không** hoàn thiện hay sửa logic `GD2-BB-04`.
  5. Ngoài `src/backend`: `commitlint.config.mjs` (scope `foundation`), `.github/CODEOWNERS` (`/src/backend/Foundation/`), script/workflow trong `.github/` nhắc tên cũ, `src/backend/BannedSymbols.txt`, `.editorconfig` nếu có đường dẫn cũ; chú thích mã nhắc "BB"/`BuildingBlocks`.
  6. Test KTB-AT-45 trong `BaseAuth.ArchitectureTests`; cập nhật test hiện có dò tên project/thư mục cũ (`CauTrucMonorepoTests`, `CauTrucProjectTests`, `MapperlyBuildTests`).
- **Ngoài phạm vi:** đổi hành vi bất kỳ; hoàn thiện `GD2-BB-04` → `-06`; đổi tên nhánh `gd2/khung-building-blocks`.
- **Phụ thuộc:** `GD2-BB-03` (cùng nhánh/PR, như cách chấp nhận ở lô B, TDO-03); ADR-0024; CH-50, CH-51 cho phần tệp/thư mục liên quan.
- **Nghiệm thu riêng:** build, test (kể cả integration PostgreSQL thật), lint xanh như trước khi đổi; KTB-AT-45 đỏ khi thêm thư mục thử ngoài danh sách (nhánh thử, ghi kết quả vào báo cáo); `git grep -n -i -E "building[- ]?blocks?"` và `git grep -n -E "Bb[A-Z_]"` ngoài `docs/` chỉ còn tên nhánh lịch sử; `git diff -M --stat` cho thấy tệp được đổi tên/di chuyển, không viết lại nội dung ngoài namespace, `using`, tên tham chiếu.

#### GD2-KT-01 — Test kiến trúc và test từ điển backend

- **Phạm vi:** `BaseAuth.ArchitectureTests/TuDienThuatNgu/TuDienThuatNguTests.cs` (đọc từ điển hai tệp; kiểm bản thân từ điển mục 9.2, thuật toán kiểm định danh 9.3, phạm vi quét backend 9.4); KTB-AT-01 → 35 (`kien-truc-backend.md` mục 14) bằng công cụ KTB-TEST-01 (ArchUnitNET, `System.Xml.Linq` đọc `.slnx`/`.csproj`, reflection, Roslyn); `BannedSymbols.txt` cho KTB-AT-30 → 32; test quét chỉ thị chặn cảnh báo đối chiếu sổ ngoại lệ NTLV mục 11 (NTLV-CAM-03); test reflection DT-NET-01, 03, 04, 06, 07, 09, 10; DT-ANH-01, 02; DT-TRON-02 → 07; DT-QH-01 → 03; DT-KHAC-01 → 05, 07, 09, 10; DT-CHUYEN-07, 08; test duyệt `IModel` mọi `DbContext` (DT-DB-01 → 09) và đường dẫn tệp git theo dõi (DT-NEN-05); module thử chỉ có trong project test (không phân phối); mỗi quy tắc có ít nhất một ca "vi phạm phải bị bắt".
- **Phụ thuộc:** `GD2-BB-02`; chạy song song `GD2-BB-03` → `-06` nhưng phải "Xong" trước khi gói GĐ 3 nào sang "Review".
- **Nghiệm thu riêng:** bảng trong PR: từng mã `dat-ten.md` mục 15 phần backend và từng KTB-AT-01 → 35 → tên test; không thiếu quy tắc.

#### GD2-KT-02 — Test đặt tên endpoint và OpenAPI

- **Phạm vi:** `BaseAuth.Api.IntegrationTests` duyệt `EndpointDataSource` và `/openapi/v1.json` theo *Kiểm chứng* DT-API-01 → 10, DT-QH-04, DT-KHAC-06, DT-KHAC-11; test đọc `appsettings*.json` (DT-KHAC-06); khung `BaseAuth.Bff.IntegrationTests` (test cookie DT-KHAC-11 bật ở `GD4-BFF-01`).
- **Phụ thuộc:** `GD2-BB-04`, `GD2-KT-01`.
- **Nghiệm thu riêng:** như `GD2-KT-01` cho quy tắc HTTP.

#### GD2-FE-01 — Bộ khung frontend

- **Phạm vi:**
  1. Chuyển scaffold Angular 22.3 `client/` → `src/frontend/`, đổi tên tệp theo DT-NG-01, `schematics` sinh tên có hậu tố.
  2. Zoneless (`provideZonelessChangeDetection`), standalone, `core/`, `shared/`, `layout/`, `features/`.
  3. Thư viện giao diện Angular Material + `@angular/cdk` cùng phiên bản `@angular/core`, `@angular/material-date-fns-adapter` (locale `vi`), Tailwind CSS v4 (ADR-0014 đã chấp nhận, QD-026; theme Material bằng token cùng nguồn giá trị với token Tailwind, sắp cascade layer; thành phần thiếu dựng ở `shared/` ở `GD4-FE-03`; cấm `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui`), `@ngrx/signals` (ADR-0015), `@jsverse/transloco` (mặc định `vi`, có `en`), `date-fns`.
  4. Lint angular-eslint, `@typescript-eslint/naming-convention`, eslint-plugin-boundaries (`features` không import lẫn nhau; `shared` không import `features`; `core` không import `features`/`layout`), Prettier.
  5. `scripts/kiem-tra-tu-dien.mjs` (từ điển mục 9.5); `src/i18n.spec.ts` (DT-I18N-01 → 04).
  6. Vitest + @testing-library/angular, MSW; Playwright cài sẵn `e2e/` (chưa kịch bản).
  7. husky + lint-staged + commitlint (Conventional Commits) ở gốc repo.
  8. **Không thuộc gói này** (QD-033): cài `openapi-typescript` và script sinh `src/app/core/api/api.generated.ts` chuyển sang `GD4-FE-01` mục 9; gói này không thêm `openapi-typescript` vào `package.json`.
- **Phụ thuộc:** `GD2-KHUNG-01`; ADR-0014 (đã chấp nhận); ADR-0022 (đã chấp nhận 2026-11-30) chỉ ghi công cụ cho `GD4-FE-01`.
- **Nghiệm thu riêng:** CL-05 xanh; script kiểm `package.json` không có `primeng`, `@primeuix/`, `@primeng/`, `tailwindcss-primeui` và `@angular/material`, `@angular/cdk` trùng phiên bản `@angular/core` (PR thử thêm `primeng` làm job `dependency-allowlist` đỏ); import cố ý `features/a` → `features/b` (nhánh thử) làm lint lỗi; khóa i18n chỉ có ở `vi.json` làm `i18n.spec.ts` lỗi.

#### GD2-CI-01 — GitHub Actions

- **Phạm vi:**
  1. `ci-backend.yml`: restore (khóa `packages.lock.json`), build Release, test (Testcontainers trên runner Ubuntu), `dotnet format --verify-no-changes`, báo cáo độ phủ, kiểm lỗ hổng NuGet theo NTLV-CAM-03, kiểm giấy phép NuGet.
  2. `ci-frontend.yml`: `npm ci`, build, lint, Prettier check, Vitest, script kiểm lỗ hổng npm theo NTLV-CAM-03 (không lặp lệnh), kiểm giấy phép npm.
  3. `ci-common.yml` và `security-scheduled.yml` theo `git-ci.md` mục 3 (job `actionlint`, script kiểm DT-TK-01 → 04 và các job BB khác); `codeql.yml` chỉ theo CH-17.
  4. Bảo vệ nhánh `main` (yêu cầu PR, job CI đạt, cấm force push) — ghi thiết lập vào tài liệu vì chủ dự án thực hiện.
  5. Dependabot cho NuGet, npm, GitHub Actions; action bên thứ ba ghim SHA commit.
  6. `GITHUB_TOKEN` mặc định `contents: read`, mỗi job chỉ cấp thêm quyền cần.
  7. `SECURITY.md` ở gốc repo (QD-029, CH-48): phiên bản được hỗ trợ, báo cáo lỗ hổng riêng tư qua tính năng báo cáo lỗ hổng riêng tư của GitHub (ghi hướng dẫn bật vì chủ dự án thực hiện), thời hạn phản hồi (giá trị khởi tạo do agent quản lý đặt, chủ dự án sửa được); job `repo-settings` xác nhận tính năng đã bật.
- **Phụ thuộc:** `GD2-KHUNG-01`, `GD2-FE-01`.
- **Nghiệm thu riêng:** PR thử vi phạm từng nhóm (build, test, format, lint, từ điển, audit) làm job tương ứng đỏ; PR sạch xanh.

#### GD2-TK-01 — Docker và compose

- **Phạm vi:** `deploy/api.dockerfile`, `deploy/bff.dockerfile` đa giai đoạn (context = gốc repo, KTB-BFF-04): `bff.dockerfile` build frontend bằng Node 24, chép vào `wwwroot` của Bff; runtime ASP.NET Core 10 chiseled (image cơ sở theo ADR-0007 QĐ 9: `mcr.microsoft.com/dotnet/*` chiseled, Node chính thức cho giai đoạn build frontend; quét Trivy bắt buộc), user không root, hệ thống tệp chỉ đọc trừ thư mục tạm khai báo, không khai báo `HEALTHCHECK` (KTB-BFF-04), giám sát `/health/live`, `/health/ready` từ ngoài container; `deploy/compose.yaml`, `compose.staging.yaml`, `compose.production.yaml` (DT-TK-01, 02, 04): service `api`, `bff`, `postgres`, `valkey`, `kho-doi-tuong` (SeaweedFS), `clamav`, secret qua biến môi trường/tệp secret, không ghi cứng; job CI build image, kiểm tên/tag, push GHCR chỉ ở `release.yml` (`GD7-GOI-01`); script tạo bốn role DB (sở hữu, migration, ứng dụng, sao lưu; CSDL-26): role ứng dụng chỉ `SELECT`, `INSERT`, `UPDATE`, `DELETE` trên bảng schema module, không DDL (KTB-DL-06), không tách role theo module (QD-024); riêng `nhat_ky`: `REVOKE UPDATE, DELETE, TRUNCATE` cho role ứng dụng + trigger (NK-14); bổ sung dần khi module thêm schema.
- **Phụ thuộc:** `GD2-KHUNG-02`, `GD2-FE-01`, `GD2-CI-01`.
- **Nghiệm thu riêng:** `docker compose -f deploy/compose.yaml -f deploy/compose.staging.yaml up` trên Linux (runner CI) khởi động được, `/health/ready` của `api` 200; `docker inspect` cho `User` khác `root`/`0`; image `bff` có `wwwroot/index.html`.

### 3.3. Kết thúc GĐ 2

Mọi `GD2-*` "Xong"; trên `main` CI xanh, AppHost dev chạy được trên Windows, compose staging chạy được trên Linux; agent quản lý báo cáo chủ dự án: danh sách gói, quyết định phát sinh, câu hỏi mở còn lại.

---

## 4. GĐ 3 — Module backend lõi

8 module Clean Architecture, vertical slice, mỗi module một schema, liên module chỉ qua `*.Contracts` + integration event/outbox. Mỗi use case đạt DoD-UC.

Thứ tự: (1) song song khi GĐ 2 xong: `GD3-CAUHINH-01`, `GD3-TACVUNEN-01`, `GD3-TOCHUC-01`, `GD3-NHATKY-01`; (2) `GD3-PHANQUYEN-01` → `-02` → `-03`; `GD3-THONGBAO-01`; `GD3-TEPTIN-01`; `GD3-CAUHINH-02`; (3) sau `GD3-PHANQUYEN-03`: chuỗi `GD3-DINHDANH-*`, `GD3-TOCHUC-02`, `-03`, `GD3-PHANQUYEN-04`; (4) cuối: `GD3-KHOITAO-01`, `GD3-NHATKY-02`, `GD3-THONGBAO-02`, `-03`, `GD3-TEPTIN-02`.

#### GD3-CAUHINH-01 — Tham số hệ thống

- **Phạm vi:** tham số khai báo bằng `<TenModule>ThamSoHeThong` (DT-KHAC-02; kiểu, mặc định, giới hạn), đồng bộ vào `cau_hinh.tham_so_he_thong` khi khởi động (thêm mới, không ghi đè giá trị đã cấu hình, đánh dấu tham số không còn khai báo); ThamSoHeThong: LayDanhSach, Lay, CapNhat (kiểm `KieuDuLieu`, giới hạn; xóa cache; SKAN `ThayDoiThamSoHeThong`); contract đọc tham số cho module khác (HybridCache).
- **Permission code (đóng):** `CauHinh.ThamSoHeThong.{Xem,CapNhat}`.
- **Phụ thuộc:** GĐ 2.
- **Nghiệm thu riêng:** cập nhật xong, module khác đọc giá trị mới ở request kế tiếp; sai kiểu trả 400.

#### GD3-CAUHINH-02 — Danh mục và mục danh mục

- **Phạm vi:** danh mục khai báo trong mã/seed (DT-KHAC-03); seed `LoaiDonVi`, `ChucVu`; DanhMuc: LayDanhSach; MucDanhMuc: LayDanhSach (`/cau-hinh/danh-muc/{danhMucId}/muc-danh-muc`; lọc hiệu lực, cha), Lay, Tao (mã duy nhất trong danh mục, regex DT-KHAC-03; cha cùng danh mục, không chu trình), CapNhat (không đổi mã khi đang được tham chiếu, kiểm qua contract), Xoa (chặn khi còn mục con), KhoiPhuc, Xuat (Xlsx; ADR thư viện Xlsx: ClosedXML hoặc MiniExcel, NTLV-GP-03 mục 2), Nhap (Xlsx ≤ 5 MB, 10 000 dòng; kiểm toàn bộ trước, chỉ ghi khi không dòng lỗi; lỗi theo số dòng); contract kiểm tra mã mục hợp lệ.
- **Permission code (đóng):** `CauHinh.DanhMuc.Xem`, `CauHinh.MucDanhMuc.{Xem,Tao,CapNhat,Xoa,KhoiPhuc,Xuat,Nhap}`.
- **Phụ thuộc:** `GD3-CAUHINH-01`.
- **Nghiệm thu riêng:** tệp có một dòng lỗi thì không dòng nào được ghi; giá trị bắt đầu `=`, `+`, `-`, `@` khi xuất được thoát (formula injection).

#### GD3-TACVUNEN-01 — Lập lịch, thực thi, lịch sử lần chạy

- **Phạm vi:** Quartz.NET (ADR-BE-08), job store ADO.NET PostgreSQL cluster, bảng Quartz bằng `migrationBuilder.Sql` (KTB-DL-04), schema `tac_vu_nen`; nhiều instance: mỗi lần kích hoạt chạy một lần; khai báo (KTB-TV-01): `<Slice>Job` trong `M.Infrastructure/Jobs/`, hằng `MaTacVu` (DT-KHAC-05), cron mặc định, job chỉ gửi `<Slice>Command` qua `ISender`, ghi đè lịch qua Options `Modules:TacVuNen:...`; mỗi lần chạy ghi `tac_vu_nen.lan_chay` qua listener Quartz (mã tác vụ, bắt đầu/kết thúc, kết quả, lỗi đã che, chủ thể kích hoạt; KTB-TV-02: `LoaiChuThe.HeThong` theo lịch, chủ thể gọi `ChayNgay` khi chạy ngay); TacVu: LayDanhSach (mã, lịch chạy, lần chạy gần nhất, lần chạy kế tiếp), Lay (`/{ma}`), ChayNgay (`/tac-vu/{ma}/chay-ngay`; từ chối khi đang chạy); LanChay: LayDanhSach (lọc mã tác vụ, kết quả, `tuThoiDiem`/`denThoiDiem`), Lay.
- **Permission code (đóng):** `TacVuNen.TacVu.{Xem,ChayNgay}`, `TacVuNen.LanChay.Xem`.
- **Ngoài phạm vi:** sửa lịch qua giao diện; dashboard thư viện lập lịch (không mở ra ngoài).
- **Phụ thuộc:** GĐ 2.
- **Nghiệm thu riêng:** hai instance: một kích hoạt một bản ghi lần chạy; job ném exception thì `ThatBai` và lỗi không chứa chuỗi bí mật thử.

#### GD3-TOCHUC-01 — Đơn vị và cây đơn vị

- **Phạm vi:** `DonVi` (`DonViChaId`, `LoaiDonVi` mã mục danh mục, `DuongDanCay` kiểu cột theo ADR lưu cây đơn vị; một gốc duy nhất được seed); LayCayDonVi (`/to-chuc/cay-don-vi`; chỉ nhánh trong phạm vi dữ liệu); DonVi: LayDanhSach (lọc `donViChaId`, `loaiDonVi`, `q`), Lay, Tao (mã duy nhất; cha trong phạm vi), CapNhat (chuyển cha: cập nhật `DuongDanCay` cấp dưới một giao dịch, chặn chu trình), Xoa (chặn khi còn cấp dưới chưa xóa; không xóa gốc; phát `DonViDaXoaIntegrationEvent`; chặn khi còn hồ sơ người dùng — thêm ở `GD3-TOCHUC-02`), KhoiPhuc (cha chưa xóa); contract: tập Id cấp dưới (cache, xóa khi cây đổi), kiểm đơn vị thuộc cây con đơn vị khác.
- **Permission code (đóng):** `ToChuc.DonVi.{Xem,Tao,CapNhat,Xoa,KhoiPhuc}`.
- **Phụ thuộc:** GĐ 2; `GD3-CAUHINH-02` "Xong" trước khi sang "Review".
- **Nghiệm thu riêng:** cây 5 cấp × 1 000 đơn vị: chuyển nhánh 200 đơn vị cập nhật đúng `DuongDanCay`; truy vấn "đơn vị và cấp dưới" dùng chỉ mục (`EXPLAIN` không quét tuần tự toàn bảng).

#### GD3-TOCHUC-02 — Hồ sơ người dùng

- **Phạm vi:** `HoSoNguoiDung` (Id = `NguoiDungId`; `HoTen`, `ChucVu` (mã mục danh mục), `NgaySinh` mã hóa trường, `DonViCongTacId`, `NgonNgu`; tạo khi tạo người dùng theo CH-02); LayDanhSach (lọc đơn vị có/không cấp dưới, `q`; phạm vi dữ liệu; che), Lay (che), CapNhat (đổi đơn vị công tác chỉ sang đơn vị trong phạm vi; phát integration event để PhanQuyen xóa cache quyền); xem đầy đủ `ToChuc.HoSoNguoiDung.XemDayDu` + SKAN `XemDayDuDuLieuCaNhan` mỗi lần (hình thức theo CH-03); `cua-toi`: LayHoSoNguoiDungCuaToi (đầy đủ, không SKAN), CapNhatHoSoNguoiDungCuaToi (chỉ `HoTen`, `NgaySinh`, `NgonNgu`); xử lý event tài khoản đã xóa (xóa mềm hồ sơ) và khôi phục (`KhoiPhucTaiKhoan` ở `GD3-DINHDANH-01`; tên theo `dat-ten.md` mục 6.3); bổ sung điều kiện chặn `XoaDonVi` khi còn hồ sơ chưa xóa có `DonViCongTacId` là đơn vị này, kèm lỗi nghiệp vụ và test DoD-UC.
- **Permission code (đóng):** `ToChuc.HoSoNguoiDung.{Xem,XemDayDu,CapNhat}` (thêm `Tao` chỉ khi CH-02 kết luận ToChuc tạo hồ sơ qua API).
- **Phụ thuộc:** `GD3-TOCHUC-01`, `GD3-PHANQUYEN-03`, `GD3-THONGBAO-01`; CH-02, CH-03.
- **Nghiệm thu riêng:** cột `ngay_sinh` không thấy bản rõ; `Xem` không chứa ngày sinh đầy đủ; mỗi `XemDayDu` đúng một SKAN; ThongBao (cài thật) dựng thông điệp theo `NgonNgu` qua `IToChucApi`; `XoaDonVi` đơn vị còn hồ sơ trả lỗi nghiệp vụ.

#### GD3-TOCHUC-03 — Mục đích xử lý và đồng ý xử lý dữ liệu cá nhân

- **Phạm vi:** đáp ứng ghi nhận đồng ý theo Luật Bảo vệ dữ liệu cá nhân 2025 và NĐ 13/2023/NĐ-CP ở mức ứng dụng; `MucDichXuLy` (mã, nội dung, `PhienBan`; cập nhật nội dung tạo phiên bản mới, bản cũ giữ nguyên): LayDanhSach, Lay, Tao, CapNhat (tăng `PhienBan`; người đã đồng ý bản cũ phải đồng ý lại ở lần đăng nhập kế tiếp — cờ trong thông tin `cua-toi`); DongYXuLyDuLieu: LayDanhSach (lọc người dùng, mục đích, đã rút lại; phạm vi theo đơn vị công tác); `cua-toi`: LayDanhSachDongYXuLyDuLieuCuaToi (kèm mục đích đang chờ), TaoDongYXuLyDuLieuCuaToi (mục đích, phiên bản, `ThoiDiemDongY`, IP), RutLaiDongYXuLyDuLieuCuaToi (`.../{id}/rut-lai`; ghi `ThoiDiemRutLai`; phát integration event để module xử lý theo mục đích đó dừng).
- **Permission code (đóng):** `ToChuc.MucDichXuLy.{Xem,Tao,CapNhat}`, `ToChuc.DongYXuLyDuLieu.Xem`.
- **Ngoài phạm vi:** quy trình yêu cầu của chủ thể dữ liệu (xem, sửa, xóa, hạn chế xử lý) — chờ CH-04.
- **Phụ thuộc:** `GD3-TOCHUC-02`.
- **Nghiệm thu riêng:** bản ghi đồng ý không sửa nội dung sau khi tạo (chỉ thêm `ThoiDiemRutLai`); rút lại hai lần trả lỗi nghiệp vụ.

#### GD3-NHATKY-01 — Ghi nhật ký kiểm toán và an ninh chống sửa đổi

- **Phạm vi:**
  1. `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh` chỉ `INSERT`: trigger chặn `UPDATE`/`DELETE`/`TRUNCATE` (`migrationBuilder.Sql`, KTB-DL-04); tài khoản DB runtime chỉ `SELECT`, `INSERT` trên hai bảng (script cấp quyền trong `deploy/`, KTB-DL-06).
  2. `SoThuTu` tăng liên tục không khoảng trống mỗi bảng; `BanGhiTruocHash` = SHA-256 nội dung chuẩn hóa bản ghi trước, `Hash` bản ghi hiện tại; ghi tuần tự (khóa mức DB) để chuỗi không rẽ nhánh khi nhiều instance.
  3. Nhận sự kiện từ outbox mọi module (Inbox chống trùng); bản ghi gồm chủ thể Id/loại, IP, user agent, mã tương quan, thời điểm UTC, kết quả.
  4. `LoaiSuKien`, `MucDo` đúng từ điển mục 3.5 (mức mặc định: `KiemTraToanVenThatBai`, `TepCoMalware` = `NghiemTrong`; `TamKhoaTaiKhoan`, `TuChoiTruyCap` = `CanhBao`).
  5. Sự kiện `NghiemTrong` phát integration event để ThongBao cảnh báo chủ thể vai trò `QuanTriAnNinh` (mẫu do `GD3-THONGBAO-01` seed).
  6. Cài port "ghi một sự kiện an ninh" (KTB-GT-08) cho sự kiện không gắn giao dịch nghiệp vụ (vd `TuChoiTruyCap`); sự kiện gắn giao dịch đi qua outbox module phát; module khác không ghi trực tiếp schema `nhat_ky` (KTB-GT-02).
- **Phụ thuộc:** GĐ 2; tài liệu quy tắc nhật ký đã duyệt.
- **Nghiệm thu riêng:** `UPDATE`/`DELETE` bằng role ứng dụng bị từ chối; 1 000 sự kiện từ 4 luồng đồng thời: `SoThuTu` liên tục, chuỗi băm hợp lệ; giao lại không tạo bản ghi trùng.

#### GD3-NHATKY-02 — Tra cứu, xuất, kiểm tra toàn vẹn

- **Phạm vi:**
  1. LayDanhSachNhatKyKiemToan: lọc chủ thể, loại đối tượng, đối tượng, hành động, kết quả, mã tương quan, `tuThoiDiem`/`denThoiDiem`; bắt buộc khoảng thời gian tối đa 93 ngày mỗi truy vấn; kết quả có `MucDo` suy ra từ `KetQua` (`ThanhCong` → `BinhThuong`, `ThatBai` → `CanhBao`), không lưu cột, không vào chuỗi băm (QD-029, CH-39; `CD3-UD-13`).
  2. LayNhatKyKiemToan.
  3. XuatNhatKyKiemToan (`/xuat`): Csv/Xlsx cùng bộ lọc; chạy nền khi > 10 000 bản ghi, lưu qua TepTin, thông báo trong ứng dụng khi xong; có cột `MucDo` suy ra; ký tệp bằng port ký số khi dự án đã cài đặt (QD-029, CH-40); SKAN `XuatNhatKy`.
  4. KiemTraToanVenNhatKyKiemToan (`/kiem-tra-toan-ven`): kiểm `SoThuTu` liên tục + chuỗi băm trên khoảng chỉ định; trả số bản ghi đã kiểm, vị trí lỗi đầu tiên; thất bại → SKAN `KiemTraToanVenThatBai`.
  5. Bốn use case tương ứng cho nhật ký an ninh: LayDanhSachNhatKyAnNinh (`/nhat-ky/nhat-ky-an-ninh`; thêm lọc `loaiSuKien`, `mucDo`), LayNhatKyAnNinh, XuatNhatKyAnNinh, KiemTraToanVenNhatKyAnNinh.
  6. Tác vụ `KiemTraToanVenNhatKyJob` (mã `NhatKy.KiemTraToanVenNhatKy`) hằng ngày, kiểm phần phát sinh từ lần kiểm đạt gần nhất của cả hai bảng.
  7. Tham số `NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (mặc định theo ma trận cấp độ 3; không nhỏ hơn tối thiểu ma trận).
- **Permission code (đóng):** `NhatKy.NhatKyKiemToan.{Xem,Xuat,KiemTraToanVen}`, `NhatKy.NhatKyAnNinh.{Xem,Xuat,KiemTraToanVen}`.
- **Ngoài phạm vi:** chuyển nhật ký quá hạn sang lưu trữ ngoài — chờ CH-05.
- **Phụ thuộc:** `GD3-NHATKY-01`, `GD3-TACVUNEN-01`, `GD3-TEPTIN-01`, `GD3-CAUHINH-01`.
- **Nghiệm thu riêng:** sửa bản ghi bằng superuser DB (bỏ trigger) thì `KiemTraToanVen` báo đúng vị trí; xóa bản ghi báo khoảng trống `SoThuTu`; Csv thoát ký tự đầu `=`, `+`, `-`, `@`.

#### GD3-THONGBAO-01 — Mẫu thông báo, gửi email và SMS

- **Phạm vi:** mẫu khai báo trong `<TenModule>MauThongBao` (DT-KHAC-04) với tập `BienThayThe` hợp lệ; seed `vi`, `en` cho kênh `Email`, `Sms`, `TrongUngDung` của `DinhDanh.DatLaiMatKhau`, `DinhDanh.TaiKhoanDaBiKhoa`, `DinhDanh.XacNhanEmail`, `NhatKy.KiemTraToanVenThatBai`, `TepTin.TepCoMalware`; handler integration event (KTB-GT-06) dựng `ThongDiep` theo mẫu, ngôn ngữ người nhận (`HoSoNguoiDung.NgonNgu` qua `IToChucApi`), địa chỉ nhận từ `TaiKhoan` qua `IDinhDanhApi` (không lưu bản sao, chỉ `DiaChiNhan` lịch sử — KTB-GT-03); thông điệp chứa liên kết bí mật theo CH-22; `Email`: MailKit (MIT), Mailpit ở dev, HTML mã hóa giá trị biến, có bản văn bản thuần; `Sms`: `ISmsSender`, cài dev ghi log (che số), chỉ gửi tới số đã xác nhận; thử lại tối đa `ThongBao.ThongDiep.SoLanThuLaiToiDa`, giãn cách tăng dần, vượt thì `TrangThaiGui.ThatBai`; tác vụ `GuiThongDiepChuaGuiJob` (mã `ThongBao.GuiThongDiepChuaGui`) quét `ChuaGui` quá hạn; MauThongBao: LayDanhSach, Lay, CapNhat (chỉ tiêu đề, nội dung; từ chối biến ngoài tập khai báo), KichHoat, HuyKichHoat (`DinhDanh.DatLaiMatKhau`, `DinhDanh.XacNhanEmail` không được hủy).
- **Permission code (đóng):** `ThongBao.MauThongBao.{Xem,CapNhat,KichHoat,HuyKichHoat}`.
- **Phụ thuộc:** GĐ 2, `GD3-TACVUNEN-01`, `GD3-CAUHINH-01`; CH-22. `IDinhDanhApi`, `IToChucApi` chưa cài thật: test gói dùng cài giả trong project test; test cài thật thuộc nghiệm thu `GD3-DINHDANH-01` (địa chỉ nhận), `GD3-TOCHUC-02` (ngôn ngữ).
- **Nghiệm thu riêng:** Mailpit: email có biến đúng, `<script>` bị mã hóa; SMTP lỗi thì thử lại đúng số lần rồi `ThatBai`.

#### GD3-THONGBAO-02 — Thông điệp trong ứng dụng qua SignalR

- **Phạm vi:** `ThongBaoHub` tại `/hubs/thong-bao`, `IThongBaoClient.NhanThongDiep`; chỉ chủ thể `NguoiDung` đã xác thực; mỗi kết nối chỉ nhận thông điệp của chính người dùng; backplane qua Valkey (giao thức Redis) khi nhiều instance; `cua-toi`: LayDanhSachThongDiepCuaToi (lọc `daDoc`), DanhDauDaDocThongDiepCuaToi.
- **Phụ thuộc:** `GD3-THONGBAO-01`.
- **Nghiệm thu riêng:** B không nhận thông điệp của A; kết nối không xác thực bị từ chối.

#### GD3-THONGBAO-03 — Quản trị thông điệp

- **Phạm vi:** ThongDiep: LayDanhSach (lọc kênh, trạng thái gửi, người nhận, `tuThoiDiem`/`denThoiDiem`; `DiaChiNhan` che), Lay (nội dung mẫu `DinhDanh.DatLaiMatKhau`, `DinhDanh.XacNhanEmail` không hiển thị), GuiLai (chỉ `TrangThaiGui.ThatBai`; không gửi lại thông điệp chứa liên kết bí mật đã hết hạn).
- **Permission code (đóng):** `ThongBao.ThongDiep.{Xem,GuiLai}`.
- **Phụ thuộc:** `GD3-THONGBAO-01`.

#### GD3-TEPTIN-01 — Tải lên, quét malware, cách ly, tải xuống

- **Phạm vi:** TaiLenTep (`/tep-tin/tep/tai-len`): multipart, giới hạn `TepTin.Tep.KichThuocToiDaByte`, xác minh `ContentType` bằng magic bytes so danh sách cho phép trong `TepOptions`, làm sạch `TenGoc`, `ObjectKey` hệ thống sinh, `Hash` SHA-256, tệp mới `TrangThaiQuet.ChuaQuet` là tệp tạm tới khi gắn đối tượng sở hữu; quét bất đồng bộ ClamAV (clamd TCP): `AnToan`, `CoMalware`, `LoiQuet` (`CoMalware` → `CachLy` bucket cách ly + SKAN `TepCoMalware` + thông báo quản trị an ninh; `LoiQuet` → quét lại theo lịch, không cho tải xuống); TaiXuongTep (`/tep/{id}/tai-xuong`): chỉ `AnToan`, `Content-Disposition: attachment` tên mã hóa RFC 6266, `X-Content-Type-Options: nosniff`, kiểm quyền đối tượng sở hữu theo CH-06; Tep: LayDanhSach (lọc loại đối tượng, đối tượng, trạng thái quét), Lay, Xoa (xóa mềm siêu dữ liệu; đối tượng kho xóa bởi tác vụ dọn); contract gắn tệp tạm vào đối tượng sở hữu (`LoaiDoiTuong`, `DoiTuongId`) trong cùng luồng command của module đó.
- **Permission code (đóng):** `TepTin.Tep.{TaiLen,TaiXuong,Xem,Xoa}`.
- **Phụ thuộc:** GĐ 2, `GD3-CAUHINH-01`, `GD3-NHATKY-01`; CH-06.
- **Nghiệm thu riêng:** ClamAV + kho đối tượng: EICAR bị cách ly, tải xuống 404; `.exe` đổi đuôi `.pdf` bị từ chối; tệp vượt kích thước bị từ chối trước khi ghi toàn bộ vào bộ nhớ (stream); tên `../../a.txt` được làm sạch.

#### GD3-TEPTIN-02 — Dọn dẹp tệp tạm và tệp đã xóa

- **Phạm vi:** `DonDepTepTamJob` (mã `TepTin.DonDepTepTam`): xóa tệp tạm quá `TepTin.TepTam.ThoiGianGiuLaiGio` (siêu dữ liệu + đối tượng kho); `DonDepTepDaXoaJob` (mã `TepTin.DonDepTepDaXoa`): xóa đối tượng kho của tệp xóa mềm quá thời hạn giữ trong `TepOptions`.
- **Phụ thuộc:** `GD3-TEPTIN-01`, `GD3-TACVUNEN-01`.

#### GD3-PHANQUYEN-01 — Quyền hạn, nhóm quyền hạn, vai trò hệ thống

- **Phạm vi:**
  1. `DongBo` khi khởi động: đọc mọi `<TenModule>QuyenHan` trong `*.Contracts`, đồng bộ `phan_quyen.quyen_han`, `phan_quyen.nhom_quyen_han` (thêm mới, cập nhật tên hiển thị; quyền không còn trong mã bị đánh dấu, gỡ khỏi vai trò, SKAN `ThayDoiVaiTro`).
  2. Seed `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien`: `LaVaiTroHeThong = true`, `YeuCauMfa = true`, tập quyền đúng ma trận phân tách vai trò (tài liệu GĐ 1); tách nhiệm vụ mặc định: `KiemToanVien` xung đột với `QuanTriHeThong` và `QuanTriAnNinh`.
  3. LayDanhSachQuyenHan: nhóm theo nhóm quyền hạn, tên hiển thị theo khóa `quyenHan.*`.
- **Permission code (đóng):** `PhanQuyen.QuyenHan.Xem`.
- **Phụ thuộc:** GĐ 2.
- **Nghiệm thu riêng:** tập quyền ba vai trò hệ thống trùng ma trận (test đỏ khi lệch); đồng bộ hai lần không đổi dữ liệu.

#### GD3-PHANQUYEN-02 — Vai trò và quyền hạn của vai trò

- **Phạm vi:** VaiTro: LayDanhSach, Lay, Tao (mã theo DT-QH-03, duy nhất), CapNhat (vai trò hệ thống không đổi mã, không tắt `YeuCauMfa`), Xoa (không xóa vai trò hệ thống; chặn khi còn phân công hiệu lực), KhoiPhuc; VaiTroQuyenHan: LayDanhSach (`/vai-tro/{vaiTroId}/quyen-han`; quyền `PhanQuyen.VaiTro.Xem`), Gan (không gán vai trò hệ thống quyền ngoài ma trận; chặn vi phạm tách nhiệm vụ với phân công hiện có), HuyGan (`DELETE .../quyen-han/{quyenHanId}`); mọi thao tác ghi SKAN `ThayDoiVaiTro` và xóa cache quyền chủ thể liên quan (theo tag).
- **Permission code (đóng):** `PhanQuyen.VaiTro.{Xem,Tao,CapNhat,Xoa,KhoiPhuc}`, `PhanQuyen.VaiTroQuyenHan.{Gan,HuyGan}`.
- **Phụ thuộc:** `GD3-PHANQUYEN-01`.

#### GD3-PHANQUYEN-03 — Phân công vai trò, phạm vi dữ liệu, tách nhiệm vụ, đánh giá quyền

- **Phạm vi:**
  1. PhanCongVaiTro: LayDanhSach (lọc chủ thể, loại chủ thể, vai trò, đơn vị áp dụng, còn hiệu lực), Lay, Tao (`LoaiChuThe` chỉ `NguoiDung`/`TaiKhoanDichVu`; `DonViApDungId` bắt buộc với `DonVi`/`DonViVaCapDuoi`, rỗng với `CaNhan`/`ToanHeThong`; không trùng khoảng hiệu lực cùng chủ thể + vai trò + đơn vị — exclusion constraint DB; chặn vi phạm tách nhiệm vụ `PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu`; người thực hiện chỉ phân công trong phạm vi dữ liệu của mình, không tự phân công cho mình), CapNhat (cùng ràng buộc), Xoa (không xóa phân công `QuanTriAnNinh` cuối cùng còn hiệu lực); SKAN `ThayDoiPhanCongVaiTro` cho Tao/CapNhat/Xoa.
  2. Bộ đánh giá quyền: permission code hiệu lực = hợp các vai trò có phân công trong khoảng hiệu lực; tập đơn vị theo `PhamViDuLieu` (contract cây đơn vị ToChuc); cache theo chủ thể, xóa khi vai trò/phân công/cây đơn vị/đơn vị công tác đổi.
  3. Cài contract cấp quyền và phạm vi dữ liệu cho `QuyenHanPolicyProvider` và bộ lọc truy vấn Foundation; contract cho DinhDanh "chủ thể có vai trò yêu cầu MFA không"; `cua-toi`: LayDanhSachQuyenHanCuaToi.
  4. Xử lý `DonViDaXoaIntegrationEvent`: xóa cache quyền chủ thể có phân công áp dụng tại đơn vị đã xóa hoặc cấp trên; bộ đánh giá không đưa đơn vị đã xóa vào tập được phép; phân công không bị xóa tự động (khôi phục đơn vị thì có hiệu lực lại).
  5. Giới hạn địa chỉ mạng quản trị (QD-028; ma trận mục 5.5; BM-TQ-06): tham số `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` (hằng ở `PhanQuyenThamSoHeThong`, kiểu `VanBan`, mặc định rỗng = tắt; thuật ngữ `DanhSachDiaChiQuanTri`/`danh_sach_dia_chi_quan_tri` ở từ điển 3.3) và bộ kiểm giá trị khi cập nhật qua tham số hệ thống (mỗi mục là CIDR IPv4/IPv6 hợp lệ, tối đa 50 mục, từ chối danh sách loại địa chỉ của người đang cập nhật); đánh dấu **nhóm quản trị** trong mã (danh sách đóng permission code theo ma trận mục 5.5, test đối chiếu); bộ đánh giá quyền kiểm `DiaChiIp` đã xử lý proxy tin cậy (BM-TQ-07) khi endpoint đòi permission nhóm quản trị: danh sách khác rỗng và IP ngoài danh sách → `403` `HeThong.QuyenHan.TuChoiTruyCap` + SKAN `TuChoiTruyCap`; danh sách rỗng → không chặn; production để trống → log `Warning` khi khởi động; contract cho BFF đọc giá trị hiện hành (tên cần thuật ngữ).
  6. `XuatPhanCongVaiTro` (`/xuat`; QD-029, CH-42; `CD3-TC-19`): Csv/Xlsx qua TepTin cùng bộ lọc `LayDanhSach`: loại chủ thể, tên đăng nhập, trạng thái khóa/tạm khóa, đã bật MFA, `ThoiDiemTao`, `ThoiDiemKhoa`/`ThoiDiemXoa`, thời điểm đăng nhập gần nhất (qua `IDinhDanhApi`), đơn vị công tác (qua `IToChucApi`), vai trò, phạm vi dữ liệu, đơn vị áp dụng, khoảng hiệu lực; email/số điện thoại không đưa vào; không có cột "người quản lý" (ĐVTK bổ sung); chạy nền khi > 10 000 dòng; ghi nhật ký kiểm toán mỗi lần xuất.
- **Permission code (đóng):** `PhanQuyen.PhanCongVaiTro.{Xem,Tao,CapNhat,Xoa,Xuat}` (thêm `Xuat`, QD-029; gán `QuanTriAnNinh` ở ma trận mục 5.5).
- **Phụ thuộc:** `GD3-PHANQUYEN-02`, `GD3-TOCHUC-01`, `GD3-CAUHINH-01`, `GD3-DINHDANH-01`.
- **Nghiệm thu riêng:** test bảng bộ đánh giá: 4 giá trị `PhamViDuLieu` × (đơn vị áp dụng, cấp dưới, ngoài cây) × (trong hiệu lực, chưa đến, hết hiệu lực); đổi phân công có hiệu lực ở request kế tiếp (không chờ cache hết hạn); địa chỉ mạng quản trị: danh sách `203.0.113.0/24` → request từ `198.51.100.7` tới endpoint nhóm quản trị trả 403 và có sự kiện an ninh, từ `203.0.113.9` trả 200; danh sách rỗng không chặn; endpoint ngoài nhóm quản trị và `cua-toi` không bị chặn; `X-Forwarded-For` giả từ nguồn không tin cậy không vượt được (BM-TQ-07); cập nhật danh sách loại địa chỉ người cập nhật bị từ chối; xuất danh sách rà soát: đủ cột, không có email/số điện thoại, người không có `PhanQuyen.PhanCongVaiTro.Xuat` nhận 403.

#### GD3-PHANQUYEN-04 — Mục menu

- **Phạm vi:** mục menu seed theo khai báo trong mã (route, biểu tượng, thứ tự, cha, mã quyền cần); MucMenu: LayDanhSach, CapNhat (chỉ `Ten`, `ThuTu`, `BieuTuong`; không đổi đường dẫn và mã quyền); `cua-toi`: LayDanhSachMucMenuCuaToi (cây lọc theo quyền hiệu lực, bỏ nhánh rỗng).
- **Permission code (đóng):** `PhanQuyen.MucMenu.{Xem,CapNhat}`.
- **Phụ thuộc:** `GD3-PHANQUYEN-03`.

### 4.10. DinhDanh

Mọi gói `GD3-DINHDANH-*` dùng ASP.NET Core Identity (`TaiKhoan : IdentityUser<Guid>`) và OpenIddict, bảng thư viện trong schema `dinh_danh` (từ điển mục 7); giao diện đăng nhập tương tác theo ADR-0005, gói cung cấp backend cho cả hai cách.

#### GD3-DINHDANH-01 — Tài khoản và quản trị tài khoản

- **Phạm vi:**
  1. `TaiKhoan` = trường thư viện + `DaKhoa`, `LyDoKhoa`, `ThoiDiemKhoa`, `KhoaBoiId`, `ThoiDiemDoiMatKhau`, `YeuCauDoiMatKhau`; mật khẩu băm bằng hasher Identity (PBKDF2, vòng lặp tối thiểu theo khuyến nghị OWASP hiện hành, cấu hình được).
  2. LayDanhSachTaiKhoan: lọc đã khóa, tạm khóa, đã bật MFA, `q`; phạm vi theo đơn vị công tác qua contract ToChuc; email/số điện thoại che.
  3. LayTaiKhoan.
  4. Xem đầy đủ email/số điện thoại: `DinhDanh.TaiKhoan.XemDayDu`; SKAN `XemDayDuDuLieuCaNhan`; hình thức theo CH-03.
  5. TaoTaiKhoan: tên đăng nhập, email duy nhất; không nhận mật khẩu từ quản trị viên: gửi email liên kết đặt mật khẩu lần đầu có hạn (mẫu `DinhDanh.DatLaiMatKhau`); phát `TaiKhoanDaTaoIntegrationEvent`; tạo hồ sơ theo CH-02.
  6. CapNhatTaiKhoan: đổi email/số điện thoại đặt lại cờ đã xác nhận.
  7. XoaTaiKhoan: thu hồi mọi phiên và token; không xóa chính mình; không xóa tài khoản giữ phân công `QuanTriAnNinh` cuối cùng.
  8. KhoiPhucTaiKhoan: `YeuCauDoiMatKhau = true`.
  9. KhoaTaiKhoan: bắt buộc `LyDoKhoa`; thu hồi phiên/token; không khóa chính mình; gửi `DinhDanh.TaiKhoanDaBiKhoa`; SKAN `KhoaTaiKhoan`.
  10. MoKhoaTaiKhoan: gỡ `DaKhoa` và tạm khóa, đặt lại số lần sai; SKAN `MoKhoaTaiKhoan`.
  11. DatLaiMatKhauTaiKhoan: gửi liên kết đặt lại tới email tài khoản; quản trị không thấy/không đặt mật khẩu; thu hồi mọi phiên; SKAN `DatLaiMatKhau`.
  12. `XacNhanEmailCuaToi` (`POST /dinh-danh/cua-toi/email/xac-nhan`), `XacNhanSoDienThoaiCuaToi` (`POST /dinh-danh/cua-toi/so-dien-thoai/xac-nhan`; mã SMS, hạn ngắn, giới hạn số lần thử); bước yêu cầu gửi mã/liên kết theo CH-07.
  13. Contract email/số điện thoại đã xác nhận (ThongBao); phát `TaiKhoanDaKhoaIntegrationEvent`, `TaiKhoanDaXoa…`, event khôi phục (tên theo `dat-ten.md` 6.3).
  14. Thu hồi ở mục 7, 9, 11: gói này cập nhật security stamp + phát domain event cùng giao dịch; handler thu hồi refresh token/authorization OpenIddict ở `GD3-DINHDANH-03`, `PhienDangNhap` ở `GD3-DINHDANH-07`; ba gói chỉ đủ khi nghiệm thu thu hồi của hai gói đó đạt.
  15. Cột thời điểm đăng nhập gần nhất của `TaiKhoan` (QD-029, CH-41; tên cột cần thuật ngữ — từ điển mục 6), `NULL` khi chưa đăng nhập; `-04` cập nhật, `-07` dùng cho tác vụ khóa tài khoản không hoạt động; không trả ra API ngoài màn hình quản trị tài khoản.
- **Permission code (đóng):** `DinhDanh.TaiKhoan.{Xem,XemDayDu,Tao,CapNhat,Xoa,KhoiPhuc,Khoa,MoKhoa,DatLaiMatKhau}`.
- **Ngoài phạm vi:** tự đăng ký tài khoản (từ điển `DangKy`).
- **Phụ thuộc:** `GD3-PHANQUYEN-03`, `GD3-TOCHUC-01`, `GD3-THONGBAO-01`; CH-02, CH-03, CH-07, CH-22.
- **Nghiệm thu riêng:** sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan` security stamp đổi và domain event phát (token kiểm ở `-03`, phiên ở `-07`); liên kết đặt mật khẩu dùng lần hai và hết hạn bị từ chối; `TaoTaiKhoan`, `KhoaTaiKhoan` làm ThongBao (cài thật, Mailpit) gửi đúng địa chỉ đọc qua `IDinhDanhApi`.

#### GD3-DINHDANH-02 — Chính sách mật khẩu, đổi mật khẩu, quên mật khẩu

- **Phạm vi:**
  1. `ChinhSachMatKhau` một bản ghi: `DoDaiToiThieu` (≥ 8; mặc định theo ma trận cấp độ 3), độ phức tạp, `ChuKyDoiMatKhauNgay`, `SoMatKhauCuKhongDuocDungLai`, `SoLanDangNhapSaiToiDa`, `ThoiGianTamKhoaPhut`; validator Identity đọc chính sách này (không cấu hình cứng); độ dài tối đa ≥ 64 ký tự; chấp nhận mọi ký tự Unicode in được và khoảng trắng.
  2. Mật khẩu không thuộc danh sách phổ biến bị lộ (đóng gói kèm, không gọi dịch vụ ngoài), không chứa tên đăng nhập.
  3. LayChinhSachMatKhau (`GET /dinh-danh/chinh-sach-mat-khau`).
  4. CapNhatChinhSachMatKhau (`PUT /dinh-danh/chinh-sach-mat-khau`, không `{id}` — CH-08); từ chối giá trị yếu hơn ngưỡng ma trận cấp độ 3; SKAN `ThayDoiChinhSachMatKhau`.
  5. `LichSuMatKhau`: lưu băm khi đổi/đặt lại; chặn dùng lại theo `SoMatKhauCuKhongDuocDungLai`.
  6. Hết hạn (`ThoiDiemDoiMatKhau` + `ChuKyDoiMatKhauNgay` đã qua): bắt đổi trước khi cấp phiên.
  7. DoiMatKhauCuaToi (`POST /dinh-danh/cua-toi/doi-mat-khau`): cần mật khẩu hiện tại; thu hồi mọi phiên khác; cập nhật security stamp; SKAN `DoiMatKhau`.
  8. Quên mật khẩu (ẩn danh): yêu cầu liên kết theo tên đăng nhập/email — cùng phản hồi và thời gian xử lý tương đương dù tài khoản tồn tại hay không; rate limit riêng theo IP và theo định danh nhập; liên kết dùng một lần, hạn cấu hình (mặc định 30 phút); đặt mật khẩu mới qua liên kết; SKAN `DatLaiMatKhau`; đường dẫn/slice hai bước theo CH-09.
- **Permission code (đóng):** `DinhDanh.ChinhSachMatKhau.{Xem,CapNhat}`.
- **Phụ thuộc:** `GD3-DINHDANH-01`; CH-08, CH-09.
- **Nghiệm thu riêng:** quên mật khẩu có/không tồn tại giống hệt về mã HTTP và thân; mật khẩu thuộc danh sách lộ bị từ chối; dùng lại mật khẩu trong lịch sử bị từ chối.

#### GD3-DINHDANH-03 — Máy chủ OpenIddict và ứng dụng client OIDC

- **Phạm vi:**
  1. OpenIddict server: authorization code + PKCE (bắt buộc, chỉ `S256`) cho BFF (confidential client); refresh token xoay vòng (dùng lại token cũ thu hồi cả chuỗi); client credentials cho tài khoản dịch vụ theo CH-10; tắt implicit, password grant.
  2. Endpoint DT-API-07: `/connect/authorize`, `/connect/token`, `/connect/userinfo`, `/connect/logout`, `/connect/revoke`, `/connect/introspect`, `/.well-known/openid-configuration`, `/.well-known/jwks`.
  3. Khóa ký/mã hóa: chứng thư từ cấu hình triển khai (không dùng khóa phát triển ngoài Development); xoay khóa (khóa cũ còn trong JWKS tới khi token cũ hết hạn).
  4. Access token mặc định 5 phút; refresh token theo thời hạn phiên đăng nhập; claim `sub`, `loai_chu_the`, `don_vi_id` (DT-KHAC-10); không đưa danh sách quyền vào token.
  5. Api xác thực token bằng validation cục bộ (KTB-HOST-03); token phiên đã thu hồi hết hiệu lực trong thời hạn access token theo ADR-0005; mọi endpoint `/api/` yêu cầu xác thực trừ danh sách công khai DinhDanh khai báo trong lớp hằng (KTB-HOST-03).
  6. LayDanhSachUngDungClient.
  7. LayUngDungClient.
  8. TaoUngDungClient: secret ngẫu nhiên, hiển thị một lần, chỉ lưu băm; redirect URI `https` trừ Development, khớp chính xác.
  9. CapNhatUngDungClient.
  10. XoaUngDungClient: thu hồi mọi token của client; không xóa client BFF.
  11. KichHoatUngDungClient, HuyKichHoatUngDungClient.
  12. Seed client BFF từ cấu hình triển khai (client id, secret, redirect URI).
  13. Tác vụ `DonDepTokenHetHanJob` (mã `DinhDanh.DonDepTokenHetHan`).
  14. Handler domain event của `-01` (khóa, xóa, đặt lại mật khẩu): thu hồi mọi refresh token và authorization OpenIddict của tài khoản cùng giao dịch.
- **Permission code (đóng):** `DinhDanh.UngDungClient.{Xem,Tao,CapNhat,Xoa,KichHoat,HuyKichHoat}`.
- **Phụ thuộc:** `GD3-DINHDANH-01`, `GD3-TACVUNEN-01`; ADR-0005; CH-10.
- **Nghiệm thu riêng:** code không PKCE bị từ chối; code dùng hai lần bị từ chối và thu hồi token đã cấp; refresh token cũ dùng lại thu hồi cả chuỗi; redirect URI lệch một ký tự bị từ chối; sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan` refresh token cũ không đổi được access token mới.

#### GD3-DINHDANH-04 — Đăng nhập, đăng xuất, tạm khóa

- **Phạm vi:**
  1. Đăng nhập tên đăng nhập/email + mật khẩu: so sánh thời gian hằng; lỗi chung không phân biệt "sai tên"/"sai mật khẩu"; rate limit chính sách đăng nhập.
  2. Tạm khóa sau `SoLanDangNhapSaiToiDa` lần sai liên tiếp trong `ThoiGianTamKhoaPhut` phút; SKAN `TamKhoaTaiKhoan`; `DaKhoa` không đăng nhập được.
  3. Sau mật khẩu đúng: MFA nếu `DaBatMfa`; vai trò `YeuCauMfa` chưa bật MFA, hoặc tham số bắt buộc MFA cho mọi người dùng đang bật (mặc định tắt; QD-029, CH-46; mã tham số cần thuật ngữ) → bước đăng ký MFA bắt buộc trước khi cấp phiên; `YeuCauDoiMatKhau` hoặc hết hạn → bước đổi mật khẩu; có mục đích xử lý chờ đồng ý → bước đồng ý.
  4. Cấp phiên: tạo `PhienDangNhap`, `ThietBi` (`GD3-DINHDANH-07`), hoàn tất `/connect/authorize`; cập nhật thời điểm đăng nhập gần nhất (`-01` mục 15); SKAN `DangNhapThanhCong` (ghi cách thức: mật khẩu + TOTP, passkey, recovery code, LDAP) hoặc `DangNhapThatBai` (lý do nội bộ, không trả client).
  5. Đăng xuất: kết thúc phiên, thu hồi refresh token, `/connect/logout` với `post_logout_redirect_uri` đã đăng ký; SKAN `DangXuat`.
  6. Chống session fixation: định danh phiên mới sau đăng nhập; đổi mật khẩu/đặt lại MFA cập nhật security stamp, vô hiệu phiên cũ.
- **Permission code:** không (luồng ẩn danh/giao thức); đường dẫn/slice bước tương tác theo ADR-0005, CH-09.
- **Phụ thuộc:** `GD3-DINHDANH-02`, `-03`, `GD3-PHANQUYEN-03`, `GD3-TOCHUC-03`, `GD3-NHATKY-01`.
- **Nghiệm thu riêng:** code flow với client thử: đúng thứ tự bước bắt buộc; sai mật khẩu `SoLanDangNhapSaiToiDa` lần thì lần đúng kế tiếp vẫn bị từ chối tới hết tạm khóa (`FakeTimeProvider`).

#### GD3-DINHDANH-05 — MFA TOTP, recovery code, đặt lại MFA

- **Phạm vi:**
  1. DangKyTotpCuaToi (`/dinh-danh/cua-toi/totp/dang-ky`): hai bước — sinh khóa (URI `otpauth://` cho QR), xác nhận bằng một mã đúng mới bật; khóa lưu qua token store Identity (mã hóa Data Protection); SKAN `DangKyMfa`; chia slice theo CH-11.
  2. Xác minh TOTP khi đăng nhập: lệch tối đa ±1 bước 30 giây; một mã dùng một lần (lưu bước thời gian đã dùng gần nhất); giới hạn nhập sai (tính vào tạm khóa).
  3. HuyDangKyTotpCuaToi (`/totp/huy-dang-ky`): xác thực lại (mật khẩu hoặc yếu tố MFA còn lại); từ chối nếu vai trò yêu cầu MFA và là yếu tố cuối; SKAN `HuyDangKyMfa`.
  4. TaoLaiRecoveryCodeCuaToi (`/recovery-code/tao-lai`): 10 mã, hiển thị một lần, bộ cũ mất hiệu lực; tự sinh lần đầu khi bật MFA; SKAN `TaoLaiRecoveryCode`.
  5. Đăng nhập recovery code: mỗi mã một lần; thông báo trong ứng dụng khi còn ít hơn 3 mã.
  6. DatLaiMfaTaiKhoan (`DinhDanh.TaiKhoan.DatLaiMfa`): gỡ TOTP, passkey, recovery code; thu hồi mọi phiên; không trên chính mình; SKAN `DatLaiMfa`.
- **Permission code (đóng):** `DinhDanh.TaiKhoan.DatLaiMfa`.
- **Phụ thuộc:** `GD3-DINHDANH-04`; CH-11.
- **Nghiệm thu riêng:** TOTP đúng dùng lần hai trong cùng cửa sổ bị từ chối; recovery code dùng lần hai bị từ chối; khóa TOTP trong DB không ở bản rõ.

#### GD3-DINHDANH-06 — Passkey (WebAuthn)

- **Phạm vi:** dùng hỗ trợ passkey của Identity .NET 10; feature flag `DinhDanh.Passkey` (mặc định bật); DangKyPasskeyCuaToi (`/dinh-danh/cua-toi/passkey/dang-ky`): options (challenge ngẫu nhiên, RP ID = tên miền triển khai, `userVerification: required`) + xác minh attestation, tên gợi nhớ do người dùng đặt, SKAN `DangKyMfa`; LayDanhSachPasskeyCuaToi; HuyDangKyPasskeyCuaToi (`/passkey/{id}/huy-dang-ky`; cùng ràng buộc yếu tố cuối như TOTP; SKAN `HuyDangKyMfa`); đăng nhập passkey (không mật khẩu, tính là đã thỏa MFA) và passkey làm MFA sau mật khẩu; kiểm sign count, origin, RP ID, challenge dùng một lần.
- **Permission code:** không (tự phục vụ).
- **Phụ thuộc:** `GD3-DINHDANH-05`.
- **Nghiệm thu riêng:** authenticator giả lập: origin sai, challenge dùng lại đều bị từ chối.

#### GD3-DINHDANH-07 — Phiên đăng nhập, thiết bị, giới hạn phiên

- **Phạm vi:**
  1. `PhienDangNhap`: tài khoản, thiết bị, IP, thời điểm bắt đầu, `ThoiDiemHetHan`, `ThoiDiemThuHoi`, `ThuHoiBoiId`; liên kết refresh token/authorization OpenIddict và phiên BFF để thu hồi một nơi là hết hiệu lực mọi nơi.
  2. `ThietBi` nhận diện phía máy chủ qua user agent đã chuẩn hóa (không cookie thiết bị, BM-PH-09; không fingerprint xâm phạm riêng tư); thiết bị mới → thông điệp trong ứng dụng + email (mẫu — cần thuật ngữ, CH-12).
  3. Không hoạt động tối đa: tham số `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`; quá hạn thì `PhienDangNhap` hết hiệu lực, refresh token bị thu hồi (phía BFF: `GD4-BFF-01` mục 7). Thời gian tồn tại tối đa và giới hạn phiên đồng thời mỗi tài khoản (vượt thì thu hồi phiên cũ nhất) — tham số cần thuật ngữ, CH-13.
  4. `cua-toi`: LayDanhSachPhienDangNhapCuaToi (đánh dấu phiên hiện tại), ThuHoiPhienDangNhapCuaToi (`.../{id}/thu-hoi`; SKAN `ThuHoiPhienDangNhap`), LayDanhSachThietBiCuaToi. Quản trị: PhienDangNhap: LayDanhSach (lọc tài khoản, còn hiệu lực, IP; phạm vi dữ liệu), ThuHoi (SKAN `ThuHoiPhienDangNhap`); ThietBi: LayDanhSach (lọc tài khoản).
  5. Tác vụ `DonDepPhienDangNhapHetHanJob` (mã `DinhDanh.DonDepPhienDangNhapHetHan`).
  6. Thu hồi toàn bộ `PhienDangNhap` còn hiệu lực khi nhận domain event khóa/xóa/đặt lại mật khẩu (`-01`), đặt lại MFA (`-05`); thu hồi mọi phiên **khác** phiên hiện tại khi `DoiMatKhauCuaToi` (`-02`); mỗi phiên bị thu hồi ghi `ThuHoiBoiId` và SKAN `ThuHoiPhienDangNhap`.
  7. Vô hiệu hóa tài khoản không hoạt động (QD-029, CH-41; `CD3-TC-21`): tham số số ngày không đăng nhập tối đa (mặc định 45, ngưỡng 1–45; cần thuật ngữ); tác vụ nền hằng ngày (mã theo DT-KHAC-05, cần thuật ngữ) khóa (`DaKhoa`, `LyDoKhoa` hệ thống) `NguoiDung` có thời điểm đăng nhập gần nhất (hoặc `ThoiDiemTao` khi chưa đăng nhập) quá số ngày; thông báo trước 7 ngày qua ThongBao (mẫu cần thuật ngữ); không khóa tài khoản giữ phân công `QuanTriAnNinh` cuối cùng còn hiệu lực; thu hồi phiên/token như `KhoaTaiKhoan`; SKAN `KhoaTaiKhoan` với chủ thể `LoaiChuThe.HeThong`.
- **Permission code (đóng):** `DinhDanh.PhienDangNhap.{Xem,ThuHoi}`, `DinhDanh.ThietBi.Xem`.
- **Phụ thuộc:** `GD3-DINHDANH-04`, `-05`, `GD3-TACVUNEN-01`, `GD3-THONGBAO-02`; CH-12, CH-13.
- **Nghiệm thu riêng:** thu hồi phiên thì refresh token của phiên bị từ chối ngay ở request kế tiếp, access token đã cấp hết hiệu lực tối đa trong 5 phút (ADR-0005); vượt giới hạn đồng thời thì phiên cũ nhất bị thu hồi; sau `KhoaTaiKhoan`, `XoaTaiKhoan`, `DatLaiMatKhauTaiKhoan`, `DatLaiMfaTaiKhoan` không còn `PhienDangNhap` hiệu lực; sau `DoiMatKhauCuaToi` chỉ phiên hiện tại còn hiệu lực. Tài khoản không đăng nhập quá số ngày tham số bị khóa đúng lúc, được thông báo trước 7 ngày, không khóa quản trị an ninh cuối cùng (`FakeTimeProvider`). (Phiên BFF hết hiệu lực ngay kiểm ở `GD4-BFF-01`.)

#### GD3-DINHDANH-08 — Tài khoản dịch vụ và API key

- **Phạm vi:**
  1. LayDanhSachTaiKhoanDichVu.
  2. LayTaiKhoanDichVu.
  3. TaoTaiKhoanDichVu.
  4. CapNhatTaiKhoanDichVu.
  5. XoaTaiKhoanDichVu: thu hồi mọi API key.
  6. Ngừng/cho phép: cặp động từ theo CH-14 (`Khoa`/`MoKhoa` hoặc `KichHoat`/`HuyKichHoat`); SKAN `KhoaTaiKhoan` khi khóa.
  7. LayDanhSachApiKey (`GET /dinh-danh/tai-khoan-dich-vu/{taiKhoanDichVuId}/api-key`): chỉ `TienTo`, thời điểm tạo, `ThoiDiemHetHan`, `ThoiDiemThuHoi`.
  8. Tạo API key: ngẫu nhiên ≥ 256 bit, hiển thị một lần, lưu `Hash` SHA-256 + `TienTo`; bắt buộc `ThoiDiemHetHan` tối đa theo Options; SKAN `TaoApiKey`; dạng đường dẫn theo CH-15.
  9. ThuHoiApiKey (`POST /dinh-danh/api-key/{id}/thu-hoi`); SKAN `ThuHoiApiKey`.
  10. Xác thực API key: scheme riêng, so khớp băm thời gian hằng, chủ thể `TaiKhoanDichVu`, header theo CH-16, chỉ ở `BaseAuth.Api` (không qua BFF).
  11. Tài khoản dịch vụ không truy cập endpoint `cua-toi` và hub SignalR.
- **Permission code (đóng):** `DinhDanh.TaiKhoanDichVu.{Xem,Tao,CapNhat,Xoa}`, hai code ngừng/cho phép theo CH-14, `DinhDanh.ApiKey.{Xem,Tao,ThuHoi}`.
- **Phụ thuộc:** `GD3-DINHDANH-03`, `GD3-PHANQUYEN-03`; CH-14, CH-15, CH-16.
- **Nghiệm thu riêng:** API key hết hạn, đã thu hồi, của tài khoản dịch vụ bị khóa đều trả 401; giá trị API key không xuất hiện trong log và nhật ký.

#### GD3-DINHDANH-09 — Đăng nhập ngoài LDAP/AD (tùy chọn)

- **Phạm vi:** feature flag `DinhDanh.DangNhapLdap`, mặc định tắt; LDAP qua Options (LDAPS bắt buộc, kiểm chứng thư); bind bằng thông tin người dùng; liên kết `DangNhapNgoai` với tài khoản có sẵn theo tên đăng nhập (không tự tạo); `DaKhoa` vẫn bị chặn; vẫn áp MFA theo vai trò; chống LDAP injection: thoát ký tự đặc biệt theo RFC 4515; quản trị xem liên kết trong chi tiết tài khoản; gỡ liên kết: DangNhapNgoai: Xoa.
- **Permission code (đóng):** `DinhDanh.DangNhapNgoai.Xoa`.
- **Phụ thuộc:** `GD3-DINHDANH-05`; CH-23.
- **Nghiệm thu riêng:** container LDAP theo CH-23 (OpenLDAP dùng OpenLDAP Public License, ngoài MIT/Apache/BSD của quyết định đã chốt nên chủ dự án quyết): tên đăng nhập `*)(uid=*` không đăng nhập được; flag tắt thì luồng LDAP không tồn tại.

#### GD3-KHOITAO-01 — Dữ liệu khởi tạo và tài khoản quản trị đầu tiên

- **Phạm vi:** lệnh khởi tạo chạy một lần (tham số dòng lệnh host Api, không phải endpoint HTTP): migration, seed đơn vị gốc, danh mục, tham số, quyền hạn, vai trò hệ thống, mẫu thông báo, mục menu, client BFF; tạo tài khoản `QuanTriAnNinh` đầu tiên và một `QuanTriHeThong` khác (tách nhiệm vụ): mật khẩu tạm ngẫu nhiên in một lần trên console hoặc liên kết đặt mật khẩu qua email, `YeuCauDoiMatKhau = true`, bắt buộc đăng ký MFA ở lần đăng nhập đầu; chạy lại không tạo trùng, không ghi đè dữ liệu đã đổi, bị từ chối nếu đã có tài khoản giữ vai trò quản trị; mọi thao tác ghi nhật ký với chủ thể `LoaiChuThe.HeThong`. **Lệnh khẩn cấp** (QD-029, CH-45; cũng là tham số dòng lệnh host Api, không endpoint HTTP): khi không còn `QuanTriAnNinh` đăng nhập được, mở khóa và đặt lại MFA cho **một** tài khoản giữ `QuanTriAnNinh`, gửi liên kết đặt lại mật khẩu; ghi `MoKhoaTaiKhoan`, `DatLaiMfa` với chủ thể `LoaiChuThe.HeThong`; thông báo mọi `QuanTriAnNinh`, `KiemToanVien`; từ chối tài khoản không giữ `QuanTriAnNinh`.
- **Phụ thuộc:** mọi gói `GD3-*` khác "Xong" trừ `GD3-NHATKY-02`, `GD3-THONGBAO-03`, `GD3-TEPTIN-02`, `GD3-DINHDANH-09`.
- **Nghiệm thu riêng:** DB trống: chạy lệnh → đăng nhập được, bị buộc đổi mật khẩu và đăng ký MFA; chạy lần hai không đổi dữ liệu; lệnh khẩn cấp: tài khoản `QuanTriAnNinh` đang khóa và đã bật MFA → sau lệnh đăng nhập lại được sau khi đặt mật khẩu qua liên kết và đăng ký MFA mới, nhật ký an ninh có `MoKhoaTaiKhoan`, `DatLaiMfa` chủ thể hệ thống, hai loại người nhận có thông báo; chạy với tài khoản `QuanTriHeThong` bị từ chối.

### 4.12. Kết thúc GĐ 3

Mọi `GD3-*` "Xong"; mọi CH được gói GĐ 3 tham chiếu đã có kết luận; `/openapi/v1.json` đủ mọi endpoint mục 4, test DT-API, DT-QH xanh; tập permission code trong mã = đúng hợp các "Permission code (đóng)" GĐ 3 (test so sánh; đổi qua nhật ký quyết định); báo cáo kết thúc giai đoạn gửi chủ dự án.

---

## 5. GĐ 4 — BFF và Frontend

Trình duyệt chỉ nói chuyện với BFF; token không xuống trình duyệt; giao diện đủ mọi use case GĐ 3; mặc định `vi`, có `en`. Mỗi màn hình đạt DoD-MH.

#### GD4-BFF-01 — Host BFF

- **Phạm vi:**
  1. OIDC code flow + PKCE với OpenIddict (confidential client); `/bff/login`, `/bff/logout`, `/bff/session` (DT-API-07); `/bff/login` chỉ nhận `returnUrl` cục bộ.
  2. Cookie `__Host-baseauth-bff` (`HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`) chỉ chứa định danh phiên; access/refresh token lưu server (Valkey, mã hóa Data Protection).
  3. YARP (route/cluster khai báo trong mã bằng `LoadFromMemory`, địa chỉ qua service discovery — KTB-BFF-01) chuyển `/api/{**}` tới `BaseAuth.Api` kèm `Authorization: Bearer`, xóa header `Cookie`; tự làm mới access token trước khi hết hạn; `/api/**` không có phiên hợp lệ hoặc refresh thất bại trả 401 (không redirect) và kết thúc phiên BFF.
  4. Chống CSRF: cookie `__Host-baseauth-csrf` + header `X-CSRF-TOKEN` bắt buộc cho mọi request không phải `GET`/`HEAD`/`OPTIONS` tới `/api/` và `/bff/logout`; kiểm `Origin`/`Sec-Fetch-Site`.
  5. Chuyển tiếp `/hubs/{**}` kể cả WebSocket (`/hubs/thong-bao`); dev: route dự phòng tới dev server Angular (một origin).
  6. Tệp tĩnh Angular: `index.html` sinh nonce CSP mỗi request; CSP `default-src 'self'; script-src 'nonce-…' 'strict-dynamic'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; require-trusted-types-for 'script'`; header bảo mật như `GD2-BB-04`.
  7. Phiên BFF hết hiệu lực khi `PhienDangNhap` bị thu hồi hoặc quá thời gian không hoạt động (theo sự kiện hoặc mỗi request, ADR-0006).
  8. Thêm `X-Correlation-Id` nếu thiếu; rate limit tại BFF cho `/bff/login`.
  9. Giới hạn địa chỉ mạng quản trị (QD-028; BM-TQ-06): BFF lấy giá trị hiện hành của tham số `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` qua contract của `GD3-PHANQUYEN-03` (cache tối đa 60 giây); danh sách rỗng thì bỏ qua; khác rỗng và `DiaChiIp` (BM-TQ-07) ngoài danh sách thì chặn route giao diện quản trị và `/api/**` tới endpoint nhóm quản trị (danh sách đường dẫn khai báo trong mã, test đối chiếu nhóm quản trị): `403`, log `Warning` có `EventId` cố định (NK-06 mục 5); không lấy được giá trị thì từ chối các route đó (đóng); Api vẫn kiểm lại và là nơi quyết định cuối.
- **Phụ thuộc:** `GD3-DINHDANH-03`, `-04`, `-07`, `GD3-PHANQUYEN-03`; ADR-0006.
- **Nghiệm thu riêng:** `BaseAuth.Bff.IntegrationTests` theo *Kiểm chứng* KTB-BFF-01, KTB-AT-27: test cookie DT-KHAC-11; response BFF không chứa chuỗi access/refresh token (quét mọi header và thân); `POST /api/...` thiếu/sai `X-CSRF-TOKEN` trả 403 và Api giả (WireMock.Net) không nhận request; request hợp lệ tới Api giả có `Authorization: Bearer` và không `Cookie`; hai request `index.html` liên tiếp có nonce khác nhau, trùng nonce trong CSP; `returnUrl` tuyệt đối tới miền khác bị từ chối; sau khi `PhienDangNhap` bị thu hồi hoặc quá thời gian không hoạt động, `/api/...` kế tiếp với cookie phiên đó trả 401 và Api giả không nhận request.

#### GD4-FE-01 — Lõi frontend (core)

- **Phạm vi:**
  1. Trạng thái xác thực từ `/bff/session` (signal store `@ngrx/signals`); quyền từ `GET /api/v1/phan-quyen/cua-toi/quyen-han`; menu từ `.../cua-toi/muc-menu`.
  2. `withXsrfConfiguration({ cookieName: '__Host-baseauth-csrf', headerName: 'X-CSRF-TOKEN' })` (DT-API-06); interceptor gắn `X-Correlation-Id`, `Idempotency-Key` cho `POST`; 401 → `/bff/login`.
  3. ProblemDetails: `code` → khóa `loi.*`, `errors` → lỗi trường.
  4. Guard theo `data.quyenHan`; trang `/tu-choi-truy-cap`, `/khong-tim-thay`.
  5. Transloco `vi` mặc định, `en`; lưu lựa chọn vào `HoSoNguoiDung.NgonNgu` qua `cua-toi`.
  6. `DinhDangThoiDiemPipe` (`Asia/Ho_Chi_Minh`, `date-fns`) trong `core/thoi-diem/`; khi có thư mục này, đổi `test:tz` về đúng KTF-I18N-05 (chỉ chạy test `src/app/core/thoi-diem`, QD-032 (b)).
  7. Trusted Types policy duy nhất (nếu cần); DOMPurify chỉ khi bắt buộc hiển thị HTML (cần ADR theo NTLV-GP-03 mục 1 + nhật ký quyết định).
  8. SignalR (`@microsoft/signalr`) tới `/hubs/thong-bao` qua BFF, tự kết nối lại.
  9. Cài lại `openapi-typescript` (ghim `7.13.0`, `overrides` TypeScript theo ADR-0022 QĐ 2, 4) và script sinh `src/app/core/api/api.generated.ts` từ `/openapi/v1.json` (chỉ kiểu, không client; ADR-0022 `Đã chấp nhận` 2026-11-30, QD-033); chế độ `--kiem-tra` cho CI `api-client-sync`; cập nhật bản ghi đã có ở `thu-vien.md`. Chuyển từ `GD2-FE-01` mục 8.
- **Phụ thuộc:** `GD4-BFF-01`, `GD3-PHANQUYEN-04`.
- **Nghiệm thu riêng:** chạy với CSP của BFF không vi phạm CSP/Trusted Types (Playwright thu `securitypolicyviolation`).

#### GD4-FE-02 — Khung giao diện (layout)

- **Phạm vi:** `KhungUngDungComponent`, `MenuDieuHuongComponent` (cây menu đã lọc), `DauTrangComponent` (tên hệ thống, chuyển ngôn ngữ, chuông thông điệp có số chưa đọc, menu tài khoản: hồ sơ, đổi mật khẩu, MFA, phiên đăng nhập, đăng xuất), `CuoiTrangComponent`, `DuongDanDieuHuongComponent`; đáp ứng từ 360 px.
- **Phụ thuộc:** `GD4-FE-01`.

#### GD4-FE-03 — Thành phần dùng chung (shared)

- **Phạm vi:** bảng danh sách phân trang/sắp xếp/lọc gắn query string; hộp thoại xác nhận; ô chọn đơn vị dạng cây (`GET /api/v1/to-chuc/cay-don-vi`); ô chọn mục danh mục; tải lên tệp (hiển thị trạng thái quét); hiển thị dữ liệu che + nút xem đầy đủ theo quyền; hộp thoại bí mật một lần (API key, client secret, recovery code) có nút sao chép và cảnh báo không hiển thị lại.
- **Phụ thuộc:** `GD4-FE-01`.

#### GD4-FE-04 — Màn hình xác thực và tự phục vụ tài khoản

- **Phạm vi:** luồng đăng nhập theo ADR-0005: `/dang-nhap` (công khai), TOTP, passkey, recovery code, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc, đồng ý mục đích xử lý, `/dang-xuat`; quên mật khẩu, đặt mật khẩu qua liên kết (lần đầu, đặt lại); `/dinh-danh/cua-toi/...`: đổi mật khẩu, TOTP (QR, xác nhận, hủy), passkey (`navigator.credentials.create`, danh sách, hủy), tạo lại recovery code, phiên đăng nhập (danh sách, thu hồi), thiết bị, xác nhận email/số điện thoại; `/to-chuc/cua-toi/...`: hồ sơ (xem, cập nhật trường được phép), đồng ý xử lý dữ liệu (danh sách, đồng ý, rút lại); `/thong-bao/cua-toi/thong-diep`: danh sách, đánh dấu đã đọc, nhận mới qua SignalR.
- **Phụ thuộc:** `GD4-FE-02`, `-03`, `GD3-DINHDANH-05`, `-06`, `-07`, `GD3-TOCHUC-03`, `GD3-THONGBAO-02`.

#### GD4-FE-05 — Màn hình quản trị Định danh

- **Phạm vi:** tài khoản (danh sách, chi tiết, tạo, cập nhật, xóa, khôi phục, khóa có lý do, mở khóa, đặt lại mật khẩu, đặt lại MFA, xem đầy đủ email/số điện thoại, gỡ liên kết đăng nhập ngoài khi flag bật); chính sách mật khẩu (xem, cập nhật); phiên đăng nhập (toàn hệ thống, thu hồi); thiết bị; tài khoản dịch vụ (danh sách, chi tiết, tạo, cập nhật, xóa, ngừng/cho phép); API key (danh sách, tạo — hiển thị một lần, thu hồi); ứng dụng client OIDC (danh sách, chi tiết, tạo — secret hiển thị một lần, cập nhật, xóa, kích hoạt, hủy kích hoạt).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-DINHDANH-01`, `-02`, `-03`, `-05`, `-07`, `-08`; gỡ liên kết đăng nhập ngoài thêm `GD3-DINHDANH-09` (chưa "Xong" thì phần này tách PR sau cùng mã gói và gói chưa "Xong").

#### GD4-FE-06 — Màn hình quản trị Phân quyền

- **Phạm vi:** vai trò (danh sách, chi tiết, tạo, cập nhật, xóa, khôi phục); quyền hạn của vai trò (cây theo nhóm, gán, hủy gán); phân công vai trò (danh sách lọc chủ thể/vai trò/đơn vị, tạo, cập nhật, xóa; chọn phạm vi dữ liệu và đơn vị áp dụng; hiển thị lỗi vi phạm tách nhiệm vụ); danh sách quyền hạn; mục menu (cây, cập nhật tên/thứ tự/biểu tượng); nút xuất danh sách rà soát tài khoản và quyền ở màn hình phân công vai trò (theo bộ lọc hiện hành, cần `PhanQuyen.PhanCongVaiTro.Xuat`; QD-029, CH-42).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-PHANQUYEN-04`.

#### GD4-FE-07 — Màn hình quản trị Tổ chức

- **Phạm vi:** cây đơn vị (xem dạng cây, tạo, cập nhật, chuyển đơn vị cha, xóa, khôi phục); hồ sơ người dùng (danh sách lọc theo đơn vị, chi tiết, cập nhật, xem đầy đủ); mục đích xử lý (danh sách, tạo, cập nhật tạo phiên bản mới); danh sách đồng ý xử lý dữ liệu; màn hình "người dùng" gộp tài khoản + hồ sơ theo CH-02.
- **Phụ thuộc:** `GD4-FE-03`, `GD3-TOCHUC-03`.

#### GD4-FE-08 — Màn hình Nhật ký

- **Phạm vi:** nhật ký kiểm toán và an ninh (danh sách với bộ lọc đầy đủ của API, chi tiết cũ/mới dạng so sánh, xuất, kiểm tra toàn vẹn + kết quả); chỉ đọc, không nút sửa/xóa.
- **Phụ thuộc:** `GD4-FE-03`, `GD3-NHATKY-02`.

#### GD4-FE-09 — Màn hình Cấu hình

- **Phạm vi:** tham số hệ thống (danh sách, cập nhật với ô nhập theo `KieuDuLieu`); nhóm "địa chỉ mạng quản trị" ở màn hình tham số (QD-028; BM-TQ-06): sửa `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` bằng ô nhập danh sách CIDR (kiểm hợp lệ phía client, hiển thị lỗi từ Api, cảnh báo nổi bật khi để trống ở production và khi danh sách mới loại địa chỉ của người đang sửa); quyền cập nhật theo `CauHinh.ThamSoHeThong.CapNhat` (tách quyền: CH-36 còn mở); danh mục và mục danh mục (danh sách, cây phân cấp, tạo, cập nhật, xóa, khôi phục, nhập Xlsx với báo cáo lỗi theo dòng, xuất).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-CAUHINH-02`, `GD3-PHANQUYEN-03`.
- **Nghiệm thu riêng:** DoD-MH; e2e màn hình quản lý danh sách địa chỉ (`GD5-E2E-02` mục 11): nhập danh sách hợp lệ lưu được, CIDR sai bị từ chối, danh sách loại địa chỉ của chính mình bị từ chối.

#### GD4-FE-10 — Màn hình Thông báo, Tệp tin, Tác vụ nền

- **Phạm vi:** mẫu thông báo (danh sách, cập nhật nội dung theo ngôn ngữ và kênh với biến thay thế hợp lệ, kích hoạt, hủy kích hoạt); thông điệp (danh sách, chi tiết, gửi lại); tệp (danh sách, chi tiết, tải xuống, xóa); tác vụ (danh sách, chạy ngay) và lần chạy (danh sách, chi tiết).
- **Phụ thuộc:** `GD4-FE-03`, `GD3-THONGBAO-03`, `GD3-TEPTIN-01`, `GD3-TACVUNEN-01`.

### 5.3. Kết thúc GĐ 4

Mọi `GD4-*` "Xong"; mọi endpoint GĐ 3 (trừ endpoint chỉ cho tài khoản dịch vụ) có ít nhất một màn hình — bảng đối chiếu endpoint → component trong báo cáo kết thúc; chạy AppHost, đăng nhập bằng tài khoản quản trị khởi tạo, thao tác từng màn hình (kiểm thủ công theo danh sách, ghi báo cáo).

---

## 6. GĐ 5 — Tích hợp và kiểm thử đầu-cuối

#### GD5-TICHHOP-01 — Môi trường tích hợp và hợp đồng liên module

- **Phạm vi:** (1) test tích hợp chạy 8 module trong một host (Testcontainers: PostgreSQL, Valkey, SeaweedFS làm kho đối tượng, Mailpit, ClamAV) cho từng integration event có người nhận: phát → xử lý → trạng thái cuối đúng (vd khóa tài khoản → phiên thu hồi, email tới Mailpit, nhật ký an ninh có bản ghi); (2) test hợp đồng: schema JSON mọi integration event chụp lại (Verify), đổi schema làm test đỏ, buộc review tương thích ngược; (3) compose staging trong CI: khởi động, chạy lệnh khởi tạo, gọi `/health/ready` của `api` và `bff`.
- **Phụ thuộc:** GĐ 3, 4.

#### GD5-E2E-01 — Playwright: xác thực và an ninh

- **Phạm vi (mỗi mục một spec trong `e2e/<module-kebab>/`):** (1) mật khẩu + TOTP (sinh mã trong test), đăng xuất; cookie không đọc được bằng `document.cookie`; không token trong `localStorage`/`sessionStorage`/response; (2) đăng ký/đăng nhập passkey bằng virtual authenticator Chromium; (3) đăng nhập recovery code, tạo lại recovery code; (4) tạm khóa sau số lần sai, mở khóa bởi quản trị an ninh; (5) quên mật khẩu: lấy liên kết từ Mailpit API, đặt mật khẩu mới, dùng lại liên kết bị từ chối; (6) quản trị chưa có MFA bị buộc đăng ký MFA; (7) mật khẩu hết hạn bị buộc đổi; (8) thu hồi phiên từ trình duyệt khác → trình duyệt kia bị đăng xuất; (9) quá thời gian không hoạt động → bị đăng xuất; (10) đặt lại MFA bởi quản trị an ninh → người dùng phải đăng ký lại.
- **Phụ thuộc:** `GD5-TICHHOP-01`.

#### GD5-E2E-02 — Playwright: quản trị và nghiệp vụ hệ thống

- **Phạm vi (mỗi mục một spec):** (1) tạo vai trò, gán quyền, phân công phạm vi `DonViVaCapDuoi` → thấy đúng menu và chỉ dữ liệu trong cây đơn vị; (2) vi phạm tách nhiệm vụ bị chặn với thông báo đúng; (3) thiếu quyền truy cập trực tiếp URL → `/tu-choi-truy-cap`, nhật ký an ninh có `TuChoiTruyCap`; (4) dữ liệu cá nhân dạng che, người có `XemDayDu` xem được và nhật ký an ninh ghi nhận; (5) tải lên tệp hợp lệ → tải xuống được, EICAR → cách ly, quản trị an ninh nhận thông điệp trong ứng dụng; (6) kiểm toán viên tra cứu, xuất, kiểm tra toàn vẹn đạt, không thấy nút thay đổi dữ liệu ở màn hình nào; (7) cập nhật tham số hệ thống, nhập/xuất mục danh mục; (8) chạy ngay một tác vụ và xem lần chạy; (9) chuyển `vi` ↔ `en` trên mọi màn hình chính: không còn khóa i18n thô; (10) đồng ý và rút lại đồng ý xử lý dữ liệu cá nhân; (11) khai báo địa chỉ mạng quản trị ở màn hình tham số: lưu được, CIDR sai bị từ chối, danh sách loại địa chỉ của chính mình bị từ chối; (12) xuất danh sách rà soát tài khoản và quyền ở màn hình phân công vai trò.
- **Phụ thuộc:** `GD5-TICHHOP-01`.

#### GD5-CI-01 — e2e trong CI

- **Phạm vi:** job `e2e` trong `ci-frontend.yml` dựng compose staging + Mailpit, chạy lệnh khởi tạo, chạy toàn bộ Playwright, lưu trace/video khi lỗi làm artifact; chạy trên mọi PR vào `main`.
- **Phụ thuộc:** `GD5-E2E-01`, `GD5-E2E-02`.
- **Nghiệm thu riêng:** ba lần chạy liên tiếp trên cùng commit đều xanh (không chập chờn).

#### GD5-SAOLUU-01 — Sao lưu và kiểm thử khôi phục sao lưu

- **Phạm vi:**
  1. Script trong `deploy/` sao lưu PostgreSQL (`pg_dump` custom, toàn bộ schema), kho đối tượng (bucket chính và bucket cách ly; công cụ tương thích S3 giấy phép thuộc ADR-0007, ví dụ `rclone` `MIT`, thay `mc mirror`; không dùng công cụ MinIO — ADR-0013 QĐ 9), khóa Data Protection và chứng thư ký token (nhắc lưu nơi tách biệt); mã hóa bản sao lưu bằng công cụ giấy phép mở được chọn.
  2. Script khôi phục vào môi trường trống.
  3. Job CI hằng tuần và thủ công: dựng hệ thống, tạo dữ liệu mẫu, sao lưu, xóa sạch, khôi phục, kiểm: đăng nhập được, số bản ghi từng bảng khớp, tệp tải xuống khớp `Hash`, `KiemTraToanVen` nhật ký đạt.
  4. Tài liệu vận hành (QD-029, CH-30; chính sách và quy trình sao lưu do ĐVTK làm): tần suất khuyến nghị, thời gian giữ, RPO/RTO do đơn vị triển khai quyết định, kiểm thử khôi phục định kỳ, mẫu lịch (cron/systemd timer), lưu trữ độc lập.
  5. Trạng thái và cấu hình sao lưu chỉ-xem (làm nếu khả thi; quyết định khi bắt đầu gói và ghi vào `tien-do.md` mục 3): script ghi tệp trạng thái (mỗi lần chạy: thời điểm UTC, loại, kết quả, kích thước, SHA-256 kê khai; cấu hình: lịch, số bản giữ, tên đích — không có thông tin xác thực) vào volume mount chỉ-đọc cho Api; Api đọc tệp, không tạo tiến trình sao lưu, không giữ thông tin xác thực sao lưu (`CD3-UD-20`); màn hình chỉ-xem ở frontend; tên khái niệm, slice, permission code cần thuật ngữ và ghi vào `lo-trinh.md` trước khi làm (LO-05, LO-06).
- **Phụ thuộc:** `GD5-TICHHOP-01`.

### 6.3. Kết thúc GĐ 5

Mọi `GD5-*` "Xong"; job `e2e` là điều kiện bắt buộc của bảo vệ nhánh `main`; một lần chạy sao lưu/khôi phục xanh lưu làm bằng chứng cho ma trận cấp độ 3.

---

## 7. GĐ 6 — Hardening bảo mật

#### GD6-ASVS-01 — Đánh giá theo OWASP ASVS Level 2

- **Phạm vi:** lập `docs/tuan-thu/ma-tran-asvs-l2.md` (mã ASVS, mức, trạng thái, mã luật BM/KTB/API/KTF, bằng chứng, gói) cho **mọi** yêu cầu Level 1 và 2 của ASVS 5.0.0 (ADR-0001 QĐ 1): đánh giá lại trên mã hiện tại, ghi trạng thái theo tập ADR-0001 QĐ 4 — Đáp ứng / Không áp dụng (kèm lý do) / Thuộc đơn vị triển khai; bằng chứng là đường dẫn test tự động, cấu hình, hoặc kiểm thử thủ công có bước tái hiện; mỗi yêu cầu chưa đáp ứng sinh một phát hiện ở `tien-do.md` mục 2.7, mã `GD6-SUA-<3 chữ số>`, sửa trong giai đoạn này; dòng ma trận chỉ thành "Đáp ứng" khi phát hiện "Xong".
- **Phụ thuộc:** GĐ 5; `docs/tuan-thu/ma-tran-asvs-l2.md` do gói này tạo (ADR-0001 QĐ 4).
- **Nghiệm thu riêng:** mọi dòng ma trận có trạng thái thuộc tập trên (không rỗng, không chưa đáp ứng); dòng "Đáp ứng" có ít nhất một bằng chứng truy được (ADR-0001 "Kiểm chứng tuân thủ"); dòng "Không áp dụng" được agent quản lý duyệt lý do.

#### GD6-QUET-01 — Quét bằng công cụ

- **Phạm vi (mỗi công cụ một job CI hoặc lần chạy có báo cáo artifact):**
  1. Bí mật trong mã và lịch sử git: Gitleaks.
  2. Lỗ hổng phụ thuộc: NuGetAudit, `npm audit` (ngưỡng và ngoại lệ theo NTLV-CAM-03: mọi mức từ `low`, toàn cây), OSV-Scanner.
  3. Image và cấu hình compose/Dockerfile: Trivy.
  4. SAST: CodeQL cho C# và TypeScript nếu giấy phép cho phép (CH-17); analyzer .NET đã bật ở GĐ 2.
  5. DAST: OWASP ZAP baseline trên BFF và API scan theo `/openapi/v1.json` của Api (staging, phiên tài khoản thử).
  6. SBOM CycloneDX backend + frontend, đính kèm mỗi bản phát hành.
- **Phụ thuộc:** GĐ 5.
- **Nghiệm thu riêng:** không còn phát hiện High/Critical chưa xử lý; phát hiện chấp nhận rủi ro có lý do và chủ dự án duyệt (nhật ký quyết định).

#### GD6-PENTEST-01 — Kiểm thử xâm nhập theo kịch bản

- **Phạm vi:** agent đối kháng (không tham gia viết mã GĐ 3–4) thực hiện và ghi kết quả từng kịch bản: IDOR mọi endpoint có `{id}`; leo thang quyền qua phân công vai trò; CSRF qua BFF; session fixation; dùng lại token/code/liên kết; brute force đăng nhập, TOTP, recovery code, quên mật khẩu; liệt kê tài khoản qua thông báo lỗi và thời gian phản hồi; tải lên tệp độc (polyglot, zip bomb, SVG có script, path traversal); injection (SQL qua `sort`/`q`, LDAP, header); XSS qua dữ liệu người dùng ở màn hình quản trị và nội dung mẫu thông báo; open redirect qua `returnUrl`; rò thông tin qua ProblemDetails, log, OpenAPI ở production.
- **Phụ thuộc:** `GD6-QUET-01`.

#### GD6-HARDENING-01 — Cấu hình triển khai an toàn

- **Phạm vi:** Kestrel giới hạn kích thước request/header/thời gian; tắt Scalar, OpenAPI, trang lỗi chi tiết ở Production; HSTS (`max-age` ≥ 1 năm, `includeSubDomains`); role PostgreSQL tối thiểu quyền (role migration tách role ứng dụng; role ứng dụng không `UPDATE`/`DELETE` trên bảng nhật ký); container chỉ đọc, không root, bỏ capability; secret chỉ qua biến môi trường/tệp secret (không có màn hình nhập bí mật hạ tầng; QD-029, CH-43); tài liệu chứng thư TLS và reverse proxy (đơn vị triển khai); xác minh lại header bảo mật và CSP trên compose production.
- **Phụ thuộc:** `GD6-ASVS-01`.

#### GD6-CAPDO3-01 — Hoàn thiện ma trận đối chiếu cấp độ 3

- **Phạm vi:** cập nhật ma trận đối chiếu NĐ 85/2016, TT 12/2022/TT-BTTTT, TCVN 11930:2017: mỗi yêu cầu phần ứng dụng có bằng chứng thực tế (test, cấu hình, ảnh chụp, báo cáo quét); mỗi yêu cầu hạ tầng/quản lý có hướng dẫn cụ thể cho đơn vị triển khai.
- **Phụ thuộc:** `GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`, `GD6-HARDENING-01`, `GD5-SAOLUU-01`.

### 7.3. Kết thúc GĐ 6

Mọi `GD6-*` và `GD6-SUA-*` "Xong"; báo cáo hardening gửi chủ dự án gồm kết quả ASVS, quét, pentest, ma trận cấp độ 3; chủ dự án duyệt trước khi sang GĐ 7.

---

## 8. GĐ 7 — Đóng gói, template, module mẫu, tài liệu

#### GD7-GOI-01 — Package nội bộ

- **Phạm vi:** NuGet cho `BaseAuth.Foundation.*` và `BaseAuth.Modules.<8 module>.*` (giữ tên `BaseAuth`, DT-NET-10); SemVer; symbol package; SourceLink; phát hành GitHub Packages bằng `release.yml` khi tạo tag phiên bản; frontend dùng chung (core, layout, shared, feature 8 module) — hình thức phân phối theo CH-18; ghi chú phát hành (thay đổi phá vỡ, hướng dẫn nâng cấp) mỗi phiên bản; quy tắc tương thích ngược của integration event và contract; image `ghcr.io/huydev-vn/baseauth-api`, `ghcr.io/huydev-vn/baseauth-bff` gắn tag theo DT-TK-02 kèm SBOM.
- **Phụ thuộc:** GĐ 6.
- **Nghiệm thu riêng:** solution thử ngoài repo tham chiếu package đã phát hành, build và chạy host với 8 module.

#### GD7-TEMPLATE-01 — Template `dotnet new`

- **Phạm vi:** sinh `<TenDuAn>.slnx`, `<TenDuAn>.Api`, `.Bff`, `.AppHost`, `.ServiceDefaults`, project test, frontend, `deploy/`, `.github/workflows/`, `docs/rules/` (bản sao `dat-ten.md`, `tu-dien-thuat-ngu.md` và `tu-dien-thuat-ngu-du-an.md` khung có mục `## Tên dự án` điền sẵn); tham số `<TenDuAn>` (PascalCase, kiểm regex), tùy chọn bật/tắt LDAP; thay/giữ tên đúng DT-NET-10.
- **Phụ thuộc:** `GD7-GOI-01`.
- **Nghiệm thu riêng:** job CI: `dotnet new` với `<TenDuAn>` = `DuAnThu` → build, test, lint, test kiến trúc, test từ điển, e2e đăng nhập đều xanh; kiểm thủ công danh sách thay/giữ DT-NET-10.

#### GD7-MODULEMAU-01 — Module nghiệp vụ mẫu

- **Phạm vi:** một module nghiệp vụ (tên/thuật ngữ do chủ dự án chọn — CH-19) khai báo trong `tu-dien-thuat-ngu-du-an.md` của dự án thử, thể hiện: CRUD đủ động từ chuẩn; permission code + seed quyền; phạm vi dữ liệu theo đơn vị; tệp đính kèm qua TepTin; gửi thông điệp qua ThongBao; một tác vụ nền; xuất Xlsx; nhật ký kiểm toán tự động; integration event tới một module hệ thống; màn hình danh sách/chi tiết/biểu mẫu; unit, integration, e2e test.
- **Phụ thuộc:** `GD7-TEMPLATE-01`; CH-19.

#### GD7-TAILIEU-01 — Tài liệu tạo dự án mới và vận hành

- **Phạm vi:** tạo dự án từ template; thêm module nghiệp vụ (từng bước theo module mẫu, gồm thêm thuật ngữ vào từ điển dự án); nâng cấp phiên bản base; cấu hình triển khai (biến môi trường, secret, chứng thư, LDAP); vận hành (khởi tạo, sao lưu, khôi phục, xoay khóa, xử lý cảnh báo an ninh); tài liệu đối chiếu cấp độ 3 cho đơn vị triển khai (bản cuối `GD6-CAPDO3-01`); hướng dẫn cho phần ĐVTK làm (QD-029): lưu nhật ký truy cập/lỗi ngoài DB ≥ 92 ngày ở hệ thống tập trung (CH-38), cấu hình bí mật hạ tầng qua biến môi trường/tệp secret (CH-43), tách vùng quản trị ở reverse proxy/tường lửa mẫu và khai báo địa chỉ mạng quản trị (CH-44), chính sách và lịch sao lưu (CH-30), bổ sung cột "người quản lý" cho danh sách rà soát (CH-42).
- **Phụ thuộc:** `GD7-MODULEMAU-01`.
- **Nghiệm thu riêng:** agent chưa tham gia dự án làm theo tài liệu tạo dự án và thêm một module CRUD đơn giản không cần hỏi thêm; mọi chỗ phải hỏi được bổ sung vào tài liệu.

### 8.3. Kết thúc GĐ 7

Mọi `GD7-*` "Xong"; phát hành `1.0.0` của package và image; chủ dự án duyệt bản phát hành.

## 9. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung |
|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu: quy trình gói, cổng chất lượng, DoD-UC, DoD-MH, 65 gói GĐ 2 → 7 |
| 1.1 | 2026-11-28 | Đồng bộ NTLV, KTB, `api.md`, ADR-0001 |
| 1.2 | 2026-11-29 | Đồng bộ NTLV-RV; sửa đường găng, phụ thuộc ngược; `DonViDaXoaIntegrationEvent`; ADR-0021; CH-21, CH-23 |
| 1.3 | 2026-11-29 | QD-017: `GD3-DINHDANH-06` trên đường găng |
| 1.4 | 2026-11-29 | Rút gọn văn bản (không đổi quy phạm) |
| 1.5 | 2026-11-29 | Áp QD-023 → QD-029 (quản lý dự án theo ủy quyền của chủ dự án): ngưỡng audit dẫn chiếu NTLV-CAM-03; Valkey, SeaweedFS (`kho-doi-tuong`), `rclone`; Angular Material; image cơ sở; bốn role DB không tách theo module; giới hạn địa chỉ mạng quản trị; khóa tài khoản không hoạt động, xuất danh sách rà soát, sao lưu chỉ-xem, lệnh khẩn cấp, bắt buộc MFA, port ký số, `SECURITY.md`; thêm LO-16 |
| 1.6 | 2026-12-01 | QD-034, ADR-0024: đổi tên `BuildingBlocks` → `Foundation` trong lộ trình (giữ mã gói `GD2-BB-*`); thêm gói `GD2-BB-07` (mức Mạnh, trên đường găng trước `GD2-BB-04`) |
| 1.7 | 2026-12-01 | QD-035: sửa mẫu tìm nghiệm thu `GD2-BB-07` (`building[- ]?blocks?` + mẫu `Bb`); tham chiếu kết luận CH-50 → CH-52 | Chủ dự án (ủy quyền agent quản lý) |
