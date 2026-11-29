# Quy tắc kiểm thử

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-KIEM-THU |
| Phiên bản | 1.0 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi test backend (`src/backend/tests/`), frontend (`src/frontend/`, `src/frontend/e2e/`) của base_auth và dự án tạo từ template |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) DT-NET-07, DT-NG-09, DT-TK-05; [`kien-truc-backend.md`](./kien-truc-backend.md) KTB-TEST-01..04; [`kien-truc-frontend.md`](./kien-truc-frontend.md) KTF-TEST-01..05; [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md) NTLV-CAM-02; [`git-ci.md`](./git-ci.md) GCI-CI-03; [`../ke-hoach/lo-trinh.md`](../ke-hoach/lo-trinh.md) CL-08, DoD-UC, DoD-MH |

## 0. Cách đọc

- Mã luật `KTH-<NHÓM>-<SỐ>`. **BẮT BUỘC**: vi phạm thì không merge. Dòng *Kiểm chứng* nêu cách đo đạt/không đạt.
- Luật đã có ở tài liệu khác chỉ dẫn mã, không chép lại.

## 1. Tháp test

**KTH-THAP-01 — Năm tầng, nhiều ở đáy, ít ở đỉnh.**

| Tầng | Project / vị trí | Công cụ | Chạy ở |
|---|---|---|---|
| Unit backend | `BaseAuth.Modules.<M>.UnitTests`, `BaseAuth.BuildingBlocks.<Tang>.UnitTests` | xUnit v3, NSubstitute, Shouldly, Bogus | mọi PR |
| Kiến trúc, từ điển | `BaseAuth.ArchitectureTests` | xUnit v3, ArchUnitNET, Roslyn | mọi PR |
| Tích hợp và API | `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests` | `WebApplicationFactory`, Testcontainers, Respawn, WireMock.Net, Verify | mọi PR |
| Unit/component frontend | `*.spec.ts` cạnh tệp nguồn | Vitest, Testing Library, MSW | mọi PR |
| E2E | `src/frontend/e2e/` | Playwright | mọi PR (Chromium) |

- Hành vi kiểm được ở tầng thấp thì không kiểm ở tầng cao hơn; e2e chỉ kiểm luồng người dùng xuyên BFF thật.
- Mỗi use case thuộc DoD-UC mục 11 và mỗi màn hình thuộc DoD-MH mục 9 của `lo-trinh.md` phải có đủ test theo tầng tương ứng.
*Kiểm chứng:* test duyệt `.slnx` theo KTB-TEST-03; reviewer đối chiếu DoD-UC/DoD-MH (NTLV-DOD-01 dòng 4, 5, 7).

## 2. Unit test backend

**KTH-UNIT-01 — Phạm vi.** Unit test chỉ cho: Domain (entity, value object, quy tắc, `<KhaiNiem>Errors`), validator, handler có phụ thuộc thuần (không DB). Ca bắt buộc theo DoD-UC mục 11: handler một ca thành công + một ca cho **mỗi** lỗi nghiệp vụ có thể trả; validator một ca hợp lệ + ít nhất một ca không hợp lệ cho mỗi quy tắc.

**KTH-UNIT-02 — Không I/O.** Unit test không mở kết nối mạng, DB, tệp, không đọc biến môi trường, không `Thread.Sleep`/`Task.Delay` thật.

**KTH-UNIT-03 — Thời gian và Id.** Thời điểm lấy từ `FakeTimeProvider` (truyền vào handler qua `TimeProvider`, Domain nhận `thoiDiem` qua tham số — KTB-DOM-03). Test không gọi `DateTime.Now`, `DateTimeOffset.UtcNow`, `Guid.NewGuid()`; Id sinh bằng `Guid.CreateVersion7(thoiDiem)` với `thoiDiem` của test.
*Kiểm chứng:* `BannedSymbols.txt` (KTB-AT-30) áp dụng cho project nguồn; project test chạy thêm test reflection/Roslyn quét test tìm các lời gọi cấm trên (`BaseAuth.ArchitectureTests`).

