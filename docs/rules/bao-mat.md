# Quy tắc bảo mật lập trình

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | RULE-BAO-MAT |
| Phiên bản | 1.0 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Áp dụng cho | Toàn bộ mã nguồn backend (`src/backend`), frontend (`src/frontend`), cấu hình host, Dockerfile, tệp compose (`deploy/`), workflow CI (`.github/workflows/`) của base_auth và của mọi dự án tạo từ template base_auth |
| Chuẩn kỹ thuật | OWASP ASVS **5.0.0** (phát hành chính thức ngày 2025-05-30, tag `v5.0.0_release` của kho `OWASP/ASVS`, commit `5cf9b032`), mức **Level 2** — theo ADR-0001 quyết định 1 |
| Tài liệu đi kèm | [`00-nguyen-tac-lam-viec.md`](./00-nguyen-tac-lam-viec.md) (NTLV-CAM-10 — cấm hạ chuẩn bảo mật; NTLV-CAM-03, NTLV-CAM-12), [`dat-ten.md`](./dat-ten.md), [`tu-dien-thuat-ngu.md`](./tu-dien-thuat-ngu.md), [`kien-truc-backend.md`](./kien-truc-backend.md), [`api.md`](./api.md), [`csdl.md`](./csdl.md), [`../tuan-thu/ma-tran-cap-do-3.md`](../tuan-thu/ma-tran-cap-do-3.md) (mục 5 — nguồn sự thật của mọi giá trị an ninh mặc định và ngưỡng), ADR-0001, ADR-0005, ADR-0006, ADR-0012, ADR-0013, [`../ke-hoach/lo-trinh.md`](../ke-hoach/lo-trinh.md) |

## 0. Cách đọc tài liệu này

- Mỗi quy tắc có mã `BM-<NHÓM>-<SỐ>` để reviewer trích dẫn khi trả lại PR ("trả lại — vi phạm BM-PH-04"). Các nhóm: `CHUNG` (nguyên tắc chung), `XT` (xác thực), `PH` (quản lý phiên), `TQ` (kiểm soát truy cập), `DV` (kiểm tra đầu vào, mã hóa đầu ra), `INJ` (chống injection), `CSRF`, `FE` (XSS và bảo mật trình duyệt), `HDR` (security header), `MM` (mật mã), `BM` (quản lý bí mật), `TEP` (tải lên tệp), `RL` (rate limiting, chống tự động hóa), `LOI` (xử lý lỗi), `LOG` (ghi log an toàn), `DL` (dữ liệu cá nhân), `CCU` (chuỗi cung ứng), `CI` (công cụ bắt buộc trong CI).
- **BẮT BUỘC**: vi phạm thì không được merge; mọi quy tắc BẮT BUỘC của tài liệu này thuộc phạm vi NTLV-CAM-10 (không có ngoại lệ qua sổ ngoại lệ; lệch chỉ qua ADR được chủ dự án duyệt). **KHUYẾN NGHỊ**: reviewer được chấp nhận không làm theo khi PR ghi lý do.
- Mỗi quy tắc có dòng ***ASVS*** liệt kê mã yêu cầu OWASP ASVS 5.0.0 mà quy tắc thực hiện, viết dạng `<chương>.<mục>.<số>` kèm mức (`L1`, `L2`; `L3` khi base cố ý làm chặt hơn Level 2). Tệp CSV chính thức của ASVS ghi tiền tố `V` (`V6.2.1`); tài liệu này và các ma trận bỏ tiền tố (`6.2.1`). Danh sách yêu cầu được đối chiếu trực tiếp với tệp `OWASP_Application_Security_Verification_Standard_5.0.0_en.csv` của tag `v5.0.0_release` (345 yêu cầu, trong đó 253 yêu cầu L1/L2), tra ngày 2026-11-29.
- Mỗi quy tắc có dòng ***Kiểm chứng*** nêu cách xác định đạt/không đạt: bằng công cụ tự động (dựng từ giai đoạn 2, tổng hợp ở mục 19) hoặc review thủ công với tiêu chí nêu rõ. Trước khi công cụ có, reviewer kiểm tra thủ công theo đúng tiêu chí đó.
- **Giá trị số.** Mọi giá trị an ninh có ngưỡng và mặc định (chính sách mật khẩu, tạm khóa, thời gian phiên, thời gian lưu nhật ký) có **nguồn sự thật duy nhất** là `ma-tran-cap-do-3.md` mục 5. Tài liệu này chép lại giá trị để quy tắc kiểm tra được tại chỗ; khi hai nơi khác nhau, ma trận thắng và người phát hiện báo agent quản lý sửa tài liệu này (NTLV mục 0). Giá trị do tài liệu này đặt lần đầu (không có trong ma trận) được đánh dấu "(giá trị gốc tại BM)" và phải được chép sang ma trận mục 5.7 trong cùng đợt duyệt.
- Thứ tự ưu tiên: (1) quyết định đã chốt với chủ dự án; (2) ADR đã duyệt; (3) `docs/rules/*`. Trong `docs/rules/*`, tài liệu này quyết định **yêu cầu an ninh và cách kiểm chứng**; `api.md`, `csdl.md`, `kien-truc-backend.md` quyết định cấu trúc và hình thức (mã lỗi, bảng, project). Mâu thuẫn được báo agent quản lý, không tự chọn.
- Mọi định danh trong ví dụ tuân `dat-ten.md` và `tu-dien-thuat-ngu.md`. Khái niệm chưa có trong từ điển chỉ được mô tả bằng lời và liệt kê ở mục 20; không được đặt tên mã cho chúng trước khi từ điển có dòng tương ứng.
- Ký hiệu: ✅ = đúng, ❌ = sai.

## 1. Chuẩn tham chiếu và phạm vi

**BM-CHUNG-01 (BẮT BUỘC) — Phiên bản chuẩn.** Checklist kỹ thuật là OWASP ASVS 5.0.0 Level 2 (ADR-0001). Không trích dẫn mã yêu cầu của ASVS 4.0.3 trong mã nguồn, mô tả PR, ma trận, test: số chương và số mục giữa hai phiên bản khác nhau hoàn toàn (ví dụ quản lý phiên là V3 ở 4.0.3 nhưng V7 ở 5.0.0), trộn hai phiên bản làm bằng chứng ma trận trỏ sai yêu cầu. Nâng phiên bản ASVS chỉ qua ADR mới thay ADR-0001.
*ASVS:* 15.1.1 (L1) — tài liệu hóa thời hạn khắc phục được quy định ở BM-CCU-04; chương 1–16 nói chung.
*Kiểm chứng:* thủ công — mọi mã ASVS trong PR tồn tại trong tệp CSV 5.0.0 và nội dung yêu cầu khớp với điều PR khẳng định; tự động (giai đoạn 2) — script đọc mọi chuỗi khớp `ASVS (\d+\.\d+\.\d+)` trong `docs/` và tên/thuộc tính test, so với danh sách mã của CSV 5.0.0 lưu tại `docs/tuan-thu/` (tệp do nhóm ma trận ASVS chốt), mã không tồn tại làm job thất bại.

**BM-CHUNG-02 (BẮT BUỘC) — Phạm vi của base và của đơn vị triển khai.** Base chịu trách nhiệm các yêu cầu thuộc tầng ứng dụng (ADR-0001 quyết định 2). Yêu cầu thuộc hạ tầng (TLS ở biên, tường lửa, WAF, mã hóa đĩa, vá hệ điều hành, kho nhật ký tập trung) thuộc đơn vị triển khai; base cung cấp cấu hình mẫu và hướng dẫn, và quy tắc trong tài liệu này ghi rõ phần nào "thuộc đơn vị triển khai". Một quy tắc không được dùng "thuộc đơn vị triển khai" để bỏ qua phần ứng dụng của cùng yêu cầu (ví dụ TLS ở biên thuộc đơn vị triển khai, nhưng kết nối từ Api tới PostgreSQL bằng `SSL Mode=VerifyFull` thuộc base).
*ASVS:* chung.
*Kiểm chứng:* thủ công — mỗi dòng ma trận ASVS ở trạng thái "Thuộc đơn vị triển khai" có dẫn chiếu tài liệu triển khai mô tả việc cần làm; không đạt khi phần ứng dụng của yêu cầu đó không có quy tắc/bằng chứng.

