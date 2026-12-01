# Nguyên tắc làm việc

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-NGUYEN-TAC |
| Phiên bản | 1.5 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng | Mọi người và AI agent, mọi giai đoạn (0–7), mọi thay đổi (mã, test, cấu hình, migration, deploy, CI, tài liệu); nguyên văn cho dự án tạo từ template |
| Đi kèm | `dat-ten.md`, `tu-dien-thuat-ngu.md`, `kien-truc-backend.md` (`KTB-*`), `api.md`, `../ke-hoach/lo-trinh.md` (`CL-01..12`, DoD-UC, DoD-MH), `../ke-hoach/tien-do.md`, `../adr/0001-pham-vi-tuan-thu-cap-do-3.md`, `../adr/README.md` (ADR-0007 sở hữu danh sách thư viện), `../tuan-thu/ma-tran-cap-do-3.md` |

## 0. Cách đọc

- Mã `NTLV-<NHÓM>-<SỐ>`; nhóm: `GP`, `CAM`, `BC`, `RV`, `DOD`, `PV`, `KK`, `VP`, `NL`.
- **BẮT BUỘC**: vi phạm thì PR bị trả lại. **KHUYẾN NGHỊ**: được không theo nếu ghi lý do trong PR.
- Mỗi luật có dòng *Kiểm chứng* (tự động từ GĐ2, mục 10; hoặc thủ công). Trước khi có công cụ: lệnh RV-04.
- Ký hiệu ✅ đúng, ❌ sai. Định danh trong ví dụ (kể cả ví dụ sai) tuân `dat-ten.md` và `tu-dien-thuat-ngu.md`, trừ khi chính cái sai là tên.
- Ưu tiên khi mâu thuẫn: (1) quyết định đã chốt với chủ dự án; (2) ADR đã duyệt; (3) `docs/rules/`. Mâu thuẫn báo agent quản lý; không tự chọn bên.
- Không nới luật vì "AI viết" hay "người có kinh nghiệm". Gói việc phải đạt cả tài liệu này và `lo-trinh.md` (`CL-01..12`, DoD-UC, DoD-MH).
- Tài liệu này thắng `lo-trinh.md`/`kien-truc-backend.md`/từ điển ở: ngưỡng audit (CAM-03), tập giấy phép theo tầng (CAM-12), force push (CAM-13), danh tính GitHub (RV-09), không bản ghi SonarAnalyzer.CSharp (CAM-12, `CH-01`), `LoaiSuKien.TuChoiTruyCap` ghi cho cả `403` và `404` (KTB-LOI-04). Mâu thuẫn với ADR: chờ chủ dự án quyết; gói phụ thuộc giữ "Chưa bắt đầu". Image Docker cơ sở thuộc tầng riêng "image cơ sở" (CAM-12 nhóm 3, ADR-0007 QĐ 9), không theo tập D và không xét giấy phép từng gói hệ điều hành (QD-027).

## 1. Thuật ngữ

- **Gói việc**: mã `GD<giai đoạn>-<NHÓM>-<số>`; một gói = một PR (hoặc nhiều PR cùng mã, `lo-trinh.md` mục 1.1); gói tài liệu GĐ1 cũng là gói việc.
- **Người viết**; **Reviewer** (khác người viết); **Agent quản lý** (giao gói, phân xử, chuyển câu hỏi lên chủ dự án); **Chủ dự án** (quyết định cuối về phạm vi, kiến trúc, ngoại lệ bảo mật).
- **Bằng chứng**: kết quả tái lập được (lệnh + đầu ra, test, đường dẫn, dòng ma trận).
- **Foundation**: `BaseAuth.Foundation.*` (backend); `core`/`shared`/`layout` (frontend).
- **Danh sách thư viện được duyệt**: tệp duy nhất `docs/adr/thu-vien-duoc-duyet.json` (ADR-0007). Không danh sách nào khác có hiệu lực: văn xuôi trong quyết định chốt, ADR, rules, `lo-trinh.md` chỉ là căn cứ thêm bản ghi, không tự làm gói thành "được duyệt". Quyết định chốt nêu hai phương án thì tệp chỉ có phương án ADR chọn.
- **Ma trận tuân thủ**: (1) `docs/tuan-thu/ma-tran-cap-do-3.md` (`TT-MATRAN-CD3`); (2) ma trận OWASP ASVS 5.0.0 L2 — nhóm soạn ma trận GĐ1 tạo trong `docs/tuan-thu/`, agent quản lý ghi đường dẫn vào đây và ADR-0001 QĐ 4. Trước đó không gói GĐ2 nào sang "Đang làm".
- **`tien-do.md`**: trạng thái gói (mục 1, 2), nhật ký quyết định (mục 3), câu hỏi mở `CH-xx` (mục 4); chỉ agent quản lý ghi trạng thái gói.
- **Dữ liệu tham chiếu hệ thống**: dữ liệu bắt buộc ở mọi môi trường kể cả Production, giống nhau mọi bản cài: mã 3 vai trò hệ thống `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien` (`LaVaiTroHeThong = true`); Id chủ thể hệ thống (`LoaiChuThe.HeThong`); permission code (đồng bộ từ `<TenModule>QuyenHan`); mã danh mục/mục danh mục/tham số hệ thống + giá trị mặc định/mẫu thông báo/tác vụ mà luật hoặc gói yêu cầu seed; đơn vị gốc duy nhất. **Không** gồm: tài khoản, mật khẩu, secret, khóa, email, số điện thoại, dữ liệu demo.
- **Danh tính GitHub**: tài khoản/GitHub App thực hiện push, PR, review, approve, merge (RV-09).
- **Thay đổi vụn**: chỉ sửa chính tả, định dạng, liên kết hỏng, chú thích không đổi nghĩa; không đổi định danh, giá trị, logic, cấu hình, luật, mức BẮT BUỘC/KHUYẾN NGHỊ, tiêu chí kiểm chứng. Một dòng ngoài các loại đó thì không phải vụn.
- **Khu vực nhạy cảm**: xác thực, MFA, phiên, OpenIddict, BFF/cookie, phân quyền và phạm vi dữ liệu, nhật ký an ninh/kiểm toán và chống sửa đổi, mật mã (`FieldEncryption`, `Hash`, quản lý khóa, Data Protection), `Masking`, tải lên tệp và quét malware, security headers/CSP/CSRF/CORS, rate limiting, workflow CI, Dockerfile.

## 2. Chọn giải pháp

**NTLV-GP-01 (BẮT BUỘC) — Thứ tự tiêu chí** (đứng trước thắng đứng sau): 1 Đúng (kể cả ca biên/lỗi); 2 An toàn (cấp độ 3, ASVS L2; không mở rộng bề mặt tấn công); 3 Nhất quán (Modular Monolith, Clean Architecture/module, Vertical Slice, liên module chỉ qua contracts/integration event + Outbox, frontend feature-based standalone/zoneless/signals/OnPush; Foundation sẵn có; đặt tên); 4 Kiểm chứng được; 5 Bảo trì được (không sửa lõi); 6 Hiệu năng đủ dùng single-tenant; 7 Công sức — chỉ chọn giữa các phương án ngang nhau ở 1–6.
*Kiểm chứng:* ADR đề cập đủ 7 tiêu chí (GP-04); không đạt nếu phương án bị loại tốt hơn ở 1–6 mà lý do chỉ là tiêu chí 7.

**NTLV-GP-02 (BẮT BUỘC) — "Dễ hơn", "nhanh hơn", "ít mã hơn", "cho đơn giản", "cho nhanh", "tạm thời", "trước mắt", "sau này" không phải lý do.** Chỉ được xuất hiện (ADR, PR, báo cáo, chú thích) khi kèm lập luận phương án ngang/tốt hơn ở tiêu chí 1–6 GP-01.
❌ "`localStorage` lưu token cho đơn giản, BFF làm sau." ✅ "Testcontainers PostgreSQL chậm hơn vài giây/lớp test nhưng là cách duy nhất kiểm unique index `ix_vai_tro_ma` lọc `da_xoa = false` và `xmin`."
*Kiểm chứng:* lệnh "GP-02" (RV-04); mỗi kết quả có lập luận GP-01 tại chỗ hoặc ADR dẫn chiếu. "Tạm thời" nghĩa nghiệp vụ (tệp tạm thời của luồng tải lên) hợp lệ.

**NTLV-GP-03 (BẮT BUỘC) — ADR được duyệt TRƯỚC khi viết mã phụ thuộc, khi:**
1. Chọn/thêm/thay thư viện, NuGet/npm, `dotnet tool`, GitHub Action bên thứ ba, image Docker cơ sở, dịch vụ container **chưa có bản ghi** trong danh sách duyệt (CAM-12); nâng major của thành phần đã có bản ghi mà không đủ điều kiện ADR rút gọn. Gói con của họ gói đã có bản ghi họ: không cần ADR.
2. Chọn giữa phương án quyết định chốt để ngỏ: Mediator (martinothamar)/Wolverine; Wolverine/DotNetCore.CAP/tự viết cho outbox; Quartz.NET/Hangfire; Shouldly/AwesomeAssertions; NetArchTest/ArchUnitNET; ClosedXML/MiniExcel; điều kiện giấy phép QuestPDF. ADR trong rules (ADR-BE-03, ADR-BE-04, ADR-BE-08, KTB-TEST-01) có hiệu lực khi tài liệu chứa nó được duyệt; lựa chọn chưa có ADR (ClosedXML/MiniExcel, QuestPDF) phải có ADR trước khi gói sang "Đang làm".
3. Đổi kiến trúc: thêm/bớt/tách/gộp module hoặc Foundation; thêm tầng; thêm kênh liên module; đổi tổ chức schema DB; đổi cấu trúc monorepo.
4. Thiết kế/đổi cơ chế bảo mật: luồng xác thực, MFA, vòng đời phiên/token, cookie BFF, mô hình phân quyền/phạm vi dữ liệu, tách nhiệm vụ, chống sửa đổi nhật ký, thuật toán băm/mã hóa, quản lý/xoay khóa, CSP, CORS, rate limiting.
5. Phá hợp đồng công khai: API HTTP đã phát hành, `*.Contracts`, integration event, định dạng mã lỗi/permission code, package nội bộ, template `dotnet new`.
6. Lệch khỏi luật BẮT BUỘC của `docs/rules/` hoặc quyết định chốt (chỉ hiệu lực khi chủ dự án duyệt).
7. Phương án chọn không phải tốt nhất theo GP-01 do ràng buộc ngoài (giấy phép, nền tảng, thời gian chủ dự án): ADR ghi ràng buộc và điều kiện quay lại phương án tốt nhất.

Không cần ADR: lựa chọn trong một slice mà luật đã quy định; sửa lỗi không đổi hợp đồng; refactor không đổi hành vi trong một module; nâng minor/patch khi giấy phép không đổi.

**ADR rút gọn (nâng major không đổi hành vi)** = một mục nhật ký quyết định (`tien-do.md` mục 3), khi đồng thời: (1) SPDX mới = cũ; (2) đã đọc release notes mọi major bị vượt, liệt kê từng thay đổi phá vỡ kèm "không ảnh hưởng" hoặc "đã sửa mã tại <tệp>"; (3) không đổi hành vi công khai (API HTTP, `*.Contracts`, integration event), cấu hình an ninh, giá trị mặc định an ninh; (4) không thuộc khu vực nhạy cảm — OpenIddict, ASP.NET Core Identity, YARP, thư viện mật mã/Data Protection, thư viện kiểm tra tệp, GitHub Action trong workflow có quyền ghi luôn cần ADR đầy đủ. Mục nhật ký gồm: tên; cũ → mới; SPDX; liên kết release notes; bảng thay đổi phá vỡ; SHA commit và CI xanh. Người duyệt: agent quản lý. Cùng PR cập nhật cột phiên bản trong `thu-vien-duoc-duyet.json`. Thiếu một điều kiện thì ADR đầy đủ.
*Kiểm chứng:* PR đổi `Directory.Packages.props`, `package.json`, `.github/workflows/*`, Dockerfile, compose, `*.Contracts`, cấu hình xác thực/phân quyền/CSP mà không dẫn ADR đã duyệt (hoặc mục nhật ký đủ 4 điều kiện) là không đạt. Từ GĐ2: CI kiểm mục 1.

**NTLV-GP-04 (BẮT BUỘC) — Vị trí và nội dung ADR.** Tệp `docs/adr/<4 chữ số>-<ten-kebab-khong-dau>.md`, hoặc mục `ADR-<NHÓM>-<số>` trong rules khi chỉ thuộc phạm vi tài liệu đó. Đủ 7 phần, không để trống: **Trạng thái** (`Đề xuất`/`Đã duyệt`/`Bị thay thế bởi ADR-<số>`, kèm người duyệt, ngày; ADR trong rules mang trạng thái của tài liệu chứa nó); **Bối cảnh** (vấn đề, ràng buộc: cấp độ 3, ASVS L2, giấy phép, .NET 10, single-tenant, Docker Linux); **Phương án** (≥ 2 khả thi thật; nếu duy nhất thì phương án 2 là "giữ hiện trạng/không làm" kèm hệ quả); **Đánh giá** (ưu/nhược ghi số tiêu chí GP-01; tiêu chí mọi phương án ngang nhau ghi một lần, ví dụ "ngang nhau ở tiêu chí 5, 6"; thư viện: SPDX, bảo trì — phiên bản, ngày phát hành gần nhất, hỗ trợ .NET 10/Angular 22/Node 24, lỗ hổng đã biết); **Quyết định** (lý do theo thứ tự tiêu chí); **Hệ quả** (dễ/khó hơn, việc thêm, rủi ro còn lại + giảm thiểu, dòng ma trận ảnh hưởng); **Kiểm chứng** (test kiến trúc, tích hợp, CI).
*Kiểm chứng:* đủ 7 phần, ≥ 2 phương án, mỗi phương án bị loại có ít nhất một ưu điểm thật, đủ tiêu chí 1–7, phương án chọn không thua ở tiêu chí cao hơn trừ GP-03 mục 7.

**NTLV-GP-05 (BẮT BUỘC) — Không tự đổi quyết định đã chốt/ADR đã duyệt.** Cấm tự làm: Keycloak (mọi hình thức) hoặc Duende thay OpenIddict; token về trình duyệt thay BFF; MediatR/AutoMapper thương mại; multi-tenant; tên tiếng Anh cho khái niệm nghiệp vụ; bỏ MFA bắt buộc cho tài khoản quản trị. *Kiểm chứng:* đối chiếu quyết định chốt và ADR đã duyệt.

**NTLV-GP-06 (BẮT BUỘC) — Phương án phù hợp quá khó trong phạm vi gói thì dừng phần đó và báo theo KK-03;** không làm phương án yếu hơn rồi báo hoàn thành. *Kiểm chứng:* như KK-03.