## 3. Test tích hợp, test API

**KTH-TT-01 — PostgreSQL thật.** Test chạm DB chạy trên PostgreSQL thật bằng Testcontainers, cùng phiên bản major với production (ADR-0004 QĐ 6). Cấm `Microsoft.EntityFrameworkCore.InMemory`, `Sqlite` (KTB-TEST-04, KTB-AT-25).

**KTH-TT-02 — Cấm mock thay test tích hợp DB.** Cấm giả lập `DbContext`, `I<TenModule>DbContext`, `DbSet<T>`, `IQueryable<T>`, repository để kiểm hành vi truy vấn/ghi. Nhánh handler phụ thuộc DB được phủ **chỉ** bằng test tích hợp (NTLV-DOD-01 dòng 4). Cấm kiểm ghi nhật ký kiểm toán, nhật ký an ninh, outbox bằng cài đặt giả của port; dùng module NhatKy thật (DoD-UC mục 12).
*Kiểm chứng:* test kiến trúc — project `*.UnitTests` không phụ thuộc `Microsoft.EntityFrameworkCore.DbContext` cụ thể, `Testcontainers.*`; reviewer đối chiếu nhánh mã với test.

**KTH-TT-03 — Một container cho cả lần chạy, Respawn giữa các test.**
- `PostgreSqlFixture` khởi tạo một container mỗi lần chạy `dotnet test`, áp dụng migration một lần, chia sẻ qua collection fixture; Valkey, kho đối tượng, Mailpit, ClamAV tương tự khi test cần.
- Trước mỗi test, Respawn xóa dữ liệu mọi schema module, giữ `__ef_migrations_history`; sau đó chạy lại seeder của module cần dữ liệu khởi tạo.
- Hai bảng `nhat_ky.nhat_ky_kiem_toan`, `nhat_ky.nhat_ky_an_ninh` bị trigger chặn `DELETE`/`TRUNCATE` (nhat-ky.md NK-14): Respawn bỏ qua hai bảng này; test chỉ truy vấn theo `CorrelationId` hoặc `chu_the_id` của chính test, không đếm tuyệt đối. Test cần chuỗi băm/số thứ tự sạch (NK-15, NK-16) dùng fixture riêng với container riêng.
*Kiểm chứng:* chạy cả bộ test hai lần liền kề cho kết quả như nhau (KTH-ON-02); test không đọc dữ liệu do test khác tạo.

**KTH-TT-04 — Test API qua `WebApplicationFactory`.** Gọi HTTP vào host `BaseAuth.Api` đi qua toàn bộ pipeline (xác thực, phân quyền, validator, ProblemDetails, outbox); không gọi handler trực tiếp. Test module đặt trong `BaseAuth.Api.IntegrationTests` (thư mục `Modules/<TenModule>/`, KTB-TEST-03). Dịch vụ ngoài (SMTP, ClamAV, nhà cung cấp SMS) giả bằng WireMock.Net hoặc container thật; cấm gọi mạng ngoài.

**KTH-TT-05 — Ca bắt buộc cho mỗi endpoint.** Theo DoD-UC mục 11 của `lo-trinh.md`: 401 chưa xác thực; 403 thiếu permission code kèm bản ghi `NhatKyAnNinh` loại `TuChoiTruyCap`; 400 request không hợp lệ (`code` = `HeThong.Request.KhongHopLe`); mỗi lỗi nghiệp vụ đúng cặp (mã HTTP, `code`); ca thành công; bản ghi `NhatKyKiemToan`; `If-Match`, `Idempotency-Key`, phạm vi dữ liệu (`PhamViDuLieu`) khi áp dụng; với `cua-toi`: chủ thể A không đọc/sửa dữ liệu chủ thể B, chủ thể `LoaiChuThe.TaiKhoanDichVu` bị từ chối.

**KTH-TT-08 — Snapshot.** Snapshot Verify (schema JSON integration event, OpenAPI) chỉ được chấp nhận (`*.received.*` → `*.verified.*`) sau khi đọc từng thay đổi (NTLV-CAM-09); tệp `*.received.*` không commit.

