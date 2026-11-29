# ADR-0013: Lưu trữ tệp qua S3 (AWSSDK.S3), máy chủ tham chiếu SeaweedFS thay MinIO, quét malware ClamAV qua clamd

## Trạng thái
Đã chấp nhận — quản lý dự án theo ủy quyền của chủ dự án, 2026-11-29 (QD-025). QĐ 3 thay quyết định đã chốt ban đầu "MinIO" (giấy phép `AGPL-3.0`, ngừng phát hành bản cộng đồng). Liên quan: ADR-0002, 0007, 0010, 0011, 0018, 0019; `lo-trinh.md` GD3-TEPTIN-01, GD3-TEPTIN-02, GD2-KHUNG-02, GD2-TK-01; KTB-BFF-02; DT-TK-01, DT-TK-04; `tu-dien-thuat-ngu.md` mục 3.8; CH-06.

## Bối cảnh
- Module TepTin lưu tệp "MinIO/S3" theo quyết định ban đầu, quét ClamAV (KTB-BFF-02, DT-TK-01 từng dùng tên service `minio`, nay `kho-doi-tuong`).
- Tra 2026-11-29: `minio/minio` archived, `AGPL-3.0`, bản cuối `RELEASE.2025-10-15T17-29-55Z`, ngừng image/binary Community, CVE chưa vá — trái cấp độ 3.
- Thay thế: SeaweedFS 4.55 (`Apache-2.0`, có cổng S3); ClamAV 1.5.5 (`GPL-2.0`, tiến trình riêng, ADR-0007 QĐ 5); `AWSSDK.S3` 4.1.2.1 (`Apache-2.0`); `nClam` 9.0.0 (2024-02-13).
- Yêu cầu GD3-TEPTIN-01: tải lên stream có giới hạn, xác minh loại bằng chữ ký, `ObjectKey` hệ thống sinh, `Hash` SHA-256, quét bất đồng bộ, cách ly `CoMalware`, chỉ tải xuống `AnToan`. ASVS 5.0 V5.

## Phương án đã xét
- 1A — S3 qua `AWSSDK.S3` (chọn); 1B — SDK `Minio`: ngừng Community; 1C — volume: không dùng chung giữa nhiều bản sao.
- 2A — MinIO: archived, không bản vá, `AGPL-3.0`; 2B — SeaweedFS (chọn); 2C — Garage: `AGPL-3.0`; 2D — RustFS: quá mới; 2E — Ceph RGW: quá nặng.
- 3A — clamd riêng, `INSTREAM` qua TCP, client tự viết trong `TepTin.Infrastructure` (chọn); 3B — `nClam`: không đạt NTLV-CAM-12; 3C — dịch vụ ngoài: đơn vị thêm qua interface quét.
- Kết luận: 1A, 2B, 3A thắng ở an toàn, bảo trì, kiểm chứng.

