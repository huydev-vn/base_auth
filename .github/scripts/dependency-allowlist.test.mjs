import assert from 'node:assert/strict';
import { test } from 'node:test';
import { biCam, kiemAnh, kiemCsproj, kiemDotnetTools, kiemPackageJson, kiemPackagesProps, kiemWorkflow } from './dependency-allowlist.mjs';

const DS = [
  { loai: 'goi-nuget', ten: 'Shouldly' },
  { loai: 'goi-nuget', ten: 'Microsoft.Extensions.' },
  { loai: 'goi-nuget', ten: 'Microsoft.EntityFrameworkCore.' },
  { loai: 'goi-npm', ten: 'rxjs' },
  { loai: 'dotnet-tool', ten: 'dotnet-ef' },
  { loai: 'github-action', ten: 'actions/checkout' },
  { loai: 'image-co-so', ten: 'mcr.microsoft.com/dotnet/aspnet' },
  { loai: 'dich-vu-container', ten: 'postgres' },
];
const SHA = 'a'.repeat(64);

test('Directory.Packages.props: gói có bản ghi và ghim chính xác thì đạt', () => {
  assert.deepEqual(kiemPackagesProps('<PackageVersion Include="Shouldly" Version="4.3.0" />', DS), []);
});

test('bắt gói chưa có bản ghi, khoảng phiên bản, thiếu Version', () => {
  assert.ok(kiemPackagesProps('<PackageVersion Include="Newtonsoft.Json" Version="13.0.3" />', DS).some((l) => /chưa có bản ghi/.test(l)));
  assert.ok(kiemPackagesProps('<PackageVersion Include="Shouldly" Version="[4.0,)" />', DS).some((l) => /khoảng/.test(l)));
  assert.ok(kiemPackagesProps('<PackageVersion Include="Shouldly" Version="4.*" />', DS).some((l) => /khoảng/.test(l)));
  assert.ok(kiemPackagesProps('<PackageVersion Include="Shouldly" />', DS).some((l) => /thiếu Version/.test(l)));
});

test('danh sách cấm thắng họ gói và bản ghi', () => {
  assert.ok(kiemPackagesProps('<PackageVersion Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.0" />', DS).some((l) => /cấm/.test(l)));
  assert.ok(kiemPackagesProps('<PackageVersion Include="MediatR" Version="12.5.0" />', DS).some((l) => /cấm/.test(l)));
  assert.ok(kiemPackagesProps('<PackageVersion Include="Hangfire.Core" Version="1.8.0" />', DS).some((l) => /cấm/.test(l)));
});

test('họ gói một đoạn không phủ gói lạ', () => {
  assert.ok(kiemPackagesProps('<PackageVersion Include="Microsoft.Foo" Version="1.0.0" />', DS).length > 0);
  assert.deepEqual(kiemPackagesProps('<PackageVersion Include="Microsoft.Extensions.Caching.Hybrid" Version="10.1.0" />', DS), []);
});

test('.csproj: bắt Version và VersionOverride', () => {
  assert.deepEqual(kiemCsproj('<PackageReference Include="Shouldly" />', DS, 'a.csproj'), []);
  assert.ok(kiemCsproj('<PackageReference Include="Shouldly" Version="4.3.0" />', DS, 'a.csproj').some((l) => /Central Package/.test(l)));
  assert.ok(kiemCsproj('<PackageReference Include="Shouldly" VersionOverride="4.0.0" />', DS, 'a.csproj').some((l) => /VersionOverride/.test(l)));
});

test('package.json: bắt ^ ~ và gói cấm hoặc chưa duyệt', () => {
  assert.deepEqual(kiemPackageJson({ dependencies: { rxjs: '7.8.2' } }, DS, 'p'), []);
  assert.ok(kiemPackageJson({ dependencies: { rxjs: '^7.8.2' } }, DS, 'p').some((l) => /ghim chính xác/.test(l)));
  assert.ok(kiemPackageJson({ devDependencies: { 'zone.js': '0.15.0' } }, DS, 'p').some((l) => /cấm/.test(l)));
  assert.ok(kiemPackageJson({ dependencies: { lodash: '4.17.21' } }, DS, 'p').some((l) => /chưa có bản ghi/.test(l)));
  assert.ok(kiemPackageJson({ dependencies: { '@tanstack/angular-query-experimental': '5.0.0' } }, DS, 'p').some((l) => /cấm/.test(l)));
});

test('dotnet-tools.json: bắt công cụ chưa duyệt', () => {
  assert.deepEqual(kiemDotnetTools({ tools: { 'dotnet-ef': { version: '10.0.0' } } }, DS), []);
  assert.ok(kiemDotnetTools({ tools: { csharpier: { version: '1.0.0' } } }, DS).length > 0);
});

test('workflow: bắt action chưa duyệt và gitleaks-action', () => {
  assert.deepEqual(kiemWorkflow('      - uses: actions/checkout@abc # v1', DS, 'w'), []);
  assert.ok(kiemWorkflow('      - uses: foo/bar@abc # v1', DS, 'w').some((l) => /chưa có bản ghi/.test(l)));
  assert.ok(kiemWorkflow('      - uses: gitleaks/gitleaks-action@abc # v2', DS, 'w').some((l) => /cấm/.test(l)));
});

test('image: bắt image cấm, chưa duyệt, chưa ghim digest; miễn image của base', () => {
  assert.deepEqual(kiemAnh(`FROM mcr.microsoft.com/dotnet/aspnet:10.0@sha256:${SHA}`, DS, 'D'), []);
  assert.ok(kiemAnh('FROM mcr.microsoft.com/dotnet/aspnet:10.0', DS, 'D').some((l) => /chưa ghim digest/.test(l)));
  assert.ok(kiemAnh('FROM ubuntu:24.04', DS, 'D').some((l) => /chưa có bản ghi/.test(l)));
  assert.ok(kiemAnh('    image: minio/minio:latest', DS, 'c').some((l) => /cấm/.test(l)));
  assert.ok(kiemAnh('    image: redis:7', DS, 'c').some((l) => /cấm/.test(l)));
  assert.deepEqual(kiemAnh(`    image: postgres:18@sha256:${SHA}`, DS, 'c'), []);
  assert.ok(kiemAnh('    image: postgres:18', DS, 'c').some((l) => /dịch vụ postgres:18 chưa ghim digest/.test(l)));
  assert.deepEqual(kiemAnh('    image: ghcr.io/huydev-vn/baseauth-api:1.2.0', DS, 'c'), []);
});

test('biCam nhận diện đúng loại', () => {
  assert.equal(biCam('goi-npm', 'primeng'), true);
  assert.equal(biCam('goi-npm', 'rxjs'), false);
  assert.equal(biCam('github-action', 'actions/checkout'), false);
});
