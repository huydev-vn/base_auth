# Git, review và CI

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-GIT-CI |
| Phiên bản | 1.2 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Repo `huydev-vn/base_auth` và repo tạo từ template: nhánh, commit, PR, bảo vệ nhánh, phát hành, workflow (`.github/workflows/`), hook cục bộ, cập nhật phụ thuộc |
| Đi kèm | [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md) (NTLV-CAM-02/03/12/13, NTLV-RV-01 → 09, NTLV-BC-01/02, mục 1, 10, 11), [`dat-ten.md`](./dat-ten.md) (DT-TK-01 → 05), [`kiem-thu.md`](./kiem-thu.md), [`thu-vien.md`](./thu-vien.md), [`../ke-hoach/lo-trinh.md`](../ke-hoach/lo-trinh.md) (mục 1.1, CL-01 → 13, `GD2-CI-01`, `GD5-CI-01`, `GD6-QUET-01`, `GD7-GOI-01`), ADR-0007, ADR-0017 |

## 0. Cách đọc

- Mã `GCI-<NHÓM>-<SỐ>`; nhóm: `NHANH`, `COMMIT`, `PR`, `BV` (bảo vệ nhánh/cài đặt repo), `PB` (phát hành), `CI`, `BM` (bí mật), `HOOK`, `PT` (phụ thuộc). BẮT BUỘC/KHUYẾN NGHỊ theo `00-nguyen-tac-lam-viec.md` mục 0; mỗi luật có dòng *Kiểm chứng*.
- Không lặp luật của `00-nguyen-tac-lam-viec.md`; chỉ cụ thể hóa cài đặt và dẫn mã NTLV. Mâu thuẫn: theo thứ tự ưu tiên của `00` mục 0, báo agent quản lý.
- Tên workflow `.github/workflows/<muc-dich>.yml` kebab-case Anh; id job kebab-case Anh; secret `UPPER_SNAKE_CASE` (DT-TK-03).
- Phiên bản công cụ là tại 2026-11-29; bản ghim thực tế nằm ở SHA action, `global.json`, `package-lock.json`, `dotnet-tools.json`, `docs/adr/thu-vien-duoc-duyet.json`.

## 1. Trunk-based

**GCI-NHANH-01 (BẮT BUỘC) — Một nhánh dài hạn `main`.** `main` luôn build được, test xanh, phát hành được. Cấm `develop`, `release/*`, `hotfix/*` dài hạn. Mọi thay đổi vào `main` qua PR (GCI-BV-01); push đầu tiên lên `main` chỉ sau khi chủ dự án duyệt bộ tài liệu giai đoạn 1 (NTLV-CAM-13). Duy trì dòng phiên bản cũ song song ngoài phạm vi base; nếu cần phải có ADR (NTLV-GP-03).
*Kiểm chứng:* ruleset GCI-BV-01; reviewer kiểm nhánh đích là `main`.

**GCI-NHANH-02 (BẮT BUỘC) — Tên nhánh.** Khớp `^(gd[0-9]/[a-z0-9]+-[0-9]{2}(-p[0-9]+)?|dependabot/.+)$`:
- Gói việc: `gd<giai đoạn>/<nhom>-<2 chữ số>` = mã gói việc `lo-trinh.md` viết thường, bỏ `GD<số>-` (`GD3-DINHDANH-01` → `gd3/dinhdanh-01`).
- PR tiếp của gói quá lớn (`lo-trinh.md` mục 1.1): `gd<số>/<nhom>-<số>-p<số phần>` (`gd3/dinhdanh-04-p2`).
- Dependabot: `dependabot/<hệ sinh thái>/<...>` do Dependabot đặt.
- `<nhom>` = nhóm gói việc viết thường không dấu, không gạch nối, thuộc tập: `dinhdanh`, `phanquyen`, `tacvunen`, `khung`, `bb`, `kt`, `fe`, `ci`, `tk`, `bff`, `tichhop`, `e2e`, `saoluu`, `quet`, `pentest`, `hardening`, `capdo3`, `asvs`, `goi`, `template`, `modulemau`, `tailieu`, `khoitao`, `cauhinh`, `tochuc`, `nhatky`, `thongbao`, `teptin`. Sửa vi phạm sau merge (NTLV-VP-03) là gói việc có mã riêng, không có loại nhánh riêng.

*Kiểm chứng:* job `branch-name` của `ci-common.yml` so tên nhánh nguồn với regex; reviewer đối chiếu mã gói trong mô tả PR.

**GCI-NHANH-03 (BẮT BUỘC) — Nhánh ngắn hạn.**
- Nhánh tồn tại tối đa **5 ngày làm việc** từ commit đầu tới merge/đóng. Gói lâu hơn tách thành nhiều PR (`lo-trinh.md` mục 1.1); mỗi PR tự build, test xanh; tách theo slice hoàn chỉnh, không theo tầng (cấm feature flag, NTLV-PV-01).
- Cập nhật theo `main` bằng **merge `main` vào nhánh**; cấm rebase nhánh đã push (NTLV-CAM-13).
- Xóa nhánh remote ngay sau merge (GCI-BV-03).

*Kiểm chứng:* agent quản lý đối chiếu ngày commit đầu và ngày merge khi chuyển gói "Xong"; PR quá 5 ngày ghi vào cột "Ghi chú" của `tien-do.md` kèm lý do.

## 2. Commit: Conventional Commits

