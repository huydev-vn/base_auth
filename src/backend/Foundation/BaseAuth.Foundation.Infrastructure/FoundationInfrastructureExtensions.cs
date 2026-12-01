using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Application.Concurrency;
using BaseAuth.Foundation.Application.Idempotency;
using BaseAuth.Foundation.Application.Messaging;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Entities;
using BaseAuth.Foundation.Infrastructure.Auditing;
using BaseAuth.Foundation.Infrastructure.Caching;
using BaseAuth.Foundation.Infrastructure.Authorization;
using BaseAuth.Foundation.Infrastructure.Encryption;
using BaseAuth.Foundation.Infrastructure.Health;
using BaseAuth.Foundation.Infrastructure.Idempotency;
using BaseAuth.Foundation.Infrastructure.Messaging;
using BaseAuth.Foundation.Infrastructure.Migrations;
using BaseAuth.Foundation.Infrastructure.Outbox;
using BaseAuth.Foundation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Npgsql;

namespace BaseAuth.Foundation.Infrastructure;

/// <summary>
/// Dang ky ha tang dung chung cua host Api (KTB-HOST-01): luu tru (<c>NpgsqlDataSource</c>, quy uoc <c>DbContext</c>, interceptor), outbox/inbox (dich vu phat,
/// Options <c>Foundation:Outbox</c>), kho idempotency, migration luc khoi dong va health check PostgreSQL/Valkey cho <c>/health/ready</c>.
/// Moi <c>Add&lt;TenModule&gt;Module</c> goi <see cref="AddModuleDbContext{TContext}"/> va <c>AddIntegrationEventConsumer</c>/<c>AddDomainEventConsumer</c>.
/// </summary>
public static class FoundationInfrastructureExtensions
{
    /// <summary>Ten chuoi ket noi PostgreSQL duy nhat (<c>ConnectionStrings:&lt;maduan&gt;-db</c>, DT-KHAC-06, KTB-DL-03).</summary>
    public const string TenChuoiKetNoiCsdl = "baseauth-db";

    /// <summary>Ten chuoi ket noi Valkey (<c>ConnectionStrings:valkey</c>); chi kiem health khi co.</summary>
    public const string TenChuoiKetNoiValkey = "valkey";

    /// <summary>Tien to ten health check phu thuoc cua ha tang.</summary>
    public const string TenHealthPostgres = "postgres";

    public const string TenHealthValkey = "valkey";

    public const string TenHealthMigration = "migration";

