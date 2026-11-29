# Quy ước đặt tên

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-DAT-TEN |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Toàn bộ mã nguồn, cơ sở dữ liệu, API, giao diện, cấu hình, triển khai, CI, tài liệu kỹ thuật của base_auth và mọi dự án tạo từ template base_auth |
| Tài liệu đi kèm | [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md) — từ điển thuật ngữ bắt buộc (nguồn sự thật cho mọi tên nghiệp vụ và cho danh sách cụm được phép của âm tiết hạn chế) |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã dạng `DT-<NHÓM>-<SỐ>` để reviewer trích dẫn khi từ chối một thay đổi (ví dụ: "vi phạm DT-DB-04").
- **BẮT BUỘC**: vi phạm thì không được merge. **KHUYẾN NGHỊ**: reviewer được phép chấp nhận ngoại lệ nếu tác giả ghi lý do trong mô tả PR.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách kiểm tra đạt/không đạt: bằng công cụ tự động (analyzer, lint, test kiến trúc, test từ điển) hoặc bằng review thủ công với tiêu chí đạt/không đạt nêu rõ. Công cụ tự động được dựng ở giai đoạn 2 (tổng hợp ở mục 15); trước khi công cụ có, reviewer kiểm tra thủ công theo đúng tiêu chí đó.
- Ký hiệu trong ví dụ: ✅ = đúng, ❌ = sai.
- Khi tài liệu này và tài liệu kiến trúc (ADR) mâu thuẫn: ADR quyết định **cấu trúc** (có những project/tầng/bảng nào, thành phần đặt ở project nào); tài liệu này quyết định **cách viết tên** của những thứ đó. Mâu thuẫn phải được báo cho agent quản lý để sửa một trong hai tài liệu, không tự chọn. Mọi giá trị tên trong tài liệu này đã được chốt; không có tên nào "chờ ADR quyết định".
- Trong tài liệu, `<TenDuAn>` là tên gốc PascalCase của dự án và `<maduan>` là mã dự án chữ thường (DT-NET-10). Trong chính repo base_auth: `<TenDuAn>` = `BaseAuth`, `<maduan>` = `baseauth`.

## 1. Nguyên tắc nền

**DT-NEN-01 (BẮT BUỘC) — Một khái niệm, một tên.** Mỗi khái niệm nghiệp vụ có đúng một định danh gốc, được ghi trong `tu-dien-thuat-ngu.md`. Cùng một khái niệm không được có hai tên (không vừa `NguoiDung` vừa `NguoiSuDung`, không vừa `QuyenHan` vừa `Quyen`, không vừa `HoSoNguoiDung` vừa `ThongTinNguoiDung`). Hai khái niệm khác nhau không được dùng chung một tên.
*Kiểm chứng:* (1) tự động — test từ điển (từ điển mục 9.3 bước A–D): token lạ, từ cấm, âm tiết hạn chế ngoài cụm, định danh dùng sai ngữ cảnh đều làm test đỏ; (2) **thủ công, bắt buộc** — test không phát hiện được từ đồng nghĩa ghép hoàn toàn từ token hợp lệ (ví dụ `NguoiDungTaiKhoan` thay cho `TaiKhoan`). Reviewer kiểm tra: mọi tên kiểu, bảng, cột, đoạn URL **mới** trong PR phải là một định danh code của từ điển, hoặc là ghép của định danh từ điển với hậu tố/tiền tố kỹ thuật và từ bổ trợ (từ điển mục 3.12) mà nghĩa ghép không trùng một định danh đã có. Không đạt nếu tìm được định danh từ điển cùng nghĩa.

**DT-NEN-02 (BẮT BUỘC) — Thuật ngữ mới phải vào từ điển trước khi dùng.** Không agent/dev nào được đặt tên nghiệp vụ mới trong mã nếu thuật ngữ chưa có trong từ điển. Quy trình thêm thuật ngữ nằm ở mục 6 của `tu-dien-thuat-ngu.md`.
*Kiểm chứng:* test từ điển thất bại khi gặp token lạ; reviewer kiểm tra thay đổi từ điển nằm ở commit đứng trước commit dùng thuật ngữ (từ điển mục 6 bước 3).

**DT-NEN-03 (BẮT BUỘC) — Khái niệm nghiệp vụ dùng tiếng Việt không dấu; khái niệm kỹ thuật dùng tiếng Anh.** Ranh giới được định nghĩa chính xác ở mục 2.
*Kiểm chứng:* test từ điển — token tiếng Anh không thuộc danh sách trắng (từ điển mục 4) là token lạ; từ nghiệp vụ tiếng Anh nằm trong bảng từ cấm (từ điển mục 8). Reviewer áp dụng phép thử 2.1 cho mọi từ tiếng Anh **mới** đề xuất thêm vào danh sách trắng.

**DT-NEN-04 (BẮT BUỘC) — Không viết tắt tiếng Việt.** Viết đủ từng âm tiết: `NguoiDung`, không `Nd`, `ND`, `NgDung`; `DonVi`, không `DV`. Chỉ được dùng các từ viết tắt tiếng Anh nằm trong danh sách ở DT-CHUYEN-05.
*Kiểm chứng:* test từ điển (token `Nd`, `Dv`, `Ng`… không có trong từ điển → thất bại).

**DT-NEN-05 (BẮT BUỘC) — Chỉ dùng ký tự ASCII theo đúng tập của từng loại định danh.** Chữ có dấu chỉ xuất hiện trong chuỗi hiển thị (resource i18n, thông điệp log, tài liệu, chú thích mã, mô tả test Vitest/Playwright theo DT-NG-09).

| Loại định danh | Regex (toàn chuỗi) |
|---|---|
| Định danh C# (kiểu, thành viên, namespace từng đoạn, biến) | `^[A-Za-z_][A-Za-z0-9_]*$` (kiểu chữ cụ thể theo mục 6.2) |
| Định danh TypeScript | `^[A-Za-z_][A-Za-z0-9_]*\$?$` — ký tự `$` chỉ được ở cuối, chỉ cho Observable (DT-NG-05) |
| Tên tệp backend (`.cs`, `.csproj`, `.slnx`, `.props`, `.targets`) | `^[A-Za-z0-9]+(\.[A-Za-z0-9]+)*$` |
| Tên tệp/thư mục frontend, `deploy/`, `.github/workflows/` | `^[a-z0-9]+(-[a-z0-9]+)*(\.[a-z0-9]+(-[a-z0-9]+)*)*$` (ngoại lệ tệp cấu hình công cụ có tên cố định do công cụ quy định, ví dụ `.editorconfig`, `.prettierrc`, `Directory.Build.props`, `Directory.Packages.props`) |
| Đối tượng DB | `^[a-z][a-z0-9_]*$` (DT-DB-01) |
| Đoạn URL | `^[a-z0-9]+(-[a-z0-9]+)*$` hoặc tham số route theo DT-API-03 |
| Permission code, mã lỗi, mã tham số | regex ở DT-QH-01 |
| Mã tác vụ, feature flag, mã mẫu thông báo | regex ở DT-KHAC-04 |
| Khóa i18n | regex ở DT-I18N-02 |

*Kiểm chứng:* test duyệt mọi đường dẫn tệp được git theo dõi dưới `src/`, `deploy/`, `.github/` theo regex của loại tệp; test từ điển kiểm tra regex của từng loại định danh khi quét (từ điển mục 9.4, 9.5).

**DT-NEN-06 (BẮT BUỘC) — Thứ tự từ theo ngữ pháp tiếng Việt, hậu tố kỹ thuật đặt cuối.** Cụm danh từ giữ thứ tự tiếng Việt (từ chính đứng trước): `MauThongBao` (mẫu thông báo), không `ThongBaoMau`. Hành động đặt động từ trước tân ngữ: `KhoaTaiKhoan`, không `TaiKhoanKhoa`. Từ tiếng Anh kỹ thuật ghép với khái niệm tiếng Việt **luôn đứng sau** khái niệm: `MauThongBaoService`, `KhoaTaiKhoanHandler`, `MatKhauHash`, `BanGhiTruocHash`, `PhienDangNhapId`. Ngoại lệ duy nhất: tiền tố interface `I`, tiền tố generic `T`, tiền tố phương thức đăng ký `Add`/`Use`/`Map`, tiền tố `Log` của `LoggerMessage`, tiền tố chuyển đổi `To` (DT-TRON-03); và thuật ngữ tiếng Anh chuẩn đứng **sau** động từ/tính từ tiếng Việt khi chính nó là tân ngữ (`ThuHoiApiKey`, `DaBatMfa`, `TaoLaiRecoveryCode`, `CoMalware`).
*Kiểm chứng:* thủ công — tên cụm phải trùng nguyên văn cột "Định danh code" của từ điển; đạt khi không có từ tiếng Anh kỹ thuật nào (ngoài các ngoại lệ trên) đứng trước một token tiếng Việt trong cùng định danh. Tự động một phần — test từ điển bước D phát hiện cụm đảo thứ tự khi cụm đảo không có trong từ điển (`ThongBaoMau` → token `Mau` không nằm trong cụm `MauThongBao`/`BieuMau` → lỗi bước C).

**DT-NEN-07 (BẮT BUỘC) — Không thêm hậu tố số nhiều tiếng Anh vào từ tiếng Việt.** Cấm `VaiTros`, `NguoiDungs`, `vai_tros`. Tập hợp dùng tiền tố `DanhSach` khi cần phân biệt với phần tử đơn: `DanhSachQuyenHan`, `danhSachVaiTro`.
*Kiểm chứng:* test từ điển (token `Tros`, `Dungs` không có trong từ điển).

## 2. Ranh giới tiếng Việt / tiếng Anh

### 2.1. Phép thử quyết định

Với mỗi từ cần đặt tên, áp dụng **theo thứ tự**, dừng ở câu trả lời "có" đầu tiên:

1. Từ đó là tên do **thư viện/framework/ngôn ngữ** đặt ra (kiểu, phương thức, thuộc tính, tên bảng mặc định của thư viện) mà ta dùng lại hoặc kế thừa? → **giữ nguyên tiếng Anh, giữ nguyên cách viết của thư viện** (`IdentityUser.UserName`, `DbContext`, `ITicketStore`, `IFormFile`).
2. Từ đó là thuật ngữ do **chuẩn/giao thức** định nghĩa (RFC, W3C, OAuth 2.x, OIDC, HTTP, WebAuthn, TOTP, NIST)? → **tiếng Anh** (`Token`, `Scope`, `Client`, `Claim`, `Passkey`, `Totp`, `Mfa`, `Cookie`, `ContentType`, `RecoveryCode`).
3. Từ đó là **vai trò kỹ thuật** của một thành phần trong kiến trúc (hậu tố/tiền tố mô tả "nó là loại gì" về mặt kỹ thuật)? → **tiếng Anh** (`Service`, `Repository`, `Handler`, `Endpoint`, `Middleware`, `Validator`, `Dto`, `Store`, `Component`).
4. Từ đó là **thao tác kỹ thuật/mật mã/an ninh/hạ tầng** không mang nghĩa nghiệp vụ riêng (băm, mã hóa, ký, nén, bộ đệm, hàng đợi, outbox, retry, malware)? → **tiếng Anh** (`Hash`, `Encrypt`, `Signature`, `Cache`, `Outbox`, `Retry`, `Malware`).
5. Còn lại — từ mô tả **khái niệm, dữ liệu, hành động mà người dùng nghiệp vụ/quản trị viên nhìn thấy hoặc nói tới** (tài khoản, vai trò, đơn vị, khóa tài khoản, mẫu thông báo) → **tiếng Việt không dấu**, lấy từ từ điển.

Danh sách đầy đủ các từ tiếng Anh được phép nằm ở mục 4 của `tu-dien-thuat-ngu.md` ("Danh sách trắng tiếng Anh"). Từ tiếng Anh không có trong danh sách trắng thì không được dùng trong định danh của dự án (trừ tên kế thừa từ thư viện theo bước 1).

### 2.2. Nhóm BẮT BUỘC giữ tiếng Anh

**DT-ANH-01 (BẮT BUỘC) — Các nhóm từ dưới đây luôn viết tiếng Anh.**

| Nhóm | Ví dụ bắt buộc dùng | Ví dụ sai |
|---|---|---|
| Hậu tố vai trò kỹ thuật .NET | `Service`, `Repository`, `Handler`, `Command`, `Query`, `Validator`, `Endpoint`, `Request`, `Response`, `Dto`, `Mapper`, `Configuration`, `Options`, `Extensions`, `Module`, `DbContext`, `Middleware`, `Filter`, `Policy`, `Requirement`, `Hub`, `Job`, `Exception`, `Errors`, `DomainEvent`, `IntegrationEvent`, `Tests` | `VaiTroDichVu`, `TaoVaiTroXuLy`, `NguoiDungKhoLuu` |
| Lớp nền DDD/Clean Architecture | `Entity`, `AggregateRoot`, `ValueObject`, `DomainEvent`, `Result`, `Error` | `ThucThe`, `GocTongHop`, `DoiTuongGiaTri`, `KetQuaXuLy` (khi là kiểu `Result`) |
| Hậu tố vai trò kỹ thuật Angular | `Component`, `Directive`, `Pipe`, `Service`, `Store`, `Guard`, `Interceptor`, `Resolver`, `Routes`, `Model` (tên tệp `.model.ts`) | `DanhSachVaiTroThanhPhan` |
| Giao thức OAuth 2.x / OIDC | `Token`, `AccessToken`, `RefreshToken`, `IdToken`, `Client`, `ClientId`, `ClientSecret`, `Scope`, `Claim`, `GrantType`, `AuthorizationCode`, `Pkce`, `RedirectUri`, `Introspection`, `Revocation`, `Consent` (chỉ khi là màn hình consent của OIDC) | `MaThongBaoTruyCap`, `PhamVi` (cho OAuth scope) |
| Xác thực | `Mfa`, `Totp`, `Otp`, `Passkey`, `WebAuthn`, `Authenticator`, `RecoveryCode`, `Ldap`, `Sso`, `Cookie`, `Session` (chỉ hạ tầng, xem DT-ANH-02), `Csrf`, `Antiforgery` | `XacThucHaiBuoc`, `BanhQuy`, `MaKhoiPhuc` |
| HTTP/Web | `Http`, `Url`, `Uri`, `Header`, `ContentType`, `ProblemDetails`, `ETag`, `Cors`, `Csp`, `Nonce`, `CorrelationId`, `IdempotencyKey`, `RateLimit`, `UserAgent` | `MaTuongQuan`, `KhoaLuyDang` |
| Mật mã, an ninh | `Hash`, `Salt`, `Encrypt`, `Decrypt`, `Signature`, `Sign`, `Key` (khóa mật mã), `Secret`, `Certificate`, `Sha256`, `Malware` | `MaHoa`, `ChuKy` (cho chữ ký số), `Bam`, `MaDoc` |
| Hạ tầng/dữ liệu kỹ thuật | `Migration`, `Seed`, `Outbox`, `Inbox`, `Cache`, `Queue`, `Retry`, `Bucket`, `ObjectKey`, `HealthCheck`, `FeatureFlag`, `ConcurrencyToken`, `Page`, `PageSize`, `Sort` | `DiChuyenDuLieu`, `BoDem` |
| Định danh kỹ thuật | `Id` (khóa định danh kỹ thuật, kiểu `Guid`) | `MaDinhDanh` (khi ý là khóa chính kỹ thuật) |
| Kiểm thử | `Tests`, `Fixture`, `Fake`, `Stub`, `Mock`, `Builder`, `PageObject`, `Handlers` (MSW) | `KiemThuVaiTro` (làm tên lớp test) |

*Kiểm chứng:* (1) test từ điển — các từ ở cột "Ví dụ sai" chứa token không có trong từ điển hoặc nằm trong bảng từ cấm; (2) test kiến trúc hậu tố bắt buộc — kiểu kế thừa/triển khai kiểu nền phải có hậu tố tương ứng:

| Kiểu kế thừa/triển khai | Hậu tố bắt buộc |
|---|---|
| `DbContext` | `DbContext` |
| `AbstractValidator<T>` (FluentValidation) | `Validator` |
| `Exception` | `Exception` |
| `IEntityTypeConfiguration<T>` | `Configuration` |
| handler của thư viện mediator (`ICommandHandler<,>`, `IQueryHandler<,>`, `INotificationHandler<>` hoặc tương đương của thư viện ADR chọn) | `Handler` |
| `Hub` / `Hub<T>` (SignalR) | `Hub` |
| interface job của thư viện lập lịch (`IJob` của Quartz.NET hoặc lớp job của Hangfire) | `Job` |
| `IMiddleware` hoặc lớp có phương thức `InvokeAsync(HttpContext…)` đăng ký bằng `UseMiddleware` | `Middleware` |
| `IAuthorizationRequirement` | `Requirement` |
| `IAuthorizationPolicyProvider` | `PolicyProvider` |
| `Microsoft.EntityFrameworkCore.Migrations.Migration` | (miễn — tên migration theo mục 6.3) |

**DT-ANH-02 (BẮT BUỘC) — `Session` và `PhienDangNhap` không thay thế nhau.** `PhienDangNhap` là thực thể nghiệp vụ của module DinhDanh (bản ghi một lần đăng nhập: ai, lúc nào, thiết bị nào, còn hiệu lực hay đã thu hồi; quản trị viên xem và thu hồi được). `Session` chỉ được dùng cho hạ tầng kỹ thuật không phải thực thể nghiệp vụ: cookie xác thực của BFF, kho ticket của BFF (`BffSessionStore`), cấu hình `SessionOptions` của thư viện, đường dẫn `/bff/session`. Cấm đặt thực thể/bảng/DTO/command/query nghiệp vụ tên `Session`, `UserSession`, `LoginSession`. Khi hạ tầng BFF cần trỏ tới thực thể nghiệp vụ, dùng thuộc tính `PhienDangNhapId`.
*Kiểm chứng:* test kiến trúc — không kiểu nào (kể cả thành viên public) trong assembly `*.Domain`, `*.Contracts`, `*.Application` chứa token `Session`.

**DT-ANH-03 (BẮT BUỘC) — Mật mã luôn tiếng Anh, nghiệp vụ mật khẩu luôn tiếng Việt.** "Mã hóa trường", "băm mật khẩu", "chữ ký số" là thao tác kỹ thuật → `FieldEncryption`, `PasswordHasher` (thư viện), `Signature`. "Mật khẩu", "chính sách mật khẩu", "lịch sử mật khẩu", "đổi mật khẩu" là nghiệp vụ → `MatKhau`, `ChinhSachMatKhau`, `LichSuMatKhau`, `DoiMatKhau`. Kết hợp đúng: `MatKhauHash` (giá trị băm của mật khẩu), cột `mat_khau_hash`.
❌ `MaHoaMatKhau` (vừa mơ hồ "mã hoá" với "mã", vừa sai bản chất vì mật khẩu được băm, không mã hóa).
*Kiểm chứng:* test từ điển bước B (`MaHoa`, `GiaiMa`, `Bam`, `ChuKySo`, `Password` nằm trong từ cấm); `Hoa` không có cụm được phép (bước C).

**DT-ANH-04 (BẮT BUỘC) — Từ mượn đã thông dụng trong tiếng Việt nghiệp vụ.** `Email`, `Menu`, `Sms` được coi là từ của từ điển (đã ghi trong từ điển), viết như một từ: `Email`, `MucMenu`, `KenhThongBao.Sms`. Không dịch thành `ThuDienTu`, `TrinhDon`.
*Kiểm chứng:* test từ điển bước B (`ThuDienTu`, `Mail`, `EMail`, `TrinhDon`, `MenuItem` nằm trong từ cấm).

