using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace BaseAuth.Api.IntegrationTests;

/// <summary><see cref="IHostEnvironment"/> toi thieu cho moi truong DI khong co host (test dich vu nen goi tay).</summary>
public sealed class MoiTruongHostGia : IHostEnvironment
{
    public string EnvironmentName { get; set; } = Environments.Development;

    public string ApplicationName { get; set; } = "BaseAuth.Api.IntegrationTests";

    public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
