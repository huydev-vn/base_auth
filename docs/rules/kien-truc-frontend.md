# Kiến trúc frontend

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-KIEN-TRUC-FE |
| Phiên bản | 1.3 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | `src/frontend/` của base_auth và mọi dự án tạo từ template |
| Dẫn chiếu | [`dat-ten.md`](./dat-ten.md), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md), [`api.md`](./api.md), [`kien-truc-backend.md`](./kien-truc-backend.md), [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md), ADR-0006, 0014, 0015, 0017 ([`docs/adr/`](../adr/README.md)) |

## 0. Cách đọc

- Mã luật `KTF-<NHÓM>-<SỐ>`; reviewer trích mã khi từ chối. **BẮT BUỘC**: vi phạm không merge. **KC** = tiêu chí kiểm chứng đạt/không đạt; công cụ dựng ở `GD2-FE-01`, `GD4-FE-01`, trước đó reviewer kiểm thủ công theo KC. Tổng hợp công cụ: KTF-TEST-05.
- Phân vai: tài liệu này = cấu trúc, luồng dữ liệu, ai import ai; `dat-ten.md` = cách viết tên; ADR-0015 = thư viện/ba tầng trạng thái/cấm web storage; `api.md` = hành vi HTTP máy chủ.
- `<module-kebab>` = kebab module thuộc tập M (từ điển mục 9.1); `<khai-niem>` = kebab khái niệm từ điển; vùng ∈ {`core`, `shared`, `layout`, `features`}. Thư viện thành phần giao diện: Angular Material + `@angular/cdk` (ADR-0014, QD-026); cấm `primeng`, `@primeuix/*`, `@primeng/*`, `tailwindcss-primeui`.
- Tên chưa có trong từ điển ghi "(chờ từ điển, mục 14 dòng N)"; chỉ dùng trong mã sau khi từ điển bổ sung.

## 1. Quyết định kiến trúc

- **ADR-FE-01 — SPA Angular 22 standalone, zoneless, signals, OnPush; không SSR.** Component standalone + OnPush; không zone.js; trạng thái hiển thị là signal. Cấm SSR/prerender/hydration (`@angular/ssr`, `@angular/platform-server`), cấm API phụ thuộc zone (`NgZone.run`, `detectChanges` để vá); thư viện bên thứ ba phải tương thích zoneless.
- **ADR-FE-02 — Bốn vùng `core`/`shared`/`layout`/`features`** dưới `src/app/`, kiểm bằng `eslint-plugin-boundaries` (MIT) mức `error` (mục 3). Mỗi `features/<module-kebab>` ứng một module backend; feature không biết feature khác. Loại: chia theo loại kỹ thuật; Nx.
- **ADR-FE-03 — Trạng thái bằng signal + SignalStore `@ngrx/signals`** (ADR-0015, mục 5). Cấm `@ngrx/store|effects|entity`, `@ngxs/*`, `@tanstack/*-query*`, `BehaviorSubject`/`ReplaySubject` giữ trạng thái. `GD2-FE-01`, `GD4-FE-01` chờ ADR-0015 được duyệt.
- **ADR-FE-04 — Gọi máy chủ qua `<KhaiNiem>ApiService` dùng `HttpClient`; kiểu sinh từ OpenAPI; không `httpResource`.**
  1. Mọi request tới `/api/`, `/bff/` đi qua đúng một `<KhaiNiem>ApiService` (DT-NG-03): nơi duy nhất dựng đường dẫn, query, `HttpContext` (idempotency key, correlation ID), khai báo kiểu; trả `Observable<T>`.
  2. Đọc trong store: `rxMethod` + `switchMap`. Đọc chỉ một component dùng: `rxResource` bọc phương thức ApiService (KTF-TT-04).
  3. Cấm `httpResource` (phá KTF-IMP-04).
  4. Kiểu chỉ lấy từ `src/app/core/api/api.generated.ts` (từ `/openapi/v1.json`, DT-NG-04); công cụ chỉ sinh kiểu, ApiService viết tay. Nếu ADR công cụ sinh mã (`tien-do.md` 1.3.4) chọn sinh cả client thì sửa ADR-FE-04 và mục 6 trước `GD2-FE-01`.
- **ADR-FE-05 — Xác thực hoàn toàn qua BFF** (ADR-0006): chỉ làm việc với origin BFF; cookie `__Host-<maduan>-bff` HttpOnly do BFF quản lý; frontend không thấy/giữ/gửi token, không thư viện OIDC, không header `Authorization`. Đăng nhập/đăng xuất là điều hướng toàn trang (`/bff/login`, `POST /bff/logout`). Danh sách khóa web storage được phép **rỗng** (KTF-AN-01).
- **ADR-FE-06 — Angular Material + `@angular/cdk` + Tailwind CSS v4 (ADR-0014, QD-026).** Tailwind cho bố cục và tiện ích; theme Material cấu hình bằng token, token Tailwind lấy từ cùng bộ giá trị màu/khoảng cách (một nguồn sự thật); cdk cho hành vi không giao diện. Feature dùng trực tiếp thành phần Material cho ô nhập, nút, bảng đơn giản; thành phần thiếu (chọn-trong-cây đơn vị, bộ lọc theo cột, ô tải tệp có tiến trình) dựng một lần ở `shared/` từ cdk và Material (KTF-CAU-03), feature bắt buộc dùng. Cấm thư viện thành phần thứ hai và gói PrimeNG khi chưa có ADR; phiên bản `@angular/material`, `@angular/cdk` bằng phiên bản `@angular/core`.
- **ADR-FE-07 — Đa ngôn ngữ lúc chạy bằng `@jsverse/transloco`**, `vi` (mặc định) và `en`, JSON theo DT-I18N-01, đổi ngôn ngữ không tải lại trang. Cấm `@angular/localize`.
- **ADR-FE-08 — Phân phối frontend dùng chung chờ CH-18.** Tới khi có ADR phân phối, `src/frontend` là một ứng dụng Angular; mục 2, 3 sửa cùng PR với ADR đó.

## 2. Cấu trúc thư mục

**KTF-CAU-01 (BẮT BUỘC) — Cây `src/frontend`** (vị trí: KTB-CAU-01; `client/` chuyển vào và đổi tên theo DT-NG-01 ở `GD2-FE-01`):

```text
src/frontend/
├── angular.json            # inlineCritical tắt (KTF-AN-04); autoCsp false (KTF-AN-03)
├── package.json            # script: start, build, lint, test, test:tz, e2e, audit (tên script audit chốt ở GD2-FE-01, NTLV-CAM-03)
├── tsconfig*.json          # không có "paths" (KTF-IMP-05)
├── eslint.config.js, .prettierrc, .prettierignore
├── playwright.config.ts    # baseURL = origin BFF; retries 0; timeout theo NTLV-CAM-02
├── scripts/                # kiem-tra-tu-dien.mjs; script sinh api.generated.ts
├── public/i18n/            # vi.json, en.json (họ A2, B1-B3); <module-kebab>/{vi,en}.json (họ A1)
├── e2e/                    # dang-nhap.fixture.ts; <module-kebab>/<slice-kebab>.spec.ts, <loai-giao-dien>-<khai-niem>.page-object.ts
└── src/
    ├── index.html, main.ts, styles.css, i18n.spec.ts, routes.spec.ts
    ├── testing/            # máy chủ MSW, hàm render dùng chung
    └── app/                # app.component.*, app.config.ts, app.routes.ts, core/, shared/, layout/, features/<module-kebab>/ (8 module hệ thống: dinh-danh, phan-quyen, to-chuc, nhat-ky, cau-hinh, thong-bao, tep-tin, tac-vu-nen)
```

Cấm tệp barrel (`index.ts`, `public-api.ts`).
*KC:* `kiem-tra-tu-dien.mjs` (DT-NG-01, DT-NG-02); `boundaries/no-unknown-files`; `BaseAuth.ArchitectureTests` (KTB-CAU-01) kiểm tồn tại `angular.json`, `package.json`, `e2e/`.

**KTF-CAU-02 (BẮT BUỘC) — `core`:** chỉ thành phần có đúng một thể hiện toàn ứng dụng hoặc mọi vùng dùng. Danh sách đóng; thêm mục phải sửa bảng bằng PR tài liệu trước:

| Thư mục | Thành phần |
|---|---|
| `core/api/` | `api.generated.ts`, `ma-loi-quyen-han-gia-tri.generated.json` (sinh, không sửa tay); `paged-result.model.ts` (`PagedResult<T>`, API-10); `problem-details.model.ts` |
| `core/http/` | `correlation-id.interceptor.ts`, `idempotency-key.interceptor.ts`, `concurrency-token.interceptor.ts`, `concurrency-token.service.ts`, `bff-session.interceptor.ts` |
| `core/problem-details/` | `problem-details.interceptor.ts`, `problem-details.service.ts` (`ProblemDetailsService`, cài `ErrorHandler`) |
| `core/chu-the-hien-tai/` | `ChuTheHienTaiStore`, `ChuTheHienTaiApiService`, `chuTheHienTaiGuard`, `.handlers.ts` |
| `core/quyen-han/` | `coQuyenHanGuard`, `CoQuyenHanDirective` |
| `core/muc-menu/` | `MucMenuStore`, `MucMenuApiService`, `.handlers.ts` |
| `core/ngon-ngu/` | `NgonNguService` (loader, missing handler, đổi ngôn ngữ), `TieuDeService` (`TitleStrategy`), `HoSoNguoiDungCuaToiApiService`, `.handlers.ts` |
| `core/thoi-diem/` | `DinhDangThoiDiemPipe`, `DinhDangNgayPipe` |
| `core/thong-diep/` | `ThongDiepStore`, `ThongDiepHubService`, `ThongDiepCuaToiApiService`, `.handlers.ts` |
| `core/trang-tu-choi-truy-cap/`, `core/trang-khong-tim-thay/` | `TrangTuChoiTruyCapComponent`, `TrangKhongTimThayComponent` |

Tên khái niệm module cụ thể (`ThongDiep`, `HoSoNguoiDungCuaToi`, `MucMenu`) chỉ nằm trong `core` khi có trong bảng.
*KC:* thủ công — từ chối thư mục/tệp `core/` ngoài bảng; KTF-IMP-04 chặn `core` gọi endpoint ngoài danh sách.

**KTF-CAU-03 (BẮT BUỘC) — `shared`:** thành phần được **ít nhất hai feature** dùng hoặc `GD4-FE-03` chỉ định; mỗi thành phần một thư mục `shared/<ten-kebab>/`; không giữ trạng thái giữa hai lần dùng (không store `providedIn: 'root'`), không biết route feature. Thành phần có gọi API giữ ApiService trong cùng thư mục; feature dùng lại, không viết ApiService thứ hai (KTF-HTTP-02).

| Thành phần | Tên | API |
|---|---|---|
| Hộp thoại xác nhận (`Xoa`, `Khoa`, `ThuHoi`, `HuyKichHoat`, `DatLaiMfa`, `DatLaiMatKhau`; DoD-MH 8) | `HopThoaiXacNhanComponent` | Không |
| Tải lên tệp + trạng thái quét | `BieuMauTaiLenTepComponent`, `TaiLenTepApiService` | `POST /api/v1/tep-tin/tep/tai-len`, `GET /api/v1/tep-tin/tep/{id}` |
| Hiển thị bí mật một lần (API key, client secret, recovery code) | `HopThoaiSecretComponent` | Không |
| Dữ liệu cá nhân đã che + nút xem đầy đủ theo quyền | `ChiTietDuLieuCaNhanComponent` | Không (feature truyền hàm `Lay`) |
| Bảng danh sách phân trang/sắp xếp/lọc gắn query string | (chờ từ điển, mục 14 dòng 1) | Không |
| Ô chọn đơn vị dạng cây | (chờ từ điển, dòng 2), `CayDonViApiService` | `GET /api/v1/to-chuc/cay-don-vi` |
| Ô chọn mục danh mục | (chờ từ điển, dòng 2), `DanhSachMucDanhMucApiService` | `LayDanhSach` mục danh mục CauHinh (đường dẫn chốt ở `GD3-CAUHINH-02`) |
| Hiển thị lỗi trường dưới ô nhập (KTF-LOI-03) | (chờ từ điển, dòng 2) | Không |
| Feature tùy biến SignalStore cho trạng thái gọi máy chủ (KTF-TT-03) | (chờ từ điển, dòng 3) trong `shared/store/` | Không |