## 3. Danh sách cấm

Mọi mục BẮT BUỘC. Ngoại lệ chỉ qua sổ mục 11 và chỉ cho mục nào mục 11 cho phép.

**NTLV-CAM-01 — Cấm mã giữ chỗ, stub, giá trị giả trong mã sản phẩm** (mọi tệp dưới `src/` trừ project test và `testing`/`mocks` frontend; `deploy/`; `.github/`):
- Chú thích `TODO`, `FIXME`, `HACK`, `XXX`, `TBD`, "làm sau", "tạm thời", "sẽ bổ sung".
- `throw new NotImplementedException()`; `throw new Error('not implemented')` hoặc tương đương.
- Thân rỗng/giá trị cố định thay logic: `return Task.CompletedTask;` trong handler chưa làm gì, `return true;` trong hàm kiểm tra quyền, `return [];` trong service lấy danh sách, `return of(null)`.
- Giá trị giả/cứng thay dữ liệu hoặc cấu hình: mật khẩu, secret, connection string, khóa mã hóa, email/số điện thoại người nhận, Id dữ liệu demo hoặc bản ghi người dùng tạo; Id cố định ngoài dữ liệu tham chiếu hệ thống; dữ liệu mẫu trả từ endpoint thật.
- Endpoint, nút, menu, route trỏ tới chức năng chưa có.

✅ Phần chưa làm **không có trong mã**, nằm trong "Việc chưa làm" (BC-04). **Dữ liệu giả** chỉ trong: project test, builder/fixture, handler MSW, seed riêng Development nạp có điều kiện (không chạy ở Production).

**Dữ liệu tham chiếu hệ thống** được có giá trị cố định trong mã và seed ở mọi môi trường khi đồng thời:
1. Khai báo **đúng một lần** dạng hằng trong lớp hằng của module sở hữu: `*.Contracts` nếu module khác cần tham chiếu (ví dụ `<TenModule>QuyenHan`), ngược lại `*.Domain`; Id chủ thể hệ thống trong `BaseAuth.Foundation.Domain`. Seeder, migration, test dùng hằng đó, không lặp literal.
2. Id cố định chỉ khi bản ghi phải cùng Id ở mọi bản cài và không tham chiếu được bằng mã nghiệp vụ. Bản ghi có mã nghiệp vụ duy nhất tham chiếu bằng mã, Id sinh theo quy tắc khóa chính chung (ADR-0021).
3. Seed idempotent: chạy lặp không tạo trùng, không ghi đè giá trị quản trị viên đã đổi (mặc định chỉ đặt khi chưa tồn tại).
4. Test: (a) integration test chạy migration + seed trên DB trống, kiểm đủ bản ghi bắt buộc; (b) seed lần hai không đổi số bản ghi; (c) test quét mã: literal UUID (`Guid.Parse("…")`, `new Guid("…")`, chuỗi khớp mẫu UUID) trong project nguồn chỉ nằm trong lớp hằng điều kiện 1.
5. Không chứa mật khẩu, secret, khóa, email, số điện thoại, dữ liệu cá nhân. Tài khoản quản trị đầu tiên **không** seed với mật khẩu/email cố định; tạo theo gói `KHOITAO` (`lo-trinh.md`) bằng giá trị đơn vị triển khai cung cấp.

*Kiểm chứng:* tự động (GĐ2) — mục 10 và test điều kiện 4; thủ công — lệnh "CAM-01" không kết quả ngoài project test/`testing`/`mocks`/"tạm thời" nghĩa nghiệp vụ; đọc mọi phương thức mới thân ≤ 2 dòng; đối chiếu mọi giá trị cố định mới với định nghĩa dữ liệu tham chiếu và 5 điều kiện.

**NTLV-CAM-02 — Cấm tắt, bỏ qua, xóa, nới test.** Cấm:
- `[Fact(Skip = "...")]`, `[Theory(Skip = "...")]`, `Assert.Skip(...)`, `Assert.SkipWhen(...)`, `Assert.SkipUnless(...)`, thoát sớm theo môi trường (`if (Environment.GetEnvironmentVariable("CI") is null) return;`).
- `it.skip`, `describe.skip`, `xit`, `xdescribe`, `it.todo`, `test.fixme`, `test.skip`; `.only` ở bất kỳ đâu.
- Xóa test, xóa ca `[Theory]`/`it.each`, xóa assert, đổi assert cụ thể thành lỏng (`ShouldBe(...)` → `ShouldNotBeNull()`; `toEqual(...)` → `toBeTruthy()`).
- Đặt số lần chạy lại khác 0: `retries` Playwright, `retry` Vitest (chung, `describe`/`it`), chạy lại của xUnit hoặc bước CI (chạy lại job đỏ rồi lấy xanh). Giá trị gốc **0**, không ngoại lệ.
- Tăng timeout so với giá trị gốc, ghi tường minh trong `playwright.config.ts` và cấu hình Vitest (`GD2-FE-01`): Playwright `timeout: 30000`, `expect.timeout: 5000`; Vitest `testTimeout: 5000`, `hookTimeout: 10000`. Backend: không dùng `Timeout` của `[Fact]`/`[Theory]` để nới; khởi động container Testcontainers nằm trong fixture. Cấm nâng ở cấu hình chung. Chỉ nới cho **một test** (`test.setTimeout(...)`, `test.slow()`, `timeout` của một `it`) khi thời lượng dài là bản chất luồng (tải tệp rồi chờ quét ClamAV), kèm mục PR "Thay đổi timeout": tên test, thời lượng đo ≥ 3 lần chạy liên tiếp, nguyên nhân chậm, giá trị mới ≤ 2 lần thời lượng đo lớn nhất. Nới để che test flaky là vi phạm.
- Bọc test trong `try/catch` để không đỏ.
- Hạ ngưỡng coverage (`CL-08`: độ phủ dòng ≥ 80% cho `*.Domain`, `*.Application` bị chạm); loại tệp khỏi coverage để đạt ngưỡng; thêm loại trừ vào test kiến trúc (`CL-03`).
- CI: `continue-on-error: true` cho bước build/test/lint/bảo mật; `|| true`, `; exit 0` sau lệnh kiểm tra; `if:` bỏ qua job kiểm tra; đánh dấu check không bắt buộc.

✅ Test flaky điều tra đến nguyên nhân (thứ tự chạy, dữ liệu dùng chung, thời gian thực thay `TimeProvider`, chờ bất đồng bộ sai) và sửa nguyên nhân. Test sai đặc tả sửa theo CAM-09. **Không có ngoại lệ** (mục 11 không nhận).
*Kiểm chứng:* tự động (GĐ2) — CI đọc TRX, Vitest, Playwright, thất bại khi: skipped > 0 ở bất kỳ bộ; `todo` Vitest > 0; Playwright `forbidOnly: true`, `retries: 0`; Vitest `allowOnly: false`, `retry: 0` — tường minh, không dựa mặc định theo `CI`. Plugin ESLint cho Vitest chỉ thêm theo danh sách duyệt, khi có thì rule cấm test tập trung/bị tắt mức `error`. Thủ công — lệnh "CAM-02": mọi kết quả được giải thích; dòng timeout có mục "Thay đổi timeout"; so tổng số test trước/sau (`dotnet test`, `vitest run`), giảm phải có lý do được duyệt.

**NTLV-CAM-03 — Cấm tắt/hạ cấp analyzer, cảnh báo, lint khi không có dòng sổ mục 11:**
- C#: `#pragma warning disable`, `[SuppressMessage]`, `[ExcludeFromCodeCoverage]`, `<NoWarn>`, `<WarningsNotAsErrors>`, `<TreatWarningsAsErrors>false`, `<EnforceCodeStyleInBuild>false`, `<Nullable>disable`, `#nullable disable`, hạ `dotnet_diagnostic.<MÃ>.severity` xuống `suggestion`/`silent`/`none` trong `.editorconfig`/`.globalconfig`, `<NuGetAudit>false`, `<NuGetAuditLevel>` khác `low`, `<NuGetAuditMode>` khác `all`, đặt lại hai thuộc tính này ngoài `Directory.Build.props` gốc của `src/backend/`, `<NuGetAuditSuppress>`, toán tử `!` chỉ để tắt cảnh báo nullable mà không chứng minh khác null.
- TypeScript/Angular: `// eslint-disable-next-line`, `/* eslint-disable */`, `@ts-ignore`, `@ts-expect-error`, `@ts-nocheck`, kiểu `any` hoặc `as unknown as X` để né lỗi kiểu, tắt `strict`/`strictTemplates`/`noImplicitAny`, hạ mức rule trong `eslint.config.js`, `// prettier-ignore`.
- npm: `npm audit` với `--audit-level` khác `low`, với `--omit=dev`/`--omit dev`/`--production`, hoặc chỉ một phần cây; `overrides` chỉ để né cảnh báo audit mà không có dòng sổ.
- `git commit --no-verify`, bỏ qua hook husky/lint-staged/commitlint.

**Ngưỡng lỗ hổng phụ thuộc (duy nhất toàn dự án):** mọi lỗ hổng đã công bố, **mọi mức** từ `Low`, trong **mọi** phụ thuộc (trực tiếp + bắc cầu; npm gồm `devDependencies`) làm kiểm tra thất bại. Ghi đúng hai nơi:
- Backend: `src/backend/Directory.Build.props` đặt `NuGetAudit=true`, `NuGetAuditMode=all`, `NuGetAuditLevel=low`; `TreatWarningsAsErrors=true`; `NU1901`–`NU1904` thành lỗi build.
- Frontend: script npm kiểm lỗ hổng trong `src/frontend/package.json` (tên chốt ở `GD2-FE-01`) chạy đúng `npm audit --audit-level=low`; CI và người viết gọi script đó.

`CL-06`, `GD2-CI-01`, BC-02 chỉ dẫn chiếu ngưỡng này (NTLV-CAM-03), không lặp lệnh; nơi khác ghi ngưỡng khác là mâu thuẫn (mục 0). **Ngoại lệ chỉ ghi ở sổ mục 11 (`NTLV-NL-<số>`)**, kèm `<NuGetAuditSuppress>` khi cần; không có nơi ghi ngoại lệ thứ hai (QD-023).
Lỗ hổng chưa có bản vá: không tắt kiểm tra; ghi "Điểm không chắc chắn" kèm mã advisory, đường phụ thuộc, đánh giá khả năng khai thác, đề xuất (thay gói, ghim bắc cầu đã vá bằng CPM/`overrides`, hoặc miễn trừ). Ghim bắc cầu đã vá không phải miễn trừ nhưng cần dòng sổ mục 11 để xóa khi gói cha tự nâng. Miễn trừ advisory **chưa có bản vá**: backend `<NuGetAuditSuppress>` đúng URL advisory, chỉ với dòng sổ mục 11 `NTLV-NL-<số>` do chủ dự án duyệt (mã advisory, đường phụ thuộc, lý do không khai thác được, ngày hết hạn), xóa cả chỉ thị lẫn dòng sổ trong PR đầu tiên có bản vá; frontend không miễn trừ từng advisory: thay gói, hoặc ADR do chủ dự án duyệt thêm công cụ audit có danh sách miễn trừ — không đổi tham số lệnh audit.

✅ `#pragma warning disable CA1031 // NTLV-NL-002: <lý do> (KTB-OB-03)` chỉ tại vị trí ghi trong dòng sổ, phạm vi một mệnh đề `catch`, có `#pragma warning restore CA1031`. ❌ `#pragma warning disable` không dòng sổ, không restore.
Cấu hình hạ mức mà **chính một luật BẮT BUỘC** quy định (ví dụ DT-NET-07: `dotnet_diagnostic.CA1707.severity = none` trong `src/backend/tests/.editorconfig`) vẫn cần dòng sổ dẫn mã luật đó và chú thích `NTLV-NL-<số>` tại dòng cấu hình; không tạo dòng sổ chỉ vì "luật khác cho phép" khi luật đó không nêu đúng mã cảnh báo và đúng tệp. Ngoại lệ đặt tên (`DT-*`) đi qua bảng "Ngoại lệ đã duyệt" của `tu-dien-thuat-ngu.md` mục 7; chỉ thị chặn cảnh báo analyzer/lint ghi ở sổ mục 11.
*Kiểm chứng:* tự động (GĐ2) — test quét mã: mọi `#pragma warning disable`, `SuppressMessage`, `NoWarn`, `WarningsNotAsErrors`, `@ts-expect-error` chứa `NTLV-NL-<số>` có trong mục 11 và đúng vị trí; ESLint `linterOptions.noInlineConfig: true`, `reportUnusedDisableDirectives` mức `error` (ngoại lệ ESLint chỉ khai báo trong `eslint.config.js` kèm `NTLV-NL-<số>`); test đọc `Directory.Build.props` xác nhận ngưỡng và không `.csproj`/`.props` nào khác đặt `NuGetAudit*`; thủ công — lệnh "CAM-03" và đối chiếu mục 11.

**NTLV-CAM-04 — Cấm mock thay test tích hợp PostgreSQL thật.** Hành vi phụ thuộc DB phải có integration test trên PostgreSQL thật trong Testcontainers (cùng major với môi trường triển khai), Respawn làm sạch giữa test. Hành vi phụ thuộc DB gồm: truy vấn LINQ/SQL (lọc, sắp xếp, phân trang, phạm vi dữ liệu theo cây đơn vị), ràng buộc và chỉ mục (unique, khóa ngoại, check), global query filter xóa mềm, concurrency token `xmin`, giao dịch và outbox, migration, ánh xạ enum sang chuỗi, mã hóa trường khi lưu/đọc, chống sửa đổi nhật ký (trigger/quyền/chuỗi băm).
Cấm: `UseInMemoryDatabase`, `UseSqlite` thay PostgreSQL; mock `I<TenModule>DbContext`, `DbContext`, `DbSet<T>` (`Substitute.For<IPhanQuyenDbContext>()`); mock `I<KhaiNiem>Repository` (ADR-BE-06) trong test **nhằm kiểm** các hành vi trên.
Được NSubstitute/fake trong unit test (`BaseAuth.Modules.<TenModule>.UnitTests`) cho: logic domain, validator, handler phụ thuộc thuần không chạm DB (KTB-TEST-03), `TimeProvider`. Dịch vụ ngoài dùng phương án gần thật nhất: WireMock.Net (HTTP), Mailpit (SMTP), SeaweedFS (kho đối tượng S3), Valkey và ClamAV bằng container.
✅ Unit test `TaoVaiTroValidatorTests` + integration test trong `BaseAuth.Api.IntegrationTests` (`PostgreSqlFixture`, Respawn) gọi `POST /api/v1/phan-quyen/vai-tro` hai lần cùng mã → lần hai ProblemDetails `code` = `PhanQuyen.VaiTro.MaDaTonTai` (KTB-LOI-02); xóa mềm rồi tạo lại cùng mã thì thành công.
*Kiểm chứng:* tự động (GĐ2) — KTB-AT-25 (gói `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` không xuất hiện); thủ công — mỗi slice mới có truy vấn/ghi DB có ≥ 1 integration test trong `BaseAuth.Api.IntegrationTests` trên `PostgreSqlFixture`; lệnh "CAM-04" không kết quả; chỉ có unit test với mock là không đạt.

