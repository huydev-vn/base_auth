// Kiểm quy ước đặt tên frontend (DT-NG-01, 02, 03, 07; KTF-CAU-01; KTF-IMP-05). Chạy trong `npm run lint`,
// lint-staged (truyền danh sách tệp) và CI. Không tham số: kiểm toàn bộ src/app.
//
// Chưa kiểm ở gói GD2-FE-01 (cần dữ liệu từ gói sau): tên resource route có trong từ điển (DT-NEN-08, TD-81),
// cặp tên cấm (TD-83), khớp `*.model.ts` với schema OpenAPI (DT-NG-04).
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { basename, dirname, join, relative, resolve, sep } from 'node:path';
import { fileURLToPath } from 'node:url';

const thuMucGoc = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const thuMucApp = join(thuMucGoc, 'src', 'app');

const MAU_KEBAB = /^[a-z0-9]+(-[a-z0-9]+)*$/;
const VUNG = ['core', 'shared', 'layout', 'features'];
const MODULE_KEBAB = [
  'dinh-danh',
  'phan-quyen',
  'to-chuc',
  'nhat-ky',
  'cau-hinh',
  'thong-bao',
  'tep-tin',
  'tac-vu-nen',
];
const HAU_TO_TEP = [
  'component',
  'directive',
  'pipe',
  'service',
  'store',
  'model',
  'guard',
  'interceptor',
  'resolver',
  'routes',
  'handlers',
  'generated',
];
const HAU_TO_LOP = new Set(['component', 'directive', 'pipe', 'service', 'store']);
const HAU_TO_HAM = new Set(['guard', 'interceptor', 'resolver']);
const TEP_GOC_APP = new Set(['app.config.ts', 'app.routes.ts']);
const LOAI_GIAO_DIEN = ['DanhSach', 'ChiTiet', 'BieuMau', 'HopThoai', 'Trang', 'BoLoc'];
const COMPONENT_LAYOUT = [
  'KhungUngDungComponent',
  'MenuDieuHuongComponent',
  'DauTrangComponent',
  'CuoiTrangComponent',
  'DuongDanDieuHuongComponent',
];
const MAU_BEM = /^[a-z0-9]+(-[a-z0-9]+)*(__[a-z0-9]+(-[a-z0-9]+)*)?(--[a-z0-9]+(-[a-z0-9]+)*)?$/;
const TEP_BARREL = new Set(['index.ts', 'public-api.ts']);

const loi = [];
const bao = (tep, maLuat, noiDung) => loi.push(`${tep}: [${maLuat}] ${noiDung}`);
const tuongDoi = (tep) => relative(thuMucGoc, tep).split(sep).join('/');

function kebabSangPascal(kebab) {
  return kebab
    .split('-')
    .map((doan) => doan.charAt(0).toUpperCase() + doan.slice(1))
    .join('');
}

function duyet(thuMuc) {
  return readdirSync(thuMuc).flatMap((ten) => {
    const duongDan = join(thuMuc, ten);
    return statSync(duongDan).isDirectory() ? [duongDan, ...duyet(duongDan)] : [duongDan];
  });
}

function kiemTraThuMuc(thuMuc) {
  const phan = relative(thuMucApp, thuMuc).split(sep);
  const ten = phan[phan.length - 1];
  if (!MAU_KEBAB.test(ten)) {
    bao(tuongDoi(thuMuc), 'DT-NG-02', `tên thư mục "${ten}" phải kebab-case không dấu`);
  }
  if (phan.length === 1 && !VUNG.includes(ten)) {
    bao(tuongDoi(thuMuc), 'DT-NG-02', `cấp 1 dưới src/app/ chỉ gồm ${VUNG.join(', ')}`);
  }
  if (phan.length === 2 && phan[0] === 'features' && !MODULE_KEBAB.includes(ten)) {
    bao(
      tuongDoi(thuMuc),
      'DT-NG-02',
      `cấp 1 dưới features/ phải là module: ${MODULE_KEBAB.join(', ')}`,
    );
  }
}

function kiemTraTenTep(tep) {
  const ten = basename(tep);
  const duongDan = tuongDoi(tep);
  if (ten === '.gitkeep') {
    return;
  }
  if (TEP_BARREL.has(ten)) {
    bao(duongDan, 'KTF-CAU-01', 'cấm tệp barrel (index.ts, public-api.ts)');
    return;
  }
  const laTepGocApp = dirname(tep) === thuMucApp;
  if (laTepGocApp && TEP_GOC_APP.has(ten)) {
    return;
  }
  const laSpec = ten.endsWith('.spec.ts');
  const khop = laSpec
    ? /^(.+?)(?:.([a-z]+))?.spec.ts$/.exec(ten)
    : /^(.+?).([a-z]+).(?:ts|html|css|json)$/.exec(ten);
  if (!khop) {
    bao(duongDan, 'DT-NG-01', `tên tệp "${ten}" không theo <ten-kebab>.<hau-to>.<phan-mo-rong>`);
    return;
  }
  const [, goc, hauTo] = khop;
  if (!MAU_KEBAB.test(goc)) {
    bao(duongDan, 'DT-NG-01', `phần tên "${goc}" phải kebab-case không dấu`);
  }
  if (hauTo !== undefined && !HAU_TO_TEP.includes(hauTo)) {
    bao(duongDan, 'DT-NG-01', `hậu tố ".${hauTo}" không thuộc: ${HAU_TO_TEP.join(', ')}`);
  }
}

