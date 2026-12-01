# ADR-0024: Tầng nền dùng chung tên Foundation, chia thư mục con theo tính năng kỹ thuật

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đã duyệt — chủ dự án (truyền qua agent quản lý), 2026-12-01 |
| Ngày | 2026-12-01 |
| Liên quan | QD-034; ADR-0002, ADR-0003, ADR-0017; `kien-truc-backend.md` KTB-CAU-01, KTB-CAU-02, KTB-CAU-03, KTB-BB-01, KTB-AT-45; `dat-ten.md` DT-NET-01, DT-NET-02, DT-NET-03, DT-NET-09; `tu-dien-thuat-ngu.md` TD-12; `00-nguyen-tac-lam-viec.md` NTLV-RV-10; gói `GD2-BB-07` |

## Bối cảnh

- Tầng dùng chung `BaseAuth.BuildingBlocks.{Domain,Contracts,Application,Infrastructure,Api}` (KTB-BB-01) mang tên "Building Blocks". Chủ dự án nhận xét tên này dễ hiểu sai ("block" gợi nghĩa chặn/cản) và không nói rõ vai trò "nền mà mọi module đứng trên".
- DT-NET-03 và KTB-CAU-02 viết cho module: thư mục chỉ `Features`, `Persistence`, `Configurations`, `Migrations`, `Endpoints`, `Jobs` và slice; kiểu `Domain`/`Contracts` ở gốc. Foundation không có slice, nên mọi tệp nằm phẳng ở gốc project. Đếm tệp `.cs` ngày 2026-12-01 (kể cả tệp chưa commit của `GD2-BB-04`): `Api` 62, `Infrastructure` 42, `Application` 41, `Domain` 18, `Contracts` 9; còn tăng ở `GD2-BB-04` → `-06`.
- Thư mục `src/backend/BuildingBlocks/Mapperly/` (một tệp, không phải project) nằm ngoài 5 project, trái tinh thần KTB-CAU-01.

## Phương án đã xét

- A. Giữ `BuildingBlocks`, giữ thư mục phẳng: không tốn công đổi; loại vì tên gây hiểu nhầm và thư mục 40–60 tệp phẳng làm review, tìm mã, nhận ranh giới tính năng chậm.
- B. Đổi tên `Shared`/`Common`/`Core`: tên quen thuộc; loại vì `Common` bị cấm (KTB-CAU-02), `Shared`/`Core` mơ hồ và dễ thành nơi gom mã tùy tiện, trái KTB-BB-03.
- C. Đổi tên `Foundation`, thư mục con theo tính năng kỹ thuật một cấp, danh sách đóng theo từng project (chọn): tên nói đúng vai trò "nền"; thư mục theo tính năng (Outbox, Idempotency, Errors…) khớp cách đọc mã của người review; danh sách đóng giữ tính kiểm chứng tự động như DT-NET-03.
- D. Thư mục theo loại kỹ thuật (`Interfaces/`, `Middlewares/`, `Options/`): quen thuộc với nhiều dự án; loại vì tách một tính năng ra nhiều thư mục, trái mục tiêu nhìn thấy ranh giới tính năng.

## Quyết định

1. **QĐ 1 — Tên**: `BaseAuth.BuildingBlocks.<Tang>` → `BaseAuth.Foundation.<Tang>`; thư mục `src/backend/BuildingBlocks/` → `src/backend/Foundation/`; project test `BaseAuth.Foundation.<Tang>.UnitTests`; khóa cấu hình `BuildingBlocks:` → `Foundation:`; phương thức `AddBuildingBlocks`/`UseBuildingBlocks` → `AddFoundation`/`UseFoundation`; scope commit `building-blocks` → `foundation`. Mã luật `KTB-BB-*` và mã gói `GD2-BB-*` giữ nguyên làm mã ổn định (đã được trích ở báo cáo, chú thích mã, tiến độ).
2. **QĐ 2 — Thư mục**: mỗi project Foundation (trừ `Contracts`) chia thư mục con theo tính năng kỹ thuật, tên Anh, đúng một cấp, chỉ thuộc danh sách cho phép từng project ở KTB-CAU-03; gốc chỉ chứa lớp đăng ký DI/pipeline của cả project và kiểu là port/khái niệm cắt ngang không thuộc một tính năng hoặc được ≥ 2 thư mục tính năng dùng (làm rõ 2026-12-01, QD-035). Vẫn cấm `Common`, `Helpers`, `Services`, `Utils`, `Adapters`. Project module giữ KTB-CAU-02.
3. **QĐ 3 — Mapperly**: `MapperlyMacDinh.cs` chuyển vào `BaseAuth.Foundation.Application/Mapping/`, loại khỏi biên dịch của chính project, link vào `*.Modules.*.Application` qua `Directory.Build.targets`; `src/backend/Foundation/` chỉ chứa 5 thư mục project.

## Hệ quả

- Tích cực: tên phản ánh vai trò; tìm mã theo tính năng; ranh giới tính năng thấy được trong review.
- Tiêu cực: namespace Foundation thêm đoạn thư mục (DT-NET-02), mã module cần thêm `using` theo tính năng; một lần đổi tên lớn chạm mọi project, CI, CODEOWNERS, commitlint, tài liệu.
- Rủi ro: (1) còn sót tên cũ trong mã/cấu hình → `GD2-BB-07` nghiệm thu bằng `git grep -n -i -E "building[- ]?blocks?"` cộng mẫu `Bb` (`git grep -n -E "Bb[A-Z_]"`) trong `src/`, `.github/`, `deploy/`, tệp cấu hình gốc (trừ tên nhánh lịch sử); (2) thư mục mới mọc tùy tiện → KTB-AT-45 chặn thư mục ngoài danh sách; (3) đoạn namespace trùng tên kiểu → DT-NET-09 kiểm.
- Việc thêm: gói `GD2-BB-07` (đổi tên + chia thư mục, kể cả tệp chưa commit của `GD2-BB-04` ở trạng thái build được, không sửa logic); `GD2-BB-04` → `-06` tiếp tục trên cấu trúc mới. Câu hỏi còn mở về vị trí một số tệp, thư mục project test, host, tên instrument: `tien-do.md` CH-50 → CH-53.
- Ma trận cấp độ 3: không đổi dòng nào.

## Kiểm chứng

- KTB-AT-45 (`BaseAuth.ArchitectureTests`): `src/backend/Foundation/` đúng 5 thư mục project; thư mục con mỗi project thuộc danh sách KTB-CAU-03, một cấp; namespace khớp; không thư mục cấm.
- DT-NET-01 (regex có `Foundation`), KTB-CAU-01 (`src/backend/` ∈ {`Foundation`, `Modules`, `Hosts`, `tests`}).
- `GD2-BB-07`: build, test, lint xanh; `git grep -n -i -E "building[- ]?blocks?"` và `git grep -n -E "Bb[A-Z_]"` ngoài tên nhánh lịch sử và `docs/` lịch sử không còn kết quả.
