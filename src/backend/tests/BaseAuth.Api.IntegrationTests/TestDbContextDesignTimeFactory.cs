using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Nha may thiet ke cho <c>dotnet ef migrations add</c>; khong ket noi DB khi sinh migration.</summary>
public sealed class TestDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TestDbContext>
{
    public TestDbContext CreateDbContext(string[] args)
    {
        var tuyChon = new DbContextOptionsBuilder<TestDbContext>()
            .UseNpgsql("Host=localhost;Database=thiet_ke", npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", TestDbContext.Schema))
            .UseSnakeCaseNamingConvention()
            .Options;
        return new TestDbContext(tuyChon);
    }
}
