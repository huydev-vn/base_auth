namespace BaseAuth.Api.IntegrationTests;

/// <summary>Dong ho gia dieu khien duoc (KTB-AT-30): chi thoi diem UTC thay doi, bo dem thoi gian tuong doi giu nguyen cua he thong.</summary>
public sealed class DongHoGia(DateTimeOffset batDau) : TimeProvider
{
    private long _tick = batDau.UtcTicks;

    public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref _tick), TimeSpan.Zero);

    public void Tien(TimeSpan khoang) => _ = Interlocked.Add(ref _tick, khoang.Ticks);

    public void Dat(DateTimeOffset thoiDiem) => _ = Interlocked.Exchange(ref _tick, thoiDiem.UtcTicks);
}
