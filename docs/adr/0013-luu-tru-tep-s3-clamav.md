# ADR-0013: Lưu trữ tệp qua giao diện S3 (AWSSDK.S3), máy chủ tham chiếu SeaweedFS thay MinIO, quét malware bằng ClamAV qua clamd

| Thuộc tính | Giá trị |
|---|---|
| Trạng thái | Đề xuất — chờ chủ dự án duyệt (QĐ 3 lệch quyết định đã chốt "MinIO", cần duyệt riêng) |
| Ngày | 2026-11-29 |
| Người đề xuất | Agent viết ADR (giai đoạn 1) |
| Người duyệt | Chủ dự án (chưa duyệt) |
| Liên quan | ADR-0002, ADR-0007, ADR-0010, ADR-0011, ADR-0018, ADR-0019; `lo-trinh.md` GD3-TEPTIN-01, GD3-TEPTIN-02, GD2-KHUNG-02, GD2-TK-01; `kien-truc-backend.md` KTB-BFF-02; `dat-ten.md` DT-TK-01, DT-TK-04; `tu-dien-thuat-ngu.md` mục 3.8; câu hỏi mở CH-06 |

## Bối cảnh

- Quyết định đã chốt: module TepTin lưu tệp trên "MinIO/S3", quét bằng ClamAV; dev dùng container MinIO (KTB-BFF-02, DT-TK-01 dùng tên service `minio`).
- **Tình trạng MinIO tra ngày 2026-11-29:** kho `minio/minio` trên GitHub ở trạng thái **archived** (chỉ đọc), giấy phép `AGPL-3.0`, bản phát hành cuối `RELEASE.2025-10-15T17-29-55Z` (2025-10-16). Theo các nguồn tin công khai, từ tháng 10/2025 MinIO ngừng phát hành image Docker và bản nhị phân cho bản Community, tháng 12/2025 chuyển sang chế độ bảo trì, sau đó lưu trữ kho; đã có CVE công bố cho bản Community cuối cùng mà không có bản vá chính thức. Dùng một máy chủ không còn được vá trong bộ khung cấp độ 3 trái tiêu chí 2; tự build image từ mã nguồn đã lưu trữ cũng không giải quyết việc không có bản vá.
- Tra cứu 2026-11-29 các phương án thay thế: `seaweedfs/seaweedfs` — không archived, `Apache-2.0`, bản 4.55 (2026-11-23), có cổng S3; ClamAV (`Cisco-Talos/clamav`) — `GPL-2.0`, bản 1.5.5 (2026-11-18), chạy tiến trình riêng nên thuộc ADR-0007 QĐ 5. Thư viện: `AWSSDK.S3` 4.1.2.1 (2026-11-24, `Apache-2.0`, do AWS duy trì); `Minio` (SDK .NET) 7.0.0 (2025-11-05, `Apache-2.0`, của công ty đã ngừng bản Community); `nClam` 9.0.0 (2024-02-13, `Apache-2.0`).
- Yêu cầu chức năng (GD3-TEPTIN-01): tải lên dạng stream có giới hạn kích thước, xác minh loại nội dung bằng chữ ký, `ObjectKey` do hệ thống sinh, `Hash` SHA-256, quét bất đồng bộ, cách ly tệp `CoMalware` sang bucket cách ly, chỉ tải xuống tệp `AnToan`.
- Ràng buộc: ASVS 5.0 V5 (File Handling); cấp độ 3 yêu cầu phòng chống mã độc; ADR-0001 QĐ 3: cấu hình kho đối tượng ở mức vận hành (mã hóa đĩa, vá) là của đơn vị triển khai.

## Các phương án

Quyết định gồm ba lựa chọn độc lập về kỹ thuật nhưng cùng một chủ đề; mỗi lựa chọn có phương án riêng.

### Lựa chọn 1 — Giao diện ứng dụng với kho đối tượng
- **1A — Giao thức S3 qua `AWSSDK.S3` (chọn).** Ưu: chuẩn thực tế, chạy với mọi máy chủ tương thích S3 (SeaweedFS, Ceph RGW, dịch vụ đám mây, MinIO nếu đơn vị đã có); SDK do AWS duy trì. Nhược: SDK lớn; dòng 4.x mặc định gửi checksum mở rộng mà một số máy chủ tương thích S3 không hỗ trợ — phải cấu hình chỉ tính checksum khi bắt buộc và dùng địa chỉ kiểu đường dẫn (path-style).
- **1B — SDK `Minio`.** Ưu: API gọn, quen với người dùng MinIO. Nhược: chủ sở hữu đã ngừng sản phẩm Community, tương lai SDK không chắc chắn.
- **1C — Lưu tệp trên hệ thống tệp (volume Docker).** Ưu: không cần dịch vụ thêm. Nhược: nhiều bản sao Api không dùng chung được nếu không có hệ thống tệp mạng; sao lưu và cách ly phải tự làm; trái quyết định đã chốt (S3).

