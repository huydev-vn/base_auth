# Git, review và CI

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-GIT-CI |
| Phiên bản | 1.0 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Repo `huydev-vn/base_auth` và mọi repo tạo từ template base_auth: nhánh, commit, pull request (PR), bảo vệ nhánh, phiên bản phát hành, workflow GitHub Actions (`.github/workflows/`), hook git cục bộ, cập nhật phụ thuộc |
| Tài liệu đi kèm | [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md) (NTLV-CAM-02, NTLV-CAM-03, NTLV-CAM-12, NTLV-CAM-13, NTLV-RV-01 → NTLV-RV-09, NTLV-BC-01, NTLV-BC-02, mục 10, mục 11), [`dat-ten.md`](./dat-ten.md) (DT-TK-01 → DT-TK-05), [`kiem-thu.md`](./kiem-thu.md) (bộ test và ngưỡng coverage mà CI chạy), [`thu-vien.md`](./thu-vien.md) (công cụ và GitHub Action được phép), [`../ke-hoach/lo-trinh.md`](../ke-hoach/lo-trinh.md) (mục 1.1, CL-01 → CL-13, `GD2-CI-01`, `GD5-CI-01`, `GD6-QUET-01`, `GD7-GOI-01`), [`../adr/0007-chi-dung-thu-vien-giay-phep-mo.md`](../adr/0007-chi-dung-thu-vien-giay-phep-mo.md), [`../adr/0017-chien-luoc-tai-su-dung-base.md`](../adr/0017-chien-luoc-tai-su-dung-base.md) |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã `GCI-<NHÓM>-<SỐ>`. Nhóm: `NHANH` (nhánh), `COMMIT` (thông điệp commit), `PR` (pull request và review), `BV` (bảo vệ nhánh, cài đặt repo), `PB` (phiên bản và phát hành), `CI` (workflow và job), `BM` (bí mật), `HOOK` (hook git cục bộ), `PT` (cập nhật phụ thuộc).
- **BẮT BUỘC** / **KHUYẾN NGHỊ** theo nghĩa của `00-nguyen-tac-lam-viec.md` mục 0. Mỗi quy tắc có dòng *Kiểm chứng*.
- Tài liệu này **không** lặp lại quy tắc đã có ở `00-nguyen-tac-lam-viec.md`; khi hai tài liệu cùng nói về một điểm, tài liệu này chỉ cụ thể hóa cách cài đặt (tên job, cấu hình) và dẫn chiếu mã NTLV. Thứ tự ưu tiên khi mâu thuẫn theo `00-nguyen-tac-lam-viec.md` mục 0; mâu thuẫn được báo agent quản lý.
- Tên workflow, id job, tên secret tuân DT-TK-03: tệp `.github/workflows/<muc-dich>.yml` kebab-case tiếng Anh; id job kebab-case tiếng Anh; secret `UPPER_SNAKE_CASE`.
- Phiên bản công cụ ghi trong tài liệu này là phiên bản tại ngày tra cứu 2026-11-29; phiên bản được ghim thực tế nằm trong tệp cấu hình (SHA action, `global.json`, `package-lock.json`, `dotnet-tools.json`) và trong `docs/adr/thu-vien-duoc-duyet.json`.

## 1. Mô hình làm việc: trunk-based

**GCI-NHANH-01 (BẮT BUỘC) — Một nhánh dài hạn duy nhất là `main`.** `main` luôn ở trạng thái build được, test xanh và phát hành được. Không có nhánh `develop`, `release/*`, `hotfix/*` dài hạn. Mọi thay đổi vào `main` qua PR (GCI-BV-01) sau lần push đầu tiên; lần push đầu tiên lên `main` chỉ thực hiện sau khi chủ dự án duyệt bộ tài liệu giai đoạn 1 (NTLV-CAM-13).
Lý do chọn trunk-based thay Git Flow: một đội nhỏ (agent điều phối theo gói việc), mỗi gói việc là một PR ngắn; nhánh dài hạn tạo xung đột merge lớn và trì hoãn phát hiện lỗi tích hợp; việc phát hành được kiểm soát bằng tag trên `main` (mục 5), không cần nhánh phát hành. Duy trì song song một dòng phiên bản cũ (vá lỗi cho `1.x` khi `main` đã ở `2.x`) **không** thuộc phạm vi base; nếu cần, phải có ADR (NTLV-GP-03 mục 3).
*Kiểm chứng:* tự động — ruleset GCI-BV-01; thủ công — reviewer kiểm tra PR có nhánh đích là `main`.

**GCI-NHANH-02 (BẮT BUỘC) — Tên nhánh.** Nhánh ngắn hạn khớp đúng một mẫu sau:

| Loại | Mẫu | Ví dụ | Ai tạo |
|---|---|---|---|
| Gói việc | `gd<số giai đoạn>/<nhom-viet-thuong>-<số thứ tự 2 chữ số>` — đúng mã gói việc trong `lo-trinh.md` viết thường, bỏ tiền tố `GD<số>-` vào phần trước `/` | `gd3/dinhdanh-01` (gói `GD3-DINHDANH-01`), `gd2/ci-01` | Agent viết mã |
| PR tiếp theo của cùng gói việc quá lớn (`lo-trinh.md` mục 1.1) | `gd<số>/<nhom>-<số>-p<số phần>` | `gd3/dinhdanh-04-p2` | Agent viết mã |
| Cập nhật phụ thuộc tự động | `dependabot/<hệ sinh thái>/<...>` — do Dependabot tự đặt | `dependabot/nuget/src/backend/Serilog-4.4.1` | Dependabot (GCI-PT-01) |

Regex kiểm tra: `^(gd[0-9]/[a-z0-9]+-[0-9]{2}(-p[0-9]+)?|dependabot/.+)$`. Phần `<nhom>` là nhóm gói việc của `lo-trinh.md` viết thường không dấu, không gạch nối bên trong (`dinhdanh`, `phanquyen`, `tacvunen`, `khung`, `bb`, `kt`, `fe`, `ci`, `tk`, `bff`, `tichhop`, `e2e`, `saoluu`, `quet`, `pentest`, `hardening`, `capdo3`, `asvs`, `goi`, `template`, `modulemau`, `tailieu`, `khoitao`, `cauhinh`, `tochuc`, `nhatky`, `thongbao`, `teptin`). Sửa vi phạm phát hiện sau merge (NTLV-VP-03) là một gói việc có mã do agent quản lý cấp, không có loại nhánh riêng.
*Kiểm chứng:* tự động — job `branch-name` của `ci-common.yml` (GCI-CI-04) so tên nhánh nguồn của PR với regex; thủ công — reviewer đối chiếu tên nhánh với mã gói việc trong mô tả PR.

**GCI-NHANH-03 (BẮT BUỘC) — Nhánh ngắn hạn.** Một nhánh gói việc tồn tại tối đa **5 ngày làm việc** kể từ commit đầu tiên tới khi PR được merge hoặc đóng. Gói việc cần lâu hơn được tách thành nhiều PR liên tiếp theo `lo-trinh.md` mục 1.1; mỗi PR tự build và test xanh, không để `main` ở trạng thái dở dang (mã chưa dùng tới được phép chỉ khi nằm sau cờ tính năng không có — vì base cấm feature flag ngoài phạm vi, NTLV-PV-01 — nên tách theo slice hoàn chỉnh, không tách theo tầng). Cập nhật nhánh theo `main` bằng **merge `main` vào nhánh**, không rebase nhánh đã push (NTLV-CAM-13). Nhánh bị xóa trên remote ngay sau khi PR merge (cài đặt "Automatically delete head branches", GCI-BV-03).
*Kiểm chứng:* thủ công — agent quản lý đối chiếu ngày commit đầu và ngày merge khi chuyển gói sang "Xong"; PR mở quá 5 ngày làm việc được ghi vào cột "Ghi chú" của `tien-do.md` kèm lý do.

## 2. Thông điệp commit: Conventional Commits

**GCI-COMMIT-01 (BẮT BUỘC) — Định dạng.** Mọi commit trên mọi nhánh (trừ commit merge do git tạo và commit của Dependabot) và **tiêu đề mọi PR** theo Conventional Commits 1.0.0:

```
<type>(<scope>): <mô tả>

<thân — tùy chọn>

<footer — tùy chọn>
```