**GCI-COMMIT-01 (BẮT BUỘC) — Định dạng.** Mọi commit (trừ merge do git tạo và Dependabot) và **tiêu đề mọi PR** theo Conventional Commits 1.0.0: `<type>(<scope>): <mô tả>` + thân + footer tùy chọn.
- **Ngôn ngữ:** `type` và từ khóa footer (`BREAKING CHANGE`, `Refs`, `Co-Authored-By`) tiếng Anh; `<mô tả>` và thân tiếng Việt có dấu, không viết mô tả tiếng Anh.
- **`type`** (tập đóng): `feat`, `fix`, `perf` (có số đo, NTLV-PV-04), `refactor`, `test`, `docs`, `build` (Directory.Build.props, `.csproj`, `package.json`, Dockerfile), `ci`, `chore`, `revert`, `style`. Cấm type tự đặt.
- **`scope`** bắt buộc, tập đóng, kebab-case: module (`dinh-danh`, `phan-quyen`, `to-chuc`, `nhat-ky`, `cau-hinh`, `thong-bao`, `tep-tin`, `tac-vu-nen`) hoặc kỹ thuật (`foundation`, `api`, `bff`, `frontend`, `deploy`, `ci`, `deps`, `docs`, `rules`, `adr`, `tu-dien`, `template`). Chạm nhiều phạm vi thì chọn phạm vi chính; không có phạm vi chính thì tách commit. Dự án từ template thêm module của mình vào `commitlint.config.mjs` cùng commit đăng ký thuật ngữ (`kien-truc-backend.md` mục 15 bước 1).
- **`<mô tả>`**: bắt đầu động từ chữ thường (`thêm`, `sửa`, `bỏ`, `đổi`, `tách`, `nâng`), không chấm cuối, tiêu đề tối đa **100 ký tự**, nói cái gì thay đổi (cấm "cập nhật code", "sửa lỗi nhỏ", "wip").
- **Thân**: nói vì sao; mỗi dòng tối đa 100 ký tự.
- **Footer**: `Refs: <mã gói việc>` bắt buộc với commit thuộc gói (`Refs: GD3-DINHDANH-04`); `BREAKING CHANGE: <mô tả tiếng Việt>` hoặc dấu `!` sau scope bắt buộc khi phá vỡ theo GCI-PB-02; `Co-Authored-By:` theo nền tảng agent.

✅ `feat(phan-quyen): thêm phân công vai trò theo phạm vi cây đơn vị` — ❌ `update code`; ❌ `feat: Add role assignment`; ❌ `fix(auth): sửa lỗi.`

*Kiểm chứng:* hook `commit-msg` (GCI-HOOK-01); job `commitlint` chạy trên mọi commit của PR (`--from <base SHA> --to <head SHA>`) và tiêu đề PR. `commitlint.config.mjs` ở gốc kế thừa `@commitlint/config-conventional`, đặt `type-enum`, `scope-enum`, `scope-empty: [2,'never']`, `header-max-length: [2,'always',100]`, `body-max-line-length: [2,'always',100]`, `subject-full-stop: [2,'never','.']`, `subject-case: [2,'always','lower-case']`; footer `Refs` kiểm bằng plugin cục bộ (mẫu `^GD[0-9]-[A-Z0-9]+-[0-9]{2}$`), trừ PR Dependabot.

**GCI-COMMIT-02 (BẮT BUỘC) — Commit nguyên tử.** Một commit = một thay đổi logic, build được. Commit đăng ký thuật ngữ từ điển đứng **trước** commit dùng nó (CL-11). Cấm commit tệp sinh từ build (`bin/`, `obj/`, `dist/`, `coverage/`, `TestResults/`, `playwright-report/`), trừ tệp bắt buộc commit (`api.generated.ts` DT-NG-04, `packages.lock.json`, `package-lock.json`, `PublicAPI.*.txt`, migration EF Core).
*Kiểm chứng:* `.gitignore` gốc liệt kê các thư mục trên; job `build-test` chạy `git status --porcelain` sau build/test, thất bại nếu có tệp được theo dõi bị đổi; reviewer kiểm thứ tự commit từ điển.

## 3. Pull request và review

**GCI-PR-01 (BẮT BUỘC) — Một gói việc một PR, đích `main`** (NTLV-RV-08, `lo-trinh.md` mục 1.1). Tiêu đề theo GCI-COMMIT-01. PR là Draft tới khi người viết chạy đủ lệnh NTLV-BC-02 và điền mẫu; "Ready for review" = gói chuyển "Review".
*Kiểm chứng:* agent quản lý đối chiếu PR với `tien-do.md`.

**GCI-PR-02 (BẮT BUỘC) — Mẫu PR.** `.github/pull_request_template.md` có đúng 16 mục `##` theo thứ tự; mục không áp dụng ghi "Không áp dụng — <lý do>", không xóa. Nội dung theo NTLV-BC-01:
1. Gói việc (mã, liên kết `lo-trinh.md`, PR thứ mấy) — 2. Trạng thái (`Hoàn thành`/`Hoàn thành một phần`/`Bị chặn`, NTLV-BC-04) — 3. Phạm vi (bảng phạm vi → tệp/test bằng chứng) — 4. Lệnh đã chạy và kết quả (SHA kiểm chứng; mỗi lệnh NTLV-BC-02 kèm dòng tổng kết nguyên văn) — 5. Lệnh không chạy được (lệnh, lý do, ảnh hưởng; NTLV-KK-06) — 6. Definition of Done (bảng NTLV-DOD-01 đủ 24 dòng, mỗi dòng "Đạt"/"Không áp dụng — <lý do>"; DoD-UC từng use case; DoD-MH từng màn hình) — 7. Test đã sửa (NTLV-CAM-09: tên test, assert cũ → mới, căn cứ đặc tả) — 8. Thay đổi timeout (NTLV-CAM-02: tên test, 3 lần đo, nguyên nhân, giá trị mới) — 9. Phụ thuộc thêm/nâng (tên, phiên bản cũ → mới, SPDX, căn cứ ADR/nhật ký, bản ghi `thu-vien-duoc-duyet.json`) — 10. Thay đổi phá vỡ (Có/Không theo GCI-PB-02; nếu có: mô tả, hướng dẫn nâng cấp) — 11. Ngoại lệ sử dụng (`NTLV-NL-*`, ngoại lệ đặt tên) — 12. ADR liên quan (mã ADR, trạng thái duyệt) — 13. Dòng ma trận tuân thủ đã cập nhật (cấp độ 3/ASVS) — 14. Việc chưa làm (NTLV-BC-04) — 15. Điểm không chắc chắn và giả định (NTLV-BC-04, NTLV-KK-05) — 16. Phiên làm việc (agent viết; agent review do agent quản lý điền, NTLV-RV-02).

*Kiểm chứng:* job `pr-template` đọc `body` PR, thất bại nếu thiếu 1 trong 16 tiêu đề hoặc mục trống; reviewer đánh giá nội dung theo NTLV-RV-03.

