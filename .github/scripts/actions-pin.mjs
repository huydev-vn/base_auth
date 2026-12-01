// Kiểm GCI-CI-01 và GCI-BM-04 trên .github/workflows/*.yml. Chỉ dùng thư viện chuẩn Node.
import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

const MAU_USES = /^[^@\s]+@[0-9a-f]{40}$/;
const WORKFLOW_DUOC_DUNG_SECRET = new Set(['release.yml', 'security-scheduled.yml']);

/** Tách thân `run:` (một dòng hoặc khối nhiều dòng) của workflow thành danh sách {dong, noiDung}. */
export function layDongRun(dongDs) {
  const ketQua = [];
  for (let i = 0; i < dongDs.length; i++) {
    const m = /^(\s*)(?:-\s+)?run:\s*(.*)$/.exec(dongDs[i]);
    if (!m) continue;
    const thut = m[1].length;
    const phanDau = m[2].trim();
    if (/^[|>][-+]?$/.test(phanDau)) {
      for (let j = i + 1; j < dongDs.length; j++) {
        const dong = dongDs[j];
        if (dong.trim() === '') continue;
        const thutDong = /^(\s*)/.exec(dong)[1].length;
        if (thutDong <= thut) break;
        ketQua.push({ dong: j + 1, noiDung: dong });
      }
    } else if (phanDau !== '') {
      ketQua.push({ dong: i + 1, noiDung: phanDau });
    }
  }
  return ketQua;
}

/** Tách các job (khóa cấp 2 dưới `jobs:`) thành {ten, dongDau, dongCuoi}. */
function layJob(dongDs) {
  const chiSoJobs = dongDs.findIndex((d) => /^jobs:\s*$/.test(d));
  if (chiSoJobs < 0) return [];
  const jobDs = [];
  for (let i = chiSoJobs + 1; i < dongDs.length; i++) {
    const m = /^ {2}([A-Za-z0-9_-]+):\s*$/.exec(dongDs[i]);
    if (m) jobDs.push({ ten: m[1], dongDau: i });
    else if (/^\S/.test(dongDs[i]) && !/^#/.test(dongDs[i])) break;
  }
  return jobDs.map((job, k) => ({
    ...job,
    dongCuoi: k + 1 < jobDs.length ? jobDs[k + 1].dongDau : dongDs.length,
  }));
}

export function kiemWorkflow(tenTep, noiDung) {
  const loi = [];
  const dongDs = noiDung.split('\n');
  const them = (dong, thongDiep) => loi.push(`${tenTep}:${dong}: ${thongDiep}`);

  if (!dongDs.some((d) => /^permissions:/.test(d))) {
    them(1, 'thiếu `permissions:` ở cấp workflow (GCI-CI-01.2)');
  }
  dongDs.forEach((dong, i) => {
    const so = i + 1;
    if (/^\s*#/.test(dong)) return;
    const uses = /^\s*(?:-\s+)?uses:\s*(\S+)/.exec(dong);
    if (uses && !uses[1].startsWith('./') && !MAU_USES.test(uses[1])) {
      them(so, `\`uses: ${uses[1]}\` chưa ghim SHA 40 ký tự (GCI-CI-01.1)`);
    }
    if (uses && !uses[1].startsWith('./') && !/#\s*v?\d/.test(dong)) {
      them(so, '`uses:` thiếu chú thích phiên bản sau dấu # (GCI-CI-01.1)');
    }
    if (/^\s*pull_request_target\s*:/.test(dong) || /^\s*workflow_run\s*:/.test(dong)) {
      them(so, 'cấm sự kiện pull_request_target/workflow_run (GCI-CI-01.3)');
    }
    if (/continue-on-error:\s*true/.test(dong)) them(so, 'cấm continue-on-error: true (GCI-CI-01.5)');
    if (/ubuntu-latest/.test(dong)) them(so, 'cấm ubuntu-latest, dùng ubuntu-24.04 (GCI-CI-01.1)');
    if (/^\s*paths(-ignore)?\s*:/.test(dong)) them(so, 'cấm lọc đường dẫn paths/paths-ignore (GCI-CI-01.4)');
    if (/^\s*if:\s*false\b/.test(dong)) them(so, 'cấm if: false bỏ qua kiểm tra (GCI-CI-01.4)');
  });
  for (const { dong, noiDung: nd } of layDongRun(dongDs)) {
    if (/\$\{\{\s*github\.(event\.|head_ref)/.test(nd)) {
      them(dong, 'nội suy giá trị người dùng kiểm soát vào run:, truyền qua env: (GCI-CI-01.6)');
    }
    if (/\|\|\s*true\b|;\s*exit\s+0\b|^\s*set\s+\+e\b/.test(nd)) {
      them(dong, 'cấm nới lỏng bằng `|| true`, `; exit 0`, `set +e` (GCI-CI-01.5)');
    }
  }
  // persist-credentials cho mọi bước checkout
  dongDs.forEach((dong, i) => {
    if (!/^\s*(?:-\s+)?uses:\s*actions\/checkout@/.test(dong)) return;
    const thut = /^(\s*)/.exec(dong)[1].length;
    let co = false;
    for (let j = i + 1; j < dongDs.length; j++) {
      const t = /^(\s*)/.exec(dongDs[j])[1].length;
      if (dongDs[j].trim() !== '' && t < thut) break;
      if (/^\s*-\s/.test(dongDs[j]) && t <= thut) break;
      if (/persist-credentials:\s*false/.test(dongDs[j])) co = true;
    }
    if (!co) them(i + 1, 'actions/checkout thiếu `persist-credentials: false` (GCI-CI-01.7)');
  });
  // timeout-minutes mỗi job; secrets chỉ trong job có environment (hoặc workflow được phép)
  const congKhai = WORKFLOW_DUOC_DUNG_SECRET.has(tenTep);
  for (const job of layJob(dongDs)) {
    const thanJob = dongDs.slice(job.dongDau, job.dongCuoi);
    const dongTimeout = thanJob.find((d) => /^ {4}timeout-minutes:/.test(d));
    if (!dongTimeout) {
      them(job.dongDau + 1, `job \`${job.ten}\` thiếu timeout-minutes (GCI-CI-01.7)`);
    } else {
      const phut = Number(/timeout-minutes:\s*(\d+)/.exec(dongTimeout)?.[1]);
      const tran = job.ten === 'e2e' ? 45 : 30;
      if (!(phut <= tran)) {
        them(job.dongDau + 1, `job \`${job.ten}\` timeout-minutes vượt trần ${tran} phút (GCI-CI-01.7)`);
      }
    }
    const coEnvironment = thanJob.some((d) => /^ {4}environment:/.test(d));
    thanJob.forEach((d, k) => {
      const m = /\bsecrets\.([A-Za-z0-9_]+)/.exec(d);
      if (m && m[1] !== 'GITHUB_TOKEN' && !coEnvironment && !congKhai) {
        them(job.dongDau + k + 1, `secrets.${m[1]} chỉ dùng trong job có environment (GCI-BM-04)`);
      }
    });
  }
  return loi;
}

export function kiemThuMuc(thuMuc) {
  return readdirSync(thuMuc)
    .filter((t) => t.endsWith('.yml') || t.endsWith('.yaml'))
    .flatMap((t) => kiemWorkflow(t, readFileSync(join(thuMuc, t), 'utf8')));
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const loi = kiemThuMuc(process.argv[2] ?? '.github/workflows');
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    console.error(`actions-pin: ${loi.length} vi phạm`);
    process.exit(1);
  }
  console.log('actions-pin: 0 vi phạm');
}