### Lựa chọn 2 — Máy chủ S3 tham chiếu cho dev, test, compose
- **2A — MinIO (theo quyết định đã chốt).** Ưu: phổ biến nhất, có console, nhiều tài liệu. Nhược: kho đã archived, không còn image chính thức, không có bản vá cho CVE đã công bố; `AGPL-3.0`.
- **2B — SeaweedFS (chọn).** Ưu: `Apache-2.0`, phát hành đều (4.55 ngày 2026-11-23), image chính thức, có cổng S3 hỗ trợ các thao tác base cần (đặt, lấy dạng stream, sao chép giữa bucket, xóa, đọc siêu dữ liệu, multipart). Nhược: cổng S3 không phủ toàn bộ API S3; kiến trúc nhiều thành phần (master, volume, filer) khi chạy phân tán, dù có chế độ một tiến trình cho triển khai nhỏ.
- **2C — Garage.** Ưu: gọn, thiết kế cho cụm nhỏ tự host. Nhược: `AGPL-3.0`; phủ API S3 hẹp hơn.
- **2D — RustFS.** Ưu: `Apache-2.0`, tương thích S3 cao. Nhược: dự án mới, các đánh giá công khai khuyên chưa dùng cho dữ liệu không được phép mất.
- **2E — Ceph RGW.** Ưu: trưởng thành nhất, quy mô lớn. Nhược: vận hành nặng, vượt nhu cầu single-tenant nhỏ.

### Lựa chọn 3 — Quét malware
- **3A — ClamAV daemon (clamd) container riêng, ứng dụng gửi nội dung qua lệnh `INSTREAM` trên TCP bằng client tự viết trong `TepTin.Infrastructure` (chọn).** Ưu: ClamAV là phần mềm diệt mã độc mã nguồn mở duy nhất được duy trì tích cực; giao thức `INSTREAM` đơn giản, ổn định nhiều năm; client tự viết đọc trực tiếp từ stream S3, không phụ thuộc thư viện ít bảo trì. Nhược: base giữ mã client (khoảng một lớp) và bộ test tích hợp với container ClamAV.
- **3B — ClamAV qua thư viện `nClam`.** Ưu: không phải viết client. Nhược: bản phát hành cuối 2024-02-13, không đạt "còn được bảo trì" (NTLV-CAM-12).
- **3C — Dịch vụ quét thương mại/đám mây.** Ưu: tỉ lệ phát hiện cao hơn. Nhược: gửi tệp của đơn vị ra ngoài (dữ liệu cá nhân), chi phí, giấy phép; ngoài phạm vi base — đơn vị có thể thêm qua cùng interface quét.

## Đánh giá

| Tiêu chí | 1A S3 + AWSSDK | 1B SDK Minio | 1C Tệp cục bộ | 2A MinIO | 2B SeaweedFS | 2C Garage | 2D RustFS | 2E Ceph | 3A clamd tự viết client | 3B nClam |
|---|---|---|---|---|---|---|---|---|---|---|
| 1. Đúng | Đạt | Đạt | Không đạt nhiều bản sao | Đạt | Đạt | Đạt | Đạt | Đạt | Đạt | Đạt |
| 2. An toàn | Tốt | Trung bình | Kém | Kém: không bản vá | Tốt | Tốt | Trung bình: chưa trưởng thành | Tốt | Tốt | Trung bình |
| 3. Nhất quán | Tốt (S3 đã chốt) | Tốt | Trái quyết định | Đúng chữ quyết định | Lệch tên, đúng "S3" | Lệch tên | Lệch tên | Lệch tên | Đúng ClamAV | Đúng ClamAV |
| 4. Kiểm chứng được | Tốt: Testcontainers | Tốt | Tốt | Kém: image không chính thức | Tốt: image chính thức | Tốt | Tốt | Trung bình: container nặng | Tốt: container ClamAV + EICAR | Tốt |
| 5. Bảo trì được | Tốt | Kém | Kém | Kém | Tốt | Tốt | Trung bình | Kém cho đơn vị nhỏ | Tốt: giao thức ổn định | Kém |
| 6. Hiệu năng đủ dùng | Tốt | Tốt | Tốt | Tốt | Tốt | Tốt | Tốt | Thừa | Đủ | Đủ |
| 7. Công sức | Trung bình | Trung bình | Thấp | Thấp | Trung bình | Trung bình | Trung bình | Cao | Trung bình | Thấp |
| Giấy phép (SPDX) | `Apache-2.0` | `Apache-2.0` | Không áp dụng | `AGPL-3.0` | `Apache-2.0` | `AGPL-3.0` | `Apache-2.0` | `LGPL-2.1`/`LGPL-3.0` | `GPL-2.0` (máy chủ, tiến trình riêng) | `Apache-2.0` |
| Bảo trì (tra 2026-11-29) | 4.1.2.1, 2026-11-24 | 7.0.0, 2025-11-05 | Không áp dụng | Archived; bản cuối 2025-10-16 | 4.55, 2026-11-23 | Không tra (bị loại ở tiêu chí 3, 5 so với 2B) | Không tra (bị loại ở tiêu chí 2) | Không tra (bị loại ở tiêu chí 5) | ClamAV 1.5.5, 2026-11-18 | 9.0.0, 2024-02-13 |
| Hỗ trợ .NET 10 / Linux | Có | Có | Có | Có | Có | Có | Có | Có | Có | Có |
| Lỗ hổng đã biết | Không có cảnh báo tại ngày tra cứu | Không có cảnh báo | Không áp dụng | Có CVE công bố chưa vá chính thức | Không có cảnh báo đã biết tại ngày tra cứu; kiểm bằng quét image ở CI | Không đánh giá | Không đánh giá | Không đánh giá | Theo bản vá ClamAV; image cập nhật chữ ký hằng ngày | Không có cảnh báo |

