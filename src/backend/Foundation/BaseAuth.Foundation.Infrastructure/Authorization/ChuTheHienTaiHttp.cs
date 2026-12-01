using System.Security.Claims;
using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using Microsoft.AspNetCore.Http;

namespace BaseAuth.Foundation.Infrastructure.Authorization;

/// <summary>
/// Cai dat <see cref="IChuTheHienTai"/> cua host Api (KTB-BB-01, DT-TRON-07): scope xu ly he thong da danh dau (<see cref="ChuTheHienTaiScope.DatXuLyHeThong"/>) thi theo scope;
/// nguoc lai doc claim cua request da xac thuc (token BFF/OpenIddict): <see cref="ClaimNames.ChuTheId"/> (Guid) va <see cref="ClaimNames.LoaiChuThe"/>
/// (<c>NguoiDung</c> hoac <c>TaiKhoanDichVu</c>; token khong duoc tu xung <c>HeThong</c>). Thieu request, chua xac thuc, claim thieu/sai thi nem loi khi doc (dong khi loi,
/// BM-CHUNG-03), khong ngam dinh chu the nao. Quyen han lay qua port <see cref="IQuyenHanProvider"/> (KTB-GT-08), nap mot lan moi scope.
/// </summary>
public sealed class ChuTheHienTaiHttp(ChuTheHienTaiScope scope, IHttpContextAccessor httpContextAccessor, IServiceProvider dichVu) : IChuTheHienTai
{
    private (Guid ChuTheId, LoaiChuThe LoaiChuThe)? _chuTheTuClaim;

    private IReadOnlySet<string>? _danhSachMaQuyenHan;

    public Guid ChuTheId => scope.DaDatChuThe ? scope.ChuTheId : DocClaim().ChuTheId;

    public LoaiChuThe LoaiChuThe => scope.DaDatChuThe ? scope.LoaiChuThe : DocClaim().LoaiChuThe;

    public Guid? NguoiDungId => LoaiChuThe == LoaiChuThe.NguoiDung ? ChuTheId : null;

    /// <summary>Chi scope do Foundation danh dau moi la xu ly he thong; request HTTP luon <see langword="false"/> (sau khi kiem chu the hop le).</summary>
    public bool LaXuLyHeThong
    {
        get
        {
            if (scope.DaDatChuThe)
            {
                return scope.LaXuLyHeThong;
            }

            _ = DocClaim();
            return false;
        }
    }

    /// <summary>
    /// Chu the co <paramref name="maQuyenHan"/> trong tap quyen han hieu luc (port <see cref="IQuyenHanProvider"/>) hay khong. Tap nap mot lan moi scope; port tra ket qua da cache
    /// (HybridCache cua PhanQuyen) nen thuong hoan tat dong bo, truong hop chua hoan tat thi cho dong bo vi chu ky giao dien la dong bo (DT-TRON-07).
    /// </summary>
    public bool CoQuyenHan(string maQuyenHan)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(maQuyenHan);
        if (scope.DaDatChuThe)
        {
            return scope.CoQuyenHan(maQuyenHan);
        }

        var (chuTheId, loaiChuThe) = DocClaim();
        if (_danhSachMaQuyenHan is null)
        {
            var nguon = (IQuyenHanProvider?)dichVu.GetService(typeof(IQuyenHanProvider))
                ?? throw new InvalidOperationException("Chua dang ky IQuyenHanProvider (PhanQuyen cai dat, KTB-GT-08); tu choi mac dinh bang loi, khong coi la co quyen.");
            var tacVu = nguon.LayDanhSachMaQuyenHanAsync(chuTheId, loaiChuThe, httpContextAccessor.HttpContext?.RequestAborted ?? CancellationToken.None);
            _danhSachMaQuyenHan = tacVu.IsCompletedSuccessfully ? tacVu.Result : tacVu.AsTask().GetAwaiter().GetResult();
        }

        return _danhSachMaQuyenHan.Contains(maQuyenHan);
    }

    private (Guid ChuTheId, LoaiChuThe LoaiChuThe) DocClaim()
    {
        if (_chuTheTuClaim.HasValue)
        {
            return _chuTheTuClaim.Value;
        }

        var nguoi = httpContextAccessor.HttpContext?.User;
        if (nguoi?.Identity?.IsAuthenticated != true)
        {
            throw new InvalidOperationException("Khong xac dinh duoc chu the hien tai: khong co request da xac thuc va scope chua danh dau xu ly he thong (dong khi loi).");
        }

        var chuTheId = Guid.TryParse(nguoi.FindFirstValue(ClaimNames.ChuTheId), out var id) && id != Guid.Empty
            ? id
            : throw new InvalidOperationException($"Claim {ClaimNames.ChuTheId} thieu hoac khong phai Guid hop le.");
        var loaiChuThe = Enum.TryParse<LoaiChuThe>(nguoi.FindFirstValue(ClaimNames.LoaiChuThe), ignoreCase: false, out var loai)
            && loai is LoaiChuThe.NguoiDung or LoaiChuThe.TaiKhoanDichVu
            && string.Equals(loai.ToString(), nguoi.FindFirstValue(ClaimNames.LoaiChuThe), StringComparison.Ordinal)
            ? loai
            : throw new InvalidOperationException($"Claim {ClaimNames.LoaiChuThe} thieu hoac khong thuoc NguoiDung, TaiKhoanDichVu.");

        _chuTheTuClaim = (chuTheId, loaiChuThe);
        return (chuTheId, loaiChuThe);
    }
}
