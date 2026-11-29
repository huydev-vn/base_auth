// Chạy toàn bộ test Vitest dưới nhiều múi giờ (kiem-thu.md: múi giờ kiểm bằng `npm run test:tz`).
// Biến TZ được Node đọc trực tiếp trên Windows và Linux nên không cần cross-env.
import { spawnSync } from 'node:child_process';

const MUI_GIO = ['Asia/Ho_Chi_Minh', 'UTC', 'America/Los_Angeles'];
const lenh = process.platform === 'win32' ? 'npx.cmd' : 'npx';

for (const tz of MUI_GIO) {
  console.log(`\n=== TZ=${tz} ===`);
  const ketQua = spawnSync(lenh, ['ng', 'test', '--no-watch'], {
    stdio: 'inherit',
    shell: process.platform === 'win32',
    env: { ...process.env, TZ: tz },
  });
  if (ketQua.status !== 0) {
    console.error(`Test thất bại ở múi giờ ${tz}`);
    process.exit(ketQua.status ?? 1);
  }
}
