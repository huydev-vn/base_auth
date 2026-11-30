// Job `deploy-config` (GD2-TK-01; csdl.md CSDL-01 kiểm chứng; ADR-0019 QĐ 4): image hạ tầng trong compose phải cùng image và tag với
// `BaseAuth.AppHost/ServiceImages.cs` (dev Aspire) — một nguồn sự thật cho phiên bản.
// Dùng: node anh-dich-vu.mjs <ServiceImages.cs> <compose.json> [<compose.json> ...]
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

// Tiền tố hằng trong ServiceImages.cs -> service compose (DT-TK-01). Mailpit chỉ có ở dev (Aspire), không có trong compose.
const ANH_THEO_SERVICE = { Postgres: 'postgres', Valkey: 'valkey', ObjectStore: 'kho-doi-tuong', ClamAv: 'clamav' };

export function docServiceImages(noiDung) {
  const ket = {};
  for (const m of noiDung.matchAll(/public\s+const\s+string\s+(\w+)(Image|Tag)\s*=\s*"([^"]+)"\s*;/g)) {
    (ket[m[1]] ??= {})[m[2]] = m[3];
  }
  return ket;
}

export function kiemAnh(anhDev, cauHinh, nguon) {
  const loi = [];
  for (const [tienTo, service] of Object.entries(ANH_THEO_SERVICE)) {
    const dev = anhDev[tienTo];
    if (!dev?.Image || !dev?.Tag) {
      loi.push(`ServiceImages.cs thiếu ${tienTo}Image/${tienTo}Tag`);
      continue;
    }
    const mong = `${dev.Image}:${dev.Tag}`;
    const thuc = cauHinh.services?.[service]?.image ?? '';
    const [tenTag, digest] = thuc.split('@');
    if (tenTag !== mong) loi.push(`${nguon}: service ${service} dùng "${thuc}", AppHost dùng "${mong}" (cùng phiên bản dev/compose)`);
    if (!/^sha256:[0-9a-f]{64}$/.test(digest ?? '')) loi.push(`${nguon}: image service ${service} "${thuc}" chưa ghim digest dạng <tag>@sha256:<64 hex> (TV-QT-03)`);
  }
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [tepCs, ...tepJson] = process.argv.slice(2);
  if (!tepCs || tepJson.length === 0) {
    console.error('Dùng: node anh-dich-vu.mjs <ServiceImages.cs> <compose.json> [...]');
    process.exit(2);
  }
  const anhDev = docServiceImages(readFileSync(tepCs, 'utf8'));
  const loi = tepJson.flatMap((t) => kiemAnh(anhDev, JSON.parse(readFileSync(t, 'utf8')), t));
  console.log(`anh-dich-vu: ${tepJson.length} cấu hình, ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
