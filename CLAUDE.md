# CLAUDE.md — base_auth

Bộ khung .NET 10 (modular monolith, Clean Architecture + vertical slice, PostgreSQL schema/module, OpenIddict tự host + Identity, BFF YARP cookie) + Angular 22 (feature-based, zoneless, signals). Docker Linux single-tenant. Mục tiêu ATTT cấp độ 3 + OWASP ASVS L2. Chỉ thư viện giấy phép mở miễn phí.

**Trạng thái:** Giai đoạn 1 (tài liệu) đã chốt 2026-11-29; đang Giai đoạn 2 (khung, Foundation, CI). Mọi đường dẫn bên dưới tính từ `docs/`.

## 1. Chống lười biếng (nguồn: `rules/00-nguyen-tac-lam-viec.md`)

- CL-A. Không stub, mã giữ chỗ, giá trị giả, TODO trong mã sản phẩm (NTLV-CAM-01).
- CL-B. Không tắt, bỏ qua, nới test/analyzer/lint để qua (CAM-02, CAM-03, CAM-09); không mock thay test tích hợp PostgreSQL thật (CAM-04).
- CL-C. Không "tương tự cho phần còn lại", không làm một phần rồi báo xong (CAM-05, CAM-06).
- CL-D. Không nuốt exception; không hạ chuẩn bảo mật để "chạy được" (CAM-07, CAM-10).
- CL-E. Không thêm phụ thuộc ngoài danh sách duyệt; không tự đổi luật/ADR/từ điển để hợp thức hóa vi phạm (CAM-12, CAM-14, GP-05).
- CL-F. Không chắc thì tìm hiểu, thử, ghi lại, rồi hỏi bằng câu hỏi cụ thể; không đoán, không lặng lẽ đơn giản hóa (KK-01..04).
- CL-G. Mâu thuẫn giữa nguồn: (1) quyết định chủ dự án; (2) ADR đã duyệt; (3) `rules/`. Báo agent quản lý, không tự chọn (RV-06).
- CL-H. Người viết không tự duyệt; review đối kháng là chủ động tìm lỗi (RV-02, RV-03).

## 2. Làm việc gì thì đọc file nào

Chỉ đọc file của việc đang làm, và chỉ mục liên quan trong file đó. KHÔNG đọc toàn bộ `docs/`. Luôn đọc: file này.

| Việc | Đọc |
|---|---|
| Bắt đầu mọi gói việc, báo xong, review | `rules/00-nguyen-tac-lam-viec.md` mục 4–6, `ke-hoach/lo-trinh.md` (gói đang làm, CL-01..12, DoD) |
| Đặt tên bất kỳ (kiểu, bảng, endpoint, permission, i18n, thư mục) | `rules/dat-ten.md` + `rules/tu-dien-thuat-ngu.md` |
| Cấu trúc solution, module, slice, outbox, Foundation, host, BFF | `rules/kien-truc-backend.md` |
| Cấu trúc Angular, import, state, route, lỗi, i18n | `rules/kien-truc-frontend.md` |
| Endpoint, status code, ProblemDetails, phân trang, idempotency | `rules/api.md` |
| Entity, migration, schema, truy vấn, seed, backup | `rules/csdl.md` |
| Xác thực, phiên, quyền, validate, CSRF/XSS, header, mật mã, tệp, rate limit | `rules/bao-mat.md` + `tuan-thu/ma-tran-cap-do-3.md` (khi cần ánh xạ yêu cầu) |
| Audit, log, nhật ký an ninh/kiểm toán, SIEM | `rules/nhat-ky.md` |
| Viết test, coverage, E2E | `rules/kiem-thu.md` |
| Thêm/đổi thư viện, giấy phép | `rules/thu-vien.md` + `adr/0007-chi-dung-thu-vien-giay-phep-mo.md` |
| Commit, nhánh, PR, CI, release, secret | `rules/git-ci.md` |
| Lý do một quyết định, đề xuất đổi quyết định | `adr/README.md` rồi đúng ADR liên quan |
| Trạng thái, gói tiếp theo, câu hỏi mở | `ke-hoach/tien-do.md`, `ke-hoach/lo-trinh.md` |
| Phạm vi tuân thủ, ánh xạ NĐ 85/TT 12/TCVN 11930 | `adr/0001-pham-vi-tuan-thu-cap-do-3.md`, `tuan-thu/ma-tran-cap-do-3.md` |

## 3. Đặt tên (chi tiết: `rules/dat-ten.md`)

- DN-1. Khái niệm nghiệp vụ: tiếng Việt không dấu PascalCase (`NhatKyKiemToan`, `QuyenHan`). Hậu tố kỹ thuật: tiếng Anh (`Handler`, `Endpoint`, `Configuration`, `DbContext`).
- DN-2. Chuyển có dấu → không dấu theo `dat-ten.md` mục 3; không trộn Việt/Anh trong một khái niệm; bọc thư viện, không có tên Anh song song với tên Việt (từ điển mục 8).
- DN-3. Trước khi đặt tên khái niệm nghiệp vụ: tra `rules/tu-dien-thuat-ngu.md`. Có rồi thì dùng đúng tên chốt. Chưa có thì thêm theo mục 6 của từ điển (NTLV-KK-07), không tự bịa.
- DN-4. Cấm thư mục `Adapters`, `Services`, `Common`, `Helpers`, `Utils` (KTB-CAU-02, KTB-CAU-03). Thư mục module theo DT-NET-03 (a); Foundation chia thư mục con theo tính năng, một cấp, chỉ trong danh sách từng project của KTB-CAU-03 (DT-NET-03 (b)). Không dùng `File`, `XacThuc` thay `DinhDanh` (TD-11).

