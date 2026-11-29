// Sinh src/app/core/api/api.generated.ts từ tài liệu OpenAPI bằng openapi-typescript (MIT, chỉ sinh kiểu;
// ADR-0022, DT-NG-04, ADR-FE-04). Không sinh client: ApiService viết tay.
//
// Cách dùng:
//   npm run api:sinh -- <url hoặc đường dẫn tệp OpenAPI>      ghi đè api.generated.ts
//   npm run api:sinh -- --kiem-tra <url hoặc tệp>             chỉ so sánh, mã thoát 1 nếu khác (CI api-client-sync)
// Nguồn có thể đặt qua biến môi trường OPENAPI_NGUON thay cho tham số. Backend phát tài liệu ở /openapi/v1.json.
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import openapiTS, { astToString } from 'openapi-typescript';

const thuMucGoc = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const tepDich = join(thuMucGoc, 'src', 'app', 'core', 'api', 'api.generated.ts');
const tieuDe =
  '// Tệp sinh bởi `npm run api:sinh` (openapi-typescript) từ tài liệu OpenAPI của backend. KHÔNG sửa tay.\n';

const thamSo = process.argv.slice(2);
const chiKiemTra = thamSo.includes('--kiem-tra');
const nguon = thamSo.find((phanTu) => !phanTu.startsWith('--')) ?? process.env.OPENAPI_NGUON;

if (!nguon) {
  console.error(
    'Thiếu nguồn OpenAPI. Dùng: npm run api:sinh -- <url hoặc tệp> (hoặc đặt OPENAPI_NGUON).',
  );
  process.exit(2);
}

const laUrl = /^https?:\/\//i.test(nguon);
const dauVao = laUrl ? new URL(nguon) : pathToFileURL(resolve(nguon));
const ketQua = tieuDe + astToString(await openapiTS(dauVao));

if (chiKiemTra) {
  const hienCo = readFileSync(tepDich, 'utf8');
  if (hienCo !== ketQua) {
    console.error('api.generated.ts khác bản sinh từ OpenAPI; chạy `npm run api:sinh` rồi commit.');
    process.exit(1);
  }
  console.log('api.generated.ts khớp OpenAPI.');
} else {
  writeFileSync(tepDich, ketQua, 'utf8');
  console.log(`Đã ghi ${tepDich}`);
}