**NTLV-CAM-05 — Cấm "tương tự cho phần còn lại".** Cấm trong mã, test, tài liệu, báo cáo, PR, câu trả lời agent: "tương tự…", "làm tương tự cho các module khác", "để ngắn gọn…", "v.v.", "...", "…", "phần còn lại giữ nguyên", "các trường hợp khác tương tự", liệt kê một ví dụ thay danh sách đầy đủ. Gói yêu cầu N mục (8 module, mọi endpoint, mọi khóa i18n `vi`/`en`, mọi dòng ma trận liên quan) thì kết quả có đủ N mục viết tường minh. "…"/"..." chỉ dùng: biến trong mẫu (`<Slice>`, `Chua…`); "đối số bất kỳ" trong ví dụ mã của rules (`Assert.Skip(...)`); đoạn mã trích ngắn ghi rõ "trích". `DT-QH-01..04` nghĩa là liệt kê đủ 01 đến 04.
❌ "Đã thêm permission code cho PhanQuyen; các module khác tương tự." ✅ Liệt kê đủ từng lớp `<TenModule>QuyenHan`/hằng, hoặc ghi module **chưa** làm vào "Việc chưa làm".
*Kiểm chứng:* lệnh "CAM-05", kết quả ngoài trường hợp được phép là không đạt; reviewer đếm số mục thực có so với số mục yêu cầu.

**NTLV-CAM-06 — Cấm làm một phần rồi báo hoàn thành.** Chỉ báo "hoàn thành" khi mọi mục phạm vi và mọi mục DoD (mục 6) đạt; còn mục chưa đạt thì "hoàn thành một phần" kèm liệt kê đủ (BC-04). Không đổi phạm vi cho khớp phần đã làm.
*Kiểm chứng:* bảng đối chiếu từng mục phạm vi với tệp/test; mục không bằng chứng mà báo "hoàn thành" là không đạt và là VP-02.

**NTLV-CAM-07 — Cấm nuốt exception và lỗi.** Cấm:
- `catch { }`, `catch (Exception) { }`, `catch (Exception) { return null; }`, `catch (Exception ex) { _logger.LogError(ex, ...); }` rồi tiếp tục như thành công.
- Bắt `Exception` chung (`catch (Exception)`, `catch (Exception ex)`, `catch` không kiểu) ngoài **danh sách đóng vị trí biên** dưới đây. Ngoài đó chỉ bắt kiểu cụ thể mã biết xử lý, đúng nơi kiến trúc quy định: handler không có `catch` (KTB-AT-23); chuyển `DbUpdateConcurrencyException` thành `HeThong.ConcurrencyToken.XungDot` và unique index vi phạm thành lỗi miền nằm trong `IExceptionHandler` của Foundation và repository (KTB-LOI-02).
- Gọi bất đồng bộ không chờ (`_ = GuiAsync(...)`, `async void` ngoài event handler framework).
- Frontend: `.subscribe({ error: () => {} })`, `catchError(() => of([]))`, `catchError(() => EMPTY)` che lỗi khỏi người dùng, `.catch(() => {})`, `try { ... } catch { }`.
- Thông báo lỗi chung chung ("Có lỗi xảy ra") không có mã lỗi và không log có correlation ID.

**Danh sách đóng vị trí biên được bắt `Exception` chung** — chỉ hai vị trí, trong dịch vụ phát outbox của `BaseAuth.Foundation.Infrastructure` (ADR-BE-04, KTB-OB-03), mỗi vị trí có dòng sổ NTLV-NL-002 cho `CA1031`: (1) quanh lời gọi **một** handler integration event cho **một** bản ghi outbox (KTB-OB-03 bước 3); (2) quanh **một vòng quét** của `BackgroundService`.
Điều kiện tại cả hai: (a) `when` loại trường hợp đang dừng (`OperationCanceledException` khi `stoppingToken` đã hủy phải lan ra); (b) log có cấu trúc qua `LoggerMessage`, mức `Error`, kèm `CorrelationId` (khi có) và Id bản ghi, không kèm nội dung event chưa che; (c) vị trí 1: tăng số lần thử lại, lưu thông tin lỗi vào bản ghi outbox, **không** đánh dấu đã xử lý; vị trí 2: không đánh dấu bản ghi nào đã xử lý, chờ chu kỳ kế; (d) integration test chứng minh: handler ném exception thì bản ghi không đánh dấu xong và số lần thử lại tăng; mất kết nối DB trong một vòng quét thì dịch vụ vẫn chạy vòng kế.
**Không** thuộc danh sách: job Quartz.NET (KTB-TV-01; listener TacVuNen ghi `LanChay` với `KetQua.ThatBai`); hub SignalR; middleware/endpoint (lan tới `IExceptionHandler` toàn cục của `BaseAuth.Foundation.Api` → ProblemDetails `500` `HeThong.Loi.KhongXacDinh`, `api.md`; middleware tự viết không bọc `next` trong `catch` chung). Thêm vị trí vào danh sách là sửa luật này (CAM-14) kèm dòng sổ mới do chủ dự án duyệt.

✅ Exception không xử lý được lan tới bộ xử lý lỗi toàn cục → ProblemDetails (RFC 9457) có `code`, `traceId`, `correlationId`, không lộ nội bộ (`api.md`). Lỗi nghiệp vụ dự đoán được trả qua `Result`/`LoiMien` mã theo DT-KHAC-01 (ADR-BE-05, KTB-LOI-01). Lỗi gửi thông điệp ghi trạng thái thất bại vào `ThongDiep`, retry theo Polly, log có cấu trúc. Frontend: interceptor lỗi dùng chung hiển thị theo khóa `loi.*`; component chỉ bắt lỗi khi có xử lý cụ thể cho mã đó.
*Kiểm chứng:* tự động (GĐ2) — mục 10 (mức `error`) và KTB-AT-23; `CA1031` chỉ chặn tại hai vị trí NTLV-NL-002; thủ công — lệnh "CAM-07"; mỗi `catch`/`catchError` mới bắt kiểu cụ thể và (a) ném lại, (b) chuyển thành `Result`/ProblemDetails có mã, hoặc (c) ghi trạng thái thất bại truy vết được; không đạt nếu khối kết thúc mà người gọi không biết đã có lỗi.

**NTLV-CAM-08 — Cấm báo hoàn thành khi chưa build, test, lint.** Báo cáo kèm bằng chứng mục 4 cho đúng commit cuối. "Đã build trên máy tôi" không đầu ra = không bằng chứng; kết quả commit cũ không có giá trị cho commit mới. Không chạy được lệnh (thiếu Docker, mạng) thì ghi "chưa kiểm chứng" kèm nguyên nhân (KK-06), không ghi "đạt".
*Kiểm chứng:* reviewer chạy lại lệnh trên commit báo cáo; không đạt nếu thiếu lệnh bắt buộc BC-02 hoặc kết quả khác. Từ GĐ2: CI xanh trên commit cuối là điều kiện cần.

**NTLV-CAM-09 — Cấm sửa test cho khớp mã sai.** Test thất bại: xác định bên sai **theo đặc tả** (gói, ADR, luật, từ điển, yêu cầu tuân thủ), không theo bên dễ sửa. Cấm: đổi giá trị mong đợi thành giá trị mã đang trả mà không chứng minh đúng đặc tả; chấp nhận snapshot Verify (`*.received.*` → `*.verified.*`) hoặc `vitest -u` mà không đọc từng thay đổi; đổi đầu vào test để tránh ca làm mã lỗi.
❌ Test `DangNhap_KhiSaiMatKhau5Lan_TamKhoaTaiKhoan` đỏ vì mã khóa ở lần 6; đổi test thành 6 lần. ✅ Đối chiếu `ChinhSachMatKhau.SoLanDangNhapSaiToiDa` → sửa mã; nếu đặc tả thật là 6, PR ghi nguồn đặc tả và lý do test cũ sai.
*Kiểm chứng:* mọi thay đổi giá trị mong đợi/snapshot có mục PR "Test đã sửa": test nào, giá trị cũ, mới, nguồn đặc tả; thiếu hoặc giá trị mới trái đặc tả là không đạt.

**NTLV-CAM-10 — Cấm hạ chuẩn bảo mật để "chạy được"** (danh sách không đầy đủ; mọi thay đổi làm yếu kiểm soát an ninh đều thuộc mục này):
- Xác thực/phân quyền: `[AllowAnonymous]`/`AllowAnonymous()` cho endpoint nghiệp vụ; endpoint thiếu permission code (DT-QH-04); bỏ phạm vi dữ liệu trong truy vấn; tắt MFA bắt buộc cho vai trò quản trị trong seed/cấu hình; nới chính sách mật khẩu, khóa tài khoản, thời gian sống phiên/token so với **giá trị đã chốt**: ADR-0005 (access token, refresh token, mã ủy quyền; luồng OIDC), ADR-0006 (phiên BFF, cookie), ADR-0012 (thuật toán, số vòng băm mật khẩu), tài liệu luật xác thực (mặc định và tối thiểu của `ChinhSachMatKhau`, gồm `SoLanDangNhapSaiToiDa`). `appsettings.json`/seed lỏng hơn, hoặc validator cho quản trị viên đặt lỏng hơn tối thiểu, là vi phạm; đổi lúc chạy **trong** giới hạn chốt thì không. Giá trị chưa duyệt: gói phụ thuộc giữ "Chưa bắt đầu" (`lo-trinh.md` mục 0), không tự chọn.
- BFF/trình duyệt: token trong `localStorage`/`sessionStorage`/bộ nhớ JavaScript; cookie thiếu `HttpOnly`, `Secure`, hoặc `SameSite` khác `Strict`; `DisableAntiforgery()`; CORS `AllowAnyOrigin`/`AllowCredentials` với origin rộng; tắt Trusted Types (`require-trusted-types-for 'script'`).
- CSP `script-src` (và `default-src` khi đóng vai trò đó): cấm `'unsafe-inline'`, `'unsafe-eval'`, `'unsafe-hashes'`, `*`, `data:`, `http:`, `https:`. Script nạp bằng nonce mỗi request do BFF sinh + `'strict-dynamic'` (`lo-trinh.md` gói BFF phục vụ tệp tĩnh). Không ngoại lệ: không ADR nào do agent đề xuất nới được; chỉ chủ dự án đổi bằng sửa chính luật này.
- CSP `style-src`: mục tiêu nonce (BFF chèn cùng nonce cho `<style>` Angular sinh, qua cơ chế nonce CSP của Angular). `'unsafe-inline'` bị cấm **trừ khi** có ADR CSP (GP-03 mục 4) được chủ dự án duyệt, dựa trên spike chứng minh thư viện UI đã chọn không chạy được với nonce, ghi rõ chỉ thị CSP chính xác và điều kiện quay lại nonce. Thuộc tính `style` qua binding Angular dùng CSSOM nên không cần `'unsafe-inline'`.
- HTML không tin cậy: cấm `bypassSecurityTrustHtml`, `bypassSecurityTrustStyle`, `bypassSecurityTrustScript`, `bypassSecurityTrustUrl`, `bypassSecurityTrustResourceUrl`; cấm gán `innerHTML`/`outerHTML`/`insertAdjacentHTML` trực tiếp. Ngoại lệ duy nhất: vị trí hiển thị HTML được ADR cho phép đích danh (`lo-trinh.md`, gói frontend Trusted Types/DOMPurify), tại đó HTML **bắt buộc** qua DOMPurify trong Trusted Types policy duy nhất của ứng dụng trước khi gán.
- Truyền tải/mật mã: `DangerousAcceptAnyServerCertificateValidator`, `ServerCertificateCustomValidationCallback = (...) => true`, `RequireHttpsMetadata = false` ngoài Development, thuật toán yếu hơn ADR, khóa/secret ghi cứng hoặc commit.
- Npgsql: connection string có `Trust Server Certificate=true` (mọi cách viết); `SSL Mode` khác `VerifyFull` ở môi trường khác Development (cấm `Disable`, `Allow`, `Prefer`, `Require`, `VerifyCA`). Connection string Testcontainers trong project test không thuộc mục này.
- Dữ liệu/nhập liệu: `FromSqlRaw`/`ExecuteSqlRaw*` (cấm hoàn toàn; chỉ `FromSql`/`ExecuteSql` với chuỗi nội suy tham số hóa — KTB-AT-32); nối chuỗi vào SQL bằng cách khác; bỏ validator server vì "client đã kiểm"; tắt quét malware hoặc cho tải xuống tệp chưa quét; ghi mật khẩu/token/secret/dữ liệu cá nhân chưa che vào log/nhật ký.
- Vận hành: bật Scalar/OpenAPI UI ở Production; trả stack trace, thông điệp exception, SQL, tên bảng/ràng buộc trong ProblemDetails ngoài `Development` (`api.md`); tắt rate limiting endpoint xác thực; tắt security headers; bỏ qua cảnh báo NuGetAudit/`npm audit`.
- Container chạy `root`: (a) image `api`, `bff` (DT-TK-02) có `USER` không phải root ở giai đoạn cuối Dockerfile, không ngoại lệ; (b) dịch vụ bên thứ ba trong `deploy/compose*.yaml` có tiến trình chính UID ≠ 0 sau khởi động — đặt `user:` không root khi image hỗ trợ, hoặc image có entrypoint chính thức tự hạ quyền; (c) dịch vụ còn UID 0 chỉ khi có tên trong danh sách ngoại lệ ADR-0018 kèm lý do và biện pháp bù (`read_only`, `cap_drop: [ALL]`).
- `#if DEBUG` hoặc kiểm tên môi trường để bỏ qua kiểm soát an ninh.