*KC:* thủ công — từ chối thành phần `shared/` chỉ một feature import (trừ khi trong bảng); KTF-IMP-04; `providedIn: 'root'` chỉ trong `core` (ADR-0015).

**KTF-CAU-04 (BẮT BUỘC) — `layout`:** đúng 5 component, mỗi cái một thư mục: `khung-ung-dung/` (`KhungUngDungComponent`: đầu trang, menu, đường dẫn, `<router-outlet>`, cuối trang), `menu-dieu-huong/`, `dau-trang/` (tên hệ thống, chuyển ngôn ngữ, chuông thông điệp, menu tài khoản), `cuoi-trang/`, `duong-dan-dieu-huong/`. `layout` không gọi API, không ApiService; dữ liệu từ store `core` (`ChuTheHienTaiStore`, `MucMenuStore`, `ThongDiepStore`, `NgonNguService`). Đáp ứng từ rộng 360 px.
*KC:* `kiem-tra-tu-dien.mjs` (DT-NG-03); KTF-IMP-04 (không `/api/`, `/bff/`, `/hubs/`); KTF-HTTP-01; e2e `GD5-E2E-02` ở 360 × 640 không thanh cuộn ngang ở trang danh sách.

**KTF-CAU-05 (BẮT BUỘC) — Một feature:** mỗi module backend đúng một `features/<module-kebab>/`:

```text
features/phan-quyen/
├── phan-quyen.routes.ts            # export default Routes (KTF-ROUTE-02)
└── vai-tro/                        # một thư mục mỗi khái niệm có màn hình
    ├── vai-tro.model.ts            # bí danh kiểu từ api.generated.ts
    ├── vai-tro-api.service.ts (+ .spec.ts)   # mọi endpoint của khái niệm
    ├── vai-tro.handlers.ts         # handler MSW (DT-NG-09)
    ├── vai-tro.store.ts (+ .spec.ts)         # chỉ khi đạt KTF-TT-02
    └── danh-sach-vai-tro/ | bo-loc-vai-tro/ | chi-tiet-vai-tro/ | bieu-mau-vai-tro/   # mỗi component một thư mục (.ts, .html, .css, .spec.ts)
```

`features/dinh-danh/` có thêm `dang-nhap.routes.ts` (route công khai đăng nhập). Component ghép nhiều khái niệm đặt ở thư mục khái niệm chính.
*KC:* `kiem-tra-tu-dien.mjs` (DT-NG-02/03); thủ công — `*-api.service.ts`, `*.model.ts`, `*.store.ts`, `*.handlers.ts` nằm ngay dưới thư mục khái niệm, component trong thư mục riêng.

## 3. Vùng và luật import

**KTF-IMP-01 (BẮT BUỘC) — Ma trận import** (✓ được, ✗ cấm; "app" = `src/app/app.*.ts`):

| Từ \ Tới | app | core | shared | layout | feature cùng module | feature module khác |
|---|---|---|---|---|---|---|
| app | — | ✓ | ✓ | ✓ | ✓ chỉ `import()` động | ✓ chỉ `import()` động |
| core | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ |
| shared | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ |
| layout | ✗ | ✓ | ✓ | ✓ | ✗ | ✗ |
| features | ✗ | ✓ | ✓ | ✗ | ✓ | ✗ |

Feature cần dữ liệu module khác chỉ qua `shared` hoặc store/ApiService của `core`. Cấu hình: `boundaries/elements` (app mode `file`; core; shared; layout; `feature` pattern `src/app/features/*` capture `module`), `boundaries/no-unknown-files`, `boundaries/element-types` `default: 'disallow'` theo ma trận, mức `error`.
*KC:* `npm run lint`; nghiệm thu `GD2-FE-01`: trên nhánh thử, import `features/a`→`features/b`, `core`→`shared`, `shared`→`layout`, `layout`→`features` đều làm lint đỏ.

**KTF-IMP-02 (BẮT BUỘC)** — `app.routes.ts` nạp feature bằng `loadChildren`/`loadComponent` + `import()` động; không `src/app/app.*.ts` nào có import tĩnh từ `/features/`.
*KC:* `no-restricted-syntax` selector `ImportDeclaration[source.value=/\/features\//]` cho `src/app/app.*.ts`, `error`.

**KTF-IMP-03 (BẮT BUỘC) — Thư viện cấm import** dưới `src/`: `zone.js`; `@angular/ssr`, `@angular/platform-server`; `@angular/localize`; `@ngrx/store|effects|entity|component-store`, `@ngxs/*`, `@tanstack/*`, `@datorama/akita`, `@ngneat/elf`; `angular-oauth2-oidc`, `angular-auth-oidc-client`, `oidc-client-ts` và mọi thư viện OIDC/OAuth phía trình duyệt; `@ngx-translate/*`; `moment`, `dayjs`, `luxon` (dùng `date-fns`); `jquery`. Gói mới chỉ thêm khi có trong bảng thư viện ADR-0007 hoặc có ADR riêng (QD-013).
*KC:* ESLint `no-restricted-imports` (`paths`, `patterns`) `error`; job giấy phép npm `GD2-CI-01`; script kiểm `package.json` của ADR-0015.

**KTF-IMP-04 (BẮT BUỘC) — Đường dẫn API theo vùng.** Literal/template literal bắt đầu `/api/`, `/bff/`, `/hubs/` chỉ xuất hiện trong `*-api.service.ts` và `thong-diep-hub.service.ts`, giá trị thuộc phạm vi vùng:

| Vùng | Được phép |
|---|---|
| `features/<module-kebab>` | Chỉ `/api/v{n}/<module-kebab>/` của chính module |
| `core` | Danh sách đóng: `/bff/session`, `/bff/logout`, `/bff/login` (`ChuTheHienTaiApiService`; `/bff/login` là phương thức trả chuỗi URL điều hướng kèm `returnUrl` mã hóa, dùng bởi `chuTheHienTaiGuard`, `coQuyenHanGuard`, `bffSessionInterceptor`); `GET /api/v1/phan-quyen/cua-toi/quyen-han`; `GET /api/v1/phan-quyen/cua-toi/muc-menu` (`MucMenuApiService`); `GET`, `PUT /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung`; `/api/v1/thong-bao/cua-toi/thong-diep` và tài nguyên con; `/hubs/thong-bao` |
| `shared` | Danh sách đóng ở bảng KTF-CAU-03 |
| `layout`, app | Không có |

Feature cần endpoint của `core`/`shared` dùng ApiService đó qua import. URL luôn tương đối, không giao thức/tên máy (KTF-AN-02).
*KC:* ESLint `no-restricted-syntax` sinh trong `eslint.config.js` từ danh sách thư mục `features/` (thêm module không sửa cấu hình): mỗi `features/<m>` selector `Literal[value=/^\/api\/(?!v[0-9]+\/<m>\/)/]` và `TemplateElement[value.raw=…]` `error`; `core`, `shared` regex từ danh sách đóng; `layout`/app cấm mọi literal đó; cấm literal `/bff/`, `/hubs/` ngoài `core`.

**KTF-IMP-05 (BẮT BUỘC) — Import tương đối, không alias.** `tsconfig.json` không có `compilerOptions.paths`; import tương đối không ghi phần mở rộng. `eslint.config.js` bắt buộc đặt `settings['import/resolver'] = { node: { extensions: ['.ts', '.js', '.mjs', '.json'] } }` cùng khối với `boundaries/elements`. `eslint-import-resolver-node` (MIT) thêm vào `devDependencies` nếu chưa có.
*KC:* `kiem-tra-tu-dien.mjs` thất bại nếu `tsconfig*.json` có `paths`; test cấu hình Vitest: `extensions` chứa `.ts`; nghiệm thu `GD2-FE-01`: import tương đối không phần mở rộng từ `features/a/…` tới `.ts` của `features/b/…` làm lint đỏ bởi `boundaries/element-types` (lint xanh = nghiệm thu thất bại).

## 4. Component

**KTF-CMP-01 (BẮT BUỘC) — Standalone, OnPush, signal API.** Mọi component:
- standalone (không `standalone: false`, không `@NgModule`);
- `changeDetection: ChangeDetectionStrategy.OnPush` khai báo tường minh;
- dùng `input()`, `input.required()`, `output()`, `model()`, `viewChild()`, `viewChildren()`, `contentChild()`, `contentChildren()`; cấm `@Input`, `@Output`, `@ViewChild(ren)`, `@ContentChild(ren)`, `@HostBinding`, `@HostListener` (dùng `host`);
- inject bằng `inject()`, không tham số constructor;
- control flow `@if`, `@for` (có `track`), `@switch`; cấm `*ngIf`, `*ngFor`, `*ngSwitch`, `ngClass`, `ngStyle` (dùng `[class.x]`, `[style.x]`).

*KC:* angular-eslint `error` (`prefer-standalone`, `prefer-on-push-component-change-detection`, `template/prefer-control-flow`, `prefer-inject`; tên rule xác minh ở `GD2-FE-01`); `no-restricted-syntax` selector `Decorator[expression.callee.name=/^(Input|Output|ViewChild|ViewChildren|ContentChild|ContentChildren|HostBinding|HostListener|NgModule)$/]`.

**KTF-CMP-02 (BẮT BUỘC) — Zoneless.** Cấm import `NgZone`; cấm gọi `detectChanges()`, `markForCheck()`, `ApplicationRef.tick()` trong mã ứng dụng. Giá trị trong template là signal, `computed`, input signal hoặc hằng; Observable chuyển thành signal (`toSignal`, `rxMethod`, `rxResource`) trước khi vào template. Cấm `async` pipe trên Observable tự tạo trong component.
*KC:* `no-restricted-imports` cấm `NgZone`; `no-restricted-syntax` selector `CallExpression[callee.property.name=/^(detectChanges|markForCheck|tick)$/]` cho `src/app/**/*.ts` **trừ** `**/*.spec.ts`; test chạy với `provideZonelessChangeDetection()` (KTF-TEST-01).

**KTF-CMP-03 (BẮT BUỘC) — Phân vai.**
- `Trang…`, `DanhSach…`, `ChiTiet…` (cấp route): nhận tham số route qua input (KTF-ROUTE-03), lấy dữ liệu từ store hoặc `rxResource`; không nhận dữ liệu nghiệp vụ qua input từ cha.
- `BieuMau…`, `BoLoc…`, `HopThoai…` và component `shared/`: nhận qua `input()`, phát qua `output()` (tên quá khứ, DT-NG-05), không inject store feature. Ngoại lệ: `BieuMau…` inject store của chính khái niệm khi là route riêng (`/phan-quyen/vai-tro/tao`).
- Logic không thuộc giao diện (dựng request, ánh xạ, quy tắc hiển thị theo quyền) nằm trong store, ApiService hoặc `computed`, không trong template.

*KC:* thủ công — `BoLoc…`, `HopThoai…`, `shared/` không có `inject(<X>Store)`; component cấp route không có `input()` kiểu DTO.