## 4. Ranh giới module (chi tiết: `rules/kien-truc-backend.md`)

- RG-1. 8 module hệ thống: `DinhDanh`, `PhanQuyen`, `ToChuc`, `NhatKy`, `CauHinh`, `ThongBao`, `TepTin`, `TacVuNen`; mỗi module một schema, 4 project (`Domain`, `Application`, `Infrastructure`, `Contracts`).
- RG-2. Hướng phụ thuộc: Host → `Infrastructure` → `Application` → `Domain` → `Foundation.Domain` (KTB-PT-01). `Application` không tham chiếu `Npgsql.*`.
- RG-3. Module M gọi N chỉ qua `I<TenModuleN>Api`/integration event trong `N.Contracts` (KTB-GT-01). Không truy cập bảng, DbContext, entity của module khác (KTB-GT-02); không `InternalsVisibleTo`.
- RG-4. Mã dùng chung vào `Foundation` (`BaseAuth.Foundation.*`, tên cũ `BuildingBlocks`; QD-034, ADR-0024) chỉ khi đạt KTB-BB-03; không copy-paste thay Foundation (CAM-11). Mã luật `KTB-BB-*`, mã gói `GD2-BB-*` giữ nguyên.
- RG-5. Module đăng ký tường minh trong `Program.cs`, không quét assembly.

## 5. Bảo mật cốt lõi (chi tiết: `rules/bao-mat.md`)

- BM-A. Từ chối mặc định; phân quyền và phạm vi dữ liệu luôn ở backend, đánh giá mỗi request, không tin token/FE (BM-TQ-01..03, 08).
- BM-B. Validate phía server mọi đầu vào; truy vấn tham số hóa, không nối chuỗi SQL (BM-DV-01, `csdl.md` mục 5).
- BM-C. Thất bại thì đóng; không đường tắt theo môi trường (BM-CHUNG-03, 04).
- BM-D. Không lộ tài khoản tồn tại; mật khẩu băm theo ADR-0012; không tự chế mật mã (BM-XT-02, mục 9).
- BM-E. Phiên bằng cookie BFF (HttpOnly, Secure, SameSite), token không xuống trình duyệt (BM-PH-02, ADR-0006).
- BM-F. Không bí mật, khóa, mật khẩu, dữ liệu cá nhân trong mã, log, commit (mục 10, `nhat-ky.md`).
- BM-G. Hành vi nhạy cảm ghi nhật ký an ninh/kiểm toán theo `nhat-ky.md`; nhật ký chỉ thêm, chống sửa.
- BM-H. Tệp tải lên: quét ClamAV, cách ly trước khi dùng (mục 11, ADR-0013).

## 6. Lệnh build / test / lint

Chạy từ gốc repo (cần Docker cho test Testcontainers). Bảng đầy đủ theo loại thay đổi: NTLV-BC-02.

- Backend: `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` → `dotnet test src/backend/BaseAuth.slnx -c Release` → `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` → `dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive`.
- Frontend (trong `src/frontend`): `npm ci`, `npm run build`, `npm run lint`, `npx prettier --check .`, `npm test`, `npm audit --audit-level=low` (thêm `npm run test:tz`, `npm run test:cong-cu`, `npm run e2e` khi liên quan).
- Docker/deploy: `node .github/scripts/kiem-dockerfile.mjs deploy/api.dockerfile deploy/bff.dockerfile`; `docker compose -f deploy/compose.yaml -f deploy/compose.staging.yaml config` (cũng với `compose.production.yaml`) rồi `node .github/scripts/deploy-config.mjs <json>`.
- Công cụ CI và hook git: `node --test .github/scripts` (test script CI); commit phải qua commitlint (Conventional Commits, scope trong `commitlint.config.mjs`, dòng thân <= 100 ký tự).

## 7. Bằng chứng bắt buộc khi báo xong

- BC-1. Báo cáo theo mẫu NTLV-BC-01 (đầy đủ; rút gọn chỉ khi mọi tệp đổi dưới `docs/` hoặc thay đổi vụn).
- BC-2. Chạy lệnh của NTLV-BC-02 trên commit cuối; trích nguyên văn dòng tổng kết; tái lập được (BC-03).
- BC-3. Trung thực: không kiểm chứng được thì ghi "chưa kiểm chứng" (BC-04, KK-06). Thay đổi bảo mật/phân quyền thêm BC-05.
- BC-4. Đạt DoD gói (NTLV-DOD-01, `lo-trinh.md` CL-01..12).

## 8. Git (chi tiết: `rules/git-ci.md`)

- GIT-1. Commit cục bộ được phép; Conventional Commits; thêm dòng Co-Authored-By theo cấu hình agent.
- GIT-2. Không force push, không thao tác git phá quy trình (CAM-13). Không commit secret hay file `.env`.
- GIT-3. Sau lần push đầu: làm trên nhánh riêng, mở PR; không push thẳng nhánh chính.
- GIT-4. Không commit file worklog cá nhân.

## 9. Tiến độ

- TD-A. Sau mỗi gói việc cập nhật `ke-hoach/tien-do.md` theo TDO-01..08 (đổi trạng thái kèm một dòng mục 2.8 cùng commit). Câu hỏi mới → mục 4 (`CH-xx`); quyết định phát sinh → mục 3 (`QD-xx`).
- TD-B. Cột trạng thái do agent quản lý cập nhật; agent viết mã đề nghị qua báo cáo BC-01.
