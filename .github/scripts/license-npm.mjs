// Job `license-npm` (GCI-CI-02, CL-07): giấy phép cả cây npm theo ADR-0007, và bundle `dist/` chỉ chứa gói thuộc tập cho phép.
// Dùng: node license-npm.mjs <thư-mục-npm> [--dist <thư-mục-dist>]
//   <thư-mục-npm> chứa package.json + package-lock.json (src/frontend hoặc gốc repo).
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { TAP_G, danhGiaGoi, thoaTap } from './license-policy.mjs';

const DUONG_DAN_JSON = process.env.LICENSE_JSON ?? 'docs/adr/thu-vien-duoc-duyet.json';

export function docBanGhi(duongDan = DUONG_DAN_JSON) {
  return JSON.parse(readFileSync(duongDan, 'utf8'));
}

function giayPhepCuaGoi(goi) {
  if (typeof goi.license === 'string') return goi.license;
  if (goi.license && typeof goi.license.type === 'string') return goi.license.type;
  return undefined;
}

/** Trả về danh sách lỗi cho một cặp package.json + package-lock.json. */
export function kiemKhoaNpm(packageJson, khoa, banGhiDs) {
  const loi = [];
  const truc = new Set([...Object.keys(packageJson.dependencies ?? {}), ...Object.keys(packageJson.devDependencies ?? {})]);
  const goiCuaKhoa = Object.entries(khoa.packages ?? {}).filter(([duongDan]) => duongDan !== '');
  for (const [duongDan, goi] of goiCuaKhoa) {
    if (goi.link) continue;
    const ten = duongDan.slice(duongDan.lastIndexOf('node_modules/') + 'node_modules/'.length);
    const phienBan = goi.version ?? '?';
    const laTrucTiep = truc.has(ten) && duongDan === `node_modules/${ten}`;
    const tang = laTrucTiep ? 'truc_tiep' : goi.dev ? 'build_test' : 'san_pham';
    const banGhi = banGhiDs.find((b) => b.loai === 'goi-npm' && b.ten === ten);
    const phanLoai = banGhiDs.find((b) => b.loai === 'phan-loai-thu-cong' && b.ten === ten && b.phienBan === phienBan);
    const l = danhGiaGoi({ ten, phienBan, giayPhep: giayPhepCuaGoi(goi), tang, banGhi, phanLoaiThuCong: phanLoai });
    if (l) loi.push(l);
  }
  for (const ten of truc) {
    if (!goiCuaKhoa.some(([duongDan]) => duongDan === `node_modules/${ten}`)) loi.push(`${ten}: có trong package.json nhưng không có trong package-lock.json`);
  }
  return loi;
}

/** Danh sách gói trong bundle từ 3rdpartylicenses.txt (Angular sinh khi build production). */
export function goiTrongBundle(noiDungGiayPhep) {
  return [...noiDungGiayPhep.matchAll(/^Package:\s*(.+?)\s*$/gm)].map((m) => m[1]);
}

/** Bundle không chứa gói có giấy phép ngoài tập G (hoặc D cho gói trực tiếp), ADR-0007 QĐ 4. */
export function kiemBundle(dsGoiBundle, khoa) {
  const loi = [];
  if (dsGoiBundle.length === 0) loi.push('3rdpartylicenses.txt không liệt kê gói nào: không kiểm được bundle');
  for (const ten of dsGoiBundle) {
    const mucs = Object.entries(khoa.packages ?? {}).filter(([dd]) => dd.endsWith(`node_modules/${ten}`));
    if (mucs.length === 0) {
      loi.push(`${ten}: có trong bundle nhưng không có trong package-lock.json`);
      continue;
    }
    for (const [, goi] of mucs) {
      const gp = giayPhepCuaGoi(goi);
      if (!gp || !thoaTap(gp, TAP_G)) loi.push(`${ten}@${goi.version}: bundle chứa mã gói giấy phép "${gp ?? 'không rõ'}" ngoài tập G (ADR-0007 QĐ 4)`);
    }
  }
  return loi;
}

function timTep(thuMuc, ten) {
  for (const muc of readdirSync(thuMuc)) {
    const dd = join(thuMuc, muc);
    if (statSync(dd).isDirectory()) {
      const kq = timTep(dd, ten);
      if (kq) return kq;
    } else if (muc === ten) return dd;
  }
  return undefined;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const thuMuc = process.argv[2];
  const iDist = process.argv.indexOf('--dist');
  if (!thuMuc) {
    console.error('Dùng: node license-npm.mjs <thư-mục-npm> [--dist <thư-mục-dist>]');
    process.exit(2);
  }
  const packageJson = JSON.parse(readFileSync(join(thuMuc, 'package.json'), 'utf8'));
  const khoa = JSON.parse(readFileSync(join(thuMuc, 'package-lock.json'), 'utf8'));
  const banGhiDs = docBanGhi();
  const loi = kiemKhoaNpm(packageJson, khoa, banGhiDs);
  if (iDist > 0) {
    const dist = process.argv[iDist + 1];
    const tep = existsSync(dist) ? timTep(dist, '3rdpartylicenses.txt') : undefined;
    if (!tep) loi.push(`không thấy 3rdpartylicenses.txt dưới ${dist} (chạy npm run build trước)`);
    else loi.push(...kiemBundle(goiTrongBundle(readFileSync(tep, 'utf8')), khoa));
  }
  const soGoi = Object.keys(khoa.packages ?? {}).length - 1;
  console.log(`license-npm: ${thuMuc}: ${soGoi} gói trong khóa, ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