function layTenLopXuatRa(noiDung) {
  return [...noiDung.matchAll(/^export\s+(?:abstract\s+)?class\s+([A-Za-z0-9_]+)/gm)].map(
    (m) => m[1],
  );
}

function layTenHamXuatRa(noiDung) {
  return [...noiDung.matchAll(/^export\s+(?:const|function)\s+([A-Za-z0-9_]+)/gm)].map((m) => m[1]);
}

function kiemTraTenLop(tep) {
  const ten = basename(tep);
  const khop =
    /^(.+)\.(component|directive|pipe|service|store|guard|interceptor|resolver)\.ts$/.exec(ten);
  if (!khop) {
    return;
  }
  const [, goc, hauTo] = khop;
  const duongDan = tuongDoi(tep);
  const noiDung = readFileSync(tep, 'utf8');
  const pascal = kebabSangPascal(goc);
  const hauToHoa = kebabSangPascal(hauTo);
  if (HAU_TO_LOP.has(hauTo)) {
    const mongDoi = `${pascal}${hauToHoa}`;
    if (!layTenLopXuatRa(noiDung).includes(mongDoi)) {
      bao(duongDan, 'DT-NG-03', `phải xuất lớp "${mongDoi}" (tên tệp = kebab của lớp bỏ hậu tố)`);
    }
  }
  if (HAU_TO_HAM.has(hauTo)) {
    const mongDoi = `${pascal.charAt(0).toLowerCase()}${pascal.slice(1)}${hauToHoa}`;
    if (!layTenHamXuatRa(noiDung).includes(mongDoi)) {
      bao(duongDan, 'DT-NG-03', `phải xuất hàm "${mongDoi}"`);
    }
  }
  if (hauTo === 'component') {
    kiemTraComponent(tep, goc, `${pascal}Component`, noiDung);
  }
}

function kiemTraComponent(tep, goc, tenLop, noiDung) {
  const duongDan = tuongDoi(tep);
  const phan = relative(thuMucApp, tep).split(sep);
  const laTepGocApp = phan.length === 1;
  const selector = /selector:\s*'([^']+)'/.exec(noiDung)?.[1];
  const selectorMongDoi = laTepGocApp && goc === 'app' ? 'app-root' : `app-${goc}`;
  if (selector !== selectorMongDoi) {
    bao(duongDan, 'DT-NG-03', `selector phải là "${selectorMongDoi}", hiện là "${selector}"`);
  }
  const vung = phan[0];
  if (vung === 'layout' && !COMPONENT_LAYOUT.includes(tenLop)) {
    bao(
      duongDan,
      'DT-NG-03',
      `component layout/ phải là một trong: ${COMPONENT_LAYOUT.join(', ')}`,
    );
  }
  if (
    (vung === 'features' || vung === 'shared') &&
    !LOAI_GIAO_DIEN.some((loai) => tenLop.startsWith(loai))
  ) {
    bao(
      duongDan,
      'DT-NG-03',
      `tên component phải bắt đầu bằng loại giao diện: ${LOAI_GIAO_DIEN.join(', ')}`,
    );
  }
}

function kiemTraCss(tep) {
  if (!tep.endsWith('.component.css')) {
    return;
  }
  const goc = basename(tep).replace(/\.component\.css$/, '');
  const noiDung = readFileSync(tep, 'utf8').replace(/\/\*[\s\S]*?\*\//g, '');
  const phanChon = [...noiDung.matchAll(/([^{}]+)\{/g)].map((m) => m[1]);
  for (const bo of phanChon) {
    for (const khop of bo.matchAll(/\.([A-Za-z_][\w-]*)/g)) {
      const lop = khop[1];
      if (!MAU_BEM.test(lop)) {
        bao(tuongDoi(tep), 'DT-NG-07', `lớp CSS ".${lop}" không theo BEM kebab-case`);
      } else if (lop.split('__')[0].split('--')[0] !== goc) {
        bao(tuongDoi(tep), 'DT-NG-07', `khối của ".${lop}" phải là "${goc}" (selector bỏ app-)`);
      }
    }
  }
}

function kiemTraTsconfig() {
  for (const ten of readdirSync(thuMucGoc).filter((t) => /^tsconfig.*\.json$/.test(t))) {
    const noiDung = readFileSync(join(thuMucGoc, ten), 'utf8');
    if (/"paths"\s*:/.test(noiDung)) {
      bao(
        ten,
        'KTF-IMP-05',
        'tsconfig không được có compilerOptions.paths (import tương đối, không alias)',
      );
    }
  }
}

const thamSo = process.argv.slice(2).map((t) => resolve(t));
const tatCa = existsSync(thuMucApp) ? duyet(thuMucApp) : [];
const chon = thamSo.length > 0 ? tatCa.filter((t) => thamSo.includes(t)) : tatCa;

for (const muc of chon) {
  if (statSync(muc).isDirectory()) {
    kiemTraThuMuc(muc);
  } else {
    kiemTraTenTep(muc);
    kiemTraTenLop(muc);
    kiemTraCss(muc);
  }
}
kiemTraTsconfig();

if (loi.length > 0) {
  console.error(`kiem-tra-tu-dien: ${loi.length} vi phạm\n${loi.join('\n')}`);
  process.exit(1);
}
console.log('kiem-tra-tu-dien: đạt.');
