using BaseAuth.BuildingBlocks.Contracts;
using BaseAuth.BuildingBlocks.Infrastructure;
using Shouldly;
using Xunit;

namespace BaseAuth.BuildingBlocks.Infrastructure.UnitTests;

/// <summary>NK-08: JSON chuan hoa — khoa sap xep ordinal, khong khoang trang, dinh dang gia tri co dinh.</summary>
public sealed class JsonChuanHoaWriterTests
{
    private static KeyValuePair<string, object?> Cap(string khoa, object? giaTri) => new(khoa, giaTri);

    [Fact]
    public void Viet_KhiKhoaKhongTheoThuTu_SapXepOrdinalVaKhongKhoangTrang()
    {
        var ketQua = JsonChuanHoaWriter.Viet([Cap("zeta", 1), Cap("Alpha", 2), Cap("beta", 3)]);

        ketQua.ShouldBe("{\"Alpha\":2,\"beta\":3,\"zeta\":1}");
    }

    [Fact]
    public void Viet_KhiGapCacKieuGiaTri_DungDinhDangNk08()
    {
        var guid = new Guid("0193ABCD-0000-7000-8000-00000000AAAA");
        var thoiDiem = new DateTimeOffset(2026, 11, 30, 10, 20, 30, TimeSpan.FromHours(7)).AddTicks(1234560);

        var ketQua = JsonChuanHoaWriter.Viet(
        [
            Cap("chuoi", "a\"b"),
            Cap("so", 12),
            Cap("soThapPhan", 1.5m),
            Cap("dung", true),
            Cap("rong", null),
            Cap("guid", guid),
            Cap("thoiDiem", thoiDiem),
            Cap("ngay", new DateOnly(2000, 1, 2)),
            Cap("enum", LoaiChuThe.TaiKhoanDichVu),
        ]);

        ketQua.ShouldBe(
            "{\"chuoi\":\"a\\\"b\",\"dung\":true,\"enum\":\"TaiKhoanDichVu\",\"guid\":\"0193abcd-0000-7000-8000-00000000aaaa\","
            + "\"ngay\":\"2000-01-02\",\"rong\":null,\"so\":12,\"soThapPhan\":1.5,\"thoiDiem\":\"2026-11-30T03:20:30.123456Z\"}");
    }

    [Fact]
    public void Viet_KhiCoKyTuTiengViet_KhongEscapeSuDungUnsafeRelaxed()
    {
        JsonChuanHoaWriter.Viet([Cap("ten", "Nguyễn Văn An")]).ShouldBe("{\"ten\":\"Nguyễn Văn An\"}");
    }

    [Fact]
    public void Viet_KhiKhoaTrung_NemArgumentException()
    {
        Should.Throw<ArgumentException>(() => JsonChuanHoaWriter.Viet([Cap("a", 1), Cap("a", 2)]));
    }

    [Fact]
    public void Viet_KhiKhongThanhPhan_TraDoiTuongRong()
    {
        JsonChuanHoaWriter.Viet([]).ShouldBe("{}");
    }
}
