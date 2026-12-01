# Quy ước đặt tên

Mã tài liệu: RULE-DAT-TEN · v2.3 (2026-12-01: `BuildingBlocks` → `Foundation`, DT-NET-03 (b), phạm vi kiểm chứng DT-NET-06; QD-034; DT-NET-03 (c), DT-KHAC-09 cho Foundation; QD-035) · Dự thảo chờ chủ dự án duyệt · Áp dụng: mã nguồn, DB, API, UI, cấu hình, CI. Từ điển khái niệm: [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md). Lý do: ADR 0016.

- Mã luật `DT-<NHÓM>-<SỐ>`. Mặc định BẮT BUỘC (vi phạm không merge); KHUYẾN NGHỊ ghi rõ (reviewer chấp nhận ngoại lệ nếu PR ghi lý do). Mỗi luật có tiêu chí kiểm chứng; công cụ tự động dựng ở giai đoạn 2, trước đó reviewer kiểm tay đúng tiêu chí. ADR quyết định cấu trúc, tài liệu này quyết định cách viết tên; mâu thuẫn: báo agent quản lý, không tự chọn.
- `<TenDuAn>` = PascalCase (repo này `BaseAuth`), `<maduan>` = chữ thường liền (`baseauth`). M = tập module (8 module hệ thống + module dự án).

## 1. Nguyên tắc nền

- **DT-NEN-01** Một khái niệm nghiệp vụ một tên duy nhất, ghi trong từ điển. Từ điển chỉ chứa KHÁI NIỆM NGHIỆP VỤ: thực thể, bảng, enum nghiệp vụ, permission, URL resource. Hai khái niệm khác nhau không chung một tên. Cấm tên Anh song song cho khái niệm đã có tên Việt (cặp cấm: `User`/`NguoiDung`, `Role`/`VaiTro`, `Permission`/`QuyenHan`, `Account`/`TaiKhoan`, `Organization`/`DonVi`, `Notification`/`ThongBao`, `Template`/`MauThongBao`, `AuditLog`/`NhatKyKiemToan`; đầy đủ trong từ điển).
  *Kiểm chứng thủ công:* mọi tên kiểu/bảng/cột/đoạn URL MỚI trong PR là định danh từ điển hoặc ghép từ điển + hậu tố/tiền tố kỹ thuật mà nghĩa ghép không trùng định danh đã có; không đạt nếu có định danh từ điển cùng nghĩa (vd `NguoiDungTaiKhoan` thay `TaiKhoan`).
- **DT-NEN-02** Khái niệm nghiệp vụ mới vào từ điển trước (commit đứng trước) khi dùng trong mã.
- **DT-NEN-03** Khái niệm nghiệp vụ: tiếng Việt không dấu. Kỹ thuật: tiếng Anh (DT-ANH-01). Tên kỹ thuật/phụ trợ (`DangTai`, `BangDuLieu`, interceptor, cờ, hàm tiện ích) đặt tự do theo quy ước này, không đăng ký từ điển.
- **DT-NEN-04** Không viết tắt tiếng Việt (`NguoiDung`, không `Nd`). Viết tắt Anh theo DT-CHUYEN-05.
- **DT-NEN-05** Chỉ ASCII theo regex từng loại; chữ có dấu chỉ ở chuỗi hiển thị, log, tài liệu, chú thích, mô tả test FE (DT-NG-09).
  - Định danh C# `^[A-Za-z_][A-Za-z0-9_]*$`; TypeScript `^[A-Za-z_][A-Za-z0-9_]*\$?$` (`$` cuối chỉ Observable); tệp backend `^[A-Za-z0-9]+(\.[A-Za-z0-9]+)*$`.
  - Tệp/thư mục frontend, `deploy/`, `.github/workflows/`: `^[a-z0-9]+(-[a-z0-9]+)*(\.[a-z0-9]+(-[a-z0-9]+)*)*$` (miễn tệp công cụ cố định: `.editorconfig`, `Directory.Build.props`…).
  - Đối tượng DB `^[a-z][a-z0-9_]*$`; đoạn URL `^[a-z0-9]+(-[a-z0-9]+)*$`. Permission/mã lỗi/tham số: DT-QH-01; mã tác vụ/flag/mẫu: DT-KHAC-04; khóa i18n: DT-I18N-02.
  *Kiểm chứng:* test duyệt mọi đường dẫn git dưới `src/`, `deploy/`, `.github/` theo regex của loại tệp.
- **DT-NEN-06** Cụm danh từ giữ thứ tự Việt, từ chính trước (`MauThongBao`, ❌ `ThongBaoMau`); động từ trước tân ngữ (`KhoaTaiKhoan`, ❌ `TaiKhoanKhoa`); hậu tố kỹ thuật Anh luôn sau (`MauThongBaoService`, `MatKhauHash`, `PhienDangNhapId`). Ngoại lệ: tiền tố `I`, `T`, `Add`/`Use`/`Map`, `Log`, `To`; thuật ngữ Anh chuẩn làm tân ngữ sau động từ/tính từ Việt (`ThuHoiApiKey`, `DaBatMfa`, `TaoLaiRecoveryCode`, `CoMalware`).
  *Kiểm chứng thủ công:* đạt khi không có từ Anh kỹ thuật (ngoài ngoại lệ) đứng trước token Việt trong cùng định danh.
- **DT-NEN-07** Cấm số nhiều Anh cho từ Việt (`VaiTros`). Tập hợp: tiền tố `DanhSach` (`DanhSachQuyenHan`).
- **DT-NEN-08** Test tự động chỉ kiểm: (1) tên entity, `DbSet`, bảng, permission code, đoạn route resource có trong từ điển; (2) không tồn tại tên Anh song song cho khái niệm có tên Việt (cặp cấm DT-NEN-01). Không kiểm theo âm tiết/token.
  *Kiểm chứng:* `TuDienThuatNguTests` trong `BaseAuth.ArchitectureTests`; reviewer kiểm tay từ đồng nghĩa ghép.

## 2. Ranh giới Việt / Anh

Phép thử, dừng ở "có" đầu: (1) tên do thư viện/framework đặt → giữ Anh; (2) thuật ngữ chuẩn/giao thức (OAuth, OIDC, HTTP, WebAuthn, TOTP) → Anh; (3) vai trò kỹ thuật → Anh; (4) thao tác mật mã/hạ tầng (`Hash`, `Cache`, `Outbox`, `Malware`) → Anh; (5) còn lại → Việt không dấu.

- **DT-ANH-01** Luôn Anh: hậu tố vai trò .NET (`Service`, `Repository`, `Handler`, `Command`, `Query`, `Validator`, `Endpoint`, `Request`, `Response`, `Dto`, `Mapper`, `Configuration`, `Options`, `Module`, `DbContext`, `Middleware`, `Policy`, `Requirement`, `Hub`, `Job`, `Exception`, `Errors`, `DomainEvent`, `IntegrationEvent`, `Tests`); lớp nền DDD (`Entity`, `AggregateRoot`, `ValueObject`, `Result`); hậu tố Angular (`Component`, `Directive`, `Pipe`, `Service`, `Store`, `Guard`, `Interceptor`, `Resolver`, `Routes`, `Model`); thuật ngữ giao thức/mật mã/hạ tầng (`Token`, `Client`, `Scope`, `Claim`, `Mfa`, `Totp`, `Passkey`, `Ldap`, `Sso`, `Cookie`, `Csrf`, `Url`, `Header`, `ETag`, `CorrelationId`, `IdempotencyKey`, `RateLimit`, `Hash`, `Salt`, `Encrypt`, `Signature`, `Key`, `Secret`, `Certificate`, `Malware`, `Migration`, `Seed`, `Outbox`, `Inbox`, `Cache`, `Queue`, `Retry`, `HealthCheck`, `FeatureFlag`, `ConcurrencyToken`, `Page`, `PageSize`, `Sort`); `Id`; kiểm thử (`Fixture`, `Fake`, `Stub`, `Mock`, `Builder`, `PageObject`, `Handlers`).
  Bổ sung: `Extensions`, `Filter`; OAuth/OIDC `AccessToken`, `RefreshToken`, `IdToken`, `ClientId`, `ClientSecret`, `GrantType`, `AuthorizationCode`, `Pkce`, `RedirectUri`, `Introspection`, `Revocation`, `Consent` (chỉ màn consent OIDC); xác thực `Otp`, `WebAuthn`, `Authenticator`, `RecoveryCode`, `Antiforgery`; HTTP `Http`, `Uri`, `ContentType`, `ProblemDetails`, `Cors`, `Csp`, `Nonce`, `UserAgent`; mật mã `Decrypt`, `Sign`, `Sha256`; hạ tầng `Bucket`, `ObjectKey`. ❌ `VaiTroDichVu`, `TaoVaiTroXuLy`, `ThucThe`, `MaKhoiPhuc`, `BanhQuy`, `XacThucHaiBuoc`, `ChuKySo`.
  Hậu tố bắt buộc theo kiểu nền (test kiến trúc): `DbContext`, `Validator`, `Exception`, `Configuration` (`IEntityTypeConfiguration<T>`), `Handler`, `Hub`, `Job`, `Middleware`, `Requirement`, `PolicyProvider`; `Migration` miễn (DT-NET-06).