**KTF-CMP-04 (BẮT BUỘC)** — `effect()` chỉ đồng bộ ra thứ không phải signal (DOM ngoài template, thư viện thứ ba, `document.documentElement.lang`). Cấm `effect()` gán signal khác (dùng `computed`/`linkedSignal`) hoặc gọi API (dùng `rxMethod`/`rxResource`).
*KC:* thủ công — thân `effect()` không gọi `.set(`/`.update(`, không gọi ApiService.

**KTF-CMP-05 (BẮT BUỘC) — Biểu mẫu theo DT-NG-08.** Reactive forms (`NonNullableFormBuilder`); cấm `ngModel`; cấm Signal Forms tới khi ổn định (hết nhãn experimental/developer preview) và tài liệu được sửa. Validator client chỉ hướng dẫn nhập (bắt buộc, độ dài tối đa, định dạng), thông điệp từ khóa i18n; máy chủ luôn kiểm lại (NTLV-CAM-10); lỗi trường từ máy chủ gắn vào ô (KTF-LOI-03). Cấm sao chép quy tắc nghiệp vụ cần đọc dữ liệu (trùng mã, tách nhiệm vụ) sang client.
*KC:* `no-restricted-imports` cấm `FormsModule` và đường dẫn Signal Forms của `@angular/forms`; thủ công — DT-NG-08.

**KTF-CMP-06 (BẮT BUỘC) — Provider toàn ứng dụng chỉ trong `app.config.ts`:** `provideBrowserGlobalErrorListeners()`, zoneless (nếu chưa mặc định), `provideRouter(routes, withComponentInputBinding(), …)`, `provideHttpClient(withInterceptors([...]), withXsrfConfiguration({...}))` (KTF-HTTP-04), Transloco (KTF-I18N-01), `{ provide: ErrorHandler, useExisting: ProblemDetailsService }` (KTF-LOI-04), `{ provide: TitleStrategy, useExisting: TieuDeService }`, provider thư viện giao diện. Cấm component/route gọi `provideHttpClient`, `provideRouter`, `provideTransloco`.
*KC:* `no-restricted-syntax` selector `CallExpression[callee.name=/^(provideHttpClient|provideRouter|provideTransloco)$/]` mọi tệp trừ `app.config.ts` và `src/testing/`.

**KTF-CMP-07 (BẮT BUỘC) — TypeScript/Angular compiler.** `tsconfig.json`: `strict`, `noImplicitOverride`, `noPropertyAccessFromIndexSignature`, `noImplicitReturns`, `noFallthroughCasesInSwitch` đều `true`; `angularCompilerOptions`: `strictTemplates`, `strictInjectionParameters`, `strictInputAccessModifiers` `true`, `extendedDiagnostics` mọi chẩn đoán mức `error`. Build production 0 cảnh báo (NTLV-DOD-01 dòng 2); giữ budget scaffold (`initial` 500 kB cảnh báo/1 MB lỗi; `anyComponentStyle` 4 kB/8 kB); nâng budget phải có lý do đo được trong PR.
*KC:* CI đọc `tsconfig.json`; `npm run build` log không chứa `WARNING`/`▲ [WARNING]`.

## 5. Trạng thái

**KTF-TT-01 (BẮT BUỘC) — Ba tầng (ADR-0015):**

| Tầng | Công cụ | Vị trí | Cung cấp |
|---|---|---|---|
| Cục bộ | `signal`, `computed`, `linkedSignal`; `rxResource` (KTF-TT-04) | Trong component | — |
| Dùng chung trong feature | SignalStore `<KhaiNiem>Store` | `features/<module-kebab>/<khai-niem>/<khai-niem>.store.ts` | `providers` của route khái niệm (KTF-ROUTE-02); cấm `providedIn: 'root'` |
| Toàn ứng dụng | SignalStore | `core/`, đúng 3 store: `ChuTheHienTaiStore`, `MucMenuStore`, `ThongDiepStore` | `providedIn: 'root'` |

Cấm tầng thứ tư: không service giữ signal riêng thay store, không biến mức module (`let`) giữ trạng thái.
*KC:* ADR-0015 (`signalStore(` chỉ trong `*.store.ts`; `providedIn: 'root'` chỉ trong `src/app/core/`; `patchState` chỉ trong tệp store); `no-restricted-syntax` cấm `new BehaviorSubject`, `new ReplaySubject` trong `src/app/`; thủ công — không `@Injectable` ngoài `*.store.ts` có `signal(`/`WritableSignal` (ngoại lệ `ConcurrencyTokenService` giữ `Map`, KTF-HTTP-06).

**KTF-TT-02 (BẮT BUỘC) — Điều kiện tạo store feature:** khi và chỉ khi trạng thái được **≥ 2 component** đọc hoặc phải **sống qua điều hướng** giữa các route con của khái niệm. Tối đa một store mỗi khái niệm. Một component đọc thì dùng `rxResource`.
*KC:* thủ công — từ chối store chỉ inject ở một component.

**KTF-TT-03 (BẮT BUỘC) — Hình dạng store gọi máy chủ:**

| Thành phần | Kiểu | Áp dụng |
|---|---|---|
| `danhSach`, `soBanGhi` | `<KhaiNiem>TomTatDto[]`, `number` | store có `layDanhSach` |
| `page`, `pageSize`, `sort`, `q`, tham số lọc | trùng tên/kiểu query API (DT-API-04, API-09) | store có `layDanhSach` |
| `<khaiNiem>` (ví dụ `vaiTro`) | `<KhaiNiem>Dto \| null` | store có `lay` |
| cờ đang chờ đọc | `boolean` — tên (chờ từ điển, mục 14 dòng 4) | mọi store gọi máy chủ |
| `loi` | `ProblemDetails \| null` | mọi store gọi máy chủ |

- Cờ, `loi` và `rxMethod` chuẩn (đặt cờ, `switchMap` gọi ApiService, ghi kết quả hoặc ghi `loi` + gọi `ProblemDetailsService.handleError`) do **một** feature tùy biến SignalStore ở `shared/store/` cung cấp (tên: mục 14 dòng 3); mọi store dùng, không tự viết lại (NTLV-CAM-11). Ghi `loi` và chuyển `ProblemDetailsService` là xử lý, không phải nuốt lỗi (NTLV-CAM-07); dòng `rxMethod` không bị kết thúc bởi lỗi.
- Đọc: `layDanhSach()`, `lay(id)`; phương thức đổi tham số đặt tham số rồi kích hoạt `layDanhSach` (tên `capNhat…`, DT-NG-05).
- Ghi: `tao(command, idempotencyKey)`, `capNhat(id, request)`, `xoa(id)` và động từ chuẩn khác của slice; hàm `async` gọi `firstValueFrom(api.<…>())`, **cấm** `switchMap`/`rxMethod` (ADR-0015 QĐ 3); thành công thì gọi lại `layDanhSach()`/`lay(id)` (lấy `ETag` mới, KTF-HTTP-06) rồi trả kết quả; thất bại thì `Promise` từ chối với lỗi đã chuẩn hóa (KTF-LOI-01), component khởi phát xử lý theo KTF-LOI-02.
- Trạng thái chỉ đổi bằng `patchState` trong store; bật chế độ bảo vệ trạng thái `@ngrx/signals` (ADR-0015 QĐ 2).

*KC:* Vitest từng store (KTF-TEST-02); thủ công — mọi store gọi máy chủ dùng feature `shared/store/` và có đúng thành phần của bảng.

**KTF-TT-04 (BẮT BUỘC) — Đọc cục bộ bằng `rxResource`:** component cấp route đọc dữ liệu không component khác cần dùng `rxResource` (`params` là signal input route, `stream` gọi ApiService). Cấm `subscribe` trong component. Điều kiện: `rxResource` hết nhãn experimental ở Angular 22.x (xác minh ghi vào báo cáo `GD2-FE-01`); nếu còn, thay bằng "tạo `<KhaiNiem>Store` theo KTF-TT-03" và sửa tài liệu trong PR `GD2-FE-01`.
*KC:* `no-restricted-syntax` selector `CallExpression[callee.property.name='subscribe']` cho `*.component.ts`; thủ công — mọi `rxResource` gọi ApiService.

**KTF-TT-05 (BẮT BUỘC) — Store toàn ứng dụng:**

| Store | Trạng thái | Nạp khi | Xóa khi |
|---|---|---|---|
| `ChuTheHienTaiStore` | đã xác thực hay chưa; chủ thể từ `/bff/session`; permission code từ `GET /api/v1/phan-quyen/cua-toi/quyen-han` | lần đầu guard chạy (KTF-QH-02); nạp lại permission code khi `403` mã `HeThong.QuyenHan.TuChoiTruyCap` (KTF-QH-04) | đăng xuất (tải lại trang) |
| `MucMenuStore` | cây menu từ `GET /api/v1/phan-quyen/cua-toi/muc-menu` | sau khi `ChuTheHienTaiStore` xác nhận đã xác thực; nạp lại cùng permission code | đăng xuất |
| `ThongDiepStore` | số chưa đọc; trạng thái kết nối hub | sau khi đã xác thực; cập nhật khi hub đẩy hoặc feature thong-bao đánh dấu đã đọc | đăng xuất |

Không store giữ dữ liệu cá nhân ngoài thông tin chủ thể hiển thị ở đầu trang.
*KC:* Vitest + MSW từng store (KTF-TEST-02); thủ công — đối chiếu bảng.

**KTF-TT-06 (BẮT BUỘC) — Dữ liệu cá nhân và bí mật không sống lâu hơn màn hình.** Giá trị "xem đầy đủ" của dữ liệu cá nhân và bí mật hiển thị một lần (API key, client secret, recovery code, khóa TOTP) chỉ nằm trong signal cục bộ của component hiển thị; cấm đưa vào store, log, query string, tiêu đề trang; đặt signal về `null` khi đóng hộp thoại.
*KC:* Vitest `HopThoaiSecretComponent`, `ChiTietDuLieuCaNhanComponent`: sau đóng, DOM và signal không còn giá trị; thủ công — không DTO chứa trường bí mật/đầy đủ trong `withState` của store nào.

## 6. Giao tiếp HTTP và API

**KTF-HTTP-01 (BẮT BUỘC)** — `inject(HttpClient)` chỉ trong `*-api.service.ts` và, ngoại lệ duy nhất, `core/ngon-ngu/ngon-ngu.service.ts` (tệp i18n tĩnh). Component, store, guard, directive, pipe, interceptor không inject `HttpClient`. Cấm `fetch`, `XMLHttpRequest` trực tiếp.
*KC:* `no-restricted-syntax` selector `CallExpression[callee.name='inject'][arguments.0.name='HttpClient']` trừ `*-api.service.ts`, `ngon-ngu.service.ts`; `no-restricted-globals` cấm `fetch`, `XMLHttpRequest` trong `src/app/`.

**KTF-HTTP-02 (BẮT BUỘC) — ApiService:**
- `@Injectable({ providedIn: 'root' })`, không trạng thái (không trường ngoài `HttpClient`); luật `providedIn: 'root'` chỉ ở `core` của ADR-0015 áp dụng cho `signalStore`, không cho ApiService.
- Một phương thức mỗi slice backend giao diện dùng; tên = động từ chuẩn slice camelCase bỏ phần khái niệm (`layDanhSach(query)`, `lay(id)`, `tao(command, idempotencyKey)`, `capNhat(id, request)`, `xoa(id)`, `khoiPhuc(id)`; tài nguyên con `layDanhSachQuyenHan(vaiTroId)`, `ganQuyenHan(vaiTroId, quyenHanId)`).
- Kiểu tham số/trả về là bí danh trong `<khai-niem>.model.ts` (DT-NG-04); danh sách trả `PagedResult<<KhaiNiem>TomTatDto>`.
- Query dựng bằng `HttpParams`; tham số rỗng/`null` không gửi; mảng gửi bằng lặp tham số (API-09).
- Mỗi `operationId` được gọi từ **đúng một** ApiService.
- Slice thuộc tập API-13 (`Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`) có tham số bắt buộc `idempotencyKey: string` gắn vào `HttpContext` (KTF-HTTP-05).

