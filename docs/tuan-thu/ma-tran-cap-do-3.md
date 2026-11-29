# Ma trận đối chiếu yêu cầu an toàn hệ thống thông tin cấp độ 3

| Thuộc tính | Giá trị |
|---|---|
| Mã tài liệu | TT-MATRAN-CD3 |
| Phiên bản | 1.1 |
| Trạng thái | Dự thảo — chờ chủ dự án duyệt |
| Ngày lập | 2026-11-29 |
| Căn cứ quyết định | [ADR-0001](../adr/0001-pham-vi-tuan-thu-cap-do-3.md) (cấp độ 3, OWASP ASVS 5.0.0 L2) |
| Tài liệu liên quan | [`lo-trinh.md`](../ke-hoach/lo-trinh.md) (`GD3-*`, `GD5-SAOLUU-01`, `GD6-*`), [`tu-dien-thuat-ngu.md`](../rules/tu-dien-thuat-ngu.md), [`dat-ten.md`](../rules/dat-ten.md), [`kien-truc-backend.md`](../rules/kien-truc-backend.md), [`00-nguyen-tac-lam-viec.md`](../rules/00-nguyen-tac-lam-viec.md); ma trận OWASP ASVS 5.0 L2 (tài liệu riêng, ADR-0001 quyết định 4) |
| Người dùng | Agent viết mã, reviewer (GD2–7); agent quản lý (`GD6-CAPDO3-01`); đơn vị triển khai (hồ sơ đề xuất cấp độ) |

Viết tắt: **ĐVTK** = đơn vị triển khai.

## 1. Mục đích và phạm vi

1. Đối chiếu **từng** yêu cầu an toàn HTTT cấp độ 3 với phần base đáp ứng, phần ĐVTK phải làm, bằng chứng dự kiến (ADR-0001 quyết định 4).
2. Bộ văn bản chính (đã chốt): **NĐ 85/2016/NĐ-CP**, **TT 12/2022/TT-BTTTT** (Phụ lục III), **TCVN 11930:2017** (mục 7); thêm **QĐ 742/QĐ-BTTTT** (mục 7; TT12 Điều 9 khoản 8 bắt buộc với phần mềm nội bộ).
3. Văn bản mới 2026 (Luật An ninh mạng 116/2025/QH15, NĐ 331/2026/NĐ-CP, TCVN 14423:2026) không làm trái bộ đã chốt; lập ma trận C (mục 8); quyết định căn cứ: CH-28.
4. Base chịu trách nhiệm phần **ứng dụng** và dữ liệu ứng dụng quản lý (ADR-0001 quyết định 2); hạ tầng, quản lý thuộc ĐVTK (quyết định 3, mục 9).
5. Ngoài phạm vi: an toàn vật lý (TT12 Điều 9 khoản 2); hệ thống xử lý bí mật nhà nước (base không được dùng — `CD3-UD-15`).

## 2. Cách đọc ma trận

### 2.1. Các cột

Cột ma trận A/B/C: Mã/điều khoản · Nội dung yêu cầu (giữ ý, số liệu gốc) · Phạm vi (mục 2.2) · Cách base đáp ứng · ASVS ("Không có" = không có yêu cầu ASVS 5.0.0 L1/L2 tương ứng) · Bằng chứng dự kiến · Trạng thái (mục 2.3).

- **Mã dòng** `CD3-<nhóm>-<số 2 chữ số>`: duy nhất, ổn định, test và PR trích dẫn. Nhóm: `QL` quản lý, `TK` thiết kế hệ thống, `MG` mạng, `MC` máy chủ, `UD` ứng dụng, `DL` dữ liệu, `PM` phần mềm nội bộ (QĐ 742), `TC` TCVN 14423:2026.
- **Nguồn viết tắt:** "TCVN 11930" = TCVN 11930:2017; "TT12 PL III" = Phụ lục III TT 12/2022; "QĐ742 PL" = Phụ lục QĐ 742; "TCVN 14423" = TCVN 14423:2026.
- Phạm vi nhiều giá trị phân tách `;`; cột "Cách base đáp ứng" tách bằng nhãn **Base:** và **Đơn vị triển khai:**.

### 2.2. Giá trị cột "Phạm vi" (PV)

| Mã | Giá trị | Ý nghĩa |
|---|---|---|
| B | Ứng dụng — base đáp ứng | Base hiện thực bằng mã, cấu hình mặc định hoặc tài liệu; dự án tạo từ base thừa hưởng (trừ khi dòng ghi rõ). |
| H | Hạ tầng — ngoài base | ĐVTK thực hiện trên mạng, máy chủ, HĐH, CSDL, kho lưu trữ, thiết bị an ninh; base chỉ cung cấp cấu hình mẫu/script/hướng dẫn nếu dòng ghi. |
| Q | Quản lý — ngoài base | ĐVTK thực hiện bằng chính sách, quy chế, quy trình, nhân sự, hồ sơ; base chỉ cung cấp tài liệu hỗ trợ nếu dòng ghi. |
| K | Không bắt buộc ở cấp độ 3 | Chỉ ma trận B: yêu cầu QĐ 742 có cột cấp độ không gồm cấp độ 3; không dùng chung với giá trị khác trên một dòng. |

### 2.3. Giá trị cột "Trạng thái" (TT)

| Giá trị | Điều kiện |
|---|---|
| Chưa triển khai (CTK) | Chưa có mã/cấu hình/tài liệu bằng chứng. **Phiên bản 1.0: mọi dòng mang giá trị này, trừ dòng "Không bắt buộc ở cấp độ 3" mà base không có chức năng ("Không áp dụng").** |
| Đã triển khai (ĐTK) | Có mã/cấu hình/tài liệu và ≥ 1 bằng chứng truy được; cột "Bằng chứng dự kiến" đã thay bằng đường dẫn thực. |
| Đã kiểm chứng (ĐKC) | "Đã triển khai" và qua đánh giá GD6 (`GD6-ASVS-01`, `GD6-PENTEST-01`) không còn phát hiện mở. |
| Không áp dụng (KAD) | (1) Dòng ngoài base khi ĐVTK ghi kết luận trong bản sao ma trận (mục 9.6); (2) trong repo base: dòng "Không bắt buộc ở cấp độ 3" mà base không có chức năng, và dòng "Đã loại bỏ" (MT3-01). |

### 2.4. Đánh dấu độ tin cậy

- **CẦN XÁC MINH**: chưa tra được nguồn chính thức hoặc cách hiểu chưa chắc. Cấm dùng làm căn cứ duy nhất kết luận "đạt"; phải xác minh (bản gốc hoặc tổ chức đánh giá) và cập nhật dòng.
- **CH-28 → CH-48** (`tien-do.md` mục 4; mã cũ CH-MT3-01 → 21, mục 11.1): câu hỏi mở; dòng phụ thuộc câu hỏi chưa kết luận không chuyển "Đã triển khai". Đã kết luận 2026-11-29 (QD-028, QD-029): CH-29, 30, 38, 39, 40, 41, 42, 43, 44, 45, 46, 48; còn mở: CH-28, 31 → 37, 47.

### 2.5. Nguyên tắc phân chia base và đơn vị triển khai (QD-029)

- **PC-1.** Yêu cầu nào cưỡng chế được trong ứng dụng thì **base làm** (mã, cấu hình mặc định, màn hình, nhật ký) và có gói việc trong `lo-trinh.md`.
- **PC-2.** Yêu cầu thuộc hạ tầng hoặc quản lý thì **ĐVTK làm**; base cung cấp tài liệu hướng dẫn (script, cấu hình mẫu, danh mục) ở `GD5-SAOLUU-01`, `GD6-HARDENING-01`, `GD7-TAILIEU-01`.
- **PC-3.** Dòng ma trận ghi rõ hai phần **Base:** và **ĐVTK:**, kèm mã gói việc; cột "Phạm vi" phản ánh đúng (B nếu base làm, H/Q nếu ĐVTK làm).

## 3. Căn cứ pháp lý và nguồn tra cứu

### 3.1. Bộ văn bản đối chiếu chính (đã chốt)

| Văn bản | Ban hành / hiệu lực | Nội dung dùng | Nguồn |
|---|---|---|---|
| NĐ 85/2016/NĐ-CP | 01/7/2016 | Điều 9 (tiêu chí cấp độ 3); Điều 20 (kiểm tra, đánh giá định kỳ hằng năm hệ thống cấp độ 3 bởi tổ chức chuyên môn được cấp phép) | N1, N2 |
| TT 12/2022/TT-BTTTT | 12/8/2022; hiệu lực 01/10/2022 | Điều 8, Điều 9 (khoản 8 phần mềm nội bộ; khoản 9 thuê trung tâm dữ liệu/đám mây), Điều 10 khoản 3, Phụ lục III | N3, N4 |
| TCVN 11930:2017 | 2017 | Mục 7 (7.1 quản lý, 7.2 kỹ thuật) | N5 |
| QĐ 742/QĐ-BTTTT | 22/4/2022; hiệu lực từ ngày ký | Mục II và Phụ lục (cột cấp độ 3; mức áp dụng xác định theo cột "x", đối chiếu hai cách đọc cho kết quả trùng) | N6 |
| Khung phát triển phần mềm an toàn 1.0 (CV 166/BTTTT-CATTT) | 10/02/2022 | TT12 Điều 9 khoản 8 điểm a bắt buộc tuân thủ. **CẦN XÁC MINH**: chưa đọc toàn văn; theo N7 dựa trên NIST SSDF. Đối chiếu quy trình base ở `GD6-CAPDO3-01`. | N7 |

### 3.2. Thay đổi khung pháp lý 2026 — CẦN XÁC MINH

Nguồn không phải Công báo; phải đối chiếu bản chính thức trước khi làm căn cứ.

| Văn bản | Thông tin tra được | Ảnh hưởng | Nguồn |
|---|---|---|---|
| Luật An ninh mạng 116/2025/QH15 | Thông qua 10/12/2025, hiệu lực 01/7/2026. | Căn cứ của NĐ 331/2026. Chưa xác minh Luật ATTT mạng 2015 và NĐ 85/2016 hết hiệu lực hay không (N9: "còn hiệu lực"). | N8, N9 |
| NĐ 331/2026/NĐ-CP | Hiệu lực 19/8/2026; Điều 13 tiêu chí cấp độ 3; Điều 21 hồ sơ; Điều 28–30 biện pháp theo cấp độ; Điều 31 (báo cáo sự cố 72 giờ, thông báo ban đầu sự cố nghiêm trọng 24 giờ); Điều 39 chuyển tiếp: hệ thống đầu tư trước 01/7/2026 hoàn thành phê duyệt cấp độ theo NĐ 85/2016 trong 06 tháng, đáp ứng NĐ 331/2026 trong 12 tháng kể từ ngày Luật 116/2025/QH15 có hiệu lực. | Hệ thống mới sau 19/8/2026 nhiều khả năng lập hồ sơ theo NĐ 331/2026 và đáp ứng tiêu chuẩn quốc gia về An ninh mạng — Yêu cầu cơ bản. | N10, N11, N12 |
| TCVN 14423:2026 (xuất bản lần 2) | Theo N13: Quyết định 3243/QĐ-BKHCN, hiệu lực 24/7/2026, **thay thế TCVN 14423:2025 và TCVN 11930:2017**. Mục 5: yêu cầu cơ bản cấp độ 3 (18 nhóm 5.1–5.18), số liệu cụ thể hơn. | Ma trận C; số liệu dùng chọn **mặc định** mục 5 khi chặt hơn và không trái bộ đã chốt. | N13, N14 |

Kết luận: mặc định mục 5 đáp ứng **đồng thời** TCVN 11930:2017 và TCVN 14423:2026 khi không mâu thuẫn; căn cứ chính thức: CH-28.

### 3.3. Thứ tự ưu tiên khi nguồn mâu thuẫn

1. Văn bản pháp luật, TCVN Việt Nam (mục 3.1; 3.2 khi đã xác minh) đứng trên OWASP ASVS 5.0.0.
2. Yêu cầu Việt Nam buộc **có chức năng** mà ASVS khuyến cáo không dùng (quy tắc loại ký tự — ASVS 6.2.5; đổi mật khẩu định kỳ — ASVS 6.2.10): base **có chức năng**, chọn mặc định đáp ứng yêu cầu Việt Nam, ghi điểm lệch trong ma trận ASVS với trạng thái "Lệch có chủ đích — căn cứ <điều khoản>" (danh sách: mục 5.2).
3. Hai văn bản Việt Nam cùng có số liệu: lấy số chặt hơn làm mặc định, trừ khi gây rủi ro an ninh khác (ghi lý do, đưa vào câu hỏi mở).

### 3.4. Nguồn tra cứu (ngày 2026-11-29)

| Mã | Nguồn | Độ tin cậy |
|---|---|---|
| N1 | NĐ 85/2016 — https://hethongphapluat.com/nghi-dinh-85-2016-nd-cp-ve-bao-dam-an-toan-he-thong-thong-tin-theo-cap-do/dieu-9 (và `/dieu-12`, `/dieu-15`, `/dieu-20`) | Trang đăng lại; có đoạn ẩn nhắm vào công cụ AI (bỏ qua). Cần đối chiếu Công báo. |
| N2 | NĐ 85/2016 — https://caselaw.vn/van-ban-phap-luat/116520-nghi-dinh-85-2016-nd-cp-ve-bao-dam-an-toan-he-thong-thong-tin-theo-cap-do | Đăng lại. |
| N3 | TT 12/2022 (PDF) — https://www.qtsc.com.vn/uploads/files/2022/09/06/12_2022_TT-BTTTT.pdf | Lớp văn bản lỗi phông; dùng N4 trích chữ. |
| N4 | TT 12/2022 (HTML, đủ phụ lục) — https://caselaw.vn/van-ban-phap-luat/412945-thong-tu-so-12-2022-tt-btttt-ngay-12-08-2022-cua-bo-truong-bo-thong-tin-va-truyen-thong-huong-dan-nghi-dinh-85-2016-nd-cp-ve-bao-dam-an-toan-he-thong-thong-tin-theo-cap-do | Tiêu đề PL III thiếu số, ngày (lỗi biên tập); bảng khớp TCVN 11930 mục 7. |
| N5 | TCVN 11930:2017 (PDF toàn văn) — bản tải khi tra cứu | **CẦN XÁC MINH** địa chỉ phát hành chính thức (Bộ KH&CN). |
| N6 | QĐ 742/QĐ-BTTTT (PDF) — https://www.qtsc.com.vn/uploads/files/2022/07/01/742_QD-BTTTT.pdf | Đọc được. |
| N7 | CV 166/BTTTT-CATTT — https://thuvienphapluat.vn/cong-van/Cong-nghe-thong-tin/Cong-van-166-CATTT-ATHTTT-2022-khung-phat-trien-phan-mem-an-toan-phien-ban-1-515757.aspx | Chỉ tóm tắt. |
| N8 | Luật An ninh mạng 2025 — https://thuvienphapluat.vn/van-ban/cong-nghe-thong-tin/Luat-An-ninh-mang-2025-so-116-2025-QH15-666020.aspx ; https://vbpl.moj.gov.vn/TW/Lists/vbpq/Attachments/187039/116.2025.QH15.docx | Chưa đọc điều khoản thi hành. |
| N9 | Hiệu lực NĐ 85/2016 — https://thuvienphapluat.vn/van-ban/cong-nghe-thong-tin/decree-85-2016-nd-cp-on-the-security-of-information-systems-by-classification-318857.aspx ; https://vanban.vcci.com.vn/nghi-dinh-852016nd-cp-cua-chinh-phu-ve-viec-bao-dam-an-toan-he-thong-thong-tin-theo-cap-do | "Còn hiệu lực" lúc tra; **CẦN XÁC MINH** với CSDL chính thức. |
| N10 | NĐ 331/2026 — https://hethongphapluat.com/nghi-dinh-331-2026-nd-cp-ve-bao-ve-an-ninh-mang-doi-voi-he-thong-thong-tin.html | Đăng lại toàn văn; có đoạn ẩn nhắm vào công cụ AI (bỏ qua). |
| N11 | NĐ 331/2026 — https://luatnguyen.vn/van-ban-phap-luat/nghi-dinh-so-331-2026-nd-cp-3160.html | Đăng lại. |
| N12 | Bộ Xây dựng về NĐ 331/2026 — https://moc.gov.vn/vn/tin-tuc/1305/96479/bien-phap-bao-ve-an-ninh-mang-doi-voi-he-thong-thong-tin.aspx | Xác nhận hiệu lực 19/8/2026; không nêu thay thế NĐ 85/2016. |
| N13 | Công bố TCVN 14423:2026 — https://thietbipcccbinhduong.com/tcvn-14423-2026-an-ninh-mang-he-thong-thong-tin/ | Trang thương mại, **không chính thức**; số quyết định và việc thay thế TCVN 11930 **CẦN XÁC MINH**. |
| N14 | TCVN 14423:2026 (PDF toàn văn) — bản tải khi tra cứu | **CẦN XÁC MINH** địa chỉ phát hành chính thức. |
| N15 | OWASP ASVS 5.0.0 — https://github.com/OWASP/ASVS/tree/master/5.0/en | Danh sách L1/L2 cho cột ASVS. |

## 4. Tiêu chí xác định cấp độ 3

ĐVTK tự xác định cấp độ (base không quyết định thay). Cấp độ 3 khi thuộc một trong các trường hợp:

- **NĐ 85/2016 Điều 9 (N1; CẦN XÁC MINH nguyên văn):** (1) xử lý bí mật nhà nước hoặc phục vụ quốc phòng, an ninh mà bị phá hoại tổn hại quốc phòng, an ninh; (2) phục vụ người dân, doanh nghiệp: thông tin và dịch vụ công trực tuyến mức 3 trở lên, dịch vụ trực tuyến thuộc ngành nghề kinh doanh có điều kiện, hoặc dịch vụ trực tuyến khác xử lý thông tin riêng, thông tin cá nhân của ≥ 10.000 người sử dụng; (3) hạ tầng thông tin dùng chung trong phạm vi một ngành, một tỉnh hoặc một số tỉnh; (4) điều khiển công nghiệp phục vụ công trình xây dựng cấp II, III, IV.
- **NĐ 331/2026 Điều 13 (N10; CẦN XÁC MINH hiệu lực):** (1) như trên (tổn hại an ninh quốc gia); (2) dịch vụ trực tuyến thuộc ngành, nghề đầu tư kinh doanh có điều kiện; hệ thống giải quyết thủ tục hành chính; dịch vụ trực tuyến khác xử lý thông tin cá nhân của ≥ 100.000 chủ thể (dữ liệu cá nhân cơ bản) hoặc ≥ 10.000 chủ thể (dữ liệu cá nhân nhạy cảm); (3) hạ tầng thông tin phục vụ cơ quan, tổ chức trong phạm vi một bộ, một ngành, một tỉnh hoặc một số tỉnh; (4) điều khiển công nghiệp phục vụ công trình cấp II, III, IV; (5) hệ thống khác do Thủ tướng quyết định hoặc đánh giá rủi ro theo Khung quản lý rủi ro an ninh mạng.
- Base **không** dùng cho hệ thống xử lý bí mật nhà nước (trường hợp 1): sản phẩm mật mã (TCVN 11930 7.2.3.4 a) ngoài phạm vi.

## 5. Giá trị an ninh bắt buộc của base

Nguồn sự thật cho mặc định và ngưỡng mà `lo-trinh.md` dẫn chiếu.

- **Ngưỡng**: miền giá trị validator chấp nhận; `CapNhatChinhSachMatKhau`, cập nhật tham số hệ thống, cấu hình khởi động phải từ chối giá trị ngoài ngưỡng (mã lỗi `dat-ten.md` DT-KHAC-01, chốt ở gói triển khai).
- **Mặc định**: giá trị seed/`appsettings.json` khi cài mới; test so sánh với bảng này (ADR-0001 "Kiểm chứng tuân thủ"); đổi bảng phải đổi test cùng PR (MT3-03).

### 5.1. Thời gian lưu nhật ký

- **Nguồn:** 11930 7.2.3.3 c (ứng dụng ≥ 03 tháng), 7.2.2.3 đ, 7.2.1.4 đ (máy chủ, thiết bị mạng ≥ 03 tháng), 7.2.2.3 c (đủ dung lượng, không mất/tràn); QĐ742 PL 3.2 b, c (xem `CD3-UD-13`, `CD3-UD-14`); 14423 5.8.2.1 a (CẦN XÁC MINH hiệu lực): ≥ 03 tháng, rà soát nhật ký ≥ 01 lần/06 tháng.

