using Microsoft.Extensions.Logging;

namespace BaseAuth.Foundation.Application.UnitTests;

internal sealed record BanGhiLog(LogLevel Muc, int MaSuKien, string NoiDung, Exception? NgoaiLe);