*KC:* test ApiService với MSW (KTF-TEST-01): đúng phương thức, đường dẫn, query, thân; handler MSW endpoint API-13 trả `400` khi thiếu `Idempotency-Key`; thủ công — tìm đường dẫn của một `operationId` trong `src/app/` chỉ ra một tệp.

**KTF-HTTP-03 (BẮT BUỘC) — Kiểu sinh từ OpenAPI** (DT-NG-04): `api.generated.ts`, `ma-loi-quyen-han-gia-tri.generated.json` sinh bằng script ở `src/frontend/scripts/` từ OpenAPI xuất lúc build backend (API-20), được commit; đổi API backend làm đổi tệp sinh phải cùng PR.
*KC:* CI sinh lại và thất bại nếu khác bản commit (DT-NG-04, DT-I18N-03); mọi kiểu export trong `*.model.ts` là bí danh schema có trong OpenAPI.

**KTF-HTTP-04 (BẮT BUỘC) — Interceptor** trong `provideHttpClient`, đúng thứ tự (request trên→dưới, response dưới→trên):

| # | Interceptor | Request | Response |
|---|---|---|---|
| 1 | `correlationIdInterceptor` | `X-Correlation-Id`: giá trị `HttpContext` `CORRELATION_ID` nếu có, ngược lại `crypto.randomUUID()` (API-17) | — |
| 2 | `idempotencyKeyInterceptor` | `POST` có `IDEMPOTENCY_KEY` trong `HttpContext` → `Idempotency-Key` | — |
| 3 | `concurrencyTokenInterceptor` | `PUT`, `DELETE` → `If-Match` từ `ConcurrencyTokenService` theo đường dẫn | có `ETag` → lưu theo đường dẫn; `DELETE` thành công → xóa mục |
| 4 | `bffSessionInterceptor` | — | `401` từ `/api/` khi store đã xác thực → điều hướng toàn trang `/bff/login?returnUrl=<route hiện tại>`; khác thì truyền lỗi (KTF-QH-03) |
| 5 | `problemDetailsInterceptor` | — | mọi `HttpErrorResponse` → chuẩn hóa `ProblemDetails` (KTF-LOI-01) |

`withXsrfConfiguration({ cookieName: '__Host-<maduan>-csrf', headerName: 'X-CSRF-TOKEN' })` (DT-API-06; repo base `__Host-baseauth-csrf`): Angular tự gắn header cho request không phải `GET`/`HEAD` tới URL tương đối, khớp CSRF của BFF (KTB-BFF-01). Cấm interceptor CSRF riêng. Tên header chỉ viết trong các interceptor trên. `HttpBackend` phải hỗ trợ `HttpEventType.UploadProgress` cho `BieuMauTaiLenTepComponent`; nếu `withFetch()` làm mất thì không dùng `withFetch()`.
*KC:* Vitest từng interceptor; test `app.config` (trong `app.component.spec.ts`) qua MSW: `X-Correlation-Id` khớp regex UUID, `POST` có cookie CSRF giả lập thì có `X-CSRF-TOKEN`; test `BieuMauTaiLenTepComponent` nhận ≥ 1 sự kiện tiến trình; `no-restricted-syntax` cấm literal `'X-Correlation-Id'`, `'Idempotency-Key'`, `'If-Match'`, `'X-CSRF-TOKEN'` ngoài `src/app/core/http/` và `app.config.ts`.

**KTF-HTTP-05 (BẮT BUỘC) — Idempotency key theo ý định người dùng** (API-13 mục 1):
1. Component khởi phát thao tác API-13 (thường `BieuMau…`) giữ signal cục bộ chứa key của ý định hiện tại.
2. Khi gửi: signal rỗng thì sinh `crypto.randomUUID()` và lưu; truyền cho store/ApiService.
3. Giữ nguyên key khi kết quả **chưa biết** (lỗi mạng `status` 0, `5xx`, `409` `HeThong.IdempotencyKey.XungDot`) và người dùng gửi lại **không đổi** dữ liệu.
4. Đặt về rỗng khi: thành công; `4xx` khác `409` `HeThong.IdempotencyKey.XungDot`; giá trị biểu mẫu đổi (`valueChanges`).
5. Cấm tự động thử lại request ghi (không `retry`).

*KC:* Vitest `BieuMauVaiTroComponent` + MSW: lần gửi đầu lỗi mạng, lần hai không đổi dữ liệu cùng `Idempotency-Key`; sửa một ô thì key khác; sau thành công, mở tạo mới key khác; `no-restricted-syntax` cấm `retry` (từ `rxjs`) trong `*-api.service.ts`, `*.store.ts`.

**KTF-HTTP-06 (BẮT BUỘC) — Concurrency token qua `ETag`/`If-Match`** (API-14, API-15):
- `ConcurrencyTokenService` (`providedIn: 'root'`, `core/http/`) giữ `Map<string, string>` từ đường dẫn (không query) tới `ETag` gần nhất; chỉ `concurrencyTokenInterceptor` dùng; không giữ dữ liệu nghiệp vụ.
- `PUT`, `DELETE` dạng 3 luôn mang `If-Match` = `ETag` gần nhất của **chính đường dẫn đó**; không có `ETag` thì vẫn gửi, máy chủ trả `428` (lỗi lập trình). Cấm `If-Match: *`. Hành động dạng 4 (`POST …/{id}/khoa`) không gắn `If-Match`.
- Luồng giao diện: biểu mẫu cập nhật luôn nạp bằng `lay(id)` trước khi hiển thị; `Xoa` từ danh sách mở `HopThoaiXacNhanComponent` sau khi `lay(id)` (hiển thị tên đối tượng, có `ETag`); sau mọi ghi thành công store nạp lại (KTF-TT-03).
- `412` (`HeThong.ConcurrencyToken.XungDot`): thông báo khóa `loi.heThong.concurrencyToken.xungDot`, nạp lại đối tượng, giữ biểu mẫu mở với dữ liệu mới.

*KC:* Vitest interceptor: `GET /api/v1/x/y/1` trả `ETag: "5"` → `PUT` mang `If-Match: "5"`; `PUT` trả `"6"` → `PUT` sau mang `"6"`; `DELETE` thành công → xóa mục; `BieuMauVaiTroComponent`: MSW `412` → gọi lại `lay` và hiển thị thông báo.

**KTF-HTTP-07 (BẮT BUỘC) — Correlation ID theo thao tác.** Mặc định mỗi request một giá trị mới; thao tác nhiều request liên tiếp (`Xoa`: `lay` rồi `xoa`; lưu rồi nạp lại) truyền cùng giá trị qua `HttpContext` `CORRELATION_ID`. Lỗi `5xx`/mạng hiển thị correlation ID cho người dùng (KTF-LOI-02).
*KC:* Vitest store mẫu: `xoa` sinh hai request cùng `X-Correlation-Id`.

**KTF-HTTP-08 (BẮT BUỘC) — Danh sách gắn query string route.** Phân trang, sắp xếp, tìm kiếm, lọc phản ánh trên query string (DoD-MH 7) với **đúng tên tham số API** (`page`, `pageSize`, `sort`, `q`, tham số lọc — DT-API-04); component danh sách đọc qua input route (KTF-ROUTE-03) và đẩy vào store; đổi bộ lọc/trang gọi `router.navigate([], { queryParams, queryParamsHandling: 'merge' })`, không gọi API trực tiếp. Giá trị mặc định (`page=1`, `pageSize=20`) không ghi lên URL. Thời điểm trên query string dạng ISO 8601 UTC có `Z` (KTF-I18N-05).
*KC:* Vitest `DanhSach…Component`: `?page=2&q=ke` → MSW nhận `page=2&q=ke`; đổi trang → URL đổi và request mới; e2e `GD5-E2E-02`: tải lại giữ bộ lọc.

**KTF-HTTP-09 (BẮT BUỘC) — Tải xuống/xuất tệp.** `TaiXuong` (`GET …/{id}/tai-xuong`): thẻ `<a href="…" download>` tới đường dẫn tương đối API (ApiService cung cấp qua phương thức trả chuỗi URL; nội dung không qua bộ nhớ JS). `Xuat` (`POST` dạng 2): `HttpClient` `responseType: 'blob'`, `URL.createObjectURL`, kích hoạt bằng thẻ `<a>` tạm, gọi `URL.revokeObjectURL` ngay sau. Hết phiên khi tải xuống là hành vi chấp nhận được; không thêm kiểm tra phiên trước mỗi lần tải.
*KC:* Vitest: `href` khớp đường dẫn API tương đối; thao tác xuất gọi `revokeObjectURL`.

**KTF-HTTP-10 (BẮT BUỘC) — Không thử lại tự động, không cache HTTP client.** Request đọc/ghi không `retry`; không interceptor cache (máy chủ trả `Cache-Control: no-store`, API-16).
*KC:* `no-restricted-imports` cấm `retry`, `retryWhen`, `shareReplay` từ `rxjs`/`rxjs/operators` trong `src/app/` trừ `thong-diep-hub.service.ts`.

## 7. Định tuyến và lazy loading

**KTF-ROUTE-01 (BẮT BUỘC) — Cây route gốc** `app.routes.ts`:
- Khu công khai (không qua khung, không cần phiên): `dang-nhap` (`loadChildren` → `features/dinh-danh/dang-nhap.routes`), `dang-xuat` (`loadComponent` `trang-dang-xuat`), `tu-choi-truy-cap` (`TrangTuChoiTruyCapComponent`, title `chung.tieuDe.tuChoiTruyCap`), `khong-tim-thay` (`TrangKhongTimThayComponent`, title `chung.tieuDe.khongTimThay`).
- Khu sau đăng nhập: `path: ''`, `component: KhungUngDungComponent`, `canActivate: [chuTheHienTaiGuard]`, `children`: redirect `''` (`pathMatch: 'full'`) → `to-chuc/cua-toi/ho-so-nguoi-dung`; 8 dòng `{ path: '<module-kebab>', loadChildren: () => import('./features/<module-kebab>/<module-kebab>.routes') }` theo đúng thứ tự module từ điển mục 2; rồi mỗi module nghiệp vụ dự án đúng một dòng cùng dạng (`<module-kebab>` thuộc bảng "Module của dự án").
- Cuối: `{ path: '**', redirectTo: 'khong-tim-thay' }`.
- Khu công khai đóng: `/dang-nhap` (và con), `/dang-xuat`, `/tu-choi-truy-cap`, `/khong-tim-thay`, cùng route công khai quên/đặt mật khẩu và xác nhận qua liên kết do `bao-mat.md` BM-XT-*, BM-PH-* và CH-09 chốt (chốt thì thêm vào danh sách trong cùng PR). Route con `/dang-nhap` (TOTP, passkey, recovery code, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc, đồng ý) nằm trong `dang-nhap.routes.ts`.
- Trang mặc định sau đăng nhập là hồ sơ người dùng của tôi (không cần permission code); trang chủ riêng phải thêm khái niệm vào từ điển dự án và sửa redirect.
- Khóa `chung.tieuDe.khongTimThay` có trong `vi.json`/`en.json` (họ A2).