| Tham số | Ngưỡng | Mặc định | Căn cứ |
|---|---|---|---|
| `NhatKy.NhatKyKiemToan.SoNgayGiuLai` (số ngày bản ghi `nhat_ky.nhat_ky_kiem_toan` nằm trong DB trước khi được chuyển lưu trữ) | ≥ 92 (03 tháng dài nhất = 31+31+30); cận trên 3 650 | 365 | Chu kỳ đánh giá hằng năm (NĐ 85/2016 Điều 20 khoản 2 điểm c) và hai chu kỳ rà soát 06 tháng. |
| `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (`nhat_ky.nhat_ky_an_ninh`) | ≥ 92; cận trên 3 650 | 365 | Như trên. |
| Nhật ký truy cập ứng dụng, nhật ký lỗi tại hệ thống tập trung (hạ tầng; `CD3-UD-12`, `CD3-UD-14`) | ≥ 92 ngày | ĐVTK quyết định; khuyến nghị 365 ngày | Base không lưu hai nhóm này trong DB. |

- Không có chức năng xóa nhật ký; bản ghi quá `SoNgayGiuLai` chỉ được chuyển `LuuTru` theo chính sách (chờ CH-05 `tien-do.md`); chưa có chuyển lưu trữ thì bản ghi nằm nguyên trong DB.

### 5.2. Chính sách mật khẩu

- **Nguồn:** 11930 7.2.3.1 c (**không** quy định con số); QĐ742 PL 1.3 (cấp độ 3: a–e), PL 1.2 (xem `CD3-UD-02`, `CD3-UD-03`, `CD3-PM-05`); ASVS 6.2.1, 6.2.9 (≥ 8, khuyến nghị mạnh ≥ 15; cho phép ≥ 64 ký tự); ASVS 6.2.5, 6.2.10 (không quy tắc thành phần, không đổi định kỳ) — **mâu thuẫn nguồn Việt Nam, xử lý theo mục 3.3 khoản 2**.
- **14423 5.6.2.2 b** (CẦN XÁC MINH hiệu lực; "Có thể thực hiện cấu hình như sau"): dùng MFA ≥ 08 ký tự; không MFA ≥ 14 ký tự gồm chữ thường, chữ hoa, ký tự đặc biệt, chữ số; quản trị: MFA, đổi ≥ 01 lần/02 tháng, không trùng 10 mật khẩu trước; đổi mật khẩu ở lần đăng nhập đầu.

Bản ghi duy nhất `dinh_danh.chinh_sach_mat_khau` (`ChinhSachMatKhau`):

| Thuộc tính | Ngưỡng | Mặc định | Căn cứ |
|---|---|---|---|
| `DoDaiToiThieu` | 8–64 | 15 | ≥ 14 TCVN 14423 (không MFA); 15 = ASVS 6.2.1. |
| Độ dài tối đa | Cố định ≥ 64 | 128 | ASVS 6.2.9; GD3-DINHDANH-02 mục 1. |
| Quy tắc loại ký tự (đủ 4 loại: thường, hoa, số, đặc biệt) — **chưa có thuật ngữ, CH-31** | Bật/tắt | Bật | TCVN 11930 7.2.3.1 c, QĐ742 PL 1.3 b; TCVN 14423 5.6.2.2 b. **Lệch có chủ đích ASVS 6.2.5.** |
| `ChuKyDoiMatKhauNgay` | 1–60 | 60 | QĐ742 PL 1.3 c; TCVN 14423 5.6.2.2 b (quản trị ≥ 01 lần/02 tháng; chính sách chung nên lấy mức quản trị; tách chu kỳ: CH-32). **Lệch có chủ đích ASVS 6.2.10.** |
| `SoMatKhauCuKhongDuocDungLai` | 10–24 | 10 | TCVN 14423 5.6.2.2 b; cận trên 24 giới hạn `dinh_danh.lich_su_mat_khau`. |
| `SoLanDangNhapSaiToiDa` | 3–5 | 5 | Mục 5.3. |
| `ThoiGianTamKhoaPhut` | 15–1 440 | 30 | Mục 5.3. |
| Danh sách mật khẩu phổ biến bị lộ; cấm chứa tên đăng nhập | Luôn bật | Bật | ASVS 6.2.4, 6.2.11, 6.2.12; GD3-DINHDANH-02 mục 2. |
| Thuật toán băm | Cố định | PBKDF2-HMAC-SHA512 (`PasswordHasher` Identity), số vòng theo ADR-0012 | ASVS 11.4.2. "Thuật toán tương đương" của QĐ742 PL 1.2 — **CẦN XÁC MINH** với tổ chức đánh giá rằng PBKDF2-HMAC-SHA512 được chấp nhận. |

- **CẦN XÁC MINH:** "thời gian yêu cầu thay đổi" và "thời gian hợp lệ" (TCVN 11930 7.2.3.1 c; QĐ742 PL 1.3 c, d) — base hiểu là một thời hạn: hợp lệ `ChuKyDoiMatKhauNgay` ngày kể từ `ThoiDiemDoiMatKhau`; hết hạn thì lần đăng nhập kế bị chặn ở bước đổi mật khẩu (không cấp phiên) tới khi đổi thành công (QĐ742 PL 1.3 đ, e). Nếu cần hai tham số: CH-32.
- Không có mật khẩu mặc định: tài khoản do quản trị viên tạo nhận liên kết đặt mật khẩu lần đầu qua email (GD3-DINHDANH-01 mục 5); tài khoản quản trị đầu tiên được seed phải có `YeuCauDoiMatKhau = true`, mật khẩu khởi tạo ngẫu nhiên hiển thị một lần (ASVS 6.4.1, 6.3.2).

### 5.3. Tạm khóa tài khoản khi đăng nhập sai

- **Nguồn:** 11930 7.2.3.1 d; QĐ742 PL 1.4 (cấp độ 3: a, b, c, đ; xem `CD3-UD-04`, `CD3-PM-06`); 14423 5.5.2.2 a (CẦN XÁC MINH hiệu lực): khóa sau tối đa 05 lần sai; dòng "mở khóa tối thiểu 12 giờ, tối đa 30 ngày" nằm trong nhóm khóa thiết bị di động — **CẦN XÁC MINH** có áp dụng cho phần mềm; 5.5.2.2 b: mở khóa khẩn cấp cho quản trị viên.

| Tham số | Ngưỡng | Mặc định | Ghi chú |
|---|---|---|---|
| `SoLanDangNhapSaiToiDa` | 3–5 | 5 | Đếm lần sai **liên tiếp** (`SoLanDangNhapSai` ↔ `AccessFailedCount`), về 0 khi đăng nhập thành công; TOTP, recovery code sai tính chung (GD3-DINHDANH-05 mục 2). Không giới hạn cửa sổ thời gian, chặt hơn văn bản — **CẦN XÁC MINH** cách hiểu. |
| `ThoiGianTamKhoaPhut` | 15–1 440 | 30 | Không chọn 12 giờ (rủi ro từ chối dịch vụ); nếu 12 giờ áp dụng cho phần mềm thì ngưỡng dưới thành 720 (CH-33). |
| Mở khóa khẩn cấp | — | `MoKhoaTaiKhoan` bởi chủ thể có `DinhDanh.TaiKhoan.MoKhoa` | Gỡ `TamKhoa` và `DaKhoa`; sự kiện `LoaiSuKien.MoKhoaTaiKhoan`. |
| Cảnh báo người sử dụng (QĐ742 PL 1.4 b) | — | Bật | Tạm khóa: email và thông báo trong ứng dụng tới chính người dùng qua ThongBao; mã mẫu theo DT-KHAC-04, chốt ở `GD3-DINHDANH-04` (CH-34). |
| Rate limit đăng nhập theo IP và theo tên đăng nhập | — | Bật | ASVS 6.3.1, 2.4.1; giá trị chốt ở `GD3-DINHDANH-04`, ghi vào mục 5.7. |

### 5.4. Khóa phiên (thời gian chờ)

- **Nguồn:** 11930 7.2.3.2 b (không quy định con số); QĐ742 PL 2.1 (cấp độ 3: a, b); 14423 5.5.2.2 a (CẦN XÁC MINH hiệu lực; "Có thể thực hiện cấu hình như sau"): phiên quản trị phần mềm, máy chủ, thiết bị mạng ≤ 05 phút; phần mềm nghiệp vụ dữ liệu quan trọng ≤ 15 phút; máy tính người dùng ≤ 15 phút; ASVS 7.1.1, 7.3.1, 7.3.2.

| Tham số | Ngưỡng | Mặc định | Ghi chú |
|---|---|---|---|
| `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut` | 1–15 | 15 | Hết hạn: BFF hủy phiên, thu hồi refresh token; giao diện hiện thông báo hết phiên và chuyển tới đăng nhập (QĐ742 PL 2.1 b). |
| Thời gian không hoạt động tối đa của phiên chủ thể giữ `QuanTriHeThong`, `QuanTriAnNinh` hoặc `KiemToanVien` | 1–5 | 5 | TCVN 14423 5.5.2.2 a. **Chưa có mã tham số — CH-35.** Khi chưa kết luận, `GD3-DINHDANH-07` áp 5 phút cố định cho chủ thể có ≥ 1 phân công vai trò `YeuCauMfa = true` còn hiệu lực. |
| Thời gian tồn tại tối đa của phiên | 1–24 giờ | 12 giờ | ASVS 7.3.2; AAL2 NIST SP 800-63B — **CẦN XÁC MINH** với bản NIST hiện hành. Thuật ngữ, mã tham số chờ CH-13 `tien-do.md`. |
| Số phiên đồng thời tối đa của một tài khoản | 1–10 | 3 | ASVS 7.1.2; TCVN 11930 7.2.3.2 đ. Vượt giới hạn: thu hồi phiên cũ nhất. Thuật ngữ chờ CH-13. |
| Access token | Cố định | 5 phút | GD3-DINHDANH-03 mục 4. |

- Không có "ghi nhớ đăng nhập": cookie phiên BFF là cookie phiên (không `Expires`/`Max-Age` dài hơn thời gian tồn tại tối đa của phiên) — TCVN 11930 7.2.3.1 e, `CD3-UD-06`.

### 5.5. Phân quyền quản trị

- **Nguồn:** 11930 7.2.3.2 c, d; QĐ742 PL 2.2, 2.3 (cấp độ 3: ≥ 03 nhóm — (i) thông thường, (ii) quản trị mức sử dụng, (iii) quản trị mức phát triển, vận hành), 2.4 (cấp độ 3); QĐ742 PL 2.5, 2.6, 3.3 (tách cổng quản trị; khóa quản trị ngoài giờ; phân quyền nhật ký theo nhóm quản trị) — **chỉ cấp độ 5**, không bắt buộc; 14423 5.6.2.3, 5.6.2.4 (CẦN XÁC MINH hiệu lực): tách tài khoản quản trị/tác nghiệp/kỹ thuật/dịch vụ; mỗi tài khoản một người; vô hiệu hóa không hoạt động sau 45 ngày; quyền tối thiểu, phân tách nhiệm vụ; MFA cho truy cập từ Internet, từ ngoài tổ chức và tài khoản quyền quản trị hệ thống.

Ánh xạ ba nhóm QĐ742 PL 2.3 b (**CẦN XÁC MINH** với tổ chức đánh giá):

| Nhóm QĐ 742 | Trong base |
|---|---|
| (i) Thông thường | `LoaiChuThe.NguoiDung` không có phân công vai trò `LaVaiTroHeThong = true`. |
| (ii) Quản trị mức sử dụng | Chủ thể có phân công vai trò `QuanTriHeThong`, `QuanTriAnNinh` hoặc `KiemToanVien`. |
| (iii) Quản trị mức phát triển, vận hành | Tài khoản HĐH, container, PostgreSQL, Valkey, kho đối tượng, CI do ĐVTK quản lý **ngoài ứng dụng**; ứng dụng không có tài khoản "nhà phát triển" ở Production. Tài khoản kỹ thuật giữa hệ thống: `TaiKhoanDichVu`. |

Ma trận phân tách vai trò hệ thống (seed cho ba vai trò `LaVaiTroHeThong = true`, `YeuCauMfa = true`; test seed `GD3-PHANQUYEN-01` so khớp; chỉ dùng permission code trong danh sách đóng của `lo-trinh.md`). **C** = có; trống = không.

| Permission code | `QuanTriHeThong` | `QuanTriAnNinh` | `KiemToanVien` |
|---|---|---|---|
| `DinhDanh.TaiKhoan.Xem` | C | C | |
| `DinhDanh.TaiKhoan.XemDayDu`; `ToChuc.HoSoNguoiDung.XemDayDu` (chỉ cấp qua vai trò dự án tạo; mỗi lần dùng ghi `LoaiSuKien.XemDayDuDuLieuCaNhan`) | | | |
| `DinhDanh.TaiKhoan.Tao`, `.CapNhat`, `.Xoa`, `.KhoiPhuc` | C | | |
| `DinhDanh.TaiKhoan.Khoa`, `.MoKhoa`, `.DatLaiMatKhau`, `.DatLaiMfa` | | C | |
| `DinhDanh.ChinhSachMatKhau.Xem`, `.CapNhat`; `DinhDanh.PhienDangNhap.Xem`, `.ThuHoi`; `DinhDanh.ThietBi.Xem` | | C | |
| `DinhDanh.UngDungClient.Xem`, `.Tao`, `.CapNhat`, `.Xoa`, `.KichHoat`, `.HuyKichHoat` | | C | |
| `DinhDanh.TaiKhoanDichVu.Xem`, `.Tao`, `.CapNhat`, `.Xoa` và hai permission code ngừng/cho phép theo CH-14 | C | | |
| `DinhDanh.ApiKey.Xem`, `.Tao`, `.ThuHoi`; `DinhDanh.DangNhapNgoai.Xoa` | | C | |
| `PhanQuyen.QuyenHan.Xem` | C | C | |
| `PhanQuyen.VaiTro.Xem`, `.Tao`, `.CapNhat`, `.Xoa`, `.KhoiPhuc`; `PhanQuyen.VaiTroQuyenHan.Gan`, `.HuyGan`; `PhanQuyen.PhanCongVaiTro.Xem`, `.Tao`, `.CapNhat`, `.Xoa`, `.Xuat` (xuất danh sách rà soát tài khoản và quyền, QD-029) | | C | |
| `PhanQuyen.MucMenu.Xem`, `.CapNhat` | C | | |
| `ToChuc.DonVi.Xem` | C | C | |
| `ToChuc.DonVi.Tao`, `.CapNhat`, `.Xoa`, `.KhoiPhuc`; `ToChuc.HoSoNguoiDung.Xem`, `.CapNhat`; `ToChuc.MucDichXuLy.Xem`, `.Tao`, `.CapNhat`; `ToChuc.DongYXuLyDuLieu.Xem` | C | | |
| `CauHinh.ThamSoHeThong.Xem`, `.CapNhat` (tham số an ninh vẫn bị ngưỡng mục 5 chặn; chuyển sang `QuanTriAnNinh`: CH-36) | C | | |
| `CauHinh.DanhMuc.Xem`; `CauHinh.MucDanhMuc.Xem`, `.Tao`, `.CapNhat`, `.Xoa`, `.KhoiPhuc`, `.Xuat`, `.Nhap`; `ThongBao.MauThongBao.Xem`, `.CapNhat`, `.KichHoat`, `.HuyKichHoat`; `ThongBao.ThongDiep.Xem`, `.GuiLai`; `TacVuNen.TacVu.Xem`, `.ChayNgay`; `TacVuNen.LanChay.Xem` | C | | |
| `NhatKy.NhatKyAnNinh.Xem` | | C | C |
| `NhatKy.NhatKyAnNinh.Xuat`, `.KiemTraToanVen`; `NhatKy.NhatKyKiemToan.Xem`, `.Xuat`, `.KiemTraToanVen` (người bị kiểm toán không xem mặc định) | | | C |
| `TepTin.Tep.TaiXuong` (tải tệp xuất nhật ký do chính mình tạo, GD3-NHATKY-02 mục 3; kiểm tra sở hữu vẫn áp dụng). **CẦN XÁC MINH** ở `GD3-NHATKY-02`: nếu kiểm tra sở hữu đủ thì bỏ dòng | | | C |
| `TepTin.Tep.TaiLen`, `.Xem`, `.Xoa` (quyền nghiệp vụ, cấp qua vai trò dự án) | | | |

- Tách nhiệm vụ (`TachNhiemVu`) mặc định: `KiemToanVien` xung đột với `QuanTriHeThong` và `QuanTriAnNinh` (GD3-PHANQUYEN-01 mục 2). Đề xuất thêm `QuanTriHeThong` ↔ `QuanTriAnNinh` (TCVN 14423 5.14.2.1): chờ duyệt (CH-37).
- Ràng buộc bắt buộc (integration test ca âm): chủ thể không tự tạo/cập nhật phân công vai trò cho chính mình; không tự `Khoa`, `MoKhoa`, `DatLaiMatKhau`, `DatLaiMfa` trên tài khoản của mình; vai trò `LaVaiTroHeThong = true` không xóa, không đổi mã, không tắt `YeuCauMfa`.
- Giới hạn địa chỉ mạng quản trị (TCVN 11930 7.2.3.2 c; QĐ742 PL 2.2; QD-028, **base làm**): tham số hệ thống `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` (`DanhSachDiaChiQuanTri`, khái niệm "địa chỉ mạng quản trị"; kiểu `VanBan`, tối đa 50 dải IPv4/IPv6 CIDR) là danh sách dải được phép truy cập chức năng quản trị. **Rỗng = tắt (không giới hạn)**; production để trống thì cảnh báo (log `Warning` khi Api khởi động và cảnh báo trên màn hình cấu hình); ĐVTK bắt buộc khai báo trước vận hành (mục 9.1). "Chức năng quản trị" = request cần permission code thuộc **nhóm quản trị**: mọi permission code có ít nhất một ô `C` ở bảng trên, trừ dòng ghi "cấp qua vai trò dự án" hoặc quyền nghiệp vụ; danh sách đóng đánh dấu trong mã ở `GD3-PHANQUYEN-03`, test đối chiếu bảng này. Kiểm ở **Api** theo permission nhóm quản trị (IP nguồn đã xử lý proxy tin cậy — ASVS 15.3.4): ngoài danh sách trả `403`, ghi `LoaiSuKien.TuChoiTruyCap`; và ở **BFF** (`GD4-BFF-01`): chặn sớm, log `Warning` có `EventId` cố định. Màn hình cấu hình ở `GD4-FE-09`; cập nhật bị từ chối khi danh sách mới loại địa chỉ của người đang cập nhật.

### 5.6. Sao lưu và khôi phục

- **Nguồn:** 11930 7.2.4.3, 7.1.5.3; TT12 II.1 b xii; QĐ742 PL 6.1 (cấp độ 3; PL 6.2: cấp độ 4–5; PL 6.3: cấp độ 5) — xem `CD3-DL-04`..`-06`, `CD3-PM-23`; 14423 5.11.2 (CẦN XÁC MINH hiệu lực): quy định nêu loại dữ liệu, tần suất, phương pháp; khôi phục thử định kỳ; sao lưu tự động; 3-2-1 hoặc tương đương; mã hóa dữ liệu quan trọng; bản sao lưu định danh, quản lý phiên bản, hạ tầng tách biệt; rà soát 01 lần/năm.

| Hạng mục | Giá trị của base | Bên thực hiện |
|---|---|---|
| Đối tượng | PostgreSQL (toàn bộ schema, `pg_dump` định dạng custom), kho đối tượng (bucket tệp và bucket cách ly), khóa Data Protection, chứng thư ký/mã hóa token OpenIddict, tệp cấu hình triển khai (không gồm secret bản rõ) | Base cung cấp script (`GD5-SAOLUU-01`); ĐVTK chạy |
| Mã hóa bản sao lưu | Bắt buộc; công cụ giấy phép mở chốt ở `GD5-SAOLUU-01` | Base |
| Gán nhãn | Tên tệp `<maduan>-<loai>-<thoi-diem-utc>`, `<loai>` ∈ {`db`, `tep`, `khoa`, `cau-hinh`}, kèm tệp kê khai SHA-256 từng tệp (TCVN 11930 7.2.4.3 b) | Base |
| Tần suất khuyến nghị | CSDL: đầy đủ hằng ngày; kho tệp: đồng bộ hằng ngày; khóa, chứng thư: sau mỗi lần xoay khóa | ĐVTK quyết định (RPO/RTO) |
| Kiểm thử khôi phục | Job CI hằng tuần (`GD5-SAOLUU-01` mục 3); vận hành khuyến nghị ≥ 01 lần/quý | Base (CI); ĐVTK (vận hành) |
| Lưu trữ độc lập | Đích tách biệt môi trường vận hành (máy chủ/kho khác, ngoài mạng ứng dụng) | ĐVTK |
| Giao diện chính sách sao lưu (QĐ742 PL 6.1; QD-029) | Base: script + tài liệu + màn hình **chỉ-xem** trạng thái và cấu hình sao lưu nếu khả thi (`GD5-SAOLUU-01`); không có màn hình sửa chính sách trong ứng dụng | Base (script, tài liệu, màn hình chỉ-xem); ĐVTK (chính sách, lịch, quy trình) |

### 5.7. Giá trị an ninh khác có mặc định cố định

| Hạng mục | Giá trị | Nguồn |
|---|---|---|
| Liên kết đặt lại / đặt mật khẩu lần đầu | Dùng một lần; hạn 30 phút | GD3-DINHDANH-02 mục 8 |
| TOTP | Bước 30 giây, lệch ≤ ±1 bước, mỗi mã dùng một lần | GD3-DINHDANH-05 mục 2; ASVS 6.5.1 |
| Recovery code | 10 mã, dùng một lần, lưu dạng băm | GD3-DINHDANH-05 mục 4; ASVS 6.5.1, 6.5.2 (`CD3-UD-02`) |
| API key | ≥ 256 bit ngẫu nhiên; lưu SHA-256; bắt buộc thời điểm hết hạn | GD3-DINHDANH-08 mục 8 |
| HSTS | `max-age` ≥ 31 536 000 giây, `includeSubDomains` | GD6-HARDENING-01; ASVS 3.4.1 |
| TLS | Chỉ TLS 1.2 và 1.3 | ASVS 12.1.1 (reverse proxy do ĐVTK; Kestrel nội bộ cùng mức) |
| Cookie phiên BFF | `__Host-` prefix, `HttpOnly`, `Secure`, `SameSite=Strict` | ADR-0006; DT-KHAC-11; ASVS 3.3.1–3.3.4 |
| OpenAPI, Scalar, trang lỗi chi tiết | Tắt ở Production | GD6-HARDENING-01; ASVS 13.4.2, 13.4.5 |
| Khoảng thời gian tối đa mỗi truy vấn nhật ký | 93 ngày | GD3-NHATKY-02 mục 1 |
| Challenge passkey | ≤ 5 phút, dùng một lần | `bao-mat.md` BM-XT-14 |
| Authorization code | ≤ 5 phút | `bao-mat.md` BM-PH-05 |
| Xác thực lại cho thao tác nhạy cảm | Trong 5 phút trước | `bao-mat.md` BM-PH-08 |
| Xoay khóa ký/mã hóa token OpenIddict | ≤ 90 ngày | `bao-mat.md` BM-MM-05 |
| Thời hạn khắc phục lỗ hổng chưa có bản vá | `Critical` 7 ngày, `High` 30 ngày, còn lại 90 ngày | `bao-mat.md` BM-CCU-04 |
| Rate limit đăng nhập, quên mật khẩu | Chốt ở `GD3-DINHDANH-02`, `GD3-DINHDANH-04`; gói đó thêm dòng vào bảng này cùng PR | MT3-03 |

### 5.8. Tính năng an ninh có thể tắt và hệ quả

ADR-0001 quyết định 5: bật mặc định; tắt phải đổi cấu hình tường minh.

| Tính năng | Mặc định | Cách tắt | Hệ quả khi tắt |
|---|---|---|---|
| Passkey (flag `DinhDanh.Passkey`) | Bật | Đổi flag | Chỉ còn TOTP làm MFA; không ảnh hưởng tuân thủ. |
| Đăng nhập ngoài LDAP/AD (flag `DinhDanh.DangNhapLdap`) | Tắt | Bật flag, cấu hình kết nối | Khi bật: mật khẩu, tạm khóa của tài khoản LDAP do máy chủ thư mục áp dụng — ĐVTK chứng minh đáp ứng `CD3-UD-03`, `CD3-UD-04`; MFA vẫn do base. |
| Quét malware ClamAV | Bật | Không tắt được bằng cấu hình (ADR-0013) | — |
| Quy tắc loại ký tự mật khẩu | Bật | Cập nhật `ChinhSachMatKhau` | Không đáp ứng TCVN 14423 5.6.2.2 b cho người dùng không MFA; chức năng (TCVN 11930) vẫn còn. |
| Giới hạn địa chỉ mạng quản trị (`PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri`, QD-028) | Rỗng = tắt (không giới hạn); cảnh báo ở production khi để trống | Để rỗng (không có công tắc riêng) | Không đáp ứng `CD3-UD-09` tới khi khai báo danh sách. |
| `YeuCauMfa` trên vai trò do dự án tạo | Tắt | Bật theo vai trò | Hệ thống có người dùng từ Internet: TCVN 14423 5.6.2.4 yêu cầu MFA — `CD3-TC-22`. |

## 6. Ma trận A — TT12 Phụ lục III và TCVN 11930:2017 mục 7

TT12 PL III: mục I yêu cầu quản lý (1.1–1.7), II.1 thiết kế hệ thống, II.2 thiết lập cấu hình (1.1–1.4). Cột nguồn ghi "TT12 <mục>" (= PL III) và "11930 <mục>" (= TCVN 11930:2017). Cột: Mã/nguồn · Yêu cầu · Phạm vi (B/H/Q/K, mục 2.2) · Cách base đáp ứng · ASVS · Bằng chứng dự kiến · TT (mục 2.3).

### 6.1. Yêu cầu quản lý (TT12 mục I; 11930 7.1)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-QL-01` TT12 I 1.1.1; 11930 7.1.1.1 | Chính sách ATTT: mục tiêu; trách nhiệm; phạm vi; chính sách mạng, máy chủ, ứng dụng, dữ liệu, thiết bị đầu cuối, mã độc, điểm yếu, giám sát, người dùng. | Q | **Base:** tài liệu này (mục 5 đưa vào chính sách), `GD7`. **ĐVTK:** ban hành chính sách. | Không có | `GD7` có mục "Nội dung đưa vào chính sách ATTT" trỏ mục 5 | CTK |
| `CD3-QL-02` TT12 I 1.1.2; 11930 7.1.1.2 | Chính sách được thông qua trước khi công bố, công bố trước khi áp dụng. | Q | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-QL-03` TT12 I 1.1.3; 11930 7.1.1.3 | Rà soát, cập nhật chính sách mỗi 02 năm hoặc khi thay đổi. | Q | **Base:** ghi chú phát hành có mục "An ninh". **ĐVTK:** rà soát. | Không có | Ghi chú phát hành mục "An ninh" (kiểm tra ở `GD7`) | CTK |
| `CD3-QL-04` TT12 I 1.2.1; 11930 7.1.2.1 | Đơn vị chuyên trách ATTT; phân định vai trò, trách nhiệm. | Q | **Base:** `QuanTriAnNinh`, `KiemToanVien` tách khỏi `QuanTriHeThong` (mục 5.5). **ĐVTK:** tổ chức. | 8.1.1 | Test seed vai trò (`GD3-PHANQUYEN-01`) | CTK |
| `CD3-QL-05` TT12 I 1.2.2; 11930 7.1.2.2 | Đầu mối phối hợp cơ quan có thẩm quyền và xử lý sự cố. | Q | **Base:** sự kiện `MucDo.NghiemTrong` cảnh báo `QuanTriAnNinh` (GD3-NHATKY-01 mục 5). **ĐVTK:** chỉ định đầu mối. | 16.3.3 | Integration test: `KiemTraToanVenThatBai` tạo thông điệp tới `QuanTriAnNinh` | CTK |
| `CD3-QL-06` TT12 I 1.3.1; 11930 7.1.3.1 | Cán bộ ATTT đủ trình độ; quy trình tuyển dụng. | Q | **ĐVTK.** | Không có | Hồ sơ nhân sự | CTK |
| `CD3-QL-07` TT12 I 1.3.2; 11930 7.1.3.2 | Nội quy ATTT; hằng năm phổ biến và đào tạo kỹ năng cơ bản. | Q | **ĐVTK.** Base: hướng dẫn người dùng (đổi mật khẩu, MFA, thu hồi phiên) ở `GD7`. | Không có | Hướng dẫn người dùng `GD7` | CTK |
| `CD3-QL-08` TT12 I 1.3.3; 11930 7.1.3.3 a, c | Nghỉ/đổi việc: thu hồi thẻ, thiết bị, tài sản; cam kết giữ bí mật. | Q | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-QL-09` TT12 I 1.3.3; 11930 7.1.3.3 b | Vô hiệu hóa mọi quyền sau khi thôi việc. | B; Q | **Base:** `KhoaTaiKhoan` (`DinhDanh.TaiKhoan.Khoa`) chặn đăng nhập, thu hồi mọi phiên và refresh token ngay; `PhanCongVaiTro.HieuLucDen`; `LoaiSuKien.KhoaTaiKhoan`. **ĐVTK:** quy trình khóa, gồm tài khoản hạ tầng. | 7.4.2, 8.2.1 | Integration test `GD3-DINHDANH-01`: sau khóa, refresh token cũ không đổi được access token; request kế ở BFF bị từ chối | CTK |
| `CD3-QL-10` TT12 I 1.4.1; 11930 7.1.4.1 | Tài liệu quy mô, thiết kế, phương án ATTT theo cấp độ, lựa chọn giải pháp; đánh giá lại khi đổi thiết kế. | B; Q | **Base:** `kien-truc-backend.md`, ADR, tài liệu này, ma trận ASVS, NTLV-GP-04, MT3-02. **ĐVTK:** quy mô, kiến trúc vật lý, phương án ATTT toàn hệ thống. | 15.1.3, 13.1.1 | Các tài liệu tồn tại; checklist PR mục 22 (`00-nguyen-tac-lam-viec.md`) | CTK |
| `CD3-QL-11` TT12 I 1.4.2; 11930 7.1.4.2 a | Biên bản, hợp đồng, cam kết với bên thuê khoán phát triển. | Q | **ĐVTK** (khi thuê ngoài). | Không có | Hợp đồng | CTK |
| `CD3-QL-12` 11930 7.1.4.2 b | Nhà phát triển cung cấp mã nguồn. | B | **Base:** mã nguồn trong repo `huydev-vn/base_auth`; package, template kèm mã nguồn (ADR-0017); SBOM CycloneDX mỗi bản phát hành (`GD6-QUET-01` mục 6). | 15.1.2 | Bản phát hành có mã nguồn và SBOM | CTK |
| `CD3-QL-13` 11930 7.1.4.2 c | Kiểm thử trên môi trường thử nghiệm trước khi sử dụng. | B; Q | **Base:** CI chạy unit, integration (Testcontainers), kiến trúc, e2e (`GD5-E2E-*`) trên môi trường cô lập. **ĐVTK:** kiểm thử dự án. | 15.2.1 | Job CI bắt buộc trên `main` | CTK |
| `CD3-QL-14` 11930 7.1.4.2 d | Kiểm tra, đánh giá ATTT trước khi sử dụng. | B; Q | **Base:** ASVS L2, quét công cụ, pentest (`GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`). **ĐVTK:** thuê tổ chức được cấp phép đánh giá hệ thống hoàn chỉnh (NĐ 85/2016 Điều 20 khoản 2 điểm c; QĐ742 mục II.2). | 15.2.1, 15.1.1 | Báo cáo ASVS, quét, pentest `GD6` | CTK |
| `CD3-QL-15` TT12 I 1.4.3; 11930 7.1.4.3 | Kiểm thử trước vận hành; kế hoạch, quy trình thử nghiệm, nghiệm thu; bộ phận chịu trách nhiệm; bộ phận độc lập tư vấn, giám sát; báo cáo nghiệm thu có xác nhận chuyên trách và phê duyệt chủ quản. | Q; B | **Base:** test tự động, báo cáo CI cho hồ sơ nghiệm thu; review đối kháng (`lo-trinh.md` mục 1.3) là bộ phận độc lập trong phát triển base. **ĐVTK:** kế hoạch, bộ phận, bên thứ ba, báo cáo nghiệm thu. | Không có | Báo cáo CI đính kèm bản phát hành | CTK |
| `CD3-QL-16` TT12 I 1.5.1; 11930 7.1.5.1 | Quy trình an toàn mạng: vận hành; cập nhật, sao lưu, khôi phục; truy cập, cấu hình; cứng hóa thiết bị. | Q; H | **ĐVTK.** Base: sơ đồ luồng mạng cần mở (cổng, giao thức) ở `GD7`. | 13.1.1 | `GD7` mục "Luồng mạng" | CTK |
| `CD3-QL-17` TT12 I 1.5.2; 11930 7.1.5.2 | Quy trình an toàn máy chủ, ứng dụng: vận hành; truy cập mạng; truy cập, quản trị; cập nhật, sao lưu, khôi phục; cài đặt, gỡ bỏ; kết nối, gỡ máy chủ; cứng hóa. | Q; H; B | **Base:** phân quyền quản trị (mục 5.5); script sao lưu/khôi phục (`GD5-SAOLUU-01`), hướng dẫn nâng cấp (`GD7`); image/compose an toàn mặc định (không root, chỉ đọc, bỏ capability — `GD6-HARDENING-01`). **ĐVTK:** quy trình máy chủ, HĐH, dịch vụ nền. | 13.4.2, 15.2.3 | Báo cáo Trivy cấu hình compose/Dockerfile (`GD6-QUET-01`) | CTK |
| `CD3-QL-18` TT12 I 1.5.3; 11930 7.1.5.3 | Chính sách, quy trình dự phòng, khôi phục; sao lưu định kỳ hoặc khi đổi cấu hình. | Q; B | **Base:** script, tài liệu sao lưu, khôi phục, kiểm thử khôi phục (mục 5.6). **ĐVTK:** quy trình, lịch, sao lưu HĐH. | Không có | Job CI sao lưu/khôi phục xanh (`GD5-SAOLUU-01` mục 3) | CTK |
| `CD3-QL-19` TT12 I 1.5.4; 11930 7.1.5.4 | Quản lý thiết bị đầu cuối: vận hành; truy cập từ xa; cài đặt, gỡ bỏ. | Q; H | **ĐVTK.** Base: danh sách thiết bị đã đăng nhập (`ThietBi`). | 7.5.2 | Integration test `GD3-DINHDANH-07` | CTK |
| `CD3-QL-20` TT12 I 1.5.5; 11930 7.1.5.5 | Phòng chống mã độc: cài đặt, cập nhật, dò quét; sử dụng phần mềm, truy cập trang thông tin; gửi nhận tập tin; dò quét định kỳ. | Q; H; B | **Base (c):** tệp tải lên qua TepTin được quét ClamAV trước khi cho tải xuống; `TrangThaiQuet.CoMalware` cách ly sang bucket cách ly, `LoaiSuKien.TepCoMalware` mức `NghiemTrong`; `LoiQuet` xử lý như chưa an toàn; mẫu ClamAV tự cập nhật. **ĐVTK:** a, b, d. | 5.4.3 | Integration test `GD3-TEPTIN-*` với EICAR: `CoMalware`, tải xuống bị từ chối | CTK |
| `CD3-QL-21` TT12 I 1.5.6; 11930 7.1.5.6 | Giám sát: vận hành; đối tượng; gửi nhật ký về hệ thống giám sát; truy cập, quản trị hệ thống giám sát; loại thông tin; lưu trữ, bảo vệ; đồng bộ thời gian; cảnh báo sự cố. | H; Q; B | **Base (b, c, đ, g):** log JSON ra stdout và OpenTelemetry (trace, metric, log); health check; danh mục log trong tài liệu triển khai; thời gian lưu UTC (NTP do hạ tầng). **ĐVTK:** SIEM, lưu trữ, cảnh báo, đồng bộ thời gian. | 16.1.1, 16.2.2, 16.2.4, 16.4.3 | Test log: JSON có `correlation_id`, UTC; danh mục log `GD7` | CTK |
| `CD3-QL-22` TT12 I 1.5.7; 11930 7.1.5.7 | Quản lý điểm yếu: thành phần; nguồn thông tin, phân nhóm, mức độ; phối hợp chuyên gia, nhà cung cấp; xử lý trước khi sử dụng; kiểm tra định kỳ. | B; Q; H | **Base (thành phần phần mềm base):** SBOM; NuGetAudit, `npm audit`, OSV-Scanner, Trivy trong CI; thời hạn khắc phục lỗ hổng theo mức độ (ASVS 15.1.1); ghi chú phát hành nêu lỗ hổng đã vá. **ĐVTK:** HĐH, thiết bị, dịch vụ nền; cập nhật base khi có bản vá. | 15.1.1, 15.1.2, 15.2.1 | CI quét phụ thuộc chặn khi còn lỗ hổng mọi mức từ `low` (NTLV-CAM-03) | CTK |
| `CD3-QL-23` TT12 I 1.5.8; 11930 7.1.5.8 | Quản lý sự cố: phân nhóm; tiếp nhận, phân loại, xử lý ban đầu; kế hoạch ứng phó; giám sát, cảnh báo; ứng cứu thông thường, nghiêm trọng; phối hợp; diễn tập định kỳ. | Q; B | **Base (d):** `LoaiSuKien`, `MucDo`; cảnh báo `NghiemTrong`; `CorrelationId` xuyên log, nhật ký, outbox; hướng dẫn xử lý cảnh báo ở `GD7`. **ĐVTK:** toàn bộ quy trình, diễn tập. | 16.3.3, 16.2.1 | `GD7` mục "Xử lý cảnh báo an ninh" | CTK |
| `CD3-QL-24` TT12 I 1.5.9; 11930 7.1.5.9 | An toàn người dùng đầu cuối. | Q | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-QL-25` TT12 I 1.6; TT12 Điều 9 khoản 3 điểm e | Phương án quản lý rủi ro ATTT. | Q | **Base:** mục 11, điểm "Lệch có chủ đích" ASVS là đầu vào rủi ro phần ứng dụng. **ĐVTK:** phương án toàn hệ thống. | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-QL-26` TT12 I 1.7; TT12 Điều 9 khoản 3 điểm g | Phương án kết thúc vận hành, thanh lý, hủy bỏ. | Q; B | **Base:** `XuatNhatKyKiemToan`, `XuatNhatKyAnNinh`, script sao lưu toàn bộ; `GD7` mục "Kết thúc vận hành": sao lưu cuối, xuất nhật ký, thu hồi khóa ký token, xóa volume. **ĐVTK:** phương án, biên bản, xóa an toàn. | 14.2.4 | Tài liệu `GD7` | CTK |

