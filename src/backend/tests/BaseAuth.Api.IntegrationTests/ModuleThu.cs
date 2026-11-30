using BaseAuth.BuildingBlocks.Application;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Mo ta module thu (<see cref="IModule"/>).</summary>
public sealed class ModuleThu : IModule
{
    public string Ten => "KiemThu";

    public string TenSchema => TestDbContext.Schema;

    public Type KieuQuyenHan => typeof(string);
}
