// Ngưỡng coverage backend (KTH-COV-01, GCI-CI-03): đọc Summary.json của ReportGenerator (báo cáo gộp từ mọi project
// test), gộp độ phủ dòng theo tầng trên TOÀN BỘ project của tầng lấy từ đĩa. Project của tầng không có trong báo cáo
// là lỗi (không được lặng lẽ bỏ khỏi phép đo). Dùng: node coverage-threshold.mjs <Summary.json> [thư mục backend]
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { basename, join } from 'node:path';
import { fileURLToPath } from 'node:url';

/** Tầng và ngưỡng dòng tối thiểu (%), theo KTH-COV-01. Thứ tự khớp: hậu tố tên project. */
export const TANG = [
  { ten: 'Domain', toiThieu: 80, khop: (t) => t.endsWith('.Domain') },
  { ten: 'Application', toiThieu: 80, khop: (t) => t.endsWith('.Application') },
  { ten: 'Infrastructure', toiThieu: 70, khop: (t) => t.endsWith('.Infrastructure') },
  { ten: 'Contracts', toiThieu: 70, khop: (t) => t.endsWith('.Contracts') },
  { ten: 'Host', toiThieu: 70, khop: (t) => /^BaseAuth\.(Api|Bff|AppHost|ServiceDefaults)$/.test(t) },
];

function timCsproj(thuMuc) {
  const kq = [];
  for (const ten of readdirSync(thuMuc)) {
    if (['bin', 'obj', 'node_modules', 'tests'].includes(ten)) continue;
    const duongDan = join(thuMuc, ten);
    if (statSync(duongDan).isDirectory()) kq.push(...timCsproj(duongDan));
    else if (ten.endsWith('.csproj')) kq.push(basename(ten, '.csproj'));
  }
  return kq;
}

/** Tên project sản phẩm (không tính project test) trong thư mục backend. */
export function projectSanPham(goc = 'src/backend') {
  return timCsproj(goc).sort();
}

export function kiemNguong(summary, dsProject) {
  const theoTen = new Map((summary.coverage?.assemblies ?? []).map((a) => [a.name, a]));
  const loi = [];
  const dong = [];
  for (const tang of TANG) {
    const duAn = dsProject.filter((t) => tang.khop(t));
    let phu = 0;
    let coThe = 0;
    for (const ten of duAn) {
      const a = theoTen.get(ten);
      if (!a) {
        loi.push(`${ten} (tầng ${tang.ten}) không có trong báo cáo coverage: không có test nào chạm tới hoặc chưa được đo`);
        continue;
      }
      phu += a.coveredlines;
      coThe += a.coverablelines;
    }
    if (duAn.length === 0) {
      dong.push(`${tang.ten}: không có project`);
      continue;
    }
    const tiLe = coThe === 0 ? 0 : (phu * 100) / coThe;
    dong.push(`${tang.ten}: ${tiLe.toFixed(2)}% (${phu}/${coThe} dòng, ${duAn.length} project), tối thiểu ${tang.toiThieu}%`);
    if (coThe === 0) loi.push(`tầng ${tang.ten}: không có dòng nào để đo`);
    else if (tiLe < tang.toiThieu) loi.push(`tầng ${tang.ten}: ${tiLe.toFixed(2)}% < ${tang.toiThieu}% (KTH-COV-01)`);
  }
  return { loi, dong };
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [tep, goc = 'src/backend'] = process.argv.slice(2);
  if (!tep) {
    console.error('Dùng: node coverage-threshold.mjs <Summary.json> [thư mục backend]');
    process.exit(2);
  }
  const kq = kiemNguong(JSON.parse(readFileSync(tep, 'utf8')), projectSanPham(goc));
  console.log(kq.dong.join('\n'));
  if (kq.loi.length > 0) {
    console.error(kq.loi.join('\n'));
    process.exit(1);
  }
  console.log('coverage-threshold: đạt mọi ngưỡng KTH-COV-01');
}