**GCI-PR-03 (BẮT BUỘC) — Điều kiện merge do GitHub cưỡng chế** (quy trình review: NTLV-RV-01 → 09, `lo-trinh.md` mục 1.3):
1. Kết luận duyệt bước 4 của agent review đã đăng trên PR (dạng Comment, NTLV-RV-09).
2. Không còn review "Request changes" chưa được người đăng gỡ.
3. 1 approve của chủ dự án trên **commit cuối** (GCI-BV-01).
4. Mọi hội thoại "Resolved"; chỉ reviewer mở hội thoại được resolve (NTLV-RV-02).
5. Mọi check bắt buộc (GCI-CI-02) xanh trên commit cuối; nhánh cập nhật theo `main` mới nhất.
6. **Squash merge** do chủ dự án bấm; commit `main` lấy tiêu đề PR (đạt GCI-COMMIT-01), thân là danh sách commit của PR kèm footer `Refs:`.

Khu vực nhạy cảm (`00` mục 1): kết luận review có thêm checklist an ninh `lo-trinh.md` mục 1.3 bước 3. `.github/CODEOWNERS` gán chủ dự án cho `/.github/`, `/deploy/`, `/docs/rules/`, `/docs/adr/`, `/src/backend/Foundation/`, module `DinhDanh` và `PhanQuyen` (`/src/backend/Modules/DinhDanh/`, `/src/backend/Modules/PhanQuyen/`), `/src/backend/Hosts/BaseAuth.Bff/` (đường dẫn chốt theo `kien-truc-backend.md` mục 2 ở `GD2-KHUNG-01`); ruleset bật "Require review from Code Owners".
*Kiểm chứng:* ruleset GCI-BV-01; agent quản lý kiểm kết luận review đủ 7 bước NTLV-RV-03.

## 4. Bảo vệ nhánh và cài đặt repo

**GCI-BV-01 (BẮT BUỘC) — Repository Rulesets** (không dùng branch protection cũ):

| Ruleset | Đích | Quy tắc |
|---|---|---|
| `tat-ca-nhanh` | `~ALL` | Block force pushes (NTLV-CAM-13) |
| `nhanh-main` | `~DEFAULT_BRANCH` | Restrict deletions; Block force pushes; Require linear history; Require PR: approvals = 1, Dismiss stale approvals, Require review from Code Owners, Require approval of most recent reviewable push, Require conversation resolution, merge methods = chỉ Squash; Require status checks (+ "up to date before merging") theo GCI-CI-02; **Bypass list rỗng** (kể cả chủ dự án) |
| `tag-phat-hanh` | `refs/tags/v*` | Restrict creations (chỉ chủ dự án), Restrict updates, Restrict deletions |

Xuất JSON vào `.github/rulesets/<ten-ruleset>.json` để review như mã; chủ dự án áp dụng lên repo (agent không có quyền quản trị, NTLV-RV-09).
*Kiểm chứng:* job `repo-settings` của `security-scheduled.yml` gọi `GET /repos/{owner}/{repo}/rulesets/{id}` bằng token chỉ đọc, so với JSON trong `.github/rulesets/`, khác thì đỏ; reviewer `GD2-CI-01` đối chiếu từng ô.

**GCI-BV-02 (BẮT BUỘC) — Không push thẳng, không bypass.** Sau push đầu tiên, không ai push trực tiếp `main`; không danh tính nào trong bypass list; cấm "Merge without waiting for requirements".
*Kiểm chứng:* GCI-BV-01; nhật ký hoạt động repo không có sự kiện "bypassed rule" trên `main`.

**GCI-BV-03 (BẮT BUỘC) — Cài đặt repo.**
- Merge: chỉ bật squash (mặc định thông điệp: tiêu đề PR + mô tả commit); tắt merge commit, rebase merge, auto-merge; bật "Automatically delete head branches".
- Actions: "Workflow permissions" = Read repository contents; tắt "Allow GitHub Actions to create and approve pull requests"; "Allow actions" = action GitHub, Marketplace verified creators và danh sách `owner/repo@*` khớp `docs/adr/thu-vien-duoc-duyet.json`; bật "Require actions to be pinned to a full-length commit SHA" khi có (CHƯA XÁC MINH cho tài khoản `huydev-vn`; nếu không có, cưỡng chế bằng job `actions-pin`).
- Fork PR: "Require approval for all outside collaborators".
- Bảo mật: bật Dependabot alerts, Dependabot security updates, Private vulnerability reporting; Secret scanning và Push protection khi gói GitHub cho phép (repo riêng tư cần trả phí — phụ thuộc `CH-17`); không bật được thì GCI-BM-02 vẫn chặn bằng gitleaks.

*Kiểm chứng:* chủ dự án chụp Settings → General, Actions, Code security vào báo cáo `GD2-CI-01`; job `repo-settings` đọc `GET /repos/{owner}/{repo}` (`allow_squash_merge`, `allow_merge_commit`, `allow_rebase_merge`, `delete_branch_on_merge`, `allow_auto_merge`) và `GET /repos/{owner}/{repo}/actions/permissions/workflow`.

## 5. Phiên bản và phát hành

**GCI-PB-01 (BẮT BUỘC) — SemVer 2.0.0, một số phiên bản chung.** Mọi sản phẩm phát hành — package `BaseAuth.Foundation.*`, `BaseAuth.Modules.*` (ADR-0017), template `dotnet new`, image `baseauth-api`/`baseauth-bff` (DT-TK-02), frontend dùng chung khi `CH-18` chọn dạng package — mang **cùng** `MAJOR.MINOR.PATCH`.
- Nguồn phiên bản là **tag git** `v<MAJOR>.<MINOR>.<PATCH>` hoặc `-rc.<N>`; `release.yml` bỏ tiền tố `v`, truyền `-p:Version=` khi `dotnet pack`; image gắn tag không `v` (DT-TK-02). Cấm ghi phiên bản tay trong `.csproj`/`Directory.Build.props` (mặc định cục bộ `0.0.0-dev`).
- Trước `1.0.0` (giai đoạn 2 → 6) không phát hành package; `1.0.0` là bản đầu ở `GD7-GOI-01`.

