import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemNguong, projectSanPham } from './coverage-threshold.mjs';

const bao = (...ds) => ({ coverage: { assemblies: ds.map(([name, coveredlines, coverablelines]) => ({ name, coveredlines, coverablelines })) } });
const DU_AN = ['BaseAuth.BuildingBlocks.Domain', 'BaseAuth.BuildingBlocks.Application', 'BaseAuth.BuildingBlocks.Contracts', 'BaseAuth.Api'];

test('đạt khi mọi tầng ≥ ngưỡng', () => {
  const kq = kiemNguong(bao(['BaseAuth.BuildingBlocks.Domain', 80, 100], ['BaseAuth.BuildingBlocks.Application', 90, 100], ['BaseAuth.BuildingBlocks.Contracts', 70, 100], ['BaseAuth.Api', 71, 100]), DU_AN);
  assert.deepEqual(kq.loi, []);
});

test('bắt Domain dưới 80%', () => {
  const kq = kiemNguong(bao(['BaseAuth.BuildingBlocks.Domain', 79, 100], ['BaseAuth.BuildingBlocks.Application', 90, 100], ['BaseAuth.BuildingBlocks.Contracts', 100, 100], ['BaseAuth.Api', 100, 100]), DU_AN);
  assert.ok(kq.loi.some((l) => /Domain/.test(l) && /< 80%/.test(l)));
});

test('bắt host dưới 70%', () => {
  const kq = kiemNguong(bao(['BaseAuth.BuildingBlocks.Domain', 100, 100], ['BaseAuth.BuildingBlocks.Application', 100, 100], ['BaseAuth.BuildingBlocks.Contracts', 100, 100], ['BaseAuth.Api', 69, 100]), DU_AN);
  assert.ok(kq.loi.some((l) => /Host/.test(l)));
});

test('bắt project của tầng vắng trong báo cáo (không được lặng lẽ bỏ)', () => {
  const kq = kiemNguong(bao(['BaseAuth.BuildingBlocks.Domain', 100, 100], ['BaseAuth.BuildingBlocks.Application', 100, 100], ['BaseAuth.Api', 100, 100]), DU_AN);
  assert.ok(kq.loi.some((l) => /Contracts/.test(l) && /không có trong báo cáo/.test(l)));
});

test('gộp theo tầng trên mọi project cùng tầng', () => {
  const ds = ['A.Domain', 'B.Domain'];
  assert.deepEqual(kiemNguong(bao(['A.Domain', 100, 100], ['B.Domain', 60, 100]), ds).loi, []);
  assert.ok(kiemNguong(bao(['A.Domain', 100, 100], ['B.Domain', 50, 100]), ds).loi.some((l) => /Domain/.test(l)));
});

test('liệt kê project sản phẩm thật, không có project test', () => {
  const ds = projectSanPham('src/backend');
  assert.ok(ds.includes('BaseAuth.BuildingBlocks.Domain'));
  assert.ok(!ds.some((t) => t.endsWith('Tests')));
});
