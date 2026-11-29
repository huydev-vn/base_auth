# ADR-0001: Phạm vi tuân thủ cấp độ 3 và chọn OWASP ASVS 5.0 Level 2 làm checklist kỹ thuật

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt |
| Ngày | 2026-11-28 |
| Người đề xuất | Agent quản lý (giai đoạn 1) |
| Người duyệt | Chủ dự án |
| Liên quan | Mọi ADR khác dùng ADR này làm ràng buộc; trực tiếp nhất: ADR-0005, ADR-0006, ADR-0012, ADR-0018, ADR-0020; `docs/tuan-thu/ma-tran-cap-do-3.md`; `lo-trinh.md` GD6-ASVS-01, GD6-CAPDO3-01 |

## Bối cảnh

- base_auth là bộ khung cho mọi dự án sau. Các hệ thống tạo từ base sẽ được phân loại và phê duyệt hồ sơ đề xuất cấp độ **3** theo Nghị định 85/2016/NĐ-CP, đáp ứng yêu cầu của Thông tư 12/2022/TT-BTTTT và TCVN 11930:2017.
- Các văn bản trên đặt yêu cầu cho **toàn bộ hệ thống thông tin**: mạng, máy chủ, ứng dụng, dữ liệu, quản lý và vận hành. Base chỉ là phần mềm ứng dụng; nó không kiểm soát được tường lửa, phân vùng mạng, quy trình nhân sự hay phòng máy của đơn vị triển khai.
- Yêu cầu trong văn bản pháp lý mô tả ở mức "phải có chức năng…", không đủ chi tiết để một reviewer kết luận đạt/không đạt cho một đoạn mã. Cần một checklist kỹ thuật được cộng đồng công nhận để chuyển yêu cầu thành tiêu chí kiểm thử.
- Nếu không khoanh phạm vi rõ, có hai rủi ro ngược nhau: (a) base ôm cả việc của hạ tầng (over-engineering, không bao giờ xong); (b) đơn vị triển khai tưởng base đã "đạt cấp độ 3" trong khi phần hạ tầng/quản lý chưa làm.

## Các phương án

### Phương án A — Chỉ bám văn bản pháp lý, không dùng checklist ngoài
- Ưu: không thêm tài liệu nào.
- Nhược: yêu cầu pháp lý quá tổng quát ("có cơ chế xác thực", "có nhật ký"), reviewer không có tiêu chí đạt/không đạt; mỗi agent hiểu một kiểu.

### Phương án B — OWASP ASVS 5.0 Level 1
- Ưu: ít hạng mục, nhanh hoàn thành.
- Nhược: L1 là mức tối thiểu chống tấn công phổ biến, chủ yếu kiểm thử hộp đen; không bao phủ quản lý phiên, nhật ký an ninh, quản lý bí mật, kiểm soát truy cập chi tiết ở mức cấp độ 3 đòi hỏi.

### Phương án C — OWASP ASVS 5.0 Level 2
- Ưu: L2 là mức OWASP khuyến nghị cho ứng dụng xử lý dữ liệu nhạy cảm/nghiệp vụ quan trọng; bao phủ xác thực đa yếu tố, phiên, kiểm soát truy cập, nhật ký, mật mã, cấu hình — khớp nhóm yêu cầu "bảo đảm an toàn ứng dụng" và "bảo đảm an toàn dữ liệu" của cấp độ 3.
- Nhược: số hạng mục lớn; một số hạng mục thuộc hạ tầng phải được đánh dấu "đơn vị triển khai".

### Phương án D — OWASP ASVS 5.0 Level 3
- Ưu: mức cao nhất.
- Nhược: nhiều yêu cầu cần HSM, kiểm soát chuỗi cung ứng mức cao, phân tích mã thủ công sâu — vượt nhu cầu cấp độ 3 và vượt khả năng của một bộ khung dùng chung; trái nguyên tắc không over-engineering.

## Đánh giá

