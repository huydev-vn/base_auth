using BaseAuth.Foundation.Application.Pipeline;
using BaseAuth.Foundation.Domain.Results;
using FluentValidation;
using FluentValidation.Results;

namespace BaseAuth.Foundation.Application.Querying;

/// <summary>Validator cua <see cref="ThamSoLayDanhSach"/> theo API-09: tra moi vi pham mot lan, khong am tham cat; loi o tham so query.</summary>
public sealed class ThamSoLayDanhSachValidator : AbstractValidator<ThamSoLayDanhSach>
{
    public ThamSoLayDanhSachValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(ThamSoLayDanhSach.PageMacDinh)
            .WithErrorCode(MaLoiTruong.ViPhamGiaTriToiThieu)
            .WithState(_ => LoaiViTriLoi.ThamSo);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1)
            .WithErrorCode(MaLoiTruong.ViPhamGiaTriToiThieu)
            .WithState(_ => LoaiViTriLoi.ThamSo)
            .LessThanOrEqualTo(ThamSoLayDanhSach.PageSizeToiDa)
            .WithErrorCode(MaLoiTruong.ViPhamGiaTriToiDa)
            .WithState(_ => LoaiViTriLoi.ThamSo);

        RuleFor(x => x.TuKhoa)
            .MinimumLength(1)
            .OverridePropertyName(nameof(ThamSoLayDanhSach.Q))
            .WithErrorCode(MaLoiTruong.ViPhamDoDaiToiThieu)
            .WithState(_ => LoaiViTriLoi.ThamSo)
            .MaximumLength(ThamSoLayDanhSach.DoDaiToiDaTuKhoa)
            .WithErrorCode(MaLoiTruong.ViPhamDoDaiToiDa)
            .WithState(_ => LoaiViTriLoi.ThamSo);

        RuleFor(x => x)
            .Custom(KiemTraTichToiDa);
    }

    private static void KiemTraTichToiDa(ThamSoLayDanhSach thamSo, ValidationContext<ThamSoLayDanhSach> nguCanh)
    {
        var hopLeCoBan = thamSo.Page >= ThamSoLayDanhSach.PageMacDinh
            && thamSo.PageSize is >= 1 and <= ThamSoLayDanhSach.PageSizeToiDa;
        if (!hopLeCoBan || (long)thamSo.Page * thamSo.PageSize <= ThamSoLayDanhSach.TichToiDa)
        {
            return;
        }

        var pageToiDa = (long)ThamSoLayDanhSach.TichToiDa / thamSo.PageSize;
        nguCanh.AddFailure(new ValidationFailure(nameof(ThamSoLayDanhSach.Page), MaLoiTruong.ViPhamGiaTriToiDa, thamSo.Page)
        {
            ErrorCode = MaLoiTruong.ViPhamGiaTriToiDa,
            CustomState = LoaiViTriLoi.ThamSo,
            FormattedMessagePlaceholderValues = new Dictionary<string, object>(StringComparer.Ordinal) { [ChuyenDoiLoiValidation.KhoaGiaTriSoSanh] = pageToiDa },
        });
    }
}
