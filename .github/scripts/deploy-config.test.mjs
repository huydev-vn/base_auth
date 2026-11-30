import assert from 'node:assert/strict';
import { test } from 'node:test';
import { kiemCompose } from './deploy-config.mjs';

const SACH = {
  name: 'baseauth',
  services: {
    api: { image: 'ghcr.io/huydev-vn/baseauth-api:1.2.0', environment: { ASPNETCORE_ENVIRONMENT: 'Production', Modules__ThongBao__Smtp__Host: 'x' } },
    bff: { image: 'ghcr.io/huydev-vn/baseauth-bff:sha-abcdef0' },
    postgres: { image: 'postgres:18' },
    'kho-doi-tuong': { image: 'chrislusf/seaweedfs:4.0@sha256:' + 'a'.repeat(64) },
  },
};

test('cấu hình sạch không vi phạm', () => {
  assert.deepEqual(kiemCompose(SACH, 'c'), []);
});

test('bắt tên service chứa minio/redis và không kebab', () => {
  assert.ok(kiemCompose({ ...SACH, services: { redis: { image: 'x:1' } } }, 'c').some((l) => /minio\/seaweedfs\/redis/.test(l)));
  assert.ok(kiemCompose({ ...SACH, services: { KhoDoiTuong: { image: 'x:1' } } }, 'c').some((l) => /kebab/.test(l)));
});

test('bắt image latest hoặc không tag', () => {
  assert.ok(kiemCompose({ ...SACH, services: { postgres: { image: 'postgres:latest' } } }, 'c').some((l) => /DT-TK-02/.test(l)));
  assert.ok(kiemCompose({ ...SACH, services: { postgres: { image: 'postgres' } } }, 'c').some((l) => /DT-TK-02/.test(l)));
});

test('bắt image api/bff sai regex', () => {
  assert.ok(kiemCompose({ ...SACH, services: { api: { image: 'ghcr.io/huydev-vn/baseauth-api:v1.2.0' } } }, 'c').some((l) => /không khớp DT-TK-02/.test(l)));
});

test('bắt biến môi trường tự đặt', () => {
  const cfg = { ...SACH, services: { api: { image: 'ghcr.io/huydev-vn/baseauth-api:1.2.0', environment: { BASEAUTH_DB_PASSWORD: 'x' } } } };
  assert.ok(kiemCompose(cfg, 'c').some((l) => /DT-TK-04/.test(l)));
});

test('bắt thiếu name', () => {
  assert.ok(kiemCompose({ services: SACH.services }, 'c').some((l) => /thiếu name/.test(l)));
});
