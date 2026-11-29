# Quy tắc API HTTP

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-API |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Mọi endpoint HTTP dưới `/api/` của host `<TenDuAn>.Api` (base và dự án tạo từ template), cách BFF chuyển tiếp chúng, và mã frontend gọi chúng |
| Tài liệu đi kèm | [`dat-ten.md`](./dat-ten.md) (mục 8 "API HTTP", mục 9 "Permission code", DT-KHAC-01 "Mã lỗi") — quy định **cách viết tên**; [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) — nguồn mọi đoạn URL, tên thuộc tính; [`csdl.md`](./csdl.md) — concurrency token, idempotency ở tầng lưu trữ; [`nhat-ky.md`](./nhat-ky.md) — sự kiện an ninh phát sinh từ API |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã `API-<SỐ>`. Reviewer trích dẫn mã khi từ chối thay đổi (ví dụ "vi phạm API-12").
- **BẮT BUỘC**: vi phạm thì không được merge. **KHUYẾN NGHỊ**: reviewer được chấp nhận ngoại lệ nếu tác giả ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách kiểm tra đạt/không đạt. Công cụ tự động dựng ở giai đoạn 2 (tổng hợp ở mục 14); trước khi có công cụ, reviewer kiểm tra thủ công theo đúng tiêu chí đó.
- Tài liệu này **không lặp lại** quy tắc đặt tên đường dẫn, query string, thân JSON, header, permission code, mã lỗi đã có trong `dat-ten.md`; chỉ tham chiếu mã quy tắc (`DT-API-01`…). Khi hai tài liệu mâu thuẫn về tên: `dat-ten.md` thắng; mâu thuẫn về hành vi: báo agent quản lý, không tự chọn.
- Ví dụ trong tài liệu dùng module `PhanQuyen`, khái niệm `VaiTro` theo từ điển. ✅ = đúng, ❌ = sai.

## 1. Kiểu endpoint: Minimal API

**API-01 (BẮT BUỘC) — Mọi endpoint nghiệp vụ viết bằng Minimal API; không dùng controller MVC.**

Lý do chọn Minimal API thay cho controller:

1. **Khớp vertical slice.** Mỗi slice có đúng một lớp `<Slice>Endpoint` (dat-ten 6.3) nằm cạnh command/query của nó. Controller gom nhiều action của một khái niệm vào một lớp, kéo theo các slice khác nhau vào chung một tệp và chung danh sách phụ thuộc khởi tạo — trái nguyên tắc slice độc lập.
2. **Kiểu trả về tường minh cho OpenAPI.** `TypedResults` + `Results<T1, T2, …>` cho phép trình sinh OpenAPI của `Microsoft.AspNetCore.OpenApi` biết đủ mọi mã trạng thái mà không cần khai báo `[ProducesResponseType]` bằng tay (khai báo tay hay lệch với mã thật).
3. **Metadata theo endpoint là API hạng nhất.** Permission (`RequireAuthorization`), rate limiting, giới hạn kích thước, idempotency, phiên bản được gắn bằng phương thức mở rộng trên endpoint hoặc nhóm route; test duyệt `EndpointDataSource` đọc được toàn bộ metadata đó (API-04, API-21).
4. **Ít cơ chế ẩn hơn.** Không có model binding đa nguồn ngầm định, không có filter toàn cục theo convention của MVC; mọi hành vi chéo (validation, ProblemDetails, idempotency) đặt ở endpoint filter hoặc pipeline của mediator, nhìn thấy được trong một chỗ.
5. Hướng phát triển chính của ASP.NET Core từ .NET 8 tới .NET 10 (validation tích hợp, OpenAPI 3.1, `IRequestSizeLimitMetadata`…) tập trung vào Minimal API.

Cách tổ chức:

- Lớp `<Slice>Endpoint` là `static class` có **đúng một** phương thức mở rộng `Map<Slice>Endpoint(this IEndpointRouteBuilder app)` (tiền tố `Map` theo DT-TRON-03 b).
- Mỗi module có một phương thức `Map<TenModule>Endpoints(this IEndpointRouteBuilder app)` tạo nhóm route `/api/v{version:apiVersion}/<module-kebab>` (DT-API-01), gắn tag OpenAPI, tập phiên bản, rồi gọi lần lượt các `Map<Slice>Endpoint`.
- Thân endpoint chỉ làm ba việc: nhận tham số đã bind, gửi command/query qua mediator (thư viện do ADR chọn), chuyển kết quả thành `TypedResults`. Không có logic nghiệp vụ, không truy cập `DbContext` trong thân endpoint.

```csharp
public static class TaoVaiTroEndpoint
{
    public static IEndpointRouteBuilder MapTaoVaiTroEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("vai-tro", async Task<Results<Created<TaoVaiTroResponse>, ProblemHttpResult>> (
                TaoVaiTroCommand command,
                ISender sender,                       // giao diện gửi của thư viện mediator do ADR chọn
                CancellationToken cancellationToken) =>
            {
                var ketQua = await sender.Send(command, cancellationToken);
                return ketQua.ToHttpResult(id => $"/api/v1/phan-quyen/vai-tro/{id}");
            })
            .WithName("TaoVaiTro")                    // operationId = tên slice (DT-API-09)
            .RequireAuthorization(PhanQuyenQuyenHan.VaiTro.Tao); // đúng một permission (DT-QH-04)
        return app;
    }
}
```

❌ `public sealed class VaiTroController : ControllerBase`; ❌ một lớp `VaiTroEndpoints` chứa `MapPost`, `MapPut`, `MapDelete` của ba slice; ❌ thân endpoint gọi `dbContext.VaiTro.Add(...)`.
*Kiểm chứng:* test kiến trúc — không kiểu nào trong assembly `BaseAuth.*`/`<TenDuAn>.*` kế thừa `ControllerBase` hoặc mang `[ApiController]`; host không gọi `AddControllers`/`MapControllers` (test tìm kiếm chuỗi trong `Program.cs`); mỗi kiểu hậu tố `Endpoint` là `static class` có đúng một phương thức public tên `Map<TênKiểuBỏEndpoint>Endpoint`; kiểu hậu tố `Endpoint` không phụ thuộc kiểu kế thừa `DbContext` (NetArchTest).

## 2. Đường dẫn, phiên bản, phương thức HTTP

**API-02 (BẮT BUỘC) — Đường dẫn và tên theo `dat-ten.md`.** Mẫu đường dẫn, đoạn module, đoạn khái niệm kebab-case tiếng Việt không dấu lấy từ cột "Đoạn URL" của từ điển, tham số route, query string camelCase, thân JSON camelCase, header: theo DT-API-01 đến DT-API-07 và DT-API-10. Tài liệu này không đặt thêm dạng đường dẫn nào.
*Kiểm chứng:* các test của DT-API-01..10 (dat-ten mục 15).

**API-03 (BẮT BUỘC) — Phiên bản trong đường dẫn, chỉ số major.**
- Phiên bản đặt ở đoạn `v{major}` ngay sau `/api/` qua thư viện `Asp.Versioning.Http` với `UrlSegmentApiVersionReader`. Không đọc phiên bản từ query string, header hay media type.
- Phiên bản đầu tiên là `v1`. Mọi endpoint mới của một module thuộc phiên bản hiện hành cao nhất của module đó.
- **Thay đổi phá vỡ** (bắt buộc tăng major, tạo endpoint `v{n+1}` song song): xóa hoặc đổi tên endpoint, tham số, thuộc tính JSON; đổi kiểu dữ liệu của thuộc tính; thêm thuộc tính **bắt buộc** vào request; bỏ một giá trị enum ở request; đổi mã trạng thái thành công; đổi mã lỗi (`code`) của một tình huống đã có; siết ràng buộc validation (độ dài tối đa nhỏ hơn, regex chặt hơn); đổi ngữ nghĩa phân trang/sắp xếp mặc định.
- **Thay đổi không phá vỡ** (giữ phiên bản): thêm endpoint; thêm thuộc tính **tùy chọn** vào request; thêm thuộc tính vào response; thêm giá trị enum vào response; thêm mã lỗi cho tình huống mới; nới ràng buộc validation. Frontend và client tích hợp phải bỏ qua thuộc tính response không biết và hiển thị nguyên văn giá trị enum không biết thay vì lỗi.
- Khi có `v{n+1}`, `v{n}` được giữ tối thiểu **6 tháng** kể từ bản phát hành chứa `v{n+1}`. Trong thời gian đó mọi response của `v{n}` có header `Deprecation` (RFC 9745) và `Sunset` (RFC 8594) với ngày gỡ bỏ dự kiến, cấu hình qua chính sách sunset của `Asp.Versioning`.