*Kiểm chứng:* job `version` của `release.yml` kiểm tag khớp `^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-rc\.[1-9][0-9]*)?$`, mọi `.nupkg` cùng phiên bản với tag; test đọc `.csproj`/`.props` không có `Version`, `VersionPrefix`, `PackageVersion` ngoài `Directory.Build.props` gốc.

**GCI-PB-02 (BẮT BUỘC) — Thay đổi phá vỡ (tăng MAJOR)** = buộc dự án dùng base sửa mã, cấu hình hoặc dữ liệu:
1. Xóa/đổi chữ ký thành viên public `BaseAuth.*` (dòng bị xóa khỏi `PublicAPI.Shipped.txt`, ADR-0017).
2. Đổi hợp đồng `*.Contracts`: xóa/đổi tên/đổi kiểu thuộc tính integration event, đổi tên kiểu event (KTB-GT-06), đổi chữ ký `I<TenModule>Api`.
3. Đổi API HTTP đã phát hành của 8 module hệ thống: xóa endpoint, đổi đường dẫn, đổi mã trạng thái thành công, thêm trường request bắt buộc, xóa trường response, đổi `code` lỗi (`api.md`).
4. Đổi/xóa permission code, mã lỗi, mã tham số hệ thống, mã danh mục, mã tác vụ, khóa i18n họ B đã phát hành.
5. Migration cần thao tác thủ công, hoặc xóa/đổi tên cột/bảng dự án có thể đọc.
6. Đổi khóa cấu hình (`appsettings`, biến môi trường DT-TK-04) hoặc đổi mặc định an ninh làm thay đổi hành vi đang chạy.
7. Nâng yêu cầu nền tảng: .NET, Angular, Node, PostgreSQL major.

MINOR: thêm tương thích ngược. PATCH: sửa lỗi không đổi hợp đồng, nâng bản vá phụ thuộc. Thay đổi bảo mật buộc phá vỡ vẫn tăng MAJOR, ghi chú phát hành nêu lý do an ninh.
*Kiểm chứng:* PublicApiAnalyzers (RS0016, RS0017 là lỗi build nhờ `TreatWarningsAsErrors`); job `breaking-check` của `ci-backend.yml` so `/openapi/v1.json` PR với `main` bằng script `.github/scripts/` (đường dẫn bị xóa, trường bắt buộc mới, trường response bị xóa), thất bại khi thiếu `BREAKING CHANGE`/`!`; reviewer đối chiếu mục 10 mẫu PR với 7 trường hợp.

**GCI-PB-03 (BẮT BUỘC) — Quy trình phát hành.**
1. Chủ dự án tạo tag `v<phiên bản>` trên commit `main` đã xanh mọi check GCI-CI-02.
2. `release.yml`: (a) gọi lại `ci-backend.yml`, `ci-frontend.yml`, `ci-common.yml` qua `workflow_call` trên commit được tag; (b) build image `api`, `bff`; (c) Trivy quét image (GCI-CI-05); (d) dựng staging bằng compose trên runner, chạy ZAP baseline cho BFF và ZAP API scan theo `/openapi/v1.json` (GCI-CI-05); (e) SBOM CycloneDX backend và frontend; (f) chỉ khi (a)–(e) xanh: `dotnet pack` có symbol package và SourceLink, đẩy package lên GitHub Packages, image lên GHCR, tạo GitHub Release đính kèm SBOM, báo cáo ZAP và Trivy.
3. Ghi chú phát hành sinh từ commit `feat`, `fix`, `perf`, `BREAKING CHANGE` giữa hai tag, nhóm theo scope; người phát hành bổ sung "Hướng dẫn nâng cấp" cho mỗi thay đổi phá vỡ.
4. Tag `-rc.<N>` chạy cùng quy trình, package và image đánh dấu pre-release.
5. Cấm xóa/ghi đè tag hay package đã phát hành; sửa bằng PATCH mới; package lỗi nghiêm trọng đánh dấu deprecated.

*Kiểm chứng:* job đẩy package/image `needs:` mọi job (a)–(e); chủ dự án kiểm Release có đủ 4 tệp đính kèm (SBOM backend, SBOM frontend, báo cáo ZAP, báo cáo Trivy).

## 6. GitHub Actions

**GCI-CI-01 (BẮT BUỘC) — Quy tắc chung.**
1. **Ghim**: mọi `uses:` ghim **SHA 40 ký tự** kèm chú thích phiên bản (`uses: actions/checkout@<sha> # v7.0.1`); image `services:`/`container:` ghim digest; runner `ubuntu-24.04`, cấm `ubuntu-latest`.
2. **Quyền tối thiểu**: `permissions: {}` cấp workflow; job khai đúng quyền (`contents: read` build/test; `security-events: write` chỉ job tải SARIF; `packages: write`, `id-token: write` chỉ job phát hành).
3. **Sự kiện**: chỉ `pull_request`, `push` lên `main`, `push` tag `v*`, `schedule`, `workflow_dispatch`, `workflow_call`. **Cấm** `pull_request_target`, `workflow_run`.
4. **Cấm lọc đường dẫn** (`paths:`, `paths-ignore:`) trên workflow có check bắt buộc; cấm `if:` bỏ qua job kiểm tra (NTLV-CAM-02).
5. **Cấm nới lỏng**: `continue-on-error: true` ở bước kiểm tra, `|| true`, `; exit 0`, `set +e` trước lệnh kiểm tra (NTLV-CAM-02). Script nhiều dòng bắt đầu `set -euo pipefail`.
6. **Chống chèn lệnh**: cấm nội suy `${{ github.event.* }}` do người dùng kiểm soát (tiêu đề, thân PR, tên nhánh) vào `run:`; truyền qua `env:`, dùng biến có nháy.
7. **Tái lập**: `actions/checkout` với `persist-credentials: false`; `actions/setup-dotnet` đọc `global-json-file`; Node theo `.nvmrc` (`node-version-file`); NuGet `--locked-mode`; `npm ci`. `timeout-minutes`: build/test ≤ 30, e2e ≤ 45, quét ≤ 30.
8. **Cache**: chỉ thư mục gói NuGet và npm (khóa hash `packages.lock.json`/`package-lock.json`); cấm cache kết quả build/test.
9. **Đồng thời**: `concurrency: { group: <workflow>-<ref>, cancel-in-progress: true }` cho `pull_request`; không hủy trên `main` và tag.
10. **Bằng chứng**: kết quả test (TRX, JUnit), coverage, SARIF, báo cáo quét upload bằng `actions/upload-artifact`, `retention-days: 30` (`release.yml`: 90).

