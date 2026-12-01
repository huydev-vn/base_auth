using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Nhom test dung chung stdout (<see cref="Console.SetOut"/> la trang thai toan cuc): chay tuan tu, khong song song voi nhau.</summary>
[CollectionDefinition(Ten, DisableParallelization = true)]
public sealed class NhomStdout
{
    public const string Ten = "Stdout";
}
