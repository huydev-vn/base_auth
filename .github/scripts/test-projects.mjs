// Liệt kê project test và kiểm hợp `build-test` + `architecture-test` phủ mọi project test trong .slnx
// (CL-03, KTB-TEST-01). Dùng: node test-projects.mjs <check|list-main|list-arch>
import { readFileSync, readdirSync, statSync } from 'node:fs';
import { join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';

const GOC_BACKEND = 'src/backend';
export const TEN_KIEN_TRUC = 'BaseAuth.ArchitectureTests';

function timCsproj(thuMuc) {
  const ketQua = [];
  for (const ten of readdirSync(thuMuc)) {
    if (['bin', 'obj', 'node_modules'].includes(ten)) continue;
    const duongDan = join(thuMuc, ten);
    if (statSync(duongDan).isDirectory()) ketQua.push(...timCsproj(duongDan));
    else if (ten.endsWith('.csproj')) ketQua.push(duongDan.replaceAll('\\', '/'));
  }
  return ketQua;
}

export function projectTestTrenDia(goc = GOC_BACKEND) {
  return timCsproj(join(goc, 'tests')).sort();
}

export function projectTestTrongSlnx(goc = GOC_BACKEND) {
  const slnx = readFileSync(join(goc, 'BaseAuth.slnx'), 'utf8');
  return [...slnx.matchAll(/<Project\s+Path="([^"]+)"/g)]
    .map((m) => join(goc, m[1]).replaceAll('\\', '/'))
    .filter((p) => p.startsWith(`${goc}/tests/`))
    .sort();
}

export function phanLoai(dsProject) {
  const kienTruc = dsProject.filter((p) => p.endsWith(`/${TEN_KIEN_TRUC}.csproj`));
  return { kienTruc, chinh: dsProject.filter((p) => !kienTruc.includes(p)) };
}

export function kiemHop(tren, trongSlnx) {
  const loi = [];
  for (const p of tren) if (!trongSlnx.includes(p)) loi.push(`${p} có trên đĩa nhưng không có trong BaseAuth.slnx`);
  for (const p of trongSlnx) if (!tren.includes(p)) loi.push(`${p} có trong BaseAuth.slnx nhưng không có trên đĩa`);
  const { kienTruc, chinh } = phanLoai(tren);
  if (kienTruc.length !== 1) loi.push(`cần đúng 1 project ${TEN_KIEN_TRUC}, thấy ${kienTruc.length}`);
  if (chinh.length === 0) loi.push('không có project test nào cho build-test');
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const lenh = process.argv[2];
  const tren = projectTestTrenDia();
  const { kienTruc, chinh } = phanLoai(tren);
  if (lenh === 'list-main') console.log(chinh.join('\n'));
  else if (lenh === 'list-arch') console.log(kienTruc.join('\n'));
  else if (lenh === 'check') {
    const loi = kiemHop(tren, projectTestTrongSlnx());
    if (loi.length > 0) {
      console.error(loi.join('\n'));
      process.exit(1);
    }
    console.log(`test-projects: ${chinh.length} project build-test + ${kienTruc.length} architecture-test = ${tren.length}, khớp .slnx (${relative('.', GOC_BACKEND)})`);
  } else {
    console.error('Dùng: node test-projects.mjs <check|list-main|list-arch>');
    process.exit(2);
  }
}