### 6.2. Yêu cầu thiết kế hệ thống (TT12 II.1; 11930 7.2.1.1)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-TK-01` TT12 II.1 a; 11930 7.2.1.1 a | Vùng mạng tối thiểu: nội bộ; biên; DMZ; máy chủ nội bộ; không dây (nếu có); máy chủ CSDL; quản trị. | H | **Base:** compose production tách mạng Docker: biên (reverse proxy ↔ Bff), ứng dụng (Bff ↔ Api), dữ liệu (Api ↔ PostgreSQL, Valkey, kho đối tượng, ClamAV); PostgreSQL không gắn mạng biên; tài liệu ánh xạ vào DMZ, máy chủ nội bộ, CSDL. **ĐVTK:** vùng mạng. | 13.1.1 | Test compose: PostgreSQL chỉ thuộc mạng dữ liệu | CTK |
| `CD3-TK-02` TT12 II.1 b i | Truy cập, quản trị từ xa bằng VPN hoặc tương đương (sản phẩm VPN với hệ thống bí mật nhà nước hoặc NĐ 85/2016 Điều 9 khoản 2 điểm c). | H; B | **Base:** giới hạn địa chỉ mạng quản trị (`CD3-UD-09`). **ĐVTK:** VPN. | 15.3.4 | Như `CD3-UD-09` | CTK |
| `CD3-TK-03` TT12 II.1 b ii | Kiểm soát truy cập giữa vùng mạng, chống xâm nhập: tường lửa tích hợp IPS hoặc tương đương. | H | **ĐVTK.** Base: danh sách luồng mạng cần mở (`CD3-QL-16`). | 13.1.1 | `GD7` | CTK |
| `CD3-TK-04` TT12 II.1 b iii | Cân bằng tải, dự phòng nóng thiết bị mạng chính (chuyển mạch, tường lửa trung tâm, WAF, lưu trữ tập trung, tường lửa CSDL nếu có). | H | **Base:** Api, Bff không giữ phiên trong bộ nhớ (phiên BFF ở Valkey; Quartz cluster — ADR-0011) nên chạy nhiều bản sau cân bằng tải. **ĐVTK:** thiết bị, dự phòng. | 15.2.2 | e2e hai bản Api/Bff sau proxy (khi `GD5` có môi trường) | CTK |
| `CD3-TK-05` TT12 II.1 b iv | An toàn máy chủ CSDL; tường lửa CSDL với CSDL tập trung theo NĐ 85/2016 Điều 9 khoản 3. | H; B | **Base:** role DB runtime không DDL, không `UPDATE`/`DELETE` bảng nhật ký (KTB-DL-06, `GD6-HARDENING-01`); PostgreSQL bắt buộc TLS ở Production (`CD3-UD-05`). **ĐVTK:** tường lửa CSDL nếu thuộc diện, cứng hóa. | 13.2.2, 13.3.2, 12.3.1 | Integration test: role ứng dụng bị từ chối `CREATE TABLE`, `UPDATE` trên `nhat_ky.nhat_ky_kiem_toan` | CTK |
| `CD3-TK-06` TT12 II.1 b v | Chặn lọc mã độc trên mạng bằng tường lửa chống mã độc hoặc tương đương. | H; B | **Base:** ClamAV tệp tải lên (`CD3-QL-20`) là lớp bổ sung, không thay giải pháp mạng. **ĐVTK:** giải pháp mạng. | 5.4.3 | Như `CD3-QL-20` | CTK |
| `CD3-TK-07` TT12 II.1 b vi | Chống DoS; sản phẩm chống DDoS với trung tâm dữ liệu, đám mây, định danh/xác thực điện tử, chữ ký số, chia sẻ dữ liệu theo NĐ 85/2016 Điều 9 khoản 3. | H; B | **Base:** rate limiting ASP.NET Core theo chính sách (đăng nhập, quên mật khẩu, API chung); giới hạn request/header/thời gian ở Kestrel (`GD6-HARDENING-01`); giới hạn kích thước tệp, giải nén (ASVS 5.2.1, 5.2.3). **ĐVTK:** chống DDoS lớp mạng. | 2.4.1, 15.2.2, 5.2.1 | Integration test: vượt rate limit trả 429 | CTK |
| `CD3-TK-08` TT12 II.1 b vii | WAF cho ứng dụng web (hệ thống theo NĐ 85/2016 Điều 9 khoản 2). | H; B | **Base:** chạy sau WAF, reverse proxy; chỉ tin `X-Forwarded-*` từ danh sách proxy tin cậy cấu hình được (ASVS 15.3.4, 4.1.3); tài liệu nêu endpoint thân request đặc biệt (tải tệp). **ĐVTK:** WAF. | 15.3.4, 4.1.3 | Integration test: `X-Forwarded-For` từ nguồn không tin cậy bị bỏ qua khi ghi `DiaChiIp` | CTK |
| `CD3-TK-09` TT12 II.1 b viii | An toàn hệ thống thư điện tử. | H | **Base:** chỉ gửi qua SMTP (ThongBao), hỗ trợ TLS. **ĐVTK:** máy chủ thư, SPF/DKIM/DMARC, sản phẩm bảo vệ thư. | 12.3.1 | Cấu hình SMTP Production bắt buộc TLS | CTK |
| `CD3-TK-10` TT12 II.1 b ix | NAC với mạng nội bộ, trung tâm giám sát điều hành ATTT. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TK-11` TT12 II.1 b x, xi | Giám sát HTTT tập trung; giám sát an toàn tập trung bằng SIEM hoặc tương đương. | H; B | **Base:** như `CD3-QL-21`; sự kiện an ninh ghi `nhat_ky.nhat_ky_an_ninh` đồng thời ra log ứng dụng cho SIEM. **ĐVTK:** SIEM. | 16.4.3, 16.2.4 | Test: `DangNhapThatBai` có cả trong DB và log JSON, cùng `correlation_id` | CTK |
| `CD3-TK-12` TT12 II.1 b xii | Sao lưu tập trung bằng hệ thống, sản phẩm lưu trữ tập trung. | H; B | **Base:** script xuất tệp chuẩn (mục 5.6). **ĐVTK:** hệ thống lưu trữ, phần mềm sao lưu tập trung. | Không có | Như `CD3-QL-18` | CTK |
| `CD3-TK-13` TT12 II.1 b xiii | Chống mã độc máy chủ/máy người dùng bằng sản phẩm và/hoặc EDR quản lý tập trung. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TK-14` TT12 II.1 b xiv | DLP (sản phẩm DLP với hệ thống bí mật nhà nước hoặc NĐ 85/2016 Điều 9 khoản 2 điểm c). | H; B | **Base:** che dữ liệu cá nhân mặc định (`Masking`); `XemDayDu` riêng có nhật ký; xuất cần quyền `Xuat` và sinh nhật ký; không gửi dữ liệu nhạy cảm cho bên thứ ba (ASVS 14.2.3). **ĐVTK:** sản phẩm DLP nếu thuộc diện. | 14.2.3, 8.2.3 | Integration test: không `XemDayDu` thì email, số điện thoại trả dạng che | CTK |
| `CD3-TK-15` TT12 II.1 b xv | Dự phòng kết nối Internet cho máy chủ dịch vụ. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TK-16` TT12 II.1 b xvi | An toàn mạng không dây (nếu có). | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TK-17` TT12 Điều 9 khoản 9 | Thuê trung tâm dữ liệu/đám mây: tách độc lập logic với hệ thống khác, có quản lý truy cập giữa các hệ thống; vùng mạng, phân vùng lưu trữ tách logic. | H; B | **Base:** single-tenant — mỗi dự án/ĐVTK một bản cài riêng (ADR-0018), DB, bucket, Valkey riêng; không có chế độ nhiều khách thuê dùng chung. **ĐVTK:** tách logic ở hạ tầng thuê. | 8.4.1 (không áp dụng vì single-tenant) | `GD7`; compose dùng volume, mạng riêng theo `<maduan>` | CTK |

