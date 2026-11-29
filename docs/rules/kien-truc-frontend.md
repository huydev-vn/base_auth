# Kiến trúc frontend

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-KIEN-TRUC-FE |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Toàn bộ mã nguồn frontend (`src/frontend/`) của base_auth và mọi dự án tạo từ template base_auth |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) (cách viết tên, đặc biệt mục 11, 12), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) (dùng từ nào), [`api.md`](./api.md) (hành vi HTTP: ProblemDetails, phân trang, idempotency, `ETag`/`If-Match`, correlation ID), [`kien-truc-backend.md`](./kien-truc-backend.md) (BFF, host, module backend), [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md) (NTLV-CAM-07, NTLV-CAM-10, NTLV-CAM-11), ADR-0006 (BFF), ADR-0014 (thư viện giao diện), ADR-0015 (quản lý trạng thái), ADR-0017 (tái sử dụng base) trong [`docs/adr/`](../adr/README.md) |

## 0. Cách đọc tài liệu này

- Tài liệu gồm **quyết định kiến trúc** (mục 1, dạng ADR rút gọn) và **quy tắc** có mã `KTF-<NHÓM>-<SỐ>` để reviewer trích dẫn khi từ chối một thay đổi (ví dụ: "vi phạm KTF-IMP-02").
- **BẮT BUỘC**: vi phạm thì không được merge. **KHUYẾN NGHỊ**: reviewer được chấp nhận ngoại lệ khi tác giả ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách kiểm tra đạt/không đạt. Công cụ tự động dựng ở gói `GD2-FE-01` (khung, lint, test) và `GD4-FE-01` (lõi); trước khi công cụ có, reviewer kiểm tra thủ công theo đúng tiêu chí đó. Tổng hợp công cụ ở mục 12.
- Phân công với `dat-ten.md`: tài liệu này quyết định **cấu trúc** (vùng, thư mục, thành phần nào đặt ở đâu, ai được import ai, luồng dữ liệu); `dat-ten.md` quyết định **cách viết tên**. Tên chưa có trong từ điển/`dat-ten.md` được liệt kê ở mục 14 và chỉ được dùng trong mã sau khi từ điển được bổ sung theo mục 6 của từ điển; trong tài liệu, các tên đó được đánh dấu "(chờ từ điển, mục 14 dòng N)".
- Phân công với ADR-0015: ADR quyết định **thư viện, ba tầng trạng thái, phạm vi cung cấp store, đóng gói ghi, cấm web storage**; mục 5 của tài liệu này quyết định hình dạng store, tiện ích dùng chung, mẫu test và danh sách khóa web storage được phép.
- Phân công với `api.md`: `api.md` quyết định hành vi HTTP phía máy chủ; tài liệu này quyết định frontend gửi và xử lý các hành vi đó ở đâu (interceptor, ApiService, store, component).
- Ký hiệu: `<module-kebab>` là dạng kebab của một tên module thuộc tập M (từ điển mục 9.1), ví dụ `phan-quyen`; `<khai-niem>` là dạng kebab của một khái niệm trong từ điển; "vùng" là một trong `core`, `shared`, `layout`, `features` (mục 3). "Thư viện thành phần giao diện" là thư viện được chọn theo kết luận CH-21 (`tien-do.md`): PrimeNG theo quyết định đã chốt, hoặc Angular Material theo ADR-0014 nếu chủ dự án duyệt. Quy tắc trong tài liệu này không phụ thuộc vào lựa chọn đó, trừ chỗ ghi rõ.

## 1. Quyết định kiến trúc

### ADR-FE-01 — SPA Angular 22 standalone, zoneless, signals, OnPush; không SSR

- **Bối cảnh:** quyết định đã chốt chọn Angular 22 với standalone, zoneless, signals, OnPush. Frontend được BFF phục vụ như tệp tĩnh, BFF chèn CSP nonce vào `index.html` mỗi request (ADR-0006 QĐ 9, KTB-BFF-01).
- **Quyết định:** ứng dụng là SPA thuần phía trình duyệt: mọi component standalone, phát hiện thay đổi không dùng zone.js (`provideZonelessChangeDetection()` hoặc mặc định zoneless của phiên bản đang dùng — scaffold 22.3 đã không có zone.js), mọi component `ChangeDetectionStrategy.OnPush`, mọi trạng thái hiển thị là signal. **Không** dùng SSR, prerender, hydration (`@angular/ssr`, `@angular/platform-server`).
- **Lý do không SSR:** ứng dụng là giao diện quản trị sau đăng nhập, không cần SEO; SSR cần một tiến trình Node chạy trong production, trái mô hình hai image `api`/`bff` (KTB-BFF-04), và làm phức tạp CSP nonce (nonce phải sinh ở tiến trình render thay vì BFF).
- **Hệ quả:** mọi API phụ thuộc zone (`NgZone.run`, `ChangeDetectorRef.detectChanges` để vá phát hiện thay đổi) không được dùng; thư viện bên thứ ba phải tương thích zoneless (điều kiện chọn thư viện ở ADR-0014).

### ADR-FE-02 — Bốn vùng `core`/`shared`/`layout`/`features`, ranh giới kiểm bằng eslint-plugin-boundaries

- **Quyết định:** mã dưới `src/app/` chia thành đúng bốn vùng (DT-NG-02): `core` (hạ tầng dùng chung toàn ứng dụng, singleton), `shared` (thành phần giao diện tái sử dụng), `layout` (khung ứng dụng sau đăng nhập), `features` (mỗi module backend một thư mục). Luật import giữa vùng ở mục 3 được kiểm bằng `eslint-plugin-boundaries` (MIT) mức `error`.
- **Lý do:** đối xứng với modular monolith phía backend — mỗi `features/<module-kebab>` ứng với một module, không feature nào biết feature khác, nên một module nghiệp vụ của dự án sau được thêm/bỏ mà không chạm feature khác; ranh giới được máy kiểm thay vì dựa vào review.
- **Phương án bị loại:** (1) chia theo loại kỹ thuật (`components/`, `services/`, `pages/`) — một use case trải trên nhiều thư mục, không có ranh giới module; (2) Nx workspace với thư viện riêng cho từng vùng — thêm công cụ build và cấu hình mà base chưa cần; nếu CH-18 chọn phân phối bằng thư viện npm, cấu trúc thư viện được quyết định bằng ADR phân phối frontend (ADR-FE-08).

### ADR-FE-03 — Trạng thái bằng signal và SignalStore của `@ngrx/signals`

- **Quyết định:** theo ADR-0015 (ba tầng: signal cục bộ trong component; SignalStore cấp route cho trạng thái dùng chung trong feature; SignalStore `providedIn: 'root'` trong `core` cho trạng thái toàn ứng dụng). Không dùng `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngxs/*`, `@tanstack/*-query*`, `BehaviorSubject`/`ReplaySubject` giữ trạng thái. Chi tiết ở mục 5.
- **Ràng buộc:** ADR-0015 đang ở trạng thái "Đề xuất"; gói `GD2-FE-01` và `GD4-FE-01` phụ thuộc ADR-0015 được duyệt (`tien-do.md`).

### ADR-FE-04 — Gọi máy chủ qua `<KhaiNiem>ApiService` dùng `HttpClient`; kiểu sinh từ OpenAPI; không dùng `httpResource` trực tiếp

- **Bối cảnh:** ADR-0015 QĐ 3 yêu cầu store không dùng `HttpClient` trực tiếp mà gọi `<KhaiNiem>ApiService`, đọc phụ thuộc tham số dùng `rxMethod` + `switchMap`. DT-NG-04 yêu cầu kiểu DTO lấy từ `api.generated.ts`. Angular cung cấp `httpResource` (dựng request HTTP từ signal ngay tại nơi dùng).
- **Quyết định:**
  1. Mọi request HTTP tới `/api/` và `/bff/` đi qua đúng một lớp `<KhaiNiem>ApiService` (DT-NG-03). ApiService là nơi **duy nhất** dựng đường dẫn, query string, gắn `HttpContext` (idempotency key, correlation ID) và khai báo kiểu phản hồi. Phương thức của ApiService trả `Observable<T>` của `HttpClient`.
  2. Đọc trong store: `rxMethod` + `switchMap` gọi ApiService (ADR-0015). Đọc chỉ một component dùng (không có store): `rxResource` của Angular bọc phương thức ApiService (KTF-TT-04).
  3. **Không** dùng `httpResource` trực tiếp: `httpResource` nhận URL tại nơi khai báo (component/store), nghĩa là đường dẫn API bị dựng ngoài ApiService — phá điều kiện "một nơi dựng URL" ở điểm 1 và phá luật URL theo vùng (KTF-IMP-04).
  4. Kiểu dữ liệu chỉ lấy từ `src/app/core/api/api.generated.ts` (sinh từ `/openapi/v1.json`, DT-NG-04). Tài liệu này giả định công cụ sinh mã **chỉ sinh kiểu** (theo dạng `Schemas['VaiTroDto']` của DT-NG-04), ApiService viết tay. Nếu ADR công cụ sinh mã client (`tien-do.md` mục 1.3.4) chọn công cụ sinh cả client, ADR-FE-04 và mục 6 phải được sửa trước khi `GD2-FE-01` bắt đầu (mục 14 dòng 12).
- **Lý do:** idempotency key, correlation ID theo thao tác, `If-Match` và chuẩn hóa ProblemDetails (mục 6, 9) cần một điểm dựng request thống nhất; test bằng MSW (mục 12) chặn đúng ở tầng HTTP nên ApiService viết tay không làm giảm khả năng kiểm thử.

### ADR-FE-05 — Xác thực hoàn toàn qua BFF; trình duyệt không giữ token, không dùng web storage

- **Quyết định:** theo ADR-0006: trình duyệt chỉ làm việc với origin của BFF; cookie `__Host-<maduan>-bff` HttpOnly do BFF quản lý; frontend không bao giờ thấy, giữ hay gửi access/refresh token, không có thư viện OIDC phía trình duyệt, không đặt header `Authorization`. Đăng nhập và đăng xuất là **điều hướng toàn trang** tới BFF (`/bff/login`, `POST /bff/logout`), nên mọi trạng thái trong bộ nhớ mất theo trang (ADR-0015 QĐ 6). Danh sách khóa `localStorage`/`sessionStorage`/IndexedDB được phép (ADR-0015 QĐ 5) là **rỗng** (KTF-AN-01).
- **Lý do danh sách rỗng:** tùy chọn giao diện duy nhất cần nhớ là ngôn ngữ, và nó được lưu ở hồ sơ người dùng phía máy chủ (KTF-I18N-03); không còn nhu cầu nào biện minh cho một tệp tiện ích web storage.

### ADR-FE-06 — Thư viện thành phần giao diện theo CH-21; Tailwind CSS v4 và `@angular/cdk`

- **Quyết định:** thư viện thành phần giao diện theo kết luận CH-21 (PrimeNG theo quyết định đã chốt — đồng thời bị ADR-0007 QĐ 6 đề xuất cấm vì giấy phép PrimeUI; Angular Material theo ADR-0014). Tailwind CSS v4 cho bố cục và tiện ích; `@angular/cdk` cho hành vi không giao diện (overlay, a11y, drag-drop, virtual scroll). Feature dùng trực tiếp thành phần của thư viện cho ô nhập, nút, bảng đơn giản; các thành phần có hành vi nghiệp vụ dùng chung (mục 2.3, KTF-CAU-03) nằm ở `shared/` và feature bắt buộc dùng chúng.
- **Ràng buộc:** `GD2-FE-01` không bắt đầu khi CH-21 chưa có kết luận (`lo-trinh.md`).

### ADR-FE-07 — Đa ngôn ngữ lúc chạy bằng Transloco, không dùng i18n biên dịch của Angular

- **Quyết định:** `@jsverse/transloco`, ngôn ngữ `vi` (mặc định) và `en`, tệp JSON theo DT-I18N-01, đổi ngôn ngữ lúc chạy không tải lại trang.
- **Phương án bị loại:** `@angular/localize` (i18n biên dịch) — sinh một bản build cho mỗi ngôn ngữ; BFF phải chọn thư mục build theo ngôn ngữ và đổi ngôn ngữ phải tải lại trang; khóa sinh từ mã lỗi/permission code (DT-I18N-03) không ánh xạ được vào cơ chế ID thông điệp của `@angular/localize`.

### ADR-FE-08 — Phân phối frontend dùng chung chờ CH-18

- **Bối cảnh:** CH-18 (`tien-do.md`) chưa có kết luận: thư viện npm (A), sao chép mã qua template (B), git subtree (C). ADR-0017 QĐ 9 để phần frontend cho một ADR riêng.
- **Quyết định:** cho tới khi có ADR phân phối frontend, `src/frontend` là **một** ứng dụng Angular (cấu trúc ở mục 2). Luật vùng ở mục 3 được thiết kế để `core`, `shared`, `layout` và từng `features/<module-kebab>` của 8 module hệ thống không có phụ thuộc trái hướng, nên tách thành thư viện (nếu CH-18 chọn A) chỉ đổi đường dẫn import, không đổi mã. Khi ADR phân phối được duyệt, mục 2 và mục 3 được sửa trong cùng PR với ADR đó.

## 2. Cấu trúc thư mục

### 2.1. Cấu trúc `src/frontend`

**KTF-CAU-01 (BẮT BUỘC) — Cây thư mục `src/frontend`.** Repo có đúng cấu trúc dưới đây (vị trí `src/frontend` trong monorepo: KTB-CAU-01). Scaffold `client/` được chuyển vào `src/frontend/` và đổi tên tệp theo DT-NG-01 ở `GD2-FE-01`.

```text
src/frontend/
├── angular.json                          # project duy nhất; schematics sinh hậu tố (DT-NG-01); inlineCritical tắt (KTF-AN-04)
├── package.json                          # script: start, build, lint, test, e2e, audit (tên script audit chốt ở GD2-FE-01, NTLV-CAM-03)
├── package-lock.json
├── tsconfig.json                         # strict, strictTemplates (KTF-CMP-07); không có "paths" (KTF-IMP-05)
├── tsconfig.app.json
├── tsconfig.spec.json
├── eslint.config.js                      # angular-eslint, typescript-eslint, eslint-plugin-boundaries, luật mục 12
├── .prettierrc
├── .prettierignore
├── playwright.config.ts                  # baseURL = origin của BFF; retries 0; timeout theo NTLV-CAM-02
├── scripts/
│   ├── kiem-tra-tu-dien.mjs              # test từ điển frontend (từ điển mục 9.5)
│   └── <script sinh api.generated.ts>    # tên và công cụ theo ADR công cụ sinh mã client (tien-do.md mục 1.3.4)
├── public/
│   ├── favicon.ico
│   └── i18n/
│       ├── vi.json                       # khóa chung: họ A2, B1, B2, B3 (DT-I18N-02)
│       ├── en.json
│       └── <module-kebab>/               # một thư mục cho mỗi module thuộc M
│           ├── vi.json                   # khóa họ A1 của module
│           └── en.json
├── e2e/                                  # Playwright (DT-NG-09, DT-TK-05)
│   ├── dang-nhap.fixture.ts              # dangNhapFixture: đăng nhập qua BFF, bắt vi phạm CSP (KTF-TEST-04)
│   └── <module-kebab>/
│       ├── <slice-kebab>.spec.ts         # ví dụ phan-quyen/tao-vai-tro.spec.ts
│       └── <loai-giao-dien>-<khai-niem>.page-object.ts
└── src/
    ├── index.html                        # không có script/style inline; <app-root ngCspNonce="..."> (KTF-AN-03)
    ├── main.ts
    ├── styles.css                        # @import của Tailwind v4, theme của thư viện thành phần giao diện
    ├── i18n.spec.ts                      # DT-I18N-01..04
    ├── routes.spec.ts                    # KTF-ROUTE-05
    ├── testing/                          # tiện ích chỉ dùng trong test: máy chủ MSW, hàm render dùng chung
    └── app/
        ├── app.component.ts              # AppComponent: chỉ chứa <router-outlet />
        ├── app.component.html
        ├── app.component.css
        ├── app.component.spec.ts
        ├── app.config.ts                 # mọi provider toàn ứng dụng (KTF-CMP-06)
        ├── app.routes.ts                 # route gốc (KTF-ROUTE-01)
        ├── core/                         # mục 2.2
        ├── shared/                       # mục 2.3
        ├── layout/                       # mục 2.4
        └── features/                     # mục 2.5
            ├── dinh-danh/
            ├── phan-quyen/
            ├── to-chuc/
            ├── nhat-ky/
            ├── cau-hinh/
            ├── thong-bao/
            ├── tep-tin/
            └── tac-vu-nen/
```