## Quyết định

Chọn **1A + 2B + 3A**. 1A thắng 1B ở tiêu chí 2, 5 và thắng 1C ở tiêu chí 1, 3. 2B thắng 2A ở tiêu chí 2, 4, 5 — 2A chỉ hơn ở "đúng chữ" quyết định đã chốt (tiêu chí 3), nhưng tiêu chí 2 đứng trước; đây là lệch quyết định đã chốt theo NTLV-GP-03 mục 6, chỉ có hiệu lực khi chủ dự án duyệt. 3A thắng 3B ở tiêu chí 2, 5.

1. **Ứng dụng chỉ phụ thuộc giao thức S3.** Interface lưu trữ đối tượng khai báo trong `BaseAuth.Modules.TepTin.Application`, cài đặt bằng `AWSSDK.S3` trong `BaseAuth.Modules.TepTin.Infrastructure`, cấu hình địa chỉ kiểu đường dẫn và chỉ tính checksum khi bắt buộc. Module khác không chạm kho đối tượng; họ dùng TepTin qua `Contracts`.
2. **Hai bucket**: bucket chính và bucket cách ly, tên cấu hình qua Options của TepTin; cả hai riêng tư, không có chính sách đọc công khai. Ghi `Bucket` và `ObjectKey` vào `tep_tin.tep`.
3. **Máy chủ S3 tham chiếu** cho AppHost dev, Testcontainers và `deploy/compose.yaml` là **SeaweedFS** (chế độ một tiến trình, phiên bản ghim ở GD2), thay MinIO. Đơn vị triển khai được dùng bất kỳ dịch vụ tương thích S3 nào vượt qua bộ test tương thích của base (QĐ 8). Tên service/tài nguyên `minio` trong DT-TK-01 và KTB-BFF-02 phải đổi sang một tên vai trò không gắn sản phẩm — tên do chủ từ điển/`dat-ten.md` chốt (câu hỏi mở).
4. **Không cấp URL ký sẵn (presigned URL) cho trình duyệt.** Tải lên và tải xuống đi qua Api (qua BFF), kiểm quyền mỗi lần truy cập; kho đối tượng không lộ ra mạng ngoài.
5. **Quét**: ClamAV `clamd` là container riêng; client tự viết trong `TepTin.Infrastructure` dùng lệnh `INSTREAM` qua TCP, đọc nội dung từ S3 theo stream, có thời gian chờ; quét bất đồng bộ sau tải lên (job/integration event theo ADR-0010, ADR-0011). Kết quả theo `TrangThaiQuet`: `AnToan`; `CoMalware` → `CachLy` (sao chép sang bucket cách ly rồi xóa ở bucket chính), sự kiện an ninh `TepCoMalware`; `LoiQuet` → quét lại theo lịch. Chỉ `AnToan` được tải xuống.
6. **Giới hạn kích thước** của TepTin không được lớn hơn giới hạn stream của `clamd` (`StreamMaxLength`); host kiểm tra cấu hình khi khởi động và tài liệu triển khai ghi giá trị `clamd.conf` tương ứng. Tệp vượt giới hạn quét bị coi là `LoiQuet`, không bao giờ thành `AnToan` mà không được quét.
7. **Mã hóa khi lưu** ở kho đối tượng là trách nhiệm đơn vị triển khai (ADR-0001 QĐ 3), ghi trong ma trận; base không tự mã hóa nội dung tệp ở tầng ứng dụng.
8. **Bộ test tương thích S3** trong `BaseAuth.Api.IntegrationTests` chạy mọi thao tác base dùng (đặt dạng stream, lấy dạng stream, đọc siêu dữ liệu, sao chép giữa bucket, xóa, multipart) trên máy chủ tham chiếu; đơn vị muốn dùng máy chủ khác chạy lại bộ test này với địa chỉ của họ.

