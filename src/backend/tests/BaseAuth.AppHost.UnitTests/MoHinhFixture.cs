using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BaseAuth.AppHost.UnitTests;

/// <summary>Dung mo hinh AppHost mot lan cho ca lop test (BuildAsync mat vai giay); khong khoi dong container.</summary>
public sealed class MoHinhFixture : IAsyncLifetime
{
    private DistributedApplication? _app;

    public DistributedApplicationModel MoHinh { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        var builder = await DistributedApplicationTestingBuilder.CreateAsync<AppHostEntryPoint>(TestContext.Current.CancellationToken).ConfigureAwait(true);
        _app = await builder.BuildAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        MoHinh = _app.Services.GetRequiredService<DistributedApplicationModel>();
    }

    public async ValueTask DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync().ConfigureAwait(true);
        }
    }
}
