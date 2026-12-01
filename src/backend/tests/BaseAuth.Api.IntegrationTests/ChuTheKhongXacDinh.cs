using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Chu the ma moi lan doc deu that bai: chung minh interceptor chi doc chu the khi that su can (khong doc khi chi luu bang ky thuat).</summary>
public sealed class ChuTheKhongXacDinh : IChuTheHienTai
{
    public Guid ChuTheId => throw new InvalidOperationException("Khong duoc doc chu the.");

    public LoaiChuThe LoaiChuThe => throw new InvalidOperationException("Khong duoc doc chu the.");

    public Guid? NguoiDungId => throw new InvalidOperationException("Khong duoc doc chu the.");

    public bool LaXuLyHeThong => throw new InvalidOperationException("Khong duoc doc chu the.");

    public bool CoQuyenHan(string maQuyenHan) => throw new InvalidOperationException("Khong duoc doc chu the.");
}
