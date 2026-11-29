# ADR-0015: Quản lý trạng thái frontend bằng signal của Angular và SignalStore của `@ngrx/signals`

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0006 (QĐ 2, 7), ADR-0007, ADR-0014, ADR-0016; `dat-ten.md` DT-NG-02, DT-NG-03, DT-NG-04, DT-NG-05; `api.md` API-13 (idempotency key phía client); `lo-trinh.md` GD2-FE-01, GD4-FE-01; quy tắc kiến trúc frontend |

## Bối cảnh

- Quyết định đã chốt: frontend Angular 22, feature-based (`core`/`shared`/`layout`/`features`), standalone, **zoneless**, **signals**, OnPush; thư viện trạng thái đề xuất `@ngrx/signals`. Token không bao giờ nằm trong trình duyệt (ADR-0006).
- Vấn đề: chọn **một** mô hình quản lý trạng thái cho mọi màn hình của base và của dự án sau, để: (1) phát hiện thay đổi hoạt động đúng khi không có zone.js; (2) trạng thái dùng chung giữa nhiều component của một feature có một chỗ đặt duy nhất; (3) agent viết mã không trộn nhiều kiểu (BehaviorSubject trong service, Redux store, signal rời rạc) — trộn kiểu là nguồn lỗi chính khi nhiều agent cùng viết.
- Loại trạng thái cần quản lý: trạng thái cục bộ của component (ô nhập, hộp thoại mở/đóng); trạng thái của một feature (danh sách vai trò, bộ lọc, trang hiện tại, trạng thái đang tải, lỗi); trạng thái toàn ứng dụng (chủ thể hiện tại và danh sách permission code của chủ thể để ẩn/hiện giao diện, ngôn ngữ giao diện, thông điệp trong ứng dụng nhận qua SignalR).
- Ràng buộc an toàn: không lưu token, dữ liệu cá nhân, dữ liệu nghiệp vụ vào `localStorage`/`sessionStorage`/IndexedDB (ASVS 5.0 V14 — Data Protection, phía client); quyền hiển thị phía client chỉ là tiện ích giao diện, quyết định quyền luôn ở máy chủ.
- Tra cứu npm ngày 2026-11-29: `@ngrx/signals` 22.0.1 (2026-09-10, `MIT`, peer `@angular/core` ^22.0.0); `@ngrx/store` 22.0.1 (2026-09-10, `MIT`); `@ngxs/store` 22.0.0 (`MIT`, peer `@angular/core` >=22.0.0 <23.0.0); `@tanstack/angular-query-experimental` 5.107.2 (2026-11-17, `MIT`, gói còn mang hậu tố "experimental"); `@angular/core` 22.3.0 (`MIT`).

## Các phương án

### Phương án A — Chỉ dùng signal của Angular trong service tự viết
- Mô tả: mỗi feature có một service `@Injectable` chứa `signal`/`computed` riêng tư và phương thức thay đổi trạng thái tự viết.
- Ưu: không thêm gói; API thuần Angular, ít khái niệm.
- Nhược: mỗi agent tự nghĩ cấu trúc service (chỗ đặt cờ đang tải, lỗi, hủy request cũ) — hình dạng không đồng nhất giữa các feature; không có cơ chế dựng sẵn cho thao tác bất đồng bộ có hủy (switchMap) và cho thực thể dạng tập hợp; khó viết quy tắc kiểm chứng được cho "hình dạng một store".

### Phương án B — SignalStore của `@ngrx/signals` kết hợp signal cục bộ (chọn)
- Mô tả: trạng thái dùng chung đặt trong `signalStore(...)` (`withState`, `withComputed`, `withMethods`, `withHooks`, `rxMethod` cho luồng bất đồng bộ); trạng thái cục bộ của component dùng `signal`/`computed`/`linkedSignal` của Angular.
- Ưu: nằm trong quyết định đã chốt; thiết kế cho signal và zoneless; trạng thái là signal chỉ đọc từ bên ngoài, chỉ đổi qua `patchState` bên trong store (đóng gói được kiểm bởi kiểu); một hình dạng store thống nhất cho mọi feature; `rxMethod` cho phép hủy request cũ khi bộ lọc đổi; `MIT`, cùng nhịp phiên bản chính với Angular.
- Nhược: thêm một gói và một bộ khái niệm (feature store, `patchState`, `rxMethod`); RxJS vẫn còn ở ranh giới bất đồng bộ; dự án NgRx thay đổi API giữa các phiên bản chính (cần đọc ghi chú nâng cấp mỗi lần nâng Angular).

