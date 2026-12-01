using FluentValidation;
using FluentValidation.Results;
using Mediator;
using BaseAuth.Foundation.Application.Authorization;

namespace BaseAuth.Foundation.Application.Pipeline;

/// <summary>
/// Pipeline behavior validation (API-08): chay moi <see cref="IValidator{T}"/> cua request <b>truoc</b> handler, gom MOI vi pham mot lan. Co vi pham thi handler
/// khong duoc goi; phan hoi la <c>Result</c>/<c>Result&lt;T&gt;</c> that bai <c>HeThong.Request.KhongHopLe</c> kem loi theo truong. Phan hoi khong phai
/// <c>Result</c> la loi lap trinh nen nem <see cref="ValidationException"/> (KTB-LOI-02), khong tu che ket qua khac. Request khong co validator di qua nguyen ven.
/// </summary>
/// <typeparam name="TMessage">Kieu command/query.</typeparam>
/// <typeparam name="TResponse">Kieu phan hoi cua handler.</typeparam>
public sealed class ValidationBehavior<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> danhSachValidator)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly IValidator<TMessage>[] _danhSachValidator = [.. danhSachValidator];

    public async ValueTask<TResponse> Handle(TMessage message, MessageHandlerDelegate<TMessage, TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);

        if (_danhSachValidator.Length == 0)
        {
            return await next(message, cancellationToken).ConfigureAwait(false);
        }

        var danhSachViPham = new List<ValidationFailure>();
        foreach (var validator in _danhSachValidator)
        {
            var ketQua = await validator.ValidateAsync(new ValidationContext<TMessage>(message), cancellationToken).ConfigureAwait(false);
            danhSachViPham.AddRange(ketQua.Errors);
        }

        if (danhSachViPham.Count == 0)
        {
            return await next(message, cancellationToken).ConfigureAwait(false);
        }

        var taoThatBai = KetQuaTruyCap<TResponse>.TaoThatBai
            ?? throw new ValidationException(danhSachViPham);
        return taoThatBai(ChuyenDoiLoiValidation.TaoLoi(danhSachViPham));
    }
}