### 6.3. An toàn mạng (TT12 II.2 1.1; 11930 7.2.1.2–7.2.1.7)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-MG-01` TT12 II.2 1.1.1; 11930 7.2.1.2 a | Chỉ kết nối mạng an toàn khi truy cập thông tin nội bộ hoặc quản trị từ ngoài, Internet. | H; B | **Base:** chỉ HTTPS (chuyển hướng HTTP→HTTPS chỉ cho endpoint giao diện — ASVS 4.1.2), HSTS (mục 5.7). **ĐVTK:** TLS biên, VPN quản trị. | 12.2.1, 3.4.1, 4.1.2 | Test header HSTS trên compose production (`GD6-HARDENING-01`) | CTK |
| `CD3-MG-02` 11930 7.2.1.2 b | Kiểm soát truy cập từ ngoài theo từng dịch vụ; chặn dịch vụ không cung cấp hoặc không cho phép. | H; B | **Base:** chỉ Bff (và Api cho tài khoản dịch vụ nếu dự án mở) công bố ra ngoài; PostgreSQL, Valkey, kho đối tượng, ClamAV không công bố cổng ra máy chủ trong compose production; health chi tiết, metrics không ra biên (ASVS 13.4.5). **ĐVTK:** tường lửa. | 13.4.5, 15.2.3 | Test compose production: chỉ reverse proxy có `ports` | CTK |
| `CD3-MG-03` 11930 7.2.1.2 c | Giới hạn thời gian chờ đóng phiên kết nối khi không nhận yêu cầu. | H; B | **Base:** timeout kết nối, request của Kestrel (`GD6-HARDENING-01`); timeout phiên (`CD3-UD-08`). **ĐVTK:** timeout ở thiết bị mạng, reverse proxy. | 7.3.1 | Như `CD3-UD-08` | CTK |
| `CD3-MG-04` 11930 7.2.1.2 d | Phân quyền, cấp quyền truy cập từ ngoài theo người dùng hoặc nhóm. | B; H | **Base:** mọi truy cập qua xác thực và phân quyền (`CD3-UD-01`, `CD3-UD-10`). **ĐVTK:** phân quyền VPN, truy cập mạng. | 8.2.1 | Như `CD3-UD-10` | CTK |
| `CD3-MG-05` 11930 7.2.1.2 đ | Giới hạn kết nối đồng thời từ một nguồn và tổng theo năng lực. | H; B | **Base:** như `CD3-UD-11`. **ĐVTK:** reverse proxy/tường lửa. | 2.4.1, 15.2.2 | Như `CD3-UD-11` | CTK |
| `CD3-MG-06` TT12 II.2 1.1.2; 11930 7.2.1.3 | Chỉ cho phép truy cập dịch vụ bên ngoài theo nghiệp vụ, chặn dịch vụ khác; giới hạn theo thời gian (nếu có chính sách); kiểm soát truy cập vào dịch vụ, máy chủ nội bộ. | H; B | **Base (a):** tài liệu liệt kê mọi kết nối ra ngoài (SMTP, SMS, LDAP nếu bật) để lập danh sách cho phép; không gọi URL do người dùng nhập (chống SSRF). **ĐVTK:** egress, b, c. | 13.1.1, 13.2.4, 13.2.5, 1.3.6 | `GD7` "Luồng mạng" | CTK |
| `CD3-MG-07` TT12 II.2 1.1.3; 11930 7.2.1.4 | Nhật ký thiết bị mạng (thời gian, IP, cổng, hành động, thiết bị đầu cuối, cảnh báo, hiệu năng); máy chủ thời gian; lưu tập trung; lưu ≥ 03 tháng. | H | **ĐVTK.** Base ghi `DiaChiIp` (sau proxy tin cậy) trong nhật ký an ninh để đối chiếu. | 16.2.2, 15.3.4 | Hồ sơ ĐVTK | CTK |
| `CD3-MG-08` TT12 II.2 1.1.4; 11930 7.2.1.5 | Phòng chống xâm nhập các vùng mạng; cập nhật CSDL dấu hiệu tấn công; năng lực đáp ứng quy mô. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-MG-09` TT12 II.2 1.1.5; 11930 7.2.1.6 | Phòng chống mã độc trên mạng; cập nhật dữ liệu; năng lực đáp ứng quy mô. | H | **ĐVTK.** Lớp bổ sung ở ứng dụng: `CD3-QL-20`. | 5.4.3 | Hồ sơ ĐVTK | CTK |
| `CD3-MG-10` TT12 II.2 1.1.6; 11930 7.2.1.7 | Bảo vệ thiết bị hệ thống: xác thực quản trị; chỉ kết nối an toàn khi quản trị từ xa; hạn chế địa chỉ quản trị; hạn chế đăng nhập sai; phân quyền; xử lý điểm yếu; xóa cấu hình, dữ liệu khi đổi mục đích, gỡ bỏ. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |

### 6.4. An toàn máy chủ (TT12 II.2 1.2; 11930 7.2.2)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-MC-01` TT12 II.2 1.2.1; 11930 7.2.2.1 | Xác thực trên máy chủ: chính sách; đổi/vô hiệu hóa tài khoản mặc định; an toàn mật khẩu; hạn chế đăng nhập sai; vô hiệu hóa tài khoản sai quá số lần. | H; B | **Base:** image không tài khoản tương tác, không SSH, không root; tài khoản PostgreSQL/Valkey/kho đối tượng trong compose không giá trị mặc định — compose production không khởi động nếu thiếu secret (ASVS 13.2.3). **ĐVTK:** xác thực HĐH máy chủ. | 13.2.3, 6.3.2 | Test compose production: thiếu biến secret thì dừng với lỗi; báo cáo Trivy | CTK |
| `CD3-MC-02` TT12 II.2 1.2.2; 11930 7.2.2.2 | Kiểm soát truy cập máy chủ: kết nối an toàn khi quản trị từ xa; timeout; đổi cổng quản trị mặc định; giới hạn địa chỉ. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-MC-03` TT12 II.2 1.2.3; 11930 7.2.2.3 | Nhật ký máy chủ (kết nối mạng, đăng nhập, lỗi, đổi cấu hình, truy cập dữ liệu/dịch vụ quan trọng); đồng bộ thời gian; đủ dung lượng; lưu tập trung; lưu ≥ 03 tháng. | H; B | **Base:** log container ra stdout (không ghi tệp trong container chỉ đọc); tài liệu nêu giới hạn kích thước log Docker. **ĐVTK:** nhật ký HĐH, thu thập tập trung, lưu ≥ 03 tháng. | 16.2.2, 16.4.3 | `GD7` | CTK |
| `CD3-MC-04` TT12 II.2 1.2.4; 11930 7.2.2.4 | Chống xâm nhập máy chủ: loại tài khoản không dùng; tường lửa HĐH; tắt giao thức, dịch vụ không dùng; cập nhật bản vá; xử lý điểm yếu. | H; B | **Base (c, d cho image):** ảnh nền tối thiểu; mỗi bản phát hành dựng lại image với bản vá nền mới nhất và quét Trivy. **ĐVTK:** máy chủ vật lý/ảo. | 15.2.3, 15.2.1 | Báo cáo Trivy image mỗi bản phát hành | CTK |
| `CD3-MC-05` TT12 II.2 1.2.5; 11930 7.2.2.5 | Phần mềm chống mã độc tự cập nhật; dò quét trước khi cài; quản lý tập trung. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-MC-06` TT12 II.2 1.2.6; 11930 7.2.2.6 | Máy chủ chuyển giao: xóa sạch dữ liệu; sao lưu trước; dữ liệu không khôi phục được. | H | **ĐVTK.** Base: danh sách volume chứa dữ liệu. | Không có | `GD7` | CTK |

### 6.5. An toàn ứng dụng (TT12 II.2 1.3; 11930 7.2.3)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-UD-01` TT12 II.2 1.3.1; 11930 7.2.3.1 a | Xác thực người dùng khi truy cập, quản trị, cấu hình ứng dụng. | B | OpenIddict (authorization code + PKCE `S256`, BFF là confidential client); token chỉ ở máy chủ, trình duyệt chỉ giữ cookie phiên BFF (ADR-0005, ADR-0006). Mọi endpoint `/api/` yêu cầu xác thực, trừ danh sách công khai khai báo tập trung trong một lớp hằng (KTB-HOST-03). Tài khoản dịch vụ: client credentials hoặc API key chỉ tại Api. Không có đường xác thực ngoài danh sách tài liệu hóa. | 6.3.4, 6.1.3, 8.3.1, 7.2.1, 10.4.1, 10.4.6 | Test kiến trúc: mọi endpoint có metadata phân quyền hoặc thuộc danh sách công khai; integration test: không cookie/token trả 401 | CTK |
| `CD3-UD-02` 11930 7.2.3.1 b; QĐ742 PL 1.2 | Lưu thông tin xác thực có mã hóa (hash từ SHA-256, SHA-512, SHA-3 và tương đương). | B | Mật khẩu: PBKDF2-HMAC-SHA512 (ADR-0012), `tai_khoan.password_hash`, `lich_su_mat_khau.mat_khau_hash`. API key, client secret: chỉ SHA-256 (`api_key.hash`). Khóa TOTP: Data Protection trong token store Identity. Recovery code lưu SHA-256 trong bảng riêng, không dùng cách lưu mặc định của Identity (`bao-mat.md` BM-XT-13; `GD3-DINHDANH-05`). Khóa Data Protection, chứng thư ký token ngoài mã nguồn, nạp từ cấu hình triển khai. Không ghi bí mật vào log. | 11.4.2, 6.5.2, 13.3.1, 16.2.5 | Integration test: đọc DB không thấy mật khẩu, API key, khóa TOTP, recovery code ở dạng bản rõ (GD3-DINHDANH-05 nghiệm thu) | CTK |
| `CD3-UD-03` 11930 7.2.3.1 c; QĐ742 PL 1.3 | An toàn mật khẩu: đổi mật khẩu mặc định; số ký tự, loại ký tự; thời gian yêu cầu đổi; thời gian hợp lệ (QĐ 742: khóa và yêu cầu mật khẩu mới khi hết hạn; mở khóa khi đổi thành công). | B | `ChinhSachMatKhau` với giá trị, ngưỡng mục 5.2; `CapNhatChinhSachMatKhau` cho `QuanTriAnNinh` (`DinhDanh.ChinhSachMatKhau.CapNhat`), `LoaiSuKien.ThayDoiChinhSachMatKhau`. Không mật khẩu mặc định; `YeuCauDoiMatKhau` buộc đổi ở lần đăng nhập kế; mật khẩu quá `ChuKyDoiMatKhauNgay` bị chặn ở bước đổi trước khi cấp phiên, đổi xong đăng nhập bình thường. Lịch sử chặn dùng lại theo `SoMatKhauCuKhongDuocDungLai`. Kiểm tra danh sách mật khẩu bị lộ, cấm chứa tên đăng nhập. | 6.2.1, 6.2.2, 6.2.3, 6.2.4, 6.2.9, 6.2.12, 6.4.1; lệch có chủ đích 6.2.5, 6.2.10 | Integration test `GD3-DINHDANH-02`: ngắn hơn `DoDaiToiThieu` bị từ chối; dùng lại mật khẩu trong lịch sử bị từ chối; `FakeTimeProvider` vượt `ChuKyDoiMatKhauNgay` thì không cấp phiên tới khi đổi; cập nhật ngoài ngưỡng mục 5.2 bị từ chối; test seed = bảng mục 5.2 | CTK |
| `CD3-UD-04` 11930 7.2.3.1 d; QĐ742 PL 1.4 | Hạn chế đăng nhập sai trong khoảng thời gian với tài khoản nhất định. | B | Tạm khóa sau `SoLanDangNhapSaiToiDa` lần sai liên tiếp trong `ThoiGianTamKhoaPhut` phút (mục 5.3); `LoaiSuKien.TamKhoaTaiKhoan` mức `CanhBao`; thông báo người dùng; rate limit theo IP và tên đăng nhập; lỗi chung, so sánh thời gian hằng, không lộ tài khoản tồn tại. | 6.3.1, 6.1.1, 2.4.1, 6.6.3 | Integration test `GD3-DINHDANH-04`: sai `SoLanDangNhapSaiToiDa` lần thì lần đúng kế vẫn bị từ chối tới hết tạm khóa; có sự kiện an ninh; có thông điệp tới người dùng | CTK |
| `CD3-UD-05` 11930 7.2.3.1 đ; QĐ742 PL 1.5 | Mã hóa thông tin xác thực trước khi gửi qua mạng. | B; H | **Base:** thông tin xác thực chỉ trong thân request HTTPS (không trong URL — ASVS 14.2.1); cookie `Secure`; Production dùng TLS nội bộ: Bff↔Api, Api↔PostgreSQL (`sslmode=verify-full`), Api↔Valkey, Api↔kho đối tượng, Api↔SMTP, Api↔LDAP (LDAPS) khi bật. Không băm mật khẩu ở trình duyệt. "Mã hóa trước khi gửi" hiểu là TLS — **CẦN XÁC MINH** với tổ chức đánh giá. **ĐVTK:** chứng thư TLS biên, nội bộ. | 12.2.1, 12.3.1, 12.3.2, 12.3.3, 12.3.4, 14.2.1, 3.3.1 | Test cấu hình Production: chuỗi kết nối PostgreSQL có `sslmode=verify-full`; ZAP baseline không thấy trang đăng nhập qua HTTP | CTK |
| `CD3-UD-06` 11930 7.2.3.1 e | Ngăn đăng nhập tự động với ứng dụng xử lý dữ liệu quan trọng. | B | Đáp ứng cả hai cách hiểu (**CẦN XÁC MINH** cách hiểu chính thức): (1) không "ghi nhớ đăng nhập": cookie phiên BFF là cookie phiên, hết hạn theo mục 5.4, đăng nhập lại qua xác thực đầy đủ; (2) chống công cụ dò: rate limit, tạm khóa (`CD3-UD-04`). | 6.3.1, 2.4.1, 7.3.2 | Integration test BFF: cookie phiên không `Expires`/`Max-Age`; sau thời gian tồn tại tối đa phải đăng nhập lại | CTK |
| `CD3-UD-07` TT12 II.2 1.3.2; 11930 7.2.3.2 a | Chỉ kết nối mạng an toàn khi truy cập, quản trị ứng dụng từ xa. | B; H | **Base:** như `CD3-MG-01`, `CD3-UD-05`. **ĐVTK:** VPN quản trị (`CD3-TK-02`). | 12.2.1, 3.4.1 | Như `CD3-MG-01` | CTK |
| `CD3-UD-08` 11930 7.2.3.2 b; QĐ742 PL 2.1 | Giới hạn thời gian chờ đóng phiên; thông báo, đóng phiên hết hạn, yêu cầu đăng nhập lại. | B | `DinhDanh.PhienDangNhap.ThoiGianKhongHoatDongToiDaPhut` (mục 5.4) đặt qua giao diện tham số hệ thống; BFF hủy phiên, thu hồi refresh token khi quá hạn; phiên quản trị 5 phút (mục 5.4, CH-35); giao diện hiện thông báo và chuyển tới đăng nhập; thời gian tồn tại tối đa, giới hạn phiên đồng thời (CH-13 `tien-do.md`). | 7.1.1, 7.3.1, 7.3.2, 7.4.1 | Integration test BFF với `FakeTimeProvider`: không request quá ngưỡng thì request kế trả 401, refresh token bị thu hồi; e2e: giao diện hiện thông báo hết phiên | CTK |
| `CD3-UD-09` 11930 7.2.3.2 c; QĐ742 PL 2.2 | Giới hạn địa chỉ mạng quản trị được phép truy cập, quản trị từ xa; giao diện quản lý và thực thi. | B; H | **Base (QD-028):** tham số `PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri` (mục 5.5): danh sách dải IP/CIDR được phép truy cập chức năng quản trị, mặc định rỗng = tắt, cảnh báo ở production khi để trống; kiểm ở Api theo permission nhóm quản trị (IP nguồn đã xử lý proxy tin cậy; bị chặn trả 403, ghi `LoaiSuKien.TuChoiTruyCap`) và ở BFF; quản lý qua màn hình tham số (`GD4-FE-09`); gói `GD3-PHANQUYEN-03`, `GD4-BFF-01`. **ĐVTK:** khai báo danh sách trước vận hành (dải VPN hoặc vùng quản trị); có thể thêm giới hạn ở reverse proxy. | 15.3.4, 8.3.1, 16.3.2 | Integration test: thao tác quản trị từ IP ngoài danh sách trả 403 và có sự kiện an ninh; danh sách rỗng không chặn | CTK |
| `CD3-UD-10` 11930 7.2.3.2 d; QĐ742 PL 2.3, 2.4 | Phân quyền truy cập, quản trị, sử dụng tài nguyên theo người dùng/nhóm (QĐ 742: ≥ 03 nhóm; quyền tối thiểu cho tài khoản quản trị; có giao diện quản lý). | B | RBAC: `VaiTro` gồm tập `QuyenHan` khai báo trong mã (`<Module>.<KhaiNiem>.<HanhDong>`) đồng bộ vào DB; `PhanCongVaiTro` gán kèm `PhamViDuLieu` (`CaNhan`, `DonVi`, `DonViVaCapDuoi`, `ToanHeThong`), `DonViApDungId`, khoảng hiệu lực; kiểm tra quyền tại Api cho mọi endpoint; lọc dữ liệu theo phạm vi; che dữ liệu cá nhân trừ `XemDayDu`. Ba vai trò quản trị tách biệt, quyền tối thiểu theo mục 5.5; tách nhiệm vụ chặn tổ hợp xung đột. Giao diện vai trò, phân công ở frontend (`GD4`). Ánh xạ 03 nhóm: mục 5.5. | 8.1.1, 8.1.2, 8.2.1, 8.2.2, 8.2.3, 8.3.1 | Integration test ca âm (NTLV-BC-05): thiếu permission code → 403; đổi Id sang bản ghi ngoài phạm vi → 404/403 theo quy tắc API; test seed ba vai trò = mục 5.5; test tách nhiệm vụ trả `PhanQuyen.PhanCongVaiTro.ViPhamTachNhiemVu` | CTK |
| `CD3-UD-11` 11930 7.2.3.2 đ | Giới hạn kết nối đồng thời (khởi tạo và đã thiết lập) với ứng dụng, dịch vụ. | B; H | **Base:** giới hạn kết nối, request đồng thời của Kestrel (giá trị theo năng lực do ĐVTK đặt, mặc định ghi trong tài liệu triển khai); rate limiting theo IP và chủ thể; giới hạn phiên đồng thời mỗi tài khoản (mục 5.4). **ĐVTK:** giới hạn theo IP ở reverse proxy/tường lửa. | 2.4.1, 15.2.2, 7.1.2 | Integration test: vượt giới hạn phiên đồng thời thì phiên cũ nhất bị thu hồi; vượt rate limit trả 429 | CTK |
| `CD3-UD-12` TT12 II.2 1.3.3; 11930 7.2.3.3 a; QĐ742 PL 3.1 | Ghi nhật ký: truy cập ứng dụng; đăng nhập khi quản trị; lỗi phát sinh; đổi cấu hình (QĐ 742 cấp độ 3: ≥ 05 nhóm — truy cập phần mềm, đăng nhập khi quản trị, lỗi phát sinh, quản lý tài khoản, đổi cấu hình). | B; H | **Base** ánh xạ 05 nhóm: (1) truy cập: log request có cấu trúc (UTC, `correlation_id`, chủ thể, `DiaChiIp`, phương thức, đường dẫn đã lược tham số nhạy cảm, mã trạng thái, thời lượng) ra log ứng dụng; (2) đăng nhập khi quản trị: `nhat_ky.nhat_ky_an_ninh` với `LoaiSuKien.DangNhapThanhCong`/`DangNhapThatBai`/`DangXuat` cho mọi người dùng; (3) lỗi: log mức Error kèm `correlation_id`, không dữ liệu nhạy cảm; (4) quản lý tài khoản: `nhat_ky.nhat_ky_kiem_toan` và `KhoaTaiKhoan`, `MoKhoaTaiKhoan`, `DatLaiMatKhau`, `DatLaiMfa`, `ThayDoiVaiTro`, `ThayDoiPhanCongVaiTro`, `TaoApiKey`, `ThuHoiApiKey`; (5) đổi cấu hình: `nhat_ky_kiem_toan` và `ThayDoiThamSoHeThong`, `ThayDoiChinhSachMatKhau`. Nhóm (1), (3) không lưu DB ứng dụng mà gửi hệ thống nhật ký tập trung: ĐVTK lưu và đặt thời gian lưu ≥ 92 ngày ở hệ thống đó theo hướng dẫn của base (`GD7-TAILIEU-01`; QD-029, CH-38). **ĐVTK:** hệ thống nhật ký tập trung. | 16.1.1, 16.2.1, 16.3.1, 16.3.2, 16.3.3, 16.3.4, 16.4.1 | Danh mục log `GD7` (ASVS 16.1.1); integration test: mỗi thao tác nhóm (2), (4), (5) sinh đúng bản ghi; test log request đủ trường | CTK |
| `CD3-UD-13` 11930 7.2.3.3 b; QĐ742 PL 3.2 a, c | Quản lý, lưu nhật ký trên hệ thống tập trung; giao diện chính sách nhật ký; mỗi bản ghi ≥ 05 thông tin: thời điểm, phân nhóm, mô tả, đối tượng thực hiện/sinh lỗi, mức độ quan trọng. | B; H | **Base:** NhatKy tập trung nhật ký kiểm toán và an ninh của mọi module (qua outbox — KTB-GT-02, KTB-GT-08), giao diện tra cứu, xuất, kiểm tra toàn vẹn cho `KiemToanVien`; đồng thời ghi ra log ứng dụng. Ánh xạ 05 thông tin: thời điểm = mốc UTC; phân nhóm = bảng và `LoaiSuKien`/`HanhDong`; mô tả = `HanhDong`, `LoaiDoiTuong`, `DoiTuong`, `GiaTriCu`, `GiaTriMoi`, `KetQua`; đối tượng = `chu_the_id` + `loai_chu_the`; mức độ = `MucDo` (an ninh: cột `muc_do`; kiểm toán: **suy ra** từ `ket_qua` khi hiển thị/xuất — `ThanhCong` → `BinhThuong`, `ThatBai` → `CanhBao` — không thêm cột để giữ nguyên chuỗi băm; QD-029, CH-39; gói `GD3-NHATKY-02`). **ĐVTK:** hệ thống nhật ký tập trung. | 16.2.1, 16.4.3, 16.2.4 | Integration test: bản ghi đủ 05 thông tin; xuất CSV đủ cột | CTK |
| `CD3-UD-14` 11930 7.2.3.3 c; QĐ742 PL 3.2 b | Lưu nhật ký ≥ 03 tháng; quản trị viên cấu hình thời gian lưu qua giao diện. | B; H | **Base:** `NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `NhatKy.NhatKyAnNinh.SoNgayGiuLai` (≥ 92, mặc định 365 — mục 5.1) qua giao diện tham số hệ thống; không xóa nhật ký; chống sửa bằng quyền chỉ-thêm, trigger, `SoThuTu` liên tục, `BanGhiTruocHash` (ADR-0020); kiểm tra toàn vẹn hằng ngày (`NhatKy.KiemTraToanVenNhatKy`). **ĐVTK:** lưu log tập trung ≥ 92 ngày; giám sát dung lượng. | 16.4.2, 16.4.3 | Test: cập nhật tham số thành 91 bị từ chối; integration test chống sửa `GD3-NHATKY-01`, `GD3-NHATKY-02` | CTK |
| `CD3-UD-15` TT12 II.2 1.3.4; 11930 7.2.3.4 a | Mã hóa dữ liệu không công khai trước khi truyền qua mạng; thông tin mật dùng mã hóa theo quy định bí mật nhà nước. | B; H | **Base:** mọi kết nối mang dữ liệu không công khai dùng TLS 1.2/1.3 (`CD3-UD-05`); SignalR qua WSS. Base **không** hỗ trợ bí mật nhà nước (không có mật mã cơ yếu) — dự án xử lý thông tin mật không dùng base nguyên trạng; ghi trong `GD7`. **ĐVTK:** TLS biên. | 12.1.1, 12.2.1, 12.3.1, 4.4.1 | Như `CD3-UD-05`; test: SignalR qua `ws://` bị từ chối ở Production | CTK |
| `CD3-UD-16` 11930 7.2.3.4 b | Kết nối mạng an toàn, an toàn khi khởi tạo kênh truyền và trao đổi. | B; H | **Base:** client TLS luôn kiểm tra chứng thư (cấm tắt ở Production — API tắt kiểm tra vào `BannedSymbols.txt` hoặc test kiến trúc); chỉ bộ mã hóa khuyến nghị ở Kestrel nội bộ. **ĐVTK:** TLS biên (bộ mã hóa, chứng thư tin cậy công khai). | 12.1.2, 12.2.2, 12.3.2, 12.3.4 | Test kiến trúc: không gán `ServerCertificateCustomValidationCallback` trả luôn đúng; báo cáo quét TLS biên của ĐVTK | CTK |
| `CD3-UD-17` TT12 II.2 1.3.5; 11930 7.2.3.5 | Chữ ký số khi trao đổi thông tin, dữ liệu quan trọng. | B; Q | **Base:** không trao đổi dữ liệu quan trọng với hệ thống khác ngoài thông báo; chuỗi băm nhật ký bảo đảm toàn vẹn nhưng **không** thay chữ ký số. **Base (QD-029, CH-40):** cung cấp port ký số trong BuildingBlocks (`GD2-BB-05`), không có cài đặt mặc định; dùng ký tệp xuất nhật ký khi dự án cài đặt (`GD3-NHATKY-02`). **ĐVTK:** xác định luồng cần ký số, chứng thư số do cơ quan có thẩm quyền cấp. | 11.4.3, 11.6.1 | Test port ký số (`GD2-BB-05`); tệp xuất nhật ký ký được khi có cài đặt (`GD3-NHATKY-02`) | CTK |
| `CD3-UD-18` TT12 II.2 1.3.6; 11930 7.2.3.6 a | Kiểm tra tính hợp lệ của dữ liệu đầu vào trước khi xử lý. | B | FluentValidation cho mọi command/query tại Application, trả ProblemDetails RFC 9457 mã `HeThong.Request.*`; kiểu dữ liệu mạnh; giới hạn kích thước request; kiểm tra tệp theo nội dung. Validation frontend chỉ hỗ trợ trải nghiệm. | 2.2.1, 2.2.2, 2.1.1, 5.2.2, 15.3.3, 15.3.5 | Test kiến trúc: mỗi command có validator; integration test dữ liệu sai trả 400 ProblemDetails | CTK |
| `CD3-UD-19` 11930 7.2.3.6 b | Kiểm tra tính hợp lệ của dữ liệu đầu ra trước khi gửi về máy yêu cầu. | B | DTO chỉ chứa trường cần thiết (projection, không trả entity); che dữ liệu cá nhân theo quyền; `Content-Type` khớp nội dung; Angular mã hóa đầu ra theo ngữ cảnh, cấm `innerHTML` không sanitize; tên tệp tải xuống theo RFC 6266; CSV thoát ký tự đầu `=`, `+`, `-`, `@`; `Cache-Control: no-store` cho response nhạy cảm. | 15.3.1, 1.2.1, 3.2.2, 4.1.1, 5.4.2, 14.3.2, 8.2.3 | Integration test: response không chứa `password_hash`; test xuất CSV thoát ký tự công thức (`GD3-NHATKY-02`) | CTK |
| `CD3-UD-20` 11930 7.2.3.6 c; QĐ742 PL 4.2 | Chống SQL Injection, OS command injection, RFI, LFI, XPath injection, XSS, CSRF (QĐ 742: kiểm tra, pentest theo OWASP, không còn điểm yếu các dạng này). | B | SQLi: EF Core tham số hóa, cấm nối chuỗi SQL thô (analyzer/`BannedSymbols.txt`), `sort` theo danh sách cho phép. OS command: không gọi tiến trình HĐH từ mã ứng dụng (cấm `Process.Start` qua `BannedSymbols.txt`). RFI/LFI: không nạp mã/tệp theo đường dẫn người dùng; tệp lưu theo `ObjectKey` hệ thống sinh; không gọi URL người dùng nhập. XPath: không dùng trên dữ liệu người dùng; nếu cần phải tham số hóa. XSS: Angular tự mã hóa, CSP có nonce, Trusted Types, `X-Content-Type-Options: nosniff`, DOMPurify chỉ khi bắt buộc hiển thị HTML. CSRF: cookie `SameSite=Strict`, header `X-CSRF-TOKEN` đối chiếu cookie `__Host-<maduan>-csrf` cho mọi request đổi trạng thái qua BFF; chỉ phương thức không an toàn đổi trạng thái. | 1.2.4, 1.2.5, 1.2.7, 1.3.6, 5.3.2, 1.2.1, 1.3.1, 3.4.3, 3.4.4, 3.5.1, 3.5.3, 3.3.2 | Báo cáo ZAP (`GD6-QUET-01`), pentest injection/XSS/CSRF (`GD6-PENTEST-01`); integration test BFF: `POST` thiếu `X-CSRF-TOKEN` bị từ chối | CTK |
| `CD3-UD-21` 11930 7.2.3.6 d; QĐ742 PL 4.3 | Kiểm soát lỗi: chỉ hiển thị thông báo lỗi được kiểm soát, không lộ lỗi bên trong; hiển thị thông báo lỗi cho người dùng. | B | Middleware ngoại lệ trả ProblemDetails chung (`HeThong.*`) không stack trace, tên lớp, câu SQL; chi tiết chỉ ghi log kèm `correlation_id`, trả `correlation_id` cho người dùng; trang lỗi chi tiết tắt ở Production; giao diện thông báo theo khóa i18n `loi.*`; lỗi không mở quyền (fail-closed). | 16.5.1, 16.5.3, 13.4.2 | Integration test: ngoại lệ chưa xử lý trả 500 ProblemDetails không stack trace | CTK |

