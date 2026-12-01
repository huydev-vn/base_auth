namespace BaseAuth.Foundation.Application;

/// <summary>
/// Ngu canh cua request/tac vu hien tai can cho nhat ky (NK-02): ma tuong quan, dia chi IP da xu ly, user agent. Chi la abstraction de ma nghiep vu va ha tang
/// khong doc <c>HttpContext</c> (KTB-AT-29); ban HTTP do <c>GD2-BB-04</c> cai, tac vu nen dung ban mac dinh cua <c>Foundation.Infrastructure</c> (sinh ma moi moi scope).
/// </summary>
public interface INguCanhYeuCau
{
    /// <summary>Ma tuong quan (<c>X-Correlation-Id</c>, API-17); khong bao gio rong.</summary>
    string CorrelationId { get; }

    /// <summary>Dia chi IP nguon sau khi xu ly proxy tin cay (KTB-HOST-02 buoc 1); <see langword="null"/> o tac vu nen, seed.</summary>
    string? DiaChiIp { get; }

    /// <summary><c>User-Agent</c> request goc; <see langword="null"/> o tac vu nen, seed. Ben ghi cat va loai ky tu dieu khien (NK-02).</summary>
    string? UserAgent { get; }
}
