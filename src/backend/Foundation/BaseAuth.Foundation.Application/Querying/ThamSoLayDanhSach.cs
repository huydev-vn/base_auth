namespace BaseAuth.Foundation.Application.Querying;

/// <summary>
/// Tham so chuan cua query <c>LayDanhSach</c> (API-09, DT-API-04): <c>page</c> tu 1, <c>pageSize</c> mac dinh 20 (1..100), <c>sort</c>, <c>q</c>. Rang buoc do
/// <see cref="ThamSoLayDanhSachValidator"/> kiem; <c>sort</c> kiem them o slice qua <see cref="SapXepRuleBuilderExtensions.LaSapXepHopLe"/>.
/// Moi truy van danh sach ket thuc bang tieu chi phu <c>id</c> tang dan.
/// </summary>
public sealed record ThamSoLayDanhSach
{
    public const int PageMacDinh = 1;

    public const int PageSizeMacDinh = 20;

    public const int PageSizeToiDa = 100;

    /// <summary><c>page x pageSize</c> khong vuot gia tri nay; lay nhieu hon dung <c>Xuat</c>.</summary>
    public const int TichToiDa = 10_000;

    public const int DoDaiToiDaTuKhoa = 200;

    public int Page { get; init; } = PageMacDinh;

    public int PageSize { get; init; } = PageSizeMacDinh;

    public string? Sort { get; init; }

    public string? Q { get; init; }

    /// <summary>So ban ghi bo qua (<c>(page - 1) x pageSize</c>); chi dung sau khi da qua validator.</summary>
    public long SoBanGhiBoQua => (Page - 1L) * PageSize;

    /// <summary>Tu khoa tim kiem da trim; <see langword="null"/> khi khong loc.</summary>
    public string? TuKhoa => Q?.Trim();
}
