#!/usr/bin/env bash
# Kiểm lỗ hổng NuGet theo ngưỡng duy nhất NTLV-CAM-03: mọi mức từ Low, cả phụ thuộc bắc cầu.
# Dùng chung cho ci-backend.yml (nuget-audit) và security-scheduled.yml, để không lặp lệnh.
# Chạy từ gốc repo sau `dotnet restore`. Thoát khác 0 khi có gói bị cảnh báo lỗ hổng.
set -euo pipefail

dau_ra="$(mktemp)"
dotnet list src/backend/BaseAuth.slnx package --vulnerable --include-transitive 2>&1 | tee "$dau_ra"

if grep -q "has the following vulnerable packages" "$dau_ra"; then
  echo "nuget-audit: có phụ thuộc NuGet chứa lỗ hổng đã công bố (NTLV-CAM-03)." >&2
  exit 1
fi
if ! grep -q "has no vulnerable packages given the current sources" "$dau_ra"; then
  echo "nuget-audit: không thấy dòng kết luận 'no vulnerable packages' (nguồn NuGet lỗi hoặc đổi định dạng đầu ra)." >&2
  exit 1
fi
echo "nuget-audit: không có lỗ hổng."