**BM-CHUNG-03 (BẮT BUỘC) — Mặc định an toàn, thất bại thì đóng.** Mọi kiểm soát an ninh bật mặc định (ADR-0001 quyết định 5). Khi một kiểm soát không thực hiện được (không đọc được chính sách mật khẩu, không gọi được dịch vụ đánh giá quyền hạn, không kết nối được ClamAV, không nạp được khóa ký), hệ thống **từ chối** thao tác hoặc **từ chối khởi động**, không bao giờ cho qua. Cấu hình an ninh sai hoặc thiếu ở môi trường khác Development làm host dừng khi khởi động (validate `Options` bằng `ValidateOnStart`).
*ASVS:* 16.5.3 (L2), 16.5.2 (L2), 13.4.2 (L2).
*Kiểm chứng:* integration test ca âm cho từng phụ thuộc an ninh: làm lỗi cài đặt port đánh giá quyền hạn (ném exception) → endpoint có permission code trả `500` `HeThong.Loi.KhongXacDinh`, không trả `200`; dừng container ClamAV → tệp ở `TrangThaiQuet.LoiQuet`, tải xuống bị từ chối; test khởi động host ở `Production` thiếu chứng thư khóa ký → host dừng; thủ công — reviewer đọc mọi khối `catch` trong khu vực nhạy cảm (`00-nguyen-tac-lam-viec.md` mục 1): đạt khi không khối nào kết thúc bằng việc cho phép thao tác tiếp tục.

**BM-CHUNG-04 (BẮT BUỘC) — Không có đường tắt theo môi trường.** Cấm `#if DEBUG`, kiểm tra `IsDevelopment()`, biến cấu hình kiểu "tắt kiểm tra" để bỏ qua xác thực, phân quyền, CSRF, rate limiting, quét malware, kiểm tra chứng thư (NTLV-CAM-10). Khác biệt hợp lệ giữa môi trường chỉ nằm ở **giá trị cấu hình** (Mailpit thay SMTP thật, khóa phát triển OpenIddict, chứng thư `dotnet dev-certs`) và được liệt kê trong tài liệu triển khai.
*ASVS:* 13.4.2 (L2), 15.2.3 (L2).
*Kiểm chứng:* lệnh "CAM-10" của NTLV-RV-04; test kiến trúc (Roslyn) — `IsDevelopment()`, `IsEnvironment(` chỉ xuất hiện trong lớp đăng ký host (`Program.cs`, `*ModuleExtensions`) và mỗi lần xuất hiện chỉ chọn nguồn cấu hình hoặc map endpoint tài liệu (OpenAPI, Scalar), được reviewer xác nhận từng vị trí.

**BM-CHUNG-05 (BẮT BUỘC) — Văn bản pháp lý về dữ liệu cá nhân.** Căn cứ pháp lý về bảo vệ dữ liệu cá nhân là **Luật Bảo vệ dữ liệu cá nhân số 91/2025/QH15** (thông qua 26/6/2025, hiệu lực 01/01/2026) và **Nghị định 356/2025/NĐ-CP** quy định chi tiết luật này (ban hành 31/12/2025, hiệu lực 01/01/2026). Theo các nguồn tra cứu ngày 2026-11-29 (thuvienphapluat.vn, luatvietnam.vn, bản tin pháp lý EY Việt Nam tháng 3/2026), Nghị định 356/2025/NĐ-CP **thay thế Nghị định 13/2023/NĐ-CP**. Nghị định 13/2023/NĐ-CP chỉ được nhắc như văn bản lịch sử; mã nguồn, ma trận và tài liệu mới không dẫn chiếu nó làm căn cứ hiện hành. **CẦN XÁC MINH** với Công báo hoặc cơ sở dữ liệu văn bản pháp luật quốc gia trước khi chủ dự án duyệt (mục 20).
*ASVS:* 14.1.1, 14.1.2 (L2).
*Kiểm chứng:* thủ công — tìm `13/2023` trong `docs/` và mã nguồn: mỗi kết quả hoặc nằm trong câu nêu việc bị thay thế, hoặc được sửa sang căn cứ hiện hành.

## 2. Xác thực

### 2.1. Đường xác thực

**BM-XT-01 (BẮT BUỘC) — Danh sách đóng các đường xác thực.** Base có đúng các đường xác thực sau; thêm đường mới phải qua ADR (NTLV-GP-03 mục 4) và cập nhật bảng này cùng ma trận ASVS:

| Đường | Chủ thể | Yếu tố | Kiểm soát chung bắt buộc |
|---|---|---|---|
| Tên đăng nhập hoặc email + mật khẩu, rồi MFA (TOTP hoặc passkey) khi `DaBatMfa` hoặc vai trò `YeuCauMfa` | `LoaiChuThe.NguoiDung` | Mật khẩu + TOTP/passkey | Rate limiting (BM-RL-02), tạm khóa (BM-XT-09), nhật ký an ninh (BM-LOG-05) |
| Passkey không mật khẩu (`userVerification: required`) | `LoaiChuThe.NguoiDung` | Passkey (sở hữu + xác minh người dùng, tính là đã thỏa MFA) | Như trên |
| Mật khẩu + recovery code (thay yếu tố MFA khi mất thiết bị) | `LoaiChuThe.NguoiDung` | Mật khẩu + recovery code | Như trên; recovery code sai tính vào số lần đăng nhập sai |
| Đăng nhập ngoài LDAP/AD (feature flag `DinhDanh.DangNhapLdap`, mặc định tắt) | `LoaiChuThe.NguoiDung` | Mật khẩu thư mục + MFA của base theo vai trò | Như trên; MFA vẫn do base áp dụng |
| Client credentials của OpenIddict (theo kết luận CH-10) | `LoaiChuThe.TaiKhoanDichVu` | Client secret | Rate limiting theo client, nhật ký an ninh |
| API key (theo kết luận CH-10, CH-16) | `LoaiChuThe.TaiKhoanDichVu` | API key | Rate limiting theo `TienTo`, nhật ký an ninh |

Không có: tự đăng ký tài khoản, đăng nhập bằng liên kết gửi qua email ("magic link"), OTP qua SMS hoặc email làm yếu tố xác thực, câu hỏi bí mật, gợi ý mật khẩu, tài khoản mặc định có mật khẩu cố định.
*ASVS:* 6.1.3 (L2), 6.3.4 (L2), 6.4.2 (L1), 6.3.2 (L1), 6.6.1 (L2), 6.3.6 (L3).
*Kiểm chứng:* integration test duyệt `EndpointDataSource` và cấu hình OpenIddict: tập authentication scheme đăng ký trong host Api và Bff bằng đúng tập khai báo trong một lớp hằng của DinhDanh; grant type được bật trên OpenIddict bằng đúng {`authorization_code`, `refresh_token`} cộng `client_credentials` khi CH-10 chọn; test seed trên DB trống: không có bản ghi `dinh_danh.tai_khoan` nào trước khi chạy lệnh khởi tạo (`lo-trinh.md` GD3-KHOITAO-01).

