// Kiểm GCI-PT-01: .github/dependabot.yml khai đủ 6 khối, chặn major, tiền tố commit `build`.
// Phân tích theo dòng (không thêm gói YAML, GCI-CI-04).
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const YEU_CAU = [
  { eco: 'nuget', dir: '/src/backend' },
  { eco: 'npm', dir: '/src/frontend' },
  { eco: 'npm', dir: '/' },
  { eco: 'github-actions', dir: '/' },
  { eco: 'docker', dir: '/deploy' },
  { eco: 'dotnet-sdk', dir: '/' },
];

export function kiemDependabot(noiDung) {
  const loi = [];
  if (!/^version:\s*2\s*$/m.test(noiDung)) loi.push('thiếu `version: 2`');
  const khoi = noiDung.split(/^ {2}- package-ecosystem:/m).slice(1);
  for (const yc of YEU_CAU) {
    const k = khoi.find((x) => x.trim().startsWith(`"${yc.eco}"`) && new RegExp(`directory:\\s*"${yc.dir}"`).test(x));
    if (!k) {
      loi.push(`thiếu khối ${yc.eco} ${yc.dir}`);
      continue;
    }
    const ten = `${yc.eco} ${yc.dir}`;
    if (!/version-update:semver-major/.test(k)) loi.push(`${ten}: thiếu ignore major`);
    if (!/open-pull-requests-limit:\s*5\b/.test(k)) loi.push(`${ten}: open-pull-requests-limit phải là 5`);
    if (!/prefix:\s*"build"/.test(k)) loi.push(`${ten}: commit-message.prefix phải là "build"`);
    if (!/interval:\s*"weekly"/.test(k)) loi.push(`${ten}: lịch phải weekly`);
  }
  if (khoi.length !== YEU_CAU.length) loi.push(`cần đúng ${YEU_CAU.length} khối, thấy ${khoi.length}`);
  if (/auto-?merge/i.test(noiDung)) loi.push('cấm tự merge (ADR-0007, GCI-BV-03)');
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const loi = kiemDependabot(readFileSync(process.argv[2] ?? '.github/dependabot.yml', 'utf8'));
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
  console.log('dependabot-check: đủ 6 khối theo GCI-PT-01');
}
