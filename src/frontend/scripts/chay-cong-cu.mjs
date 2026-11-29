// Chạy công cụ cài ở src/frontend (eslint, prettier) với thư mục làm việc là src/frontend, nhận đường dẫn tệp tuyệt đối
// hoặc tương đối với thư mục gốc repo (lint-staged ở gốc repo gọi script này; GCI-HOOK-02).
// Cách dùng: node src/frontend/scripts/chay-cong-cu.mjs <công cụ> [tùy chọn...] -- <tệp...>
import { spawnSync } from 'node:child_process';
import { dirname, relative, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const thuMucFrontend = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const [congCu, ...conLai] = process.argv.slice(2);
const viTriNgan = conLai.indexOf('--');
const tuyChon = viTriNgan === -1 ? conLai : conLai.slice(0, viTriNgan);
const tepDs = viTriNgan === -1 ? [] : conLai.slice(viTriNgan + 1);

if (!congCu || tepDs.length === 0) {
  console.error('Dùng: node chay-cong-cu.mjs <công cụ> [tùy chọn...] -- <tệp...>');
  process.exit(2);
}

const tepTuongDoi = tepDs.map((tep) =>
  relative(thuMucFrontend, resolve(tep)).split('\\').join('/'),
);
const ketQua = spawnSync(
  process.platform === 'win32' ? 'npx.cmd' : 'npx',
  ['--no-install', congCu, ...tuyChon, ...tepTuongDoi],
  { cwd: thuMucFrontend, stdio: 'inherit', shell: process.platform === 'win32' },
);
process.exit(ketQua.status ?? 1);