**BM-XT-02 (BẮT BUỘC) — Không lộ sự tồn tại của tài khoản.** Trong mọi luồng ẩn danh (đăng nhập, bước MFA, quên mật khẩu, đặt mật khẩu qua liên kết, xác nhận email):
1. Phản hồi cho "tài khoản không tồn tại", "sai mật khẩu", "tài khoản đã khóa", "tài khoản đang tạm khóa", "tài khoản đã xóa" giống hệt nhau về mã HTTP, thân ProblemDetails (trừ `traceId`, `correlationId`) và header (API-07 của `api.md`). Lý do thật chỉ ghi trong nhật ký an ninh (`LoaiSuKien.DangNhapThatBai` kèm lý do nội bộ).
2. Thời gian xử lý tương đương: khi tài khoản không tồn tại, handler vẫn thực hiện một lần xác minh mật khẩu với một giá trị băm giả có cùng tham số băm (ADR-0012) để thời gian phản hồi không phân biệt được.
3. Quên mật khẩu luôn trả cùng một phản hồi thành công; việc gửi thư (hoặc không gửi) diễn ra bất đồng bộ qua outbox, không nằm trong thời gian của request.
4. Thông báo cho người dùng về việc tài khoản bị tạm khóa chỉ gửi tới email/trong ứng dụng của chính chủ tài khoản (ma trận 5.3), không hiển thị trên màn hình đăng nhập.
*ASVS:* 6.3.8 (L3 — base áp dụng chặt hơn L2 vì là yêu cầu đã chốt), 6.3.1 (L1), 16.5.1 (L2).
*Kiểm chứng:* integration test đăng nhập với tên đăng nhập không tồn tại, mật khẩu sai, tài khoản `DaKhoa`, tài khoản đang tạm khóa: bốn phản hồi bằng nhau sau khi bỏ `traceId`, `correlationId`; test đo thời gian (100 lần mỗi ca, sau khởi động nóng): trung vị thời gian của ca "không tồn tại" và ca "sai mật khẩu" chênh nhau không quá 20 %; test quên mật khẩu với email tồn tại/không tồn tại: phản hồi bằng nhau và thời gian xử lý request không chứa lời gọi SMTP (kiểm bằng Mailpit: thư xuất hiện sau khi request đã trả về).

### 2.2. Mật khẩu

**BM-XT-03 (BẮT BUỘC) — Chính sách mật khẩu đọc từ `ChinhSachMatKhau`, trong ngưỡng của ma trận.** Validator mật khẩu của Identity đọc bản ghi duy nhất `dinh_danh.chinh_sach_mat_khau`, không đọc giá trị cứng trong mã. Ngưỡng và mặc định (ma trận 5.2, 5.3):

| Thuộc tính | Ngưỡng `CapNhatChinhSachMatKhau` chấp nhận | Mặc định khi cài mới |
|---|---|---|
| `DoDaiToiThieu` | 8–64 | 15 |
| Độ dài tối đa (cố định trong mã, không phải trường của chính sách) | — | 128 ký tự (không bao giờ nhỏ hơn 64) |
| Quy tắc loại ký tự (đủ chữ thường, chữ hoa, chữ số, ký tự đặc biệt; chưa có thuật ngữ — mục 20) | bật/tắt | bật |
| `ChuKyDoiMatKhauNgay` | 1–60 | 60 |
| `SoMatKhauCuKhongDuocDungLai` | 10–24 | 10 |
| `SoLanDangNhapSaiToiDa` | 3–5 | 5 |
| `ThoiGianTamKhoaPhut` | 15–1 440 | 30 |

- Độ dài tính theo **số điểm mã Unicode** (không theo byte, không theo đơn vị UTF-16), để mật khẩu tiếng Việt có dấu không bị tính sai.
- Chấp nhận mọi ký tự Unicode in được và khoảng trắng; ô nhập không lọc ký tự.
- Quy tắc loại ký tự và chu kỳ đổi mật khẩu là **lệch có chủ đích** khỏi ASVS 6.2.5, 6.2.10 vì TCVN 11930:2017 7.2.3.1 c và Quyết định 742/QĐ-BTTTT PL 1.3 buộc có chức năng (ma trận 3.3 khoản 2); ma trận ASVS ghi hai dòng này ở trạng thái "Lệch có chủ đích — căn cứ <điều khoản>".
- Validator từ chối giá trị ngoài ngưỡng bằng lỗi `400` có mã lỗi của DinhDanh (mã chốt ở GD3-DINHDANH-02), sự kiện an ninh `LoaiSuKien.ThayDoiChinhSachMatKhau` ghi giá trị cũ/mới.
*ASVS:* 6.2.1 (L1), 6.2.9 (L2), 6.2.5 (L1, lệch có chủ đích), 6.2.10 (L2, lệch có chủ đích), 2.2.1 (L1).
*Kiểm chứng:* test cấu hình (ADR-0001 "Kiểm chứng tuân thủ") — giá trị seed của `chinh_sach_mat_khau` bằng cột "Mặc định" của bảng trên; unit test validator `CapNhatChinhSachMatKhau` với giá trị biên (7, 8, 64, 65 cho `DoDaiToiThieu`; 9, 10, 24, 25 cho `SoMatKhauCuKhongDuocDungLai`…); integration test mật khẩu 128 ký tự tiếng Việt có dấu đặt được và đăng nhập được, mật khẩu 129 ký tự bị từ chối; mật khẩu 15 ký tự gồm 12 chữ có dấu tính đúng 15.

**BM-XT-04 (BẮT BUỘC) — Mật khẩu được xác minh nguyên văn.** Không cắt bớt, không đổi hoa thường, không bỏ khoảng trắng đầu/cuối, không thay ký tự trước khi băm hoặc xác minh. Ô nhập mật khẩu dùng `type="password"`, được phép nút hiện tạm thời; không chặn dán (`paste`), không đặt `autocomplete="off"`: dùng `autocomplete="current-password"` ở ô đăng nhập và `autocomplete="new-password"` ở ô đặt mật khẩu mới, để trình quản lý mật khẩu hoạt động.
*ASVS:* 6.2.6 (L1), 6.2.7 (L1), 6.2.8 (L1).
*Kiểm chứng:* integration test: đặt mật khẩu có khoảng trắng đầu và cuối, đăng nhập bằng chuỗi đã bỏ khoảng trắng → thất bại, bằng chuỗi nguyên văn → thành công; đổi hoa thường một ký tự → thất bại; test component (Vitest + Testing Library) cho biểu mẫu đăng nhập và đổi mật khẩu: thuộc tính `type`, `autocomplete` đúng, không có trình xử lý sự kiện `paste` gọi `preventDefault`.

**BM-XT-05 (BẮT BUỘC) — Chặn mật khẩu phổ biến, bị lộ, theo ngữ cảnh — kiểm tra ngoại tuyến.** Khi đặt mật khẩu (đặt lần đầu qua liên kết, đổi mật khẩu, đặt lại mật khẩu, khởi tạo quản trị viên đầu tiên), mật khẩu bị từ chối nếu:
1. Thuộc **danh sách mật khẩu bị lộ đóng gói kèm base**: tối thiểu 100 000 mật khẩu phổ biến nhất trích từ các vụ lộ lọt công khai, nạp từ tệp dữ liệu trong assembly của DinhDanh khi khởi động vào cấu trúc tra cứu trong bộ nhớ. So khớp không phân biệt hoa thường (chặt hơn so khớp chính xác). Nguồn tệp và giấy phép của tệp dữ liệu chốt ở GD3-DINHDANH-02 (đề xuất ở mục 20); **không** gọi dịch vụ bên ngoài lúc chạy (không gửi bất kỳ phần nào của mật khẩu hay giá trị băm của nó ra khỏi hệ thống). Đơn vị triển khai được thay tệp bằng danh sách lớn hơn cùng định dạng qua cấu hình Options của DinhDanh; không được thay bằng danh sách nhỏ hơn 100 000 dòng (host từ chối khởi động).
2. Chứa (không phân biệt hoa thường) một từ theo ngữ cảnh có độ dài ≥ 4 ký tự: `TenDangNhap` của chính tài khoản, phần trước `@` của `Email`, từng từ của `HoTen`, tên dự án và mã dự án (`<TenDuAn>`, `<maduan>`), và danh sách từ ngữ cảnh do đơn vị triển khai khai báo trong Options của DinhDanh (tên cơ quan, tên viết tắt, tên hệ thống).
3. Trùng một trong `SoMatKhauCuKhongDuocDungLai` giá trị băm gần nhất của `LichSuMatKhau` (xác minh bằng `VerifyHashedPassword`, ADR-0012 QĐ 4) hoặc trùng mật khẩu hiện tại.
Danh sách từ ngữ cảnh mặc định được ghi trong tài liệu triển khai (yêu cầu tài liệu hóa của ASVS 6.1.2).
*ASVS:* 6.2.4 (L1), 6.2.12 (L2), 6.1.2 (L2), 6.2.11 (L2).
*Kiểm chứng:* unit test validator với `Password123!`-dạng mật khẩu nằm trong danh sách (chọn 5 mục ngẫu nhiên của tệp khi chạy test), mật khẩu chứa tên đăng nhập, chứa từ ngữ cảnh cấu hình, trùng mật khẩu cũ thứ 10 (bị chặn) và thứ 11 (được phép khi `SoMatKhauCuKhongDuocDungLai = 10`); test khởi động — tệp danh sách 99 999 dòng làm host dừng; test kiến trúc — assembly DinhDanh không tạo `HttpClient` tới miền ngoài trong luồng kiểm tra mật khẩu (review thủ công: không có lời gọi mạng trong validator).