- **Ngôn ngữ (chốt):** `type` và từ khóa footer (`BREAKING CHANGE`, `Refs`, `Co-Authored-By`) giữ **tiếng Anh** theo đặc tả — công cụ commitlint, sinh ghi chú phát hành và xác định phiên bản (mục 5) đọc chúng. `<mô tả>` và thân viết **tiếng Việt có dấu**, thống nhất với quy định "tài liệu viết tiếng Việt có dấu". Không viết mô tả bằng tiếng Anh. Lý do: người đọc lịch sử là đội Việt Nam và chủ dự án; phần máy đọc được giữ chuẩn quốc tế.
- **`type`** thuộc tập đóng: `feat` (tính năng mới cho người dùng hoặc cho dự án dùng base), `fix` (sửa lỗi), `perf` (cải thiện hiệu năng có số đo, NTLV-PV-04), `refactor` (không đổi hành vi), `test` (chỉ thêm/sửa test), `docs` (chỉ tài liệu), `build` (Directory.Build.props, `.csproj`, `package.json`, Dockerfile), `ci` (workflow, cấu hình CI), `chore` (việc khác không thuộc các loại trên và không đổi mã sản phẩm), `revert` (hoàn tác commit trước), `style` (chỉ định dạng). Không thêm `type` tự đặt.
- **`scope`** bắt buộc, thuộc tập đóng: tên module kebab-case theo từ điển mục 2 (`dinh-danh`, `phan-quyen`, `to-chuc`, `nhat-ky`, `cau-hinh`, `thong-bao`, `tep-tin`, `tac-vu-nen`) hoặc phạm vi kỹ thuật (`building-blocks`, `api`, `bff`, `frontend`, `deploy`, `ci`, `deps`, `docs`, `rules`, `adr`, `tu-dien`, `template`). Thay đổi chạm nhiều phạm vi thì chọn phạm vi chứa thay đổi chính; nếu không có phạm vi chính, tách commit. Dự án tạo từ template bổ sung tên module nghiệp vụ của mình vào tập này trong `commitlint.config.mjs` cùng commit đăng ký thuật ngữ (`kien-truc-backend.md` mục 15 bước 1).
- **`<mô tả>`**: bắt đầu bằng động từ chữ thường (`thêm`, `sửa`, `bỏ`, `đổi`, `tách`, `nâng`), không chấm câu cuối, dòng tiêu đề tối đa **100 ký tự**; nói **cái gì thay đổi**, không nói "cập nhật code", "sửa lỗi nhỏ", "wip".
- **Thân**: giải thích **vì sao** (bối cảnh, phương án đã loại), mỗi dòng tối đa 100 ký tự.
- **Footer**: `Refs: <mã gói việc>` bắt buộc với commit thuộc gói việc (`Refs: GD3-DINHDANH-04`); `BREAKING CHANGE: <mô tả tiếng Việt>` bắt buộc khi thay đổi phá vỡ theo GCI-PB-02 (hoặc dấu `!` sau scope: `feat(phan-quyen)!: …`); `Co-Authored-By:` theo quy định của nền tảng agent.

✅ `feat(phan-quyen): thêm phân công vai trò theo phạm vi cây đơn vị`
✅ `fix(dinh-danh): khóa tài khoản đúng sau 5 lần đăng nhập sai liên tiếp` + footer `Refs: GD3-DINHDANH-04`
✅ `ci(ci): ghim actions/checkout theo SHA đầy đủ`
❌ `update code` (không type, không scope); ❌ `feat: Add role assignment` (thiếu scope, mô tả tiếng Anh, chữ hoa đầu); ❌ `fix(auth): sửa lỗi.` (scope ngoài tập, chấm cuối, mô tả mơ hồ); ❌ `wip`.

*Kiểm chứng:* tự động — hook `commit-msg` chạy commitlint (GCI-HOOK-01); job `commitlint` của `ci-common.yml` chạy commitlint trên **mọi commit** của PR (`--from <base SHA> --to <head SHA>`) và trên tiêu đề PR (vì squash merge dùng tiêu đề PR làm commit trên `main`); cấu hình `commitlint.config.mjs` ở gốc repo kế thừa `@commitlint/config-conventional`, đặt `type-enum`, `scope-enum` (tập đóng trên), `scope-empty: [2, 'never']`, `header-max-length: [2, 'always', 100]`, `body-max-line-length: [2, 'always', 100]`, `subject-full-stop: [2, 'never', '.']`, `subject-case: [2, 'always', 'lower-case']`; rule footer `Refs` kiểm bằng plugin cục bộ trong cùng tệp cấu hình (mẫu `^GD[0-9]-[A-Z0-9]+-[0-9]{2}$`), trừ PR của Dependabot.

**GCI-COMMIT-02 (BẮT BUỘC) — Commit nguyên tử, có nghĩa.** Một commit chứa một thay đổi logic, build được. Commit đăng ký thuật ngữ từ điển đứng **trước** commit dùng thuật ngữ đó (từ điển mục 6 bước 3, CL-11). Không commit tệp sinh ra từ build (`bin/`, `obj/`, `dist/`, `coverage/`, `TestResults/`, `playwright-report/`), trừ tệp sinh được quy định phải commit (`api.generated.ts` theo DT-NG-04, `packages.lock.json`, `package-lock.json`, `PublicAPI.*.txt`, migration EF Core).
*Kiểm chứng:* tự động — `.gitignore` ở gốc repo liệt kê các thư mục trên; job `build-test` chạy `git status --porcelain` sau build/test và thất bại nếu có tệp được git theo dõi bị thay đổi; thủ công — reviewer kiểm tra thứ tự commit từ điển.

## 3. Pull request và review

**GCI-PR-01 (BẮT BUỘC) — Một gói việc một PR, đích `main`.** Theo NTLV-RV-08 và `lo-trinh.md` mục 1.1. Tiêu đề PR theo GCI-COMMIT-01. PR ở trạng thái Draft cho tới khi người viết tự chạy đủ lệnh NTLV-BC-02 và điền mẫu PR; chuyển "Ready for review" = chuyển gói việc sang "Review".
*Kiểm chứng:* thủ công — agent quản lý đối chiếu PR với gói việc trong `tien-do.md`.

**GCI-PR-02 (BẮT BUỘC) — Mẫu PR.** Tệp `.github/pull_request_template.md` chứa đúng các mục sau theo thứ tự; mục không áp dụng ghi "Không áp dụng — <lý do>", không xóa mục. Nội dung của từng mục tuân NTLV-BC-01; bảng dưới quy định thêm mục mà PR phải có.

| # | Mục (tiêu đề `##`) | Nội dung bắt buộc |
|---|---|---|
| 1 | Gói việc | Mã gói việc, liên kết tới mục trong `lo-trinh.md`; PR thứ mấy của gói (khi tách) |
| 2 | Trạng thái | `Hoàn thành` / `Hoàn thành một phần` / `Bị chặn` (NTLV-BC-04) |
| 3 | Phạm vi | Bảng: mỗi dòng "Phạm vi" của gói việc → tệp/test làm bằng chứng |
| 4 | Lệnh đã chạy và kết quả | SHA commit kiểm chứng; mỗi lệnh NTLV-BC-02 áp dụng kèm dòng tổng kết trích nguyên văn |
| 5 | Lệnh không chạy được | Lệnh, lý do, ảnh hưởng (NTLV-KK-06) |
| 6 | Definition of Done | Bảng NTLV-DOD-01 đủ 24 dòng, mỗi dòng "Đạt"/"Không áp dụng — <lý do>"; DoD-UC cho từng use case; DoD-MH cho từng màn hình |
| 7 | Test đã sửa (NTLV-CAM-09) | Test có assert bị đổi: tên test, assert cũ → mới, đoạn đặc tả làm căn cứ |
| 8 | Thay đổi timeout | Theo NTLV-CAM-02 (tên test, 3 lần đo, nguyên nhân, giá trị mới) |
| 9 | Phụ thuộc thêm/nâng | Mỗi gói: tên, phiên bản cũ → mới, SPDX, căn cứ (ADR hoặc mục nhật ký quyết định), bản ghi `thu-vien-duoc-duyet.json` |
| 10 | Thay đổi phá vỡ | Có/Không theo GCI-PB-02; nếu có: mô tả, hướng dẫn nâng cấp cho dự án dùng base |
| 11 | Ngoại lệ sử dụng | Mã `NTLV-NL-*`, mã ngoại lệ đặt tên |
| 12 | ADR liên quan | Mã ADR và trạng thái duyệt |
| 13 | Dòng ma trận tuân thủ đã cập nhật | Mã dòng cấp độ 3 / mục ASVS |
| 14 | Việc chưa làm | Theo NTLV-BC-04 |
| 15 | Điểm không chắc chắn và giả định | Theo NTLV-BC-04, NTLV-KK-05 |
| 16 | Phiên làm việc | Tên phiên agent viết; tên phiên agent review (do agent quản lý điền, NTLV-RV-02) |

