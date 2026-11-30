import assert from 'node:assert/strict';
import { mkdtempSync, mkdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { kiemKhaiBao, timDbContext } from './ef-dbcontext.mjs';

function thuMucTam(tepCs) {
  const goc = mkdtempSync(join(tmpdir(), 'efctx-'));
  mkdirSync(join(goc, 'M'));
  for (const [ten, nd] of Object.entries(tepCs)) writeFileSync(join(goc, 'M', ten), nd);
  return goc;
}

test('tìm lớp kế thừa DbContext và IdentityDbContext', () => {
  const goc = thuMucTam({
    'A.cs': 'public sealed class DinhDanhDbContext : DbContext { }',
    'B.cs': 'public class PhanQuyenDbContext(DbContextOptions o) : IdentityDbContext<X>(o) { }',
    'C.cs': 'public class KhongLienQuan : object { }',
  });
  assert.deepEqual(timDbContext(goc), ['DinhDanhDbContext', 'PhanQuyenDbContext']);
});

test('bắt DbContext chưa khai báo', () => {
  assert.ok(kiemKhaiBao(['XDbContext'], []).some((l) => /chưa khai/.test(l)));
});

test('bắt khai báo thừa hoặc thiếu trường', () => {
  assert.ok(kiemKhaiBao([], [{ context: 'Ma', project: 'p', startupProject: 's' }]).some((l) => /không có trong mã/.test(l)));
  assert.ok(kiemKhaiBao(['Ma'], [{ context: 'Ma', project: 'p' }]).some((l) => /thiếu trường startupProject/.test(l)));
});

test('khớp hoàn toàn thì không lỗi', () => {
  assert.deepEqual(kiemKhaiBao(['Ma'], [{ context: 'Ma', project: 'p', startupProject: 's' }]), []);
});