**BM-XT-06 (BẮT BUỘC) — Đổi mật khẩu.** `DoiMatKhauCuaToi` yêu cầu mật khẩu hiện tại và mật khẩu mới; mật khẩu hiện tại sai tính vào số lần đăng nhập sai (BM-XT-09). Đổi thành công: cập nhật security stamp, ghi `LichSuMatKhau`, cập nhật `ThoiDiemDoiMatKhau`, đặt `YeuCauDoiMatKhau = false`, thu hồi mọi phiên đăng nhập khác (BM-PH-07), gửi thông điệp thông báo tới email của chính tài khoản, ghi `LoaiSuKien.DoiMatKhau`.
*ASVS:* 6.2.2 (L1), 6.2.3 (L1), 7.4.3 (L2), 6.3.7 (L3).
*Kiểm chứng:* integration test: thiếu mật khẩu hiện tại → `400`; sai mật khẩu hiện tại `SoLanDangNhapSaiToiDa` lần → tài khoản tạm khóa; sau đổi thành công, refresh token của phiên khác bị từ chối và Mailpit nhận thư thông báo.

**BM-XT-07 (BẮT BUỘC) — Mật khẩu hết hạn và đổi bắt buộc.** Khi `ThoiDiemDoiMatKhau + ChuKyDoiMatKhauNgay` đã qua hoặc `YeuCauDoiMatKhau = true`, luồng đăng nhập dừng ở bước đổi mật khẩu sau khi xác thực đủ yếu tố; **không** cấp phiên đăng nhập, không phát token cho tới khi đổi thành công (ma trận 5.2 — QĐ742 PL 1.3 đ, e). Không có mật khẩu mặc định: tài khoản mới nhận liên kết đặt mật khẩu lần đầu; tài khoản quản trị đầu tiên do lệnh khởi tạo tạo với mật khẩu sinh ngẫu nhiên ≥ 128 bit entropy thỏa chính sách, hiển thị một lần trên console, `YeuCauDoiMatKhau = true`, bắt buộc đăng ký MFA ở lần đăng nhập đầu.
*ASVS:* 6.4.1 (L1), 6.3.2 (L1).
*Kiểm chứng:* integration test với `FakeTimeProvider`: tài khoản quá hạn đăng nhập đúng mật khẩu → không nhận authorization code, chỉ được tới bước đổi mật khẩu; sau đổi → nhận code; test lệnh khởi tạo: mật khẩu in ra dài ≥ 22 ký tự từ bảng chữ ≥ 62 ký tự và đăng nhập lần đầu bị buộc đổi mật khẩu và đăng ký MFA.

**BM-XT-08 (BẮT BUỘC) — Khôi phục mật khẩu an toàn.**
1. Liên kết đặt lại mật khẩu (và liên kết đặt mật khẩu lần đầu) chứa token ngẫu nhiên ≥ 128 bit sinh bằng CSPRNG, **dùng một lần**, hạn 30 phút (ma trận 5.7), gắn với đúng tài khoản và mục đích; token mất hiệu lực khi đã dùng, khi tài khoản đổi security stamp, hoặc khi một token mới cùng mục đích được phát hành.
2. Token không bao giờ nằm ở dạng rõ trong DB, outbox, `thong_bao.thong_diep`, log, nhật ký (CSDL-18; cơ chế chuyển token từ DinhDanh tới thư theo kết luận CH-22). Token chỉ đi trong phần **fragment** hoặc thân request khi trang đặt mật khẩu gửi lên server: trang Angular đọc token từ URL rồi gửi trong **thân** `POST`; server không nhận token qua query string của API (ASVS 14.2.1). URL trong thư trỏ tới route giao diện của BFF; trang này phải có `Referrer-Policy: no-referrer` (BM-HDR-01) để token không rò qua `Referer`.
3. Đặt lại mật khẩu **không** bỏ qua MFA: sau khi đặt mật khẩu mới, người dùng phải đăng nhập lại đủ yếu tố; đặt lại mật khẩu không tự đăng nhập. Đặt lại mật khẩu thu hồi mọi phiên đăng nhập và token của tài khoản (`lo-trinh.md` GD3-DINHDANH-01 mục 11, 14).
4. Quản trị viên không bao giờ nhìn thấy hay tự đặt mật khẩu của người khác (`DatLaiMatKhauTaiKhoan` chỉ gửi liên kết).
*ASVS:* 6.4.1 (L1), 6.4.3 (L2), 11.5.1 (L2), 14.2.1 (L1), 7.4.3 (L2).
*Kiểm chứng:* integration test: dùng liên kết lần hai → từ chối; dùng liên kết sau 30 phút 1 giây (`FakeTimeProvider`) → từ chối; phát hành liên kết thứ hai làm liên kết thứ nhất mất hiệu lực; tài khoản `DaBatMfa` đặt lại mật khẩu xong vẫn phải qua bước MFA; test "giá trị canh gác" của CSDL-18 với token đặt lại mật khẩu; test BFF: phản hồi trang giao diện có `Referrer-Policy: no-referrer`.

**BM-XT-09 (BẮT BUỘC) — Tạm khóa tài khoản và chống khóa ác ý.** Tạm khóa (`TamKhoa`) khi `SoLanDangNhapSai` đạt `SoLanDangNhapSaiToiDa` lần sai **liên tiếp**; thời gian tạm khóa `ThoiGianTamKhoaPhut`; mã TOTP sai, recovery code sai, mật khẩu hiện tại sai khi đổi mật khẩu đều tính vào cùng bộ đếm; đăng nhập thành công đặt bộ đếm về 0. Trong lúc tạm khóa, mật khẩu đúng vẫn bị từ chối với phản hồi chung (BM-XT-02). Ghi `LoaiSuKien.TamKhoaTaiKhoan` mức `MucDo.CanhBao` và gửi thông báo cho chủ tài khoản. Chống khóa ác ý (kẻ tấn công cố ý nhập sai để khóa người khác): (a) thời gian tạm khóa có hạn, không vô thời hạn; (b) rate limiting theo địa chỉ IP (BM-RL-02) giới hạn số tài khoản một nguồn có thể làm tạm khóa; (c) `QuanTriAnNinh` mở khóa khẩn cấp bằng `MoKhoaTaiKhoan`; (d) passkey không mật khẩu vẫn **không** dùng được khi tài khoản đang tạm khóa (tránh tạo đường vòng). Tài liệu triển khai mô tả cả bốn điểm (yêu cầu của ASVS 6.1.1).
*ASVS:* 6.1.1 (L1), 6.3.1 (L1), 2.4.1 (L2).
*Kiểm chứng:* integration test với `FakeTimeProvider` (GD3-DINHDANH-04): sai 5 lần → lần đúng thứ 6 bị từ chối, sau 30 phút đăng nhập được; 4 lần sai mật khẩu + 1 lần sai TOTP → tạm khóa; đăng nhập passkey hợp lệ trong lúc tạm khóa → từ chối; nhật ký an ninh có `TamKhoaTaiKhoan`.