*Kiểm chứng:* job `actionlint` (kèm shellcheck khi có); job `actions-pin` (script `.github/scripts/`): mọi `uses:` khớp `^[^@]+@[0-9a-f]{40}$` hoặc là `./`, mọi workflow có `permissions` cấp workflow, không có `pull_request_target`, `workflow_run`, `continue-on-error: true`, `ubuntu-latest`, `paths:`/`paths-ignore:` ở workflow có check bắt buộc, không có `${{ github.event.` trong `run:`.

**GCI-CI-02 (BẮT BUỘC) — Workflow, job, check bắt buộc.** Check ghi dạng `<workflow name> / <job name>`; cột BB = check bắt buộc trên PR.

| Workflow | Job id | Nội dung | BB |
|---|---|---|---|
| `ci-backend.yml` | `build-test` | `dotnet restore --locked-mode`; `dotnet build src/backend/BaseAuth.slnx -c Release --no-incremental` (0 cảnh báo, 0 lỗi; NuGetAudit làm build lỗi, NTLV-CAM-03); `dotnet test` mọi project test trừ `BaseAuth.ArchitectureTests` kèm coverage (integration dùng Testcontainers); số test bỏ qua = 0 từ TRX (CL-01, CL-02, CL-08, NTLV-BC-02); ngưỡng coverage `kiem-thu.md` KTH-COV-01 bằng ReportGenerator; `dotnet ef migrations has-pending-model-changes` từng `DbContext`; `git status --porcelain` rỗng | Có |
| `ci-backend.yml` | `architecture-test` | `dotnet test` chỉ `BaseAuth.ArchitectureTests` (KTB-AT-*, đặt tên `dat-ten.md` mục 15, từ điển, quét chỉ thị chặn cảnh báo); kiểm hợp `build-test` + `architecture-test` phủ mọi project test trong `.slnx` (CL-03, KTB-TEST-01) | Có |
| `ci-backend.yml` | `format` | `dotnet format src/backend/BaseAuth.slnx --verify-no-changes` (CL-04) | Có |
| `ci-backend.yml` | `nuget-audit` | `dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive`; thất bại khi có lỗ hổng không thuộc advisory có dòng sổ ngoại lệ (CL-06, NTLV-CAM-03) | Có |
| `ci-backend.yml` | `license-nuget` | Giấy phép cả cây NuGet theo ADR-0007/NTLV-CAM-12 (công cụ chọn ở ADR "Công cụ kiểm tra giấy phép", `thu-vien.md` mục 5) (CL-07) | Có |
| `ci-backend.yml` | `breaking-check` | GCI-PB-02 | Có |
| `ci-frontend.yml` | `build` | Trong `src/frontend`: `npm ci`, `npm run build` (0 cảnh báo kể cả budget) (CL-05) | Có |
| `ci-frontend.yml` | `lint` | `npm run lint` (angular-eslint, typescript-eslint, eslint-plugin-boundaries, `@vitest/eslint-plugin`, eslint-plugin-testing-library, eslint-plugin-playwright, `kiem-tra-tu-dien.mjs`); `npx prettier --check .` (CL-05) | Có |
| `ci-frontend.yml` | `test` | `npm test` (Vitest, gồm `i18n.spec.ts`) kèm coverage; test bỏ qua/`todo` = 0; ngưỡng KTH-COV-02 (CL-05) | Có |
| `ci-frontend.yml` | `api-client-sync` | Sinh lại `api.generated.ts` từ `/openapi/v1.json` của backend build cùng job; thất bại nếu khác bản commit (DT-NG-04) | Có |
| `ci-frontend.yml` | `npm-audit` | `npm audit --audit-level=low` toàn cây kể cả `devDependencies`, ở `src/frontend` và gốc repo (husky, lint-staged, commitlint) (CL-06, NTLV-CAM-03) | Có |
| `ci-frontend.yml` | `license-npm` | Giấy phép cả cây npm; bundle `dist/` không chứa mã gói chỉ được phép lúc build (ADR-0007 QĐ 4) (CL-07) | Có |
| `ci-frontend.yml` | `e2e` | Dựng `deploy/compose.yaml` + `compose.staging.yaml` + Mailpit, chạy lệnh khởi tạo, toàn bộ Playwright trên Chromium; lưu trace/video khi lỗi (KTH-E2E-*) | Từ khi `GD5-CI-01` "Xong" |
| `ci-common.yml` | `actionlint`, `actions-pin` | GCI-CI-01 | Có |
| `ci-common.yml` | `gitleaks` | GCI-BM-02 | Có |
| `ci-common.yml` | `commitlint`, `branch-name`, `pr-template` | GCI-COMMIT-01, GCI-NHANH-02, GCI-PR-02 | Có |
| `ci-common.yml` | `dependency-allowlist` | Mọi phụ thuộc trực tiếp so với `docs/adr/thu-vien-duoc-duyet.json` và danh sách cấm (NTLV-CAM-12, `thu-vien.md` mục 4) | Có |
| `ci-common.yml` | `deploy-config` | DT-TK-01 → 04 (`docker compose … config`, regex tên image/tag, biến môi trường); `trivy config` cho `deploy/` | Có |
| `ci-common.yml` | `image-scan` | Build image `api`, `bff` (không push), kiểm `User` khác root, Trivy theo ngưỡng GCI-CI-05 | Từ khi `GD2-TK-01` "Xong" |
| `codeql.yml` | `analyze` | CodeQL `csharp`, `javascript-typescript`, `security-extended`; tải SARIF | Chỉ khi `CH-17` = A hoặc B |
| `release.yml` | `version`, `ci`, `image`, `trivy-image`, `zap-baseline`, `zap-api`, `sbom`, `publish` | GCI-PB-03 | Không (chạy khi có tag) |
| `security-scheduled.yml` | `nuget-audit`, `npm-audit`, `trivy-image`, `gitleaks-history`, `repo-settings`, `test-repeat`, `e2e-browsers` | GCI-CI-06 | Không (theo lịch) |