- **DT-ANH-02** `PhienDangNhap` là thực thể nghiệp vụ (DinhDanh). `Session` chỉ cho hạ tầng (cookie BFF, `BffSessionStore`, `SessionOptions`, `/bff/session`). Cấm `Session`/`UserSession`/`LoginSession` làm tên entity/bảng/DTO/command/query; hạ tầng trỏ nghiệp vụ bằng `PhienDangNhapId`.
  *Kiểm chứng:* kiểu trong `*.Domain`, `*.Contracts`, `*.Application` không chứa token `Session`.
- **DT-ANH-03** Thao tác mật mã Anh (`FieldEncryption`, `Signature`); nghiệp vụ mật khẩu Việt (`MatKhau`, `ChinhSachMatKhau`, `LichSuMatKhau`, `DoiMatKhau`); `MatKhauHash` / cột `mat_khau_hash`. ❌ `MaHoaMatKhau`.
- **DT-ANH-04** `Email`, `Menu`, `Sms` là từ mượn một từ (`MucMenu`). ❌ `ThuDienTu`, `TrinhDon`.

## 3. Chuyển Việt có dấu → không dấu

- **DT-CHUYEN-01** Bỏ dấu: NFD → xóa U+0300–U+036F → `đ`→`d`, `Đ`→`D` → NFC; kết quả ASCII (`"Đơn vị và cấp dưới"` → `DonViVaCapDuoi`). Hàm dùng chung trong `BaseAuth.ArchitectureTests`, có unit test.
- **DT-CHUYEN-02** Mỗi âm tiết là một từ: Pascal `LichSuMatKhau`; camel `lichSuMatKhau`; snake `lich_su_mat_khau`; kebab `lich-su-mat-khau`. ❌ `Nguoidung`, `NGUOIDUNG`, `Nguoi_Dung`.
- **DT-CHUYEN-03** Từ mượn một từ: `Email` (không `EMail`), `Menu`, `Passkey`, `WebAuthn`.
- **DT-CHUYEN-04** Bỏ hư từ "của/các/những/cho/về" khi không đổi nghĩa; giữ "và/theo/bởi" (`DonViVaCapDuoi`, `LayTheoIdAsync`, `TaoBoiId`). Cụm cố định: `CuaToi`, `TraVe`.
- **DT-CHUYEN-05** Viết tắt Anh như một từ (chỉ hoa chữ đầu): `Id`, `Ip`, `Api`, `Mfa`, `Otp`, `Totp`, `Oidc`, `Jwt`, `Json`, `Http`, `Url`, `Uri`, `Sms`, `Smtp`, `Csrf`, `Cors`, `Csp`, `Pdf`, `Csv`, `Xlsx`, `Utc`, `Ldap`, `Sso`, `Bff`, `Ui`, `Sha256`, `S3`, `E2e`. ✅ `DiaChiIp`, `dia_chi_ip`; ❌ `DiaChiIP`, `APIKey`. Giữ nguyên thương hiệu/chuẩn: `OAuth`, `OpenIddict`, `WebAuthn`, `SignalR`, `PostgreSql`, `ETag`; tên thư viện đặt giữ nguyên.
- **DT-CHUYEN-06** Số bằng chữ số Ả Rập (`Sha256`); không bắt đầu bằng số.
- **DT-CHUYEN-07** Thời lượng/kích thước. Giá trị lưu DB/JSON/tham số hệ thống: `int`/`long`, tên kết thúc đơn vị `Giay`|`Phut`|`Gio`|`Ngay`|`Byte`, thuộc tính C# = cột (`ThoiGianTamKhoaPhut` ↔ `thoi_gian_tam_khoa_phut`); cấm `TimeSpan` ở đó. Chỉ trong bộ nhớ/`Options`: `TimeSpan`, không hậu tố đơn vị. Kích thước luôn byte.
  *Kiểm chứng:* reflection — không `TimeSpan` trong `*.Domain`, `*.Contracts`, kiểu `Command`/`Query`/`Request`/`Response`/`Dto`; số nguyên bắt đầu `ThoiGian`/`KichThuoc` phải kết thúc 1 trong 5 đơn vị (cả cột `thoi_gian_*`, `kich_thuoc_*`).
- **DT-CHUYEN-08** Thời điểm: `DateTimeOffset` UTC, tiền tố `ThoiDiem` (`ThoiDiemTao`, cột `thoi_diem_tao` `timestamptz`). Ngày: `DateOnly`, tiền tố `Ngay` (`date`). Thời lượng: `ThoiGian…`. Khoảng hiệu lực: `HieuLucTu`/`HieuLucDen` (`DateTimeOffset?`, ngoại lệ duy nhất). Cấm `DateTime`, `CreatedAt`, `NgayTao` cho mốc có giờ.
  *Kiểm chứng:* reflection — `DateTimeOffset(?)` bắt đầu `ThoiDiem` hoặc đúng `HieuLucTu`/`HieuLucDen`; `DateOnly` bắt đầu `Ngay`; `ThoiDiem…` phải là `DateTimeOffset(?)`.

## 4. Chống trộn ngôn ngữ, bọc thư viện

- **DT-TRON-01** Không dùng từ nghiệp vụ Anh trong định danh ta đặt (kiểu, thuộc tính, phương thức, bảng, cột, URL, khóa i18n): không `UserService` cạnh `NguoiDungService`, `RoleDto` cạnh `VaiTroDto`, bảng `users` cạnh `tai_khoan`. Từ cấm gồm cả `Department`, `Message`, `Setting`, `Category`, `Profile`, `Device`, `Tenant` (bảng từ cấm trong từ điển). Kiểm theo DT-NEN-08; tên thư viện kế thừa được miễn.
- **DT-TRON-02** Phần nghiệp vụ hoàn toàn Việt, phần kỹ thuật hoàn toàn Anh. ✅ `VaiTroRepository`, `LayDanhSachVaiTroQuery`. ❌ `RoleVaiTro`, `GetVaiTro`, `VaiTroList`, `CreateVaiTroCommand`, `NguoiDungInfo`. `Async` chỉ ở cuối tên phương thức.
  *Kiểm chứng:* reflection — token `Async` chỉ ở cuối tên phương thức.
- **DT-TRON-03** Phương thức/slice do ta đặt bắt đầu bằng động từ chuẩn của từ điển: `Tao`, `CapNhat`, `Xoa`, `Lay`, `LayDanhSach`, `Khoa`, `MoKhoa`… Cấm `Get/Create/Update/Delete/Find/Fetch/Load`. Ngoại lệ: (a) override/triển khai thư viện (`Handle`, `ExecuteAsync`, `Configure`, `InvokeAsync`, `OnModelCreating`, `Up`, `Down`); (b) `Add`/`Use`/`Map` đăng ký DI/pipeline; (c) `Log…` của `LoggerMessage`; (d) vòng đời test (`Dispose`, `InitializeAsync`); (e) `To…` chuyển đổi; (f) trả `bool` tiền tố `La`/`Co`/`Da`/`Duoc` (`CoQuyenHan`); (g) client SignalR tiền tố `Nhan` (`NhanThongDiep`).
  *Kiểm chứng:* reflection — phương thức public/internal do ta khai báo (không override/triển khai thư viện, không lớp test) và slice: token đầu = động từ chuẩn của từ điển (cụm dài nhất) hoặc ngoại lệ (b)–(g) đúng điều kiện.