*KC:* `src/routes.spec.ts` (KTF-ROUTE-05): route cấp 1 ngoài khung thuộc khu công khai đóng; tập `path` route con trực tiếp của khung (trừ redirect) **bằng đúng** tập kebab của M, mỗi `path` một lần, đều `loadChildren`.

**KTF-ROUTE-02 (BẮT BUỘC) — Route feature.** `features/<module-kebab>/<module-kebab>.routes.ts` `export default` mảng `Routes` (`satisfies Routes`):
- Route rỗng bọc `providers: [provideTranslocoScope('<module-kebab>')]` (hoặc ở route khái niệm); route cấp 1 là khái niệm (`vai-tro`) hoặc `cua-toi`, có `providers: [<KhaiNiem>Store]` khi có store.
- Route trang `loadComponent` (mỗi trang một chunk) theo DT-NG-06: `''` (danh sách), `tao`, `:<khaiNiem>Id`, `:<khaiNiem>Id/cap-nhat`.
- Mỗi route trang có `title` là khóa i18n họ A1 và, nếu không dưới `cua-toi`, `data: { quyenHan: '<permission code>' }` + `canMatch: [coQuyenHanGuard]` (KTF-QH-02).
- Cấm preload (`withPreloading`).
- Component nạp bằng `loadComponent` được `export default` (một component mỗi tệp, DT-NG-03).

*KC:* `src/routes.spec.ts`; `kiem-tra-tu-dien.mjs` (DT-NG-06).

**KTF-ROUTE-03 (BẮT BUỘC)** — `withComponentInputBinding()`; component cấp route nhận `:vaiTroId` và query string bằng `input()` cùng tên; cấm `inject(ActivatedRoute)` để đọc tham số (trừ guard/resolver).
*KC:* `no-restricted-syntax` cấm `inject(ActivatedRoute)` trong `*.component.ts`.

**KTF-ROUTE-04 (BẮT BUỘC)** — Cấm resolver nạp dữ liệu; dữ liệu do store/`rxResource` nạp sau khi component hiển thị (có trạng thái đang tải). Hậu tố `.resolver` (DT-NG-01) chỉ dùng khi tài liệu này được sửa cho phép.
*KC:* không `*.resolver.ts` dưới `src/app/`.

**KTF-ROUTE-05 (BẮT BUỘC) — Test cây route.** `src/routes.spec.ts` (Vitest) nạp `routes`, gọi mọi `loadChildren`, kiểm mọi route có `component`/`loadComponent` dưới khung:
1. đường dẫn đầy đủ chứa `cua-toi` ⇔ không có `data.quyenHan` (đối xứng DT-QH-04, DT-API-10);
2. có `data.quyenHan` thì có `canMatch` chứa `coQuyenHanGuard` và giá trị thuộc `ma-loi-quyen-han-gia-tri.generated.json`;
3. có `title` là khóa tồn tại trong tệp i18n tương ứng;
4. route cấp 1 ngoài khung thuộc khu công khai đóng.

*KC:* test này chạy trong `npm test` ở CI.

## 8. Xác thực, quyền hạn, menu

**KTF-QH-01 (BẮT BUỘC) — Giao diện chỉ phục vụ trải nghiệm; máy chủ luôn kiểm lại.** Guard, directive, ẩn/hiện menu chỉ để người dùng không thấy chức năng không dùng được; mọi quyết định quyền ở Api (DT-QH-04, ADR-0005 QĐ 4). Không bỏ qua request vì "đã kiểm ở client"; không giả định thành công vì nút đã hiện; cấm logic phạm vi dữ liệu (`PhamViDuLieu`) phía client.
*KC:* integration test backend DT-QH-04; e2e `GD5-E2E-01`: gọi endpoint quản trị bằng phiên thiếu quyền (`page.request`) nhận `403`.

**KTF-QH-02 (BẮT BUỘC) — Hai guard.**
- `chuTheHienTaiGuard` (`canActivate` route khung): yêu cầu `ChuTheHienTaiStore` nạp phiên (một lần; lời gọi đồng thời dùng chung một lần nạp); chưa xác thực → điều hướng toàn trang `/bff/login?returnUrl=<đường dẫn đích>` (`DOCUMENT.location.assign`, không `Router.navigate`), trả `false`.
- `coQuyenHanGuard` (`canMatch` route trang có `data.quyenHan`): chờ cùng lần nạp; chưa xác thực → như trên; thiếu permission code → `UrlTree` `/tu-choi-truy-cap`; đủ → `true`. Dùng `canMatch` để chunk không tải khi thiếu quyền.
- So khớp permission code phân biệt hoa thường, nguyên văn (DT-QH-01). `returnUrl` luôn là đường dẫn tương đối của ứng dụng (BFF từ chối giá trị khác, GD4-BFF-01).

*KC:* Vitest hai guard: chưa xác thực → `location.assign` với `/bff/login?returnUrl=%2Fphan-quyen%2Fvai-tro`; thiếu quyền → `UrlTree` `/tu-choi-truy-cap`; hai lần gọi đồng thời → MSW nhận đúng một request `/bff/session`.

**KTF-QH-03 (BẮT BUỘC) — Hết phiên.** `bffSessionInterceptor` xử lý `401` của request `/api/` **chỉ khi** `ChuTheHienTaiStore` đã nạp phiên với kết quả đã xác thực: điều hướng toàn trang `/bff/login?returnUrl=<route hiện tại>` đúng một lần (các `401` đồng thời không điều hướng lặp). Mọi trường hợp khác (store chưa nạp, hoặc nạp với kết quả chưa xác thực; đặc biệt route ẩn danh đăng nhập/quên mật khẩu dưới `/api/` gọi từ `/dang-nhap`, KTB-BFF-01 dòng B) không điều hướng; component bước đăng nhập hiển thị lỗi theo `code` (KTF-LOI-02). Mọi trường hợp lỗi vẫn truyền tiếp (không nuốt). `/bff/session` trả chưa xác thực không phải hết phiên. Dữ liệu biểu mẫu chưa lưu mất khi hết phiên (chấp nhận; giữ lại cần web storage, cấm theo KTF-AN-01).
*KC:* Vitest interceptor: (1) store đã xác thực, ba request song song `401` → `location.assign` một lần; (2) store chưa nạp, route ẩn danh đăng nhập `401` → không `location.assign`, bên gọi nhận lỗi có `code`; (3) store nạp với kết quả chưa xác thực, `/api/` `401` → không điều hướng; (4) `/bff/session` chưa xác thực → không điều hướng; Vitest component bước đăng nhập (`GD4-FE-04`): MSW `401` bước mật khẩu → thông báo `loi.*` trên trang, URL không đổi.

**KTF-QH-04 (BẮT BUỘC) — Directive và đồng bộ quyền.**
- `CoQuyenHanDirective` (structural, `*appCoQuyenHan="'PhanQuyen.VaiTro.Tao'"`) hiển thị khi chủ thể có permission code, phản ứng theo signal store. Nút hành động, liên kết, cột thao tác luôn bọc bằng directive với permission code của chính hành động (DoD-MH 3). Ẩn hẳn, không vô hiệu hóa.
- Giá trị truyền vào directive và `data.quyenHan` là **chuỗi literal** (không dựng lúc chạy).
- `403` mã `HeThong.QuyenHan.TuChoiTruyCap` ở bất kỳ request nào → `ChuTheHienTaiStore` và `MucMenuStore` nạp lại.

*KC:* Vitest directive (có quyền → có trong DOM; không → không; store đổi → DOM đổi); `kiem-tra-tu-dien.mjs` quét `appCoQuyenHan` và `data.quyenHan`: literal, khớp regex DT-QH-01, có trong `ma-loi-quyen-han-gia-tri.generated.json`; test `403` mã trên → MSW nhận lại `cua-toi/quyen-han` và `cua-toi/muc-menu`.

**KTF-QH-05 (BẮT BUỘC) — Menu động.** `MenuDieuHuongComponent` hiển thị cây từ `MucMenuStore`; máy chủ đã lọc theo quyền, frontend **không** lọc lại.
- `duongDan` chỉ làm `routerLink` khi khớp `^/[a-z0-9]+(-[a-z0-9]+)*(/[a-z0-9]+(-[a-z0-9]+)*)*$`; không khớp → không hiển thị mục và `console.error` ở môi trường phát triển.
- `bieuTuong` là tên trong bộ biểu tượng của thư viện giao diện, đóng gói cùng ứng dụng (KTF-AN-05); không có trong bộ → không hiển thị biểu tượng.
- `ten` hiển thị nguyên văn mọi ngôn ngữ (mục 14 dòng 9).
- Mục đang mở đánh dấu bằng `routerLinkActive`.

*KC:* Vitest + MSW: `duongDan` `javascript:alert(1)` và `https://x.vn` không hiển thị; e2e `GD5-E2E-02`: tài khoản quản trị hệ thống bấm mọi mục menu, không mục nào dẫn tới `/khong-tim-thay` hay `/tu-choi-truy-cap`.

**KTF-QH-06 (BẮT BUỘC) — Đăng xuất.** `POST /bff/logout` qua `ChuTheHienTaiApiService` (có `X-CSRF-TOKEN`), rồi điều hướng toàn trang theo phản hồi BFF (đích do `bao-mat.md` BM-XT-*, BM-PH-*; mặc định `/dang-xuat`). Cấm liên kết `GET` đăng xuất; cấm đăng xuất chỉ điều hướng trong ứng dụng (ADR-0015 QĐ 6).
*KC:* Vitest menu tài khoản `DauTrangComponent`: MSW nhận `POST /bff/logout` có `X-CSRF-TOKEN`, `location.assign` được gọi; e2e `GD5-E2E-01`: sau đăng xuất, nút "quay lại" không hiển thị dữ liệu phiên trước.

## 9. Xử lý lỗi

**KTF-LOI-01 (BẮT BUỘC) — Chuẩn hóa tại một chỗ.** `problemDetailsInterceptor` biến mọi `HttpErrorResponse` thành `HttpErrorResponse` có `error` kiểu `ProblemDetails`: thân `application/problem+json` có `code` → giữ nguyên; còn lại (lỗi mạng `status` 0, `502`/`503`/`504`, thân không đọc được) → dựng `ProblemDetails` với `status` của response, `code` `HeThong.Loi.KhongXacDinh`, `correlationId` từ header response hoặc request. Ném tiếp (`throwError`), không thay bằng giá trị rỗng.
*KC:* Vitest interceptor ba ca (problem+json hợp lệ; `502` thân HTML; lỗi mạng) → `error.code` lần lượt là mã gốc, `HeThong.Loi.KhongXacDinh`, `HeThong.Loi.KhongXacDinh`.

**KTF-LOI-02 (BẮT BUỘC) — Ai hiển thị lỗi nào:**

| Lỗi | Nơi xử lý | Hiển thị |
|---|---|---|
| `400` `HeThong.Request.KhongHopLe` có `errors` | component biểu mẫu khởi phát, `ProblemDetailsService.handleError(loi, bieuMau)` | lỗi gắn ô theo `pointer` (KTF-LOI-03); phần tử không ánh xạ được hiển thị đầu biểu mẫu |
| `401` đã xác thực (hết phiên) | `bffSessionInterceptor` | không hiển thị; điều hướng đăng nhập (KTF-QH-03) |
| `401` khu công khai (bước đăng nhập, quên mật khẩu) | component bước, `handleError(loi, bieuMau)` | thông báo `loi.*` của `code` trên trang; không điều hướng |
| `403`, `404` khi nạp trang chi tiết/biểu mẫu cập nhật | component cấp route | `router.navigate(['/tu-choi-truy-cap' hoặc '/khong-tim-thay'], { skipLocationChange: true })` |
| `403` `HeThong.QuyenHan.TuChoiTruyCap` ở bất kỳ đâu | thêm: nạp lại quyền (KTF-QH-04) | theo các dòng khác |
| `412` | component biểu mẫu | KTF-HTTP-06 |
| `4xx` khác (`409`, `413`, `415`, `422`, `428`, `429`, `400` không `errors`), lỗi nạp danh sách | `ProblemDetailsService.handleError(loi)` (store gọi cho đọc; component gọi cho ghi) | snackbar/toast của thư viện giao diện, văn bản khóa `loi.*` của `code` |
| `5xx`, lỗi mạng, lỗi JS không bắt | `ProblemDetailsService` (qua `ErrorHandler`) | `loi.heThong.loi.khongXacDinh` kèm `correlationId` (nếu có) |

