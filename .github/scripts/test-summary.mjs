// Kiểm đầu ra `dotnet test` (Microsoft.Testing.Platform): có chạy test, thất bại = 0, bỏ qua = 0
// (CL-01, CL-02, NTLV-BC-02). Dùng: node test-summary.mjs <tệp đầu ra> [<tệp> ...]
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const SO = (ten, noiDung) => [...noiDung.matchAll(new RegExp(`^\\s*${ten}:\\s*(\\d+)\\s*$`, 'gmi'))].map((m) => Number(m[1]));
const TONG = (mang) => mang.reduce((a, b) => a + b, 0);

export function phanTichTongKet(noiDung) {
  const soTongKet = [...noiDung.matchAll(/Test run summary:/gi)].length;
  return {
    soTongKet,
    total: TONG(SO('total', noiDung)),
    failed: TONG(SO('failed', noiDung)),
    skipped: TONG(SO('skipped', noiDung)),
  };
}

export function kiemTongKet(noiDung) {
  const kq = phanTichTongKet(noiDung);
  const loi = [];
  if (kq.soTongKet === 0) loi.push('không thấy dòng "Test run summary:" (test không chạy hoặc đổi định dạng đầu ra)');
  if (kq.total === 0) loi.push('tổng số test = 0');
  if (kq.failed !== 0) loi.push(`thất bại = ${kq.failed}, phải = 0`);
  if (kq.skipped !== 0) loi.push(`bỏ qua = ${kq.skipped}, phải = 0 (NTLV-CAM-02)`);
  return { ...kq, loi };
}

/** Kiểm TRX (GCI-CI-02): mọi UnitTestResult phải Passed; NotExecuted/Skipped/Failed... đều là lỗi. */
export function kiemTrx(noiDung) {
  const ketQua = [...noiDung.matchAll(/<UnitTestResult\b[^>]*\boutcome="([^"]+)"/g)].map((m) => m[1]);
  const dem = {};
  for (const k of ketQua) dem[k] = (dem[k] ?? 0) + 1;
  const loi = [];
  if (ketQua.length === 0) loi.push('TRX không có UnitTestResult nào');
  for (const [k, n] of Object.entries(dem)) if (k !== 'Passed') loi.push(`TRX có ${n} kết quả ${k}, phải = 0 (NTLV-CAM-02)`);
  return { total: ketQua.length, dem, loi };
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const tep = process.argv.slice(2);
  const trx = tep.filter((t) => t.endsWith('.trx'));
  const logs = tep.filter((t) => !t.endsWith('.trx'));
  const loiTrx = trx.flatMap((t) => kiemTrx(readFileSync(t, 'utf8')).loi.map((l) => `${t}: ${l}`));
  if (loiTrx.length > 0) {
    console.error(loiTrx.join('\n'));
    process.exit(1);
  }
  console.log(`test-summary: đã kiểm ${trx.length} tệp TRX`);
  if (logs.length === 0) process.exit(0);
  const noiDung = logs.map((t) => readFileSync(t, 'utf8')).join('\n');
  const kq = kiemTongKet(noiDung);
  console.log(`test-summary: total=${kq.total} failed=${kq.failed} skipped=${kq.skipped} (số tổng kết: ${kq.soTongKet})`);
  if (kq.loi.length > 0) {
    console.error(kq.loi.join('\n'));
    process.exit(1);
  }
}
