import assert from 'node:assert/strict';
import { test } from 'node:test';
import { TIEU_DE_MUC, kiemThanPr } from './pr-template.mjs';

const dayDu = TIEU_DE_MUC.map((ten, k) => `## ${k + 1}. ${ten}\n\nnội dung ${k + 1}\n`).join('\n');

test('thân PR đủ 16 mục không lỗi', () => {
  assert.deepEqual(kiemThanPr(dayDu), []);
});

test('bắt thiếu một mục', () => {
  const thieu = dayDu.replace('## 16. Phiên làm việc\n\nnội dung 16\n', '');
  assert.ok(kiemThanPr(thieu).length > 0);
});

test('bắt mục trống', () => {
  const trong = dayDu.replace('nội dung 3\n', '');
  assert.ok(kiemThanPr(trong).some((l) => /mục 3 .* trống/.test(l)));
});

test('bắt sai thứ tự hoặc sai tên', () => {
  const sai = dayDu.replace('## 2. Trạng thái', '## 2. Tình trạng');
  assert.ok(kiemThanPr(sai).some((l) => /mục 2 phải là/.test(l)));
});

test('chú thích HTML không tính là nội dung', () => {
  const chiChuThich = dayDu.replace('nội dung 5\n', '<!-- hướng dẫn -->\n');
  assert.ok(kiemThanPr(chiChuThich).some((l) => /mục 5 .* trống/.test(l)));
});

test('thân rỗng hoặc không có', () => {
  assert.ok(kiemThanPr('').length > 0);
  assert.ok(kiemThanPr(undefined).length > 0);
});
