// Job `deploy-config` (GCI-CI-02): kiểm quy ước đặt tên triển khai DT-TK-01, DT-TK-02, DT-TK-04 trên kết quả
// `docker compose ... config --format json`. Dùng: node deploy-config.mjs <tệp-json> [<tệp-json> ...]
// Chạy không tham số: nếu deploy/ chưa có compose (trước GD2-TK-01) thì in rõ "chưa có thành phần" và thoát 0.
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const MAU_ANH_CUA_MINH = /^ghcr\.io\/[a-z0-9-]+\/[a-z0-9]+-(api|bff):([0-9]+\.[0-9]+\.[0-9]+|sha-[0-9a-f]{7})$/;
const MAU_BIEN = /^(Modules|BuildingBlocks|ConnectionStrings|Serilog|OpenTelemetry|RateLimiting|FeatureManagement|Kestrel)__[A-Za-z0-9_.-]+$/;
const BIEN_CHO_PHEP = new Set(['ASPNETCORE_ENVIRONMENT', 'ASPNETCORE_URLS', 'ASPNETCORE_HTTP_PORTS']);
const MAU_TEN_DICH_VU = /^[a-z][a-z0-9]*(-[a-z0-9]+)*$/;
const TEN_CAM = /minio|seaweedfs|redis/i;
const DICH_VU_CUA_MINH = new Set(['api', 'bff']);

export function kiemCompose(cauHinh, nguon) {
  const loi = [];
  for (const [ten, dichVu] of Object.entries(cauHinh.services ?? {})) {
    if (!MAU_TEN_DICH_VU.test(ten)) loi.push(`${nguon}: service "${ten}" không phải kebab Anh (DT-TK-01)`);
    if (TEN_CAM.test(ten)) loi.push(`${nguon}: tên service "${ten}" chứa minio/seaweedfs/redis (DT-TK-01)`);
    const anh = dichVu.image ?? '';
    if (/:latest$/.test(anh) || (anh !== '' && !/[:@]/.test(anh))) loi.push(`${nguon}: service ${ten} dùng image không ghim tag (${anh}) (DT-TK-02)`);
    if (DICH_VU_CUA_MINH.has(ten)) {
      if (!MAU_ANH_CUA_MINH.test(anh)) loi.push(`${nguon}: image của ${ten} "${anh}" không khớp DT-TK-02`);
      const moiTruong = dichVu.environment ?? {};
      const khoa = Array.isArray(moiTruong) ? moiTruong.map((d) => d.split('=')[0]) : Object.keys(moiTruong);
      for (const k of khoa) {
        if (!BIEN_CHO_PHEP.has(k) && !MAU_BIEN.test(k)) loi.push(`${nguon}: biến môi trường ${k} của ${ten} không khớp DT-TK-04`);
      }
    }
  }
  if (cauHinh.services && !cauHinh.name) loi.push(`${nguon}: thiếu name: (DT-TK-01)`);
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const tep = process.argv.slice(2);
  if (tep.length === 0) {
    const coCompose = existsSync('deploy') && readdirSync('deploy').some((t) => /^compose.*\.ya?ml$/.test(t));
    if (coCompose) {
      console.error('deploy-config: deploy/ có compose nhưng không truyền JSON `docker compose config`');
      process.exit(1);
    }
    console.log('deploy-config: deploy/ chưa có compose (GD2-TK-01 chưa xong): chưa có thành phần để kiểm DT-TK-01..04');
  } else {
    const loi = tep.flatMap((t) => kiemCompose(JSON.parse(readFileSync(t, 'utf8')), t));
    console.log(`deploy-config: ${tep.length} cấu hình, ${loi.length} vi phạm`);
    if (loi.length > 0) {
      console.error(loi.join('\n'));
      process.exit(1);
    }
  }
}
