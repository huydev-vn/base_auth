// Kiểm thử tự động cho công cụ kiểm chứng của GD2-FE-01 (luật ESLint, kiem-tra-phu-thuoc, thứ tự cascade layer).
// Mỗi ca dựng vi phạm (fixture tạm) và khẳng định công cụ bắt được; ca đối chứng khẳng định mã hợp lệ không bị bắt.
// Chạy: `npm run test:cong-cu`. Fixture ESLint ghi tạm vào src/app (zz-kiem-thu*) và luôn được xóa khi kết thúc.
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { after, before, describe, it } from 'node:test';
import { fileURLToPath } from 'node:url';
import { ESLint } from 'eslint';
import {
  kiemTraNguon,
  kiemTraThuTu,
  THU_TU_LAYER,
  thuTuHieuLuc,
} from './kiem-tra-thu-tu-layer.mjs';

const thuMucGoc = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const thuMucApp = join(thuMucGoc, 'src', 'app');
const FEATURE_A = 'zz-kiem-thu-a';
const FEATURE_B = 'zz-kiem-thu-b';
const VUNG_TAM = 'zz-kiem-thu';

describe('thứ tự cascade layer', () => {
  it('khi đọc styles.css thật thì khai báo thứ tự layer đứng đầu tệp', () => {
    const css = readFileSync(join(thuMucGoc, 'src', 'styles.css'), 'utf8');
    assert.deepEqual(kiemTraNguon(css), []);
    assert.deepEqual(thuTuHieuLuc(css), THU_TU_LAYER);
  });

  it('khi khai báo @layer đứng sau layer đã tạo thì báo lỗi (tái hiện lỗi cũ)', () => {
    const css = `@layer theme{a{b:c}}@layer base{a{b:c}}@layer utilities{a{b:c}}@layer material{a{b:c}}@layer theme,base,material,components,utilities;`;
    assert.equal(kiemTraThuTu(css, 'x').length, 1);
    assert.equal(kiemTraNguon(`@import 'a' layer(theme);\n@layer theme, base;`).length, 1);
  });

  it('khi khai báo thứ tự đứng đầu thì CSS build hợp lệ', () => {
    const css = `@layer theme,base,material,components,utilities;@layer theme{a{b:c}}@layer utilities{a{b:c}}`;
    assert.deepEqual(kiemTraThuTu(css, 'x'), []);
  });
});

describe('kiem-tra-phu-thuoc', () => {
  const nap = (goiTin) => {
    const thuMuc = mkdtempSync(join(tmpdir(), 'kiem-tra-phu-thuoc-'));
    writeFileSync(join(thuMuc, 'package.json'), JSON.stringify(goiTin));
    const ketQua = spawnSync(
      process.execPath,
      [join(thuMucGoc, 'scripts', 'kiem-tra-phu-thuoc.mjs'), thuMuc],
      { encoding: 'utf8' },
    );
    rmSync(thuMuc, { recursive: true, force: true });
    return ketQua;
  };
  const hopLe = {
    dependencies: {
      '@angular/core': '22.3.0',
      '@angular/material': '22.3.0',
      '@angular/cdk': '22.3.0',
      '@angular/material-date-fns-adapter': '22.3.0',
    },
  };

  it('khi package.json hợp lệ thì đạt', () => {
    assert.equal(nap(hopLe).status, 0);
  });

  it('khi có primeng thì thất bại', () => {
    const kq = nap({ dependencies: { ...hopLe.dependencies, primeng: '20.0.0' } });
    assert.equal(kq.status, 1);
    assert.match(kq.stderr, /primeng/);
  });

  it('khi @angular/cdk lệch phiên bản @angular/core thì thất bại', () => {
    const kq = nap({ dependencies: { ...hopLe.dependencies, '@angular/cdk': '22.2.0' } });
    assert.equal(kq.status, 1);
    assert.match(kq.stderr, /@angular\/cdk/);
  });

  it('khi phiên bản dùng ^ hoặc ~ thì thất bại (TV-QT-03)', () => {
    for (const khoang of ['^2.9.1', '~7.8.0', '>=1.0.0', 'latest']) {
      const kq = nap({ dependencies: { ...hopLe.dependencies, tslib: khoang } });
      assert.equal(kq.status, 1, khoang);
      assert.match(kq.stderr, /tslib/);
    }
  });

  it('khi package.json thật của src/frontend thì đạt', () => {
    const kq = spawnSync(process.execPath, [join(thuMucGoc, 'scripts', 'kiem-tra-phu-thuoc.mjs')], {
      encoding: 'utf8',
    });
    assert.equal(kq.status, 0, kq.stderr);
  });
});

