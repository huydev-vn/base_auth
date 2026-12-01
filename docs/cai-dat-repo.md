# Cài đặt repo và hook git

Nguồn: `rules/git-ci.md` (GCI-BV-01, GCI-BV-03, GCI-HOOK-01, GCI-HOOK-02, GCI-CI-02, GCI-CI-06), `SECURITY.md`. Phần 1 và 2 do **chủ dự án** thực hiện vì agent không có quyền quản trị repo (NTLV-RV-09). Job `repo-settings` của `.github/workflows/security-scheduled.yml` kiểm các thiết lập này mỗi ngày.

## 1. Áp dụng ruleset (GCI-BV-01)

Ba ruleset ở `.github/rulesets/`: `tat-ca-nhanh.json`, `nhanh-main.json`, `tag-phat-hanh.json`. Áp dụng: **Settings → Rules → Rulesets → New ruleset → Import a ruleset**, chọn từng tệp. Hoặc bằng API (token quản trị, `<id>` ở lần cập nhật sau):

```
gh api -X POST repos/huydev-vn/base_auth/rulesets --input .github/rulesets/nhanh-main.json
```

Điểm cần đối chiếu sau khi nhập `nhanh-main`:

- Bypass list rỗng (kể cả chủ dự án); chỉ cho Squash; 1 approve, Dismiss stale approvals, Require review from Code Owners, Require approval of most recent reviewable push, Require conversation resolution; Require linear history; Block force pushes; Restrict deletions.
- 19 check bắt buộc, tên trùng tên job (`build-test`, `architecture-test`, `format`, `nuget-audit`, `license-nuget`, `build`, `lint`, `test`, `npm-audit`, `license-npm`, `actionlint`, `actions-pin`, `gitleaks`, `commitlint`, `branch-name`, `pr-template`, `dependency-allowlist`, `deploy-config`, `breaking-check`), bật "Require branches to be up to date before merging".
- `tag-phat-hanh` chỉ cho vai trò Admin tạo tag `v*`; không ai sửa hoặc xóa tag.

Check thêm vào ruleset cùng ngày gói tương ứng "Xong" (GCI-CI-02): `image-scan` (`GD2-TK-01`), `e2e` (`GD5-CI-01`), `analyze` của `codeql.yml` (khi `CH-17` = A hoặc B), `api-client-sync` (khi dựng ở gói có OpenAPI; `breaking-check` đã dựng và đã nằm trong 19 check bắt buộc). Sửa đồng thời `.github/rulesets/nhanh-main.json` và hằng `CHECK_BAT_BUOC` trong `.github/scripts/repo-settings.mjs` (test `repo-settings.test.mjs` bắt hai nơi lệch nhau).

## 2. Cài đặt repo (GCI-BV-03)

| Nơi | Thiết lập |
|---|---|
| Settings → General → Pull Requests | Chỉ bật "Allow squash merging" (mặc định: tiêu đề PR + mô tả commit); tắt merge commit, rebase merge, auto-merge; bật "Automatically delete head branches" |
| Settings → Actions → General → Workflow permissions | "Read repository contents permissions"; tắt "Allow GitHub Actions to create and approve pull requests" |
| Settings → Actions → General → Actions permissions | Cho phép action của GitHub, Marketplace verified creators và danh sách `owner/repo@*` khớp `docs/adr/thu-vien-duoc-duyet.json`; bật "Require actions to be pinned to a full-length commit SHA" nếu có (CHƯA XÁC MINH với tài khoản `huydev-vn`; không có thì job `actions-pin` cưỡng chế) |
| Settings → Actions → General → Fork pull request workflows | "Require approval for all outside collaborators" |
| Settings → Code security | Bật Dependabot alerts, Dependabot security updates, **Private vulnerability reporting** (bắt buộc, `SECURITY.md`); Secret scanning và Push protection khi gói GitHub cho phép (phụ thuộc `CH-17`) |
| Settings → Environments | Tạo `staging` và `release` (Required reviewers cho `release`) khi `GD7-GOI-01` cần |

Chụp Settings → General, Actions, Code security đính kèm báo cáo `GD2-CI-01` (GCI-BV-03).

## 3. Token cho job `repo-settings`

Job đọc cấu hình quản trị của repo nên cần secret `REPO_SETTINGS_TOKEN`: fine-grained personal access token của chủ dự án, chỉ repo `huydev-vn/base_auth`, quyền chỉ đọc: **Administration: Read** và **Metadata: Read**. Thêm tại Settings → Secrets and variables → Actions → New repository secret. Thiếu secret thì job đỏ có chủ đích (thất bại đóng, BM-CHUNG-03). Job chỉ chạy theo lịch hằng ngày và `workflow_dispatch`, không chạy trên PR nên không làm lộ token cho mã của PR.

## 4. Máy dev: hook git (GCI-HOOK-01, GCI-HOOK-02)

Hook (`.husky/`) chạy commitlint, lint-staged, gitleaks và kiểm tra trước khi push. Cài một lần sau khi clone, từ gốc repo:

```
npm ci
```

Script `prepare` của `package.json` gốc chạy `husky`, đặt `core.hooksPath` thành `.husky/_`. Kiểm: `git config core.hooksPath` in ra `.husky/_`. Lỗi `core.hooksPath` rỗng nghĩa là chưa chạy `npm ci` hoặc `npm run prepare`.

Máy dev **bắt buộc** cài `gitleaks` 8.30.1 (hook `pre-commit` thất bại nếu không thấy, cấm bỏ qua lặng lẽ):

- Windows: tải `gitleaks_8.30.1_windows_x64.zip` từ trang phát hành `https://github.com/gitleaks/gitleaks/releases/tag/v8.30.1`, kiểm SHA-256 với `gitleaks_8.30.1_checksums.txt` cùng trang, giải nén `gitleaks.exe` vào thư mục có trong `PATH`.
- Linux: tương tự với `gitleaks_8.30.1_linux_x64.tar.gz`; kiểm `sha256sum -c`.

Kiểm bằng `gitleaks version` (in `8.30.1`). Cấm `git commit --no-verify`, `git push --no-verify`, `HUSKY=0` (NTLV-CAM-03); CI chạy lại mọi kiểm tra của hook nên bỏ qua hook không làm PR xanh.

## 5. Kiểm workflow cục bộ

```
docker run --rm -v "$PWD:/repo" -w /repo rhysd/actionlint@sha256:b1934ee5f1c509618f2508e6eb47ee0d3520686341fec936f3b79331f9315667
node .github/scripts/actions-pin.mjs .github/workflows
node --test ".github/scripts/*.test.mjs"
```

Với Git Bash trên Windows thêm `MSYS_NO_PATHCONV=1` trước lệnh `docker run`. Nâng phiên bản actionlint, gitleaks hoặc Trivy: cập nhật đồng thời workflow, `.github/scripts/` (nếu có), bản ghi `cong-cu-ci` trong `docs/adr/thu-vien-duoc-duyet.json` và tài liệu này.