### Phương án C — Redux store `@ngrx/store` (+ effects, entity)
- Mô tả: một store toàn cục, action, reducer, effect, selector.
- Ưu: mô hình trưởng thành, công cụ gỡ lỗi Redux DevTools, nhật ký mọi action.
- Nhược: nhiều mã nghi thức (action/reducer/effect/selector cho mỗi thao tác) cho một ứng dụng quản trị chủ yếu là CRUD; trạng thái toàn cục cho cả dữ liệu chỉ dùng trong một màn hình; selector trả Observable phải chuyển sang signal ở mọi component; lệch đề xuất đã chốt.

### Phương án D — Dữ liệu máy chủ qua `resource`/`httpResource` của Angular hoặc TanStack Query, không có store
- Mô tả: mỗi component khai báo tài nguyên đọc từ máy chủ; trạng thái dùng chung dựa vào bộ đệm truy vấn.
- Ưu: ít mã cho màn hình chỉ đọc; TanStack Query có bộ đệm, làm mới nền, vô hiệu hóa theo khóa.
- Nhược: gói TanStack cho Angular vẫn mang nhãn "experimental" tại ngày tra cứu; thao tác ghi (tạo/cập nhật/xóa với `If-Match`, idempotency key theo API-13, thông báo lỗi ProblemDetails) vẫn cần một chỗ điều phối riêng; không giải quyết trạng thái toàn ứng dụng (chủ thể, ngôn ngữ, thông điệp trong ứng dụng); bộ đệm truy vấn giữ dữ liệu sau khi người dùng rời màn hình — phải thêm quy tắc dọn bộ đệm cho dữ liệu cá nhân.

## Đánh giá

| Tiêu chí | A — Signal + service tự viết | B — SignalStore + signal cục bộ | C — `@ngrx/store` | D — resource/TanStack Query |
|---|---|---|---|---|
| 1. Đúng | Đạt nếu từng service viết đúng; hủy request cũ phải tự làm | Đạt: zoneless, hủy request cũ bằng `rxMethod` + `switchMap` | Đạt | Đạt cho đọc; ghi và trạng thái toàn cục phải bổ sung |
| 2. An toàn | Tốt | Tốt: trạng thái chỉ trong bộ nhớ, đóng gói ghi | Tốt | Trung bình: bộ đệm giữ dữ liệu sau khi rời màn hình |
| 3. Nhất quán | Kém: hình dạng mỗi feature một kiểu | Tốt: đúng đề xuất đã chốt, một hình dạng store | Lệch đề xuất đã chốt; selector Observable lệch hướng "signals" | Lệch đề xuất đã chốt |
| 4. Kiểm chứng được | Trung bình: khó viết luật lint cho hình dạng tự do | Tốt: store test được độc lập bằng `TestBed` + MSW; luật kiểm "chỉ đổi trạng thái qua `patchState` trong store" | Tốt | Trung bình |
| 5. Bảo trì được | Kém khi số feature tăng | Tốt: cùng nhịp Angular, dự án sau theo một mẫu | Trung bình: mã nghi thức nhiều | Trung bình: gói experimental |
| 6. Hiệu năng đủ dùng | Đủ | Đủ: cập nhật hạt mịn theo signal | Đủ | Đủ |
| 7. Công sức | Thấp ban đầu, cao về sau | Trung bình | Cao | Trung bình |
| Giấy phép (SPDX) | Không áp dụng | `MIT` | `MIT` | `MIT` |
| Bảo trì (tra 2026-11-29) | Không áp dụng | 22.0.1, 2026-09-10 | 22.0.1, 2026-09-10 | 5.107.2, 2026-11-17 (experimental) |
| Hỗ trợ Angular 22 | Có | Có (peer ^22.0.0) | Có | Có (peer >=16) |
| Lỗ hổng đã biết | Không áp dụng | Không có cảnh báo `npm audit` tại ngày tra cứu; kiểm lại ở GD2 | Không đánh giá sâu (bị loại) | Không đánh giá sâu (bị loại) |

