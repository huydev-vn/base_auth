import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemHop, phanLoai, projectTestTrenDia, projectTestTrongSlnx } from './test-projects.mjs';

const A = 'src/backend/tests/BaseAuth.ArchitectureTests/BaseAuth.ArchitectureTests.csproj';
const B = 'src/backend/tests/BaseAuth.X.UnitTests/BaseAuth.X.UnitTests.csproj';

test('hợp đủ thì không lỗi', () => {
  assert.deepEqual(kiemHop([A, B], [A, B]), []);
});

test('bắt project test có trên đĩa nhưng thiếu trong .slnx', () => {
  assert.ok(kiemHop([A, B], [A]).some((l) => /không có trong BaseAuth\.slnx/.test(l)));
});

test('bắt .slnx tham chiếu project không tồn tại', () => {
  assert.ok(kiemHop([A], [A, B]).some((l) => /không có trên đĩa/.test(l)));
});

test('bắt thiếu project kiến trúc hoặc thiếu project chính', () => {
  assert.ok(kiemHop([B], [B]).some((l) => /ArchitectureTests/.test(l)));
  assert.ok(kiemHop([A], [A]).some((l) => /build-test/.test(l)));
});

test('phân loại tách project kiến trúc khỏi phần còn lại', () => {
  assert.deepEqual(phanLoai([A, B]), { kienTruc: [A], chinh: [B] });
});

test('repo thật: đĩa và .slnx khớp nhau', () => {
  assert.deepEqual(kiemHop(projectTestTrenDia(), projectTestTrongSlnx()), []);
});