## Hệ quả

### Tích cực
- Không phụ thuộc sản phẩm đã ngừng bảo trì; đơn vị triển khai tự do chọn kho tương thích S3.
- Tệp chưa quét hoặc có malware không bao giờ tới người dùng; kho đối tượng không lộ ra ngoài.

### Tiêu cực
- Lệch chữ quyết định đã chốt; phải sửa DT-TK-01, KTB-BFF-02, `lo-trinh.md` (GD2-KHUNG-02, GD2-TK-01, GD3-TEPTIN-01, gói sao lưu dùng `mc mirror`) và từ điển (định nghĩa `Tep`, module TepTin nhắc "MinIO/S3") sau khi duyệt.
- Tải xuống đi qua Api tốn băng thông và kết nối của Api so với URL ký sẵn.
- Base giữ mã client clamd.

### Rủi ro còn lại và biện pháp giảm thiểu
- Máy chủ S3 khác hành xử lệch chuẩn: bộ test tương thích QĐ 8.
- ClamAV bỏ sót mã độc mới: chấp nhận (không có công cụ mở nào phát hiện 100%); chữ ký cập nhật hằng ngày bằng `freshclam` trong image chính thức; `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff` giảm thiệt hại khi tải xuống.
- Quét chậm khi tải nhiều: hàng đợi qua outbox/job, giới hạn song song; tệp ở trạng thái `ChuaQuet` không tải xuống được trong lúc chờ.
- Lệ thuộc SeaweedFS về sau: QĐ 1 giữ ứng dụng độc lập với sản phẩm; đổi máy chủ tham chiếu chỉ là đổi image và chạy lại bộ test QĐ 8.

### Việc phải làm thêm
- Chủ dự án duyệt QĐ 3 và chốt tên service/tài nguyên thay `minio`.
- Script sao lưu kho đối tượng không dùng `mc` của MinIO; công cụ sao chép tương thích S3 có giấy phép theo ADR-0007 chọn ở gói sao lưu.
- Kết luận CH-06 (kiểm quyền truy cập đối tượng sở hữu khi tải xuống).

### Dòng ma trận tuân thủ bị ảnh hưởng
- ASVS 5.0 V5 (File Handling): giới hạn kích thước, xác minh loại, tên tệp do hệ thống sinh, quét malware, không phục vụ tệp như nội dung thực thi.
- Ma trận cấp độ 3: phòng chống phần mềm độc hại; bảo vệ dữ liệu lưu trữ (phần mã hóa khi lưu thuộc đơn vị triển khai).

## Kiểm chứng

- Tự động: integration test với container ClamAV và máy chủ S3 tham chiếu — tệp EICAR thành `CoMalware`, nằm ở bucket cách ly, tải xuống trả `404`, nhật ký an ninh có `TepCoMalware`; tệp sạch thành `AnToan` và tải xuống được; dừng container ClamAV thì tệp thành `LoiQuet` và không tải xuống được.
- Tự động: bộ test tương thích S3 (QĐ 8).
- Tự động: test kiến trúc — chỉ `BaseAuth.Modules.TepTin.Infrastructure` tham chiếu `AWSSDK.S3`; không project nào tham chiếu `Minio` hay `nClam`; không có lời gọi tạo URL ký sẵn (BannedApiAnalyzers cấm phương thức tạo presigned URL của `AWSSDK.S3`).
- Tự động: test khởi động — cấu hình kích thước tối đa lớn hơn giới hạn stream clamd đã khai báo thì host dừng với lỗi cấu hình.
- Thủ công: reviewer kiểm `deploy/compose.yaml` không công bố cổng của kho đối tượng ra máy chủ — đạt khi service kho đối tượng không có khóa `ports`.

## Ranh giới với rules

ADR này quyết định **giao thức, thư viện, máy chủ tham chiếu, cơ chế quét và các bảo đảm an toàn chính**. Endpoint, permission code, quy tắc làm sạch tên tệp, danh sách loại nội dung cho phép, tác vụ dọn dẹp nằm ở gói GD3-TEPTIN-01, GD3-TEPTIN-02 và quy tắc module TepTin; tên service/tài nguyên ở `dat-ten.md` DT-TK-01, DT-KHAC-06.
