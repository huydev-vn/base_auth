// Job `deploy-config` (GD2-TK-01; KTB-BFF-04 KC): kiểm Dockerfile của api, bff.
//  - giai đoạn runtime dùng đúng aspnet:10.0-noble-chiseled-extra ghim @sha256 (ICU, tzdata cho Asia/Ho_Chi_Minh, vi);
//  - mọi FROM ghim digest (TV-QT-02, ADR-0007 QĐ 9);
//  - không HEALTHCHECK (image chiseled không có công cụ thăm dò); có USER không phải root.
// Dùng: node kiem-dockerfile.mjs <dockerfile> [<dockerfile> ...]
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const MAU_RUNTIME = /^FROM mcr\.microsoft\.com\/dotnet\/aspnet:10\.0-noble-chiseled-extra@sha256:[0-9a-f]{64}( AS .+)?$/;
const MAU_FROM_CO_DIGEST = /^FROM (--platform=\S+ )?\S+@sha256:[0-9a-f]{64}( AS \S+)?$/;

export function kiemDockerfile(noiDung, nguon) {
  const loi = [];
  const dong = noiDung.split(/\r?\n/).map((d) => d.trim());
  const cacFrom = dong.filter((d) => /^FROM\s/i.test(d));
  if (cacFrom.length === 0) {
    loi.push(`${nguon}: không có dòng FROM`);
    return loi;
  }
  for (const f of cacFrom) {
    if (!MAU_FROM_CO_DIGEST.test(f)) loi.push(`${nguon}: "${f}" chưa ghim digest dạng <image>:<tag>@sha256:<64 hex> (TV-QT-02)`);
  }
  const cuoi = cacFrom[cacFrom.length - 1];
  if (!MAU_RUNTIME.test(cuoi)) loi.push(`${nguon}: giai đoạn runtime "${cuoi}" không khớp aspnet:10.0-noble-chiseled-extra@sha256 (KTB-BFF-04)`);
  if (dong.some((d) => /^HEALTHCHECK\b/i.test(d))) loi.push(`${nguon}: có HEALTHCHECK (KTB-BFF-04 cấm; giám sát từ ngoài container)`);
  const user = [...dong].reverse().find((d) => /^USER\s/i.test(d));
  if (!user || /^USER\s+(root|0)(:|\s|$)/i.test(user)) loi.push(`${nguon}: thiếu USER không root ở cuối (KTB-BFF-04)`);
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const tep = process.argv.slice(2);
  if (tep.length === 0) {
    console.error('Dùng: node kiem-dockerfile.mjs <dockerfile> [...]');
    process.exit(2);
  }
  const loi = tep.flatMap((t) => kiemDockerfile(readFileSync(t, 'utf8'), t));
  console.log(`kiem-dockerfile: ${tep.length} tệp, ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