### 6.6. An toàn dữ liệu (TT12 II.2 1.4; 11930 7.2.4)

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-DL-01` TT12 II.2 1.4.1; 11930 7.2.4.1 | Phương án quản lý, lưu dữ liệu quan trọng cùng mã kiểm tra nguyên vẹn. | B; Q | **Base:** nhật ký có `BanGhiTruocHash`, `SoThuTu` liên tục, kiểm tra toàn vẹn hằng ngày (ADR-0020); tệp có `Hash` SHA-256 khi tải lên, kiểm tra khi khôi phục; bản sao lưu có tệp kê khai băm (mục 5.6). **ĐVTK/dự án:** xác định dữ liệu nghiệp vụ "quan trọng" khác, áp cơ chế tương tự. | 11.4.3, 11.3.3, 16.4.2 | Integration test `GD3-NHATKY-02` (sửa bản ghi bằng superuser bị phát hiện); job khôi phục kiểm tra `Hash` tệp (`GD5-SAOLUU-01`) | CTK |
| `CD3-DL-02` TT12 II.2 1.4.2; 11930 7.2.4.2 a | Lưu có mã hóa dữ liệu không công khai trên hệ thống/phương tiện lưu trữ. | B; H | **Base:** mã hóa trường (`FieldEncryption`) cho `DuLieuCaNhanNhayCam`; thông tin xác thực mã hóa/băm (`CD3-UD-02`); bản sao lưu mã hóa (mục 5.6); cấu hình mẫu hỗ trợ SSE của kho đối tượng. **ĐVTK:** mã hóa đĩa/volume cho PostgreSQL, Valkey, kho đối tượng (PostgreSQL cộng đồng không có mã hóa toàn CSDL). Phân loại dữ liệu theo mức: tài liệu phân loại dữ liệu (`GD7`). | 14.1.1, 14.1.2, 14.2.4, 11.3.2 | Integration test: cột dữ liệu cá nhân nhạy cảm không ở dạng bản rõ; tài liệu phân loại dữ liệu | CTK |
| `CD3-DL-03` 11930 7.2.4.2 b | Phương pháp mã hóa mạnh (chưa bị tổ chức quốc tế công bố điểm yếu). | B | Chỉ thuật toán được phê duyệt qua thư viện chuẩn .NET: AES-256 có xác thực (AES-GCM cho `FieldEncryption`; Data Protection mặc định có xác thực), băm SHA-256 trở lên, PBKDF2-HMAC-SHA512 cho mật khẩu, chữ ký token RSA/ECDSA ≥ 2048 bit/P-256; số ngẫu nhiên từ CSPRNG; danh mục mật mã (thuật toán, khóa, chứng thư, vòng đời, xoay khóa) ở `GD7`. Thuật toán cụ thể của `FieldEncryption` chốt bằng ADR ở gói triển khai. | 11.1.1, 11.1.2, 11.2.1, 11.2.3, 11.3.1, 11.3.2, 11.4.1, 11.5.1 | Test kiến trúc: không dùng `MD5`, `SHA1`, `DES`, `TripleDES`, `RC2`, chế độ ECB (`BannedSymbols.txt`); danh mục mật mã | CTK |
| `CD3-DL-04` TT12 II.2 1.4.3; 11930 7.2.4.3 a | Sao lưu: cấu hình, bản dự phòng HĐH máy chủ, CSDL, dữ liệu nghiệp vụ. | B; H | **Base:** script sao lưu CSDL, kho tệp, khóa Data Protection, chứng thư ký token, cấu hình triển khai; script khôi phục vào môi trường trống; job CI kiểm thử khôi phục (mục 5.6). Giao diện chính sách (QĐ742 PL 6.1): `CD3-PM-23`. **ĐVTK:** sao lưu HĐH, lịch, lưu trữ. | Không có | Job CI sao lưu/khôi phục xanh: đăng nhập được, số bản ghi khớp, `Hash` tệp khớp, `KiemTraToanVen` đạt | CTK |
| `CD3-DL-05` 11930 7.2.4.3 b | Phân loại, quản lý dữ liệu lưu trữ theo loại/nhóm gán nhãn khác nhau. | B; Q | **Base:** tên tệp sao lưu theo loại dữ liệu và tệp kê khai (mục 5.6); dữ liệu tách schema theo module; tệp tách bucket thường và cách ly. **ĐVTK:** quy định phân loại, nhãn. | 14.1.1 | Test script sao lưu sinh đúng mẫu tên và tệp kê khai | CTK |
| `CD3-DL-06` 11930 7.2.4.3 c | Hệ thống/phương tiện lưu trữ độc lập để sao lưu. | H | **Base:** script ghi ra đích cấu hình được (thư mục gắn ngoài hoặc kho tương thích S3 khác kho vận hành) — không mặc định cùng volume dữ liệu. **ĐVTK:** lưu trữ độc lập. | Không có | Script từ chối chạy khi đích trùng volume dữ liệu vận hành | CTK |

## 7. Ma trận B — QĐ 742/QĐ-BTTTT (an toàn cơ bản đối với phần mềm nội bộ)

Căn cứ: TT12 Điều 9 khoản 8 điểm b; base và mọi dự án từ base là phần mềm nội bộ (QĐ 742 mục I).

- Cột nguồn ghi **mức áp dụng** đọc từ cột cấp độ của Phụ lục QĐ 742 ("cấp độ 3–5" = ô cột 3, 4, 5 có "x").
- Dòng mức áp dụng không gồm cấp độ 3 vẫn liệt kê, phạm vi K (mục 2.2).
- Yêu cầu trùng ma trận A: cột "Cách base đáp ứng" trỏ dòng A và chỉ ghi **phần QĐ 742 thêm**.

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-PM-01` QĐ742 II.1; mọi cấp độ | Tài liệu: a) triển khai, cấu hình; b) sử dụng, quản trị; c) thiết kế; d) mã nguồn (theo yêu cầu bên đánh giá). | B | a, b: `GD7-TAILIEU-01`; c: `kien-truc-backend.md`, ADR, tài liệu này; d: repo `huydev-vn/base_auth`, package/template (`CD3-QL-12`). Dự án bổ sung tài liệu module nghiệp vụ theo cùng cấu trúc (hướng dẫn thêm module ở `GD7-TAILIEU-01`). | 15.1.3, 13.1.1 | Mục lục `GD7-TAILIEU-01` đủ bốn nhóm a–d; nghiệm thu riêng của `GD7-TAILIEU-01` | CTK |
| `CD3-PM-02` QĐ742 II.2; mọi cấp độ | Trước nghiệm thu, bàn giao: không còn lỗ hổng, điểm yếu, được tổ chức chuyên môn được cấp phép hoặc tổ chức sự nghiệp nhà nước phù hợp do chủ quản chỉ định đánh giá, xác nhận. | B; Q | **Base:** tự đánh giá, khắc phục trước phát hành (`GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01`); không phát hành khi còn High/Critical chưa xử lý (nghiệm thu `GD6-QUET-01`); **không** thay xác nhận của tổ chức được cấp phép. **ĐVTK:** thuê tổ chức đánh giá hệ thống hoàn chỉnh (base + module nghiệp vụ); cung cấp mã nguồn khi được yêu cầu. | 15.1.1, 15.2.1 | Báo cáo `GD6-*` đính kèm bản phát hành; biên bản của tổ chức được cấp phép (hồ sơ ĐVTK) | CTK |
| `CD3-PM-03` QĐ742 PL 1.1 a, b, c; cấp độ 1–5 | a) Giao diện quản lý tài khoản người dùng; b) xác thực khi truy cập quản trị, cấu hình; c) xác thực khi truy cập sử dụng. | B | a: màn hình quản trị tài khoản (`GD4-FE-05`) trên use case `GD3-DINHDANH-01`; b, c: như `CD3-UD-01`. | 6.3.4, 8.3.1 | Như `CD3-UD-01`; e2e `GD5-E2E-02`: mở màn hình quản trị tài khoản khi chưa đăng nhập bị chuyển tới đăng nhập | CTK |
| `CD3-PM-04` QĐ742 PL 1.2; cấp độ 1–5 | Thông tin xác thực lưu có mã hóa bằng hash từ SHA-256, SHA-512, SHA-3 và tương đương. | B | Như `CD3-UD-02`. PBKDF2-HMAC-SHA512 là "tương đương": **CẦN XÁC MINH** (mục 5.2). | 11.4.2 | Như `CD3-UD-02` | CTK |
| `CD3-PM-05` QĐ742 PL 1.3; a, b cấp độ 1–5; c, d, đ, e cấp độ 2–5 | a) Mật khẩu mới khi đăng nhập lần đầu bằng mật khẩu mặc định; b) số ký tự, loại ký tự; c) thời gian yêu cầu đổi; d) thời gian hợp lệ; đ) khóa và yêu cầu mật khẩu mới khi hết hạn; e) mở khóa khi đổi thành công. | B | Như `CD3-UD-03`, mục 5.2. Phần thêm (đ, e): quá `ChuKyDoiMatKhauNgay` thì luồng đăng nhập dừng ở bước đổi mật khẩu, không cấp phiên; đổi xong tiếp tục. Base **không** đặt `DaKhoa` khi hết hạn (`DaKhoa` chỉ quản trị viên gỡ, trái điểm e). "Chặn ở bước đổi" tương đương "khóa và mở khóa khi đổi": **CẦN XÁC MINH**. | 6.2.1, 6.2.2, 6.2.3, 6.4.1; lệch có chủ đích 6.2.5, 6.2.10 | Như `CD3-UD-03`; e2e: tài khoản mật khẩu hết hạn thấy màn hình đổi mật khẩu, đổi xong vào trang chủ | CTK |
| `CD3-PM-06` QĐ742 PL 1.4; a, b, c cấp độ 2–5; đ cấp độ 3–5 | a) Giao diện chính sách giới hạn đăng nhập sai; b) cảnh báo người dùng khi vi phạm; c) tự động ngăn đăng nhập tự động; đ) tự động vô hiệu hóa tài khoản nếu vi phạm (PL không có điểm d). | B | a: `SoLanDangNhapSaiToiDa`, `ThoiGianTamKhoaPhut` trong `ChinhSachMatKhau` qua màn hình chính sách mật khẩu (`GD4-FE-05`, `DinhDanh.ChinhSachMatKhau.CapNhat`); b: email và thông điệp trong ứng dụng khi tạm khóa (mục 5.3, CH-34); c, đ: `TamKhoa` tự động — trong thời gian tạm khóa mọi lần đăng nhập, kể cả mật khẩu đúng, bị từ chối. Tạm khóa có thời hạn là "vô hiệu hóa": **CẦN XÁC MINH**; phương án khóa tới khi quản trị viên mở: CH-47. | 6.3.1, 2.4.1, 16.3.1 | Như `CD3-UD-04`; e2e: màn hình chính sách mật khẩu lưu giá trị trong ngưỡng, báo lỗi ngoài ngưỡng | CTK |
| `CD3-PM-07` QĐ742 PL 1.5; cấp độ 3–5 | Mật khẩu được mã hóa trước khi gửi qua mạng. | B; H | Như `CD3-UD-05` (TLS; **CẦN XÁC MINH** cách hiểu). | 12.2.1, 14.2.1 | Như `CD3-UD-05` | CTK |
| `CD3-PM-08` QĐ742 PL 1.6; cấp độ 4–5 | a) Giao diện quản lý chính sách xác thực đa nhân tố; b) tích hợp bước MFA khi kích hoạt. | K | Base vẫn có (TCVN 14423 5.6.2.4 và quyết định chốt "MFA bắt buộc cho tài khoản quản trị"): cờ `YeuCauMfa` trên vai trò qua màn hình vai trò (`GD4-FE-06`); chủ thể có phân công vai trò `YeuCauMfa = true` chưa bật MFA bị buộc đăng ký MFA trước khi cấp phiên; yếu tố: TOTP, passkey, recovery code (`GD3-DINHDANH-05`, `GD3-DINHDANH-06`). | 6.3.3 | Integration test `GD3-DINHDANH-04`/`-05`: chủ thể có vai trò `YeuCauMfa` chưa bật MFA không được cấp phiên | CTK |
| `CD3-PM-09` QĐ742 PL 2.1; a cấp độ 1–5; b cấp độ 2–5 | a) Giới hạn thời gian chờ đóng phiên; b) thông báo, đóng phiên hết hạn, yêu cầu đăng nhập lại. | B | Như `CD3-UD-08`, mục 5.4; thiết lập qua màn hình tham số hệ thống (`GD4-FE-09`). | 7.3.1 | Như `CD3-UD-08` | CTK |
| `CD3-PM-10` QĐ742 PL 2.2; cấp độ 2–5 | a) Giao diện quản lý chính sách giới hạn địa chỉ mạng quản trị; b) thực thi. | B; H | Như `CD3-UD-09` (mục 5.5, QD-028). QĐ 742 yêu cầu **giao diện** — base đáp ứng bằng màn hình tham số hệ thống (`GD4-FE-09`), không chỉ tệp cấu hình. | 15.3.4, 16.3.2 | Như `CD3-UD-09`; e2e màn hình quản lý danh sách địa chỉ | CTK |
| `CD3-PM-11` QĐ742 PL 2.3; cấp độ 3–5 | a) Giao diện quản lý phân quyền theo nhóm tài khoản; b) ≥ 03 nhóm: thông thường, quản trị mức sử dụng, quản trị mức phát triển/vận hành; c) thực thi phân quyền, quyền tối thiểu. | B; Q | a: màn hình vai trò, quyền hạn, phân công (`GD4-FE-06`); b: ánh xạ mục 5.5 (**CẦN XÁC MINH**); c: như `CD3-UD-10`. **ĐVTK:** nhóm (iii) quản lý ngoài ứng dụng theo quy chế. | 8.1.1, 8.2.1, 8.3.1 | Như `CD3-UD-10` | CTK |
| `CD3-PM-12` QĐ742 PL 2.4; cấp độ 3–5 | a) Giao diện thiết lập quyền cho tài khoản (quyền tối thiểu cho quản trị ứng dụng); b) thực thi. | B | Ma trận vai trò hệ thống mục 5.5 là tập tối thiểu seed sẵn; `QuanTriAnNinh` tạo vai trò quản trị hẹp hơn qua màn hình vai trò; không tự phân công cho chính mình; tách nhiệm vụ. | 8.1.1, 8.2.1 | Test seed = mục 5.5; integration test ca âm: tự tạo phân công cho chính mình bị từ chối | CTK |
| `CD3-PM-13` QĐ742 PL 2.5; cấp độ 5 | Giao diện quản lý và thực thi tách cổng quản trị với cổng dịch vụ. | K | Chỉ bắt buộc cấp độ 5; TCVN 14423 5.13.2.3 b đặt ở cấp độ 3 — `CD3-TC-43` (QD-029, CH-44). Base không có cổng quản trị riêng ở phiên bản 1.0. | Không có | Không có | KAD |
| `CD3-PM-14` QĐ742 PL 2.6; cấp độ 5 | Giao diện quản lý và thực thi khoảng thời gian được phép thao tác quản trị (khóa quản trị ngoài giờ). | K | Base không cung cấp; dự án cần thì tự bổ sung như module mở rộng. | Không có | Không có | KAD |
| `CD3-PM-15` QĐ742 PL 3.1; a cấp độ 1–5; b cấp độ 3–5 | a) Ghi nhật ký hệ thống; b) phân loại ≥ 05 nhóm: truy cập phần mềm; đăng nhập khi quản trị; lỗi; quản lý tài khoản; đổi cấu hình. | B; H | Như `CD3-UD-12` (nhóm truy cập và lỗi do ĐVTK lưu ngoài DB ứng dụng — QD-029, CH-38). | 16.1.1, 16.3.1, 16.3.4 | Như `CD3-UD-12` | CTK |
| `CD3-PM-16` QĐ742 PL 3.2; cấp độ 3–5 | a) Giao diện quản lý chính sách nhật ký; b) cấu hình thời gian lưu qua giao diện; c) ≥ 05 thông tin mỗi bản ghi. | B | a, b: `NhatKy.NhatKyKiemToan.SoNgayGiuLai`, `NhatKy.NhatKyAnNinh.SoNgayGiuLai` qua màn hình tham số hệ thống (`GD4-FE-09`), ngưỡng mục 5.1; c: như `CD3-UD-13` (QD-029). | 16.2.1 | Như `CD3-UD-13`, `CD3-UD-14` | CTK |
| `CD3-PM-17` QĐ742 PL 3.3; cấp độ 5 | Giao diện quản lý phân quyền truy cập, quản lý dữ liệu nhật ký theo nhóm quản trị; thực thi. | K | Base vẫn có: quyền xem, xuất, kiểm tra toàn vẹn nhật ký là permission code riêng (`NhatKy.NhatKyAnNinh.*`, `NhatKy.NhatKyKiemToan.*`), gán qua màn hình phân quyền; mặc định mục 5.5 (chỉ `KiemToanVien` xem nhật ký kiểm toán). | 16.4.2, 8.2.1 | Integration test: `QuanTriHeThong` gọi API tra cứu nhật ký kiểm toán nhận 403 | CTK |
| `CD3-PM-18` QĐ742 PL 4.1; cấp độ 1–5 | Kiểm tra tính hợp lệ của dữ liệu đầu vào. | B | Như `CD3-UD-18`. | 2.2.1, 2.2.2 | Như `CD3-UD-18` | CTK |
| `CD3-PM-19` QĐ742 PL 4.2; cấp độ 3–5 | Kiểm tra, đánh giá, pentest theo OWASP; không còn điểm yếu SQLi, OS command injection, RFI, LFI, XPath injection, XSS, CSRF. | B; Q | **Base:** biện pháp `CD3-UD-20`; ASVS 5.0.0 L2 (`GD6-ASVS-01`), ZAP (`GD6-QUET-01`), kịch bản injection/XSS/CSRF (`GD6-PENTEST-01`). **ĐVTK:** pentest hệ thống hoàn chỉnh bởi tổ chức đánh giá (`CD3-PM-02`) vì module nghiệp vụ ngoài phạm vi base. | 1.2.4, 1.2.5, 3.5.1 | Báo cáo `GD6-ASVS-01`, `GD6-QUET-01`, `GD6-PENTEST-01` | CTK |
| `CD3-PM-20` QĐ742 PL 4.3; cấp độ 3–5 | a) Chỉ hiển thị thông báo lỗi được kiểm soát; b) hiển thị thông báo lỗi cho người dùng. | B | Như `CD3-UD-21`. | 16.5.1, 13.4.2 | Như `CD3-UD-21` | CTK |
| `CD3-PM-21` QĐ742 PL 4.4; cấp độ 2–5 | Thông tin xác thực, bí mật không đưa trực tiếp vào mã nguồn; thiết lập qua giao diện cấu hình hệ thống. | B; H | **Base:** bí mật (mật khẩu role PostgreSQL, Valkey, kho đối tượng, SMTP, SMS, LDAP; chứng thư ký token; khóa Data Protection; khóa `FieldEncryption`) chỉ nạp từ biến môi trường hoặc tệp secret khi triển khai (`GD6-HARDENING-01`, CSDL-27); không có trong `appsettings*.json` commit (trừ Development trỏ tài nguyên Aspire không mật khẩu thật); Gitleaks quét mã và lịch sử git (`GD6-QUET-01`). Bí mật **không** lưu trong `ThamSoHeThong` (hiển thị trên giao diện, ghi giá trị cũ/mới vào nhật ký kiểm toán). "Giao diện cấu hình hệ thống" hiểu là cấu hình triển khai (biến môi trường/tệp secret), base không có màn hình nhập bí mật hạ tầng (QD-029, CH-43); **CẦN XÁC MINH** với tổ chức đánh giá; hướng dẫn cấu hình ở `GD7-TAILIEU-01`. **ĐVTK:** tạo, bảo quản bí mật. | 13.3.1, 13.3.2, 13.2.3 | Gitleaks không phát hiện; test `appsettings*.json` không có `Password=` khác rỗng (CSDL-27) | CTK |
| `CD3-PM-22` QĐ742 PL 5.1; cấp độ 3–5 (ứng dụng yêu cầu chữ ký số) | Mã hóa dữ liệu trước khi truyền, trao đổi sử dụng chữ ký số. | B; Q | Mã hóa kênh truyền: `CD3-UD-15`. Chữ ký số chỉ khi ứng dụng thuộc diện; base không có luồng như vậy — `CD3-UD-17` (QD-029, CH-40). **ĐVTK:** xác định dự án có thuộc diện. | 12.2.1, 11.6.1 | Như `CD3-UD-17` | CTK |
| `CD3-PM-23` QĐ742 PL 6.1; cấp độ 3–5 | a) Giao diện thiết lập chính sách sao lưu CSDL và cấu hình hệ thống; b) thực hiện sao lưu theo chính sách. | B; H; Q | **Base (QD-029, CH-30):** script sao lưu/khôi phục và tài liệu (`GD5-SAOLUU-01`); màn hình **chỉ-xem** trạng thái và cấu hình sao lưu (lần chạy gần nhất, kết quả, kích thước, SHA-256; lịch, số bản giữ) nếu khả thi — Api đọc tệp trạng thái do script ghi, không tạo tiến trình, không giữ thông tin xác thực sao lưu (`CD3-UD-20`). **ĐVTK:** chính sách và quy trình sao lưu, lịch, đích sao lưu, khóa mã hóa bản sao lưu; chứng minh bằng phần mềm sao lưu khi màn hình chỉ-xem không đủ. | Không có | Job CI `GD5-SAOLUU-01` xanh; test màn hình chỉ-xem (nếu làm) | CTK |
| `CD3-PM-24` QĐ742 PL 6.2; cấp độ 4–5 | a) Giao diện chính sách phân loại dữ liệu lưu trữ; b) lưu theo tên định dạng từng loại dữ liệu. | K | b: mẫu tên tệp sao lưu theo loại dữ liệu (mục 5.6, `CD3-DL-05`); a: không có. | 14.1.1 | Như `CD3-DL-05` | CTK |
| `CD3-PM-25` QĐ742 PL 6.3; cấp độ 5 | a) Giao diện cấu hình gửi dữ liệu dự phòng về lưu trữ tập trung; b) sao lưu thủ công CSDL, cấu hình lên lưu trữ tập trung. | K | Base không có giao diện; script ghi tới đích cấu hình được, gồm kho S3 tập trung (`CD3-DL-06`, `CD3-TK-12`). | Không có | Không có | KAD |

