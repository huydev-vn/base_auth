namespace BaseAuth.ArchitectureTests.KienTruc;

/// <summary>Ma nguon mau cua module thu <c>ToChuc</c> dung KTB-TEST-02 (hinh dang dung); cac test vi pham thay mot phan.</summary>
internal static class MauModuleThu
{
    public const string Domain = """
        using BaseAuth.Foundation.Domain.Entities;
        namespace BaseAuth.Modules.ToChuc.Domain;
        public readonly record struct DonViId(Guid GiaTri) : IIdKieuManh<DonViId> { public static DonViId Tao(Guid giaTri) => new(giaTri); }
        public sealed class DonVi(DonViId id) : AggregateRoot<DonViId>(id)
        {
            private readonly List<string> _danhSachTen = [];
            public string Ten { get; private set; } = string.Empty;
            public IReadOnlyList<string> DanhSachTen => _danhSachTen;
        }
        public sealed record DonViDaTaoDomainEvent(Guid Id, DateTimeOffset ThoiDiemTao) : DomainEvent(Id, ThoiDiemTao);
        """;

    public const string Contracts = """
        using BaseAuth.Foundation.Contracts;
        namespace BaseAuth.Modules.ToChuc.Contracts;
        public sealed record DonViDto(Guid Id, string Ten);
        public interface IToChucApi { Task<DonViDto> LayDonViAsync(Guid id, CancellationToken cancellationToken); }
        public sealed record DonViDaTaoIntegrationEvent(Guid Id, DateTimeOffset ThoiDiemTao, string CorrelationId, string Ten, IReadOnlyList<DonViDto> DanhSach)
            : IntegrationEvent(Id, ThoiDiemTao, CorrelationId);
        """;

    public const string Application = """
        using BaseAuth.Foundation.Application.Messaging;
        using BaseAuth.Foundation.Domain.Results;
        using BaseAuth.Modules.ToChuc.Contracts;
        using BaseAuth.Modules.ToChuc.Domain;
        using Microsoft.EntityFrameworkCore;
        namespace BaseAuth.Modules.ToChuc.Application
        {
            public interface IToChucDbContext { DbSet<DonVi> DonVi { get; } }
            public sealed class ToChucApi : IToChucApi { public Task<DonViDto> LayDonViAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(new DonViDto(id, "x")); }
            public sealed class DonViDaTaoHandler : IDomainEventConsumer<DonViDaTaoDomainEvent> { public ValueTask Handle(DonViDaTaoDomainEvent suKien, CancellationToken cancellationToken) => default; }
        }
        namespace BaseAuth.Modules.ToChuc.Application.Features.TaoDonVi
        {
            public sealed record TaoDonViCommand(string Ten) : Mediator.ICommand<Result<Guid>>;
            public sealed class TaoDonViHandler : Mediator.ICommandHandler<TaoDonViCommand, Result<Guid>> { public ValueTask<Result<Guid>> Handle(TaoDonViCommand command, CancellationToken cancellationToken) => default; }
            public sealed class TaoDonViValidator : FluentValidation.AbstractValidator<TaoDonViCommand> { }
            public static class TaoDonViEndpoint { public static void MapTaoDonViEndpoint(object builder) { } }
        }
        """;

    public const string Infrastructure = """
        using BaseAuth.Modules.ToChuc.Application;
        using BaseAuth.Modules.ToChuc.Domain;
        using Microsoft.EntityFrameworkCore;
        namespace BaseAuth.Modules.ToChuc.Infrastructure;
        public sealed class ToChucDbContext(DbContextOptions<ToChucDbContext> options) : DbContext(options), IToChucDbContext { public DbSet<DonVi> DonVi => Set<DonVi>(); }
        """;

    public static string[] ToanBo => [Domain, Contracts, Application, Infrastructure];

    /// <summary>Bien dich module thu: mau dung cong them cac nguon vi pham (nguon sau cung ten kieu trung se loi, nen vi pham dung ten rieng).</summary>
    public static System.Reflection.Assembly BienDichVoi(string tenAssembly, params string[] nguonThem) =>
        ModuleThu.BienDich(tenAssembly, [.. ToanBo, .. nguonThem]);
}
