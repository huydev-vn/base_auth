using System.Text;

namespace BaseAuth.Foundation.Infrastructure.Persistence;

/// <summary>
/// Chuyen ten PascalCase sang snake_case ASCII theo cung quy tac cua <c>UseSnakeCaseNamingConvention()</c> (DT-DB-01) cho ten ta sinh tay
/// (cot enum, check constraint). Chuyen lap lai tren chuoi da la snake_case giu nguyen ket qua.
/// </summary>
public static class TenSnakeCase
{
    public static string Chuyen(string ten)
    {
        ArgumentException.ThrowIfNullOrEmpty(ten);

        var ketQua = new StringBuilder(ten.Length + 8);
        for (var i = 0; i < ten.Length; i++)
        {
            var kyTu = ten[i];
            if (char.IsUpper(kyTu))
            {
                var truocLaThuong = i > 0 && (char.IsLower(ten[i - 1]) || char.IsDigit(ten[i - 1]));
                var truocLaHoaSauLaThuong = i > 0 && char.IsUpper(ten[i - 1]) && i + 1 < ten.Length && char.IsLower(ten[i + 1]);
                if (truocLaThuong || truocLaHoaSauLaThuong)
                {
                    ketQua.Append('_');
                }

                ketQua.Append(char.ToLowerInvariant(kyTu));
            }
            else
            {
                ketQua.Append(kyTu);
            }
        }

        return ketQua.ToString();
    }
}
