using System.Text;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Application.UnitTests.Security;

/// <summary>Nghiem thu rieng <c>GD2-BB-05</c>: port ky so voi cai dat thu trong project test — ky roi xac minh dung, sua mot byte noi dung hoac chu ky thi sai.</summary>
public sealed class SignatureServiceTests
{
    private static readonly byte[] NoiDung = Encoding.UTF8.GetBytes("Tep xuat nhat ky kiem toan thu, dong 1..100");

    [Fact]
    public async Task TaoSignature_KhiXacMinhCungNoiDung_HopLe()
    {
        using var dichVu = new SignatureServiceThu();
        var ct = TestContext.Current.CancellationToken;

        var chuKy = await dichVu.TaoSignatureAsync(new MemoryStream(NoiDung), ct).ConfigureAwait(true);

        (await dichVu.LaSignatureHopLeAsync(new MemoryStream(NoiDung), chuKy, ct).ConfigureAwait(true)).ShouldBeTrue();
    }

    [Fact]
    public async Task TaoSignature_KhiSuaMotByteNoiDung_KhongHopLe()
    {
        using var dichVu = new SignatureServiceThu();
        var ct = TestContext.Current.CancellationToken;
        var chuKy = await dichVu.TaoSignatureAsync(new MemoryStream(NoiDung), ct).ConfigureAwait(true);
        var daSua = (byte[])NoiDung.Clone();
        daSua[^1] ^= 0x01;

        (await dichVu.LaSignatureHopLeAsync(new MemoryStream(daSua), chuKy, ct).ConfigureAwait(true)).ShouldBeFalse();
    }

    [Fact]
    public async Task TaoSignature_KhiSuaMotByteChuKy_KhongHopLe()
    {
        using var dichVu = new SignatureServiceThu();
        var ct = TestContext.Current.CancellationToken;
        var chuKy = await dichVu.TaoSignatureAsync(new MemoryStream(NoiDung), ct).ConfigureAwait(true);
        chuKy[0] ^= 0x01;

        (await dichVu.LaSignatureHopLeAsync(new MemoryStream(NoiDung), chuKy, ct).ConfigureAwait(true)).ShouldBeFalse();
    }
}
