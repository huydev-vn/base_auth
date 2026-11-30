// Chính sách giấy phép theo ADR-0007 / thu-vien.md TV-QT-02, TV-QT-08..10 (dùng chung cho license-npm, license-nuget).
// Tập D (trực tiếp), G (bắc cầu trong sản phẩm), B (bắc cầu chỉ build/test).
export const TAP_D = new Set(['MIT', 'Apache-2.0', 'BSD-2-Clause', 'BSD-3-Clause']);
export const TAP_G = new Set([...TAP_D, 'ISC', '0BSD', 'BlueOak-1.0.0', 'PostgreSQL', 'CC0-1.0', 'Unlicense']);
export const TAP_B = new Set([...TAP_G, 'MPL-2.0', 'CC-BY-4.0']);

/** Tách biểu thức SPDX thành cây: {op:'OR'|'AND', ds:[...]} hoặc chuỗi định danh. */
export function phanTichSpdx(bieuThuc) {
  const token = bieuThuc.match(/\(|\)|[^\s()]+/g) ?? [];
  let i = 0;
  const hoac = () => {
    const ds = [va()];
    while (token[i]?.toUpperCase() === 'OR') {
      i++;
      ds.push(va());
    }
    return ds.length === 1 ? ds[0] : { op: 'OR', ds };
  };
  const va = () => {
    const ds = [nguyen()];
    while (token[i]?.toUpperCase() === 'AND') {
      i++;
      ds.push(nguyen());
    }
    return ds.length === 1 ? ds[0] : { op: 'AND', ds };
  };
  const nguyen = () => {
    if (token[i] === '(') {
      i++;
      const n = hoac();
      if (token[i] !== ')') throw new Error(`Biểu thức SPDX thiếu ")": ${bieuThuc}`);
      i++;
      return n;
    }
    if (token[i] === undefined) throw new Error(`Biểu thức SPDX không hoàn chỉnh: ${bieuThuc}`);
    let ten = token[i++];
    if (token[i]?.toUpperCase() === 'WITH') {
      ten += ` WITH ${token[i + 1]}`;
      i += 2;
    }
    return ten.replace(/\+$/, '');
  };
  const cay = hoac();
  if (i < token.length) throw new Error(`Biểu thức SPDX thừa token: ${bieuThuc}`);
  return cay;
}

/** `OR`: một vế thuộc tập là đủ; `AND`: mọi vế phải thuộc tập (TV-QT-08). */
export function thoaTap(bieuThuc, tap) {
  const duyet = (n) => {
    if (typeof n === 'string') return tap.has(n);
    return n.op === 'OR' ? n.ds.some(duyet) : n.ds.every(duyet);
  };
  try {
    return duyet(phanTichSpdx(bieuThuc));
  } catch {
    return false;
  }
}

export const TANG = { truc_tiep: 'trực tiếp', san_pham: 'bắc cầu trong sản phẩm', build_test: 'bắc cầu chỉ build/test' };

export function tapCuaTang(tang) {
  return tang === 'truc_tiep' ? TAP_D : tang === 'san_pham' ? TAP_G : TAP_B;
}

/**
 * Đánh giá một gói. `banGhi` = bản ghi trong thu-vien-duoc-duyet.json (nếu có), `phanLoaiThuCong` = bản ghi
 * loai "phan-loai-thu-cong". Trả về chuỗi lỗi hoặc null.
 */
export function danhGiaGoi({ ten, phienBan, giayPhep, tang, banGhi, phanLoaiThuCong }) {
  const nhan = `${ten}@${phienBan}`;
  let giayPhepDung = giayPhep;
  if (phanLoaiThuCong) giayPhepDung = phanLoaiThuCong.giayPhep;
  if (!giayPhepDung) return `${nhan}: không khai báo giấy phép (TV-QT-10), cần dòng phân loại thủ công có lý do`;
  if (tang === 'truc_tiep') {
    if (thoaTap(giayPhepDung, TAP_D)) return null;
    const ngoaiLe = banGhi && /^NGOẠI LỆ CÓ TÊN/.test(banGhi.ghiChu ?? '') && thoaTap(giayPhepDung, new Set([banGhi.giayPhep]));
    return ngoaiLe ? null : `${nhan}: phụ thuộc trực tiếp giấy phép "${giayPhepDung}" ngoài tập D và không có ngoại lệ có tên`;
  }
  return thoaTap(giayPhepDung, tapCuaTang(tang))
    ? null
    : `${nhan}: giấy phép "${giayPhepDung}" không thuộc tập cho phép của tầng ${TANG[tang]}`;
}
