# ADR-0015: Quản lý trạng thái frontend bằng signal Angular và SignalStore `@ngrx/signals`

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0006 (QĐ 2, 7), ADR-0007, ADR-0014, ADR-0016; `dat-ten.md` DT-NG-02..05; `api.md` API-13; quy tắc kiến trúc frontend |

## Bối cảnh

- Frontend Angular 22 zoneless, signals, OnPush; token không nằm trong trình duyệt (ADR-0006). Cần **một** mô hình trạng thái cho mọi màn hình, tránh agent trộn kiểu (BehaviorSubject, Redux, signal rời).
- Ba loại trạng thái: cục bộ component; theo feature (danh sách, bộ lọc, trang, đang tải, lỗi); toàn ứng dụng (chủ thể + permission code, ngôn ngữ, thông điệp SignalR).
- Ràng buộc: không lưu token/dữ liệu cá nhân/nghiệp vụ ở web storage (ASVS 5.0 V14); quyền phía client chỉ để hiển thị.
- Tra npm 2026-11-29: `@ngrx/signals` 22.0.1 (MIT, peer `@angular/core` ^22.0.0); `@ngrx/store` 22.0.1 (MIT); `@ngxs/store` 22.0.0 (MIT); `@tanstack/angular-query-experimental` 5.107.2 (MIT, còn "experimental").

## Phương án đã xét

- A. Signal + service tự viết: hình dạng không đồng nhất giữa feature, khó viết luật kiểm — loại.
- B. SignalStore `@ngrx/signals` + signal cục bộ: đúng đề xuất đã chốt, một hình dạng store, `rxMethod` hủy request cũ, MIT — **chọn**.
- C. `@ngrx/store` (+effects, entity): quá nhiều nghi thức cho ứng dụng CRUD, selector Observable lệch hướng signals — loại.
- D. `resource`/`httpResource` hoặc TanStack Query: gói còn experimental, không giải quyết ghi và trạng thái toàn ứng dụng, bộ đệm giữ dữ liệu cá nhân — loại.

## Quyết định

Chọn **B**.

1. **Ba tầng, mỗi tầng một công cụ:**
   - Cục bộ một component: `signal`/`computed`/`linkedSignal` trong component; không tạo store.
   - Feature dùng bởi ≥2 component hoặc sống qua điều hướng route con: SignalStore `<KhaiNiem>Store` trong `<khai-niem>.store.ts` của feature (DT-NG-03), **cung cấp ở cấp route** (`providers` của route), cấm `providedIn: 'root'`.
   - Toàn ứng dụng: SignalStore trong `src/app/core/`, `providedIn: 'root'`. Tên lấy từ từ điển (DT-NG-03); khái niệm chưa có thì bổ sung từ điển trước (DT-NEN-02).
2. **Đóng gói ghi**: trạng thái chỉ đổi bằng `patchState` bên trong `withMethods`/`withHooks` của chính store; bật chế độ bảo vệ trạng thái của thư viện. Component chỉ đọc signal và gọi phương thức store; động từ chuẩn theo DT-NG-05.
3. **Gọi máy chủ**: store không dùng `HttpClient` trực tiếp, gọi `<KhaiNiem>ApiService` (DT-NG-03) trả kiểu sinh từ OpenAPI (DT-NG-04). Đọc phụ thuộc tham số dùng `rxMethod` + `switchMap`; ghi cấm `switchMap` và giữ nguyên idempotency key khi thử lại (API-13).
4. **Hình dạng tối thiểu** store gọi máy chủ: dữ liệu, cờ đang tải, lỗi gần nhất dạng ProblemDetails đã chuyển kiểu. Chi tiết và feature tùy biến dùng chung (`src/app/shared/`) thuộc quy tắc kiến trúc frontend.
5. **Chỉ trong bộ nhớ**: cấm lưu trạng thái store, dữ liệu nghiệp vụ/cá nhân, permission code vào `localStorage`, `sessionStorage`, IndexedDB, cookie do JavaScript đặt. Ngoại lệ duy nhất: tùy chọn giao diện không chứa dữ liệu cá nhân, liệt kê đích danh trong quy tắc kiến trúc frontend.
6. **Đăng xuất** là điều hướng toàn trang tới BFF (ADR-0006 QĐ 7); cấm đường đăng xuất chỉ điều hướng trong ứng dụng. BFF trả `401` cho `/api/**` thì điều hướng toàn trang tới luồng đăng nhập.
7. **Quyền phía client chỉ để hiển thị** (guard/directive); kiểm tra quyền thật ở Api (ADR-0005).
8. **Cấm** `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngxs/*`, `@datorama/akita`, `@ngneat/elf`, `@tanstack/*-query*`. Cấm `BehaviorSubject`/`ReplaySubject` giữ trạng thái; RxJS chỉ ở ranh giới bất đồng bộ (`rxMethod`, SignalR) với hậu tố `$` (DT-NG-05).
9. `@ngrx/signals` cùng phiên bản chính với `@angular/core`; nâng bằng `ng update` cùng Angular.

## Hệ quả

- Tích cực: mọi feature một hình dạng store; store theo route bị hủy khi rời feature; zoneless đúng vì trạng thái hiển thị là signal.
- Tiêu cực: phải học SignalStore/`rxMethod`; signal và Observable cùng tồn tại (giới hạn bởi QĐ 8).
- Rủi ro: NgRx đổi API ở bản chính sau — ghim phiên bản (ADR-0007 QĐ 7), chạy lại test store trong PR nâng cấp. Store `root` đặt sai chỗ và rò web storage — chặn bằng luật ở mục Kiểm chứng.
- Việc thêm: quy tắc frontend viết hình dạng trạng thái chuẩn, danh sách khóa web storage được phép, mẫu test store; từ điển bổ sung tên store toàn ứng dụng.
- Ma trận: ASVS 5.0 V14, V3; `CD3-UD-10`.

## Kiểm chứng

- Script kiểm `src/frontend/package.json`: có `@ngrx/signals` cùng phiên bản chính với `@angular/core`; không có gói thuộc QĐ 8.
- ESLint: `no-restricted-imports` cấm các gói QĐ 8; `no-restricted-syntax` cấm `new BehaviorSubject`/`new ReplaySubject` trong `src/app/`; cấm `localStorage`/`sessionStorage`/`indexedDB` ngoài một tệp tiện ích có danh sách khóa được phép.
- `kiem-tra-tu-dien.mjs` (hoặc luật ESLint): `signalStore(` chỉ trong `*.store.ts`; `providedIn: 'root'` chỉ trong `src/app/core/`; `patchState` chỉ được import trong chính tệp store.
- Vitest + MSW: đổi bộ lọc hai lần liên tiếp thì chỉ kết quả request sau được ghi vào trạng thái.
- Playwright: sau đăng xuất, `localStorage`/`sessionStorage` của origin BFF rỗng (trừ khóa được phép), nút "quay lại" không hiển thị dữ liệu phiên trước.
- Thủ công: reviewer từ chối PR tạo store cho trạng thái chỉ một component dùng (QĐ 1).