## 4. Test kiến trúc và bảo mật tự động

**KTH-KT-01 — Test kiến trúc, từ điển chạy mọi PR.** Danh sách luật: KTB-TEST-02 (KTB-AT-01..44), `dat-ten.md` mục 15, `TuDienThuatNguTests`. Không thêm loại trừ (CL-03). Thất bại chặn merge.

**KTH-BM-01 — Mọi endpoint yêu cầu xác thực, trừ danh sách trắng.** Test tích hợp duyệt `EndpointDataSource` và gọi mọi route dưới `/api/` không kèm token (tham số route điền UUID ngẫu nhiên) → `401`. Danh sách trắng đúng một nguồn: lớp hằng route ẩn danh của DinhDanh (KTB-HOST-03) cộng các route của API-12 (`/health/live`, `/health/ready`, `/connect/*`, `/.well-known/*`, `/openapi/v1.json` và `/scalar` ở `Development`). Test đối chiếu nguyên văn; route ngoài danh sách có metadata `AllowAnonymous` là lỗi; mọi route ẩn danh dưới `/api/` có chính sách rate limiting riêng (API-12). `FallbackPolicy` yêu cầu chủ thể đã xác thực.
*Kiểm chứng:* thêm một route ẩn danh ngoài danh sách làm test đỏ (nghiệm thu `GD2-KT-02`).

**KTH-BM-02 — Mọi endpoint khai báo đúng một permission.** Test duyệt `EndpointDataSource`: mỗi route nghiệp vụ dưới `/api/` (trừ `cua-toi`, trừ route ẩn danh) có đúng một policy là hằng `<TenModule>QuyenHan` (DT-QH-04); route `cua-toi` có yêu cầu loại chủ thể `LoaiChuThe.NguoiDung`; tập permission code trong mã bằng tập "Permission code (đóng)" của gói việc. Ngoài ra gọi từng route đó bằng chủ thể xác thực **không có** quyền nào → `403` `HeThong.QuyenHan.TuChoiTruyCap`.

**KTH-BM-04 — Không rò rỉ bí mật.** Test tích hợp quét thân phản hồi, ProblemDetails, log (qua `ILogger` sink của test), bản ghi nhật ký: không chứa `MatKhauHash`, access/refresh token, API key đầy đủ, recovery code, giá trị chưa che của dữ liệu cá nhân (bao-mat.md). Dữ liệu cá nhân mẫu dùng giá trị nhận diện được (`marker`) để tìm kiếm.

## 5. Test frontend

**KTH-FE-01 — Công cụ.** Vitest + `@testing-library/angular` + MSW, zoneless, theo KTF-TEST-01: HTTP chỉ bằng MSW (`onUnhandledRequest: 'error'`); cấm `HttpTestingController`; truy vấn DOM bằng vai trò/nhãn/văn bản.

**KTH-FE-02 — Ca bắt buộc theo loại tệp.** Theo bảng KTF-TEST-02 và DoD-MH mục 9; test cấu trúc `i18n.spec.ts`, `routes.spec.ts` (KTF-TEST-03); mô tả `it` theo KTH-TEN-02.

## 6. Coverage tối thiểu theo tầng

**KTH-COV-01 — Backend (đo bằng coverlet, kiểm bằng ReportGenerator `minimumCoverageThresholds`).** Độ phủ dòng gộp từ mọi project test, tính trên **toàn bộ** project của tầng (GCI-CI-03):

| Tầng | Dòng tối thiểu | Ghi chú |
|---|---|---|
| `*.Domain` (BuildingBlocks và module) | 80% | Khớp CL-08 / QD-002 |
| `*.Application` (BuildingBlocks và module) | 80% | Khớp CL-08 / QD-002 |
| `*.Infrastructure`, `*.Contracts`, host | 70% | Chỉ đo gộp (unit + tích hợp); chặn từ `GD2-CI-01` |

