using BaseAuth.Foundation.Application.Security;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Nghiem thu rieng <c>GD2-BB-05</c> (QD-029, CH-40): host khong dang ky cai dat port ky so thi lay port that bai ro rang, khong co cai dat ky gia mac dinh.</summary>
[Collection(NhomPostgreSql.Ten)]
public sealed class SignatureServiceHostTests(PostgreSqlFixture postgres)
{
    [Fact]
    public async Task HostDayDu_KhiKhongDangKyCaiDatKySo_LayPortThatBaiRoRang()
    {
        var chuoi = await postgres.TaoCsdlTuMauAsync().ConfigureAwait(true);
        await using var may = await MayChuHttpThu.TaoAsync(new TuyChonMayChuThu { ChuoiKetNoiCsdl = chuoi }).ConfigureAwait(true);
        await using var scope = may.UngDung.Services.CreateAsyncScope();

        scope.ServiceProvider.GetService<ISignatureService>().ShouldBeNull();
        var loi = Should.Throw<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<ISignatureService>());
        loi.Message.ShouldContain(nameof(ISignatureService));
    }
}