Tệp barrel (`index.ts`, `public-api.ts`) không được tạo: chúng che ranh giới thật của import và DT-NG-01 không có hậu tố cho chúng.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` (DT-NG-02: thư mục cấp 1 dưới `src/app/` thuộc {`core`, `shared`, `layout`, `features`}, cấp 1 dưới `features/` thuộc kebab của M; DT-NG-01: mọi tệp `.ts` có hậu tố hợp lệ — tệp `index.ts` không đạt); `boundaries/no-unknown-files` (mục 3) làm lint đỏ khi có tệp dưới `src/app/` không thuộc vùng nào; test `BaseAuth.ArchitectureTests` của KTB-CAU-01 kiểm tồn tại `src/frontend/angular.json`, `src/frontend/package.json`, `src/frontend/e2e/`.

### 2.2. Vùng `core`

**KTF-CAU-02 (BẮT BUỘC) — Nội dung của `core`.** `core` chỉ chứa thành phần có **đúng một thể hiện** cho toàn ứng dụng hoặc được mọi vùng khác dùng: store toàn ứng dụng, ApiService của các endpoint toàn ứng dụng (danh sách đóng ở KTF-IMP-04), interceptor, guard, directive và pipe dùng ở mọi nơi, cấu hình Transloco, xử lý lỗi toàn cục, hai trang toàn ứng dụng. Danh sách thư mục và thành phần (đóng — thêm thư mục mới phải sửa bảng này bằng PR sửa tài liệu trước):

| Thư mục | Thành phần | Trách nhiệm |
|---|---|---|
| `core/api/` | `api.generated.ts`, `ma-loi-quyen-han-gia-tri.generated.json` (sinh, không sửa tay); `paged-result.model.ts` (`PagedResult<T>`, viết tay theo DT-NG-04, khớp `api.md` API-10); `problem-details.model.ts` (`ProblemDetails` — bí danh schema OpenAPI) | Kiểu dùng chung sinh từ backend |
| `core/http/` | `correlation-id.interceptor.ts`, `idempotency-key.interceptor.ts`, `concurrency-token.interceptor.ts`, `concurrency-token.service.ts`, `bff-session.interceptor.ts` | Header kỹ thuật và phiên BFF (mục 6) |
| `core/problem-details/` | `problem-details.interceptor.ts`, `problem-details.service.ts` (`ProblemDetailsService`, cài đặt `ErrorHandler` của Angular) | Chuẩn hóa và hiển thị lỗi (mục 9) |
| `core/chu-the-hien-tai/` | `chu-the-hien-tai.store.ts` (`ChuTheHienTaiStore`), `chu-the-hien-tai-api.service.ts` (`ChuTheHienTaiApiService`), `chu-the-hien-tai.guard.ts` (`chuTheHienTaiGuard`), `chu-the-hien-tai.handlers.ts` | Chủ thể hiện tại, permission code, đăng xuất (mục 8) |
| `core/quyen-han/` | `co-quyen-han.guard.ts` (`coQuyenHanGuard`), `co-quyen-han.directive.ts` (`CoQuyenHanDirective`) | Ẩn/chặn giao diện theo permission code (mục 8) |
| `core/muc-menu/` | `muc-menu.store.ts` (`MucMenuStore`), `muc-menu-api.service.ts` (`MucMenuApiService`), `muc-menu.handlers.ts` | Cây mục menu của chủ thể (KTF-QH-05) |
| `core/ngon-ngu/` | `ngon-ngu.service.ts` (`NgonNguService`: loader và missing handler của Transloco, đổi ngôn ngữ), `tieu-de.service.ts` (`TieuDeService`: `TitleStrategy` dịch khóa tiêu đề), `ho-so-nguoi-dung-cua-toi-api.service.ts` (`HoSoNguoiDungCuaToiApiService`), `ho-so-nguoi-dung-cua-toi.handlers.ts` | Ngôn ngữ giao diện và tiêu đề trang (mục 10) |
| `core/thoi-diem/` | `dinh-dang-thoi-diem.pipe.ts` (`DinhDangThoiDiemPipe`), `dinh-dang-ngay.pipe.ts` (`DinhDangNgayPipe`) | Hiển thị thời điểm/ngày (KTF-I18N-05) |
| `core/thong-diep/` | `thong-diep.store.ts` (`ThongDiepStore`), `thong-diep-hub.service.ts` (`ThongDiepHubService`), `thong-diep-cua-toi-api.service.ts` (`ThongDiepCuaToiApiService`), `thong-diep-cua-toi.handlers.ts` | Thông điệp trong ứng dụng qua SignalR, số chưa đọc (KTF-AN-08) |
| `core/trang-tu-choi-truy-cap/` | `TrangTuChoiTruyCapComponent` | Route `/tu-choi-truy-cap` |
| `core/trang-khong-tim-thay/` | `TrangKhongTimThayComponent` | Route `/khong-tim-thay` |

Thành phần trong `core` được phép mang khái niệm của một module cụ thể trong tên (`ThongDiep`, `HoSoNguoiDungCuaToi`, `MucMenu`) **chỉ** khi nằm trong bảng trên — tương tự port của Building Blocks ở KTB-BB-03: đây là hợp đồng toàn ứng dụng mà `layout` cần.
*Kiểm chứng:* thủ công — reviewer từ chối thư mục/tệp mới dưới `core/` không có trong bảng; tự động — luật URL KTF-IMP-04 chặn `core` gọi endpoint ngoài danh sách.

### 2.3. Vùng `shared`

**KTF-CAU-03 (BẮT BUỘC) — Nội dung của `shared`.** `shared` chứa thành phần giao diện và tiện ích được **ít nhất hai feature** dùng, hoặc được `lo-trinh.md` `GD4-FE-03` chỉ định là dùng chung. Mỗi thành phần một thư mục `shared/<ten-kebab>/` chứa component và các tệp đi kèm. Thành phần `shared` không giữ trạng thái giữa hai lần dùng (không store `providedIn: 'root'`), không biết route của feature nào.

| Thành phần (GD4-FE-03) | Tên | Gọi API |
|---|---|---|
| Hộp thoại xác nhận (`Xoa`, `Khoa`, `ThuHoi`, `HuyKichHoat`, `DatLaiMfa`, `DatLaiMatKhau` — DoD-MH 8) | `HopThoaiXacNhanComponent` | Không |
| Tải lên tệp, hiển thị trạng thái quét | `BieuMauTaiLenTepComponent`, `TaiLenTepApiService` | `POST /api/v1/tep-tin/tep/tai-len`, `GET /api/v1/tep-tin/tep/{id}` |
| Hộp thoại hiển thị bí mật một lần (API key, client secret, recovery code) | `HopThoaiSecretComponent` | Không |
| Hiển thị dữ liệu cá nhân đã che kèm nút xem đầy đủ theo quyền hạn | `ChiTietDuLieuCaNhanComponent` | Không — feature truyền vào hàm gọi `Lay` của chính feature |
| Bảng danh sách có phân trang/sắp xếp/lọc gắn query string | (chờ từ điển, mục 14 dòng 1) | Không — feature truyền dữ liệu |
| Ô chọn đơn vị dạng cây | (chờ từ điển, mục 14 dòng 2), `CayDonViApiService` | `GET /api/v1/to-chuc/cay-don-vi` |
| Ô chọn mục danh mục | (chờ từ điển, mục 14 dòng 2), `DanhSachMucDanhMucApiService` | Endpoint `LayDanhSach` mục danh mục của CauHinh (đường dẫn chốt ở `GD3-CAUHINH-02`) |
| Hiển thị lỗi theo trường dưới ô nhập (KTF-LOI-03) | (chờ từ điển, mục 14 dòng 2) | Không |
| Feature tùy biến của SignalStore cho trạng thái gọi máy chủ (KTF-TT-03) | (chờ từ điển, mục 14 dòng 3) trong `shared/store/` | Không |

Thành phần `shared` có gọi API giữ ApiService của nó trong cùng thư mục; feature cần cùng endpoint đó dùng lại ApiService này, không viết ApiService thứ hai cho cùng endpoint (KTF-HTTP-02).
*Kiểm chứng:* thủ công — reviewer từ chối thành phần mới trong `shared/` chỉ được một feature dùng (đạt khi tìm thấy import từ ít nhất hai `features/<module-kebab>` khác nhau, hoặc thành phần nằm trong bảng trên); tự động — KTF-IMP-04 (URL) và ADR-0015 kiểm chứng (`providedIn: 'root'` chỉ trong `core`).

### 2.4. Vùng `layout`

**KTF-CAU-04 (BẮT BUỘC) — Nội dung của `layout`.** `layout` chứa **đúng** 5 component khung theo DT-NG-03 và `GD4-FE-02`, mỗi component một thư mục:

```text
layout/
├── khung-ung-dung/            # KhungUngDungComponent: đầu trang, menu, đường dẫn điều hướng, <router-outlet>, cuối trang
├── menu-dieu-huong/           # MenuDieuHuongComponent: cây mục menu từ MucMenuStore
├── dau-trang/                 # DauTrangComponent: tên hệ thống, chuyển ngôn ngữ, chuông thông điệp, menu tài khoản
├── cuoi-trang/                # CuoiTrangComponent
└── duong-dan-dieu-huong/      # DuongDanDieuHuongComponent: chuỗi tiêu đề route
```

`layout` không gọi API trực tiếp và không có ApiService; mọi dữ liệu lấy từ store của `core` (`ChuTheHienTaiStore`, `MucMenuStore`, `ThongDiepStore`, `NgonNguService`). Giao diện đáp ứng từ chiều rộng 360 px.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` (component dưới `layout/` có tên thuộc 5 tên khung, DT-NG-03); luật KTF-IMP-04 (không chuỗi `/api/`, `/bff/`, `/hubs/` trong `layout`); luật KTF-HTTP-01 (không inject `HttpClient` trong `layout`); e2e `GD5-E2E-02` chạy ở khung nhìn 360 × 640 không có thanh cuộn ngang ở trang danh sách.

### 2.5. Vùng `features`

**KTF-CAU-05 (BẮT BUỘC) — Cấu trúc một feature.** Mỗi module backend có đúng một thư mục `features/<module-kebab>/`. Ví dụ module PhanQuyen; mọi feature theo đúng mẫu này:

```text
features/phan-quyen/
├── phan-quyen.routes.ts                       # export default Routes của module (KTF-ROUTE-02)
├── vai-tro/                                   # một thư mục cho mỗi khái niệm có màn hình
│   ├── vai-tro.model.ts                       # bí danh kiểu từ api.generated.ts (DT-NG-04)
│   ├── vai-tro-api.service.ts                 # VaiTroApiService: mọi endpoint của khái niệm (KTF-HTTP-02)
│   ├── vai-tro-api.service.spec.ts
│   ├── vai-tro.handlers.ts                    # vaiTroHandlers: handler MSW (DT-NG-09)
│   ├── vai-tro.store.ts                       # VaiTroStore — chỉ khi đạt điều kiện KTF-TT-02
│   ├── vai-tro.store.spec.ts
│   ├── danh-sach-vai-tro/
│   │   ├── danh-sach-vai-tro.component.ts     # DanhSachVaiTroComponent
│   │   ├── danh-sach-vai-tro.component.html
│   │   ├── danh-sach-vai-tro.component.css
│   │   └── danh-sach-vai-tro.component.spec.ts
│   ├── bo-loc-vai-tro/                        # BoLocVaiTroComponent
│   ├── chi-tiet-vai-tro/                      # ChiTietVaiTroComponent
│   └── bieu-mau-vai-tro/                      # BieuMauVaiTroComponent (tạo và cập nhật)
├── phan-cong-vai-tro/
└── muc-menu/
```