## 3. Chuyển tiếng Việt có dấu → định danh không dấu

**DT-CHUYEN-01 (BẮT BUỘC) — Thuật toán bỏ dấu (xác định, lặp lại được).**

1. Chuẩn hóa chuỗi về Unicode NFD.
2. Xóa mọi ký tự thuộc khối dấu kết hợp U+0300–U+036F (xử lý cả dấu thanh và dấu mũ/móc: `ă â ê ô ơ ư` → `a a e o o u`).
3. Thay `đ` → `d`, `Đ` → `D` (bước bắt buộc riêng vì `đ` không tách được bằng NFD).
4. Chuẩn hóa lại NFC; kết quả chỉ còn ASCII.

| Có dấu | Không dấu | Có dấu | Không dấu |
|---|---|---|---|
| `á à ả ã ạ ă ắ ằ ẳ ẵ ặ â ấ ầ ẩ ẫ ậ` | `a` | `ó ò ỏ õ ọ ô ố ồ ổ ỗ ộ ơ ớ ờ ở ỡ ợ` | `o` |
| `é è ẻ ẽ ẹ ê ế ề ể ễ ệ` | `e` | `ú ù ủ ũ ụ ư ứ ừ ử ữ ự` | `u` |
| `í ì ỉ ĩ ị` | `i` | `ý ỳ ỷ ỹ ỵ` | `y` |
| `đ` | `d` | `Đ` | `D` |

Thuật toán dùng chung cho mọi nơi. Bộ kiểm tra từ điển dùng đúng thuật toán này (cùng DT-CHUYEN-02) để kiểm tra rằng cột "Bảng/cột DB" và "Đoạn URL" của từ điển là dạng snake_case/kebab-case của cột "Định danh code".
*Kiểm chứng:* unit test của hàm bỏ dấu dùng chung (trong `BaseAuth.ArchitectureTests`) với đủ 4 dòng bảng trên và các ca `"Đơn vị và cấp dưới"` → `DonViVaCapDuoi`, `"lịch sử mật khẩu"` → `LichSuMatKhau`; test từ điển mục 9.2 bước 3–4.

**DT-CHUYEN-02 (BẮT BUỘC) — Ghép âm tiết.** Mỗi âm tiết là một "từ" khi đổi kiểu chữ:

| Kiểu | Quy tắc | "người dùng" | "lịch sử mật khẩu" |
|---|---|---|---|
| PascalCase | viết hoa chữ đầu mỗi âm tiết, nối liền | `NguoiDung` | `LichSuMatKhau` |
| camelCase | như PascalCase, âm tiết đầu viết thường | `nguoiDung` | `lichSuMatKhau` |
| snake_case | chữ thường, nối bằng `_` | `nguoi_dung` | `lich_su_mat_khau` |
| kebab-case | chữ thường, nối bằng `-` | `nguoi-dung` | `lich-su-mat-khau` |

