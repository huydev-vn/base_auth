// Kiểm package.json của src/frontend (nghiệm thu GD2-FE-01; CI job dependency-allowlist dựng ở GD2-CI-01):
//  1. Không có thư viện cấm: PrimeNG và họ liên quan (ADR-0014), zone.js, SSR, localize, trạng thái cấm,
//     OIDC phía trình duyệt, thư viện ngày cấm (KTF-IMP-03).
//  2. Phiên bản ghim chính xác, không dùng ^, ~, khoảng, latest (TV-QT-03).
//  3. @angular/material, @angular/cdk, @angular/material-date-fns-adapter cùng phiên bản @angular/core
//     (khai báo trong package.json và bản đã cài trong node_modules nếu có).
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

// Tham số tùy chọn: thư mục chứa package.json cần kiểm (dùng cho kiểm thử script bằng thư mục tạm).
const thuMucGoc = process.argv[2]
  ? resolve(process.argv[2])
  : resolve(dirname(fileURLToPath(import.meta.url)), '..');
const goiTin = JSON.parse(readFileSync(join(thuMucGoc, 'package.json'), 'utf8'));
const phuThuoc = {
  ...goiTin.dependencies,
  ...goiTin.devDependencies,
  ...goiTin.optionalDependencies,
  ...goiTin.peerDependencies,
};

const MAU_CAM = [
  /^primeng$/,
  /^@primeuix\//,
  /^@primeng\//,
  /^tailwindcss-primeui$/,
  /^zone\.js$/,
  /^@angular\/ssr$/,
  /^@angular\/platform-server$/,
  /^@angular\/localize$/,
  /^@ngrx\/(store|effects|entity|component-store)$/,
  /^@ngxs\//,
  /^@tanstack\//,
  /^@datorama\/akita$/,
  /^@ngneat\/elf$/,
  /^angular-oauth2-oidc$/,
  /^angular-auth-oidc-client$/,
  /^oidc-client-ts$/,
  /^@ngx-translate\//,
  /^moment$/,
  /^dayjs$/,
  /^luxon$/,
  /^jquery$/,
];
const PHIEN_BAN_CHINH_XAC = /^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$/;
const CUNG_PHIEN_BAN = ['@angular/material', '@angular/cdk', '@angular/material-date-fns-adapter'];

const loi = [];

for (const ten of Object.keys(phuThuoc)) {
  if (MAU_CAM.some((mau) => mau.test(ten))) {
    loi.push(`package.json chứa thư viện bị cấm: ${ten} (ADR-0014, KTF-IMP-03).`);
  }
}

for (const [ten, phienBan] of Object.entries(phuThuoc)) {
  if (!PHIEN_BAN_CHINH_XAC.test(phienBan)) {
    loi.push(
      `${ten} khai báo "${phienBan}": phải ghim phiên bản chính xác, không ^, ~, khoảng (TV-QT-03).`,
    );
  }
}

function phienBanDaCai(ten) {
  const tep = join(thuMucGoc, 'node_modules', ...ten.split('/'), 'package.json');
  return existsSync(tep) ? JSON.parse(readFileSync(tep, 'utf8')).version : undefined;
}

const khaiBaoCore = phuThuoc['@angular/core'];
const daCaiCore = phienBanDaCai('@angular/core');
if (!khaiBaoCore) {
  loi.push('package.json thiếu @angular/core.');
}
for (const ten of CUNG_PHIEN_BAN) {
  if (phuThuoc[ten] !== khaiBaoCore) {
    loi.push(
      `${ten} khai báo "${phuThuoc[ten]}" khác @angular/core "${khaiBaoCore}" (phải trùng phiên bản).`,
    );
  }
  const daCai = phienBanDaCai(ten);
  if (daCai !== undefined && daCaiCore !== undefined && daCai !== daCaiCore) {
    loi.push(`${ten} đã cài ${daCai} khác @angular/core đã cài ${daCaiCore}.`);
  }
}

if (loi.length > 0) {
  console.error(loi.join('\n'));
  process.exit(1);
}
console.log('kiem-tra-phu-thuoc: đạt.');
