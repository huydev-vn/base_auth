// Kiểm thứ tự cascade layer: theme, base, material, components, utilities (ADR-0014, phạm vi 3 của GD2-FE-01).
// Cách dùng:
//   node scripts/kiem-tra-thu-tu-layer.mjs           kiểm nguồn src/styles.css (khai báo @layer đứng đầu tệp)
//   node scripts/kiem-tra-thu-tu-layer.mjs --dist    kiểm CSS đã build trong dist/base-auth-frontend/browser (sau `npm run build`)
// Thứ tự hiệu lực của layer là thứ tự xuất hiện đầu tiên của tên layer trong CSS cuối cùng, nên dist phải được
// kiểm riêng: khai báo đúng ở nguồn mà bị tệp khác nạp trước vẫn cho thứ tự sai.
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const THU_TU_LAYER = ['theme', 'base', 'material', 'components', 'utilities'];

function boChuThich(css) {
  return css.replace(/\/\*[\s\S]*?\*\//g, '');
}

/** Thứ tự hiệu lực của các layer đã biết: thứ tự xuất hiện đầu tiên (khai báo `@layer a, b;` hoặc khối `@layer a {`). */
export function thuTuHieuLuc(css) {
  const thuTu = [];
  const mau = /@layer\s+([^{};]+?)\s*[{;]/g;
  for (const khop of boChuThich(css).matchAll(mau)) {
    for (const ten of khop[1].split(',').map((phan) => phan.trim())) {
      const goc = ten.split('.')[0];
      if (THU_TU_LAYER.includes(goc) && !thuTu.includes(goc)) {
        thuTu.push(goc);
      }
    }
  }
  return thuTu;
}

/** Trả về danh sách lỗi (rỗng nếu đạt). */
export function kiemTraThuTu(css, nhan) {
  const thucTe = thuTuHieuLuc(css);
  if (thucTe.join() !== THU_TU_LAYER.join()) {
    return [
      `${nhan}: thứ tự layer hiệu lực là [${thucTe.join(', ')}], yêu cầu [${THU_TU_LAYER.join(', ')}].`,
    ];
  }
  return [];
}

/** Nguồn: câu lệnh đầu tiên của styles.css phải là khai báo thứ tự layer. */
export function kiemTraNguon(css) {
  const cauLenhDau = boChuThich(css).trim().split(';')[0].replace(/\s+/g, ' ');
  const mong = `@layer ${THU_TU_LAYER.join(', ')}`;
  return cauLenhDau === mong
    ? []
    : [`src/styles.css: câu lệnh đầu tiên phải là "${mong};" (hiện là "${cauLenhDau}").`];
}

function chayCli() {
  const thuMucGoc = resolve(dirname(fileURLToPath(import.meta.url)), '..');
  const loi = [];
  if (process.argv.includes('--dist')) {
    const thuMucDist = join(thuMucGoc, 'dist', 'base-auth-frontend', 'browser');
    const tepCss = existsSync(thuMucDist)
      ? readdirSync(thuMucDist).filter((ten) => /^styles.*\.css$/.test(ten))
      : [];
    if (tepCss.length !== 1) {
      loi.push(
        `dist/base-auth-frontend/browser phải có đúng một styles*.css (tìm thấy ${tepCss.length}); chạy npm run build trước.`,
      );
    } else {
      loi.push(
        ...kiemTraThuTu(
          readFileSync(join(thuMucDist, tepCss[0]), 'utf8'),
          `dist/base-auth-frontend/browser/${tepCss[0]}`,
        ),
      );
    }
  } else {
    loi.push(...kiemTraNguon(readFileSync(join(thuMucGoc, 'src', 'styles.css'), 'utf8')));
  }
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
  console.log('kiem-tra-thu-tu-layer: đạt.');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  chayCli();
}
