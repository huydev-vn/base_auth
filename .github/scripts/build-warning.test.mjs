import assert from 'node:assert/strict';
import { test } from 'node:test';
import { timCanhBao } from './build-warning.mjs';

test('bắt cảnh báo dạng esbuild của Angular (kể cả budget)', () => {
  const log = 'Initial chunk files\n▲ [WARNING] bundle initial exceeded maximum budget. Budget 500.00 kB was not met\n';
  assert.equal(timCanhBao(log).length, 1);
});

test('bắt cảnh báo có mã màu ANSI', () => {
  assert.equal(timCanhBao('\u001b[33m▲ [WARNING]\u001b[0m x').length, 1);
});

test('không dương tính giả khi chữ warning nằm trong văn bản khác', () => {
  assert.deepEqual(timCanhBao('Build at: ... Hash\nxem warning: trong tài liệu\nOutput location: dist\n'), []);
});

test('log sạch thì không có cảnh báo', () => {
  assert.deepEqual(timCanhBao('Application bundle generation complete. [2.1 seconds]\n'), []);
});
