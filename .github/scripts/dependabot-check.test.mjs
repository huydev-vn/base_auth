import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { kiemDependabot } from './dependabot-check.mjs';

const THAT = readFileSync(new URL('../dependabot.yml', import.meta.url), 'utf8');

test('dependabot.yml thật đạt', () => {
  assert.deepEqual(kiemDependabot(THAT), []);
});

test('bắt thiếu một khối', () => {
  const thieu = THAT.replace(/ {2}- package-ecosystem: "docker"[\s\S]*?(?= {2}- package-ecosystem: "dotnet-sdk")/, '');
  assert.ok(kiemDependabot(thieu).some((l) => /thiếu khối docker/.test(l)));
});

test('bắt thiếu ignore major', () => {
  const sai = THAT.replace(/version-update:semver-major/g, 'version-update:semver-patch');
  assert.ok(kiemDependabot(sai).some((l) => /ignore major/.test(l)));
});

test('bắt sai tiền tố commit', () => {
  assert.ok(kiemDependabot(THAT.replace(/prefix: "build"/g, 'prefix: "chore"')).some((l) => /prefix/.test(l)));
});

test('bắt tự merge', () => {
  assert.ok(kiemDependabot(`${THAT}\n# auto-merge\n`).some((l) => /tự merge/.test(l)));
});