✅ `/api/v1/phan-quyen/vai-tro`. ❌ `/api/phan-quyen/vai-tro?api-version=1.0`, ❌ `/api/v1.1/...`, ❌ header `Api-Version: 2`.
*Kiểm chứng:* regex DT-API-01 (đoạn `v[1-9][0-9]*`); test tích hợp — gọi endpoint với `?api-version=2.0` không đổi hành vi; review thủ công theo danh sách "thay đổi phá vỡ" ở trên cho mọi PR sửa DTO/command/validator có sẵn: đạt khi PR có thay đổi phá vỡ thì đồng thời tạo phiên bản mới; test tích hợp của phiên bản cũ kiểm tra header `Deprecation`/`Sunset` khi phiên bản đã bị đánh dấu.

**API-04 (BẮT BUỘC) — Phương thức HTTP đúng ngữ nghĩa, chỉ dùng tập đóng.**
- Chỉ dùng `GET`, `POST`, `PUT`, `DELETE` theo bảng ánh xạ động từ chuẩn ở DT-API-02. **Không dùng `PATCH`** (cập nhật là thay thế toàn bộ tập trường được phép sửa bằng `PUT`, cùng tập trường với `<KhaiNiem>Dto` trừ trường chỉ đọc), không tự map `HEAD`, `OPTIONS`.
- `GET` không thay đổi trạng thái nghiệp vụ, không ghi nhật ký kiểm toán; ngoại lệ duy nhất là ghi nhật ký an ninh theo `nhat-ky.md` (ví dụ `LoaiSuKien.XemDayDuDuLieuCaNhan`). `GET` không có thân request.
- `PUT` và `DELETE` là idempotent theo RFC 9110: gửi lại cùng request không gây thêm thay đổi (lần hai `DELETE` trả `404`, lần hai `PUT` cùng nội dung trả `412` vì concurrency token đã đổi — API-15).
- `POST` dùng cho tạo và cho hành động (`/khoa`, `/thu-hoi`…); tính chống lặp của `POST` theo API-13.

❌ `GET /api/v1/dinh-danh/tai-khoan/{id}/khoa`; ❌ `POST /api/v1/phan-quyen/vai-tro/{id}` để cập nhật; ❌ `PATCH /api/v1/phan-quyen/vai-tro/{id}`.
*Kiểm chứng:* test tích hợp duyệt `EndpointDataSource`: phương thức HTTP của mọi route dưới `/api/` thuộc {`GET`, `POST`, `PUT`, `DELETE`} và khớp bảng DT-API-02 theo động từ đầu tên slice; route `GET` chỉ trỏ tới slice `…Query`; route `POST`/`PUT`/`DELETE` chỉ trỏ tới slice `…Command`.

## 3. Mã trạng thái và định dạng phản hồi thành công

**API-05 (BẮT BUỘC) — Bảng mã trạng thái thành công.**