*Kiểm chứng:* tự động — job `pr-template` của `ci-common.yml` đọc thân PR (sự kiện `pull_request`, trường `body`) và thất bại nếu thiếu một trong 16 tiêu đề `##` trên hoặc mục nào để trống (chỉ có chú thích mẫu); thủ công — reviewer đánh giá nội dung theo NTLV-RV-03.

**GCI-PR-03 (BẮT BUỘC) — Review bắt buộc.** Quy trình review là NTLV-RV-01 → NTLV-RV-09 và `lo-trinh.md` mục 1.3; tài liệu này chỉ chốt điều kiện merge do GitHub cưỡng chế:
1. Kết luận duyệt bước 4 của agent review đã đăng trên PR (review dạng Comment, NTLV-RV-09).
2. Không còn review "Request changes" chưa được chính người đăng gỡ bỏ.
3. 1 approve của chủ dự án trên **commit cuối** (GCI-BV-01).
4. Mọi hội thoại review đã "Resolved"; chỉ reviewer đã mở hội thoại được resolve (NTLV-RV-02: người viết không tự đóng finding).
5. Mọi status check bắt buộc (GCI-CI-02) xanh trên commit cuối, và nhánh đã cập nhật theo `main` mới nhất ("Require branches to be up to date before merging").
6. Merge bằng **squash merge**, do chủ dự án bấm; commit trên `main` lấy tiêu đề PR (đạt GCI-COMMIT-01) và thân gồm danh sách commit của PR kèm footer `Refs:`.

Thay đổi trong khu vực nhạy cảm (`00-nguyen-tac-lam-viec.md` mục 1) cần thêm checklist an ninh của `lo-trinh.md` mục 1.3 bước 3 trong kết luận review. Tệp `.github/CODEOWNERS` gán chủ dự án cho `/.github/`, `/deploy/`, `/docs/rules/`, `/docs/adr/`, `/src/backend/src/BuildingBlocks/`, thư mục module `DinhDanh` và `PhanQuyen`, `/src/backend/src/BaseAuth.Bff/` (đường dẫn thực tế chốt theo cấu trúc monorepo của `kien-truc-backend.md` mục 2 ở `GD2-KHUNG-01`), và ruleset bật "Require review from Code Owners".
*Kiểm chứng:* tự động — ruleset GCI-BV-01; thủ công — agent quản lý kiểm tra kết luận review có đủ 7 bước NTLV-RV-03.

## 4. Bảo vệ nhánh và cài đặt repo

**GCI-BV-01 (BẮT BUỘC) — Ruleset của `main`.** Cấu hình bằng Repository Rulesets (không dùng branch protection cũ để cấu hình nằm một chỗ và xuất được dạng JSON):

| Ruleset | Đích | Quy tắc bật |
|---|---|---|
| `tat-ca-nhanh` | `~ALL` | Block force pushes (NTLV-CAM-13) |
| `nhanh-main` | `refs/heads/main` (`~DEFAULT_BRANCH`) | Restrict deletions; Block force pushes; Require linear history; Require a pull request before merging với: Required approvals = 1, Dismiss stale pull request approvals when new commits are pushed, Require review from Code Owners, Require approval of the most recent reviewable push, Require conversation resolution before merging, Allowed merge methods = chỉ Squash; Require status checks to pass với "Require branches to be up to date before merging" và danh sách check của GCI-CI-02; Bypass list = rỗng (kể cả chủ dự án — chủ dự án sửa ruleset nếu thật sự cần, thao tác này để lại nhật ký hoạt động của repo) |
| `tag-phat-hanh` | `refs/tags/v*` | Restrict creations (chỉ chủ dự án tạo tag phát hành), Restrict updates, Restrict deletions — tag phát hành bất biến |

Tên ruleset là định danh do ta đặt, viết kebab-case không dấu theo từ điển. Cấu hình ruleset được xuất JSON vào `.github/rulesets/<ten-ruleset>.json` để review như mã; chủ dự án áp dụng lên repo (agent không có quyền quản trị, NTLV-RV-09).
*Kiểm chứng:* tự động — job `repo-settings` của `security-scheduled.yml` (GCI-CI-06) gọi GitHub REST API `GET /repos/{owner}/{repo}/rulesets/{id}` bằng token chỉ đọc và so với các tệp JSON trong `.github/rulesets/`; khác nhau thì job đỏ; thủ công — reviewer PR `GD2-CI-01` đối chiếu từng ô bảng.

**GCI-BV-02 (BẮT BUỘC) — Không push thẳng, không bypass.** Sau lần push đầu tiên, không ai push trực tiếp lên `main`; không danh tính nào nằm trong bypass list; không dùng "Merge without waiting for requirements". Admin enforcement bật ("Do not allow bypassing the above settings" tương đương: bypass list rỗng).
*Kiểm chứng:* tự động — GCI-BV-01; thủ công — nhật ký hoạt động repo (Insights → Activity) không có sự kiện "bypassed rule" trên `main`.

**GCI-BV-03 (BẮT BUỘC) — Cài đặt repo.**
- Merge: chỉ bật "Allow squash merging" (mặc định thông điệp: tiêu đề PR và mô tả commit); tắt merge commit và rebase merge; bật "Automatically delete head branches"; tắt "Allow auto-merge".
- Actions: "Workflow permissions" = Read repository contents (mặc định `GITHUB_TOKEN` chỉ đọc); tắt "Allow GitHub Actions to create and approve pull requests"; "Allow actions" = chỉ action của GitHub, của Marketplace verified creators **và** danh sách cho phép theo `owner/repo@*` khớp danh sách GitHub Action có bản ghi trong `docs/adr/thu-vien-duoc-duyet.json`; bật "Require actions to be pinned to a full-length commit SHA" khi tùy chọn này có trên gói GitHub của repo (CHƯA XÁC MINH tình trạng sẵn có cho tài khoản `huydev-vn` — nếu không có, cưỡng chế bằng job `actions-pin` của GCI-CI-04).
- Fork PR: "Require approval for all outside collaborators" (workflow từ fork chỉ chạy sau khi chủ dự án duyệt).
- Bảo mật: bật Dependabot alerts, Dependabot security updates (GCI-PT-01), Private vulnerability reporting; bật Secret scanning và Push protection khi gói GitHub của repo cho phép (repo công khai: miễn phí; repo riêng tư: cần GitHub Secret Protection trả phí — phụ thuộc `CH-17`); khi không bật được, GCI-BM-02 vẫn chặn bằng gitleaks.
*Kiểm chứng:* thủ công — chủ dự án chụp cấu hình các trang Settings → General, Actions, Code security vào báo cáo của `GD2-CI-01`; tự động — job `repo-settings` đọc `GET /repos/{owner}/{repo}` (trường `allow_squash_merge`, `allow_merge_commit`, `allow_rebase_merge`, `delete_branch_on_merge`, `allow_auto_merge`) và `GET /repos/{owner}/{repo}/actions/permissions/workflow` so với giá trị trên.

## 5. Phiên bản và phát hành (Semantic Versioning)