| Tiêu chí | A — Chỉ văn bản pháp lý | B — ASVS 5.0 L1 | C — ASVS 5.0 L2 | D — ASVS 5.0 L3 |
|---|---|---|---|---|
| 1. Đúng | Không đạt: không chuyển được yêu cầu thành tiêu chí kiểm thử | Đạt một phần: thiếu phiên, nhật ký, bí mật ở mức cấp độ 3 đòi hỏi | Đạt: bao phủ nhóm "an toàn ứng dụng", "an toàn dữ liệu" của cấp độ 3 | Đạt, vượt nhu cầu |
| 2. An toàn | Kém: mỗi agent hiểu một kiểu | Trung bình | Tốt | Tốt nhất |
| 3. Nhất quán | Đúng văn bản nhưng không có thước đo chung cho các ADR | Lệch yêu cầu cấp độ 3 (MFA bắt buộc cho quản trị, nhật ký chống sửa đổi) | Đúng quyết định đã chốt ("OWASP ASVS Level 2 làm checklist") | Trái nguyên tắc không over-engineering |
| 4. Kiểm chứng được | Kém | Tốt | Tốt: mỗi yêu cầu có mã, gắn test vào dòng ma trận | Trung bình: nhiều yêu cầu cần kiểm tra thủ công sâu |
| 5. Bảo trì được | Kém | Tốt | Tốt: một chuẩn có phiên bản | Kém: khối lượng duy trì lớn |
| 6. Hiệu năng đủ dùng | Không áp dụng | Không áp dụng | Không áp dụng | Kém: một số biện pháp (HSM, kiểm soát bổ sung) tăng chi phí vận hành |
| 7. Công sức | Thấp | Thấp | Cao | Rất cao |

## Quyết định

Chọn **phương án C**. C thắng A ở tiêu chí 1, 2, 4; thắng B ở tiêu chí 1, 2, 3; thắng D ở tiêu chí 3, 5 (D chỉ hơn C ở tiêu chí 2, nhưng các yêu cầu thêm vượt yêu cầu cấp độ 3 và đòi hạ tầng ngoài phạm vi base). Các điểm cụ thể:

1. **Phiên bản checklist:** OWASP ASVS **5.0.0** (phiên bản ổn định hiện hành), **Level 2**. Nâng phiên bản ASVS phải qua một ADR mới thay thế ADR này.
2. **Phạm vi base chịu trách nhiệm:** các yêu cầu cấp độ 3 thuộc tầng ứng dụng và dữ liệu do ứng dụng quản lý: xác thực, quản lý phiên, phân quyền, nhật ký an ninh và kiểm toán, bảo vệ dữ liệu cá nhân, kiểm tra đầu vào, xử lý lỗi, cấu hình an toàn mặc định của ứng dụng, quét malware tệp tải lên, cơ chế hỗ trợ sao lưu/khôi phục dữ liệu ứng dụng.
3. **Phạm vi ngoài base (đơn vị triển khai chịu trách nhiệm):** mạng, tường lửa, phân vùng, TLS ở biên, hệ điều hành máy chủ, PostgreSQL/Redis/kho đối tượng ở mức vận hành (vá lỗi, mã hóa đĩa, giám sát), SIEM, quy trình quản lý, nhân sự, ứng cứu sự cố. Base **phải** cung cấp tài liệu đối chiếu nêu rõ từng yêu cầu thuộc bên nào và base cung cấp gì để hỗ trợ (script, cấu hình mẫu, hướng dẫn).
4. **Hai ma trận bắt buộc** (do nhóm soạn ma trận viết, ADR này chỉ quy định phải có và nội dung tối thiểu):
   - Ma trận đáp ứng cấp độ 3: mỗi dòng là một yêu cầu của TT 12/2022/TCVN 11930:2017, có cột "Bên chịu trách nhiệm" (base / đơn vị triển khai / cả hai), "Cách base đáp ứng", "Bằng chứng" (tên test, cấu hình, tài liệu).
   - Ma trận ASVS 5.0 L2: mỗi yêu cầu L1+L2 có trạng thái (Đáp ứng / Không áp dụng kèm lý do / Thuộc đơn vị triển khai) và bằng chứng kiểm chứng.