**BM-XT-10 (BẮT BUỘC) — Không dùng CAPTCHA của bên thứ ba.** Base không nhúng dịch vụ CAPTCHA bên ngoài (reCAPTCHA, hCaptcha, Turnstile): các dịch vụ đó tải script của bên thứ ba vào trang đăng nhập (trái CSP `script-src` chỉ nonce, BM-FE-01), gửi dữ liệu hành vi và địa chỉ IP của người dùng ra ngoài (trái BM-DL-06, ASVS 14.2.3) và làm đăng nhập phụ thuộc mạng Internet (hệ thống cấp độ 3 có thể chạy trong mạng nội bộ). Chống tự động hóa bằng: rate limiting nhiều tầng (BM-RL-01 → BM-RL-03), tạm khóa (BM-XT-09), MFA. Dự án cần thêm thử thách chống bot phải dùng giải pháp tự host có giấy phép thuộc NTLV-CAM-12 nhóm 1, qua ADR, và không được nới CSP.
*ASVS:* 6.3.1 (L1), 2.4.1 (L2), 14.2.3 (L2), 3.4.3 (L2).
*Kiểm chứng:* job CI kiểm tra danh sách thư viện (NTLV-CAM-12) không có gói CAPTCHA; test BFF: CSP của `index.html` không chứa miền ngoài.

### 2.3. Xác thực đa yếu tố

**BM-XT-11 (BẮT BUỘC) — MFA bắt buộc theo vai trò.** Chủ thể có ít nhất một `PhanCongVaiTro` còn hiệu lực với vai trò `YeuCauMfa = true` không được cấp phiên đăng nhập khi chưa xác thực yếu tố thứ hai; nếu chưa đăng ký MFA thì luồng đăng nhập dừng ở bước đăng ký MFA bắt buộc. Ba vai trò hệ thống `QuanTriHeThong`, `QuanTriAnNinh`, `KiemToanVien` có `YeuCauMfa = true` cố định (không tắt được, ma trận 5.5). Gán vai trò `YeuCauMfa = true` cho người đang có phiên mà chưa thỏa MFA làm phiên đó phải xác thực lại ở request kế tiếp (đánh giá theo từng request, BM-TQ-03). Yếu tố MFA hợp lệ chỉ gồm TOTP và passkey; SMS và email **không** là yếu tố MFA.
Người dùng không có vai trò `YeuCauMfa` vẫn tự đăng ký MFA được. **Lệch so với ASVS 6.3.3 (L2)** — yêu cầu MFA cho mọi người dùng — chưa được quyết định: ma trận ASVS ghi trạng thái chờ chủ dự án (mục 20).
*ASVS:* 6.3.3 (L2, một phần — xem mục 20), 6.6.1 (L2).
*Kiểm chứng:* integration test: tài khoản có `QuanTriAnNinh` chưa bật MFA đăng nhập đúng mật khẩu → không nhận authorization code, được chuyển tới bước đăng ký; test seed — ba vai trò hệ thống có `yeu_cau_mfa = true`; `CapNhatVaiTro` đặt `YeuCauMfa = false` trên vai trò `LaVaiTroHeThong = true` → từ chối.

**BM-XT-12 (BẮT BUỘC) — TOTP.** Khóa bí mật TOTP sinh bằng CSPRNG, ≥ 160 bit; mã 6 chữ số, bước 30 giây, cửa sổ chấp nhận tối đa ±1 bước để bù lệch đồng hồ (ma trận 5.7); mỗi bước thời gian chỉ chấp nhận **một lần** (lưu bước đã dùng gần nhất, so sánh trong cùng giao dịch cập nhật để hai request song song không cùng thành công); bật TOTP chỉ sau khi người dùng nhập đúng một mã; khóa được bảo vệ khi lưu (CSDL-17 mục c). HMAC-SHA1 trong TOTP (RFC 6238, tương thích ứng dụng authenticator) là thuật toán "Legacy" theo ASVS phụ lục C và chỉ được dùng ở đúng vị trí này, ghi vào kiểm kê mật mã (BM-MM-01).
*ASVS:* 6.5.1 (L2), 6.5.3 (L2), 6.5.5 (L2), 11.4.1 (L1).
*Kiểm chứng:* integration test (GD3-DINHDANH-05): dùng lại mã đúng trong cùng cửa sổ → từ chối; hai request song song cùng mã → đúng một thành công; mã của bước +2 → từ chối; đọc trực tiếp cột `identity_user_token.value` → không chứa khóa base32 dạng rõ.

**BM-XT-13 (BẮT BUỘC) — Recovery code.** Bộ 10 mã (ma trận 5.7), mỗi mã sinh bằng CSPRNG với **≥ 112 bit entropy** (ví dụ 24 ký tự từ bảng 32 ký tự không nhập nhằng, chia nhóm 4 ký tự để dễ đọc), mỗi mã dùng một lần, lưu dạng `Hash` SHA-256 (cùng nguyên tắc với bí mật entropy cao của ADR-0012 QĐ 6), so khớp bằng so sánh thời gian hằng (`CryptographicOperations.FixedTimeEquals`); chỉ hiển thị một lần khi tạo; `TaoLaiRecoveryCodeCuaToi` làm bộ cũ mất hiệu lực; phản hồi chứa mã không được lưu ở bảng idempotency (API-13 mục 6). Không dùng cách lưu mặc định của Identity (chuỗi mã nối nhau trong token store, giải mã được).
*ASVS:* 6.5.1 (L2), 6.5.2 (L2), 6.5.3 (L2), 6.5.4 (L2), 11.5.1 (L2).
*Kiểm chứng:* integration test: dùng một mã hai lần → lần hai từ chối; sau `TaoLai`, mã cũ bị từ chối; đọc DB → chỉ có giá trị băm 64 ký tự hex, không có mã dạng rõ; unit test sinh mã: độ dài và bảng ký tự đúng (entropy tính được ≥ 112 bit).

**BM-XT-14 (BẮT BUỘC) — Passkey.** Dùng hỗ trợ passkey có sẵn của ASP.NET Core Identity .NET 10 (ADR-0005 QĐ 6). Bắt buộc: challenge ≥ 128 bit, dùng một lần, có hạn (tối đa 5 phút) (giá trị gốc tại BM); RP ID bằng tên miền triển khai; kiểm tra origin khớp chính xác origin của BFF; `userVerification: required`; kiểm tra chữ ký và sign count (sign count giảm hoặc không tăng khi authenticator có báo sign count khác 0 → từ chối và ghi `LoaiSuKien.DangNhapThatBai` mức `MucDo.CanhBao`).
*ASVS:* 6.5.1 (L2), 6.6.2 (L2), 6.8.2 (L2).
*Kiểm chứng:* integration test với dữ liệu attestation/assertion cố định (GD3-DINHDANH-06): origin sai, RP ID sai, challenge dùng lại, challenge quá hạn, sign count lùi → đều từ chối.

**BM-XT-15 (BẮT BUỘC) — Gỡ yếu tố và mất yếu tố.** `HuyDangKyTotpCuaToi`, `HuyDangKyPasskeyCuaToi` yêu cầu xác thực lại (BM-PH-08) và bị từ chối khi đó là yếu tố MFA cuối cùng của chủ thể có vai trò `YeuCauMfa`. Mất mọi yếu tố MFA: người dùng dùng recovery code, hoặc `QuanTriAnNinh` thực hiện `DatLaiMfaTaiKhoan` **sau** khi xác minh danh tính người yêu cầu theo quy trình do đơn vị triển khai ban hành (gặp trực tiếp hoặc kênh đã xác minh tương đương lúc cấp tài khoản — ASVS 6.4.4); base ghi `LoaiSuKien.DatLaiMfa`, thu hồi mọi phiên, gửi thông báo tới email của tài khoản. Quản trị viên không đặt lại MFA của chính mình (ma trận 5.5).
*ASVS:* 6.4.4 (L2), 7.4.3 (L2), 7.5.1 (L2), 6.3.7 (L3).
*Kiểm chứng:* integration test: gỡ TOTP khi là yếu tố cuối của tài khoản `QuanTriHeThong` → từ chối; `DatLaiMfaTaiKhoan` trên chính mình → từ chối; sau `DatLaiMfaTaiKhoan` không còn `PhienDangNhap` hiệu lực; tài liệu triển khai có mục quy trình xác minh danh tính (review thủ công).

