import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemTongKet } from './test-summary.mjs';

const mau = (total, failed, skipped) =>
  `Test run summary: ${failed ? 'Failed!' : 'Passed!'} - x.dll (net10.0|x64)\n  total: ${total}\n  failed: ${failed}\n  succeeded: ${total - failed - skipped}\n  skipped: ${skipped}\n  duration: 1s\n`;

test('đạt khi có test, không lỗi, không bỏ qua', () => {
  assert.deepEqual(kiemTongKet(mau(7, 0, 0)).loi, []);
});

test('cộng dồn nhiều project', () => {
  const kq = kiemTongKet(`${mau(3, 0, 0)}\n${mau(4, 0, 0)}`);
  assert.equal(kq.total, 7);
  assert.deepEqual(kq.loi, []);
});

test('bắt test thất bại', () => {
  assert.ok(kiemTongKet(mau(5, 1, 0)).loi.some((l) => /thất bại/.test(l)));
});

test('bắt test bị bỏ qua', () => {
  assert.ok(kiemTongKet(mau(5, 0, 2)).loi.some((l) => /bỏ qua/.test(l)));
});

test('bắt không có tổng kết hoặc 0 test', () => {
  assert.ok(kiemTongKet('Build succeeded').loi.length > 0);
  assert.ok(kiemTongKet(mau(0, 0, 0)).loi.some((l) => /= 0/.test(l)));
});

test('TRX: đạt khi mọi kết quả Passed', async () => {
  const { kiemTrx } = await import('./test-summary.mjs');
  const trx = '<Results><UnitTestResult testName="a" outcome="Passed" /><UnitTestResult testName="b" outcome="Passed" /></Results>';
  assert.deepEqual(kiemTrx(trx).loi, []);
  assert.equal(kiemTrx(trx).total, 2);
});

test('TRX: bắt NotExecuted, Failed và TRX rỗng', async () => {
  const { kiemTrx } = await import('./test-summary.mjs');
  assert.ok(kiemTrx('<UnitTestResult testName="a" outcome="NotExecuted" />').loi.some((l) => /NotExecuted/.test(l)));
  assert.ok(kiemTrx('<UnitTestResult testName="a" outcome="Failed" />').loi.some((l) => /Failed/.test(l)));
  assert.ok(kiemTrx('<Results />').loi.length > 0);
});
