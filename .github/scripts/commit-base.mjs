// SHA nền hợp lệ để quét/lint dải commit `<nền>..<đầu>` (GCI-BM-02, GCI-COMMIT-01). Sự kiện `push` tạo nhánh mới,
// force push hoặc `workflow_call` từ tag cho `github.event.before` rỗng hoặc toàn số 0 (hoặc commit không còn trong
// kho), khi đó phải dùng dải thay thế thay vì dải sai. Thoát 0 khi SHA dùng được, 1 khi không.
// Dùng: node commit-base.mjs <sha>
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

export function dinhDangHopLe(sha) {
  return typeof sha === 'string' && /^[0-9a-f]{40}$/.test(sha) && !/^0{40}$/.test(sha);
}

function tonTaiTrongKho(sha) {
  try {
    execFileSync('git', ['cat-file', '-e', `${sha}^{commit}`], { stdio: 'ignore' });
    return true;
  } catch {
    return false;
  }
}

export function nenDungDuoc(sha, tonTai = tonTaiTrongKho) {
  return dinhDangHopLe(sha) && tonTai(sha);
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  process.exit(nenDungDuoc(process.argv[2] ?? '') ? 0 : 1);
}