Check có điều kiện "từ khi gói X Xong" được thêm vào ruleset cùng ngày gói X "Xong"; trước đó job vẫn dựng nếu có thành phần nhưng không bắt buộc.
*Kiểm chứng:* job `repo-settings` so required status checks của `nhanh-main` với cột BB (máy đọc: `.github/rulesets/nhanh-main.json`); `GD2-CI-01` nghiệm thu bằng PR thử vi phạm từng nhóm, đính kèm đường dẫn lần chạy đỏ từng job.

**GCI-CI-03 (BẮT BUỘC) — Coverage.** Ngưỡng và cách đo: `kiem-thu.md` mục 6 (KTH-COV-01, KTH-COV-02). CI đo **toàn bộ** project thuộc tầng nên CL-08 luôn thỏa khi CI xanh. Hạ ngưỡng chỉ theo NTLV-CAM-14.
*Kiểm chứng:* bước kiểm ngưỡng của `build-test` (ReportGenerator `minimumCoverageThresholds`) và `test` (Vitest `coverage.thresholds`) thoát khác 0 khi dưới ngưỡng.

**GCI-CI-04 (BẮT BUỘC) — Kiểm tra repo dùng chung (`ci-common.yml`).** Chạy mọi PR và push `main`. Script tự viết đặt ở `.github/scripts/` (kebab-case Anh), chạy Node 24, chỉ dùng thư viện chuẩn Node (không thêm gói npm), có `*.test.mjs` chạy bằng `node --test` với ít nhất một ca "vi phạm phải bị bắt" cho mỗi kiểm tra.
*Kiểm chứng:* job `actionlint` chạy thêm `node --test .github/scripts/`; reviewer kiểm mỗi kiểm tra có ca vi phạm.

**GCI-CI-05 (BẮT BUỘC) — Quét bảo mật và ngưỡng chặn.**

| Loại quét | Công cụ (chốt) | Khi chạy | Ngưỡng chặn |
|---|---|---|---|
| Bí mật | **gitleaks** CLI (`MIT`): binary phát hành chính thức theo phiên bản ghim, kiểm SHA-256 với `checksums.txt`; `.gitleaks.toml` mở rộng bộ luật mặc định. **Cấm** `gitleaks/gitleaks-action` v2 (EULA thương mại, trái ADR-0007) | Mọi PR (commit của PR); hằng ngày toàn lịch sử | Bất kỳ phát hiện |
| Lỗ hổng phụ thuộc | NuGetAudit + `dotnet list package --vulnerable`; `npm audit` | Mọi PR; hằng ngày | Mọi mức từ `low` (NTLV-CAM-03); OSV-Scanner bổ sung ở `GD6-QUET-01` |
| SAST | **CodeQL** (`github/codeql-action`) C# và TypeScript, `security-extended`. **Cấm** Semgrep (`LGPL-2.1`, bộ luật không phải nguồn mở). Chỉ bật khi `CH-17` = A hoặc B; nếu C: không có `codeql.yml`, SAST là analyzer .NET (`TreatWarningsAsErrors`, Meziantou, Roslynator, BannedApiAnalyzers) và ESLint | Mọi PR khi bật | Mọi cảnh báo `error`, `warning` của truy vấn bảo mật; bỏ qua chỉ bằng "Dismiss" có lý do do chủ dự án thực hiện, ghi nhật ký quyết định |
| Cấu hình container | **Trivy** (`Apache-2.0`) chế độ `config` | Mọi PR | Mức `MEDIUM` trở lên |
| Image | **Trivy** chế độ `image`, CSDL lỗ hổng tải mới mỗi lần; image runtime chiseled (GD2-TK-01) | Mọi PR (từ `GD2-TK-01`), trước phát hành, hằng ngày trên image phát hành mới nhất | (1) Mọi lỗ hổng **có bản vá** ở mọi mức; (2) **chưa có bản vá** mức `HIGH`, `CRITICAL`; `LOW`/`MEDIUM` chưa vá chỉ ghi báo cáo artifact. Chấp nhận (2) chỉ bằng dòng `.trivyignore` có mã CVE + dòng sổ ngoại lệ (`00` mục 11) do chủ dự án duyệt |
| DAST | **OWASP ZAP** (`Apache-2.0`): baseline BFF + API scan theo `/openapi/v1.json`, phiên đăng nhập tài khoản thử | Trước mỗi phát hành; `GD6-QUET-01` | Mọi `WARN`, `FAIL` theo `.zap/rules.tsv`; luật hạ xuống `IGNORE` phải có dòng sổ ngoại lệ |
| SBOM | CycloneDX (dotnet tool, `@cyclonedx/cyclonedx-npm`, `Apache-2.0`) | Mỗi phát hành | Không (đính kèm) |

Action/công cụ cụ thể chốt ở ADR "Bộ công cụ quét bảo mật" (`tien-do.md` mục 1.3.4): ghim SHA, giấy phép nhóm 1 NTLV-CAM-12; ADR không được nới ngưỡng.
*Kiểm chứng:* các job ở GCI-CI-02 đỏ khi vượt ngưỡng; reviewer `GD6-QUET-01` đối chiếu ngưỡng trong workflow với bảng.

**GCI-CI-06 (BẮT BUỘC) — `security-scheduled.yml`.** Chạy hằng ngày 01:00 giờ Việt Nam (`cron: '0 18 * * *'` UTC) trên `main`, và `workflow_dispatch`:
- `nuget-audit`, `npm-audit`; `trivy-image` (image phát hành mới nhất trên GHCR); `gitleaks-history` (toàn lịch sử); `repo-settings` (GCI-BV-01, GCI-BV-03).
- `test-repeat` (chỉ chủ nhật, điều kiện theo ngày trong bước script, không dùng `if:` cấp job): toàn bộ test backend và frontend **3 lần liên tiếp**, mỗi lần seed thứ tự khác (KTH-ON-02); lần nào đỏ thì job đỏ.
- `e2e-browsers` (chỉ chủ nhật): Playwright Firefox và WebKit (PR chỉ Chromium, KTH-E2E-03).

