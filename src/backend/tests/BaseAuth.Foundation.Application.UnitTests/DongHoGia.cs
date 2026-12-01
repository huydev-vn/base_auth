namespace BaseAuth.BuildingBlocks.Application.UnitTests;

/// <summary>Dong ho gia dieu khien duoc (1 tick = 1 ms) de test thoi gian xu ly khong phu thuoc dong ho he thong (KTB-AT-30).</summary>
internal sealed class DongHoGia : TimeProvider
{
    private long _tick;

    public override long TimestampFrequency => 1000;

    public override long GetTimestamp() => _tick;

    public void Tien(TimeSpan khoang) => _tick += (long)khoang.TotalMilliseconds;
}
