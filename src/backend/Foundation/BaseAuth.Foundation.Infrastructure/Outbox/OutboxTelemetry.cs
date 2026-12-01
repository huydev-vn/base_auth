using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace BaseAuth.Foundation.Infrastructure.Outbox;

/// <summary>
/// Meter va ActivitySource cua dich vu phat outbox (NK-12, DT-KHAC-09, CH-53 (A)): ten <c>Meter</c>/<c>ActivitySource</c> = namespace goc assembly <see cref="TenNguon"/>; instrument
/// <c>baseauth.foundation.&lt;ten_snake&gt;</c>, module phat gan bang tag <c>module</c>. <c>ServiceDefaults</c> dang ky <c>BaseAuth.*</c> nen xuat qua OTLP khi co bo thu.
/// </summary>
public sealed class OutboxTelemetry
{
    /// <summary>Ten <c>Meter</c> va <c>ActivitySource</c>: namespace goc assembly Foundation.Infrastructure.</summary>
    public const string TenNguon = "BaseAuth.Foundation.Infrastructure";

    /// <summary>Instrument dem ban ghi outbox da phat xong (handler thanh cong).</summary>
    public const string TenInstrumentDaPhat = "baseauth.foundation.outbox_da_phat";

    /// <summary>Instrument dem lan xu ly ban ghi outbox that bai (handler loi, kieu khong nhan dien, noi dung loi).</summary>
    public const string TenInstrumentThatBai = "baseauth.foundation.outbox_that_bai";

    /// <summary>Ten tag module phat/so huu outbox (<c>IModule.Ten</c>).</summary>
    public const string TenTagModule = "module";

    /// <summary>Ten tag kieu integration event (<c>FullName</c>).</summary>
    public const string TenTagTenKieu = "ten_kieu";

    /// <summary>Ten tag Id su kien (chi tren span, khong tren metric de tranh so luong gia tri vo han).</summary>
    public const string TenTagSuKienId = "su_kien_id";

    private static readonly ActivitySource NguonHoatDong = new(TenNguon);

    private readonly Counter<long> _daPhat;

    private readonly Counter<long> _thatBai;

    public OutboxTelemetry(IMeterFactory meterFactory)
    {
        ArgumentNullException.ThrowIfNull(meterFactory);

        var meter = meterFactory.Create(TenNguon);
        _daPhat = meter.CreateCounter<long>(TenInstrumentDaPhat, unit: "{ban_ghi}", description: "So ban ghi outbox da phat xong.");
        _thatBai = meter.CreateCounter<long>(TenInstrumentThatBai, unit: "{ban_ghi}", description: "So lan xu ly ban ghi outbox that bai.");
    }

    /// <summary>Mo span xu ly mot ban ghi outbox (tra <see langword="null"/> khi khong co nguoi nghe).</summary>
    public static Activity? BatDauXuLy(string tenModule, string tenKieu, Guid suKienId)
    {
        var hoatDong = NguonHoatDong.StartActivity("Outbox.XuLyBanGhi");
        _ = hoatDong?.SetTag(TenTagModule, tenModule).SetTag(TenTagTenKieu, tenKieu).SetTag(TenTagSuKienId, suKienId);
        return hoatDong;
    }

    /// <summary>Ghi nhan mot ban ghi da phat xong.</summary>
    public void GhiDaPhat(string tenModule, string tenKieu) =>
        _daPhat.Add(1, new KeyValuePair<string, object?>(TenTagModule, tenModule), new KeyValuePair<string, object?>(TenTagTenKieu, tenKieu));

    /// <summary>Ghi nhan mot lan xu ly that bai.</summary>
    public void GhiThatBai(string tenModule, string tenKieu) =>
        _thatBai.Add(1, new KeyValuePair<string, object?>(TenTagModule, tenModule), new KeyValuePair<string, object?>(TenTagTenKieu, tenKieu));
}
