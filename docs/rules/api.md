# Quy tắc API HTTP

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-API |
| Phiên bản | 1.3 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Endpoint dưới `/api/` của `<TenDuAn>.Api`, BFF chuyển tiếp, frontend gọi API |
| Dẫn chiếu | [`dat-ten.md`](./dat-ten.md), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md), [`csdl.md`](./csdl.md), [`nhat-ky.md`](./nhat-ky.md) |

## 0. Cách đọc

- Mã `API-<SỐ>`; mọi luật BẮT BUỘC. *KT* = tiêu chí kiểm chứng (giai đoạn 2: `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests`, `BaseAuth.BuildingBlocks.Application.UnitTests`; integration test dùng Testcontainers PostgreSQL; trước đó review thủ công).
- Tên theo `dat-ten.md`; mâu thuẫn hành vi: báo agent quản lý.

## 1. Endpoint, đường dẫn, phiên bản, phương thức

**API-01 — Minimal API; cấm controller MVC.**
- `<Slice>Endpoint` là `static class` có **đúng một** `Map<Slice>Endpoint(this IEndpointRouteBuilder)` (DT-TRON-03 b); `.WithName("<Slice>")` (DT-API-09).
- Mỗi module có `Map<TenModule>Endpoints` tạo nhóm `/api/v{version:apiVersion}/<module-kebab>` (DT-API-01), gắn tag, phiên bản, gọi các `Map<Slice>Endpoint`.
- Thân endpoint chỉ: nhận tham số, gửi command/query qua mediator, trả `TypedResults` (`Results<…>`). Cấm logic nghiệp vụ và `DbContext`.

*KT:* không kiểu kế thừa `ControllerBase`/`[ApiController]`; không `AddControllers`/`MapControllers`; `…Endpoint` đúng một phương thức public, không phụ thuộc `DbContext` (ArchUnitNET, KTB-TEST-01).

**API-02 — Đường dẫn, tham số, query, thân JSON, header theo DT-API-01..07, DT-API-10.** *KT:* test DT-API-01..10.

**API-03 — Phiên bản trong đường dẫn, chỉ major.**
- `v{major}` sau `/api/` qua `Asp.Versioning.Http` + `UrlSegmentApiVersionReader`; cấm query/header/media type. Bắt đầu `v1`; endpoint mới thuộc phiên bản cao nhất của module.
- **Phá vỡ** (bắt buộc `v{n+1}` song song): xóa/đổi tên endpoint, tham số, thuộc tính JSON; đổi kiểu; thêm thuộc tính **bắt buộc** vào request; bỏ giá trị enum ở request; đổi mã thành công; đổi `code` lỗi đã có; siết validation; đổi ngữ nghĩa phân trang/sắp xếp mặc định.
- **Không phá vỡ**: thêm endpoint; thuộc tính tùy chọn ở request; thuộc tính/giá trị enum ở response; mã lỗi mới; nới validation. Client bỏ qua thuộc tính response lạ, hiển thị nguyên văn enum lạ.
- `v{n}` giữ tối thiểu **6 tháng** sau bản chứa `v{n+1}`; response có `Deprecation` (RFC 9745) và `Sunset` (RFC 8594) qua chính sách sunset `Asp.Versioning`.

*KT:* regex DT-API-01; `?api-version=2.0` không đổi hành vi; review PR sửa DTO/command/validator; phiên bản cũ có `Deprecation`/`Sunset`.

**API-04 — Phương thức tập đóng.**
- Chỉ `GET`, `POST`, `PUT`, `DELETE` (DT-API-02). **Cấm `PATCH`**, không map `HEAD`/`OPTIONS`. `PUT` thay toàn bộ tập trường được sửa (cùng tập với `<KhaiNiem>Dto` trừ trường chỉ đọc).
- `GET` không đổi trạng thái nghiệp vụ, không ghi kiểm toán (ngoại lệ: nhật ký an ninh, `nhat-ky.md`), không có thân.
- `PUT`/`DELETE` idempotent (`DELETE` lần hai `404`; `PUT` cũ `412`). `POST` cho tạo và hành động (chống lặp: API-13).

*KT:* duyệt `EndpointDataSource` — phương thức khớp động từ đầu slice; `GET` chỉ trỏ `…Query`, còn lại chỉ trỏ `…Command`.

## 2. Mã trạng thái

**API-05 — Mã thành công.**

