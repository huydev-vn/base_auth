// Hook pre-commit (GCI-HOOK-02): chạy actionlint khi có trong PATH; không có thì in cảnh báo.
// Job `actionlint` của CI là cổng chặn (docs/cai-dat-repo.md mục 5 có lệnh chạy bằng Docker).
import { spawnSync } from 'node:child_process';

const tep = process.argv.slice(2);
const kiemTra = spawnSync('actionlint', ['-version'], { encoding: 'utf8' });
if (kiemTra.error || kiemTra.status !== 0) {
  console.warn('CẢNH BÁO: không tìm thấy actionlint trong PATH, bỏ qua kiểm workflow cục bộ. Job actionlint của CI là cổng chặn.');
  process.exit(0);
}
const ketQua = spawnSync('actionlint', tep, { stdio: 'inherit' });
process.exit(ketQua.status ?? 1);
