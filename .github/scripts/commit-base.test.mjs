import assert from 'node:assert/strict';
import { test } from 'node:test';
import { dinhDangHopLe, nenDungDuoc } from './commit-base.mjs';

const SHA = 'a'.repeat(40);

test('SHA toàn số 0 (push tạo nhánh/tag) không dùng được', () => {
  assert.equal(dinhDangHopLe('0'.repeat(40)), false);
  assert.equal(nenDungDuoc('0'.repeat(40), () => true), false);
});

test('SHA rỗng hoặc sai định dạng không dùng được', () => {
  assert.equal(nenDungDuoc('', () => true), false);
  assert.equal(nenDungDuoc('abc', () => true), false);
  assert.equal(nenDungDuoc(undefined, () => true), false);
});

test('SHA không còn trong kho (force push) không dùng được', () => {
  assert.equal(nenDungDuoc(SHA, () => false), false);
});

test('SHA hợp lệ và còn trong kho thì dùng được', () => {
  assert.equal(nenDungDuoc(SHA, () => true), true);
});