## 8. Ma trận C — TCVN 14423:2026 mục 5 (CẦN XÁC MINH hiệu lực áp dụng)

Chuẩn bị cho việc chuyển căn cứ sang NĐ 331/2026 và TCVN 14423:2026 (CH-28); hiệu lực, số quyết định, quan hệ thay thế TCVN 11930 **CẦN XÁC MINH** (mục 3.2); nội dung trích từ N14.

- Một dòng = một điều khoản "Yêu cầu cụ thể" (5.x.2.y); 5.1.2.1–5.1.2.6 gộp một dòng.
- Cụm "Có thể thực hiện cấu hình như sau" (5.5.2.2 a, 5.6.2.2 b): số liệu là mức gợi ý theo đánh giá rủi ro, không phải ngưỡng bắt buộc theo câu chữ; base vẫn chọn mặc định đáp ứng (mục 3.3, 5).
- Nội dung đã có ở A/B: cột "Cách base đáp ứng" trỏ dòng đó, chỉ ghi phần 14423 thêm. Cột nguồn ghi "14423 <mục>".

| Mã/nguồn | Yêu cầu | PV | Cách base đáp ứng | ASVS | Bằng chứng dự kiến | TT |
|---|---|---|---|---|---|---|
| `CD3-TC-01` 14423 5.1.2.1–5.1.2.6 | Quản lý rủi ro: xác định (gồm bên thứ ba), phân tích, đánh giá, xử lý; đánh giá, cập nhật ≥ 01 lần/năm; đánh giá hiệu quả biện pháp ≥ 01 lần/năm; giám sát; thông báo thay đổi quan trọng. | Q | **Base:** đầu vào sổ rủi ro: điểm **CẦN XÁC MINH**, mục 11, điểm "Lệch có chủ đích" ASVS, SBOM, mục "An ninh" ghi chú phát hành (`CD3-QL-03`). **ĐVTK:** quy trình. | 15.1.1, 15.1.2 | SBOM, ghi chú phát hành; hồ sơ ĐVTK | CTK |
| `CD3-TC-02` 5.2.2.1 | Danh mục tài sản phần cứng; thiết bị di động kết nối phải đăng ký; trách nhiệm cá nhân. | H; Q | **ĐVTK.** `ThietBi` của DinhDanh là thiết bị đã đăng nhập ứng dụng, không phải danh mục tài sản. | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-03` 5.2.2.2 | Phát hiện, xử lý tài sản/kết nối trái phép ≥ 01 lần/06 tháng. | H; Q | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-04` 5.2.2.3 | Xóa sạch thông tin trên phần cứng khi chuyển giao, đổi mục đích. | H | **ĐVTK.** Base: danh sách volume chứa dữ liệu (như `CD3-MC-06`). | Không có | `GD7` | CTK |
| `CD3-TC-05` 5.2.2.4 | Nhật ký DHCP/quản lý IP; rà soát tài sản ≥ 01 lần/06 tháng. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-06` 5.3.2.1 | Danh mục tài sản phần mềm: tên, mục đích, thời gian ngừng hỗ trợ, phạm vi, chủ thể quản lý, bản quyền, phiên bản, thành phần; gắn trách nhiệm. | Q; B | **Base:** SBOM CycloneDX mỗi bản phát hành (`GD6-QUET-01` mục 6); `GD7` có bảng "Thành phần và vòng đời hỗ trợ" (Api, Bff, PostgreSQL, Valkey, kho đối tượng (SeaweedFS), ClamAV, reverse proxy mẫu; phiên bản ghim; ngừng hỗ trợ .NET 10 LTS, Angular, Node, PostgreSQL). **ĐVTK:** đưa vào danh mục, gán trách nhiệm. | 15.1.2 | SBOM; bảng `GD7` | CTK |
| `CD3-TC-07` 5.3.2.2 | Danh sách phần mềm được phép; ngăn cài/thực thi/gỡ trái phép; theo dõi cài đặt; cập nhật ≥ 01 lần/năm. | Q; H; B | **Base:** `GD7` liệt kê môi trường thực thi; image chỉ runtime cần thiết, hệ thống tệp chỉ đọc (`GD6-HARDENING-01`); không nạp mã/thư viện động từ ngoài. **ĐVTK:** danh sách, kiểm soát máy chủ, máy người dùng. | 15.2.3, 1.3.2 | Test compose production: Api, Bff `read_only: true`, `user` khác root | CTK |
| `CD3-TC-08` 5.3.2.3 | Phát hiện, xử lý phần mềm trái phép ≥ 01 lần/năm; ngoại lệ có kiểm soát; kế hoạch gỡ bỏ. | Q; H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-09` 5.4.2.1 | Quản lý tài sản thông tin (mức nhạy cảm gợi ý: 1 Công khai, 2 Nội bộ, 3 Hạn chế truy cập, 4 Bí mật nhà nước; chủ sở hữu, thời gian lưu, tiêu hủy); quy trình yêu cầu truy cập, sửa, xóa; kiểm tra phân quyền dữ liệu ≥ 01 lần/06 tháng; cập nhật quy trình ≥ 01 lần/năm. | Q; B | **Base:** tài liệu phân loại dữ liệu (`GD7`) xếp bảng 8 module vào mức 1–3 (ASVS 14.1.1, 14.1.2); không xử lý mức 4 (`CD3-UD-15`); `LayDanhSachPhanCongVaiTro` lọc theo vai trò, đơn vị, còn hiệu lực; xuất danh sách rà soát: `XuatPhanCongVaiTro` (QD-029, CH-42). **ĐVTK:** quy định, phê duyệt truy cập, rà soát 06 tháng. | 14.1.1, 14.1.2, 8.1.1 | Tài liệu phân loại; integration test `LayDanhSachPhanCongVaiTro` | CTK |
| `CD3-TC-10` 5.4.2.2 | Danh sách tài sản thông tin; cập nhật ≥ 01 lần/năm hoặc khi thay đổi. | Q | **Base:** danh mục dữ liệu base lưu (bảng theo schema, cột dữ liệu cá nhân theo `csdl.md`) trong tài liệu phân loại. **ĐVTK:** toàn hệ thống. | 14.1.1 | Tài liệu phân loại `GD7` | CTK |
| `CD3-TC-11` 5.4.2.3 | Danh sách quyền truy cập của tài khoản với từng loại tài sản thông tin. | B; Q | **Base:** quyền hạn `<Module>.<KhaiNiem>.<HanhDong>`, ma trận mục 5.5, màn hình vai trò — quyền hạn, phân công. **ĐVTK:** quyền theo chức danh, bộ phận. | 8.1.1 | Test seed = mục 5.5; tập permission code = danh sách đóng (`lo-trinh.md` mục 4.12 khoản 3) | CTK |
| `CD3-TC-12` 5.4.2.4 | Mã hóa thông tin xác thực, dữ liệu nhạy cảm cao, quan trọng khi lưu và khi truyền; bảo vệ, quản lý vòng đời khóa. | B; H | Lưu: `CD3-DL-02`, `CD3-UD-02`; truyền: `CD3-UD-05`, `CD3-UD-15`; khóa: danh mục mật mã, quy trình xoay khóa (Data Protection, chứng thư OpenIddict, `FieldEncryption`, khóa sao lưu) ở `GD7-TAILIEU-01` mục "xoay khóa" (`CD3-DL-03`); khóa không trong mã nguồn (`CD3-PM-21`). **ĐVTK:** mã hóa đĩa, chứng thư TLS. | 11.1.1, 11.1.2, 11.2.1, 12.2.1 | Như `CD3-DL-02`, `-03`; quy trình xoay từng loại khóa | CTK |
| `CD3-TC-13` 5.4.2.5 | Lưu dữ liệu quan trọng cùng mã kiểm tra nguyên vẹn. | B; Q | Như `CD3-DL-01`. | 11.4.3, 16.4.2 | Như `CD3-DL-01` | CTK |
| `CD3-TC-14` 5.4.2.6 | Tài liệu luồng dữ liệu quan trọng, quản lý phiên bản; cập nhật ≥ 01 lần/năm. | B; Q | **Base:** `GD7` luồng dữ liệu: trình duyệt → Bff → Api → PostgreSQL, Valkey, kho đối tượng, ClamAV; Api → SMTP, SMS, LDAP (khi bật); liên module qua outbox; sao lưu; tài liệu quản lý phiên bản bằng git. **ĐVTK:** toàn hệ thống. | 13.1.1 | Tài liệu luồng dữ liệu `GD7` | CTK |
| `CD3-TC-15` 5.4.2.7 | Quy định xử lý dữ liệu quan trọng; tách môi trường xử lý, lưu dữ liệu nhạy cảm cao với thấp hoặc tương đương. | B; H | **Base:** `FieldEncryption` cho `DuLieuCaNhanNhayCam` (khóa tách DB); mỗi module một schema, liên module qua contract; tệp malware sang bucket cách ly; dữ liệu production không dùng ở môi trường khác (CSDL-29). **ĐVTK:** tách hạ tầng khi dữ liệu nhạy cảm cao quy mô lớn. | 14.1.2, 14.2.4 | Như `CD3-DL-02` | CTK |
| `CD3-TC-16` 5.4.2.8 | Chữ ký số khi trao đổi dữ liệu nhạy cảm cao, quan trọng. | B; Q | Như `CD3-UD-17` (QD-029, CH-40). | 11.6.1 | Như `CD3-UD-17` | CTK |
| `CD3-TC-17` 5.5.2.1 | Quy trình cấu hình an toàn; kết nối an toàn; tường lửa; chống đăng nhập tự động; tắt giao thức, dịch vụ không dùng; tăng cường trước vận hành; cập nhật ≥ 01 lần/năm. | B; H; Q | **Base:** mặc định an toàn (ADR-0001 quyết định 5; mục 5.7, 5.8); tài liệu tăng cường image, compose (`GD6-HARDENING-01`); chỉ HTTPS (`CD3-MG-01`); `CD3-UD-06`; OpenAPI, Scalar, trang lỗi chi tiết, HTTP `TRACE` tắt ở Production. **ĐVTK:** HĐH, thiết bị mạng, máy trạm. | 13.4.2, 13.4.4, 13.4.5, 15.2.3 | Báo cáo Trivy cấu hình; test compose; ZAP baseline | CTK |
| `CD3-TC-18` 5.5.2.2 | a) Khóa phiên khi không sử dụng (gợi ý: quản trị phần mềm ≤ 05 phút; nghiệp vụ dữ liệu quan trọng ≤ 15 phút); khóa sau tối đa 05 lần sai; mở khóa tối thiểu 12 giờ, tối đa 30 ngày (nhóm thiết bị di động — **CẦN XÁC MINH**); b) mở khóa khẩn cấp cho quản trị viên/tài khoản đặc quyền. | B | a: mục 5.3, 5.4 (15 phút; quản trị 5 phút — CH-35; 5 lần sai; tạm khóa — CH-33); b: `MoKhoaTaiKhoan` bởi `QuanTriAnNinh`; không còn `QuanTriAnNinh` đăng nhập được: lệnh khẩn cấp của host Api (`GD3-KHOITAO-01`; QD-029, CH-45). | 7.3.1, 6.3.1 | Test mặc định = mục 5.3, 5.4; như `CD3-UD-04`, `-08` | CTK |
| `CD3-TC-19` 5.6.2.1 | Danh sách mọi tài khoản (quản trị, tác nghiệp, kỹ thuật): loại, tên, trạng thái, hệ thống, người quản lý, phòng ban, ngày kích hoạt, ngày vô hiệu hóa; rà soát ≥ 01 lần/06 tháng. | B; Q | **Base:** `LayDanhSachTaiKhoan` (đã khóa, tạm khóa, đã bật MFA); `TaiKhoanDichVu` là tài khoản kỹ thuật; quản trị = `LaVaiTroHeThong = true`; phòng ban = `DonViCongTacId` của `HoSoNguoiDung`; ngày kích hoạt = `ThoiDiemTao`; vô hiệu hóa = `ThoiDiemKhoa`/`ThoiDiemXoa`. Xuất danh sách rà soát tài khoản và quyền (`XuatPhanCongVaiTro`, permission `PhanQuyen.PhanCongVaiTro.Xuat`): `GD3-PHANQUYEN-03`, `GD4-FE-06` (QD-029, CH-42); cột "người quản lý" do ĐVTK bổ sung. **ĐVTK:** tài khoản hạ tầng; rà soát. | 8.1.1 | Integration test lọc `LayDanhSachTaiKhoan`; test xuất danh sách rà soát (`GD3-PHANQUYEN-03`) | CTK |
| `CD3-TC-20` 5.6.2.2 | a) Đổi mật khẩu mặc định; số ký tự, loại ký tự; thời gian đổi; thời gian hợp lệ; b) gợi ý: mật khẩu duy nhất mỗi tài sản hoặc xác thực tập trung; đổi ở lần đầu; MFA ≥ 08 ký tự; không MFA ≥ 14 ký tự đủ 4 loại; quản trị: MFA, đổi ≥ 01 lần/02 tháng, không trùng 10 mật khẩu trước. | B | Như `CD3-UD-03`, mục 5.2 (mặc định đáp ứng mọi số liệu gợi ý). Xác thực tập trung: OpenIddict của base là nơi xác thực duy nhất cho client của dự án; tùy chọn LDAP/AD (`GD3-DINHDANH-09`). | 6.2.1, 6.2.3, 6.3.3; lệch có chủ đích 6.2.5, 6.2.10 | Như `CD3-UD-03` | CTK |
| `CD3-TC-21` 5.6.2.3 | Quản lý tài khoản tập trung; đổi/vô hiệu hóa tài khoản mặc định; tách quản trị, tác nghiệp, kỹ thuật, dịch vụ; mỗi tài khoản một người; xóa/vô hiệu hóa tài khoản không hoạt động sau 45 ngày hoặc ngay khi đổi nhân sự; rà soát ≥ 01 lần/năm. | B; Q; H | **Base:** không tài khoản mặc định; quản trị đầu tiên tạo bằng lệnh khởi tạo, mật khẩu ngẫu nhiên hiển thị một lần, buộc đổi mật khẩu và đăng ký MFA (`GD3-KHOITAO-01`); tách `LoaiChuThe.NguoiDung`, `LoaiChuThe.TaiKhoanDichVu`; email duy nhất, không tài khoản dùng chung. Sau 45 ngày (QD-029, CH-41): `GD3-DINHDANH-01` lưu thời điểm đăng nhập gần nhất, `-04` cập nhật khi đăng nhập thành công, `-07` tác vụ nền hằng ngày khóa `NguoiDung` không đăng nhập quá số ngày tham số (mặc định 45, ngưỡng 1–45; thông báo trước 7 ngày; ghi `KhoaTaiKhoan` chủ thể `LoaiChuThe.HeThong`; không khóa quản trị an ninh cuối cùng). **ĐVTK:** tài khoản hạ tầng mặc định (`postgres`, quản trị kho đối tượng, root HĐH); khóa khi đổi nhân sự (`CD3-QL-09`). | 6.3.2, 8.1.1, 7.4.2 | Integration test `GD3-KHOITAO-01`; test tác vụ khóa tài khoản không hoạt động (`FakeTimeProvider`, `GD3-DINHDANH-07`) | CTK |
| `CD3-TC-22` 5.6.2.4 | Quyền tối thiểu, phân tách nhiệm vụ; tài liệu hóa quyền theo chức danh; **MFA với truy cập từ ngoài tổ chức, từ đối tác, từ Internet và với tài khoản quyền quản trị hệ thống**; rà soát ≥ 01 lần/năm. | B; Q | **Base:** ba vai trò hệ thống `YeuCauMfa = true`, không tắt được (mục 5.5); vai trò dự án bật `YeuCauMfa` theo vai trò. Người dùng thông thường từ Internet: ĐVTK phải bật `YeuCauMfa` cho mọi vai trò dùng từ Internet (`DV-07`); tham số bắt buộc MFA cho mọi người dùng, mặc định tắt (`GD3-DINHDANH-04`; QD-029, CH-46). | 6.3.3, 8.1.1, 8.2.1 | Integration test: vai trò `YeuCauMfa = true` chưa bật MFA không được cấp phiên; vai trò hệ thống đặt `YeuCauMfa = false` bị từ chối | CTK |
| `CD3-TC-23` 5.7.2.1 | Quản lý lỗ hổng: rà quét; mức độ, ưu tiên; tiếp nhận, phản hồi báo cáo; khắc phục, đánh giá lại; rà soát và rà quét ≥ 01 lần/06 tháng. | B; H; Q | **Base:** như `CD3-QL-22`; quét phụ thuộc ở mỗi PR và hằng tuần trên `main`; thời hạn khắc phục theo mức độ (ASVS 15.1.1, `GD6-QUET-01`); kênh báo cáo: `SECURITY.md` (`GD2-CI-01`, CH-48). **ĐVTK:** rà quét hạ tầng. | 15.1.1, 15.2.1 | CI quét phụ thuộc theo lịch; tài liệu thời hạn khắc phục | CTK |
| `CD3-TC-24` 5.7.2.2 | Quản lý bản vá: đánh giá tác động, kiểm thử, phương án phục hồi trước khi vá hệ thống dữ liệu quan trọng; vá máy tính, thiết bị di động ≥ 01 lần/tháng. | H; Q; B | **Base:** bản vá thành phiên bản mới có ghi chú; migration kiểm tra tương thích ngược trong CI (CSDL-21..24); tài liệu nâng cấp: sao lưu → thử nghiệm → production → quay lui (`GD7-TAILIEU-01`). **ĐVTK:** hệ thống quản lý bản vá, lịch vá. | 15.2.1 | `GD7` mục "Quay lui" | CTK |
| `CD3-TC-25` 5.8.2.1 | Quản lý nhật ký an ninh mạng: nhật ký truy cập hệ thống, tiến trình, ứng dụng, cảnh báo thiết bị bảo mật; nhật ký truy cập gồm địa chỉ nguồn, đích, tài khoản đích, thời điểm, hành vi; máy chủ thời gian; SIEM; lưu tập trung; **không gian lưu ≥ 03 tháng**; rà soát ≥ 01 lần/06 tháng; cập nhật quy trình ≥ 01 lần/năm. | B; H; Q | **Base:** như `CD3-UD-12`, `-13`, `-14`; ánh xạ: nguồn = `DiaChiIp`; đích = tên dịch vụ (Api/Bff) và đường dẫn; tài khoản đích = `chu_the_id` + `loai_chu_the`; thời điểm = UTC; hành vi = phương thức HTTP, đường dẫn, mã trạng thái, `LoaiSuKien`/`HanhDong`; log JSON cho SIEM (`CD3-TK-11`); DB mặc định 365 ngày (mục 5.1). **ĐVTK:** nhật ký tiến trình, thiết bị bảo mật, SIEM, NTP, dung lượng, rà soát 06 tháng. | 16.1.1, 16.2.1, 16.2.2, 16.4.3 | Test log request đủ năm trường ánh xạ; như `CD3-UD-14` | CTK |
| `CD3-TC-26` 5.9.2.1 | Danh sách trình duyệt, dịch vụ thư được phép, còn hỗ trợ; giải pháp an ninh thư; cập nhật bản vá. | Q; H; B | **Base:** `GD7` công bố trình duyệt hỗ trợ (theo danh sách của phiên bản Angular); SMTP TLS (`CD3-TK-09`). **ĐVTK:** danh sách, an ninh thư, cập nhật trình duyệt. | Không có | `GD7` mục "Trình duyệt hỗ trợ" | CTK |
| `CD3-TC-27` 5.9.2.2 | Lọc tên miền giả mạo, độc hại. | H | **ĐVTK.** Base: danh sách tên miền ngoài (SMTP, SMS, LDAP) trong "Luồng mạng". | 13.2.4 | "Luồng mạng" `GD7` | CTK |
| `CD3-TC-28` 5.10.2.1 | Chống mã độc máy chủ, máy người dùng: bảo vệ thời gian thực, tự cập nhật mẫu. | H | **ĐVTK.** Lớp bổ sung: `CD3-QL-20`. | 5.4.3 | Như `CD3-QL-20` | CTK |
| `CD3-TC-29` 5.10.2.2 | Rà quét mã độc, tắt tự thực thi với phương tiện di động. | H; Q | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-30` 5.10.2.3 | Bật tính năng chống khai thác lỗ hổng (nếu có). | H; B | **Base:** container không root, bỏ capability, hệ thống tệp chỉ đọc, `no-new-privileges` (`GD6-HARDENING-01`). **ĐVTK:** HĐH, hypervisor. | 15.2.3 | Test compose production: `cap_drop: [ALL]`, `security_opt: no-new-privileges:true` | CTK |
| `CD3-TC-31` 5.10.2.4 | EDR hoặc tương đương; kết nối SIEM. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-32` 5.11.2.1 | Quy định sao lưu, khôi phục: loại dữ liệu; tần suất, phương pháp; toàn vẹn; khôi phục thử định kỳ; lưu tập trung; rà soát ≥ 01 lần/năm. | B; H; Q | **Base:** mục 5.6, CSDL-28 (năm thành phần bộ sao lưu, thứ tự, bảo vệ, khôi phục thử hằng tuần trong CI); tệp kê khai `Hash`. **ĐVTK:** tần suất, RPO/RTO, thời gian giữ, sao lưu HĐH, khôi phục thử dữ liệu thật (khuyến nghị ≥ 01 lần/quý), lưu tập trung. | 14.2.4 | Như `CD3-DL-04` | CTK |
| `CD3-TC-33` 5.11.2.2 | Danh sách dữ liệu cần sao lưu, tần suất (ngày/tuần/tháng/năm); sao lưu tự động. | B; H | **Base:** script chạy không tương tác, mã thoát khác 0 khi thành phần lỗi (cho cron, systemd timer); lịch và chính sách do ĐVTK lập (QD-029, CH-30). **ĐVTK:** lập lịch. | Không có | Test script: lỗi kết nối kho đối tượng → mã thoát khác 0 | CTK |
| `CD3-TC-34` 5.11.2.3 | Quy tắc 3-2-1 hoặc tương đương; mã hóa dữ liệu quan trọng trong bản sao lưu. | B; H | **Base:** mã hóa bắt buộc, script từ chối chạy khi thiếu khóa (CSDL-28). **ĐVTK:** ba bản, hai loại phương tiện, một bản ngoài địa điểm. | 14.2.4 | Test script: thiếu khóa thì từ chối chạy | CTK |
| `CD3-TC-35` 5.11.2.4 | Bản sao lưu định danh, quản lý phiên bản, hạ tầng tách biệt vận hành. | B; H | **Base:** tên tệp có UTC và tệp kê khai (mục 5.6); từ chối đích trùng volume vận hành (`CD3-DL-06`). **ĐVTK:** hạ tầng tách biệt. | Không có | Như `CD3-DL-05`, `-06` | CTK |
| `CD3-TC-36` 5.12.2.1 | Sơ đồ kiến trúc mạng, hồ sơ hệ thống mạng; kiến trúc theo 03 nguyên tắc phân vùng, đặc quyền ít nhất, sẵn sàng; đánh giá lại khi đổi thiết kế; cập nhật 01 lần/năm. | H; Q; B | **Base:** sơ đồ logic (thành phần, mạng Docker, cổng, giao thức) trong tài liệu triển khai (`CD3-TK-01`); quy tắc ADR (`CD3-QL-10`). **ĐVTK:** sơ đồ toàn hệ thống. | 13.1.1 | `GD7` có sơ đồ kiến trúc | CTK |
| `CD3-TC-37` 5.12.2.2 | a) Hạ tầng mạng: cân bằng tải, dự phòng nóng; DLP; không dây; dự phòng kết nối; IPS; tường lửa chống mã độc; DBF; NAC; giám sát tập trung; WAF; chống DDoS; cập nhật CSDL tấn công; quản lý thay đổi; kiểm tra hiệu năng (RAM, CPU); b) 7 vùng: nội bộ, biên, máy chủ nội bộ, DMZ, CSDL, không dây (nếu có), quản trị. | H; B | **Base:** nhiều bản sau cân bằng tải (`CD3-TK-04`); `CD3-TK-14`; rate limit (`CD3-TK-07`); sau WAF (`CD3-TK-08`); tách mạng Docker (`CD3-TK-01`); metric OpenTelemetry (CPU, bộ nhớ, thời gian phản hồi, request lỗi), health check. **ĐVTK:** thiết bị, phân vùng. | 15.2.2, 13.1.1 | Như `CD3-TK-*` nêu | CTK |
| `CD3-TC-38` 5.12.2.3 | Kiểm thử, nghiệm thu: kế hoạch; bộ phận chịu trách nhiệm; bộ phận độc lập; báo cáo có xác nhận chuyên trách, phê duyệt chủ quản. | Q; B | Như `CD3-QL-15`. | Không có | Như `CD3-QL-15` | CTK |
| `CD3-TC-39` 5.12.2.4 | Kiểm soát truy cập: a) kết nối an toàn; b) xác thực quản trị thiết bị; c) timeout; d) kiểm soát vào/ra theo dịch vụ; e) giới hạn kết nối đồng thời; f) kiểm soát truy cập vào dịch vụ, máy chủ nội bộ. | H; B | **Base:** a `CD3-MG-01`; b `CD3-UD-01`; c `CD3-MG-03`, `CD3-UD-08`; d `CD3-MG-02`, `CD3-MG-06`; e `CD3-UD-11`, `CD3-MG-05`; f `CD3-UD-10`. **ĐVTK:** thiết bị, mạng. | 12.2.1, 7.3.1, 13.2.4, 2.4.1, 8.2.1 | Như các dòng nêu | CTK |
| `CD3-TC-40` 5.12.2.5 | Truy cập từ xa: VPN và xác thực; xác thực bổ sung; giới hạn dải địa chỉ/thiết bị quản trị. | H; B | **Base:** MFA bắt buộc cho quản trị (`CD3-TC-22`); `CD3-UD-09`. **ĐVTK:** VPN, giới hạn ở tường lửa. | 6.3.3, 15.3.4 | Như `CD3-UD-09`, `CD3-TC-22` | CTK |
| `CD3-TC-41` 5.13.2.1 | Giám sát an ninh mạng: thiết bị, máy chủ, ứng dụng, dịch vụ; SIEM. | H; B | Như `CD3-TK-11`, `CD3-QL-21`. | 16.4.3, 16.2.4 | Như `CD3-TK-11` | CTK |
| `CD3-TC-42` 5.13.2.2 | Tường lửa, cảnh báo phát hiện và ngăn chặn xâm nhập của HĐH, hệ thống (nếu có). | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-43` 5.13.2.3 | a) Thiết bị mạng kiểm soát cổng kết nối; b) **tách biệt cổng quản trị ứng dụng với cổng dịch vụ**. | H; Q | a: **ĐVTK.** b: **Base:** health chi tiết, metrics không ra biên (`CD3-MG-02`); giao diện, API quản trị dùng chung cổng với giao diện người dùng, không có cổng quản trị riêng (QD-029, CH-44); thay bằng giới hạn địa chỉ mạng quản trị (`CD3-UD-09`). **ĐVTK:** tách vùng quản trị ở reverse proxy/tường lửa theo hướng dẫn của base (`GD7-TAILIEU-01`). QĐ742 PL 2.5 chỉ cấp độ 5 (`CD3-PM-13`). | 13.4.5 | Như `CD3-UD-09`; tài liệu hướng dẫn tách vùng quản trị | CTK |
| `CD3-TC-44` 5.13.2.4 | Thu nhật ký luồng dữ liệu mạng/lưu lượng để rà soát, cảnh báo. | H | **ĐVTK.** | Không có | Hồ sơ ĐVTK | CTK |
| `CD3-TC-45` 5.13.2.5 | Điều chỉnh ngưỡng cảnh báo ≥ 01 lần/06 tháng. | Q; B | **Base:** ngưỡng ứng dụng có ngưỡng hợp lệ: `SoLanDangNhapSaiToiDa` (mục 5.3), rate limit (mục 5.7); `GD7` liệt kê mọi ngưỡng và nơi chỉnh. **ĐVTK:** điều chỉnh theo chu kỳ. | 2.4.1 | `GD7` mục "Ngưỡng cảnh báo" | CTK |
| `CD3-TC-46` 5.14.2.1 | Bộ phận riêng vận hành, quản trị và bảo vệ an ninh mạng; nhân sự đủ trình độ, cam kết bảo mật. | Q; B | **Base:** ba vai trò tách quyền (mục 5.5); xung đột `QuanTriHeThong` ↔ `QuanTriAnNinh`: CH-37. **ĐVTK:** tổ chức, nhân sự. | 8.1.1 | Test tách nhiệm vụ `GD3-PHANQUYEN-03` | CTK |
| `CD3-TC-47` 5.14.2.2 | Nâng cao nhận thức; thu hồi tài sản, vô hiệu hóa quyền khi thôi việc; đào tạo ≥ 01 lần/năm. | Q; B | **Base:** `CD3-QL-09`, `CD3-QL-07`. **ĐVTK:** đào tạo, quy trình nhân sự. | 7.4.2 | Như `CD3-QL-09` | CTK |
| `CD3-TC-48` 5.15.2 | Kiểm kê nhà cung cấp: danh sách, phân loại, phạm vi trách nhiệm; cập nhật ≥ 01 lần/năm. | Q; B | **Base:** SBOM nêu nguồn, giấy phép (ADR-0007); "Luồng mạng" nêu dịch vụ ngoài (SMTP, SMS, LDAP). **ĐVTK:** kiểm kê, hợp đồng. | 15.1.2 | SBOM; `GD7` | CTK |
| `CD3-TC-49` 5.16.2.1 | Ứng phó sự cố: một người chủ chốt và ≥ một người dự phòng; đầu mối phối hợp cơ quan có thẩm quyền, báo cáo; xác minh liên hệ hằng năm. | Q; B | **Base:** cảnh báo `MucDo.NghiemTrong` tới mọi `QuanTriAnNinh` (`CD3-QL-05`); luôn còn ≥ một phân công `QuanTriAnNinh` (không xóa phân công/tài khoản cuối — `GD3-PHANQUYEN-03`, `GD3-DINHDANH-01`). **ĐVTK:** chỉ định ≥ hai người giữ `QuanTriAnNinh`, đầu mối. | 16.3.3 | Như `CD3-QL-05` | CTK |
| `CD3-TC-50` 5.16.2.2 | Quy trình báo cáo sự cố nội bộ; phân nhóm; cập nhật ≥ 01 lần/năm. | Q; B | **Base:** `LoaiSuKien`, `MucDo` đầu vào phân nhóm; `GD7` đề xuất ánh xạ mức `CanhBao`/`NghiemTrong` sang nhóm sự cố. Thời hạn theo NĐ 331/2026 Điều 31 (72 giờ; thông báo ban đầu sự cố nghiêm trọng 24 giờ) — **CẦN XÁC MINH** (mục 3.2). **ĐVTK:** quy trình. | 16.3.3 | `GD7` "Xử lý cảnh báo an ninh" | CTK |
| `CD3-TC-51` 5.16.2.3 | Quy trình ứng phó phối hợp cơ quan chức năng, chuyên gia, nhà cung cấp; cập nhật ≥ 01 lần/năm. | Q; B | **Base:** `GD7` nêu thao tác ứng phó: thu hồi phiên, khóa tài khoản, thu hồi API key, đặt lại MFA, xoay khóa ký token, kiểm tra toàn vẹn nhật ký, xuất nhật ký làm chứng cứ (`CD3-QL-23`). **ĐVTK:** quy trình, diễn tập. | 7.4.5, 16.4.2 | `GD7`; e2e `GD5-E2E-*` thu hồi phiên, khóa tài khoản | CTK |
| `CD3-TC-52` 5.17.2.1 | Quy trình phát triển an toàn; cập nhật ≥ 01 lần/năm; thuê khoán: hợp đồng, cam kết; nhà phát triển cung cấp mã nguồn, nếu không thì chứng chỉ đánh giá độc lập hoặc pentest và cam kết. | B; Q | **Base:** quy trình `00-nguyen-tac-lam-viec.md`, `lo-trinh.md`; đối chiếu Khung phát triển phần mềm an toàn 1.0 ở `GD6-CAPDO3-01` (**CẦN XÁC MINH**, mục 3.1); mã nguồn đầy đủ (`CD3-QL-12`). **ĐVTK:** hợp đồng, cam kết bên phát triển module nghiệp vụ. | 15.1.1 | Tài liệu đối chiếu khung (`GD6-CAPDO3-01`) | CTK |
| `CD3-TC-53` 5.17.2.2 | Tiếp nhận, xử lý báo cáo lỗ hổng phần mềm, có phương tiện cho bên ngoài; cập nhật ≥ 01 lần/năm. | B; Q | **Base:** `SECURITY.md` ở gốc repo (phiên bản hỗ trợ, báo cáo lỗ hổng riêng tư qua GitHub, thời hạn phản hồi) — `GD2-CI-01` (QD-029, CH-48). **ĐVTK:** kênh cho hệ thống đã triển khai; chuyển lỗ hổng phần base về kênh của base. | 15.1.1 | `SECURITY.md` có mặt; job `repo-settings` xác nhận báo cáo riêng tư đã bật | CTK |
| `CD3-TC-54` 5.17.2.3 | Kiến trúc ứng dụng: kiểm tra đầu vào; đầu ra; chống tấn công phổ biến; kiểm soát lỗi; không lưu bí mật trong mã nguồn. | B | Như `CD3-UD-18`, `-19`, `-20`, `-21`, `CD3-PM-21`. | 2.2.1, 15.3.1, 1.2.4, 16.5.1, 13.3.1 | Như các dòng nêu | CTK |
| `CD3-TC-55` 5.17.2.4 | Kiểm tra, khắc phục lỗ hổng ứng dụng, mã nguồn, thư viện, thành phần bên thứ ba trước vận hành. | B; Q | Như `CD3-QL-14`, `CD3-QL-22`, `CD3-PM-02`. | 15.2.1, 15.1.2 | Như các dòng nêu | CTK |
| `CD3-TC-56` 5.18.2.1 | Chương trình pentest: phê duyệt phạm vi, thời gian, phương pháp, đầu mối; tần suất hằng quý/nửa năm/một năm/đột xuất; hành vi bị cấm. | Q; B | **Base:** kịch bản `GD6-PENTEST-01` làm đầu vào phạm vi phần ứng dụng; compose dựng staging tách production. **ĐVTK:** chương trình, phê duyệt, tần suất. | Không có | Báo cáo `GD6-PENTEST-01` | CTK |
| `CD3-TC-57` 5.18.2.2 | Khắc phục tồn tại phát hiện qua pentest theo phạm vi, ưu tiên. | Q; B | **Base:** phát hiện phần base sửa thành gói `GD6-SUA-*`, phát hành bản vá; chấp nhận rủi ro phải có lý do, chủ dự án duyệt (nghiệm thu `GD6-QUET-01`). **ĐVTK:** phát hiện hạ tầng, module nghiệp vụ. | 15.2.1 | Nhật ký quyết định chấp nhận rủi ro | CTK |
| `CD3-TC-58` 5.18.2.3 | Đánh giá hiệu quả biện pháp sau mỗi lần pentest. | Q; B | **Base:** mỗi phát hiện đã sửa có test tự động tái hiện, chạy trong CI. **ĐVTK:** đánh giá lại. | Không có | Test tái hiện từng gói `GD6-SUA-*` | CTK |

## 9. Hướng dẫn cho đơn vị triển khai — phần ngoài base

Hệ thống tạo từ base **chưa** đạt cấp độ 3 cho tới khi ĐVTK hoàn thành các việc dưới đây và có hồ sơ được phê duyệt. Mã `DV-<số 2 chữ số>` để ĐVTK đánh dấu trong bản sao ma trận (mục 9.6).

### 9.1. Việc bắt buộc trước khi vận hành

| Mã | Việc phải làm | Kiểm tra đạt/không đạt | Dòng ma trận |
|---|---|---|---|
| `DV-01` | Xác định cấp độ theo mục 4; lập Hồ sơ đề xuất cấp độ (mục 9.4), thẩm định, phê duyệt **trước** khi vận hành; ban hành Quy chế bảo đảm an toàn HTTT trước khi Hồ sơ được phê duyệt (TT12 Điều 9 khoản 6, 7). | Có quyết định phê duyệt Hồ sơ và quyết định ban hành Quy chế; ngày ký Quy chế không sau ngày phê duyệt Hồ sơ. | `CD3-QL-01`, `CD3-QL-02` |
| `DV-02` | Khai báo danh sách dải địa chỉ mạng quản trị (dải VPN hoặc vùng quản trị) trong ứng dụng. | Thao tác quản trị từ địa chỉ ngoài danh sách bị từ chối (thử từ máy ngoài dải). | `CD3-UD-09`, `CD3-PM-10` |
| `DV-03` | Sinh mới mọi bí mật (mật khẩu role PostgreSQL ≥ 32 ký tự ngẫu nhiên, Valkey, kho đối tượng, SMTP, SMS, LDAP; chứng thư ký/mã hóa token; khóa Data Protection; khóa `FieldEncryption`; khóa mã hóa bản sao lưu) qua biến môi trường/tệp secret; không dùng giá trị mẫu trong tài liệu. | Compose production khởi động được; tìm chuỗi giá trị mẫu trong cấu hình triển khai không có kết quả. | `CD3-PM-21`, `CD3-MC-01` |
| `DV-04` | Reverse proxy biên: chứng thư TLS tin cậy công khai, chỉ TLS 1.2/1.3, khai báo proxy tin cậy trong cấu hình ứng dụng, chỉ reverse proxy công bố cổng ra ngoài. | Quét TLS biên không cho TLS 1.0/1.1; quét cổng chỉ thấy 443 (và 80 chuyển hướng). | `CD3-MG-01`, `CD3-MG-02`, `CD3-TK-08` |
| `DV-05` | Chứng thư TLS cho kết nối nội bộ (PostgreSQL `SSL Mode=VerifyFull`, Valkey, kho đối tượng, SMTP). Hạ yêu cầu TLS tới PostgreSQL chỉ khi PostgreSQL cùng máy chủ với Api trên mạng Docker nội bộ không định tuyến ra ngoài (CSDL-27), và ghi quyết định vào bản sao ma trận. | Chuỗi kết nối production có `SSL Mode=VerifyFull` hoặc có quyết định hạ được ghi. | `CD3-UD-05` |
| `DV-06` | Chạy lệnh khởi tạo; giao `QuanTriAnNinh` và `QuanTriHeThong` cho **hai người khác nhau**, `KiemToanVien` cho người thứ ba; chỉ định thêm ≥ một người dự phòng giữ `QuanTriAnNinh`; mọi người giữ vai trò quản trị đổi mật khẩu khởi tạo và đăng ký MFA. | Ba vai trò hệ thống gán cho ≥ ba người khác nhau, `QuanTriAnNinh` có ≥ hai người; mọi tài khoản này `DaBatMfa = true`. | `CD3-QL-04`, `CD3-TC-49`, `CD3-TC-22` |
| `DV-07` | Bật `YeuCauMfa` cho mọi vai trò do dự án tạo mà người dùng dùng từ Internet hoặc từ ngoài tổ chức. | Vai trò dùng từ Internet có `YeuCauMfa = true`. | `CD3-TC-22` |
| `DV-08` | Rà soát giá trị an ninh mục 5 (giữ mặc định hoặc chỉnh trong ngưỡng), ghi giá trị áp dụng vào Quy chế. | Giá trị trong Quy chế khớp màn hình chính sách mật khẩu và tham số hệ thống. | Mục 5 |
| `DV-09` | Thu log stdout mọi container về hệ thống nhật ký tập trung, lưu ≥ 92 ngày, giám sát dung lượng; đồng bộ NTP cho mọi máy chủ. | Truy vấn được log Api từ 92 ngày trước (sau khi vận hành đủ 92 ngày; trước đó kiểm tra cấu hình lưu giữ); lệch đồng hồ so với NTP < 1 giây. | `CD3-UD-12`, `CD3-UD-14`, `CD3-QL-21` |
| `DV-10` | Lập lịch sao lưu tự động theo mục 5.6 tới đích tách biệt; cất khóa mã hóa tách khỏi bản sao lưu; khôi phục thử thành công một lần trên môi trường cô lập. | Biên bản khôi phục thử: đăng nhập được, số bản ghi khớp, `KiemTraToanVen` đạt. | `CD3-DL-04`, `CD3-DL-06`, `CD3-TC-32` |
| `DV-11` | Mã hóa đĩa/volume chứa PostgreSQL, Valkey, kho đối tượng, bản sao lưu. | Cấu hình mã hóa đĩa của máy chủ hoặc dịch vụ lưu trữ. | `CD3-DL-02` |
| `DV-12` | Đặt giới hạn kết nối đồng thời của Kestrel và reverse proxy theo năng lực máy chủ; giữ rate limit mặc định hoặc chỉnh theo tải. | Cấu hình có giá trị giới hạn; thử tải vượt ngưỡng nhận 429/503 thay vì sập. | `CD3-UD-11`, `CD3-MG-05` |
| `DV-13` | SMTP qua TLS; SPF, DKIM, DMARC cho tên miền gửi thư. | Thư gửi qua kiểm tra SPF/DKIM/DMARC của máy chủ nhận. | `CD3-TK-09` |
| `DV-14` | Thuê tổ chức được cấp phép đánh giá an toàn hệ thống hoàn chỉnh (base + module nghiệp vụ), khắc phục phát hiện trước nghiệm thu. | Biên bản đánh giá không còn lỗ hổng chưa khắc phục. | `CD3-PM-02`, `CD3-QL-14` |

### 9.2. Hạ tầng (ĐVTK thực hiện, base cung cấp tài liệu/script)

- **Dòng:** các dòng phạm vi H ở mục 6.2–6.4, 6.6 (`CD3-TK-*`, `CD3-MG-*`, `CD3-MC-*`, `CD3-DL-06`) và `CD3-TC-02`–`CD3-TC-08`, `CD3-TC-27`–`CD3-TC-31`, `CD3-TC-36`, `CD3-TC-37`, `CD3-TC-42`, `CD3-TC-44`.
- Vùng mạng tối thiểu 7 vùng: nội bộ, biên, DMZ, máy chủ nội bộ, máy chủ CSDL, không dây (nếu có), quản trị; reverse proxy ở DMZ, Api/Bff ở vùng máy chủ, PostgreSQL ở vùng CSDL (`CD3-TK-01`, `CD3-TC-37`).
- Thiết bị an ninh: tường lửa IPS, tường lửa chống mã độc, WAF, chống DDoS, NAC, DBF (nếu CSDL tập trung), DLP (nếu thuộc diện) — `CD3-TK-02`–`CD3-TK-14`, `CD3-MG-08`, `CD3-MG-09`.
- PostgreSQL: `pg_hba.conf` chỉ cho `scram-sha-256` từ địa chỉ Api, script sao lưu, máy quản trị; cổng 5432 không mở ra ngoài; `log_connections`, `log_disconnections`, `log_statement = 'ddl'` về hệ thống tập trung; vá lỗi; đổi mật khẩu role `postgres`. Base: script tạo role tối thiểu quyền ở `deploy/postgres/` (CSDL-26) — `CD3-TK-05`, `CD3-TC-21`.
- Sao lưu: lịch tự động, 3-2-1, hạ tầng tách biệt, sao lưu HĐH, khôi phục thử khuyến nghị ≥ 01 lần/quý; ĐVTK quyết định tần suất, RPO/RTO, thời gian giữ, WAL liên tục — `CD3-DL-04`–`CD3-DL-06`, `CD3-TK-12`, `CD3-TC-32`–`CD3-TC-35`.
### 9.3. Quản lý (ĐVTK ban hành và thực hiện)

- **Dòng:** các dòng phạm vi Q ở mục 6.1 (`CD3-QL-01`–`CD3-QL-26`), `CD3-TC-01`, `CD3-TC-46`, `CD3-TC-47`, `CD3-TC-56`–`CD3-TC-58`. Quy chế bảo đảm ATTT đáp ứng TT12 PL III mục I, phê duyệt trước Hồ sơ; rà soát 02 năm hoặc khi thay đổi (11930 7.1.1.3); phổ biến, đào tạo hằng năm (11930 7.1.3.2); diễn tập sự cố định kỳ (11930 7.1.5.8 h); quản lý rủi ro: TT12 Điều 9 khoản 3 điểm e (không nêu chu kỳ), 14423 5.1 ≥ 01 lần/năm (CẦN XÁC MINH hiệu lực).

### 9.4. Hồ sơ đề xuất cấp độ

Thành phần (NĐ 85/2016 Điều 15; theo N1 — **CẦN XÁC MINH** nguyên văn):

| Thành phần | Nội dung | Base cung cấp |
|---|---|---|
| Tài liệu mô tả, thuyết minh tổng quan (TT12 Điều 8 khoản 3) | Chủ quản, đơn vị vận hành; phạm vi, quy mô, đối tượng; kiến trúc: mô hình logic, vật lý, danh mục thiết bị, ứng dụng/dịch vụ (tên, vị trí, HĐH, mục đích), quy hoạch vùng mạng và địa chỉ IP nội bộ, công khai. | Sơ đồ logic, danh mục dịch vụ (Api, Bff, PostgreSQL, Valkey, kho đối tượng, ClamAV, reverse proxy), danh sách cổng/luồng mạng (`GD7`). |
| Thiết kế sơ bộ (mới, mở rộng, nâng cấp) / thiết kế thi công đã phê duyệt (đang vận hành) / tài liệu tương đương | Theo hình thức đầu tư (TT12 Điều 8 khoản 1). | `kien-truc-backend.md`, ADR, tài liệu triển khai. |
| Thuyết minh đề xuất cấp độ (TT12 Điều 8 khoản 4) | Danh mục hệ thống, cấp độ đề xuất, căn cứ; loại thông tin, loại hệ thống. | Mục 4; tài liệu phân loại dữ liệu (thông tin xác thực, dữ liệu cá nhân, nhật ký). |
| Thuyết minh phương án bảo đảm ATTT (TT12 Điều 8 khoản 6) | a) đáp ứng yêu cầu quản lý; b) đáp ứng yêu cầu kỹ thuật theo cấp độ. | Ma trận A, B (cột "Cách base đáp ứng"); ĐVTK bổ sung hạ tầng, quản lý (mục 9.1, 9.2). |
| Ý kiến chuyên môn của đơn vị chuyên trách ATTT | Chỉ bắt buộc với cấp độ 4, 5 (NĐ 85/2016 Điều 15). | Không áp dụng cấp độ 3. |

- **Thẩm quyền cấp độ 3** (NĐ 85/2016 Điều 12 khoản 2, theo N1 — **CẦN XÁC MINH**): đơn vị chuyên trách ATTT của chủ quản thẩm định; chủ quản phê duyệt. Đơn vị chuyên trách đồng thời là đơn vị vận hành: chủ quản giao đơn vị trực thuộc khác chủ trì thẩm định hoặc lập Hội đồng thẩm định độc lập (TT12 Điều 6).
- **Thời điểm:** hệ thống mới, mở rộng, nâng cấp phải triển khai đầy đủ phương án đã duyệt và đáp ứng TT12 Điều 9, 10 **trước** khi vận hành (TT12 Điều 9 khoản 6); Hồ sơ nên phê duyệt trước khi phê duyệt báo cáo kinh tế - kỹ thuật/thiết kế cơ sở/kế hoạch thuê dịch vụ/đề cương và dự toán chi tiết (TT12 Điều 15).
- **Nếu áp dụng NĐ 331/2026** (**CẦN XÁC MINH**, CH-28): hồ sơ theo Điều 21 và phương án đáp ứng TCVN 14423:2026 — dùng ma trận C thay ma trận A ở "Thuyết minh phương án bảo đảm ATTT"; hệ thống đầu tư trước 01/7/2026 theo chuyển tiếp Điều 39 (mục 3.2).

### 9.5. Kiểm tra, đánh giá khi vận hành

| Hoạt động | Chu kỳ | Căn cứ |
|---|---|---|
| Kiểm tra, đánh giá ATTT hệ thống cấp độ 3 do tổ chức chuyên môn được cấp phép (hoặc đơn vị chuyên trách được chủ quản giao) thực hiện | Hằng năm | NĐ 85/2016 Điều 20 khoản 2 điểm c; TT12 Điều 11 |
| Nội dung: tuân thủ; hiệu quả biện pháp theo phương án đã duyệt; dò quét mã độc, lỗ hổng, thử nghiệm xâm nhập; đánh giá an toàn mã nguồn phần mềm nội bộ | Mỗi lần đánh giá | TT12 Điều 12 (khoản 3 điểm b) |
| Cập nhật phiên bản base khi có bản vá an ninh | Theo ghi chú phát hành | `CD3-QL-22`, `CD3-TC-24` |
| Rà soát Quy chế/chính sách | 02 năm hoặc khi thay đổi | 11930 7.1.1.3 |

Base hỗ trợ: báo cáo quét, SBOM, kịch bản `GD6-PENTEST-01`, mã nguồn đầy đủ (`CD3-QL-12`), kết quả SAST/analyzer CI, ghi chú phát hành mục "An ninh", tài liệu nâng cấp.

### 9.6. Bản sao ma trận của đơn vị triển khai

1. ĐVTK sao chép tài liệu này vào hồ sơ dự án; **không** sửa bản trong repo base.
2. Dòng phạm vi H hoặc Q: ghi biện pháp thực tế, bằng chứng (tên văn bản, cấu hình, biên bản), trạng thái; dùng "Không áp dụng" kèm lý do khi không áp dụng (ví dụ `CD3-TK-16` khi không có mạng không dây).
3. Dòng phạm vi B: giữ bằng chứng của base (test, báo cáo `GD6-*` của phiên bản đang dùng); bổ sung bằng chứng cho module nghiệp vụ nếu dòng áp dụng (ví dụ `CD3-UD-18`, `CD3-UD-20` áp dụng cho mọi endpoint module nghiệp vụ).
4. Ghi các quyết định base giao ĐVTK: tần suất sao lưu, RPO/RTO, thời gian giữ, nơi lưu ngoài máy chủ, WAL (CSDL-28 mục 5); hạ TLS tới PostgreSQL (CSDL-27); giá trị an ninh áp dụng (mục 5); danh sách địa chỉ mạng quản trị (`DV-02`).
5. Khi nâng cấp base: so sánh mục "An ninh" của ghi chú phát hành với bản sao, cập nhật dòng bị ảnh hưởng.

## 10. Quy tắc duy trì ma trận

- **MT3-01 (BẮT BUỘC) — Mã dòng ổn định.** Mã `CD3-<nhóm>-<số>` đã phát hành không đổi nghĩa, không dùng lại. Yêu cầu bị bỏ giữ nguyên dòng, ghi "Đã loại bỏ — <lý do, văn bản>" ở cột "Cách base đáp ứng", trạng thái "Không áp dụng". Dòng mới nhận số tiếp theo của nhóm. *Kiểm chứng:* script kiểm tra tài liệu (`GD2-KT-01`, cùng test từ điển): mã `CD3-*` duy nhất; so với `main`, không mã nào biến mất.
- **MT3-02 (BẮT BUỘC) — Cập nhật ma trận cùng PR với chức năng an ninh.** PR thêm, sửa, xóa chức năng hoặc cấu hình mà một dòng ma trận trỏ tới (module, permission code, tham số, sự kiện an ninh, compose) phải cập nhật dòng đó. *Kiểm chứng:* reviewer kiểm tra mục ma trận trong checklist PR (`00-nguyen-tac-lam-viec.md` mục 22); PR chạm `deploy/`, DinhDanh, PhanQuyen, NhatKy mà không sửa tệp này phải có câu "Không ảnh hưởng ma trận cấp độ 3" kèm lý do trong mô tả PR.
- **MT3-03 (BẮT BUỘC) — Giá trị mục 5 và test mặc định đi cùng nhau.** Mọi ngưỡng, mặc định ở mục 5 có test so sánh với seed/`appsettings.json`/validator; đổi bảng phải đổi test cùng PR và ngược lại. Gói chốt giá trị mà mục 5 ghi "chốt ở gói triển khai" (ví dụ rate limit mục 5.7) phải thêm dòng vào bảng mục 5 cùng PR. *Kiểm chứng:* test mặc định (ADR-0001 "Kiểm chứng tuân thủ") đọc hằng số kỳ vọng từ một lớp duy nhất có chú thích dẫn chiếu mục 5; reviewer đối chiếu lớp với bảng.
- **MT3-04 (BẮT BUỘC) — Không nới lỏng giá trị an ninh khi chưa duyệt.** Thay đổi làm ngưỡng/mặc định mục 5 yếu hơn (độ dài mật khẩu nhỏ hơn, thời gian không hoạt động dài hơn, số ngày giữ lại ít hơn, tắt tính năng mục 5.8) chỉ hợp nhất khi chủ dự án duyệt và ghi vào nhật ký quyết định (`tien-do.md`). Không bao giờ hạ ngưỡng dưới số liệu văn bản mục 3.1 (ví dụ `SoNgayGiuLai` < 92). *Kiểm chứng:* reviewer đối chiếu diff mục 5 với nhật ký quyết định; validator từ chối giá trị dưới ngưỡng (test ở `CD3-UD-03`, `CD3-UD-14`).
- **MT3-05 (BẮT BUỘC) — Chuyển trạng thái có bằng chứng truy được.** Chỉ chuyển "Đã triển khai" khi cột "Bằng chứng dự kiến" được thay bằng đường dẫn thực (tệp test, cấu hình, tài liệu, báo cáo); chỉ chuyển "Đã kiểm chứng" sau `GD6-ASVS-01`/`GD6-PENTEST-01` không còn phát hiện mở liên quan. Dòng phụ thuộc câu hỏi mở chưa kết luận không chuyển trạng thái. *Kiểm chứng:* script kiểm tra tài liệu: dòng "Đã triển khai"/"Đã kiểm chứng" phải chứa ≥ 1 đường dẫn tồn tại trong repo hoặc tên báo cáo của bản phát hành; reviewer `GD6-CAPDO3-01` kiểm tra từng dòng.
- **MT3-06 (BẮT BUỘC) — Test tự động mang mã dòng ma trận.** Test làm bằng chứng cho một dòng gắn trait (xUnit) hoặc tag (Vitest/Playwright) chứa mã dòng, ví dụ trait `Category` = `CD3-UD-04` (khóa `Category` là quy ước xUnit, không phải thuật ngữ nghiệp vụ). *Kiểm chứng:* lọc test theo trait `Category` bắt đầu `CD3-` trả ≥ 1 test cho mỗi dòng "Đã triển khai" có bằng chứng là test.
- **MT3-07 (BẮT BUỘC) — Thuật ngữ mới đi qua từ điển trước.** Tham số, permission code, `LoaiSuKien`, mã mẫu thông báo cần mà chưa có trong từ điển ghi thành câu hỏi mở (mục 11), không tự đặt tên trong ma trận hay mã. Thêm thành viên `LoaiSuKien` phải cập nhật đồng thời từ điển và dòng ma trận liên quan. *Kiểm chứng:* test từ điển (`GD2-KT-01`) quét định danh trong backtick của tài liệu này; định danh không có trong từ điển và không thuộc danh sách trắng tiếng Anh làm test thất bại.
- **MT3-08 (BẮT BUỘC) — Gỡ "CẦN XÁC MINH" chỉ khi có nguồn.** Gỡ nhãn phải kèm nguồn mới ở mục 3.4 (văn bản chính thức, văn bản trả lời của cơ quan có thẩm quyền hoặc biên bản của tổ chức đánh giá) và cập nhật dòng theo nguồn. *Kiểm chứng:* reviewer kiểm tra mọi dòng bị gỡ nhãn trong diff có mã nguồn `N<số>` mới.
- **MT3-09 (BẮT BUỘC) — Theo dõi thay đổi văn bản nguồn.** Khi văn bản mục 3.1, 3.2 được sửa đổi, thay thế hoặc xác minh hiệu lực: nâng phiên bản tài liệu, cập nhật mục 3 trước rồi từng dòng bị ảnh hưởng, ghi lịch sử (mục 12). *Kiểm chứng:* lịch sử thay đổi có dòng tương ứng với mỗi thay đổi ở mục 3.

## 11. Câu hỏi mở

Câu hỏi của ma trận nằm ở `tien-do.md` mục 4 (CH-28 → CH-48; phương án, đề xuất, kết luận ghi ở đó). Đã kết luận 2026-11-29 (QD-028, QD-029): CH-29, 30, 38, 39, 40, 41, 42, 43, 44, 45, 46, 48; còn mở: CH-28, 31 → 37, 47.

### 11.1. Câu hỏi mở của ma trận

Câu hỏi đăng ký ở `tien-do.md` mục 4 (TDO-07); ma trận chỉ dẫn chiếu (MT3-05). Bảng đổi mã:

| Mã cũ | Mã ở `tien-do.md` | Nội dung |
|---|---|---|
| CH-MT3-01 | CH-28 | Căn cứ pháp lý chính thức |
| CH-MT3-02 | CH-29 | Giới hạn địa chỉ mạng quản trị |
| CH-MT3-03 | CH-30 | Giao diện chính sách sao lưu trong ứng dụng |
| CH-MT3-04 | CH-31 | Thuật ngữ quy tắc loại ký tự mật khẩu |
| CH-MT3-05 | CH-32 | Chu kỳ đổi mật khẩu cho quản trị; hai tham số thời hạn |
| CH-MT3-06 | CH-33 | Tạm khóa tối thiểu 12 giờ |
| CH-MT3-07 | CH-34 | Mẫu thông báo tạm khóa |
| CH-MT3-08 | CH-35 | Thời gian không hoạt động tối đa của phiên quản trị |
| CH-MT3-09 | CH-36 | Quyền cập nhật tham số an ninh |
| CH-MT3-10 | CH-37 | Xung đột `QuanTriHeThong` ↔ `QuanTriAnNinh` |
| CH-MT3-11 | CH-38 | Nhật ký truy cập, nhật ký lỗi ngoài DB ứng dụng |
| CH-MT3-12 | CH-39 | Mức độ quan trọng của nhật ký kiểm toán |
| CH-MT3-13 | CH-40 | Chữ ký số |
| CH-MT3-14 | CH-41 | Vô hiệu hóa tài khoản không hoạt động sau 45 ngày |
| CH-MT3-15 | CH-42 | Hỗ trợ rà soát tài khoản, phân quyền định kỳ |
| CH-MT3-16 | CH-43 | "Giao diện cấu hình hệ thống" cho bí mật |
| CH-MT3-17 | CH-44 | Tách cổng quản trị với cổng dịch vụ |
| CH-MT3-18 | CH-45 | Mở khóa khẩn cấp khi không còn quản trị an ninh đăng nhập được |
| CH-MT3-19 | CH-46 | Bắt buộc MFA cho mọi người dùng |
| CH-MT3-20 | CH-47 | "Tự động vô hiệu hóa tài khoản" khi đăng nhập sai |
| CH-MT3-21 | CH-48 | Kênh tiếp nhận báo cáo lỗ hổng của base |

### 11.2. Đầu vào cho câu hỏi mở của `tien-do.md`

Dòng ma trận phụ thuộc câu hỏi chưa kết luận giữ "Chưa triển khai" (MT3-05).

- **CH-05** (lưu trữ nhật ký quá hạn): văn bản mục 3.1 và 14423 chỉ quy định thời gian lưu **tối thiểu** (03 tháng), không yêu cầu chủ động lưu trữ/hủy khi quá hạn; theo điều kiện đề xuất của CH-05, phương án (A) đủ cấp độ 3. Nhật ký chứa dữ liệu cá nhân (`DiaChiIp`, `chu_the_id`); thời hạn lưu theo Luật Bảo vệ dữ liệu cá nhân 2025 chưa tra — **CẦN XÁC MINH**.
- **CH-13** (phiên): đề xuất mục 5.4 — tồn tại tối đa 12 giờ (ngưỡng 1–24 giờ); đồng thời tối đa 3 (ngưỡng 1–10).
- **CH-04** (yêu cầu của chủ thể dữ liệu cá nhân): ngoài bộ văn bản cấp độ 3 đã đối chiếu; theo Luật Bảo vệ dữ liệu cá nhân 2025, NĐ 13/2023/NĐ-CP; ma trận không đổi đề xuất của CH-04.

## 12. Lịch sử thay đổi

| Phiên bản | Ngày | Nội dung | Người duyệt |
|---|---|---|---|
| 1.0 | 2026-11-29 | Bản đầu: căn cứ, nguồn; giá trị an ninh bắt buộc (nhật ký, mật khẩu, tạm khóa, phiên, phân quyền, sao lưu); ma trận A, B, C; hướng dẫn ĐVTK; MT3-01..09; CH-28..21 | Chờ chủ dự án duyệt |
| 1.1 | 2026-11-29 | Áp QD-028, QD-029 (quản lý dự án theo ủy quyền của chủ dự án): thêm mục 2.5 nguyên tắc base/ĐVTK; giới hạn địa chỉ mạng quản trị (`PhanQuyen.QuyenHan.DanhSachDiaChiQuanTri`); đóng CH-29, 30, 38 → 46, 48; cập nhật các dòng `CD3-UD-09/12/13/17`, `CD3-PM-10/13/15/16/21/22/23`, `CD3-TC-16/18/19/21/22/43/53`, `CD3-DL-04/-QL-22`; thêm permission `PhanQuyen.PhanCongVaiTro.Xuat` | Quản lý dự án theo ủy quyền của chủ dự án |