Khác biệt Development/Production hợp lệ (Mailpit, `dotnet dev-certs`, Aspire dashboard) chỉ khai báo trong cấu hình theo môi trường (`appsettings.Development.json`, AppHost), không đổi logic kiểm soát an ninh trong mã, và được liệt kê trong tài liệu triển khai.
**Không có ngoại lệ** qua sổ mục 11; lệch phải qua ADR được chủ dự án duyệt (GP-03 mục 4, 6).
*Kiểm chứng:* tự động (GĐ2) — test tích hợp DT-QH-04 (mọi endpoint đúng một permission code), cookie DT-KHAC-11, security headers/CSP, ProblemDetails ở `Production` (`api.md`), BannedApiAnalyzers KTB-AT-30..32, test kiến trúc cấm API nguy hiểm; test cấu hình đọc mọi `appsettings.*.json` khác Development và compose: không `Trust Server Certificate`, `SSL Mode` = `VerifyFull`; job CI kiểm UID tiến trình chính mọi container sau khi compose `healthy` (`docker compose top`): UID ≠ 0 hoặc có tên trong ngoại lệ ADR-0018; thủ công — lệnh "CAM-10"; reviewer xác nhận từng kết quả hợp lệ (ví dụ `AllowAnonymous` trên endpoint đăng nhập theo ADR) và ghi vào nhận xét review.

**NTLV-CAM-11 — Cấm copy-paste thay Foundation.** Logic xuyên suốt dùng Foundation, không chép vào module: xử lý lỗi/ProblemDetails, correlation ID, chủ thể hiện tại (`IChuTheHienTai`, không đọc `ClaimsPrincipal` — DT-TRON-07), khóa cache (`CacheKey.Tao`), phân trang (`PagedResult<T>`), nhật ký kiểm toán/an ninh, phạm vi dữ liệu, `Masking`, `FieldEncryption`, idempotency, outbox, kiểm tra quyền, interceptor lỗi/CSRF, thành phần `shared` frontend.
Foundation chưa đủ: mở rộng nó (kèm test) trong cùng gói hoặc báo agent quản lý để có gói riêng; không chép rồi sửa. Logic xuyên suốt xuất hiện ở module thứ hai thì đưa vào Foundation.
❌ Module ToChuc tự viết bộ chuyển `DbUpdateConcurrencyException` → ProblemDetails. ❌ Component tự gọi `HttpClient` và tự dịch mã lỗi thay vì interceptor trong `core`.
*Kiểm chứng:* tự động một phần — DT-TRON-07, DT-KHAC-08; thủ công — với mọi khối logic mới ≥ 10 dòng, tìm logic tương đương trong Foundation và module khác; khối tương đương về nghĩa mà diff không dùng lại là không đạt.

**NTLV-CAM-12 — Cấm thêm phụ thuộc ngoài danh sách duyệt.** Mọi phụ thuộc trực tiếp mới (NuGet, npm kể cả `devDependencies`, `dotnet tool`, GitHub Action bên thứ ba, image Docker cơ sở, dịch vụ container trong `deploy/` hoặc AppHost) phải có bản ghi trong `docs/adr/thu-vien-duoc-duyet.json` **trước** khi thêm; chưa có thì ADR (GP-03 mục 1).

**Tệp `thu-vien-duoc-duyet.json`**: mảng JSON bản ghi, tên khóa/giá trị liệt kê do ADR-0007 chốt theo `dat-ten.md`. Trường: **Loại** (gói NuGet; gói npm; `dotnet tool`; GitHub Action; image Docker cơ sở (`FROM`); dịch vụ container); **Tên** (chính xác, hoặc tiền tố họ gói kết thúc bằng dấu chấm như `OpenIddict.`; Action `<chủ>/<tên>`; image: tên không tag); **Phiên bản** (khoảng được duyệt; Action/image: phiên bản ứng với SHA/digest ghim); **Giấy phép** (SPDX; dịch vụ container: SPDX hoặc tên nguyên văn khi không có SPDX); **Căn cứ** (`ADR-NNNN`, `ADR-BE-<số>`, mã luật, hoặc mục nhật ký ADR rút gọn); **Ghi chú** (điều kiện dùng, nghĩa vụ giấy phép).
Cập nhật tệp chỉ qua PR có căn cứ đã duyệt; PR tuân CAM-14 (không gộp với mã cần nó để đạt, trừ khi căn cứ đã duyệt trước). Duyệt bản ghi mới: chủ dự án (qua ADR); cập nhật phiên bản theo ADR rút gọn: agent quản lý. ADR-0007 tạo tệp với bản ghi ban đầu cho mọi thành phần quyết định chốt và ADR đã duyệt chọn; `GD2-CI-01` dựng job CI đọc tệp.

**Họ gói.** Bản ghi họ gói (tiền tố ≥ 2 đoạn, ví dụ `Microsoft.Extensions.`, `Microsoft.AspNetCore.`, `Microsoft.EntityFrameworkCore.`, `OpenIddict.`, `Testcontainers.`) bao phủ mọi gói bắt đầu bằng tiền tố đó khi đồng thời: cùng chủ sở hữu đã xác minh trên nuget.org/npm (cùng scope npm) với gói nêu trong căn cứ; giấy phép gói con thuộc tập D nhóm 1 (ngoài tập D cần bản ghi riêng; kiểm bằng công cụ liệt kê giấy phép); không thuộc danh sách cấm. Cấm họ gói một đoạn (`Microsoft.`, `System.`). Danh sách cấm luôn thắng họ gói (`Microsoft.EntityFrameworkCore.InMemory` vẫn cấm dù họ `Microsoft.EntityFrameworkCore.` được duyệt). Gói nền tảng bắt buộc mà quyết định chốt không nêu tên (Npgsql, provider EF Core PostgreSQL, gói snake_case EF Core, `Testcontainers.PostgreSql`, `dotnet-ef`, actionlint) phải có bản ghi riêng hoặc thuộc họ gói; ADR-0007 tạo ngay từ đầu.

**Giấy phép — ba nhóm** (tập cụ thể do ADR-0007 quyết; khi khác ADR-0007 đã duyệt thì ADR-0007 thắng):
1. **Liên kết vào mã hoặc chạy trong build/test/CI** (NuGet, npm, `dotnet tool`, GitHub Action), theo tầng:
   - Trực tiếp: tập D = {`MIT`, `Apache-2.0`, `BSD-2-Clause`, `BSD-3-Clause`} (QĐ 1), cộng ngoại lệ có tên do chủ dự án duyệt: `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL` giấy phép `PostgreSQL` (QĐ 3), ghi ở cột "Ghi chú" kèm căn cứ.
   - Bắc cầu nằm trong sản phẩm phân phối (assembly trong image `api`/`bff`, JavaScript trong bundle): tập G = D ∪ {`ISC`, `0BSD`, `BlueOak-1.0.0`, `PostgreSQL`, `CC0-1.0`, `Unlicense`} (QĐ 2).
   - Bắc cầu chỉ chạy lúc build/test, không nằm trong sản phẩm: G ∪ {`MPL-2.0`, `CC-BY-4.0`}, dùng nguyên bản không sửa (QĐ 4).
   - Giấy phép khác (source-available, miễn phí có điều kiện doanh thu, copyleft): ADR do chủ dự án duyệt nêu điều kiện (ví dụ QuestPDF, QĐ 6).
2. **Dịch vụ và môi trường chạy dạng container** (PostgreSQL, máy chủ vai trò `valkey`, kho đối tượng, ClamAV, Mailpit): cho phép giấy phép nguồn mở được OSI công nhận, kể cả copyleft (`GPL-2.0-only` của ClamAV), với điều kiện dùng nguyên bản, không sửa, không phân phối lại bản sửa, không liên kết mã dịch vụ vào mã base (QĐ 5). Bản ghi ghi giấy phép theo **đúng phiên bản image ghim** và nghĩa vụ; ADR-0013, ADR-0018 và tài liệu triển khai ghi lại. Giấy phép không phải nguồn mở OSI (SSPL, RSAL, BSL, source-available) cần ADR do chủ dự án duyệt, so sánh với phương án nguồn mở; Redis server ≥ 7.4 và MinIO (`AGPL-3.0`) thuộc trường hợp này nên ADR-0007 QĐ 5 chọn Valkey (`BSD-3-Clause`) cho vai trò `valkey`, ADR-0013 chọn SeaweedFS (`Apache-2.0`) cho kho đối tượng (QD-025).
3. **Image cơ sở Docker** (`FROM` trong Dockerfile; tầng riêng, **không** theo tập D, G, không xét giấy phép từng gói hệ điều hành bên trong; QĐ 9, QD-027): chỉ image chính thức của Microsoft (`mcr.microsoft.com/dotnet/*`, biến thể chiseled), image Node/nginx chính thức, hoặc distroless/chiseled từ nhà phân phối uy tín; ghim digest; quét Trivy `image` bắt buộc (`git-ci.md` GCI-CI-05). Image ngoài danh mục này cần ADR do chủ dự án duyệt. Image dịch vụ (nhóm 2) không thuộc nhóm này.

Điều kiện chung mọi bản ghi: còn bảo trì; hỗ trợ .NET 10 hoặc Angular 22/Node 24 (khi áp dụng); không lỗ hổng chưa vá theo ngưỡng CAM-03. PR thêm phụ thuộc ghi SPDX từng gói (KTB-PT-02).
**SonarAnalyzer.CSharp**: giấy phép "SONAR Source-Available License v1.0" (tra 2026-11-29), không thuộc nhóm 1; **không** có bản ghi và **không được thêm** (kết luận `CH-01` (B), 2026-11-30, `tien-do.md` mục 4; ba rule Sonar thay bằng công cụ nhóm 1 theo mục 10). Mọi kiểm tra mục 10 dùng công cụ thuộc nhóm 1.

**Gói bị cấm:**
- (a) Quyết định chủ dự án — chỉ chủ dự án đổi; agent không viết ADR đề xuất gỡ cấm: `MediatR` ≥ 13.0.0; `AutoMapper` ≥ 15.0.0; `MassTransit` ≥ 9.0.0; `FluentAssertions` ≥ 8.0.0; mọi `Duende.*`.
- (b) ADR/luật — ADR mới thay thế, chủ dự án duyệt (GP-05): `MediatR` < 13.0.0, `AutoMapper` < 15.0.0 (ADR-0008, ADR-0009; KTB-PT-02); mọi `Hangfire*` (ADR-BE-08, ADR-0011); Wolverine làm outbox (ADR-BE-04, ADR-0010); `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.EntityFrameworkCore.Sqlite` (KTB-PT-02, KTB-TEST-04); `primeng`, mọi `@primeuix/*`, `@primeng/*` (ADR-0007 QĐ 6, ADR-0014); `QuestPDF` khi chưa có ADR riêng được duyệt (ADR-0007 QĐ 6).
- Keycloak và Duende IdentityServer mọi hình thức (package, image, dịch vụ ngoài) bị cấm (GP-05); CI kiểm cả tên image trong compose.

Cách thêm: NuGet qua Central Package Management (`Directory.Packages.props`), cấm `VersionOverride` và `Version` trong `.csproj`; npm ghi phiên bản trong `package.json`, commit `package-lock.json`; GitHub Action ghim commit SHA đầy đủ; image ghim digest.
*Kiểm chứng:* tự động (GĐ2) — job CI so `thu-vien-duoc-duyet.json` với `Directory.Packages.props`, `package.json` (dependencies + devDependencies), `dotnet-tools.json`, `uses:` trong `.github/workflows/`, `FROM` Dockerfile, `image:` compose; phụ thuộc không bản ghi (tên chính xác hoặc họ gói) hoặc trong danh sách cấm làm job thất bại; công cụ liệt kê giấy phép quét cả cây NuGet và npm theo các tập nhóm 1 và kiểm bundle không chứa mã gói chỉ build/test; NuGetAudit và `npm audit` theo CAM-03; thủ công — lệnh "CAM-12", đối chiếu từng dòng thêm với tệp danh sách và căn cứ.

**NTLV-CAM-13 — Cấm thao tác git phá vỡ quy trình** (quyết định chốt "không force push"):
- Cấm **mọi** dạng force push — `--force`, `-f`, `--force-with-lease`, `--force-if-includes`, refspec tiền tố `+` — lên **mọi** nhánh remote, kể cả nhánh một người dùng, chưa có PR. Không ngoại lệ.
- Cấm xóa rồi tạo lại nhánh đã push để thay lịch sử.
- Sai sót trong commit đã push sửa bằng **commit mới** (kể cả `git revert`). `git rebase`, `git commit --amend`, squash cục bộ chỉ cho commit **chưa từng push**. Cập nhật nhánh theo `main` bằng merge `main` vào nhánh. Squash merge PR do GitHub thực hiện được phép.
- Cấm push trực tiếp lên `main` sau lần push đầu tiên (lần đầu chỉ sau khi chủ dự án duyệt rules).
- Cấm commit tệp bí mật (`.env`, khóa, chứng chỉ, `appsettings.*.json` chứa secret thật); cấm `--no-verify`.

Commit cục bộ được phép bất kỳ lúc. Sau lần push đầu, mỗi gói làm trên nhánh `gd<số>/<nhom-viet-thuong>-<số thứ tự>`, một PR (`lo-trinh.md` mục 1.1).
*Kiểm chứng:* tự động (GĐ2) — ruleset mọi nhánh (`~ALL`) bật "Block force pushes"; ruleset `main` thêm "Restrict deletions" (`GD2-CI-01`); branch protection `main` theo RV-09; quét secret trong CI; thủ công — PR đi từ nhánh riêng, không sự kiện "force-pushed" trong dòng thời gian PR, lịch sử `main` không bị viết lại.

**NTLV-CAM-14 — Cấm sửa luật, từ điển, ngưỡng để hợp thức hóa vi phạm.** Cấm sửa `docs/rules/*`, `tu-dien-thuat-ngu.md`, `.editorconfig`, `Directory.Build.props`, `eslint.config.js`, cấu hình test kiến trúc, ngưỡng coverage, danh sách thư viện **trong cùng PR** với mã cần thay đổi đó để đạt, trừ khi thay đổi luật đã duyệt trước theo quy trình của tài liệu đó (ví dụ từ điển mục 6). Agent viết mã không tự sửa từ điển: báo agent quản lý.
*Kiểm chứng:* PR chứa đồng thời thay đổi các tệp trên và mã nguồn thì thay đổi luật phải có phê duyệt riêng (ADR, dòng lịch sử có người duyệt, hoặc commit từ điển đứng trước); không có là không đạt.

## 4. Bằng chứng khi báo hoàn thành