**GCI-PB-01 (BẮT BUỘC) — SemVer 2.0.0, một số phiên bản cho cả base.** Mọi sản phẩm phát hành của base — package NuGet `BaseAuth.BuildingBlocks.*`, `BaseAuth.Modules.*` (ADR-0017), template `dotnet new`, image `baseauth-api`/`baseauth-bff` (DT-TK-02), và phần frontend dùng chung khi `CH-18` chọn phân phối dạng package — mang **cùng một** số phiên bản `MAJOR.MINOR.PATCH` cho mỗi lần phát hành. Lý do chọn một số phiên bản chung thay vì phiên bản riêng từng package: các package lõi phụ thuộc chặt vào nhau (Contracts, Building Blocks, migration); phiên bản riêng tạo ma trận tương thích mà dự án dùng base phải tự dò; một số chung cho phép quy tắc đơn giản "mọi package `BaseAuth.*` cùng phiên bản".
- Nguồn sự thật của phiên bản là **tag git** `v<MAJOR>.<MINOR>.<PATCH>` (ví dụ `v1.4.0`) hoặc `v<MAJOR>.<MINOR>.<PATCH>-rc.<N>` cho bản phát hành thử; `release.yml` lấy phiên bản từ tag (bỏ tiền tố `v`) và truyền `-p:Version=<phiên bản>` khi `dotnet pack`; image gắn tag không tiền tố `v` theo DT-TK-02. Không ghi phiên bản tay trong `.csproj`/`Directory.Build.props` (giá trị mặc định cục bộ `0.0.0-dev`).
- Trước bản `1.0.0` (giai đoạn 2 → 6): không phát hành package. Bản `1.0.0` là bản phát hành đầu tiên ở `GD7-GOI-01`.
*Kiểm chứng:* tự động — job `version` của `release.yml` kiểm tag khớp `^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-rc\.[1-9][0-9]*)?$`, mọi `.nupkg` tạo ra có cùng phiên bản bằng tag, và test đọc `.csproj`/`.props` không có thuộc tính `Version`, `VersionPrefix`, `PackageVersion` ngoài `Directory.Build.props` gốc.

**GCI-PB-02 (BẮT BUỘC) — Định nghĩa thay đổi phá vỡ (tăng MAJOR).** Một thay đổi là phá vỡ khi làm dự án dùng base phải sửa mã, cấu hình hoặc dữ liệu để nâng cấp, gồm:
1. Xóa/đổi chữ ký thành viên public trong package `BaseAuth.*` — phát hiện bằng `Microsoft.CodeAnalysis.PublicApiAnalyzers` (dòng bị xóa khỏi `PublicAPI.Shipped.txt`, ADR-0017).
2. Đổi hợp đồng `*.Contracts`: xóa/đổi tên/đổi kiểu thuộc tính integration event, đổi tên kiểu event (KTB-GT-06), đổi chữ ký `I<TenModule>Api`.
3. Đổi API HTTP đã phát hành của 8 module hệ thống: xóa endpoint, đổi đường dẫn, đổi mã trạng thái thành công, thêm trường bắt buộc trong request, xóa trường khỏi response, đổi `code` lỗi (`api.md`).
4. Đổi hoặc xóa permission code, mã lỗi, mã tham số hệ thống, mã danh mục, mã tác vụ, khóa i18n họ B đã phát hành.
5. Migration cần thao tác thủ công của đơn vị triển khai, hoặc xóa/đổi tên cột, bảng mà dự án có thể đọc.
6. Đổi khóa cấu hình (`appsettings`, biến môi trường DT-TK-04) hoặc đổi giá trị mặc định an ninh theo hướng làm thay đổi hành vi đang chạy (ví dụ giảm thời gian phiên).
7. Nâng yêu cầu nền tảng: .NET major, Angular major, Node major, PostgreSQL major.

MINOR: thêm tính năng tương thích ngược (endpoint mới, thuộc tính tùy chọn mới, permission code mới, module mới). PATCH: sửa lỗi không đổi hợp đồng, nâng phiên bản vá phụ thuộc. Thay đổi bảo mật bắt buộc phải phá vỡ hợp đồng (ví dụ bỏ thuật toán yếu) vẫn tăng MAJOR, kèm ghi chú phát hành nêu rõ lý do an ninh.
*Kiểm chứng:* tự động — PublicApiAnalyzers (RS0016, RS0017 là lỗi build nhờ `TreatWarningsAsErrors`); job `breaking-check` của `ci-backend.yml` so `/openapi/v1.json` sinh từ PR với bản sinh từ `main` bằng script trong `.github/scripts/` liệt kê đường dẫn bị xóa, trường bắt buộc mới, trường response bị xóa, và thất bại khi có thay đổi mà PR không có footer `BREAKING CHANGE` hoặc dấu `!`; thủ công — reviewer đối chiếu mục 10 của mẫu PR với 7 trường hợp trên.

**GCI-PB-03 (BẮT BUỘC) — Quy trình phát hành.**
1. Chủ dự án tạo tag `v<phiên bản>` trên một commit của `main` mà mọi check của GCI-CI-02 đã xanh.
2. `release.yml` chạy: (a) gọi lại `ci-backend.yml`, `ci-frontend.yml`, `ci-common.yml` qua `workflow_call` trên chính commit được tag; (b) build image `api`, `bff`; (c) quét image bằng Trivy (GCI-CI-05); (d) dựng môi trường staging bằng compose trên runner và chạy OWASP ZAP baseline cho BFF và ZAP API scan theo `/openapi/v1.json` của Api (GCI-CI-05); (e) sinh SBOM CycloneDX cho backend và frontend; (f) chỉ khi (a)–(e) xanh: `dotnet pack` có symbol package và SourceLink, đẩy package lên GitHub Packages, đẩy image lên GHCR, tạo GitHub Release đính kèm SBOM, báo cáo ZAP và Trivy.
3. Ghi chú phát hành sinh từ commit `feat`, `fix`, `perf`, `BREAKING CHANGE` giữa tag trước và tag này, nhóm theo scope; người phát hành bổ sung "Hướng dẫn nâng cấp" cho mỗi thay đổi phá vỡ.
4. Tag `-rc.<N>` chạy cùng quy trình, package và image đánh dấu pre-release.
5. Phát hành lỗi: không xóa, không ghi đè tag hay package đã phát hành (ruleset `tag-phat-hanh`); sửa bằng phiên bản PATCH mới. Package lỗi nghiêm trọng được đánh dấu deprecated trên GitHub Packages.
*Kiểm chứng:* tự động — các job của `release.yml` dùng `needs:` sao cho job đẩy package/image phụ thuộc mọi job (a)–(e); thủ công — chủ dự án kiểm GitHub Release có đủ 4 tệp đính kèm (SBOM backend, SBOM frontend, báo cáo ZAP, báo cáo Trivy).

## 6. GitHub Actions

**GCI-CI-01 (BẮT BUỘC) — Quy tắc chung cho mọi workflow.**
1. **Ghim phiên bản**: mọi `uses:` ghim theo **SHA commit đầy đủ 40 ký tự**, kèm chú thích phiên bản (`uses: actions/checkout@<sha> # v7.0.1`) — bài học sự cố chuỗi cung ứng `aquasecurity/trivy-action` tháng 3/2026 (tag bị đẩy ép sang commit độc hại; chỉ người ghim SHA không bị ảnh hưởng). Image dùng trong `services:`/`container:` ghim theo digest. Runner ghim nhãn hệ điều hành cụ thể `ubuntu-24.04`, không dùng `ubuntu-latest`.
2. **Quyền tối thiểu**: khai báo `permissions: {}` ở cấp workflow; mỗi job khai báo đúng quyền cần (`contents: read` cho job build/test; `security-events: write` chỉ cho job tải SARIF; `packages: write` và `id-token: write` chỉ cho job phát hành).
3. **Sự kiện**: chỉ `pull_request`, `push` lên `main`, `push` tag `v*`, `schedule`, `workflow_dispatch`, `workflow_call`. **Cấm** `pull_request_target` và `workflow_run` (chạy mã của PR với quyền của repo).
4. **Không lọc đường dẫn** (`paths:`, `paths-ignore:`) trên workflow chứa check bắt buộc: check bắt buộc không chạy thì ở trạng thái chờ mãi hoặc bị bỏ qua; mọi PR chạy đủ check. Không dùng `if:` để bỏ qua job kiểm tra (NTLV-CAM-02).
5. **Không nới lỏng**: cấm `continue-on-error: true` ở bước kiểm tra, `|| true`, `; exit 0`, `set +e` trước lệnh kiểm tra (NTLV-CAM-02). Script nhiều dòng bắt đầu bằng `set -euo pipefail`.
6. **Chống chèn lệnh**: không nội suy trực tiếp `${{ github.event.* }}` do người dùng kiểm soát (tiêu đề, thân PR, tên nhánh) vào `run:`; truyền qua `env:` rồi dùng biến môi trường có dấu nháy.
7. **Tái lập**: `actions/checkout` với `persist-credentials: false`; .NET SDK theo `global.json` (`actions/setup-dotnet` đọc `global-json-file`); Node theo `.nvmrc` (`node-version-file`); restore NuGet `--locked-mode`; npm dùng `npm ci`. Mỗi job có `timeout-minutes` (build/test ≤ 30, e2e ≤ 45, quét ≤ 30).
8. **Bộ đệm**: chỉ cache thư mục gói NuGet và npm (khóa theo hash `packages.lock.json`/`package-lock.json`); không cache kết quả build hay test.
9. **Đồng thời**: `concurrency: { group: <workflow>-<ref>, cancel-in-progress: true }` cho sự kiện `pull_request`; không hủy workflow trên `main` và tag.
10. **Lưu bằng chứng**: kết quả test (TRX, JUnit), báo cáo coverage, SARIF, báo cáo quét được tải lên artifact (`actions/upload-artifact`, `retention-days: 30`; của `release.yml`: 90).
*Kiểm chứng:* tự động — job `actionlint` (actionlint, tích hợp shellcheck khi có trên runner); job `actions-pin` (script trong `.github/scripts/` kiểm: mọi `uses:` khớp `^[^@]+@[0-9a-f]{40}$` hoặc là action cục bộ `./`, mọi workflow có khóa `permissions` cấp workflow, không có `pull_request_target`, `workflow_run`, `continue-on-error: true`, `ubuntu-latest`, `paths:`/`paths-ignore:` ở workflow có check bắt buộc, không có `${{ github.event.` trong khóa `run:`).

