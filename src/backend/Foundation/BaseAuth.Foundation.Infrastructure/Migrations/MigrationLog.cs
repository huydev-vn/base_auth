using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Infrastructure.Migrations;

internal static partial class MigrationLog
{
    [LoggerMessage(EventId = 2101, Level = LogLevel.Critical, Message = "DbContext {TenDbContext} còn migration chưa áp dụng: {DanhSachMigration}; chạy EF migration bundle trước khi khởi động (CSDL-22)")]
    internal static partial void ConMigrationCho(ILogger logger, string tenDbContext, string danhSachMigration);
}
