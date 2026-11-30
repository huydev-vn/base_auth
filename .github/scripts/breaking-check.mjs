// Job `breaking-check` (GCI-PB-02): thay đổi phá vỡ phải đi kèm `BREAKING CHANGE:` hoặc dấu `!` trong commit của PR.
// Phát hiện: (1) dòng bị xóa khỏi PublicAPI.Shipped.txt (mục 1); (2) so hai tài liệu OpenAPI nếu có (mục 3): đường dẫn
// hoặc phương thức bị xóa, tham số/trường request bắt buộc mới, trường response bị xóa, đổi mã trạng thái thành công.
// Mục 2, 4–7 do PublicApiAnalyzers (RS0016/RS0017), test hợp đồng và reviewer kiểm (mục 10 mẫu PR).
// Dùng: node breaking-check.mjs <base-sha> <head-sha> [--openapi-base <tệp> --openapi-head <tệp>]
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const PHUONG_THUC = ['get', 'put', 'post', 'delete', 'options', 'head', 'patch'];

/** Dòng bị xóa (không phải bị thêm) trong diff của các tệp PublicAPI.Shipped.txt. */
export function phaVoTuPublicApi(diffText) {
  const kq = [];
  let tep = null;
  for (const dong of diffText.split('\n')) {
    const m = /^diff --git a\/(.+) b\/(.+)$/.exec(dong);
    if (m) {
      tep = m[2];
      continue;
    }
    if (tep && /(^|\/)PublicAPI\.Shipped\.txt$/.test(tep) && dong.startsWith('-') && !dong.startsWith('---') && dong.slice(1).trim() !== '') {
      kq.push(`${tep}: bị xóa/đổi "${dong.slice(1).trim()}" (GCI-PB-02 mục 1)`);
    }
  }
  return kq;
}

function giaiRef(goc, node) {
  let hienTai = node;
  for (let i = 0; i < 10 && hienTai?.$ref; i++) {
    const duongDan = hienTai.$ref
      .replace(/^#\//, '')
      .split('/')
      .map((p) => p.replaceAll('~1', '/').replaceAll('~0', '~'));
    hienTai = duongDan.reduce((n, k) => n?.[k], goc);
  }
  return hienTai;
}

function truongTheoDuongDan(goc, schema, tienTo = '', daXet = new Set()) {
  const s = giaiRef(goc, schema);
  const kq = new Map();
  if (!s || typeof s !== 'object' || daXet.has(s)) return kq;
  daXet.add(s);
  const batBuoc = new Set(s.required ?? []);
  for (const [ten, con] of Object.entries(s.properties ?? {})) {
    kq.set(`${tienTo}${ten}`, batBuoc.has(ten));
    for (const [k, v] of truongTheoDuongDan(goc, con, `${tienTo}${ten}.`, daXet)) kq.set(k, v);
  }
  if (s.items) for (const [k, v] of truongTheoDuongDan(goc, s.items, `${tienTo}[].`, daXet)) kq.set(k, v);
  return kq;
}

const noiDungJson = (goc, thamChieu) => giaiRef(goc, thamChieu)?.content?.['application/json']?.schema;

const khoaThamSo = (goc, p) => {
  const r = giaiRef(goc, p);
  return `${r.in}:${r.name}`;
};

/** So hai tài liệu OpenAPI (đã parse JSON); trả danh sách thay đổi phá vỡ. */
export function phaVoTuOpenApi(cu, moi) {
  const kq = [];
  for (const [duongDan, mucCu] of Object.entries(cu.paths ?? {})) {
    const mucMoi = moi.paths?.[duongDan];
    if (!mucMoi) {
      kq.push(`đường dẫn ${duongDan} bị xóa`);
      continue;
    }
    for (const pt of PHUONG_THUC.filter((p) => mucCu[p])) {
      const nhan = `${pt.toUpperCase()} ${duongDan}`;
      const opCu = mucCu[pt];
      const opMoi = mucMoi[pt];
      if (!opMoi) {
        kq.push(`${nhan} bị xóa`);
        continue;
      }
      const thanhCongCu = Object.keys(opCu.responses ?? {}).filter((c) => c.startsWith('2')).sort();
      const thanhCongMoi = Object.keys(opMoi.responses ?? {}).filter((c) => c.startsWith('2')).sort();
      for (const c of thanhCongCu) if (!thanhCongMoi.includes(c)) kq.push(`${nhan}: mã thành công ${c} bị bỏ/đổi`);
      const thamSoCu = new Set((opCu.parameters ?? []).map((p) => khoaThamSo(cu, p)));
      for (const p of opMoi.parameters ?? []) {
        if (giaiRef(moi, p).required && !thamSoCu.has(khoaThamSo(moi, p))) kq.push(`${nhan}: tham số bắt buộc mới ${khoaThamSo(moi, p)}`);
      }
      const reqCu = truongTheoDuongDan(cu, noiDungJson(cu, opCu.requestBody));
      const reqMoi = truongTheoDuongDan(moi, noiDungJson(moi, opMoi.requestBody));
      for (const [t, batBuoc] of reqMoi) if (batBuoc && !reqCu.get(t)) kq.push(`${nhan}: trường request bắt buộc mới ${t}`);
      for (const c of thanhCongCu) {
        const resCu = truongTheoDuongDan(cu, noiDungJson(cu, opCu.responses[c]));
        const resMoi = truongTheoDuongDan(moi, noiDungJson(moi, opMoi.responses?.[c]));
        for (const t of resCu.keys()) if (!resMoi.has(t)) kq.push(`${nhan}: trường response ${c} bị xóa ${t}`);
      }
    }
  }
  return kq;
}

/** Có commit mang dấu `!` sau type/scope hoặc footer `BREAKING CHANGE:` (GCI-COMMIT-01). */
export function coCamKetPhaVo(thongDiep) {
  return thongDiep.some((t) => /^[a-z]+(\([^)]*\))?!:/.test(t.split('\n')[0]) || /^BREAKING[ -]CHANGE:\s*\S/m.test(t));
}