    /// <summary>Dang ky ha tang dung chung cua host (goi sau <c>AddServiceDefaults()</c>, KTB-HOST-01).</summary>
    public static TBuilder AddFoundationInfrastructure<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.Services.AddFoundationInfrastructure(builder.Configuration);
        return builder;
    }

    /// <summary>Dang ky ha tang dung chung vao <paramref name="services"/> (dung cho host va test).</summary>
    public static IServiceCollection AddFoundationInfrastructure(this IServiceCollection services, IConfiguration cauHinh)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(cauHinh);

        services.TryAddSingleton(TimeProvider.System);

        _ = services.AddOptions<OutboxOptions>().Bind(cauHinh.GetSection(OutboxOptions.TenSection)).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<OutboxOptions>, OutboxOptionsValidator>());

        _ = services.AddOptions<KetNoiCsdlOptions>().Bind(cauHinh.GetSection(KetNoiCsdlOptions.TenSection)).ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<KetNoiCsdlOptions>, KetNoiCsdlOptionsValidator>());

        services.TryAddSingleton(sp => TaoDataSource(sp.GetRequiredService<IConfiguration>()));
        services.TryAddSingleton<ModuleMigrationState>();
        services.TryAddSingleton<IntegrationEventRegistry>();
        _ = services.AddIntegrationEvent<BanGhiKiemToanDaTaoIntegrationEvent>();
        _ = services.AddIntegrationEvent<SuKienAnNinhDaTaoIntegrationEvent>();
        _ = services.AddMetrics();
        services.TryAddSingleton<OutboxTelemetry>();
        services.TryAddSingleton<OutboxProcessor>();
        _ = services.AddFoundationCaching(cauHinh);

        services.TryAddScoped<ChuTheHienTaiScope>();
        _ = services.AddHttpContextAccessor();
        services.TryAddScoped<IChuTheHienTai, ChuTheHienTaiHttp>();
        services.TryAddScoped<INguCanhYeuCau, NguCanhYeuCauScope>();
        services.TryAddScoped<OutboxBuffer>();
        services.TryAddScoped<IOutboxService, OutboxService>();
        services.TryAddScoped<IdempotencyScopeState>();
        services.TryAddScoped<LenhDangChay>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<INhanDienLoiHeThong, EfCoreNhanDienLoiHeThong>());

        _ = services.AddHostedService<ModuleMigrationHostedService>();
        _ = services.AddHostedService<OutboxPublisherService>();

        _ = services.AddSingleton<ValkeyHealthCheck>();
        _ = services.AddHealthChecks()
            .AddCheck<PostgresHealthCheck>(TenHealthPostgres, tags: [HealthTags.Ready])
            .AddCheck<ValkeyHealthCheck>(TenHealthValkey, tags: [HealthTags.Ready])
            .AddCheck<ModuleMigrationHealthCheck>(TenHealthMigration, tags: [HealthTags.Ready]);
        services.TryAddSingleton<ModuleMigrationHealthCheck>();

        return services;
    }

    /// <summary>
    /// Dang ky <c>DbContext</c> cua module (KTB-DL-01): Npgsql tu <see cref="NpgsqlDataSource"/> chung, <c>__ef_migrations_history</c> trong schema module,
    /// <c>UseSnakeCaseNamingConvention</c>, interceptor <c>SaveChanges</c>; kho idempotency keyed theo <see cref="IModule.Ten"/>. Khong bat retry cua EF (CSDL-27).
    /// </summary>
    /// <typeparam name="TContext">Kieu <c>&lt;TenModule&gt;DbContext</c>.</typeparam>
    public static IServiceCollection AddModuleDbContext<TContext>(this IServiceCollection services, IModule module)
        where TContext : ModuleDbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(module);

        var interceptor = new ModuleSaveChangesInterceptor(module.Ten);
        _ = services.AddDbContext<TContext>((sp, tuyChon) => tuyChon
            .UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>(), npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", module.TenSchema))
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(interceptor)
            .ReplaceService<IModelCacheKeyFactory, FieldEncryptionModelCacheKeyFactory>());

        _ = services.AddSingleton(module);
        _ = services.AddSingleton(new ModuleDbContextRegistration(module, typeof(TContext)));
        _ = services.AddKeyedScoped<IIdempotencyKeyStore>(module.Ten, (sp, _) => ActivatorUtilities.CreateInstance<IdempotencyKeyStore<TContext>>(sp));
        return services;
    }

    /// <summary>Dang ky handler integration event o module nhan (KTB-OB-04, KTB-OB-05); lop boc inbox goi handler nay trong giao dich cua <c>DbContext</c> module nhan.</summary>
    /// <typeparam name="TEvent">Kieu integration event.</typeparam>
    /// <typeparam name="THandler">Kieu handler <c>&lt;TenEvent&gt;Handler</c>.</typeparam>
    /// <param name="services">Tap dich vu.</param>
    /// <param name="tenModuleNhan"><c>IModule.Ten</c> cua module nhan.</param>
    public static IServiceCollection AddIntegrationEventConsumer<TEvent, THandler>(this IServiceCollection services, string tenModuleNhan)
        where TEvent : IntegrationEvent
        where THandler : class, IIntegrationEventConsumer<TEvent>
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenModuleNhan);

        _ = services.AddScoped<THandler>();
        return services.AddSingleton(new ConsumerRegistration(typeof(TEvent), typeof(THandler), tenModuleNhan));
    }

    /// <summary>
    /// Khai bao mot kieu integration event cho danh muc cua dich vu phat (KTB-OB-03): bat buoc voi moi event ma module dua vao outbox; kieu chua co handler van duoc
    /// nhan dien (danh dau xong), con ten khong co trong danh muc thi that bai va thu lai de khong mat event.
    /// </summary>
    /// <typeparam name="TEvent">Kieu integration event.</typeparam>
    public static IServiceCollection AddIntegrationEvent<TEvent>(this IServiceCollection services)
        where TEvent : IntegrationEvent
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.AddSingleton(new IntegrationEventRegistration(typeof(TEvent)));
    }

    /// <summary>Dang ky handler domain event trong module (KTB-DE-01, KTB-DE-03): interceptor goi dong bo, cung scope, cung <c>DbContext</c>.</summary>
    /// <typeparam name="TEvent">Kieu domain event.</typeparam>
    /// <typeparam name="THandler">Kieu handler <c>&lt;TenEvent&gt;Handler</c>.</typeparam>
    public static IServiceCollection AddDomainEventConsumer<TEvent, THandler>(this IServiceCollection services)
        where TEvent : DomainEvent
        where THandler : class, IDomainEventConsumer<TEvent>
    {
        ArgumentNullException.ThrowIfNull(services);

        return services.AddScoped<IDomainEventConsumer<TEvent>, THandler>();
    }

    private static NpgsqlDataSource TaoDataSource(IConfiguration cauHinh)
    {
        var chuoiKetNoi = cauHinh.GetConnectionString(TenChuoiKetNoiCsdl);
        if (string.IsNullOrWhiteSpace(chuoiKetNoi))
        {
            throw new InvalidOperationException($"Chua cau hinh ConnectionStrings:{TenChuoiKetNoiCsdl} (KTB-DL-03, CSDL-27).");
        }

        // CSDL-09: ket noi o UTC; CSDL-27: Command Timeout 30 giay khop statement_timeout cua role ung dung.
        var xayDung = new NpgsqlConnectionStringBuilder(chuoiKetNoi) { Timezone = "UTC", CommandTimeout = 30 };
        return new NpgsqlDataSourceBuilder(xayDung.ConnectionString).Build();
    }
}