❌ `Nguoidung`, `NGUOIDUNG`, `nguoidung`, `Nguoi_Dung`, `nguoi_dung` (trong mã C#).
*Kiểm chứng:* test từ điển (token `Nguoidung` không có trong tập token); `.editorconfig` naming rules với `IDE1006` (mục 6.2); regex DB/URL ở DT-NEN-05.

**DT-CHUYEN-03 (BẮT BUỘC) — Từ mượn nhiều âm tiết viết như một từ.** `Email` (không `EMail`, `E_mail`), `Menu`, `Passkey`, `WebAuthn` (giữ cách viết của chuẩn).
*Kiểm chứng:* test từ điển (token `E`, `Mail` không hợp lệ; `EMail` nằm trong từ cấm).

**DT-CHUYEN-04 (BẮT BUỘC) — Bỏ hư từ không mang nghĩa phân biệt.** Bỏ "của", "các", "những", "cho", "về" khi không làm đổi nghĩa: "danh sách các vai trò của người dùng" → `DanhSachVaiTroNguoiDung`. Giữ "và", "theo", "bởi" khi bỏ đi gây đổi nghĩa: `DonViVaCapDuoi`, `LayTheoIdAsync`, `TaoBoiId`. Hư từ chỉ còn lại trong cụm cố định của từ điển (`CuaToi`, `TraVe`).
*Kiểm chứng:* test từ điển — `Cac`, `Nhung` không có trong tập token; `Cua`, `Ve`, `Cho` là âm tiết hạn chế (từ điển mục 5.2) nên chỉ hợp lệ trong `CuaToi`, `TraVe`.

**DT-CHUYEN-05 (BẮT BUỘC) — Từ viết tắt tiếng Anh viết như một từ.** Mọi từ viết tắt (kể cả 2 chữ cái) chỉ viết hoa chữ đầu trong PascalCase/camelCase và viết thường toàn bộ trong snake/kebab: `Id`, `Ip`, `Api`, `Mfa`, `Otp`, `Totp`, `Oidc`, `Jwt`, `Json`, `Http`, `Url`, `Uri`, `Sms`, `Smtp`, `Csrf`, `Cors`, `Csp`, `Pdf`, `Csv`, `Xlsx`, `Utc`, `Ldap`, `Sso`, `Bff`, `Ui`, `Sha256`, `S3`, `E2e`.
✅ `DiaChiIp`, `ApiKey`, `YeuCauMfa`, `dia_chi_ip`, `api-key`. ❌ `DiaChiIP`, `APIKey`, `YeuCauMFA`.
Ngoại lệ (giữ đúng cách viết thương hiệu/chuẩn, đã liệt kê trong danh sách trắng của từ điển): `OAuth`, `OpenIddict`, `WebAuthn`, `SignalR`, `PostgreSql`, `ETag` (trong tên lớp/thuộc tính của ta; tên lớp của thư viện như `NpgsqlConnection` giữ nguyên). `IdToken` không phải ngoại lệ (là `Id` + `Token` theo đúng quy tắc). Tên do thư viện đặt (`IPAddress`, `HttpContext`) giữ nguyên theo DT-ANH-01.
*Kiểm chứng:* test từ điển (`DiaChiIP` tách thành `Dia Chi I P` → token `I`, `P` không hợp lệ ngoài vị trí tiền tố; `APIKey` → `A`, `P`, `I`); `.editorconfig` không kiểm được chữ hoa liên tiếp nên test từ điển là công cụ chính.

**DT-CHUYEN-06 (BẮT BUỘC) — Số.** Dùng chữ số Ả Rập, không viết số bằng chữ tiếng Việt. ✅ `Sha256`, `DangNhap_KhiSaiMatKhau5Lan_TamKhoaTaiKhoan`; ❌ `ShaHaiTramNamMuoiSau`, `…NamLan…`. Không bắt đầu định danh bằng chữ số.
*Kiểm chứng:* regex ở DT-NEN-05 (không bắt đầu bằng chữ số); test từ điển (token `Hai`, `Nam`, `Muoi`, `Sau` không có trong tập token).

**DT-CHUYEN-07 (BẮT BUỘC) — Thời lượng và kích thước.**
- Giá trị **được lưu DB, tuần tự hóa JSON, hoặc là tham số hệ thống** (thuộc tính entity, DTO, command, query, request, response, mã tham số): kiểu số nguyên (`int`/`long`, cột `integer`/`bigint`), tên **kết thúc bằng đơn vị** `Giay`, `Phut`, `Gio`, `Ngay`, `Byte`. Tên thuộc tính C# và tên cột trùng nhau (cột sinh bằng `UseSnakeCaseNamingConvention()`). Không dùng `TimeSpan` cho các giá trị này (JSON của `TimeSpan` là chuỗi `"00:15:00"`, khó nhập và khó đọc trong nhật ký).
- Giá trị **chỉ nằm trong bộ nhớ** (biến cục bộ, tham số phương thức, lớp `Options` đọc từ appsettings): dùng `TimeSpan`, tên không có hậu tố đơn vị.
- Kích thước luôn tính bằng byte (không dùng KB/MB để tránh nhầm kilobit/kilobyte).

✅ `ThoiGianTamKhoaPhut` ↔ cột `thoi_gian_tam_khoa_phut` (`integer`), `KichThuocToiDaByte`, `so_ngay_giu_lai`, `SmtpOptions.ThoiGianGuiToiDa` ❌ thuộc tính entity `TimeSpan ThoiGianTamKhoa`; `int ThoiGianHetHan`; `KichThuocToiDaMB`.
*Kiểm chứng:* test reflection — không thuộc tính kiểu `TimeSpan` trong kiểu thuộc assembly `*.Domain`, `*.Contracts` và kiểu có hậu tố `Command`, `Query`, `Request`, `Response`, `Dto`; thuộc tính số nguyên có tên bắt đầu bằng `ThoiGian` hoặc `KichThuoc` phải kết thúc bằng một trong 5 đơn vị; test model EF kiểm tra cùng điều kiện cho cột `thoi_gian_*`, `kich_thuoc_*`.

**DT-CHUYEN-08 (BẮT BUỘC) — Thời điểm, ngày, thời lượng.**

| Ý nghĩa | Kiểu C# | Tiền tố tên | Ví dụ |
|---|---|---|---|
| Mốc thời gian tuyệt đối (lưu UTC) | `DateTimeOffset` | `ThoiDiem` | `ThoiDiemTao`, `ThoiDiemDoiMatKhau`, `ThoiDiemHetTamKhoa`, cột `thoi_diem_tao` (`timestamptz`) |
| Ngày lịch không có giờ | `DateOnly` | `Ngay` | `NgaySinh`, cột `ngay_sinh` (`date`) |
| Thời lượng | số nguyên + đơn vị, hoặc `TimeSpan` theo DT-CHUYEN-07 | `ThoiGian` | `ThoiGianTamKhoaPhut` |
| Khoảng hiệu lực | `DateTimeOffset?` | `HieuLucTu` / `HieuLucDen` (ngoại lệ duy nhất của tiền tố `ThoiDiem`) | cột `hieu_luc_tu`, `hieu_luc_den` |

❌ `NgayTao` cho một mốc thời gian có giờ; ❌ `CreatedAt`, `ThoiGianTao` cho mốc thời gian; ❌ `TamKhoaDen` (mốc thời gian thiếu tiền tố `ThoiDiem`).
*Kiểm chứng:* test reflection trên kiểu của ta (trừ thành viên kế thừa thư viện ở từ điển mục 7): thuộc tính `DateTimeOffset`/`DateTimeOffset?` có tên bắt đầu bằng `ThoiDiem` hoặc bằng đúng `HieuLucTu`/`HieuLucDen`; thuộc tính `DateOnly` bắt đầu bằng `Ngay`; thuộc tính có tên bắt đầu bằng `ThoiDiem` phải là `DateTimeOffset`/`DateTimeOffset?`; không dùng `DateTime` trong kiểu của ta.

## 4. Âm tiết hạn chế (mơ hồ khi bỏ dấu)

Bỏ dấu làm nhiều từ khác nghĩa trở thành cùng một chuỗi. **Danh sách âm tiết hạn chế, cụm được phép và ngữ cảnh đứng một mình chỉ nằm ở mục 5 của `tu-dien-thuat-ngu.md`** (nguồn sự thật duy nhất). Mục này chỉ quy định nguyên tắc và giải thích các trường hợp hay gặp.

**DT-MOHO-01 (BẮT BUỘC) — Âm tiết hạn chế chỉ xuất hiện trong cụm đã đăng ký.** Mỗi lần xuất hiện của một âm tiết ở từ điển mục 5.2 phải nằm bên trong một cụm được phép của nó (một cụm trong danh sách cũng làm hợp lệ mọi định danh dài hơn chứa trọn cụm đó, ví dụ cụm `DangNhap` làm hợp lệ `DangNhapThatBai`), hoặc thỏa ngữ cảnh ở cột "Đứng một mình".
*Kiểm chứng:* test từ điển, thuật toán ở từ điển mục 9.3 bước C.

**DT-MOHO-02 (BẮT BUỘC) — Khi một nghĩa có thể diễn đạt bằng từ khác không mơ hồ, dùng từ khác đó.** Ví dụ "sạch" (kết quả quét malware) → `AnToan`, vì `Sach` trùng "sách"; "nhiễm mã độc" → `CoMalware`, vì `Nhiem` trùng "nhiệm" và `Doc` trùng "đọc".
*Kiểm chứng:* thủ công — reviewer đối chiếu bảng đối chiếu âm tiết trong mô tả PR (từ điển mục 6 bước 2); đạt khi dòng từ điển mới không thêm nghĩa thứ hai cho một âm tiết trong khi có từ thay thế không mơ hồ.

**DT-MOHO-03 (BẮT BUỘC) — Khi nghĩa thuộc nhóm kỹ thuật, chuyển sang tiếng Anh theo mục 2** thay vì cố giữ tiếng Việt mơ hồ ("chữ ký số" → `Signature`, tránh trùng `ChuKy` = "chu kỳ"; "mã độc" → `Malware`; "mã khôi phục" MFA → `RecoveryCode`).
*Kiểm chứng:* test từ điển bước B (`ChuKySo`, `MaDoc`, `MaKhoiPhuc` nằm trong từ cấm); thủ công theo phép thử 2.1 cho đề xuất mới.

Giải thích các âm tiết hay gặp (danh sách cụm đầy đủ ở từ điển mục 5.2):

| Chuỗi không dấu | Các nghĩa có thể đọc ra | Nghĩa được dùng và cách thay thế |
|---|---|---|
| `Khoa` | khóa tài khoản, khóa (key), khoa (phòng ban), khóa học | Chỉ "khóa tài khoản/đối tượng". Khóa mật mã → `Key`; khóa API → `ApiKey`; khóa S3 → `ObjectKey`; khóa tham số → `MaThamSo`; đơn vị tổ chức luôn là `DonVi`. |
| `Ma` | mã (code), ma, má, mà, mạ | Chỉ "mã nghiệp vụ dạng chuỗi, người đọc được". Không dùng cho khóa chính (`Id`), bí mật dùng một lần (`RecoveryCode`), mật mã (`Encrypt`), phần mềm độc hại (`Malware`). |
| `Mau` | mẫu, màu, máu | Chỉ "mẫu" (mẫu thông báo, biểu mẫu). Màu sắc không có trong base; dự án cần thì thêm thuật ngữ theo từ điển mục 6. |
| `Dang` | đăng, dạng, đang, đẳng | Đăng (đăng nhập, đăng ký), dạng (định dạng). "Đang …" không dùng làm tiền tố trạng thái — dùng enum `TrangThai…`. |
| `Thu` | thư, thử, thứ, thu | Thu (thu hồi), thứ (thứ tự), thử (thử lại). "Thư điện tử" → `Email`. |
| `ChuKy` | chữ ký, chu kỳ | Chỉ "chu kỳ" (`ChuKyDoiMatKhauNgay`). Chữ ký số → `Signature`. |
| `ChuThe` | chủ thể (principal), chủ thể dữ liệu | `ChuThe` = principal. Chủ thể dữ liệu cá nhân → luôn `ChuTheDuLieu`. |
| `PhamVi` | phạm vi dữ liệu, OAuth scope | Không đứng một mình. Phân quyền dữ liệu → `PhamViDuLieu`; OAuth → `Scope`. |
| `Phien` | phiên đăng nhập, phiên bản | Chỉ trong `PhienDangNhap`, `PhienBan`. |
| `Trang` | trang giao diện, trạng thái, tráng | `TrangThai…`; loại giao diện `Trang`; khung `DauTrang`, `CuoiTrang`. |
| `Thanh` | thành, thanh | Chỉ `ThanhCong`. Bẫy: lớp CSS `thanh-cong-cu` (thanh công cụ) đọc thành "thành công" + "cụ" → dùng `cong-cu`. |
| `Cho` | chờ, cho, chó | Không dùng. "Chờ gửi/chờ quét" → `TrangThaiGui.ChuaGui`, `TrangThaiQuet.ChuaQuet`. |
| `KhoiPhuc` | khôi phục bản ghi đã xóa mềm, khôi phục sao lưu | `KhoiPhuc` = khôi phục bản ghi đã xóa mềm; sao lưu → `KhoiPhucSaoLuu`. |
| `DonVi` | đơn vị tổ chức, đơn vị đo | `DonVi` = đơn vị tổ chức. Đơn vị đo không có trong base. |
| `Loai` | loại (phân loại), loại bỏ | Phân loại (`LoaiDonVi`, `LoaiSuKien`). "Loại bỏ" → `Xoa` hoặc `HuyGan`. |
| `Quyen` | quyền, quyển | Luôn `QuyenHan` (hoặc trong tên module `PhanQuyen`). |
| `Toi` | tối (tối đa), tôi (của tôi) | `ToiDa`, `ToiThieu`, `CuaToi`. |

✅ `KhoaTaiKhoanHandler`, `ApiKey`, `MauThongBao`, `BieuMauVaiTroComponent`, `TrangThaiQuet.AnToan`, `ChuKyDoiMatKhauNgay`, `Signature`, `TrangThaiGui.ChuaGui`.
❌ `Khoa` làm tên lớp cho khóa API; ❌ `Mau` làm tên lớp; ❌ `MauSac`; ❌ `TrangThaiQuet.Sach`; ❌ `ChuKySo`; ❌ `DangXuLy` (dùng `TrangThaiGui.ChuaGui`); ❌ `PhamVi`.

## 5. Chống trộn và bọc thư viện ở ranh giới

**DT-TRON-01 (BẮT BUỘC) — Không có từ nghiệp vụ tiếng Anh trong định danh do ta tự đặt.** Cấm các từ ở bảng "Từ cấm" của từ điển (ví dụ `User`, `Role`, `Permission`, `Account`, `Organization`, `Department`, `Notification`, `Message`, `Template`, `Setting`, `Category`, `AuditLog`, `Profile`, `Device`, `Tenant`) làm thành phần trong tên kiểu, thuộc tính, phương thức, bảng, cột, URL, khóa i18n do ta đặt. Không bao giờ có `UserService` cạnh `NguoiDungService`, `RoleDto` cạnh `VaiTroDto`, bảng `users` cạnh `tai_khoan`.
*Kiểm chứng:* test từ điển quét token của mọi kiểu/thành viên public/internal trong assembly `BaseAuth.*`/`<TenDuAn>.*`, mọi bảng/cột trong model EF, mọi route, mọi khóa i18n, mọi tên tệp/ký hiệu export Angular (từ điển mục 9.4, 9.5); tên thư viện kế thừa được miễn theo từ điển mục 7.

**DT-TRON-02 (BẮT BUỘC) — Một định danh không trộn hai ngôn ngữ cho phần nghiệp vụ.** Phần nghiệp vụ hoàn toàn tiếng Việt; phần kỹ thuật hoàn toàn tiếng Anh; phần kỹ thuật chỉ là tiền tố/hậu tố hoặc là thuật ngữ trong danh sách trắng.
✅ `VaiTroRepository`, `LayDanhSachVaiTroQuery`, `PhienDangNhapId`, `MatKhauHash`, `UngDungClient`, `ThuHoiApiKey`.
❌ `RoleVaiTro`, `GetVaiTro`, `VaiTroList`, `TaoVaiTroAsyncHandler` (hậu tố `Async` chỉ dành cho phương thức), `CreateVaiTroCommand`, `NguoiDungInfo` (dùng `NguoiDungDto`).
*Kiểm chứng:* test từ điển (`Get`, `Create`, `Info` là từ cấm; `List` không có trong danh sách trắng); test kiến trúc — token `Async` chỉ được xuất hiện ở cuối tên phương thức.

**DT-TRON-03 (BẮT BUỘC) — Động từ đứng đầu tên phương thức/slice và lấy từ bảng động từ chuẩn của từ điển (mục 3.10).** `Tao`, `CapNhat`, `Xoa`, `Lay`, `LayDanhSach`, `Khoa`, `MoKhoa`… Không dùng `Get`, `Create`, `Update`, `Delete`, `Find`, `Fetch`, `Load` cho phương thức do ta đặt. Ngoại lệ (được phép đứng đầu thay cho động từ chuẩn):
(a) phương thức triển khai/ghi đè từ interface/lớp thư viện (`Handle`, `ExecuteAsync`, `Configure`, `InvokeAsync`, `OnModelCreating`, `Up`, `Down`);
(b) phương thức mở rộng đăng ký DI/pipeline theo quy ước ASP.NET Core: tiền tố `Add`, `Use`, `Map` (`AddPhanQuyenModule`, `MapPhanQuyenEndpoints`, `UseCorrelationId`);
(c) phương thức `Log…` sinh bởi `LoggerMessage`;
(d) phương thức vòng đời khung test (`Dispose`, `DisposeAsync`, `InitializeAsync`);
(e) phương thức chuyển đổi kiểu tiền tố `To` (`ToDto`, `ToTomTatDto`);
(f) phương thức trả `bool` mang nghĩa câu hỏi: tiền tố `La`, `Co`, `Da`, `Duoc` (`CoQuyenHan(string maQuyenHan)`, `DaHetHan()`);
(g) phương thức của interface client SignalR `I<KhaiNiem>Client`: tiền tố `Nhan` (`NhanThongDiep`).
*Kiểm chứng:* test reflection — với mọi phương thức public/internal do ta khai báo (không phải override/triển khai interface thư viện, không thuộc lớp test) và mọi slice (kiểu có hậu tố `Command`/`Query`): dãy token đầu tiên phải bằng định danh code của một dòng từ điển mục 3.10 (so khớp cụm dài nhất) hoặc thuộc tiền tố ngoại lệ (b)–(g) đúng điều kiện của nó.

**DT-TRON-04 (BẮT BUỘC) — Kiểu thư viện tiếng Anh không vượt ranh giới module.** Các kiểu của thư viện (`IdentityUser`, `IdentityResult`, `OpenIddictApplicationDescriptor`, `ClaimsPrincipal`, `IFormFile`, `IJobExecutionContext`, `HttpContext`…) chỉ được xuất hiện trong tầng `Infrastructure`/`Api` của module sở hữu và trong BuildingBlocks. **Không** được xuất hiện trong project `*.Contracts` (API công khai của module), trong integration event, trong DTO trả ra HTTP, hoặc trong tầng `Domain` (trừ trường hợp entity kế thừa lớp thư viện ở DT-TRON-05).
*Kiểm chứng:* test kiến trúc (NetArchTest/ArchUnitNET): `*.Contracts` và `*.Domain` không phụ thuộc `Microsoft.AspNetCore.Identity` (trừ assembly `BaseAuth.Modules.DinhDanh.Domain` cho `TaiKhoan`), `OpenIddict.*`, `Microsoft.AspNetCore.Http`, `Quartz`/`Hangfire`.

**DT-TRON-05 (BẮT BUỘC) — Kế thừa lớp thư viện: không đổi tên, không nhân đôi.** Khi thực thể của ta kế thừa lớp thư viện (`TaiKhoan : IdentityUser<Guid>`), các thành viên kế thừa giữ nguyên tên tiếng Anh (danh sách đủ ở từ điển mục 7). **Cấm** thêm thuộc tính tiếng Việt trùng nghĩa trên cùng lớp (cấm `TaiKhoan.TenDangNhap` song song `UserName`, cấm `TaiKhoan.SoDienThoai` song song `PhoneNumber`) và cấm lưu cùng dữ liệu ở module khác (`HoSoNguoiDung` không có số điện thoại, email). Tên tiếng Việt chỉ xuất hiện ở DTO/contract, ánh xạ bằng Mapperly:

```csharp
// ✅ Contract công khai của module DinhDanh — chỉ tiếng Việt
public sealed record TaiKhoanDto(
    Guid NguoiDungId,
    string TenDangNhap,                     // ← IdentityUser.UserName
    string Email,                           // ← IdentityUser.Email (từ mượn, đã có trong từ điển)
    bool DaXacNhanEmail,                    // ← IdentityUser.EmailConfirmed
    string? SoDienThoai,                    // ← IdentityUser.PhoneNumber
    bool DaXacNhanSoDienThoai,              // ← IdentityUser.PhoneNumberConfirmed
    bool DaBatMfa,                          // ← IdentityUser.TwoFactorEnabled
    int SoLanDangNhapSai,                   // ← IdentityUser.AccessFailedCount
    DateTimeOffset? ThoiDiemHetTamKhoa);    // ← IdentityUser.LockoutEnd

[Mapper]
public static partial class TaiKhoanMapper
{
    [MapProperty(nameof(TaiKhoan.Id), nameof(TaiKhoanDto.NguoiDungId))]
    [MapProperty(nameof(TaiKhoan.UserName), nameof(TaiKhoanDto.TenDangNhap))]
    [MapProperty(nameof(TaiKhoan.EmailConfirmed), nameof(TaiKhoanDto.DaXacNhanEmail))]
    [MapProperty(nameof(TaiKhoan.PhoneNumber), nameof(TaiKhoanDto.SoDienThoai))]
    [MapProperty(nameof(TaiKhoan.PhoneNumberConfirmed), nameof(TaiKhoanDto.DaXacNhanSoDienThoai))]
    [MapProperty(nameof(TaiKhoan.TwoFactorEnabled), nameof(TaiKhoanDto.DaBatMfa))]
    [MapProperty(nameof(TaiKhoan.AccessFailedCount), nameof(TaiKhoanDto.SoLanDangNhapSai))]
    [MapProperty(nameof(TaiKhoan.LockoutEnd), nameof(TaiKhoanDto.ThoiDiemHetTamKhoa))]
    public static partial TaiKhoanDto ToDto(this TaiKhoan taiKhoan);
}
```

❌ `public IdentityUser<Guid> TaiKhoan { get; }` trong một record ở `BaseAuth.Modules.DinhDanh.Contracts`.
❌ `public string TenDangNhap => UserName;` trên lớp `TaiKhoan`.
*Kiểm chứng:* test reflection — lớp kế thừa kiểu thư viện không có thuộc tính do ta khai báo mà tên là định danh code của một dòng từ điển có cột "Bảng/cột DB" ghi `(thư viện)` (`TenDangNhap`, `Email`, `DaXacNhanEmail`, `SoDienThoai`, `DaXacNhanSoDienThoai`, `MatKhauHash`, `ThoiDiemHetTamKhoa`, `SoLanDangNhapSai`, `DaBatMfa`); test model EF — không cột nào ngoài `dinh_danh.tai_khoan` có tên `so_dien_thoai`, `email`.

**DT-TRON-06 (BẮT BUỘC) — Lớp bọc (adapter) thư viện đặt tên theo khái niệm của ta + vai trò kỹ thuật.** Khi triển khai interface của thư viện, tên lớp = khái niệm tiếng Việt (nếu có) + từ cuối cùng của tên interface (bỏ `I` và tham số generic): `PhienDangNhapTicketStore : ITicketStore`, `ChinhSachMatKhauValidator : IPasswordValidator<TaiKhoan>`. Triển khai interface của ta: tên interface bỏ `I`, có thể thêm hậu tố vai trò kỹ thuật (`VaiTroRepository : IVaiTroRepository`, `ChuTheHienTaiAccessor : IChuTheHienTai`). Thành phần thuần kỹ thuật không gắn khái niệm nghiệp vụ: tên tiếng Anh hoàn toàn (`CorrelationIdMiddleware`, `SecurityHeadersMiddleware`).
*Kiểm chứng:* test reflection — lớp triển khai interface thuộc namespace không bắt đầu bằng `BaseAuth`/`<TenDuAn>` phải kết thúc bằng từ cuối của tên interface đó; lớp triển khai interface của ta phải chứa nguyên tên interface bỏ `I`. Reviewer kiểm tra phần tiền tố là khái niệm từ điển (đạt/không đạt theo DT-NEN-01).

**DT-TRON-07 (BẮT BUỘC) — Người/chủ thể đang thao tác.** Mã nghiệp vụ không đọc `ClaimsPrincipal`/`HttpContext.User` trực tiếp; dùng abstraction `IChuTheHienTai` (BuildingBlocks) với thành viên tiếng Việt (`ChuTheId`, `LoaiChuThe`, `NguoiDungId`, `CoQuyenHan(string maQuyenHan)`). Cấm tạo `ICurrentUser`, `IUserContext`, `CurrentUser`.
*Kiểm chứng:* test kiến trúc — assembly `*.Domain` và `*.Application` không phụ thuộc `System.Security.Claims.ClaimsPrincipal`, `Microsoft.AspNetCore.Http.HttpContext`, `Microsoft.AspNetCore.Http.IHttpContextAccessor`; test từ điển bước B (`ICurrentUser`, `IUserContext`, `CurrentUser` và token `User` là từ cấm).

## 6. Backend .NET

### 6.1. Solution, project, namespace, thư mục

**DT-NET-01 (BẮT BUỘC) — Tên gốc và tên project.** Mọi project, namespace, assembly bắt đầu bằng `BaseAuth.` (thành phần của base) hoặc `<TenDuAn>.` (thành phần sinh ra trong dự án mới) theo DT-NET-10.

| Loại | Mẫu | Ví dụ |
|---|---|---|
| Solution | `<TenDuAn>.slnx` | `src/backend/BaseAuth.slnx` |
| Building block | `BaseAuth.BuildingBlocks.<Tang>` | `BaseAuth.BuildingBlocks.Domain`, `BaseAuth.BuildingBlocks.Infrastructure` |
| Module hệ thống (8 module) | `BaseAuth.Modules.<TenModule>.<Tang>` | `BaseAuth.Modules.PhanQuyen.Domain`, `BaseAuth.Modules.PhanQuyen.Application`, `BaseAuth.Modules.PhanQuyen.Infrastructure`, `BaseAuth.Modules.PhanQuyen.Contracts` |
| Module nghiệp vụ của dự án | `<TenDuAn>.Modules.<TenModule>.<Tang>` | `QuanLyHoSo.Modules.HoSoVuViec.Domain` (ví dụ minh họa; tên phải có trong từ điển dự án) |
| Host | `<TenDuAn>.<VaiTroHost>` với `<VaiTroHost>` ∈ {`Api`, `Bff`, `AppHost`, `ServiceDefaults`} | `BaseAuth.Api` (host API chính), `BaseAuth.Bff`, `BaseAuth.AppHost` (Aspire), `BaseAuth.ServiceDefaults` |
| Test của một project | `<ProjectĐượcTest>.UnitTests` / `<ProjectĐượcTest>.IntegrationTests` | `BaseAuth.Modules.PhanQuyen.UnitTests`, `BaseAuth.Modules.PhanQuyen.IntegrationTests`, `BaseAuth.Api.IntegrationTests` |
| Test toàn hệ thống | `<TenDuAn>.ArchitectureTests` | `BaseAuth.ArchitectureTests` |

- `<TenModule>` là một trong 8 tên ở mục 2 của từ điển hoặc tên ở bảng "Module của dự án" của từ điển dự án.
- `<Tang>` chỉ được là một trong 5 giá trị: `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`. ADR kiến trúc quyết định module/building block có những tầng nào trong 5 tầng này; muốn thêm tên tầng thứ 6 phải sửa tài liệu này qua agent quản lý trước.
- Thư mục project trùng tên project. Project nguồn: `src/backend/BuildingBlocks/<TenProject>/`, `src/backend/Modules/<TenModule>/<TenProject>/`, `src/backend/Hosts/<TenProject>/`. Project test: `src/backend/tests/<TenProjectTest>/<TenProjectTest>.csproj`.

*Kiểm chứng:* test duyệt `BaseAuth.slnx` và mọi `.csproj`: tên project khớp regex `^(BaseAuth|<TenDuAn>)\.(BuildingBlocks\.(Domain|Application|Infrastructure|Contracts|Api)|Modules\.[A-Z][A-Za-z0-9]*\.(Domain|Application|Infrastructure|Contracts|Api)|Api|Bff|AppHost|ServiceDefaults)(\.(UnitTests|IntegrationTests))?$` hoặc `^(BaseAuth|<TenDuAn>)\.ArchitectureTests$`; đoạn `Modules.<TenModule>` thuộc tập module M (từ điển mục 9.1); đường dẫn thư mục đúng mẫu trên; tên assembly = tên project = namespace gốc.

**DT-NET-02 (BẮT BUỘC) — Namespace = tên project + đường dẫn thư mục; dùng file-scoped namespace.** `BaseAuth.Modules.PhanQuyen.Application.Features.TaoVaiTro`.
*Kiểm chứng:* `.editorconfig` đặt `dotnet_style_namespace_match_folder = true`, `dotnet_diagnostic.IDE0130.severity = error`, `csharp_style_namespace_declarations = file_scoped:error`, `dotnet_diagnostic.IDE0161.severity = error`; **điều kiện bắt buộc**: `Directory.Build.props` đặt `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>` (không có thuộc tính này, các quy tắc `IDE*` không chạy khi `dotnet build` trong CI).

**DT-NET-03 (BẮT BUỘC) — Thư mục trong mã C# dùng PascalCase và chỉ có hai loại.**
1. Thư mục vai trò kỹ thuật, tên tiếng Anh trong danh sách trắng của từ điển nhóm "Cấu trúc dự án": `Features`, `Persistence`, `Configurations`, `Migrations`, `Endpoints`, `Jobs`.
2. Thư mục slice, chỉ nằm **trực tiếp** dưới `Features/`: `Features/<Slice>/` (ví dụ `Features/TaoVaiTro/`, `Features/LayDanhSachVaiTro/`). Không có cấp nhóm theo khái niệm.

**Cấm thư mục mang tên khái niệm** (`Features/VaiTro/`, `Domain/VaiTro/`): vì namespace khớp thư mục, đoạn namespace `VaiTro` sẽ che kiểu `VaiTro` (lỗi CS0118, DT-NET-09). Các kiểu của tầng `Domain` và `Contracts` đặt ở thư mục gốc của project.
*Kiểm chứng:* test reflection — mọi đoạn namespace sau tên project thuộc danh sách thư mục kỹ thuật ở trên, hoặc là tên slice `S` nằm ngay sau `Features` và namespace đó chứa kiểu `<S>Command` hoặc `<S>Query`.

**DT-NET-04 (BẮT BUỘC) — Mỗi tệp một kiểu cấp cao nhất; tên tệp = tên kiểu; không ngoại lệ.** Kiểu generic: tên tệp bỏ tham số generic (`PagedResult.cs` chứa `PagedResult<T>`). Các thành phần của một slice (command, handler, validator, endpoint, response) là các tệp riêng trong cùng thư mục slice. Kiểu lồng (nested) được phép nằm trong tệp của kiểu chứa nó.
*Kiểm chứng:* Meziantou `MA0048` (File name must match type name) mức `error`, cùng điều kiện `TreatWarningsAsErrors`.

**DT-NET-09 (BẮT BUỘC) — Tên kiểu không trùng một đoạn namespace.** Không kiểu nào (lớp, record, struct, interface, enum, delegate, kể cả kiểu lồng) có tên trùng một đoạn bất kỳ của bất kỳ namespace nào trong solution. Hệ quả: không kiểu nào tên trùng tên module (`ThongBao`, `TepTin`, `TacVuNen`…) hay tên slice; thực thể chính của các module này là `ThongDiep`, `Tep`, `TacVu` (từ điển mục 2). Lý do: C# phân giải tên đơn theo namespace chứa trước khi xét `using`, nên `ThongBao` bên trong `BaseAuth.Modules.ThongBao.*` trỏ tới namespace và gây lỗi CS0118.
*Kiểm chứng:* test reflection trên mọi assembly `BaseAuth.*`/`<TenDuAn>.*` (kể cả test): tập `Type.Name` (bỏ hậu tố `` `n `` của generic) giao với tập các đoạn namespace là rỗng.

**DT-NET-10 (BẮT BUỘC) — Tên cho dự án tạo từ template.**
- `<TenDuAn>`: tên gốc PascalCase không dấu, là tham số của `dotnet new` (ví dụ `QuanLyHoSo`), phải có trong bảng "Tên dự án" của `tu-dien-thuat-ngu-du-an.md`. `<maduan>`: `<TenDuAn>` viết thường toàn bộ, không phân tách (`quanlyhoso`).
- **Giữ nguyên `BaseAuth`/`baseauth`** (không đổi theo dự án, để nâng cấp base không phải đổi tên): namespace, assembly, package của `BaseAuth.BuildingBlocks.*` và 8 module hệ thống `BaseAuth.Modules.<8 module>.*` (dù được phân phối dạng package hay mã nguồn); `Meter`/`ActivitySource` của chúng (DT-KHAC-09); tiền tố tên instrument `baseauth.` của chúng; URN lỗi `urn:baseauth:loi:<MaLoi>` của mã lỗi do chúng định nghĩa (DT-KHAC-01); permission code, mã lỗi, mã tham số, mã tác vụ, feature flag, mã mẫu thông báo (không chứa tên dự án).
- **Thay bằng `<TenDuAn>`/`<maduan>`**: solution `<TenDuAn>.slnx`; host `<TenDuAn>.Api`, `<TenDuAn>.Bff`, `<TenDuAn>.AppHost`, `<TenDuAn>.ServiceDefaults`; module nghiệp vụ `<TenDuAn>.Modules.<TenModule>.*`; project test của dự án `<TenDuAn>.*Tests`, `<TenDuAn>.ArchitectureTests`; `Meter`/`ActivitySource`, tiền tố instrument `<maduan>.` và URN lỗi `urn:<maduan>:loi:` của module nghiệp vụ; tên cookie (DT-KHAC-11); `InstanceName` của Redis (`<maduan>:`); tài nguyên Aspire/connection string của DB (`<maduan>-db`); tên image Docker và tên project compose (DT-TK-02, DT-TK-01).

*Kiểm chứng:* test DT-NET-01 với `<TenDuAn>` đọc từ từ điển dự án (trong repo base: `BaseAuth`); test reflection — `Meter.Name`/`ActivitySource.Name` bằng namespace gốc của assembly khai báo; thủ công khi duyệt template ở giai đoạn 7: tạo một dự án thử bằng `dotnet new` với `<TenDuAn>` = `DuAnThu`, đạt khi mọi tên ở gạch đầu dòng "thay" mang `DuAnThu`/`duanthu` và mọi tên ở gạch đầu dòng "giữ" vẫn là `BaseAuth`/`baseauth`.

### 6.2. Kiểu, thành viên, biến

| Mục | Quy tắc (BẮT BUỘC) | ✅ Đúng | ❌ Sai |
|---|---|---|---|
| Lớp, record, struct | PascalCase, danh từ | `VaiTro`, `PhanCongVaiTro` | `vaiTro`, `Vai_Tro`, `VaiTroClass` |
| Interface | `I` + PascalCase | `IVaiTroRepository`, `IChuTheHienTai` | `VaiTroRepositoryInterface`, `IVaitroRepository` |
| Tham số generic | `T` hoặc `T` + PascalCase tiếng Anh (vai trò kỹ thuật) | `T`, `TEntity`, `TResult`, `TDto` | `Entity`, `K`, `TKetQua` |
| Phương thức | PascalCase, động từ chuẩn đứng đầu (DT-TRON-03) | `LayTheoIdAsync`, `KiemTraToanVen`, `Khoa` | `GetById`, `layTheoId`, `VaiTroLay` |
| Phương thức bất đồng bộ | hậu tố `Async` khi trả về `Task`/`ValueTask` (trừ phương thức ghi đè từ thư viện không có hậu tố, ví dụ `Handle`) | `LayTheoIdAsync` | `LayTheoId` trả `Task<VaiTro>` |
| `CancellationToken` | tham số cuối, tên `cancellationToken` | `LayTheoIdAsync(VaiTroId id, CancellationToken cancellationToken)` | `ct`, `token`, `huyBo` |
| Thuộc tính | PascalCase, danh từ; **không lặp lại tên kiểu chứa nó** | `VaiTro.Ten`, `VaiTro.Ma`, `VaiTro.DanhSachQuyenHan` | `ten`, `VaiTro.TenVaiTro`, `VaiTro.MaVaiTro`, `TenString` |
| Thuộc tính bool | tiền tố `La`, `Co`, `Da`, `Duoc`, `YeuCau` theo nghĩa | `LaVaiTroHeThong`, `DaXoa`, `DaKichHoat`, `YeuCauMfa`, `DuocPhepXoa` | `HeThong` (bool), `IsDeleted`, `Xoa` (bool), `KichHoat` (bool) |
| Trường private | `_camelCase` | `_vaiTroRepository` | `vaiTroRepository`, `m_vaiTro`, `_VaiTro` |
| Trường `static readonly` và `const` | PascalCase | `DoDaiTenToiDa`, `TenSchema` | `DO_DAI_TEN_TOI_DA`, `doDaiTenToiDa` |
| Biến cục bộ, tham số | camelCase | `vaiTro`, `nguoiDungId`, `danhSachQuyenHan` | `VaiTro`, `vt`, `x`, `nguoi_dung_id` |
| Biến vòng lặp/lambda | camelCase có nghĩa; chỉ được 1 ký tự khi phạm vi ≤ 1 dòng | `foreach (var quyenHan in danhSachQuyenHan)`, `x => x.DaXoa` | `foreach (var q in ds)` trong thân nhiều dòng |
| Id có kiểu mạnh | `<KhaiNiem>Id` (`readonly record struct`) | `VaiTroId`, `NguoiDungId`, `DonViId` | `IdVaiTro`, `VaiTroKey`, `VaiTroGuid` |
| Thuộc tính khóa ngoại | `<KhaiNiem>Id`; nhiều tham chiếu cùng loại hoặc vai trò ngữ nghĩa riêng: `<VaiTroNguNghia>Id` | `DonViId`, `DonViChaId`, `DonViApDungId`, `TaoBoiId` | `DonVi_Id`, `ParentId` |

*Kiểm chứng:* `.editorconfig` naming rules (`dotnet_naming_rule.*`) cho từng dòng trên với `dotnet_diagnostic.IDE1006.severity = error`; `CA1715` (tiền tố `I`/`T`) mức `error`; điều kiện `EnforceCodeStyleInBuild=true` và `TreatWarningsAsErrors=true` trong `Directory.Build.props`; test từ điển cho phần nghiệp vụ (`TKetQua` → token `Ket`, `Qua` sau tiền tố `T` không thuộc danh sách trắng được phép trong tham số generic — test kiến trúc: tên tham số generic khớp `^T([A-Z][a-z]+)*$` với mọi token sau `T` thuộc danh sách trắng); quy tắc "không lặp tên kiểu chứa" và "biến 1 ký tự" kiểm bằng review thủ công: đạt khi không thuộc tính nào bắt đầu bằng tên kiểu chứa nó và không biến 1 ký tự nào có phạm vi quá 1 dòng.

**DT-NET-05 (BẮT BUỘC) — Enum.**
- Tên enum danh từ số ít PascalCase: `PhamViDuLieu`, `TrangThaiGui`, `KenhThongBao`. Enum `[Flags]` (chỉ dùng khi thật sự là tập cờ) đặt tên `DanhSach…`.
- Thành viên PascalCase lấy từ từ điển (dòng `TenEnum.ThanhVien`): `PhamViDuLieu.DonViVaCapDuoi`.
- Mọi thành viên gán giá trị số tường minh; không đổi giá trị số đã phát hành.
- Không dùng thành viên `None`/`Unknown`; nếu cần giá trị "chưa xác định" dùng `KhongXacDinh = 0` (phải có dòng từ điển cho enum đó).
- Lưu DB và tuần tự hóa JSON dưới dạng chuỗi = tên thành viên (DT-DB-09, DT-API-08). Vì vậy đổi tên thành viên enum là thay đổi phá vỡ, phải có migration dữ liệu.

```csharp
// ✅
public enum PhamViDuLieu
{
    CaNhan = 1,
    DonVi = 2,
    DonViVaCapDuoi = 3,
    ToanHeThong = 4,
}

// ❌ (tiếng Anh nghiệp vụ, không gán giá trị, viết hoa toàn bộ)
public enum DataScope { OWN, UNIT, UNIT_AND_CHILDREN, ALL }
```

*Kiểm chứng:* Roslynator `RCS1161` (enum phải khai báo giá trị tường minh) mức `error`; test reflection — mọi thành viên enum của ta có dòng `TenEnum.ThanhVien` trong từ điển, không có thành viên tên `None`/`Unknown`; test model EF — mọi thuộc tính enum có converter sang chuỗi (cột `text`); integration test tuần tự hóa một DTO chứa enum ra JSON chuỗi.

### 6.3. Thành phần của vertical slice và các vai trò kỹ thuật

Gọi `<Slice>` là tên use case = **động từ chuẩn + khái niệm** (ví dụ `TaoVaiTro`, `KhoaTaiKhoan`, `LayDanhSachVaiTro`, `GanVaiTroQuyenHan`); slice tự phục vụ thêm hậu tố `CuaToi` (DT-API-10): `LayDanhSachPhienDangNhapCuaToi`, `DoiMatKhauCuaToi`.

**DT-NET-06 (BẮT BUỘC) — Tên slice duy nhất trong toàn hệ thống** (không chỉ trong module), vì nó là tên thư mục, đoạn namespace và `operationId` OpenAPI.
*Kiểm chứng:* test reflection — tập tên kiểu có hậu tố `Command`/`Query` trên mọi assembly không có phần tử trùng; integration test `BaseAuth.Api.IntegrationTests` đọc `/openapi/v1.json` và kiểm tra mọi `operationId` duy nhất và bằng tên slice của endpoint (DT-API-09).

| Thành phần | Mẫu tên | Ví dụ | Ghi chú |
|---|---|---|---|
| Thư mục slice | `Features/<Slice>/` | `Features/TaoVaiTro/` | không có cấp thư mục khái niệm (DT-NET-03) |
| Command | `<Slice>Command` | `TaoVaiTroCommand`, `KhoaTaiKhoanCommand` | thay đổi trạng thái |
| Query | `<Slice>Query` | `LayVaiTroQuery` (theo id), `LayDanhSachVaiTroQuery` (danh sách phân trang có lọc) | chỉ đọc; chỉ dùng hai động từ `Lay`, `LayDanhSach` |
| Handler | `<Slice>Handler` | `TaoVaiTroHandler` | không dùng `CommandHandler`/`QueryHandler` |
| Validator | `<Slice>Validator` | `TaoVaiTroValidator` (kiểm tra `TaoVaiTroCommand`) | FluentValidation |
| Endpoint | `<Slice>Endpoint` | `TaoVaiTroEndpoint` | project chứa endpoint do ADR quyết định; tên không đổi theo vị trí |
| HTTP request | `<Slice>Request` | `CapNhatVaiTroRequest` | **chỉ tạo khi** thân HTTP khác command (ví dụ id nằm trên route); nếu giống hệt, endpoint nhận trực tiếp command |
| HTTP response | `<Slice>Response` | `TaoVaiTroResponse` | chỉ cho command trả dữ liệu; query trả DTO |
| DTO đọc | `<KhaiNiem>Dto` (chi tiết), `<KhaiNiem>TomTatDto` (dòng danh sách) | `VaiTroDto`, `VaiTroTomTatDto` | không dùng `ViewModel`, `Info`, `Model`, `ListItemDto` |
| Mapper (Mapperly) | `<KhaiNiem>Mapper` | `VaiTroMapper` | phương thức `ToDto`, `ToTomTatDto` |
| Lỗi miền | `<KhaiNiem>Errors` (lớp tĩnh), thành viên = mô tả lỗi tiếng Việt | `VaiTroErrors.MaDaTonTai` | mã lỗi theo DT-KHAC-01 |
| Domain event | `<KhaiNiem><DongTuQuaKhu>DomainEvent` | `VaiTroDaTaoDomainEvent`, `TaiKhoanDaKhoaDomainEvent` | thì quá khứ dùng `Da`/`DaDuoc`/`DaBi` + động từ chuẩn |
| Integration event | `<KhaiNiem><DongTuQuaKhu>IntegrationEvent` trong `*.Contracts` | `TaiKhoanDaKhoaIntegrationEvent`, `DonViDaXoaIntegrationEvent` | |
| Entity / Aggregate | `<KhaiNiem>` (không hậu tố) | `VaiTro`, `DonVi`, `TaiKhoan`, `ThongDiep`, `Tep` | lớp nền tên `Entity`, `AggregateRoot`; không trùng tên module (DT-NET-09) |
| Value object | `<KhaiNiem>` (không hậu tố) | `MaVaiTro` (kiểu của thuộc tính `VaiTro.Ma`), `DiaChiIp` | lớp nền tên `ValueObject` |
| Repository | `I<KhaiNiem>Repository` / `<KhaiNiem>Repository` | `IVaiTroRepository` | chỉ cho aggregate root |
| DbContext | `<TenModule>DbContext` | `PhanQuyenDbContext` | `DbSet<VaiTro> VaiTro` (tên thuộc tính = tên entity) |
| Cấu hình EF | `<KhaiNiem>Configuration` | `VaiTroConfiguration` | |
| Migration | `<DongTuMigration>Bang<KhaiNiem>` hoặc `<DongTuMigration>Cot<TenCot>Trong<KhaiNiem>`, `<DongTuMigration>` ∈ {`Tao`, `Xoa` (xóa vật lý), `DoiTen`, `ThayDoiKieu`}; migration đầu tiên của module tên `KhoiTao` | `KhoiTao`, `TaoBangPhanCongVaiTro`, `TaoCotYeuCauMfaTrongVaiTro`, `DoiTenCotMaTrongVaiTro`, `XoaBangThietBi` | không dùng `Them` (từ cấm) |
| Service (logic miền dùng chung trong module) | `<KhaiNiem>Service` | `CayDonViService` | không tạo `…Manager`, `…Helper`, `…Util` |
| Options | `<KhaiNiem>Options` | `SmtpOptions`, `TepOptions` | section cấu hình theo DT-KHAC-06; giá trị nghiệp vụ thay đổi lúc chạy dùng tham số hệ thống, không dùng Options |
| Middleware | `<TenKyThuat>Middleware` | `CorrelationIdMiddleware` | |
| Policy/Requirement phân quyền | `QuyenHanRequirement`, `QuyenHanPolicyProvider` | | tên policy = permission code |
| Background job | `<Slice>Job` | `DonDepPhienDangNhapHetHanJob` | mã tác vụ theo DT-KHAC-05 |
| SignalR hub / client | `<TenModule>Hub`, `I<TenModule>Client` | `ThongBaoHub`, `IThongBaoClient.NhanThongDiep` | phương thức client tiền tố `Nhan` (DT-TRON-03 g) |
| Lớp đăng ký module | `<TenModule>Module`, `<TenModule>ModuleExtensions` | `PhanQuyenModule`, `AddPhanQuyenModule()` | |
| Lớp hằng permission | `<TenModule>QuyenHan` (lớp tĩnh, lớp lồng theo khái niệm) | `PhanQuyenQuyenHan.VaiTro.Tao` | xem mục 9 |
| Exception | `<MoTa>Exception` | `ViPhamTachNhiemVuException` | chỉ cho tình huống thật sự ngoại lệ; lỗi nghiệp vụ dùng `Result`/`Error` |
| Logging | phương thức `LoggerMessage`: `Log<MoTaSuKien>`; tham số camelCase; placeholder trong template PascalCase | `LogDaKhoaTaiKhoan(ILogger logger, Guid taiKhoanId)`, template `"Đã khóa tài khoản {TaiKhoanId}"` | `LoggerMessage` khớp placeholder với tham số không phân biệt hoa thường; nội dung log tiếng Việt có dấu được phép |

*Kiểm chứng (cho bảng trên):* test kiến trúc hậu tố (DT-ANH-01); test reflection — kiểu có hậu tố `Handler`, `Validator`, `Endpoint`, `Request`, `Response` phải có `<Slice>Command` hoặc `<Slice>Query` cùng namespace với phần tiền tố `<Slice>` trùng khớp; kiểu kế thừa `Migration` có tên `KhoiTao` hoặc khớp `^(Tao|Xoa|DoiTen|ThayDoiKieu)(Bang[A-Z][A-Za-z0-9]*|Cot[A-Z][A-Za-z0-9]*Trong[A-Z][A-Za-z0-9]*)$` (đọc từ thuộc tính `[Migration("…_<Ten>")]`); kiểu kế thừa `DbContext` tên `<TenModule>DbContext` với `<TenModule>` ∈ M; review thủ công cho "chỉ tạo Request khi khác command": đạt khi không tồn tại cặp `<Slice>Request`/`<Slice>Command` có cùng tập thuộc tính.

**DT-NET-07 (BẮT BUỘC) — Test.**
- Lớp test: `<TênLớpĐượcTest>Tests` → `TaoVaiTroHandlerTests`, `ChinhSachMatKhauValidatorTests`.
- Phương thức test: `<HanhVi>_<DieuKien>_<KetQuaMongDoi>`, ba phần PascalCase tiếng Việt không dấu nối bằng `_`, điều kiện bắt đầu bằng `Khi`: `TaoVaiTro_KhiMaDaTonTai_TraVeLoiMaDaTonTai`, `DangNhap_KhiSaiMatKhau5Lan_TamKhoaTaiKhoan`.
- Fixture/builder: `<KhaiNiem>Builder`, `PostgreSqlFixture`.
- Cấu hình bắt buộc để quy tắc trên không xung đột với analyzer: tệp `src/backend/tests/.editorconfig` (chỉ áp dụng cho project test) đặt `dotnet_diagnostic.CA1707.severity = none` (CA1707 cấm `_` trong tên thành viên) và một naming rule riêng cho phương thức public trong project test với `capitalization = pascal_case`, `word_separator = _`; `src/backend/.editorconfig` (mã nguồn) giữ CA1707 mức `error`.

❌ `Test1`, `Should_Return_Error_When_Code_Exists`, `TaoVaiTroTest` (thiếu `s`), `taoVaiTro_khiMaDaTonTai_traVeLoi` (không PascalCase).
*Kiểm chứng:* test reflection trên assembly test: lớp chứa phương thức có `[Fact]`/`[Theory]` có tên kết thúc bằng `Tests` và phần trước `Tests` là tên một kiểu tồn tại trong assembly được test, hoặc tên slice (với integration test); tên phương thức test khớp `^[A-Z][A-Za-z0-9]*_Khi[A-Z][A-Za-z0-9]*_[A-Z][A-Za-z0-9]*$`; build project test xanh với cấu hình `.editorconfig` nêu trên.

**DT-NET-08 (KHUYẾN NGHỊ) — Không đặt tên theo kiểu dữ liệu.** ❌ `VaiTroList`, `TenString`, `DictQuyenHan`. ✅ `DanhSachVaiTro`, `Ten`, `QuyenHanTheoMa`.
*Kiểm chứng:* test từ điển (`List`, `String`, `Dict` không thuộc danh sách trắng → token lạ); trường hợp còn lại (ví dụ hậu tố `Guid`) review thủ công.

## 7. PostgreSQL

**DT-DB-01 (BẮT BUỘC) — Mọi tên đối tượng DB dùng snake_case không dấu, chữ thường ASCII**, khớp regex `^[a-z][a-z0-9_]*$`, độ dài ≤ 63 byte (giới hạn `NAMEDATALEN` của PostgreSQL; tên dài hơn bị cắt im lặng). Không dùng dấu ngoặc kép bao tên, không dùng từ khóa SQL làm tên (ví dụ `user`, `order`, `group`). Ngoại lệ duy nhất: bảng `__ef_migrations_history` (từ điển mục 7).
*Kiểm chứng:* test duyệt model EF của mọi `DbContext` (schema, bảng, cột, khóa, chỉ mục, ràng buộc, sequence) kiểm tra regex + độ dài + không thuộc danh sách từ khóa dành riêng của PostgreSQL; EF cấu hình bằng `UseSnakeCaseNamingConvention()` (EFCore.NamingConventions, Apache-2.0).

**DT-DB-02 (BẮT BUỘC) — Schema = tên module dạng snake_case.** `dinh_danh`, `phan_quyen`, `to_chuc`, `nhat_ky`, `cau_hinh`, `thong_bao`, `tep_tin`, `tac_vu_nen` (và schema của module nghiệp vụ dự án). Không đặt bảng ứng dụng trong `public`. Bảng lịch sử migration: `<schema>.__ef_migrations_history`.
*Kiểm chứng:* test model EF — mọi bảng có schema thuộc tập S (từ điển mục 9.1) và bằng snake_case của module chứa `DbContext` đó; `MigrationsHistoryTable("__ef_migrations_history", <schema>)` được cấu hình (kiểm bằng integration test đọc `information_schema.tables` sau khi chạy migration trên Testcontainers).

**DT-DB-03 (BẮT BUỘC) — Tên bảng = định danh khái niệm dạng snake_case, số ít.** Bảng phải có trong cột "Bảng/cột DB" của từ điển.
✅ `phan_quyen.vai_tro`, `dinh_danh.lich_su_mat_khau`, `to_chuc.don_vi`, `thong_bao.thong_diep`, `tep_tin.tep`. ❌ `phan_quyen.vai_tros`, `phan_quyen.roles`, `PhanQuyen.VaiTro`, `phan_quyen.tbl_vai_tro`, `phan_quyen.vaitro`.
- Bảng nối thuần túy (chỉ có hai khóa ngoại): `<bang_so_huu>_<bang_duoc_tham_chieu>` → `vai_tro_quyen_han`. Bảng nối mang nghĩa nghiệp vụ riêng (có thêm cột như phạm vi, hiệu lực) dùng tên khái niệm riêng → `phan_cong_vai_tro`.
*Kiểm chứng:* test từ điển mục 9.4 bước 2 (mọi bảng trong model EF có trong từ điển dạng `schema.bang` hoặc được miễn ở từ điển mục 7).

**DT-DB-04 (BẮT BUỘC) — Cột.**

| Loại cột | Mẫu | Ví dụ |
|---|---|---|
| Khóa chính | `id` (`uuid`) | `id` |
| Thuộc tính riêng của bảng | không lặp tên bảng | `vai_tro.ma`, `vai_tro.ten` (không `vai_tro.ma_vai_tro`) |
| Khóa ngoại | `<khai_niem>_id`; nhiều tham chiếu cùng bảng hoặc vai trò ngữ nghĩa riêng: `<vai_tro_ngu_nghia>_id` | `vai_tro_id`, `don_vi_cha_id`, `don_vi_ap_dung_id` |
| Tham chiếu sang module khác (không có FK constraint xuyên schema) | như khóa ngoại | `nguoi_nhan_id` trong `thong_bao.thong_diep`, `don_vi_ap_dung_id` trong `phan_quyen.phan_cong_vai_tro` |
| Tham chiếu tới chủ thể có thể thuộc nhiều loại | cặp `chu_the_id` + `loai_chu_the` (giá trị enum `LoaiChuThe`), kèm `ck_<bang>_loai_chu_the_hop_le` | `phan_quyen.phan_cong_vai_tro.chu_the_id` + `loai_chu_the` (người dùng hoặc tài khoản dịch vụ); `nhat_ky.nhat_ky_kiem_toan.chu_the_id` + `loai_chu_the` |
| Tham chiếu đa hình tới bản ghi nghiệp vụ | cặp `loai_doi_tuong` + `doi_tuong_id` | `nhat_ky_kiem_toan.loai_doi_tuong`, `tep_tin.tep.doi_tuong_id` |
| Bool | `la_`, `co_`, `da_`, `duoc_`, `yeu_cau_` | `la_vai_tro_he_thong`, `da_xoa`, `yeu_cau_mfa` |
| Mốc thời gian (UTC, `timestamptz`) | `thoi_diem_<su_kien>` | `thoi_diem_tao`, `thoi_diem_thu_hoi` |
| Ngày (`date`) | `ngay_<…>` | `ngay_sinh` |
| Số lượng, số đếm | `so_<…>`, `so_lan_<…>` | `so_lan_thu_lai` |
| Thời lượng/kích thước dạng số | `integer`/`bigint`, kết thúc bằng đơn vị (DT-CHUYEN-07) | `thoi_gian_tam_khoa_phut`, `kich_thuoc_byte`, `so_ngay_giu_lai` |
| Cột kiểm toán chuẩn | `thoi_diem_tao`, `tao_boi_id`, `thoi_diem_cap_nhat`, `cap_nhat_boi_id` | |
| Xóa mềm | `da_xoa`, `thoi_diem_xoa`, `xoa_boi_id` | |
| Concurrency token | dùng cột hệ thống `xmin` của PostgreSQL, ánh xạ vào thuộc tính `ConcurrencyToken` (`uint`) | không tạo cột riêng |
| Cột kế thừa từ thư viện (Identity) | snake_case của tên thuộc tính thư viện; danh sách đủ 14 cột ở từ điển mục 7 | `user_name`, `normalized_user_name`, `email`, `normalized_email`, `email_confirmed`, `password_hash`, `security_stamp`, `concurrency_stamp`, `phone_number`, `phone_number_confirmed`, `two_factor_enabled`, `lockout_end`, `lockout_enabled`, `access_failed_count` |

❌ `created_at`, `is_deleted`, `ngay_tao` (cho mốc thời gian), `idVaiTro`, `vai_tro_fk`, `nguoiDungId`, `nguoi_dung_id` trong `phan_cong_vai_tro` (chủ thể có thể là tài khoản dịch vụ).
*Kiểm chứng:* test model EF — regex DT-DB-01; tên cột không bắt đầu bằng tên bảng chứa nó; cột `timestamptz` bắt đầu bằng `thoi_diem_` hoặc là `hieu_luc_tu`/`hieu_luc_den`/`lockout_end`; cột `date` bắt đầu bằng `ngay_`; cột `boolean` bắt đầu bằng một trong 5 tiền tố (trừ cột thư viện ở từ điển mục 7); cột `chu_the_id` luôn đi cùng cột `loai_chu_the` trong cùng bảng; cột `doi_tuong_id` luôn đi cùng `loai_doi_tuong`.

**DT-DB-05 (BẮT BUỘC) — Khóa, chỉ mục, ràng buộc.**

| Đối tượng | Mẫu | Ví dụ |
|---|---|---|
| Khóa chính | `pk_<bang>` | `pk_vai_tro` |
| Khóa ngoại | `fk_<bang>_<bang_tham_chieu>_<cot>` | `fk_vai_tro_quyen_han_vai_tro_vai_tro_id` |
| Chỉ mục (kể cả unique) | `ix_<bang>_<cot>[_<cot>…]` | `ix_vai_tro_ma`, `ix_phan_cong_vai_tro_chu_the_id_vai_tro_id` |
| Check constraint | `ck_<bang>_<mo_ta>` | `ck_phan_cong_vai_tro_hieu_luc_hop_le` |
| Exclusion constraint | `ex_<bang>_<mo_ta>` | `ex_phan_cong_vai_tro_trung_hieu_luc` |
| View | `v_<mo_ta>` | `v_quyen_han_hieu_luc` |
| Hàm | `fn_<mo_ta>` | `fn_tao_hash_nhat_ky_kiem_toan` |
| Trigger | `trg_<bang>_<mo_ta>` | `trg_nhat_ky_kiem_toan_chong_sua_doi` |
| Sequence | `<bang>_<cot>_seq` (mặc định PostgreSQL) | `nhat_ky_kiem_toan_so_thu_tu_seq` |

Ba dòng đầu trùng đúng đầu ra mặc định của EF Core + `UseSnakeCaseNamingConvention()`, nên không cấu hình tay (trừ chỉ mục Identity: thư viện đặt tên `UserNameIndex`/`EmailIndex`, cấu hình EF phải đổi thành `ix_tai_khoan_normalized_user_name`, `ix_tai_khoan_normalized_email`). **Khi tên sinh ra vượt 63 byte**, phải đặt tên tường minh bằng `HasDatabaseName`/`HasConstraintName`, rút gọn bằng cách thay đoạn `<bang_tham_chieu>` bằng tên khái niệm ngắn nhất không trùng, và ghi chú lý do trong cấu hình EF.
*Kiểm chứng:* test model EF kiểm tra tiền tố và cấu trúc của khóa chính, khóa ngoại, chỉ mục, check constraint theo bảng trên; view, hàm, trigger, sequence (tạo bằng SQL trong migration) kiểm bằng integration test đọc `pg_catalog` sau khi chạy migration: tên khớp regex `^(v|fn)_[a-z0-9_]+$`, `^trg_<bang>_[a-z0-9_]+$`, `^<bang>_<cot>_seq$`.

**DT-DB-06 (BẮT BUỘC) — Chỉ mục unique có điều kiện xóa mềm** vẫn theo mẫu `ix_…` và có bộ lọc `da_xoa = false`; không thêm hậu tố riêng.
*Kiểm chứng:* test model EF — với bảng có cột `da_xoa`, mọi chỉ mục unique có `Filter` chứa `da_xoa = false` và tên bắt đầu bằng `ix_`.

**DT-DB-07 (BẮT BUỘC) — Bảng do thư viện sở hữu.**
- Bảng của thực thể **ta kế thừa** đặt theo tên khái niệm của ta: `IdentityUser` → `dinh_danh.tai_khoan`.
- Bảng thư viện **ta không kế thừa** đặt `<tien_to_thu_vien>_<ten_thuc_the_thu_vien_so_it>` trong schema của module sở hữu: `dinh_danh.identity_user_claim`, `dinh_danh.identity_user_login`, `dinh_danh.identity_user_token`, `dinh_danh.identity_user_passkey`, `dinh_danh.openiddict_application`, `dinh_danh.openiddict_authorization`, `dinh_danh.openiddict_scope`, `dinh_danh.openiddict_token`.
- Bảng do thư viện tự tạo và tự quản lý tên (outbox/inbox của thư viện messaging, bảng của Quartz.NET/Hangfire, bảng Data Protection keys): giữ tên thư viện, chỉ cấu hình schema về module sở hữu (bảng outbox của module nào nằm trong schema module đó). Bảng nằm trong model EF được miễn theo dòng cụ thể ở từ điển mục 7.
- Không dùng bảng role của Identity (`AspNetRoles`, `identity_role`, `identity_user_role`, `identity_role_claim`): DbContext của DinhDanh kế thừa `IdentityUserContext<TaiKhoan, Guid, …>` (không có role); vai trò thuộc module PhanQuyen (`phan_quyen.vai_tro`).
*Kiểm chứng:* test model EF — bảng ánh xạ kiểu thư viện có tên đúng danh sách trên; không tồn tại bảng có tên chứa `role`; test từ điển mục 9.4 bước 2 với danh sách miễn trừ ở từ điển mục 7.

**DT-DB-08 (BẮT BUỘC) — Bảng của module chỉ nằm trong schema của module đó**; không module nào tạo bảng trong schema module khác.
*Kiểm chứng:* test model EF — mọi bảng của `<TenModule>DbContext` có schema = snake_case `<TenModule>`; integration test sau migration: mọi bảng trong schema `x` thuộc model của đúng một `DbContext` của module `x` hoặc được miễn ở từ điển mục 7.

**DT-DB-09 (BẮT BUỘC) — Giá trị enum lưu dạng `text`** bằng đúng tên thành viên enum (PascalCase): `pham_vi_du_lieu = 'DonViVaCapDuoi'`. Lý do: nhật ký kiểm toán và người vận hành đọc dữ liệu thô phải hiểu được giá trị mà không cần tra mã nguồn (yêu cầu truy vết của cấp độ 3). Có `ck_<bang>_<cot>_hop_le` liệt kê các giá trị hợp lệ.
*Kiểm chứng:* test model EF — mọi thuộc tính enum có kiểu cột `text` và có check constraint tên `ck_<bang>_<cot>_hop_le` chứa đúng tập tên thành viên enum.

## 8. API HTTP

**DT-API-01 (BẮT BUỘC) — Mẫu đường dẫn API nghiệp vụ.** Đường dẫn có dạng `/api/v{major}/{module}[/cua-toi]/{phần còn lại}` với `{phần còn lại}` là **đúng một** trong các dạng sau (tối đa một cấp tài nguyên con):

| # | Dạng `{phần còn lại}` | Dùng cho |
|---|---|---|
| 1 | `{khai-niem}` | tập hợp |
| 2 | `{khai-niem}/{hanh-dong}` | hành động trên tập hợp |
| 3 | `{khai-niem}/{id}` | một đối tượng |
| 4 | `{khai-niem}/{id}/{hanh-dong}` | hành động trên một đối tượng |
| 5 | `{khai-niem}/{khaiNiemId}/{khai-niem-con}` | tập tài nguyên con của một đối tượng |
| 6 | `{khai-niem}/{khaiNiemId}/{khai-niem-con}/{khaiNiemConId}` | một tài nguyên con |
| 7 | `{hanh-dong}` | chỉ sau `cua-toi`: hành động trên tài khoản của chính chủ thể (`/cua-toi/doi-mat-khau`) |

- `{module}` là tên module dạng kebab: `dinh-danh`, `phan-quyen`, `to-chuc`, `nhat-ky`, `cau-hinh`, `thong-bao`, `tep-tin`, `tac-vu-nen` (và module dự án). **Lý do có đoạn module:** (1) không trùng tài nguyên giữa các module và giữa base với module nghiệp vụ của dự án sau; (2) đường dẫn tự cho biết module sở hữu, khớp tiền tố permission code và tag OpenAPI; (3) BFF/YARP và rate limiting cấu hình được theo module bằng tiền tố đường dẫn.
- `{khai-niem}`, `{khai-niem-con}`: kebab-case không dấu, **số ít**, lấy từ cột "Đoạn URL" của dòng khái niệm trong từ điển. `{hanh-dong}`: cột "Đoạn URL" của dòng động từ (từ điển mục 3.10).
- Phiên bản: chỉ số major trong đường dẫn (`v1`, `v2`), qua Asp.Versioning kiểu URL segment.

✅ `GET /api/v1/phan-quyen/vai-tro`, `GET /api/v1/phan-quyen/vai-tro/{id}`, `GET /api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han`, `DELETE /api/v1/phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}`, `POST /api/v1/dinh-danh/tai-khoan/{id}/khoa`, `POST /api/v1/nhat-ky/nhat-ky-kiem-toan/xuat`, `GET /api/v1/dinh-danh/cua-toi/phien-dang-nhap`.
❌ `/api/v1/vai-tro` (thiếu module), `/api/v1/phan-quyen/vai-tros`, `/api/v1/phan-quyen/VaiTro`, `/api/v1/phan-quyen/vai_tro`, `/api/v1/phan-quyen/roles`, `/api/phan-quyen/vai-tro` (thiếu phiên bản), `/api/v1/phan-quyen/vai-tro/lay-danh-sach`, `/api/v1/phan-quyen/vai-tro/{id}/gan` (gán dùng tài nguyên con), `/api/v1/to-chuc/don-vi/{donViId}/ho-so-nguoi-dung/{id}/chuc-vu` (quá một cấp).
*Kiểm chứng:* integration test duyệt `EndpointDataSource` của host: mọi route dưới `/api/` khớp regex `^/api/v[1-9][0-9]*/[a-z]+(-[a-z]+)*(/cua-toi)?(/[a-z0-9]+(-[a-z0-9]+)*(/\{(id|ma)\}(/[a-z0-9]+(-[a-z0-9]+)*)?|/\{[a-z][A-Za-z0-9]*Id\}/[a-z0-9]+(-[a-z0-9]+)*(/\{[a-z][A-Za-z0-9]*Id\})?|/[a-z0-9]+(-[a-z0-9]+)*)?)?$`; đoạn module thuộc M; mỗi đoạn tĩnh còn lại có trong cột "Đoạn URL" của từ điển hoặc là `cua-toi` (từ điển mục 9.4 bước 3).

**DT-API-02 (BẮT BUỘC) — Ánh xạ động từ chuẩn → HTTP.** Động từ không có trong bảng này không được có endpoint HTTP (ví dụ `CachLy`, `DonDep`, `KhoiTao`, `DongBo` chạy nội bộ).

| Động từ chuẩn | HTTP | Đường dẫn (sau đoạn module) | Ví dụ |
|---|---|---|---|
| `LayDanhSach` (quyền `Xem`) | `GET` | dạng 1 hoặc 5 | `GET /phan-quyen/vai-tro`, `GET /phan-quyen/vai-tro/{vaiTroId}/quyen-han` |
| `Lay` (quyền `Xem`) | `GET` | dạng 3 hoặc 6 | `GET /phan-quyen/vai-tro/{id}` |
| `Tao` | `POST` | dạng 1 | `POST /phan-quyen/phan-cong-vai-tro` |
| `CapNhat` | `PUT` | dạng 3 | `PUT /phan-quyen/vai-tro/{id}` |
| `Xoa` (xóa mềm) | `DELETE` | dạng 3 | `DELETE /phan-quyen/phan-cong-vai-tro/{id}` |
| `KhoiPhuc` | `POST` | dạng 4 | `POST /phan-quyen/vai-tro/{id}/khoi-phuc` |
| `Gan` (thêm vào bảng nối thuần túy) | `POST` | dạng 5, thân `{ "<khaiNiemCon>Id": "…" }` | `POST /phan-quyen/vai-tro/{vaiTroId}/quyen-han` thân `{ "quyenHanId": "…" }` |
| `HuyGan` (gỡ khỏi bảng nối thuần túy) | `DELETE` | dạng 6 | `DELETE /phan-quyen/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}` |
| `TaiXuong` | `GET` | dạng 4 | `GET /tep-tin/tep/{id}/tai-xuong` |
| `TaiLen`, `Xuat`, `Nhap`, `KiemTraToanVen` (trên tập hợp) | `POST` | dạng 2 | `POST /tep-tin/tep/tai-len`, `POST /nhat-ky/nhat-ky-an-ninh/kiem-tra-toan-ven` |
| `Khoa`, `MoKhoa`, `ThuHoi`, `KichHoat`, `HuyKichHoat`, `DatLaiMatKhau`, `DatLaiMfa`, `Gui`, `GuiLai`, `DanhDauDaDoc`, `ChayNgay`, `RutLai` (trên một đối tượng) | `POST` | dạng 4 | `POST /dinh-danh/tai-khoan/{id}/dat-lai-mfa`, `POST /tac-vu-nen/tac-vu/{ma}/chay-ngay` |
| `DangKy`, `HuyDangKy`, `TaoLai`, `XacNhan` (chỉ tự phục vụ) | `POST` | sau `cua-toi`: dạng 2 hoặc 4 | `POST /dinh-danh/cua-toi/passkey/dang-ky`, `POST /dinh-danh/cua-toi/passkey/{id}/huy-dang-ky`, `POST /dinh-danh/cua-toi/totp/huy-dang-ky`, `POST /dinh-danh/cua-toi/recovery-code/tao-lai`, `POST /dinh-danh/cua-toi/email/xac-nhan` |
| `DoiMatKhau` (chỉ tự phục vụ) | `POST` | sau `cua-toi`: dạng 7 | `POST /dinh-danh/cua-toi/doi-mat-khau` |

**Bảng nối:** bảng nối thuần túy (ví dụ `VaiTroQuyenHan`) chỉ được thao tác qua `Gan`/`HuyGan` trên tài nguyên con của đối tượng sở hữu; tên slice là `GanVaiTroQuyenHan`, `HuyGanVaiTroQuyenHan`; permission code là `PhanQuyen.VaiTroQuyenHan.Gan`, `PhanQuyen.VaiTroQuyenHan.HuyGan`. Bảng nối mang nghĩa nghiệp vụ riêng (ví dụ `PhanCongVaiTro`) là tài nguyên riêng với `Tao`/`CapNhat`/`Xoa`/`LayDanhSach`: `POST /api/v1/phan-quyen/phan-cong-vai-tro` thân `{ "chuTheId": "…", "loaiChuThe": "TaiKhoanDichVu", "vaiTroId": "…", "phamViDuLieu": "DonViVaCapDuoi", "donViApDungId": "…", "hieuLucTu": "2026-12-01T00:00:00Z", "hieuLucDen": null }`.
*Kiểm chứng:* integration test đọc OpenAPI: với mỗi operation, động từ đầu của `operationId` (tên slice) và cặp (HTTP method, dạng đường dẫn) phải khớp một dòng của bảng trên; đoạn `{hanh-dong}` cuối đường dẫn (nếu có) bằng kebab-case của động từ đầu tên slice.

**DT-API-03 (BẮT BUỘC) — Tham số route** camelCase: `{id}` cho đối tượng chính ở dạng 3, 4; `{<khaiNiem>Id}` cho đối tượng cha và `{<khaiNiemCon>Id}` cho tài nguyên con ở dạng 5, 6 (`/vai-tro/{vaiTroId}/quyen-han/{quyenHanId}`). Khái niệm không có `Id` (khai báo trong mã, ví dụ `TacVu`) dùng `{ma}`.
*Kiểm chứng:* regex của DT-API-01 (tham số chỉ được là `{id}`, `{ma}` hoặc `{<x>Id}`); integration test kiểm tra `{<x>Id}` có `<x>` là camelCase của khái niệm đứng ngay trước nó trong đường dẫn.

**DT-API-04 (BẮT BUỘC) — Query string** camelCase. Tham số lọc dùng tên thuộc tính tiếng Việt (`donViId`, `trangThai`). Lọc theo khoảng: cột `timestamptz` dùng `tuThoiDiem`/`denThoiDiem`; cột `date` dùng `tuNgay`/`denNgay`. Tham số kỹ thuật của building block dùng tiếng Anh cố định: `page`, `pageSize`, `sort` (giá trị là tên thuộc tính camelCase, tiền tố `-` cho giảm dần: `sort=-thoiDiemTao`), `q` (tìm kiếm tự do).
❌ `?trang=1&kichThuocTrang=20`, `?don_vi_id=…`, `?DonViId=…`, `?tuNgay=…` khi lọc trên `thoi_diem_tao`.
*Kiểm chứng:* integration test đọc OpenAPI: mọi tham số `in: query` khớp `^[a-z][A-Za-z0-9]*$`, thuộc {`page`, `pageSize`, `sort`, `q`} hoặc qua test từ điển; tham số tiền tố `tu`/`den` theo sau là `ThoiDiem…` khi kiểu `date-time`, là `Ngay…` khi kiểu `date`.

**DT-API-05 (BẮT BUỘC) — Thân JSON** dùng camelCase không dấu: `{ "ma": "QuanTriHeThong", "ten": "Quản trị hệ thống", "yeuCauMfa": true }`; tham chiếu sang khái niệm khác mang tên khái niệm: `{ "vaiTroId": "…", "donViApDungId": "…" }`. ❌ `"Ma"`, `"ma_vai_tro"`, `"roleCode"`, `"maVaiTro"` (lặp tên khái niệm trong thân của chính khái niệm đó).
*Kiểm chứng:* `JsonSerializerOptions` của host dùng `JsonNamingPolicy.CamelCase` (integration test tuần tự hóa một DTO và so khớp tên thuộc tính); test từ điển trên tên thuộc tính DTO (mục 6.2).

**DT-API-06 (BẮT BUỘC) — Header** dùng tên chuẩn tiếng Anh: `X-Correlation-Id`, `Idempotency-Key`, `If-Match`/`ETag` (khi truyền concurrency token qua header), `X-CSRF-TOKEN` (header chống CSRF giữa SPA và BFF; giá trị đọc từ cookie `__Host-<maduan>-csrf`, DT-KHAC-11). Không tạo header tiếng Việt. Khi concurrency token đi trong thân JSON, tên thuộc tính là `concurrencyToken`.
*Kiểm chứng:* test tìm kiếm chuỗi trong mã nguồn — tên header chỉ được khai báo tập trung trong lớp hằng `HttpHeaderNames` của BuildingBlocks (theo mẫu `HeaderNames` của ASP.NET Core) với đúng 4 giá trị tự đặt trên (`X-Correlation-Id`, `Idempotency-Key`, `X-CSRF-TOKEN`, và tên chuẩn `If-Match`/`ETag` dùng hằng của `Microsoft.Net.Http.Headers.HeaderNames`); frontend dùng `withXsrfConfiguration({ cookieName: '__Host-<maduan>-csrf', headerName: 'X-CSRF-TOKEN' })` (review thủ công, đạt khi giá trị trùng khớp).

**DT-API-07 (BẮT BUỘC) — Đường dẫn giao thức/hạ tầng giữ tiếng Anh theo chuẩn:**
- OIDC (OpenIddict): `/connect/authorize`, `/connect/token`, `/connect/userinfo`, `/connect/logout`, `/connect/revoke`, `/connect/introspect`, `/.well-known/openid-configuration`, `/.well-known/jwks`.
- BFF: `/bff/login`, `/bff/logout`, `/bff/session` (thông tin phiên BFF hiện tại cho SPA).
- Health: `/health/live`, `/health/ready`. OpenAPI: `/openapi/v1.json`; Scalar: `/scalar` (chỉ môi trường Development).
- SignalR: `/hubs/<module-kebab>` → `/hubs/thong-bao`.
*Kiểm chứng:* integration test duyệt `EndpointDataSource`: mọi route **không** bắt đầu bằng `/api/` phải nằm trong danh sách trên (so khớp nguyên văn, riêng SignalR so khớp `^/hubs/<module-kebab>$`); `/scalar` không tồn tại khi `ASPNETCORE_ENVIRONMENT=Production`.

**DT-API-08 (BẮT BUỘC) — Enum trong JSON** là chuỗi = tên thành viên (`"phamViDuLieu": "DonViVaCapDuoi"`), thời điểm là ISO 8601 UTC có hậu tố `Z`.
*Kiểm chứng:* integration test tuần tự hóa DTO chứa enum và `DateTimeOffset`: giá trị enum là chuỗi tên thành viên; thời điểm khớp `^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?Z$`.

**DT-API-09 (BẮT BUỘC) — OpenAPI:** `operationId` = tên slice (`TaoVaiTro`); tag = tên module PascalCase (`PhanQuyen`).
*Kiểm chứng:* integration test đọc `/openapi/v1.json`: mọi operation có `operationId` là tên một kiểu `<operationId>Command`/`<operationId>Query` tồn tại, và đúng một tag thuộc M.

**DT-API-10 (BẮT BUỘC) — Thao tác tự phục vụ (`cua-toi`).** Thao tác chủ thể hiện tại thực hiện trên dữ liệu của chính mình (xem/thu hồi phiên đăng nhập của tôi, thiết bị của tôi, hồ sơ của tôi, đổi mật khẩu, đăng ký/hủy đăng ký TOTP và passkey, tạo lại recovery code, xác nhận email/số điện thoại, thông điệp trong ứng dụng của tôi) dùng đoạn `cua-toi` ngay sau đoạn module:
- Đường dẫn: `/api/v{n}/{module}/cua-toi/…` theo các dạng ở DT-API-01. Ví dụ: `GET /api/v1/dinh-danh/cua-toi/phien-dang-nhap`, `POST /api/v1/dinh-danh/cua-toi/phien-dang-nhap/{id}/thu-hoi`, `GET /api/v1/dinh-danh/cua-toi/thiet-bi`, `GET /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung`, `PUT /api/v1/to-chuc/cua-toi/ho-so-nguoi-dung`, `GET /api/v1/thong-bao/cua-toi/thong-diep`, `POST /api/v1/thong-bao/cua-toi/thong-diep/{id}/danh-dau-da-doc`.
- Tên slice: `<DongTu><KhaiNiem>CuaToi` hoặc `<DongTu>CuaToi` cho dạng 7 (`LayDanhSachPhienDangNhapCuaToi`, `ThuHoiPhienDangNhapCuaToi`, `CapNhatHoSoNguoiDungCuaToi`, `DoiMatKhauCuaToi`, `DangKyPasskeyCuaToi`, `TaoLaiRecoveryCodeCuaToi`). Endpoint quản trị tương ứng không có `CuaToi` (`ThuHoiPhienDangNhap` tại `POST /api/v1/dinh-danh/phien-dang-nhap/{id}/thu-hoi`).
- Phân quyền: chỉ yêu cầu chủ thể đã xác thực có `LoaiChuThe.NguoiDung`; **không** có permission code (DT-QH-04). Handler luôn lọc theo `IChuTheHienTai.NguoiDungId`; đường dẫn, query và thân **không** được chứa id của chủ thể (`taiKhoanId`, `nguoiDungId`, `chuTheId`).
*Kiểm chứng:* integration test duyệt endpoint: route chứa `/cua-toi/` ⇔ `operationId` kết thúc bằng `CuaToi`; endpoint đó có metadata yêu cầu xác thực và không có policy permission code; tham số route/query/thân của nó không có tên `taiKhoanId`, `nguoiDungId`, `chuTheId`; integration test chức năng cho mỗi slice `…CuaToi`: chủ thể A không đọc/sửa được dữ liệu của chủ thể B.

## 9. Permission code (mã quyền hạn)

**DT-QH-01 (BẮT BUỘC) — Định dạng: `<Module>.<KhaiNiem>.<HanhDong>`**, đúng 3 đoạn, mỗi đoạn PascalCase không dấu, phân tách bằng dấu chấm.

```
Regex: ^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$
```

- `<Module>`: thuộc tập M (8 module hoặc module dự án đã đăng ký trong từ điển dự án). **Không** dùng `HeThong`.
- `<KhaiNiem>`: định danh code của một dòng khái niệm trong từ điển thuộc module đó (với bảng nối: khái niệm bảng nối, ví dụ `VaiTroQuyenHan`).
- `<HanhDong>`: định danh code của một dòng từ điển mục 3.10.
- So sánh phân biệt hoa thường (`StringComparison.Ordinal`); cột `phan_quyen.quyen_han.ma` có unique index.

✅ `PhanQuyen.VaiTro.Tao`, `PhanQuyen.VaiTro.Xem`, `PhanQuyen.VaiTroQuyenHan.Gan`, `DinhDanh.TaiKhoan.Khoa`, `DinhDanh.TaiKhoan.DatLaiMfa`, `DinhDanh.PhienDangNhap.ThuHoi`, `NhatKy.NhatKyKiemToan.Xuat`, `ToChuc.HoSoNguoiDung.XemDayDu`, `TacVuNen.TacVu.ChayNgay`, `TacVuNen.LanChay.Xem`, `TepTin.Tep.TaiLen`, `ThongBao.ThongDiep.GuiLai`.
❌ `phan_quyen:vai_tro:tao`, `phan-quyen.vai-tro.tao`, `PhanQuyen.VaiTro` (thiếu hành động), `PhanQuyen.VaiTro.Tao.TatCa` (thừa đoạn), `Role.Create`, `PhanQuyen.VaiTro.Them` (`Them` không phải động từ chuẩn), `PhanQuyen.VaiTro.QuanLy` (cấm quyền "quản lý" gộp nhiều hành động — mỗi hành động một quyền), `HeThong.VaiTro.Xem` (`HeThong` chỉ dùng cho mã lỗi).
*Kiểm chứng:* test reflection mục DT-QH-02 + test từ điển bước E (từ điển mục 9.3).

**Lý do chọn định dạng này (thay cho `phan-quyen:vai-tro:tao` hoặc `phan_quyen.vai_tro.tao`):**
1. Mỗi đoạn trùng nguyên văn một định danh trong từ điển → test kiểm tra từng đoạn mà không cần biến đổi, và review bằng mắt không phải dịch qua lại.
2. Trùng cấu trúc hằng số trong mã: `PhanQuyenQuyenHan.VaiTro.Tao` có giá trị `"PhanQuyen.VaiTro.Tao"`, nên tìm kiếm toàn văn tìm ra cả nơi khai báo lẫn nơi dùng.
3. Dùng trực tiếp làm tên policy ASP.NET Core và làm khóa tra cứu, không cần ký tự đặc biệt cần escape trong JSON, URL query, cấu hình.
4. Đoạn đầu là tên module → biết ngay module sở hữu; module nghiệp vụ của dự án sau không thể trùng mã với base.
5. Phạm vi dữ liệu (`PhamViDuLieu`) **không** nằm trong permission code mà nằm trong `PhanCongVaiTro`, tránh nhân bản quyền theo phạm vi (`…Xem.DonVi`, `…Xem.ToanHeThong`).

**DT-QH-02 (BẮT BUỘC) — Khai báo trong mã:**

```csharp
namespace BaseAuth.Modules.PhanQuyen.Contracts;