| Thao tác | Mã | Thân | Header |
|---|---|---|---|
| `LayDanhSach` | `200` | `PagedResult<<KhaiNiem>TomTatDto>` | — |
| `Lay` | `200` | `<KhaiNiem>Dto` | `ETag` nếu có concurrency token |
| `Tao` (gồm `TaiLen`) | `201` | `<Slice>Response`, tối thiểu `{ "id" }` | `Location` = đường dẫn `GET` của đối tượng; `ETag` nếu có token |
| `CapNhat` | `200` | `<KhaiNiem>Dto` | `ETag` mới |
| `Xoa`, `HuyGan`, `Gan`, hành động dạng 4 không trả dữ liệu (`Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `KhoiPhuc`, `DatLaiMatKhau`, `DatLaiMfa`, `DanhDauDaDoc`, `RutLai`, `XacNhan`, `HuyDangKy`, `DoiMatKhau`) | `204` | — | — |
| Hành động có `<Slice>Response` (`TaoLai`, `DangKy`, `KiemTraToanVen`, `ChayNgay`) | `200` | `<Slice>Response` | — |
| `Xuat`, `TaiXuong` | `200` | luồng byte | `Content-Type` đúng; `Content-Disposition: attachment; filename*=UTF-8''<tên>` |
| Bất đồng bộ (giao `TacVuNen`) | `202` | `<Slice>Response` có `lanChayId` | `Location` = `/api/v1/tac-vu-nen/lan-chay/{id}` |

- Cấm envelope (`{ "data": …, "success": true }`). `204` không thân, không `Content-Type`.
- Mọi response dưới `/api/` (thành công và lỗi) có `Cache-Control: no-store` (middleware dùng chung), không endpoint nào ghi đè.

*KT:* OpenAPI — mỗi operation đúng một mã 2xx khớp bảng theo động từ đầu `operationId`; test từng slice kiểm mã, `Location`/`ETag`; `no-store` trên `200`, `204`, `4xx`.

**API-06 — Mã lỗi.** Mọi 4xx/5xx là ProblemDetails (API-07); mỗi tình huống đúng một mã:

| Mã | Tình huống | `code` |
|---|---|---|
| `400` | Request sai hình thức/vi phạm validator; tham số phân trang/sắp xếp/lọc sai | `HeThong.Request.KhongHopLe` (chi tiết ở `errors`, API-08) |
| `400` | `Idempotency-Key` thiếu/sai định dạng | `HeThong.IdempotencyKey.KhongHopLe` |
| `401` | Token thiếu/hết hạn/sai chữ ký/đã thu hồi; tại BFF: route cần phiên mà không có phiên BFF (KTB-BFF-01 dòng D, E) | `HeThong.Token.KhongHopLe` |
| `403` | Thiếu permission | `HeThong.QuyenHan.TuChoiTruyCap` |
| `403` | BFF: thiếu/sai `X-CSRF-TOKEN` (KTB-BFF-01) | `HeThong.Csrf.KhongHopLe` |
| `403` | Thân/query **tham chiếu** đối tượng ngoài `PhamViDuLieu` | `HeThong.PhamViDuLieu.TuChoiTruyCap` |
| `404` | Không tồn tại, đã xóa mềm, **hoặc ngoài phạm vi dữ liệu** khi chỉ định bằng tham số route (mọi phương thức); route không tồn tại | `HeThong.TaiNguyen.KhongTimThay` |
| `405` | Sai phương thức | `HeThong.Request.KhongHopLe` |
| `409` | Xung đột trạng thái (trùng giá trị duy nhất, hành động không áp dụng ở trạng thái hiện tại, liên kết đã có khi `Gan`) | mã module (vd `PhanQuyen.VaiTro.MaDaTonTai`) |
| `409` | `Idempotency-Key` đang xử lý, hoặc lặp lại phản hồi chứa bí mật | `HeThong.IdempotencyKey.XungDot` |
| `412` | `If-Match` không khớp | `HeThong.ConcurrencyToken.XungDot` |
| `413` | Thân vượt giới hạn (API-18) | `HeThong.Request.ViPhamKichThuocToiDa` |
| `415` | `Content-Type` không chấp nhận | `HeThong.ContentType.KhongHopLe` |
| `422` | Đúng hình thức nhưng vi phạm quy tắc nghiệp vụ không phải xung đột trạng thái | mã module (vd `PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu`) |
| `422` | `Idempotency-Key` dùng lại với nội dung khác | `HeThong.IdempotencyKey.ViPham` |
| `428` | Thiếu `If-Match` ở endpoint bắt buộc | `HeThong.ConcurrencyToken.KhongHopLe` |
| `429` | Vượt tần suất; kèm `Retry-After` (giây) | `HeThong.RateLimit.ViPham` |
| `500` | Lỗi không lường trước | `HeThong.Loi.KhongXacDinh` |

- `400` = validator chỉ dựa trên request (không truy cập DB); `422` = handler/domain dựa trên dữ liệu đã lưu. `409` = thử lại sau khi trạng thái đổi có thể thành công; `422` = request tự trái quy tắc.
- Cấm endpoint trả `502`/`503`/`504`; lỗi hệ thống ngoài (SMTP, S3, ClamAV) sau hết retry → `500` `HeThong.Loi.KhongXacDinh`.
- Rate limiter: `RejectionStatusCode = 429`, `OnRejected` ghi ProblemDetails + `Retry-After`.
- Lỗi miền `<KhaiNiem>Errors` khai báo mã HTTP thuộc {`404`, `409`, `422`}. Ánh xạ lỗi → HTTP chỉ ở **một** chỗ trong BuildingBlocks; endpoint không tự chọn mã.
- `403` và `404` do ngoài phạm vi luôn sinh `LoaiSuKien.TuChoiTruyCap` (`nhat-ky.md` NK-04). `404` ngoài phạm vi giống hệt không tồn tại (KTB-LOI-04, `kien-truc-backend.md`; áp dụng cả `PUT`/`DELETE`/`POST` dạng 4).

*KT:* reflection `*Errors` mã HTTP thuộc {404, 409, 422}; theory gây từng tình huống kiểm cặp (mã, `code`); `429` có `Retry-After`; `…Endpoint` không gọi `TypedResults.Problem`/`Results.Problem`/`TypedResults.StatusCode`.

## 3. ProblemDetails (RFC 9457)

**API-07 — Cấu trúc.** Lỗi có `Content-Type: application/problem+json`:

| Thuộc tính | Bắt buộc | Nội dung |
|---|---|---|
| `type` | có | `urn:<maduan>:loi:<MaLoi>` (DT-KHAC-01); cấm `about:blank` |
| `title` | có | Cố định theo mã lỗi, tiếng Việt có dấu, không dữ liệu động; khai báo cùng mã lỗi trong `<KhaiNiem>Errors` |
| `status` | có | Bằng mã HTTP |
| `detail` | không | Tiếng Việt có dấu, **chỉ** chứa dữ liệu chính request đã gửi; cấm ở `500` |
| `instance` | có | Đường dẫn **không kèm query string** |
| `code` | có | `<Module>.<KhaiNiem>.<MoTaLoi>`; frontend chỉ dựa vào `code` chọn khóa i18n `loi.*` (DT-I18N-03) |
| `traceId` | có | Trace id W3C |
| `correlationId` | có | `X-Correlation-Id` (API-17) |
| `errors` | chỉ `400` validation | API-08 |

- Ngoài `Development`, thân cấm chứa: thông điệp/kiểu exception, stack trace, SQL, tên bảng/cột/ràng buộc, tên lớp/namespace, đường dẫn tệp, tên máy chủ, phiên bản thư viện, nội dung request khác chính request. Chỉ ghi nhật ký (tra theo `traceId`/`correlationId`).
- **Không lộ sự tồn tại tài khoản:** lỗi đăng nhập, quên/đặt lại mật khẩu, xác nhận email trả cùng `code`, `title`, `detail` cho "không tồn tại" và "sai thông tin xác thực"; mã cụ thể chỉ ở nhật ký an ninh.
- Đăng ký `AddProblemDetails()` + một `IExceptionHandler` dùng chung (`500`) + `UseStatusCodePages()` để `404`/`405` do routing cũng có ProblemDetails.

*KT:* test `Production` (exception chưa xử lý, vi phạm unique index): thân không chứa `Exception`, `at `, `Npgsql`, `ix_`, `SELECT`, `BaseAuth.`; mọi mã lỗi có `title` không rỗng, không chứa `{`; đăng nhập tài khoản không tồn tại vs sai mật khẩu giống hệt trừ `traceId`, `correlationId`.

**API-08 — Lỗi validation.** `400` `HeThong.Request.KhongHopLe` có `errors` là **mảng**; phần tử: `pointer` (lỗi thân JSON; JSON Pointer RFC 6901, vd `#/ten`, `#/danhSachQuyenHanId/2`) hoặc `parameter` (lỗi query/route/header; tên nguyên văn, vd `pageSize`, `Idempotency-Key`); `code` (bắt buộc); `doDaiToiDa`, `doDaiToiThieu`, `giaTriToiDa`, `giaTriToiThieu` khi `code` tương ứng.

| Mã lỗi trường (i18n `loi.heThong.request.*`) | Vi phạm |
|---|---|
| `HeThong.Request.KhongCoGiaTri` | thiếu, rỗng, chỉ khoảng trắng (`NotEmpty`, `NotNull`) |
| `HeThong.Request.ViPhamDoDaiToiDa` / `ViPhamDoDaiToiThieu` | chuỗi/mảng quá dài / quá ngắn (`MaximumLength`/`MinimumLength`, số phần tử tối đa) |
| `HeThong.Request.ViPhamGiaTriToiDa` / `ViPhamGiaTriToiThieu` | số/thời điểm lớn hơn / nhỏ hơn giới hạn (`LessThanOrEqualTo`/`GreaterThanOrEqualTo`) |
| `HeThong.Request.SaiDinhDang` | sai regex/email/thời điểm thiếu offset (`Matches`, `EmailAddress`) |
| `HeThong.Request.GiaTriKhongHopLe` | enum không tồn tại, `sort` ngoài danh sách (`IsInEnum`) |
| `HeThong.Request.KhongHopLe` | JSON hỏng, sai kiểu, thuộc tính lạ (lỗi bind) |

- Quy tắc nghiệp vụ riêng của slice dùng mã `<Module>.<KhaiNiem>.<MoTaLoi>` qua `.WithErrorCode(...)`.
- Validator chạy **trước** handler (pipeline mediator hoặc endpoint filter), trả **mọi** vi phạm một lần (`CascadeMode.Stop` chỉ trong cùng thuộc tính).
- Cấm `errors` dạng từ điển `ValidationProblemDetails`; cấm trả thông điệp FluentValidation; cấm trả `JsonException.Message` (chỉ dùng `JsonException.Path` dựng `pointer`).

*KT:* vi phạm 3 trường + 1 header → đúng 4 phần tử; reflection `*Validator`: mọi rule có `ErrorCode` thuộc bảng hoặc khớp regex DT-QH-01; JSON hỏng không lộ thông điệp `System.Text.Json`.

## 4. Phân trang, sắp xếp, lọc

**API-09 — Tham số chuẩn `LayDanhSach`** (tên theo DT-API-04):

| Tham số | Mặc định | Ràng buộc | Vi phạm |
|---|---|---|---|
| `page` (từ 1) | `1` | `≥ 1` | `400` `ViPhamGiaTriToiThieu` |
| `pageSize` | `20` | `1…100` | `400` `ViPhamGiaTriToiThieu`/`ViPhamGiaTriToiDa` (không âm thầm cắt) |
| `page × pageSize` | | `≤ 10 000` | `400` `ViPhamGiaTriToiDa`, `parameter` = `page`; lấy nhiều hơn dùng `Xuat` |
| `sort` | mặc định của slice | camelCase, phân cách `,`, `-` = giảm dần (`-thoiDiemTao,ten`); tối đa 3 trường, thuộc danh sách cho phép của slice | `400` `GiaTriKhongHopLe` |
| `q` | không lọc | 1–200 ký tự sau trim | `400` `ViPhamDoDaiToiDa` |
| lọc | không lọc | tên = thuộc tính camelCase của `TomTatDto`/`Dto`; khoảng `tuThoiDiem`/`denThoiDiem` (gồm đầu, không gồm cuối) hoặc `tuNgay`/`denNgay` (gồm cả hai); nhiều giá trị: lặp tham số, tối đa 20 | `400` theo API-08 |

- Mọi truy vấn danh sách kết thúc bằng tiêu chí phụ `id` tăng dần.
- `q`: handler khai báo tường minh cột tìm; chứa chuỗi, không phân biệt hoa thường, `EF.Functions.ILike` với `%`, `_`, `\` đã escape (CSDL-15); cấm tìm trên cột mã hóa trường (CSDL-17).
- Lọc theo phạm vi dữ liệu áp dụng **trước** tham số lọc; tham số lọc không mở rộng tập ngoài phạm vi.
- Tham số query ngoài khai báo của slice → `400` `HeThong.Request.KhongHopLe` với `parameter`.
- `sort` ánh xạ sang LINQ qua bảng tra trong slice; cấm ghép tên cột vào SQL.

*KT:* biên (`page=0`, `pageSize=0`, `101`, tích `10 001`); theory mọi `LayDanhSach…`: `sort=khongTonTai` → `400`, tham số lạ → `400`, hai lần gọi cùng thứ tự `id`; `q=%` không trả toàn bảng.

**API-10 — `PagedResult<T>`** (BuildingBlocks; frontend `paged-result.model.ts`, DT-NG-04): `danhSach` (mảng, rỗng `[]` không bao giờ `null`), `page`, `pageSize` (đã áp dụng), `soBanGhi` (tổng thỏa lọc và phạm vi dữ liệu).
- Trang vượt số trang thực tế → `200` với `danhSach` rỗng.
- `<KhaiNiem>TomTatDto`: dữ liệu cá nhân luôn che (`Masking`) kể cả khi có `XemDayDu`; dạng đầy đủ chỉ ở `Lay` khi có `XemDayDu` (`nhat-ky.md` ghi sự kiện).

*KT:* OpenAPI — `200` mọi `LayDanhSach…` tham chiếu `PagedResult` đúng 4 thuộc tính; trang vượt → `200` rỗng; danh sách dữ liệu cá nhân với `XemDayDu` vẫn che.

## 5. Thân request

**API-11 — System.Text.Json dùng chung:** `PropertyNamingPolicy = CamelCase` (DT-API-05); enum `JsonStringEnumConverter` giữ nguyên chữ (DT-API-08); `UnmappedMemberHandling = Disallow` (thuộc tính lạ → `400`); `RespectRequiredConstructorParameters` và `RespectNullableAnnotations` = `true`; `NumberHandling = Strict`; `MaxDepth = 32`; `DefaultIgnoreCondition = Never` (rỗng là `null`); thời điểm theo API-19.
- Thân JSON chỉ nhận `application/json` (có/không `charset=utf-8`); khác → `415`. `multipart/form-data` chỉ ở slice `TaiLen`, `Nhap`.
- Mọi thuộc tính chuỗi của command/request có độ dài tối đa trong validator bằng đúng độ dài cột DB (CSDL-11); mọi mảng có số phần tử tối đa.
- Command/request không chứa thuộc tính do server quyết định: `id` đối tượng mới (UUID v7, CSDL-04), cột kiểm toán (`thoiDiemTao`, `taoBoiId`…), `daXoa`, `laVaiTroHeThong`, id chủ thể hiện tại (DT-API-10).

*KT:* thuộc tính lạ, thiếu `required`, `"page": "2"`, JSON lồng 33 cấp → `400`; `text/plain` → `415`; reflection — `string` của `Command`/`Request` có `MaximumLength`, tập hợp có giới hạn phần tử, `Tao…` không có `Id`, không thuộc tính trùng cột kiểm toán/xóa mềm.

## 6. Permission và xác thực

**API-12 — Quyền tường minh; mặc định từ chối.**
- Endpoint dưới `/api/` (trừ `cua-toi`): `.RequireAuthorization(<hằng>)` với đúng một hằng từ `<TenModule>QuyenHan` (DT-QH-02, DT-QH-04); policy = permission code qua `QuyenHanPolicyProvider`. Cấm chuỗi literal; cấm `[Authorize(Roles = …)]`.
- `cua-toi`: `.RequireAuthorization()` không tham số kèm yêu cầu `LoaiChuThe.NguoiDung` (DT-API-10).
- `AuthorizationOptions.FallbackPolicy` = chủ thể đã xác thực.
- `AllowAnonymous` chỉ trên: `/health/live`, `/health/ready`, `/connect/*`, `/.well-known/*` (DT-API-07), `/openapi/v1.json` và `/scalar` ở `Development` (API-20), và route ẩn danh dưới `/api/` của DinhDanh khai báo trong **một** lớp hằng duy nhất (đăng nhập, quên/đặt lại mật khẩu qua liên kết — KTB-HOST-03; chốt theo CH-09 lộ trình). Mỗi route ẩn danh dưới `/api/` bắt buộc có rate limiting tên riêng (theo IP **và** theo định danh nhập) và tuân "không lộ sự tồn tại tài khoản" (API-07).
- Phạm vi dữ liệu kiểm trong handler (dịch vụ dùng chung của PhanQuyen): danh sách lọc theo phạm vi; đối tượng trên route ngoài phạm vi → `404`; tham chiếu ngoài phạm vi trong thân/query → `403` `HeThong.PhamViDuLieu.TuChoiTruyCap`.
- API không nhận cookie (trình duyệt qua BFF đổi cookie thành access token): **không** cấu hình CORS, không kiểm CSRF; CSRF (`X-CSRF-TOKEN`, DT-API-06) thuộc BFF.

*KT:* test DT-QH-04; mọi route `/api/` (trừ lớp hằng ẩn danh) không token → `401`; route không `cua-toi`/ẩn danh với chủ thể không permission → `403` `HeThong.QuyenHan.TuChoiTruyCap`; `AllowAnonymous` chỉ trên danh sách trên, route ẩn danh có rate limiting tên riêng; chủ thể phạm vi `DonVi` gọi `GET`/`PUT`/`DELETE` đối tượng đơn vị khác → `404` giống hệt không tồn tại (trừ `traceId`, `correlationId`) và có bản ghi `TuChoiTruyCap`; không có `Roles =` trong mã nguồn; request `Origin` khác → không có `Access-Control-Allow-Origin`.

## 7. Idempotency key

**API-13 — `Idempotency-Key` bắt buộc cho mọi `POST` có động từ đầu slice thuộc: `Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`.** Hành động còn lại tự an toàn (lần hai `409`); `Xuat`, `KiemTraToanVen` không cần.

1. **Định dạng:** UUID chữ thường 36 ký tự `^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$`, client sinh cho **mỗi ý định** (frontend `crypto.randomUUID()` khi bấm nút, giữ nguyên khi tự thử lại). Thiếu/sai → `400` `HeThong.IdempotencyKey.KhongHopLe`.
2. **Phạm vi khóa:** (`chu_the_id`, `loai_chu_the`, `idempotency_key`).
3. **Dấu vân tay:** SHA-256 của phương thức HTTP + route template + giá trị tham số route + thân (multipart: băm luồng tệp cùng trường form). Không lưu thân request.
4. **Lưu trữ:** PostgreSQL, **cùng giao dịch DB** với thay đổi nghiệp vụ; cấm Valkey/HybridCache/bộ nhớ tiến trình. Bảng trong schema module sở hữu endpoint (CSDL-20).
5. **Xử lý:**
   - Khóa mới → giữ chỗ (insert "đang xử lý", giao dịch riêng, commit ngay) → chạy handler → cập nhật bản ghi kèm mã, `Location`/`ETag`, thân trong giao dịch nghiệp vụ.
   - Đã hoàn tất, cùng dấu vân tay → trả nguyên văn mã, `Location`/`ETag`, thân đã lưu + `Idempotency-Replayed: true`; không chạy lại handler, không ghi kiểm toán lần hai.
   - Đã hoàn tất, khác dấu vân tay → `422` `HeThong.IdempotencyKey.ViPham`. Đang xử lý → `409` `HeThong.IdempotencyKey.XungDot`.
   - Handler trả `4xx` → lưu như thành công. Handler ném exception (`500`) → xóa bản ghi giữ chỗ.
6. **Phản hồi chứa bí mật** (`TaoLai` recovery code, tạo API key, `DangKy` TOTP): **không lưu thân**; lặp lại khóa đã hoàn tất → `409` `HeThong.IdempotencyKey.XungDot` với `detail` hướng dẫn dùng khóa mới.
7. **Thời gian giữ:** 24 giờ; tác vụ nền `DonDep` của module xóa quá hạn. Thân lưu tối đa 65 536 byte; phản hồi lớn hơn phải trả `id` để client gọi `Lay`.

*KT:* OpenAPI — `POST` thuộc tập trên khai báo `Idempotency-Key` bắt buộc, operation khác không; theory: hai lần cùng khóa + thân → cùng mã/thân + `Idempotency-Replayed: true`, DB một bản ghi; khác thân → `422`; song song cùng khóa → một thành công, một `409`; thiếu header → `400`; `TaoLaiRecoveryCodeCuaToi` lặp khóa → `409`, bảng không chứa thân phản hồi.

## 8. Optimistic concurrency

**API-14 — Token qua `ETag`/`If-Match`, không trong thân JSON.** Thuộc tính `concurrencyToken` mà DT-API-06 cho phép **không được dùng**.
- `ETag` mạnh dạng `"<ConcurrencyToken thập phân>"` (vd `"40921"`) từ cột `xmin` (CSDL-08); cấm ETag yếu `W/"…"`.
- Phiên bản đổi khi **bất kỳ** phần nào của aggregate đổi: thay đổi bảng con buộc cập nhật `thoi_diem_cap_nhat` bảng gốc (CSDL-08).

*KT:* `ETag` khớp `^"[0-9]+"$`; sửa bảng con (vd `Gan` quyền hạn) rồi `GET` → `ETag` khác; không DTO/command/request nào có thuộc tính `ConcurrencyToken`.

**API-15 — `If-Match`** (khái niệm có `ConcurrencyToken`):

| Thao tác | `If-Match` | Thiếu | Không khớp |
|---|---|---|---|
| `CapNhat` (`PUT`), `Xoa` (`DELETE` dạng 3) | bắt buộc | `428` `HeThong.ConcurrencyToken.KhongHopLe` | `412` `HeThong.ConcurrencyToken.XungDot` |
| Hành động dạng 4 | tùy chọn; có thì kiểm tra | — | `412` |
| `HuyGan`, `Gan` | không dùng | — | — |

- So khớp **trong câu `UPDATE` của EF** (`xmin` trong `WHERE`); `DbUpdateConcurrencyException` → `412`; cấm đọc rồi so ở mã ứng dụng.
- `If-Match: *` không chấp nhận (`428`). Response `412` không trả trạng thái mới.

*KT:* theory mọi `PUT` và `DELETE` dạng 3: thiếu → `428`; cũ → `412`; `*` → `428`; hai `PUT` song song cùng `If-Match` → một `200`, một `412`; OpenAPI khai báo `If-Match` bắt buộc.

## 9. Header kỹ thuật

**API-16 — Header do ứng dụng đọc/ghi** (tên theo DT-API-06, khai báo tập trung trong `HttpHeaderNames`): `X-Correlation-Id` (API-17), `Idempotency-Key`, `Idempotency-Replayed: true` (API-13), `If-Match` (API-15), `ETag` (API-14), `Location`, `Cache-Control: no-store` (API-05), `Retry-After` (API-06), `Deprecation`/`Sunset` (API-03).
- Header bảo mật: theo BM-HDR-01 (KTB-HOST-02 bước 3).

*KT:* tên header tự đặt chỉ trong `HttpHeaderNames` (thêm `Idempotency-Replayed` vào test DT-API-06); header bảo mật trên `200` và `4xx` kiểm ở KTB-HOST-02 KC 1.

**API-17 — Correlation ID.**
1. Frontend sinh `X-Correlation-Id` (`crypto.randomUUID()`) mỗi thao tác người dùng; BFF chuyển tiếp nguyên văn tới API; client tích hợp được gửi kèm.
2. `CorrelationIdMiddleware` (BuildingBlocks) đứng **đầu** pipeline API và BFF: nhận giá trị khớp regex UUID của API-13 mục 1; thiếu/không khớp → **sinh mới** (không lỗi, không ghi giá trị không hợp lệ vào log).
3. Giá trị: trả trong header response `X-Correlation-Id`; vào scope log `CorrelationId` và tag `Activity`; `correlationId` của ProblemDetails; cột `correlation_id` của nhật ký kiểm toán/an ninh và outbox; truyền qua mọi HTTP đi ra (`DelegatingHandler`) và tác vụ nền khởi phát từ request.
4. Không thay thế trace id W3C (`traceparent`, OpenTelemetry).

*KT:* giá trị hợp lệ → response trả đúng giá trị, bản ghi kiểm toán có `correlation_id` đó; `<script>` → UUID mới, log không chứa; không gửi → có UUID; BFF chuyển tiếp nguyên văn (WireMock.Net).

## 10. Giới hạn kích thước

**API-18 — Mặc định chặt, nới theo endpoint có lý do:**

| Giới hạn | Giá trị | Cấu hình |
|---|---|---|
| Thân request mặc định | 1 048 576 byte (1 MiB) | `Kestrel:Limits:MaxRequestBodySize` |
| Thân `TaiLen` | `TepTin.Tep.KichThuocToiDaByte` + 65 536 byte phần đầu multipart | `IRequestSizeLimitMetadata` + `FormOptions.MultipartBodyLengthLimit` |
| Thân `Nhap` | 10 485 760 byte (10 MiB) | metadata trên endpoint |
| Số tệp mỗi request `TaiLen` | 1 | validator |
| Tổng header / dòng request | 32 768 / 8 192 byte | mặc định Kestrel |
| Độ sâu JSON | 32 | API-11 |
| Thời gian xử lý | 30 giây (`TaiLen`, `Nhap`, `Xuat`: 300 giây) | `AddRequestTimeouts` |

- Vượt giới hạn thân → `413` `HeThong.Request.ViPhamKichThuocToiDa`.
- Endpoint nới giới hạn phải chú thích lý do ngay dòng khai báo metadata; giới hạn ở proxy/BFF (YARP) ≥ giới hạn API.
- Cấm đọc toàn bộ tệp vào `byte[]`/`MemoryStream`; xử lý bằng luồng tới kho đối tượng.

*KT:* thân 1 048 577 byte tới `Tao…` → `413`; tệp vượt `KichThuocToiDaByte` → `413`, vừa đúng → `201`; request quá thời gian bị hủy; review: metadata nới giới hạn có chú thích.

## 11. Thời điểm và ngày

**API-19 — ISO 8601 UTC, ngày dạng lịch.**
- **Response:** `DateTimeOffset` ở UTC, định dạng cố định `yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'` (vd `"2026-11-28T03:15:07.123456Z"`); bắt buộc dùng bộ chuyển đổi dùng chung của BuildingBlocks.
- **Request:** chỉ nhận ISO 8601 **có offset** (`Z` hoặc `±hh:mm`), đổi về UTC khi đọc; thiếu offset → `400` `HeThong.Request.KhongHopLe`, `errors[].code` = `SaiDinhDang` (API-08). Áp dụng thân JSON và query (`tuThoiDiem`, `denThoiDiem`).
- `DateOnly`: `yyyy-MM-dd`. Thời lượng: số nguyên có hậu tố đơn vị (`thoiGianTamKhoaPhut`), cấm chuỗi `TimeSpan` (DT-CHUYEN-07).
- Hiển thị giờ `Asia/Ho_Chi_Minh` là việc frontend (`DinhDangThoiDiemPipe`, `date-fns`); API không trả giờ địa phương, không nhận tham số múi giờ.
- Giờ hiện tại lấy từ `TimeProvider` inject; cấm `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow`.

*KT:* test DT-API-08 với regex `^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{6}Z$`; `tuThoiDiem=2026-11-28T10:00:00` → `400`; `…T10:00:00+07:00` → mốc `03:00:00Z`; BannedApiAnalyzers `RS0030` (`src/backend/BannedSymbols.txt`), trừ project test.

## 12. OpenAPI

**API-20 — OpenAPI chỉ bật ngoài production.**
- `Microsoft.AspNetCore.OpenApi` (`AddOpenApi`, OpenAPI 3.1), một tài liệu mỗi major: `/openapi/v1.json` (DT-API-07).
- `MapOpenApi()` chỉ ở `Development`/`Staging`; `Production` → `404`. Scalar chỉ ở `Development`. `Staging`: `/openapi/v1.json` yêu cầu chủ thể đã xác thực.
- Frontend sinh model (DT-NG-04) từ tệp xuất lúc build (`Microsoft.Extensions.ApiDescription.Server`).
- Mỗi operation bắt buộc: `operationId` = tên slice; đúng một tag = tên module (DT-API-09); `summary` tiếng Việt có dấu; mọi tham số (kể cả `Idempotency-Key`, `If-Match`) có `required` đúng; mọi mã có thể trả (2xx API-05, 4xx API-06; luôn `401`, và `403` trừ `cua-toi`) với schema `ProblemDetails` cho lỗi; security scheme bearer.
- Cấm ví dụ chứa dữ liệu thật, mật khẩu, token.

*KT:* `Production`: `/openapi/v1.json`, `/scalar` → `404`; `Staging`: `/openapi/v1.json` không token → `401`, `/scalar` → `404`; mọi operation có `summary`, `401`, `403` (trừ `cua-toi`), 4xx tham chiếu ProblemDetails; CI so tệp xuất lúc build với runtime `Development` (`.github/workflows/ci-backend.yml`). Tiêu chí thủ công (API-03, API-18) nằm trong checklist review PR.

## 13. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-28 | Đồng bộ `kien-truc-backend.md`: `404` ngoài phạm vi trên route; route ẩn danh `/api/` kèm rate limiting | Chờ chủ dự án duyệt |
| 1.2 | 2026-11-29 | Rút gọn; giữ nguyên luật API-01..API-20 | Chờ chủ dự án duyệt |
| 1.3 | 2026-11-29 | Rút gọn lần hai; gộp mục, giữ nguyên luật và ngưỡng | Chờ chủ dự án duyệt |
