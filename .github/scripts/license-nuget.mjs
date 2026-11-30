// Job `license-nuget` (GCI-CI-02, CL-07): giấy phép cả cây NuGet theo ADR-0007, đọc từ metadata (.nuspec) của
// các gói đã restore (obj/project.assets.json). Chạy sau `dotnet restore`. Dùng: node license-nuget.mjs [src/backend]
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { danhGiaGoi } from './license-policy.mjs';

const DUONG_DAN_JSON = process.env.LICENSE_JSON ?? 'docs/adr/thu-vien-duoc-duyet.json';
const DO_NGHIEM = { truc_tiep: 0, san_pham: 1, build_test: 2 };

function timAssets(thuMuc) {
  const ketQua = [];
  for (const ten of readdirSync(thuMuc)) {
    if (['node_modules', 'bin'].includes(ten)) continue;
    const dd = join(thuMuc, ten);
    if (!statSync(dd).isDirectory()) continue;
    if (ten === 'obj') {
      const tep = join(dd, 'project.assets.json');
      if (existsSync(tep)) ketQua.push(tep);
    } else ketQua.push(...timAssets(dd));
  }
  return ketQua;
}

/** Tầng của gói bắc cầu theo project chứa nó: test và AppHost (chỉ dev) không vào image api/bff. */
export function tangCuaProject(duongDanAssets) {
  const p = duongDanAssets.replaceAll('\\', '/');
  return /\/tests\/|\/BaseAuth\.AppHost\//.test(p) ? 'build_test' : 'san_pham';
}

export function giayPhepTuNuspec(noiDung) {
  const bieuThuc = /<license\s+type="expression"\s*>\s*([^<]+?)\s*<\/license>/i.exec(noiDung);
  return bieuThuc ? bieuThuc[1] : undefined;
}

/** Gộp thông tin gói từ nhiều project: `ds` = [{assets (đối tượng JSON), tangProject}]. */
export function gomGoi(ds) {
  const goi = new Map();
  for (const { assets, tangProject } of ds) {
    const truc = new Set(
      Object.values(assets.projectFileDependencyGroups ?? {})
        .flat()
        .map((d) => d.split(/\s/)[0].toLowerCase()),
    );
    for (const [khoa, thongTin] of Object.entries(assets.libraries ?? {})) {
      if (thongTin.type !== 'package') continue;
      const gach = khoa.lastIndexOf('/');
      const ten = khoa.slice(0, gach);
      const phienBan = khoa.slice(gach + 1);
      const tang = truc.has(ten.toLowerCase()) ? 'truc_tiep' : tangProject;
      const cu = goi.get(khoa);
      if (!cu || DO_NGHIEM[tang] < DO_NGHIEM[cu.tang]) {
        goi.set(khoa, { ten, phienBan, tang, thuMucDuongDan: thongTin.path, thuMucGoc: Object.keys(assets.packageFolders ?? {}) });
      }
    }
  }
  return [...goi.values()];
}

export function kiemGoiNuget(dsGoi, docNuspec, banGhiDs) {
  const loi = [];
  for (const g of dsGoi) {
    const noiDung = docNuspec(g);
    const giayPhep = noiDung === undefined ? undefined : giayPhepTuNuspec(noiDung);
    const banGhi = banGhiDs.find(
      (b) => b.loai === 'goi-nuget' && (b.ten === g.ten || (b.ten.endsWith('.') && g.ten.startsWith(b.ten))),
    );
    const phanLoai = banGhiDs.find((b) => b.loai === 'phan-loai-thu-cong' && b.ten === g.ten && b.phienBan === g.phienBan);
    const l = danhGiaGoi({ ten: g.ten, phienBan: g.phienBan, giayPhep, tang: g.tang, banGhi, phanLoaiThuCong: phanLoai });
    if (l) loi.push(l);
  }
  return loi;
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const goc = process.argv[2] ?? 'src/backend';
  const dsTep = timAssets(goc);
  if (dsTep.length === 0) {
    console.error(`license-nuget: không thấy obj/project.assets.json dưới ${goc} (chạy dotnet restore trước)`);
    process.exit(1);
  }
  const ds = dsTep.map((tep) => ({ assets: JSON.parse(readFileSync(tep, 'utf8')), tangProject: tangCuaProject(tep) }));
  const dsGoi = gomGoi(ds);
  const docNuspec = (g) => {
    for (const thuMuc of g.thuMucGoc) {
      const tep = join(thuMuc, g.thuMucDuongDan, `${g.ten.toLowerCase()}.nuspec`);
      if (existsSync(tep)) return readFileSync(tep, 'utf8');
    }
    return undefined;
  };
  const loi = kiemGoiNuget(dsGoi, docNuspec, JSON.parse(readFileSync(DUONG_DAN_JSON, 'utf8')));
  console.log(`license-nuget: ${dsTep.length} project, ${dsGoi.length} gói (gồm bắc cầu), ${loi.length} vi phạm`);
  if (loi.length > 0) {
    console.error(loi.join('\n'));
    process.exit(1);
  }
}