function git(...args) {
  return execFileSync('git', args, { encoding: 'utf8', maxBuffer: 256 * 1024 * 1024 });
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [base, head, ...co] = process.argv.slice(2);
  if (!base || !head) {
    console.error('Dùng: node breaking-check.mjs <base-sha> <head-sha> [--openapi-base <tệp> --openapi-head <tệp>]');
    process.exit(2);
  }
  const lay = (ten) => {
    const i = co.indexOf(ten);
    return i >= 0 ? co[i + 1] : undefined;
  };
  const phaVo = phaVoTuPublicApi(git('diff', '--no-color', '-U0', `${base}...${head}`, '--', '**/PublicAPI.Shipped.txt'));
  const tepCu = lay('--openapi-base');
  const tepMoi = lay('--openapi-head');
  if (tepCu && tepMoi) {
    const cu = JSON.parse(readFileSync(tepCu, 'utf8'));
    const moi = JSON.parse(readFileSync(tepMoi, 'utf8'));
    phaVo.push(...phaVoTuOpenApi(cu, moi).map((l) => `OpenAPI: ${l} (GCI-PB-02 mục 3)`));
  }
  const thongDiep = git('log', '--format=%B%x00', `${base}..${head}`)
    .split('\0')
    .map((t) => t.trim())
    .filter(Boolean);
  console.log(`breaking-check: ${phaVo.length} thay đổi phá vỡ, ${thongDiep.length} commit`);
  if (phaVo.length > 0) {
    console.log(phaVo.join('\n'));
    if (!coCamKetPhaVo(thongDiep)) {
      console.error('Có thay đổi phá vỡ nhưng không commit nào có "!" sau type/scope hoặc footer "BREAKING CHANGE:" (GCI-PB-02, GCI-COMMIT-01).');
      process.exit(1);
    }
  }
}