| Thao tác (DT-API-02) | Mã | Thân phản hồi | Header bắt buộc |
|---|---|---|---|
| `LayDanhSach` | `200` | `PagedResult<<KhaiNiem>TomTatDto>` (API-10) | — |
| `Lay` | `200` | `<KhaiNiem>Dto` | `ETag` khi khái niệm có concurrency token (API-15) |
| `Tao` (kể cả `TaiLen`) | `201` | `<Slice>Response`, tối thiểu `{ "id": "…" }` | `Location` = đường dẫn `GET` của đối tượng vừa tạo; `ETag` khi khái niệm có concurrency token |
| `CapNhat` | `200` | `<KhaiNiem>Dto` sau cập nhật | `ETag` mới |
| `Xoa`, `HuyGan` | `204` | không có | — |
| `Gan` | `204` | không có | — |
| Hành động dạng 4 không trả dữ liệu (`Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `KhoiPhuc`, `DatLaiMatKhau`, `DatLaiMfa`, `DanhDauDaDoc`, `RutLai`, `XacNhan`, `HuyDangKy`, `DoiMatKhau`) | `204` | không có | — |
| Hành động trả dữ liệu (slice có `<Slice>Response`: `TaoLai` recovery code, `DangKy` TOTP/passkey, `KiemTraToanVen`, `ChayNgay`) | `200` | `<Slice>Response` | — |
| `Xuat`, `TaiXuong` | `200` | nội dung tệp (luồng byte) | `Content-Type` đúng định dạng; `Content-Disposition: attachment; filename*=UTF-8''<tên>` |
| Xử lý bất đồng bộ (chỉ khi slice giao việc cho module `TacVuNen`) | `202` | `<Slice>Response` chứa `lanChayId` | `Location` = `/api/v1/tac-vu-nen/lan-chay/{id}` |

- Phản hồi thành công **không bọc envelope** (`{ "data": …, "success": true }` bị cấm): thân là chính DTO/response.
- `204` không có thân và không có `Content-Type`.
- Mọi phản hồi dưới `/api/` (thành công và lỗi) có `Cache-Control: no-store` vì có thể chứa dữ liệu cá nhân; không endpoint nào ghi đè header này.

*Kiểm chứng:* test tích hợp đọc `/openapi/v1.json`: với mỗi operation, tập mã 2xx khai báo đúng một mã và khớp bảng theo động từ đầu `operationId`; test tích hợp chức năng cho mỗi slice kiểm tra mã thật, header `Location`/`ETag`; middleware dùng chung đặt `Cache-Control: no-store`, test tích hợp kiểm tra header trên một response `200`, một `204`, một `4xx`.

**API-06 (BẮT BUỘC) — Bảng mã trạng thái lỗi và tình huống dùng.** Mọi phản hồi 4xx/5xx là ProblemDetails (API-07). Mỗi tình huống chỉ dùng đúng một mã:

| Mã | Tình huống | Mã lỗi (`code`) |
|---|---|---|
| `400` | Request sai hình thức: JSON không đọc được, sai kiểu, thiếu thuộc tính bắt buộc, có thuộc tính lạ, vi phạm validator (FluentValidation), tham số phân trang/sắp xếp/lọc không hợp lệ | `HeThong.Request.KhongHopLe` (chi tiết từng trường trong `errors`, API-08) |
| `400` | Header `Idempotency-Key` thiếu (ở endpoint bắt buộc) hoặc sai định dạng | `HeThong.IdempotencyKey.KhongHopLe` |
| `401` | Không có token hợp lệ (thiếu, hết hạn, sai chữ ký, đã thu hồi) | `HeThong.Token.KhongHopLe` |
| `403` | Chủ thể đã xác thực nhưng thiếu permission code của endpoint | `HeThong.QuyenHan.TuChoiTruyCap` |
| `403` | Thân hoặc query của request **tham chiếu** một đơn vị/đối tượng nằm ngoài phạm vi dữ liệu (`PhamViDuLieu`) của chủ thể (ví dụ `Tao` hồ sơ với `donViCongTacId` của đơn vị ngoài phạm vi, lọc `donViId` ngoài phạm vi) | `HeThong.PhamViDuLieu.TuChoiTruyCap` |
| `404` | Đối tượng không tồn tại, đã xóa mềm, **hoặc nằm ngoài phạm vi dữ liệu của chủ thể** khi được chỉ định bằng tham số route (`{id}`, `{<khaiNiem>Id}`, `{ma}`) ở mọi phương thức; route không tồn tại | `HeThong.TaiNguyen.KhongTimThay` |
| `405` | Route tồn tại nhưng sai phương thức | `HeThong.Request.KhongHopLe` |
| `409` | Xung đột với trạng thái hiện tại: trùng giá trị duy nhất (`PhanQuyen.VaiTro.MaDaTonTai`), hành động không áp dụng được ở trạng thái hiện tại (`DinhDanh.TaiKhoan.DaBiKhoa` khi khóa tài khoản đã khóa), liên kết đã tồn tại khi `Gan` | mã lỗi của module |
| `409` | Request cùng `Idempotency-Key` đang được xử lý, hoặc lặp lại request có phản hồi chứa bí mật (API-13) | `HeThong.IdempotencyKey.XungDot` |
| `412` | `If-Match` không khớp concurrency token hiện tại | `HeThong.ConcurrencyToken.XungDot` |
| `413` | Thân request vượt giới hạn kích thước (API-18) | `HeThong.Request.ViPhamKichThuocToiDa` |
| `415` | `Content-Type` không được endpoint chấp nhận | `HeThong.ContentType.KhongHopLe` |
| `422` | Request đúng hình thức nhưng vi phạm quy tắc nghiệp vụ không phải xung đột trạng thái (`PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu`) | mã lỗi của module |
| `422` | Dùng lại `Idempotency-Key` với nội dung request khác | `HeThong.IdempotencyKey.ViPham` |
| `428` | Thiếu `If-Match` ở endpoint bắt buộc (API-15) | `HeThong.ConcurrencyToken.KhongHopLe` |
| `429` | Vượt giới hạn tần suất; kèm header `Retry-After` (giây) | `HeThong.RateLimit.ViPham` |
| `500` | Lỗi không lường trước | `HeThong.Loi.KhongXacDinh` |

- Phân biệt `400` và `422`: `400` do validator kiểm tra **chỉ dựa trên chính request** (không truy cập DB); `422` do handler/domain kiểm tra **dựa trên dữ liệu đã lưu**. Phân biệt `409` và `422`: `409` khi thực hiện lại sau khi trạng thái thay đổi thì có thể thành công (trùng mã, đã khóa); `422` khi request tự nó trái quy tắc nghiệp vụ.
- Ứng dụng không chủ động trả `502`, `503`, `504` từ endpoint `/api/` (các mã này chỉ do reverse proxy/BFF sinh ra, hoặc `503` từ `/health/ready`). Lỗi gọi hệ thống ngoài (SMTP, S3, ClamAV) sau khi hết retry trả `500` với mã `HeThong.Loi.KhongXacDinh`, chi tiết chỉ nằm trong nhật ký ứng dụng.
- Rate limiter tích hợp của ASP.NET Core mặc định trả `503`; cấu hình bắt buộc `RejectionStatusCode = 429` và callback `OnRejected` ghi ProblemDetails + `Retry-After`.
- Mỗi lỗi miền (`<KhaiNiem>Errors`) khai báo kèm mã HTTP thuộc tập {`404`, `409`, `422`}. Ánh xạ lỗi → mã HTTP chỉ nằm ở **một** chỗ trong BuildingBlocks (phương thức chuyển `Result` thành `TypedResults`); endpoint không tự chọn mã lỗi. Tên kiểu/thuộc tính dùng để khai báo mã HTTP do ADR building blocks đặt và phải qua test từ điển.
- `403` do thiếu permission hoặc ngoài phạm vi dữ liệu, và `404` do đối tượng tồn tại nhưng nằm ngoài phạm vi dữ liệu, luôn sinh sự kiện `LoaiSuKien.TuChoiTruyCap` (`nhat-ky.md` NK-04). Lý do trả `404` thay vì `403` khi đối tượng được chỉ định trên route: không tiết lộ sự tồn tại của bản ghi ngoài phạm vi, kể cả qua thao tác ghi (cùng nguyên tắc KTB-LOI-04 của `kien-truc-backend.md`, mở rộng cho `PUT`/`DELETE`/`POST` dạng 4); phản hồi cho chủ thể giống hệt trường hợp không tồn tại, còn nhật ký an ninh ghi đúng sự thật.

*Kiểm chứng:* test reflection duyệt mọi `<KhaiNiem>Errors`: mã HTTP khai báo thuộc {404, 409, 422}; test tích hợp dùng chung (theory) gây từng tình huống ở bảng trên trên một endpoint mẫu và kiểm tra cặp (mã HTTP, `code`); test tích hợp gọi vượt rate limit nhận `429` có `Retry-After`; test kiến trúc — kiểu hậu tố `Endpoint` không gọi trực tiếp `TypedResults.Problem`/`Results.Problem`/`TypedResults.StatusCode` (mọi lỗi đi qua phương thức chuyển đổi dùng chung).

## 4. ProblemDetails (RFC 9457)

**API-07 (BẮT BUỘC) — Cấu trúc ProblemDetails.** Mọi phản hồi lỗi có `Content-Type: application/problem+json` và thân:

| Thuộc tính | Bắt buộc | Nội dung |
|---|---|---|
| `type` | có | `urn:<maduan>:loi:<MaLoi>` (DT-KHAC-01), ví dụ `urn:baseauth:loi:PhanQuyen.VaiTro.MaDaTonTai`. Không dùng `about:blank`. |
| `title` | có | Câu mô tả ngắn **cố định theo mã lỗi**, tiếng Việt có dấu, không chứa dữ liệu động (không chứa id, mã, tên do người dùng nhập). |
| `status` | có | Bằng mã trạng thái HTTP. |
| `detail` | không | Tiếng Việt có dấu, giải thích cụ thể cho người dùng cuối; **chỉ** chứa dữ liệu chính request đã gửi; không bao giờ có ở mã `500`. |
| `instance` | có | Đường dẫn request **không kèm query string** (query có thể chứa dữ liệu cá nhân trong `q`). |
| `code` | có | Mã lỗi ổn định `<Module>.<KhaiNiem>.<MoTaLoi>` (DT-KHAC-01). Frontend chỉ dựa vào `code` để chọn khóa i18n `loi.*` (DT-I18N-03), không dựa vào `title`/`detail`. |
| `traceId` | có | Trace id W3C của request (OpenTelemetry). |
| `correlationId` | có | Giá trị `X-Correlation-Id` của request (API-17). |
| `errors` | chỉ khi `400` do validation | Mảng lỗi từng trường (API-08). |

```json
{
  "type": "urn:baseauth:loi:PhanQuyen.VaiTro.MaDaTonTai",
  "title": "Mã vai trò đã tồn tại.",
  "status": 409,
  "detail": "Đã có vai trò khác dùng mã 'KeToanTruong'.",
  "instance": "/api/v1/phan-quyen/vai-tro",
  "code": "PhanQuyen.VaiTro.MaDaTonTai",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736",
  "correlationId": "0d6c3a2e-6f1b-4f60-9d55-2a1f1f0b6a51"
}
```

**Không lộ chi tiết nội bộ.** Thân ProblemDetails (ở mọi môi trường **trừ** `Development`) không bao giờ chứa: thông điệp hoặc kiểu exception, stack trace, câu SQL, tên bảng/cột/ràng buộc DB, tên lớp/namespace, đường dẫn tệp, tên máy chủ, phiên bản thư viện, nội dung request khác chính request đang gửi. Thông tin đó chỉ nằm trong nhật ký ứng dụng, tra theo `traceId`/`correlationId`.

**Không để lộ sự tồn tại của tài khoản.** Lỗi trong luồng đăng nhập, quên/đặt lại mật khẩu, xác nhận email trả cùng một mã lỗi, cùng `title`, cùng `detail` cho "tài khoản không tồn tại" và "sai thông tin xác thực"; mã lỗi cụ thể chỉ ghi trong nhật ký an ninh.

- Đăng ký bằng `AddProblemDetails()` + một `IExceptionHandler` dùng chung cho exception chưa xử lý (trả `500` mã `HeThong.Loi.KhongXacDinh`) + `UseStatusCodePages()` để `404`/`405` do routing sinh ra cũng có thân ProblemDetails.
- `title` của mỗi mã lỗi khai báo cùng chỗ với mã lỗi (lớp `<KhaiNiem>Errors`), không ghép chuỗi lúc chạy.

❌ `{ "error": "Duplicate key value violates unique constraint \"ix_vai_tro_ma\"" }`; ❌ `"title": "Mã vai trò KeToanTruong đã tồn tại"` (dữ liệu động trong `title`); ❌ `"type": "about:blank"`; ❌ `500` có `detail`.
*Kiểm chứng:* test tích hợp ở môi trường `Production` (WebApplicationFactory đặt `ASPNETCORE_ENVIRONMENT=Production`): gây một exception chưa xử lý trong endpoint thử nghiệm và một vi phạm unique index; kiểm tra thân chỉ có các thuộc tính ở bảng trên, không chứa chuỗi `Exception`, `at `, `Npgsql`, `ix_`, `SELECT`, `BaseAuth.`; test reflection — mọi mã lỗi có `title` khác rỗng, không chứa ký tự `{`; test tích hợp luồng đăng nhập với tài khoản không tồn tại và với sai mật khẩu: hai thân phản hồi giống hệt nhau trừ `traceId`, `correlationId`.

**API-08 (BẮT BUỘC) — Định dạng lỗi validation.** Lỗi `400` mã `HeThong.Request.KhongHopLe` có thuộc tính `errors` là **mảng**, mỗi phần tử mô tả một vi phạm:

| Thuộc tính phần tử | Bắt buộc | Nội dung |
|---|---|---|
| `pointer` | khi lỗi nằm trong thân JSON | JSON Pointer (RFC 6901) dạng fragment như ví dụ của RFC 9457: `#/ten`, `#/danhSachQuyenHanId/2` |
| `parameter` | khi lỗi nằm ở query, route hoặc header | Tên tham số nguyên văn: `pageSize`, `sort`, `id`, `Idempotency-Key` |
| `code` | có | Mã lỗi trường (bảng dưới) |
| `doDaiToiDa`, `doDaiToiThieu`, `giaTriToiDa`, `giaTriToiThieu` | khi `code` tương ứng | Giới hạn đã vi phạm, để frontend dựng thông điệp i18n có tham số |

Mã lỗi trường (dùng chung toàn hệ thống, frontend có khóa i18n `loi.heThong.request.*` tương ứng):

| Mã lỗi trường | Vi phạm | Rule FluentValidation tương ứng |
|---|---|---|
| `HeThong.Request.KhongCoGiaTri` | thiếu giá trị bắt buộc, chuỗi rỗng hoặc chỉ khoảng trắng | `NotEmpty`, `NotNull` |
| `HeThong.Request.ViPhamDoDaiToiDa` | chuỗi/mảng dài hơn giới hạn | `MaximumLength`, số phần tử tối đa |
| `HeThong.Request.ViPhamDoDaiToiThieu` | chuỗi/mảng ngắn hơn giới hạn | `MinimumLength` |
| `HeThong.Request.ViPhamGiaTriToiDa` | số/thời điểm lớn hơn giới hạn | `LessThanOrEqualTo` |
| `HeThong.Request.ViPhamGiaTriToiThieu` | số/thời điểm nhỏ hơn giới hạn | `GreaterThanOrEqualTo` |
| `HeThong.Request.SaiDinhDang` | sai regex, sai định dạng email, sai định dạng thời điểm (thiếu offset — API-19) | `Matches`, `EmailAddress` |
| `HeThong.Request.GiaTriKhongHopLe` | giá trị enum không tồn tại, giá trị `sort` không thuộc danh sách cho phép | `IsInEnum`, kiểm tra danh sách |
| `HeThong.Request.KhongHopLe` | JSON không đọc được, sai kiểu, thuộc tính lạ | (lỗi bind/deserialize) |

Quy tắc nghiệp vụ riêng của slice cần mã riêng (ví dụ "mã vai trò chỉ gồm chữ không dấu") dùng mã `<Module>.<KhaiNiem>.<MoTaLoi>` của module (`PhanQuyen.VaiTro.MaKhongHopLe`) qua `.WithErrorCode(...)`.

```json
{
  "type": "urn:baseauth:loi:HeThong.Request.KhongHopLe",
  "title": "Dữ liệu gửi lên không hợp lệ.",
  "status": 400,
  "instance": "/api/v1/phan-quyen/vai-tro",
  "code": "HeThong.Request.KhongHopLe",
  "traceId": "4bf92f3577b34da6a3ce929d0e0e4736",
  "correlationId": "0d6c3a2e-6f1b-4f60-9d55-2a1f1f0b6a51",
  "errors": [
    { "pointer": "#/ma", "code": "HeThong.Request.KhongCoGiaTri" },
    { "pointer": "#/ten", "code": "HeThong.Request.ViPhamDoDaiToiDa", "doDaiToiDa": 128 },
    { "parameter": "Idempotency-Key", "code": "HeThong.Request.KhongCoGiaTri" }
  ]
}
```

- Validator chạy **trước** handler qua pipeline của mediator (hoặc endpoint filter), trả **mọi** vi phạm trong một lần (không dừng ở lỗi đầu tiên giữa các thuộc tính; `CascadeMode.Stop` chỉ trong cùng một thuộc tính).
- Không dùng dạng `errors` kiểu từ điển `{ "Ma": ["…"] }` của `ValidationProblemDetails`; không trả thông điệp của FluentValidation ra API (thông điệp hiển thị do frontend dựng từ `code`).
- Thông điệp lỗi do thư viện bind sinh ra (`JsonException.Message`) không được trả ra; chỉ dùng `JsonException.Path` để dựng `pointer`.

*Kiểm chứng:* test tích hợp gửi request vi phạm đồng thời 3 trường và một header: nhận đúng 4 phần tử `errors` với `pointer`/`parameter`, `code` đúng; test reflection trên mọi lớp hậu tố `Validator`: mọi rule có `ErrorCode` khác rỗng thuộc bảng trên hoặc khớp regex DT-QH-01 với đoạn đầu thuộc M; test tích hợp gửi JSON hỏng: không thân nào chứa chuỗi `'` của thông điệp `System.Text.Json`.

## 5. Phân trang, sắp xếp, lọc

**API-09 (BẮT BUỘC) — Tham số chuẩn của query `LayDanhSach`.** Tên tham số theo DT-API-04.

| Tham số | Kiểu | Mặc định | Ràng buộc | Vi phạm |
|---|---|---|---|---|
| `page` | số nguyên, đánh số từ 1 | `1` | `≥ 1` | `400` `HeThong.Request.ViPhamGiaTriToiThieu` |
| `pageSize` | số nguyên | `20` | `1 ≤ pageSize ≤ 100` | `400` `ViPhamGiaTriToiThieu`/`ViPhamGiaTriToiDa` (không âm thầm cắt về 100) |
| `page × pageSize` | | | `≤ 10 000` | `400` `HeThong.Request.ViPhamGiaTriToiDa` với `parameter` = `page`; lấy nhiều hơn phải dùng `Xuat` |
| `sort` | chuỗi | thứ tự mặc định của slice | danh sách tên thuộc tính camelCase phân cách bằng dấu phẩy, tiền tố `-` = giảm dần: `sort=-thoiDiemTao,ten`; tối đa 3 trường; mỗi trường thuộc **danh sách cho phép** khai báo trong slice | `400` `HeThong.Request.GiaTriKhongHopLe` |
| `q` | chuỗi | không lọc | độ dài 1–200 ký tự sau khi cắt khoảng trắng hai đầu | `400` `ViPhamDoDaiToiDa` |
| tham số lọc | theo thuộc tính | không lọc | tên = tên thuộc tính camelCase của `<KhaiNiem>TomTatDto`/`Dto` (DT-API-04); lọc theo khoảng dùng `tuThoiDiem`/`denThoiDiem` (bao gồm đầu, không bao gồm cuối) hoặc `tuNgay`/`denNgay` (bao gồm cả hai đầu); lọc nhiều giá trị bằng cách lặp tham số `trangThai=DaGui&trangThai=ThatBai` (tối đa 20 giá trị) | `400` theo bảng API-08 |

- **Thứ tự xác định:** mọi truy vấn danh sách kết thúc bằng tiêu chí phụ `id` tăng dần sau các trường `sort`, để hai lần gọi cùng tham số trả cùng thứ tự và phân trang không lặp/sót dòng.
- **Tìm kiếm `q`:** handler khai báo tường minh danh sách cột được tìm; so khớp chứa chuỗi, không phân biệt hoa thường, qua `EF.Functions.ILike` với ký tự đặc biệt `%`, `_`, `\` trong `q` đã được escape (`csdl.md` CSDL-15). Không tìm trên cột được mã hóa trường (`csdl.md` CSDL-17).
- **Lọc theo phạm vi dữ liệu** luôn được áp dụng trước tham số lọc của người dùng; tham số lọc không bao giờ mở rộng được tập bản ghi ngoài phạm vi dữ liệu.
- Tham số query không có trong khai báo của slice → `400` `HeThong.Request.KhongHopLe` với `parameter` = tên tham số (không âm thầm bỏ qua).
- Tên thuộc tính trong `sort` được ánh xạ sang biểu thức LINQ qua bảng tra trong slice; không bao giờ ghép tên cột vào SQL.

✅ `GET /api/v1/phan-quyen/vai-tro?page=2&pageSize=50&sort=-thoiDiemTao&q=ke%20toan&laVaiTroHeThong=false`.
❌ `?offset=20&limit=50`, ❌ `?sortBy=ten&sortDir=desc`, ❌ `?pageSize=1000` được chấp nhận và trả 1000 dòng, ❌ `?sort=ten;DROP TABLE`, ❌ `?tuNgay=2026-11-01` khi lọc cột `thoi_diem_tao`.
*Kiểm chứng:* unit test của kiểu tham số phân trang dùng chung (biên `page=0`, `pageSize=0`, `101`, `page×pageSize=10 001`); test tích hợp dùng chung cho mọi endpoint `LayDanhSach…` (duyệt OpenAPI): gửi `sort=khongTonTai` nhận `400`, gửi tham số lạ nhận `400`, gọi hai lần cùng tham số trên dữ liệu có giá trị sắp xếp trùng nhau nhận cùng thứ tự `id`; test tích hợp gửi `q=%` không trả toàn bộ bảng.

**API-10 (BẮT BUỘC) — Định dạng phản hồi danh sách.** Kiểu dùng chung `PagedResult<T>` (BuildingBlocks; frontend `paged-result.model.ts` theo DT-NG-04):

| Thuộc tính JSON | Kiểu | Ý nghĩa |
|---|---|---|
| `danhSach` | mảng `T` | Các phần tử của trang hiện tại (rỗng `[]` khi không có, không bao giờ `null`) |
| `page` | số nguyên | Trang hiện tại (bằng tham số đã nhận) |
| `pageSize` | số nguyên | Kích thước trang đã áp dụng |
| `soBanGhi` | số nguyên | Tổng số bản ghi thỏa điều kiện lọc và phạm vi dữ liệu |

```json
{ "danhSach": [ { "id": "0193a8f0-…", "ma": "KeToanTruong", "ten": "Kế toán trưởng" } ], "page": 1, "pageSize": 20, "soBanGhi": 1 }
```

- Trang vượt quá số trang thực tế trả `200` với `danhSach` rỗng (không phải `404`).
- Phần tử là `<KhaiNiem>TomTatDto` (dat-ten 6.3): chỉ các trường hiển thị trên dòng danh sách; dữ liệu cá nhân trong đó luôn ở dạng che (`Masking`) kể cả khi chủ thể có quyền `XemDayDu` — dạng đầy đủ chỉ trả ở endpoint `Lay` và chỉ khi có quyền `XemDayDu` (`nhat-ky.md` ghi sự kiện).

*Kiểm chứng:* test tích hợp duyệt OpenAPI: schema phản hồi `200` của mọi operation `LayDanhSach…` tham chiếu schema `PagedResult` với đúng 4 thuộc tính trên; test tích hợp trang vượt quá nhận `200` và `danhSach` rỗng; test tích hợp của endpoint danh sách có dữ liệu cá nhân (danh sách tài khoản) với chủ thể có `XemDayDu`: giá trị trong danh sách vẫn ở dạng che.

## 6. Thân request

**API-11 (BẮT BUỘC) — Cấu hình System.Text.Json dùng chung cho host.**

| Tùy chọn | Giá trị | Lý do |
|---|---|---|
| `PropertyNamingPolicy` | `JsonNamingPolicy.CamelCase` | DT-API-05 |
| Enum | `JsonStringEnumConverter` không đổi kiểu chữ (chuỗi = tên thành viên) | DT-API-08 |
| `UnmappedMemberHandling` | `JsonUnmappedMemberHandling.Disallow` | Thuộc tính lạ → `400`; chặn mass assignment (gửi `laVaiTroHeThong` vào lệnh tạo) và lỗi gõ sai tên bị bỏ qua âm thầm |
| `RespectRequiredConstructorParameters`, `RespectNullableAnnotations` | `true` | Thiếu thuộc tính bắt buộc hoặc `null` cho thuộc tính không nullable → `400` thay vì giá trị mặc định âm thầm |
| `NumberHandling` | `JsonNumberHandling.Strict` | Không nhận số dạng chuỗi (`"page": "2"`) |
| `MaxDepth` | `32` | Giới hạn độ sâu lồng |
| `DefaultIgnoreCondition` | `JsonIgnoreCondition.Never` | Response luôn có đủ thuộc tính, giá trị rỗng là `null`; schema ổn định cho client |
| Bộ chuyển đổi thời điểm | `DateTimeOffset` theo API-19 | |

- Thân request JSON chỉ nhận `Content-Type: application/json` (có hoặc không có `charset=utf-8`); khác → `415`. `multipart/form-data` chỉ được nhận ở slice `TaiLen` và `Nhap`.
- Mọi thuộc tính chuỗi trong command/request có giới hạn độ dài tối đa trong validator, bằng đúng độ dài cột DB tương ứng (`csdl.md` CSDL-11); mọi thuộc tính mảng có số phần tử tối đa.
- Command/request không chứa thuộc tính do server quyết định: `id` của đối tượng mới, cột kiểm toán (`thoiDiemTao`, `taoBoiId`…), `daXoa`, `laVaiTroHeThong`, id của chủ thể hiện tại (DT-API-10). Id đối tượng mới do server sinh (UUID v7, `csdl.md` CSDL-04).

*Kiểm chứng:* test tích hợp: gửi thuộc tính lạ → `400`; gửi thiếu thuộc tính `required` → `400`; gửi `"page": "2"` trong thân → `400`; gửi `text/plain` → `415`; gửi JSON lồng 33 cấp → `400`; test reflection — mọi thuộc tính `string` của kiểu hậu tố `Command`/`Request` có rule `MaximumLength` trong validator tương ứng (đọc qua `IValidatorDescriptor`), mọi thuộc tính kiểu tập hợp có rule giới hạn số phần tử; test reflection — kiểu hậu tố `Command`/`Request` không có thuộc tính tên `Id` ở slice `Tao…`, không có thuộc tính trùng tên cột kiểm toán/xóa mềm.

## 7. Permission và xác thực trên endpoint

**API-12 (BẮT BUỘC) — Mọi endpoint khai báo quyền tường minh; mặc định từ chối.**
- Endpoint nghiệp vụ dưới `/api/` (trừ `cua-toi`) gọi `.RequireAuthorization(<hằng permission code>)` với đúng một hằng từ lớp `<TenModule>QuyenHan` (DT-QH-02, DT-QH-04). Tên policy = permission code, được `QuyenHanPolicyProvider` tạo động. Không truyền chuỗi literal.
- Endpoint `cua-toi` gọi `.RequireAuthorization()` không tham số kèm yêu cầu loại chủ thể `LoaiChuThe.NguoiDung` (DT-API-10).
- `AuthorizationOptions.FallbackPolicy` = yêu cầu chủ thể đã xác thực: endpoint quên khai báo vẫn bị chặn thay vì mở.
- `AllowAnonymous` chỉ được xuất hiện trên đúng các route sau: `/health/live`, `/health/ready`, endpoint OIDC `/connect/*` và `/.well-known/*` theo DT-API-07 (do OpenIddict quản lý), `/openapi/v1.json` và `/scalar` khi môi trường là `Development` (API-20), và các route dưới `/api/` của luồng ẩn danh do module DinhDanh khai báo tường minh trong **một** lớp hằng duy nhất (bước tương tác đăng nhập, quên/đặt lại mật khẩu qua liên kết — KTB-HOST-03 của `kien-truc-backend.md`; đường dẫn và tên slice chốt theo CH-09 của lộ trình). Mỗi route ẩn danh dưới `/api/` bắt buộc gắn chính sách rate limiting có tên riêng (theo địa chỉ IP **và** theo định danh người dùng nhập vào) và tuân yêu cầu "không để lộ sự tồn tại của tài khoản" ở API-07.
- Phạm vi dữ liệu kiểm tra trong handler (qua dịch vụ dùng chung của PhanQuyen): truy vấn danh sách lọc theo phạm vi; đối tượng chỉ định trên route nằm ngoài phạm vi trả `404` `HeThong.TaiNguyen.KhongTimThay`; request tham chiếu đơn vị/đối tượng ngoài phạm vi trong thân hoặc query trả `403` `HeThong.PhamViDuLieu.TuChoiTruyCap` (API-06).
- API không nhận cookie xác thực: trình duyệt không gọi thẳng API mà qua BFF (BFF đổi cookie thành access token). Vì vậy API **không** cấu hình CORS (mọi request cross-origin từ trình duyệt bị chặn theo mặc định) và không cần kiểm tra CSRF; kiểm tra CSRF (`X-CSRF-TOKEN`, DT-API-06) thuộc BFF.

❌ `.RequireAuthorization("PhanQuyen.VaiTro.Tao")` (chuỗi literal); ❌ `.RequireAuthorization(PhanQuyenQuyenHan.VaiTro.Tao, PhanQuyenQuyenHan.VaiTro.CapNhat)`; ❌ `.AllowAnonymous()` trên `/api/v1/phan-quyen/...` hoặc trên một route của DinhDanh không có trong lớp hằng route ẩn danh; ❌ `[Authorize(Roles = "QuanTriHeThong")]` (phân quyền theo vai trò thay vì permission).
*Kiểm chứng:* test DT-QH-04 (duyệt `EndpointDataSource`); test tích hợp — gọi mọi route dưới `/api/` (trừ route trong lớp hằng route ẩn danh của DinhDanh) không kèm token nhận `401` (duyệt tự động, tham số route điền UUID ngẫu nhiên); với mọi route không chứa `/cua-toi/` và không ẩn danh, gọi bằng chủ thể đã xác thực **không có** permission nào nhận `403` `HeThong.QuyenHan.TuChoiTruyCap`; test kiến trúc — `AllowAnonymous` metadata chỉ có trên route thuộc danh sách trên (so khớp nguyên văn với lớp hằng) và mọi route ẩn danh dưới `/api/` có metadata rate limiting với tên chính sách khác chính sách mặc định; test tích hợp phạm vi dữ liệu — chủ thể phạm vi `DonVi` gọi `GET`, `PUT`, `DELETE` trên đối tượng của đơn vị khác nhận `404` giống hệt đối tượng không tồn tại (trừ `traceId`, `correlationId`) và nhật ký an ninh có bản ghi `TuChoiTruyCap`; test tìm kiếm chuỗi — không có `Roles =` trong mã nguồn; test tích hợp gọi API bằng request có header `Origin` khác: phản hồi không có `Access-Control-Allow-Origin`.

## 8. Idempotency key

**API-13 (BẮT BUỘC) — Header `Idempotency-Key` cho thao tác tạo và thao tác có tác dụng phụ không lặp lại an toàn.**

Phạm vi bắt buộc — mọi endpoint `POST` có động từ đầu tên slice thuộc tập: `Tao`, `TaoLai`, `TaiLen`, `Nhap`, `Gui`, `GuiLai`, `ChayNgay`, `DatLaiMatKhau`, `DangKy`, `DoiMatKhau`. Lý do chọn tập này: gửi lại các request này sau khi mất kết nối sẽ tạo bản ghi trùng, gửi thông điệp hai lần, chạy tác vụ hai lần, hoặc (với `DoiMatKhau`) thất bại vì mật khẩu cũ đã đổi. Các hành động còn lại (`Khoa`, `ThuHoi`, `Gan`, `KhoiPhuc`…) tự an toàn khi lặp lại: lần thứ hai trả `409` với mã lỗi trạng thái (API-06), không gây thêm thay đổi; `Xuat` và `KiemTraToanVen` không thay đổi dữ liệu nghiệp vụ nên không cần.

Đặc tả (theo bản thảo IETF "The Idempotency-Key HTTP Header Field"):

1. **Định dạng**: UUID dạng chuỗi 36 ký tự chữ thường (`^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$`), do client sinh cho **mỗi ý định** thao tác (frontend: `crypto.randomUUID()` khi người dùng bấm nút, giữ nguyên khi tự động thử lại). Thiếu hoặc sai định dạng → `400` `HeThong.IdempotencyKey.KhongHopLe`.
2. **Phạm vi khóa**: bộ (`chu_the_id`, `loai_chu_the`, `idempotency_key`). Cùng giá trị khóa của hai chủ thể khác nhau là hai khóa khác nhau.
3. **Dấu vân tay request**: SHA-256 của chuỗi ghép phương thức HTTP, route template, giá trị tham số route, và thân request (với `multipart/form-data`: băm luồng nội dung tệp cùng các trường form). Không lưu thân request.
4. **Lưu trữ**: bản ghi idempotency lưu trong PostgreSQL, **trong cùng giao dịch DB** với thay đổi nghiệp vụ của handler (không dùng Redis/HybridCache cho việc này: giao dịch DB và Redis không nguyên tử, nếu tiến trình dừng giữa hai bước thì lần thử lại sẽ thực hiện thao tác lần hai). Bảng nằm trong schema của module sở hữu endpoint (`csdl.md` CSDL-20).
5. **Xử lý**:
   - Khóa chưa từng thấy → giữ chỗ khóa (insert trạng thái đang xử lý, giao dịch riêng, commit ngay) → thực thi handler → cập nhật bản ghi kèm mã trạng thái, header `Location`/`ETag` và thân phản hồi trong giao dịch nghiệp vụ.
   - Khóa đã hoàn tất, cùng dấu vân tay → trả lại **nguyên văn** mã trạng thái, header `Location`/`ETag`, thân đã lưu, thêm header `Idempotency-Replayed: true`; handler không chạy lại, không ghi nhật ký kiểm toán lần hai.
   - Khóa đã hoàn tất, khác dấu vân tay → `422` `HeThong.IdempotencyKey.ViPham`.
   - Khóa đang xử lý → `409` `HeThong.IdempotencyKey.XungDot`.
   - Handler trả lỗi `4xx` → lưu phản hồi lỗi như phản hồi thành công (lặp lại nhận cùng lỗi). Handler ném exception (`500`) → xóa bản ghi giữ chỗ để client thử lại được.
6. **Phản hồi chứa bí mật** (`TaoLai` recovery code, tạo API key, `DangKy` TOTP trả khóa bí mật): **không lưu thân**; lặp lại khóa đã hoàn tất trả `409` `HeThong.IdempotencyKey.XungDot` với `detail` hướng dẫn thực hiện lại thao tác bằng khóa mới. Bí mật chỉ xuất hiện đúng một lần trên đường truyền.
7. **Thời gian giữ**: 24 giờ kể từ khi tạo; tác vụ nền `DonDep` của module xóa bản ghi quá hạn. Thân phản hồi lưu tối đa 65 536 byte; slice có phản hồi lớn hơn phải trả `id` và để client gọi `Lay`.

❌ `POST /api/v1/phan-quyen/vai-tro` không có `Idempotency-Key` được chấp nhận; ❌ lưu khóa idempotency trong bộ nhớ tiến trình; ❌ phát lại thân phản hồi chứa recovery code.
*Kiểm chứng:* test tích hợp duyệt OpenAPI: mọi operation `POST` có động từ đầu thuộc tập trên khai báo header `Idempotency-Key` bắt buộc, operation khác không khai báo; test tích hợp dùng chung (theory trên các endpoint đó): gửi hai lần cùng khóa cùng thân → lần hai cùng mã/thân và có `Idempotency-Replayed: true`, DB chỉ có một bản ghi mới; khác thân → `422`; hai request song song cùng khóa → một thành công, một `409`; thiếu header → `400`; test tích hợp `TaoLaiRecoveryCodeCuaToi`: lặp lại khóa nhận `409`, bảng idempotency không chứa thân phản hồi.

## 9. Optimistic concurrency

**API-14 (BẮT BUỘC) — Concurrency token truyền bằng `ETag`/`If-Match`, không truyền trong thân JSON.**
Lý do: `ETag`/`If-Match` là cơ chế chuẩn của HTTP (RFC 9110 mục 8.8.3, 13.1.1) với mã lỗi chuẩn `412`/`428`; tách phiên bản khỏi dữ liệu nghiệp vụ nên DTO không mang trường kỹ thuật; frontend xử lý tập trung trong một interceptor. Vì vậy thuộc tính JSON `concurrencyToken` mà DT-API-06 cho phép **không được dùng** trong base.
- Giá trị: `ETag` mạnh (strong) dạng `"<giá trị ConcurrencyToken thập phân>"`, ví dụ `ETag: "40921"`, lấy từ cột hệ thống `xmin` (`csdl.md` CSDL-08). Không dùng ETag yếu (`W/"…"`) vì `If-Match` chỉ so khớp mạnh.
- Phiên bản phải đổi khi **bất kỳ** phần nào của aggregate thay đổi (kể cả bảng con): thay đổi bảng con buộc cập nhật `thoi_diem_cap_nhat` của bảng gốc để `xmin` của dòng gốc đổi (`csdl.md` CSDL-08).
*Kiểm chứng:* test tích hợp: `GET` một đối tượng có header `ETag` khớp `^"[0-9]+"$`; sửa một bảng con của aggregate (ví dụ `Gan` quyền hạn cho vai trò) rồi `GET` lại: `ETag` khác; test reflection — không DTO/command/request nào có thuộc tính tên `ConcurrencyToken`.

**API-15 (BẮT BUỘC) — Khi nào bắt buộc `If-Match`.**

| Thao tác trên khái niệm có `ConcurrencyToken` | `If-Match` | Thiếu | Không khớp |
|---|---|---|---|
| `CapNhat` (`PUT`) | bắt buộc | `428` `HeThong.ConcurrencyToken.KhongHopLe` | `412` `HeThong.ConcurrencyToken.XungDot` |
| `Xoa` (`DELETE` dạng 3) | bắt buộc | `428` | `412` |
| Hành động dạng 4 (`POST …/{id}/khoa`…) | tùy chọn; nếu có thì kiểm tra | — | `412` |
| `HuyGan` (`DELETE` dạng 6), `Gan` | không dùng (bảng nối thuần túy không có concurrency token) | — | — |

- So khớp thực hiện **trong câu lệnh `UPDATE` của EF** (điều kiện `xmin` trong `WHERE`), không đọc rồi so sánh ở mã ứng dụng; `DbUpdateConcurrencyException` được chuyển thành `412`.
- `If-Match: *` không được chấp nhận (`428`).
- Phản hồi `412` không trả trạng thái mới; client phải `GET` lại.

*Kiểm chứng:* test tích hợp dùng chung cho mọi endpoint `PUT` và `DELETE` dạng 3 (duyệt OpenAPI): thiếu `If-Match` → `428`; `If-Match` cũ → `412`; `If-Match: *` → `428`; hai `PUT` song song cùng `If-Match` → đúng một `200`, một `412`; OpenAPI khai báo header `If-Match` bắt buộc trên các operation đó.

## 10. Header kỹ thuật

**API-16 (BẮT BUỘC) — Tập header do ứng dụng đọc/ghi.** Tên theo DT-API-06, khai báo tập trung trong `HttpHeaderNames`.

| Header | Chiều | Quy tắc |
|---|---|---|
| `X-Correlation-Id` | request, response | API-17 |
| `Idempotency-Key` | request | API-13 |
| `Idempotency-Replayed` | response | `true` khi phát lại (API-13) |
| `If-Match` | request | API-15 |
| `ETag` | response | API-14 |
| `Location` | response | API-05 |
| `Retry-After` | response | API-06 (`429`) |
| `Deprecation`, `Sunset` | response | API-03 |
| `Cache-Control: no-store` | response | API-05 |

Header bảo mật trình duyệt (CSP, HSTS, `X-Content-Type-Options`…) do BFF đặt cho tài liệu HTML và do tài liệu quy tắc bảo mật quy định; API vẫn đặt `X-Content-Type-Options: nosniff` trên mọi response.
*Kiểm chứng:* test tìm kiếm chuỗi — chuỗi tên header tự đặt chỉ xuất hiện trong `HttpHeaderNames` (bổ sung `Idempotency-Replayed` vào danh sách của test DT-API-06); test tích hợp kiểm tra `X-Content-Type-Options: nosniff` trên response `200` và `4xx`.

**API-17 (BẮT BUỘC) — Correlation ID.**
1. Frontend sinh `X-Correlation-Id` (UUID, `crypto.randomUUID()`) cho mỗi thao tác người dùng và gửi tới BFF; BFF chuyển tiếp nguyên văn tới API. Client tích hợp (tài khoản dịch vụ) được gửi kèm.
2. Middleware `CorrelationIdMiddleware` (BuildingBlocks) đứng **đầu** pipeline của API và BFF: chấp nhận giá trị đến khi khớp regex UUID ở API-13 mục 1; thiếu hoặc không khớp thì **sinh mới** (không trả lỗi, không ghi giá trị không hợp lệ vào log để tránh chèn dữ liệu vào nhật ký).
3. Giá trị được: trả lại trong header response `X-Correlation-Id`; đặt vào scope log (`CorrelationId`) và vào thẻ (tag) của `Activity` hiện tại; ghi vào `correlationId` của ProblemDetails; ghi vào cột `correlation_id` của nhật ký kiểm toán/an ninh và của thông điệp outbox; truyền sang mọi lời gọi HTTP đi ra (qua `DelegatingHandler`) và sang tác vụ nền khởi phát từ request.
4. Correlation ID **không** thay thế trace id W3C (`traceparent`): trace id do OpenTelemetry quản lý để nối span; correlation id là mã nghiệp vụ người dùng đọc cho bộ phận hỗ trợ, ổn định qua nhiều request của cùng một thao tác.

*Kiểm chứng:* test tích hợp: gửi `X-Correlation-Id` hợp lệ → response trả đúng giá trị đó, bản ghi nhật ký kiểm toán do request tạo ra có `correlation_id` bằng giá trị đó; gửi `X-Correlation-Id: <script>` → response có UUID mới, log đã chụp không chứa chuỗi `<script>`; không gửi → response có UUID; test tích hợp BFF: header được chuyển tiếp nguyên văn tới API (WireMock.Net làm API giả).

## 11. Giới hạn kích thước request

**API-18 (BẮT BUỘC) — Giới hạn mặc định chặt, nới theo từng endpoint có lý do.**

| Giới hạn | Giá trị | Cấu hình |
|---|---|---|
| Thân request mặc định (mọi endpoint) | 1 048 576 byte (1 MiB) | `Kestrel:Limits:MaxRequestBodySize` trong appsettings (mặc định Kestrel là khoảng 28,6 MiB, quá rộng) |
| Thân request của slice `TaiLen` | bằng tham số hệ thống `TepTin.Tep.KichThuocToiDaByte` cộng phần đầu multipart 65 536 byte | metadata `IRequestSizeLimitMetadata` (ví dụ `RequestSizeLimitAttribute`) trên endpoint và `FormOptions.MultipartBodyLengthLimit` tương ứng |
| Thân request của slice `Nhap` | 10 485 760 byte (10 MiB) | metadata trên endpoint |
| Số tệp trong một request `TaiLen` | 1 | validator |
| Tổng kích thước header | 32 768 byte | `Kestrel:Limits:MaxRequestHeadersTotalSize` (giữ mặc định Kestrel) |
| Dòng request (URL) | 8 192 byte | `Kestrel:Limits:MaxRequestLineSize` (giữ mặc định Kestrel) |
| Độ sâu JSON | 32 | API-11 |
| Thời gian xử lý tối đa một request | 30 giây (trừ `TaiLen`, `Nhap`, `Xuat`: 300 giây) | request timeout middleware tích hợp (`AddRequestTimeouts`) |

- Vượt giới hạn thân → `413` `HeThong.Request.ViPhamKichThuocToiDa`; Kestrel từ chối khi đọc luồng, không đọc toàn bộ thân vào bộ nhớ trước khi kiểm tra.
- Endpoint nới giới hạn phải ghi lý do bằng chú thích ngay tại dòng khai báo metadata; giới hạn tại reverse proxy/BFF (YARP) phải bằng hoặc lớn hơn giới hạn của API để lỗi `413` có thân ProblemDetails do API sinh ra.
- Nội dung tệp không bao giờ được đọc toàn bộ vào `byte[]`/`MemoryStream`; xử lý bằng luồng tới kho đối tượng.

*Kiểm chứng:* test tích hợp: gửi thân 1 048 577 byte tới một endpoint `Tao…` → `413` có `code` đúng; gửi tệp vượt `KichThuocToiDaByte` tới `TaiLen` → `413`; gửi tệp vừa đúng giới hạn → `201`; test tích hợp request chạy quá thời gian (endpoint thử nghiệm chỉ có trong test) → bị hủy; review thủ công: mọi metadata nới giới hạn có chú thích lý do.

## 12. Thời điểm và ngày

**API-19 (BẮT BUỘC) — Thời điểm ISO 8601 UTC, ngày dạng lịch.**
- **Phản hồi:** mọi `DateTimeOffset` tuần tự hóa ở UTC, định dạng cố định `yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'` (6 chữ số thập phân = độ chính xác micro giây của `timestamptz`), ví dụ `"2026-11-28T03:15:07.123456Z"`. Bộ chuyển đổi mặc định của System.Text.Json xuất `+00:00` thay vì `Z` nên bắt buộc dùng bộ chuyển đổi dùng chung của BuildingBlocks.
- **Request:** chỉ nhận chuỗi ISO 8601 **có offset tường minh** (`Z` hoặc `±hh:mm`); server chuyển về UTC ngay khi đọc. Chuỗi không có offset (`"2026-11-28T10:00:00"`) → `400` `HeThong.Request.SaiDinhDang` (bộ chuyển đổi mặc định coi chuỗi này là giờ địa phương của máy chủ — nguồn lỗi lệch 7 giờ). Áp dụng cho cả thân JSON và query (`tuThoiDiem`, `denThoiDiem`).
- **Ngày lịch** (`DateOnly`, ví dụ `ngaySinh`): định dạng `yyyy-MM-dd`, không có giờ và múi giờ.
- **Thời lượng:** số nguyên có hậu tố đơn vị trong tên (`thoiGianTamKhoaPhut`), không dùng chuỗi `TimeSpan` (DT-CHUYEN-07).
- **Hiển thị giờ Việt Nam** (`Asia/Ho_Chi_Minh`, UTC+7) là việc của frontend (pipe `DinhDangThoiDiemPipe` dùng `date-fns`); API không bao giờ trả giờ địa phương và không nhận tham số múi giờ.
- Giờ hiện tại trong mã ứng dụng lấy từ `TimeProvider` (inject), không gọi `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now` trực tiếp.

*Kiểm chứng:* test DT-API-08 với regex siết lại `^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{6}Z$`; test tích hợp gửi `tuThoiDiem=2026-11-28T10:00:00` (không offset) → `400`, gửi `2026-11-28T10:00:00+07:00` → lọc đúng mốc `03:00:00Z`; BannedApiAnalyzers (`RS0030`) cấm `DateTime.Now`, `DateTime.UtcNow`, `DateTimeOffset.Now`, `DateTimeOffset.UtcNow` trong mã nguồn (không áp dụng cho project test).

## 13. OpenAPI

**API-20 (BẮT BUỘC) — Tài liệu OpenAPI chỉ bật ngoài production.**
- Sinh bằng `Microsoft.AspNetCore.OpenApi` (`AddOpenApi`, OpenAPI 3.1), một tài liệu cho mỗi phiên bản major: `/openapi/v1.json` (DT-API-07).
- `MapOpenApi()` chỉ được gọi khi môi trường là `Development` hoặc `Staging`; ở `Production` route không tồn tại (`404`). Scalar (`MapScalarApiReference`) chỉ ở `Development` (DT-API-07). Ở `Staging`, `/openapi/v1.json` yêu cầu chủ thể đã xác thực.
- Frontend sinh model từ tài liệu OpenAPI (DT-NG-04) bằng tệp xuất ra lúc build (`Microsoft.Extensions.ApiDescription.Server`), không phụ thuộc môi trường đang chạy.
- Nội dung bắt buộc của mỗi operation: `operationId` = tên slice, đúng một tag = tên module (DT-API-09); `summary` tiếng Việt có dấu mô tả use case; mọi tham số route/query/header (kể cả `Idempotency-Key`, `If-Match`) có `required` đúng; mọi mã trạng thái có thể trả (2xx theo API-05 và 4xx theo API-06 áp dụng cho endpoint đó, luôn có `401`, `403` cho endpoint không phải `cua-toi`) với schema `ProblemDetails` cho lỗi; security scheme bearer.
- Tài liệu OpenAPI không chứa ví dụ có dữ liệu thật, mật khẩu, token.

*Kiểm chứng:* test tích hợp với `ASPNETCORE_ENVIRONMENT=Production`: `GET /openapi/v1.json` và `GET /scalar` → `404`; với `Staging`: `/openapi/v1.json` không token → `401`, `/scalar` → `404`; test tích hợp đọc tài liệu: mọi operation có `summary` khác rỗng, có response `401` và `403` (trừ `cua-toi` chỉ cần `401`), mọi response 4xx tham chiếu schema ProblemDetails; CI kiểm tra tệp OpenAPI xuất lúc build trùng tài liệu runtime ở `Development`.

## 14. Kiểm chứng tự động (dựng ở giai đoạn 2)

| Quy tắc | Công cụ | Vị trí |
|---|---|---|
| Minimal API, cấu trúc lớp endpoint (API-01) | Test kiến trúc NetArchTest/ArchUnitNET + reflection | `BaseAuth.ArchitectureTests` |
| Phương thức HTTP, mã trạng thái, `Location`, `ETag`, `Cache-Control` (API-04, 05) | Test duyệt `EndpointDataSource` + OpenAPI; test chức năng từng slice | `BaseAuth.Api.IntegrationTests` |
| Bảng lỗi, ProblemDetails, không lộ chi tiết, validation (API-06, 07, 08) | Test reflection `*Errors`, `*Validator`; test tích hợp ở môi trường Production | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| Phân trang, sắp xếp, lọc, `PagedResult` (API-09, 10) | Unit test kiểu tham số dùng chung; test tích hợp dùng chung theo OpenAPI | `BaseAuth.BuildingBlocks.Application.UnitTests`, `BaseAuth.Api.IntegrationTests` |
| JSON (API-11) | Test tích hợp; test reflection validator | `BaseAuth.Api.IntegrationTests`, `BaseAuth.ArchitectureTests` |
| Permission, fallback, `AllowAnonymous`, CORS (API-12) | Test duyệt `EndpointDataSource`; test gọi không token/không quyền | `BaseAuth.Api.IntegrationTests` |
| Idempotency (API-13) | Test tích hợp dùng chung (Testcontainers PostgreSQL) | `BaseAuth.Api.IntegrationTests` |
| Concurrency (API-14, 15) | Test tích hợp dùng chung | `BaseAuth.Api.IntegrationTests` |
| Header, correlation ID (API-16, 17) | Test tìm kiếm chuỗi; test tích hợp API và BFF | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests` |
| Giới hạn kích thước, timeout (API-18) | Test tích hợp | `BaseAuth.Api.IntegrationTests` |
| Thời điểm (API-19) | Test tích hợp; BannedApiAnalyzers `RS0030` | `BaseAuth.Api.IntegrationTests`, `src/backend/BannedSymbols.txt` |
| OpenAPI theo môi trường (API-20) | Test tích hợp đa môi trường; job CI so sánh tài liệu | `BaseAuth.Api.IntegrationTests`, `.github/workflows/ci-backend.yml` |

Các tiêu chí thủ công (API-03 phân loại thay đổi phá vỡ, API-18 chú thích lý do nới giới hạn) nằm trong checklist review của PR.

## 15. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-28 | Đồng bộ với `kien-truc-backend.md`: đối tượng ngoài phạm vi dữ liệu chỉ định trên route trả `404` (API-06, API-12); cho phép route ẩn danh dưới `/api/` của luồng đăng nhập/quên mật khẩu theo KTB-HOST-03 kèm rate limiting riêng; `/openapi/v1.json` ẩn danh chỉ ở `Development`; tham chiếu mã quy tắc của `csdl.md`, `nhat-ky.md` | Chờ chủ dự án duyệt |
