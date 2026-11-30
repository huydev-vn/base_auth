// Cổng `dotnet ef migrations has-pending-model-changes` cho mọi DbContext (GCI-CI-02, job build-test).
// Mọi lớp kế thừa DbContext trong src/backend phải khai trong .github/ef-dbcontexts.json; script in từng
// dòng `<project>|<startup-project>|<DbContext>` để workflow chạy lệnh. Chưa khai thì job đỏ (thất bại đóng).
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';

const MAU_DBCONTEXT = /\bclass\s+([A-Za-z0-9_]+)\s*(?:\([^)]*\))?\s*:\s*(?:[A-Za-z0-9_.]*)DbContext\b/g;

function timCs(thuMuc) {
  const ketQua = [];
  for (const ten of readdirSync(thuMuc)) {
    if (['bin', 'obj', 'node_modules'].includes(ten)) continue;
    const duongDan = join(thuMuc, ten);
    if (statSync(duongDan).isDirectory()) ketQua.push(...timCs(duongDan));
    else if (ten.endsWith('.cs')) ketQua.push(duongDan);
  }
  return ketQua;
}

export function timDbContext(thuMuc) {
  const kq = [];
  for (const tep of timCs(thuMuc)) {
    const noiDung = readFileSync(tep, 'utf8');
    for (const m of noiDung.matchAll(MAU_DBCONTEXT)) kq.push(m[1]);
  }
  return [...new Set(kq)].sort();
}

export function kiemKhaiBao(dsDaTim, khaiBao) {
  const loi = [];
  const daKhai = new Set(khaiBao.map((k) => k.context));
  for (const ten of dsDaTim) if (!daKhai.has(ten)) loi.push(`DbContext ${ten} chưa khai trong .github/ef-dbcontexts.json`);
  for (const k of khaiBao) {
    if (!dsDaTim.includes(k.context)) loi.push(`.github/ef-dbcontexts.json khai ${k.context} nhưng không có trong mã`);
    for (const truong of ['project', 'startupProject', 'context']) {
      if (typeof k[truong] !== 'string' || k[truong] === '') loi.push(`${k.context ?? '?'}: thiếu trường ${truong}`);
    }
  }
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const khaiBao = JSON.parse(readFileSync('.github/ef-dbcontexts.json', 'utf8'));
  const dsDaTim = timDbContext('src/backend');
  const loi = kiemKhaiBao(dsDaTim, khaiBao);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
  for (const k of khaiBao) console.log(`${k.project}|${k.startupProject}|${k.context}`);
  console.error(`ef-dbcontext: ${khaiBao.length} DbContext đã khai, khớp mã`);
}
