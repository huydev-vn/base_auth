using BaseAuth.Foundation.Domain.Results;

namespace BaseAuth.Foundation.Application.Authorization;

/// <summary>
/// Dung va doc <see cref="Result"/>/<see cref="Result{T}"/> theo kieu phan hoi <typeparamref name="TResponse"/> cua pipeline: pipeline khong biet <c>T</c>
/// luc bien dich nen hai ham duoc tao mot lan cho moi kieu va luu trong truong tinh. Kieu khac <see cref="Result"/> thi hai ham la <see langword="null"/>.
/// </summary>
/// <typeparam name="TResponse">Kieu phan hoi cua handler.</typeparam>
internal static class KetQuaTruyCap<TResponse>
{
    internal static readonly Func<LoiMien, TResponse>? TaoThatBai = TaoHamThatBai();

    internal static readonly Func<TResponse, LoiMien?>? LayLoi = TaoHamLayLoi();

    private static Func<LoiMien, TResponse>? TaoHamThatBai()
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return loi => (TResponse)(object)Result.ThatBai(loi);
        }

        if (!LaResultCoGiaTri(out var kieuGiaTri))
        {
            return null;
        }

        var phuongThuc = typeof(Result).GetMethods()
            .Single(m => m.IsGenericMethodDefinition && string.Equals(m.Name, nameof(Result.ThatBai), StringComparison.Ordinal))
            .MakeGenericMethod(kieuGiaTri);
        return phuongThuc.CreateDelegate<Func<LoiMien, TResponse>>();
    }

    private static Func<TResponse, LoiMien?>? TaoHamLayLoi()
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return ketQua => ((Result)(object)ketQua!).LaThatBai ? ((Result)(object)ketQua).Loi : null;
        }

        if (!LaResultCoGiaTri(out _))
        {
            return null;
        }

        var laThatBai = typeof(TResponse).GetProperty(nameof(Result.LaThatBai))!.GetMethod!.CreateDelegate<Func<TResponse, bool>>();
        var loi = typeof(TResponse).GetProperty(nameof(Result.Loi))!.GetMethod!.CreateDelegate<Func<TResponse, LoiMien>>();
        return ketQua => laThatBai(ketQua) ? loi(ketQua) : null;
    }

    private static bool LaResultCoGiaTri(out Type kieuGiaTri)
    {
        var kieu = typeof(TResponse);
        if (kieu.IsGenericType && kieu.GetGenericTypeDefinition() == typeof(Result<>))
        {
            kieuGiaTri = kieu.GetGenericArguments()[0];
            return true;
        }

        kieuGiaTri = typeof(void);
        return false;
    }
}