- Văn bản hiển thị **chỉ** từ khóa i18n họ B1 sinh từ `code` (DT-I18N-03); cấm hiển thị `title`, `detail` máy chủ (API-07). Tham số giới hạn (`doDaiToiDa`, `doDaiToiThieu`, `giaTriToiDa`, `giaTriToiThieu`) truyền làm tham số nội suy.
- Cấm thông báo chung chung không mã (NTLV-CAM-07): mọi thông báo ứng một `code`.
- Khóa `code` không có trong i18n → hiển thị `loi.heThong.loi.khongXacDinh` và `console.error` ở môi trường phát triển.

*KC:* Vitest `ProblemDetailsService` từng dòng bảng; component mẫu (DoD-MH 9); thủ công — không template/TS nào đọc `detail`/`title` của `ProblemDetails`.

**KTF-LOI-03 (BẮT BUỘC) — Ánh xạ lỗi trường.** `pointer` `#/<ten>` → control `<ten>` của `bieuMau` (tên control trùng thuộc tính JSON, DT-NG-08); `#/<danhSachX>/<chiSo>[/<ten>]` → phần tử `FormArray` `danhSachX`. Đặt bằng `setErrors({ <code→khóa>: thamSo })`, hiển thị dưới ô nhập bằng thành phần `shared` (mục 14 dòng 2). `parameter` (lỗi query/route/header) hiển thị đầu biểu mẫu.
*KC:* Vitest `ProblemDetailsService` với `errors` gồm `#/ma`, `#/danhSachQuyenHanId/2`, `parameter: 'Idempotency-Key'`: hai lỗi gắn đúng control, một lỗi ở đầu biểu mẫu.

**KTF-LOI-04 (BẮT BUỘC) — `ErrorHandler` duy nhất.** `ProblemDetailsService` là `ErrorHandler` duy nhất (`useExisting`) và điểm vào duy nhất hiển thị lỗi: `handleError(loi: unknown, bieuMau?: FormGroup)`. Lỗi JS không bắt và promise reject (`provideBrowserGlobalErrorListeners()`) đi vào đây. Cấm component/store tự dịch mã lỗi hay tự gọi thư viện thông báo cho lỗi (NTLV-CAM-11).
*KC:* Vitest: ném lỗi trong component test → hiển thị `loi.heThong.loi.khongXacDinh`; thủ công — không component/store ngoài `problem-details.service.ts` dùng snackbar/toast hiển thị lỗi, không tệp nào ngoài nó dựng khóa `loi.*`.

**KTF-LOI-05 (BẮT BUỘC) — Không nuốt lỗi** (NTLV-CAM-07). Cấm `catchError(() => of(...))`, `catchError(() => EMPTY)`, `.catch(() => {})`, `try {} catch {}` rỗng, `subscribe({ error: () => {} })`. `catchError` chỉ trong interceptor (chuẩn hóa rồi ném tiếp) và feature tùy biến `shared/store/`. Cấm `console.log`; `console.error` chỉ trong `problem-details.service.ts`, `ngon-ngu.service.ts`.
*KC:* ESLint `no-console` (cho `error` chỉ ở hai tệp), `no-restricted-syntax` cấm `CallExpression[callee.name='catchError']` ngoài `src/app/core/` và `src/app/shared/store/`, `no-empty` `allowEmptyCatch: false`; lệnh "CAM-07" của NTLV-RV-04.

## 10. Đa ngôn ngữ và thời gian

**KTF-I18N-01 (BẮT BUỘC) — Transloco.** `provideTransloco` trong `app.config.ts`: `availableLangs: ['vi', 'en']`, `defaultLang: 'vi'`, `fallbackLang: 'vi'`, `reRenderOnLangChange: true`, `prodMode` ở build production; loader là `NgonNguService` đọc `i18n/<lang>.json` và `i18n/<module-kebab>/<lang>.json` (DT-I18N-01) bằng `HttpClient` (ngoại lệ KTF-HTTP-01). Missing handler là `NgonNguService`: test/phát triển ném lỗi khi thiếu khóa; production trả khóa và `console.error`.
*KC:* Vitest `NgonNguService` (đúng đường dẫn scope; thiếu khóa ở test → ném lỗi); `src/i18n.spec.ts` (DT-I18N-01..04).

**KTF-I18N-02 (BẮT BUỘC) — Khóa trong mã.** Template dùng pipe `transloco` hoặc `*transloco`; TS chỉ dịch trong `ProblemDetailsService`, `TieuDeService`, `NgonNguService`. Khóa họ A (A1, A2) viết **literal đầy đủ**; khóa họ B tạo từ mã bằng **một** hàm biến đổi DT-I18N-03 ở `core/ngon-ngu/` (tên: mục 14 dòng 5) dùng chung cho mã lỗi, permission code và enum (`giaTri.*`). Mọi văn bản hiển thị là khóa có ở cả `vi.json` và `en.json` (DoD-MH 4); cấm chuỗi tiếng Việt/Anh cứng trong template (trừ ký hiệu không cần dịch).
*KC:* missing handler ném lỗi trong test; `kiem-tra-tu-dien.mjs` quét template: text node chứa chữ cái ngoài nội suy `{{ }}` là lỗi.

**KTF-I18N-03 (BẮT BUỘC) — Chọn và lưu ngôn ngữ.** Khu công khai: `vi` mặc định, chuyển trong phiên trang, không lưu. Sau đăng nhập: lấy `ngonNgu` từ hồ sơ (`HoSoNguoiDungCuaToiApiService`); chuyển ở `DauTrangComponent` gọi `NgonNguService.capNhat(ngonNgu)`: đặt ngôn ngữ Transloco, `document.documentElement.lang`, locale bộ điều hợp ngày của thư viện giao diện, và lưu hồ sơ qua endpoint tự phục vụ ToChuc (`GD4-FE-01` phạm vi 5). Cấm web storage, cookie do JS đặt (KTF-AN-01).
*KC:* Vitest `capNhat('en')` → ngôn ngữ `en`, `<html lang="en">`, MSW nhận request cập nhật hồ sơ; e2e `GD5-E2E-01`: chuyển `en`, đăng xuất, đăng nhập lại → giao diện `en`.

**KTF-I18N-04 (BẮT BUỘC) — Tiêu đề trang.** `TieuDeService` (`TitleStrategy`; tên: mục 14 dòng 17) dịch `title` route và đặt `document.title` dạng `<tiêu đề trang> — <tên hệ thống>`; dịch lại khi đổi ngôn ngữ. `DuongDanDieuHuongComponent` dựng chuỗi từ `title` các route cha có `title`.
*KC:* Vitest `TieuDeService`: route `title: 'phanQuyen.vaiTro.tieuDe.danhSach'` → `document.title` chứa bản dịch; đổi ngôn ngữ → đổi.

**KTF-I18N-05 (BẮT BUỘC) — Thời điểm và ngày.**
- Máy chủ trả ISO 8601 UTC có `Z` (API-19); frontend giữ nguyên chuỗi trong DTO, chỉ chuyển khi hiển thị.
- Thời điểm: `DinhDangThoiDiemPipe` — múi giờ `Asia/Ho_Chi_Minh` **bất kể múi giờ trình duyệt**, định dạng `dd/MM/yyyy HH:mm` (DoD-MH 5) cho `vi` và `en`, dùng `date-fns` + `@date-fns/tz` (MIT; cần dòng trong bảng ADR-0007, mục 14 dòng 10).
- Ngày lịch (`DateOnly`, ví dụ `ngaySinh`): `DinhDangNgayPipe`, `dd/MM/yyyy`, **không** đổi múi giờ (đọc `yyyy-MM-dd` như ngày lịch, không qua `new Date(chuoi)`).
- Nhập thời điểm: hiểu là giờ `Asia/Ho_Chi_Minh`, gửi ISO 8601 UTC có `Z`. Nhập ngày lịch: gửi `yyyy-MM-dd`, cấm `Date.toISOString()`.
- Cấm `DatePipe` của Angular cho dữ liệu nghiệp vụ.

*Tạm chấp nhận (QD-032 (b), 2026-11-30):* đến khi có `core/thoi-diem/` (`GD4-FE-01`), script `test:tz` chạy toàn bộ test ở ba múi giờ; khi có thư mục đó thì làm đúng KC dưới đây.

*KC:* `package.json` có script `test:tz` chạy Vitest **hai lần nối tiếp**, mỗi lần một tiến trình riêng, chỉ cho test thời điểm/ngày: `cross-env TZ=America/New_York vitest run src/app/core/thoi-diem` rồi `cross-env TZ=UTC vitest run src/app/core/thoi-diem` (hoặc tương đương nếu `@angular/build:unit-test` nhận biến môi trường trực tiếp — chốt ở `GD2-FE-01`; gói thêm theo ADR-0007); `ci-frontend.yml` chạy `npm run test:tz` ngoài `npm test`; mỗi tệp test khẳng định đầu tệp `Intl.DateTimeFormat().resolvedOptions().timeZone` bằng `process.env.TZ`. Ca kiểm cả hai lần: `'2026-11-28T17:30:00.000000Z'` → `29/11/2026 00:30`; `'2026-11-28'` → `28/11/2026`; nhập 10:00 ngày 28/11/2026 giờ Việt Nam → `2026-11-28T03:00:00.000Z`; script quét template cấm `| date`.

## 11. An ninh trình duyệt

**KTF-AN-01 (BẮT BUỘC) — Không lưu trữ phía trình duyệt.** Danh sách khóa web storage được phép rỗng: cấm `localStorage`, `sessionStorage`, `indexedDB`, `caches`, ghi `document.cookie`, đăng ký service worker. Token không bao giờ có trong trình duyệt: cấm header `Authorization`, cấm đọc/ghi token dưới mọi dạng.
*KC:* ESLint `no-restricted-globals` (`localStorage`, `sessionStorage`, `indexedDB`, `caches`), `no-restricted-properties` (`window.localStorage`, `window.sessionStorage`, `window.indexedDB`, `document.cookie`, `navigator.serviceWorker`), `no-restricted-syntax` cấm literal `'Authorization'` trong `src/app/`; e2e đọc cookie bằng `context.cookies()` (thấy cả `HttpOnly`), tập cookie theo KTB-BFF-01 "Tập cookie trình duyệt giữ":
1. sau đăng nhập: `localStorage`, `sessionStorage` rỗng; tên cookie bằng đúng {`__Host-<maduan>-bff`, `__Host-<maduan>-csrf`, cookie phiên đăng nhập Identity (tên theo `kien-truc-backend.md` mục 16 dòng 18)}; không còn cookie tạm handler OpenID Connect và cookie bước MFA trung gian; mọi cookie có tiền tố `__Host-`, `Secure`, `SameSite=Strict`, `HttpOnly` trừ `__Host-<maduan>-csrf`;
2. sau đăng xuất: web storage rỗng; không còn `__Host-<maduan>-bff` và cookie Identity; cookie còn lại (nếu có) chỉ `__Host-<maduan>-csrf`.

