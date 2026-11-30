# ADR-0022: Sinh kiểu TypeScript từ OpenAPI bằng openapi-typescript, ApiService viết tay

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đã chấp nhận — agent quản lý theo ủy quyền, 2026-11-30 |
| Ngày | 2026-11-29 |
| Liên quan | ADR-0007, 0014, 0015; `kien-truc-frontend.md` ADR-FE-04, KTF-HTTP-03, KTF-IMP-04; `dat-ten.md` DT-NG-04; `thu-vien.md` mục 3; QD-013; `tien-do.md` 1.3.4; `lo-trinh.md` GD2-FE-01 |

## Bối cảnh

- QD-013: mọi thư viện, công cụ phải MIT/Apache/BSD (ADR-0007, NTLV-GP-03 mục 1). `tien-do.md` 1.3.4 yêu cầu ADR so sánh ≥ 2 công cụ sinh client TypeScript từ OpenAPI trước `GD2-FE-01`.
- Backend phát tài liệu OpenAPI tại `/openapi/v1.json`. Frontend cần kiểu DTO/command/query/enum chính xác để `*.model.ts` chỉ khai báo bí danh (DT-NG-04) và để CI phát hiện lệch hợp đồng.
- Ràng buộc đã chốt ở `kien-truc-frontend.md`: mọi request đi qua đúng một `<KhaiNiem>ApiService` dùng `HttpClient` (ADR-FE-04 mục 1) là nơi duy nhất dựng đường dẫn, query, `HttpContext` (idempotency key, correlation ID); cấm `httpResource`; đường dẫn `/api/` chỉ xuất hiện trong `*-api.service.ts` và được ESLint kiểm theo vùng (KTF-IMP-04). Công cụ sinh cả client sẽ phát ra nơi dựng đường dẫn thứ hai, ngoài tầm kiểm của luật này.
- Tra cứu 2026-11-29 (npm registry): `openapi-typescript` 7.13.0 `MIT`; `@hey-api/openapi-ts` 0.99.0 `MIT`; `ng-openapi-gen` 1.1.0 `MIT`; `orval` 8.50.0 `MIT`; OpenAPI Generator CLI 2.44.0 `Apache-2.0` (bao Java). Chưa tra lỗ hổng riêng từng gói: `npm audit --audit-level=low` của `GD2-FE-01` chạy trên cây đã cài (0 lỗ hổng ngày 2026-11-29).

## Phương án đã xét

- A. `openapi-typescript` (`MIT`): chỉ sinh kiểu (`paths`, `components`, `operations`), không phát mã chạy; đầu ra một tệp, ổn định, so sánh được để CI kiểm đồng bộ; nhược điểm: ApiService phải viết tay, khai báo `peerDependencies` `typescript ^5.x` trong khi dự án dùng TypeScript 6 (ghi dưới Hệ quả) — **chọn**.
- B. `@hey-api/openapi-ts` (`MIT`): sinh kiểu và client/SDK có plugin cho `HttpClient`; ưu điểm: bớt mã viết tay; loại vì phát hành 0.x (API plugin còn đổi), và mã client sinh ra tự dựng đường dẫn, qua mặt KTF-IMP-04 và lớp `ApiService` bắt buộc.
- C. `ng-openapi-gen` (`MIT`): sinh service Angular dùng `HttpClient`; ưu điểm: gốc Angular; loại vì cùng lý do: service sinh ra chứa đường dẫn, trùng vai trò và đặt tên (hậu tố, loại giao diện) khác `<KhaiNiem>ApiService` theo từ điển.
- D. `orval` (`MIT`): sinh client kèm hook/mock; loại vì hướng sinh client và mock (trùng vai trò MSW, KTF-TEST-01) vượt nhu cầu chỉ cần kiểu.
- E. OpenAPI Generator CLI (`Apache-2.0`): đa ngôn ngữ, trưởng thành; loại vì cần JRE trên máy dev và CI, mã sinh nhiều, đặt tên khó khớp từ điển.

## Quyết định

1. **QĐ 1 — Chọn phương án A**: dùng `openapi-typescript` chỉ để sinh kiểu vào `src/frontend/src/app/core/api/api.generated.ts` (DT-NG-04); ApiService viết tay (ADR-FE-04). Không sinh client, không sinh mock.
2. **QĐ 2 — Ghim phiên bản**: `devDependencies` của `src/frontend/package.json` ghim chính xác `7.13.0`; nâng phiên bản qua Dependabot, mỗi gói một PR.
3. **QĐ 3 — Script**: `npm run api:sinh -- <url hoặc tệp OpenAPI>` (hoặc biến môi trường `OPENAPI_NGUON`) ghi `api.generated.ts`; `npm run api:sinh -- --kiem-tra <nguồn>` chỉ so sánh với tệp đã commit và thoát mã 1 khi khác (dùng cho job `api-client-sync` ở `GD2-CI-01`). Tệp sinh được commit (GCI-COMMIT-02) và loại khỏi lint và Prettier.
4. **QĐ 4 — Tương thích TypeScript 6**: do khai báo peer `typescript ^5.x` của gói, `package.json` đặt `overrides` `{ "openapi-typescript": { "typescript": "$typescript" } }` để cây cài đặt dùng đúng bản TypeScript của dự án. Đây là ghi nhận tương thích đã kiểm chứng bằng chạy thật, không phải né cảnh báo audit (NTLV-CAM-03); gỡ `overrides` khi gói khai báo hỗ trợ TypeScript 6.

## Hệ quả

- Tích cực: một tệp sinh duy nhất dễ review; không mã chạy từ bên thứ ba trong bundle; luật KTF-IMP-04 vẫn kiểm được mọi đường dẫn; giấy phép `MIT`.
- Tiêu cực: mỗi endpoint cần viết tay phương thức ApiService (chấp nhận, đổi lấy kiểm soát đường dẫn, `HttpContext`, ETag/idempotency).
- Rủi ro: gói khai báo peer TypeScript 5 nên có thể hỏng khi TypeScript đổi nội bộ. Giảm thiểu: script chạy trong CI mỗi PR (`--kiem-tra`), Dependabot nâng phiên bản.
- Việc phải làm thêm: khi backend (`GD3-*`) phát `/openapi/v1.json`, chạy `npm run api:sinh` với nguồn thật và commit kết quả; `GD2-CI-01` dựng job `api-client-sync`; cập nhật cột "Ràng buộc" của `openapi-typescript` trong `thu-vien.md` và dòng 1.3.4 của `tien-do.md` khi ADR được duyệt.
- Ma trận tuân thủ: không ảnh hưởng dòng nào.

## Kiểm chứng

- `npm run api:sinh -- --kiem-tra <nguồn>` thoát 0 trên nhánh sạch, 1 khi `api.generated.ts` lệch nguồn (đạt/không đạt).
- Job `dependency-allowlist` (dựng ở `GD2-CI-01`): `openapi-typescript` đúng phiên bản ghim; `@hey-api/*`, `ng-openapi-gen`, `orval` không có trong `package.json`.
- Review KTF-IMP-04: không có tệp sinh nào ngoài `api.generated.ts` chứa literal `/api/`.