**NTLV-BC-01 (BẮT BUỘC) — Báo cáo theo mẫu** (mô tả PR hoặc báo cáo agent gửi agent quản lý), đủ phần, đúng thứ tự. Phần không có nội dung ghi đúng "Không có.".
- **Mẫu đầy đủ** (tiêu đề `##` theo thứ tự): **Gói việc** (mã, mức model Mạnh/Tiêu chuẩn, phiên/người viết) → **Trạng thái** (Hoàn thành | Hoàn thành một phần | Bị chặn) → **Phạm vi** (bảng: mục gói; Đạt/Chưa làm/Không áp dụng; bằng chứng) → **Lệnh đã chạy và kết quả** (`Commit: <SHA đầy đủ>`; bảng: lệnh, thư mục, dòng tổng kết nguyên văn) → **Lệnh không chạy được** (lệnh, nguyên nhân, phần "Chưa kiểm chứng") → **Definition of Done** (mục DoD mục 6 và `CL-*`/DoD-UC/DoD-MH: Đạt/Không áp dụng + lý do, bằng chứng) → **Test đã sửa (CAM-09)** → **Ngoại lệ sử dụng** (mã `NTLV-NL-*`, ngoại lệ đặt tên) → **ADR liên quan** → **Việc chưa làm** → **Điểm không chắc chắn** → **Giả định đã đặt** → **Dòng ma trận tuân thủ đã cập nhật**.
- **Mẫu rút gọn** — chỉ khi (a) mọi tệp đổi nằm dưới `docs/`, hoặc (b) thay đổi vụn ở bất kỳ đâu; một tệp ngoài hai trường hợp là dùng mẫu đầy đủ. Thứ tự: **Gói việc** (mã gói hoặc "Thay đổi vụn", phiên/người viết) → **Trạng thái** → **Phạm vi** → **Lệnh đã chạy và kết quả** (`Commit: <SHA đầy đủ>`; (a) theo BC-06 và dòng "Tài liệu" của BC-02 khi công cụ đã có; (b) lệnh BC-02 ứng với loại tệp bị chạm — thay đổi vụn trong mã vẫn phải build/lint xanh) → **Definition of Done** (chỉ dòng 1, 20, 21, 22, 23, 24 của bảng mục 6) → **Việc chưa làm** → **Điểm không chắc chắn**.

*Kiểm chứng:* đủ tiêu đề, đúng thứ tự, không phần rỗng; mẫu rút gọn sai trường hợp là finding Nghiêm trọng, bổ sung mẫu đầy đủ; từ GĐ2 `.github/pull_request_template.md` chứa cả hai mẫu.

**NTLV-BC-02 (BẮT BUỘC) — Lệnh tối thiểu theo loại thay đổi.** Chạy trên commit cuối, từ gốc repo, sau khi kéo đủ phụ thuộc; trích nguyên văn dòng tổng kết (số lỗi, cảnh báo, test đạt/thất bại/bỏ qua), không tóm tắt ("build OK").

