using BaseAuth.Foundation.Infrastructure.Auditing;
using Shouldly;
using Xunit;

namespace BaseAuth.Foundation.Infrastructure.UnitTests;

/// <summary>NK-08, NK-13: nhan dien thuoc tinh bi mat theo ten (bo han khoa khoi nhat ky kiem toan).</summary>
public sealed class BanGhiKiemToanFactoryTests
{
    [Theory]
    [InlineData("MatKhau")]
    [InlineData("MatKhauHash")]
    [InlineData("PasswordHash")]
    [InlineData("Hash")]
    [InlineData("TotpKey")]
    [InlineData("RecoveryCode")]
    [InlineData("ClientSecret")]
    [InlineData("ApiKey")]
    [InlineData("AccessToken")]
    [InlineData("RefreshToken")]
    [InlineData("Token")]
    [InlineData("Otp")]
    [InlineData("OtpSms")]
    [InlineData("Key")]
    [InlineData("CookiePhien")]
    [InlineData("privateKey")]
    public void LaTenBiMat_KhiTenThuocNhomNk13_TraTrue(string ten)
    {
        BanGhiKiemToanFactory.LaTenBiMat(ten).ShouldBeTrue(ten);
    }

    [Theory]
    [InlineData("Ten")]
    [InlineData("Ma")]
    [InlineData("Email")]
    [InlineData("DauVanTay")]
    [InlineData("Option")]
    [InlineData("Footprint")]
    [InlineData("Keyboard")]
    [InlineData("HetHan")]
    [InlineData("LoaiPhu")]
    public void LaTenBiMat_KhiTenThuongGap_TraFalse(string ten)
    {
        BanGhiKiemToanFactory.LaTenBiMat(ten).ShouldBeFalse(ten);
    }
}