## Quyết định

Chọn **phương án B**. B thắng A ở tiêu chí 3, 4, 5; thắng C ở tiêu chí 3, 5; thắng D ở tiêu chí 1, 2, 3. A chỉ hơn B ở tiêu chí 7 — không phải lý do.

1. **Ba tầng trạng thái, mỗi tầng một công cụ:**
   - Trạng thái cục bộ của một component (không component nào khác đọc): `signal`, `computed`, `linkedSignal` khai báo trong component. Không tạo store cho trạng thái này.
   - Trạng thái của một feature dùng bởi từ hai component trở lên hoặc sống qua điều hướng giữa các route con của feature: một SignalStore `<KhaiNiem>Store` trong tệp `<khai-niem>.store.ts` của thư mục feature (DT-NG-03), **cung cấp ở cấp route** của feature (`providers` của route), không `providedIn: 'root'` — store bị hủy khi rời feature.
   - Trạng thái toàn ứng dụng (chủ thể hiện tại và permission code của chủ thể, ngôn ngữ giao diện, thông điệp trong ứng dụng): SignalStore trong `src/app/core/`, `providedIn: 'root'`. Tên từng store lấy từ từ điển theo DT-NG-03; store nào cần khái niệm chưa có trong từ điển thì bổ sung từ điển trước (DT-NEN-02).
2. **Đóng gói ghi**: trạng thái của store chỉ được đổi bằng `patchState` bên trong `withMethods`/`withHooks` của chính store đó; store bật chế độ bảo vệ trạng thái của thư viện (trạng thái không ghi được từ bên ngoài). Component chỉ đọc signal và gọi phương thức của store; tên phương thức dùng động từ chuẩn (DT-NG-05).
3. **Gọi máy chủ**: store không dùng `HttpClient` trực tiếp; store gọi `<KhaiNiem>ApiService` (DT-NG-03) trả kiểu sinh từ OpenAPI (DT-NG-04). Thao tác đọc phụ thuộc tham số thay đổi (bộ lọc, trang) dùng `rxMethod` với `switchMap` để hủy request cũ; thao tác ghi không được tự hủy khi có request mới (không dùng `switchMap` cho ghi) và giữ nguyên idempotency key khi thử lại (API-13).
4. **Hình dạng trạng thái tối thiểu** của store có gọi máy chủ: dữ liệu, cờ đang tải, lỗi gần nhất ở dạng ProblemDetails đã chuyển kiểu. Hình dạng chi tiết và tiện ích dùng chung (feature tùy biến của SignalStore đặt trong `src/app/shared/`) thuộc quy tắc kiến trúc frontend.
5. **Chỉ trong bộ nhớ**: cấm lưu trạng thái store, dữ liệu nghiệp vụ, dữ liệu cá nhân, permission code vào `localStorage`, `sessionStorage`, IndexedDB, cookie do JavaScript đặt. Ngoại lệ duy nhất là tùy chọn giao diện không chứa dữ liệu cá nhân, liệt kê đích danh trong quy tắc kiến trúc frontend.
6. **Đăng xuất xóa sạch trạng thái**: đăng xuất là điều hướng toàn trang tới BFF (ADR-0006 QĐ 7), nên mọi store trong bộ nhớ mất theo trang; không có đường đăng xuất nào chỉ điều hướng trong ứng dụng. Khi BFF trả `401` cho `/api/**`, frontend điều hướng toàn trang tới luồng đăng nhập.
7. **Quyền phía client chỉ để hiển thị**: permission code trong store toàn ứng dụng chỉ dùng cho guard/directive ẩn hiện giao diện; mọi kiểm tra quyền thật ở Api (ADR-0005, quy tắc phân quyền).
8. **Không dùng** `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngxs/*`, `@datorama/akita`, `@ngneat/elf`, `@tanstack/*-query*`. `BehaviorSubject`/`ReplaySubject` không được dùng để giữ trạng thái; RxJS chỉ dùng ở ranh giới bất đồng bộ (`rxMethod`, kết nối SignalR) với hậu tố `$` theo DT-NG-05.
9. Phiên bản `@ngrx/signals` cùng phiên bản chính với `@angular/core`; nâng bằng `ng update` cùng lúc với Angular.