**KTF-AN-02 (BẮT BUỘC) — Một origin, URL tương đối.** Request tới `/api/`, `/bff/`, `/hubs/`, `i18n/` dùng URL tương đối; cấm hằng địa chỉ máy chủ (`API_URL`, `environment.apiUrl`), cấm `http://`/`https://` trong mã gọi HTTP, cấm `src/environments/`. Dev dùng proxy của BFF qua AppHost (KTB-BFF-01 dòng G); production cùng origin.
*KC:* `no-restricted-syntax` cấm literal khớp `^https?://` trong `src/app/` (không ngoại lệ); `kiem-tra-tu-dien.mjs`: không có `src/environments/`.

**KTF-AN-03 (BẮT BUỘC) — CSP nonce và Trusted Types.** CSP của BFF cho HTML: `script-src 'nonce-…' 'strict-dynamic'`, `style-src 'nonce-…'`, `require-trusted-types-for 'script'`, `trusted-types angular angular#bundler` (GD4-BFF-01, NTLV-CAM-10). Frontend bảo đảm:
- `src/index.html` không có `<script>`, `<style>`, thuộc tính `on*`, `style="…"` inline; phần tử gốc `<app-root ngCspNonce="<giá trị giữ chỗ>">` (giá trị do `GD4-BFF-01` định nghĩa).
- Bản build `dist/…/browser/index.html`: mọi `<script>` (kể cả `type="module"`), `<link rel="stylesheet">`, `<link rel="modulepreload">` mang `nonce="<giá trị giữ chỗ>"` để BFF thay bằng nonce request. Nếu Angular CLI không tự gắn, một bước sau build (script ở `src/frontend/scripts/`, chạy trong `npm run build`) gắn; không đụng `integrity` (KTF-AN-04).
- `security.autoCsp` của Angular CLI **tắt** (`false` tường minh trong `angular.json`).
- Trusted Types: chỉ thị liệt kê đúng `angular`, `angular#bundler`; khi có ADR cho phép HTML qua DOMPurify (KTF-AN-06) thì thêm tên policy đó cùng PR. Cấm `'allow-duplicates'`, `angular#unsafe-bypass`, `angular#unsafe-jit`.
- Template không có `style="…"` tĩnh; dùng lớp Tailwind/CSS hoặc `[style.x]`.
- Cấm `eval`, `new Function`, `setTimeout`/`setInterval` với chuỗi.

*KC:* angular-eslint `template/no-inline-styles` (`allowBindToStyle`), ESLint `no-eval`, `no-implied-eval`, `no-new-func` `error`; test Vitest đọc `src/index.html` không khớp `<script`, `<style`, `\son[a-z]+=`, `style=`; bước CI sau `npm run build` (`ci-frontend.yml`) đọc `dist/…/browser/index.html`: mọi `<script`, `<link rel="stylesheet"`, `<link rel="modulepreload"` có `nonce="<giá trị giữ chỗ>"`, không `<style>` thiếu nonce, không `<meta http-equiv="Content-Security-Policy"`; CI đọc `angular.json`: `security.autoCsp` `false` ở production; `BaseAuth.Bff.IntegrationTests` (KTB-BFF-01): CSP của `index.html` chứa `trusted-types angular angular#bundler` và `require-trusted-types-for 'script'`; e2e chạy với CSP thật, `dangNhapFixture` bắt `securitypolicyviolation` và làm test đỏ, gồm màn hình nạp chunk lazy (nghiệm thu `GD4-FE-01`).

**KTF-AN-04 (BẮT BUỘC) — Build không sinh mã inline.** `angular.json` production: `optimization.styles.inlineCritical: false`; không SSR/prerender; `subresourceIntegrity: true`.
*KC:* CI đọc `angular.json` hai giá trị; `index.html` bản build không chứa `onload=` và mọi `<script>`/`<link rel="stylesheet">` có `integrity`.

**KTF-AN-05 (BẮT BUỘC) — Không tài nguyên ngoài.** Font, biểu tượng, ảnh, script, stylesheet đóng gói từ npm hoặc `public/`, phục vụ từ origin BFF; cấm CDN, cấm ảnh miền khác (CSP `default-src 'self'`).
*KC:* test đọc `index.html`, `styles.css`, mọi `*.component.css` và template: không `http://`/`https://` trong `src=`, `href=`, `url(`, `@import`; e2e fixture ghi mọi request và làm test đỏ khi có request tới origin khác BFF.

**KTF-AN-06 (BẮT BUỘC) — Không chèn HTML** (NTLV-CAM-10). Cấm `bypassSecurityTrustHtml|Style|Script|Url|ResourceUrl`; cấm gán `innerHTML`, `outerHTML`, gọi `insertAdjacentHTML`, `document.write`; cấm binding `[innerHTML]`/`[outerHTML]`; cấm `trustedTypes.createPolicy` trong mã của ta. Ngoại lệ duy nhất: vị trí hiển thị HTML được ADR cho phép đích danh, qua DOMPurify trong Trusted Types policy duy nhất của ứng dụng (`GD4-FE-01` phạm vi 7); khi có ADR, tài liệu này thêm tệp được miễn.
*KC:* `no-restricted-syntax` selector `MemberExpression[property.name=/^(bypassSecurityTrust(Html|Style|Script|Url|ResourceUrl)|innerHTML|outerHTML|insertAdjacentHTML|createPolicy)$/]` và `CallExpression[callee.object.name='document'][callee.property.name='write']`; script quét template `[innerHTML]`, `[outerHTML]`; e2e không vi phạm Trusted Types (KTF-AN-03).

**KTF-AN-07 (BẮT BUỘC) — Ô nhập nhạy cảm.** Mật khẩu hiện tại `autocomplete="current-password"`; mật khẩu mới `new-password`; mã TOTP `one-time-code` + `inputmode="numeric"`; tên đăng nhập `username`. Cấm mật khẩu, mã TOTP, recovery code lên query string, vào store, ghi `console`; control mật khẩu `reset()` sau khi gửi (thành công hay thất bại).
*KC:* Vitest biểu mẫu `GD4-FE-04` kiểm `autocomplete`; control mật khẩu rỗng sau khi MSW trả lỗi.

**KTF-AN-08 (BẮT BUỘC) — SignalR.** `ThongDiepHubService` mở **một** kết nối tới `/hubs/thong-bao` (cùng origin, xác thực cookie BFF; BFF gắn bearer khi chuyển tiếp, KTB-BFF-01) chỉ sau khi `ChuTheHienTaiStore` xác nhận đã xác thực; transport WebSockets, `skipNegotiation: true` (chống CSRF WebSocket dựa vào `SameSite=Strict` và kiểm `Origin` của BFF); `withAutomaticReconnect()`; nhận theo `IThongBaoClient.NhanThongDiep`. Kết nối thất bại vĩnh viễn không điều hướng (request `/api/` kế xử lý hết phiên theo KTF-QH-03); trạng thái kết nối qua `ThongDiepStore`. Dữ liệu hub chỉ hiển thị bằng nội suy văn bản (KTF-AN-06). Hạ tầng: proxy trước BFF phải chuyển tiếp WebSocket (ghi trong tài liệu triển khai).
*KC:* Vitest `ThongDiepHubService` với bản giả `HubConnectionBuilder`: transport và `skipNegotiation` đúng; chưa xác thực → không kết nối; e2e `GD5-E2E-01`: gửi thông điệp từ quản trị → số chưa đọc của người nhận tăng không tải lại trang.

**KTF-AN-09 (BẮT BUỘC) — Liên kết ra ngoài** mở `target="_blank"` kèm `rel="noopener noreferrer"`. Base không có liên kết ra ngoài trong khung và màn hình hệ thống.
*KC:* script quét template: mọi `target="_blank"` có `rel` chứa `noopener` và `noreferrer`.

## 12. Kiểm thử và kiểm chứng tự động

**KTF-TEST-01 (BẮT BUỘC) — Unit/component test.** Vitest (`@angular/build:unit-test`) + `@testing-library/angular`; `<ten-goc>.spec.ts` cạnh nguồn (DT-NG-09); zoneless (`provideZonelessChangeDetection()` trong cấu hình test chung `src/testing/` nếu chưa mặc định). HTTP chỉ giả lập bằng MSW: handler trong `<khai-niem>.handlers.ts` cạnh ApiService, máy chủ MSW ở `src/testing/` với `onUnhandledRequest: 'error'`; cấm `HttpTestingController`, cấm giả ApiService bằng đối tượng tay trong test component. Truy vấn DOM bằng vai trò/nhãn/văn bản (`getByRole`, `getByLabelText`, `getByText`), không bằng lớp CSS hay `data-testid` trừ khi không có. Không `retry`, không nâng timeout chung (NTLV-CAM-02).
*KC:* `no-restricted-imports` cấm `HttpTestingController`, `provideHttpClientTesting` trong `*.spec.ts`; cấu hình Vitest review theo NTLV-CAM-02; CI `npm test`.

**KTF-TEST-02 (BẮT BUỘC) — Ca bắt buộc theo loại tệp:**

| Loại | Ca bắt buộc |
|---|---|
| `*-api.service.ts` | mỗi phương thức: phương thức HTTP, đường dẫn, query, thân; API-13 gửi `Idempotency-Key` |
| `*.store.ts` | nạp thành công; nạp lỗi → `loi` có `code` và `ProblemDetailsService` được gọi; đổi tham số hai lần liên tiếp → chỉ kết quả request sau được ghi (ADR-0015); ghi thành công → nạp lại |
| component cấp route, biểu mẫu | DoD-MH 9: hiển thị dữ liệu, ẩn/hiện nút theo quyền, lỗi trường từ ProblemDetails, gửi đúng request khi lưu; biểu mẫu thêm KTF-HTTP-05, KTF-HTTP-06 |
| interceptor, guard, directive, pipe, service `core` | các ca ở dòng *KC* của luật tương ứng |
| component `shared` | mọi input/output; trạng thái rỗng, lỗi |

*KC:* reviewer đối chiếu bảng với `*.spec.ts` của PR (NTLV-DOD-01 dòng 7).

**KTF-TEST-03 (BẮT BUỘC)** — `src/i18n.spec.ts` (DT-I18N-01..04) và `src/routes.spec.ts` (KTF-ROUTE-05) chạy trong `npm test`; `kiem-tra-tu-dien.mjs` chạy trong `npm run lint` và lint-staged.
*KC:* nghiệm thu `GD2-FE-01`: khóa chỉ có ở `vi.json` làm `i18n.spec.ts` đỏ; route `loadComponent` thiếu `data.quyenHan` (ngoài `cua-toi`) làm `routes.spec.ts` đỏ.

**KTF-TEST-04 (BẮT BUỘC) — E2E Playwright.** Kịch bản `src/frontend/e2e/` (DT-NG-09), `baseURL` là origin BFF trên môi trường đầy đủ (AppHost ở dev, compose ở CI — `GD5-CI-01`); cấm chạy với dev server Angular trực tiếp. `dangNhapFixture` đăng nhập qua giao diện thật, bắt `securitypolicyviolation` và request tới origin khác (KTF-AN-03, KTF-AN-05) làm test đỏ. `retries: 0` (NTLV-CAM-02).
*KC:* CI e2e theo `GD5-CI-01`; review `playwright.config.ts`.

**KTF-TEST-05 (BẮT BUỘC) — Công cụ kiểm chứng:**