Riêng `features/dinh-danh/` có thêm tệp `dang-nhap.routes.ts` chứa route công khai của luồng đăng nhập (KTF-ROUTE-01). Component của một khái niệm chỉ nằm dưới thư mục khái niệm đó; component ghép nhiều khái niệm của cùng module đặt ở thư mục của khái niệm chính của màn hình.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` (DT-NG-02, DT-NG-03: thư mục và tên tệp); thủ công — đạt khi mọi tệp `*-api.service.ts`, `*.model.ts`, `*.store.ts`, `*.handlers.ts` nằm ngay dưới thư mục khái niệm, mọi component nằm trong thư mục riêng dưới thư mục khái niệm.

## 3. Vùng và luật import

**KTF-IMP-01 (BẮT BUỘC) — Ma trận import giữa vùng.** ✓ = được phép, ✗ = cấm. "app" là các tệp gốc `src/app/app.*.ts`.

| Từ \ Tới | app | core | shared | layout | features (cùng module) | features (module khác) |
|---|---|---|---|---|---|---|
| app | — | ✓ | ✓ | ✓ | ✓ chỉ `import()` động (KTF-IMP-02) | ✓ chỉ `import()` động |
| core | ✗ | ✓ | ✗ | ✗ | ✗ | ✗ |
| shared | ✗ | ✓ | ✓ | ✗ | ✗ | ✗ |
| layout | ✗ | ✓ | ✓ | ✓ | ✗ | ✗ |
| features | ✗ | ✓ | ✓ | ✗ | ✓ | ✗ |

Hệ quả: `core` là vùng thấp nhất, không phụ thuộc vùng nào; một feature cần dữ liệu của module khác chỉ dùng thành phần `shared` (ô chọn đơn vị, ô chọn mục danh mục, tải lên tệp) hoặc store/ApiService của `core`; không feature nào import feature khác. Cấu hình mẫu (cú pháp chính xác xác minh với phiên bản `eslint-plugin-boundaries` ở `GD2-FE-01`; ma trận trên là chuẩn):

```js
// eslint.config.js (trích) — áp dụng cho tệp dưới src/app/**
settings: {
  'boundaries/elements': [
    { type: 'app', pattern: 'src/app/app.*.ts', mode: 'file' },
    { type: 'core', pattern: 'src/app/core' },
    { type: 'shared', pattern: 'src/app/shared' },
    { type: 'layout', pattern: 'src/app/layout' },
    { type: 'feature', pattern: 'src/app/features/*', capture: ['module'] },
  ],
},
rules: {
  'boundaries/no-unknown-files': 'error',
  'boundaries/element-types': ['error', {
    default: 'disallow',
    rules: [
      { from: 'app', allow: ['core', 'shared', 'layout', 'feature'] },
      { from: 'core', allow: ['core'] },
      { from: 'shared', allow: ['core', 'shared'] },
      { from: 'layout', allow: ['core', 'shared', 'layout'] },
      { from: 'feature', allow: ['core', 'shared', ['feature', { module: '${from.module}' }]] },
    ],
  }],
}
```

*Kiểm chứng:* `npm run lint` mức `error`; nghiệm thu `GD2-FE-01`: một import cố ý từ `features/a` sang `features/b` trên nhánh thử làm lint đỏ; thêm: import từ `core` sang `shared`, từ `shared` sang `layout`, từ `layout` sang `features` trên nhánh thử đều làm lint đỏ.

**KTF-IMP-02 (BẮT BUỘC) — Tệp gốc chỉ nạp feature bằng `import()` động.** `app.routes.ts` nạp feature bằng `loadChildren`/`loadComponent` với `import()` động; không tệp `src/app/app.*.ts` nào có câu lệnh `import ... from '.../features/...'` tĩnh. Lý do: import tĩnh đưa mã feature vào bundle khởi động, phá lazy loading (KTF-ROUTE-02).
*Kiểm chứng:* ESLint `no-restricted-syntax` cho `src/app/app.*.ts` với selector `ImportDeclaration[source.value=/\/features\//]` mức `error`.

**KTF-IMP-03 (BẮT BUỘC) — Thư viện bị cấm import.** Không tệp nào dưới `src/` import: `zone.js`; `@angular/ssr`, `@angular/platform-server`; `@angular/localize`; `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngrx/component-store`, `@ngxs/*`, `@tanstack/*`, `@datorama/akita`, `@ngneat/elf` (ADR-0015 QĐ 8); `angular-oauth2-oidc`, `angular-auth-oidc-client`, `oidc-client-ts` và mọi thư viện OIDC/OAuth phía trình duyệt (ADR-FE-05); `@ngx-translate/*` (ADR-FE-07); `moment`, `dayjs`, `luxon` (thời gian dùng `date-fns`, KTF-I18N-05); `jquery`. Gói mới chỉ được thêm khi có trong bảng thư viện được duyệt của ADR-0007 hoặc có ADR riêng (`tien-do.md` QD-013).
*Kiểm chứng:* ESLint `no-restricted-imports` (`paths` và `patterns`) mức `error`; job kiểm giấy phép npm của `GD2-CI-01`; script kiểm `package.json` của ADR-0015 mục Kiểm chứng.

**KTF-IMP-04 (BẮT BUỘC) — Đường dẫn API theo vùng.** Chuỗi literal hoặc template literal bắt đầu bằng `/api/`, `/bff/`, `/hubs/` chỉ được xuất hiện trong tệp `*-api.service.ts` và `thong-diep-hub.service.ts`, và giá trị phải thuộc phạm vi của vùng:

| Vùng | Đường dẫn được phép |
|---|---|
| `features/<module-kebab>` | Chỉ bắt đầu bằng `/api/v{n}/<module-kebab>/` của chính module đó |
| `core` | Danh sách đóng: `/bff/session`, `/bff/logout`, `/bff/login` (`ChuTheHienTaiApiService`; với `/bff/login` là phương thức trả chuỗi URL điều hướng kèm `returnUrl` đã mã hóa, được `chuTheHienTaiGuard`, `coQuyenHanGuard` và `bffSessionInterceptor` dùng); `GET /api/v1/phan-quyen/cua-toi/quyen-han` (`ChuTheHienTaiApiService`); `GET /api/v1/phan-quyen/cua-toi/muc-menu` (`MucMenuApiService`); `GET`, `PUT /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung` (`HoSoNguoiDungCuaToiApiService`); `/api/v1/thong-bao/cua-toi/thong-diep` và tài nguyên con của nó (`ThongDiepCuaToiApiService`); `/hubs/thong-bao` (`ThongDiepHubService`) |
| `shared` | Danh sách đóng ở bảng KTF-CAU-03 |
| `layout`, app | Không có |

Feature cần endpoint thuộc danh sách của `core`/`shared` (ví dụ trang hồ sơ của tôi trong `features/to-chuc` dùng `HoSoNguoiDungCuaToiApiService`) dùng ApiService đó qua import, không lặp lại đường dẫn. URL luôn tương đối (bắt đầu bằng `/`), không có giao thức và tên máy (KTF-AN-02).
*Kiểm chứng:* ESLint `no-restricted-syntax` sinh trong `eslint.config.js` bằng cách đọc danh sách thư mục dưới `src/app/features/` (thêm module không phải sửa cấu hình): với mỗi `features/<m>`, selector `Literal[value=/^\/api\/(?!v[0-9]+\/<m>\/)/]` và `TemplateElement[value.raw=/^\/api\/(?!v[0-9]+\/<m>\/)/]` mức `error`; với `core`, `shared` một regex tạo từ danh sách đóng; với `layout` và app, mọi literal bắt đầu bằng `/api/`, `/bff/`, `/hubs/` là lỗi; selector chặn literal `/bff/`, `/hubs/` ngoài `core`.

**KTF-IMP-05 (BẮT BUỘC) — Import bằng đường dẫn tương đối, không alias; resolver của ESLint nhận `.ts`.** `tsconfig.json` không khai báo `compilerOptions.paths`; import giữa tệp của ứng dụng dùng đường dẫn tương đối không ghi phần mở rộng. Lý do: không cần resolver TypeScript cho ESLint (resolver TypeScript phổ biến dùng giấy phép ISC, không thuộc tập D của ADR-0007 cho phụ thuộc trực tiếp). Tuy vậy resolver `node` mà `eslint-plugin-boundaries` dùng mặc định chỉ thử phần mở rộng `.js`, nên import tương đối tới tệp `.ts` sẽ **không phân giải được** và luật vùng KTF-IMP-01 có thể im lặng cho qua. Vì vậy `eslint.config.js` bắt buộc đặt:

```js
settings: {
  'import/resolver': { node: { extensions: ['.ts', '.js', '.mjs', '.json'] } },
  // cùng khối settings với 'boundaries/elements' của KTF-IMP-01
},
```

Resolver `node` là gói `eslint-import-resolver-node` (`MIT`); nếu `GD2-FE-01` xác minh nó không phải phụ thuộc có sẵn của `eslint-plugin-boundaries` thì thêm vào `devDependencies` (phụ thuộc trực tiếp, giấy phép thuộc tập D).
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` (phần quét cấu hình) đọc mọi `tsconfig*.json` của `src/frontend`: có khóa `compilerOptions.paths` thì thất bại; test cấu hình (Vitest, nạp `eslint.config.js`): `settings['import/resolver'].node.extensions` chứa `.ts`; nghiệm thu `GD2-FE-01` trên nhánh thử: import tương đối **không ghi phần mở rộng** từ `features/a/…` tới tệp `.ts` của `features/b/…` làm `npm run lint` đỏ với thông báo của `boundaries/element-types` (chứng minh import được phân giải; nếu resolver không nhận `.ts` thì lint xanh và nghiệm thu thất bại).

## 4. Component

**KTF-CMP-01 (BẮT BUỘC) — Standalone, OnPush, signal API.** Mọi component:
- standalone (không khai báo `standalone: false`; không có `@NgModule` trong mã của ta);
- `changeDetection: ChangeDetectionStrategy.OnPush` khai báo tường minh (kể cả khi phiên bản Angular đổi mặc định);
- dùng hàm `input()`, `input.required()`, `output()`, `model()`, `viewChild()`, `viewChildren()`, `contentChild()`, `contentChildren()`; **không** dùng decorator `@Input`, `@Output`, `@ViewChild`, `@ViewChildren`, `@ContentChild`, `@ContentChildren`, `@HostBinding`, `@HostListener` (dùng thuộc tính `host` của `@Component`/`@Directive`);
- inject bằng hàm `inject()`, không dùng tham số constructor;
- template dùng control flow `@if`, `@for` (có `track`), `@switch`; không dùng `*ngIf`, `*ngFor`, `*ngSwitch`, `ngClass`, `ngStyle` (dùng binding `[class.x]`, `[style.x]`).

*Kiểm chứng:* angular-eslint mức `error`: `@angular-eslint/prefer-standalone`, `@angular-eslint/prefer-on-push-component-change-detection`, `@angular-eslint/template/prefer-control-flow`, `@angular-eslint/prefer-inject` (tên rule chính xác xác minh với phiên bản angular-eslint ở `GD2-FE-01`); bổ sung không phụ thuộc phiên bản: `no-restricted-syntax` với selector `Decorator[expression.callee.name=/^(Input|Output|ViewChild|ViewChildren|ContentChild|ContentChildren|HostBinding|HostListener|NgModule)$/]` mức `error`.

**KTF-CMP-02 (BẮT BUỘC) — Zoneless: không vá phát hiện thay đổi.** Không import `NgZone`; không gọi `ChangeDetectorRef.detectChanges()`, `markForCheck()`, `ApplicationRef.tick()` trong mã ứng dụng. Mọi giá trị hiển thị trong template là signal, `computed`, input signal hoặc hằng; giá trị bất đồng bộ (Observable) được chuyển thành signal (`toSignal`, `rxMethod`, `rxResource`) trước khi vào template. Không dùng `async` pipe trên Observable tự tạo trong component.
*Kiểm chứng:* `no-restricted-imports` cấm `NgZone` từ `@angular/core`; `no-restricted-syntax` với selector `CallExpression[callee.property.name=/^(detectChanges|markForCheck|tick)$/]` mức `error`, áp dụng cho `src/app/**/*.ts` **trừ** `**/*.spec.ts` (khối `files`/`ignores` riêng trong `eslint.config.js`), vì test được phép gọi `fixture.detectChanges()` và `tick` của bộ đồng hồ giả; test component chạy với `provideZonelessChangeDetection()` (KTF-TEST-01) — giá trị không phải signal không cập nhật lên DOM nên test hiển thị đỏ.

**KTF-CMP-03 (BẮT BUỘC) — Phân vai component.** Theo loại giao diện của DT-NG-03:
- `Trang…`, `DanhSach…`, `ChiTiet…` dùng làm component cấp route: đọc tham số route qua input (`withComponentInputBinding`, KTF-ROUTE-03), lấy dữ liệu từ store hoặc `rxResource` (mục 5), không nhận dữ liệu nghiệp vụ qua input từ component cha.
- `BieuMau…`, `BoLoc…`, `HopThoai…` và component trong `shared/` là component trình bày hoặc nhập liệu: nhận dữ liệu qua `input()`, phát sự kiện qua `output()` (tên quá khứ, DT-NG-05), không inject store của feature. Ngoại lệ: `BieuMau…` được inject store của chính khái niệm khi biểu mẫu là route riêng (`/phan-quyen/vai-tro/tao`).
- Logic không thuộc giao diện (dựng request, ánh xạ dữ liệu, quy tắc hiển thị theo quyền) nằm trong store, ApiService hoặc `computed`, không nằm trong template.

*Kiểm chứng:* thủ công — đạt khi component `BoLoc…`, `HopThoai…` và component `shared/` không có `inject(<X>Store)`; component cấp route không có `input()` mang kiểu DTO.

**KTF-CMP-04 (BẮT BUỘC) — `effect()` chỉ cho tác dụng ra ngoài signal.** `effect()` chỉ được dùng để đồng bộ ra thứ không phải signal (DOM ngoài template, thư viện bên thứ ba, `document.documentElement.lang`). Không dùng `effect()` để gán signal khác (dùng `computed` hoặc `linkedSignal`); không gọi API trong `effect()` (dùng `rxMethod`/`rxResource`).
*Kiểm chứng:* thủ công — đạt khi thân mọi `effect()` không gọi `.set(`/`.update(` của signal và không gọi phương thức ApiService.

**KTF-CMP-05 (BẮT BUỘC) — Biểu mẫu theo DT-NG-08.** Biểu mẫu dùng reactive forms (`NonNullableFormBuilder`), không dùng template-driven forms (`ngModel`) và không dùng Signal Forms cho tới khi API đó ổn định (không còn nhãn experimental/developer preview) và tài liệu này được sửa. Validator phía client chỉ để hướng dẫn nhập (bắt buộc, độ dài tối đa, định dạng) với thông điệp từ khóa i18n; máy chủ luôn kiểm lại (NTLV-CAM-10) và lỗi trường từ máy chủ được gắn vào ô nhập (KTF-LOI-03). Không sao chép quy tắc nghiệp vụ cần đọc dữ liệu (trùng mã, tách nhiệm vụ) sang client.
*Kiểm chứng:* `no-restricted-imports` cấm `FormsModule` từ `@angular/forms` và mọi import từ đường dẫn Signal Forms của `@angular/forms`; thủ công — DT-NG-08.

**KTF-CMP-06 (BẮT BUỘC) — Provider toàn ứng dụng chỉ trong `app.config.ts`.** `app.config.ts` khai báo đúng các provider toàn ứng dụng: `provideBrowserGlobalErrorListeners()`, phát hiện thay đổi zoneless (nếu phiên bản đang dùng chưa mặc định), `provideRouter(routes, withComponentInputBinding(), …)` (KTF-ROUTE-03), `provideHttpClient(withInterceptors([...]), withXsrfConfiguration({...}))` (KTF-HTTP-04), Transloco (KTF-I18N-01), `{ provide: ErrorHandler, useExisting: ProblemDetailsService }` (KTF-LOI-04), `{ provide: TitleStrategy, useExisting: TieuDeService }`, provider của thư viện thành phần giao diện. Không component/route nào gọi `provideHttpClient`, `provideRouter`, `provideTransloco`.
*Kiểm chứng:* `no-restricted-syntax` với selector `CallExpression[callee.name=/^(provideHttpClient|provideRouter|provideTransloco)$/]` mức `error` cho mọi tệp trừ `src/app/app.config.ts` và tệp dưới `src/testing/`.

**KTF-CMP-07 (BẮT BUỘC) — Cấu hình TypeScript và trình biên dịch Angular.** `tsconfig.json` đặt tường minh `strict: true`, `noImplicitOverride`, `noPropertyAccessFromIndexSignature`, `noImplicitReturns`, `noFallthroughCasesInSwitch` (giữ từ scaffold); `angularCompilerOptions` đặt `strictTemplates: true`, `strictInjectionParameters: true`, `strictInputAccessModifiers: true`, `extendedDiagnostics` với mọi chẩn đoán ở mức `error`. Build production 0 cảnh báo (NTLV-DOD-01 dòng 2); budget của scaffold giữ nguyên (`initial` 500 kB cảnh báo/1 MB lỗi, `anyComponentStyle` 4 kB/8 kB) — nâng budget phải có lý do đo được trong mô tả PR.
*Kiểm chứng:* bước CI đọc `tsconfig.json` kiểm các khóa trên có giá trị `true`; `npm run build` không có dòng cảnh báo (CI tìm chuỗi `WARNING`/`▲ [WARNING]` trong log build và thất bại nếu có).

## 5. Trạng thái

**KTF-TT-01 (BẮT BUỘC) — Ba tầng theo ADR-0015.**

| Tầng | Công cụ | Vị trí | Cung cấp |
|---|---|---|---|
| Cục bộ một component | `signal`, `computed`, `linkedSignal`; `rxResource` cho dữ liệu máy chủ chỉ component đó đọc (KTF-TT-04) | Trong component | — |
| Dùng chung trong một feature | SignalStore `<KhaiNiem>Store` | `features/<module-kebab>/<khai-niem>/<khai-niem>.store.ts` | `providers` của route khái niệm (KTF-ROUTE-02); cấm `providedIn: 'root'` |
| Toàn ứng dụng | SignalStore | `core/` (đúng 3 store: `ChuTheHienTaiStore`, `MucMenuStore`, `ThongDiepStore`) | `providedIn: 'root'` |

Không có tầng thứ tư: không service giữ signal riêng thay store, không biến mức module (`let` ngoài lớp) giữ trạng thái.
*Kiểm chứng:* tự động theo ADR-0015 mục Kiểm chứng (`signalStore(` chỉ trong `*.store.ts`; `providedIn: 'root'` chỉ trong `src/app/core/`; `patchState` chỉ được gọi trong chính tệp store); `no-restricted-syntax` cấm `new BehaviorSubject`, `new ReplaySubject` trong `src/app/`; thủ công — đạt khi không lớp `@Injectable` nào ngoài `*.store.ts` có trường `signal(`/`WritableSignal` (ngoại lệ: `ConcurrencyTokenService` giữ `Map` siêu dữ liệu HTTP theo KTF-HTTP-06, không phải signal).

**KTF-TT-02 (BẮT BUỘC) — Điều kiện tạo store của feature.** Tạo `<KhaiNiem>Store` khi và chỉ khi trạng thái được **ít nhất hai component** đọc hoặc phải **sống qua điều hướng** giữa các route con của khái niệm (ví dụ bộ lọc và trang hiện tại của danh sách giữ nguyên khi mở chi tiết rồi quay lại; danh sách tải lại sau khi biểu mẫu lưu). Mỗi khái niệm tối đa một store. Màn hình chỉ một component đọc dữ liệu thì không tạo store (dùng `rxResource`, KTF-TT-04).
*Kiểm chứng:* thủ công — reviewer từ chối store chỉ được inject ở một component (ADR-0015 mục Kiểm chứng, dòng thủ công).

**KTF-TT-03 (BẮT BUỘC) — Hình dạng chuẩn của store gọi máy chủ.**

| Thành phần trạng thái | Kiểu | Áp dụng |
|---|---|---|
| Dữ liệu danh sách: `danhSach`, `soBanGhi` | `<KhaiNiem>TomTatDto[]`, `number` | Store có `layDanhSach` |
| Tham số danh sách: `page`, `pageSize`, `sort`, `q` và tham số lọc | Trùng tên và kiểu tham số query của API (DT-API-04, `api.md` API-09) | Store có `layDanhSach` |
| Dữ liệu một đối tượng: `<khaiNiem>` (ví dụ `vaiTro`) | `<KhaiNiem>Dto \| null` | Store có `lay` |
| Cờ đang chờ phản hồi đọc | `boolean` — tên (chờ từ điển, mục 14 dòng 4) | Mọi store gọi máy chủ |
| `loi` | `ProblemDetails \| null` — lỗi gần nhất của thao tác đọc | Mọi store gọi máy chủ |

- Hai thành phần cuối và hàm `rxMethod` chuẩn (đặt cờ, gọi ApiService với `switchMap`, ghi kết quả hoặc ghi `loi` và gọi `ProblemDetailsService.handleError`) được cung cấp bởi **một** feature tùy biến của SignalStore trong `shared/store/` (tên chờ từ điển, mục 14 dòng 3); mọi store gọi máy chủ dùng feature này, không tự viết lại (NTLV-CAM-11). Ghi lỗi vào `loi` **và** chuyển cho `ProblemDetailsService` là xử lý lỗi, không phải nuốt lỗi (NTLV-CAM-07); dòng `rxMethod` không bị kết thúc bởi một lỗi.
- Phương thức đọc: `layDanhSach()` (đọc lại theo tham số hiện tại), `lay(id)`. Phương thức đổi tham số danh sách đặt tham số rồi kích hoạt `layDanhSach` — tên phương thức theo DT-NG-05 (`capNhat…`).
- Phương thức ghi: `tao(command, idempotencyKey)`, `capNhat(id, request)`, `xoa(id)` và các động từ chuẩn khác của slice; là hàm `async` gọi `firstValueFrom(api.<…>())`, **không** dùng `switchMap`/`rxMethod` (ADR-0015 QĐ 3); thành công thì gọi lại `layDanhSach()`/`lay(id)` để có dữ liệu và `ETag` mới (KTF-HTTP-06), rồi trả kết quả cho component; thất bại thì để `Promise` bị từ chối với lỗi đã chuẩn hóa (KTF-LOI-01) — component khởi phát thao tác xử lý theo KTF-LOI-02.
- Trạng thái chỉ đổi bằng `patchState` trong store; bật chế độ bảo vệ trạng thái của `@ngrx/signals` (ADR-0015 QĐ 2).

*Kiểm chứng:* test Vitest của từng store (KTF-TEST-02); thủ công — đạt khi mọi store gọi máy chủ dùng feature tùy biến của `shared/store/` và có đúng các thành phần ở bảng theo phương thức nó có.

**KTF-TT-04 (BẮT BUỘC) — Đọc cục bộ bằng `rxResource`.** Component cấp route đọc dữ liệu mà không component nào khác cần (ví dụ `ChiTietTepComponent`) dùng `rxResource` với `params` là signal (input route) và `stream` gọi phương thức của ApiService. Không dùng `subscribe` trong component. Điều kiện: `rxResource` không còn nhãn experimental ở bản Angular 22.x đang dùng (xác minh và ghi vào báo cáo `GD2-FE-01`); nếu còn, quy tắc này được thay bằng "tạo `<KhaiNiem>Store` theo KTF-TT-03" (không viết mẫu thứ ba) và tài liệu được sửa trong cùng PR của `GD2-FE-01`.
*Kiểm chứng:* `no-restricted-syntax` với selector `CallExpression[callee.property.name='subscribe']` mức `error` cho tệp `*.component.ts`; thủ công — đạt khi mọi `rxResource` gọi phương thức ApiService.

**KTF-TT-05 (BẮT BUỘC) — Store toàn ứng dụng.**

| Store | Trạng thái | Nạp khi | Xóa khi |
|---|---|---|---|
| `ChuTheHienTaiStore` | Đã xác thực hay chưa; thông tin chủ thể từ `/bff/session`; tập permission code từ `GET /api/v1/phan-quyen/cua-toi/quyen-han` | Lần đầu một guard chạy (KTF-QH-02); nạp lại permission code khi nhận `403` mã `HeThong.QuyenHan.TuChoiTruyCap` (KTF-QH-04) | Đăng xuất (tải lại trang) |
| `MucMenuStore` | Cây mục menu từ `GET /api/v1/phan-quyen/cua-toi/muc-menu` | Sau khi `ChuTheHienTaiStore` xác nhận đã xác thực; nạp lại cùng lúc với permission code | Đăng xuất |
| `ThongDiepStore` | Số thông điệp chưa đọc; trạng thái kết nối hub | Sau khi đã xác thực; cập nhật khi hub đẩy thông điệp mới hoặc khi feature thong-bao đánh dấu đã đọc | Đăng xuất |

Không store nào giữ dữ liệu cá nhân ngoài thông tin chủ thể cần để hiển thị ở đầu trang.
*Kiểm chứng:* test Vitest của từng store với MSW (KTF-TEST-02); thủ công — đối chiếu bảng.

**KTF-TT-06 (BẮT BUỘC) — Dữ liệu cá nhân và bí mật không sống lâu hơn màn hình.** Giá trị "xem đầy đủ" của dữ liệu cá nhân và bí mật hiển thị một lần (API key, client secret, recovery code, khóa TOTP) chỉ nằm trong signal cục bộ của component hiển thị nó; không đưa vào store, không ghi log, không đưa vào query string hay tiêu đề trang; signal được đặt về `null` khi đóng hộp thoại.
*Kiểm chứng:* test Vitest của `HopThoaiSecretComponent` và `ChiTietDuLieuCaNhanComponent`: sau khi đóng, DOM và signal không còn giá trị; thủ công — đạt khi không DTO chứa trường bí mật/đầy đủ xuất hiện trong `withState` của store nào.

## 6. Giao tiếp HTTP và API

**KTF-HTTP-01 (BẮT BUỘC) — Chỉ ApiService dùng `HttpClient`.** `inject(HttpClient)` chỉ xuất hiện trong tệp `*-api.service.ts` và, ngoại lệ duy nhất, `core/ngon-ngu/ngon-ngu.service.ts` (đọc tệp i18n tĩnh, KTF-I18N-01). Component, store, guard, directive, pipe, interceptor không inject `HttpClient` (NTLV-CAM-11 ví dụ ❌). Không dùng `fetch`, `XMLHttpRequest` trực tiếp.
*Kiểm chứng:* `no-restricted-syntax` với selector `CallExpression[callee.name='inject'][arguments.0.name='HttpClient']` mức `error` cho mọi tệp trừ `*-api.service.ts` và `ngon-ngu.service.ts`; `no-restricted-globals` cấm `fetch`, `XMLHttpRequest` trong `src/app/`.

**KTF-HTTP-02 (BẮT BUỘC) — Hình dạng ApiService.**
- `@Injectable({ providedIn: 'root' })`, không trạng thái (không trường ngoài `HttpClient` được inject). Luật "`providedIn: 'root'` chỉ trong `core`" của ADR-0015 áp dụng cho `signalStore`, không cho ApiService không trạng thái.
- Một phương thức cho mỗi slice backend mà giao diện dùng; tên = động từ chuẩn của slice viết camelCase bỏ phần khái niệm (`VaiTroApiService.layDanhSach(query)`, `lay(id)`, `tao(command, idempotencyKey)`, `capNhat(id, request)`, `xoa(id)`, `khoiPhuc(id)`; tài nguyên con: `layDanhSachQuyenHan(vaiTroId)`, `ganQuyenHan(vaiTroId, quyenHanId)`).
- Kiểu tham số và kiểu trả về là bí danh trong `<khai-niem>.model.ts` (DT-NG-04); danh sách trả `PagedResult<<KhaiNiem>TomTatDto>`.
- Query string dựng bằng `HttpParams` từ đối tượng query; tham số rỗng/`null` không được gửi; mảng gửi bằng cách lặp tham số (`api.md` API-09).
- Mỗi endpoint (mỗi `operationId`) được gọi từ **đúng một** ApiService trong toàn ứng dụng.
- Phương thức của slice thuộc tập bắt buộc idempotency (`api.md` API-13: `Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`) có tham số bắt buộc `idempotencyKey: string` và gắn vào `HttpContext` (KTF-HTTP-05).

*Kiểm chứng:* test của ApiService với MSW (KTF-TEST-01): mỗi phương thức gửi đúng phương thức HTTP, đường dẫn, query, thân; handler MSW của endpoint thuộc tập API-13 trả `400` khi thiếu header `Idempotency-Key` (như backend), nên test quên tham số đỏ; thủ công — đạt khi tìm kiếm đường dẫn của một `operationId` trong `src/app/` chỉ ra một tệp.

**KTF-HTTP-03 (BẮT BUỘC) — Kiểu sinh từ OpenAPI, không khai báo tay.** Theo DT-NG-04. Tệp `api.generated.ts` và `ma-loi-quyen-han-gia-tri.generated.json` được sinh bằng script ở `src/frontend/scripts/` từ tệp OpenAPI xuất lúc build backend (`api.md` API-20) và được commit. Thay đổi API backend làm đổi tệp sinh phải nằm trong cùng PR với thay đổi backend.
*Kiểm chứng:* CI chạy lại bước sinh và thất bại nếu tệp khác bản đã commit (DT-NG-04, DT-I18N-03); script DT-NG-04 kiểm mọi kiểu export trong `*.model.ts` là bí danh của schema có trong OpenAPI.

**KTF-HTTP-04 (BẮT BUỘC) — Cấu hình `HttpClient` và thứ tự interceptor.** `provideHttpClient` trong `app.config.ts` với đúng các interceptor sau theo đúng thứ tự (request đi từ trên xuống, response đi từ dưới lên):

| # | Interceptor | Request | Response |
|---|---|---|---|
| 1 | `correlationIdInterceptor` | Gắn `X-Correlation-Id`: giá trị trong `HttpContext` (`CORRELATION_ID`) nếu có, ngược lại `crypto.randomUUID()` (`api.md` API-17) | — |
| 2 | `idempotencyKeyInterceptor` | Request `POST` có `IDEMPOTENCY_KEY` trong `HttpContext` → gắn `Idempotency-Key` | — |
| 3 | `concurrencyTokenInterceptor` | `PUT` và `DELETE` → gắn `If-Match` lấy từ `ConcurrencyTokenService` theo đường dẫn (KTF-HTTP-06) | Response có `ETag` → lưu theo đường dẫn; `DELETE` thành công → xóa mục |
| 4 | `bffSessionInterceptor` | — | `401` từ `/api/` khi `ChuTheHienTaiStore` đã xác thực → điều hướng toàn trang tới `/bff/login?returnUrl=<route hiện tại>`; trường hợp khác chỉ truyền lỗi tiếp (KTF-QH-03) |
| 5 | `problemDetailsInterceptor` | — | Mọi `HttpErrorResponse` → chuẩn hóa thân thành `ProblemDetails` (KTF-LOI-01) |

Cùng với `withXsrfConfiguration({ cookieName: '__Host-<maduan>-csrf', headerName: 'X-CSRF-TOKEN' })` (DT-API-06; trong repo base `__Host-baseauth-csrf`): Angular tự gắn header cho mọi request không phải `GET`/`HEAD` tới URL tương đối, khớp yêu cầu CSRF của BFF cho `/api/` và `/bff/logout` (KTB-BFF-01). Không viết interceptor CSRF riêng. Tên header chỉ được viết trong các interceptor trên (DT-API-06 phía frontend). `HttpBackend` của Angular được dùng phải hỗ trợ sự kiện tiến trình tải lên (`HttpEventType.UploadProgress`) cho `BieuMauTaiLenTepComponent`; nếu dùng `withFetch()` làm mất sự kiện này thì không dùng `withFetch()`.
*Kiểm chứng:* test Vitest cho từng interceptor (KTF-TEST-01); test `app.config` (trong `app.component.spec.ts`) kiểm thứ tự bằng một request qua MSW: request nhận được có `X-Correlation-Id` khớp regex UUID, request `POST` có cookie CSRF giả lập thì có `X-CSRF-TOKEN`; test của `BieuMauTaiLenTepComponent` nhận ít nhất một sự kiện tiến trình; `no-restricted-syntax` cấm literal `'X-Correlation-Id'`, `'Idempotency-Key'`, `'If-Match'`, `'X-CSRF-TOKEN'` ngoài `src/app/core/http/` và `app.config.ts`.

**KTF-HTTP-05 (BẮT BUỘC) — Idempotency key theo ý định người dùng.** Theo `api.md` API-13 mục 1:
1. Component khởi phát thao tác thuộc tập API-13 (thường là `BieuMau…`) giữ một signal cục bộ chứa idempotency key của ý định hiện tại.
2. Khi người dùng gửi: nếu signal rỗng thì sinh `crypto.randomUUID()` và lưu; truyền giá trị cho phương thức store/ApiService.
3. Giữ nguyên giá trị khi kết quả **chưa biết** (lỗi mạng — `status` 0 — hoặc `5xx`, `409` mã `HeThong.IdempotencyKey.XungDot`) và người dùng gửi lại mà **không đổi** dữ liệu biểu mẫu: máy chủ phát lại phản hồi đã lưu thay vì thực hiện lần hai.
4. Đặt signal về rỗng khi: thao tác thành công; nhận `4xx` khác `409` `HeThong.IdempotencyKey.XungDot`; giá trị biểu mẫu thay đổi (`valueChanges`).
5. Không tự động thử lại request ghi (không `retry` trên Observable ghi).

*Kiểm chứng:* test Vitest của một biểu mẫu mẫu (`BieuMauVaiTroComponent`) với MSW: lần gửi đầu trả lỗi mạng, lần gửi thứ hai không đổi dữ liệu mang cùng `Idempotency-Key`; sau khi sửa một ô, lần gửi tiếp mang khóa khác; sau thành công, mở biểu mẫu tạo mới mang khóa khác; `no-restricted-syntax` cấm `retry` (import từ `rxjs`) trong `*-api.service.ts` và `*.store.ts`.

**KTF-HTTP-06 (BẮT BUỘC) — Concurrency token qua `ETag`/`If-Match` tập trung.** Theo `api.md` API-14, API-15:
- `ConcurrencyTokenService` (`providedIn: 'root'`, `core/http/`) giữ `Map<string, string>` từ đường dẫn tài nguyên (không có query string) tới giá trị `ETag` gần nhất; chỉ `concurrencyTokenInterceptor` dùng service này; không giữ dữ liệu nghiệp vụ.
- `PUT` và `DELETE` dạng 3 tới một đường dẫn luôn mang `If-Match` bằng `ETag` gần nhất của **chính đường dẫn đó**; không có `ETag` thì request vẫn gửi và máy chủ trả `428` (lỗi lập trình, hiện như lỗi chung). Không bao giờ gửi `If-Match: *`. Hành động dạng 4 (`POST …/{id}/khoa`) không gắn `If-Match`.
- Hệ quả bắt buộc cho luồng giao diện: biểu mẫu cập nhật luôn nạp đối tượng bằng `lay(id)` trước khi hiển thị; thao tác `Xoa` từ danh sách mở `HopThoaiXacNhanComponent` sau khi gọi `lay(id)` (hiển thị tên đối tượng sắp xóa và có `ETag`); sau mọi thao tác ghi thành công, store nạp lại đối tượng/danh sách (KTF-TT-03).
- `412` (`HeThong.ConcurrencyToken.XungDot`): hiển thị thông báo theo khóa `loi.heThong.concurrencyToken.xungDot`, nạp lại đối tượng, giữ biểu mẫu mở với dữ liệu mới (người dùng nhập lại thay đổi).

*Kiểm chứng:* test Vitest của `concurrencyTokenInterceptor`: `GET /api/v1/x/y/1` trả `ETag: "5"` → `PUT /api/v1/x/y/1` mang `If-Match: "5"`; `PUT` trả `ETag: "6"` → lần `PUT` sau mang `"6"`; `DELETE` thành công → mục bị xóa; test của `BieuMauVaiTroComponent`: MSW trả `412` → biểu mẫu gọi lại `lay` và hiển thị thông báo.

**KTF-HTTP-07 (BẮT BUỘC) — Correlation ID theo thao tác.** Mặc định mỗi request một giá trị mới (interceptor). Thao tác người dùng gồm nhiều request liên tiếp (ví dụ `Xoa`: `lay` rồi `xoa`; lưu rồi nạp lại) truyền cùng một giá trị qua `HttpContext` `CORRELATION_ID` cho mọi request của thao tác. Giá trị correlation ID của lỗi được hiển thị cho người dùng ở lỗi `5xx`/lỗi mạng để báo bộ phận hỗ trợ (KTF-LOI-02).
*Kiểm chứng:* test Vitest của store mẫu: thao tác `xoa` sinh hai request có cùng `X-Correlation-Id`.

**KTF-HTTP-08 (BẮT BUỘC) — Danh sách gắn query string của route.** Trạng thái phân trang, sắp xếp, tìm kiếm, lọc của màn hình danh sách được phản ánh trên query string của route (DoD-MH 7) với **đúng tên tham số của API** (`page`, `pageSize`, `sort`, `q`, tham số lọc — DT-API-04); component danh sách đọc chúng qua input route (KTF-ROUTE-03) và đẩy vào store; thao tác đổi bộ lọc/trang gọi `router.navigate([], { queryParams, queryParamsHandling: 'merge' })`, không gọi API trực tiếp. Giá trị mặc định (`page=1`, `pageSize=20`) không ghi lên URL. Thời điểm trên query string ở dạng ISO 8601 UTC có `Z` (KTF-I18N-05).
*Kiểm chứng:* test Vitest của `DanhSach…Component` mẫu: đặt query string `?page=2&q=ke` → MSW nhận request với `page=2&q=ke`; đổi trang trên giao diện → URL đổi và request mới được gửi; e2e `GD5-E2E-02`: tải lại trang danh sách giữ nguyên bộ lọc.

**KTF-HTTP-09 (BẮT BUỘC) — Tải xuống và xuất tệp.** `TaiXuong` (`GET …/{id}/tai-xuong`) dùng điều hướng trình duyệt bằng thẻ `<a href="…" download>` tới đường dẫn tương đối của API (cookie phiên đi kèm, nội dung không đi qua bộ nhớ JavaScript; đường dẫn vẫn do ApiService cung cấp qua một phương thức trả chuỗi URL). `Xuat` (`POST` dạng 2) dùng `HttpClient` với `responseType: 'blob'` (để có `X-CSRF-TOKEN` và `Idempotency-Key` nếu cần), tạo `URL.createObjectURL`, kích hoạt tải bằng thẻ `<a>` tạm, gọi `URL.revokeObjectURL` ngay sau đó.
*Kiểm chứng:* test Vitest của component có nút tải xuống: `href` khớp đường dẫn API tương đối; test của thao tác xuất: `revokeObjectURL` được gọi.

**KTF-HTTP-10 (BẮT BUỘC) — Không thử lại tự động, không bộ đệm HTTP phía client.** Request đọc và ghi không có `retry`; không có interceptor bộ đệm (dữ liệu luôn lấy mới từ máy chủ; máy chủ trả `Cache-Control: no-store`, `api.md` API-16). Lý do: thử lại tự động request ghi tạo hiệu ứng lặp khi idempotency key không áp dụng; bộ đệm phía client giữ dữ liệu cá nhân sau khi rời màn hình (ADR-0015 phương án D).
*Kiểm chứng:* `no-restricted-imports` cấm `retry`, `retryWhen`, `shareReplay` từ `rxjs`/`rxjs/operators` trong `src/app/` trừ `thong-diep-hub.service.ts` (kết nối lại SignalR dùng cơ chế của thư viện, không dùng toán tử này).

## 7. Định tuyến và lazy loading

**KTF-ROUTE-01 (BẮT BUỘC) — Cây route gốc.** `app.routes.ts` có đúng cấu trúc sau:

```ts
export const routes: Routes = [
  // Khu công khai — không qua khung, không yêu cầu phiên
  { path: 'dang-nhap', loadChildren: () => import('./features/dinh-danh/dang-nhap.routes') },
  { path: 'dang-xuat', loadComponent: () => import('./features/dinh-danh/dang-xuat/trang-dang-xuat/trang-dang-xuat.component') },
  { path: 'tu-choi-truy-cap', component: TrangTuChoiTruyCapComponent, title: 'chung.tieuDe.tuChoiTruyCap' },
  { path: 'khong-tim-thay', component: TrangKhongTimThayComponent, title: 'chung.tieuDe.khongTimThay' },
  // Khu sau đăng nhập
  {
    path: '',
    component: KhungUngDungComponent,
    canActivate: [chuTheHienTaiGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'to-chuc/cua-toi/ho-so-nguoi-dung' },
      { path: 'dinh-danh', loadChildren: () => import('./features/dinh-danh/dinh-danh.routes') },
      { path: 'phan-quyen', loadChildren: () => import('./features/phan-quyen/phan-quyen.routes') },
      { path: 'to-chuc', loadChildren: () => import('./features/to-chuc/to-chuc.routes') },
      { path: 'nhat-ky', loadChildren: () => import('./features/nhat-ky/nhat-ky.routes') },
      { path: 'cau-hinh', loadChildren: () => import('./features/cau-hinh/cau-hinh.routes') },
      { path: 'thong-bao', loadChildren: () => import('./features/thong-bao/thong-bao.routes') },
      { path: 'tep-tin', loadChildren: () => import('./features/tep-tin/tep-tin.routes') },
      { path: 'tac-vu-nen', loadChildren: () => import('./features/tac-vu-nen/tac-vu-nen.routes') },
      // Module nghiệp vụ của dự án: thêm dòng sau 8 dòng trên (mục 13 bước 7).
    ],
  },
  { path: '**', redirectTo: 'khong-tim-thay' },
];
```

- Route con trực tiếp của khung gồm đúng: redirect `''`, 8 dòng `loadChildren` trên theo đúng thứ tự module của từ điển mục 2, rồi mỗi module nghiệp vụ của dự án đúng một dòng `{ path: '<module-kebab>', loadChildren: () => import('./features/<module-kebab>/<module-kebab>.routes') }` với `<module-kebab>` thuộc bảng "Module của dự án" của từ điển dự án.

- Khu công khai đóng: `/dang-nhap` (và route con của nó), `/dang-xuat`, `/tu-choi-truy-cap`, `/khong-tim-thay`, cùng các route công khai của luồng quên/đặt mật khẩu và xác nhận qua liên kết do quy tắc xác thực và CH-09 chốt (khi chốt, thêm vào danh sách này trong cùng PR). Route con của `/dang-nhap` (bước TOTP, passkey, recovery code, đăng ký MFA bắt buộc, đổi mật khẩu bắt buộc, đồng ý) do quy tắc xác thực và CH-09 quyết định, nằm trong `dang-nhap.routes.ts`.
- Trang mặc định sau đăng nhập là hồ sơ người dùng của tôi (mọi người dùng đều có, không cần permission code); dự án muốn trang chủ riêng phải thêm khái niệm vào từ điển dự án và sửa redirect.
- Khóa tiêu đề `chung.tieuDe.khongTimThay` cần có trong `vi.json`/`en.json` (họ A2, token hợp lệ).

*Kiểm chứng:* `src/routes.spec.ts` (KTF-ROUTE-05) kiểm: route cấp 1 ngoài khung thuộc khu công khai đóng; tập `path` của route con trực tiếp của khung (trừ redirect) **bằng đúng** tập dạng kebab của M (8 module hệ thống cộng module của từ điển dự án), mỗi `path` một lần, và mỗi route dùng `loadChildren`.

**KTF-ROUTE-02 (BẮT BUỘC) — Route của feature.** `features/<module-kebab>/<module-kebab>.routes.ts` `export default` một mảng `Routes`:
- Route cấp 1 là khái niệm (`vai-tro`) hoặc `cua-toi`; có `providers: [<KhaiNiem>Store, provideTranslocoScope('<module-kebab>')]` khi khái niệm có store (scope Transloco cũng có thể đặt một lần ở route rỗng bọc cả module).
- Route trang dùng `loadComponent` (mỗi trang một chunk), theo DT-NG-06: `''` (danh sách), `tao`, `:<khaiNiem>Id`, `:<khaiNiem>Id/cap-nhat`.
- Mỗi route trang có `title` là khóa i18n họ A1 và, nếu không nằm dưới `cua-toi`, có `data: { quyenHan: '<permission code>' }` cùng `canMatch: [coQuyenHanGuard]` (KTF-QH-02).
- Không preload chunk (không `withPreloading`): chủ thể chỉ tải chunk của màn hình được mở và được phép.

```ts
export default [
  {
    path: '',
    providers: [provideTranslocoScope('phan-quyen')],
    children: [
      {
        path: 'vai-tro',
        providers: [VaiTroStore],
        children: [
          { path: '', loadComponent: () => import('./vai-tro/danh-sach-vai-tro/danh-sach-vai-tro.component'),
            title: 'phanQuyen.vaiTro.tieuDe.danhSach', data: { quyenHan: 'PhanQuyen.VaiTro.Xem' }, canMatch: [coQuyenHanGuard] },
          { path: 'tao', loadComponent: () => import('./vai-tro/bieu-mau-vai-tro/bieu-mau-vai-tro.component'),
            title: 'phanQuyen.vaiTro.tieuDe.tao', data: { quyenHan: 'PhanQuyen.VaiTro.Tao' }, canMatch: [coQuyenHanGuard] },
          { path: ':vaiTroId', loadComponent: () => import('./vai-tro/chi-tiet-vai-tro/chi-tiet-vai-tro.component'),
            title: 'phanQuyen.vaiTro.tieuDe.chiTiet', data: { quyenHan: 'PhanQuyen.VaiTro.Xem' }, canMatch: [coQuyenHanGuard] },
          { path: ':vaiTroId/cap-nhat', loadComponent: () => import('./vai-tro/bieu-mau-vai-tro/bieu-mau-vai-tro.component'),
            title: 'phanQuyen.vaiTro.tieuDe.capNhat', data: { quyenHan: 'PhanQuyen.VaiTro.CapNhat' }, canMatch: [coQuyenHanGuard] },
        ],
      },
    ],
  },
] satisfies Routes;
```

Component được nạp bằng `loadComponent` được `export default` (một component mỗi tệp, DT-NG-03).
*Kiểm chứng:* `src/routes.spec.ts` (KTF-ROUTE-05); script `kiem-tra-tu-dien.mjs` (DT-NG-06: đoạn route, tham số, `data.quyenHan`).

**KTF-ROUTE-03 (BẮT BUỘC) — Tham số route vào component qua input.** `provideRouter(routes, withComponentInputBinding())`; component cấp route nhận `:vaiTroId` và query string bằng `input()` cùng tên; không inject `ActivatedRoute` để đọc tham số (trừ trong guard/resolver).
*Kiểm chứng:* `no-restricted-syntax` cấm `inject(ActivatedRoute)` trong `*.component.ts` mức `error`.

**KTF-ROUTE-04 (BẮT BUỘC) — Không resolver nạp dữ liệu.** Dữ liệu màn hình được nạp bởi store/`rxResource` sau khi component hiển thị (có trạng thái đang tải), không bằng resolver (resolver chặn điều hướng, che lỗi khỏi giao diện màn hình và nhân đôi nơi gọi API). Hậu tố `.resolver` của DT-NG-01 chỉ được dùng khi tài liệu này được sửa để cho phép một trường hợp cụ thể.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` hoặc ESLint: không tệp `*.resolver.ts` dưới `src/app/`.

**KTF-ROUTE-05 (BẮT BUỘC) — Test cây route.** `src/frontend/src/routes.spec.ts` (Vitest) nạp `routes` của `app.routes.ts`, gọi mọi `loadChildren` để có cây đầy đủ và kiểm, với mọi route có `component` hoặc `loadComponent` nằm dưới khung:
1. đường dẫn đầy đủ chứa đoạn `cua-toi` ⇔ route không có `data.quyenHan` (đối xứng DT-QH-04, DT-API-10);
2. route có `data.quyenHan` thì có `canMatch` chứa `coQuyenHanGuard` và giá trị nằm trong danh sách permission code của `ma-loi-quyen-han-gia-tri.generated.json`;
3. có `title` là khóa tồn tại trong tệp i18n tương ứng (`vi.json` của scope module hoặc tệp chung);
4. route cấp 1 ngoài khung thuộc khu công khai đóng của KTF-ROUTE-01.

*Kiểm chứng:* chính test này chạy trong `npm test` ở CI.

## 8. Xác thực, quyền hạn và menu phía giao diện

**KTF-QH-01 (BẮT BUỘC) — Giao diện chỉ phục vụ trải nghiệm; máy chủ luôn kiểm lại.** Guard, directive, menu ẩn/hiện theo permission code chỉ để người dùng không thấy chức năng không dùng được. Mọi quyết định quyền nằm ở Api (DT-QH-04, ADR-0005 QĐ 4); frontend không bao giờ bỏ qua một request vì "đã kiểm ở client", và không có mã nào giả định request thành công vì nút đã hiện. Không có logic phạm vi dữ liệu (`PhamViDuLieu`) phía client.
*Kiểm chứng:* integration test backend DT-QH-04 (mọi endpoint có permission code); e2e `GD5-E2E-01`: gọi trực tiếp endpoint quản trị bằng phiên của người dùng thiếu quyền (qua `page.request`) nhận `403`.

**KTF-QH-02 (BẮT BUỘC) — Hai guard.**
- `chuTheHienTaiGuard` (`canActivate` của route khung): yêu cầu `ChuTheHienTaiStore` nạp phiên (một lần, các lời gọi đồng thời dùng chung một lần nạp); chưa xác thực → điều hướng toàn trang tới `/bff/login?returnUrl=<đường dẫn đích>` (`DOCUMENT.location.assign`, không `Router.navigate`) và trả `false`.
- `coQuyenHanGuard` (`canMatch` của route trang có `data.quyenHan`): chờ cùng lần nạp phiên; chưa xác thực → xử lý như trên; đã xác thực nhưng thiếu permission code → trả `UrlTree` tới `/tu-choi-truy-cap`; đủ → `true`. Dùng `canMatch` để chunk của trang không được tải khi thiếu quyền.
- So khớp permission code phân biệt hoa thường, nguyên văn (DT-QH-01).
- `returnUrl` luôn là đường dẫn tương đối của ứng dụng (BFF từ chối giá trị khác, GD4-BFF-01).

*Kiểm chứng:* test Vitest của hai guard: chưa xác thực → `location.assign` được gọi với `/bff/login?returnUrl=%2Fphan-quyen%2Fvai-tro`; thiếu quyền → `UrlTree` `/tu-choi-truy-cap`; hai lần gọi guard đồng thời → MSW nhận đúng một request `/bff/session`.

**KTF-QH-03 (BẮT BUỘC) — Hết phiên.** `bffSessionInterceptor` xử lý response `401` cho request tới `/api/` **chỉ khi** `ChuTheHienTaiStore` đang ở trạng thái đã nạp phiên với kết quả đã xác thực (tức ứng dụng đang ở khu sau đăng nhập và phiên vừa hết hiệu lực): điều hướng toàn trang tới `/bff/login?returnUrl=<route hiện tại>` đúng một lần (các `401` đồng thời không điều hướng lặp). Mọi trường hợp khác — store chưa nạp phiên hoặc đã nạp với kết quả chưa xác thực, đặc biệt các route ẩn danh của luồng đăng nhập/quên mật khẩu dưới `/api/` gọi từ khu công khai `/dang-nhap` (`kien-truc-backend.md` KTB-BFF-01 dòng B) — interceptor không điều hướng, để component của bước đăng nhập hiển thị lỗi theo `code` (KTF-LOI-02). Trong mọi trường hợp lỗi vẫn được truyền tiếp cho bên gọi (không nuốt). Request `/bff/session` trả trạng thái chưa xác thực không bị coi là hết phiên (store tự xử lý). Dữ liệu biểu mẫu chưa lưu mất khi hết phiên — chấp nhận, vì giữ lại cần web storage (cấm, KTF-AN-01).

Hành vi chấp nhận được với tải xuống bằng `<a href download>` (KTF-HTTP-09) khi phiên đã hết: trình duyệt nhận `401` từ BFF và báo tải xuống thất bại trong giao diện tải xuống của trình duyệt (không có trang lỗi của ứng dụng, không lộ dữ liệu); thao tác kế tiếp của người dùng gửi request `/api/` qua `HttpClient` sẽ nhận `401` và được điều hướng đăng nhập theo quy tắc trên. Không thêm cơ chế kiểm tra phiên trước mỗi lần tải xuống.
*Kiểm chứng:* test Vitest của interceptor: (1) store đã xác thực, ba request song song cùng nhận `401` → `location.assign` được gọi một lần; (2) store chưa nạp phiên (khu công khai), request tới route ẩn danh của bước đăng nhập nhận `401` → `location.assign` không được gọi và bên gọi nhận lỗi có `code` của ProblemDetails; (3) store đã nạp với kết quả chưa xác thực, request `/api/` nhận `401` → không điều hướng; (4) request `/bff/session` nhận trạng thái chưa xác thực → không điều hướng; test Vitest của component bước đăng nhập (`GD4-FE-04`): MSW trả `401` cho bước nhập mật khẩu → thông báo lỗi theo khóa `loi.*` hiển thị trên trang, URL không đổi.

**KTF-QH-04 (BẮT BUỘC) — Directive ẩn/hiện và đồng bộ quyền.**
- `CoQuyenHanDirective` (structural, `*appCoQuyenHan="'PhanQuyen.VaiTro.Tao'"`) hiển thị nội dung khi chủ thể có permission code, phản ứng theo signal của store. Nút hành động, liên kết, cột thao tác của bảng luôn bọc bằng directive này với permission code của chính hành động (DoD-MH 3). Ẩn hẳn, không hiển thị dạng vô hiệu hóa.
- Giá trị truyền vào directive và `data.quyenHan` là **chuỗi literal** (không dựng chuỗi lúc chạy) để công cụ kiểm được.
- Nhận `403` mã `HeThong.QuyenHan.TuChoiTruyCap` ở bất kỳ request nào → `ChuTheHienTaiStore` và `MucMenuStore` nạp lại (quyền có thể vừa bị thu hồi); giao diện cập nhật theo signal.

*Kiểm chứng:* test Vitest của directive (có quyền → phần tử có trong DOM; không quyền → không có; store đổi → DOM đổi); script `kiem-tra-tu-dien.mjs` quét giá trị `appCoQuyenHan` trong template và `data.quyenHan` trong route: literal, khớp regex DT-QH-01, có trong `ma-loi-quyen-han-gia-tri.generated.json`; test của `problemDetailsInterceptor`/store: `403` mã trên → MSW nhận lại request `cua-toi/quyen-han` và `cua-toi/muc-menu`.

**KTF-QH-05 (BẮT BUỘC) — Menu động.** `MenuDieuHuongComponent` hiển thị cây từ `MucMenuStore`; máy chủ đã lọc theo quyền hạn của chủ thể (`GET /api/v1/phan-quyen/cua-toi/muc-menu`), frontend **không** lọc lại theo permission code (một nguồn sự thật). Ràng buộc hiển thị:
- `duongDan` chỉ được dùng làm `routerLink` khi khớp `^/[a-z0-9]+(-[a-z0-9]+)*(/[a-z0-9]+(-[a-z0-9]+)*)*$` (đường dẫn nội bộ theo DT-NG-06); không khớp → mục không hiển thị và `console.error` ở môi trường phát triển.
- `bieuTuong` là tên biểu tượng trong bộ biểu tượng của thư viện thành phần giao diện, được đóng gói cùng ứng dụng (KTF-AN-05); tên không có trong bộ → không hiển thị biểu tượng.
- Tên mục (`ten`) là dữ liệu do quản trị viên cập nhật, hiển thị nguyên văn ở mọi ngôn ngữ (xem mục 14 dòng 9).
- Mục đang mở được đánh dấu theo route hiện tại (`routerLinkActive`).

*Kiểm chứng:* test Vitest của `MenuDieuHuongComponent` với MSW: mục có `duongDan` `javascript:alert(1)` và `https://x.vn` không được hiển thị; e2e `GD5-E2E-02`: đăng nhập bằng tài khoản quản trị hệ thống, bấm lần lượt mọi mục menu, không mục nào dẫn tới `/khong-tim-thay` hay `/tu-choi-truy-cap`.

**KTF-QH-06 (BẮT BUỘC) — Đăng xuất.** Đăng xuất bằng `POST /bff/logout` qua `ChuTheHienTaiApiService` (có `X-CSRF-TOKEN`), sau đó điều hướng toàn trang theo phản hồi của BFF (đích do quy tắc xác thực quy định; mặc định `/dang-xuat`). Không có liên kết `GET` đăng xuất; không có đăng xuất chỉ điều hướng trong ứng dụng (ADR-0015 QĐ 6).
*Kiểm chứng:* test Vitest của menu tài khoản trong `DauTrangComponent`: bấm đăng xuất → MSW nhận `POST /bff/logout` có header `X-CSRF-TOKEN`, `location.assign` được gọi; e2e `GD5-E2E-01`: sau đăng xuất, nút "quay lại" của trình duyệt không hiển thị dữ liệu của phiên trước (ADR-0015 mục Kiểm chứng).

## 9. Xử lý lỗi

**KTF-LOI-01 (BẮT BUỘC) — Chuẩn hóa lỗi tại một chỗ.** `problemDetailsInterceptor` biến mọi `HttpErrorResponse` thành `HttpErrorResponse` có `error` kiểu `ProblemDetails` (bí danh schema OpenAPI, `core/api/problem-details.model.ts`):
- Thân là `application/problem+json` có `code` → giữ nguyên.
- Còn lại (lỗi mạng `status` 0, `502`/`503`/`504` do BFF/proxy, thân không đọc được) → dựng `ProblemDetails` với `status` của response, `code` `HeThong.Loi.KhongXacDinh`, `correlationId` lấy từ header response hoặc từ request.
- Lỗi được ném tiếp (`throwError`), không thay bằng giá trị rỗng.

*Kiểm chứng:* test Vitest của interceptor với ba ca: problem+json hợp lệ; `502` thân HTML; lỗi mạng — `error.code` lần lượt là mã gốc, `HeThong.Loi.KhongXacDinh`, `HeThong.Loi.KhongXacDinh`.

**KTF-LOI-02 (BẮT BUỘC) — Ai hiển thị lỗi nào.**

| Lỗi | Nơi xử lý | Hiển thị |
|---|---|---|
| `400` `HeThong.Request.KhongHopLe` có `errors` | Component biểu mẫu khởi phát, qua `ProblemDetailsService.handleError(loi, bieuMau)` | Lỗi gắn vào ô nhập theo `pointer` (KTF-LOI-03); phần tử không ánh xạ được vào ô nào hiển thị ở đầu biểu mẫu |
| `401` khi đã xác thực (hết phiên) | `bffSessionInterceptor` | Không hiển thị; điều hướng đăng nhập (KTF-QH-03) |
| `401` ở khu công khai (bước đăng nhập, quên mật khẩu) | Component của bước, qua `ProblemDetailsService.handleError(loi, bieuMau)` | Thông báo theo khóa `loi.*` của `code` trên trang; không điều hướng |
| `403`, `404` khi nạp dữ liệu của trang chi tiết/biểu mẫu cập nhật | Component cấp route | `router.navigate(['/tu-choi-truy-cap' hoặc '/khong-tim-thay'], { skipLocationChange: true })` |
| `403` mã `HeThong.QuyenHan.TuChoiTruyCap` ở bất kỳ đâu | Thêm: nạp lại quyền (KTF-QH-04) | Theo các dòng khác |
| `412` | Component biểu mẫu | KTF-HTTP-06 |
| `4xx` khác (`409`, `413`, `415`, `422`, `428`, `429`, `400` không có `errors`), lỗi khi nạp danh sách | `ProblemDetailsService.handleError(loi)` (store gọi cho thao tác đọc; component gọi cho thao tác ghi) | Thông báo ngắn (snackbar/toast của thư viện thành phần giao diện) với văn bản từ khóa `loi.*` của `code` |
| `5xx`, lỗi mạng, lỗi JavaScript không bắt | `ProblemDetailsService` (qua `ErrorHandler`) | Thông báo `loi.heThong.loi.khongXacDinh` kèm giá trị `correlationId` (nếu có) để báo hỗ trợ |

- Văn bản hiển thị **chỉ** lấy từ khóa i18n họ B1 sinh từ `code` (DT-I18N-03); không hiển thị `title`, `detail` của máy chủ (`api.md` API-07: frontend chỉ dựa vào `code`). Tham số giới hạn (`doDaiToiDa`, `doDaiToiThieu`, `giaTriToiDa`, `giaTriToiThieu`) được truyền làm tham số nội suy của khóa.
- Không thông báo chung chung không mã (NTLV-CAM-07): mọi thông báo lỗi tương ứng một `code`.
- Khóa của `code` không có trong tệp i18n (không xảy ra khi DT-I18N-03 xanh) → hiển thị khóa `loi.heThong.loi.khongXacDinh` và `console.error` ở môi trường phát triển.

*Kiểm chứng:* test Vitest của `ProblemDetailsService` cho từng dòng bảng; test của component mẫu (DoD-MH 9: "hiển thị lỗi trường từ ProblemDetails"); thủ công — đạt khi không template/TS nào đọc thuộc tính `detail` hoặc `title` của giá trị kiểu `ProblemDetails`.

**KTF-LOI-03 (BẮT BUỘC) — Ánh xạ lỗi trường.** `pointer` dạng `#/<ten>` ánh xạ tới control `<ten>` của `bieuMau` (tên control trùng thuộc tính JSON, DT-NG-08); `#/<danhSachX>/<chiSo>[/<ten>]` ánh xạ tới phần tử của `FormArray` `danhSachX`. Lỗi được đặt bằng `setErrors({ <code đã chuyển thành khóa>: thamSo })` trên control và hiển thị dưới ô nhập bằng thành phần dùng chung của `shared` (chờ từ điển, mục 14 dòng 2). `parameter` (lỗi query/route/header) không gắn vào ô nào, hiển thị ở đầu biểu mẫu.
*Kiểm chứng:* test Vitest của `ProblemDetailsService` với `errors` gồm `#/ma`, `#/danhSachQuyenHanId/2`, `parameter: 'Idempotency-Key'`: hai lỗi gắn đúng control, một lỗi ở đầu biểu mẫu.

**KTF-LOI-04 (BẮT BUỘC) — Bộ xử lý lỗi toàn cục duy nhất.** `ProblemDetailsService` là `ErrorHandler` duy nhất của ứng dụng (`{ provide: ErrorHandler, useExisting: ProblemDetailsService }`) và là điểm vào duy nhất để hiển thị lỗi: phương thức `handleError(loi: unknown, bieuMau?: FormGroup)` (tên do `ErrorHandler` của Angular đặt). Lỗi JavaScript không bắt và promise bị từ chối không xử lý (`provideBrowserGlobalErrorListeners()`) đi vào đây. Không component/store nào tự dịch mã lỗi hay tự gọi thư viện thông báo cho lỗi (NTLV-CAM-11).
*Kiểm chứng:* test Vitest: ném lỗi trong một component test → `ProblemDetailsService` hiển thị thông báo `loi.heThong.loi.khongXacDinh`; thủ công — đạt khi không component/store nào ngoài `problem-details.service.ts` dùng dịch vụ snackbar/toast của thư viện thành phần giao diện để hiển thị lỗi, và không tệp nào ngoài `ProblemDetailsService` dựng khóa `loi.*`.

**KTF-LOI-05 (BẮT BUỘC) — Không nuốt lỗi.** Theo NTLV-CAM-07 phía frontend: cấm `catchError(() => of(...))`, `catchError(() => EMPTY)`, `.catch(() => {})`, `try {} catch {}` rỗng, `subscribe({ error: () => {} })`. `catchError` chỉ được dùng trong interceptor (chuẩn hóa rồi ném tiếp) và trong feature tùy biến của `shared/store/` (ghi `loi` và gọi `ProblemDetailsService`). `console.log` bị cấm; `console.error` chỉ trong `problem-details.service.ts` và `ngon-ngu.service.ts`.
*Kiểm chứng:* ESLint `no-console` mức `error` (cho phép `error` chỉ ở hai tệp trên qua cấu hình theo tệp); `no-restricted-syntax` cấm `CallExpression[callee.name='catchError']` ngoài `src/app/core/` và `src/app/shared/store/`; `no-empty` với `allowEmptyCatch: false`; lệnh "CAM-07" của NTLV-RV-04.

## 10. Đa ngôn ngữ và thời gian

**KTF-I18N-01 (BẮT BUỘC) — Cấu hình Transloco.** `provideTransloco` trong `app.config.ts` với: `availableLangs: ['vi', 'en']`, `defaultLang: 'vi'`, `fallbackLang: 'vi'`, `reRenderOnLangChange: true`, `prodMode` bật ở build production, loader là `NgonNguService` đọc `i18n/<lang>.json` và `i18n/<module-kebab>/<lang>.json` (DT-I18N-01) bằng `HttpClient`. Tệp i18n là tệp tĩnh cùng origin, không thuộc `/api/`, nên `NgonNguService` là ngoại lệ duy nhất được inject `HttpClient` ngoài `*-api.service.ts` (KTF-HTTP-01). Missing handler là `NgonNguService`: môi trường test và phát triển ném lỗi khi thiếu khóa (test component đỏ khi template dùng khóa không tồn tại); production trả khóa và `console.error`.
*Kiểm chứng:* test Vitest của `NgonNguService` (đọc đúng đường dẫn scope; thiếu khóa ở môi trường test → ném lỗi); `src/i18n.spec.ts` (DT-I18N-01..04).

**KTF-I18N-02 (BẮT BUỘC) — Dùng khóa trong mã.** Template dùng pipe `transloco` hoặc directive `*transloco`; TS chỉ dịch trong `ProblemDetailsService`, `TieuDeService`, `NgonNguService`. Khóa họ A (A1, A2) viết **literal đầy đủ** (không ghép chuỗi lúc chạy); khóa họ B được tạo từ mã bằng **một** hàm biến đổi của DT-I18N-03 đặt trong `core/ngon-ngu/` (tên chờ từ điển, mục 14 dòng 5) — cùng hàm dùng cho mã lỗi, permission code (hiển thị tên quyền hạn ở màn hình phân quyền) và giá trị enum (`giaTri.*`). Mọi văn bản hiển thị là khóa i18n có ở cả `vi.json` và `en.json` (DoD-MH 4); không có chuỗi tiếng Việt/tiếng Anh viết cứng trong template (trừ ký hiệu không cần dịch).
*Kiểm chứng:* missing handler ném lỗi trong test (KTF-I18N-01); angular-eslint `@angular-eslint/template/i18n` không áp dụng (dùng Transloco) — thay bằng script `kiem-tra-tu-dien.mjs` bước quét template: nút văn bản (text node) chứa chữ cái ngoài nội suy `{{ }}` là lỗi.

**KTF-I18N-03 (BẮT BUỘC) — Chọn và lưu ngôn ngữ.** Khu công khai: `vi` mặc định, người dùng chuyển được trong phiên trang, không lưu. Sau đăng nhập: ngôn ngữ lấy từ `ngonNgu` của hồ sơ người dùng (`HoSoNguoiDungCuaToiApiService`); chuyển ngôn ngữ ở `DauTrangComponent` gọi `NgonNguService.capNhat(ngonNgu)`: đặt ngôn ngữ hoạt động của Transloco, đặt `document.documentElement.lang`, đặt locale của bộ điều hợp ngày của thư viện thành phần giao diện, và lưu vào hồ sơ qua endpoint tự phục vụ của ToChuc (`GD4-FE-01` phạm vi 5). Không dùng web storage, không cookie do JavaScript đặt (KTF-AN-01).
*Kiểm chứng:* test Vitest của `NgonNguService`: `capNhat('en')` → ngôn ngữ hoạt động `en`, `<html lang="en">`, MSW nhận request cập nhật hồ sơ; e2e `GD5-E2E-01`: chuyển sang `en`, đăng xuất, đăng nhập lại → giao diện `en`.

**KTF-I18N-04 (BẮT BUỘC) — Tiêu đề trang.** `TieuDeService` (cài đặt `TitleStrategy`; tên chờ từ điển, mục 14 dòng 17 — từ điển hiện định nghĩa `TieuDe` là tiêu đề thông điệp/mẫu của ThongBao) dịch `title` của route (khóa i18n) và đặt `document.title` dạng `<tiêu đề trang> — <tên hệ thống>`; dịch lại khi đổi ngôn ngữ. `DuongDanDieuHuongComponent` dựng chuỗi đường dẫn điều hướng từ `title` của các route cha có `title`.
*Kiểm chứng:* test Vitest của `TieuDeService`: điều hướng tới route có `title: 'phanQuyen.vaiTro.tieuDe.danhSach'` → `document.title` chứa bản dịch; đổi ngôn ngữ → `document.title` đổi.

**KTF-I18N-05 (BẮT BUỘC) — Thời điểm và ngày.**
- Máy chủ trả thời điểm ISO 8601 UTC có `Z` (`api.md` API-19); frontend giữ nguyên chuỗi trong DTO, chỉ chuyển đổi khi hiển thị.
- Hiển thị thời điểm: `DinhDangThoiDiemPipe` — múi giờ `Asia/Ho_Chi_Minh` **bất kể múi giờ của trình duyệt**, định dạng `dd/MM/yyyy HH:mm` (DoD-MH 5) cho cả `vi` và `en`, dùng `date-fns` với hỗ trợ múi giờ của `@date-fns/tz` (gói `MIT`, cần dòng trong bảng thư viện ADR-0007 — mục 14 dòng 10).
- Hiển thị ngày lịch (`DateOnly`, ví dụ `ngaySinh`): `DinhDangNgayPipe`, định dạng `dd/MM/yyyy`, **không** chuyển múi giờ (chuỗi `yyyy-MM-dd` được đọc như ngày lịch, không qua `new Date(chuoi)`).
- Nhập thời điểm: giá trị người dùng chọn được hiểu là giờ `Asia/Ho_Chi_Minh` và gửi lên dạng ISO 8601 UTC có `Z`. Nhập ngày lịch: gửi `yyyy-MM-dd`, không dùng `Date.toISOString()` (lệch ngày khi múi giờ trình duyệt khác UTC).
- Không dùng `DatePipe` của Angular cho dữ liệu nghiệp vụ (dùng múi giờ trình duyệt).

*Kiểm chứng:* múi giờ của tiến trình Node chỉ đặt được trước khi tiến trình khởi động, nên `package.json` có script `test:tz` chạy Vitest **hai lần nối tiếp**, mỗi lần một tiến trình riêng với biến môi trường khác nhau, chỉ cho các tệp test thời điểm/ngày: `cross-env TZ=America/New_York vitest run src/app/core/thoi-diem` rồi `cross-env TZ=UTC vitest run src/app/core/thoi-diem` (hoặc tương đương không cần gói `cross-env` nếu builder `@angular/build:unit-test` nhận biến môi trường trực tiếp — chốt ở `GD2-FE-01`; gói thêm phải theo ADR-0007); job `ci-frontend.yml` chạy `npm run test:tz` ngoài `npm test`; mỗi tệp test thời điểm khẳng định ở đầu tệp rằng `Intl.DateTimeFormat().resolvedOptions().timeZone` bằng giá trị của `process.env.TZ` (để lần chạy không đặt được múi giờ làm test đỏ thay vì xanh giả). Ca kiểm của hai pipe ở cả hai lần chạy: `'2026-11-28T17:30:00.000000Z'` → `29/11/2026 00:30`; `'2026-11-28'` → `28/11/2026`; test hàm chuyển giá trị nhập: 10:00 ngày 28/11/2026 giờ Việt Nam → `2026-11-28T03:00:00.000Z`; `no-restricted-syntax` cấm pipe `date` trong template (kiểm bằng script quét template: `| date` là lỗi).

## 11. An ninh trình duyệt

**KTF-AN-01 (BẮT BUỘC) — Không lưu trữ phía trình duyệt.** Danh sách khóa web storage được phép (ADR-0015 QĐ 5) là rỗng: mã ứng dụng không dùng `localStorage`, `sessionStorage`, `indexedDB`, `caches` (Cache Storage), không ghi `document.cookie`, không đăng ký service worker. Token không bao giờ có trong trình duyệt (ADR-FE-05): không đặt header `Authorization`, không đọc/ghi token ở bất kỳ dạng nào.
*Kiểm chứng:* ESLint `no-restricted-globals` (`localStorage`, `sessionStorage`, `indexedDB`, `caches`) và `no-restricted-properties` (`window.localStorage`, `window.sessionStorage`, `window.indexedDB`, `document.cookie`, `navigator.serviceWorker`) mức `error`; `no-restricted-syntax` cấm literal `'Authorization'` trong `src/app/`; e2e (ADR-0015 mục Kiểm chứng), đọc cookie bằng `context.cookies()` của Playwright (thấy cả cookie `HttpOnly`), tập cookie theo `kien-truc-backend.md` KTB-BFF-01 mục "Tập cookie trình duyệt giữ":
1. sau đăng nhập: `localStorage`, `sessionStorage` của origin BFF rỗng; tập tên cookie bằng đúng {`__Host-<maduan>-bff`, `__Host-<maduan>-csrf`, cookie phiên đăng nhập của Identity (tên theo `kien-truc-backend.md` mục 16 dòng 18)}; không còn cookie tạm của handler OpenID Connect và cookie bước MFA trung gian; mọi cookie có tiền tố `__Host-`, `Secure`, `SameSite=Strict`, và `HttpOnly` trừ `__Host-<maduan>-csrf`;
2. sau đăng xuất: web storage rỗng; không còn `__Host-<maduan>-bff` và không còn cookie nào của Identity; cookie còn lại (nếu có) chỉ là `__Host-<maduan>-csrf`.

**KTF-AN-02 (BẮT BUỘC) — Một origin, URL tương đối.** Mọi request tới `/api/`, `/bff/`, `/hubs/`, `i18n/` dùng URL tương đối; không có hằng địa chỉ máy chủ (`API_URL`, `environment.apiUrl`), không chuỗi `http://`/`https://` trong mã gọi HTTP. Không có tệp `environments/` chứa địa chỉ: môi trường dev dùng proxy của BFF qua AppHost (`kien-truc-backend.md` KTB-BFF-01 dòng G), production cùng origin.
*Kiểm chứng:* `no-restricted-syntax` cấm literal khớp `^https?://` trong `src/app/` (ngoại lệ: không có); script `kiem-tra-tu-dien.mjs`: không thư mục `src/environments/`.

**KTF-AN-03 (BẮT BUỘC) — Tương thích CSP nonce và Trusted Types.** CSP của BFF cho tài liệu HTML: `script-src 'nonce-…' 'strict-dynamic'`, `style-src 'nonce-…'`, `require-trusted-types-for 'script'`, `trusted-types angular angular#bundler` (`lo-trinh.md` GD4-BFF-01, NTLV-CAM-10). Frontend bảo đảm:
- **Mã nguồn `src/index.html`** không có `<script>`, `<style>`, thuộc tính `on*`, `style="…"` inline; phần tử gốc là `<app-root ngCspNonce="<giá trị giữ chỗ>">` với giá trị giữ chỗ do `GD4-BFF-01` định nghĩa (Angular dùng thuộc tính này để gắn nonce cho thẻ `<style>` nó sinh **lúc chạy**).
- **Bản build `dist/…/browser/index.html`:** mọi thẻ `<script>` (kể cả `type="module"`), mọi `<link rel="stylesheet">` và mọi `<link rel="modulepreload">` do Angular CLI sinh đều mang thuộc tính `nonce="<giá trị giữ chỗ>"` (cùng giá trị giữ chỗ như trên) để BFF thay bằng nonce của request. Lý do: với `'strict-dynamic'`, thẻ script trong HTML chỉ chạy khi mang nonce hợp lệ; `style-src` chỉ theo nonce nên stylesheet ngoài cũng cần nonce; `ngCspNonce` không tác động lên các thẻ này. Nếu Angular CLI không tự gắn, một bước sau build (script trong `src/frontend/scripts/`, chạy trong `npm run build`) gắn thuộc tính; bước này không đụng tới thuộc tính `integrity` (KTF-AN-04).
- **Tùy chọn `security.autoCsp` của Angular CLI tắt** (khai báo tường minh `false` trong `angular.json`): `autoCsp` sinh CSP dựa trên hash và script nạp động trong `index.html`, xung đột với mô hình nonce do BFF cấp mỗi request.
- **Trusted Types:** chỉ thị `trusted-types` của BFF liệt kê đúng `angular` (policy của Angular cho giá trị đã làm sạch) và `angular#bundler` (policy mà bộ đóng gói của Angular CLI dùng khi nạp chunk lazy); khi có ADR cho phép hiển thị HTML qua DOMPurify (KTF-AN-06), tên policy đó được thêm vào chỉ thị trong cùng PR. Không thêm `'allow-duplicates'`, không thêm `angular#unsafe-bypass` (tương ứng các hàm `bypassSecurityTrust…` bị cấm ở KTF-AN-06), không thêm `angular#unsafe-jit` (không biên dịch JIT ở production).
- Template không có thuộc tính `style="…"` tĩnh; dùng lớp Tailwind/CSS hoặc binding `[style.x]` (CSSOM, không cần `'unsafe-inline'`).
- Không `eval`, `new Function`, `setTimeout`/`setInterval` với chuỗi.

*Kiểm chứng:* angular-eslint `@angular-eslint/template/no-inline-styles` (cho phép `allowBindToStyle`) mức `error`; ESLint `no-eval`, `no-implied-eval`, `no-new-func` mức `error`; test (Vitest, đọc tệp) `src/index.html` không khớp `<script`, `<style`, `\son[a-z]+=`, `style=`; bước CI sau `npm run build` (`ci-frontend.yml`) đọc `dist/…/browser/index.html`: mọi thẻ `<script`, `<link rel="stylesheet"`, `<link rel="modulepreload"` có `nonce="<giá trị giữ chỗ>"`, không thẻ `<style>` nào thiếu nonce, không có thẻ `<meta http-equiv="Content-Security-Policy"`; bước CI đọc `angular.json`: `security.autoCsp` bằng `false` ở cấu hình production; `BaseAuth.Bff.IntegrationTests` (`kien-truc-backend.md` KTB-BFF-01): header CSP của `index.html` chứa `trusted-types angular angular#bundler` và `require-trusted-types-for 'script'`; e2e chạy với CSP thật của BFF, fixture `dangNhapFixture` bắt sự kiện `securitypolicyviolation` và làm test đỏ khi có, gồm cả màn hình nạp chunk lazy (nghiệm thu `GD4-FE-01`).

**KTF-AN-04 (BẮT BUỘC) — Cấu hình build không sinh mã inline.** `angular.json` cấu hình production: `optimization.styles.inlineCritical: false` (tính năng inline CSS quan trọng sinh thẻ `<style>` và thuộc tính `onload` inline trong `index.html`, vi phạm CSP); không bật SSR/prerender; `subresourceIntegrity: true` cho tệp script/style được phát hành.
*Kiểm chứng:* bước CI đọc `angular.json` kiểm hai giá trị trên; test `index.html` của bản build trong `dist/` không chứa `onload=` và mọi thẻ `<script>`/`<link rel="stylesheet">` có `integrity`.

**KTF-AN-05 (BẮT BUỘC) — Không tài nguyên từ bên ngoài.** Font, biểu tượng, ảnh, script, stylesheet đều được đóng gói từ gói npm hoặc thư mục `public/` và phục vụ từ origin của BFF; không CDN (Google Fonts, bộ biểu tượng từ CDN), không ảnh từ miền khác (CSP `default-src 'self'`).
*Kiểm chứng:* test đọc `index.html`, `styles.css`, mọi `*.component.css` và template: không chuỗi `http://`/`https://` trong `src=`, `href=`, `url(`, `@import`; e2e fixture ghi mọi request của trang và làm test đỏ khi có request tới origin khác origin BFF.

**KTF-AN-06 (BẮT BUỘC) — Không chèn HTML, Trusted Types.** Theo NTLV-CAM-10: không gọi `bypassSecurityTrustHtml`, `bypassSecurityTrustStyle`, `bypassSecurityTrustScript`, `bypassSecurityTrustUrl`, `bypassSecurityTrustResourceUrl`; không gán `innerHTML`, `outerHTML`, không gọi `insertAdjacentHTML`, `document.write`; không binding `[innerHTML]`/`[outerHTML]` trong template; không gọi `trustedTypes.createPolicy` trong mã của ta (policy `angular`, `angular#bundler` do Angular và bộ đóng gói tạo, được cho phép ở chỉ thị `trusted-types` của KTF-AN-03, không phải mã của ta). Ngoại lệ duy nhất: vị trí hiển thị HTML được ADR cho phép đích danh, đi qua DOMPurify bên trong Trusted Types policy duy nhất của ứng dụng (`lo-trinh.md` GD4-FE-01 phạm vi 7); khi có ADR đó, tài liệu này thêm tệp được miễn vào quy tắc.
*Kiểm chứng:* `no-restricted-syntax` với selector `MemberExpression[property.name=/^(bypassSecurityTrust(Html|Style|Script|Url|ResourceUrl)|innerHTML|outerHTML|insertAdjacentHTML|createPolicy)$/]` và `CallExpression[callee.object.name='document'][callee.property.name='write']` mức `error`; script quét template: thuộc tính `[innerHTML]`, `[outerHTML]` là lỗi; e2e chạy với `require-trusted-types-for 'script'` không có vi phạm (KTF-AN-03).

**KTF-AN-07 (BẮT BUỘC) — Ô nhập nhạy cảm.** Ô mật khẩu hiện tại `autocomplete="current-password"`, mật khẩu mới `autocomplete="new-password"`, mã TOTP `autocomplete="one-time-code"` và `inputmode="numeric"`; ô tên đăng nhập `autocomplete="username"`. Mật khẩu, mã TOTP, recovery code không được đặt lên query string, không đưa vào store, không ghi `console`; control chứa mật khẩu được `reset()` sau khi gửi (thành công hay thất bại).
*Kiểm chứng:* test Vitest của các biểu mẫu thuộc `GD4-FE-04` kiểm thuộc tính `autocomplete`; test kiểm control mật khẩu rỗng sau khi MSW trả lỗi.

**KTF-AN-08 (BẮT BUỘC) — Kết nối SignalR.** `ThongDiepHubService` mở **một** kết nối tới `/hubs/thong-bao` (cùng origin, xác thực bằng cookie BFF; BFF gắn bearer token khi chuyển tiếp — KTB-BFF-01) chỉ sau khi `ChuTheHienTaiStore` xác nhận đã xác thực; dùng transport WebSockets với `skipNegotiation: true` (không có request `POST` negotiate không mang `X-CSRF-TOKEN`; chống CSRF WebSocket dựa vào `SameSite=Strict` và kiểm tra `Origin` của BFF); `withAutomaticReconnect()`; phương thức nhận theo hợp đồng hub của backend (`IThongBaoClient.NhanThongDiep`). Kết nối thất bại vĩnh viễn không điều hướng (request `/api/` kế tiếp xử lý hết phiên theo KTF-QH-03); trạng thái kết nối hiển thị qua `ThongDiepStore`. Dữ liệu đẩy qua hub chỉ được hiển thị bằng nội suy văn bản (không HTML, KTF-AN-06). Yêu cầu hạ tầng: proxy trước BFF của đơn vị triển khai phải chuyển tiếp WebSocket (ghi trong tài liệu triển khai).
*Kiểm chứng:* test Vitest của `ThongDiepHubService` với bản giả của `HubConnectionBuilder`: cấu hình transport và `skipNegotiation` đúng; chưa xác thực → không kết nối; e2e `GD5-E2E-01`: gửi thông điệp trong ứng dụng từ phía quản trị → số chưa đọc ở đầu trang của người nhận tăng mà không tải lại trang.

**KTF-AN-09 (BẮT BUỘC) — Liên kết ra ngoài.** Liên kết tới miền khác (nếu có trong nội dung do base viết) mở với `target="_blank"` kèm `rel="noopener noreferrer"`. Base không có liên kết ra ngoài trong khung và màn hình hệ thống.
*Kiểm chứng:* script quét template: mọi `target="_blank"` có `rel` chứa `noopener` và `noreferrer`.

## 12. Kiểm thử và kiểm chứng tự động

**KTF-TEST-01 (BẮT BUỘC) — Unit/component test.** Vitest (builder `@angular/build:unit-test` của scaffold) + `@testing-library/angular`; tệp `<ten-goc>.spec.ts` cạnh tệp nguồn (DT-NG-09). Mọi test chạy zoneless (`provideZonelessChangeDetection()` trong cấu hình test chung ở `src/testing/` nếu phiên bản chưa mặc định). HTTP chỉ được giả lập bằng MSW: handler đặt trong `<khai-niem>.handlers.ts` cạnh ApiService (DT-NG-09), máy chủ MSW khởi tạo ở `src/testing/` với `onUnhandledRequest: 'error'`; không dùng `HttpTestingController`, không giả lập ApiService bằng đối tượng tay trong test component (test đi qua interceptor thật). Truy vấn DOM bằng vai trò, nhãn, văn bản (`getByRole`, `getByLabelText`, `getByText`), không bằng lớp CSS hay `data-testid` trừ khi không có vai trò/nhãn phù hợp. Không `retry`, không nâng timeout chung (NTLV-CAM-02).
*Kiểm chứng:* `no-restricted-imports` cấm `HttpTestingController`, `provideHttpClientTesting` trong `*.spec.ts`; cấu hình Vitest được review theo NTLV-CAM-02; CI chạy `npm test`.

**KTF-TEST-02 (BẮT BUỘC) — Test bắt buộc theo loại tệp.**

| Loại | Ca bắt buộc |
|---|---|
| `*-api.service.ts` | Mỗi phương thức: phương thức HTTP, đường dẫn, query, thân; phương thức thuộc API-13 gửi `Idempotency-Key` |
| `*.store.ts` | Nạp thành công; nạp lỗi → `loi` có `code`, `ProblemDetailsService` được gọi; đổi tham số hai lần liên tiếp → chỉ kết quả của request sau được ghi (ADR-0015); thao tác ghi thành công → nạp lại |
| Component cấp route và biểu mẫu | DoD-MH 9: hiển thị dữ liệu, ẩn/hiện nút theo quyền hạn, hiển thị lỗi trường từ ProblemDetails, gửi đúng request khi lưu; thêm KTF-HTTP-05, KTF-HTTP-06 cho biểu mẫu có ghi |
| Interceptor, guard, directive, pipe, service của `core` | Các ca nêu ở dòng *Kiểm chứng* của quy tắc tương ứng |
| Component `shared` | Mọi input/output; trạng thái rỗng, lỗi |

*Kiểm chứng:* reviewer đối chiếu bảng với tệp `*.spec.ts` của PR (NTLV-DOD-01 dòng 7).

**KTF-TEST-03 (BẮT BUỘC) — Test cấu trúc toàn ứng dụng.** `src/i18n.spec.ts` (DT-I18N-01..04) và `src/routes.spec.ts` (KTF-ROUTE-05) chạy trong `npm test`; script `kiem-tra-tu-dien.mjs` chạy trong `npm run lint` và lint-staged.
*Kiểm chứng:* nghiệm thu `GD2-FE-01`: một khóa chỉ có ở `vi.json` làm `i18n.spec.ts` đỏ; một route có `loadComponent` thiếu `data.quyenHan` (ngoài `cua-toi`) làm `routes.spec.ts` đỏ.

**KTF-TEST-04 (BẮT BUỘC) — E2E Playwright.** Kịch bản trong `src/frontend/e2e/` theo DT-NG-09, chạy với `baseURL` là origin của BFF trên môi trường đầy đủ (AppHost ở máy dev, compose ở CI — `GD5-CI-01`), không chạy với dev server Angular trực tiếp (để CSP, cookie, CSRF là thật). `dangNhapFixture` đăng nhập qua giao diện thật, đăng ký bộ lắng nghe `securitypolicyviolation` và request tới origin khác (KTF-AN-03, KTF-AN-05) làm test đỏ. `retries: 0` (NTLV-CAM-02).
*Kiểm chứng:* CI chạy e2e theo `GD5-CI-01`; review `playwright.config.ts`.

**KTF-TEST-05 (BẮT BUỘC) — Tổng hợp công cụ kiểm chứng.**

| Quy tắc | Công cụ | Vị trí |
|---|---|---|
| KTF-IMP-01 (ma trận vùng) | `eslint-plugin-boundaries` (`element-types`, `no-unknown-files`) | `src/frontend/eslint.config.js` |
| KTF-IMP-02, KTF-IMP-04, KTF-CMP-01, KTF-CMP-02, KTF-CMP-06, KTF-HTTP-01, KTF-HTTP-04, KTF-ROUTE-03, KTF-TT-04, KTF-LOI-05, KTF-AN-02, KTF-AN-06 | ESLint `no-restricted-syntax` (cấu hình theo nhóm tệp) | `src/frontend/eslint.config.js` |
| KTF-IMP-03, KTF-CMP-02, KTF-CMP-05, KTF-HTTP-10, KTF-TEST-01 | ESLint `no-restricted-imports` | `src/frontend/eslint.config.js` |
| KTF-AN-01 | ESLint `no-restricted-globals`, `no-restricted-properties` | `src/frontend/eslint.config.js` |
| KTF-CMP-01, KTF-AN-03 | angular-eslint (TS và template) | `src/frontend/eslint.config.js` |
| KTF-AN-03 | ESLint `no-eval`, `no-implied-eval`, `no-new-func` | `src/frontend/eslint.config.js` |
| KTF-LOI-05 | ESLint `no-console`, `no-empty` | `src/frontend/eslint.config.js` |
| KTF-CAU-01, KTF-CAU-04, KTF-CAU-05, KTF-QH-04 (literal quyền), KTF-I18N-02 (văn bản cứng), KTF-I18N-05 (`| date`), KTF-AN-06 (`[innerHTML]`), KTF-AN-09, KTF-ROUTE-04, KTF-IMP-05 | Script `kiem-tra-tu-dien.mjs` (phần quét tệp/template/tsconfig) | `src/frontend/scripts/` |
| KTF-ROUTE-01, KTF-ROUTE-02, KTF-ROUTE-05 | Vitest `src/routes.spec.ts` | `src/frontend/src/` |
| DT-I18N-01..04 | Vitest `src/i18n.spec.ts` | `src/frontend/src/` |
| KTF-HTTP-02..09, KTF-TT-*, KTF-QH-02..06, KTF-LOI-01..04, KTF-I18N-01, 03..05, KTF-AN-07, KTF-AN-08 | Vitest + Testing Library + MSW | cạnh tệp nguồn |
| KTF-CMP-07, KTF-AN-03 (nonce trong `dist/…/index.html`, `autoCsp`), KTF-AN-04 | Bước CI đọc `tsconfig.json`, `angular.json`, log build, `dist/` | `.github/workflows/ci-frontend.yml` |
| KTF-I18N-05 (hai múi giờ) | `npm run test:tz` (Vitest chạy hai tiến trình `TZ` khác nhau) | `.github/workflows/ci-frontend.yml` |
| KTF-HTTP-03 | Bước CI sinh lại tệp sinh và so khớp | `.github/workflows/ci-frontend.yml` |
| KTF-AN-01, KTF-AN-03, KTF-AN-05, KTF-QH-05, KTF-QH-06, KTF-I18N-03, KTF-AN-08 (luồng thật) | Playwright | `src/frontend/e2e/` |

Mọi kiểm tra chạy trong CI ở mỗi PR (`GD2-CI-01`); thất bại chặn merge. Tên rule angular-eslint/`eslint-plugin-boundaries` được xác minh với phiên bản cài ở `GD2-FE-01`; khi tên khác, hành vi trong tài liệu này là chuẩn và cấu hình dùng rule tương đương hoặc `no-restricted-syntax`. Không có `eslint-disable` cho các luật này (NTLV mục cấm tắt kiểm tra; ngoại lệ chỉ qua sổ ngoại lệ của NTLV).

## 13. Thêm feature mới cho dự án

Áp dụng cho module nghiệp vụ của dự án tạo từ template (ví dụ module `HoSoVuViec` của dự án `QuanLyHoSo` — tên minh họa, phải có trong từ điển dự án), sau khi phần backend của module đã làm theo `kien-truc-backend.md` mục 15. Mỗi bước có tiêu chí hoàn thành; bước sau chỉ bắt đầu khi bước trước đạt.

1. **Thuật ngữ.** Khái niệm, động từ và khóa cần dùng ở frontend (loại giao diện dùng từ điển mục 3.11) đã có trong `docs/rules/tu-dien-thuat-ngu-du-an.md` (bước 1 của `kien-truc-backend.md` mục 15); thêm thuật ngữ chỉ dùng ở giao diện (nếu có) trong commit riêng đứng trước. *Hoàn thành khi:* `kiem-tra-tu-dien.mjs` xanh.
2. **Sinh kiểu.** Chạy script sinh ở `src/frontend/scripts/` để cập nhật `core/api/api.generated.ts` và `ma-loi-quyen-han-gia-tri.generated.json` từ OpenAPI của backend; commit cùng PR với thay đổi backend. *Hoàn thành khi:* bước CI so khớp tệp sinh xanh (KTF-HTTP-03).
3. **Thư mục feature.** Tạo `src/app/features/<module-kebab>/` và `<module-kebab>.routes.ts` (`export default` mảng `Routes`, route rỗng bọc có `provideTranslocoScope('<module-kebab>')`). Không sửa `eslint.config.js`: luật vùng và luật URL nhận module mới từ tên thư mục (KTF-IMP-01, KTF-IMP-04).
4. **Model và ApiService.** Với mỗi khái niệm có màn hình: `<khai-niem>.model.ts` (bí danh kiểu, DT-NG-04), `<khai-niem>-api.service.ts` (KTF-HTTP-02; chỉ đường dẫn `/api/v1/<module-kebab>/`; endpoint đã có ApiService ở `core`/`shared` thì dùng lại), `<khai-niem>.handlers.ts` (handler MSW như backend: thiếu `Idempotency-Key` → `400`, thiếu `If-Match` → `428`), `<khai-niem>-api.service.spec.ts`. *Hoàn thành khi:* test ApiService xanh.
5. **Store (nếu đạt KTF-TT-02).** `<khai-niem>.store.ts` theo hình dạng KTF-TT-03, dùng feature tùy biến của `shared/store/`; `<khai-niem>.store.spec.ts` theo KTF-TEST-02.
6. **Component.** Mỗi màn hình theo DoD-MH (`lo-trinh.md` mục 1.6): `DanhSach…` (query string KTF-HTTP-08, bảng dùng chung của `shared`), `BoLoc…`, `ChiTiet…`, `BieuMau…` (DT-NG-08, KTF-HTTP-05, KTF-HTTP-06, KTF-LOI-03), hộp thoại xác nhận dùng `HopThoaiXacNhanComponent`; nút hành động bọc `*appCoQuyenHan` với permission code của hành động; dữ liệu cá nhân hiển thị bằng `ChiTietDuLieuCaNhanComponent`; tham chiếu đơn vị, mục danh mục, tệp dùng thành phần `shared` tương ứng.
7. **Route.** Thêm route trang vào `<module-kebab>.routes.ts` theo KTF-ROUTE-02 (`loadComponent`, `title`, `data.quyenHan` + `canMatch: [coQuyenHanGuard]` ngoài `cua-toi`, `providers` cho store); thêm một dòng `{ path: '<module-kebab>', loadChildren: () => import('./features/<module-kebab>/<module-kebab>.routes') }` vào `children` của route khung trong `app.routes.ts`. *Hoàn thành khi:* `src/routes.spec.ts` xanh.
8. **i18n.** Tạo `public/i18n/<module-kebab>/vi.json` và `en.json` với khóa họ A1 của module; thêm khóa họ B1/B2/B3 cho mã lỗi, permission code, giá trị enum mới vào `public/i18n/vi.json`, `en.json` (danh sách lấy từ tệp sinh ở bước 2). *Hoàn thành khi:* `src/i18n.spec.ts` xanh.
9. **Menu.** Mục menu của module được seed ở backend (bước 9 của `kien-truc-backend.md` mục 15) với `duongDan` trùng route ở bước 7 và permission code của trang đích. *Hoàn thành khi:* đăng nhập bằng tài khoản có quyền thấy mục menu và mở được trang.
10. **E2E.** Kịch bản `e2e/<module-kebab>/<slice-kebab>.spec.ts` cho luồng chính của module, page object `e2e/<module-kebab>/<loai-giao-dien>-<khai-niem>.page-object.ts`, dùng `dangNhapFixture`.
11. **Kiểm chứng cuối.** Trong `src/frontend`: `npm ci`, `npm run build` (0 cảnh báo), `npm run lint` (gồm boundaries, `kiem-tra-tu-dien.mjs`), `npx prettier --check .`, `npm test`, e2e của module — tất cả xanh (NTLV-BC-02 dòng Frontend).

## 14. Phụ thuộc vào bổ sung từ điển và quyết định mở

Các mục dưới đây là điều kiện để viết mã ở giai đoạn 2 và 4. Tài liệu này **không** tự đặt các tên đó; agent quản lý chuyển cho chủ từ điển/`dat-ten.md` xử lý theo từ điển mục 6, hoặc cho chủ dự án với câu hỏi mở, trước khi gói việc tương ứng bắt đầu.

| # | Cần bổ sung/quyết định | Dùng ở | Đề xuất |
|---|---|---|---|
| 1 | Tên component bảng danh sách dùng chung (phân trang, sắp xếp, lọc, gắn query string) — 6 loại giao diện của từ điển mục 3.11 đều cần một khái niệm đi sau, bảng dùng chung không có khái niệm nghiệp vụ | KTF-CAU-03, `GD4-FE-03` | Thêm khái niệm kỹ thuật giao diện vào từ điển mục 3.11, ví dụ "bảng dữ liệu" `BangDuLieu` (thêm cụm cho âm tiết `Bang`, hiện chỉ có ngữ cảnh `Migration`) → `DanhSachBangDuLieuComponent`, hoặc cho phép `DanhSach` đứng một mình cho component dùng chung |
| 2 | Loại giao diện cho **ô nhập dùng chung** (form control cài `ControlValueAccessor`: chọn đơn vị dạng cây, chọn mục danh mục) và thành phần hiển thị lỗi trường dưới ô nhập — không thuộc 6 loại hiện có | KTF-CAU-03, KTF-LOI-03 | Thêm loại giao diện thứ 7 vào từ điển mục 3.11 (ví dụ "ô nhập" `ONhap`, cần xét âm tiết `O`) và khái niệm "lỗi trường" (âm tiết `Loi` cần cụm mới) |
| 3 | Tên feature tùy biến của SignalStore trong `shared/store/` — hàm tạo feature theo quy ước thư viện có tiền tố `with`, chưa có trong danh sách trắng (chỉ có `Add`, `Use`, `Map`) | KTF-TT-03 | Thêm `With` vào nhóm "Hậu tố/tiền tố vai trò .NET"/Angular của từ điển mục 4 và ngoại lệ thứ tự từ của DT-NEN-06 (như `Add`/`Use`/`Map`) |
| 4 | Tên cờ "đang chờ phản hồi" của store — âm tiết `Dang`, `Tai` là âm tiết hạn chế, cụm `DangTai` chưa được phép; từ điển ghi "đang …" → enum `TrangThai…` | KTF-TT-03 | Thêm khái niệm "đang tải" `DangTai` (ngữ cảnh `Frontend`, thêm cụm cho `Dang` và `Tai`) làm thuộc tính `boolean`, hoặc enum `TrangThaiTai` với thành viên có trong từ điển |
| 5 | Tên hàm biến đổi mã → khóa i18n họ B (DT-I18N-03) trong `core/ngon-ngu/` — động từ "chuyển/biến đổi" không có trong từ điển mục 3.10; tiền tố `To` chỉ cho chuyển đổi kiểu (DT-TRON-03) | KTF-I18N-02, KTF-LOI-02 | Dùng tiền tố `To` (`toKeyI18n` cần thêm `I18n` vào danh sách trắng) hoặc thêm động từ giao diện vào mục 3.10 |
| 6 | Tách token định danh camelCase chứa mục danh sách trắng nhiều từ không có chữ hoa liên tiếp (`correlationIdInterceptor`, `problemDetailsInterceptor`, `idempotencyKeyInterceptor`, `concurrencyTokenInterceptor`): từ điển mục 9.3 bước A.2 chỉ so khớp nguyên cụm cho mục W "có nhiều chữ hoa liên tiếp hoặc chữ số", nên `Correlation`, `Problem`, `Details`, `Idempotency`, `Concurrency` thành token lạ — trong khi `dat-ten.md` DT-NG-03 dùng `correlationIdInterceptor` làm ví dụ đúng | KTF-HTTP-04, KTF-LOI-01 | Sửa bước A.2: so khớp nguyên cụm **mọi** mục W nhiều từ (không phân biệt hoa thường, ưu tiên cụm dài nhất) trước khi tách theo chữ hoa |
| 7 | Tên test cây route: `src/app/app.routes.spec.ts` không nằm trong ngoại lệ tệp gốc Angular của từ điển mục 7 | KTF-ROUTE-05 | Giữ vị trí `src/frontend/src/routes.spec.ts` (ngoài `src/app/`, cùng mẫu với `i18n.spec.ts`) — xác nhận không cần ngoại lệ |
| 8 | Lớp cài đặt `TranslocoLoader`, `TranslocoMissingHandler`, `TitleStrategy`, `ErrorHandler` có hậu tố `Service` vì DT-NG-01 không có hậu tố `.loader`/`.strategy` | KTF-CAU-02, KTF-I18N-01, KTF-I18N-04, KTF-LOI-04 | Xác nhận cách đặt `NgonNguService`, `TieuDeService`, `ProblemDetailsService` đạt DT-NG-01, DT-NG-03 |
| 9 | Tên mục menu (`MucMenu.Ten`) là dữ liệu một ngôn ngữ — giao diện `en` hiển thị tên tiếng Việt | KTF-QH-05 | Chủ dự án quyết định: (A) chấp nhận; (B) thêm cột tên theo ngôn ngữ ở PhanQuyen; (C) mục menu do base seed dùng khóa i18n, mục do quản trị viên đặt dùng tên dữ liệu |
| 10 | Gói `@date-fns/tz` (`MIT`) chưa có trong bảng thư viện được duyệt của ADR-0007 | KTF-I18N-05 | Thêm vào bảng thư viện cùng `date-fns` (cùng tổ chức phát hành, cần cho múi giờ `Asia/Ho_Chi_Minh` độc lập múi giờ trình duyệt) |
| 11 | Trạng thái ổn định của `rxResource` (và Signal Forms) trong Angular 22.x | KTF-TT-04, KTF-CMP-05 | `GD2-FE-01` xác minh và ghi vào báo cáo; nếu `rxResource` còn experimental, áp dụng nhánh thay thế đã ghi ở KTF-TT-04 |
| 12 | ADR công cụ sinh mã client TypeScript (`tien-do.md` mục 1.3.4): tài liệu này giả định công cụ chỉ sinh kiểu | ADR-FE-04, KTF-HTTP-03 | ADR chọn công cụ chỉ sinh kiểu; nếu chọn công cụ sinh client, sửa ADR-FE-04 và mục 6 trước `GD2-FE-01` |
| 13 | Schema OpenAPI `ProblemDetails` phải khai báo các thuộc tính mở rộng `code`, `traceId`, `correlationId`, `errors` (mảng phần tử `pointer`, `parameter`, `code`, giới hạn) để bí danh `ProblemDetails` phía frontend có kiểu đúng | KTF-LOI-01, KTF-LOI-03 | Bổ sung vào phạm vi `GD2-BB-04` (transformer OpenAPI của Building Blocks) và kiểm chứng của `api.md` API-20 |
| 14 | Giá trị giữ chỗ nonce trong `index.html` (`ngCspNonce`) và đích điều hướng sau `POST /bff/logout` | KTF-AN-03, KTF-QH-06 | Chốt trong `GD4-BFF-01`/quy tắc xác thực, ghi lại vào KTF-AN-03, KTF-QH-06 |
| 15 | Đường dẫn và tên route công khai của luồng đăng nhập nhiều bước, quên/đặt lại mật khẩu, xác nhận qua liên kết | KTF-ROUTE-01 | Theo kết luận CH-09 và quy tắc xác thực |
| 16 | Hình thức phân phối frontend dùng chung | ADR-FE-08 | Theo kết luận CH-18 và ADR phân phối frontend |
| 17 | Nghĩa "tiêu đề trang" cho `TieuDeService`, tệp `tieu-de.service.ts` và nhóm khóa i18n `tieuDe` của route: từ điển mục 3.7 định nghĩa `TieuDe` (cột `tieu_de`, module sở hữu ThongBao) là "tiêu đề thông điệp hoặc mẫu; cũng là nhóm khóa i18n `tieuDe`" — dùng cho tiêu đề trang là mở rộng nghĩa chưa được từ điển xác nhận (DT-NEN-01) | KTF-CAU-02, KTF-I18N-02, KTF-I18N-04, KTF-ROUTE-02 | Mở rộng định nghĩa dòng `TieuDe` sang "tiêu đề hiển thị của thông điệp, mẫu thông báo hoặc trang giao diện" và đổi module sở hữu thành `BuildingBlocks` (khái niệm dùng chung); hoặc thêm khái niệm riêng "tiêu đề trang" cho frontend và đổi tên dịch vụ tương ứng |
| 18 | Gói `cross-env` (`MIT`) cho script `test:tz` nếu builder Vitest của Angular không nhận biến môi trường `TZ` trực tiếp trên Windows và Linux | KTF-I18N-05 | `GD2-FE-01` xác minh; chỉ thêm vào bảng thư viện của ADR-0007 khi cần |

## 15. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Sửa theo review đối kháng: KTF-AN-03 nonce giữ chỗ trên mọi `<script>`, `<link rel="stylesheet">`, `<link rel="modulepreload">` của bản build, tắt `autoCsp`, chỉ thị `trusted-types angular angular#bundler`; KTF-AN-01 e2e theo đúng tập cookie của `kien-truc-backend.md` KTB-BFF-01 (gồm cookie phiên đăng nhập của Identity); KTF-QH-03 chỉ điều hướng khi đã xác thực, không điều hướng ở luồng đăng nhập, hành vi tải xuống khi hết phiên; KTF-IMP-05 cấu hình resolver `node` nhận `.ts`; KTF-I18N-05 script `test:tz` chạy hai tiến trình; KTF-CMP-02 loại trừ `*.spec.ts`; KTF-ROUTE-01 liệt kê đủ 8 module; mục 14 dòng 17, 18 | Chờ chủ dự án duyệt |
