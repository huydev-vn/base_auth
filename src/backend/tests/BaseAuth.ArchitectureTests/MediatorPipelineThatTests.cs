using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace BaseAuth.ArchitectureTests;

/// <summary>
/// Nghiem thu GD2-BB-02 (request khong hop le khong toi handler) tren <c>IMediator</c> do bo sinh ma <c>Mediator.SourceGenerator</c> tao that: lay NGUYEN khoi
/// <c>AddMediator(...)</c> trong <c>Program.cs</c> cua host Api (literal that, khong chep tay), dat vao mot ung dung mau co bo sinh ma, command + validator + handler,
/// roi build va CHAY. Ung dung tra ma thoat khac 0 neu handler bi goi cho request khong hop le, neu ket qua sai ma loi, neu logging khong boc validation
/// hoac neu request hop le khong toi handler.
/// </summary>
public sealed partial class MediatorPipelineThatTests
{
    private const string TenCsproj = "Fixture.Pipeline.csproj";

    [Fact]
    public async Task AddMediatorCuaHostApi_KhiGuiRequest_KhongHopLeKhongToiHandlerVaLoggingBocValidation()
    {
        var khoiCauHinh = LayKhoiAddMediator().Replace("builder.Services", "services", StringComparison.Ordinal);
        var chuongTrinh = ChuongTrinhMau.Replace("// KHOI_ADD_MEDIATOR", khoiCauHinh, StringComparison.Ordinal);
        var duongDanFoundation = Path.Combine(ThuMucRepo.Backend, "Foundation", "BaseAuth.Foundation.Application", "BaseAuth.Foundation.Application.csproj");
        var csproj = CsprojMau.Replace("DUONG_DAN_FOUNDATION", duongDanFoundation, StringComparison.Ordinal);

        var ketQua = await DuAnMau.ChayUngDungAsync(
            TenCsproj,
            csproj,
            new Dictionary<string, string>(StringComparer.Ordinal) { ["Program.cs"] = chuongTrinh, ["MauCommand.cs"] = MauCommand, ["MauHandler.cs"] = MauHandler, ["MauValidator.cs"] = MauValidator, ["NhaCungCapLog.cs"] = NhaCungCapLog, ["LogMau.cs"] = LogMau });

        ketQua.MaThoat.ShouldBe(0, ketQua.DauRa);
    }

    private static string LayKhoiAddMediator()
    {
        var noiDung = File.ReadAllText(Path.Combine(ThuMucRepo.Backend, "Hosts", "BaseAuth.Api", "Program.cs"));
        var khop = KhoiAddMediator().Match(noiDung);
        khop.Success.ShouldBeTrue("Khong tim thay khoi builder.Services.AddMediator(options => { ... }); trong Program.cs cua Api.");
        return khop.Value;
    }

    [GeneratedRegex(@"builder\.Services\.AddMediator\(options =>\s*\{.*?\n\}\);", RegexOptions.Singleline, matchTimeoutMilliseconds: 5000)]
    private static partial Regex KhoiAddMediator();

    private const string CsprojMau = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <RootNamespace>Fixture</RootNamespace>
          </PropertyGroup>
          <ItemGroup>
            <FrameworkReference Include="Microsoft.AspNetCore.App" />
            <PackageReference Include="Mediator.SourceGenerator" PrivateAssets="all" />
            <ProjectReference Include="DUONG_DAN_FOUNDATION" />
          </ItemGroup>
        </Project>
        """;

    private const string ChuongTrinhMau = """
        using BaseAuth.Foundation.Application.Pipeline;
        using Fixture;
        using FluentValidation;
        using Mediator;
        using Microsoft.Extensions.DependencyInjection;
        using Microsoft.Extensions.DependencyInjection.Extensions;
        using Microsoft.Extensions.Logging;

        var services = new ServiceCollection();
        var banGhi = new List<string>();
        services.AddLogging(builderLog => builderLog.SetMinimumLevel(LogLevel.Trace).AddProvider(new NhaCungCapLog(banGhi)));
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IValidator<MauCommand>, MauValidator>();

        // KHOI_ADD_MEDIATOR

        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var khongHopLe = await mediator.Send(new MauCommand(string.Empty)).ConfigureAwait(false);
        if (MauHandler.SoLanGoi != 0)
        {
            return 2;
        }

        if (khongHopLe.LaThanhCong || !string.Equals(khongHopLe.Loi.MaLoi, "HeThong.Request.KhongHopLe", StringComparison.Ordinal))
        {
            return 3;
        }

        if (!banGhi.Exists(dong => dong.Contains("HeThong.Request.KhongHopLe", StringComparison.Ordinal)))
        {
            return 4;
        }

        var hopLe = await mediator.Send(new MauCommand("abc")).ConfigureAwait(false);
        if (!hopLe.LaThanhCong || MauHandler.SoLanGoi != 1)
        {
            return 5;
        }

        return 0;
        """;

    private const string MauCommand = """
        using BaseAuth.Foundation.Domain.Results;
        using FluentValidation;
        using Mediator;

        namespace Fixture;

        public sealed record MauCommand(string Ten) : ICommand<Result>;
        """;

    private const string MauValidator = """
        using FluentValidation;

        namespace Fixture;

        public sealed class MauValidator : AbstractValidator<MauCommand>
        {
            public MauValidator() => RuleFor(x => x.Ten).NotEmpty().WithErrorCode("KhongCoGiaTri");
        }
        """;

    private const string NhaCungCapLog = """
        using Microsoft.Extensions.Logging;

        namespace Fixture;

        public sealed class NhaCungCapLog(ICollection<string> banGhi) : ILoggerProvider
        {
            public ILogger CreateLogger(string categoryName) => new LogMau(banGhi);

            public void Dispose()
            {
            }
        }
        """;

    private const string LogMau = """
        using Microsoft.Extensions.Logging;

        namespace Fixture;

        public sealed class LogMau(ICollection<string> banGhi) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                ArgumentNullException.ThrowIfNull(formatter);
                banGhi.Add(formatter(state, exception));
            }
        }
        """;

    private const string MauHandler = """
        using BaseAuth.Foundation.Domain.Results;
        using Mediator;

        namespace Fixture;

        public sealed class MauHandler : ICommandHandler<MauCommand, Result>
        {
            public static int SoLanGoi { get; private set; }

            public ValueTask<Result> Handle(MauCommand command, CancellationToken cancellationToken)
            {
                SoLanGoi++;
                return ValueTask.FromResult(Result.ThanhCong());
            }
        }
        """;
}
