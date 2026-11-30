using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Moi lop test dung chung mot container PostgreSQL (khoi dong mot lan).</summary>
[CollectionDefinition(Ten)]
public sealed class NhomPostgreSql : ICollectionFixture<PostgreSqlFixture>
{
    public const string Ten = "PostgreSql";
}