- **DT-TRON-04** Kiểu thư viện (`IdentityUser`, `IdentityResult`, `OpenIddict*`, `ClaimsPrincipal`, `IFormFile`, `HttpContext`, Quartz/Hangfire…) chỉ ở `Infrastructure`/`Api` của module sở hữu và Foundation; cấm ở `*.Contracts`, integration event, DTO HTTP, `Domain` (trừ DT-TRON-05).
  *Kiểm chứng:* ArchUnitNET (KTB-TEST-01) — `*.Contracts`, `*.Domain` không phụ thuộc `Microsoft.AspNetCore.Identity` (trừ `BaseAuth.Modules.DinhDanh.Domain` cho `TaiKhoan`), `OpenIddict.*`, `Microsoft.AspNetCore.Http`, `Quartz`/`Hangfire`.
- **DT-TRON-05** Entity kế thừa lớp thư viện (`TaiKhoan : IdentityUser<Guid>`) giữ nguyên tên thành viên kế thừa (`UserName`, `Email`, `PhoneNumber`, `EmailConfirmed`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `AccessFailedCount`, `LockoutEnd`, `PasswordHash`…). Cấm thêm thuộc tính Việt trùng nghĩa trên cùng lớp (`TenDangNhap`, `SoDienThoai`) và cấm lưu cùng dữ liệu ở module khác. Tên Việt chỉ ở DTO/contract, ánh xạ bằng Mapperly (`TaiKhoanDto.TenDangNhap` ← `UserName`, `DaBatMfa` ← `TwoFactorEnabled`, `SoLanDangNhapSai` ← `AccessFailedCount`, `ThoiDiemHetTamKhoa` ← `LockoutEnd`).
  *Kiểm chứng:* reflection — không thuộc tính tự khai báo trùng tên Việt trên; model EF — không cột `so_dien_thoai`, `email` ngoài `dinh_danh.tai_khoan`.
- **DT-TRON-06** Adapter thư viện = khái niệm Việt (nếu có) + từ cuối tên interface bỏ `I`: `PhienDangNhapTicketStore : ITicketStore`, `ChinhSachMatKhauValidator : IPasswordValidator<TaiKhoan>`. Triển khai interface của ta chứa nguyên tên interface bỏ `I`. Thuần kỹ thuật: Anh hoàn toàn (`CorrelationIdMiddleware`).
  *Kiểm chứng:* reflection — lớp triển khai interface thư viện kết thúc bằng từ cuối tên interface; lớp triển khai interface của ta chứa nguyên tên interface bỏ `I`; reviewer kiểm tiền tố là khái niệm từ điển.
- **DT-TRON-07** Mã nghiệp vụ không đọc `ClaimsPrincipal`/`HttpContext.User`; dùng `IChuTheHienTai` (Foundation: `ChuTheId`, `LoaiChuThe`, `NguoiDungId`, `CoQuyenHan(string)`). Cấm `ICurrentUser`, `IUserContext`, `CurrentUser`.
  *Kiểm chứng:* `*.Domain`, `*.Application` không phụ thuộc `ClaimsPrincipal`, `HttpContext`, `IHttpContextAccessor`.

## 5. Backend .NET

- **DT-NET-01** Project/namespace/assembly bắt đầu `BaseAuth.` hoặc `<TenDuAn>.`:
  - Solution `<TenDuAn>.slnx` (`src/backend/BaseAuth.slnx`); Foundation `BaseAuth.Foundation.<Tang>`; module hệ thống (8) `BaseAuth.Modules.<TenModule>.<Tang>`; module dự án `<TenDuAn>.Modules.<TenModule>.<Tang>`; host `<TenDuAn>.{Api|Bff|AppHost|ServiceDefaults}`; test `<Project>.UnitTests`, `<Project>.IntegrationTests`, `<TenDuAn>.ArchitectureTests`.
  - `<Tang>` ∈ {`Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`}; thêm tầng phải sửa tài liệu này qua agent quản lý.
  - Thư mục = tên project: `src/backend/Foundation/<P>/`, `src/backend/Modules/<TenModule>/<P>/`, `src/backend/Hosts/<P>/`, test `src/backend/tests/<P>/<P>.csproj`.
  *Kiểm chứng:* test duyệt `.slnx`/`.csproj` theo regex `^(BaseAuth|<TenDuAn>)\.(Foundation\.(Domain|Application|Infrastructure|Contracts|Api)|Modules\.[A-Z][A-Za-z0-9]*\.(Domain|Application|Infrastructure|Contracts|Api)|Api|Bff|AppHost|ServiceDefaults)(\.(UnitTests|IntegrationTests))?$` hoặc `ArchitectureTests`; module thuộc M; assembly = project = namespace gốc.
- **DT-NET-02** Namespace = tên project + thư mục; file-scoped. `.editorconfig`: `dotnet_style_namespace_match_folder=true`, `IDE0130=error`, `csharp_style_namespace_declarations=file_scoped:error`, `IDE0161=error`; `Directory.Build.props` theo mục 13.
- **DT-NET-03** Thư mục C# PascalCase, tên Anh; cấm `Common`, `Helpers`, `Services`, `Utils`, `Adapters` và thư mục tên khái niệm (`Features/VaiTro/`).
  - (a) Project module (`*.Modules.*`) và host: chỉ 2 loại: (1) kỹ thuật `Features`, `Persistence`, `Configurations`, `Migrations`, `Endpoints`, `Jobs`; (2) slice trực tiếp dưới `Features/<Slice>/`. Kiểu `Domain`/`Contracts` module đặt ở gốc project.
  - (b) Ngoại lệ có chủ đích cho `BaseAuth.Foundation.*` (QD-034, ADR-0024): thư mục con theo tính năng kỹ thuật, đúng một cấp, chỉ thuộc danh sách cho phép **của từng project** ở `kien-truc-backend.md` KTB-CAU-03 (`Contracts` không thư mục con); thêm thư mục ngoài danh sách phải sửa KTB-CAU-03 và luật này bằng PR tài liệu trước. Lý do: Foundation không có slice, mỗi project gom nhiều tính năng kỹ thuật độc lập và đã vượt 40 tệp (`Api` 62, `Infrastructure` 42, `Application` 41 tại 2026-12-01).
  - (c) Project test (`*.UnitTests`, `*.IntegrationTests`; CH-51): chia thư mục theo tính năng tương ứng thư mục của project được test (`BaseAuth.Foundation.<Tang>.UnitTests`), `Modules/<TenModule>/` trong `*.IntegrationTests` module; không danh sách đóng; cấm `Common`, `Helpers`, `Utils`, `Services`. Chưa bắt buộc chuyển tệp hiện có khi project test < 15 tệp. Host (`BaseAuth.Api`, `BaseAuth.Bff`; CH-52): để phẳng khi < 25 tệp `.cs`; vượt thì sửa luật bằng PR tài liệu trước.
  *Kiểm chứng:* reflection — (a) mọi đoạn namespace sau tên project thuộc thư mục kỹ thuật hoặc là slice `S` có `<S>Command`/`<S>Query`; (b) KTB-AT-45 (thư mục và namespace Foundation theo danh sách từng project, một cấp).
