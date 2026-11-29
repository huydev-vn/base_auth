# base_auth

Bộ khung dùng lại cho hệ thống xác thực và quản trị người dùng, đáp ứng ATTT cấp độ 3 (NĐ 85/2016, TT 12/2022, TCVN 11930:2017) và OWASP ASVS L2.

## Công nghệ

- Backend: .NET 10, modular monolith, Clean Architecture + vertical slice, EF Core, PostgreSQL (schema riêng mỗi module).
- Định danh: OpenIddict tự host + ASP.NET Core Identity; BFF dùng YARP + cookie.
- Frontend: Angular 22, feature-based, zoneless, signals.
- Triển khai: Docker Linux, single-tenant. Dev: Aspire.
- Chỉ dùng thư viện giấy phép mở miễn phí (ADR-0007).

## Cấu trúc mã nguồn

| Đường dẫn | Nội dung |
|---|---|
| `src/backend/` | Solution `BaseAuth.slnx`; `BuildingBlocks/`, `Modules/`, `Hosts/`, `tests/` (KTB-CAU-01) |
| `src/frontend/` | Angular (chuyển từ `client/` ở `GD2-FE-01`) |
| `global.json`, `nuget.config` | SDK .NET 10.0.401; nguồn gói + `packageSourceMapping` |

Build và test backend (tại `src/backend`):

```
dotnet build BaseAuth.slnx -c Release
dotnet test --solution BaseAuth.slnx -c Release
```

## Cấu trúc tài liệu

| Đường dẫn | Nội dung |
|---|---|
| `CLAUDE.md` | Chỉ mục và luật cốt lõi cho AI agent |
| `docs/rules/` | Luật bắt buộc: nguyên tắc, đặt tên, từ điển, kiến trúc, API, CSDL, bảo mật, nhật ký, kiểm thử, thư viện, git/CI |
| `docs/adr/` | Quyết định kiến trúc và lý do |
| `docs/tuan-thu/` | Ma trận tuân thủ cấp độ 3 |
| `docs/ke-hoach/` | Lộ trình (`lo-trinh.md`) và tiến độ (`tien-do.md`) |

## Trạng thái

Giai đoạn 1: tài liệu rules, ADR, kế hoạch — đã chốt 2026-11-29. Giai đoạn 2 dựng khung, Building Blocks, CI.
