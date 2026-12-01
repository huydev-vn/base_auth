using BaseAuth.Foundation.Application.Authorization;
using BaseAuth.Foundation.Contracts;
using BaseAuth.Foundation.Domain.Auditing;

namespace BaseAuth.Api.IntegrationTests;

/// <summary>Chu the gia cua scope test: mac dinh la he thong, <see cref="Dat"/> doi sang nguoi dung/chu the bat ky.</summary>
public sealed class ChuTheGia : IChuTheHienTai
{
    public Guid ChuTheId { get; private set; } = ChuTheHeThong.Id;

    public LoaiChuThe LoaiChuThe { get; private set; } = LoaiChuThe.HeThong;

    public Guid? NguoiDungId => LoaiChuThe == LoaiChuThe.NguoiDung ? ChuTheId : null;

    public bool LaXuLyHeThong => LoaiChuThe == LoaiChuThe.HeThong;

    public bool CoQuyenHan(string maQuyenHan) => false;

    public void Dat(Guid chuTheId, LoaiChuThe loaiChuThe)
    {
        ChuTheId = chuTheId;
        LoaiChuThe = loaiChuThe;
    }
}
