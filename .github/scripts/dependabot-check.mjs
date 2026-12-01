// Kiểm GCI-PT-01: .github/dependabot.yml khai đủ 7 khối, phủ mọi manifest, chặn major, tiền tố commit `build`.
// Phân tích theo dòng (không thêm gói YAML, GCI-CI-04).
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const YEU_CAU = [
  { eco: 'nuget', dir: '/src/backend' },
  { eco: 'nuget', dir: '/' },
  { eco: 'npm', dir: '/src/frontend' },
  { eco: 'npm', dir: '/' },
  { eco: 'github-actions', dir: '/' },
  { eco: 'docker', dir: '/deploy' },
  { eco: 'dotnet-sdk', dir: '/' },
];

const tachKhoi = (noiDung) => noiDung.split(/^ {2}- package-ecosystem:/m).slice(1);
const khoiCo = (khoi, eco, dir) =>
  khoi.find((x) => x.trim().startsWith(`"${eco}"`) && new RegExp(`directory:\\s*"${dir}"`).test(x));

export function kiemDependabot(noiDung) {
  const loi = [];
  if (!/^version:\s*2\s*$/m.test(noiDung)) loi.push('thiếu `version: 2`');
  const khoi = tachKhoi(noiDung);
  for (const yc of YEU_CAU) {
    const k = khoiCo(khoi, yc.eco, yc.dir);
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

// Mỗi manifest được git theo dõi phải nằm trong directory của một khối cùng hệ sinh thái (không chỉ đếm số khối).
export function kiemPhamVi(noiDung, dsTep) {
  const loi = [];
  const khoi = tachKhoi(noiDung);
  for (const t of dsTep) {
    const ten = t.slice(t.lastIndexOf('/') + 1);
    let eco = null;
    let dir = t.includes('/') ? `/${t.slice(0, t.lastIndexOf('/'))}` : '/';
    if (ten === 'Directory.Packages.props' || ten === 'dotnet-tools.json') eco = 'nuget';
    else if (ten === 'package.json') eco = 'npm';
    else if (ten === 'global.json') eco = 'dotnet-sdk';
    else if (/^\.github\/workflows\/[^/]+\.ya?ml$/.test(t)) {
      eco = 'github-actions';
      dir = '/';
    } else if (/^deploy\/(?:[^/]+\.dockerfile|Dockerfile[^/]*|compose[^/]*\.ya?ml)$/.test(t)) eco = 'docker';
    if (eco && !khoiCo(khoi, eco, dir)) loi.push(`manifest ${t} không được khối ${eco} "${dir}" bao phủ`);
  }
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const noiDung = readFileSync(process.argv[2] ?? '.github/dependabot.yml', 'utf8');
  const dsTep = execFileSync('git', ['ls-files'], { encoding: 'utf8' }).split('\n').filter(Boolean);
  const loi = [...kiemDependabot(noiDung), ...kiemPhamVi(noiDung, dsTep)];
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
  console.log('dependabot-check: đủ 7 khối và phủ mọi manifest theo GCI-PT-01');
}