## Quyết định
1. **Ứng dụng chỉ phụ thuộc giao thức S3.** Interface ở `BaseAuth.Modules.TepTin.Application`, cài bằng `AWSSDK.S3` ở `TepTin.Infrastructure`, path-style, chỉ tính checksum khi bắt buộc. Module khác dùng TepTin qua `Contracts`.
2. **Hai bucket** (chính, cách ly), tên qua Options TepTin, riêng tư, không chính sách đọc công khai. Ghi `Bucket`, `ObjectKey` vào `tep_tin.tep`.
3. **Máy chủ S3 tham chiếu** cho AppHost dev, Testcontainers, `deploy/compose.yaml` là **SeaweedFS** (một tiến trình, ghim phiên bản ở GD2). Đơn vị triển khai được dùng dịch vụ tương thích S3 vượt qua bộ test QĐ 8. Tên service/tài nguyên là `kho-doi-tuong` (compose service, Aspire, DT-KHAC-06, DT-TK-01, KTB-BFF-02), không dùng `minio`, `seaweedfs`. Testcontainers dùng image SeaweedFS. **Cấm MinIO** mọi hình thức (image, SDK `Minio`, công cụ `mc`): `AGPL-3.0`, ngừng phát hành bản cộng đồng.
4. **Cấm presigned URL cho trình duyệt.** Tải lên/xuống qua Api (BFF), kiểm quyền mỗi lần; kho đối tượng không lộ ra mạng ngoài.
5. **Quét**: `clamd` container riêng; client `INSTREAM` qua TCP đọc stream từ S3, có thời gian chờ; quét bất đồng bộ sau tải lên (ADR-0010, 0011). `TrangThaiQuet`: `AnToan`; `CoMalware` → `CachLy` (sao chép sang bucket cách ly rồi xóa ở bucket chính), sự kiện an ninh `TepCoMalware`; `LoiQuet` → quét lại theo lịch. Chỉ `AnToan` được tải xuống.
6. Giới hạn kích thước TepTin không lớn hơn `StreamMaxLength` của `clamd`; host kiểm khi khởi động; tài liệu triển khai ghi giá trị `clamd.conf`. Tệp vượt giới hạn quét là `LoiQuet`, không bao giờ thành `AnToan` khi chưa quét.
7. Mã hóa khi lưu ở kho đối tượng thuộc đơn vị triển khai (ADR-0001 QĐ 3); base không mã hóa nội dung tệp ở tầng ứng dụng.
8. **Bộ test tương thích S3** trong `BaseAuth.Api.IntegrationTests` chạy mọi thao tác base dùng (đặt/lấy stream, đọc siêu dữ liệu, sao chép giữa bucket, xóa, multipart) trên máy chủ tham chiếu; đơn vị dùng máy chủ khác chạy lại với địa chỉ của họ.
9. **Sao lưu kho đối tượng** bằng công cụ tương thích S3 giấy phép thuộc ADR-0007 (ví dụ `rclone`, `MIT`; ghim phiên bản, kiểm SHA-256), thay `mc mirror`; mã ứng dụng chỉ dùng client S3 chuẩn (`AWSSDK.S3`) nên đơn vị triển khai thay được SeaweedFS bằng kho S3 khác (QĐ 8).

## Hệ quả
- Tích cực: không phụ thuộc sản phẩm ngừng bảo trì; tệp chưa quét/có malware không tới người dùng.
- Tiêu cực: đã sửa DT-KHAC-06, DT-TK-01, KTB-BFF-02, `lo-trinh.md` (GD2-KHUNG-02, GD2-TK-01, GD3-TEPTIN-01, GD5-SAOLUU-01), từ điển (TepTin); tải xuống qua Api tốn băng thông; base giữ mã client clamd.
- Rủi ro: máy chủ S3 lệch chuẩn → QĐ 8; ClamAV bỏ sót → `freshclam` hằng ngày, `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff`; quét chậm → hàng đợi outbox/job, giới hạn song song, `ChuaQuet` không tải xuống được; lệ thuộc SeaweedFS → đổi image, chạy lại QĐ 8.
- Việc thêm: script sao lưu kho đối tượng dùng công cụ tương thích S3 giấy phép theo ADR-0007 (ví dụ `rclone`, `MIT`) thay `mc mirror`, không dùng `mc` (QĐ 9); kết luận CH-06 (còn mở).
- Ma trận: ASVS 5.0 V5 (giới hạn kích thước, xác minh loại, tên tệp hệ thống sinh, quét malware, không phục vụ tệp như nội dung thực thi); cấp độ 3 (phòng chống mã độc; mã hóa khi lưu thuộc đơn vị triển khai).

## Kiểm chứng
- Integration test (ClamAV + S3 tham chiếu): EICAR thành `CoMalware`, ở bucket cách ly, tải xuống `404`, nhật ký an ninh có `TepCoMalware`; tệp sạch thành `AnToan` và tải được; dừng ClamAV thì tệp thành `LoiQuet`, không tải được.
- Bộ test tương thích S3 (QĐ 8).
- Test kiến trúc: chỉ `TepTin.Infrastructure` tham chiếu `AWSSDK.S3`; không project nào tham chiếu `Minio`, `nClam`; BannedApiAnalyzers cấm tạo presigned URL.
- Test khởi động: kích thước tối đa > giới hạn stream clamd thì host dừng với lỗi cấu hình.
- Reviewer: service kho đối tượng trong `deploy/compose.yaml` không có khóa `ports`.

Ranh giới: endpoint, permission code, làm sạch tên tệp, loại nội dung cho phép, tác vụ dọn ở GD3-TEPTIN-01, GD3-TEPTIN-02; tên service ở DT-TK-01, DT-KHAC-06.
