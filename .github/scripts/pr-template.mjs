// Kiểm GCI-PR-02: thân PR có đúng 16 mục `##` theo thứ tự, mỗi mục không trống.
// Đọc thân PR từ biến môi trường PR_BODY (không nội suy vào lệnh shell, GCI-CI-01.6).
import { fileURLToPath } from 'node:url';

export const TIEU_DE_MUC = [
  'Gói việc',
  'Trạng thái',
  'Phạm vi',
  'Lệnh đã chạy và kết quả',
  'Lệnh không chạy được',
  'Definition of Done',
  'Test đã sửa',
  'Thay đổi timeout',
  'Phụ thuộc thêm hoặc nâng',
  'Thay đổi phá vỡ',
  'Ngoại lệ sử dụng',
  'ADR liên quan',
  'Dòng ma trận tuân thủ đã cập nhật',
  'Việc chưa làm',
  'Điểm không chắc chắn và giả định',
  'Phiên làm việc',
];

/** Trả về danh sách lỗi (rỗng nếu đạt). Tiêu đề dạng `## <số>. <tên>`. */
export function kiemThanPr(than) {
  const loi = [];
  const dongDs = (than ?? '').replace(/<!--[\s\S]*?-->/g, '').split(/\r?\n/);
  const muc = [];
  dongDs.forEach((dong, i) => {
    const m = /^##\s+(\d+)\.\s+(.+?)\s*$/.exec(dong);
    if (m) muc.push({ so: Number(m[1]), ten: m[2], chiSo: i });
  });
  if (muc.length !== TIEU_DE_MUC.length) {
    loi.push(`cần đúng ${TIEU_DE_MUC.length} mục "## <số>. <tên>", thấy ${muc.length}`);
  }
  TIEU_DE_MUC.forEach((ten, k) => {
    const co = muc[k];
    if (!co || co.so !== k + 1 || co.ten !== ten) {
      loi.push(`mục ${k + 1} phải là "## ${k + 1}. ${ten}"${co ? `, thấy "## ${co.so}. ${co.ten}"` : ''}`);
      return;
    }
    const cuoi = k + 1 < muc.length ? muc[k + 1].chiSo : dongDs.length;
    const noiDung = dongDs.slice(co.chiSo + 1, cuoi).join('\n').trim();
    if (noiDung === '') loi.push(`mục ${k + 1} "${ten}" trống (ghi "Không áp dụng — <lý do>" nếu không áp dụng)`);
  });
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const sk = process.env.GITHUB_EVENT_NAME;
  const nhanhDau = process.env.PR_HEAD_REF ?? '';
  if (sk !== 'pull_request') {
    console.log(`pr-template: sự kiện ${sk} không phải pull_request, không có thân PR để kiểm`);
  } else if (nhanhDau.startsWith('dependabot/')) {
    console.log('pr-template: PR của Dependabot không dùng mẫu (GCI-PT-01), bỏ qua theo thiết kế');
  } else {
    const loi = kiemThanPr(process.env.PR_BODY);
    if (loi.length > 0) {
      console.error(loi.join('\n'));
      process.exit(1);
    }
    console.log('pr-template: đủ 16 mục, không mục nào trống');
  }
}
