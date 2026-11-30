// Job `dependency-allowlist` (GCI-CI-02, NTLV-CAM-12, GCI-PT-02): mọi phụ thuộc trực tiếp phải có bản ghi trong
// docs/adr/thu-vien-duoc-duyet.json, không thuộc danh sách cấm (thu-vien.md mục 4), phiên bản ghim chính xác.
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

/** Danh sách cấm (thu-vien.md mục 4); thắng họ gói và bản ghi (TV-QT-07). Mỗi mục: [loại, kiểu khớp, mẫu]. */
export const DANH_SACH_CAM = [
  ...['MediatR', 'AutoMapper', 'MassTransit', 'FluentAssertions', 'DotNetCore.CAP', 'QuestPDF', 'SonarAnalyzer.CSharp', 'Minio', 'Microsoft.EntityFrameworkCore.InMemory', 'Microsoft.EntityFrameworkCore.Sqlite'].map((t) => ['goi-nuget', 'chinh-xac', t]),
  ...['Duende.', 'Hangfire', 'Wolverine'].map((t) => ['goi-nuget', 'tien-to', t]),
  ...['primeng', 'tailwindcss-primeui', '@datorama/akita', '@ngneat/elf', 'zone.js', '@angular/ssr', '@angular/platform-server', '@angular/localize', 'moment', 'dayjs', 'luxon', 'angular-oauth2-oidc', 'angular-auth-oidc-client', 'oidc-client-ts', '@ngrx/store', '@ngrx/effects', '@ngrx/entity'].map((t) => ['goi-npm', 'chinh-xac', t]),
  ...['@primeuix/', '@primeng/', '@ngxs/', '@ngx-translate/'].map((t) => ['goi-npm', 'tien-to', t]),
  ['goi-npm', 'mau', /^@tanstack\/.*query/],
  ['github-action', 'chinh-xac', 'gitleaks/gitleaks-action'],
  ['github-action', 'tien-to', 'renovatebot/'],
  ['github-action', 'tien-to', 'semgrep/'],
  ['image', 'mau', /(^|\/)(minio|keycloak|redis)(\/|:|@|$)|duende|(^|\/)redis\/redis/i],
];

const MAU_PHIEN_BAN_NPM = /^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$/;
const MAU_ANH_CUA_MINH = /^ghcr\.io\/[a-z0-9-]+\/[a-z0-9]+-(api|bff)(:|@|$)/;

export function biCam(loai, ten) {
  return DANH_SACH_CAM.some(([l, kieu, mau]) => {
    if (l !== loai) return false;
    if (kieu === 'chinh-xac') return ten === mau;
    if (kieu === 'tien-to') return ten.startsWith(mau);
    return mau.test(ten);
  });
}

/** Tìm bản ghi duyệt cho (loại, tên): tên chính xác, hoặc họ gói (tiền tố ≥ 2 đoạn, kết thúc bằng '.'). */
export function timBanGhi(banGhiDs, loai, ten) {
  return banGhiDs.find(
    (b) => b.loai === loai && (b.ten === ten || (loai === 'goi-nuget' && b.ten.endsWith('.') && !['Microsoft.', 'System.'].includes(b.ten) && ten.startsWith(b.ten))),
  );
}

export function kiemTen(banGhiDs, loaiBanGhi, loaiCam, ten, nguon) {
  if (biCam(loaiCam, ten)) return [`${nguon}: ${ten} thuộc danh sách cấm (thu-vien.md mục 4)`];
  if (!timBanGhi(banGhiDs, loaiBanGhi, ten)) return [`${nguon}: ${ten} chưa có bản ghi trong thu-vien-duoc-duyet.json (NTLV-CAM-12)`];
  return [];
}

export function kiemPackagesProps(noiDung, banGhiDs, nguon = 'Directory.Packages.props') {
  const loi = [];
  for (const m of noiDung.matchAll(/<(PackageVersion|GlobalPackageReference)\s+([^>]*?)\/?>/g)) {
    const ten = /Include="([^"]+)"/.exec(m[2])?.[1];
    const phienBan = /Version="([^"]+)"/.exec(m[2])?.[1];
    if (!ten) continue;
    loi.push(...kiemTen(banGhiDs, 'goi-nuget', 'goi-nuget', ten, nguon));
    if (!phienBan) loi.push(`${nguon}: ${ten} thiếu Version`);
    else if (/[[\](),*]/.test(phienBan)) loi.push(`${nguon}: ${ten} phiên bản "${phienBan}" là khoảng hoặc ký tự đại diện (GCI-PT-02)`);
  }
  return loi;
}

export function kiemCsproj(noiDung, banGhiDs, nguon) {
  const loi = [];
  for (const m of noiDung.matchAll(/<PackageReference\s+([^>]*?)\/?>/g)) {
    const ten = /(?:Include|Update)="([^"]+)"/.exec(m[1])?.[1];
    if (!ten) continue;
    if (/\bVersionOverride=/.test(m[1])) loi.push(`${nguon}: ${ten} dùng VersionOverride (NTLV-CAM-12)`);
    if (/\bVersion=/.test(m[1])) loi.push(`${nguon}: ${ten} khai Version trong .csproj, phải dùng Central Package Management`);
    loi.push(...kiemTen(banGhiDs, 'goi-nuget', 'goi-nuget', ten, nguon));
  }
  return loi;
}

