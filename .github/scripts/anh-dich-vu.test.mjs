import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { docServiceImages, kiemAnh } from './anh-dich-vu.mjs';

const CS = `
    public const string PostgresImage = "postgres";
    public const string PostgresTag = "18.1";
    public const string ValkeyImage = "valkey/valkey";
    public const string ValkeyTag = "9.0.1";
    public const string ObjectStoreImage = "chrislusf/seaweedfs";
    public const string ObjectStoreTag = "4.55";
    public const string MailpitImage = "axllent/mailpit";
    public const string MailpitTag = "v1.28.0";
    public const string ClamAvImage = "clamav/clamav";
    public const string ClamAvTag = "1.5.5";
`;
const SACH = {
  services: {
    postgres: { image: 'postgres:18.1@sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' },
    valkey: { image: 'valkey/valkey:9.0.1@sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' },
    'kho-doi-tuong': { image: 'chrislusf/seaweedfs:4.55@sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' },
    clamav: { image: 'clamav/clamav:1.5.5@sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' },
  },
};

test('đọc cặp Image/Tag từ ServiceImages.cs', () => {
  assert.deepEqual(docServiceImages(CS).Postgres, { Image: 'postgres', Tag: '18.1' });
});

test('compose khớp AppHost không vi phạm (Mailpit không bắt buộc có trong compose)', () => {
  assert.deepEqual(kiemAnh(docServiceImages(CS), SACH, 'c'), []);
});

test('bắt tag lệch giữa compose và AppHost', () => {
  const lech = { services: { ...SACH.services, postgres: { image: 'postgres:17.2@sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' } } };
  assert.ok(kiemAnh(docServiceImages(CS), lech, 'c').some((l) => /service postgres/.test(l)));
});

test('bắt service thiếu trong compose', () => {
  const { clamav: _bo, ...conLai } = SACH.services;
  assert.ok(kiemAnh(docServiceImages(CS), { services: conLai }, 'c').some((l) => /service clamav/.test(l)));
});

test('bắt ServiceImages.cs thiếu hằng', () => {
  assert.ok(kiemAnh({}, SACH, 'c').some((l) => /thiếu PostgresImage/.test(l)));
});

test('ServiceImages.cs thật của repo đọc ra đủ bốn dịch vụ hạ tầng', () => {
  const anh = docServiceImages(readFileSync(new URL('../../src/backend/Hosts/BaseAuth.AppHost/ServiceImages.cs', import.meta.url), 'utf8'));
  for (const k of ['Postgres', 'Valkey', 'ObjectStore', 'ClamAv']) assert.ok(anh[k]?.Image && anh[k]?.Tag, k);
});

test('bắt image hạ tầng chỉ ghim tag, không digest (TV-QT-03)', () => {
  const khongDigest = { services: { ...SACH.services, valkey: { image: 'valkey/valkey:9.0.1' } } };
  assert.ok(kiemAnh(docServiceImages(CS), khongDigest, 'c').some((l) => /service valkey.*chưa ghim digest/.test(l)));
});