**BM-XT-16 (BẮT BUỘC) — Xác thực tài khoản dịch vụ.** API key: ≥ 256 bit CSPRNG, hiển thị một lần, lưu `Hash` SHA-256 và `TienTo`, bắt buộc `ThoiDiemHetHan` (ma trận 5.7), so khớp thời gian hằng; truyền **chỉ** qua header (theo CH-16), không bao giờ qua query string; chỉ chấp nhận tại `BaseAuth.Api`, BFF từ chối. Client secret OIDC: ≥ 256 bit CSPRNG, hiển thị một lần, lưu băm bằng cơ chế của OpenIddict. Tài khoản dịch vụ không dùng được endpoint `cua-toi`, hub SignalR, luồng tương tác đăng nhập.
*ASVS:* 6.5.3 (L2), 11.5.1 (L2), 14.2.1 (L1), 13.2.1 (L2).
*Kiểm chứng:* integration test (GD3-DINHDANH-08): API key hết hạn, đã thu hồi, của tài khoản dịch vụ bị khóa → `401`; API key trong query string → `401` và không xuất hiện trong log; gọi BFF bằng API key → `401`.

## 3. Quản lý phiên

**BM-PH-01 (BẮT BUỘC) — Mô hình phiên.** Trình duyệt chỉ giữ cookie phiên BFF; token OAuth chỉ nằm phía máy chủ (ADR-0006). Mỗi phiên BFF gắn với đúng một `PhienDangNhap` và một authorization của OpenIddict; thu hồi một nơi làm mất hiệu lực cả ba (GD3-DINHDANH-07 mục 1). Định danh phiên trong cookie là giá trị tham chiếu sinh bằng CSPRNG ≥ 128 bit, được Data Protection bảo vệ; mọi kiểm tra phiên thực hiện ở BFF/Api, không ở JavaScript.
*ASVS:* 7.2.1 (L1), 7.2.2 (L1), 7.2.3 (L1), 10.1.1 (L2).
*Kiểm chứng:* `BaseAuth.Bff.IntegrationTests`: quét mọi phản hồi (header và thân) trong bộ test không chứa chuỗi access token/refresh token đã cấp (ADR-0006 "Kiểm chứng"); unit test sinh khóa ticket: dùng `RandomNumberGenerator`, độ dài ≥ 16 byte.

**BM-PH-02 (BẮT BUỘC) — Thuộc tính cookie.** Cookie phiên `__Host-<maduan>-bff`: `Secure`, `HttpOnly`, `SameSite=Strict`, `Path=/`, không `Domain`, **không** `Expires`/`Max-Age` (cookie phiên trình duyệt — không có chức năng "ghi nhớ đăng nhập", ma trận 5.4). Cookie CSRF `__Host-<maduan>-csrf`: `Secure`, `SameSite=Strict`, `Path=/`, không `Domain`, **không** `HttpOnly` (Angular phải đọc để gửi header, DT-API-06) và không chứa dữ liệu nào ngoài token CSRF. Không cookie nào khác được BFF hoặc Api đặt, trừ cookie tương quan/nonce tạm thời của handler OpenID Connect trong lúc đăng nhập — các cookie đó cũng phải có `Secure`, `HttpOnly`, `SameSite` phù hợp và tiền tố `__Host-`. Tổng độ dài tên và giá trị mỗi cookie ≤ 4 096 byte.
*ASVS:* 3.3.1 (L1), 3.3.2 (L2), 3.3.3 (L2), 3.3.4 (L2), 3.3.5 (L3).
*Kiểm chứng:* integration test BFF (DT-KHAC-11): sau đăng nhập, mọi `Set-Cookie` có tên khớp `^__Host-[a-z0-9]+-[a-z0-9.-]+$`, có `Secure`, `Path=/`, không `Domain`; cookie `bff` có `HttpOnly`, `SameSite=Strict`, không `Expires`/`Max-Age`; mọi cookie ≤ 4 096 byte.

**BM-PH-03 (BẮT BUỘC) — Phiên mới khi xác thực.** Mỗi lần đăng nhập thành công (kể cả xác thực lại, kể cả khi trình duyệt đã có cookie phiên cũ) tạo khóa ticket mới, xóa ticket cũ phía máy chủ và ghi đè cookie; không bao giờ nâng quyền một phiên chưa xác thực bằng cách gắn danh tính vào định danh phiên có sẵn (chống session fixation).
*ASVS:* 7.2.4 (L1).
*Kiểm chứng:* integration test: lấy cookie phiên trước đăng nhập (nếu có), đăng nhập, so sánh — giá trị khác; gửi lại cookie cũ → `401`.

**BM-PH-04 (BẮT BUỘC) — Thời gian không hoạt động tối đa.** Tham số hệ thống `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut`: ngưỡng 1–15, mặc định 15. Phiên của chủ thể có ít nhất một phân công vai trò `YeuCauMfa = true` còn hiệu lực: thời gian không hoạt động tối đa 5 phút (ngưỡng 1–5; mã tham số chờ từ điển — mục 20; trước khi có mã, giá trị cố định 5 phút như ma trận 5.4). "Hoạt động" là request của người dùng tới `/api/**` hoặc `/hubs/**` qua BFF; request tự động định kỳ của giao diện (thăm dò `/bff/session`, nhịp giữ kết nối SignalR) **không** gia hạn phiên. Hết thời gian: BFF hủy ticket, OpenIddict thu hồi refresh token và authorization, `PhienDangNhap` ghi `ThoiDiemThuHoi`; request kế tiếp nhận `401`; giao diện hiển thị thông báo hết phiên và chuyển tới đăng nhập.
*ASVS:* 7.1.1 (L2), 7.3.1 (L2).
*Kiểm chứng:* integration test với `FakeTimeProvider` (GD4-BFF-01): không request trong 15 phút 1 giây → `401` và Api giả không nhận request; tài khoản `QuanTriAnNinh` → `401` sau 5 phút 1 giây; gọi `/bff/session` mỗi phút không giữ được phiên; test cấu hình — seed tham số bằng 15.

**BM-PH-05 (BẮT BUỘC) — Thời gian tồn tại tuyệt đối.** Phiên hết hiệu lực sau 12 giờ kể từ khi xác thực (ngưỡng 1–24 giờ, ma trận 5.4; mã tham số chờ CH-13), bất kể hoạt động. Refresh token có hạn tuyệt đối bằng đúng thời điểm này (xoay vòng không kéo dài hạn tuyệt đối). Access token 5 phút (ma trận 5.4). Authorization code ≤ 5 phút (giá trị gốc tại BM; ASVS cho phép tối đa 10 phút).
*ASVS:* 7.1.1 (L2), 7.3.2 (L2), 10.4.8 (L2), 10.4.3 (L1).
*Kiểm chứng:* integration test với `FakeTimeProvider`: phiên hoạt động liên tục (request mỗi 5 phút) bị `401` tại 12 giờ 1 giây; refresh token xoay vòng nhiều lần vẫn bị từ chối sau mốc tuyệt đối; dùng authorization code sau 5 phút 1 giây → `invalid_grant`.

**BM-PH-06 (BẮT BUỘC) — Giới hạn phiên đồng thời.** Một tài khoản có tối đa 3 phiên đăng nhập còn hiệu lực (ngưỡng 1–10, ma trận 5.4; mã tham số chờ CH-13). Phiên mới vượt giới hạn làm phiên **cũ nhất** bị thu hồi (`LoaiSuKien.ThuHoiPhienDangNhap` với chủ thể `LoaiChuThe.HeThong`), người dùng của phiên bị thu hồi nhận thông điệp trong ứng dụng ở lần truy cập kế tiếp qua màn hình đăng nhập lại. Hành vi này được ghi trong tài liệu người dùng.
*ASVS:* 7.1.2 (L2).
*Kiểm chứng:* integration test (GD3-DINHDANH-07): đăng nhập 4 lần → phiên thứ nhất `401`, ba phiên sau còn hiệu lực; nhật ký an ninh có một bản ghi thu hồi.

