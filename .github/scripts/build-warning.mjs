// Kiểm 0 cảnh báo trong log `ng build` (CL-05, GCI-CI-02). Builder `application` (esbuild) in cảnh báo (kể cả budget)
// dạng `▲ [WARNING] <nội dung>`; chỉ khớp đầu dòng đúng dạng này, không khớp chữ "warning:" nằm trong văn bản khác.
// Dùng: node build-warning.mjs <tệp log>
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const MAU_CANH_BAO = /^\s*(?:▲\s*)?\[WARNING\]/;

export function timCanhBao(noiDung) {
  return noiDung
    .replace(/\u001b\[[0-9;]*m/g, '')
    .split(/\r?\n/)
    .filter((dong) => MAU_CANH_BAO.test(dong));
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const tep = process.argv[2];
  if (!tep) {
    console.error('Dùng: node build-warning.mjs <tệp log>');
    process.exit(2);
  }
  const canhBao = timCanhBao(readFileSync(tep, 'utf8'));
  console.log(`build-warning: ${canhBao.length} cảnh báo`);
  if (canhBao.length > 0) {
    console.error(canhBao.join('\n'));
    process.exit(1);
  }
}