**GCI-CI-02 (BẮT BUỘC) — Workflow, job và status check bắt buộc.** Tên job là định danh tiếng Anh theo DT-TK-03; check bắt buộc trong ruleset ghi theo dạng `<workflow name> / <job name>`.

| Workflow (tệp) | Job id | Nội dung | Check bắt buộc trên PR | Nguồn quy tắc |
|---|---|---|---|---|
| `ci-backend.yml` | `build-test` | `dotnet restore --locked-mode`; `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` (0 cảnh báo, 0 lỗi; NuGetAudit theo NTLV-CAM-03 làm build lỗi khi có lỗ hổng); `dotnet test` cho mọi project test trừ `BaseAuth.ArchitectureTests` kèm thu coverage (unit, integration với Testcontainers trên Docker của runner); kiểm số test bỏ qua = 0 từ TRX; kiểm ngưỡng coverage theo `kiem-thu.md` KTH-COV-01 bằng ReportGenerator; `dotnet ef migrations has-pending-model-changes` cho từng `DbContext`; `git status --porcelain` rỗng | Có | CL-01, CL-02, CL-08, NTLV-BC-02 |
| `ci-backend.yml` | `architecture-test` | `dotnet test` chỉ cho `BaseAuth.ArchitectureTests` (test kiến trúc KTB-AT-*, test đặt tên `dat-ten.md` mục 15, test từ điển, test quét chỉ thị chặn cảnh báo); kiểm hợp của `build-test` và `architecture-test` phủ mọi project test trong `.slnx` | Có | CL-03, KTB-TEST-01 |
| `ci-backend.yml` | `format` | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` | Có | CL-04 |
| `ci-backend.yml` | `nuget-audit` | `dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive` — thất bại khi có dòng lỗ hổng không thuộc advisory có dòng sổ mục 11 | Có | CL-06, NTLV-CAM-03 |
| `ci-backend.yml` | `license-nuget` | Liệt kê giấy phép cả cây phụ thuộc NuGet theo tập của ADR-0007/NTLV-CAM-12 (công cụ do ADR "Công cụ kiểm tra giấy phép" chọn — `thu-vien.md` mục 5) | Có | CL-07, NTLV-CAM-12 |
| `ci-backend.yml` | `breaking-check` | GCI-PB-02 (so OpenAPI với `main`) | Có | GCI-PB-02 |
| `ci-frontend.yml` | `build` | Trong `src/frontend`: `npm ci`, `npm run build` (0 cảnh báo, kể cả budget) | Có | CL-05 |
| `ci-frontend.yml` | `lint` | `npm run lint` (angular-eslint, typescript-eslint, eslint-plugin-boundaries, `@vitest/eslint-plugin`, eslint-plugin-testing-library, eslint-plugin-playwright, `kiem-tra-tu-dien.mjs`); `npx prettier --check .` | Có | CL-05 |
| `ci-frontend.yml` | `test` | `npm test` (Vitest, gồm `i18n.spec.ts`) kèm coverage; số test bỏ qua/`todo` = 0; ngưỡng coverage theo `kiem-thu.md` KTH-COV-02 | Có | CL-05, KTH-COV-02 |
| `ci-frontend.yml` | `api-client-sync` | Sinh lại `api.generated.ts` từ `/openapi/v1.json` của bản build backend trong cùng job, thất bại nếu khác bản đã commit | Có | DT-NG-04 |
| `ci-frontend.yml` | `npm-audit` | Script npm kiểm tra lỗ hổng (`npm audit --audit-level=low`, toàn cây kể cả `devDependencies`) ở `src/frontend` và ở gốc repo (husky, lint-staged, commitlint) | Có | CL-06, NTLV-CAM-03 |
| `ci-frontend.yml` | `license-npm` | Liệt kê giấy phép cả cây npm; kiểm bundle `dist/` không chứa mã của gói chỉ được phép lúc build (ADR-0007 QĐ 4) | Có | CL-07, ADR-0007 |
| `ci-frontend.yml` | `e2e` | Dựng `deploy/compose.yaml` + `compose.staging.yaml` + Mailpit, chạy lệnh khởi tạo, chạy toàn bộ Playwright trên Chromium; lưu trace/video khi lỗi (từ `GD5-CI-01`) | Có, từ khi `GD5-CI-01` "Xong" | `lo-trinh.md` GD5-CI-01, `kiem-thu.md` KTH-E2E-* |
| `ci-common.yml` | `actionlint` | GCI-CI-01 | Có | DT-TK-03 |
| `ci-common.yml` | `actions-pin` | GCI-CI-01 | Có | GCI-CI-01 |
| `ci-common.yml` | `gitleaks` | GCI-BM-02 | Có | GCI-BM-02 |
| `ci-common.yml` | `commitlint` | GCI-COMMIT-01 (mọi commit của PR và tiêu đề PR) | Có | GCI-COMMIT-01 |
| `ci-common.yml` | `branch-name` | GCI-NHANH-02 | Có | GCI-NHANH-02 |
| `ci-common.yml` | `pr-template` | GCI-PR-02 | Có | GCI-PR-02 |
| `ci-common.yml` | `dependency-allowlist` | So mọi phụ thuộc trực tiếp với `docs/adr/thu-vien-duoc-duyet.json` và danh sách cấm (NTLV-CAM-12, `thu-vien.md` mục 4) | Có | NTLV-CAM-12 |
| `ci-common.yml` | `deploy-config` | DT-TK-01 → DT-TK-04 (`docker compose … config`, regex tên image/tag, biến môi trường); Trivy chế độ quét cấu hình (`trivy config`) cho `deploy/` (Dockerfile, compose) | Có | DT-TK-01 → 04, GCI-CI-05 |
| `ci-common.yml` | `image-scan` | Build image `api`, `bff` (không push), kiểm `User` khác root, Trivy quét image theo ngưỡng GCI-CI-05 | Có, từ khi `GD2-TK-01` "Xong" | GCI-CI-05, `lo-trinh.md` GD2-TK-01 |
| `codeql.yml` | `analyze` | CodeQL cho `csharp` và `javascript-typescript`, bộ truy vấn `security-extended`; tải SARIF | Có, chỉ khi `CH-17` kết luận phương án A hoặc B | GCI-CI-05 |
| `release.yml` | `version`, `ci`, `image`, `trivy-image`, `zap-baseline`, `zap-api`, `sbom`, `publish` | GCI-PB-03 | Không áp dụng (chạy khi có tag) | GCI-PB-03 |
| `security-scheduled.yml` | `nuget-audit`, `npm-audit`, `trivy-image`, `gitleaks-history`, `repo-settings`, `test-repeat`, `e2e-browsers` | GCI-CI-06 | Không áp dụng (chạy theo lịch) | GCI-CI-06 |

Check của dòng có điều kiện "từ khi gói X Xong" được agent quản lý yêu cầu chủ dự án thêm vào ruleset trong cùng ngày gói X chuyển "Xong"; trước đó job vẫn được dựng nếu thành phần đã có, nhưng không thể chạy nên không nằm trong danh sách bắt buộc.
*Kiểm chứng:* tự động — job `repo-settings` (GCI-BV-01) so danh sách required status checks của ruleset `nhanh-main` với cột "Check bắt buộc" của bảng này (bản máy đọc: `.github/rulesets/nhanh-main.json`); thủ công — reviewer `GD2-CI-01` cho một PR thử vi phạm từng nhóm và đính kèm đường dẫn lần chạy đỏ của từng job (nghiệm thu riêng của `GD2-CI-01`).

**GCI-CI-03 (BẮT BUỘC) — Coverage tối thiểu do CI cưỡng chế.** Ngưỡng và cách đo nằm ở `kiem-thu.md` mục 6 (KTH-COV-01, KTH-COV-02). CI đo trên **toàn bộ** project thuộc tầng (không chỉ project gói việc chạm tới), vì vậy CL-08 ("project mà gói việc chạm tới ≥ 80%") luôn được thỏa khi CI xanh. Hạ ngưỡng chỉ theo NTLV-CAM-14.
*Kiểm chứng:* tự động — bước kiểm ngưỡng của job `build-test` và `test` (ReportGenerator `minimumCoverageThresholds` cho backend, `coverage.thresholds` của Vitest cho frontend) trả mã thoát khác 0 khi dưới ngưỡng.

**GCI-CI-04 (BẮT BUỘC) — Kiểm tra repo dùng chung (`ci-common.yml`).** Chạy trên mọi PR và mỗi lần push lên `main`; gồm các job ở bảng GCI-CI-02. Script tự viết của các job đặt trong `.github/scripts/` (tên tệp kebab-case tiếng Anh theo DT-TK-03), chạy bằng Node 24 (không thêm gói npm; chỉ dùng thư viện chuẩn của Node), có test tự động của script trong cùng thư mục (`*.test.mjs` chạy bằng trình chạy test có sẵn của Node `node --test`) gồm ít nhất một ca "vi phạm phải bị bắt" cho mỗi kiểm tra.
*Kiểm chứng:* tự động — job `actionlint` chạy thêm `node --test .github/scripts/`; thủ công — reviewer kiểm mỗi kiểm tra có ca vi phạm.

**GCI-CI-05 (BẮT BUỘC) — Quét bảo mật và ngưỡng chặn.**

| Loại quét | Công cụ (chốt) | Khi chạy | Ngưỡng chặn | Lý do chọn / phương án bị loại |
|---|---|---|---|---|
| Bí mật trong mã và lịch sử | **gitleaks** (CLI, `MIT`), chạy bằng binary phát hành chính thức tải theo phiên bản ghim và kiểm SHA-256 với tệp `checksums.txt` của bản phát hành; cấu hình `.gitleaks.toml` mở rộng bộ luật mặc định | Mọi PR (quét các commit của PR); `security-scheduled.yml` quét toàn bộ lịch sử hằng ngày | Bất kỳ phát hiện nào | Loại `gitleaks/gitleaks-action` v2: giấy phép thương mại riêng (EULA), bắt buộc khóa giấy phép khi repo thuộc tổ chức — trái ADR-0007 |
| Lỗ hổng phụ thuộc | NuGetAudit + `dotnet list package --vulnerable`; `npm audit` | Mọi PR; hằng ngày | Mọi mức từ `low` (NTLV-CAM-03) | Ngưỡng duy nhất của NTLV-CAM-03; OSV-Scanner bổ sung ở `GD6-QUET-01` theo ADR bộ công cụ quét |
| SAST | **CodeQL** (`github/codeql-action`, `MIT`; CLI CodeQL theo điều khoản của GitHub) cho C# và TypeScript, bộ `security-extended` | Mọi PR khi được bật | Mọi cảnh báo mức `error` và `warning` của truy vấn bảo mật; cảnh báo được bỏ qua chỉ bằng "Dismiss" có lý do do chủ dự án thực hiện, ghi nhật ký quyết định | Chỉ bật khi `CH-17` kết luận A (repo công khai) hoặc B (repo riêng tư có GitHub Code Security); nếu `CH-17` kết luận C: không có job `codeql.yml`, SAST là analyzer .NET (`TreatWarningsAsErrors`, Meziantou, Roslynator, BannedApiAnalyzers) và ESLint đã bật. **Loại Semgrep**: engine Community Edition giấy phép `LGPL-2.1` (ngoài tập SPDX nhóm 1 của NTLV-CAM-12) và bộ luật do Semgrep duy trì theo "Semgrep Rules License v1.0" không phải giấy phép nguồn mở |
| Cấu hình container (Dockerfile, compose) | **Trivy** (`Apache-2.0`) chế độ `config` | Mọi PR | Mọi phát hiện mức `MEDIUM` trở lên | Trivy đồng thời quét image và cấu hình, một công cụ cho hai việc |
| Image container | **Trivy** chế độ `image`, cơ sở dữ liệu lỗ hổng tải mới mỗi lần chạy | Mọi PR (từ `GD2-TK-01`), trước phát hành (`release.yml`), hằng ngày trên image của bản phát hành mới nhất | (1) Mọi lỗ hổng **có bản vá** ở mọi mức; (2) lỗ hổng **chưa có bản vá** mức `HIGH`, `CRITICAL`. Lỗ hổng chưa có bản vá mức `LOW`, `MEDIUM` được liệt kê trong báo cáo artifact, không chặn | Image runtime là bản chiseled tối giản (`lo-trinh.md` GD2-TK-01) để số gói hệ điều hành nhỏ; chấp nhận rủi ro (2) chỉ bằng dòng `.trivyignore` có mã CVE và dòng sổ ngoại lệ mục 11 do chủ dự án duyệt |
| DAST | **OWASP ZAP** (`Apache-2.0`): baseline scan trên BFF và API scan theo `/openapi/v1.json` của Api, với phiên đăng nhập của tài khoản thử | Trước mỗi phát hành (`release.yml`); `GD6-QUET-01` | Mọi cảnh báo mức `WARN` và `FAIL` theo tệp luật `.zap/rules.tsv` (luật nào hạ xuống `IGNORE` phải có dòng sổ ngoại lệ mục 11) | Công cụ DAST nguồn mở phổ biến nhất, có chế độ baseline không tấn công chủ động phù hợp chạy trong CI |
| SBOM | CycloneDX (`CycloneDX` dotnet tool, `@cyclonedx/cyclonedx-npm`, `Apache-2.0`) | Mỗi phát hành | Không áp dụng (sản phẩm đính kèm) | Định dạng SBOM được ASVS V15 và cấp độ 3 chấp nhận |

Action/công cụ cụ thể (ví dụ `aquasecurity/trivy-action` so với chạy binary Trivy, `zaproxy/action-baseline` so với chạy image ZAP) được chốt ở ADR "Bộ công cụ quét bảo mật" (`tien-do.md` mục 1.3.4) với điều kiện: ghim SHA, giấy phép thuộc nhóm 1 NTLV-CAM-12. Bảng trên chốt **công cụ** và **ngưỡng**; ADR đó không được nới ngưỡng.
*Kiểm chứng:* tự động — các job tương ứng ở GCI-CI-02; job đỏ khi vượt ngưỡng; thủ công — reviewer gói `GD6-QUET-01` đối chiếu cấu hình ngưỡng trong workflow với bảng.

**GCI-CI-06 (BẮT BUỘC) — Workflow theo lịch (`security-scheduled.yml`).** Chạy hằng ngày lúc 01:00 giờ Việt Nam (`cron: '0 18 * * *'` UTC) trên `main`, và `workflow_dispatch`:
- `nuget-audit`, `npm-audit`: phát hiện lỗ hổng mới công bố trên mã không đổi.
- `trivy-image`: quét image của bản phát hành mới nhất trên GHCR.
- `gitleaks-history`: gitleaks toàn bộ lịch sử.
- `repo-settings`: GCI-BV-01, GCI-BV-03.
- `test-repeat` (chỉ chủ nhật, điều kiện theo ngày trong bước script, không bằng `if:` ở cấp job): chạy toàn bộ test backend và frontend **3 lần liên tiếp**, mỗi lần với seed thứ tự khác (`kiem-thu.md` KTH-ON-02); lần nào đỏ thì job đỏ — phát hiện test chập chờn.
- `e2e-browsers` (chỉ chủ nhật): Playwright trên Firefox và WebKit (PR chỉ chạy Chromium, `kiem-thu.md` KTH-E2E-03).

Khi một job theo lịch đỏ: agent quản lý tạo gói việc sửa trong vòng 1 ngày làm việc, ưu tiên trước mọi gói việc mới (NTLV-VP-03); lỗ hổng mức `HIGH`/`CRITICAL` hoặc bí mật bị lộ được báo chủ dự án ngay.
*Kiểm chứng:* thủ công — agent quản lý kiểm tra tab Actions mỗi ngày làm việc và ghi lần chạy đỏ vào `tien-do.md`; tự động — lịch chạy được kiểm bằng actionlint (cú pháp cron).

## 7. Bí mật

**GCI-BM-01 (BẮT BUỘC) — Không có bí mật trong repo.** Cấm commit: mật khẩu, khóa API, token, chuỗi kết nối có mật khẩu, khóa riêng (`*.pem`, `*.key`, `*.pfx`, `*.p12`), tệp `.env` (trừ `.env.example` chỉ chứa tên biến và giá trị giữ chỗ rỗng), `appsettings.*.json` có giá trị bí mật thật, khóa Data Protection, chứng thư ký token (NTLV-CAM-13). Bí mật dev do Aspire sinh hoặc lưu bằng `dotnet user-secrets`; CI dùng GitHub Actions secrets/environments; triển khai dùng tệp secret/biến môi trường (DT-TK-04). `.gitignore` gốc chặn `.env`, `*.pfx`, `*.p12`, `*.key`, `*.pem`, `secrets.json`, `appsettings.*.local.json`.
*Kiểm chứng:* tự động — GCI-BM-02; GCI-HOOK-02; thủ công — reviewer chạy lệnh "CAM-10" của khối lệnh NTLV-RV-04.

**GCI-BM-02 (BẮT BUỘC) — Quét bí mật nhiều lớp.** (1) Hook `pre-commit` cục bộ chạy gitleaks trên nội dung được stage (GCI-HOOK-02); (2) job `gitleaks` trên mọi PR quét mọi commit của PR (`gitleaks git --log-opts="<base SHA>..<head SHA>"`); (3) quét toàn bộ lịch sử hằng ngày (GCI-CI-06); (4) GitHub push protection khi bật được (GCI-BV-03). Dương tính giả chỉ được bỏ qua bằng dấu vân tay (fingerprint) trong `.gitleaksignore`, mỗi dòng kèm chú thích lý do và mã dòng sổ ngoại lệ `NTLV-NL-<số>` do agent quản lý duyệt; cấm thêm `allowlist` theo đường dẫn rộng (cả thư mục) trong `.gitleaks.toml`.
*Kiểm chứng:* tự động — job `gitleaks`; nghiệm thu `GD2-CI-01` có PR thử chứa chuỗi dạng khóa AWS giả làm job đỏ.

**GCI-BM-03 (BẮT BUỘC) — Xử lý khi bí mật bị lộ.** Một bí mật đã vào lịch sử git trên remote (kể cả nhánh chưa merge) được coi là **đã lộ**: (1) thu hồi/xoay vòng bí mật ngay tại hệ thống phát hành nó; (2) báo chủ dự án và ghi nhật ký quyết định; (3) không viết lại lịch sử (NTLV-CAM-13 cấm force push) — bí mật đã thu hồi thì việc còn trong lịch sử không còn tác dụng; (4) thêm fingerprint vào `.gitleaksignore` kèm chú thích "đã thu hồi ngày <ngày>" sau khi (1) hoàn tất.
*Kiểm chứng:* thủ công — nhật ký quyết định có mục cho mỗi lần lộ, ghi thời điểm phát hiện và thời điểm thu hồi.

**GCI-BM-04 (BẮT BUỘC) — Secret trong CI.** Secret chỉ khai báo ở mức environment (`staging`, `release`) khi chỉ job đó cần; job dùng secret khai báo `environment:`; environment `release` yêu cầu chủ dự án duyệt (Required reviewers) trước khi chạy. Không in secret ra log; không truyền secret qua tham số dòng lệnh (dùng biến môi trường hoặc stdin). Workflow chạy cho PR không nhận secret nào ngoài `GITHUB_TOKEN` chỉ đọc. Ưu tiên OIDC (`id-token: write`) thay secret dài hạn khi đích hỗ trợ; đẩy GHCR và GitHub Packages dùng `GITHUB_TOKEN` với `packages: write`, không dùng token cá nhân.
*Kiểm chứng:* tự động — job `actions-pin` kiểm: `secrets.` chỉ xuất hiện trong job có khóa `environment:` hoặc trong `release.yml`/`security-scheduled.yml`; thủ công — chủ dự án kiểm cấu hình Environments.

## 8. Hook git cục bộ

**GCI-HOOK-01 (BẮT BUỘC) — Cài đặt.** `package.json` ở **gốc repo** (`"private": true`, chỉ `devDependencies`: `husky`, `lint-staged`, `@commitlint/cli`, `@commitlint/config-conventional`; có `package-lock.json` được commit) với script `prepare` chạy `husky`. Thư mục `.husky/` chứa:
- `pre-commit`: chạy `npx lint-staged`, rồi gitleaks trên nội dung stage (GCI-HOOK-02).
- `commit-msg`: chạy `npx --no -- commitlint --edit "$1"`.
- `pre-push`: chạy `dotnet build src/backend/BaseAuth.slnx -c Release` khi có thay đổi dưới `src/backend/` so với nhánh đích, và `npm run lint` + `npm test` trong `src/frontend` khi có thay đổi dưới `src/frontend/` — bắt lỗi trước khi tốn lượt CI.
Hook viết bằng shell POSIX chạy được trên Git Bash của Windows (máy dev) và Linux. Cấm `git commit --no-verify`, `git push --no-verify`, `HUSKY=0` (NTLV-CAM-03).
*Kiểm chứng:* tự động — CI chạy lại mọi kiểm tra của hook (commitlint, gitleaks, format, lint) nên bỏ qua hook không làm PR xanh; thủ công — hướng dẫn dev ở `GD2-KHUNG-01` có bước `npm ci` ở gốc repo.

**GCI-HOOK-02 (BẮT BUỘC) — Nội dung lint-staged.** `lint-staged` cấu hình trong `package.json` gốc (hoặc `lint-staged.config.mjs`), chỉ chạy trên tệp được stage:

| Mẫu tệp | Lệnh |
|---|---|
| `src/backend/**/*.cs` | `dotnet format src/backend/BaseAuth.slnx --include <tệp>` (sửa định dạng và style tự động), rồi `git add` lại do lint-staged thực hiện |
| `src/frontend/**/*.{ts,html}` | `eslint --fix` với cấu hình `src/frontend/eslint.config.js`; `prettier --write`; `node src/frontend/scripts/kiem-tra-tu-dien.mjs <tệp>` |
| `src/frontend/**/*.{css,json,md}`, `docs/**/*.md`, `*.{json,md,yml,yaml}` | `prettier --write` |
| `.github/workflows/*.yml` | `actionlint` khi có trong `PATH`; khi không có, hook in cảnh báo và job `actionlint` của CI là cổng chặn |

Gitleaks chạy trên **toàn bộ nội dung stage** (`gitleaks git --pre-commit --staged --redact`; cú pháp lệnh xác minh lại với phiên bản gitleaks được ghim ở `GD2-CI-01`). Máy dev phải cài gitleaks (hướng dẫn dev của `GD2-KHUNG-01` nêu cách cài trên Windows và Linux theo phiên bản ghim); hook thất bại với thông báo hướng dẫn khi không tìm thấy gitleaks — không bỏ qua lặng lẽ.
*Kiểm chứng:* thủ công — reviewer `GD2-FE-01` (phạm vi 7) chạy thử commit có tệp `.cs` sai định dạng và tệp chứa chuỗi khóa giả, đính kèm đầu ra hook.

## 9. Cập nhật phụ thuộc

**GCI-PT-01 (BẮT BUỘC) — Dùng Dependabot, không dùng Renovate.** Tệp `.github/dependabot.yml` khai báo các hệ sinh thái:

| `package-ecosystem` | `directory` | Lịch | Nhóm |
|---|---|---|---|
| `nuget` | `/src/backend` | Hằng tuần, thứ hai 08:00 `Asia/Ho_Chi_Minh` | Nhóm `microsoft-aspnetcore` (`Microsoft.AspNetCore.*`, `Microsoft.Extensions.*`, `Microsoft.EntityFrameworkCore.*`, `Npgsql*`) — nâng cùng lúc vì cùng nhịp phát hành .NET; các gói khác mỗi gói một PR |
| `npm` | `/src/frontend` | Hằng tuần | Nhóm `angular` (`@angular/*`, `@angular-devkit/*`, `@schematics/angular`, `angular-eslint`); các gói khác mỗi gói một PR |
| `npm` | `/` | Hằng tuần | Mỗi gói một PR |
| `github-actions` | `/` | Hằng tuần | Mỗi action một PR (Dependabot cập nhật cả SHA và chú thích phiên bản) |
| `docker` | `/deploy` | Hằng tuần | Mỗi image một PR (digest) |
| `dotnet-sdk` | `/` (`global.json`) | Hằng tuần | Một PR |

- Cấu hình `ignore` chặn phiên bản **major** cho mọi gói (`update-types: ["version-update:semver-major"]`) — major cần ADR đầy đủ hoặc ADR rút gọn (NTLV-GP-03) và do agent viết mã thực hiện như một gói việc; Dependabot chỉ mở PR minor/patch. Riêng `Microsoft.*`, `Npgsql*`, `EFCore.NamingConventions`, `Aspire.*` chặn thêm việc nhảy sang dòng .NET không phải LTS (ví dụ 11.x khi base đang ở .NET 10 LTS) bằng `ignore` theo khoảng phiên bản.
- Cập nhật bảo mật (Dependabot security updates) bật cho mọi hệ sinh thái, kể cả khi vượt major — PR đó vẫn qua ADR theo NTLV-GP-03 nếu là major.
- `open-pull-requests-limit: 5` mỗi hệ sinh thái; `commit-message.prefix: "build"` và `include: "scope"` để tiêu đề có dạng `build(deps): …` (scope `deps` thuộc tập GCI-COMMIT-01; mô tả tiếng Anh do Dependabot sinh được chấp nhận cho riêng PR của Dependabot vì không chỉnh được ngôn ngữ — commitlint bỏ qua kiểm tra ngôn ngữ cho tác giả `dependabot[bot]`).
- **Không tự merge** (ADR-0007, "Rủi ro còn lại"): mọi PR Dependabot qua đủ check bắt buộc, agent review kiểm release notes và giấy phép của phiên bản mới (giấy phép có thể đổi ở bản vá — tiền lệ `MediatR` 13.0.0, `AutoMapper` 15.0.0, `MassTransit` 9.0.0, `FluentAssertions` 8.0.0, `primeng` 22.0.0), chủ dự án approve và merge.

Lý do chọn Dependabot thay Renovate: (tiêu chí 2, 3) Renovate (`renovatebot/renovate`) dùng giấy phép `AGPL-3.0` — ngoài tập SPDX nhóm 1 của NTLV-CAM-12 cho công cụ chạy trong CI; Renovate dạng GitHub App do Mend vận hành là dịch vụ bên thứ ba truy cập mã nguồn, thêm một bên cần đánh giá với hệ thống cấp độ 3. Dependabot là tính năng có sẵn của GitHub (đã là nền tảng của repo), không thêm bên thứ ba, hỗ trợ đủ 6 hệ sinh thái cần dùng, có cập nhật bảo mật gắn với GitHub Advisory Database. Renovate hơn Dependabot ở khả năng gom nhóm và lịch linh hoạt (tiêu chí 7) — không phải lý do quyết định.
*Kiểm chứng:* tự động — job `actionlint` kiểm cú pháp `dependabot.yml` bằng script đối chiếu đủ 6 khối `package-ecosystem` trên; ruleset không có "Allow auto-merge" (GCI-BV-03); thủ công — reviewer PR Dependabot ghi kết quả kiểm giấy phép vào nhận xét review.

**GCI-PT-02 (BẮT BUỘC) — Ghim phiên bản và tệp khóa.** NuGet: Central Package Management (`Directory.Packages.props`), `RestorePackagesWithLockFile=true`, `packages.lock.json` được commit, CI restore `--locked-mode`; cấm `Version` trong `.csproj` và `VersionOverride` (NTLV-CAM-12, KTB-AT-25); phiên bản ghi chính xác, không dùng khoảng (`[1.0,)`) hay ký tự đại diện (`1.*`). npm: phiên bản trong `package.json` ghi chính xác (không `^`, `~`) qua `.npmrc` `save-exact=true`; `package-lock.json` được commit; CI dùng `npm ci`. .NET SDK ghim trong `global.json` (`"version": "10.0.401"`, `"rollForward": "latestPatch"`). Node ghim trong `.nvmrc` (dòng 24) và `engines` của `package.json`. Lý do ghim chính xác: một gói đổi giấy phép hoặc bị chèn mã độc ở phiên bản mới chỉ có thể vào repo qua PR có review (ADR-0007 QĐ 7).
*Kiểm chứng:* tự động — job `dependency-allowlist` kiểm `package.json` không có giá trị phiên bản bắt đầu bằng `^`/`~`/`*`/`>` và `Directory.Packages.props` không có khoảng phiên bản; `--locked-mode`/`npm ci` thất bại khi tệp khóa lệch.

## 10. Bảng kiểm chứng tổng hợp

| Quy tắc | Công cụ / nơi kiểm | Giai đoạn dựng |
|---|---|---|
| GCI-NHANH-02 | Job `branch-name` | `GD2-CI-01` |
| GCI-COMMIT-01 | Hook `commit-msg`; job `commitlint` | `GD2-FE-01` (hook), `GD2-CI-01` (job) |
| GCI-COMMIT-02 | `.gitignore`; bước `git status --porcelain` của `build-test` | `GD2-KHUNG-01`, `GD2-CI-01` |
| GCI-PR-02 | `.github/pull_request_template.md`; job `pr-template` | `GD2-CI-01` |
| GCI-PR-03, GCI-BV-01 → 03 | Ruleset, cài đặt repo, `.github/CODEOWNERS`, `.github/rulesets/*.json`; job `repo-settings` | `GD2-CI-01` (tệp), chủ dự án (áp dụng) |
| GCI-PB-01 → 03 | `release.yml`; PublicApiAnalyzers; job `breaking-check` | `GD2-KHUNG-01` (analyzer), `GD2-CI-01` (`breaking-check`), `GD7-GOI-01` (`release.yml`) |
| GCI-CI-01 → 04 | Job `actionlint`, `actions-pin`; các workflow `ci-*.yml` | `GD2-CI-01` |
| GCI-CI-05 | Job `gitleaks`, `nuget-audit`, `npm-audit`, `deploy-config`, `image-scan`, `codeql.yml`, ZAP trong `release.yml` | `GD2-CI-01`, `GD2-TK-01`, `GD6-QUET-01` |
| GCI-CI-06 | `security-scheduled.yml` | `GD2-CI-01` (audit, gitleaks, repo-settings), `GD5-CI-01` (test-repeat, e2e-browsers) |
| GCI-BM-01 → 04 | `.gitignore`, `.gitleaks.toml`, `.gitleaksignore`, hook, job `gitleaks`, job `actions-pin` | `GD2-CI-01` |
| GCI-HOOK-01, 02 | `.husky/`, `package.json` gốc, `commitlint.config.mjs` | `GD2-FE-01` phạm vi 7 |
| GCI-PT-01, 02 | `.github/dependabot.yml`, `Directory.Packages.props`, `.npmrc`, `global.json`, `.nvmrc` | `GD2-KHUNG-01`, `GD2-CI-01` |

## 11. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: trunk-based, tên nhánh, Conventional Commits (type tiếng Anh, mô tả tiếng Việt), mẫu PR 16 mục, ruleset, SemVer một số phiên bản chung, workflow và check bắt buộc, ngưỡng quét bảo mật, gitleaks CLI thay gitleaks-action, CodeQL theo `CH-17` và loại Semgrep, hook husky/lint-staged/commitlint/dotnet format/gitleaks, Dependabot thay Renovate | Chờ chủ dự án duyệt |
