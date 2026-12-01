namespace BaseAuth.Foundation.Domain.Results;

/// <summary>Noi phat sinh loi theo truong (API-08): <c>pointer</c> cho than JSON, <c>parameter</c> cho query/route/header.</summary>
public enum LoaiViTriLoi
{
    /// <summary>Loi o than JSON; vi tri la JSON Pointer RFC 6901 (vi du <c>#/ten</c>).</summary>
    ThanRequest = 1,

    /// <summary>Loi o query, route hoac header; vi tri la ten nguyen van cua tham so.</summary>
    ThamSo = 2,
}
