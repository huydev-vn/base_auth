using Microsoft.Extensions.Logging;

namespace BaseAuth.BuildingBlocks.Application.UnitTests;

internal sealed record BanGhiLog(LogLevel Muc, int MaSuKien, string NoiDung, Exception? NgoaiLe);
