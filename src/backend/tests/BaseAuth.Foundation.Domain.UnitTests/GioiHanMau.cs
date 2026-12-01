namespace BaseAuth.BuildingBlocks.Domain.UnitTests;

internal static class GioiHanMau
{
    public static Dictionary<string, long> Tao(params (string Khoa, long GiaTri)[] muc)
    {
        var ketQua = new Dictionary<string, long>(StringComparer.Ordinal);
        foreach (var (khoa, giaTri) in muc)
        {
            ketQua[khoa] = giaTri;
        }

        return ketQua;
    }
}