describe('luật ESLint (fixture tạm)', () => {
  let eslint;

  const tep = {
    // KTF-IMP-01: ranh giới giữa các vùng
    'a-sang-b': [
      `features/${FEATURE_A}/a-sang-b.ts`,
      `import { b } from '../${FEATURE_B}/b';\nexport const a = b;\n`,
    ],
    'core-sang-feature': [
      `core/${VUNG_TAM}/core-sang-feature.ts`,
      `import { b } from '../../features/${FEATURE_B}/b';\nexport const c = b;\n`,
    ],
    'shared-sang-feature': [
      `shared/${VUNG_TAM}/shared-sang-feature.ts`,
      `import { b } from '../../features/${FEATURE_B}/b';\nexport const s = b;\n`,
    ],
    'core-sang-layout': [
      `core/${VUNG_TAM}/core-sang-layout.ts`,
      `import { l } from '../../layout/${VUNG_TAM}/layout-goc';\nexport const c = l;\n`,
    ],
    // KTF-HTTP-01
    'httpclient-component': [
      `layout/${VUNG_TAM}/x.component.ts`,
      `import { HttpClient } from '@angular/common/http';\nimport { inject } from '@angular/core';\nexport class XComponent {\n  readonly http = inject(HttpClient);\n}\n`,
    ],
    'httpclient-store': [
      `core/${VUNG_TAM}/x.store.ts`,
      `import { HttpClient } from '@angular/common/http';\nimport { inject } from '@angular/core';\nexport class XStore {\n  readonly http = inject(HttpClient);\n}\n`,
    ],
    'httpclient-api-service': [
      `core/${VUNG_TAM}/x-api.service.ts`,
      `import { HttpClient } from '@angular/common/http';\nimport { inject } from '@angular/core';\nexport class XApiService {\n  readonly http = inject(HttpClient);\n}\n`,
    ],
    fetch: [`core/${VUNG_TAM}/dung-fetch.ts`, `export const f = () => fetch('x');\n`],
    xhr: [`core/${VUNG_TAM}/dung-xhr.ts`, `export const x = new XMLHttpRequest();\n`],
    'window-fetch': [
      `core/${VUNG_TAM}/dung-window-fetch.ts`,
      `export const f = () => window.fetch('x');\n`,
    ],
    // KTF-AN-01
    'local-storage': [
      `core/${VUNG_TAM}/dung-local.ts`,
      `export const v = localStorage.getItem('k');\n`,
    ],
    'window-session': [
      `core/${VUNG_TAM}/dung-session.ts`,
      `export const v = window.sessionStorage.length;\n`,
    ],
    cookie: [`core/${VUNG_TAM}/dung-cookie.ts`, `export const v = document.cookie;\n`],
    'service-worker': [
      `core/${VUNG_TAM}/dung-sw.ts`,
      `export const v = navigator.serviceWorker;\n`,
    ],
    authorization: [
      `core/${VUNG_TAM}/dung-authorization.ts`,
      `export const h = { Authorization: 'x' };\nexport const k = 'Authorization';\n`,
    ],
    'url-tuyet-doi': [
      `core/${VUNG_TAM}/dung-url.ts`,
      `export const u = 'https://example.com/x';\n`,
    ],
    // KTF-LOI-05
    'console-log': [`core/${VUNG_TAM}/dung-log.ts`, `export const f = () => console.log('x');\n`],
    'console-error-ngoai-le': [
      `core/${VUNG_TAM}/dung-error.ts`,
      `export const f = () => console.error('x');\n`,
    ],
    'console-error-hop-le': [
      `core/${VUNG_TAM}/problem-details.service.ts`,
      `export const f = () => console.error('x');\n`,
    ],
    'catch-rong': [
      `core/${VUNG_TAM}/catch-rong.ts`,
      `export function f(): void {\n  try {\n    g();\n  } catch {\n  }\n}\nfunction g(): void {\n  throw new Error('x');\n}\n`,
    ],
    'promise-catch-rong': [
      `core/${VUNG_TAM}/promise-catch-rong.ts`,
      `export const f = (p: Promise<void>) => p.catch(() => {});\n`,
    ],
    'subscribe-error-rong': [
      `core/${VUNG_TAM}/subscribe-error-rong.ts`,
      `import { of } from 'rxjs';\nexport const f = () => of(1).subscribe({ error: () => {} });\n`,
    ],
    'subscribe-tham-so-loi-rong': [
      `core/${VUNG_TAM}/subscribe-tham-so-loi-rong.ts`,
      `import { of } from 'rxjs';\nexport const f = () => of(1).subscribe(() => undefined, () => {});\n`,
    ],
    'catcherror-service': [
      `core/${VUNG_TAM}/x.service.ts`,
      `import { catchError, EMPTY, of } from 'rxjs';\nexport const f = () => of(1).pipe(catchError(() => EMPTY));\n`,
    ],
    'catcherror-interceptor': [
      `core/${VUNG_TAM}/x.interceptor.ts`,
      `import { catchError, throwError, of } from 'rxjs';\nexport const f = () => of(1).pipe(catchError((e: unknown) => throwError(() => e)));\n`,
    ],
    // KTF-AN-03, AN-06
    eval: [`core/${VUNG_TAM}/dung-eval.ts`, `export const f = (s: string) => eval(s);\n`],
    'new-function': [
      `core/${VUNG_TAM}/dung-new-function.ts`,
      `export const f = (s: string) => new Function(s);\n`,
    ],
    'set-timeout-chuoi': [
      `core/${VUNG_TAM}/dung-set-timeout.ts`,
      `export const f = () => setTimeout('alert(1)', 0);\n`,
    ],
    'inner-html': [
      `core/${VUNG_TAM}/dung-inner-html.ts`,
      `export const f = (e: HTMLElement, s: string) => { e.innerHTML = s; };\n`,
    ],
    bypass: [
      `core/${VUNG_TAM}/dung-bypass.ts`,
      `import { DomSanitizer } from '@angular/platform-browser';\nexport const f = (d: DomSanitizer, s: string) => d.bypassSecurityTrustHtml(s);\n`,
    ],
    // KTF-HTTP-10, KTF-ROUTE-03
    retry: [
      `core/${VUNG_TAM}/dung-retry.ts`,
      `import { of, retry } from 'rxjs';\nexport const f = () => of(1).pipe(retry(2));\n`,
    ],
    'activated-route-component': [
      `layout/${VUNG_TAM}/route.component.ts`,
      `import { inject } from '@angular/core';\nimport { ActivatedRoute } from '@angular/router';\nexport class RouteComponent {\n  readonly r = inject(ActivatedRoute);\n}\n`,
    ],
    'activated-route-guard': [
      `core/${VUNG_TAM}/route.guard.ts`,
      `import { inject } from '@angular/core';\nimport { ActivatedRoute } from '@angular/router';\nexport const g = () => inject(ActivatedRoute);\n`,
    ],
    // KTF-IMP-04 theo module
    'api-sai-module': [
      `features/${FEATURE_A}/y-api.service.ts`,
      `export const duongDan = '/api/v1/${FEATURE_B}/x';\n`,
    ],
    'api-dung-module': [
      `features/${FEATURE_A}/z-api.service.ts`,
      `export const duongDan = '/api/v1/${FEATURE_A}/x';\n`,
    ],
    'api-ngoai-service': [
      `core/${VUNG_TAM}/duong-dan.ts`,
      `export const duongDan = '/api/v1/x/y';\n`,
    ],
    // KTF-CMP-01
    'decorator-cu': [
      `layout/${VUNG_TAM}/cu.component.ts`,
      `import { Input } from '@angular/core';\nexport class CuComponent {\n  @Input() x = 1;\n}\n`,
    ],
  };

  before(async () => {
    // Dựng thư mục feature tạm TRƯỚC khi nạp cấu hình để luật API theo module được sinh cho chúng.
    const goc = (tuongDoi) => join(thuMucApp, tuongDoi);
    for (const thuMuc of [
      `features/${FEATURE_A}`,
      `features/${FEATURE_B}`,
      `core/${VUNG_TAM}`,
      `shared/${VUNG_TAM}`,
      `layout/${VUNG_TAM}`,
    ]) {
      mkdirSync(goc(thuMuc), { recursive: true });
    }
    writeFileSync(goc(`features/${FEATURE_B}/b.ts`), 'export const b = 1;\n');
    writeFileSync(goc(`layout/${VUNG_TAM}/layout-goc.ts`), 'export const l = 1;\n');
    for (const [duongDan, noiDung] of Object.values(tep)) {
      writeFileSync(goc(duongDan), noiDung);
    }
    eslint = new ESLint({ cwd: thuMucGoc });
  });

  after(() => {
    for (const thuMuc of [
      `features/${FEATURE_A}`,
      `features/${FEATURE_B}`,
      `core/${VUNG_TAM}`,
      `shared/${VUNG_TAM}`,
      `layout/${VUNG_TAM}`,
    ]) {
      rmSync(join(thuMucApp, thuMuc), { recursive: true, force: true });
    }
  });

  async function loiCua(khoa) {
    const [duongDan] = tep[khoa];
    const [ketQua] = await eslint.lintFiles([join(thuMucApp, duongDan)]);
    return ketQua.messages.map((m) => `${m.ruleId ?? 'loi-cu-phap'}: ${m.message}`);
  }

  async function phaiBat(khoa, mau) {
    const loi = await loiCua(khoa);
    assert.ok(
      loi.some((dong) => mau.test(dong)),
      `Ca "${khoa}" phải bị bắt bởi ${mau}; thực tế:\n${loi.join('\n') || '(không lỗi)'}`,
    );
  }

  async function khongBat(khoa, mau) {
    const loi = await loiCua(khoa);
    assert.ok(
      !loi.some((dong) => mau.test(dong)),
      `Ca "${khoa}" không được bị bắt bởi ${mau}; thực tế:\n${loi.join('\n')}`,
    );
  }

  const CAC_CA_BAT = [
    ['a-sang-b', /boundaries\/dependencies/],
    ['core-sang-feature', /boundaries\/dependencies/],
    ['shared-sang-feature', /boundaries\/dependencies/],
    ['core-sang-layout', /boundaries\/dependencies/],
    ['httpclient-component', /KTF-HTTP-01/],
    ['httpclient-store', /KTF-HTTP-01/],
    ['fetch', /no-restricted-globals.*KTF-HTTP-01/],
    ['xhr', /no-restricted-globals.*KTF-HTTP-01/],
    ['window-fetch', /no-restricted-properties.*KTF-HTTP-01/],
    ['local-storage', /no-restricted-globals.*KTF-AN-01/],
    ['window-session', /no-restricted-properties.*KTF-AN-01/],
    ['cookie', /no-restricted-properties.*KTF-AN-01/],
    ['service-worker', /no-restricted-properties.*KTF-AN-01/],
    ['authorization', /KTF-AN-01: cấm header Authorization/],
    ['url-tuyet-doi', /KTF-AN-02/],
    ['console-log', /no-console/],
    ['console-error-ngoai-le', /no-console/],
    ['catch-rong', /no-empty/],
    ['promise-catch-rong', /KTF-LOI-05/],
    ['subscribe-error-rong', /KTF-LOI-05/],
    ['subscribe-tham-so-loi-rong', /KTF-LOI-05/],
    ['catcherror-service', /KTF-LOI-05/],
    ['eval', /no-eval/],
    ['new-function', /no-new-func/],
    ['set-timeout-chuoi', /no-implied-eval/],
    ['inner-html', /KTF-AN-06/],
    ['bypass', /KTF-AN-06/],
    ['retry', /KTF-HTTP-10/],
    ['activated-route-component', /KTF-ROUTE-03/],
    ['api-sai-module', new RegExp(`KTF-IMP-04: feature ${FEATURE_A}`)],
    ['api-ngoai-service', /KTF-IMP-04/],
    ['decorator-cu', /KTF-CMP-01/],
  ];

  for (const [khoa, mau] of CAC_CA_BAT) {
    it(`khi vi phạm "${khoa}" thì ESLint báo lỗi ${mau.source}`, async () => {
      await phaiBat(khoa, mau);
    });
  }

  const CAC_CA_DOI_CHUNG = [
    ['httpclient-api-service', /KTF-HTTP-01/],
    ['console-error-hop-le', /no-console/],
    ['catcherror-interceptor', /KTF-LOI-05/],
    ['activated-route-guard', /KTF-ROUTE-03/],
    ['api-dung-module', /KTF-IMP-04/],
  ];

  for (const [khoa, mau] of CAC_CA_DOI_CHUNG) {
    it(`khi mã hợp lệ "${khoa}" thì ESLint không báo ${mau.source}`, async () => {
      await khongBat(khoa, mau);
    });
  }
});
