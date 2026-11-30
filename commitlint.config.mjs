// commitlint (git-ci.md GCI-COMMIT-01): Conventional Commits, scope bắt buộc và thuộc tập đóng.
// Dự án từ template thêm module của mình vào SCOPE_MODULE cùng commit đăng ký thuật ngữ.
const SCOPE_MODULE = [
  'dinh-danh',
  'phan-quyen',
  'to-chuc',
  'nhat-ky',
  'cau-hinh',
  'thong-bao',
  'tep-tin',
  'tac-vu-nen',
];
const SCOPE_KY_THUAT = [
  'building-blocks',
  'api',
  'bff',
  'frontend',
  'deploy',
  'ci',
  'deps',
  'docs',
  'rules',
  'adr',
  'tu-dien',
  'template',
];
const MAU_MA_GOI_VIEC = /^GD[0-9]-[A-Z0-9]+-[0-9]{2}$/;

/** Plugin cục bộ: footer `Refs:` (nếu có) phải là mã gói việc hợp lệ, ví dụ `GD3-DINHDANH-04`. */
const pluginCucBo = {
  rules: {
    'refs-ma-goi-viec': (phanTich) => {
      const dongRefs = (phanTich.footer ?? '')
        .split('\n')
        .filter((dong) => dong.startsWith('Refs:'));
      const sai = dongRefs.filter((dong) => !MAU_MA_GOI_VIEC.test(dong.slice('Refs:'.length).trim()));
      return [
        sai.length === 0,
        'footer "Refs:" phải là mã gói việc dạng GD<số>-<TEN>-<hai chữ số>, ví dụ Refs: GD3-DINHDANH-04',
      ];
    },
  },
};

export default {
  extends: ['@commitlint/config-conventional'],
  plugins: [pluginCucBo],
  ignores: [(thongDiep) => /^(build|chore)\(deps(-dev)?\)/.test(thongDiep) && /dependabot/i.test(thongDiep)],
  rules: {
    'type-enum': [
      2,
      'always',
      ['feat', 'fix', 'perf', 'refactor', 'test', 'docs', 'build', 'ci', 'chore', 'revert', 'style'],
    ],
    'scope-empty': [2, 'never'],
    'scope-enum': [2, 'always', [...SCOPE_MODULE, ...SCOPE_KY_THUAT]],
    'header-max-length': [2, 'always', 100],
    'body-max-line-length': [2, 'always', 100],
    'subject-full-stop': [2, 'never', '.'],
    'subject-case': [2, 'always', 'lower-case'],
    'refs-ma-goi-viec': [2, 'always'],
  },
};
