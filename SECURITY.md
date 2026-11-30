# Chính sách bảo mật

Tài liệu này mô tả cách báo cáo lỗ hổng bảo mật của base_auth (QD-029, CH-48, `docs/ke-hoach/tien-do.md`).

## Phiên bản được hỗ trợ

| Phiên bản | Được hỗ trợ bản vá bảo mật |
|---|---|
| Nhánh `main` (đang ở giai đoạn 2, chưa phát hành `1.0.0`) | Có |
| Các bản phát hành `1.x` (từ `GD7-GOI-01`) | Chỉ bản MINOR mới nhất |
| Bản cũ hơn | Không |

Trước `1.0.0` base chưa phát hành package hay image (GCI-PB-01), nên chỉ `main` nhận bản vá. Sau `1.0.0` bảng này do chủ dự án cập nhật cùng mỗi lần phát hành.

## Báo cáo lỗ hổng

**Không** mở issue hay pull request công khai cho lỗ hổng bảo mật.

Báo cáo riêng tư qua tính năng "Report a vulnerability" của GitHub: vào tab **Security** của repository, chọn **Report a vulnerability**, điền mô tả. Báo cáo chỉ chủ dự án nhìn thấy.

Một báo cáo tốt gồm: thành phần và phiên bản bị ảnh hưởng, các bước tái hiện, tác động dự kiến, và (nếu có) đề xuất khắc phục. Không đưa dữ liệu cá nhân thật hoặc bí mật thật của hệ thống đang chạy vào báo cáo.

## Thời hạn phản hồi

Các giá trị dưới đây là giá trị khởi tạo do agent quản lý đặt; chủ dự án được sửa.

| Mốc | Thời hạn kể từ khi nhận báo cáo |
|---|---|
| Xác nhận đã nhận | 3 ngày làm việc |
| Đánh giá ban đầu (xác nhận có phải lỗ hổng, mức độ) | 7 ngày làm việc |
| Bản vá hoặc biện pháp giảm thiểu, mức `Critical` và `High` | 30 ngày |
| Bản vá hoặc biện pháp giảm thiểu, mức `Medium` | 90 ngày |
| Bản vá hoặc biện pháp giảm thiểu, mức `Low` | Theo kế hoạch phát hành kế tiếp |

Chúng tôi phối hợp với người báo cáo về thời điểm công bố và ghi nhận đóng góp khi người báo cáo đồng ý.

## Cách bật tính năng (dành cho chủ dự án)

Agent không có quyền quản trị repository, nên chủ dự án thực hiện: **Settings → Code security → Private vulnerability reporting → Enable**. Job `repo-settings` trong `.github/workflows/security-scheduled.yml` kiểm tính năng này mỗi ngày. Hướng dẫn đầy đủ các cài đặt repo: `docs/cai-dat-repo.md`.
