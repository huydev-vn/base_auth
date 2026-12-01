import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemWorkflow } from './actions-pin.mjs';

const SHA = '3d3c42e5aac5ba805825da76410c181273ba90b1';
const SACH = `name: x
on: [pull_request]
permissions: {}
jobs:
  a:
    runs-on: ubuntu-24.04
    timeout-minutes: 5
    permissions:
      contents: read
    steps:
      - uses: actions/checkout@${SHA} # v7.0.1
        with:
          persist-credentials: false
      - run: echo ok
`;

test('workflow sạch không có vi phạm', () => {
  assert.deepEqual(kiemWorkflow('ci.yml', SACH), []);
});

const caViPham = [
  ['uses chưa ghim SHA', SACH.replace(`@${SHA} # v7.0.1`, '@v7'), /chưa ghim SHA/],
  ['thiếu chú thích phiên bản', SACH.replace(' # v7.0.1', ''), /chú thích phiên bản/],
  ['thiếu permissions cấp workflow', SACH.replace('permissions: {}\n', ''), /permissions/],
  ['pull_request_target', SACH.replace('on: [pull_request]', 'on:\n  pull_request_target:'), /pull_request_target/],
  ['ubuntu-latest', SACH.replace('ubuntu-24.04', 'ubuntu-latest'), /ubuntu-latest/],
  ['continue-on-error', SACH.replace('steps:', 'continue-on-error: true\n    steps:'), /continue-on-error/],
  ['paths', SACH.replace('on: [pull_request]', 'on:\n  push:\n    paths:\n      - a'), /paths/],
  ['nội suy github.event', SACH.replace('echo ok', 'echo ${{ github.event.pull_request.title }}'), /nội suy/],
  ['|| true', SACH.replace('echo ok', 'false || true'), /nới lỏng/],
  ['thiếu persist-credentials', SACH.replace('        with:\n          persist-credentials: false\n', ''), /persist-credentials/],
  ['timeout vượt trần', SACH.replace('timeout-minutes: 5', 'timeout-minutes: 45'), /vượt trần 30/],
  ['thiếu timeout', SACH.replace('    timeout-minutes: 5\n', ''), /timeout-minutes/],
  ['secret ngoài environment', SACH.replace('echo ok', 'echo ${{ secrets.TOKEN_X }}'), /secrets\.TOKEN_X/],
];
for (const [ten, noiDung, mau] of caViPham) {
  test(`bắt vi phạm: ${ten}`, () => {
    const loi = kiemWorkflow('ci.yml', noiDung);
    assert.ok(
      loi.some((l) => mau.test(l)),
      `không bắt được: ${loi.join('|')}`,
    );
  });
}

test('GITHUB_TOKEN được dùng ngoài environment', () => {
  assert.deepEqual(kiemWorkflow('ci.yml', SACH.replace('echo ok', 'echo ${{ secrets.GITHUB_TOKEN }}')), []);
});