export function kiemPackageJson(packageJson, banGhiDs, nguon) {
  const loi = [];
  for (const nhom of ['dependencies', 'devDependencies', 'optionalDependencies', 'peerDependencies']) {
    for (const [ten, phienBan] of Object.entries(packageJson[nhom] ?? {})) {
      loi.push(...kiemTen(banGhiDs, 'goi-npm', 'goi-npm', ten, nguon));
      if (!MAU_PHIEN_BAN_NPM.test(phienBan)) loi.push(`${nguon}: ${ten} phiên bản "${phienBan}" không ghim chính xác (GCI-PT-02)`);
    }
  }
  return loi;
}

export function kiemDotnetTools(json, banGhiDs, nguon = '.config/dotnet-tools.json') {
  const loi = [];
  for (const [ten, t] of Object.entries(json.tools ?? {})) {
    loi.push(...kiemTen(banGhiDs, 'dotnet-tool', 'goi-nuget', t.packageId ?? ten, nguon));
    if (!/^\d+\.\d+\.\d+/.test(t.version ?? '')) loi.push(`${nguon}: ${ten} phiên bản không ghim chính xác`);
  }
  return loi;
}

export function kiemWorkflow(noiDung, banGhiDs, nguon) {
  const loi = [];
  for (const m of noiDung.matchAll(/^\s*(?:-\s+)?uses:\s*([^\s@]+)@/gm)) {
    if (m[1].startsWith('./')) continue;
    loi.push(...kiemTen(banGhiDs, 'github-action', 'github-action', m[1], nguon));
  }
  return loi;
}

/** Image cơ sở (`FROM`) và dịch vụ (`image:`): tên không tag phải có bản ghi; ảnh của base (api/bff) được miễn. */
export function kiemAnh(noiDung, banGhiDs, nguon) {
  const loi = [];
  const giaiDoan = new Set([...noiDung.matchAll(/^s*FROMs+.*s+ASs+(S+)/gim)].map((m) => m[1]));
  const anh = [
    ...[...noiDung.matchAll(/^\s*FROM\s+(?:--platform=\S+\s+)?(\S+)/gim)].map((m) => ({ ref: m[1], loai: 'image-co-so' })),
    ...[...noiDung.matchAll(/^\s*image:\s*["']?([^\s"'#]+)/gm)].map((m) => ({ ref: m[1], loai: 'dich-vu-container' })),
  ];
  for (const { ref, loai } of anh) {
    if (ref === 'scratch' || giaiDoan.has(ref)) continue; // tên giai đoạn build đa tầng
    if (MAU_ANH_CUA_MINH.test(ref)) continue;
    const ten = ref.replace(/@sha256:[0-9a-f]+$/, '').replace(/:[^/:]+$/, '');
    if (biCam('image', ten)) {
      loi.push(`${nguon}: image ${ten} thuộc danh sách cấm`);
      continue;
    }
    if (!banGhiDs.some((b) => (b.loai === 'image-co-so' || b.loai === 'dich-vu-container') && b.ten === ten)) {
      loi.push(`${nguon}: image ${ten} chưa có bản ghi (NTLV-CAM-12)`);
    }
    if (loai === 'image-co-so' && !/@sha256:[0-9a-f]{64}/.test(ref)) loi.push(`${nguon}: image cơ sở ${ref} chưa ghim digest (TV-QT-02)`);
  }
  return loi;
}

function duyetTep(thuMuc, dieuKien, ketQua = []) {
  if (!existsSync(thuMuc)) return ketQua;
  for (const ten of readdirSync(thuMuc)) {
    if (['node_modules', 'bin', 'obj', '.git', 'dist', '.angular'].includes(ten)) continue;
    const dd = join(thuMuc, ten);
    if (statSync(dd).isDirectory()) duyetTep(dd, dieuKien, ketQua);
    else if (dieuKien(ten)) ketQua.push(dd.replaceAll('\\', '/'));
  }
  return ketQua;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const banGhiDs = JSON.parse(readFileSync('docs/adr/thu-vien-duoc-duyet.json', 'utf8'));
  const doc = (tep) => readFileSync(tep, 'utf8');
  const loi = [];
  loi.push(...kiemPackagesProps(doc('src/backend/Directory.Packages.props'), banGhiDs));
  for (const tep of duyetTep('src/backend', (t) => t.endsWith('.csproj'))) loi.push(...kiemCsproj(doc(tep), banGhiDs, tep));
  for (const tep of ['package.json', 'src/frontend/package.json']) loi.push(...kiemPackageJson(JSON.parse(doc(tep)), banGhiDs, tep));
  if (existsSync('.config/dotnet-tools.json')) loi.push(...kiemDotnetTools(JSON.parse(doc('.config/dotnet-tools.json')), banGhiDs));
  for (const tep of duyetTep('.github/workflows', (t) => t.endsWith('.yml'))) loi.push(...kiemWorkflow(doc(tep), banGhiDs, tep));
  const tepAnh = duyetTep('deploy', (t) => /^Dockerfile|\.ya?ml$/.test(t)).concat(duyetTep('src', (t) => /^Dockerfile/.test(t)));
  for (const tep of tepAnh) loi.push(...kiemAnh(doc(tep), banGhiDs, tep));
  console.log(`dependency-allowlist: ${banGhiDs.length} bản ghi, ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
