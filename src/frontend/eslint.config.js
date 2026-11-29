// Cấu hình ESLint (flat config) của src/frontend. Luật nguồn: kien-truc-frontend.md (KTF-*), dat-ten.md (DT-NG-*).
// Không tắt, hạ cấp hay nới luật để qua lint (NTLV-CAM-03): sửa mã, không sửa luật.
import { readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import eslint from '@eslint/js';
import angular from 'angular-eslint';
import boundaries from 'eslint-plugin-boundaries';
import playwright from 'eslint-plugin-playwright';
import testingLibrary from 'eslint-plugin-testing-library';
import vitest from '@vitest/eslint-plugin';
import { defineConfig } from 'eslint/config';
import tseslint from 'typescript-eslint';

const thuMucGoc = dirname(fileURLToPath(import.meta.url));
const thuMucFeatures = join(thuMucGoc, 'src', 'app', 'features');

// --- Mô-đun feature: sinh từ danh sách thư mục features/ để thêm module không phải sửa tệp này (KTF-IMP-04).
function layDanhSachModule() {
  try {
    return readdirSync(thuMucFeatures, { withFileTypes: true })
      .filter((muc) => muc.isDirectory())
      .map((muc) => muc.name);
  } catch {
    return [];
  }
}
const danhSachModule = layDanhSachModule();

// --- no-restricted-syntax: các nhóm selector ghép theo loại tệp (cấu hình sau thay thế hoàn toàn cấu hình trước).
const CU_PHAP = {
  trangTri: {
    selector:
      'Decorator[expression.callee.name=/^(Input|Output|ViewChild|ViewChildren|ContentChild|ContentChildren|HostBinding|HostListener|NgModule)$/]',
    message:
      'KTF-CMP-01: dùng input()/output()/viewChild()/host và component standalone; cấm decorator cũ và NgModule.',
  },
  voHieuHoaZone: {
    selector: 'CallExpression[callee.property.name=/^(detectChanges|markForCheck|tick)$/]',
    message: 'KTF-CMP-02: zoneless, cấm detectChanges()/markForCheck()/tick() trong mã ứng dụng.',
  },
  chuTheTrangThai: {
    selector: 'NewExpression[callee.name=/^(BehaviorSubject|ReplaySubject)$/]',
    message:
      'KTF-TT-01: cấm BehaviorSubject/ReplaySubject giữ trạng thái; dùng signal hoặc SignalStore.',
  },
  provideToanUngDung: {
    selector: 'CallExpression[callee.name=/^(provideHttpClient|provideRouter|provideTransloco)$/]',
    message:
      'KTF-CMP-06: provider toàn ứng dụng chỉ khai báo trong app.config.ts (hoặc src/testing/).',
  },
  duongDanApiNgoaiApiService: [
    {
      selector: 'Literal[value=/^\\/(api|bff|hubs)\\//]',
      message: 'KTF-IMP-04: đường dẫn /api/, /bff/, /hubs/ chỉ nằm trong *-api.service.ts.',
    },
    {
      selector: 'TemplateElement[value.raw=/^\\/(api|bff|hubs)\\//]',
      message: 'KTF-IMP-04: đường dẫn /api/, /bff/, /hubs/ chỉ nằm trong *-api.service.ts.',
    },
  ],
  subscribeTrongComponent: {
    selector: "CallExpression[callee.property.name='subscribe']",
    message: 'KTF-TT-04: cấm subscribe trong component; dùng toSignal/rxMethod/rxResource.',
  },
  importTinhFeature: {
    selector: 'ImportDeclaration[source.value=/\\/features\\//]',
    message: 'KTF-IMP-02: app.*.ts chỉ nạp feature bằng import() động trong route.',
  },
  // KTF-HTTP-01: HttpClient chỉ trong *-api.service.ts và core/ngon-ngu/ngon-ngu.service.ts.
  httpClient: [
    {
      selector: "CallExpression[callee.name='inject'][arguments.0.name='HttpClient']",
      message:
        'KTF-HTTP-01: inject(HttpClient) chỉ trong *-api.service.ts và core/ngon-ngu/ngon-ngu.service.ts.',
    },
    {
      selector: "TSTypeReference[typeName.name='HttpClient']",
      message:
        'KTF-HTTP-01: HttpClient chỉ xuất hiện trong *-api.service.ts và core/ngon-ngu/ngon-ngu.service.ts.',
    },
  ],
  // KTF-LOI-05: catchError chỉ trong interceptor và shared/store (chuẩn hóa rồi ném tiếp).
  catchError: {
    selector: "CallExpression[callee.name='catchError']",
    message:
      'KTF-LOI-05: catchError chỉ trong interceptor và shared/store; cấm nuốt lỗi (catchError(() => of(...)), EMPTY).',
  },
  // KTF-ROUTE-03: tham số route nhận bằng input(); guard/resolver được miễn.
  activatedRoute: {
    selector: "CallExpression[callee.name='inject'][arguments.0.name='ActivatedRoute']",
    message:
      'KTF-ROUTE-03: nhận tham số route bằng input() (withComponentInputBinding); chỉ guard/resolver được inject ActivatedRoute.',
  },
  // Luật dùng cho mọi tệp trong src/app: không nuốt lỗi (KTF-LOI-05), một origin (KTF-AN-02),
  // không chèn HTML (KTF-AN-06), không header Authorization (KTF-AN-01).
  chung: [
    {
      selector:
        "CallExpression[callee.property.name='catch'][arguments.0.body.type='BlockStatement'][arguments.0.body.body.length=0]",
      message: 'KTF-LOI-05: cấm .catch(() => {}) nuốt lỗi.',
    },
    {
      selector:
        "CallExpression[callee.property.name='subscribe'] > ObjectExpression > Property[key.name='error'] > :function[body.type='BlockStatement'][body.body.length=0]",
      message: 'KTF-LOI-05: cấm subscribe({ error: () => {} }) nuốt lỗi.',
    },
    {
      selector:
        "CallExpression[callee.property.name='subscribe'][arguments.1.body.type='BlockStatement'][arguments.1.body.body.length=0]",
      message: 'KTF-LOI-05: cấm subscribe(next, () => {}) nuốt lỗi.',
    },
    {
      selector: 'Literal[value=/^https?:\\/\\//]',
      message: 'KTF-AN-02: cấm http://, https:// trong mã; dùng URL tương đối cùng origin.',
    },
    {
      selector: 'TemplateElement[value.raw=/^https?:\\/\\//]',
      message: 'KTF-AN-02: cấm http://, https:// trong mã; dùng URL tương đối cùng origin.',
    },
    {
      selector: "Literal[value='Authorization']",
      message: 'KTF-AN-01: cấm header Authorization; xác thực bằng cookie BFF.',
    },
    {
      selector: 'CallExpression[callee.property.name=/^bypassSecurityTrust/]',
      message: 'KTF-AN-06: cấm bypassSecurityTrust*.',
    },
    {
      selector: 'AssignmentExpression[left.property.name=/^(innerHTML|outerHTML)$/]',
      message: 'KTF-AN-06: cấm gán innerHTML/outerHTML.',
    },
    {
      selector: "CallExpression[callee.property.name='insertAdjacentHTML']",
      message: 'KTF-AN-06: cấm insertAdjacentHTML.',
    },
    {
      selector:
        "CallExpression[callee.object.name='document'][callee.property.name=/^write(ln)?$/]",
      message: 'KTF-AN-06: cấm document.write.',
    },
    {
      selector: "CallExpression[callee.property.name='createPolicy']",
      message: 'KTF-AN-06: cấm trustedTypes.createPolicy trong mã của ta.',
    },
  ],
};

const phang = (...nhom) => nhom.flat(Infinity);

// Bộ cú pháp nền cho tệp thường; ngoại lệ lọc bớt từng nhóm theo từng luật (KTF-HTTP-01, LOI-05, ROUTE-03).
const BO_CO_BAN = [
  CU_PHAP.trangTri,
  CU_PHAP.voHieuHoaZone,
  CU_PHAP.chuTheTrangThai,
  CU_PHAP.provideToanUngDung,
  CU_PHAP.duongDanApiNgoaiApiService,
  CU_PHAP.httpClient,
  CU_PHAP.catchError,
  CU_PHAP.activatedRoute,
  CU_PHAP.chung,
];
// Api service và hub: được inject HttpClient và dựng đường dẫn.
const BO_API_SERVICE = BO_CO_BAN.filter(
  (nhom) => nhom !== CU_PHAP.httpClient && nhom !== CU_PHAP.duongDanApiNgoaiApiService,
);

const CU_PHAP_API_FEATURE = (tenModule) => [
  {
    selector: `Literal[value=/^\\/api\\/(?!v[0-9]+\\/${tenModule}\\/)/]`,
    message: `KTF-IMP-04: feature ${tenModule} chỉ gọi /api/v{n}/${tenModule}/.`,
  },
  {
    selector: `TemplateElement[value.raw=/^\\/api\\/(?!v[0-9]+\\/${tenModule}\\/)/]`,
    message: `KTF-IMP-04: feature ${tenModule} chỉ gọi /api/v{n}/${tenModule}/.`,
  },
  {
    selector: 'Literal[value=/^\\/(bff|hubs)\\//]',
    message: 'KTF-IMP-04: /bff/, /hubs/ chỉ ở core.',
  },
  {
    selector: 'TemplateElement[value.raw=/^\\/(bff|hubs)\\//]',
    message: 'KTF-IMP-04: /bff/, /hubs/ chỉ ở core.',
  },
];

// --- no-restricted-imports (KTF-IMP-03, KTF-CMP-02, KTF-CMP-05).
const TAM_CAM_THU_VIEN = [
  'zone.js',
  '@angular/ssr',
  '@angular/platform-server',
  '@angular/localize',
  'angular-oauth2-oidc',
  'angular-auth-oidc-client',
  'oidc-client-ts',
  'moment',
  'dayjs',
  'luxon',
  'jquery',
].map((name) => ({ name, message: 'KTF-IMP-03: thư viện bị cấm.' }));

const MAU_CAM_THU_VIEN = [
  {
    group: [
      '@ngrx/store',
      '@ngrx/store/*',
      '@ngrx/effects',
      '@ngrx/effects/*',
      '@ngrx/entity',
      '@ngrx/entity/*',
      '@ngrx/component-store',
      '@ngrx/component-store/*',
    ],
    message: 'KTF-IMP-03: chỉ dùng @ngrx/signals.',
  },
  {
    group: ['@ngxs/*', '@tanstack/*', '@ngx-translate/*'],
    message: 'KTF-IMP-03: thư viện bị cấm.',
  },
  {
    group: ['@datorama/akita', '@ngneat/elf', '@ngneat/elf-*'],
    message: 'KTF-IMP-03: thư viện bị cấm.',
  },
  {
    group: ['primeng', 'primeng/*', '@primeng/*', '@primeuix/*'],
    message: 'ADR-0014: cấm PrimeNG.',
  },
];

const CAM_TRONG_MA_UNG_DUNG = {
  paths: [
    ...TAM_CAM_THU_VIEN,
    ...['rxjs', 'rxjs/operators'].map((name) => ({
      name,
      importNames: ['retry', 'retryWhen'],
      message: 'KTF-HTTP-10: cấm thử lại tự động request.',
    })),
    {
      name: '@angular/core',
      importNames: ['NgZone'],
      message: 'KTF-CMP-02: zoneless, cấm NgZone.',
    },
    {
      name: '@angular/forms',
      importNames: ['FormsModule', 'NgModel'],
      message: 'KTF-CMP-05: dùng Reactive forms; cấm ngModel.',
    },
  ],
  patterns: MAU_CAM_THU_VIEN,
};

const CAM_TRONG_SPEC = {
  paths: [
    ...CAM_TRONG_MA_UNG_DUNG.paths,
    {
      name: '@angular/common/http/testing',
      message:
        'KTF-TEST-01: giả lập HTTP bằng MSW, cấm HttpTestingController/provideHttpClientTesting.',
    },
  ],
  patterns: MAU_CAM_THU_VIEN,
};

// --- Luật vùng (KTF-IMP-01): ma trận import giữa app, core, shared, layout, feature.
// Thứ tự khai báo có ý nghĩa: mẫu hẹp (testing, core, shared, layout, feature) đứng trước, `app` (tệp src/app/app.*)
// và `goc` (tệp trực tiếp dưới src/) là thư mục bao nên đứng cuối để chỉ nhận các tệp còn lại.
const PHAN_VUNG = [
  { type: 'testing', pattern: 'src/testing', partialMatch: false },
  { type: 'core', pattern: 'src/app/core', partialMatch: false },
  { type: 'shared', pattern: 'src/app/shared', partialMatch: false },
  { type: 'layout', pattern: 'src/app/layout', partialMatch: false },
  {
    type: 'feature',
    pattern: 'src/app/features/*',
    partialMatch: false,
    capture: ['module'],
  },
  { type: 'app', pattern: 'src/app', partialMatch: false },
  { type: 'goc', pattern: 'src', partialMatch: false },
];

const CHINH_SACH_VUNG = [
  {
    from: { element: { type: 'goc' } },
    allow: {
      to: { element: { type: ['app', 'core', 'shared', 'layout', 'feature', 'testing', 'goc'] } },
    },
  },
  {
    from: { element: { type: 'testing' } },
    allow: { to: { element: { type: ['app', 'core', 'shared', 'layout', 'feature', 'testing'] } } },
  },
  {
    from: { element: { type: 'app' } },
    allow: { to: { element: { type: ['core', 'shared', 'layout', 'feature', 'testing', 'app'] } } },
  },
  {
    from: { element: { type: 'core' } },
    allow: { to: { element: { type: ['core', 'testing'] } } },
  },
  {
    from: { element: { type: 'shared' } },
    allow: { to: { element: { type: ['core', 'shared', 'testing'] } } },
  },
  {
    from: { element: { type: 'layout' } },
    allow: { to: { element: { type: ['core', 'shared', 'layout', 'testing'] } } },
  },
  {
    from: { element: { type: 'feature' } },
    allow: {
      to: {
        element: { type: 'feature', captured: { module: '{{ from.element.captured.module }}' } },
      },
    },
  },
  {
    from: { element: { type: 'feature' } },
    allow: { to: { element: { type: ['core', 'shared', 'testing'] } } },
  },
];

// --- Quy tắc đặt tên (DT-NG-05): camelCase (hậu tố `$` cho Observable), UPPER_SNAKE cho hằng cấp module.
const DAT_TEN = [
  {
    selector: [
      'variable',
      'function',
      'parameter',
      'method',
      'accessor',
      'classProperty',
      'parameterProperty',
    ],
    format: null,
    leadingUnderscore: 'forbid',
    custom: { regex: '^[a-z][a-zA-Z0-9]*\\$?$', match: true },
  },
  {
    selector: 'variable',
    modifiers: ['const', 'global'],
    format: null,
    custom: { regex: '^([a-z][a-zA-Z0-9]*\\$?|[A-Z][A-Z0-9]*(_[A-Z0-9]+)*)$', match: true },
  },
  {
    selector: 'classProperty',
    modifiers: ['static', 'readonly'],
    format: null,
    custom: { regex: '^([a-z][a-zA-Z0-9]*\\$?|[A-Z][A-Z0-9]*(_[A-Z0-9]+)*)$', match: true },
  },
  { selector: 'typeLike', format: ['PascalCase'] },
  { selector: 'interface', format: ['PascalCase'], custom: { regex: '^I[A-Z]', match: false } },
  { selector: 'enumMember', format: ['PascalCase', 'UPPER_CASE'] },
  { selector: ['objectLiteralProperty', 'typeProperty', 'objectLiteralMethod'], format: null },
  { selector: 'import', format: null },
];

export default defineConfig([
  {
    ignores: [
      'dist/**',
      '.angular/**',
      'node_modules/**',
      'coverage/**',
      'playwright-report/**',
      'test-results/**',
      'src/app/core/api/api.generated.ts',
    ],
  },

  // Script Node (.mjs) và tệp cấu hình JS.
  {
    files: ['**/*.mjs', 'eslint.config.js'],
    extends: [eslint.configs.recommended],
    languageOptions: {
      sourceType: 'module',
      globals: {
        process: 'readonly',
        console: 'readonly',
        URL: 'readonly',
      },
    },
  },

  // Mã TypeScript trong src/ (có kiểu).
  {
    files: ['src/**/*.ts'],
    extends: [
      eslint.configs.recommended,
      tseslint.configs.recommendedTypeChecked,
      angular.configs.tsRecommended,
    ],
    processor: angular.processInlineTemplates,
    languageOptions: {
      parserOptions: {
        projectService: true,
        tsconfigRootDir: thuMucGoc,
      },
    },
    settings: {
      'boundaries/elements': PHAN_VUNG,
      'import/resolver': { node: { extensions: ['.ts', '.js', '.mjs', '.json'] } },
    },
    plugins: { boundaries },
    rules: {
      '@angular-eslint/component-class-suffix': 'error',
      '@angular-eslint/directive-class-suffix': 'error',
      '@angular-eslint/component-selector': [
        'error',
        { type: 'element', prefix: 'app', style: 'kebab-case' },
      ],
      '@angular-eslint/directive-selector': [
        'error',
        { type: 'attribute', prefix: 'app', style: 'camelCase' },
      ],
      '@angular-eslint/no-output-on-prefix': 'error',
      '@angular-eslint/prefer-standalone': 'error',
      '@angular-eslint/prefer-on-push-component-change-detection': 'error',
      '@angular-eslint/prefer-inject': 'error',
      '@typescript-eslint/naming-convention': ['error', ...DAT_TEN],
      'no-restricted-imports': ['error', CAM_TRONG_MA_UNG_DUNG],
      'no-console': 'error',
      'no-empty': 'error',
      'no-eval': 'error',
      'no-implied-eval': 'error',
      'no-new-func': 'error',
      'no-restricted-globals': [
        'error',
        ...['localStorage', 'sessionStorage', 'indexedDB', 'caches'].map((name) => ({
          name,
          message: 'KTF-AN-01: cấm lưu trữ phía trình duyệt.',
        })),
        ...['fetch', 'XMLHttpRequest'].map((name) => ({
          name,
          message:
            'KTF-HTTP-01: cấm fetch/XMLHttpRequest trực tiếp; dùng HttpClient trong *-api.service.ts.',
        })),
      ],
      'no-restricted-properties': [
        'error',
        ...['window', 'globalThis', 'self'].flatMap((object) =>
          ['localStorage', 'sessionStorage', 'indexedDB', 'caches'].map((property) => ({
            object,
            property,
            message: 'KTF-AN-01: cấm lưu trữ phía trình duyệt.',
          })),
        ),
        ...['window', 'globalThis', 'self'].flatMap((object) =>
          ['fetch', 'XMLHttpRequest'].map((property) => ({
            object,
            property,
            message: 'KTF-HTTP-01: cấm fetch/XMLHttpRequest trực tiếp.',
          })),
        ),
        { object: 'document', property: 'cookie', message: 'KTF-AN-01: cấm cookie do JS đặt.' },
        {
          object: 'navigator',
          property: 'serviceWorker',
          message: 'KTF-AN-01: cấm đăng ký service worker.',
        },
      ],
      'boundaries/no-unknown-files': 'error',
      'boundaries/dependencies': ['error', { default: 'disallow', policies: CHINH_SACH_VUNG }],
    },
  },

  // Cú pháp bị cấm theo loại tệp (cấu hình sau thay thế cấu hình trước nên mỗi loại liệt kê đủ).
  // Khối đầu áp cho mọi tệp không phải spec; các khối sau (hẹp hơn) khai báo lại đủ bộ cho tệp ngoại lệ.
  {
    files: ['src/app/**/*.ts'],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': ['error', ...phang(BO_CO_BAN)],
    },
  },
  {
    files: ['src/app/**/*.component.ts'],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': ['error', ...phang(BO_CO_BAN, CU_PHAP.subscribeTrongComponent)],
    },
  },
  {
    files: ['src/app/app.*.ts'],
    ignores: ['**/*.spec.ts', 'src/app/app.config.ts'],
    rules: {
      'no-restricted-syntax': ['error', ...phang(BO_CO_BAN, CU_PHAP.importTinhFeature)],
    },
  },
  {
    files: ['src/app/app.config.ts'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...phang(
          BO_CO_BAN.filter((nhom) => nhom !== CU_PHAP.provideToanUngDung),
          CU_PHAP.importTinhFeature,
        ),
      ],
    },
  },
  {
    files: ['src/app/**/*-api.service.ts', 'src/app/**/thong-diep-hub.service.ts'],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': ['error', ...phang(BO_API_SERVICE)],
    },
  },
  ...danhSachModule.map((tenModule) => ({
    files: [`src/app/features/${tenModule}/**/*-api.service.ts`],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': ['error', ...phang(BO_API_SERVICE, CU_PHAP_API_FEATURE(tenModule))],
    },
  })),
  {
    // Ngoại lệ KTF-HTTP-01: tệp i18n tĩnh được inject HttpClient; console.error cho khóa thiếu (KTF-LOI-05).
    files: ['src/app/core/ngon-ngu/ngon-ngu.service.ts'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...phang(BO_CO_BAN.filter((nhom) => nhom !== CU_PHAP.httpClient)),
      ],
      'no-console': ['error', { allow: ['error'] }],
    },
  },
  {
    files: ['src/app/**/problem-details.service.ts'],
    ignores: ['**/*.spec.ts'],
    rules: { 'no-console': ['error', { allow: ['error'] }] },
  },
  {
    // Ngoại lệ KTF-LOI-05: catchError chỉ trong interceptor và shared/store.
    files: ['src/app/**/*.interceptor.ts', 'src/app/shared/store/**/*.ts'],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...phang(BO_CO_BAN.filter((nhom) => nhom !== CU_PHAP.catchError)),
      ],
    },
  },
  {
    // Ngoại lệ KTF-ROUTE-03: guard/resolver được inject ActivatedRoute.
    files: ['src/app/**/*.guard.ts', 'src/app/**/*.resolver.ts'],
    ignores: ['**/*.spec.ts'],
    rules: {
      'no-restricted-syntax': [
        'error',
        ...phang(BO_CO_BAN.filter((nhom) => nhom !== CU_PHAP.activatedRoute)),
      ],
    },
  },

  // Template Angular.
  {
    files: ['src/**/*.html'],
    extends: [angular.configs.templateRecommended, angular.configs.templateAccessibility],
    rules: {
      '@angular-eslint/template/prefer-control-flow': 'error',
    },
  },

  // Test đơn vị/component (Vitest + Testing Library).
  {
    files: ['src/**/*.spec.ts'],
    extends: [vitest.configs.recommended, testingLibrary.configs['flat/angular']],
    rules: {
      'no-restricted-imports': ['error', CAM_TRONG_SPEC],
      'no-restricted-syntax': ['error', CU_PHAP.provideToanUngDung],
      'vitest/valid-title': ['error', { mustMatch: { it: ['^khi .+ thì .+$'] } }],
    },
  },

  // e2e Playwright (chưa có kịch bản ở GD2-FE-01).
  {
    files: ['e2e/**/*.ts'],
    extends: [tseslint.configs.recommended, playwright.configs['flat/recommended']],
  },
  {
    files: ['playwright.config.ts'],
    extends: [tseslint.configs.recommended],
  },
]);
