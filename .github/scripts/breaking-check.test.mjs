import assert from 'node:assert/strict';
import { test } from 'node:test';
import { coCamKetPhaVo, phaVoTuOpenApi, phaVoTuPublicApi } from './breaking-check.mjs';

const diffPublic = (dong) =>
  `diff --git a/src/X/PublicAPI.Shipped.txt b/src/X/PublicAPI.Shipped.txt\n--- a/src/X/PublicAPI.Shipped.txt\n+++ b/src/X/PublicAPI.Shipped.txt\n@@ -1 +1 @@\n${dong}\n`;

test('PublicAPI: bắt dòng bị xóa, bỏ qua dòng thêm', () => {
  assert.equal(phaVoTuPublicApi(diffPublic('-BaseAuth.Foo.Bar() -> void')).length, 1);
  assert.equal(phaVoTuPublicApi(diffPublic('+BaseAuth.Foo.Baz() -> void')).length, 0);
});

test('PublicAPI: chỉ xét PublicAPI.Shipped.txt', () => {
  assert.equal(phaVoTuPublicApi('diff --git a/a.cs b/a.cs\n-x\n').length, 0);
});

const ok = (props, required = []) => ({ content: { 'application/json': { schema: { type: 'object', properties: props, required } } } });
const doc = (op) => ({ paths: { '/api/v1/a': { post: op } } });
const goc = doc({ requestBody: ok({ ten: {} }, ['ten']), responses: { 200: ok({ id: {}, ten: {} }) } });

test('OpenAPI: không đổi hoặc thêm trường tùy chọn thì không phá vỡ', () => {
  assert.deepEqual(phaVoTuOpenApi(goc, goc), []);
  const moi = doc({ requestBody: ok({ ten: {}, ghiChu: {} }, ['ten']), responses: { 200: ok({ id: {}, ten: {}, them: {} }) } });
  assert.deepEqual(phaVoTuOpenApi(goc, moi), []);
});

test('OpenAPI: bắt đường dẫn bị xóa', () => {
  assert.ok(phaVoTuOpenApi(goc, { paths: {} }).some((l) => /bị xóa/.test(l)));
});

test('OpenAPI: bắt trường request bắt buộc mới', () => {
  const moi = doc({ requestBody: ok({ ten: {}, ma: {} }, ['ten', 'ma']), responses: { 200: ok({ id: {}, ten: {} }) } });
  assert.ok(phaVoTuOpenApi(goc, moi).some((l) => /request bắt buộc mới ma/.test(l)));
});

test('OpenAPI: bắt trường response bị xóa và mã thành công đổi', () => {
  const botTruong = doc({ requestBody: ok({ ten: {} }, ['ten']), responses: { 200: ok({ id: {} }) } });
  assert.ok(phaVoTuOpenApi(goc, botTruong).some((l) => /response 200 bị xóa ten/.test(l)));
  const doiMa = doc({ requestBody: ok({ ten: {} }, ['ten']), responses: { 201: ok({ id: {}, ten: {} }) } });
  assert.ok(phaVoTuOpenApi(goc, doiMa).some((l) => /mã thành công 200/.test(l)));
});

test('OpenAPI: bắt tham số bắt buộc mới', () => {
  const cu = doc({ responses: { 200: {} } });
  const moi = doc({ parameters: [{ name: 'x', in: 'query', required: true }], responses: { 200: {} } });
  assert.ok(phaVoTuOpenApi(cu, moi).some((l) => /tham số bắt buộc mới/.test(l)));
});

test('cam kết phá vỡ: dấu ! hoặc footer; commit thường thì không', () => {
  assert.equal(coCamKetPhaVo(['feat(dinh-danh)!: doi hop dong']), true);
  assert.equal(coCamKetPhaVo(['feat(x): a\n\nBREAKING CHANGE: doi duong dan']), true);
  assert.equal(coCamKetPhaVo(['feat(x): them tinh nang', 'fix: sua loi']), false);
});
