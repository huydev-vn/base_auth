// Job `repo-settings` (GCI-BV-01, GCI-BV-03, GCI-CI-06): so cài đặt thật của repo trên GitHub với tệp trong
// .github/rulesets/ và với cột BB của GCI-CI-02. Cần token chỉ đọc quản trị (REPO_SETTINGS_TOKEN).
// Dùng: node repo-settings.mjs <owner/repo>   (đọc token từ biến môi trường GH_TOKEN)
import { readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

export const CAI_DAT_MONG_DOI = {
  allow_squash_merge: true,
  allow_merge_commit: false,
  allow_rebase_merge: false,
  allow_auto_merge: false,
  delete_branch_on_merge: true,
};

/** So một trường của ruleset thật với tệp: bỏ trường do GitHub tự sinh. */
export function chuanHoaRuleset(r) {
  const { id, source, source_type, node_id, created_at, updated_at, _links, current_user_can_bypass, ...con } = r;
  return JSON.parse(JSON.stringify(con));
}

export function soRuleset(tep, that) {
  const a = JSON.stringify(sapXep(chuanHoaRuleset(tep)));
  const b = JSON.stringify(sapXep(chuanHoaRuleset(that)));
  return a === b ? [] : [`ruleset "${tep.name}" khác tệp .github/rulesets/ (GCI-BV-01)`];
}

function sapXep(v) {
  if (Array.isArray(v)) return v.map(sapXep);
  if (v && typeof v === 'object') return Object.fromEntries(Object.keys(v).sort().map((k) => [k, sapXep(v[k])]));
  return v;
}

export function soCaiDatRepo(repo, quyenWorkflow, baoCaoLoHong) {
  const loi = [];
  for (const [khoa, giaTri] of Object.entries(CAI_DAT_MONG_DOI)) {
    if (repo[khoa] !== giaTri) loi.push(`repo.${khoa} = ${JSON.stringify(repo[khoa])}, cần ${giaTri} (GCI-BV-03)`);
  }
  if (quyenWorkflow.default_workflow_permissions !== 'read') loi.push('Workflow permissions phải là "read" (GCI-BV-03)');
  if (quyenWorkflow.can_approve_pull_request_reviews !== false) loi.push('Phải tắt "Allow GitHub Actions to create and approve pull requests" (GCI-BV-03)');
  if (baoCaoLoHong.enabled !== true) loi.push('Private vulnerability reporting chưa bật (SECURITY.md, GCI-BV-03)');
  return loi;
}

/** Cột BB của GCI-CI-02 (check bắt buộc trên PR). `e2e`, `image-scan`, `codeql` thêm sau khi gói tương ứng "Xong" (GCI-CI-02). */
export const CHECK_BAT_BUOC = [
  'build-test',
  'architecture-test',
  'format',
  'nuget-audit',
  'license-nuget',
  'breaking-check',
  'build',
  'lint',
  'test',
  'npm-audit',
  'license-npm',
  'actionlint',
  'actions-pin',
  'gitleaks',
  'commitlint',
  'branch-name',
  'pr-template',
  'dependency-allowlist',
  'deploy-config',
];

export function soCheckBatBuoc(rulesetMain, congViecBatBuoc = CHECK_BAT_BUOC) {
  const quyTac = (rulesetMain.rules ?? []).find((q) => q.type === 'required_status_checks');
  const trongRuleset = (quyTac?.parameters?.required_status_checks ?? []).map((c) => c.context).sort();
  const mongDoi = [...congViecBatBuoc].sort();
  const loi = [];
  for (const c of mongDoi) if (!trongRuleset.includes(c)) loi.push(`ruleset nhanh-main thiếu check bắt buộc "${c}" (GCI-CI-02)`);
  for (const c of trongRuleset) if (!mongDoi.includes(c)) loi.push(`ruleset nhanh-main có check "${c}" không thuộc cột BB (GCI-CI-02)`);
  return loi;
}

async function goi(duongDan, token) {
  const phanHoi = await fetch(`https://api.github.com${duongDan}`, {
    headers: { Authorization: `Bearer ${token}`, Accept: 'application/vnd.github+json', 'X-GitHub-Api-Version': '2022-11-28' },
  });
  if (!phanHoi.ok) throw new Error(`GET ${duongDan} trả ${phanHoi.status}`);
  return phanHoi.json();
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [chu, ten] = (process.argv[2] ?? '').split('/');
  const token = process.env.GH_TOKEN;
  if (!chu || !ten || !token) {
    console.error('Dùng: GH_TOKEN=<token chỉ đọc quản trị> node repo-settings.mjs <owner/repo>');
    process.exit(2);
  }
  const gocRuleset = '.github/rulesets';
  const tepRuleset = readdirSync(gocRuleset)
    .filter((t) => t.endsWith('.json'))
    .map((t) => JSON.parse(readFileSync(join(gocRuleset, t), 'utf8')));
  const danhSach = await goi(`/repos/${chu}/${ten}/rulesets?includes_parents=false`, token);
  const loi = [];
  for (const tep of tepRuleset) {
    const tom = danhSach.find((r) => r.name === tep.name);
    if (!tom) {
      loi.push(`ruleset "${tep.name}" chưa được áp dụng lên repo`);
      continue;
    }
    loi.push(...soRuleset(tep, await goi(`/repos/${chu}/${ten}/rulesets/${tom.id}`, token)));
  }
  const repo = await goi(`/repos/${chu}/${ten}`, token);
  const quyenWorkflow = await goi(`/repos/${chu}/${ten}/actions/permissions/workflow`, token);
  const baoCao = await goi(`/repos/${chu}/${ten}/private-vulnerability-reporting`, token);
  loi.push(...soCaiDatRepo(repo, quyenWorkflow, baoCao));
  const main = tepRuleset.find((r) => r.name === 'nhanh-main');
  if (main) loi.push(...soCheckBatBuoc(main));
  console.log(`repo-settings: ${tepRuleset.length} ruleset, ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
