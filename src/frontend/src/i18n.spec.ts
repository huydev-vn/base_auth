import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { join, relative, sep } from 'node:path';

const THU_MUC_I18N = join(process.cwd(), 'public', 'i18n');
const NGON_NGU = ['vi', 'en'];
const NHOM = '(tieuDe|truong|hanhDong|thongBao|xacNhan|loi|goiY|cot|trangThai)';
const DOAN = '[a-z][a-zA-Z0-9]*';
const MAU_A1 = new RegExp(`^${DOAN}\\.${DOAN}\\.${NHOM}\\.${DOAN}$`);
const MAU_A2 = new RegExp(`^chung\\.${NHOM}\\.${DOAN}$`);
const MAU_HO_B = [
  new RegExp(`^loi\\.${DOAN}(\\.${DOAN}){2}$`),
  new RegExp(`^quyenHan\\.${DOAN}(\\.${DOAN}){2}$`),
  new RegExp(`^giaTri\\.${DOAN}\\.${DOAN}$`),
];
const MAU_THU_MUC_MODULE = /^[a-z]+(-[a-z]+)*$/;

function duyetThuMuc(thuMuc: string): string[] {
  return readdirSync(thuMuc).flatMap((ten) => {
    const duongDan = join(thuMuc, ten);
    return statSync(duongDan).isDirectory() ? duyetThuMuc(duongDan) : [duongDan];
  });
}

function lamPhang(giaTri: unknown, tienTo = ''): string[] {
  if (typeof giaTri === 'string') {
    return [tienTo];
  }
  if (giaTri !== null && typeof giaTri === 'object') {
    return Object.entries(giaTri).flatMap(([khoa, con]) =>
      lamPhang(con, tienTo === '' ? khoa : `${tienTo}.${khoa}`),
    );
  }
  throw new Error(`Giá trị i18n tại khóa "${tienTo}" chỉ được là chuỗi hoặc đối tượng`);
}

function docKhoa(duongDan: string): string[] {
  return lamPhang(JSON.parse(readFileSync(duongDan, 'utf8')) as unknown);
}

function kebabSangCamel(kebab: string): string {
  return kebab
    .split('-')
    .map((doan, viTri) => (viTri === 0 ? doan : doan.charAt(0).toUpperCase() + doan.slice(1)))
    .join('');
}

/** Trả về danh sách khóa sai mẫu của một tệp dịch, mỗi mục kèm lý do. */
function timKhoaSaiMau(phan: string[]): string[] {
  const tepChung = phan.length === 1;
  const alias = kebabSangCamel(phan[0] ?? '');
  return docKhoa(join(THU_MUC_I18N, ...phan)).flatMap((khoa) => {
    if (tepChung) {
      const hopLe = MAU_A2.test(khoa) || MAU_HO_B.some((mau) => mau.test(khoa));
      return hopLe ? [] : [`${phan.join('/')}: "${khoa}" không khớp mẫu A2/B1/B2/B3`];
    }
    const hopLe = khoa.startsWith(`${alias}.`) && MAU_A1.test(khoa);
    return hopLe ? [] : [`${phan.join('/')}: "${khoa}" không khớp mẫu A1 với alias "${alias}"`];
  });
}

function timTepSaiViTri(phan: string[]): string[] {
  const tenTep = phan[phan.length - 1] ?? '';
  const loi: string[] = [];
  if (!NGON_NGU.map((ngonNgu) => `${ngonNgu}.json`).includes(tenTep)) {
    loi.push(`${phan.join('/')}: tên tệp phải là vi.json hoặc en.json`);
  }
  if (phan.length > 2 || (phan.length === 2 && !MAU_THU_MUC_MODULE.test(phan[0] ?? ''))) {
    loi.push(`${phan.join('/')}: chỉ cho phép tệp chung hoặc <module-kebab>/<lang>.json`);
  }
  return loi;
}

/** So tập khóa vi.json và en.json của một thư mục; trả về mỗi khóa lệch kèm tệp đang thiếu (DT-I18N-04). */
function soKhoaViEn(phan: string, khoaViDs: string[], khoaEnDs: string[]): string[] {
  const khoaVi = new Set(khoaViDs);
  const khoaEn = new Set(khoaEnDs);
  return [
    ...[...khoaVi]
      .filter((khoa) => !khoaEn.has(khoa))
      .map((khoa) => `${phan || '.'}: "${khoa}" chỉ có ở vi.json`),
    ...[...khoaEn]
      .filter((khoa) => !khoaVi.has(khoa))
      .map((khoa) => `${phan || '.'}: "${khoa}" chỉ có ở en.json`),
  ];
}

describe('i18n', () => {
  const tepTheoPhan = duyetThuMuc(THU_MUC_I18N).map((tep) =>
    relative(THU_MUC_I18N, tep).split(sep),
  );

  it('khi duyệt thư mục i18n thì chỉ có vi.json, en.json và thư mục module kebab-case (DT-I18N-01)', () => {
    expect(tepTheoPhan.length).toBeGreaterThan(0);
    expect(tepTheoPhan.flatMap(timTepSaiViTri)).toEqual([]);
  });

  it('khi mỗi thư mục có tệp dịch thì vi.json và en.json cùng tồn tại và cùng tập khóa (DT-I18N-04)', () => {
    const thuMuc = [...new Set(tepTheoPhan.map((phan) => phan.slice(0, -1).join(sep)))];
    const loi = thuMuc.flatMap((phan) => {
      const [vi, en] = NGON_NGU.map((ngonNgu) => join(THU_MUC_I18N, phan, `${ngonNgu}.json`)) as [
        string,
        string,
      ];
      if (!existsSync(vi) || !existsSync(en)) {
        return [`${phan || '.'}: thiếu vi.json hoặc en.json`];
      }
      return soKhoaViEn(phan, docKhoa(vi), docKhoa(en));
    });
    expect(loi).toEqual([]);
  });

  it('khi kiểm tên khóa thì mọi khóa khớp đúng mẫu của tệp chứa nó (DT-I18N-02)', () => {
    expect(tepTheoPhan.flatMap(timKhoaSaiMau)).toEqual([]);
  });

  it('khi một khóa chỉ có ở vi.json thì kiểm tập khóa báo lỗi nêu đúng khóa và tệp (DT-I18N-04)', () => {
    const loi = soKhoaViEn(
      '',
      ['chung.hanhDong.luu', 'chung.hanhDong.huy'],
      ['chung.hanhDong.luu'],
    );

    expect(loi).toEqual(['.: "chung.hanhDong.huy" chỉ có ở vi.json']);
  });

  it('khi một khóa chỉ có ở en.json thì kiểm tập khóa báo lỗi nêu đúng khóa và tệp (DT-I18N-04)', () => {
    const loi = soKhoaViEn('dinh-danh', ['a.b'], ['a.b', 'a.c']);

    expect(loi).toEqual(['dinh-danh: "a.c" chỉ có ở en.json']);
  });
});