Job theo lịch đỏ: agent quản lý tạo gói sửa trong **1 ngày làm việc**, ưu tiên trước mọi gói mới (NTLV-VP-03); lỗ hổng `HIGH`/`CRITICAL` hoặc bí mật lộ báo chủ dự án ngay.
*Kiểm chứng:* agent quản lý kiểm tab Actions mỗi ngày làm việc, ghi lần đỏ vào `tien-do.md`; actionlint kiểm cú pháp cron.

## 7. Bí mật

**GCI-BM-01 (BẮT BUỘC) — Không bí mật trong repo.** Cấm commit: mật khẩu, khóa API, token, chuỗi kết nối có mật khẩu, khóa riêng (`*.pem`, `*.key`, `*.pfx`, `*.p12`), `.env` (trừ `.env.example` chỉ tên biến, giá trị giữ chỗ rỗng), `appsettings.*.json` có bí mật thật, khóa Data Protection, chứng thư ký token (NTLV-CAM-13). Dev: Aspire hoặc `dotnet user-secrets`; CI: GitHub Actions secrets/environments; triển khai: tệp secret/biến môi trường (DT-TK-04). `.gitignore` gốc chặn `.env`, `*.pfx`, `*.p12`, `*.key`, `*.pem`, `secrets.json`, `appsettings.*.local.json`.
*Kiểm chứng:* GCI-BM-02; GCI-HOOK-02; reviewer chạy lệnh "CAM-10" của NTLV-RV-04.

**GCI-BM-02 (BẮT BUỘC) — Quét nhiều lớp.** (1) Hook `pre-commit` gitleaks trên nội dung stage (GCI-HOOK-02); (2) job `gitleaks` mọi PR (`gitleaks git --log-opts="<base SHA>..<head SHA>"`); (3) quét toàn lịch sử hằng ngày (GCI-CI-06); (4) push protection khi bật được (GCI-BV-03). Dương tính giả chỉ bỏ qua bằng fingerprint trong `.gitleaksignore`, mỗi dòng kèm chú thích lý do và mã `NTLV-NL-<số>` do agent quản lý duyệt; cấm `allowlist` theo đường dẫn rộng (cả thư mục) trong `.gitleaks.toml`.
*Kiểm chứng:* job `gitleaks`; nghiệm thu `GD2-CI-01` có PR thử chứa chuỗi dạng khóa AWS giả làm job đỏ.

**GCI-BM-03 (BẮT BUỘC) — Khi bí mật lộ.** Bí mật đã vào lịch sử git remote (kể cả nhánh chưa merge) là **đã lộ**: (1) thu hồi/xoay vòng ngay tại hệ thống phát hành; (2) báo chủ dự án, ghi nhật ký quyết định; (3) cấm viết lại lịch sử (NTLV-CAM-13); (4) sau khi (1) xong, thêm fingerprint vào `.gitleaksignore` kèm chú thích "đã thu hồi ngày <ngày>".
*Kiểm chứng:* nhật ký quyết định có mục mỗi lần lộ, ghi thời điểm phát hiện và thu hồi.

**GCI-BM-04 (BẮT BUỘC) — Secret trong CI.** Secret khai báo ở mức environment (`staging`, `release`) khi chỉ job đó cần; job dùng secret khai báo `environment:`; environment `release` yêu cầu chủ dự án duyệt (Required reviewers). Cấm in secret ra log; cấm truyền secret qua tham số dòng lệnh (dùng biến môi trường hoặc stdin). Workflow PR không nhận secret nào ngoài `GITHUB_TOKEN` chỉ đọc. Ưu tiên OIDC (`id-token: write`) thay secret dài hạn khi đích hỗ trợ; GHCR và GitHub Packages dùng `GITHUB_TOKEN` với `packages: write`, cấm token cá nhân.
*Kiểm chứng:* job `actions-pin` kiểm `secrets.` chỉ xuất hiện trong job có `environment:` hoặc trong `release.yml`/`security-scheduled.yml`; chủ dự án kiểm cấu hình Environments.

## 8. Hook git cục bộ

**GCI-HOOK-01 (BẮT BUỘC) — Cài đặt.** `package.json` ở **gốc repo** (`"private": true`, chỉ `devDependencies`: `husky`, `lint-staged`, `@commitlint/cli`, `@commitlint/config-conventional`; commit `package-lock.json`), script `prepare` chạy `husky`. `.husky/`:
- `pre-commit`: `npx lint-staged`, rồi gitleaks trên nội dung stage (GCI-HOOK-02).
- `commit-msg`: `npx --no -- commitlint --edit "$1"`.
- `pre-push`: `dotnet build src/backend/BaseAuth.slnx -c Release` khi có thay đổi dưới `src/backend/` so với nhánh đích; `npm run lint` + `npm test` trong `src/frontend` khi có thay đổi dưới `src/frontend/`.

Hook viết bằng shell POSIX, chạy được trên Git Bash Windows và Linux. Cấm `git commit --no-verify`, `git push --no-verify`, `HUSKY=0` (NTLV-CAM-03).
*Kiểm chứng:* CI chạy lại mọi kiểm tra của hook nên bỏ qua hook không làm PR xanh; hướng dẫn dev `GD2-KHUNG-01` có bước `npm ci` ở gốc repo.

**GCI-HOOK-02 (BẮT BUỘC) — lint-staged.** Cấu hình trong `package.json` gốc (hoặc `lint-staged.config.mjs`), chỉ chạy trên tệp stage:

| Mẫu tệp | Lệnh |
|---|---|
| `src/backend/**/*.cs` | `dotnet format src/backend/BaseAuth.slnx --include <tệp>`, lint-staged `git add` lại |
| `src/frontend/**/*.{ts,html}` | `eslint --fix` (`src/frontend/eslint.config.js`); `prettier --write`; `node src/frontend/scripts/kiem-tra-tu-dien.mjs <tệp>` |
| `src/frontend/**/*.{css,json,md}`, `docs/**/*.md`, `*.{json,md,yml,yaml}` | `prettier --write` |
| `.github/workflows/*.yml` | `actionlint` khi có trong `PATH`; không có thì in cảnh báo, job `actionlint` của CI là cổng chặn |

