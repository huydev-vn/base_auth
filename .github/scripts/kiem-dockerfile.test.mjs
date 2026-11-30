import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { kiemDockerfile } from './kiem-dockerfile.mjs';

const H = `sha256:${'b'.repeat(64)}`;
const TOT = `FROM mcr.microsoft.com/dotnet/sdk:10.0.404@${H} AS build
RUN echo
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra@${H} AS runtime
USER 1654:1654
ENTRYPOINT ["dotnet", "x.dll"]`;

test('Dockerfile đúng quy ước không vi phạm', () => {
  assert.deepEqual(kiemDockerfile(TOT, 'd'), []);
});

test('bắt runtime không -extra', () => {
  const sai = TOT.replace('noble-chiseled-extra', 'noble-chiseled');
  assert.ok(kiemDockerfile(sai, 'd').some((l) => /giai đoạn runtime/.test(l)));
});

test('bắt FROM thiếu digest', () => {
  const sai = TOT.replace(`sdk:10.0.404@${H}`, 'sdk:10.0.404');
  assert.ok(kiemDockerfile(sai, 'd').some((l) => /sdk:10\.0\.404.*chưa ghim digest/.test(l)));
});

test('bắt HEALTHCHECK và user root', () => {
  const sai = `${TOT}\nHEALTHCHECK CMD true`.replace('USER 1654:1654', 'USER root');
  const loi = kiemDockerfile(sai, 'd');
  assert.ok(loi.some((l) => /HEALTHCHECK/.test(l)));
  assert.ok(loi.some((l) => /USER không root/.test(l)));
});

test('hai Dockerfile thật của repo không vi phạm', () => {
  for (const t of ['api', 'bff']) {
    assert.deepEqual(kiemDockerfile(readFileSync(new URL(`../../deploy/${t}.dockerfile`, import.meta.url), 'utf8'), t), []);
  }
});
