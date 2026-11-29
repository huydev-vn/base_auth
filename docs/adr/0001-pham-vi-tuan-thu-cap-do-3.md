# ADR-0001: Phạm vi tuân thủ cấp độ 3 và chọn OWASP ASVS 5.0 Level 2 làm checklist kỹ thuật

- Trạng thái: Đề xuất — chờ chủ dự án duyệt (2026-11-28)
- Liên quan: ADR-0005, 0006, 0012, 0018, 0020; `docs/tuan-thu/ma-tran-cap-do-3.md`; `lo-trinh.md` GD6-ASVS-01, GD6-CAPDO3-01

## Bối cảnh

- Hệ thống tạo từ base phải đáp ứng cấp độ 3 theo NĐ 85/2016, TT 12/2022/TT-BTTTT, TCVN 11930:2017. Các văn bản đặt yêu cầu cho toàn hệ thống (mạng, máy chủ, ứng dụng, dữ liệu, quản lý); base chỉ là phần ứng dụng.
- Yêu cầu pháp lý quá tổng quát để reviewer kết luận đạt/không đạt; cần checklist kỹ thuật có mã.

## Phương án đã xét

- A. Chỉ văn bản pháp lý: loại, không có tiêu chí kiểm thử.
- B. ASVS 5.0 L1: loại, thiếu phiên, nhật ký, bí mật ở mức cấp độ 3.
- C. ASVS 5.0 L2: chọn, bao phủ nhóm an toàn ứng dụng và dữ liệu của cấp độ 3.
- D. ASVS 5.0 L3: loại, cần HSM và kiểm soát chuỗi cung ứng vượt nhu cầu và phạm vi base.

## Quyết định

Chọn **C**.

1. Checklist: OWASP ASVS **5.0.0**, **Level 2**. Nâng phiên bản phải qua ADR mới thay thế ADR này.
2. Base chịu trách nhiệm tầng ứng dụng và dữ liệu do ứng dụng quản lý: xác thực, quản lý phiên, phân quyền, nhật ký an ninh và kiểm toán, bảo vệ dữ liệu cá nhân, kiểm tra đầu vào, xử lý lỗi, cấu hình an toàn mặc định, quét malware tệp tải lên, cơ chế hỗ trợ sao lưu/khôi phục dữ liệu ứng dụng.
3. Đơn vị triển khai chịu trách nhiệm: mạng, tường lửa, phân vùng, TLS ở biên, hệ điều hành, PostgreSQL/Valkey/kho đối tượng ở mức vận hành (vá lỗi, mã hóa đĩa, giám sát), SIEM, quy trình quản lý, nhân sự, ứng cứu sự cố. Base **phải** có tài liệu đối chiếu nêu từng yêu cầu thuộc bên nào và base cung cấp gì (script, cấu hình mẫu, hướng dẫn).
4. Hai ma trận bắt buộc:
   - Ma trận cấp độ 3: mỗi dòng là một yêu cầu TT 12/2022/TCVN 11930:2017, có cột "Bên chịu trách nhiệm" (base / đơn vị triển khai / cả hai), "Cách base đáp ứng", "Bằng chứng" (tên test, cấu hình, tài liệu).
   - Ma trận ASVS 5.0 L2: mỗi yêu cầu L1+L2 có trạng thái (Đáp ứng / Không áp dụng kèm lý do / Thuộc đơn vị triển khai) và bằng chứng.
5. Mặc định an toàn: mọi tính năng an ninh có thể tắt phải **bật mặc định**; tắt phải đổi cấu hình tường minh và ma trận ghi hệ quả.
6. Văn bản pháp lý được ghi trong ma trận kèm ngày hiệu lực; văn bản bị thay thế thì cập nhật ma trận, không đổi ADR trừ khi yêu cầu kỹ thuật đổi.

## Hệ quả

- Mỗi tính năng an ninh mới cập nhật ma trận trong cùng PR.
- Cần ma trận cấp độ 3 riêng; ASVS không thay thế đánh giá theo văn bản Việt Nam.
- Rủi ro hiểu nhầm "base đạt" là "hệ thống đạt": cột phạm vi trong ma trận và danh sách việc của đơn vị trong tài liệu triển khai.
- Việc thêm: ma trận cấp độ 3 đã có tệp; ma trận ASVS lập ở `GD6-ASVS-01` (`docs/tuan-thu/ma-tran-asvs-l2.md`, tạo ở gói đó); thêm mục cập nhật ma trận vào checklist PR.
- Ảnh hưởng: toàn bộ ma trận cấp độ 3 và ASVS.

## Kiểm chứng

- Trước khi kết thúc giai đoạn 6, mọi dòng ma trận ASVS L2 có trạng thái khác rỗng; dòng "Đáp ứng" có ít nhất một bằng chứng truy được (test tự động hoặc tệp cấu hình).
- Checklist PR: "PR thêm/đổi tính năng an ninh? Đã cập nhật dòng ma trận?"; reviewer từ chối PR thiếu.
- Mọi cấu hình an ninh tắt được có trong ma trận cấp độ 3 kèm giá trị mặc định; test kiểm tra giá trị mặc định trong `appsettings.json` của host đúng ma trận.

## Ranh giới với rules

ADR quyết định mức chuẩn và phạm vi; yêu cầu chi tiết nằm trong hai ma trận; cách viết mã an toàn nằm trong rules bảo mật.