Gitleaks chạy trên **toàn bộ nội dung stage** (`gitleaks git --pre-commit --staged --redact`; xác minh cú pháp với phiên bản ghim ở `GD2-CI-01`). Máy dev phải cài gitleaks (hướng dẫn `GD2-KHUNG-01` cho Windows và Linux); không tìm thấy thì hook thất bại kèm hướng dẫn, cấm bỏ qua lặng lẽ.
*Kiểm chứng:* reviewer `GD2-FE-01` (phạm vi 7) chạy thử commit có `.cs` sai định dạng và tệp chứa chuỗi khóa giả, đính kèm đầu ra hook.

## 9. Cập nhật phụ thuộc

**GCI-PT-01 (BẮT BUỘC) — Dùng Dependabot, cấm Renovate** (`AGPL-3.0`, ngoài nhóm 1 NTLV-CAM-12; thêm bên thứ ba). `.github/dependabot.yml` khai 6 hệ sinh thái:

| `package-ecosystem` | `directory` | Lịch | Nhóm |
|---|---|---|---|
| `nuget` | `/src/backend` | Hằng tuần, thứ hai 08:00 `Asia/Ho_Chi_Minh` | Nhóm `microsoft-aspnetcore` (`Microsoft.AspNetCore.*`, `Microsoft.Extensions.*`, `Microsoft.EntityFrameworkCore.*`, `Npgsql*`); gói khác mỗi gói một PR |
| `npm` | `/src/frontend` | Hằng tuần | Nhóm `angular` (`@angular/*`, `@angular-devkit/*`, `@schematics/angular`, `angular-eslint`); gói khác mỗi gói một PR |
| `npm` | `/` | Hằng tuần | Mỗi gói một PR |
| `github-actions` | `/` | Hằng tuần | Mỗi action một PR |
| `docker` | `/deploy` | Hằng tuần | Mỗi image một PR (digest) |
| `dotnet-sdk` | `/` (`global.json`) | Hằng tuần | Một PR |

- `ignore` chặn **major** mọi gói (`update-types: ["version-update:semver-major"]`); major cần ADR (đầy đủ hoặc rút gọn, NTLV-GP-03), do agent viết mã làm như gói việc. `Microsoft.*`, `Npgsql*`, `EFCore.NamingConventions`, `Aspire.*` chặn thêm dòng .NET không phải LTS (vd 11.x khi base ở .NET 10 LTS) bằng `ignore` theo khoảng phiên bản.
- Dependabot security updates bật mọi hệ sinh thái, kể cả major (major vẫn qua ADR NTLV-GP-03).
- `open-pull-requests-limit: 5` mỗi hệ sinh thái; `commit-message.prefix: "build"`, `include: "scope"` → `build(deps): …`; mô tả tiếng Anh của Dependabot được chấp nhận, commitlint bỏ qua kiểm ngôn ngữ cho `dependabot[bot]`.
- **Cấm tự merge** (ADR-0007): PR Dependabot qua đủ check bắt buộc; agent review kiểm release notes và giấy phép bản mới (giấy phép có thể đổi ở bản vá — `MediatR` 13.0.0, `AutoMapper` 15.0.0, `MassTransit` 9.0.0, `FluentAssertions` 8.0.0, `primeng` 22.0.0); chủ dự án approve và merge.

*Kiểm chứng:* job `actionlint` kiểm cú pháp `dependabot.yml` bằng script đối chiếu đủ 6 khối; không bật auto-merge (GCI-BV-03); reviewer ghi kết quả kiểm giấy phép vào nhận xét review.

**GCI-PT-02 (BẮT BUỘC) — Ghim phiên bản và tệp khóa.**
- NuGet: Central Package Management (`Directory.Packages.props`), `RestorePackagesWithLockFile=true`, commit `packages.lock.json`, CI `--locked-mode`; cấm `Version` trong `.csproj` và `VersionOverride` (NTLV-CAM-12, KTB-AT-25); phiên bản chính xác, cấm khoảng (`[1.0,)`) và ký tự đại diện (`1.*`).
- npm: phiên bản chính xác (cấm `^`, `~`) qua `.npmrc` `save-exact=true`; commit `package-lock.json`; CI `npm ci`.
- .NET SDK ghim trong `global.json` (`"version": "10.0.401"`, `"rollForward": "latestPatch"`). Node ghim trong `.nvmrc` (dòng 24) và `engines` của `package.json`.

*Kiểm chứng:* job `dependency-allowlist` kiểm `package.json` không có phiên bản bắt đầu `^`/`~`/`*`/`>` và `Directory.Packages.props` không có khoảng; `--locked-mode`/`npm ci` thất bại khi tệp khóa lệch.

## 10. Tổng hợp kiểm chứng

Mỗi luật có dòng *Kiểm chứng* riêng; job và tệp cấu hình dựng ở `GD2-CI-01` (workflow, ruleset, hook CI), `GD2-KHUNG-01` (`.gitignore`, analyzer, `Directory.Packages.props`, `global.json`, `.nvmrc`, `.npmrc`), `GD2-FE-01` phạm vi 7 (`.husky/`, `commitlint.config.mjs`), `GD2-TK-01` (`image-scan`), `GD5-CI-01` (`e2e`, `test-repeat`, `e2e-browsers`), `GD6-QUET-01` (ZAP, OSV-Scanner), `GD7-GOI-01` (`release.yml`); chủ dự án áp dụng ruleset và cài đặt repo.

## 11. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Rút gọn: bỏ văn xuôi lý do và phương án loại (thuộc ADR), giữ nguyên luật, mã, ngưỡng, tiêu chí kiểm chứng | Chờ chủ dự án duyệt |
| 1.2 | 2026-12-01 | Scope commit `building-blocks` → `foundation`; sửa đường dẫn CODEOWNERS (`/src/backend/Foundation/`, `/src/backend/Modules/DinhDanh/`, `/src/backend/Modules/PhanQuyen/`, `/src/backend/Hosts/BaseAuth.Bff/`; bản trước ghi sai `/src/backend/src/…`); QD-034 | Chủ dự án (QD-034, qua agent quản lý) |