- Loại khỏi đo chỉ: mã sinh (`*.g.cs`, migration EF Core, Mediator source generator). Cấm `[ExcludeFromCodeCoverage]` và loại tệp để đạt ngưỡng (NTLV-CAM-02, NTLV-CAM-03).
- Ngưỡng chỉ được hạ bằng quyết định chủ dự án duyệt ở `tien-do.md` mục 3 (NTLV-CAM-14).
*Kiểm chứng:* bước kiểm ngưỡng của job `build-test` trả mã thoát khác 0 khi dưới ngưỡng.

**KTH-COV-02 — Frontend (Vitest `coverage.thresholds`, provider v8).** Trên `src/app/**/*.ts` trừ tệp sinh (`api.generated.ts`), `*.spec.ts`, `*.handlers.ts`, `src/testing/`: dòng ≥ 80%, câu lệnh ≥ 80%, hàm ≥ 80%, nhánh ≥ 70%. Khai báo tường minh trong cấu hình Vitest, không dựa mặc định.
*Kiểm chứng:* job `test` của `ci-frontend.yml` đỏ khi dưới ngưỡng.

**KTH-COV-03 — Coverage không thay thế ca bắt buộc.** Đạt ngưỡng nhưng thiếu ca bắt buộc của DoD-UC/DoD-MH vẫn là finding mức Nghiêm trọng (`lo-trinh.md` mục 1.3 bước 6). Test không có assert (hoặc chỉ `ShouldNotBeNull()`, `toBeTruthy()`) không được tính là test (NTLV-CAM-02).

## 7. E2E Playwright

**KTH-E2E-01 — Môi trường thật.** `baseURL` là origin của BFF trên môi trường đầy đủ (AppHost ở dev, compose ở CI), không chạy với dev server Angular (KTF-TEST-04). Dữ liệu e2e tạo qua API/seed của test, định danh duy nhất mỗi lần chạy; không phụ thuộc dữ liệu có sẵn từ lần chạy trước.

**KTH-E2E-02 — Phạm vi.** Chỉ luồng xuyên BFF, an ninh, nhạy cảm theo `GD5-E2E-01`, `GD5-E2E-02`. TOTP sinh trong test từ khóa bí mật; passkey bằng virtual authenticator; liên kết email lấy qua API Mailpit. `dangNhapFixture` đăng nhập qua giao diện thật và làm test đỏ khi có vi phạm CSP hoặc request tới origin khác (KTF-AN-03, KTF-AN-05).

**KTH-E2E-03 — Trình duyệt.** PR chạy Chromium; Firefox và WebKit chạy ở job `e2e-browsers` ngày chủ nhật (`git-ci.md`). Kịch bản chỉ chạy được ở Chromium (virtual authenticator) được tách thành spec riêng đặt tên theo slice, không dùng `test.skip` theo trình duyệt — cấu hình `projects` của Playwright chọn spec theo trình duyệt.

**KTH-E2E-04 — Cấu hình gốc.** `forbidOnly: true`, `retries: 0`, `timeout: 30000`, `expect.timeout: 5000` (NTLV-CAM-02). Chờ bằng assertion tự chờ của Playwright (`expect(...).toBeVisible()`), cấm `waitForTimeout`. Bật trace và video khi lỗi, tải lên artifact.

## 8. Đặt tên test

**KTH-TEN-01 — Backend** (DT-NET-07, không chép lại): lớp `<TênLớpĐượcTest>Tests`; phương thức `<HanhVi>_Khi<DieuKien>_<KetQuaMongDoi>`; fixture/builder `PostgreSqlFixture`, `<KhaiNiem>Builder`. Lớp test không `static`; một lớp test cho một kiểu (hoặc một slice với test tích hợp).
✅ `TaoVaiTroHandlerTests.TaoVaiTro_KhiMaDaTonTai_TraVeLoiMaDaTonTai`.
❌ `Should_Return_Error_When_Code_Exists`, `TaoVaiTroTest`.

**KTH-TEN-02 — Frontend** (DT-NG-09): `<ten-goc>.spec.ts` cạnh nguồn; `describe` bằng tên ký hiệu export; `it` tiếng Việt có dấu `khi … thì …`; e2e `e2e/<module-kebab>/<slice-kebab>.spec.ts`, `test.describe('<Slice>')`; page object `<LoaiGiaoDien><KhaiNiem>PageObject`; handler MSW `<khai-niem>.handlers.ts`.

