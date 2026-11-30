import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemTenNhanh } from './branch-name.mjs';

test('nhánh hợp lệ', () => {
  for (const ten of ['gd2/ci-01', 'gd3/dinhdanh-04-p2', 'dependabot/nuget/src/backend/x-1.0.0', 'main']) {
    assert.deepEqual(kiemTenNhanh(ten), [], ten);
  }
});

test('bắt nhánh sai quy ước', () => {
  for (const ten of ['feature/abc', 'gd2/khung-building-blocks', 'GD2/CI-01', 'gd2/ci-1', 'develop', '', undefined]) {
    assert.equal(kiemTenNhanh(ten).length, 1, String(ten));
  }
});
