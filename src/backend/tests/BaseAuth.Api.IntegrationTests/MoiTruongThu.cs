using BaseAuth.Foundation.Application;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>
/// Moi truong DI cua mot test: ha tang dung chung that (<c>AddFoundationInfrastructure</c>, <c>AddModuleDbContext</c>) tren PostgreSQL that; chi dong ho, chu the,
/// ngu canh request va handler thu la gia. Hai moi truong tro cung mot co so du lieu mo phong hai ban sao Api.
/// </summary>
public sealed class MoiTruongThu : IDisposable
{
    private MoiTruongThu(ServiceProvider dich, DongHoGia dongHo, ModelThu.DieuKhienThu dieuKhien)
    {
        Dich = dich;
        DongHo = dongHo;
        DieuKhien = dieuKhien;
    }

    public ServiceProvider Dich { get; }

    public DongHoGia DongHo { get; }

    public ModelThu.DieuKhienThu DieuKhien { get; }

    public static DateTimeOffset ThoiDiemBatDau { get; } = new(2026, 11, 30, 3, 0, 0, TimeSpan.Zero);

    public static MoiTruongThu Tao(string chuoiKetNoi, DongHoGia? dongHo = null, Action<IServiceCollection>? tuyChinh = null)
    {
        var dongHoDung = dongHo ?? new DongHoGia(ThoiDiemBatDau);
        var dieuKhien = new ModelThu.DieuKhienThu();
        var cauHinh = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal) { ["ConnectionStrings:baseauth-db"] = chuoiKetNoi })
            .Build();

        var dichVu = new ServiceCollection();
        _ = dichVu.AddLogging();
        _ = dichVu.AddSingleton<IConfiguration>(cauHinh);
        _ = dichVu.AddSingleton<TimeProvider>(dongHoDung);
        _ = dichVu.AddSingleton(dieuKhien);
        _ = dichVu.AddSingleton<Microsoft.Extensions.Hosting.IHostEnvironment>(new MoiTruongHostGia());

        _ = dichVu.AddFoundationInfrastructure(cauHinh);
        _ = dichVu.AddModuleDbContext<TestDbContext>(new ModuleThu());
        _ = dichVu.AddScoped<ChuTheGia>();
        dichVu.Replace(ServiceDescriptor.Scoped<IChuTheHienTai>(sp => sp.GetRequiredService<ChuTheGia>()));
        _ = dichVu.AddScoped<NguCanhYeuCauGia>();
        dichVu.Replace(ServiceDescriptor.Scoped<INguCanhYeuCau>(sp => sp.GetRequiredService<NguCanhYeuCauGia>()));

        _ = dichVu.AddDomainEventConsumer<ModelThu.VaiTroThuDaTaoDomainEvent, ModelThu.VaiTroThuDaTaoHandler>();
        _ = dichVu.AddDomainEventConsumer<ModelThu.VaiTroThuDaDoiTenDomainEvent, ModelThu.VaiTroThuDaDoiTenHandler>();
        _ = dichVu.AddIntegrationEventConsumer<ModelThu.ThuDaXuLyIntegrationEvent, ModelThu.ThuDaXuLyHandler>("KiemThu");
        _ = dichVu.AddIntegrationEventConsumer<ModelThu.ThuDaXuLyIntegrationEvent, ModelThu.ThuDaXuLyHandlerHai>("KiemThu");
        tuyChinh?.Invoke(dichVu);

        return new MoiTruongThu(dichVu.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true }), dongHoDung, dieuKhien);
    }

    public AsyncServiceScope TaoScope() => Dich.CreateAsyncScope();

    /// <summary>Scope voi chu the la nguoi dung <paramref name="nguoiDungId"/>.</summary>
    public AsyncServiceScope TaoScopeNguoiDung(Guid nguoiDungId)
    {
        var scope = Dich.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ChuTheGia>().Dat(nguoiDungId, Foundation.Contracts.LoaiChuThe.NguoiDung);
        return scope;
    }

    public void Dispose() => Dich.Dispose();
}