| Loại | Lệnh bắt buộc | Kết quả |
|---|---|---|
| Backend (`src/backend/`) | `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` (CL-01) | `0 Warning(s)`, `0 Error(s)` |
| | `dotnet test src/backend/BaseAuth.slnx -c Release` kèm độ phủ (unit, integration Testcontainers, kiến trúc, `TuDienThuatNguTests`) (CL-02, CL-03, CL-08) | Thất bại = 0, bỏ qua = 0; độ phủ dòng ≥ 80% cho `*.Domain`, `*.Application` bị chạm |
| | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` (CL-04) | Mã thoát 0 |
| | `dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive` (CL-06, ngưỡng CAM-03) | Không lỗ hổng mức nào, trừ advisory có dòng sổ đã duyệt |
| Migration EF Core | Lệnh backend + test tích hợp áp dụng mọi migration lên DB trống và từ migration phiên bản trước | Đạt |
| | `dotnet ef migrations has-pending-model-changes` mỗi `DbContext` bị ảnh hưởng | Không thay đổi model chưa có migration |
| Frontend (`src/frontend/`) | Trong `src/frontend`: `npm ci`, `npm run build`, `npm run lint` (angular-eslint, eslint-plugin-boundaries, `kiem-tra-tu-dien.mjs`), `npx prettier --check .`, `npm test` (CL-05) | Mã thoát 0; lint 0 lỗi 0 cảnh báo; test thất bại = 0, bỏ qua = 0; build không cảnh báo (kể cả budget) |
| | Script npm kiểm lỗ hổng, đúng `npm audit --audit-level=low` toàn cây kể cả `devDependencies` (CL-06, CAM-03) | Mã thoát 0 |
| Luồng người dùng | Test Playwright của luồng liên quan | Thất bại = 0, bỏ qua = 0 |
| Triển khai (`deploy/`, Dockerfile, compose) | Build image, chạy compose môi trường bị đổi, kiểm health check | Mọi container `healthy` |
| Workflow CI | `actionlint`; workflow xanh trên PR | Đạt |
| Tài liệu (`docs/`) | Test từ điển và kiểm liên kết nội bộ (khi đã dựng ở GĐ2); trước đó tự đối chiếu theo BC-06 | Đạt |

*Kiểm chứng:* báo cáo có dòng ứng với mọi loại thay đổi trong diff, có trích đầu ra; GĐ2 — CI chạy cùng bộ lệnh và xanh.

**NTLV-BC-03 (BẮT BUỘC) — Bằng chứng tái lập được.** Ghi SHA; lệnh đầy đủ tham số; điều kiện môi trường (Docker đang chạy, biến môi trường không bí mật). Reviewer chạy lại ít nhất build và test backend/frontend bị ảnh hưởng; khác báo cáo là vi phạm CAM-08. *Kiểm chứng:* reviewer ghi kết quả chạy lại vào nhận xét.

**NTLV-BC-04 (BẮT BUỘC) — Trung thực.** Báo cáo nêu đủ: **Việc chưa làm** (mọi mục phạm vi/DoD chưa đạt, kể cả nhỏ); **Điểm không chắc chắn** (hành vi thư viện chưa xác minh, ca biên chưa test, cách hiểu yêu cầu có thể khác, trích dẫn chưa tra nguồn); **Giả định đã đặt** (kèm nơi ảnh hưởng); **Lệnh không chạy được** và lý do. "Không có." chỉ khi thật sự không có. Che giấu, nói giảm, khẳng định điều chưa kiểm chứng là vi phạm trung thực (VP-02); báo trung thực phần chưa làm **không** là vi phạm (VP-06).
*Kiểm chứng:* đối chiếu "Việc chưa làm", "Điểm không chắc chắn" với kết quả review; thiếu sót người viết đã biết (qua mã, chú thích, lịch sử commit) mà không ghi là vi phạm trung thực.

**NTLV-BC-05 (BẮT BUỘC) — Thay đổi bảo mật/phân quyền** (khu vực nhạy cảm) kèm test ca âm: chưa xác thực → 401; thiếu permission code → 403; dữ liệu ngoài phạm vi → không thấy/không sửa được; đầu vào độc hại → từ chối; vượt rate limit → 429; thiếu/sai CSRF → từ chối. Báo cáo ghi mục ASVS L2 đã đối chiếu (số hiệu tra được trong OWASP ASVS 5.0.0, chốt ở ADR-0001, có trong ma trận tuân thủ).
*Kiểm chứng:* có test ca âm cho mọi endpoint/luồng nhạy cảm mới/sửa; số hiệu ASVS tồn tại trong ma trận.

**NTLV-BC-06 (BẮT BUỘC) — Thay đổi chỉ có tài liệu** (khi chưa có công cụ, GĐ1): báo cáo liệt kê tài liệu nguồn đã đọc; mọi định danh (module, khái niệm, permission code, bảng, URL, khóa i18n) trong tài liệu và kết quả đối chiếu từng định danh với từ điển; thuật ngữ cần thêm (không tự thêm); mâu thuẫn phát hiện với tài liệu khác.
*Kiểm chứng:* lấy mẫu ≥ 10 định danh (hoặc toàn bộ nếu ít hơn) đối chiếu từ điển; một định danh không khớp và không liệt kê là không đạt.

## 5. Quy trình viết → review đối kháng → sửa → kiểm chứng

**NTLV-RV-01 (BẮT BUỘC) — Bốn bước đúng thứ tự cho mọi gói.**
1. **Viết** (người viết): thay đổi + báo cáo mục 4; tự chạy đủ lệnh BC-02, tự đối chiếu DoD.
2. **Review đối kháng** (reviewer ≠ người viết, RV-02): danh sách finding (RV-05) hoặc "không có finding" kèm danh sách đã kiểm; đã chạy lại lệnh (BC-03), kiểm đủ RV-03, RV-04.
3. **Sửa** (người viết): commit sửa + phản hồi **từng** finding; Chặn/Nghiêm trọng "Đã sửa" hoặc "Phản bác" kèm bằng chứng; Nhỏ không sửa có lý do.
4. **Kiểm chứng** (reviewer bước 2 hoặc reviewer khác thỏa RV-02): duyệt hoặc trả lại; CI xanh trên commit cuối; xác nhận từng finding đóng; review toàn bộ diff mới phát sinh.

Lặp bước 2–4 đến khi không còn finding Chặn/Nghiêm trọng mở (`CL-09`). Chỉ merge sau bước 4 có kết luận duyệt. Trạng thái `tien-do.md` theo `lo-trinh.md` mục 1.1 (Review → Đang làm (quay lại) → Review → Xong).
*Kiểm chứng:* PR có nhận xét bước 2, phản hồi bước 3, kết luận bước 4; từ GĐ2 ruleset theo RV-09.

**NTLV-RV-02 (BẮT BUỘC) — Người viết không tự duyệt.** Người viết không: approve PR của mình; merge khi chưa có duyệt reviewer; tự đóng finding (chỉ reviewer đóng); đóng vai reviewer dưới tên khác. Reviewer chưa từng viết mã cho gói đó (`lo-trinh.md` mục 1.3 bước 1). AI agent: reviewer là phiên agent khác, không có ngữ cảnh làm việc của người viết ngoài diff, báo cáo, tài liệu dự án; mức model theo `lo-trinh.md` mục 1.4 (gói "Mạnh": model mạnh nhất hiện có). Agent quản lý không review gói do chính nó viết.
*Kiểm chứng:* người duyệt ≠ người viết; agent quản lý ghi tên phiên viết và review (khác nhau); danh tính GitHub đăng kết luận review và approve đều ≠ danh tính push commit cuối (RV-09).

**NTLV-RV-03 (BẮT BUỘC) — Review đối kháng = chủ động tìm lỗi.** Giả định thay đổi có lỗi và báo cáo có thể sai; phải:
1. Đối chiếu từng mục phạm vi với diff (không tin báo cáo).
2. Chạy lại lệnh bằng chứng (BC-03).
3. Đi qua từng dòng DoD (mục 6).
4. Thử phá ca biên: đầu vào rỗng/quá dài/sai định dạng/Unicode tổ hợp; thiếu quyền; dữ liệu đơn vị khác; hai request đồng thời cùng sửa một bản ghi; gửi lại cùng `Idempotency-Key`; bản ghi xóa mềm; chủ thể `TaiKhoanDichVu` thay `NguoiDung`; quanh mốc hết hạn; múi giờ (lưu UTC, hiển thị giờ Việt Nam).
5. Chạy lệnh RV-04.
6. Khu vực nhạy cảm: checklist an ninh `lo-trinh.md` mục 1.3 bước 3 (kiểm soát truy cập ở server, IDOR, rò dữ liệu nhạy cảm vào log/response, so sánh bí mật thời gian hằng, lỗi không lộ chi tiết, race condition ở thao tác trạng thái); đối chiếu mục ASVS L2 và ghi số hiệu.
7. Kiểm tên theo `dat-ten.md` và từ điển (tiêu chí thủ công `dat-ten.md` mục 15).

"Không có finding" phải kèm danh sách 7 bước và kết quả từng bước. "LGTM"/"đã xem, ổn" không tính là review. *Kiểm chứng:* agent quản lý kiểm đủ 7 bước.

**NTLV-RV-04 (BẮT BUỘC) — Lệnh tìm kiếm tối thiểu của reviewer.** Khối dưới là **nguồn duy nhất** của lệnh tìm kiếm; luật khác trỏ theo nhãn ("lệnh CAM-02"). Chạy nguyên văn bằng bash (Git Bash trên Windows) tại gốc repo, trên commit cuối nhánh PR, chỉ trong tệp thêm/sửa so với `BASE`: sau lần push đầu `BASE` = merge-base với `origin/main`; trước lần push đầu `BASE` = SHA commit ngay trước commit đầu của gói (ghi trong báo cáo). Mọi dòng kết quả phải được giải thích trong nhận xét review hoặc thành finding.

```bash
BASE=$(git merge-base origin/main HEAD)   # trước lần push đầu: BASE=<SHA commit gốc của gói việc>
mapfile -t TEP < <(git diff --name-only --diff-filter=d "$BASE" HEAD)
kiem() { local re=$1; shift; [ ${#TEP[@]} -eq 0 ] || git grep -nIE "$@" -e "$re" -- "${TEP[@]}"; }
kiem_md() { local re=$1; shift; local md=(); for t in "${TEP[@]}"; do [[ $t == *.md ]] && md+=("$t"); done; [ ${#md[@]} -eq 0 ] || git grep -nIE "$@" -e "$re" -- "${md[@]}"; }

# GP-02
kiem 'dễ hơn|Dễ hơn|nhanh hơn|Nhanh hơn|ít mã hơn|Ít mã hơn|cho đơn giản|Cho đơn giản|cho nhanh|Cho nhanh|tạm thời|Tạm thời|trước mắt|Trước mắt|sau này|Sau này'
# CAM-01
kiem 'TODO|FIXME|HACK|XXX|TBD|NotImplementedException|not implemented|làm sau|Làm sau|tạm thời|Tạm thời|sẽ bổ sung|Sẽ bổ sung'
# CAM-02
kiem 'Skip *=|Assert\.Skip|\.skip\(|\.only\(|(^|[^A-Za-z])xit\(|(^|[^A-Za-z])xdescribe\(|\.todo\(|\.fixme\(|continue-on-error|\|\| *true|; *exit 0|retries *:|retry *:|[Tt]imeout *[:=(]|setTimeout\(|test\.slow\('
# CAM-03
kiem 'pragma warning disable|SuppressMessage|ExcludeFromCodeCoverage|NoWarn|WarningsNotAsErrors|TreatWarningsAsErrors|EnforceCodeStyleInBuild|nullable disable|Nullable>disable|NuGetAudit|eslint-disable|@ts-ignore|@ts-expect-error|@ts-nocheck|prettier-ignore|severity *= *(none|silent|suggestion)|audit-level|--omit|--production|"overrides"|no-verify|as unknown as|: *any([^A-Za-z]|$)'
# CAM-04
kiem 'UseInMemoryDatabase|UseSqlite|EntityFrameworkCore\.InMemory|EntityFrameworkCore\.Sqlite|Substitute\.For<[A-Za-z]*(DbContext|DbSet)'
# CAM-05 (dấu ba chấm chỉ trong Markdown vì "..." là spread hợp lệ trong TypeScript)
kiem 'tương tự|Tương tự|để ngắn gọn|Để ngắn gọn|v\.v\.|phần còn lại|Phần còn lại|các trường hợp khác'
kiem_md '\.\.\.|…'
# CAM-07
kiem 'catch *(\(Exception[^)]*\))? *\{ *\}|catch *\(Exception|catch *\{|catch *$|async void|_ = [^;]*Async\(|error: *\(\) *=> *\{ *\}|catchError\(\(\) *=> *(of|EMPTY)|\.catch\(\(\) *=> *\{ *\}\)'
# CAM-10 (không phân biệt hoa thường)
kiem 'AllowAnonymous|localStorage|sessionStorage|DisableAntiforgery|AllowAnyOrigin|AllowCredentials|unsafe-inline|unsafe-eval|unsafe-hashes|bypassSecurityTrust|innerHTML|outerHTML|insertAdjacentHTML|DangerousAcceptAnyServerCertificateValidator|ServerCertificateCustomValidationCallback|RequireHttpsMetadata|FromSqlRaw|ExecuteSqlRaw|trust *server *certificate|ssl *mode|#if +DEBUG|IsDevelopment\(|EnvironmentName|^ *USER +(root|0)|user: *"?(root|0)|privileged|cap_add|SameSite|HttpOnly|Secure *=|Scalar|MapOpenApi' -i
# CAM-12 (đọc toàn bộ diff tệp khai báo phụ thuộc)
git diff "$BASE" HEAD -- '*Directory.Packages.props' '*Directory.Build.props' '*.csproj' '*package.json' '*dotnet-tools.json' '.github/workflows/*' '*Dockerfile*' '*compose*.yaml' 'docs/adr/thu-vien-duoc-duyet.json'
```

Chỉ phát hiện khi đọc diff: toán tử `!` (CAM-03), test bị xóa (CAM-02), phạm vi dữ liệu bị bỏ (CAM-10).
*Kiểm chứng:* nhận xét review ghi `BASE`, số tệp trong `TEP`, kết quả từng nhãn (số dòng khớp + giải thích từng dòng, hoặc "0 dòng"); từ GĐ2 phần lớn tự động (mục 10), reviewer vẫn chạy khối này.

**NTLV-RV-05 (BẮT BUỘC) — Định dạng finding.** Gồm: mã luật vi phạm (`NTLV-*`, `DT-*`, `KTB-*`, `CL-*`, mục ASVS, mục gói); vị trí (tệp, dòng); kịch bản lỗi cụ thể (đầu vào/trạng thái → kết quả sai); mức (`lo-trinh.md` mục 1.3 bước 4):
- **Chặn**: (a) sai yêu cầu; (b) lỗ hổng an ninh; (c) vi phạm luật BẮT BUỘC **có nội dung cụ thể** (mọi `NTLV-*`, `DT-*`, `KTB-*`, `API-*` và mã luật rules khác, kể cả mọi mục danh sách cấm mục 3) **trừ** ba luật tổng hợp NTLV-DOD-01, NTLV-CAM-06, NTLV-BC-01; (d) thiếu/không đạt DoD nhóm bảo mật/toàn vẹn: dòng 5 (phần 401, 403, phạm vi dữ liệu, `cua-toi`), 8, 10, 11, 12, 14, 16, 17; (e) báo cáo/bằng chứng sai sự thật, kể cả báo "Hoàn thành" cho mục biết là chưa đạt (VP-02).
- **Nghiêm trọng**: thiếu use case; thiếu/không đạt DoD **ngoài** nhóm (d) (dòng 1, 2, 3, 4, 5 phần còn lại, 6, 7, 9, 13, 15, 18, 19, 20, 21, 22, 23, 24) khi không đồng thời vi phạm luật cụ thể theo (c); báo cáo thiếu phần BC-01 hoặc dùng sai mẫu; sai hành vi ca biên không gây lỗ hổng. Phải sửa trước merge.
- **Nhỏ**: vi phạm KHUYẾN NGHỊ, cải thiện không bắt buộc; người viết sửa hoặc ghi lý do không sửa.

Xếp mức: xét (a)→(e) của Chặn trước; không thuộc thì Nghiêm trọng; còn lại Nhỏ. Ví dụ: build có cảnh báo (dòng 2) đồng thời vi phạm CAM-03/CAM-08 → Chặn theo (c); thiếu khóa `en` (dòng 18) đồng thời vi phạm DT-I18N-03 → Chặn theo (c). Chặn và Nghiêm trọng đều chặn merge (`CL-09`); Chặn theo (c), (e) kích hoạt mục 9. Không xếp thấp hơn thứ tự trên.
*Kiểm chứng:* agent quản lý kiểm đủ 4 thành phần và mức đúng.

**NTLV-RV-06 (BẮT BUỘC) — Xử lý bất đồng.** Người viết được phản bác finding bằng lập luận + bằng chứng (đoạn luật, tài liệu thư viện, test). Reviewer quyết đóng/giữ. Bất đồng sau một vòng chuyển agent quản lý phân xử; bất đồng về luật bảo mật, quyết định chốt, ngoại lệ chuyển chủ dự án. Không bên nào tự merge/đóng khi chưa phân xử.
*Kiểm chứng:* finding Chặn/Nghiêm trọng có trạng thái cuối "Đã sửa" (kèm SHA), "Đóng sau phản bác" (kèm lập luận được chấp nhận), hoặc "Đã phân xử" (kèm tên người, quyết định).

**NTLV-RV-07 (BẮT BUỘC) — Review lại sau sửa:** bước 4 review toàn bộ diff phát sinh từ vòng trước, không chỉ dòng finding; chạy lại BC-02 trên commit mới. *Kiểm chứng:* nhận xét ghi SHA đã review lại và kết quả chạy lại.

**NTLV-RV-08 (KHUYẾN NGHỊ) — Kích thước gói:** một gói = một PR, một mục tiêu; mã viết tay (không tính mã sinh, migration sinh tự động, snapshot) ≤ khoảng 600 dòng; lớn hơn thì agent quản lý chia nhỏ trước khi giao. *Kiểm chứng:* yêu cầu chia nhỏ PR vượt mức nếu không có lý do trong PR.

**NTLV-RV-09 (BẮT BUỘC) — Danh tính GitHub.** Từ lần push đầu:
- **Agent viết mã**: một danh tính dùng chung cho mọi phiên agent viết (GitHub App riêng hoặc tài khoản máy riêng, không phải tài khoản cá nhân chủ dự án); quyền `contents: write`, `pull_requests: write`; không quyền quản trị, không trong bypass ruleset. Được: push nhánh gói, mở PR, trả lời finding. Không: approve, merge, sửa cài đặt repo.
- **Agent review**: danh tính **khác** agent viết (GitHub App/tài khoản máy riêng); đọc nội dung, `pull_requests: write`, không ghi nội dung. Được: đăng nhận xét, "Request changes" khi còn finding Chặn/Nghiêm trọng mở, review dạng Comment chứa kết luận duyệt bước 4. Không: push, merge.
- **Chủ dự án**: tài khoản cá nhân, quản trị repo. Được: approve (dạng Approve), merge. Không: merge khi còn finding Chặn/Nghiêm trọng mở.
- **Approve**: ruleset/branch protection `main` đặt **1 approve từ người có quyền ghi**; người approve là **chủ dự án** sau khi đọc kết luận agent review. Review của agent review là điều kiện cần (RV-01 bước 2–4), approve của chủ dự án là điều kiện đủ. Danh tính agent review không được tự approve.
- **Merge**: chỉ chủ dự án, bằng squash merge. Không danh tính agent nào có quyền merge hoặc trong bypass.
- **Approve áp dụng cho commit cuối**: ruleset `main` bật "Dismiss stale pull request approvals when new commits are pushed" và "Require approval of the most recent reviewable push"; commit cuối phải được approve bởi danh tính khác danh tính đã push.
- **Chưa có hai danh tính agent** (trước khi `GD2-CI-01` xong): agent review đăng kết luận dạng tệp nhận xét, agent quản lý dán vào PR bằng danh tính agent quản lý, ghi rõ tên phiên review; chủ dự án vẫn là người approve và merge duy nhất. Agent viết mã không bao giờ đăng kết luận review.
- Hướng dẫn hai danh tính, quyền, ruleset do `GD2-CI-01` ghi; chủ dự án thao tác cài đặt repo.

*Kiểm chứng:* mỗi PR đã merge: danh tính push commit cuối ≠ danh tính đăng kết luận review ≠ danh tính approve; người approve và merge là chủ dự án; không sự kiện bypass ruleset. Từ GĐ2: chủ dự án xác nhận cài đặt repo bằng ảnh chụp hoặc đầu ra `gh api repos/huydev-vn/base_auth/rulesets` đính kèm báo cáo `GD2-CI-01`.

**NTLV-RV-10 (BẮT BUỘC) — Đánh giá cả chất lượng thiết kế của luật, không chỉ tuân thủ.** Ngoài 7 bước RV-03, reviewer tự hỏi: mã đạt luật nhưng **kết quả có tốt không**? Dấu hiệu luật thiết kế chưa hợp: luật viết cho một loại project (module) bị áp nguyên cho loại khác (Foundation, host, project test); để đạt luật phải làm mã khó đọc hơn (một thư mục phẳng hàng chục tệp, tên gượng, tách/gộp vô lý); luật mâu thuẫn ngầm với luật khác hoặc với quyết định đã chốt. Khi thấy dấu hiệu: **không** tự nới luật, không chấp nhận vi phạm (CAM-14, RV-06); ghi finding mức Nhỏ "đề xuất sửa luật" kèm mã luật, ví dụ cụ thể, phương án, và đề nghị agent quản lý mở `CH-xx` (`tien-do.md` mục 4). Agent quản lý khi rà luật (mỗi giai đoạn hoặc khi có finding loại này) xét cùng tiêu chí.
- *Bài học (2026-12-01, QD-034):* DT-NET-03/KTB-CAU-02 (thư mục chỉ `Features`, `Persistence`… và kiểu ở gốc project) đúng cho module có slice, nhưng áp vào Foundation khiến `Foundation.Api` có 62 tệp phẳng trong một thư mục. Vấn đề chỉ được nêu ở 2026-12-01 khi xem lại cấu trúc Foundation, sau khi `GD2-BB-01`, `-02` đã qua review đối kháng chỉ theo tiêu chí "đạt luật"; dẫn tới đổi tên `BuildingBlocks` → `Foundation` và KTB-CAU-03 (ADR-0024).
*Kiểm chứng:* kết luận review mỗi gói có dòng "Thiết kế luật: không có đề xuất" hoặc danh sách finding "đề xuất sửa luật"; agent quản lý kiểm dòng này cùng 7 bước RV-03.

## 6. Definition of Done

**NTLV-DOD-01 (BẮT BUỘC) — Gói "xong" khi mọi dòng áp dụng đạt.** Dòng không áp dụng ghi "Không áp dụng" + lý do trong báo cáo (BC-01), không bỏ lặng lẽ. Dòng áp dụng do bản chất thay đổi, không do người viết chọn (mọi command đổi dữ liệu đều áp dụng nhật ký kiểm toán). Ngoài bảng, gói phải đạt: `CL-01..12` (`lo-trinh.md` mục 1.2); DoD-UC (mục 1.5) cho **từng** use case backend; DoD-MH (mục 1.6) cho **từng** màn hình frontend; "Nghiệm thu riêng" của gói.

| # | Hạng mục | Tiêu chí đạt | Kiểm chứng |
|---|---|---|---|
| 1 | Phạm vi | Mọi mục gói có bằng chứng; không mục ngoài phạm vi (mục 7) | Bảng phạm vi; diff |
| 2 | Build | Release 0 lỗi 0 cảnh báo, `TreatWarningsAsErrors=true`; frontend build 0 cảnh báo | BC-02; CI |
| 3 | Không cảnh báo mới | Không cảnh báo analyzer, lint, NuGetAudit, `npm audit`, console khi chạy test; không chặn cảnh báo ngoài sổ mục 11 | CI; RV-04 |
| 4 | Unit test | Domain (entity, value object, quy tắc); validator (ca hợp lệ + ≥ 1 ca không hợp lệ mỗi quy tắc); handler phụ thuộc thuần (nhánh thành công + 1 ca mỗi lỗi nghiệp vụ handler trả); nhánh handler phụ thuộc DB phủ bằng integration test (dòng 5); độ phủ dòng ≥ 80% (CL-08); tên test theo DT-NET-07 | Đối chiếu nhánh mã với test; báo cáo độ phủ |
| 5 | Integration test | Mỗi endpoint mới/sửa có test qua HTTP trong `BaseAuth.Api.IntegrationTests` trên PostgreSQL Testcontainers: thành công, 400 (validator), từng lỗi nghiệp vụ, 401, 403 kèm `NhatKyAnNinh` loại `LoaiSuKien.TuChoiTruyCap`; đối tượng trên route ngoài phạm vi → 404 `HeThong.TaiNguyen.KhongTimThay` có thân giống hệt đối tượng không tồn tại (trừ `traceId`, `correlationId`) **và** có `NhatKyAnNinh` `LoaiSuKien.TuChoiTruyCap` ghi đúng đối tượng bị từ chối (KTB-LOI-04, `api.md`); đơn vị/đối tượng ngoài phạm vi trong thân hoặc query → 403 `HeThong.PhamViDuLieu.TuChoiTruyCap` kèm bản ghi `TuChoiTruyCap`; đối tượng ngoài phạm vi không có trong danh sách; endpoint `cua-toi`: chủ thể A không đọc/sửa dữ liệu chủ thể B (CAM-04, BC-05, DoD-UC mục 11) | Test từng endpoint |
| 6 | Kiến trúc và từ điển | Test kiến trúc, test từ điển, `kiem-tra-tu-dien.mjs` xanh | CI |
| 7 | Test frontend | Component/service mới có Vitest + Testing Library cho hiển thị, tương tác, trạng thái lỗi; luồng người dùng chính mới có Playwright | CI; reviewer |
| 8 | Quyền hạn | Mỗi endpoint nghiệp vụ đúng một permission code từ hằng `<TenModule>QuyenHan` (DT-QH-01..04); `cua-toi` chỉ yêu cầu chủ thể `NguoiDung` đã xác thực, lọc theo `IChuTheHienTai` (DT-API-10); quyền mới đồng bộ vào DB; khóa i18n `quyenHan.*` ở `vi`, `en`; danh sách/chi tiết áp dụng phạm vi dữ liệu của `PhanCongVaiTro`; thao tác thuộc tách nhiệm vụ được kiểm tra | Test DT-QH-04; integration 403, phạm vi dữ liệu |
| 9 | Giao diện theo quyền | Nút, menu, route frontend ẩn/chặn theo permission code; giao diện không phải lớp bảo vệ duy nhất | Test frontend; reviewer |
| 10 | Nhật ký kiểm toán | Mọi command đổi dữ liệu nghiệp vụ/quản trị ghi `NhatKyKiemToan` qua Foundation (chủ thể, thời điểm, hành động, loại đối tượng, đối tượng, giá trị cũ/mới, kết quả, `CorrelationId`); giá trị cũ/mới chứa dữ liệu cá nhân được che; không ghi mật khẩu, token, secret | Integration test đọc nhật ký |
| 11 | Nhật ký an ninh | Mọi sự kiện thuộc danh sách đóng `LoaiSuKien.*` (từ điển mục 3.5) mà thay đổi làm phát sinh (`DangNhapThatBai`, `KhoaTaiKhoan`, `XemDayDuDuLieuCaNhan`; use case ghi "Sự kiện an ninh") ghi `NhatKyAnNinh`; sự kiện chưa có `LoaiSuKien` thì cập nhật từ điển (quy trình mục 6) và ma trận trước | Integration test |
| 12 | Validation | Mọi command/query có validator FluentValidation phía server (độ dài tối đa, định dạng, phạm vi, danh sách cho phép); client không thay server; giới hạn kích thước request/tệp | Unit test validator; integration lỗi validation trả ProblemDetails có `errors` |
| 13 | Xử lý lỗi | ProblemDetails RFC 9457 có `code` (DT-KHAC-01), `type` URN, `traceId`, `correlationId`; không lộ stack trace, SQL, đường dẫn tệp; không nuốt lỗi (CAM-07); frontend hiển thị theo `loi.*` | Integration test thân ProblemDetails; test frontend |
| 14 | Toàn vẹn dữ liệu | Xóa mềm (`DaXoa`, `ThoiDiemXoa`, `XoaBoiId`); `CapNhat`, `Xoa`, `KhoiPhuc` và hành động trên đối tượng có trạng thái nhận concurrency token qua `If-Match`, xung đột 412 `HeThong.ConcurrencyToken.XungDot`, thiếu `If-Match` 428 (`api.md` API-15, KTB-LOI-02, DoD-UC mục 7); mọi `POST` tạo đối tượng/gây tác dụng phụ ngoài xử lý `Idempotency-Key` theo `api.md` (DoD-UC mục 8); lưu UTC, hiển thị giờ Việt Nam | Integration test xung đột đồng thời, xóa mềm, gửi lặp |
| 15 | Migration | Đổi model có migration tên theo `dat-ten.md` mục 6.3; áp dụng được trên DB trống và từ phiên bản trước; không thay đổi model thiếu migration | BC-02 dòng Migration |
| 16 | Dữ liệu cá nhân | Trường dữ liệu cá nhân được phân loại; nhạy cảm dùng `FieldEncryption`; hiển thị/xuất/log dùng `Masking` khi chủ thể không có quyền `XemDayDu`; xử lý cần đồng ý kiểm `DongYXuLyDuLieu` | Integration test đọc giá trị thô trong DB (đã mã hóa) và giá trị trả về (đã che) |
| 17 | Bảo mật chung | Không bí mật trong repo; không vi phạm CAM-10; endpoint xác thực có rate limiting; thay đổi khu vực nhạy cảm có test ca âm và đối chiếu ASVS (BC-05) | RV-04; CI quét secret |
| 18 | i18n | Không chuỗi hiển thị cứng; khóa đúng `dat-ten.md` mục 11; `vi.json`, `en.json` cùng tập khóa; mã lỗi, permission code, giá trị enum mới có khóa họ B | Test i18n (DT-I18N-02..04) |
| 19 | Quan sát | Log có cấu trúc qua `LoggerMessage`, không dữ liệu cá nhân chưa che/bí mật; mang `CorrelationId`; thao tác quan trọng có metric/trace theo DT-KHAC-09 khi gói yêu cầu | Reviewer; test `MeterListener` |
| 20 | Đặt tên | Tên mới khớp `dat-ten.md` và từ điển; thuật ngữ mới qua quy trình từ điển mục 6 | Test từ điển; `dat-ten.md` mục 15 |
| 21 | Tài liệu | OpenAPI có mô tả, ví dụ, mã lỗi cho endpoint mới; ADR cho quyết định thuộc GP-03; tài liệu module/hướng dẫn mở rộng cập nhật khi hành vi công khai đổi; tài liệu triển khai cập nhật khi cấu hình/biến môi trường đổi; `tien-do.md` cập nhật trạng thái gói và nhật ký quyết định (CL-11) | Reviewer |
| 22 | Ma trận tuân thủ | Mọi yêu cầu cấp độ 3/mục ASVS L2 bị ảnh hưởng có dòng ma trận cập nhật trạng thái và trỏ mã/test làm bằng chứng; làm yếu một dòng thì cần ADR | Đối chiếu dòng ma trận với diff |
| 23 | Review | Quy trình mục 5 hoàn tất; không finding Chặn/Nghiêm trọng mở (CL-09) | PR |
| 24 | Bằng chứng | Báo cáo theo BC-01 trên commit cuối; CI xanh trên commit đó | PR; CI |

*Kiểm chứng:* reviewer điền bảng DoD trong nhận xét với kết luận từng dòng; tự động cho dòng có công cụ (2, 3, 6, 18, 20, 24 và test tích hợp đã viết).

## 7. Chống over-engineering

**NTLV-PV-01 (BẮT BUỘC) — YAGNI cho tính năng.** Không thêm tính năng, endpoint, màn hình, tham số cấu hình, feature flag, điểm mở rộng, lớp trừu tượng không thuộc gói hoặc quyết định chốt. Cụ thể không làm khi không được yêu cầu:
- Multi-tenant mọi hình thức (cột/lọc/chuỗi kết nối theo tenant).
- Hỗ trợ CSDL khác PostgreSQL; lớp trừu tượng "để sau đổi ORM".
- Generic repository bọc toàn bộ EF Core; `BaseService<T>`/`CrudService<T>` dùng chung mọi khái niệm.
- Tách microservice, message broker ngoài phạm vi ADR outbox, event sourcing, tách CSDL đọc/ghi.
- Hệ thống plugin, nạp module động lúc chạy.
- Interface cho lớp chỉ một triển khai, trừ khi là ranh giới hạ tầng (I/O, mạng, thời gian, dịch vụ ngoài), contract liên module, hoặc luật/ADR yêu cầu (`I<TenModule>DbContext` theo ADR-BE-06; `I<KhaiNiem>Repository` chỉ khi logic nạp aggregate dùng lại ở ≥ 2 slice theo ADR-BE-06; interface gửi SMS theo quyết định chốt).
- Tính năng mở rộng tùy chọn (đăng nhập LDAP/AD) khi gói chưa giao.
- Cache, tối ưu hiệu năng chưa có số đo (PV-04).

*Kiểm chứng:* kiểu, endpoint, cấu hình, feature flag mới phải truy được về mục phạm vi hoặc quyết định chốt; không truy được là finding Chặn.

**NTLV-PV-02 (BẮT BUỘC) — Không YAGNI cho bảo mật và chất lượng.** Luôn bắt buộc cho mọi chức năng trong phạm vi, kể cả "chưa cần", "nội bộ thôi", "sau này mới có người dùng": validation phía server, kiểm quyền và phạm vi dữ liệu, nhật ký kiểm toán/an ninh, xử lý lỗi đầy đủ, concurrency token, xóa mềm, che và mã hóa dữ liệu cá nhân, rate limiting endpoint xác thực, giới hạn kích thước đầu vào, mã hóa đầu ra theo ngữ cảnh, test (unit, tích hợp, ca âm), i18n hai ngôn ngữ, log không chứa bí mật, `TimeProvider` thay `DateTime.UtcNow`/`DateTimeOffset.UtcNow` trong mã nghiệp vụ.
*Kiểm chứng:* như DoD (mục 6); lập luận "YAGNI" để bỏ một mục trên là finding Chặn.

**NTLV-PV-03 (BẮT BUỘC) — Phép thử phân loại.** Với mỗi thành phần đề xuất, trả lời theo thứ tự, dừng ở "có" đầu tiên:
1. Thuộc danh sách PV-02 hoặc là yêu cầu cấp độ 3/ASVS L2 áp dụng cho chức năng trong phạm vi? → Bắt buộc làm.
2. Có trong gói hoặc quyết định chốt (kể cả điểm mở rộng chốt: SMS qua interface, LDAP/AD tùy chọn, package nội bộ, template `dotnet new`)? → Làm, đúng mức nêu.
3. Thiếu nó thì có luật BẮT BUỘC trong `docs/rules/` hoặc ADR bị vi phạm? → Làm.
4. Còn lại → Không làm; ghi đề xuất vào báo cáo (PV-05).

*Kiểm chứng:* finding "ngoài phạm vi"/"thiếu" ghi số câu hỏi.

**NTLV-PV-04 (BẮT BUỘC) — Tối ưu hiệu năng cần số đo.** Không thêm cache, chỉ mục bổ sung, SQL viết tay, tính toán song song khi chưa có số đo (benchmark, thời gian truy vấn, `EXPLAIN ANALYZE`). **Phải sửa** (không phải tối ưu sớm): N+1; tải toàn bảng rồi lọc trong bộ nhớ; danh sách không phân trang; thiếu chỉ mục cho cột dùng trong unique, khóa ngoại, hoặc lọc của truy vấn danh sách mặc định; tracking cho truy vấn chỉ đọc.
*Kiểm chứng:* thay đổi hiệu năng ngoài danh sách lỗi hiển nhiên kèm số đo trước/sau trong báo cáo.

**NTLV-PV-05 (BẮT BUỘC) — Ý tưởng ngoài phạm vi ghi lại, không làm:** ghi vào báo cáo ("Điểm không chắc chắn" hoặc đề xuất riêng) cho agent quản lý quyết định. *Kiểm chứng:* như PV-01.

## 8. Khi gặp khó khăn hoặc không chắc chắn

**NTLV-KK-01 (BẮT BUỘC) — Trình tự tìm hiểu → thử nghiệm → ghi lại → hỏi:**
1. **Tìm hiểu**: đọc rules, ADR, từ điển, ma trận; tài liệu chính thức và mã nguồn thư viện đúng phiên bản đang dùng (không dựa trí nhớ/ví dụ phiên bản khác); văn bản pháp lý/tiêu chuẩn gốc khi liên quan tuân thủ.
2. **Thử nghiệm**: test tái hiện hoặc chương trình thử trong thư mục nháp ngoài repo hoặc nhánh thử không merge.
3. **Ghi lại**: đã đọc, đã thử, kết quả, giả thuyết còn lại — vào báo cáo hoặc câu hỏi.
4. **Hỏi**: agent quản lý (kỹ thuật, phạm vi, luật); chuyển chủ dự án khi thuộc quyết định chốt, phạm vi, ngoại lệ bảo mật, ưu tiên.

*Kiểm chứng:* câu hỏi có phần "đã tìm hiểu" và "đã thử" (KK-04); thiếu thì trả lại.

**NTLV-KK-02 (BẮT BUỘC) — Không đoán bừa.** Cấm: dùng API, tùy chọn cấu hình, tên package, phiên bản chưa xác minh tồn tại ở phiên bản đang dùng (bằng build, test, hoặc tài liệu chính thức); trích số hiệu điều/khoản Nghị định, Thông tư, TCVN, mục ASVS chưa tra nguồn; khẳng định hành vi bảo mật ("thư viện X đã tự chống CSRF") không có tài liệu/test chứng minh. Chưa xác minh thì ghi "Điểm không chắc chắn".
*Kiểm chứng:* lấy mẫu trích dẫn pháp lý/ASVS và tùy chọn cấu hình thư viện mới, tra nguồn; trích dẫn sai/API không tồn tại mà không ghi "không chắc chắn" là VP-02.

**NTLV-KK-03 (BẮT BUỘC) — Không lặng lẽ đơn giản hóa.** Không đáp ứng được yêu cầu như giao (quá khó, xung đột luật, thư viện không hỗ trợ, thiếu thông tin): dừng phần đó, báo cáo gồm yêu cầu gốc; lý do chưa đáp ứng; các phương án (kể cả khó) đánh giá theo GP-01; đề xuất. Cấm thay phiên bản yếu hơn (bỏ bước, bỏ ca biên, hạ chuẩn bảo mật, giá trị cứng) rồi báo hoàn thành hoặc không nhắc.
❌ Không đăng ký được passkey vì WebAuthn phức tạp → chỉ làm TOTP, báo "xong MFA". ✅ Làm xong TOTP đủ DoD; "Hoàn thành một phần"; "Việc chưa làm" ghi passkey, nguyên nhân, đã thử gì, đề xuất.
*Kiểm chứng:* đối chiếu yêu cầu gốc với kết quả (CAM-06); chỗ yếu hơn yêu cầu mà không có trong "Việc chưa làm" là vi phạm trung thực.

**NTLV-KK-04 (BẮT BUỘC) — Câu hỏi cụ thể, trả lời được.** Gồm: bối cảnh (gói, tệp, luật); câu hỏi một ý trả lời được bằng lựa chọn/giá trị; đã tìm hiểu gì; đã thử gì + kết quả; phương án + đề xuất; ảnh hưởng nếu chưa có trả lời (phần nào bị chặn). *Kiểm chứng:* agent quản lý trả lại câu hỏi thiếu thành phần.

**NTLV-KK-05 (BẮT BUỘC) — Trong lúc chờ trả lời:** làm tiếp phần không phụ thuộc. Buộc đặt giả định thì ghi "Giả định đã đặt" và PR không merge khi giả định chưa xác nhận. Không viết mã theo giả định ở khu vực nhạy cảm. *Kiểm chứng:* PR có giả định chưa xác nhận thì không duyệt.

**NTLV-KK-06 (BẮT BUỘC) — Môi trường không cho kiểm chứng thì báo "chưa kiểm chứng".** Không chạy được lệnh bắt buộc (Docker không chạy nên Testcontainers không khởi động, thiếu mạng, thiếu công cụ): ghi lệnh với "Chưa kiểm chứng" + nguyên nhân; trạng thái gói không được "Hoàn thành". Cấm thay test tích hợp bằng mock để "chạy được" trên máy thiếu Docker (CAM-04). *Kiểm chứng:* như CAM-08.

**NTLV-KK-07 (BẮT BUỘC) — Thuật ngữ chưa có trong từ điển.** Không tự đặt tên, không tự sửa từ điển: dừng phần dùng thuật ngữ đó, đề xuất theo đúng cột từ điển (khái niệm, định danh code, bảng/cột, URL, tiếng Anh, module, ngữ cảnh, định nghĩa), gửi agent quản lý theo quy trình từ điển mục 6.
*Kiểm chứng:* test từ điển (token lạ làm test đỏ); thay đổi từ điển đi qua quy trình mục 6.

## 9. Xử lý vi phạm

**NTLV-VP-01 (BẮT BUỘC) — Vi phạm luật BẮT BUỘC thì PR bị trả lại.** Finding mức Chặn kèm mã luật; không merge đến khi đóng theo RV-06. Không "merge trước, sửa sau", không ngoại lệ tạm thời.
*Kiểm chứng:* merge khi còn finding Chặn/Nghiêm trọng mở là vi phạm của người merge (VP-05); từ GĐ2 branch protection yêu cầu giải quyết mọi hội thoại review trước merge.

**NTLV-VP-02 (BẮT BUỘC) — Vi phạm trung thực là nghiêm trọng.** Gồm: báo đạt cho lệnh không chạy hoặc kết quả không khớp (CAM-08); che việc chưa làm (CAM-06, BC-04, KK-03); sửa test cho khớp mã sai (CAM-09); tắt/nới kiểm tra không khai báo (CAM-02, CAM-03); trích dẫn bịa (KK-02). Hậu quả:
1. Toàn bộ gói bị trả lại, không chỉ phần vi phạm.
2. Reviewer review lại toàn bộ gói đã merge của cùng người viết trong giai đoạn hiện tại theo danh sách cấm mục 3; finding phát sinh xử lý như vi phạm sau merge (VP-03).
3. AI agent: agent quản lý giao lại gói cho phiên agent khác kèm mô tả vi phạm.
4. Agent quản lý ghi vi phạm vào báo cáo giai đoạn gửi chủ dự án.

*Kiểm chứng:* báo cáo giai đoạn có mục vi phạm trung thực ("Không có." nếu không có).

**NTLV-VP-03 (BẮT BUỘC) — Vi phạm phát hiện sau merge.** Agent quản lý tạo gói sửa, ưu tiên trước mọi gói mới của cùng module. Vi phạm bảo mật (CAM-10) hoặc dữ liệu: revert bằng PR revert (không sửa lịch sử) nếu bản sửa không xong trong gói kế tiếp; cập nhật ma trận nếu dòng nào từng ghi "đáp ứng" dựa trên mã vi phạm. *Kiểm chứng:* mỗi vi phạm sau merge có gói sửa hoặc PR revert được dẫn chiếu.

**NTLV-VP-04 (BẮT BUỘC) — Vi phạm lặp lại thì tự động hóa.** Cùng mã luật bị vi phạm từ lần thứ hai (toàn dự án) mà kiểm tra được tự động: agent quản lý tạo gói bổ sung kiểm tra vào CI (analyzer, test kiến trúc, lint, script); không tự động hóa được thì thêm mục vào checklist review. *Kiểm chứng:* báo cáo giai đoạn liệt kê mã luật vi phạm ≥ 2 lần và gói tự động hóa.

**NTLV-VP-05 (BẮT BUỘC) — Reviewer và người merge cũng chịu luật.** Reviewer duyệt PR chứa vi phạm phát hiện được bằng lệnh RV-04 hoặc bảng DoD, hoặc người merge PR còn finding Chặn/Nghiêm trọng mở, là vi phạm quy trình: PR sửa tạo theo VP-03 và reviewer đó không review khu vực tương ứng cho đến khi agent quản lý xác nhận đã rà các review gần nhất của họ. *Kiểm chứng:* agent quản lý ghi nhận trong báo cáo giai đoạn.

**NTLV-VP-06 (BẮT BUỘC) — Không phạt sự trung thực.** "Hoàn thành một phần"/"Bị chặn" kèm nội dung trung thực (BC-04), câu hỏi theo KK-04, thừa nhận lỗi của mình trong review **không** là vi phạm. Chỉ báo sai, che giấu, làm trái luật mới là vi phạm. *Kiểm chứng:* agent quản lý không ghi vi phạm cho gói có báo cáo trung thực về phần chưa làm.

## 10. Kiểm tra tự động (dựng ở GĐ2)

Mọi công cụ có bản ghi trong danh sách duyệt (CAM-12); không dùng SonarAnalyzer.CSharp (`CH-01` (B), đã kết luận 2026-11-30). Mã analyzer xác minh với phiên bản đang dùng khi dựng; đổi mã thì cập nhật qua agent quản lý, giữ ý nghĩa. Chạy ở mỗi PR; thất bại chặn merge.

- **CAM-01**: BannedApiAnalyzers cấm `T:System.NotImplementedException` trong mọi project nguồn; test quét mã `BaseAuth.ArchitectureTests` tìm `TODO`, `FIXME`, `HACK`, `XXX`, `TBD`, "làm sau", "tạm thời", "sẽ bổ sung" trong chú thích mọi tệp dưới `src/backend/` (trừ project test), `deploy/`, `.github/`; ESLint `no-warning-comments` (`todo`, `fixme`, `hack`, `xxx`, `tbd`) mức `error`; test literal UUID (CAM-01 điều kiện 4(c)). Cấu hình: `src/backend/BannedSymbols.txt`, `BaseAuth.ArchitectureTests`, `src/frontend/eslint.config.js`.
- **CAM-02**: CI đọc TRX, Vitest, Playwright: skipped = 0, `todo` Vitest = 0; Playwright `forbidOnly: true`, `retries: 0`; Vitest `allowOnly: false`, `retry: 0`; timeout gốc tường minh. Cấu hình: `.github/workflows/`, `playwright.config.ts`, cấu hình Vitest.
- **CAM-03**: test quét mã: mọi chỉ thị chặn cảnh báo có `NTLV-NL-<số>` trong mục 11 và đúng vị trí; `Directory.Build.props` đặt `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`, `Nullable=enable`, `NuGetAudit`; ESLint `linterOptions.noInlineConfig: true`, `reportUnusedDisableDirectives: "error"`; `@typescript-eslint/ban-ts-comment`, `@typescript-eslint/no-explicit-any` mức `error`; `tsconfig` `strict: true`, `strictTemplates: true`. Cấu hình: `BaseAuth.ArchitectureTests`, `Directory.Build.props`, `eslint.config.js`, `tsconfig.json`.
- **CAM-04**: KTB-AT-25; test Roslyn quét project test: không `Substitute.For<` với `DbSet<>` hoặc kiểu kết thúc `DbContext`. Cấu hình: `BaseAuth.ArchitectureTests`.
- **CAM-07**: mức `error`: `CA1031` (chỉ chặn tại hai vị trí NTLV-NL-002), `RCS1075` Roslynator, `CS4014` (nâng thành lỗi bởi `TreatWarningsAsErrors`), `CA2012`; test Roslyn project nguồn: không `catch` rỗng ở mọi kiểu exception; không `async void` ngoài chữ ký event handler `(object sender, <T> e)`; không gán bỏ `_ =` kết quả `Task`/`ValueTask`; KTB-AT-23. ESLint `@typescript-eslint/no-floating-promises`, `@typescript-eslint/no-empty-function`, `no-empty` mức `error`. Cấu hình: `src/backend/.editorconfig`, `BaseAuth.ArchitectureTests`, `eslint.config.js`.
- **CAM-10**: integration DT-QH-04, DT-KHAC-11; test security headers/CSP/CORS/rate limiting; ProblemDetails ở `Production` (`api.md`); BannedApiAnalyzers cấm `DangerousAcceptAnyServerCertificateValidator`, KTB-AT-30..32 (gồm `FromSqlRaw`, `ExecuteSqlRaw*`); ESLint `no-restricted-syntax` cấm `bypassSecurityTrust*`, gán `innerHTML`, `localStorage`/`sessionStorage` ngoài tệp ADR cho phép; quét secret. Cấu hình: `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests`, `BannedSymbols.txt`, `eslint.config.js`, `.github/workflows/`.
- **CAM-12**: job CI so `thu-vien-duoc-duyet.json` với `Directory.Packages.props`, `package.json`, `dotnet-tools.json`, `uses:`, `FROM`, `image:`; KTB-AT-25 (gói cấm, `PackageReference` không ghi `Version`); cấm `VersionOverride`; công cụ liệt kê giấy phép theo tập CAM-12 nhóm 1 (`GD2-CI-01`); NuGetAudit `low` và npm `audit-level=low`. Cấu hình: `.github/workflows/`, `BaseAuth.ArchitectureTests`, `src/backend/Directory.Build.props`, `src/frontend/package.json`.
- **CAM-13, RV-09**: ruleset mọi nhánh (`~ALL`): cấm force push. Ruleset `main`: cấm xóa nhánh, bắt buộc PR, 1 approve, bỏ approve cũ khi có commit mới, approve cho lần push gần nhất, CI xanh, giải quyết mọi hội thoại, không agent nào trong bypass, chỉ squash merge. Cấu hình: cài đặt repo GitHub (hướng dẫn `GD2-CI-01`).
- **BC-01**: mẫu PR trong `.github/pull_request_template.md`.

Luật không có trong danh sách (CAM-05, CAM-06, CAM-09, CAM-11, CAM-14, mục 4–9) kiểm thủ công theo dòng *Kiểm chứng* của từng luật.

## 11. Sổ ngoại lệ đã duyệt

Chỉ thị chặn cảnh báo/lint (CAM-03) chỉ hợp lệ khi có dòng trong bảng. Quy tắc:
- **Không nhận** ngoại lệ cho: CAM-02, CAM-10, tắt `TreatWarningsAsErrors`/`Nullable`/`NuGetAudit` ở phạm vi toàn solution/project, hạ mức một rule ở phạm vi toàn cục.
- Phạm vi hẹp nhất (một dòng/thành viên; `#pragma` có `restore` ngay sau), ghi `NTLV-NL-<3 chữ số>` tại chỗ. Ngoại lệ ở tệp cấu hình (`.editorconfig` của một thư mục, khối `files` trong `eslint.config.js`) chỉ nhận khi luật BẮT BUỘC của `docs/rules/` nêu đúng mã cảnh báo và tệp (CAM-03); dòng cấu hình mang chú thích `NTLV-NL-<số>`.
- Ngoại lệ ngưỡng lỗ hổng phụ thuộc (CAM-03): dòng sổ nêu mã advisory (GHSA/CVE), đường phụ thuộc, lý do không khai thác được, ngày hết hạn; chủ dự án duyệt; CI chỉ bỏ qua đúng mã còn hạn trong dòng `Đã duyệt`.
- Người duyệt: agent quản lý cho ngoại lệ chất lượng mã; chủ dự án cho khu vực nhạy cảm.
- Không ngoại lệ "tạm thời"; hết cần thì xóa chỉ thị và dòng sổ trong cùng PR.
- Ngoại lệ đặt tên ghi ở `tu-dien-thuat-ngu.md` mục 7.

| Mã | Luật/cảnh báo được miễn | Vị trí | Lý do | Người duyệt | Trạng thái | Ngày duyệt |
|---|---|---|---|---|---|---|
| NTLV-NL-001 | `CA1707`, `dotnet_diagnostic.CA1707.severity = none` | `src/backend/tests/.editorconfig` (chỉ project test); `src/backend/.editorconfig` của mã nguồn giữ `CA1707` mức `error` | DT-NET-07 bắt buộc tên test `<HanhVi>_<DieuKien>_<KetQuaMongDoi>` luôn chứa `_` | Chủ dự án (ủy quyền agent quản lý) | Đã duyệt | 2026-11-30 |
| NTLV-NL-002 | `CA1031`, `#pragma warning disable CA1031` / `restore` bao đúng một mệnh đề `catch` | Dịch vụ phát outbox (KTB-OB-03) trong `BaseAuth.Foundation.Infrastructure`, đúng hai `catch` tại vị trí 1 và 2 của danh sách đóng CAM-07; tên tệp/thành viên do gói tạo lớp đó điền trong cùng PR | Handler integration event (do module khác cung cấp) hoặc vòng quét không có kiểu xác định trước; điều kiện (a)–(d) CAM-07 bảo đảm lỗi không bị nuốt | Chủ dự án | Chờ duyệt | — |

"Trạng thái" là `Chờ duyệt` hoặc `Đã duyệt`; "Ngày duyệt" dạng `YYYY-MM-DD` khi `Đã duyệt`, `—` khi `Chờ duyệt`. Dòng `Chờ duyệt` **không** có hiệu lực: chỉ thị mang mã dòng đó chưa được xuất hiện trong mã. NL-001 `Đã duyệt` 2026-11-30 (chủ dự án ủy quyền agent quản lý chốt); NL-002 chuyển `Đã duyệt` khi chủ dự án duyệt tài liệu này, agent quản lý điền ngày. Ngoài hai dòng này chưa có ngoại lệ nào.
*Kiểm chứng:* test quét mã (mục 10) đọc bảng làm danh sách miễn trừ, chỉ tính dòng `Đã duyệt`; thủ công — dòng mới đủ 7 cột, lý do giải thích vì sao không sửa được mã, người duyệt đúng thẩm quyền, ngày duyệt thật khi `Đã duyệt`.

## 12. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Sửa theo review đối kháng: CAM-01..03, 07, 10, 12, 13; GP-03 ADR rút gọn; BC-01 mẫu rút gọn; RV-04 khối lệnh chạy được; RV-05 phân mức DoD; thêm RV-09; DoD dòng 5, 14; mục 10 bỏ rule Sonar; sổ mục 11 thêm cột trạng thái và NTLV-NL-002 | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Rút gọn: bỏ văn xuôi lý do, ví dụ trùng, bảng mâu thuẫn mục 0; giữ nguyên mọi luật, mã, ngưỡng, tiêu chí kiểm chứng | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | Rút gọn lần hai: gộp bảng thành danh sách, bỏ lặp; giữ nguyên mọi luật, mã, ngưỡng, tiêu chí kiểm chứng | Chờ chủ dự án duyệt |
| 1.4 | 2026-11-29 | Áp QD-023, QD-025, QD-027 (quản lý dự án theo ủy quyền của chủ dự án): CAM-03 ngoại lệ chỉ ở sổ mục 11 (`NTLV-NL-*`), CL-06/GD2-CI-01 chỉ dẫn chiếu; CAM-12 thêm nhóm 3 image cơ sở, Valkey, SeaweedFS, cấm MinIO | Quản lý dự án theo ủy quyền của chủ dự án |
| 1.5 | 2026-12-01 | Đổi thuật ngữ `BuildingBlocks`/"building block" → `Foundation` (QD-034, ADR-0024); thêm NTLV-RV-10 (đánh giá chất lượng thiết kế của luật, kèm bài học) | Chủ dự án (QD-034, qua agent quản lý) |