## 9. Dữ liệu test

**KTH-DL-01 — Bogus cho dữ liệu giả.** Dữ liệu ngẫu nhiên sinh bằng Bogus qua `<KhaiNiem>Builder` (một builder cho một khái niệm, mặc định hợp lệ, ghi đè thuộc tính cần cho ca test). Mỗi lần chạy dùng `Randomizer.Seed` cố định theo test (hằng trong builder) để tái hiện được; seed hiện trong thông điệp lỗi. Locale `vi`; cấm dữ liệu thật của người thật (email, số điện thoại, họ tên, CCCD).

**KTH-DL-03 — Mỗi test tự dựng dữ liệu.** Test tạo dữ liệu qua builder hoặc API, không dựa dữ liệu của test khác hay dữ liệu cố định nằm sẵn trong DB ngoài seeder của module. Định danh duy nhất (Id, mã, tên đăng nhập, email) sinh mới mỗi test để chạy song song không đụng nhau.

## 10. Ổn định, thứ tự, thời gian, flaky

**KTH-ON-01 — Cấm phụ thuộc thứ tự và thời gian thực.**
- Test chạy độc lập, theo thứ tự bất kỳ, song song; cấm trạng thái tĩnh (`static`) có thể thay đổi, cấm `[TestCaseOrderer]`/`[TestCollectionOrderer]` để che phụ thuộc thứ tự.
- Cấm phụ thuộc đồng hồ hệ thống, múi giờ, locale máy chạy: backend dùng `FakeTimeProvider` (KTH-UNIT-03); frontend dùng đồng bộ giả của Vitest (`vi.useFakeTimers()` và `vi.setSystemTime`), múi giờ kiểm bằng `npm run test:tz`. Cấm `Thread.Sleep`, `Task.Delay`, `setTimeout` thật làm điều kiện chờ.
- Cấm phụ thuộc cổng mạng cố định, thư mục làm việc, biến môi trường máy; cổng do hệ điều hành cấp.
*Kiểm chứng:* KTH-ON-02; test quét mã test (Roslyn, ESLint `no-restricted-syntax`) tìm các lời gọi cấm ở trên.

**KTH-ON-02 — Xáo trộn thứ tự, chạy lặp.** Chạy test với thứ tự ngẫu nhiên và in seed ra log (xUnit v3, Vitest `sequence.shuffle`). Job `test-repeat` ngày chủ nhật chạy toàn bộ test backend và frontend 3 lần liên tiếp, mỗi lần seed khác (`git-ci.md`); lần nào đỏ thì job đỏ.

**KTH-ON-03 — Xử lý test chập chờn (flaky).**
1. Test đỏ không ổn định là lỗi mức Nghiêm trọng: mở ngay một mục theo dõi, gắn mã test và seed.
2. Tái hiện bằng seed ghi trong log và chạy lặp cục bộ; điều tra nguyên nhân: thứ tự chạy, dữ liệu dùng chung, thời gian thực thay vì `TimeProvider`, chờ bất đồng bộ sai, tranh chấp (race) trong mã nguồn.
3. Sửa nguyên nhân (trong mã hoặc test). Test chập chờn do lỗi tranh chấp của mã nguồn là lỗi sản phẩm, không phải lỗi test.
4. Cấm che: `retries`/`retry` khác 0, chạy lại job rồi lấy kết quả xanh, nâng timeout chung, `try/catch` nuốt lỗi, `Skip`, `fixme`, đưa vào danh sách "biết là chập chờn" (NTLV-CAM-02).
5. Nới timeout cho một test cụ thể chỉ theo NTLV-CAM-02 (mục "Thay đổi timeout" trong PR).
*Kiểm chứng:* CI kiểm `skipped` = 0, `todo` = 0, `retries: 0`, `retry: 0`; job `test-repeat` xanh; reviewer đối chiếu mục "Thay đổi timeout".