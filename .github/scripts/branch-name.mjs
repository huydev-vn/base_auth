// Kiểm GCI-NHANH-02: tên nhánh của PR. Đọc từ biến môi trường BRANCH_NAME.
import { fileURLToPath } from 'node:url';

export const MAU_NHANH = /^(gd[0-9]\/[a-z0-9]+-[0-9]{2}(-p[0-9]+)?|dependabot\/.+)$/;

export function kiemTenNhanh(ten) {
  if (ten === 'main') return [];
  return MAU_NHANH.test(ten ?? '') ? [] : [`tên nhánh "${ten}" không khớp ${MAU_NHANH} (GCI-NHANH-02)`];
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const loi = kiemTenNhanh(process.env.BRANCH_NAME);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
  console.log(`branch-name: "${process.env.BRANCH_NAME}" hợp lệ`);
}
