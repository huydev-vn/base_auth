namespace BaseAuth.Foundation.Domain.Security;

/// <summary>
/// Danh dau thuoc tinh bi mat (<c>BiMat</c>; CSDL-18, NK-08, NK-13): mat khau, bam mat khau, <c>Hash</c> API key, client secret, khoa TOTP, recovery code, token, vat lieu khoa,
/// chuoi ket noi. Log (destructuring Serilog) ghi <c>***</c>; nhat ky kiem toan bo han khoa. Bo sung (khong thay) nhan dien theo ten cua NK-13: thuoc tinh co ten khong chua tu khoa
/// bi mat (vi du <c>KeyDaBaoVe</c>, <c>SecurityStamp</c>) bat buoc mang attribute nay. Khai bao o <c>Foundation.Domain</c> de entity cua <c>M.Domain</c> gan duoc (KTB-PT-01).
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class BiMatAttribute : Attribute
{
}