**BM-PH-07 (BẮT BUỘC) — Kết thúc và thu hồi phiên.**
1. Đăng xuất (`/bff/logout`, có CSRF): thu hồi refresh token tại máy chủ ủy quyền, kết thúc authorization, ghi `ThoiDiemThuHoi` cho `PhienDangNhap`, xóa ticket, xóa cookie, trả header `Clear-Site-Data: "cache", "cookies", "storage"`; giao diện xóa mọi dữ liệu đã tải trong bộ nhớ (store signal) trước khi điều hướng. Mọi trang đã xác thực có nút đăng xuất luôn hiển thị trong `DauTrang`.
2. Thu hồi **mọi** phiên của tài khoản khi: khóa, xóa, đặt lại mật khẩu bởi quản trị viên, đặt lại MFA (GD3-DINHDANH-07 mục 12).
3. Thu hồi **mọi phiên khác** phiên hiện tại khi chủ tài khoản: đổi mật khẩu, đăng ký hoặc gỡ một yếu tố MFA, tạo lại recovery code, đổi email hoặc số điện thoại. Base thực hiện tự động (chặt hơn "cho lựa chọn" của ASVS 7.4.3).
4. `QuanTriAnNinh` thu hồi được một phiên (`ThuHoiPhienDangNhap`) hoặc mọi phiên của một tài khoản; người dùng xem và thu hồi được phiên của chính mình (`LayDanhSachPhienDangNhapCuaToi`, `ThuHoiPhienDangNhapCuaToi`), thao tác thu hồi yêu cầu xác thực lại (BM-PH-08).
5. Phiên bị thu hồi mất hiệu lực **ở request kế tiếp** tại cả BFF và Api (Api kiểm tra bản ghi authorization mỗi request — ADR-0005 QĐ 3).
*ASVS:* 7.4.1 (L1), 7.4.2 (L1), 7.4.3 (L2), 7.4.4 (L2), 7.4.5 (L2), 7.5.2 (L2), 14.3.1 (L1).
*Kiểm chứng:* integration test cho từng sự kiện ở khoản 2, 3: bảng (sự kiện → tập phiên còn hiệu lực) khớp đặc tả; sau đăng xuất, gọi lại `/api/...` bằng cookie cũ → `401`; phản hồi `/bff/logout` có `Clear-Site-Data`; e2e Playwright (GD5-E2E-01): sau đăng xuất, nút "quay lại" của trình duyệt không hiển thị dữ liệu đã tải.

**BM-PH-08 (BẮT BUỘC) — Xác thực lại cho thao tác nhạy cảm.** Các thao tác sau yêu cầu chủ thể vừa xác thực lại (mật khẩu, hoặc một yếu tố MFA đã đăng ký, hoặc passkey) trong vòng 5 phút trước đó (giá trị gốc tại BM): đổi email, đổi số điện thoại, đăng ký/gỡ TOTP, đăng ký/gỡ passkey, tạo lại recovery code, thu hồi phiên của chính mình, xem recovery code còn lại. `DoiMatKhauCuaToi` đã yêu cầu mật khẩu hiện tại nên thỏa điều kiện. Thời điểm xác thực gần nhất đọc từ phiên phía máy chủ (claim thời điểm xác thực của OpenIddict, `auth_time`), không nhận từ client.
*ASVS:* 7.5.1 (L2), 7.5.2 (L2), 10.3.4 (L2).
*Kiểm chứng:* integration test: gọi từng endpoint trên với phiên xác thực cách 6 phút → bị từ chối với mã lỗi yêu cầu xác thực lại (mã chốt ở GD3-DINHDANH-05); sau xác thực lại → thành công.

**BM-PH-09 (BẮT BUỘC) — Thông báo cho người dùng về sự kiện phiên.** Đăng nhập từ thiết bị mới (`ThietBi` chưa từng thấy) gửi thông điệp trong ứng dụng và email tới chủ tài khoản (GD3-DINHDANH-07 mục 2, CH-12). Thiết bị nhận diện bằng cookie thiết bị riêng sinh ngẫu nhiên và user agent; không dùng kỹ thuật dấu vân tay trình duyệt (canvas, font, phần cứng) vì xâm phạm quyền riêng tư (BM-DL-01).
*ASVS:* 6.3.5 (L3 — base áp dụng một phần).
*Kiểm chứng:* integration test: đăng nhập từ cookie thiết bị mới → Mailpit nhận thư, bảng `thong_bao.thong_diep` có thông điệp `TrongUngDung`; đăng nhập lại cùng thiết bị → không gửi.

## 4. Kiểm soát truy cập

**BM-TQ-01 (BẮT BUỘC) — Từ chối mặc định.** Host Api và Bff đặt `AuthorizationOptions.FallbackPolicy` = yêu cầu chủ thể đã xác thực; route `AllowAnonymous` chỉ thuộc danh sách đóng của API-12 (`api.md`). Mỗi endpoint nghiệp vụ yêu cầu **đúng một** permission code qua hằng `<TenModule>QuyenHan` (DT-QH-04); endpoint `cua-toi` yêu cầu chủ thể `LoaiChuThe.NguoiDung`. Cấm `[Authorize(Roles = …)]`, kiểm tra tên vai trò trong mã, kiểm tra quyền hạn bằng so sánh chuỗi literal. Hub SignalR (`/hubs/thong-bao`) có `RequireAuthorization` và chỉ gửi thông điệp tới đúng người nhận (nhóm theo `NguoiDungId` lấy từ `IChuTheHienTai`, không theo tham số client gửi).
*ASVS:* 8.2.1 (L1), 8.3.1 (L1), 8.1.1 (L1), 4.4.3 (L2).
*Kiểm chứng:* test DT-QH-04 và API-12 (duyệt `EndpointDataSource`); test tích hợp: mọi route `/api/` không token → `401`, chủ thể không permission → `403` `HeThong.QuyenHan.TuChoiTruyCap`; test tích hợp hub: kết nối không phiên bị từ chối, client A không nhận thông điệp của client B; test tìm chuỗi `Roles =` → không kết quả.

**BM-TQ-02 (BẮT BUỘC) — Phạm vi dữ liệu và chống IDOR.**
1. Mọi truy vấn đọc/ghi bản ghi nghiệp vụ gắn đơn vị áp dụng bộ lọc phạm vi dữ liệu của chủ thể (`PhamViDuLieu`: `CaNhan`, `DonVi`, `DonViVaCapDuoi`, `ToanHeThong`) qua dịch vụ dùng chung của Building Blocks (NTLV-CAM-11), **trong câu truy vấn** (`WHERE`), không lọc sau khi tải về bộ nhớ.
2. Đối tượng chỉ định bằng tham số route nằm ngoài phạm vi → `404` `HeThong.TaiNguyen.KhongTimThay` giống hệt đối tượng không tồn tại; tham chiếu ngoài phạm vi trong thân/query → `403` `HeThong.PhamViDuLieu.TuChoiTruyCap` (API-06, API-12). Cả hai ghi `LoaiSuKien.TuChoiTruyCap`.
3. Id kiểu UUID v7 (ADR-0021) **không** phải biện pháp kiểm soát truy cập: không được lập luận "Id khó đoán nên không cần kiểm phạm vi".
4. Tham số lọc của người dùng chỉ thu hẹp, không mở rộng tập bản ghi ngoài phạm vi (API-09).
5. Khóa cache chứa dữ liệu theo chủ thể hoặc theo phạm vi phải chứa Id chủ thể hoặc dấu hiệu phạm vi (DT-KHAC-08) để không trả dữ liệu của người này cho người khác.
*ASVS:* 8.2.2 (L1), 8.1.1 (L1), 14.2.2 (L2).
*Kiểm chứng:* test tích hợp phạm vi dữ liệu của API-12 cho **mọi** endpoint có `{id}` (theory duyệt OpenAPI); kiểm thử xâm nhập GD6-PENTEST-01 kịch bản IDOR; thủ công — reviewer đọc mọi handler mới: đạt khi truy vấn đi qua dịch vụ phạm vi dữ liệu hoặc handler ghi lý do khái niệm không gắn đơn vị.

