using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using FluentValidation;
using FluentValidation.Results;

namespace BaseAuth.Foundation.Application.Querying;

/// <summary>Quy tac FluentValidation cho tham so <c>sort</c> (API-09) dung trong validator cua slice <c>LayDanhSach</c>.</summary>
public static class SapXepRuleBuilderExtensions
{
    /// <summary>
    /// <c>sort</c> phai thuoc <paramref name="truongChoPhep"/>, toi da <see cref="ThamSoSapXep.SoTruongToiDa"/> truong, khong lap; sai thi
    /// <c>HeThong.Request.GiaTriKhongHopLe</c> o tham so <c>sort</c>.
    /// </summary>
    public static IRuleBuilderOptionsConditions<T, string?> LaSapXepHopLe<T>(this IRuleBuilder<T, string?> ruleBuilder, IReadOnlyCollection<string> truongChoPhep)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(truongChoPhep);

        return ruleBuilder.Custom((sort, nguCanh) =>
        {
            if (!ThamSoSapXep.TaoTuChuoi(sort, truongChoPhep, []).LaThatBai)
            {
                return;
            }

            nguCanh.AddFailure(new ValidationFailure(nguCanh.PropertyPath, "Giá trị sort không hợp lệ.", sort)
            {
                ErrorCode = MaLoiTruong.GiaTriKhongHopLe,
                CustomState = LoaiViTriLoi.ThamSo,
            });
        });
    }
}