public static class PhanQuyenQuyenHan
{
    public static class VaiTro
    {
        public const string Xem = "PhanQuyen.VaiTro.Xem";
        public const string Tao = "PhanQuyen.VaiTro.Tao";
        public const string CapNhat = "PhanQuyen.VaiTro.CapNhat";
        public const string Xoa = "PhanQuyen.VaiTro.Xoa";
    }

    public static class VaiTroQuyenHan
    {
        public const string Gan = "PhanQuyen.VaiTroQuyenHan.Gan";
        public const string HuyGan = "PhanQuyen.VaiTroQuyenHan.HuyGan";
    }
}
```

Tên hằng = đoạn `<HanhDong>`; tên lớp lồng = đoạn `<KhaiNiem>`; lớp ngoài = `<Module>QuyenHan`. Giá trị chuỗi phải bằng ghép các tên đó.
*Kiểm chứng:* test phản chiếu (reflection) duyệt mọi lớp `*QuyenHan` trong `*.Modules.*.Contracts`: kiểm tra regex, kiểm tra giá trị = `<tên lớp ngoài bỏ "QuyenHan">.<tên lớp lồng>.<tên hằng>`, kiểm tra từng đoạn theo DT-QH-01, kiểm tra không trùng.

**DT-QH-03 (BẮT BUỘC) — Mã vai trò hệ thống** PascalCase không dấu, lấy từ từ điển: `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien`. Mã vai trò do người dùng tạo tại runtime: PascalCase không dấu theo regex `^[A-Z][A-Za-z0-9]{1,63}$` (validator chặn), không bắt buộc có trong từ điển vì là dữ liệu.
*Kiểm chứng:* test seed — mã của mọi vai trò có `la_vai_tro_he_thong = true` thuộc đúng tập 3 định danh trên; unit test `TaoVaiTroValidator` với ca hợp lệ/không hợp lệ của regex.

**DT-QH-04 (BẮT BUỘC) — Mỗi endpoint nghiệp vụ yêu cầu đúng một permission code**, trừ endpoint tự phục vụ `cua-toi` (DT-API-10) chỉ yêu cầu xác thực. Tên policy ASP.NET Core = permission code.
*Kiểm chứng:* integration test duyệt `EndpointDataSource`: mọi route dưới `/api/` không chứa `/cua-toi/` có đúng một `AuthorizeAttribute`/metadata với `Policy` khớp regex DT-QH-01 và tồn tại trong tập hằng `*QuyenHan`; route chứa `/cua-toi/` không có policy permission code.

## 10. Các loại tên khác

**DT-KHAC-01 (BẮT BUỘC) — Mã lỗi** `<Module>.<KhaiNiem>.<MoTaLoi>`, cùng regex với permission code; đoạn thứ ba mô tả lỗi bằng tiếng Việt không dấu PascalCase. Lỗi xuyên suốt không thuộc module dùng đoạn đầu `HeThong` (`HeThong.Request.KhongHopLe`, `HeThong.TaiNguyen.KhongTimThay`, `HeThong.ConcurrencyToken.XungDot`). Trong ProblemDetails (RFC 9457): thuộc tính mở rộng `code` chứa mã lỗi; `type` = `urn:<maduan>:loi:<MaLoi>` với `<MaLoi>` **giữ nguyên** (không đổi kiểu chữ) và `<maduan>` là mã của dự án định nghĩa lỗi đó (`baseauth` cho lỗi của BuildingBlocks và 8 module hệ thống, DT-NET-10); các thuộc tính mở rộng khác giữ tên tiếng Anh chuẩn `traceId`, `correlationId`, `errors`.
✅ `PhanQuyen.VaiTro.MaDaTonTai` → `type` = `urn:baseauth:loi:PhanQuyen.VaiTro.MaDaTonTai`; `DinhDanh.TaiKhoan.DaBiKhoa`; `PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu`. ❌ `ROLE_CODE_EXISTS`, `ERR_001`, `PhanQuyen.MaDaTonTai`, `urn:baseauth:loi:phan-quyen.vai-tro.ma-da-ton-tai`.
*Kiểm chứng:* test reflection duyệt mọi lớp `*Errors`: mã lỗi khớp regex DT-QH-01, đoạn đầu thuộc M ∪ {`HeThong`}, đoạn 2 là khái niệm từ điển, đoạn 3 qua test từ điển, không trùng; integration test gây một lỗi `MaDaTonTai` và kiểm tra `code`, `type` của ProblemDetails.

**DT-KHAC-02 (BẮT BUỘC) — Mã tham số hệ thống** (module CauHinh) `<Module>.<KhaiNiem>.<TenThamSo>`, cùng regex, đoạn đầu thuộc M, tuân DT-CHUYEN-07 về đơn vị: `NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`, `TepTin.Tep.KichThuocToiDaByte`.
*Kiểm chứng:* test reflection duyệt hằng mã tham số (lớp `<TenModule>ThamSoHeThong` trong `*.Contracts`, cấu trúc như DT-QH-02: `NhatKyThamSoHeThong.NhatKyKiemToan.SoNgayGiuLai`) theo regex, đoạn đầu, test từ điển và quy tắc đơn vị DT-CHUYEN-07 khi `KieuDuLieu` là `SoNguyen` và tên bắt đầu bằng `ThoiGian`/`KichThuoc`.

**DT-KHAC-03 (BẮT BUỘC) — Mã danh mục và mã mục danh mục.** Mã danh mục PascalCase không dấu, có trong từ điển (`LoaiDonVi`, `ChucVu`); mã mục danh mục do người dùng nhập là dữ liệu, validator chỉ ép regex `^[A-Za-z0-9_.-]{1,64}$`.
*Kiểm chứng:* test seed — mã của mọi danh mục seed là định danh code có trong từ điển; unit test validator mã mục danh mục.

**DT-KHAC-04 (BẮT BUỘC) — Mã mẫu thông báo, mã tác vụ, feature flag: 2 đoạn `<Module>.<Ten>`** cùng regex `^[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*$`, đoạn đầu thuộc M.
- Mã mẫu thông báo `<Module>.<SuKien>`: `DinhDanh.DatLaiMatKhau`, `DinhDanh.TaiKhoanDaBiKhoa`.
*Kiểm chứng:* test reflection duyệt hằng mã mẫu (lớp `<TenModule>MauThongBao` trong `*.Contracts`): regex, đoạn đầu thuộc M, đoạn 2 qua test từ điển, không trùng; test seed — mọi bản ghi `thong_bao.mau_thong_bao.ma` thuộc tập hằng đó.

**DT-KHAC-05 (BẮT BUỘC) — Mã tác vụ** `<Module>.<TenJob bỏ hậu tố Job>` (2 đoạn, regex DT-KHAC-04): lớp `DonDepPhienDangNhapHetHanJob` của module DinhDanh có mã `DinhDanh.DonDepPhienDangNhapHetHan`.
*Kiểm chứng:* test reflection duyệt mọi lớp có hậu tố `Job`: mã tác vụ đăng ký với thư viện lập lịch (đọc qua hằng `MaTacVu` khai báo trên lớp) bằng `<TenModule của assembly>.<tên lớp bỏ "Job">`, không trùng.

**DT-KHAC-06 (BẮT BUỘC) — Cấu hình ứng dụng (appsettings, biến môi trường).**
- Section cấp module: `Modules:<TenModule>:<TenOptions bỏ hậu tố Options>` → `Modules:ThongBao:Smtp:Host`; biến môi trường tương ứng `Modules__ThongBao__Smtp__Host`. Options của building block: `BuildingBlocks:<TenOptions bỏ hậu tố Options>` → `BuildingBlocks:CorrelationId:…`.
- Section kỹ thuật dùng chung giữ tên tiếng Anh của thư viện/building block: `Serilog`, `OpenTelemetry`, `RateLimiting`, `ConnectionStrings`.
- Tên tài nguyên Aspire và khóa connection string: kebab-case tiếng Anh theo hạ tầng: `postgres`, `<maduan>-db`, `redis`, `minio`, `mailpit`, `clamav` → `ConnectionStrings:baseauth-db` (trong repo base).
*Kiểm chứng:* test đọc `appsettings*.json` của mọi host: khóa cấp 1 thuộc {`Modules`, `BuildingBlocks`, `Serilog`, `OpenTelemetry`, `RateLimiting`, `ConnectionStrings`, `FeatureManagement`, `Logging`, `AllowedHosts`, `Kestrel`}; khóa cấp 2 dưới `Modules` thuộc M; khóa cấp 3 dưới `Modules:<TenModule>` và khóa cấp 2 dưới `BuildingBlocks` bằng tên một lớp `*Options` của module/building block đó bỏ hậu tố; khóa dưới `ConnectionStrings` khớp `^[a-z0-9]+(-[a-z0-9]+)*$`.

**DT-KHAC-07 (BẮT BUỘC) — Feature flag** `<Module>.<TenTinhNang>` (2 đoạn, regex DT-KHAC-04): `DinhDanh.DangNhapLdap`, `DinhDanh.Passkey`.
*Kiểm chứng:* test reflection duyệt hằng feature flag (lớp `<TenModule>FeatureFlag` trong `*.Contracts`): regex, đoạn đầu thuộc M, đoạn 2 qua test từ điển; test đọc section `FeatureManagement` trong appsettings: mọi khóa thuộc tập hằng đó.

**DT-KHAC-08 (BẮT BUỘC) — Khóa cache** `<module-kebab>:<khai-niem-kebab>:<gia-tri>`; tag cache `<module-kebab>:<khai-niem-kebab>`: `phan-quyen:quyen-han-nguoi-dung:3f2c…`. Tiền tố riêng của từng triển khai đặt qua `InstanceName` của Redis (`<maduan>:`), không ghi cứng trong khóa.
*Kiểm chứng:* khóa và tag cache chỉ được tạo qua hàm dùng chung `CacheKey.Tao(string module, string khaiNiem, string giaTri)` của BuildingBlocks (unit test hàm này kiểm tra định dạng); test kiến trúc — không gọi `HybridCache.GetOrCreateAsync`/`IDistributedCache` với khóa là chuỗi literal ngoài hàm trên (review thủ công, đạt khi mọi lời gọi truyền khóa từ `CacheKey.Tao`).

**DT-KHAC-09 (BẮT BUỘC) — Telemetry.** `Meter`/`ActivitySource` đặt tên = namespace gốc của module (`BaseAuth.Modules.DinhDanh`, `<TenDuAn>.Modules.<TenModule>`). Tên instrument: `<maduan>.<module_snake>.<ten_snake>` theo quy ước OpenTelemetry (chữ thường, phân tách bằng dấu chấm, trong đoạn dùng `_`), với `<maduan>` = `baseauth` cho BuildingBlocks và 8 module hệ thống: `baseauth.dinh_danh.dang_nhap_that_bai`, `baseauth.thong_bao.so_lan_thu_lai`.
*Kiểm chứng:* integration test dùng `MeterListener` thu mọi instrument được tạo khi khởi động host: tên khớp `^[a-z]+\.[a-z]+(_[a-z]+)*\.[a-z0-9]+(_[a-z0-9]+)*$`, đoạn 1 là mã dự án của assembly khai báo, đoạn 2 là snake_case của module thuộc M, đoạn 3 qua test từ điển (tách theo `_`).

**DT-KHAC-10 (BẮT BUỘC) — Claim tùy biến** (ngoài claim chuẩn OIDC như `sub`, `name`, `email`): snake_case không dấu, khớp `^[a-z][a-z0-9_]*$` theo phong cách claim OIDC: `don_vi_id`, `loai_chu_the`. Claim chuẩn giữ nguyên tên chuẩn.
*Kiểm chứng:* tên claim tùy biến chỉ được khai báo trong lớp hằng `ClaimNames` của BuildingBlocks; test reflection kiểm tra regex và test từ điển (tách theo `_`) cho mọi hằng trong lớp đó.

**DT-KHAC-11 (BẮT BUỘC) — Cookie** tiền tố `__Host-`, phần còn lại kebab-case tiếng Anh: `__Host-<maduan>-bff`, `__Host-<maduan>-csrf` (trong repo base: `__Host-baseauth-bff`, `__Host-baseauth-csrf`).
*Kiểm chứng:* integration test BFF: sau đăng nhập, mọi header `Set-Cookie` có tên khớp `^__Host-[a-z0-9]+-(bff|csrf)$` với đoạn giữa là mã dự án; cookie `bff` có `HttpOnly`, `Secure`, `SameSite=Strict`, `Path=/`.

## 11. Khóa i18n (Transloco)

**DT-I18N-01 (BẮT BUỘC) — Tệp ngôn ngữ.** Mã ngôn ngữ BCP 47: `vi` (mặc định), `en`. Tệp chung: `public/i18n/vi.json`, `public/i18n/en.json`. Tệp theo scope (mỗi module một scope): `public/i18n/<module-kebab>/vi.json` → `public/i18n/phan-quyen/vi.json`. Alias scope là camelCase của tên thư mục (`phanQuyen`), đúng hành vi mặc định của Transloco.
*Kiểm chứng:* test Vitest liệt kê `public/i18n/`: chỉ có `vi.json`, `en.json` và thư mục `<module-kebab>` với module thuộc M, mỗi thư mục có đúng `vi.json`, `en.json`.

**DT-I18N-02 (BẮT BUỘC) — Hai họ khóa; mỗi khóa (tính cả tiền tố alias scope) khớp đúng một regex.** Mỗi đoạn là camelCase không dấu ASCII. `<nhom>` thuộc danh sách đóng: `tieuDe`, `truong`, `hanhDong`, `thongBao`, `xacNhan`, `loi` (lỗi kiểm tra phía client không có mã lỗi backend), `goiY`, `cot`, `trangThai`.

| Họ | Cấu trúc | Nằm ở tệp | Regex |
|---|---|---|---|
| A1 — đặt tay, theo module | `<scope>.<khaiNiem>.<nhom>.<muc>` | tệp scope của module | `^[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*\.(tieuDe\|truong\|hanhDong\|thongBao\|xacNhan\|loi\|goiY\|cot\|trangThai)\.[a-z][a-zA-Z0-9]*$` và `<scope>` là alias của một module thuộc M |
| A2 — đặt tay, dùng chung | `chung.<nhom>.<muc>` | tệp chung | `^chung\.(tieuDe\|truong\|hanhDong\|thongBao\|xacNhan\|loi\|goiY\|cot\|trangThai)\.[a-z][a-zA-Z0-9]*$` |
| B1 — sinh từ mã lỗi | `loi.<module>.<khaiNiem>.<moTaLoi>` | tệp chung | `^loi\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*$` |
| B2 — sinh từ permission code | `quyenHan.<module>.<khaiNiem>.<hanhDong>` | tệp chung | `^quyenHan\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*$` |
| B3 — sinh từ giá trị enum | `giaTri.<tenEnum>.<thanhVien>` | tệp chung | `^giaTri\.[a-z][a-zA-Z0-9]*\.[a-z][a-zA-Z0-9]*$` |

(Trong bảng, `\|` là ký tự `|` của regex.) Đoạn đầu `chung`, `loi`, `quyenHan`, `giaTri` dành riêng; không module nào có alias trùng các giá trị này.

✅ `phanQuyen.vaiTro.tieuDe.danhSach`, `phanQuyen.vaiTro.truong.ma`, `phanQuyen.vaiTro.xacNhan.xoa`, `chung.hanhDong.luu`, `chung.hanhDong.huy`, `chung.tieuDe.tuChoiTruyCap`, `loi.phanQuyen.vaiTro.maDaTonTai`, `quyenHan.phanQuyen.vaiTro.tao`, `giaTri.phamViDuLieu.donViVaCapDuoi`.
❌ `phanQuyen.vaiTro.Ten` (viết hoa), `phan_quyen.vai_tro.ten`, `PHAN_QUYEN.TEN_VAI_TRO`, `roles.title`, `phanQuyen.vaiTro.buttonSave`, `chung.luu` (thiếu nhóm), `phanQuyen.vaiTro.nut.luu` (`nut` không thuộc danh sách nhóm), khóa là câu văn (`"Lưu thay đổi"`).
*Kiểm chứng:* test Vitest `src/frontend/src/i18n.spec.ts`: mọi khóa của mọi tệp khớp đúng một regex trong bảng, họ B chỉ nằm trong tệp chung, họ A1 chỉ nằm trong tệp scope tương ứng.

**DT-I18N-03 (BẮT BUỘC) — Khóa sinh từ mã (xác định, không đặt tay):**
- Mã lỗi → `loi.` + mã lỗi với chữ đầu mỗi đoạn viết thường: `PhanQuyen.VaiTro.MaDaTonTai` → `loi.phanQuyen.vaiTro.maDaTonTai`; `HeThong.TaiNguyen.KhongTimThay` → `loi.heThong.taiNguyen.khongTimThay`.
- Permission code → `quyenHan.` + mã quyền hạn biến đổi theo cùng cách: `PhanQuyen.VaiTro.Tao` → `quyenHan.phanQuyen.vaiTro.tao`.
- Giá trị enum → `giaTri.<tenEnumCamel>.<thanhVienCamel>`: `giaTri.phamViDuLieu.donViVaCapDuoi`.
*Kiểm chứng:* bước build backend xuất tệp `src/frontend/src/app/core/api/ma-loi-quyen-han-gia-tri.generated.json` (danh sách mã lỗi, permission code, enum); test Vitest kiểm tra mỗi mục trong tệp đó có khóa họ B tương ứng ở cả `vi.json` và `en.json`, và mọi khóa họ B đều có mục nguồn.

**DT-I18N-04 (BẮT BUỘC) — Tệp `vi` và `en` có cùng tập khóa.** Thiếu khóa ở một ngôn ngữ là lỗi.
*Kiểm chứng:* test Vitest so sánh tập khóa từng cặp tệp `vi.json`/`en.json`.

## 12. Angular

**DT-NG-01 (BẮT BUỘC) — Dùng hậu tố vai trò kỹ thuật trong tên tệp và tên lớp** (khác với mặc định "không hậu tố" của Angular CLI từ v20).
**Lý do:** (1) thống nhất với quy tắc toàn dự án "hậu tố kỹ thuật giữ tiếng Anh" ở backend; (2) tên nghiệp vụ tiếng Việt như `VaiTroDto`, `VaiTro` (kiểu dữ liệu) sẽ trùng với lớp component nếu bỏ hậu tố; (3) reviewer và agent nhận ra vai trò tệp chỉ qua tên, và công cụ kiểm tra (script tên tệp, eslint-plugin-boundaries) phân loại tệp theo hậu tố mà không cần đọc nội dung. Thực hiện bằng: (a) cấu hình `schematics` trong `angular.json` để `ng generate` sinh tệp và lớp có hậu tố (tùy chọn `type` cho component/directive/service, `typeSeparator: "."` cho guard/interceptor/resolver/pipe — tên tùy chọn chính xác được xác minh với phiên bản Angular CLI đang dùng ở giai đoạn 2 và ghi vào `angular.json`); (b) rule `@angular-eslint/component-class-suffix`, `@angular-eslint/directive-class-suffix` mức `error`; (c) script `kiem-tra-tu-dien.mjs` kiểm tra hậu tố tên tệp.
Các tệp của scaffold hiện có được đổi tên ở giai đoạn 2 như sau (tên đích được miễn ở từ điển mục 7):

| Tệp scaffold | Tệp đích | Ký hiệu |
|---|---|---|
| `app.ts` | `app.component.ts` | lớp `App` → `AppComponent` |
| `app.html` | `app.component.html` | |
| `app.css` | `app.component.css` | |
| `app.spec.ts` | `app.component.spec.ts` | |
| `app.config.ts`, `app.routes.ts`, `main.ts`, `index.html`, `styles.css` | giữ nguyên | `appConfig`, `routes`; selector `app-root` giữ nguyên |

*Kiểm chứng:* angular-eslint (b); script (c): mọi tệp `.ts` dưới `src/app/` (trừ `*.spec.ts`, tệp miễn ở từ điển mục 7) có hậu tố tên tệp thuộc {`.component`, `.directive`, `.pipe`, `.service`, `.store`, `.model`, `.guard`, `.interceptor`, `.resolver`, `.routes`, `.handlers`, `.generated`} và tên ký hiệu export tương ứng có hậu tố đúng vai trò.

**DT-NG-02 (BẮT BUỘC) — Thư mục** kebab-case không dấu: `src/app/core/`, `src/app/shared/`, `src/app/layout/`, `src/app/features/<module-kebab>/<khai-niem-kebab>/`. Tên thư mục kiến trúc (`core`, `shared`, `layout`, `features`, `components`, `ui`, `api`) tiếng Anh theo ADR frontend; thư mục kiến trúc khác chỉ được thêm khi đã có trong danh sách trắng của từ điển.
✅ `features/phan-quyen/vai-tro/danh-sach-vai-tro/`. ❌ `features/PhanQuyen/`, `features/phan_quyen/`, `features/roles/`.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs`: regex thư mục frontend (DT-NEN-05); thư mục cấp 1 dưới `src/app/` thuộc {`core`, `shared`, `layout`, `features`}; cấp 1 dưới `features/` thuộc kebab của M; mọi tên thư mục qua test từ điển.

**DT-NG-03 (BẮT BUỘC) — Tệp và lớp.**

| Vai trò | Tệp | Lớp / ký hiệu export | Selector / tên |
|---|---|---|---|
| Component | `danh-sach-vai-tro.component.ts` (+ `.html`, `.css`, `.spec.ts` cùng tên gốc) | `DanhSachVaiTroComponent` | `app-danh-sach-vai-tro` |
| Directive | `co-quyen-han.directive.ts` | `CoQuyenHanDirective` | `[appCoQuyenHan]` |
| Pipe | `dinh-dang-thoi-diem.pipe.ts` | `DinhDangThoiDiemPipe` | `dinhDangThoiDiem` |
| Service gọi API | `vai-tro-api.service.ts` | `VaiTroApiService` | |
| Service khác | `<khai-niem>.service.ts` | `<KhaiNiem>Service` | |
| Store (@ngrx/signals) | `vai-tro.store.ts` | `VaiTroStore` | |
| Model | `vai-tro.model.ts` | `VaiTroDto`, `VaiTroTomTatDto`, `TaoVaiTroCommand` (DT-NG-04) | |
| Guard (hàm) | `co-quyen-han.guard.ts` | `coQuyenHanGuard` | |
| Interceptor (hàm) | `correlation-id.interceptor.ts`, `csrf.interceptor.ts` | `correlationIdInterceptor`, `csrfInterceptor` | |
| Resolver (hàm) | `vai-tro.resolver.ts` | `vaiTroResolver` | |
| Routes | `phan-quyen.routes.ts` | `export default` mảng `Routes`; khi cần tên: `phanQuyenRoutes` | |

- Component trong `features/` và `shared/`: tên = **loại giao diện + khái niệm**; loại giao diện là một trong 6 giá trị của từ điển mục 3.11: `DanhSach`, `ChiTiet`, `BieuMau`, `HopThoai`, `Trang`, `BoLoc`. ✅ `BieuMauVaiTroComponent`, `BoLocVaiTroComponent`, `HopThoaiXacNhanXoaComponent`, `TrangTuChoiTruyCapComponent`. ❌ `VaiTroFormComponent`, `RoleListComponent`, `VaiTroComponent` (thiếu loại giao diện).
- Component trong `layout/`: tên là **đúng một** trong 5 tên khung của từ điển mục 3.11: `KhungUngDungComponent` (`app-khung-ung-dung`), `MenuDieuHuongComponent`, `DauTrangComponent`, `CuoiTrangComponent`, `DuongDanDieuHuongComponent`. ❌ `HeaderComponent`, `SidebarComponent`, `ThanhDieuHuongComponent` (`Thanh` mơ hồ).
- Thành phần thuần kỹ thuật không mang khái niệm nghiệp vụ được đặt tiếng Anh bằng từ trong danh sách trắng (`correlationIdInterceptor`, `csrfInterceptor`).
- Prefix selector là `app` (giữ theo `angular.json`). Rule `@angular-eslint/component-selector` (kiểu `element`, prefix `app`, kebab-case) và `@angular-eslint/directive-selector` (kiểu `attribute`, prefix `app`, camelCase) mức `error`.
*Kiểm chứng:* angular-eslint (selector, hậu tố lớp); script `kiem-tra-tu-dien.mjs`: tên tệp = kebab của tên lớp bỏ hậu tố + `.` + hậu tố viết thường; component dưới `layout/` có tên thuộc 5 tên khung; component khác có token đầu (cụm dài nhất) thuộc 6 loại giao diện; test từ điển cho mọi tên.

**DT-NG-04 (BẮT BUỘC) — Model TypeScript sinh từ OpenAPI.** Kiểu DTO, command, query, request, response và enum phía frontend **được sinh tự động** từ `/openapi/v1.json` của backend vào tệp `src/frontend/src/app/core/api/api.generated.ts` (không sửa tay, không bị quét bởi test từ điển vì nguồn tên là backend). Tệp `*.model.ts` của feature chỉ khai báo bí danh với **tên trùng nguyên văn tên schema OpenAPI** (= tên DTO backend): `export type VaiTroDto = Schemas['VaiTroDto'];`. Kiểu generic dùng chung (ví dụ `PagedResult<T>`) viết tay một lần trong `src/app/core/api/paged-result.model.ts` với tên trùng kiểu backend. Interface/kiểu TypeScript không có tiền tố `I`. Enum backend là union chuỗi cùng tên: `export type PhamViDuLieu = 'CaNhan' | 'DonVi' | 'DonViVaCapDuoi' | 'ToanHeThong';`.
*Kiểm chứng:* CI chạy lại bước sinh và thất bại nếu `api.generated.ts` khác bản đã commit; script kiểm tra mọi kiểu export trong `*.model.ts` (trừ `paged-result.model.ts`) có tên bằng một schema trong `openapi/v1.json`; `@typescript-eslint/naming-convention` cấm tiền tố `I` cho interface.

**DT-NG-05 (BẮT BUỘC) — Thành viên trong lớp/store.**
- Thuộc tính, phương thức, signal, input: camelCase. Signal **không** có hậu tố `$` hay `Signal`: `danhSachVaiTro = signal<VaiTroTomTatDto[]>([])`, `soVaiTro = computed(() => this.danhSachVaiTro().length)`.
- Observable (khi buộc phải dùng RxJS) có hậu tố `$`: `thongDiepMoi$`.
- Output: tên sự kiện thì quá khứ, không tiền tố `on`: `daLuu`, `daHuy`.
- Phương thức của store/service dùng động từ chuẩn như backend: `layDanhSach()`, `lay(id)`, `tao(command)`, `capNhat(id, request)`, `xoa(id)`.
- Hằng số nguyên thủy cấp module: `UPPER_SNAKE_CASE` không dấu: `SO_LAN_THU_LAI_TOI_DA`. `InjectionToken`: `UPPER_SNAKE_CASE` (`API_URL`). Mọi thứ khác camelCase/PascalCase.
*Kiểm chứng:* `@typescript-eslint/naming-convention` mức `error` với cấu hình: biến/thuộc tính/phương thức camelCase; `const` cấp module có giá trị nguyên thủy hoặc `InjectionToken` UPPER_CASE; hậu tố `$` chỉ cho kiểu `Observable` (rule `types`); `@angular-eslint/no-output-on-prefix` mức `error`; test từ điển (token đầu phương thức store/service thuộc động từ chuẩn, như DT-TRON-03).

**DT-NG-06 (BẮT BUỘC) — Route.** Đường dẫn kebab-case không dấu, theo module và khái niệm: `/phan-quyen/vai-tro`, `/phan-quyen/vai-tro/tao`, `/phan-quyen/vai-tro/:vaiTroId`, `/phan-quyen/vai-tro/:vaiTroId/cap-nhat`, `/dinh-danh/cua-toi/phien-dang-nhap`. Tham số route camelCase `:<khaiNiem>Id`. Route công khai: `/dang-nhap`, `/dang-xuat`, `/tu-choi-truy-cap`, `/khong-tim-thay`. Permission yêu cầu đặt trong `data: { quyenHan: 'PhanQuyen.VaiTro.Xem' }`; tiêu đề trang là khóa i18n (`title` qua `TitleStrategy` dịch khóa).
❌ `/roles`, `/phan_quyen/vai_tro`, `/phanQuyen/vaiTro`, `/phan-quyen/vai-tro/:id/edit`, `/khong-co-quyen`.
*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` đọc mọi mảng `Routes`: mỗi đoạn tĩnh khớp `^[a-z0-9]+(-[a-z0-9]+)*$` và qua test từ điển, tham số khớp `^:[a-z][A-Za-z0-9]*Id$`, `data.quyenHan` (nếu có) khớp regex DT-QH-01 và có trong tệp `ma-loi-quyen-han-gia-tri.generated.json`.

**DT-NG-07 (BẮT BUỘC) — CSS.** Lớp CSS tự viết (ngoài tiện ích Tailwind) kebab-case không dấu, dạng BEM theo tên component: `.<khoi>[__<phan-tu>][--<bien-the>]`, với `<khoi>` = selector component bỏ `app-`: `.danh-sach-vai-tro__bo-loc`, `.danh-sach-vai-tro__cong-cu`. Không dùng tên tiếng Anh nghiệp vụ.
*Kiểm chứng:* script quét tệp `.css` của component: mỗi lớp khớp `^[a-z0-9]+(-[a-z0-9]+)*(__[a-z0-9]+(-[a-z0-9]+)*)?(--[a-z0-9]+(-[a-z0-9]+)*)?$`, phần khối bằng selector bỏ `app-`, token qua test từ điển (từ điển mục 9.5).

**DT-NG-08 (BẮT BUỘC) — Biểu mẫu (reactive forms).** `FormGroup` chính của component tên `bieuMau`; tên form control **trùng nguyên văn** tên thuộc tính camelCase của command/request mà biểu mẫu gửi đi (`bieuMau = this.formBuilder.group({ ma: [''], ten: [''], moTa: [''], yeuCauMfa: [false] })`); `FormArray` tên `danhSach<KhaiNiem>`; `NonNullableFormBuilder` được inject vào trường `private readonly formBuilder` (thành viên private không bị test từ điển quét, từ điển mục 9.5).
*Kiểm chứng:* thủ công — đạt khi mọi khóa trong `group({...})` là tên thuộc tính của kiểu command/request được gửi (kiểm nhanh: giá trị `bieuMau.getRawValue()` được gán trực tiếp cho kiểu đó mà TypeScript không báo lỗi; `strict` bật nên thừa/thiếu thuộc tính làm build đỏ).

**DT-NG-09 (BẮT BUỘC) — Kiểm thử frontend.**

| Thành phần | Quy tắc | Ví dụ |
|---|---|---|
| Tệp unit test (Vitest) | cạnh tệp được test, `<ten-goc>.spec.ts` | `bieu-mau-vai-tro.component.spec.ts` |
| `describe` | tên ký hiệu export được test, nguyên văn | `describe('BieuMauVaiTroComponent', …)` |
| `it` / `test` | tiếng Việt **có dấu**, chữ thường đầu câu, dạng `khi <điều kiện> thì <kết quả>` | `it('khi mã đã tồn tại thì hiển thị lỗi mã đã tồn tại', …)` |
| Tệp e2e (Playwright) | `e2e/<module-kebab>/<slice-kebab>.spec.ts`, kịch bản đặt theo slice chính được kiểm thử | `e2e/phan-quyen/tao-vai-tro.spec.ts` |
| `test.describe` e2e | tên slice, nguyên văn | `test.describe('TaoVaiTro', …)` |
| Page object (Playwright) | tệp `e2e/<module-kebab>/<loai-giao-dien>-<khai-niem>.page-object.ts`, lớp `<LoaiGiaoDien><KhaiNiem>PageObject` | `DanhSachVaiTroPageObject` |
| Fixture Playwright | tệp `e2e/<ten-kebab>.fixture.ts`, export `<ten>Fixture` | `e2e/dang-nhap.fixture.ts` → `dangNhapFixture` |
| Handler MSW | tệp `<khai-niem>.handlers.ts` cạnh service gọi API, export `<khaiNiem>Handlers` (mảng handler) | `vai-tro.handlers.ts` → `vaiTroHandlers` |

*Kiểm chứng:* script `kiem-tra-tu-dien.mjs` kiểm tra tên tệp/ký hiệu theo bảng; rule ESLint `vitest/valid-title` với `mustMatch` cho `it`/`test` là `^khi .+ thì .+$` và `describe` khớp tên một ký hiệu export của tệp được test (kiểm bằng script); Playwright `test.describe` khớp `^[A-Z][A-Za-z0-9]*$` và qua test từ điển.

## 13. Triển khai và CI

**DT-TK-01 (BẮT BUỘC) — Docker Compose.** Tệp trong `deploy/`: `compose.yaml` (cấu hình chung) và tệp ghi đè theo môi trường `compose.<moi-truong>.yaml` với `<moi-truong>` ∈ {`staging`, `production`} (môi trường dev chạy bằng .NET Aspire, không có tệp compose). Tên project compose (`name:`) = `<maduan>`. Tên service kebab-case tiếng Anh theo vai trò hạ tầng, trùng tên tài nguyên Aspire (DT-KHAC-06): `api`, `bff`, `postgres`, `redis`, `minio`, `clamav`.
*Kiểm chứng:* job CI chạy `docker compose -f deploy/compose.yaml -f deploy/compose.<moi-truong>.yaml config` cho từng môi trường (cú pháp hợp lệ) và kiểm tra `name` bằng mã dự án, mọi tên service thuộc tập trên.

**DT-TK-02 (BẮT BUỘC) — Image Docker.** Tên image `ghcr.io/<chủ-repo>/<maduan>-<service>` với `<service>` ∈ {`api`, `bff`}: `ghcr.io/huydev-vn/baseauth-api`, `ghcr.io/huydev-vn/baseauth-bff`. Tag: phiên bản SemVer không tiền tố `v` (`1.2.0`) và `sha-<7 ký tự đầu của commit>`; không dùng tag `latest` trong `compose.<moi-truong>.yaml`.
*Kiểm chứng:* job CI build/push image kiểm tra tên và tag bằng regex `^ghcr\.io/[a-z0-9-]+/[a-z0-9]+-(api|bff):([0-9]+\.[0-9]+\.[0-9]+|sha-[0-9a-f]{7})$`; script kiểm tra `compose.staging.yaml`, `compose.production.yaml` không chứa `:latest`.

**DT-TK-03 (BẮT BUỘC) — GitHub Actions.** Tệp workflow `.github/workflows/<muc-dich>.yml` kebab-case tiếng Anh, đuôi `.yml`: `ci-backend.yml`, `ci-frontend.yml`, `release.yml`. Khóa `name:` của workflow và job là tiếng Anh; id job kebab-case tiếng Anh (`build-test`, `lint`, `e2e`). Secret của repository: `UPPER_SNAKE_CASE` tiếng Anh (`GHCR_TOKEN`).
*Kiểm chứng:* job CI `actionlint` (giấy phép MIT) chạy trên `.github/workflows/`; script kiểm tra tên tệp theo regex DT-NEN-05, id job khớp `^[a-z0-9]+(-[a-z0-9]+)*$`, tên secret được tham chiếu (`secrets.X`) khớp `^[A-Z][A-Z0-9_]*$`.

**DT-TK-04 (BẮT BUỘC) — Biến môi trường.** Cấu hình .NET chỉ truyền qua biến môi trường ánh xạ trực tiếp khóa cấu hình bằng `__` (DT-KHAC-06): `Modules__ThongBao__Smtp__Host`, `ConnectionStrings__baseauth-db`, `ASPNETCORE_ENVIRONMENT`. Không tạo biến môi trường tự đặt kiểu khác (`BASEAUTH_DB_PASSWORD`) cho ứng dụng của ta. Biến của image bên thứ ba giữ tên của image đó (`POSTGRES_PASSWORD`, `MINIO_ROOT_USER`).
*Kiểm chứng:* script quét khóa `environment:` của service `api`, `bff` trong `deploy/compose*.yaml`: mọi biến khớp `^(Modules|BuildingBlocks|ConnectionStrings|Serilog|OpenTelemetry|RateLimiting|FeatureManagement|Kestrel)__[A-Za-z0-9_.-]+$` hoặc thuộc {`ASPNETCORE_ENVIRONMENT`, `ASPNETCORE_URLS`, `ASPNETCORE_HTTP_PORTS`}.

**DT-TK-05 (BẮT BUỘC) — Vị trí test.** Project test backend nằm ở `src/backend/tests/<TenProjectTest>/<TenProjectTest>.csproj` (DT-NET-01), không nằm cạnh project nguồn. Test frontend: unit test cạnh tệp nguồn (DT-NG-09), e2e ở `src/frontend/e2e/`.
*Kiểm chứng:* test duyệt `.slnx`: mọi project tên kết thúc bằng `Tests` nằm dưới `src/backend/tests/` và mọi project dưới đó tên kết thúc bằng `Tests`.

## 14. Ví dụ tổng hợp: use case "Tạo vai trò"

| Thành phần | Tên đúng |
|---|---|
| Thuật ngữ (từ điển) | Vai trò → `VaiTro` / `phan_quyen.vai_tro` / `vai-tro` |
| Permission | `PhanQuyen.VaiTro.Tao` (hằng `PhanQuyenQuyenHan.VaiTro.Tao`) |
| Thư mục slice | `src/backend/Modules/PhanQuyen/BaseAuth.Modules.PhanQuyen.Application/Features/TaoVaiTro/` |
| Namespace | `BaseAuth.Modules.PhanQuyen.Application.Features.TaoVaiTro` (không đoạn nào trùng tên kiểu, DT-NET-09) |
| Entity | `BaseAuth.Modules.PhanQuyen.Domain.VaiTro` (tệp `src/backend/Modules/PhanQuyen/BaseAuth.Modules.PhanQuyen.Domain/VaiTro.cs`) |
| Command / Handler / Validator / Endpoint / Response | `TaoVaiTroCommand`, `TaoVaiTroHandler`, `TaoVaiTroValidator`, `TaoVaiTroEndpoint`, `TaoVaiTroResponse` |
| Domain event | `VaiTroDaTaoDomainEvent` |
| Lỗi | `VaiTroErrors.MaDaTonTai` → mã `PhanQuyen.VaiTro.MaDaTonTai`, `type` = `urn:baseauth:loi:PhanQuyen.VaiTro.MaDaTonTai` |
| HTTP | `POST /api/v1/phan-quyen/vai-tro`, `operationId` = `TaoVaiTro`, tag `PhanQuyen` |
| JSON | `{ "ma": "…", "ten": "…", "moTa": "…", "yeuCauMfa": false }` |
| Bảng / chỉ mục | `phan_quyen.vai_tro`, `ix_vai_tro_ma` (unique, lọc `da_xoa = false`) |
| Migration | bảng `vai_tro` được tạo trong migration `KhoiTao` (migration đầu tiên của module PhanQuyen); thay đổi sau đó ví dụ `TaoCotYeuCauMfaTrongVaiTro` |
| Test | `src/backend/tests/BaseAuth.Modules.PhanQuyen.UnitTests/` → `TaoVaiTroHandlerTests.TaoVaiTro_KhiMaDaTonTai_TraVeLoiMaDaTonTai` |
| Angular | `features/phan-quyen/vai-tro/bieu-mau-vai-tro/bieu-mau-vai-tro.component.ts` → `BieuMauVaiTroComponent`, selector `app-bieu-mau-vai-tro`, `FormGroup` `bieuMau`; `VaiTroApiService.tao(command)`; route `/phan-quyen/vai-tro/tao` |
| Test frontend | `describe('BieuMauVaiTroComponent')`, `it('khi mã đã tồn tại thì hiển thị lỗi mã đã tồn tại')`; e2e `e2e/phan-quyen/tao-vai-tro.spec.ts` |
| i18n | `phanQuyen.vaiTro.tieuDe.tao`, `phanQuyen.vaiTro.truong.ma`, `loi.phanQuyen.vaiTro.maDaTonTai`, `quyenHan.phanQuyen.vaiTro.tao` |

Cùng use case viết **sai** (mỗi dòng đều bị từ chối): `CreateRoleCommand` (tiếng Anh nghiệp vụ), `VaiTroCreateHandler` (trộn), `TaoVaiTroCommandHandler` (sai hậu tố chuẩn), thư mục `Features/VaiTro/TaoVaiTro/` (cấp thư mục khái niệm, DT-NET-03), `POST /api/v1/roles`, bảng `phan_quyen.roles`, permission `role.create`, i18n `roles.create.title`, `RoleFormComponent`, `vai-tro-form.ts`, migration `TaoBangVaiTro` khi đây là migration đầu tiên của module.

## 15. Kiểm chứng tự động (dựng ở giai đoạn 2)

Điều kiện chung cho mọi kiểm tra .NET: `Directory.Build.props` đặt `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`; Central Package Management bật.

| Quy tắc | Công cụ | Vị trí |
|---|---|---|
| Kiểu chữ C#, tiền tố `I`/`T`/`_` (bảng 6.2), file-scoped namespace (DT-NET-02) | `.editorconfig` naming rules, `IDE1006`, `IDE0130`, `IDE0161`, `CA1715` mức `error` | `src/backend/.editorconfig`, `Directory.Build.props` |
| Tên phương thức test có `_` (DT-NET-07) | `.editorconfig` riêng cho test: `CA1707` tắt, naming rule `word_separator = _` | `src/backend/tests/.editorconfig` |
| Tên tệp khớp kiểu, một kiểu một tệp (DT-NET-04) | Meziantou `MA0048` mức `error` | `src/backend/.editorconfig` |
| Enum gán giá trị tường minh (DT-NET-05) | Roslynator `RCS1161` mức `error` | `src/backend/.editorconfig` |
| Token nghiệp vụ, từ cấm, âm tiết hạn chế, ngữ cảnh, đoạn mã (DT-NEN-01, 02, 03, 04, 07; DT-CHUYEN-02..06; DT-TRON-01, 02; DT-MOHO-01, 03; DT-ANH-03, 04) | Test từ điển `TuDienThuatNguTests` (từ điển mục 9) | `src/backend/tests/BaseAuth.ArchitectureTests/TuDienThuatNgu/` |
| Hàm bỏ dấu (DT-CHUYEN-01) | Unit test | `BaseAuth.ArchitectureTests` |
| Thời lượng/thời điểm (DT-CHUYEN-07, 08) | Test reflection + test model EF | `BaseAuth.ArchitectureTests` |
| Hậu tố bắt buộc theo kiểu nền (DT-ANH-01), `Session` (DT-ANH-02), `Async` cuối (DT-TRON-02) | Test kiến trúc reflection | `BaseAuth.ArchitectureTests` |
| Động từ đứng đầu (DT-TRON-03), lớp bọc thư viện (DT-TRON-06), không nhân đôi thuộc tính thư viện (DT-TRON-05) | Test reflection | `BaseAuth.ArchitectureTests` |
| Ranh giới kiểu thư viện (DT-TRON-04), cấm đọc `ClaimsPrincipal`/`HttpContext` trong Domain/Application và cấm `ICurrentUser` (DT-TRON-07) | NetArchTest/ArchUnitNET + test từ điển | `BaseAuth.ArchitectureTests` |
| Tên project, thư mục, tầng (DT-NET-01, 03, 10; DT-TK-05) | Test duyệt `.slnx`/`.csproj` + reflection namespace | `BaseAuth.ArchitectureTests` |
| Tên kiểu không trùng đoạn namespace (DT-NET-09) | Test reflection | `BaseAuth.ArchitectureTests` |
| Slice duy nhất (DT-NET-06), thành phần slice và migration (bảng 6.3) | Test reflection + OpenAPI `operationId` | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| Tên test (DT-NET-07) | Test reflection trên assembly test | `BaseAuth.ArchitectureTests` |
| Tên DB (DT-DB-01..09) | Test duyệt `IModel` của mọi `DbContext`; integration test đọc `pg_catalog` sau migration (Testcontainers) | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| URL, HTTP method, tham số, header, enum/thời điểm JSON, OpenAPI, tự phục vụ (DT-API-01..10) | Test duyệt `EndpointDataSource` + `/openapi/v1.json` | `BaseAuth.Api.IntegrationTests` |
| Permission code, policy endpoint (DT-QH-01..04) | Test reflection + `EndpointDataSource` | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| Mã lỗi, mã tham số, mã danh mục, mã mẫu thông báo, mã tác vụ, feature flag, claim (DT-KHAC-01..05, 07, 10) | Test reflection trên lớp hằng + test seed | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests` |
| Section cấu hình (DT-KHAC-06), telemetry (DT-KHAC-09), cookie (DT-KHAC-11) | Test đọc appsettings; `MeterListener`; integration test BFF | `BaseAuth.ArchitectureTests`, `BaseAuth.Api.IntegrationTests`, `BaseAuth.Bff.IntegrationTests` |
| Angular selector/hậu tố/output/naming (DT-NG-01, 03, 05) | angular-eslint, `@typescript-eslint/naming-convention` | `src/frontend/eslint.config.js` |
| Tên tệp/thư mục FE, token FE, route, CSS, model, test FE (DT-NG-02..09; DT-TRON-01) | Script `kiem-tra-tu-dien.mjs` chạy trong lint-staged và CI; `vitest/valid-title` | `src/frontend/scripts/`, `src/frontend/eslint.config.js` |
| Khóa i18n (DT-I18N-01..04) | Test Vitest | `src/frontend/src/i18n.spec.ts` |
| Tên tệp toàn repo (DT-NEN-05) | Test duyệt đường dẫn git | `BaseAuth.ArchitectureTests` |
| Compose, image, workflow, biến môi trường (DT-TK-01..04) | Job CI + `actionlint` + script | `.github/workflows/ci-backend.yml` |

Mọi kiểm tra trên chạy trong CI ở mỗi PR; thất bại chặn merge. Các tiêu chí thủ công (DT-NEN-01 phần từ đồng nghĩa ghép, DT-NEN-06, DT-MOHO-02, DT-TRON-06 phần tiền tố, DT-NG-08, phần review của bảng 6.2, 6.3, DT-KHAC-08) nằm trong checklist review của PR.

## 16. Ngoại lệ

- Ngoại lệ chỉ hợp lệ khi được ghi vào bảng "Ngoại lệ đã duyệt" trong từ điển (mục 7 của `tu-dien-thuat-ngu.md`), có lý do và người duyệt. Test đọc bảng đó làm danh sách miễn trừ.
- Không có ngoại lệ "tạm thời". Mã không đạt quy tắc thì sửa trước khi merge.
*Kiểm chứng:* test từ điển mục 9.2 bước 9 (bảng ngoại lệ không dùng "…"); reviewer từ chối mọi `#pragma warning disable`, `[SuppressMessage]`, `eslint-disable` liên quan quy tắc đặt tên không có dòng ngoại lệ tương ứng.

## 17. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-28 | Bản đầu | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-28 | Sửa theo review đối kháng: slice phẳng `Features/<Slice>`, cấm tên kiểu trùng đoạn namespace (DT-NET-09); tên cho dự án từ template (DT-NET-10); `EnforceCodeStyleInBuild` và `.editorconfig` cho test; dòng Kiểm chứng cho mọi quy tắc; danh sách cụm âm tiết hạn chế chỉ ở từ điển; mẫu URL tài nguyên con, gán/hủy gán, tự phục vụ `cua-toi` (DT-API-10, DT-QH-04); hai họ khóa i18n có regex; quy tắc Angular cho layout, `BoLoc`, biểu mẫu, model sinh từ OpenAPI, kiểm thử FE, đổi tên scaffold; mục Triển khai và CI (DT-TK); thời lượng lưu dạng số nguyên có đơn vị; sửa các ví dụ sai | Chờ chủ dự án duyệt |