## Hệ quả

### Tích cực
- Mọi feature có cùng một hình dạng store; reviewer kiểm theo một mẫu.
- Store theo route được hủy khi rời feature — dữ liệu cá nhân không nằm lại trong bộ nhớ của màn hình khác.
- Phát hiện thay đổi đúng khi zoneless vì mọi trạng thái hiển thị là signal.

### Tiêu cực
- Agent và dev phải học API SignalStore và `rxMethod`.
- Thao tác bất đồng bộ vẫn cần RxJS ở ranh giới; hai mô hình phản ứng cùng tồn tại trong mã (signal và Observable), giới hạn bằng QĐ 8.

### Rủi ro còn lại và biện pháp giảm thiểu
- NgRx đổi API SignalStore ở phiên bản chính sau: ghim phiên bản chính xác (ADR-0007 QĐ 7); nâng cùng Angular bằng `ng update` có schematic; test store chạy lại trong PR nâng cấp.
- Agent đặt trạng thái vào store `root` khi lẽ ra thuộc route: luật lint/script kiểm `providedIn: 'root'` chỉ xuất hiện trong store dưới `src/app/core/` (mục Kiểm chứng).
- Rò rỉ dữ liệu cá nhân qua web storage: luật lint cấm truy cập `localStorage`/`sessionStorage`/`indexedDB` ngoài một tệp tiện ích duy nhất có danh sách khóa được phép.

### Việc phải làm thêm
- Quy tắc kiến trúc frontend viết: hình dạng trạng thái chuẩn (QĐ 4), feature tùy biến dùng chung, danh sách khóa web storage được phép (QĐ 5), mẫu test store.
- Từ điển bổ sung tên cho các store toàn ứng dụng nếu tên ghép chưa đạt DT-NEN-01 (câu hỏi mở của gói ADR).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V14 (Data Protection) — dữ liệu nhạy cảm không lưu ở client; V3 (Web Frontend Security) — không lưu bí mật trong trình duyệt.
- Ma trận cấp độ 3: `CD3-UD-10` (phân quyền — xác nhận quyền phía client chỉ để hiển thị, quyết định ở máy chủ).

## Kiểm chứng

- Tự động: script kiểm `src/frontend/package.json` — có `@ngrx/signals` cùng phiên bản chính với `@angular/core`; không có gói thuộc danh sách QĐ 8.
- Tự động: ESLint `no-restricted-imports` cấm `@ngrx/store`, `@ngrx/effects`, `@ngrx/entity`, `@ngxs/*`, `@tanstack/*`; `no-restricted-syntax` cấm `new BehaviorSubject`, `new ReplaySubject` trong `src/app/`; `no-restricted-globals`/`no-restricted-properties` cấm `localStorage`, `sessionStorage`, `indexedDB` ngoài tệp tiện ích được phép.
- Tự động: script `kiem-tra-tu-dien.mjs` (hoặc luật ESLint riêng) — mọi lời gọi `signalStore(` nằm trong tệp `*.store.ts`; `signalStore({ providedIn: 'root' }` chỉ trong `src/app/core/`; mọi `*.store.ts` gọi `patchState` chỉ trong chính tệp đó (không tệp nào khác import `patchState`).
- Tự động: test Vitest cho từng store với MSW — đổi bộ lọc hai lần liên tiếp thì chỉ kết quả của request sau được ghi vào trạng thái.
- Tự động: e2e Playwright — sau đăng xuất, `localStorage` và `sessionStorage` của origin BFF rỗng (trừ khóa được phép) và nút "quay lại" của trình duyệt không hiển thị dữ liệu của phiên trước.
- Thủ công: reviewer từ chối PR tạo store cho trạng thái chỉ một component dùng (QĐ 1).

## Ranh giới với rules

ADR này quyết định **thư viện, ba tầng trạng thái, phạm vi cung cấp store, nguyên tắc đóng gói ghi và cấm web storage**. Hình dạng trạng thái chuẩn, mẫu store, feature tùy biến, cách test nằm ở quy tắc kiến trúc frontend; tên tệp, lớp, thành viên store ở `dat-ten.md` DT-NG-03, DT-NG-05; hành vi idempotency key ở `api.md` API-13.
