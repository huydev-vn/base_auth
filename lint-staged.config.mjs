// lint-staged (git-ci.md GCI-HOOK-02): chỉ chạy trên tệp đã stage, dùng công cụ cài ở src/frontend.
// chay-cong-cu.mjs đặt thư mục làm việc là src/frontend để eslint/prettier đọc đúng cấu hình ở đó.
const CHAY = 'node src/frontend/scripts/chay-cong-cu.mjs';
const trichDan = (tepDs) => tepDs.map((tep) => `"${tep}"`).join(' ');

export default {
  '.github/workflows/*.yml': (tepDs) => [`node .github/scripts/actionlint-local.mjs ${trichDan(tepDs)}`],
  'src/frontend/**/*.{ts,html}': (tepDs) => [
    `${CHAY} eslint --fix --no-warn-ignored -- ${trichDan(tepDs)}`,
    `${CHAY} prettier --write -- ${trichDan(tepDs)}`,
    `node src/frontend/scripts/kiem-tra-tu-dien.mjs ${trichDan(tepDs)}`,
  ],
  'src/frontend/**/*.{css,scss,json,md}': (tepDs) => [
    `${CHAY} prettier --write -- ${trichDan(tepDs)}`,
  ],
};