- **DT-NET-04** Một kiểu cấp cao một tệp, tên tệp = tên kiểu (generic bỏ tham số). Meziantou `MA0048=error`.
- **DT-NET-09** Tên kiểu (kể cả lồng) không trùng đoạn namespace nào trong solution; vì vậy không kiểu `ThongBao`, `TepTin`, `TacVuNen` — thực thể chính là `ThongDiep`, `Tep`, `TacVu`.
  *Kiểm chứng:* reflection mọi assembly — `Type.Name` (bỏ `` `n ``) giao đoạn namespace = rỗng.
- **DT-NET-10** Dự án từ template: `<TenDuAn>` PascalCase không dấu (tham số `dotnet new`, có trong `tu-dien-thuat-ngu-du-an.md`).
  - GIỮ `BaseAuth`/`baseauth`: namespace/assembly/package `BaseAuth.Foundation.*` và 8 module hệ thống; `Meter`/`ActivitySource`, tiền tố instrument `baseauth.`, URN lỗi `urn:baseauth:loi:` của chúng; permission code, mã lỗi/tham số/tác vụ/flag/mẫu thông báo.
  - ĐỔI sang `<TenDuAn>`/`<maduan>`: solution, host, module nghiệp vụ, project test của dự án; `Meter`/`ActivitySource`/instrument/URN module nghiệp vụ; tên cookie; `InstanceName` bộ nhớ đệm Valkey (`<maduan>:`); tài nguyên Aspire/connection string (`<maduan>-db`); tên image và project compose.
  *Kiểm chứng:* test DT-NET-01 với `<TenDuAn>` đọc từ từ điển dự án; `Meter.Name`/`ActivitySource.Name` = namespace gốc assembly; thủ công: `dotnet new` với `DuAnThu`, mọi tên "đổi" mang `DuAnThu`/`duanthu`, mọi tên "giữ" vẫn `BaseAuth`.

### 5.1. Kiểu, thành viên, biến (`IDE1006=error`, `CA1715=error`)

- Lớp/record/struct: Pascal danh từ (`PhanCongVaiTro`). Interface `I`+Pascal. Generic `T`/`T`+Pascal Anh (`TEntity`).
- Phương thức: Pascal, động từ chuẩn đầu (DT-TRON-03); hậu tố `Async` khi trả `Task`/`ValueTask`; `CancellationToken` là tham số cuối tên `cancellationToken`.
- Thuộc tính: Pascal danh từ, không lặp tên kiểu chứa (`VaiTro.Ten`; ❌ `VaiTro.TenVaiTro`). Bool: tiền tố `La`/`Co`/`Da`/`Duoc`/`YeuCau` (`DaXoa`, `YeuCauMfa`).
- Trường private `_camelCase`; `static readonly`/`const` Pascal; biến/tham số camelCase, 1 ký tự chỉ khi phạm vi ≤ 1 dòng.
- Id kiểu mạnh `<KhaiNiem>Id` (`readonly record struct`). Khóa ngoại `<KhaiNiem>Id`; vai trò ngữ nghĩa `<VaiTroNguNghia>Id` (`DonViChaId`, `TaoBoiId`).
  *Kiểm chứng:* `.editorconfig` naming rules; review thủ công "không lặp tên kiểu chứa" và "biến 1 ký tự".

- **DT-NET-05** Enum: danh từ số ít Pascal (`PhamViDuLieu`); `[Flags]` đặt `DanhSach…`. Thành viên Pascal, gán số tường minh, không đổi số đã phát hành; cấm `None`/`Unknown` (dùng `KhongXacDinh = 0`). Lưu DB và JSON dạng chuỗi tên thành viên (DT-DB-09, DT-API-08); đổi tên thành viên là thay đổi phá vỡ, cần migration dữ liệu.
  *Kiểm chứng:* Roslynator `RCS1161=error`; reflection không `None`/`Unknown`; model EF có converter chuỗi (cột `text`); integration test JSON chuỗi.

### 5.2. Thành phần slice và vai trò kỹ thuật

`<Slice>` = động từ chuẩn + khái niệm (`TaoVaiTro`, `KhoaTaiKhoan`); tự phục vụ thêm `CuaToi` (DT-API-10).

- **DT-NET-06** Tên slice duy nhất toàn hệ thống (thư mục, namespace, `operationId`). Mẫu thành phần:
  - Command/Query `<Slice>Command`/`<Slice>Query` (query chỉ dùng `Lay`, `LayDanhSach`); `<Slice>Handler` (không `CommandHandler`), `<Slice>Validator`, `<Slice>Endpoint`.
  - HTTP `<Slice>Request` chỉ khi thân khác command; `<Slice>Response` chỉ cho command trả dữ liệu.
  - DTO `<KhaiNiem>Dto`, `<KhaiNiem>TomTatDto` (cấm `ViewModel`, `Info`, `Model`, `ListItemDto`); Mapper `<KhaiNiem>Mapper` (`ToDto`, `ToTomTatDto`).
  - Lỗi miền `<KhaiNiem>Errors` tĩnh (`VaiTroErrors.MaDaTonTai`, mã theo DT-KHAC-01); event `<KhaiNiem>Da<DongTu>DomainEvent` (`Da`/`DaDuoc`/`DaBi` + động từ chuẩn), `…IntegrationEvent` (trong `*.Contracts`).
  - Entity/Value object `<KhaiNiem>` không hậu tố; Repository `I<KhaiNiem>Repository` (chỉ aggregate root); `<TenModule>DbContext` (`DbSet<VaiTro> VaiTro`); `<KhaiNiem>Configuration`.
  - Migration: `KhoiTao` (đầu tiên của module); sau đó `<Tao|Xoa|DoiTen|ThayDoiKieu>Bang<KhaiNiem>` hoặc `…Cot<TenCot>Trong<KhaiNiem>` (cấm `Them`).
  - `<KhaiNiem>Service` (cấm `Manager`/`Helper`/`Util`), `<KhaiNiem>Options` (DT-KHAC-06; giá trị nghiệp vụ đổi lúc chạy dùng tham số hệ thống, không dùng Options); `<TenKyThuat>Middleware`; `QuyenHanRequirement`, `QuyenHanPolicyProvider` (tên policy = permission code); `<Slice>Job` (DT-KHAC-05); `<TenModule>Hub`, `I<TenModule>Client`; `<TenModule>Module`, `Add<TenModule>Module()`; `<TenModule>QuyenHan` (DT-QH-02).
  - Exception `<MoTa>Exception` (chỉ tình huống ngoại lệ; lỗi nghiệp vụ dùng `Result`/`LoiMien`). Log `Log<MoTaSuKien>`, tham số camelCase, placeholder template Pascal; nội dung log tiếng Việt có dấu được.
  *Kiểm chứng:* tên kiểu `Command`/`Query` không trùng; `operationId` trong `/openapi/v1.json` duy nhất và = tên slice (DT-API-09); test hậu tố (DT-ANH-01); `Handler`/`Validator`/`Endpoint`/`Request`/`Response` trong `*.Modules.*.Application` có `<Slice>Command|Query` cùng namespace (Foundation và host không có slice, nên kiểu kỹ thuật như `CorrelationIdDelegatingHandler`, `ThamSoLayDanhSachValidator` không thuộc kiểm tra này; QD-034); `Migration` khớp `^(Tao|Xoa|DoiTen|ThayDoiKieu)(Bang[A-Z][A-Za-z0-9]*|Cot[A-Z][A-Za-z0-9]*Trong[A-Z][A-Za-z0-9]*)$` hoặc `KhoiTao`; `<TenModule>DbContext` với module ∈ M; review: không cặp `Request`/`Command` cùng tập thuộc tính.
- **DT-NET-07** Test: lớp `<LopDuocTest>Tests`; phương thức `<HanhVi>_<DieuKien>_<KetQua>` Pascal Việt, điều kiện bắt đầu `Khi` (`TaoVaiTro_KhiMaDaTonTai_TraVeLoiMaDaTonTai`), regex `^[A-Z][A-Za-z0-9]*_Khi[A-Z][A-Za-z0-9]*_[A-Z][A-Za-z0-9]*$`; `<KhaiNiem>Builder`, `PostgreSqlFixture`. `src/backend/tests/.editorconfig`: `CA1707=none` + naming rule `word_separator = _`; `src/backend/.editorconfig` giữ `CA1707=error`. ❌ `Test1`, `Should_Return_Error_When_Code_Exists`, `TaoVaiTroTest`.
  *Kiểm chứng:* reflection assembly test — lớp chứa `[Fact]`/`[Theory]` kết thúc `Tests` và phần trước là tên kiểu tồn tại hoặc tên slice (integration test); tên phương thức khớp regex trên.
- **DT-NET-08 (KHUYẾN NGHỊ)** Không đặt tên theo kiểu dữ liệu (❌ `VaiTroList`, `DictQuyenHan`; ✅ `DanhSachVaiTro`, `QuyenHanTheoMa`). Review thủ công.

## 6. PostgreSQL

- **DT-DB-01** Mọi đối tượng DB snake_case ASCII `^[a-z][a-z0-9_]*$`, ≤ 63 byte, không ngoặc kép, không từ khóa SQL (`user`, `order`, `group`). Ngoại lệ: `__ef_migrations_history`. EF dùng `UseSnakeCaseNamingConvention()`.
  *Kiểm chứng:* test duyệt `IModel` mọi `DbContext`: regex, độ dài, từ khóa dành riêng.
- **DT-DB-02** Schema = module snake_case: `dinh_danh`, `phan_quyen`, `to_chuc`, `nhat_ky`, `cau_hinh`, `thong_bao`, `tep_tin`, `tac_vu_nen` (+ module dự án). Không bảng ứng dụng trong `public`. Lịch sử migration: `<schema>.__ef_migrations_history`.
- **DT-DB-03** Bảng = khái niệm snake_case số ít, có trong từ điển (`phan_quyen.vai_tro`, `thong_bao.thong_diep`, `tep_tin.tep`). ❌ `vai_tros`, `roles`, `tbl_vai_tro`. Bảng nối thuần (2 FK): `<bang_so_huu>_<bang_tham_chieu>` (`vai_tro_quyen_han`); bảng nối có nghĩa nghiệp vụ dùng tên riêng (`phan_cong_vai_tro`).
- **DT-DB-04** Cột:
  - Khóa chính `id` (`uuid`). Thuộc tính riêng không lặp tên bảng (`vai_tro.ma`).
  - Khóa ngoại/tham chiếu module khác (không FK xuyên schema): `<khai_niem>_id`; vai trò ngữ nghĩa `<vai_tro_ngu_nghia>_id` (`don_vi_cha_id`).
  - Chủ thể nhiều loại: cặp `chu_the_id` + `loai_chu_the`, kèm `ck_<bang>_loai_chu_the_hop_le`. Đa hình bản ghi nghiệp vụ: cặp `loai_doi_tuong` + `doi_tuong_id`.
  - Bool `la_`/`co_`/`da_`/`duoc_`/`yeu_cau_`; thời điểm `timestamptz` `thoi_diem_<su_kien>`; ngày `date` `ngay_<…>`; đếm `so_<…>`, `so_lan_<…>`; thời lượng/kích thước: số nguyên + đơn vị (DT-CHUYEN-07).
  - Kiểm toán chuẩn: `thoi_diem_tao`, `tao_boi_id`, `thoi_diem_cap_nhat`, `cap_nhat_boi_id`. Xóa mềm: `da_xoa`, `thoi_diem_xoa`, `xoa_boi_id`. Concurrency: cột hệ thống `xmin` → thuộc tính `ConcurrencyToken` (`uint`).
  - Cột Identity kế thừa snake_case tên thư viện (14 cột: `user_name`, `normalized_user_name`, `email`, `normalized_email`, `email_confirmed`, `password_hash`, `security_stamp`, `concurrency_stamp`, `phone_number`, `phone_number_confirmed`, `two_factor_enabled`, `lockout_end`, `lockout_enabled`, `access_failed_count`).
  *Kiểm chứng:* model EF — cột không bắt đầu bằng tên bảng; `timestamptz` bắt đầu `thoi_diem_` hoặc `hieu_luc_tu`/`hieu_luc_den`/`lockout_end`; `date` bắt đầu `ngay_`; `boolean` có 1 trong 5 tiền tố (trừ cột thư viện); `chu_the_id` đi cùng `loai_chu_the`, `doi_tuong_id` đi cùng `loai_doi_tuong`.
- **DT-DB-05** Khóa chính `pk_<bang>`; FK `fk_<bang>_<bang_tham_chieu>_<cot>`; chỉ mục (kể cả unique) `ix_<bang>_<cot>[_<cot>]`; check `ck_<bang>_<mo_ta>`; exclusion `ex_<bang>_<mo_ta>`; view `v_<mo_ta>`; hàm `fn_<mo_ta>`; trigger `trg_<bang>_<mo_ta>`; sequence `<bang>_<cot>_seq`. Chỉ mục Identity đổi thành `ix_tai_khoan_normalized_user_name`, `ix_tai_khoan_normalized_email`. Tên sinh ra > 63 byte: đặt tường minh bằng `HasDatabaseName`/`HasConstraintName`, rút `<bang_tham_chieu>`, ghi chú lý do.
  *Kiểm chứng:* model EF theo bảng; view/hàm/trigger/sequence bằng integration test đọc `pg_catalog` (Testcontainers).
- **DT-DB-06** Unique có xóa mềm vẫn theo `ix_…`, có bộ lọc `da_xoa = false`, không hậu tố riêng.
- **DT-DB-07** Bảng thư viện: entity ta kế thừa theo tên ta (`dinh_danh.tai_khoan`); bảng thư viện không kế thừa `<tien_to_thu_vien>_<entity_so_it>` trong schema module sở hữu (`dinh_danh.identity_user_claim`, `identity_user_login`, `identity_user_token`, `identity_user_passkey`, `openiddict_application`, `openiddict_authorization`, `openiddict_scope`, `openiddict_token`); bảng thư viện tự quản tên (outbox/inbox, Quartz/Hangfire, Data Protection keys) giữ tên thư viện, chỉ đặt schema về module sở hữu. Cấm bảng role của Identity (`AspNetRoles`, `identity_role*`): `DinhDanh` dùng `IdentityUserContext<TaiKhoan, Guid, …>`, vai trò thuộc `phan_quyen.vai_tro`.
  *Kiểm chứng:* model EF — không bảng chứa `role`; bảng ánh xạ kiểu thư viện đúng danh sách trên.
- **DT-DB-08** Bảng module chỉ nằm trong schema module đó.
  *Kiểm chứng:* schema bảng của `<TenModule>DbContext` = snake_case module; sau migration mọi bảng trong schema `x` thuộc đúng 1 `DbContext` module `x`.
- **DT-DB-09** Enum lưu `text` = tên thành viên Pascal (`'DonViVaCapDuoi'`), kèm `ck_<bang>_<cot>_hop_le` liệt kê giá trị hợp lệ.
  *Kiểm chứng:* model EF — cột `text` và check constraint đúng tập thành viên.

## 7. API HTTP

- **DT-API-01** Đường dẫn `/api/v{major}/{module}[/cua-toi]/{phần còn lại}`; `{phần còn lại}` là một trong (tối đa một cấp con): (1) `{khai-niem}`; (2) `{khai-niem}/{hanh-dong}`; (3) `{khai-niem}/{id}`; (4) `{khai-niem}/{id}/{hanh-dong}`; (5) `{khai-niem}/{khaiNiemId}/{khai-niem-con}`; (6) `…/{khai-niem-con}/{khaiNiemConId}`; (7) `{hanh-dong}` chỉ sau `cua-toi`. `{module}` kebab (`phan-quyen`); `{khai-niem}` kebab số ít từ cột "Đoạn URL" của từ điển; `{hanh-dong}` từ động từ chuẩn; version qua URL segment (Asp.Versioning).
  *Kiểm chứng:* integration test `EndpointDataSource`: route dưới `/api/` khớp `^/api/v[1-9][0-9]*/[a-z]+(-[a-z]+)*(/cua-toi)?(/[a-z0-9]+(-[a-z0-9]+)*(/\{(id|ma)\}(/[a-z0-9]+(-[a-z0-9]+)*)?|/\{[a-z][A-Za-z0-9]*Id\}/[a-z0-9]+(-[a-z0-9]+)*(/\{[a-z][A-Za-z0-9]*Id\})?|/[a-z0-9]+(-[a-z0-9]+)*)?)?$`; module ∈ M; đoạn resource tĩnh có trong từ điển hoặc là `cua-toi`.
- **DT-API-02** Động từ → HTTP (động từ ngoài bảng không có endpoint: `CachLy`, `DonDep`, `KhoiTao`, `DongBo` chạy nội bộ):
  - `LayDanhSach`, `Lay` (quyền `Xem`): `GET` dạng 1/5, dạng 3/6. `Tao` `POST` dạng 1; `CapNhat` `PUT` dạng 3; `Xoa` (xóa mềm) `DELETE` dạng 3. `KhoiPhuc`: `POST` dạng 4. `TaiXuong`: `GET` dạng 4.
  - `Gan`/`HuyGan` (bảng nối thuần): `POST` dạng 5 thân `{ "<khaiNiemCon>Id": "…" }` / `DELETE` dạng 6.
  - `TaiLen`, `Xuat`, `Nhap`, `KiemTraToanVen` (tập hợp): `POST` dạng 2.
  - `Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `DatLaiMatKhau`, `DatLaiMfa`, `Gui`, `GuiLai`, `DanhDauDaDoc`, `ChayNgay`, `RutLai` (một đối tượng): `POST` dạng 4.
  - `DangKy`, `HuyDangKy`, `TaoLai`, `XacNhan` (chỉ tự phục vụ): `POST` sau `cua-toi` dạng 2/4. `DoiMatKhau` (chỉ tự phục vụ): `POST` sau `cua-toi` dạng 7.
  - Bảng nối thuần chỉ thao tác qua `Gan`/`HuyGan` (slice `GanVaiTroQuyenHan`/`HuyGanVaiTroQuyenHan`; permission `PhanQuyen.VaiTroQuyenHan.Gan`/`.HuyGan`). Bảng nối có nghĩa riêng (`PhanCongVaiTro`) là resource riêng với `Tao`/`CapNhat`/`Xoa`/`LayDanhSach`.
  *Kiểm chứng:* integration test OpenAPI — động từ đầu `operationId` + (method, dạng) khớp trên; `{hanh-dong}` cuối = kebab của động từ đầu slice.
- **DT-API-03** Tham số route camelCase: `{id}` (dạng 3, 4); `{<khaiNiem>Id}` cha và `{<khaiNiemCon>Id}` con (dạng 5, 6); khái niệm không có Id (`TacVu`) dùng `{ma}`.
- **DT-API-04** Query camelCase; lọc dùng tên thuộc tính Việt (`donViId`); khoảng `tuThoiDiem`/`denThoiDiem` (`timestamptz`), `tuNgay`/`denNgay` (`date`). Kỹ thuật cố định: `page`, `pageSize`, `sort` (`-thoiDiemTao` giảm dần), `q`. ❌ `?trang=1`, `?don_vi_id=`.
- **DT-API-05** Thân JSON camelCase không dấu (`JsonNamingPolicy.CamelCase`); tham chiếu mang tên khái niệm (`vaiTroId`); ❌ `"Ma"`, `"ma_vai_tro"`, `"maVaiTro"`.
- **DT-API-06** Header tên chuẩn Anh: `X-Correlation-Id`, `Idempotency-Key`, `Idempotency-Replayed`, `If-Match`/`ETag`, `X-CSRF-TOKEN` (giá trị từ cookie `__Host-<maduan>-csrf`). Cấm header tiếng Việt. Concurrency token trong thân JSON: `concurrencyToken`. Tên header chỉ khai báo trong `HttpHeaderNames` (Foundation); FE `withXsrfConfiguration({ cookieName: '__Host-<maduan>-csrf', headerName: 'X-CSRF-TOKEN' })`.
- **DT-API-07** Route không bắt đầu `/api/` chỉ được thuộc: OIDC `/connect/authorize|token|userinfo|logout|revoke|introspect`, `/.well-known/openid-configuration`, `/.well-known/jwks`; BFF `/bff/login`, `/bff/logout`, `/bff/session`; `/health/live`, `/health/ready`; `/openapi/v1.json`; `/scalar` (chỉ Development); SignalR `/hubs/<module-kebab>`.
- **DT-API-08** Enum JSON là chuỗi tên thành viên; thời điểm ISO 8601 UTC hậu tố `Z` (`^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?Z$`).
- **DT-API-09** `operationId` = tên slice (`TaoVaiTro`); tag = tên module Pascal (`PhanQuyen`), đúng một tag ∈ M.
- **DT-API-10** Tự phục vụ dùng `cua-toi` ngay sau module (`GET /api/v1/dinh-danh/cua-toi/phien-dang-nhap`). Slice `<DongTu><KhaiNiem>CuaToi` hoặc `<DongTu>CuaToi` (`ThuHoiPhienDangNhapCuaToi`); endpoint quản trị tương ứng không có `CuaToi`. Chỉ yêu cầu xác thực và `LoaiChuThe.NguoiDung`, KHÔNG có permission code (DT-QH-04); handler lọc theo `IChuTheHienTai.NguoiDungId`; route/query/thân cấm chứa `taiKhoanId`, `nguoiDungId`, `chuTheId`.
  *Kiểm chứng:* route chứa `/cua-toi/` ⇔ `operationId` kết thúc `CuaToi`; không policy permission; test chức năng chủ thể A không đọc/sửa dữ liệu B.

## 8. Permission code

- **DT-QH-01** `<Module>.<KhaiNiem>.<HanhDong>` đúng 3 đoạn Pascal không dấu: `^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$`. Module ∈ M (không `HeThong`); KhaiNiem là khái niệm từ điển của module đó (bảng nối: `VaiTroQuyenHan`); HanhDong là động từ chuẩn. So sánh `Ordinal`; `phan_quyen.quyen_han.ma` unique. Mỗi hành động một quyền (cấm `QuanLy` gộp). Phạm vi dữ liệu nằm ở `PhanCongVaiTro`, không ở permission code.
- **DT-QH-02** Hằng: lớp tĩnh `<Module>QuyenHan` trong `*.Contracts`, lớp lồng = `<KhaiNiem>`, hằng = `<HanhDong>`, giá trị = ghép tên (`PhanQuyenQuyenHan.VaiTro.Tao = "PhanQuyen.VaiTro.Tao"`).
  *Kiểm chứng:* reflection mọi lớp `*QuyenHan`: regex, giá trị khớp tên lồng, không trùng.
- **DT-QH-03** Mã vai trò hệ thống Pascal không dấu từ từ điển: `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien`. Vai trò runtime: `^[A-Z][A-Za-z0-9]{1,63}$` (validator), không cần từ điển.
- **DT-QH-04** Mỗi endpoint nghiệp vụ yêu cầu đúng một permission code (policy = permission code), trừ `cua-toi` (DT-API-10).
  *Kiểm chứng:* route `/api/` không chứa `/cua-toi/` có đúng một policy khớp DT-QH-01 và tồn tại trong hằng `*QuyenHan`.

## 9. Các loại tên khác

- **DT-KHAC-01** Mã lỗi `<Module>.<KhaiNiem>.<MoTaLoi>` (regex DT-QH-01; đoạn 3 Việt Pascal). Lỗi xuyên suốt đoạn đầu `HeThong` (`HeThong.Request.KhongHopLe`, `HeThong.TaiNguyen.KhongTimThay`, `HeThong.ConcurrencyToken.XungDot`). ProblemDetails (RFC 9457): `code` = mã lỗi; `type` = `urn:<maduan>:loi:<MaLoi>` giữ nguyên kiểu chữ; thuộc tính khác `traceId`, `correlationId`, `errors`. ❌ `ROLE_CODE_EXISTS`, `PhanQuyen.MaDaTonTai`.
  *Kiểm chứng:* reflection `*Errors`: regex, đoạn đầu ∈ M ∪ {`HeThong`}, không trùng; integration test `code`/`type`.
- **DT-KHAC-02** Mã tham số hệ thống `<Module>.<KhaiNiem>.<TenThamSo>` theo DT-CHUYEN-07 (`NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `TepTin.Tep.KichThuocToiDaByte`); hằng ở lớp `<TenModule>ThamSoHeThong` trong `*.Contracts`.
- **DT-KHAC-03** Mã danh mục Pascal không dấu, có trong từ điển (`LoaiDonVi`, `ChucVu`); mã mục do người dùng nhập `^[A-Za-z0-9_.-]{1,64}$`.
- **DT-KHAC-04** Mã mẫu thông báo, mã tác vụ, feature flag: 2 đoạn `<Module>.<Ten>` `^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$`, đoạn đầu ∈ M. Mẫu thông báo `DinhDanh.DatLaiMatKhau` (hằng `<TenModule>MauThongBao`).
- **DT-KHAC-05** Mã tác vụ = `<Module>.<TenJob bỏ Job>` (`DinhDanh.DonDepPhienDangNhapHetHan`), hằng `MaTacVu` trên lớp job.
- **DT-KHAC-06** Cấu hình: `Modules:<TenModule>:<TenOptions bỏ Options>` (env `Modules__ThongBao__Smtp__Host`); `Foundation:<TenOptions bỏ Options>`; giữ Anh `Serilog`, `OpenTelemetry`, `RateLimiting`, `ConnectionStrings`, `FeatureManagement`, `Logging`, `AllowedHosts`, `Kestrel`. Tài nguyên Aspire/connection string kebab Anh: `postgres`, `<maduan>-db`, `valkey`, `mailpit`, `clamav`; kho đối tượng S3: `kho-doi-tuong` (kebab Việt không dấu, trung tính theo sản phẩm; QD-025, ADR-0013 QĐ 3).
- **DT-KHAC-07** Feature flag `<Module>.<TenTinhNang>` (`DinhDanh.DangNhapLdap`, `DinhDanh.Passkey`); hằng `<TenModule>FeatureFlag`; khóa `FeatureManagement` thuộc tập hằng.
- **DT-KHAC-08** Khóa cache `<module-kebab>:<khai-niem-kebab>:<gia-tri>`; tag `<module-kebab>:<khai-niem-kebab>`; tiền tố triển khai qua `InstanceName` bộ nhớ đệm Valkey (`<maduan>:`). Khóa chỉ tạo qua `CacheKey.Tao(module, khaiNiem, giaTri)` (Foundation); cấm khóa literal ngoài hàm này.
- **DT-KHAC-09** `Meter`/`ActivitySource` = namespace gốc module (Foundation: namespace gốc assembly `BaseAuth.Foundation.<Tang>`, đoạn module của instrument = `foundation`, ví dụ `baseauth.foundation.outbox_that_bai`, module phát gắn bằng tag; CH-53). Instrument `<maduan>.<module_snake>.<ten_snake>` (`baseauth.dinh_danh.dang_nhap_that_bai`), regex `^[a-z]+\.[a-z]+(_[a-z]+)*\.[a-z0-9]+(_[a-z0-9]+)*$`; `<maduan>` = `baseauth` cho Foundation và 8 module hệ thống; `foundation` là đoạn module hợp lệ duy nhất không thuộc tập M.
- **DT-KHAC-10** Claim tùy biến snake_case `^[a-z][a-z0-9_]*$` (`don_vi_id`, `loai_chu_the`), khai báo trong `ClaimNames` (Foundation); claim chuẩn giữ tên chuẩn.
- **DT-KHAC-11** Cookie `__Host-<maduan>-<ten>`, regex `^__Host-[a-z0-9]+-[a-z0-9.-]+$`, `<ten>` thuộc tập đóng: `bff`, `csrf`, `identity`, `identity-mfa`, `oidc-tuong-quan`, `oidc-nonce` (handler OIDC được thêm hậu tố sau dấu `.`); thuộc tính theo BM-PH-02 (`bff`: `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`).

## 10. Khóa i18n (Transloco)

- **DT-I18N-01** Ngôn ngữ `vi` (mặc định), `en`. Tệp chung `public/i18n/{vi,en}.json`; scope module `public/i18n/<module-kebab>/{vi,en}.json`, alias camelCase (`phanQuyen`). Không tệp khác.
- **DT-I18N-02** Mỗi khóa (kể cả alias) khớp đúng một regex; đoạn camelCase ASCII; `<nhom>` ∈ {`tieuDe`, `truong`, `hanhDong`, `thongBao`, `xacNhan`, `loi` (lỗi kiểm tra phía client, không có mã lỗi backend), `goiY`, `cot`, `trangThai`}; `N` = `(tieuDe|truong|hanhDong|thongBao|xacNhan|loi|goiY|cot|trangThai)`:
  - A1 `<scope>.<khaiNiem>.<nhom>.<muc>` (tệp scope): `^[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*\.N\.[a-z][a-zA-Z0-9]*$`; scope là alias module ∈ M.
  - A2 `chung.<nhom>.<muc>` (tệp chung): `^chung\.N\.[a-z][a-zA-Z0-9]*$`.
  - B1 `loi.<module>.<khaiNiem>.<moTaLoi>`: `^loi\.[a-z][a-zA-Z0-9]*(\.[a-z][a-zA-Z0-9]*){2}$`. B2 `quyenHan.<module>.<khaiNiem>.<hanhDong>`: `^quyenHan\.[a-z][a-zA-Z0-9]*(\.[a-z][a-zA-Z0-9]*){2}$`. B3 `giaTri.<tenEnum>.<thanhVien>`: `^giaTri\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*$`.
  - Họ B chỉ ở tệp chung; `chung`, `loi`, `quyenHan`, `giaTri` dành riêng. ✅ `phanQuyen.vaiTro.truong.ma`, `chung.hanhDong.luu`. ❌ `phanQuyen.vaiTro.Ten`, `chung.luu`, khóa là câu văn.
  *Kiểm chứng:* `src/frontend/src/i18n.spec.ts` (Vitest).
- **DT-I18N-03** Khóa họ B sinh từ mã, không đặt tay: chữ đầu mỗi đoạn viết thường (`PhanQuyen.VaiTro.MaDaTonTai` → `loi.phanQuyen.vaiTro.maDaTonTai`; `PhanQuyen.VaiTro.Tao` → `quyenHan.phanQuyen.vaiTro.tao`; `giaTri.phamViDuLieu.donViVaCapDuoi`). Build backend xuất `src/frontend/src/app/core/api/ma-loi-quyen-han-gia-tri.generated.json`; Vitest kiểm mỗi mục có khóa ở cả `vi.json`, `en.json` và ngược lại.
- **DT-I18N-04** `vi.json` và `en.json` cùng tập khóa; thiếu là lỗi.

## 11. Angular

- **DT-NG-01** Dùng hậu tố vai trò trong tên tệp và lớp (`app.component.ts`, `AppComponent`; giữ `app.config.ts`, `app.routes.ts`, `main.ts`, `index.html`, `styles.css`). Cấu hình `schematics` trong `angular.json`; `@angular-eslint/component-class-suffix`, `directive-class-suffix` = `error`. Hậu tố tệp ∈ {`.component`, `.directive`, `.pipe`, `.service`, `.store`, `.model`, `.guard`, `.interceptor`, `.resolver`, `.routes`, `.handlers`, `.generated`} (trừ `*.spec.ts`).
- **DT-NG-02** Thư mục kebab-case không dấu: `src/app/{core,shared,layout,features}`; `features/<module-kebab>/<khai-niem-kebab>/`; thư mục kiến trúc Anh (`core`, `shared`, `layout`, `features`, `components`, `ui`, `api`); cấp 1 dưới `src/app/` ∈ {`core`, `shared`, `layout`, `features`}, cấp 1 dưới `features/` = kebab của M. ✅ `features/phan-quyen/vai-tro/danh-sach-vai-tro/`.
- **DT-NG-03** Tệp → ký hiệu:
  - Component `danh-sach-vai-tro.component.ts` → `DanhSachVaiTroComponent`, selector `app-danh-sach-vai-tro`. Directive `co-quyen-han.directive.ts` → `CoQuyenHanDirective` (`[appCoQuyenHan]`); Pipe `dinh-dang-thoi-diem.pipe.ts` → `DinhDangThoiDiemPipe`.
  - Service `vai-tro-api.service.ts` → `VaiTroApiService` (gọi API). Store (@ngrx/signals) `vai-tro.store.ts` → `VaiTroStore`. Model `vai-tro.model.ts` → `VaiTroDto`, `VaiTroTomTatDto`, `TaoVaiTroCommand`.
  - Guard/Interceptor/Resolver (hàm): `co-quyen-han.guard.ts` → `coQuyenHanGuard`; `csrf.interceptor.ts` → `csrfInterceptor`; `vai-tro.resolver.ts` → `vaiTroResolver`. Routes `phan-quyen.routes.ts` → `export default` `Routes` (tên khi cần `phanQuyenRoutes`).
  - Component `features/`, `shared/`: tên = loại giao diện + khái niệm; loại ∈ {`DanhSach`, `ChiTiet`, `BieuMau`, `HopThoai`, `Trang`, `BoLoc`} (✅ `BieuMauVaiTroComponent`; ❌ `VaiTroFormComponent`, `VaiTroComponent`).
  - Component `layout/` đúng một trong: `KhungUngDungComponent`, `MenuDieuHuongComponent`, `DauTrangComponent`, `CuoiTrangComponent`, `DuongDanDieuHuongComponent`.
  - Thành phần thuần kỹ thuật đặt Anh (`correlationIdInterceptor`). Prefix selector `app`; `component-selector` (element, kebab) và `directive-selector` (attribute, camelCase) = `error`.
- **DT-NG-04** Kiểu DTO/command/query/request/response/enum FE sinh từ `/openapi/v1.json` vào `src/frontend/src/app/core/api/api.generated.ts` (không sửa tay). `*.model.ts` chỉ khai báo bí danh trùng tên schema (`export type VaiTroDto = Schemas['VaiTroDto'];`); generic dùng chung viết tay ở `core/api/paged-result.model.ts`. Không tiền tố `I`. Enum = union chuỗi cùng tên.
  *Kiểm chứng:* CI sinh lại, khác bản commit thì fail; export trong `*.model.ts` (trừ `paged-result.model.ts`) trùng schema OpenAPI; `@typescript-eslint/naming-convention` cấm `I`.
- **DT-NG-05** camelCase thuộc tính/phương thức/signal/input; signal không hậu tố `$`/`Signal`; Observable hậu tố `$`; output thì quá khứ không `on` (`daLuu`, `daHuy`; `no-output-on-prefix=error`); phương thức store/service dùng động từ chuẩn (`layDanhSach()`, `lay(id)`, `tao(command)`, `capNhat(id, request)`, `xoa(id)`); hằng nguyên thủy cấp module và `InjectionToken` `UPPER_SNAKE_CASE` không dấu (`SO_LAN_THU_LAI_TOI_DA`, `API_URL`).
- **DT-NG-06** Route kebab không dấu theo module/khái niệm (`/phan-quyen/vai-tro`, `/phan-quyen/vai-tro/tao`, `/phan-quyen/vai-tro/:vaiTroId/cap-nhat`, `/dinh-danh/cua-toi/phien-dang-nhap`); tham số `^:[a-z][A-Za-z0-9]*Id$`; công khai `/dang-nhap`, `/dang-xuat`, `/tu-choi-truy-cap`, `/khong-tim-thay`. Permission ở `data: { quyenHan: 'PhanQuyen.VaiTro.Xem' }` (có trong `ma-loi-quyen-han-gia-tri.generated.json`); `title` là khóa i18n. ❌ `/roles`, `/phanQuyen/vaiTro`, `/vai-tro/:id/edit`.
- **DT-NG-07** Lớp CSS tự viết kebab BEM theo component: `.<khoi>[__<phan-tu>][--<bien-the>]`, `<khoi>` = selector bỏ `app-` (`.danh-sach-vai-tro__bo-loc`); regex `^[a-z0-9]+(-[a-z0-9]+)*(__[a-z0-9]+(-[a-z0-9]+)*)?(--[a-z0-9]+(-[a-z0-9]+)*)?$`; không tên Anh nghiệp vụ.
- **DT-NG-08** Reactive forms: `FormGroup` chính tên `bieuMau`; tên control trùng nguyên văn thuộc tính camelCase của command/request gửi đi; `FormArray` tên `danhSach<KhaiNiem>`; `NonNullableFormBuilder` ở trường `private readonly formBuilder`. Kiểm thủ công: `bieuMau.getRawValue()` gán trực tiếp được cho kiểu command (TypeScript strict).
- **DT-NG-09** Test FE: `<ten-goc>.spec.ts` cạnh tệp; `describe('<KyHieuExport>')`; `it` tiếng Việt CÓ DẤU `^khi .+ thì .+$` (`vitest/valid-title`); e2e `e2e/<module-kebab>/<slice-kebab>.spec.ts`, `test.describe('<TenSlice>')`; page object `e2e/<module-kebab>/<loai-giao-dien>-<khai-niem>.page-object.ts` → `<LoaiGiaoDien><KhaiNiem>PageObject`; fixture `e2e/<ten-kebab>.fixture.ts` → `<ten>Fixture`; MSW `<khai-niem>.handlers.ts` → `<khaiNiem>Handlers`.
  *Kiểm chứng (DT-NG-01..09):* angular-eslint, `@typescript-eslint/naming-convention`, `src/frontend/scripts/kiem-tra-tu-dien.mjs` (lint-staged + CI): regex tên tệp/thư mục/route/CSS, tên tệp = kebab của lớp bỏ hậu tố, tên resource có trong từ điển (DT-NEN-08).

## 12. Triển khai và CI

- **DT-TK-01** `deploy/compose.yaml` + `compose.<moi-truong>.yaml` (`staging`|`production`; dev dùng Aspire). `name:` = `<maduan>`. Service kebab Anh: `api`, `bff`, `postgres`, `valkey`, `clamav`; kho đối tượng S3: `kho-doi-tuong` (QD-025). Cấm tên service/tài nguyên chứa `minio`, `seaweedfs`, `redis`. CI chạy `docker compose config` từng môi trường.
- **DT-TK-02** Image `ghcr.io/<chu-repo>/<maduan>-<service>` (`service` ∈ {`api`, `bff`}); tag SemVer không `v` (`1.2.0`) và `sha-<7 ký tự>`; cấm `latest` trong compose môi trường. Regex `^ghcr\.io/[a-z0-9-]+/[a-z0-9]+-(api|bff):([0-9]+\.[0-9]+\.[0-9]+|sha-[0-9a-f]{7})$`.
- **DT-TK-03** Workflow `.github/workflows/<muc-dich>.yml` kebab Anh (`ci-backend.yml`, `ci-frontend.yml`, `release.yml`); `name:`/id job Anh kebab; secret `UPPER_SNAKE_CASE` (`GHCR_TOKEN`). CI chạy `actionlint`.
- **DT-TK-04** Cấu hình .NET chỉ qua biến môi trường ánh xạ khóa bằng `__` (`Modules__ThongBao__Smtp__Host`, `ConnectionStrings__baseauth-db`); cho phép thêm `ASPNETCORE_ENVIRONMENT`, `ASPNETCORE_URLS`, `ASPNETCORE_HTTP_PORTS`; cấm biến tự đặt (`BASEAUTH_DB_PASSWORD`); image bên thứ ba giữ tên của nó. Regex `^(Modules|Foundation|ConnectionStrings|Serilog|OpenTelemetry|RateLimiting|FeatureManagement|Kestrel)__[A-Za-z0-9_.-]+$`.
- **DT-TK-05** Project test backend ở `src/backend/tests/<P>/<P>.csproj`; mọi project `*Tests` nằm dưới đó và mọi project dưới đó kết thúc `Tests`. FE: unit cạnh nguồn, e2e `src/frontend/e2e/`.

## 13. Kiểm chứng tự động và ngoại lệ

- Điều kiện chung .NET: `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`, Central Package Management. Mọi kiểm tra chạy ở mỗi PR, fail chặn merge.
- Công cụ: `.editorconfig` + `IDE1006`/`IDE0130`/`IDE0161`/`CA1715`/`MA0048`/`RCS1161`; `BaseAuth.ArchitectureTests` (từ điển DT-NEN-08, bỏ dấu, reflection, ArchUnitNET, `.slnx`, model EF); `BaseAuth.Api.IntegrationTests` (`EndpointDataSource`, `/openapi/v1.json`, `pg_catalog`); `BaseAuth.Bff.IntegrationTests` (cookie); `eslint.config.js`, `kiem-tra-tu-dien.mjs`, `i18n.spec.ts` (FE); job CI + `actionlint` (DT-TK).
- Tiêu chí thủ công trong checklist review PR: DT-NEN-01 (từ đồng nghĩa ghép), DT-NEN-06, DT-TRON-06 (tiền tố), DT-NG-08, DT-NET-08, "không lặp tên kiểu chứa", DT-KHAC-08.
- Ngoại lệ chỉ hợp lệ khi ghi vào bảng "Ngoại lệ đã duyệt" của từ điển, có lý do và người duyệt; không có ngoại lệ tạm thời. Reviewer từ chối `#pragma warning disable`, `[SuppressMessage]`, `eslint-disable` về đặt tên không có dòng ngoại lệ tương ứng.