5. **Quy tắc "mặc định an toàn":** mọi tính năng an ninh mà một dự án có thể tắt phải được **bật mặc định**; muốn tắt phải đổi cấu hình tường minh và tài liệu ma trận phải ghi hệ quả của việc tắt.
6. **Văn bản pháp lý tham chiếu** được ghi trong ma trận kèm ngày hiệu lực; khi văn bản bị thay thế (ví dụ do sắp xếp lại bộ quản lý ngành hoặc văn bản hướng dẫn luật mới), ma trận được cập nhật mà không cần đổi ADR này, trừ khi yêu cầu kỹ thuật thay đổi.

## Hệ quả

### Tích cực
- Reviewer có tiêu chí kiểm chứng cụ thể (mã yêu cầu ASVS) cho mỗi tính năng an ninh.
- Ranh giới trách nhiệm rõ, đơn vị triển khai biết chính xác phần việc còn lại khi lập hồ sơ cấp độ.
- Các ADR công nghệ khác có thước đo chung để so sánh phương án.

### Tiêu cực
- Phải duy trì hai ma trận song song với mã nguồn; mỗi tính năng an ninh mới phải cập nhật ma trận trong cùng PR.
- Một số yêu cầu L2 làm tăng khối lượng (ví dụ chống dùng lại OTP, kiểm tra mật khẩu bị lộ) — chấp nhận vì là yêu cầu của mức đã chọn.
- ASVS là chuẩn quốc tế, không thay thế được việc đánh giá theo văn bản Việt Nam; vẫn cần ma trận cấp độ 3 riêng.

### Rủi ro còn lại và biện pháp giảm thiểu
- Đơn vị triển khai hiểu nhầm "base đạt cấp độ 3" là "hệ thống đạt cấp độ 3": ma trận cấp độ 3 ghi rõ cột phạm vi cho từng yêu cầu; tài liệu triển khai nêu danh sách việc thuộc đơn vị.
- Văn bản pháp lý thay đổi (khung pháp lý năm 2026 đang được xác minh — ma trận mục 3.2): ma trận cập nhật theo QĐ 6; yêu cầu kỹ thuật mới thì viết ADR thay thế.
- ASVS phát hành phiên bản mới: giữ 5.0.0 cho tới khi có ADR thay thế (QĐ 1).

### Việc phải làm thêm
- Ma trận cấp độ 3 (`docs/tuan-thu/ma-tran-cap-do-3.md`) và ma trận ASVS 5.0 L2 hoàn thiện theo QĐ 4; ma trận ASVS chưa có tệp tại ngày của ADR này.
- Checklist PR thêm mục cập nhật ma trận (mục Kiểm chứng).

### Dòng ma trận tuân thủ bị ảnh hưởng
- Toàn bộ ma trận cấp độ 3 và ma trận ASVS: ADR này quy định sự tồn tại, cấu trúc tối thiểu và phạm vi của chúng.

## Kiểm chứng

- Trước khi kết thúc giai đoạn 6 (hardening), mọi dòng của ma trận ASVS L2 có trạng thái khác rỗng; dòng "Đáp ứng" có ít nhất một bằng chứng truy được (tên test tự động hoặc tệp cấu hình).
- Checklist PR có mục: "PR này thêm/đổi tính năng an ninh? Nếu có, đã cập nhật dòng ma trận tương ứng" — reviewer từ chối PR thiếu cập nhật.
- Mọi cấu hình an ninh có thể tắt được liệt kê trong ma trận cấp độ 3 kèm giá trị mặc định; test cấu hình kiểm tra giá trị mặc định trong `appsettings.json` của host đúng bằng giá trị ghi trong ma trận.

## Ranh giới với rules

ADR này quyết định **mức chuẩn và phạm vi**. Danh sách yêu cầu chi tiết, cách đáp ứng và bằng chứng nằm trong hai ma trận; cách viết mã an toàn nằm trong rules bảo mật.