**BM-TQ-03 (BẮT BUỘC) — Đánh giá quyền hạn mỗi request, không tin token.** Quyền hạn không nằm trong token (ADR-0005 QĐ 4); Api đánh giá tập permission code hiệu lực của chủ thể qua port của PhanQuyen ở mỗi request (có thể dùng cache có xóa theo tag khi `PhanCongVaiTro`, `VaiTroQuyenHan` thay đổi — thu hồi quyền có hiệu lực ở request kế tiếp). Danh tính chủ thể lấy từ claim `sub` + `loai_chu_the` của token đã xác minh, qua `IChuTheHienTai` (DT-TRON-07); không đọc Id chủ thể từ route, query, thân, header tùy biến.
*ASVS:* 8.3.1 (L1), 10.3.2 (L2), 10.3.3 (L2).
*Kiểm chứng:* integration test: chủ thể có quyền gọi thành công → `HuyGan` quyền hạn khỏi vai trò → request kế tiếp `403`; test `cua-toi` của DT-API-10 (không tham số `taiKhoanId`, `nguoiDungId`, `chuTheId`).

**BM-TQ-04 (BẮT BUỘC) — Kiểm soát mức trường (chống mass assignment và lộ trường).**
1. Endpoint nhận request DTO khai báo tường minh từng trường được phép ghi; không bind trực tiếp vào entity; trường không có trong DTO bị từ chối (`HeThong.Request.KhongHopLe`, API-11 thuộc tính lạ).
2. Response DTO chỉ chứa trường cần cho use case; không trả entity, không trả `MatKhauHash`, security stamp, khóa TOTP, `Hash` của API key, trường kỹ thuật nội bộ.
3. Dữ liệu cá nhân trong DTO danh sách và chi tiết hiển thị dạng che (`Masking`); bản không che chỉ trả qua endpoint có permission code `XemDayDu` (CH-03) và mỗi lần dùng ghi `LoaiSuKien.XemDayDuDuLieuCaNhan`.
4. Trường chỉ một số vai trò được sửa (ví dụ `LaVaiTroHeThong`, `YeuCauMfa` của vai trò hệ thống) được kiểm tra trong handler, không dựa vào việc giao diện ẩn ô nhập.
*ASVS:* 8.2.3 (L2), 8.1.2 (L2), 15.3.1 (L1), 15.3.3 (L2), 14.2.6 (L3).
*Kiểm chứng:* test reflection — không endpoint nào có tham số kiểu `Entity`/`AggregateRoot`; không response DTO nào có thuộc tính tên chứa `Hash`, `SecurityStamp`, `Secret`; integration test gửi thuộc tính lạ `laVaiTroHeThong` trong `TaoVaiTro` → `400`; test `Masking` của GD2-BB-05.

**BM-TQ-05 (BẮT BUỘC) — Tách vai trò quản trị.** Ba vai trò hệ thống có tập quyền hạn seed đúng bằng ma trận phân tách vai trò ở `ma-tran-cap-do-3.md` mục 5.5; không vai trò hệ thống nào có toàn bộ quyền hạn ("siêu quản trị" bị cấm). Tóm tắt:
- `QuanTriHeThong` — vận hành: tài khoản (tạo, cập nhật, xóa, khôi phục), đơn vị, hồ sơ người dùng, tham số hệ thống, danh mục, mẫu thông báo, tác vụ nền, tài khoản dịch vụ; **không** có quyền khóa/mở khóa, đặt lại mật khẩu, đặt lại MFA, phân quyền, cấp API key, xem nhật ký.
- `QuanTriAnNinh` — an ninh: khóa/mở khóa, đặt lại mật khẩu, đặt lại MFA, chính sách mật khẩu, phiên đăng nhập, ứng dụng client OIDC, API key, vai trò và phân công vai trò, xem nhật ký an ninh; **không** tạo/xóa tài khoản, **không** xem/xuất nhật ký kiểm toán.
- `KiemToanVien` — chỉ đọc: xem, xuất, kiểm tra toàn vẹn nhật ký kiểm toán và nhật ký an ninh; **không** có quyền thay đổi dữ liệu nào.
Tách nhiệm vụ (`TachNhiemVu`) mặc định chặn một chủ thể giữ đồng thời `KiemToanVien` với `QuanTriHeThong` hoặc `QuanTriAnNinh` (đề xuất chặn thêm `QuanTriHeThong` ↔ `QuanTriAnNinh` chờ CH-MT3-10). Chủ thể không tự tạo/cập nhật phân công vai trò cho chính mình; không tự `Khoa`, `MoKhoa`, `DatLaiMatKhau`, `DatLaiMfa` trên tài khoản của chính mình; không xóa/khóa tài khoản giữ phân công `QuanTriAnNinh` cuối cùng.
*ASVS:* 8.1.1 (L1), 8.2.1 (L1).
*Kiểm chứng:* test seed (GD3-PHANQUYEN-01) so khớp tập quyền hạn ba vai trò với bảng ma trận 5.5; integration test ca âm cho từng ràng buộc "không tự thao tác trên chính mình" và `ViPhamTachNhiemVu`.

**BM-TQ-06 (BẮT BUỘC) — Giới hạn địa chỉ mạng quản trị.** Base có chức năng khai báo danh sách dải địa chỉ IP được phép thực hiện thao tác quản trị và thực thi tại Api dựa trên `DiaChiIp` đã xử lý proxy tin cậy (BM-TQ-07); mặc định danh sách rỗng = không giới hạn, đơn vị triển khai bắt buộc khai báo trước khi vận hành (ma trận 5.5). Thuật ngữ, mã tham số, phạm vi "thao tác quản trị" chờ CH-MT3-02 (mục 20).
*ASVS:* 8.2.4 (L3 — yêu cầu pháp lý Việt Nam, không phải L2).
*Kiểm chứng:* integration test (sau khi CH-MT3-02 có kết luận): danh sách chứa `10.0.0.0/8`, request quản trị từ `192.0.2.1` → `403` và `LoaiSuKien.TuChoiTruyCap`.

**BM-TQ-07 (BẮT BUỘC) — Địa chỉ IP nguồn tin cậy.** `UseForwardedHeaders` chỉ tin `X-Forwarded-For`/`X-Forwarded-Proto` từ danh sách proxy khai báo trong Options (`KnownProxies`/`KnownNetworks`), `ForwardLimit` bằng đúng số proxy; BFF ghi đè (không nối thêm) header chuyển tiếp trước khi gửi tới Api. Mọi quyết định dựa trên IP (rate limiting, nhật ký, giới hạn mạng quản trị) dùng giá trị đã xử lý này.
*ASVS:* 15.3.4 (L2), 4.1.3 (L2).
*Kiểm chứng:* integration test: request trực tiếp (không qua proxy khai báo) kèm `X-Forwarded-For: 1.2.3.4` → `DiaChiIp` ghi nhận là địa chỉ kết nối thật, không phải `1.2.3.4`; qua BFF, header do client gửi bị thay.

**BM-TQ-08 (BẮT BUỘC) — Phân quyền luôn ở backend.** Guard, directive ẩn nút, lọc menu ở frontend chỉ phục vụ trải nghiệm (KTB-HOST-04). Tải xuống tệp, xuất dữ liệu, SignalR, tác vụ `ChayNgay` đều kiểm quyền ở backend.
*ASVS:* 8.3.1 (L1).
*Kiểm chứng:* như KTB-HOST-04; e2e gọi API trực tiếp với tài khoản thiếu quyền.
