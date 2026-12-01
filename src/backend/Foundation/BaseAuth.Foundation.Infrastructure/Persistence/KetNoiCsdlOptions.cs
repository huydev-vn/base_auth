namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Cau hinh ket noi PostgreSQL cua host (BM-MM-03, CSDL-27): section <c>Foundation:KetNoiCsdl</c>. Ngoai Development, chuoi ket noi bat buoc <c>SSL Mode=VerifyFull</c>
/// va cam <c>Trust Server Certificate</c>; chi khi <see cref="ChoPhepHaYeuCauTls"/> la <c>true</c> (PostgreSQL cung may chu voi Api tren mang Docker noi bo khong dinh tuyen ra ngoai,
/// quyet dinh phai ghi vao ma tran cap do 3, DV-05) moi duoc ket noi khong TLS.
/// </summary>
public sealed class KetNoiCsdlOptions
{
    /// <summary>Duong dan section trong cau hinh.</summary>
    public const string TenSection = "Foundation:KetNoiCsdl";

    /// <summary>Co tuong minh cho phep ha yeu cau TLS toi PostgreSQL ngoai Development; mac dinh <c>false</c> (that bai thi dong).</summary>
    public bool ChoPhepHaYeuCauTls { get; set; }
}