| Luật | Công cụ | Vị trí |
|---|---|---|
| KTF-IMP-01 | `eslint-plugin-boundaries` (`element-types`, `no-unknown-files`) | `eslint.config.js` |
| KTF-IMP-02, IMP-04, CMP-01, CMP-02, CMP-06, HTTP-01, HTTP-04, ROUTE-03, TT-04, LOI-05, AN-02, AN-06 | ESLint `no-restricted-syntax` | `eslint.config.js` |
| KTF-IMP-03, CMP-02, CMP-05, HTTP-10, TEST-01 | ESLint `no-restricted-imports` | `eslint.config.js` |
| KTF-AN-01 | `no-restricted-globals`, `no-restricted-properties` | `eslint.config.js` |
| KTF-CMP-01, AN-03 | angular-eslint (TS, template); `no-eval`, `no-implied-eval`, `no-new-func` | `eslint.config.js` |
| KTF-LOI-05 | `no-console`, `no-empty` | `eslint.config.js` |
| KTF-CAU-01, CAU-04, CAU-05, QH-04 (literal quyền), I18N-02, I18N-05 (`\| date`), AN-06 (`[innerHTML]`), AN-09, ROUTE-04, IMP-05 | `kiem-tra-tu-dien.mjs` | `src/frontend/scripts/` |
| KTF-ROUTE-01, 02, 05; DT-I18N-01..04 | Vitest `routes.spec.ts`, `i18n.spec.ts` | `src/frontend/src/` |
| KTF-HTTP-02..09, TT-*, QH-02..06, LOI-01..04, I18N-01, 03..05, AN-07, AN-08 | Vitest + Testing Library + MSW | cạnh nguồn |
| KTF-CMP-07, AN-03 (nonce, `autoCsp`), AN-04, HTTP-03, I18N-05 (`test:tz`) | bước CI đọc `tsconfig.json`, `angular.json`, log build, `dist/`; sinh lại tệp sinh; `npm run test:tz` | `.github/workflows/ci-frontend.yml` |
| KTF-AN-01, 03, 05, 08; QH-05, 06; I18N-03 | Playwright | `src/frontend/e2e/` |

Mọi kiểm tra chạy trong CI mỗi PR (`GD2-CI-01`); thất bại chặn merge. Tên rule angular-eslint/boundaries xác minh ở `GD2-FE-01`; khi tên khác, hành vi trong tài liệu là chuẩn, dùng rule tương đương hoặc `no-restricted-syntax`. Cấm `eslint-disable` cho các luật này (ngoại lệ chỉ qua sổ ngoại lệ NTLV).

## 13. Thêm feature mới cho dự án

Áp dụng cho module nghiệp vụ dự án (sau khi backend làm theo `kien-truc-backend.md` mục 15); bước sau chỉ bắt đầu khi bước trước đạt.

1. **Thuật ngữ:** khái niệm, động từ, khóa frontend có trong `docs/rules/tu-dien-thuat-ngu-du-an.md` (thuật ngữ chỉ giao diện: commit riêng đứng trước). *Đạt:* `kiem-tra-tu-dien.mjs` xanh.
2. **Sinh kiểu:** chạy script ở `src/frontend/scripts/` cập nhật `api.generated.ts` và `ma-loi-quyen-han-gia-tri.generated.json`, cùng PR với backend. *Đạt:* CI so khớp xanh (KTF-HTTP-03).
3. **Thư mục feature:** `features/<module-kebab>/` và `<module-kebab>.routes.ts` (route rỗng bọc `provideTranslocoScope`). Không sửa `eslint.config.js` (KTF-IMP-01, IMP-04).
4. **Model và ApiService:** mỗi khái niệm có màn hình: `.model.ts`, `-api.service.ts` (KTF-HTTP-02; chỉ `/api/v1/<module-kebab>/`; endpoint đã có ở `core`/`shared` thì dùng lại), `.handlers.ts` (thiếu `Idempotency-Key` → `400`, thiếu `If-Match` → `428`), `-api.service.spec.ts`. *Đạt:* test ApiService xanh.
5. **Store** (nếu đạt KTF-TT-02): `.store.ts` theo KTF-TT-03 dùng feature `shared/store/`; `.store.spec.ts` theo KTF-TEST-02.
6. **Component:** theo DoD-MH (`lo-trinh.md` 1.6): `DanhSach…` (KTF-HTTP-08, bảng `shared`), `BoLoc…`, `ChiTiet…`, `BieuMau…` (DT-NG-08, KTF-HTTP-05, 06, KTF-LOI-03), `HopThoaiXacNhanComponent`; nút bọc `*appCoQuyenHan`; dữ liệu cá nhân bằng `ChiTietDuLieuCaNhanComponent`; đơn vị, mục danh mục, tệp dùng thành phần `shared`.
7. **Route:** KTF-ROUTE-02; thêm một dòng `loadChildren` vào `children` route khung trong `app.routes.ts`. *Đạt:* `routes.spec.ts` xanh.
8. **i18n:** `public/i18n/<module-kebab>/{vi,en}.json` (họ A1); khóa B1/B2/B3 mới (mã lỗi, permission code, enum — từ tệp sinh ở bước 2) vào `public/i18n/{vi,en}.json`. *Đạt:* `i18n.spec.ts` xanh.
9. **Menu:** mục menu seed ở backend (`kien-truc-backend.md` mục 15 bước 9) với `duongDan` trùng route bước 7 và permission code trang đích. *Đạt:* tài khoản có quyền thấy mục và mở được trang.
10. **E2E:** `e2e/<module-kebab>/<slice-kebab>.spec.ts` cho luồng chính, page object `<loai-giao-dien>-<khai-niem>.page-object.ts`, dùng `dangNhapFixture`.
11. **Kiểm chứng cuối** trong `src/frontend`: `npm ci`, `npm run build` (0 cảnh báo), `npm run lint`, `npx prettier --check .`, `npm test`, e2e module — đều xanh (NTLV-BC-02 dòng Frontend).

## 14. Phụ thuộc vào bổ sung từ điển và quyết định mở

Điều kiện để viết mã ở giai đoạn 2 và 4; chuyển chủ từ điển/`dat-ten.md` (từ điển mục 6) hoặc chủ dự án trước khi gói việc bắt đầu.

| # | Cần bổ sung/quyết định | Dùng ở | Đề xuất |
|---|---|---|---|
| 1 | Tên component bảng danh sách dùng chung | CAU-03, `GD4-FE-03` | Thêm khái niệm kỹ thuật giao diện vào từ điển mục 3.11 (ví dụ `BangDuLieu` → `DanhSachBangDuLieuComponent`) hoặc cho `DanhSach` đứng một mình |
| 2 | Loại giao diện cho ô nhập dùng chung (`ControlValueAccessor`) và thành phần hiển thị lỗi trường | CAU-03, LOI-03 | Thêm loại thứ 7 vào từ điển mục 3.11 (ví dụ `ONhap`) và khái niệm "lỗi trường" |
| 3 | Tên feature tùy biến SignalStore ở `shared/store/` (tiền tố `with`) | TT-03 | Thêm `With` vào từ điển mục 4 và ngoại lệ thứ tự từ DT-NEN-06 (như `Add`/`Use`/`Map`) |
| 4 | Tên cờ "đang chờ phản hồi" | TT-03 | Thêm `DangTai` (ngữ cảnh `Frontend`) hoặc enum `TrangThaiTai` |
| 5 | Tên hàm biến đổi mã → khóa i18n họ B | I18N-02, LOI-02 | Tiền tố `To` (thêm `I18n` vào danh sách trắng) hoặc thêm động từ giao diện vào mục 3.10 |
| 6 | Tách token camelCase chứa mục danh sách trắng nhiều từ (`correlationIdInterceptor`, `problemDetailsInterceptor`, `idempotencyKeyInterceptor`, `concurrencyTokenInterceptor`) | HTTP-04, LOI-01 | Sửa từ điển mục 9.3 bước A.2: so khớp nguyên cụm mọi mục W nhiều từ (không phân biệt hoa thường, cụm dài nhất trước) trước khi tách theo chữ hoa |
| 7 | `src/routes.spec.ts` không nằm trong ngoại lệ tệp gốc Angular | ROUTE-05 | Giữ ở `src/frontend/src/` (cùng mẫu `i18n.spec.ts`); xác nhận không cần ngoại lệ |
| 8 | Hậu tố `Service` cho lớp cài `TranslocoLoader`, `TranslocoMissingHandler`, `TitleStrategy`, `ErrorHandler` | CAU-02, I18N-01, I18N-04, LOI-04 | Xác nhận `NgonNguService`, `TieuDeService`, `ProblemDetailsService` đạt DT-NG-01, DT-NG-03 |
| 9 | `MucMenu.Ten` một ngôn ngữ — giao diện `en` hiển thị tên tiếng Việt | QH-05 | Chủ dự án chọn: (A) chấp nhận; (B) cột tên theo ngôn ngữ ở PhanQuyen; (C) mục base seed dùng khóa i18n, mục quản trị viên đặt dùng tên dữ liệu |
| 10 | `@date-fns/tz` (MIT) chưa có trong bảng ADR-0007 | I18N-05 | Thêm cùng `date-fns` |
| 11 | Trạng thái ổn định của `rxResource`, Signal Forms ở Angular 22.x | TT-04, CMP-05 | `GD2-FE-01` xác minh; còn experimental thì dùng nhánh thay thế ở KTF-TT-04 |
| 12 | ADR công cụ sinh client TypeScript (`tien-do.md` 1.3.4) | ADR-FE-04, HTTP-03 | Chọn công cụ chỉ sinh kiểu; nếu sinh client, sửa ADR-FE-04 và mục 6 trước `GD2-FE-01` |
| 13 | Schema OpenAPI `ProblemDetails` khai báo `code`, `traceId`, `correlationId`, `errors` (phần tử `pointer`, `parameter`, `code`, giới hạn) | LOI-01, LOI-03 | Bổ sung vào `GD2-BB-04` và kiểm chứng API-20 |
| 14 | Giá trị giữ chỗ nonce `ngCspNonce`; đích điều hướng sau `POST /bff/logout` | AN-03, QH-06 | Chốt ở `GD4-BFF-01`/`bao-mat.md` BM-XT-*, BM-PH-*, ghi vào KTF-AN-03, KTF-QH-06 |
| 15 | Route công khai luồng đăng nhập nhiều bước, quên/đặt lại mật khẩu, xác nhận qua liên kết | ROUTE-01 | Theo CH-09 và `bao-mat.md` BM-XT-*, BM-PH-* |
| 16 | Hình thức phân phối frontend dùng chung | ADR-FE-08 | Theo CH-18 |
| 17 | Nghĩa "tiêu đề trang" cho `TieuDeService`, `tieu-de.service.ts`, nhóm khóa `tieuDe` (từ điển mục 3.7 định nghĩa `TieuDe` là tiêu đề thông điệp/mẫu của ThongBao) | CAU-02, I18N-02, I18N-04, ROUTE-02 | Mở rộng định nghĩa `TieuDe` sang trang giao diện và đổi module sở hữu thành `BuildingBlocks`; hoặc thêm khái niệm riêng "tiêu đề trang" và đổi tên dịch vụ |
| 18 | `cross-env` (MIT) cho `test:tz` nếu builder Vitest không nhận `TZ` trực tiếp | I18N-05 | `GD2-FE-01` xác minh; chỉ thêm vào ADR-0007 khi cần |

## 15. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Sửa theo review đối kháng (KTF-AN-03, AN-01, QH-03, IMP-05, I18N-05, CMP-02, ROUTE-01; mục 14 dòng 17, 18) | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Rút gọn: bỏ văn xuôi lý do, mẫu mã, phương án bị loại; giữ nguyên luật, mã, ngưỡng, KC | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | Rút gọn lần 2: bỏ dẫn chiếu `api.md` thừa, câu giải thích | Chờ chủ dự án duyệt |
